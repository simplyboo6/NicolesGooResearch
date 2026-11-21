#!/bin/bash
# Creates tools/voice/.venv (Python 3.12, CUDA 12.1 torch) for the voice pipeline.
#
# Usage:
#   tools/voice/setup.sh                    Create or update the venv.
#   tools/voice/setup.sh --download-models  Also fetch the two pinned Qwen3-TTS revisions into the
#                                           Hugging Face cache (several GB).
set -euo pipefail

SCRIPT_DIR=$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd -P)
VENV="$SCRIPT_DIR/.venv"
export PATH="$HOME/.local/bin:$PATH"
DOWNLOAD=0

case "${1:-}" in
    "") ;;
    --download-models) DOWNLOAD=1 ;;
    --help|-h)
        # Print the leading comment block only (up to the first non-comment line).
        sed -n '2,/^[^#]/{/^#/s/^# \{0,1\}//p}' "${BASH_SOURCE[0]}"
        exit 0
        ;;
    *)
        echo "error: unknown argument: $1" >&2
        exit 2
        ;;
esac

if ! command -v uv >/dev/null 2>&1; then
    echo "error: uv not found; install it from https://docs.astral.sh/uv/ first" >&2
    exit 1
fi

uv python install 3.12
if [[ ! -x "$VENV/bin/python" ]]; then
    uv venv --python 3.12 --seed "$VENV"
fi
# unsafe-best-match lets uv take the +cu121 torch wheels from the PyTorch index and everything else from PyPI.
uv pip install --python "$VENV/bin/python" --index-strategy unsafe-best-match -r "$SCRIPT_DIR/requirements.txt"

"$VENV/bin/python" -I - <<'PY'
import torch
print("torch", torch.__version__, "cuda", torch.version.cuda, "available", torch.cuda.is_available())
PY

if [[ "$DOWNLOAD" == 1 ]]; then
    # The revisions live in the voice definition so the generator and this script cannot drift apart.
    "$VENV/bin/python" -I - "$SCRIPT_DIR/voices/nicole.json" <<'PY'
import json
import sys

from huggingface_hub import snapshot_download

cfg = json.load(open(sys.argv[1], encoding="utf-8"))
for section in ("design", "clone"):
    snapshot_download(cfg[section]["model"], revision=cfg[section]["revision"])
    print("downloaded", cfg[section]["model"], cfg[section]["revision"])
PY
fi

echo "Setup complete: $VENV"
