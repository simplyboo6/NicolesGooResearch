#!/usr/bin/env python3
"""Convert an original steel device texture set to the Goo-Steel latex style.

The existing Goo-Steel belt textures are the style reference. The tool derives the
diffuse/gloss tone maps from that reference and applies them to the target steel device:

- diffuse: flat reference-interior colour plus a tiny amount of reference-interior noise,
  filling the target UV islands with the belt's smooth material; `--diffuse-mode tone` keeps
  the older light-blur + per-channel tone-map mode;
- normal: flatten the target normal RGB toward the reference normal's covered-region mean/sd
  (`--normal-rgb keep` disables this) and flatten the covered-region alpha/gloss to the
  reference normal's near-binary gloss value;
- env/gloss: luminance-based linear map matched to the reference env mean/max, then
  multiplied by --env-scale.

Defaults reproduce the Goo-Steel chastity bra pass: flat diffuse from the belt interior
colour/noise, reference-derived normal alpha, and --env-scale 0.30 (40% + a further 50% darker
than the matched reference).

Requires ImageMagick (`convert`, `identify`). The reference and target inputs can be DDS,
PNG, or any format ImageMagick reads. Outputs are PNG; pass --write-dds to also write the
DXT5/DXT5/DXT1 texture files with the prefix.

Example:
  python3 tools/convert-goo-latex-textures.py \
    --reference-d assets/textures/goobelt/latex_2/belt_latex_d.dds \
    --reference-n assets/textures/goobelt/latex_2/belt_latex_n.dds \
    --reference-em assets/textures/goobelt/latex_2/belt_latex_em.dds \
    --target-d path/to/steel_d.dds \
    --target-n path/to/steel_n.dds \
    --target-em path/to/steel_em.dds \
    --output-dir build/texture-research/device \
    --prefix device_latex --write-dds
"""
from __future__ import annotations

import argparse
import random
import statistics
import subprocess
import tempfile
from pathlib import Path


def run(command: list[str]) -> bytes:
    return subprocess.check_output(command)


def identify_dims(path: Path) -> tuple[int, int]:
    output = run(["identify", "-format", "%w %h", str(path)]).decode().split()
    return int(output[0]), int(output[1])


def read_rgb(path: Path, width: int, height: int, blur: str | None = None, alpha_off: bool = False) -> bytearray:
    command = ["convert", str(path)]
    if alpha_off:
        command.extend(["-alpha", "off"])
    command.extend(["-resize", f"{width}x{height}!"])
    if blur:
        command.extend(["-blur", blur])
    command.extend(["-depth", "8", "rgb:-"])
    return bytearray(run(command))


def read_alpha(path: Path, width: int, height: int) -> bytearray:
    command = [
        "convert",
        str(path),
        "-alpha",
        "extract",
        "-resize",
        f"{width}x{height}!",
        "-depth",
        "8",
        "gray:-",
    ]
    return bytearray(run(command))


def channel_stats(data: bytearray) -> tuple[list[float], list[float]]:
    count = len(data) // 3
    means: list[float] = []
    deviations: list[float] = []
    for channel in range(3):
        values = data[channel::3]
        means.append(sum(values) / count / 255)
        deviations.append(statistics.pstdev([value / 255 for value in values]))
    return means, deviations


def luminance_stats(data: bytearray) -> tuple[float, float, float]:
    values = [
        (0.2126 * data[index] + 0.7152 * data[index + 1] + 0.0722 * data[index + 2]) / 255
        for index in range(0, len(data), 3)
    ]
    return sum(values) / len(values), max(values), statistics.pstdev(values)


def clamp8(value: float) -> int:
    return max(0, min(255, int(round(value))))


def write_raw(path: Path, width: int, height: int, channels: str, data: bytearray) -> None:
    with tempfile.NamedTemporaryFile(suffix=".raw", delete=False) as handle:
        handle.write(data)
        raw_path = Path(handle.name)
    try:
        subprocess.check_call(
            ["convert", "-size", f"{width}x{height}", "-depth", "8", f"{channels}:{raw_path}", str(path)]
        )
    finally:
        raw_path.unlink(missing_ok=True)


def reference_interior_stats(args: argparse.Namespace, width: int, height: int) -> tuple[list[float], list[float]]:
    with tempfile.TemporaryDirectory() as temporary:
        mask_path = Path(temporary) / "interior_mask.png"
        subprocess.check_call(
            [
                "convert",
                str(args.reference_n),
                "-alpha",
                "extract",
                "-resize",
                f"{width}x{height}!",
                "-threshold",
                "50%",
                "-morphology",
                "Erode",
                f"Disk:{args.interior_erode}",
                str(mask_path),
            ]
        )
        mask = bytearray(run(["convert", str(mask_path), "-depth", "8", "gray:-"]))

    reference = read_rgb(args.reference_d, width, height)
    blurred = read_rgb(args.reference_d, width, height, blur=args.noise_blur)
    covered = [index for index, value in enumerate(mask) if value > 0]
    if not covered:
        raise SystemExit("reference interior mask has no pixels")

    means: list[float] = []
    noise: list[float] = []
    for channel in range(3):
        values = [reference[index * 3 + channel] / 255 for index in covered]
        means.append(sum(values) / len(values))
        residual = [
            (reference[index * 3 + channel] - blurred[index * 3 + channel]) / 255
            for index in covered
        ]
        noise.append(statistics.pstdev(residual))
    return means, noise


def convert_diffuse(args: argparse.Namespace, output_dir: Path) -> None:
    target_width, target_height = identify_dims(args.target_d)
    if args.diffuse_mode == "flat":
        means, noise = reference_interior_stats(args, target_width, target_height)
        target_alpha = read_alpha(args.target_n, target_width, target_height)
        rng = random.Random(args.noise_seed)
        output = bytearray()
        for index in range(target_width * target_height):
            if target_alpha[index] > args.normal_threshold:
                for channel in range(3):
                    output.append(clamp8((means[channel] + rng.gauss(0.0, noise[channel])) * 255))
            else:
                output.extend((0, 0, 0))
            output.append(255)
        write_raw(output_dir / f"{args.prefix}_d.png", target_width, target_height, "rgba", output)
        print("diffuse flat interior means:", [round(value, 4) for value in means])
        print("diffuse flat interior noise sd:", [round(value, 4) for value in noise])
        return

    reference = read_rgb(args.reference_d, target_width, target_height)
    target = read_rgb(args.target_d, target_width, target_height, blur=args.diffuse_blur)
    reference_means, reference_deviations = channel_stats(reference)
    target_means, target_deviations = channel_stats(target)

    coefficients: list[tuple[float, float]] = []
    output = bytearray()
    for channel in range(3):
        scale = reference_deviations[channel] / target_deviations[channel]
        offset = reference_means[channel] - scale * target_means[channel]
        coefficients.append((scale, offset))
    for index in range(0, len(target), 3):
        for channel in range(3):
            scale, offset = coefficients[channel]
            output.append(clamp8(target[index + channel] * scale + offset * 255))
        output.append(255)

    write_raw(output_dir / f"{args.prefix}_d.png", target_width, target_height, "rgba", output)
    print("diffuse tone coefficients:")
    for channel, (scale, offset) in enumerate(coefficients):
        print(f"  {channel}: out = {scale:.5f} * in {offset:+.6f}")


def convert_normal(args: argparse.Namespace, output_dir: Path) -> None:
    width = height = args.normal_size
    target_rgb = read_rgb(args.target_n, width, height, alpha_off=True)
    target_alpha = read_alpha(args.target_n, width, height)
    reference_alpha = read_alpha(args.reference_n, width, height)

    if args.normal_alpha is None:
        nonzero = [value for value in reference_alpha if value > 0]
        if not nonzero:
            raise SystemExit("reference normal alpha has no covered pixels")
        normal_alpha = int(round(statistics.median(nonzero)))
    else:
        normal_alpha = args.normal_alpha

    coefficients: list[tuple[float, float]] | None = None
    if args.normal_rgb == "flatten":
        reference_rgb = read_rgb(args.reference_n, width, height, alpha_off=True)
        reference_covered = [index for index, value in enumerate(reference_alpha) if value > 0]
        target_covered = [
            index for index, value in enumerate(target_alpha) if value > args.normal_threshold
        ]
        if not reference_covered or not target_covered:
            raise SystemExit("reference or target normal has no covered pixels")

        coefficients = []
        for channel in range(3):
            reference_values = [reference_rgb[index * 3 + channel] / 255 for index in reference_covered]
            target_values = [target_rgb[index * 3 + channel] / 255 for index in target_covered]
            reference_mean = sum(reference_values) / len(reference_values)
            reference_sd = statistics.pstdev(reference_values)
            target_mean = sum(target_values) / len(target_values)
            target_sd = statistics.pstdev(target_values)
            if target_sd == 0:
                scale = 1.0
                offset = 0.0
            else:
                scale = reference_sd / target_sd
                offset = reference_mean - scale * target_mean
            coefficients.append((scale, offset))

    output = bytearray()
    for index in range(0, len(target_rgb), 3):
        pixel = index // 3
        covered = target_alpha[pixel] > args.normal_threshold
        if covered and coefficients is not None:
            for channel, (scale, offset) in enumerate(coefficients):
                output.append(clamp8((target_rgb[index + channel] / 255 * scale + offset) * 255))
        else:
            output.extend(target_rgb[index : index + 3])
        output.append(normal_alpha if covered else 0)

    write_raw(output_dir / f"{args.prefix}_n.png", width, height, "rgba", output)
    print(f"normal alpha: {normal_alpha}/255 on covered pixels, 0 on background")
    if coefficients is not None:
        print("normal RGB flatten coefficients:")
        for channel, (scale, offset) in enumerate(coefficients):
            print(f"  {channel}: out = {scale:.5f} * in {offset:+.6f}")


def convert_env(args: argparse.Namespace, output_dir: Path) -> None:
    width = height = args.env_size
    reference = read_rgb(args.reference_em, width, height)
    target = read_rgb(args.target_em, width, height)
    reference_mean, reference_max, _ = luminance_stats(reference)
    target_mean, target_max, _ = luminance_stats(target)
    if target_max == target_mean:
        raise SystemExit("target env has no luminance range")
    scale = (reference_max - reference_mean) / (target_max - target_mean)
    offset = reference_mean - scale * target_mean

    output = bytearray()
    for index in range(0, len(target), 3):
        luminance = (0.2126 * target[index] + 0.7152 * target[index + 1] + 0.0722 * target[index + 2]) / 255
        value = clamp8((luminance * scale + offset) * args.env_scale * 255)
        output.extend((value, value, value, 255))

    write_raw(output_dir / f"{args.prefix}_em.png", width, height, "rgba", output)
    print(f"env map: out = ({scale:.5f} * in {offset:+.6f}) * {args.env_scale:.3f}")


def write_dds(args: argparse.Namespace, output_dir: Path) -> None:
    diffuse_png = output_dir / f"{args.prefix}_d.png"
    normal_png = output_dir / f"{args.prefix}_n.png"
    env_png = output_dir / f"{args.prefix}_em.png"
    subprocess.check_call(
        ["convert", str(diffuse_png), "-define", "dds:compression=dxt5", "-define", "dds:mipmaps=12", str(output_dir / f"{args.prefix}_d.dds")]
    )
    with tempfile.TemporaryDirectory() as temporary:
        temporary_path = Path(temporary)
        rgb_path = temporary_path / "normal_rgb.png"
        alpha_path = temporary_path / "normal_alpha.png"
        subprocess.check_call(["convert", str(normal_png), "-alpha", "off", "-define", "png:color-type=2", str(rgb_path)])
        subprocess.check_call(["convert", str(normal_png), "-alpha", "extract", str(alpha_path)])
        subprocess.check_call(
            [
                "convert",
                str(rgb_path),
                str(alpha_path),
                "-compose",
                "CopyOpacity",
                "-composite",
                "-define",
                "dds:compression=dxt5",
                "-define",
                "dds:mipmaps=12",
                str(output_dir / f"{args.prefix}_n.dds"),
            ]
        )
    subprocess.check_call(
        ["convert", str(env_png), "-define", "dds:compression=dxt1", "-define", "dds:mipmaps=11", str(output_dir / f"{args.prefix}_em.dds")]
    )
    print(f"wrote DDS: {args.prefix}_d.dds, {args.prefix}_n.dds, {args.prefix}_em.dds")


def parse_args() -> argparse.Namespace:
    parser = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    parser.add_argument("--reference-d", required=True, type=Path, help="existing Goo-Steel belt diffuse")
    parser.add_argument("--reference-n", required=True, type=Path, help="existing Goo-Steel belt normal")
    parser.add_argument("--reference-em", required=True, type=Path, help="existing Goo-Steel belt env mask")
    parser.add_argument("--target-d", required=True, type=Path, help="target steel device diffuse")
    parser.add_argument("--target-n", required=True, type=Path, help="target steel device normal")
    parser.add_argument("--target-em", required=True, type=Path, help="target steel device env mask")
    parser.add_argument("--output-dir", required=True, type=Path)
    parser.add_argument("--prefix", default="target_goo", help="output filename prefix (default: target_goo)")
    parser.add_argument("--diffuse-mode", choices=("flat", "tone"), default="flat", help="flat: uniform reference colour + noise; tone: tone-map the target diffuse (default: flat)")
    parser.add_argument("--diffuse-blur", default="0x2", help="ImageMagick blur applied before the diffuse tone map in tone mode (default: 0x2)")
    parser.add_argument("--noise-blur", default="0x8", help="blur used to measure the reference interior noise (default: 0x8)")
    parser.add_argument("--interior-erode", default=8, type=int, help="pixels to erode the reference interior mask (default: 8)")
    parser.add_argument("--noise-seed", default=0, type=int, help="seed for the flat diffuse noise (default: 0)")
    parser.add_argument("--normal-size", default=2048, type=int, help="normal output size (default: 2048)")
    parser.add_argument("--env-size", default=1024, type=int, help="env output size (default: 1024)")
    parser.add_argument("--normal-rgb", choices=("flatten", "keep"), default="flatten", help="flatten: match the reference normal RGB covered-region mean/sd; keep: keep target RGB (default: flatten)")
    parser.add_argument("--normal-alpha", default=None, type=int, help="covered alpha value 0-255; default: reference nonzero median")
    parser.add_argument("--normal-threshold", default=0, type=int, help="target alpha above this is covered (default: 0)")
    parser.add_argument("--env-scale", default=0.30, type=float, help="final env multiplier (default: 0.30)")
    parser.add_argument("--write-dds", action="store_true", help="also write DXT5/DXT5/DXT1 DDS files")
    args = parser.parse_args()
    if args.normal_alpha is not None and not 0 <= args.normal_alpha <= 255:
        parser.error("--normal-alpha must be between 0 and 255")
    if not 0 <= args.normal_threshold <= 255:
        parser.error("--normal-threshold must be between 0 and 255")
    if args.env_scale < 0:
        parser.error("--env-scale must be non-negative")
    return args


def main() -> None:
    args = parse_args()
    args.output_dir.mkdir(parents=True, exist_ok=True)
    convert_diffuse(args, args.output_dir)
    convert_normal(args, args.output_dir)
    convert_env(args, args.output_dir)
    if args.write_dds:
        write_dds(args, args.output_dir)


if __name__ == "__main__":
    main()
