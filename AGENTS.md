# AGENTS.md — Goo Resistant Chastity Belt

Independent Skyrim SE/AE mod (this folder is the mod's repo, initialised locally on branch `main`, not yet pushed) delivering the three phases of `spec.md`: the Goo Resistant Chastity Belt, the "Goo Protection" quest, and the belt-evolution/Soul Key arc (three spec phases, plus a Phase 4 packaging step per PLAN.md). Built on Devious Devices NG + Unforgiving Devices, with Devious Curses upon Phase 3 (the spec calls it "Devious Curses NG"; the 7z in this folder is Devious Curses 0.9.0.1's UD-integration build — same mod).

## Read first

1. `spec.md` — the requirements (phases 1–3).
2. `PLAN.md` — current plan, phase checklist, decisions, known-unknowns, and the **verified context** list. Follow it; keep its checkboxes/status current and append newly verified facts you learn (with `file:line` evidence).
3. `WORKSPACE.md` — in-repo snapshot of the workspace-level AGENTS.md: sibling-repo build/CI/release facts. Keep it in sync when the workspace layout changes.

## Environment

- Host: **Debian 12 (bookworm), no Windows toolchain here.** No local compiler installed yet (`wine`, `mono`, `dotnet` all absent) — CI (UD and DDNG compile on push to `main`; UDN has no CI) is the current gate, but the bundled `IHateMyKite/PAPYRUS` compiler is managed .NET (CLR v2.0.50727, PE-probe verified), so a local `mono PapyrusCompiler.exe` loop should work — Phase 0 spike must live-run it before we rely on it.
- Record editing via **Mutagen** (C#/.NET, runs natively on Linux; per plan decision). Verify its Skyrim flavour/version support before relying on it (Phase 0).
- 7-Zip installed (binary `7zz` on Debian; needed for `DeviousCurses_0.9.0.1.7z` in this folder).
- The user runs the game themselves via MO2 (Proton) — play-testing is a user task; generate play-test checklists for that. Reading `Papyrus.log` from the Proton prefix is fair game for smoke-testing.

## Hard rules

- **Don't modify other mods.** `zad_QuestItem` semantics + our own device scripts should make the belt self-contained; the goo-block hook goes through the fallback ladder in `PLAN.md` (UD API hook → monitor quest → PR into UD only as a last resort, with user approval).
- Record edits go only into this mod's plugin (Mutagen reads other ESPs read-only).
- Don't edit `../UnforgivingDevices`, `../DeviousDevicesNG`, etc. directly.
- Follow UD/DD conventions explicitly documented in the sibling repos: device scripts via `../UnforgivingDevices/docs/RenderDeviceTemplate.psc`; keep our own `Scripts/Source` flat; quest devices tagged per `zadLibs` rules (see PLAN.md verified context).
- **Keep `PLAN.md` updated as work goes.** It is the handoff source of truth: tick phase checkboxes when completed, append newly verified facts (with `file:line` evidence) to the Verified context list, move resolved items out of Known-unknowns, and refresh "Current status" at the end of every session.

## Workflow

- Old branch hygiene doesn't apply — this repo starts fresh (`git init` already done; `main` branch, nothing pushed).
- Any claim about library/API behavior from a review, doc, or memory gets verified against the sources or a minimal dead-simple script before code depends on it ("reasoned, unverified" claims must be labeled as such).
- Each phase round ends with: plan checkboxes updated, verification evidence recorded, and manual residue listed for the user (CK polish, in-game testing).
- When done with a chunk, use the reviewer flow: review the diff → one fix round → re-review; anything unresolved gets surfaced to the user as an open finding, and snapshotted into `PLAN.md`'s "Known-unknowns" so nothing silently disappears.

## Current status

Phase 0 not started; nothing implemented. `DeviousCurses_0.9.0.1.7z` = Devious Curses (NOT Devious Devices NG — that lives in `../DeviousDevicesNG`). Next meaningful step = Phase 0 tooling spike per `PLAN.md`.
