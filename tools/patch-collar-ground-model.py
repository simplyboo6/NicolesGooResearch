#!/usr/bin/env python3
import argparse
from pathlib import Path

REPLACEMENTS = {
    r"textures\devious\devices\cuffsPadded_d.dds": r"textures\goobelt\warded1\collar_ward_d.dds",
    r"textures\devious\devices\cuffsPadded_n.dds": r"textures\goobelt\warded1\collar_ward_n.dds",
    r"textures\devious\cubemaps\zad_shinydull_e.dds": r"textures\goobelt\latex_2\zad_chitin_e_001.dds",
    r"textures\devious\devices\cuffsPadded_em.dds": r"textures\goobelt\warded1\collar_ward_em.dds",
}


def main() -> None:
    parser = argparse.ArgumentParser()
    parser.add_argument("--source", required=True, type=Path)
    parser.add_argument("--output", required=True, type=Path)
    args = parser.parse_args()

    data = args.source.read_bytes()
    for old, new in REPLACEMENTS.items():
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
