# Goo Resistant Chastity Belt — Plan & Status

Goal: an independent Skyrim SE/AE mod building on Devious Devices NG + Unforgiving Devices, delivering the three phases in `spec.md`. This folder is the mod's repo (local git repo on `main`, nothing pushed).

Current status: **nothing implemented yet**. Next session starts at Phase 0.

## Phases

- [ ] **Phase 0 — Tooling spike** (do this first, it de-risks everything)
  - Install .NET SDK (version Mutagen currently pins — check its GitHub), write the smallest Mutagen script that creates one throwaway ESP containing one armor record + one CObj, then read it back (round-trip) to prove the record pipeline works from Debian.
  - Live-run the local compile loop: install `mono-runtime` (+`wine` only if Mono fails), clone `IHateMyKite/PAPYRUS` into `GooResistantBelt/PAPYRUS` (gitignored here — do NOT let UD's CWD-relative BUILD_ALL.bat clone into a sibling repo: it runs `cd ..` from wherever it's invoked), then compile a trivial test script with `mono PAPYRUS/PapyrusCompiler.exe` and diff the PEX. Reuse of `papyrus.exe`/`PapyrusAssembler.exe` (native PE) would need Wine — only if Mono path fails.
  - Extract `DeviousCurses_0.9.0.1.7z` (7-Zip is installed; the Debian binary is `7zz`, there is no `7z`) and record its keyword/API surface (Phase 3 dependency):

    ```shell
    7zz x DeviousCurses_0.9.0.1.7z -oDeviousCurses_extracted/
    ```

  - Inventory BOTH goo entry paths for external hooks before writing the goo-block: (a) Abadon (the `UD_API.psc` facade exposes `UDAbadonQuest`/`UDCDmain`; modules derive from `UD_ModuleBase.psc`; UD publishes ad-hoc `SendModEvent` names — there is no `UD_ModEvents` script), (b) Purified Goo — different path: `UD_BlackGooBallScript.psc:24-25` routes to `UDRRM.LockAnyRandomRestrain` and `UD_PurifiedGoo_AME.psc:16` to `LockAllSuitableRestrains`; look inside `UD_RandomRestraintManager.psc` for an exclusion/slot-compat hook usable from outside UD.
- [ ] **Phase 1 — Goo Resistant Chastity Belt** (`spec.md` Phase 1)
  - 3 armor forms now (GooResistant / LesserWarding / WardingGreater — Phase 3 evolves between them; copying all three up-front saves revisits).
  - Device render script per `../UnforgivingDevices/docs/RenderDeviceTemplate.psc`; inescapability implemented in the device's own script (no patching UD/DD).
  - Goo-block: intercept abadon goo spawning plugs/genital piercings (`spec.md` Phase 1 scope) AND purified-goo random-restrain spawning (any device) — hooks chosen in Phase 0; ladder below. If abadon devices beyond the belt's slots should be blocked too, confirm scope with the user first.
  - Records via Mutagen: belt forms + keywords, Concentrated Goo ingredient, Soul Key item, two forge recipes (belt: Steel Chastity Belt + Concentrated Goo; key: Black Soul Gem + Iron Ingot), name + description text on the belt.
  - **Protect the belt via DD quest-device semantics (verified):** tag all three belt variants with `zad_QuestItem`. DD's removal API refuses to touch a `zad_QuestItem` device except via `libs.RemoveQuestDevice()` with a valid per-mod removal token (`../DeviousDevicesNG/dist/scripts/source/zadLibs.psc:408`, `zadLibs.psc:543-546`, `zadLibs.psc:560-563`, and the token check at `zadLibs.psc:510`); removal stays under THIS mod's control via the Soul Key / Phase-3 destruction flows. UD's removal path honours the same tags (`../UnforgivingDevices/Scripts/Source/UD_CustomDevice_RenderScript.psc:1456-1462` + its own `UD_QuestKeywords` list), which is what stops UD's Magic-Key style removals. Caveat: this is framework convention, not an engine-level block — a mod calling RemoveItem/UnequipItemEx directly bypasses it; safe against everything that goes through the DD API.
    - Register for the `DDI_Quest_SigTerm` event (`zadLibs.psc:14` — the framework strongly encourages a local termination path for QuestItem users, and encourages registering this event; neither is enforced; design for both anyway).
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
4. Everything that *can* be automated is automated from this Debian 12 (bookworm) box (Debian 13 works the same — the requirements are just 7-Zip, .NET SDK for Mutagen, and Mono for the local Papyrus loop; `wine` only if Mono fails); the user runs Skyrim via MO2 (Proton side) for play-testing; agent reads `Papyrus.log` output from the Proton prefix when netting smoke-test results.

## Goo-block fallback ladder

- (a) External hook in UD's API/module events → no other-mod change. (Check in Phase 0.)
- (b) A monitor quest in *this* mod that listens for spawned abadon devices on the wearer and strips/blocks them — scripted, zero edits to other mods, accept small timing lag.
- (c) PR into `UnforgivingDevices` only as a last resort, with user approval — it violates rule 2.

## Known-unknowns to resolve in Phase 0

- Mutagen's Skyrim/AE flavor + version support and record-type coverage (quests/dialogue especially).
- Live-run validation of `mono PapyrusCompiler.exe` (compiler bundles are managed .NET, CLR v2.0.50727 — PE-probe verified 2026-11-02, so Mono should suffice; Wine+dotnet35 is the fallback; `wine`/`mono` not yet installed, needs `sudo apt install mono-runtime`).
- UD abadon external hook availability.
- Devious Curses keyword names/effect semantics.
- Whether `zad_QuestItem` fully covers every UD MCM removal tool (user's "Magic Key et al.") — the framework header + UD's renderer check say yes for script paths, but Phase 0 should confirm the MCM-side removals route there too.
- `Devious Curses`'s semantics may also interact with quest-tagged devices (Phase 3 blocking must not fight our own removal flows) — check when extracting its files.
- Whether DD NG "inescapable" behavior needs the DD plugin (C++ side) at all or is script-level — check `../DeviousDevicesNG` sources; note UD's patcher has a COMMENTED-OUT branch (`UD_Patcher.psc:604-606` — zeroes `UD_durability_damage_base` when BaseEscapeChance is 0, i.e. in UD "inescapable" is a durability concept) — treat as a hint, not a working pattern.

## Verified context from the original session (believe this, re-verify if suspicious)

- Sibling repos (all `IHateMyKite/*`, branch `main`, no CI on UDN):
  - `../UnforgivingDevices` — Papyrus mod: 203 `.psc` in `Scripts/Source` (keep that dir flat), compile `-all`, `*.pex` gitignored but would ship in a working-tree FOMOD copy. Abadon ("goo") system lives in `UD_AbadonQuest_script`, `UD_AbadonPlug_RenderScript`, `UDAbadonPlugAppetizerMagEffectScript` etc. Device template: `docs/RenderDeviceTemplate.psc` (+ `PatchTemplate.psc`). `UD_Patcher.psc:605` references an "inescapable device" pattern.
  - `../UnforgivingDevicesNative` — the `UDNative` DLL the mod's Papyrus calls (registered as `UD_Native`, 131 scripts reference it). No CI; shipped DLL is the committed one.
  - `../DeviousDevicesNG` — DD NG: C++ plugin repo **plus** 52 Papyrus sources in `dist/scripts/source` and the framework ESP/ESM. PEX are compiled by the `build-papyrus` job inside its `build.yml` (windows-2022, using `IHateMyKite/PapyrusSourcesDD`); scripts use `zad*` naming.
  - `../IHateMyKite.github.io` — generated docs site (read-only for us).
- C++ plugins are Windows-only builds (CI: DDNG `windows-2022`, UD `windows-latest`; UDNative has no CI). The bundled Papyrus compiler itself is managed .NET (CLR v2.0.50727, PE-probed 2026-11-02) → Mono/Wine-runnable locally; only native PEs (`papyrus.exe`, `PapyrusAssembler.exe`, possibly `AFKPexAnon.exe` — unverified for CLR) would need Wine. Mutagen is native Linux.
- `DeviousCurses_0.9.0.1.7z` (this folder) is **Devious Curses**, not Devious Devices NG — different mod; DDNG material is in the sibling repo.
- **Quest-device mechanics (verified in sources):** `zadLibs.psc:5-14` + `:79` — `zad_QuestItem`-tagged devices: DD's removal API refuses to remove (`:408`; tighten/untighten ditto `:543`,`:560`); removal only via RemoveQuestDevice + token; `RemoveQuestDevice()` (`zadLibs.psc:500-521`) requires a per-mod `RemovalToken` keyword on the device that is not in `zadStandardKeywords` (`:510`); mods using the tag are strongly encouraged to register for the `DDI_Quest_SigTerm` cleanup event (`:14`); UD honors the same tags via `UD_CustomDevice_RenderScript.psc:1456-1462` + its own `UD_QuestKeywords` list.
- Tools on a fresh Debian box: 7-Zip (binary `7zz`; was missing, now installed), `mono-runtime` + .NET SDK (to install; `wine` only if Mono fails), MO2/Proton for the game and GUI tools (user side).

## Moving to a different PC (reproduction checklist)

1. Clone the four sibling repos above from `https://github.com/IHateMyKite/<name>.git` into the same parent folder as this one, same relative names.
2. Copy this entire folder as-is (it self-contains `spec.md`, this plan, the Devious Curses 7z, and `AGENTS.md`).
   The workspace-level `AGENTS.md` snapshot is already inside this repo as `WORKSPACE.md`; place a copy of it at the new parent folder **as `AGENTS.md`** (beside the cloned sibling repos) so sessions starting there load it.
3. Install: 7-Zip (binary `7zz`), Mono (`mono-runtime`) for the local Papyrus loop, .NET SDK for Mutagen; `wine` only if Mono fails; your MO2 (Proton) game install with the prerequisite mods from `../UnforgivingDevices/README.md`'s "Required/optional mods" table (that table is UD's own — `spec.md` lists none — and predates DDNG's current `0_4_3` release; verify versions).
4. Start a session **inside this folder** — `AGENTS.md` hands it the full state. Run Phase 0 first.
5. Record progress by ticking the checkboxes here and moving per-phase learnings into the "Verified context" list; keep those lists current so the next machine picks up cleanly.
