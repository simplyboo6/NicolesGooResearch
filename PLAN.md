# Goo Resistant Chastity Belt — Plan & Status

Goal: an independent Skyrim SE/AE mod building on Devious Devices NG + Unforgiving Devices, delivering the three phases in `spec.md`. This folder is the future repo for the mod.

Current status: **nothing implemented yet**. Next session starts at Phase 0.

## Phases

- [ ] **Phase 0 — Tooling spike** (do this first, it de-risks everything)
  - Install .NET SDK (version Mutagen currently pins — check its GitHub), write the smallest Mutagen script that creates one throwaway ESP containing one armor record + one CObj, then read it back (round-trip) to prove the record pipeline works from Debian.
  - Prove local Papyrus compilation: the `IHateMyKite/PAPYRUS` repo bundles its own PapyrusCompiler; try running it under Wine (expected to work, **unverified**). If it works, local compile loop replaces the "push PR and wait for CI" iteration; CI stays as the final gate.
  - Extract `DeviousCurses_0.9.0.1.7z` (7zip already installed) and record its keyword/API surface (Phase 3 dependency).
  - Inventory UD's abadon entry path for an external hook (`UD_API`, `UD_ModEvents`, module manager) before writing the goo-block.
- [ ] **Phase 1 — Goo Resistant Chastity Belt** (`spec.md` Phase 1)
  - 3 armor forms now (GooResistant / LesserWarding / WardingGreater — Phase 3 evolves between them; copying all three up-front saves revisits).
  - Device render script per `../UnforgivingDevices/docs/RenderDeviceTemplate.psc`; inescapability implemented in the device's own script (no patching UD/DD).
  - Goo-block: intercept abadon plug/piercing spawning. Hook proven in Phase 0; ladder below.
  - Records via Mutagen: belt forms + keywords, Concentrated Goo ingredient, Soul Key item, two forge recipes (belt: Steel Chastity Belt + Concentrated Goo; key: Black Soul Gem + Iron Ingot), name + description text on the belt.
  - **Protect the belt via DD quest-device semantics (verified):** tag all three belt variants with `zad_QuestItem` — per `zadLibs.psc:5-14` it blocks *every* removal path of other mods (including UD's, which routes removals through `zad_QuestItem`/`UD_QuestKeywords` checks at `UD_CustomDevice_RenderScript.psc:1456`), not just DD's generic removers. Removal stays under *this* mod's control: only via `libs.RemoveQuestDevice(...)` with a custom removal-token keyword (must NOT be in `zadStandardKeywords`, `zadLibs.psc:510`), used by the Soul Key / Phase 3 destruction flows. Also register for the `DDI_Quest_SigTerm` event (framework cleanup signal, `zadLibs.psc:14`) as the using-QuestItem contract requires.
- [ ] **Phase 2 — "Goo Protection" quest** (`spec.md` Phase 2)
  - Mutagen: quest record, researcher NPC, hut interior, journal book, dialogue skeleton (simple INFO/QUST chains; flag voice/facegen-dependent polish as manual residue).
  - Scripts: stage logic, "wearing visible DD" detection via DDNG API for the NPC conversation prompt, recipe grant, researcher-sells-blueprints-for-Black-Soul-Gem flow.
- [ ] **Phase 3 — Belt evolution** (`spec.md` Phase 3)
  - Warding counter → notification → belt form swaps; integration keyed off Devious Curses keywords extracted in Phase 0.
  - Lesser/Greater Soul Key semantics (lesser reusable, greater destroyed on use), the "locks on a random device" removal side-effect, 2-week in-game crafting timer, researcher transformation (script side; her being in a belt requires outfit swap via script).
- [ ] **Phase 4 — Packaging & walkthrough**
  - FOMOD zipping (build from a clean tree), GitHub Actions workflow for this repo (clone UD's as the base recipe), `WALKTHROUGH.md` recording only the manual residue + play-test checklist.

## Decisions (fixed, don't relitigate without the user)

1. **Independent mod / new repo** — this folder; do not modify `UnforgivingDevices` or `DeviousDevicesNG` in place.
2. **Avoid changing other mods.** Mutagen reads other ESPs as read-only masters and writes only this mod's plugin. The only structural risk spot is the abadon goo-hook — see ladder below.
3. **Follow the existing repo's patterns**: device scripts extend UD's render-script chain; Papyrus style from neighboring scripts; CI recipes borrowed from UD/DDNG workflows.
4. Everything that *can* be automated is automated from Debian 13; the user runs Skyrim via MO2 (Proton side) for play-testing; agent reads `Papyrus.log` output from the Proton prefix when netting smoke-test results.

## Goo-block fallback ladder

- (a) External hook in UD's API/module events → no other-mod change. (Check in Phase 0.)
- (b) A monitor quest in *this* mod that listens for spawned abadon devices on the wearer and strips/blocks them — scripted, zero edits to other mods, accept small timing lag.
- (c) PR into `UnforgivingDevices` — LAST resort only, needs user approval as it violates rule 2.

## Known-unknowns to resolve in Phase 0

- Mutagen's Skyrim/AE flavor + version support and record-type coverage (quests/dialogue especially).
- PapyrusCompiler-under-Wine viability.
- UD abadon external hook availability.
- Devious Curses keyword names/effect semantics.
- Whether `zad_QuestItem` fully covers every UD MCM removal tool (user's "Magic Key et al.") — the framework header + UD's renderer check say yes for script paths, but Phase 0 should confirm the MCM-side removals route there too.
- `Devious Curses`'s semantics may also interact with quest-tagged devices (Phase 3 blocking must not fight our own removal flows) — check when extracting its files.
- Whether DD NG "inescapeable" behavior needs the DD plugin (C++ side) at all or is script-level — check `../DeviousDevicesNG` sources + the reviewed `UD_Patcher.psc:605` inescapable note.

## Verified context from the original session (believe this, re-verify if suspicious)

- Sibling repos (all `IHateMyKite/*`, branch `main`, no CI on UDN):
  - `../UnforgivingDevices` — Papyrus mod: 203 `.psc` in `Scripts/Source` (keep that dir flat), compile `-all`, `*.pex` gitignored but would ship in a working-tree FOMOD copy. Abadon ("goo") system lives in `UD_AbadonQuest_script`, `UD_AbadonPlug_RenderScript`, `UDAbadonPlugAppetizerMagEffectScript` etc. Device template: `docs/RenderDeviceTemplate.psc` (+ `PatchTemplate.psc`). `UD_Patcher.psc:605` references an "inescapable device" pattern.
  - `../UnforgivingDevicesNative` — the `UDNative` DLL the mod's Papyrus calls (registered as `UD_Native`, 131 scripts reference it). No CI; shipped DLL is the committed one.
  - `../DeviousDevicesNG` — DD NG: C++ plugin repo **plus** 52 Papyrus sources in `dist/scripts/source` and the framework ESP/ESM. Compiled PEX compiled with its own workflow; scripts use `zad*` naming.
  - `../IHateMyKite.github.io` — generated docs site (read-only for us).
- Compiles are Windows-only in CI (DDNG `windows-2022`, UD `windows-latest`); on this machine there is NO local compiler yet — that's what the Phase 0 Wine spike changes.
- `DeviousCurses_0.9.0.1.7z` (this folder) is **Devious Curses**, not Devious Devices NG — different mod; DDNG material is in the sibling repo.
- **Quest-device mechanics (verified in sources):** `ZadLibs.psc:5-14` + `:79` — `zad_QuestItem`-tagged devices cannot be removed by any mod except the owning mod/framework; `RemoveQuestDevice()` (`zadLibs.psc:500-521`) requires a per-mod `RemovalToken` keyword on the device that is not in `zadStandardKeywords` (`:510`); mods using the tag must register for the `DDI_Quest_SigTerm` cleanup event (`:14`); UD honors the same tags via `UD_CustomDevice_RenderScript.psc:1456-1462` + its own `UD_QuestKeywords` list.
- Tools on a fresh Debian box: `7zip` (was missing, now installed), .NET SDK + Wine (to install), MO2/Proton for the game (user side).

## Moving to a different PC (reproduction checklist)

1. Clone the four sibling repos above from `https://github.com/IHateMyKite/<name>.git` into the same parent folder as this one, same relative names.
2. Copy this entire folder as-is (it self-contains `spec.md`, this plan, the Devious Curses 7z, and `AGENTS.md`).
3. Install: `7zip`, .NET SDK, `wine` (+ winecfg X), your MO2 (Proton) game install with the prerequisite mods from `spec.md`'s requirements table (SexLab, OSL Aroused, DD 5.2, DD NG 0.3.0+, ConsoleUtil, UI Extensions, …).
4. Start a session **inside this folder** — `AGENTS.md` hands it the full state. Run Phase 0 first.
5. Record progress by ticking the checkboxes here and moving per-phase learnings into the "Verified context" list; keep those lists current so the next machine picks up cleanly.
