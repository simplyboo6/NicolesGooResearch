#!/usr/bin/env python3
"""Extract letter outlines for one font in Skyrim's Interface BSA to JSON.

The Warded runes use the game's own script rather than shapes redrawn from memory. Run against the
player's own copy of "Skyrim - Interface.bsa", which stores interface/fonts_en.swf uncompressed.

Usage: tools/textures/extract-skyrim-font-glyphs.py --bsa <Skyrim - Interface.bsa> --font Daedric --output <out.json>
       tools/textures/extract-skyrim-font-glyphs.py --bsa <Skyrim - Interface.bsa> --list
"""
import argparse
import json
import struct
import zlib
from pathlib import Path

SWF_PATH = "fonts_en.swf"
FONT_TAG = 75  # DefineFont3.
# DefineFont3 coordinates are 20 units per pixel on a 1024 pixel em square.
EM_UNITS = 1024 * 20
CURVE_STEPS = 5
LETTERS = "ABCDEFGHIJKLMNOPQRSTUVWXYZ"


def read_bsa_file(path: Path, wanted: str) -> bytes:
    with path.open("rb") as bsa:
        magic, version, folder_offset, flags, folder_count, file_count, _names, name_bytes, _types = struct.unpack(
            "<4sIIIIIIII", bsa.read(36)
        )
        if magic != b"BSA\0" or version != 105:
            raise SystemExit(f"expected a Skyrim SE BSA (version 105): {path}")
        if flags & 0x4:
            raise SystemExit("compressed BSAs are not supported; fonts_en.swf ships uncompressed")
        bsa.seek(folder_offset)
        counts = [struct.unpack("<QIIQ", bsa.read(24))[1] for _ in range(folder_count)]
        entries = []
        for count in counts:
            bsa.read(bsa.read(1)[0])
            for _ in range(count):
                _hash, size, offset = struct.unpack("<QII", bsa.read(16))
                entries.append((size & 0x3FFFFFFF, offset))
        names = bsa.read(name_bytes).split(b"\0")
        for (size, offset), name in zip(entries, names):
            if name.decode("latin1").lower() == wanted:
                bsa.seek(offset)
                return bsa.read(size)
    raise SystemExit(f"{wanted} not found in {path}")


class Bits:
    """SWF big-endian bit reader."""

    def __init__(self, data: bytes, offset: int) -> None:
        self.data = data
        self.position = offset * 8

    def unsigned(self, count: int) -> int:
        value = 0
        for _ in range(count):
            byte = self.data[self.position >> 3]
            value = (value << 1) | ((byte >> (7 - (self.position & 7))) & 1)
            self.position += 1
        return value

    def signed(self, count: int) -> int:
        value = self.unsigned(count)
        return value - (1 << count) if count and value >> (count - 1) else value


def swf_body(data: bytes) -> bytes:
    # Scaleform uses GFX/CFX in place of the usual FWS/CWS signature.
    if data[:3] in (b"CWS", b"CFX"):
        return zlib.decompress(data[8:])
    if data[:3] in (b"FWS", b"GFX"):
        return data[8:]
    raise SystemExit(f"unknown SWF signature {data[:3]!r}")


def font_tags(body: bytes) -> list[bytes]:
    rect_bits = body[0] >> 3
    offset = (5 + rect_bits * 4 + 7) // 8 + 4
    fonts = []
    while offset < len(body):
        header = struct.unpack_from("<H", body, offset)[0]
        offset += 2
        code, length = header >> 6, header & 0x3F
        if length == 0x3F:
            length = struct.unpack_from("<I", body, offset)[0]
            offset += 4
        if code == FONT_TAG:
            fonts.append(body[offset : offset + length])
        if code == 0:
            break
        offset += length
    return fonts


def font_name(tag: bytes) -> str:
    return tag[5 : 5 + tag[4]].decode("latin1").rstrip("\0")


def read_shape(tag: bytes, offset: int) -> list[list[list[float]]]:
    bits = Bits(tag, offset)
    fill_bits = bits.unsigned(4)
    line_bits = bits.unsigned(4)
    contours: list[list[list[float]]] = []
    x = y = 0
    current: list[list[float]] | None = None
    while True:
        if bits.unsigned(1) == 0:
            flags = bits.unsigned(5)
            if flags == 0:
                break
            if flags & 1:
                size = bits.unsigned(5)
                x, y = bits.signed(size), bits.signed(size)
                current = [[x, y]]
                contours.append(current)
            if flags & 2:
                bits.unsigned(fill_bits)
            if flags & 4:
                bits.unsigned(fill_bits)
            if flags & 8:
                bits.unsigned(line_bits)
            if flags & 16:
                raise SystemExit("glyph shapes should not define new styles")
        elif bits.unsigned(1) == 1:
            size = bits.unsigned(4) + 2
            if bits.unsigned(1):
                dx, dy = bits.signed(size), bits.signed(size)
            elif bits.unsigned(1):
                dx, dy = 0, bits.signed(size)
            else:
                dx, dy = bits.signed(size), 0
            x, y = x + dx, y + dy
            current.append([x, y])
        else:
            size = bits.unsigned(4) + 2
            cx, cy = x + bits.signed(size), y + bits.signed(size)
            ax, ay = cx + bits.signed(size), cy + bits.signed(size)
            for step in range(1, CURVE_STEPS + 1):
                t = step / CURVE_STEPS
                current.append(
                    [
                        (1 - t) ** 2 * x + 2 * t * (1 - t) * cx + t * t * ax,
                        (1 - t) ** 2 * y + 2 * t * (1 - t) * cy + t * t * ay,
                    ]
                )
            x, y = ax, ay
    return contours


def read_glyphs(tag: bytes) -> dict[str, list]:
    flags = tag[2]
    wide_offsets, wide_codes = bool(flags & 0x08), bool(flags & 0x04)
    offset = 5 + tag[4]
    glyph_count = struct.unpack_from("<H", tag, offset)[0]
    offset += 2
    table = offset
    size = 4 if wide_offsets else 2
    fmt = "<I" if wide_offsets else "<H"
    offsets = [struct.unpack_from(fmt, tag, table + i * size)[0] for i in range(glyph_count + 1)]
    code_table = table + offsets[glyph_count]
    glyphs = {}
    for index in range(glyph_count):
        if wide_codes:
            code = struct.unpack_from("<H", tag, code_table + index * 2)[0]
        else:
            code = tag[code_table + index]
        glyphs[chr(code)] = read_shape(tag, table + offsets[index])
    return glyphs


def normalise(contours: list[list[list[float]]]) -> dict:
    """Scale a letter so its height is 1, X is centered, and Y runs up from baseline 0."""
    xs = [point[0] for contour in contours for point in contour]
    ys = [point[1] for contour in contours for point in contour]
    height = max(ys) - min(ys)
    centre = (max(xs) + min(xs)) / 2
    bottom = max(ys)
    scaled = [
        [[round((px - centre) / height, 4), round((bottom - py) / height, 4)] for px, py in contour]
        for contour in contours
    ]
    return {"width": round((max(xs) - min(xs)) / height, 4), "contours": scaled}


def main() -> None:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--bsa", required=True, type=Path)
    parser.add_argument("--font")
    parser.add_argument("--output", type=Path)
    parser.add_argument("--list", action="store_true")
    args = parser.parse_args()

    tags = font_tags(swf_body(read_bsa_file(args.bsa, SWF_PATH)))
    if args.list:
        for tag in tags:
            print(font_name(tag))
        return
    if not args.font or not args.output:
        raise SystemExit("--font and --output are required without --list")
    tag = next((candidate for candidate in tags if font_name(candidate) == args.font), None)
    if tag is None:
        raise SystemExit(f"font {args.font!r} not found")
    glyphs = read_glyphs(tag)
    output = {}
    for letter in LETTERS:
        contours = glyphs.get(letter) or glyphs.get(letter.lower())
        if not contours:
            raise SystemExit(f"font {args.font!r} has no outline for {letter}")
        output[letter] = normalise(contours)
    args.output.write_text(json.dumps({"font": args.font, "glyphs": output}) + "\n", encoding="ascii")
    print(f"wrote {len(output)} letters to {args.output}")


if __name__ == "__main__":
    main()
