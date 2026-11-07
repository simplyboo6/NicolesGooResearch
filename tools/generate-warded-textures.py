#!/usr/bin/env python3
"""Generate the Warded set's engraved rune textures from the Lustrous Black sources.

The engravings spell words in the game's own Daedric letters, using the outlines that
tools/extract-skyrim-font-glyphs.py saved to tools/daedric-glyphs.json. The script is deterministic:
the same layout and sources give the same pixels before DDS compression.

Usage: tools/generate-warded-textures.py [--output-dir <dir>] [--preview-dir <dir>] [--only belt|bra|collar]
Requires ImageMagick 7 (`magick`) for DDS reading and writing.
"""
import argparse
import array
import json
import math
import subprocess
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
LAYOUT = ROOT / "tools" / "warded-rune-layout.json"
GLYPHS = ROOT / "tools" / "daedric-glyphs.json"
OUTPUT_DIR = ROOT / "assets" / "textures" / "goobelt" / "warded1"

# All layout coordinates and distances use this grid, whatever the source texture's size.
GRID = 2048
FAR = 1e9

# How deep the fire gradient runs in from a letter's edge, as a fraction of letter height, and the
# half width of the guide rails.
DEPTH_RATIO = 0.06
RAIL_HALF_WIDTH = 2.5
# How far the scorched halo extends beyond a stroke edge, in gradient depths.
HALO = 1.9

# Fire gradient from the stroke centre to its edge.
FIRE_STOPS = [(0.0, (255, 196, 84)), (0.5, (255, 112, 20)), (1.0, (168, 32, 0))]
HALO_COLOUR = (64, 14, 0)


def read_rgba(path: Path) -> tuple[int, int, bytearray]:
    identify = subprocess.run(
        ["magick", "identify", "-format", "%w %h\n", f"{path}[0]"], check=True, capture_output=True, text=True
    )
    width, height = (int(value) for value in identify.stdout.split()[:2])
    raw = subprocess.run(
        ["magick", f"{path}[0]", "-depth", "8", "rgba:-"], check=True, capture_output=True
    ).stdout
    if len(raw) != width * height * 4:
        raise SystemExit(f"unexpected pixel data size for {path}")
    return width, height, bytearray(raw)


def write_dds(path: Path, width: int, height: int, pixels: bytes, compression: str) -> None:
    path.parent.mkdir(parents=True, exist_ok=True)
    subprocess.run(
        [
            "magick", "-size", f"{width}x{height}", "-depth", "8", "rgba:-",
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


def generate(item: dict, glyphs: dict, output_dir: Path, preview_dir: Path | None) -> None:
    field = build_field(item, glyphs)
    sources = item["sources"]
    stem = item["output"]

    width, height, diffuse = read_rgba(ROOT / sources["diffuse"])
    paint_diffuse(diffuse, width, field)
    write_dds(output_dir / f"{stem}_d.dds", width, height, diffuse, "dxt5")

    width, height, normal = read_rgba(ROOT / sources["normal"])
    paint_normal(normal, width, field)
    write_dds(output_dir / f"{stem}_n.dds", width, height, normal, "dxt5")

    width, height, env_mask = read_rgba(ROOT / sources["envMask"])
    paint_env_mask(env_mask, width, field)
    write_dds(output_dir / f"{stem}_em.dds", width, height, env_mask, "dxt1")

    if preview_dir is not None:
        preview_dir.mkdir(parents=True, exist_ok=True)
        subprocess.run(
            ["magick", str(output_dir / f"{stem}_d.dds"), "-alpha", "off", str(preview_dir / f"{item['name']}_d.png")],
            check=True,
        )
    print(f"{item['name']}: wrote {stem}_d.dds, {stem}_n.dds, {stem}_em.dds")


def main() -> None:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--output-dir", type=Path, default=OUTPUT_DIR)
    parser.add_argument("--preview-dir", type=Path)
    parser.add_argument("--only", choices=["belt", "bra", "collar"])
    args = parser.parse_args()

    layout = json.loads(LAYOUT.read_text(encoding="utf-8"))
    glyphs = json.loads(GLYPHS.read_text(encoding="ascii"))["glyphs"]
    for item in layout["items"]:
        if args.only is None or item["name"] == args.only:
            generate(item, glyphs, args.output_dir, args.preview_dir)


if __name__ == "__main__":
    main()
