#!/usr/bin/env python3
"""Export a NIF's UV layout as a wireframe PPM image and a JSON island summary.

Rune placement needs to know where each mesh piece sits on the texture atlas, whether it is
mirrored, and which atlas direction points up on the body. Only skinned or unskinned Skyrim SE
BSTriShape blocks are supported, because those are what the Devious Devices meshes use.

Usage: tools/textures/export-uv-template.py --nif <mesh.nif> --ppm <out.ppm> --json <out.json> [--size 2048]
"""
import argparse
import json
import struct
from pathlib import Path

SKIN_PARTITION = "NiSkinPartition"
TRI_SHAPE = "BSTriShape"


class Reader:
    def __init__(self, data: bytes, offset: int) -> None:
        self.data = data
        self.offset = offset

    def read(self, fmt: str) -> tuple:
        values = struct.unpack_from("<" + fmt, self.data, self.offset)
        self.offset += struct.calcsize("<" + fmt)
        return values

    def one(self, fmt: str) -> int | float:
        return self.read(fmt)[0]


def read_blocks(data: bytes) -> tuple[list[tuple[str, int, int]], list[str]]:
    reader = Reader(data, data.index(b"\n") + 1)
    _version, _endian, _user_version, block_count, _bs_version = reader.read("IBIII")
    for _ in range(3):
        reader.offset += 1 + data[reader.offset]
    types = []
    for _ in range(reader.one("H")):
        length = reader.one("I")
        types.append(data[reader.offset : reader.offset + length].decode("ascii"))
        reader.offset += length
    type_indices = reader.read(f"{block_count}H")
    sizes = reader.read(f"{block_count}I")
    string_count, _longest = reader.read("II")
    strings = []
    for _ in range(string_count):
        length = reader.one("I")
        strings.append(data[reader.offset : reader.offset + length].decode("latin1"))
        reader.offset += length
    group_count = reader.one("I")
    reader.offset += 4 * group_count
    blocks = []
    for index in range(block_count):
        blocks.append((types[type_indices[index]], reader.offset, sizes[index]))
        reader.offset += sizes[index]
    return blocks, strings


def read_vertex(data: bytes, base: int, stride: int, uv_offset: int, index: int) -> tuple:
    start = base + index * stride
    position = struct.unpack_from("<3f", data, start)
    uv = struct.unpack_from("<2e", data, start + uv_offset)
    return position, uv


def vertex_layout(descriptor: int) -> tuple[int, int]:
    # The low nibble is the vertex size in 4-byte units; the third nibble is the UV offset.
    return (descriptor & 0xF) * 4, ((descriptor >> 8) & 0xF) * 4


def read_partition(data: bytes, offset: int) -> tuple[list[tuple], list[tuple[int, int, int]]]:
    reader = Reader(data, offset)
    partition_count = reader.one("I")
    data_size, vertex_size = reader.read("II")
    descriptor = reader.one("Q")
    stride, uv_offset = vertex_layout(descriptor)
    if stride != vertex_size:
        raise SystemExit(f"vertex size mismatch: descriptor {stride}, block {vertex_size}")
    if data_size % stride:
        raise SystemExit(f"vertex data size {data_size} is not a multiple of {stride}")
    base = reader.offset
    vertices = [read_vertex(data, base, stride, uv_offset, i) for i in range(data_size // stride)]
    reader.offset += data_size
    triangles = []
    for _ in range(partition_count):
        vertex_count, triangle_count, bone_count, strip_count, weight_count = reader.read("5H")
        reader.offset += 2 * bone_count
        vertex_map = None
        if reader.one("B"):
            vertex_map = reader.read(f"{vertex_count}H")
        if reader.one("B"):
            reader.offset += 4 * vertex_count * weight_count
        reader.offset += 2 * strip_count
        if reader.one("B"):
            if strip_count:
                raise SystemExit("triangle strips are not supported")
            for _ in range(triangle_count):
                a, b, c = reader.read("3H")
                if vertex_map is not None:
                    a, b, c = vertex_map[a], vertex_map[b], vertex_map[c]
                triangles.append((a, b, c))
        if reader.one("B"):
            reader.offset += vertex_count * weight_count
        reader.offset += 2  # LOD level and global VB flag.
        reader.offset += 8  # Vertex descriptor.
        reader.offset += 6 * triangle_count  # Triangle copy.
    return vertices, triangles


def read_unskinned(data: bytes, offset: int) -> tuple[list[tuple], list[tuple[int, int, int]]]:
    reader = Reader(data, offset)
    reader.offset += 4
    extra_count = reader.one("I")
    reader.offset += 4 * extra_count
    # Controller, flags, transform, collision, bounds, then skin/shader/alpha references.
    reader.offset += 4 + 4 + 12 + 36 + 4 + 4 + 16 + 12
    descriptor = reader.one("Q")
    triangle_count, vertex_count = reader.read("HH")
    reader.offset += 4
    stride, uv_offset = vertex_layout(descriptor)
    vertices = [read_vertex(data, reader.offset, stride, uv_offset, i) for i in range(vertex_count)]
    reader.offset += stride * vertex_count
    triangles = [reader.read("3H") for _ in range(triangle_count)]
    return vertices, triangles


def islands_of(triangles: list[tuple[int, int, int]]) -> list[list[tuple[int, int, int]]]:
    parents: dict[int, int] = {}

    def find(value: int) -> int:
        parents.setdefault(value, value)
        while parents[value] != value:
            parents[value] = parents[parents[value]]
            value = parents[value]
        return value

    for a, b, c in triangles:
        parents[find(b)] = find(a)
        parents[find(c)] = find(a)
    groups: dict[int, list[tuple[int, int, int]]] = {}
    for triangle in triangles:
        groups.setdefault(find(triangle[0]), []).append(triangle)
    return list(groups.values())


def summarize(vertices: list[tuple], island: list[tuple[int, int, int]], name: str, size: int) -> dict:
    used = sorted({index for triangle in island for index in triangle})
    us = [vertices[index][1][0] for index in used]
    vs = [vertices[index][1][1] for index in used]
    area_signed = 0.0
    # How far each atlas direction travels in model height, weighted by triangle size.
    up_u = up_v = 0.0
    normal = [0.0, 0.0, 0.0]
    # Model units travelled per atlas pixel along U and V, so runes can compensate for stretch.
    stretch_u = stretch_v = stretch_weight = 0.0
    for a, b, c in island:
        (pa, ua), (pb, ub), (pc, uc) = vertices[a], vertices[b], vertices[c]
        du1, dv1 = ub[0] - ua[0], ub[1] - ua[1]
        du2, dv2 = uc[0] - ua[0], uc[1] - ua[1]
        det = du1 * dv2 - du2 * dv1
        area_signed += det / 2
        if det:
            dz1, dz2 = pb[2] - pa[2], pc[2] - pa[2]
            up_u += abs(det) * (dz1 * dv2 - dz2 * dv1) / det
            up_v += abs(det) * (du1 * dz2 - du2 * dz1) / det
        e1 = [pb[i] - pa[i] for i in range(3)]
        e2 = [pc[i] - pa[i] for i in range(3)]
        if det:
            along_u = [(e1[i] * dv2 - e2[i] * dv1) / det for i in range(3)]
            along_v = [(du1 * e2[i] - du2 * e1[i]) / det for i in range(3)]
            stretch_u += abs(det) * sum(x * x for x in along_u) ** 0.5
            stretch_v += abs(det) * sum(x * x for x in along_v) ** 0.5
            stretch_weight += abs(det)
        normal[0] += e1[1] * e2[2] - e1[2] * e2[1]
        normal[1] += e1[2] * e2[0] - e1[0] * e2[2]
        normal[2] += e1[0] * e2[1] - e1[1] * e2[0]
    positions = [vertices[index][0] for index in used]
    length = sum(component * component for component in normal) ** 0.5 or 1.0
    return {
        "shape": name,
        "triangles": len(island),
        "pixels": [round(min(us) * size), round(min(vs) * size), round(max(us) * size), round(max(vs) * size)],
        "uvAreaPixels": round(abs(area_signed) * size * size),
        # Atlas V grows downward and front faces wind counter-clockwise, so a surface that reads
        # correctly from outside has a negative UV area. Reasoned from those two conventions.
        "mirrored": area_signed > 0,
        "modelUpInAtlas": [round(up_u, 3), round(up_v, 3)],
        "modelCentre": [round(sum(p[axis] for p in positions) / len(positions), 2) for axis in range(3)],
        "meanNormal": [round(component / length, 2) for component in normal],
        "unitsPerPixel": [
            round(stretch_u / (stretch_weight or 1.0) / size, 5),
            round(stretch_v / (stretch_weight or 1.0) / size, 5),
        ],
    }


def draw_line(pixels: bytearray, size: int, start: tuple[float, float], end: tuple[float, float], colour: bytes) -> None:
    steps = max(abs(end[0] - start[0]), abs(end[1] - start[1]), 1.0)
    for step in range(int(steps) + 1):
        x = int(start[0] + (end[0] - start[0]) * step / steps)
        y = int(start[1] + (end[1] - start[1]) * step / steps)
        if 0 <= x < size and 0 <= y < size:
            pixels[(y * size + x) * 3 : (y * size + x) * 3 + 3] = colour


def skin_reference(data: bytes, offset: int) -> int:
    reader = Reader(data, offset + 4)
    extra_count = reader.one("I")
    reader.offset += 4 * extra_count
    # Controller, flags, transform, collision and bounds come before the skin reference.
    reader.offset += 4 + 4 + 12 + 36 + 4 + 4 + 16
    return reader.one("i")


def read_meshes(path: Path) -> list[tuple[str, list[tuple], list[tuple[int, int, int]]]]:
    data = path.read_bytes()
    blocks, strings = read_blocks(data)
    meshes = []
    for index, (block_type, offset, _size) in enumerate(blocks):
        if block_type != TRI_SHAPE:
            continue
        name_index = struct.unpack_from("<i", data, offset)[0]
        name = strings[name_index] if name_index >= 0 else f"shape{index}"
        if skin_reference(data, offset) < 0:
            vertices, triangles = read_unskinned(data, offset)
        else:
            # Each skinned shape here is followed by its own partition. A file ordered differently
            # would pair the wrong vertex data, so refuse it instead of guessing.
            following = next((later for later in blocks[index + 1 :] if later[0] in (SKIN_PARTITION, TRI_SHAPE)), None)
            if following is None or following[0] != SKIN_PARTITION:
                raise SystemExit(f"{path}: skinned shape {name} is not followed by its partition")
            vertices, triangles = read_partition(data, following[1])
        meshes.append((name, vertices, triangles))
    if not meshes:
        raise SystemExit(f"no BSTriShape blocks in {path}")
    return meshes


def main() -> None:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--nif", required=True, type=Path)
    parser.add_argument("--ppm", required=True, type=Path)
    parser.add_argument("--json", required=True, type=Path)
    parser.add_argument("--size", type=int, default=2048)
    args = parser.parse_args()

    meshes = read_meshes(args.nif)

    pixels = bytearray(args.size * args.size * 3)
    summaries = []
    colours = (b"\x00\xff\x66", b"\x33\xaa\xff", b"\xff\xee\x33")
    for mesh_index, (name, vertices, triangles) in enumerate(meshes):
        colour = colours[mesh_index % len(colours)]
        for triangle in triangles:
            corners = [(vertices[i][1][0] * args.size, vertices[i][1][1] * args.size) for i in triangle]
            for corner in range(3):
                draw_line(pixels, args.size, corners[corner], corners[(corner + 1) % 3], colour)
        summaries.extend(summarize(vertices, island, name, args.size) for island in islands_of(triangles))
    summaries.sort(key=lambda island: -island["uvAreaPixels"])

    args.ppm.parent.mkdir(parents=True, exist_ok=True)
    args.ppm.write_bytes(f"P6 {args.size} {args.size} 255\n".encode("ascii") + bytes(pixels))
    args.json.parent.mkdir(parents=True, exist_ok=True)
    args.json.write_text(json.dumps(summaries, indent=1) + "\n", encoding="ascii")


if __name__ == "__main__":
    main()
