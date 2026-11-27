# Voice pipeline

Generates Nicole's spoken lines (`assets/sound/voice/GooBelt.esp/GooBelt_NicoleVoice/*.fuz`) from the response
texts in `tools/voice/lines.json`. A line for an INFO defined by another plugin (the wedding vow, Skyrim.esm's INFO `07478E`) carries a
`plugin` field and its file goes under `assets/sound/voice/<plugin>/GooBelt_NicoleVoice/`; the other lines omit the field. The records tool writes `lines.json` (`--write-voice-manifest`); this pipeline
turns each line into a `.fuz` (xWMA audio plus lip sync) and records how in `state.json`.

The voice is synthetic: a Qwen3-TTS VoiceDesign (Apache-2.0) "posh academic" anchor, which the Qwen3-TTS Base model
then speaks each line in. Each line is voiced from the anchor of its mood (see Moods). No real voice is cloned. The Bethesda tools (`xWMAEncode.exe`, `LipGenerator.exe`) come
from your own game install and are never copied into the repo (a gitignored copy lives in `build/voice/tools/`).

The pipeline runs locally (GPU plus wine), never on CI.

## Setup

    tools/voice/setup.sh                    # venv at tools/voice/.venv (uv, Python 3.12, CUDA 12.1 torch)
    tools/voice/setup.sh --download-models  # also fetch the two pinned model revisions (several GB)
    export GOOBELT_SKYRIM_SOURCE="/path/to/Skyrim Special Edition/Data/Skyrim.esm"   # or GOOBELT_SKYRIM_LIPGEN

Models are loaded offline from the Hugging Face cache snapshot of the pinned revision (`HF_HOME` / `HF_HUB_CACHE`
are respected). Wine uses `WINEPREFIX`, default `~/.wine-goobelt-voice` (a fresh 32-bit prefix is created on first
use). At least 6 GB of free VRAM is needed; the generator waits up to 30 minutes for it (the GPU may be shared with
the game).

## Commands

    tools/generate-voice.sh                       # regenerate lines.json, then generate missing/stale lines
    tools/generate-voice.sh check                 # missing/stale/orphan/guard report; no GPU, no torch
    tools/generate-voice.sh --dry-run             # what would be generated
    tools/generate-voice.sh --only FILE.fuz       # just these files (repeatable)
    tools/generate-voice.sh --force               # regenerate everything selected
    tools/generate-voice.sh --prune               # delete orphan .fuz files and state entries
    tools/generate-voice.sh design --force        # regenerate the neutral base anchor (rare; see Moods)
    tools/generate-voice.sh design --mood warm    # design one mood's anchor
    tools/generate-voice.sh design --all-moods    # design every mood anchor that does not exist yet

The wrapper rebuilds `lines.json` through the records tool first, except for `check`, `--dry-run` and `design`, which
have no side effects and use the committed `lines.json`. `SKIP_MANIFEST=1` skips the rebuild for any command. After a run, open `build/voice/index.html` to listen to the lines
generated in that run (text, file name, seed, attempt, F0, speaker similarity).

A line is stale (and `check` and the records verifier report it) when it is missing, its text changed, its mood
changed, its mood's anchor sha changed, the Base model revision (`clone.revision`) changed, or its `.fuz` differs from
the recorded `fuzSha256`. Each take is checked for pitch (female F0 range) and speaker similarity, measured against
the line's mood anchor; up to three attempts are made (attempt k uses seed + k - 1) and the seed, attempt, `f0`,
`similarity` and `guardsOk` actually used are recorded in `state.json`.

## Guard failures

If no attempt passes the guards the best take is still written (so it can be listened to), `state.json` records
`"guardsOk": false`, and `tools/generate-voice.sh lines` exits non-zero. `check` and the records verifier then report
`<file> failed its pitch/speaker guards: reroll it or accept it`. Either reroll the line, or after listening accept
it by adding `"accepted": true` to its `state.json` entry (a failed entry with `accepted` true passes). An entry with
no `guardsOk` at all is also a problem: regenerate it or backfill the field.

## Moods

Every Nicole response has a mood, which picks the anchor clip the line is voiced from and the response's facial
`Emotion` and `EmotionValue`.

`tools/voice/nicole-moods.tsv` is the hand-edited mapping. Its columns are tab-separated:
`info_editor_id`, `response` (the response number), `mood` and `text`. The first non-comment row is the header
`info_editor_id<TAB>response<TAB>mood<TAB>text`; lines starting with `#` and blank lines are comments. To change a
line's mood, edit its `mood` cell and run `tools/generate-voice.sh` (the line goes stale: "mood changed"). When a
response's text changes, update the row's `text` to match (the records verifier checks it) and re-check the mood
still fits. Every Nicole response needs exactly one row naming a mood defined in `nicole.json`.

`voices/nicole.json` holds the mood definitions under `moods`. Each mood has `emotion` and `emotionValue` (the
response's Emotion, 0-100), `instruct` (the VoiceDesign delivery text appended to the base `design.instruct`),
`anchorText` (what the anchor says), `anchor` (path of its clip), `anchorSha256`, and the chosen design `seed` and
`similarity` to the base anchor. `clone.revision` is the Base model revision lines are cloned with.

**Rule for every Nicole line (ours and any other mod's lines voiced later):** her mood must not change within one
stretch of speech the player does not interrupt. It may change only after the player says something (picks a dialogue
choice or topic) or in a different conversation. So all responses of one INFO share one mood, and INFOs chained without
player input (an `InvisibleContinue` INFO and the Nicole INFOs of the topics it links to, transitively) share one mood.
A Blocking or force-greet line followed by the player's topic menu is fine. The records verifier checks both.

The per-mood clips are in `voices/nicole/anchors/<mood>.wav`; `voices/nicole/anchor.wav` is the neutral base anchor.

- `design --mood M` designs mood M's anchor from several VoiceDesign candidates, keeps the first that passes (F0 range,
  3-9 s, speaker similarity at least 0.90 to the base anchor) and records it in `nicole.json`. An existing anchor is
  kept unless `--force` is given. Changing an anchor makes that mood's lines stale.
- `design --all-moods` does that for every mood that has no anchor yet.
- `design --force` (no mood) regenerates only the neutral base anchor from `design`, and records its new sha. The
  `clinical` mood reuses the base anchor, so `design --force` also copies `anchor.wav` to `anchors/clinical.wav` and
  updates clinical's sha, seed and similarity in `nicole.json` automatically. Every line is stale afterwards.

## Rerolling a line

If a line sounds wrong, move its seed and regenerate just that file, then listen again:

    tools/generate-voice.sh --reroll goobelt_pu_goobelt_puregoo_00000960_1.fuz

The new seed is the seed recorded in `state.json` for that file plus `guards.maxAttempts` (falling back to the
current seed plus `maxAttempts` when there is no state), so no seed an earlier attempt used is reproduced. It is stored
in `seeds.json` (the default seed is derived from the voice, mood and text). Commit `seeds.json`, `state.json` and the
`.fuz`.

## Authoritative copies

The committed `.fuz` files and `state.json` are the authoritative copies; regenerating is a perceptual-equivalence
change, not a no-op diff. Model output is bit-identical for a given seed (bf16, default attention, RNG reseeded
before every generate call), so rerunning a line with the same seed reproduces `rawSha256` exactly. The `.lip` that
`LipGenerator.exe` writes is not byte-identical between runs, so `fuzSha256` (and the `.fuz`) may still change.
