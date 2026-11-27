#!/usr/bin/env python3
"""Generates the committed voice lines (.fuz) from tools/voice/lines.json.

Subcommands: lines (default), design, check, pack-manifest. Every line is voiced from the anchor of its mood (nicole-moods.tsv). See tools/voice/README.md.

`check` must stay importable and runnable without torch, numpy or soundfile, so the heavy imports are local to the
functions that need them.
"""
from __future__ import annotations

import argparse
import copy
import hashlib
import html
import json
import os
import random
import shutil
import struct
import subprocess
import sys
import tempfile
import time
import wave
from pathlib import Path
from typing import Any

ROOT = Path(__file__).resolve().parent.parent.parent
VOICE_DIR = ROOT / "tools" / "voice"
DEFAULT_LINES = VOICE_DIR / "lines.json"
DEFAULT_STATE = VOICE_DIR / "state.json"
DEFAULT_SEEDS = VOICE_DIR / "seeds.json"
DEFAULT_ASSETS = ROOT / "assets" / "sound" / "voice"
# Nicole's lines for other mods' dialogue (tools/voice/external-lines.tsv); one pack folder per FOMOD choice.
DEFAULT_EXTERNAL = VOICE_DIR / "external-lines.tsv"
DEFAULT_EXTERNAL_STATE = VOICE_DIR / "external-state.json"
DEFAULT_PACKS = ROOT / "assets" / "voice-packs"
# Plugin whose INFOs the lines belong to -> pack folder. Keep in sync with PACKS in tools/build-package.sh.
PACKS = {
    "UnforgivingDevices.esp": "unforgiving-devices",
    "Devious Lore.esp": "devious-lore",
    "SexLab Romance.esp": "sexlab-romance",
    "nwsFollowerFramework.esp": "nff",
}
EXTERNAL_COLUMNS = [
    "plugin", "voice_path", "info_formkey", "response_no", "chain_id", "mood", "text", "tts_text", "source_of_audio", "notes",
]
# Problem kinds that are reported but do not fail `check`.
WARNING_KINDS = {"failedGuards"}
# What marks a line as gagged noise (see is_gagged).
GAGGED_INFO_PREFIX = "GooBelt_NicoleGagged"
GAGGED_NOTE = "gagged noise"
DEFAULT_BUILD = ROOT / "build" / "voice"
DEFAULT_WINEPREFIX = Path.home() / ".wine-goobelt-voice"

# Free VRAM needed before a model is loaded (the GPU is shared with the game), and how long to wait for it.
MIN_FREE_VRAM_MIB = 6144
VRAM_POLL_SECONDS = 60
VRAM_WAIT_LIMIT_SECONDS = 30 * 60
# Needed by the Fuz layout: "FUZE", this version (taken from a vanilla file), the lip size, lip, then the xWMA.
FUZ_MAGIC = b"FUZE"
FUZ_VERSION = 1
# Both Bethesda tools are slow to start under a fresh wine prefix.
WINE_TIMEOUT_SECONDS = 300
LIST_CAP = 20


def sha256_bytes(data: bytes) -> str:
    return hashlib.sha256(data).hexdigest()


def sha256_file(path: Path) -> str:
    digest = hashlib.sha256()
    with path.open("rb") as handle:
        for block in iter(lambda: handle.read(1 << 20), b""):
            digest.update(block)
    return digest.hexdigest()


def read_json(path: Path, default: Any = None) -> Any:
    if not path.exists():
        if default is not None:
            return default
        raise SystemExit(f"error: {path} not found")
    return json.loads(path.read_text(encoding="utf-8"))


def write_text_atomic(path: Path, text: str) -> None:
    path.parent.mkdir(parents=True, exist_ok=True)
    tmp = path.with_name(path.name + ".tmp")
    tmp.write_text(text, encoding="utf-8", newline="\n")
    os.replace(tmp, path)


def write_bytes_atomic(path: Path, data: bytes) -> None:
    path.parent.mkdir(parents=True, exist_ok=True)
    tmp = path.with_name(path.name + ".tmp")
    tmp.write_bytes(data)
    os.replace(tmp, path)


def dump_json(payload: Any) -> str:
    return json.dumps(payload, indent=2, sort_keys=True, ensure_ascii=False) + "\n"


class Context:
    """Resolved paths for one run; the overrides let the pipeline be exercised against scratch directories."""

    def __init__(self, args: argparse.Namespace) -> None:
        self.lines_path = Path(args.lines_file or DEFAULT_LINES)
        self.state_path = Path(args.state_file or DEFAULT_STATE)
        self.seeds_path = Path(args.seeds_file or DEFAULT_SEEDS)
        self.assets_root = Path(args.assets_dir or DEFAULT_ASSETS)
        self.build_dir = Path(args.build_dir or DEFAULT_BUILD)
        self.external_path = Path(getattr(args, "external_file", None) or DEFAULT_EXTERNAL)
        self.external_state_path = Path(getattr(args, "external_state_file", None) or DEFAULT_EXTERNAL_STATE)
        self.packs_root = Path(getattr(args, "packs_dir", None) or DEFAULT_PACKS)
        manifest = read_json(self.lines_path)
        self.plugin: str = manifest["plugin"]
        self.lines: list[dict[str, Any]] = manifest["lines"]
        self.is_external = False
        self.label = "voice"
        self.page_name = "index.html"

    def external_context(self) -> "Context":
        """The same run settings over the external lines (their own state file and listening page)."""
        other = copy.copy(self)
        other.lines = load_external_lines(self.external_path, self.packs_root)
        other.state_path = self.external_state_path
        other.is_external = True
        other.label = "external voice"
        other.page_name = "external.html"
        return other

    def fuz_path(self, line: dict[str, Any]) -> Path:
        if "path" in line:
            return line["path"]
        return self.voice_dir(line) / line["file"]

    def voice_dir(self, line: dict[str, Any]) -> Path:
        if "path" in line:
            return line["path"].parent
        # A line for an INFO of another plugin (the wedding vow, Skyrim.esm's) names that plugin; every other line is under ours.
        return self.assets_root / (line.get("plugin") or self.plugin) / line["voiceType"]

    def voice_dirs(self) -> list[Path]:
        return sorted({self.voice_dir(line) for line in self.lines})


def load_external_lines(path: Path, packs_root: Path) -> list[dict[str, Any]]:
    """Reads external-lines.tsv into line dicts. `file` is the full voice path (unique across plugins); `copyOf` names
    the recording a duplicate copies; the spoken text is tts_text (the response text without stage directions)."""
    if not path.is_file():
        raise SystemExit(f"error: {path} not found")
    rows = path.read_text(encoding="utf-8").splitlines()
    if rows[0].split("\t") != EXTERNAL_COLUMNS:
        raise SystemExit(f"error: {path} must start with the header {'<TAB>'.join(EXTERNAL_COLUMNS)}")
    lines = []
    for number, raw in enumerate(rows[1:], start=2):
        if not raw:
            continue
        cells = raw.split("\t")
        if len(cells) != len(EXTERNAL_COLUMNS):
            raise SystemExit(f"error: {path}:{number} has {len(cells)} columns, expected {len(EXTERNAL_COLUMNS)}")
        row = dict(zip(EXTERNAL_COLUMNS, cells))
        parts = row["voice_path"].split("/")
        if len(parts) != 5 or parts[:2] != ["Sound", "Voice"] or row["plugin"] not in PACKS:
            raise SystemExit(f"error: {path}:{number} has an unexpected voice_path or plugin")
        lines.append(
            {
                "file": row["voice_path"],
                "voice": "nicole",
                "voiceType": parts[3],
                "plugin": row["plugin"],
                "mood": row["mood"],
                "text": row["tts_text"],
                "textSha256": sha256_bytes(row["tts_text"].encode("utf-8")),
                "info": row["info_formkey"],
                "chain": row["chain_id"],
                "copyOf": row["source_of_audio"] or None,
                "notes": row["notes"],
                "external": True,
                # Lowercase sound/voice like assets/sound; the pack's `sound` folder is staged as the archive's Sound.
                "path": packs_root / PACKS[row["plugin"]] / "sound" / "voice" / parts[2] / parts[3] / parts[4],
            }
        )
    return lines


def external_rule_problems(lines: list[dict[str, Any]], moods: dict[str, Any]) -> list[str]:
    """The mood rules of external-lines.tsv (also checked by the records verifier): one mood per INFO and per
    InvisibleContinue chain, copies matching their source's mood and text, and moods defined in nicole.json."""
    problems = []
    by_file = {line["file"]: line for line in lines}
    for key in ("info", "chain"):
        groups: dict[str, set[str]] = {}
        for line in lines:
            if line[key]:
                groups.setdefault(line[key], set()).add(line["mood"])
        problems.extend(f"{key} {name} has more than one mood: {sorted(found)}" for name, found in groups.items() if len(found) > 1)
    for line in lines:
        if line["mood"] not in moods:
            problems.append(f"{line['file']}: mood {line['mood']} is not defined in nicole.json")
        source = by_file.get(line["copyOf"]) if line["copyOf"] else None
        if line["copyOf"] and (
            source is None
            or source["copyOf"]
            or source["plugin"] != line["plugin"]
            or source["mood"] != line["mood"]
            or source["text"] != line["text"]
        ):
            problems.append(f"{line['file']}: copy of {line['copyOf']} needs a recording in the same pack with the same mood and text")
    return problems


def wav_name(line: dict[str, Any]) -> str:
    return line["file"].replace("/", "__") + ".wav"


def is_gagged(line: dict[str, Any]) -> bool:
    """Nicole's own gagged INFOs (by EditorID prefix) and the external rows noted as gagged noise."""
    return str(line.get("infoEditorId", "")).startswith(GAGGED_INFO_PREFIX) or GAGGED_NOTE in line.get("notes", "")


def target_gain(line: dict[str, Any], out_cfg: dict[str, Any]) -> float:
    """Linear amplitude factor applied after normalization; gagged noise plays quieter than speech."""
    return float(out_cfg.get("gaggedGain", 1.0)) if is_gagged(line) else 1.0


def load_state(ctx: Context) -> dict[str, Any]:
    return read_json(ctx.state_path, default={"lines": {}})


def orphan_files(ctx: Context) -> list[Path]:
    wanted = {ctx.fuz_path(line) for line in ctx.lines}
    return sorted(p for directory in ctx.voice_dirs() if directory.is_dir() for p in directory.glob("*.fuz") if p not in wanted)


def state_orphans(ctx: Context, state: dict[str, Any]) -> list[str]:
    wanted = {line["file"] for line in ctx.lines}
    return sorted(name for name in state.get("lines", {}) if name not in wanted)


def file_label(ctx: Context, path: Path) -> str:
    return str(path.relative_to(ctx.packs_root)) if ctx.is_external else path.name


def check_problems(ctx: Context, state: dict[str, Any]) -> dict[str, list[str]]:
    """Mirrors the records verifier's audio consistency check (VoiceVerifier.VerifyAudio): missing, stale (text, mood,
    mood anchor, base revision, fuz hash), bad header, orphan, and guard failures. Needs no GPU and no torch.

    External lines add `rules` (the mood rules) and the warning `failedGuards`: a recording that failed every attempt
    has no file (it would be a bad take), so it is reported, not a gate failure. Copies follow their source."""
    problems: dict[str, list[str]] = {
        "missing": [], "stale": [], "orphan": [], "badHeader": [], "guards": [], "rules": [], "failedGuards": [],
    }
    entries = state.get("lines", {})
    configs = {
        voice: read_json(VOICE_DIR / "voices" / f"{voice}.json")
        for voice in sorted({line["voice"] for line in ctx.lines})
    }
    moods = {voice: cfg.get("moods", {}) for voice, cfg in configs.items()}
    if ctx.is_external:
        problems["rules"] = external_rule_problems(ctx.lines, moods.get("nicole", {}))
    for line in ctx.lines:
        name = line["file"]
        path = ctx.fuz_path(line)
        entry = entries.get(name)
        if line.get("copyOf"):
            source_entry = entries.get(line["copyOf"])
            if source_entry is not None and source_entry.get("failed"):
                problems["failedGuards"].append(f"{name} (copy of a recording that failed its guards)")
                if path.is_file():
                    problems["stale"].append(name)
            elif not path.is_file() or entry is None:
                problems["missing"].append(name)
            elif (
                source_entry is None
                or entry["textSha256"] != line["textSha256"]
                or entry.get("mood") != line["mood"]
                or entry.get("sourceFuzSha256") != source_entry.get("fuzSha256")
                or entry["fuzSha256"] != sha256_file(path)
            ):
                problems["stale"].append(name)
            if path.is_file():
                with path.open("rb") as handle:
                    if handle.read(4) != FUZ_MAGIC:
                        problems["badHeader"].append(name)
            continue
        failed = bool(entry and entry.get("failed"))
        if entry is None or (not path.is_file() and not failed):
            problems["missing"].append(name)
            continue
        mood = moods[line["voice"]].get(line.get("mood", ""))
        if (
            entry["textSha256"] != line["textSha256"]
            or entry.get("mood") != line.get("mood")
            or mood is None
            or entry.get("anchorSha256") != mood.get("anchorSha256")
            or entry.get("baseRevision") != configs[line["voice"]]["clone"]["revision"]
            or (not failed and entry["fuzSha256"] != sha256_file(path))
            or entry.get("gain", 1.0) != target_gain(line, configs[line["voice"]]["output"])
        ):
            problems["stale"].append(name)
        if failed:
            problems["failedGuards"].append(name)
            continue
        if "guardsOk" not in entry:
            problems["guards"].append(f"{name}: no guardsOk in state.json (regenerate or backfill)")
        elif not entry["guardsOk"] and not entry.get("accepted", False):
            problems["guards"].append(f"{name} failed its pitch/speaker guards: reroll it or accept it")
        with path.open("rb") as handle:
            if handle.read(4) != FUZ_MAGIC:
                problems["badHeader"].append(name)
    problems["orphan"] = sorted(
        {*(file_label(ctx, path) for path in orphan_files(ctx)), *state_orphans(ctx, state)}
    )
    return problems


def command_check(ctx: Context, _args: argparse.Namespace) -> int:
    failed = False
    for current in (ctx, ctx.external_context()):
        problems = check_problems(current, load_state(current))
        for kind, names in problems.items():
            if not names:
                continue
            failed = failed or kind not in WARNING_KINDS
            level = "warning" if kind in WARNING_KINDS else "problem"
            extra = f" (+{len(names) - LIST_CAP} more)" if len(names) > LIST_CAP else ""
            print(f"{current.label} {kind} ({level}): {len(names)}{extra}")
            for name in names[:LIST_CAP]:
                print(f"  {name}")
        warned = len(problems["failedGuards"])
        print(f"{current.label}: {len(current.lines)} lines" + (f", {warned} not shipped (failed guards or copy of one)" if warned else ""))
    if failed:
        print("Run tools/generate-voice.sh to regenerate (orphans need --prune).")
        return 1
    print("OK: voice lines are present and current")
    return 0


def command_accept(ctx: Context, args: argparse.Namespace) -> int:
    """Ships external takes that failed their guards and were listened to: encodes each kept wav into its .fuz."""
    if not args.only:
        raise SystemExit("error: accept needs --only FILE (the line's full voice path, repeatable)")
    external = ctx.external_context()
    by_file = {line["file"]: line for line in external.lines}
    state = load_state(external)
    wavs: dict[str, tuple[bytes, float]] = {}
    # Validate every file before writing anything.
    for name in args.only:
        line = by_file.get(name)
        if line is None:
            raise SystemExit(f"error: {name} is not in {external.external_path}")
        if line.get("copyOf"):
            raise SystemExit(f"error: {name} is a copy of {line['copyOf']}; accept that recording instead")
        entry = state["lines"].get(name)
        if entry is None or not entry.get("failed"):
            raise SystemExit(f"error: {name} has no failed-guards take to accept")
        wav_path = external.build_dir / "wav" / wav_name(line)
        if not wav_path.is_file():
            raise SystemExit(f"error: {name}: kept wav {wav_path} not found; reroll it")
        data = wav_path.read_bytes()
        if "wavSha256" in entry and sha256_bytes(data) != entry["wavSha256"]:
            raise SystemExit(f"error: {name}: wav is not the recorded take; reroll it")
        with wave.open(str(wav_path), "rb") as handle:
            wavs[name] = (data, handle.getnframes() / handle.getframerate())

    out_cfg = load_voice(by_file[args.only[0]]["voice"])["output"]
    tools = WineTools(external, out_cfg["xwmaBitrate"])
    for name in dict.fromkeys(args.only):
        line = by_file[name]
        wav, seconds = wavs[name]
        xwm, lip = tools.encode(wav, line["text"])
        facts = parse_xwm(xwm)
        if facts["sampleRate"] != out_cfg["sampleRate"] or facts["channels"] != out_cfg["channels"]:
            raise RuntimeError(f"{name}: unexpected xWMA format {facts}")
        fuz = pack_fuz(lip, xwm)
        write_bytes_atomic(external.fuz_path(line), fuz)
        entry = {key: value for key, value in state["lines"][name].items() if key != "failed"}
        entry.update({
            "fuzSha256": sha256_bytes(fuz),
            "gain": entry.get("gain", 1.0),
            "guardsOk": False,
            "accepted": True,
            "durationSeconds": entry.get("durationSeconds", round(seconds, 2)),
        })
        state["lines"][name] = entry
        write_text_atomic(external.state_path, dump_json(state))
        print(f"accepted {name}")
    copies = sync_copies(external, state, dry_run=False)
    print(f"{len(set(args.only))} accepted, {copies} copies written")
    return 0


def command_pack_manifest(ctx: Context, _args: argparse.Namespace) -> int:
    """Prints `pack<TAB>plugin<TAB>expected files` per external pack (lines whose recording did not fail its guards)."""
    external = ctx.external_context()
    entries = load_state(external).get("lines", {})
    counts: dict[str, int] = {}
    for line in external.lines:
        failed = entries.get(line["copyOf"] or line["file"], {}).get("failed", False)
        counts[line["plugin"]] = counts.get(line["plugin"], 0) + (0 if failed else 1)
    for plugin, pack in PACKS.items():
        print(f"{pack}\t{plugin}\t{counts.get(plugin, 0)}")
    return 0


# ---------------------------------------------------------------------------------------------------------------
# Container formats.
# ---------------------------------------------------------------------------------------------------------------


def pack_fuz(lip: bytes, xwm: bytes) -> bytes:
    return FUZ_MAGIC + struct.pack("<II", FUZ_VERSION, len(lip)) + lip + xwm


def parse_xwm(data: bytes) -> dict[str, int]:
    """Reads the fields that matter from an xWMA file; raises if it is not RIFF/XWMA."""
    if data[:4] != b"RIFF" or data[8:12] != b"XWMA":
        raise ValueError("not a RIFF/XWMA file")
    offset = 12
    fmt: dict[str, int] = {}
    data_size = 0
    while offset + 8 <= len(data):
        chunk_id = data[offset : offset + 4]
        (size,) = struct.unpack_from("<I", data, offset + 4)
        if chunk_id == b"fmt ":
            tag, channels, rate, avg_bytes = struct.unpack_from("<HHII", data, offset + 8)
            fmt = {"formatTag": tag, "channels": channels, "sampleRate": rate, "avgBytesPerSec": avg_bytes}
        elif chunk_id == b"data":
            data_size = size
        offset += 8 + size + (size & 1)
    if not fmt or not data_size:
        raise ValueError("xWMA file has no fmt or data chunk")
    return {**fmt, "dataBytes": data_size}


def unpack_fuz(data: bytes) -> tuple[int, bytes, bytes]:
    if data[:4] != FUZ_MAGIC:
        raise ValueError("missing FUZE magic")
    version, lip_size = struct.unpack_from("<II", data, 4)
    return version, data[12 : 12 + lip_size], data[12 + lip_size :]


# ---------------------------------------------------------------------------------------------------------------
# Wine tools.
# ---------------------------------------------------------------------------------------------------------------


class WineTools:
    def __init__(self, ctx: Context, bitrate: int) -> None:
        self.bitrate = bitrate
        wine = shutil.which("wine")
        if wine is None:
            raise SystemExit("error: wine not found; install wine to run xWMAEncode.exe and LipGenerator.exe")
        self.wine = wine
        self.prefix = Path(os.environ.get("WINEPREFIX") or DEFAULT_WINEPREFIX)
        self.env = dict(os.environ)
        self.env.update(
            {"WINEPREFIX": str(self.prefix), "WINEDEBUG": "-all", "WINEDLLOVERRIDES": "mscoree,mshtml="}
        )
        if not self.prefix.exists():
            # The default 64-bit prefix is broken on this setup; a fresh 32-bit one is verified to work.
            self.env["WINEARCH"] = "win32"
        source = self._source_dir()
        self.tools_dir = ctx.build_dir / "tools" / "LipGenerator"
        if not self.tools_dir.is_dir():
            # A gitignored copy: LipGenerator needs FonixData.cdf next to the exe and these are Bethesda files.
            shutil.copytree(source, self.tools_dir)
        for exe in ("xWMAEncode.exe", "LipGenerator.exe", "FonixData.cdf"):
            if not (self.tools_dir / exe).is_file():
                raise SystemExit(f"error: {exe} missing from {self.tools_dir}")

    @staticmethod
    def _source_dir() -> Path:
        explicit = os.environ.get("GOOBELT_SKYRIM_LIPGEN")
        if explicit:
            directory = Path(explicit)
        else:
            skyrim_esm = os.environ.get("GOOBELT_SKYRIM_SOURCE")
            if not skyrim_esm:
                raise SystemExit(
                    "error: set GOOBELT_SKYRIM_SOURCE (the game's Data/Skyrim.esm) or GOOBELT_SKYRIM_LIPGEN "
                    "(the game's Tools/LipGen/LipGenerator directory)"
                )
            directory = Path(skyrim_esm).resolve().parent.parent / "Tools" / "LipGen" / "LipGenerator"
        if not (directory / "LipGenerator.exe").is_file():
            raise SystemExit(f"error: LipGenerator.exe not found in {directory}; install the Creation Kit tools")
        return directory

    def _run(self, exe: str, args: list[str], cwd: Path) -> None:
        command = [self.wine, str(self.tools_dir / exe), *args]
        result = subprocess.run(
            command,
            cwd=cwd,
            env=self.env,
            capture_output=True,
            text=True,
            timeout=WINE_TIMEOUT_SECONDS,
            check=False,
        )
        if result.returncode != 0:
            raise RuntimeError(f"{exe} exited {result.returncode}: {result.stdout.strip()} {result.stderr.strip()}")

    def encode(self, wav: bytes, text: str) -> tuple[bytes, bytes]:
        """Returns (xwm bytes, lip bytes) for one 44.1 kHz mono 16-bit WAV and its spoken text."""
        with tempfile.TemporaryDirectory(prefix="goobelt-voice-") as tmp:
            work = Path(tmp)
            (work / "in.wav").write_bytes(wav)
            self._run("xWMAEncode.exe", ["-b", str(self.bitrate), "in.wav", "out.xwm"], work)
            self._run("LipGenerator.exe", ["in.wav", text], work)
            xwm_path, lip_path = work / "out.xwm", work / "in.lip"
            if not xwm_path.is_file() or xwm_path.stat().st_size == 0:
                raise RuntimeError("xWMAEncode.exe produced no output")
            if not lip_path.is_file() or lip_path.stat().st_size == 0:
                raise RuntimeError("LipGenerator.exe produced no .lip file")
            return xwm_path.read_bytes(), lip_path.read_bytes()


# ---------------------------------------------------------------------------------------------------------------
# Audio.
# ---------------------------------------------------------------------------------------------------------------


def postprocess(raw: Any, source_rate: int, out_cfg: dict[str, Any]) -> Any:
    """Model float audio to the final int16 samples: resample, trim, pad, normalize."""
    import numpy as np
    import soxr

    rate = out_cfg["sampleRate"]
    audio = soxr.resample(np.asarray(raw, dtype=np.float32), source_rate, rate)
    frame = rate // 100
    count = len(audio) // frame
    rms = np.sqrt(np.mean(audio[: count * frame].reshape(count, frame) ** 2, axis=1))
    active = np.flatnonzero(rms > 10 ** (out_cfg["silenceThresholdDbfs"] / 20))
    if len(active) == 0:
        raise RuntimeError("generated audio is silent")
    speech = audio[active[0] * frame : (active[-1] + 1) * frame]
    gain = 10 ** (out_cfg["targetRmsDbfs"] / 20) / float(np.sqrt(np.mean(speech**2)))
    peak = float(np.max(np.abs(speech)))
    gain = min(gain, 10 ** (out_cfg["peakCapDbfs"] / 20) / peak)
    padding = np.zeros(int(round(out_cfg["paddingSeconds"] * rate)), dtype=np.float32)
    final = np.concatenate([padding, speech * gain, padding])
    return np.clip(np.round(final * 32767.0), -32768, 32767).astype(np.int16)


def wav_bytes(samples: Any, rate: int) -> bytes:
    import io

    import soundfile as sf

    buffer = io.BytesIO()
    sf.write(buffer, samples, rate, subtype="PCM_16", format="WAV")
    return buffer.getvalue()


def median_f0(samples: Any, rate: int) -> float:
    """Median F0 via librosa.yin at 16 kHz, the same measurement the casting POC used."""
    import librosa
    import numpy as np
    import soxr

    audio = soxr.resample(samples.astype(np.float32) / 32768.0, rate, 16000)
    if len(audio) < 16000 * 0.2:
        return 0.0
    f0 = librosa.yin(audio, fmin=60, fmax=500, sr=16000, frame_length=1024)
    f0 = f0[np.isfinite(f0) & (f0 > 0)]
    return float(np.median(f0)) if len(f0) else 0.0


# ---------------------------------------------------------------------------------------------------------------
# GPU.
# ---------------------------------------------------------------------------------------------------------------


def free_vram_mib() -> int | None:
    try:
        result = subprocess.run(
            ["nvidia-smi", "--query-gpu=memory.free", "--format=csv,noheader,nounits"],
            capture_output=True,
            text=True,
            timeout=30,
            check=True,
        )
        return int(result.stdout.strip().splitlines()[0])
    except (OSError, subprocess.SubprocessError, ValueError, IndexError):
        return None


def wait_for_vram() -> None:
    """Waits for the GPU to have room (it is shared with the game); never touches other processes."""
    deadline = time.monotonic() + VRAM_WAIT_LIMIT_SECONDS
    while True:
        free = free_vram_mib()
        if free is None:
            raise SystemExit("error: nvidia-smi did not report free VRAM; is the NVIDIA driver available?")
        if free >= MIN_FREE_VRAM_MIB:
            print(f"VRAM: {free} MiB free", flush=True)
            return
        if time.monotonic() >= deadline:
            raise SystemExit(
                f"error: only {free} MiB VRAM free after {VRAM_WAIT_LIMIT_SECONDS // 60} min "
                f"(need {MIN_FREE_VRAM_MIB}); close the game or other GPU jobs and retry"
            )
        print(f"VRAM: {free} MiB free, need {MIN_FREE_VRAM_MIB}; waiting {VRAM_POLL_SECONDS}s", flush=True)
        time.sleep(VRAM_POLL_SECONDS)


def snapshot_dir(model_id: str, revision: str) -> Path:
    """Local Hugging Face snapshot of a pinned revision.

    With HF_HUB_OFFLINE=1, from_pretrained(model_id, revision=...) still fails in transformers' tokenizer path
    (it asks the hub whether the model is a Mistral base), so the model is loaded from the snapshot directory.
    """
    hub = os.environ.get("HF_HUB_CACHE") or Path(os.environ.get("HF_HOME") or Path.home() / ".cache" / "huggingface") / "hub"
    path = Path(hub) / f"models--{model_id.replace('/', '--')}" / "snapshots" / revision
    if not path.is_dir():
        raise SystemExit(f"error: {path} not found; run tools/voice/setup.sh --download-models")
    return path


def load_model(model_id: str, revision: str) -> Any:
    os.environ["HF_HUB_OFFLINE"] = "1"
    path = snapshot_dir(model_id, revision)
    import torch
    from qwen_tts import Qwen3TTSModel

    wait_for_vram()
    print(f"Loading {model_id} @ {revision[:8]}", flush=True)
    # No torch.use_deterministic_algorithms: it raises in both models. Output is already bit-identical for a
    # given seed with these settings, provided the RNG is reseeded before every generate call.
    return Qwen3TTSModel.from_pretrained(
        str(path),
        device_map="cuda:0",
        dtype=torch.bfloat16,
        attn_implementation=None,
    )


def seed_everything(seed: int) -> None:
    import numpy as np
    import torch

    random.seed(seed)
    np.random.seed(seed % 2**32)
    torch.manual_seed(seed)
    torch.cuda.manual_seed_all(seed)


def speaker_embedding(model: Any, wav_path: Path) -> Any:
    import numpy as np

    item = model.create_voice_clone_prompt(ref_audio=str(wav_path), x_vector_only_mode=True)[0]
    vector = item.ref_spk_embedding.detach().float().cpu().numpy().reshape(-1)
    norm = np.linalg.norm(vector)
    return vector / norm if norm else vector


# ---------------------------------------------------------------------------------------------------------------
# Voices and seeds.
# ---------------------------------------------------------------------------------------------------------------


def load_voice(name: str) -> dict[str, Any]:
    cfg = read_json(VOICE_DIR / "voices" / f"{name}.json")
    anchor = VOICE_DIR / "voices" / cfg["anchor"]["file"]
    if not anchor.is_file():
        raise SystemExit(f"error: anchor {anchor} not found; run the design subcommand or restore it from git")
    actual = sha256_file(anchor)
    if actual != cfg["anchor"]["sha256"]:
        raise SystemExit(f"error: {anchor} sha256 {actual} does not match {name}.json ({cfg['anchor']['sha256']})")
    cfg["anchorPath"] = anchor
    return cfg


def mood_anchor_path(cfg: dict[str, Any], mood: str) -> Path:
    """The clip a mood is cloned from; its file must exist and match the recorded hash."""
    entry = cfg.get("moods", {}).get(mood)
    if entry is None:
        raise SystemExit(f"error: mood '{mood}' is not defined in tools/voice/voices/nicole.json")
    if "anchor" not in entry:
        raise SystemExit(f"error: mood '{mood}' has no anchor; run: tools/generate-voice.sh design --mood {mood}")
    path = VOICE_DIR / "voices" / entry["anchor"]
    if not path.is_file():
        raise SystemExit(f"error: anchor {path} not found; run: tools/generate-voice.sh design --mood {mood}")
    actual = sha256_file(path)
    if actual != entry["anchorSha256"]:
        raise SystemExit(f"error: {path} sha256 {actual} does not match nicole.json ({entry['anchorSha256']})")
    return path


def default_seed(voice: str, mood: str, text: str) -> int:
    return int(sha256_bytes((voice + mood + text).encode("utf-8"))[:8], 16)


def effective_seed(seeds: dict[str, int], line: dict[str, Any]) -> int:
    return seeds.get(line["file"], default_seed(line["voice"], line["mood"], line["text"]))


GAIN_CHANGED = "gain changed"


def stale_reason(line: dict[str, Any], entry: dict[str, Any] | None, path: Path, cfg: dict[str, Any]) -> str | None:
    # An external recording that failed every attempt has no file on purpose; it stays failed until forced or changed.
    failed = bool(line.get("external") and entry is not None and entry.get("failed"))
    if entry is None or (not path.is_file() and not failed):
        return "missing"
    if entry["textSha256"] != line["textSha256"]:
        return "text changed"
    if entry.get("mood") != line["mood"]:
        return "mood changed"
    if entry.get("anchorSha256") != cfg["moods"][line["mood"]].get("anchorSha256"):
        return "anchor changed"
    if entry["baseRevision"] != cfg["clone"]["revision"]:
        return "base revision changed"
    if not failed and entry["fuzSha256"] != sha256_file(path):
        return "fuz differs from state"
    if entry.get("gain", 1.0) != target_gain(line, cfg["output"]):
        return GAIN_CHANGED
    return None


# ---------------------------------------------------------------------------------------------------------------
# lines subcommand.
# ---------------------------------------------------------------------------------------------------------------


def generate_take(model: Any, prompt: Any, anchor_embedding: Any, line: dict[str, Any], seed: int, cfg: dict[str, Any], scratch: Path) -> dict[str, Any]:
    """Runs up to maxAttempts generations (attempt k uses seed+k-1) and keeps the first that passes the guards."""
    import numpy as np
    import soundfile as sf

    guards, out_cfg = cfg["guards"], cfg["output"]
    best: dict[str, Any] | None = None
    for attempt in range(1, guards["maxAttempts"] + 1):
        used = seed + attempt - 1
        seed_everything(used)
        wavs, rate = model.generate_voice_clone(
            text=line["text"], language=cfg["clone"]["language"], voice_clone_prompt=prompt
        )
        raw = np.asarray(wavs[0], dtype=np.float32)
        samples = postprocess(raw, rate, out_cfg)
        probe = scratch / "probe.wav"
        sf.write(probe, samples, out_cfg["sampleRate"], subtype="PCM_16")
        f0 = median_f0(samples, out_cfg["sampleRate"])
        similarity = float(np.dot(anchor_embedding, speaker_embedding(model, probe)))
        f0_ok = guards["f0MinHz"] <= f0 <= guards["f0MaxHz"]
        speaker_ok = similarity >= guards["speakerThreshold"]
        take = {
            "seed": used,
            "attempt": attempt,
            "samples": samples,
            "rawSha256": sha256_bytes(raw.tobytes()),
            "f0": f0,
            "similarity": similarity,
            "f0Ok": f0_ok,
            "speakerOk": speaker_ok,
            "score": (f0_ok and speaker_ok, f0_ok, speaker_ok, similarity),
        }
        if best is None or take["score"] > best["score"]:
            best = take
        if f0_ok and speaker_ok:
            break
    assert best is not None
    return best


def write_listening_page(ctx: Context, cfg: dict[str, Any], rows: list[dict[str, Any]]) -> Path:
    def esc(value: object) -> str:
        return html.escape(str(value), quote=True)

    (ctx.build_dir / "anchors").mkdir(parents=True, exist_ok=True)
    groups = []
    for mood in sorted({row["mood"] for row in rows}):
        definition = cfg["moods"][mood]
        shutil.copyfile(VOICE_DIR / "voices" / definition["anchor"], ctx.build_dir / "anchors" / f"{mood}.wav")
        similarity = definition.get("similarity")
        similarity_text = f"{similarity:.3f}" if similarity is not None else "n/a"
        cards = []
        for row in [row for row in rows if row["mood"] == mood]:
            flag = "" if row["f0Ok"] and row["speakerOk"] else '<span class="warn">guard failed</span>'
            cards.append(
                f'<article><div>{esc(row["text"])}</div>'
                f'<div class="meta"><code>{esc(row["file"])}</code><span>mood {esc(mood)}</span><span>seed {row["seed"]}</span>'
                f'<span>attempt {row["attempt"]}</span><span>F0 {row["f0"]:.0f} Hz</span>'
                f'<span>similarity {row["similarity"]:.3f}</span>{flag}</div>'
                f'<audio controls preload="none" src="wav/{esc(wav_name(row))}"></audio></article>'
            )
        groups.append(
            f"<section><h2>{esc(mood)} ({len(cards)})</h2>"
            f'<div class="anchor"><strong>Anchor</strong> <span>{esc(definition["emotion"])} {definition["emotionValue"]}</span>'
            f"<span>similarity to the neutral anchor {similarity_text}</span>"
            f'<div class="meta">{esc(definition["instruct"] or "(neutral base anchor)")}</div>'
            f'<audio controls preload="none" src="anchors/{esc(mood)}.wav"></audio></div>{"".join(cards)}</section>'
        )
    document = (
        '<!doctype html>\n<html lang="en"><head><meta charset="utf-8">'
        '<meta name="viewport" content="width=device-width, initial-scale=1">'
        "<title>Voice lines</title><style>"
        ":root{color-scheme:light dark}body{margin:0 auto;max-width:56rem;padding:1.5rem 1rem;font:16px/1.5 system-ui,sans-serif}"
        "article{padding:.75rem 0;border-bottom:1px solid #8884}.meta{display:flex;flex-wrap:wrap;gap:.75rem;font-size:.85rem;opacity:.75}"
        ".anchor{padding:.75rem;margin-bottom:.5rem;border:1px solid #8886;border-radius:.5rem}.anchor span{margin-left:.75rem}"
        "audio{width:100%}.warn{color:#c60}</style></head><body>"
        f"<h1>Voice lines generated this run ({len(rows)})</h1>{''.join(groups)}</body></html>\n"
    )
    path = ctx.build_dir / ctx.page_name
    write_text_atomic(path, document)
    return path


def apply_gain(samples: Any, factor: float) -> Any:
    """Scales int16 samples by a linear factor, rounding and clipping back to int16."""
    import numpy as np

    return np.clip(np.round(samples.astype(np.float64) * factor), -32768, 32767).astype(np.int16)


def regain(ctx: Context, line: dict[str, Any], entry: dict[str, Any], out_cfg: dict[str, Any], tools: "WineTools | None") -> None:
    """Re-applies a changed gain to the kept wav and re-encodes it, with no model. Everything but the gain and the
    file hashes stays as recorded, so the approved take is kept. `tools` is None for a failed take (no .fuz)."""
    import numpy as np

    wav_path = ctx.build_dir / "wav" / wav_name(line)
    if not wav_path.is_file():
        raise SystemExit(f"error: {line['file']}: kept wav {wav_path} not found; reroll it")
    if "wavSha256" not in entry:
        print(f"note: {line['file']}: no wavSha256 in state, the kept wav cannot be verified (assuming the shipped take)")
    elif sha256_file(wav_path) != entry["wavSha256"]:
        raise SystemExit(f"error: {line['file']}: kept wav is not the recorded take; reroll it")
    with wave.open(str(wav_path), "rb") as handle:
        if handle.getsampwidth() != 2 or handle.getnchannels() != 1 or handle.getframerate() != out_cfg["sampleRate"]:
            raise SystemExit(f"error: {line['file']}: kept wav is not mono 16-bit at {out_cfg['sampleRate']} Hz")
        samples = np.frombuffer(handle.readframes(handle.getnframes()), dtype="<i2")
    old = entry.get("gain", 1.0)
    new = target_gain(line, out_cfg)
    wav = wav_bytes(apply_gain(samples, new / old), out_cfg["sampleRate"])
    write_bytes_atomic(wav_path, wav)
    entry["gain"] = new
    entry["wavSha256"] = sha256_bytes(wav)
    if tools is not None:
        xwm, lip = tools.encode(wav, line["text"])
        facts = parse_xwm(xwm)
        if facts["sampleRate"] != out_cfg["sampleRate"] or facts["channels"] != out_cfg["channels"]:
            raise RuntimeError(f"{line['file']}: unexpected xWMA format {facts}")
        fuz = pack_fuz(lip, xwm)
        write_bytes_atomic(ctx.fuz_path(line), fuz)
        entry["fuzSha256"] = sha256_bytes(fuz)
    print(f"[regain] {line['file']} gain {old} -> {new}", flush=True)


def command_lines(ctx: Context, args: argparse.Namespace) -> int:
    contexts = [ctx, ctx.external_context()]
    known = {line["file"] for current in contexts for line in current.lines}
    for name in [*(args.only or []), *(args.reroll or [])]:
        if name not in known:
            raise SystemExit(f"error: {name} is not in {ctx.lines_path} or {ctx.external_path}")
    seeds: dict[str, int] = read_json(ctx.seeds_path, default={})
    status = 0
    for current in contexts:
        status |= lines_for_context(current, args, seeds)
    return status


def sync_copies(ctx: Context, state: dict[str, Any], dry_run: bool) -> int:
    """Writes each duplicate external line from its recording's file (same text and mood, so the same lip sync).
    A copy of a recording that failed its guards is removed. Returns how many copies changed."""
    by_file = {line["file"]: line for line in ctx.lines}
    changed = 0
    for line in ctx.lines:
        if not line.get("copyOf"):
            continue
        path = ctx.fuz_path(line)
        source = state["lines"].get(line["copyOf"])
        source_path = ctx.fuz_path(by_file[line["copyOf"]])
        if source is None or source.get("failed") or not source_path.is_file():
            if path.is_file() or line["file"] in state["lines"]:
                changed += 1
                if not dry_run:
                    path.unlink(missing_ok=True)
                    state["lines"].pop(line["file"], None)
            continue
        data = source_path.read_bytes()
        entry = state["lines"].get(line["file"])
        current = (
            entry is not None
            and path.is_file()
            and entry["textSha256"] == line["textSha256"]
            and entry.get("mood") == line["mood"]
            and entry.get("sourceFuzSha256") == source["fuzSha256"]
            and path.read_bytes() == data
        )
        if current:
            continue
        changed += 1
        if not dry_run:
            write_bytes_atomic(path, data)
            state["lines"][line["file"]] = {
                "voice": line["voice"],
                "mood": line["mood"],
                "textSha256": line["textSha256"],
                "copyOf": line["copyOf"],
                "sourceFuzSha256": source["fuzSha256"],
                "fuzSha256": sha256_bytes(data),
                "guardsOk": True,
            }
    if changed and not dry_run:
        write_text_atomic(ctx.state_path, dump_json(state))
    return changed


def lines_for_context(ctx: Context, args: argparse.Namespace, seeds: dict[str, int]) -> int:
    state = load_state(ctx)
    by_file = {line["file"]: line for line in ctx.lines}
    voices = sorted({line["voice"] for line in ctx.lines})
    if args.voice:
        voices = [v for v in voices if v == args.voice]
    if ctx.is_external:
        rule_problems = external_rule_problems(ctx.lines, read_json(VOICE_DIR / "voices" / "nicole.json").get("moods", {}))
        if rule_problems:
            raise SystemExit("error: external-lines.tsv breaks the mood rules:\n  " + "\n  ".join(rule_problems))
    elif not voices:
        raise SystemExit(f"error: no lines for voice {args.voice}")
    mine = {name for name in [*(args.only or []), *(args.reroll or [])] if name in by_file}
    if (args.only or args.reroll) and not mine:
        return 0

    for name in args.reroll or []:
        if name not in by_file:
            continue
        # Past every seed the recorded take tried (attempt k uses seed + k - 1), so no earlier attempt is reproduced.
        max_attempts = load_voice(by_file[name]["voice"])["guards"]["maxAttempts"]
        recorded = state["lines"].get(name, {}).get("seed")
        base = recorded if recorded is not None else effective_seed(seeds, by_file[name])
        seeds[name] = base + max_attempts
        print(f"reroll {name}: seed -> {seeds[name]}")
    if args.reroll and not args.dry_run:
        write_text_atomic(ctx.seeds_path, dump_json(seeds))

    pruned_files = orphan_files(ctx)
    pruned_state = state_orphans(ctx, state)
    if (pruned_files or pruned_state) and args.prune:
        for path in pruned_files:
            print(f"prune {path}")
            if not args.dry_run:
                path.unlink()
        for name in pruned_state:
            state["lines"].pop(name, None)
        if not args.dry_run:
            write_text_atomic(ctx.state_path, dump_json(state))
    elif pruned_files or pruned_state:
        names = [*(file_label(ctx, path) for path in pruned_files), *pruned_state]
        print(f"{len(names)} orphan file/state entries (use --prune to delete): {', '.join(names[:LIST_CAP])}")

    failed: list[str] = []
    for voice in voices:
        cfg = load_voice(voice)
        unknown = sorted({line["mood"] for line in ctx.lines if line["voice"] == voice} - set(cfg["moods"]))
        if unknown:
            raise SystemExit(f"error: lines use moods not defined in {voice}.json: {', '.join(unknown)}")
        # Duplicate external lines are copied from their recording below, never generated.
        selected = [line for line in ctx.lines if line["voice"] == voice and not line.get("copyOf")]
        if args.only or args.reroll:
            selected = [line for line in selected if line["file"] in mine]
        forced = args.force or {*(args.reroll or [])}
        todo = []
        for line in selected:
            reason = stale_reason(line, state["lines"].get(line["file"]), ctx.fuz_path(line), cfg)
            if reason in (None, GAIN_CHANGED) and (forced is True or line["file"] in forced):
                reason = "forced"
            if reason is not None:
                todo.append((line, reason))
        # A gain-only change re-encodes the kept wav; it never needs the model.
        regains = [line for line, reason in todo if reason == GAIN_CHANGED]
        todo = [(line, reason) for line, reason in todo if reason != GAIN_CHANGED]
        print(f"{ctx.label} {voice}: {len(selected)} lines, {len(todo)} to generate, {len(regains)} to regain")
        if args.dry_run:
            for line in regains:
                print(f"  {line['file']}  [{GAIN_CHANGED}]")
            for line, reason in todo:
                print(f"  {line['file']}  [{reason}]  seed {effective_seed(seeds, line)}")
            continue
        tools = None
        for line in regains:
            entry = state["lines"][line["file"]]
            if tools is None and not entry.get("failed"):
                tools = WineTools(ctx, cfg["output"]["xwmaBitrate"])
            # A failed take has no .fuz, and tools may already exist from an earlier line.
            regain(ctx, line, entry, cfg["output"], None if entry.get("failed") else tools)
            write_text_atomic(ctx.state_path, dump_json(state))
        if not todo:
            continue
        for mood in sorted({line["mood"] for line, _ in todo}):
            mood_anchor_path(cfg, mood)
        failed.extend(generate_voice(ctx, voice, cfg, todo, seeds, state))
    if ctx.is_external:
        copies = sync_copies(ctx, state, args.dry_run)
        print(f"{ctx.label}: {copies} copies {'to write' if args.dry_run else 'written or removed'}")
    if failed and ctx.is_external:
        # Not a gate failure: the take is not shipped (the line stays unvoiced); `check` lists it as a warning.
        print(f"{len(failed)} external recording(s) failed their pitch/speaker guards and were not written:")
        for name in failed:
            print(f"  {name}")
        return 0
    if failed:
        print(f"{len(failed)} line(s) failed their pitch/speaker guards (written so they can be listened to): reroll or accept them")
        for name in failed:
            print(f"  {name}")
        return 1
    return 0


def generate_voice(ctx: Context, voice: str, cfg: dict[str, Any], todo: list[tuple[dict[str, Any], str]], seeds: dict[str, int], state: dict[str, Any]) -> list[str]:
    """Generates the lines; returns the file names whose take failed the guards (they are still written)."""
    out_cfg = cfg["output"]
    tools = WineTools(ctx, out_cfg["xwmaBitrate"])
    model = load_model(cfg["clone"]["model"], cfg["clone"]["revision"])
    (ctx.build_dir / "wav").mkdir(parents=True, exist_ok=True)
    rows: list[dict[str, Any]] = []
    failed: list[str] = []
    cache: dict[tuple[str, str, str, int], dict[str, Any]] = {}
    mood_prompts: dict[str, tuple[Any, Any]] = {}
    started = time.monotonic()
    with tempfile.TemporaryDirectory(prefix="goobelt-voice-gen-") as scratch_dir:
        scratch = Path(scratch_dir)
        for number, (line, reason) in enumerate(todo, start=1):
            line_started = time.monotonic()
            seed = effective_seed(seeds, line)
            mood = line["mood"]
            if mood not in mood_prompts:
                # Each mood is cloned from its own anchor and guarded against it.
                anchor = mood_anchor_path(cfg, mood)
                mood_prompts[mood] = (
                    model.create_voice_clone_prompt(
                        ref_audio=str(anchor), ref_text=cfg["moods"][mood]["anchorText"], x_vector_only_mode=False
                    ),
                    speaker_embedding(model, anchor),
                )
            prompt, anchor_embedding = mood_prompts[mood]
            key = (voice, mood, line["text"], seed)
            take = cache.get(key)
            if take is None:
                take = generate_take(model, prompt, anchor_embedding, line, seed, cfg, scratch)
                cache[key] = take
            guards_ok = bool(take["f0Ok"] and take["speakerOk"])
            if not guards_ok:
                failed.append(line["file"])
            # Guards ran on the unscaled take above; only the shipped audio is scaled.
            gain = target_gain(line, out_cfg)
            wav = wav_bytes(apply_gain(take["samples"], gain), out_cfg["sampleRate"])
            if not guards_ok and line.get("external"):
                # No file for a take that failed every attempt; the wav is kept in build/voice/wav to listen to.
                ctx.fuz_path(line).unlink(missing_ok=True)
                write_bytes_atomic(ctx.build_dir / "wav" / wav_name(line), wav)
                state["lines"][line["file"]] = {
                    "voice": voice,
                    "mood": mood,
                    "textSha256": line["textSha256"],
                    "seed": take["seed"],
                    "attempt": take["attempt"],
                    "anchorSha256": cfg["moods"][mood]["anchorSha256"],
                    "baseRevision": cfg["clone"]["revision"],
                    "guardsOk": False,
                    "gain": gain,
                    "failed": True,
                    # Lets `accept` check that the kept wav is still this take.
                    "wavSha256": sha256_bytes(wav),
                    "durationSeconds": round(len(take["samples"]) / out_cfg["sampleRate"], 2),
                    "f0": round(take["f0"], 1),
                    "similarity": round(take["similarity"], 4),
                }
                write_text_atomic(ctx.state_path, dump_json(state))
                rows.append({**take, "file": line["file"], "text": line["text"], "mood": mood})
                print(
                    f"[{number}/{len(todo)}] {line['file']} ({reason}) mood={mood} FAILED GUARDS, not written "
                    f"f0={take['f0']:.0f}Hz sim={take['similarity']:.3f}",
                    flush=True,
                )
                continue
            xwm, lip = tools.encode(wav, line["text"])
            facts = parse_xwm(xwm)
            if facts["sampleRate"] != out_cfg["sampleRate"] or facts["channels"] != out_cfg["channels"]:
                raise RuntimeError(f"{line['file']}: unexpected xWMA format {facts}")
            fuz = pack_fuz(lip, xwm)
            write_bytes_atomic(ctx.fuz_path(line), fuz)
            write_bytes_atomic(ctx.build_dir / "wav" / wav_name(line), wav)
            duration = round(len(take["samples"]) / out_cfg["sampleRate"], 2)
            state["lines"][line["file"]] = {
                "voice": voice,
                "mood": mood,
                "textSha256": line["textSha256"],
                "seed": take["seed"],
                "attempt": take["attempt"],
                "anchorSha256": cfg["moods"][mood]["anchorSha256"],
                "baseRevision": cfg["clone"]["revision"],
                "rawSha256": take["rawSha256"],
                "fuzSha256": sha256_bytes(fuz),
                "wavSha256": sha256_bytes(wav),
                "gain": gain,
                "durationSeconds": duration,
                "guardsOk": guards_ok,
                "f0": round(take["f0"], 1),
                "similarity": round(take["similarity"], 4),
            }
            # Saved per line so an interrupted run resumes where it stopped.
            write_text_atomic(ctx.state_path, dump_json(state))
            rows.append({**take, "file": line["file"], "text": line["text"], "mood": mood})
            warn = "" if guards_ok else "  GUARD FAILED"
            print(
                f"[{number}/{len(todo)}] {line['file']} ({reason}) mood={mood} seed={take['seed']} attempt={take['attempt']} "
                f"f0={take['f0']:.0f}Hz sim={take['similarity']:.3f} {duration}s "
                f"in {time.monotonic() - line_started:.1f}s{warn}",
                flush=True,
            )
    page = write_listening_page(ctx, cfg, rows)
    per_mood: dict[str, int] = {}
    for row in rows:
        per_mood[row["mood"]] = per_mood.get(row["mood"], 0) + 1
    print("Lines per mood: " + ", ".join(f"{mood}={count}" for mood, count in sorted(per_mood.items())))
    print(f"Wrote {len(rows)} lines in {time.monotonic() - started:.1f}s; listening page: {page}")
    return failed


# ---------------------------------------------------------------------------------------------------------------
# design subcommand.
# ---------------------------------------------------------------------------------------------------------------


# A mood anchor must sound like the base anchor (speaker cosine) and be a usable clip length.
MOOD_CANDIDATES = 6
MOOD_FIRST_SEED = 1001
MOOD_SIMILARITY_MIN = 0.90
MOOD_DURATION_MIN_SECONDS = 3.0
MOOD_DURATION_MAX_SECONDS = 9.0


def design_moods(args: argparse.Namespace) -> int:
    """Designs one anchor per mood: VoiceDesign candidates are scored against the neutral anchor with the Base model.

    The two models do not fit in VRAM together (the GPU is shared with the game), so every candidate is generated first,
    the design model is released, and then the Base model scores them.
    """
    import gc

    import numpy as np
    import soundfile as sf
    import soxr
    import torch

    name = args.voice or "nicole"
    config_path = VOICE_DIR / "voices" / f"{name}.json"
    cfg = read_json(config_path)
    moods: dict[str, Any] = cfg["moods"]
    if args.all_moods:
        names = sorted(moods)
    else:
        if args.mood not in moods:
            raise SystemExit(f"error: mood '{args.mood}' is not defined in {config_path}")
        names = [args.mood]
    pending = []
    for mood in names:
        if mood == "clinical":
            # The base anchor is reused unchanged as the clinical anchor; regenerating it would restyle every line.
            print("clinical: reuses nicole/anchor.wav, refreshed by design --force, not regenerated here")
        elif "anchor" in moods[mood] and not args.force:
            print(f"{mood}: anchor exists (--force replaces it)")
        else:
            pending.append(mood)
    if not pending:
        return 0

    design, out_cfg, guards = cfg["design"], cfg["output"], cfg["guards"]
    rate = out_cfg["sampleRate"]
    candidates: dict[str, list[dict[str, Any]]] = {mood: [] for mood in pending}
    designer = load_model(design["model"], design["revision"])
    for mood in pending:
        for offset in range(MOOD_CANDIDATES):
            seed = MOOD_FIRST_SEED + offset
            seed_everything(seed)
            wavs, source_rate = designer.generate_voice_design(
                text=moods[mood]["anchorText"],
                instruct=f"{design['instruct']} {moods[mood]['instruct']}",
                language=design["language"],
                do_sample=True,
            )
            audio = soxr.resample(np.asarray(wavs[0], dtype=np.float32), source_rate, rate)
            samples = np.clip(np.round(audio * 32767.0), -32768, 32767).astype(np.int16)
            candidates[mood].append(
                {"seed": seed, "samples": samples, "duration": len(samples) / rate, "f0": median_f0(samples, rate)}
            )
            print(f"{mood}: generated candidate seed {seed}", flush=True)
    del designer
    gc.collect()
    torch.cuda.empty_cache()

    scorer = load_model(cfg["clone"]["model"], cfg["clone"]["revision"])
    neutral = VOICE_DIR / "voices" / cfg["anchor"]["file"]
    neutral_embedding = speaker_embedding(scorer, neutral)
    with tempfile.TemporaryDirectory(prefix="goobelt-voice-design-") as scratch_dir:
        for mood in pending:
            for candidate in candidates[mood]:
                probe = Path(scratch_dir) / "probe.wav"
                sf.write(probe, candidate["samples"], rate, subtype="PCM_16")
                candidate["similarity"] = float(np.dot(neutral_embedding, speaker_embedding(scorer, probe)))
                candidate["passes"] = (
                    guards["f0MinHz"] <= candidate["f0"] <= guards["f0MaxHz"]
                    and MOOD_DURATION_MIN_SECONDS <= candidate["duration"] <= MOOD_DURATION_MAX_SECONDS
                    and candidate["similarity"] >= MOOD_SIMILARITY_MIN
                )
                print(
                    f"{mood}: seed {candidate['seed']} f0={candidate['f0']:.0f}Hz {candidate['duration']:.2f}s "
                    f"sim={candidate['similarity']:.3f} {'pass' if candidate['passes'] else 'fail'}",
                    flush=True,
                )
            chosen = next((c for c in candidates[mood] if c["passes"]), None)
            flagged = chosen is None
            if chosen is None:
                chosen = max(candidates[mood], key=lambda c: c["similarity"])
            relative = f"{name}/anchors/{mood}.wav"
            anchor = VOICE_DIR / "voices" / relative
            anchor.parent.mkdir(parents=True, exist_ok=True)
            sf.write(anchor, chosen["samples"], rate, subtype="PCM_16")
            moods[mood].update(
                {"anchor": relative, "anchorSha256": sha256_file(anchor), "seed": chosen["seed"], "similarity": round(chosen["similarity"], 4)}
            )
            flag = "  FLAG: no candidate passed; kept the most similar" if flagged else ""
            print(
                f"{mood}: kept seed {chosen['seed']} f0={chosen['f0']:.0f}Hz {chosen['duration']:.2f}s "
                f"sim={chosen['similarity']:.3f} sha256 {moods[mood]['anchorSha256'][:12]}{flag}",
                flush=True,
            )
    write_text_atomic(config_path, json.dumps(cfg, indent=2, ensure_ascii=False) + "\n")
    return 0


def command_design(_ctx: Context | None, args: argparse.Namespace) -> int:
    import numpy as np
    import soundfile as sf
    import soxr

    if args.mood or args.all_moods:
        return design_moods(args)
    name = args.voice or "nicole"
    config_path = VOICE_DIR / "voices" / f"{name}.json"
    cfg = read_json(config_path)
    anchor = VOICE_DIR / "voices" / cfg["anchor"]["file"]
    if anchor.exists() and not args.force:
        raise SystemExit(f"error: {anchor} exists; --force replaces it (and makes every line of {name} stale; the clinical anchor is refreshed with it)")
    design = cfg["design"]
    model = load_model(design["model"], design["revision"])
    seed_everything(design["seed"])
    wavs, rate = model.generate_voice_design(
        text=design["anchorText"], instruct=design["instruct"], language=design["language"], do_sample=True
    )
    audio = soxr.resample(np.asarray(wavs[0], dtype=np.float32), rate, cfg["output"]["sampleRate"])
    anchor.parent.mkdir(parents=True, exist_ok=True)
    sf.write(anchor, audio, cfg["output"]["sampleRate"], subtype="PCM_16")
    cfg["anchor"]["sha256"] = sha256_file(anchor)
    clinical = cfg.get("moods", {}).get("clinical")
    if clinical is not None:
        # The clinical mood reuses the base anchor, so its copy, hash and seed follow it (similarity to itself is 1).
        copy = VOICE_DIR / "voices" / clinical["anchor"]
        copy.parent.mkdir(parents=True, exist_ok=True)
        shutil.copyfile(anchor, copy)
        clinical.update({"anchorSha256": cfg["anchor"]["sha256"], "seed": design["seed"], "similarity": 1.0})
        print(f"Refreshed {copy} for the clinical mood")
    write_text_atomic(config_path, json.dumps(cfg, indent=2, ensure_ascii=False) + "\n")
    print(f"Wrote {anchor} ({len(audio) / cfg['output']['sampleRate']:.2f}s) sha256 {cfg['anchor']['sha256']}")
    return 0


def main() -> int:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("command", nargs="?", default="lines", choices=["lines", "design", "check", "pack-manifest", "accept"])
    parser.add_argument("--voice", help="Only this voice.")
    parser.add_argument("--mood", help="design: make this mood's anchor.")
    parser.add_argument("--all-moods", action="store_true", help="design: make every mood's anchor that has none.")
    parser.add_argument("--only", action="append", metavar="FILE", help="Only this file name (repeatable).")
    parser.add_argument("--force", action="store_true", help="Regenerate even when current.")
    parser.add_argument("--reroll", action="append", metavar="FILE", help="Move this file's seed past every attempt of its recorded take, then regenerate it.")
    parser.add_argument("--dry-run", action="store_true", help="Report what would change; write nothing.")
    parser.add_argument("--prune", action="store_true", help="Delete orphan .fuz files and state entries.")
    # Overrides so the pipeline can run against scratch directories.
    parser.add_argument("--lines-file", help=argparse.SUPPRESS)
    parser.add_argument("--state-file", help=argparse.SUPPRESS)
    parser.add_argument("--seeds-file", help=argparse.SUPPRESS)
    parser.add_argument("--assets-dir", help=argparse.SUPPRESS)
    parser.add_argument("--build-dir", help=argparse.SUPPRESS)
    parser.add_argument("--external-file", help=argparse.SUPPRESS)
    parser.add_argument("--external-state-file", help=argparse.SUPPRESS)
    parser.add_argument("--packs-dir", help=argparse.SUPPRESS)
    args = parser.parse_args()

    if args.command == "design":
        return command_design(None, args)
    ctx = Context(args)
    if args.command == "check":
        return command_check(ctx, args)
    if args.command == "pack-manifest":
        return command_pack_manifest(ctx, args)
    if args.command == "accept":
        return command_accept(ctx, args)
    return command_lines(ctx, args)


if __name__ == "__main__":
    sys.exit(main())
