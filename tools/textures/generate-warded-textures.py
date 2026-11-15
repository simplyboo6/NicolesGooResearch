#!/usr/bin/env python3
"""Generate the Warded set's textures procedurally, with no pixels from any other mod.

Each island of DD's UV layout gets a flat material from tools/textures/warded-materials.json: glossy shell,
matte padding or brushed hardware. The engravings then spell words in the game's own Daedric
letters, using the outlines that tools/textures/extract-skyrim-font-glyphs.py saved to
tools/textures/daedric-glyphs.json. The script is deterministic: the same inputs give the same pixels before
DDS compression. ImageMagick's DDS encoder is deterministic only on one thread (its multithreaded
cluster-fit varies run to run), so write_dds pins `-limit thread 1`: the same inputs and the same
ImageMagick version give byte-identical DDS files. A different ImageMagick version may encode
differently, so the committed DDS files are the authoritative copies.

Usage: tools/textures/generate-warded-textures.py --dd-meshes <DD's meshes/devious/devices> [--output-dir <dir>]
           [--preview-dir <dir>] [--only belt|bra|collar|armcuffs|legcuffs]
Requires ImageMagick 7 (`magick`) for DDS writing. DD's meshes are read for their UV layout only.
"""
import argparse
import array
import importlib.util
import json
import math
import os
import subprocess
import sys
import tempfile
from pathlib import Path

HERE = Path(__file__).resolve().parent
ROOT = HERE.parent.parent
LAYOUT = HERE / "warded-rune-layout.json"
MATERIALS = HERE / "warded-materials.json"
GLYPHS = HERE / "daedric-glyphs.json"
OUTPUT_DIR = ROOT / "assets" / "textures" / "goobelt" / "warded1"

# Loading the hyphenated sibling tool should not leave a __pycache__ in the repo.
sys.dont_write_bytecode = True
_spec = importlib.util.spec_from_file_location("export_uv_template", HERE / "export-uv-template.py")
uv_template = importlib.util.module_from_spec(_spec)
_spec.loader.exec_module(uv_template)

# All layout coordinates and distances use this grid, whatever the source texture's size.
GRID = 2048
FAR = 1e9
# Normal and environment mask resolution.
MASK_SIZE = 1024

SHELL, PADDING, HARDWARE = 0, 1, 2
# Island diffuse levels that separate the black shell, dim padding and brighter metal parts.
PADDING_DIFFUSE = 4
HARDWARE_DIFFUSE = 25
# Pixels each island bleeds outward, and the width of the rounded edge on metal parts.
UV_MARGIN = 3
HARDWARE_BEVEL = 7.0
NORMAL_STRENGTH = 1.3

# How deep the fire gradient runs in from a letter's edge, as a fraction of letter height, and the
# half width of the guide rails.
DEPTH_RATIO = 0.06
RAIL_HALF_WIDTH = 2.5
# How far the scorched halo extends beyond a stroke edge, in gradient depths.
HALO = 1.9

# Fire gradient from the stroke centre to its edge.
FIRE_STOPS = [(0.0, (255, 196, 84)), (0.5, (255, 112, 20)), (1.0, (168, 32, 0))]
HALO_COLOUR = (64, 14, 0)


def write_dds(path: Path, width: int, height: int, pixels: bytes, compression: str) -> None:
    path.parent.mkdir(parents=True, exist_ok=True)
    subprocess.run(
        [
            # One thread: the multithreaded DDS encoder gives different bytes on identical pixels.
            "magick", "-limit", "thread", "1", "-size", f"{width}x{height}", "-depth", "8", "rgba:-",
            "-define", f"dds:compression={compression}",
            "-define", "dds:cluster-fit=true",
            f"dds:{path}",
        ],
        input=bytes(pixels),
        check=True,
    )


def stamp_segment(field: array.array, start: tuple, end: tuple, half_width: float) -> None:
    """Store each pixel's distance to the nearest stroke, in units of that stroke's half width."""
    reach = half_width * (HALO + 0.5)
    x_low = max(int(min(start[0], end[0]) - reach), 0)
    x_high = min(int(max(start[0], end[0]) + reach) + 1, GRID - 1)
    y_low = max(int(min(start[1], end[1]) - reach), 0)
    y_high = min(int(max(start[1], end[1]) + reach) + 1, GRID - 1)
    dx, dy = end[0] - start[0], end[1] - start[1]
    length_squared = dx * dx + dy * dy
    for y in range(y_low, y_high + 1):
        row = y * GRID
        for x in range(x_low, x_high + 1):
            t = 0.0
            if length_squared:
                t = max(0.0, min(1.0, ((x - start[0]) * dx + (y - start[1]) * dy) / length_squared))
            distance = math.hypot(x - start[0] - t * dx, y - start[1] - t * dy) / half_width
            if distance < field[row + x]:
                field[row + x] = distance


def stamp_letter(field: array.array, glyph: dict, base: tuple, up: tuple, height: float) -> None:
    """Store a letter's distance field: 0-1 from its core to its edge, then above 1 outside it."""
    length = math.hypot(*up)
    up_x, up_y = up[0] / length, up[1] / length
    # Rotating atlas up clockwise gives atlas right. Every rune island reads unmirrored from outside.
    right_x, right_y = -up_y, up_x
    depth = height * DEPTH_RATIO
    reach = depth * (HALO + 0.5)
    edges = []
    for contour in glyph["contours"]:
        points = [
            (
                base[0] + height * (a * right_x + b * up_x),
                base[1] + height * (a * right_y + b * up_y),
            )
            for a, b in contour
        ]
        edges.extend(zip(points, points[1:] + points[:1]))

    xs = [point[0] for edge in edges for point in edge]
    ys = [point[1] for edge in edges for point in edge]
    x_low, x_high = max(int(min(xs) - reach), 0), min(int(max(xs) + reach) + 1, GRID - 1)
    y_low, y_high = max(int(min(ys) - reach), 0), min(int(max(ys) + reach) + 1, GRID - 1)
    columns = x_high - x_low + 1
    inside = bytearray(columns * (y_high - y_low + 1))
    for y in range(y_low, y_high + 1):
        crossings = sorted(
            start[0] + (y - start[1]) * (end[0] - start[0]) / (end[1] - start[1])
            for start, end in edges
            if (start[1] <= y) != (end[1] <= y)
        )
        # Even-odd filling keeps the counters open in letters with two contours.
        for left, right in zip(crossings[0::2], crossings[1::2]):
            for x in range(max(math.ceil(left), x_low), min(math.floor(right), x_high) + 1):
                inside[(y - y_low) * columns + x - x_low] = 1

    nearest = array.array("f", [FAR]) * len(inside)
    for start, end in edges:
        dx, dy = end[0] - start[0], end[1] - start[1]
        length_squared = dx * dx + dy * dy
        for y in range(max(int(min(start[1], end[1]) - reach), y_low), min(int(max(start[1], end[1]) + reach) + 1, y_high) + 1):
            row = (y - y_low) * columns - x_low
            for x in range(max(int(min(start[0], end[0]) - reach), x_low), min(int(max(start[0], end[0]) + reach) + 1, x_high) + 1):
                t = 0.0
                if length_squared:
                    t = max(0.0, min(1.0, ((x - start[0]) * dx + (y - start[1]) * dy) / length_squared))
                distance = math.hypot(x - start[0] - t * dx, y - start[1] - t * dy)
                if distance < nearest[row + x]:
                    nearest[row + x] = distance

    for index, distance in enumerate(nearest):
        if inside[index]:
            value = max(0.0, 1.0 - distance / depth)
        elif distance < FAR:
            value = 1.0 + distance / depth
        else:
            continue
        target = (y_low + index // columns) * GRID + x_low + index % columns
        if value < field[target]:
            field[target] = value


def build_field(item: dict, glyphs: dict) -> array.array:
    field = array.array("f", [FAR]) * (GRID * GRID)
    for run in item["runs"]:
        for number, letter in enumerate(run["text"]):
            if letter == " ":
                continue
            base = (run["start"][0] + run["step"][0] * number, run["start"][1] + run["step"][1] * number)
            stamp_letter(field, glyphs[letter], base, tuple(run["up"]), run["height"])
    for start, end in item["rails"]:
        stamp_segment(field, tuple(start), tuple(end), RAIL_HALF_WIDTH)
    for ring in item["rings"]:
        centre = ring["centre"]
        for number, letter in enumerate(ring["text"]):
            if letter == " ":
                continue
            angle = 2 * math.pi * number / len(ring["text"])
            # Angle zero is the top of the ring and letters point outward from its centre.
            up = (math.sin(angle), -math.cos(angle))
            base = (centre[0] + up[0] * ring["baseRadius"], centre[1] + up[1] * ring["baseRadius"])
            stamp_letter(field, glyphs[letter], base, up, ring["height"])
        for radius in ring["rails"]:
            segments = max(int(2 * math.pi * radius / 12), 12)
            for segment in range(segments):
                a0 = 2 * math.pi * segment / segments
                a1 = 2 * math.pi * (segment + 1) / segments
                stamp_segment(
                    field,
                    (centre[0] + radius * math.cos(a0), centre[1] + radius * math.sin(a0)),
                    (centre[0] + radius * math.cos(a1), centre[1] + radius * math.sin(a1)),
                    RAIL_HALF_WIDTH,
                )
    return field


def lattice(x: int, y: int) -> float:
    # A small integer hash keeps the flame mottling stable across runs and Python versions.
    value = (x * 374761393 + y * 668265263) & 0xFFFFFFFF
    value = ((value ^ (value >> 13)) * 1274126177) & 0xFFFFFFFF
    return ((value ^ (value >> 16)) & 0xFFFF) / 65535.0


def value_noise(x: float, y: float) -> float:
    x0, y0 = int(x), int(y)
    fx, fy = x - x0, y - y0
    fx, fy = fx * fx * (3 - 2 * fx), fy * fy * (3 - 2 * fy)
    top = lattice(x0, y0) * (1 - fx) + lattice(x0 + 1, y0) * fx
    bottom = lattice(x0, y0 + 1) * (1 - fx) + lattice(x0 + 1, y0 + 1) * fx
    return top * (1 - fy) + bottom * fy


def fire_colour(t: float) -> tuple[float, float, float]:
    for (t0, c0), (t1, c1) in zip(FIRE_STOPS, FIRE_STOPS[1:]):
        if t <= t1:
            f = (t - t0) / (t1 - t0)
            return tuple(c0[i] + (c1[i] - c0[i]) * f for i in range(3))
    return tuple(float(v) for v in FIRE_STOPS[-1][1])


def smoothstep(low: float, high: float, value: float) -> float:
    t = max(0.0, min(1.0, (value - low) / (high - low)))
    return t * t * (3 - 2 * t)


def paint_diffuse(pixels: bytearray, width: int, field: array.array) -> None:
    if width != GRID:
        raise SystemExit(f"diffuse must be {GRID} wide, got {width}")
    for index, distance in enumerate(field):
        if distance >= HALO:
            continue
        x, y = index % GRID, index // GRID
        offset = index * 4
        base = pixels[offset : offset + 3]
        if distance <= 1.0:
            flame = 0.82 + 0.28 * value_noise(x / 22.0, y / 22.0)
            colour = fire_colour(distance)
            edge = 1.0 - smoothstep(0.75, 1.0, distance)
            # The dark cut of the engraving sits beneath the antialiased stroke edge.
            for channel in range(3):
                value = colour[channel] * flame * edge + (1 - edge) * HALO_COLOUR[channel]
                pixels[offset + channel] = min(255, int(value))
        else:
            strength = (1.0 - smoothstep(1.0, HALO, distance)) * 0.75
            for channel in range(3):
                value = base[channel] * (1 - strength) + HALO_COLOUR[channel] * strength
                pixels[offset + channel] = min(255, int(value))


def sample_distance(field: array.array, x: int, y: int, scale: int) -> float:
    gx, gy = min(x * scale, GRID - 1), min(y * scale, GRID - 1)
    return field[gy * GRID + gx]


def groove_height(distance: float) -> float:
    return -(1.0 - smoothstep(0.7, 1.25, distance))


def paint_normal(pixels: bytearray, width: int, field: array.array) -> None:
    scale = GRID // width
    strength = 2.6 / scale
    for y in range(1, width - 1):
        for x in range(1, width - 1):
            if sample_distance(field, x, y, scale) >= 1.6:
                continue
            left = groove_height(sample_distance(field, x - 1, y, scale))
            right = groove_height(sample_distance(field, x + 1, y, scale))
            above = groove_height(sample_distance(field, x, y - 1, scale))
            below = groove_height(sample_distance(field, x, y + 1, scale))
            # Skyrim tangent space has green pointing up the atlas, and atlas Y grows downward.
            # Reasoned from the usual Y+ export settings; a wrong sign would look raised, not cut.
            nx = -(right - left) * strength
            ny = (below - above) * strength
            nz = 1.0
            length = math.sqrt(nx * nx + ny * ny + nz * nz)
            offset = (y * width + x) * 4
            pixels[offset] = int((nx / length + 1) * 127.5)
            pixels[offset + 1] = int((ny / length + 1) * 127.5)
            pixels[offset + 2] = int((nz / length + 1) * 127.5)
            # Normal alpha is the specular mask; dull the runes so highlights do not hide the colour.
            cover = 1.0 - smoothstep(0.9, 1.25, sample_distance(field, x, y, scale))
            pixels[offset + 3] = int(pixels[offset + 3] * (1 - 0.7 * cover))


def paint_env_mask(pixels: bytearray, width: int, field: array.array) -> None:
    scale = GRID // width
    for y in range(width):
        for x in range(width):
            distance = sample_distance(field, x, y, scale)
            if distance >= 1.3:
                continue
            keep = smoothstep(0.9, 1.3, distance)
            offset = (y * width + x) * 4
            for channel in range(3):
                pixels[offset + channel] = int(pixels[offset + channel] * keep)


class Base:
    """Procedural surface: which material each atlas pixel uses, and how far it is from its edge."""

    def __init__(self, item: dict, table: dict, meshes_dir: Path) -> None:
        self.ids = array.array("H", [0]) * (GRID * GRID)
        self.edge = array.array("f", [0.0]) * (GRID * GRID)
        self.materials: list[dict] = [{"kind": SHELL, "diffuse": 0, "spec": 0, "env": 0, "alongX": True}]
        self.keyholes = item["keyholes"]
        for mesh in sorted(self._islands(meshes_dir / item["mesh"], table), key=lambda island: -island["area"]):
            self._raster(mesh)
        for number, material in enumerate(self.materials):
            if material["kind"] == HARDWARE:
                self._measure_edges(number, material["box"])

    def _islands(self, path: Path, table: dict) -> list[dict]:
        islands = []
        for _name, vertices, triangles in uv_template.read_meshes(path):
            for island in uv_template.islands_of(triangles):
                summary = uv_template.summarize(vertices, island, "", GRID)
                key = ",".join(str(value) for value in summary["pixels"])
                if key not in table:
                    raise SystemExit(f"{path}: no material for island {key}")
                diffuse, spec, env = table[key]
                kind = HARDWARE if diffuse >= HARDWARE_DIFFUSE else PADDING if diffuse >= PADDING_DIFFUSE else SHELL
                islands.append(
                    {
                        "area": summary["uvAreaPixels"],
                        "box": summary["pixels"],
                        "material": {"kind": kind, "diffuse": diffuse, "spec": spec, "env": env},
                        "corners": [
                            [(vertices[i][1][0] * GRID, vertices[i][1][1] * GRID) for i in triangle]
                            for triangle in island
                        ],
                    }
                )
        return islands

    def _raster(self, island: dict) -> None:
        box = island["box"]
        material = dict(island["material"], box=box, alongX=box[2] - box[0] >= box[3] - box[1])
        self.materials.append(material)
        number = len(self.materials) - 1
        for a, b, c in island["corners"]:
            area = (b[0] - a[0]) * (c[1] - a[1]) - (c[0] - a[0]) * (b[1] - a[1])
            if area == 0:
                continue
            points = (a, b, c) if area > 0 else (a, c, b)
            edges = []
            for start, end in zip(points, points[1:] + points[:1]):
                dx, dy = end[0] - start[0], end[1] - start[1]
                length = math.hypot(dx, dy) or 1.0
                edges.append((start[0], start[1], dx / length, dy / length))
            xs, ys = (a[0], b[0], c[0]), (a[1], b[1], c[1])
            x_low, x_high = max(int(min(xs)) - UV_MARGIN, 0), min(int(max(xs)) + UV_MARGIN + 1, GRID - 1)
            y_low, y_high = max(int(min(ys)) - UV_MARGIN, 0), min(int(max(ys)) + UV_MARGIN + 1, GRID - 1)
            for y in range(y_low, y_high + 1):
                row = y * GRID
                for x in range(x_low, x_high + 1):
                    # The margin bleeds each island's material outward, so mips show no dark seams.
                    if all((x - sx) * ey - (y - sy) * ex <= UV_MARGIN for sx, sy, ex, ey in edges):
                        self.ids[row + x] = number

    def _measure_edges(self, number: int, box: list[int]) -> None:
        """Two-pass chamfer distance from each hardware pixel to the edge of its island."""
        x_low, y_low = max(box[0] - UV_MARGIN, 0), max(box[1] - UV_MARGIN, 0)
        x_high, y_high = min(box[2] + UV_MARGIN, GRID - 1), min(box[3] + UV_MARGIN, GRID - 1)
        ids, edge = self.ids, self.edge
        for y in range(y_low, y_high + 1):
            for x in range(x_low, x_high + 1):
                if ids[y * GRID + x] == number:
                    left = edge[y * GRID + x - 1] if x > 0 and ids[y * GRID + x - 1] == number else 0.0
                    up = edge[(y - 1) * GRID + x] if y > 0 and ids[(y - 1) * GRID + x] == number else 0.0
                    edge[y * GRID + x] = min(left, up) + 1.0
        for y in range(y_high, y_low - 1, -1):
            for x in range(x_high, x_low - 1, -1):
                if ids[y * GRID + x] == number:
                    right = edge[y * GRID + x + 1] if x < GRID - 1 and ids[y * GRID + x + 1] == number else 0.0
                    down = edge[(y + 1) * GRID + x] if y < GRID - 1 and ids[(y + 1) * GRID + x] == number else 0.0
                    edge[y * GRID + x] = min(edge[y * GRID + x], min(right, down) + 1.0)

    def in_keyhole(self, x: int, y: int) -> bool:
        for hole in self.keyholes:
            dx, dy = x - hole["centre"][0], y - hole["centre"][1]
            radius = hole["radius"]
            if dx * dx + dy * dy <= radius * radius:
                return True
            if abs(dx) <= 0.45 * radius * (1 + dy / (3.2 * radius)) and 0 <= dy <= 2.6 * radius:
                return True
        return False

    def height(self, x: int, y: int) -> float:
        """Surface height used to derive normals; the outer shell stays flat so it stays glossy."""
        index = y * GRID + x
        material = self.materials[self.ids[index]]
        kind = material["kind"]
        if kind == PADDING:
            return 0.55 * value_noise(x / 9.0, y / 9.0) + 0.45 * value_noise(x / 3.5, y / 3.5)
        if kind == HARDWARE:
            if self.in_keyhole(x, y):
                return -0.6
            return smoothstep(0.0, HARDWARE_BEVEL, self.edge[index])
        return 0.0

    def diffuse_value(self, x: int, y: int) -> float:
        index = y * GRID + x
        material = self.materials[self.ids[index]]
        kind = material["kind"]
        if kind == SHELL:
            return float(material["diffuse"])
        if kind == PADDING:
            grain = 0.6 * value_noise(x / 9.0, y / 9.0) + 0.4 * value_noise(x / 3.5, y / 3.5)
            return material["diffuse"] * (0.65 + 0.7 * grain)
        if self.in_keyhole(x, y):
            return 4.0
        # Brushing runs along the part's longer side, and worn edges catch slightly more light.
        along, across = (x, y) if material["alongX"] else (y, x)
        brush = 0.65 * value_noise(along / 48.0, across / 1.8) + 0.35 * value_noise(along / 7.0, across / 7.0)
        wear = 1.0 - smoothstep(0.0, HARDWARE_BEVEL, self.edge[index])
        return material["diffuse"] * (0.72 + 0.56 * brush + 0.45 * wear)

    def diffuse(self) -> bytearray:
        pixels = bytearray(GRID * GRID * 4)
        for y in range(GRID):
            row = y * GRID
            for x in range(GRID):
                offset = (row + x) * 4
                if self.ids[row + x]:
                    grey = min(255, int(self.diffuse_value(x, y)))
                    pixels[offset] = pixels[offset + 1] = pixels[offset + 2] = grey
                pixels[offset + 3] = 255
        return pixels

    def normal(self, width: int) -> bytearray:
        scale = GRID // width
        pixels = bytearray(width * width * 4)
        strength = NORMAL_STRENGTH * scale
        last = width - 1
        for y in range(width):
            for x in range(width):
                offset = (y * width + x) * 4
                material = self.materials[self.ids[y * scale * GRID + x * scale]]
                nx = ny = 0.0
                if material["kind"] != SHELL and 0 < x < last and 0 < y < last:
                    gx, gy = x * scale, y * scale
                    nx = -(self.height(gx + scale, gy) - self.height(gx - scale, gy)) * strength
                    ny = (self.height(gx, gy + scale) - self.height(gx, gy - scale)) * strength
                length = math.sqrt(nx * nx + ny * ny + 1.0)
                pixels[offset] = int((nx / length + 1) * 127.5)
                pixels[offset + 1] = int((ny / length + 1) * 127.5)
                pixels[offset + 2] = int((1.0 / length + 1) * 127.5)
                pixels[offset + 3] = int(material["spec"])
        return pixels

    def env_mask(self, width: int) -> bytearray:
        scale = GRID // width
        pixels = bytearray(width * width * 4)
        for y in range(width):
            for x in range(width):
                offset = (y * width + x) * 4
                value = int(self.materials[self.ids[y * scale * GRID + x * scale]]["env"])
                pixels[offset] = pixels[offset + 1] = pixels[offset + 2] = value
                pixels[offset + 3] = 255
        return pixels


def generate(item: dict, table: dict, glyphs: dict, meshes_dir: Path, output_dir: Path) -> None:
    field = build_field(item, glyphs)
    base = Base(item, table[item["name"]], meshes_dir)
    stem = item["output"]

    diffuse = base.diffuse()
    paint_diffuse(diffuse, GRID, field)
    # Nothing reads the diffuse alpha, so DXT1 gives the same colour precision at half the size.
    write_dds(output_dir / f"{stem}_d.dds", GRID, GRID, diffuse, "dxt1")

    normal = base.normal(MASK_SIZE)
    paint_normal(normal, MASK_SIZE, field)
    write_dds(output_dir / f"{stem}_n.dds", MASK_SIZE, MASK_SIZE, normal, "dxt5")

    env_mask = base.env_mask(MASK_SIZE)
    paint_env_mask(env_mask, MASK_SIZE, field)
    write_dds(output_dir / f"{stem}_em.dds", MASK_SIZE, MASK_SIZE, env_mask, "dxt1")
    print(f"{item['name']}: built {stem}_d.dds, {stem}_n.dds, {stem}_em.dds")


def main() -> None:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--dd-meshes", required=True, type=Path, help="DD's meshes/devious/devices folder")
    parser.add_argument("--output-dir", type=Path, default=OUTPUT_DIR)
    parser.add_argument("--preview-dir", type=Path)
    parser.add_argument("--only", choices=["belt", "bra", "collar", "armcuffs", "legcuffs"])
    args = parser.parse_args()

    layout = json.loads(LAYOUT.read_text(encoding="utf-8"))
    table = json.loads(MATERIALS.read_text(encoding="ascii"))["islands"]
    glyphs = json.loads(GLYPHS.read_text(encoding="ascii"))["glyphs"]
    args.output_dir.mkdir(parents=True, exist_ok=True)
    # Build beside the output and move only after everything succeeds, so a failed run cannot
    # leave a mix of old and new textures.
    with tempfile.TemporaryDirectory(dir=args.output_dir.parent) as temporary:
        staged = Path(temporary)
        for item in layout["items"]:
            if args.only is None or item["name"] == args.only:
                generate(item, table, glyphs, args.dd_meshes, staged)
        for path in sorted(staged.iterdir()):
            os.replace(path, args.output_dir / path.name)
            if args.preview_dir is not None and path.name.endswith("_d.dds"):
                args.preview_dir.mkdir(parents=True, exist_ok=True)
                preview = args.preview_dir / f"{path.name.split('_')[0]}_d.png"
                subprocess.run(["magick", str(args.output_dir / path.name), "-alpha", "off", str(preview)], check=True)


if __name__ == "__main__":
    main()
