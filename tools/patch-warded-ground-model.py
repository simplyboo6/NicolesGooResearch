#!/usr/bin/env python3
"""Repoint a Goo-Steel belt/bra ground mesh at the Warded rune textures (equal-length paths only)."""
import argparse
from pathlib import Path

REPLACEMENTS = {
    "belt": {
        r"textures\goobelt\latex_2\belt_latex_d.dds": r"textures\goobelt\warded1\belt_wards_d.dds",
        r"textures\goobelt\latex_2\belt_latex_n.dds": r"textures\goobelt\warded1\belt_wards_n.dds",
        r"textures\goobelt\latex_2\belt_latex_em.dds": r"textures\goobelt\warded1\belt_wards_em.dds",
    },
    "bra": {
        r"textures\goobelt\latex_2\bra_latex_d.dds": r"textures\goobelt\warded1\bra_wards_d.dds",
        r"textures\goobelt\latex_2\bra_latex_n.dds": r"textures\goobelt\warded1\bra_wards_n.dds",
        r"textures\goobelt\latex_2\bra_latex_em.dds": r"textures\goobelt\warded1\bra_wards_em.dds",
    },
}


def main() -> None:
    parser = argparse.ArgumentParser()
    parser.add_argument("--kind", required=True, choices=sorted(REPLACEMENTS))
    parser.add_argument("--source", required=True, type=Path)
    parser.add_argument("--output", required=True, type=Path)
    args = parser.parse_args()

    data = args.source.read_bytes()
    for old, new in REPLACEMENTS[args.kind].items():
        old_bytes = old.encode("ascii")
        new_bytes = new.encode("ascii")
        if len(old_bytes) != len(new_bytes):
            raise SystemExit(f"length mismatch: {old!r} -> {new!r}")
        if old_bytes not in data:
            raise SystemExit(f"texture path not found: {old}")
        data = data.replace(old_bytes, new_bytes)

    args.output.parent.mkdir(parents=True, exist_ok=True)
    args.output.write_bytes(data)


if __name__ == "__main__":
    main()
