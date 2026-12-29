# Nicole's Goo Research — Specification

This is the authoritative requirements document for the mod. Implementation status, evidence,
and open task tracking live in `PLAN.md`.

The mod is an independent Skyrim SE/AE add-on built on **Devious Devices NG** and
**Unforgiving Devices**, with **Devious Curses** support for the Warded set. It must not modify those
mods in place. All record edits go into this mod's own plugin; other plugins are read-only
sources.

## Index

| File | Contents |
| --- | --- |
| [conventions.md](conventions.md) | Build and packaging contract, manual CK residue, packaging, record and FormID conventions, verification policy. |
| [mcm.md](mcm.md) | The SkyUI MCM: implant, quest and debug options, per-save storage and the one-second implant ticker. |
| [npcs-and-places.md](npcs-and-places.md) | Wylandriah, Nicole, Nicole's backstory and the farmhouse. |
| [devices/goo-steel.md](devices/goo-steel.md) | The Goo-Steel Chastity Belt, the Goo-Steel Chastity Bra and the Soul Key. |
| [devices/warded.md](devices/warded.md) | The Warded Goo-Steel set, warding scope, the removal lockout and put-back of covered devices. |
| [devices/soul-goo.md](devices/soul-goo.md) | The Soul-Goo set: armored sets, enchanting, mechanics, monitor and covered devices. |
| [devices/bondage-mode.md](devices/bondage-mode.md) | The Soul-Goo large ball gag and bondage mode. |
| [devices/implant.md](devices/implant.md) | The slotless Dwemer Implant: acquired from the Alftand chest or console/debug, manual and auto pleasure, auto shock, high-arousal mode, belt-sealed controls and the three Fortify effects it carries. |
| [devices/autonomous-master.md](devices/autonomous-master.md) | The Autonomous Master: a text-only implant contract with a mandatory belt and built-in invisible plugs, strictness and confinement options, tasks, denial and rewards. |
| [quests/goo-protection.md](quests/goo-protection.md) | The Goo Protection quest: decisions, stages, dialogue style, journal, key sale, contract and acceptance. |
| [quests/goo-evolution.md](quests/goo-evolution.md) | The Goo Evolution quest. |
| [quests/trapped-in-wards.md](quests/trapped-in-wards.md) | The Trapped in Wards quest. |
| [quests/the-pure-goo-belt.md](quests/the-pure-goo-belt.md) | The Pure Goo Belt quest: the Soul-Goo belt test, the doubled magic threshold, the Black Soul-Goo belt recipe and Nicole's Soul-Goo outfit. |
| [quests/the-pure-goo-suit.md](quests/the-pure-goo-suit.md) | The Pure Goo Suit quest: the ruin field test with Nicole as a temporary companion, her Red Soul-Goo outfit, the 24 armored Soul-Goo recipes and Nicole as a vanilla follower. |
| [quests/dwemer-control.md](quests/dwemer-control.md) | Dwemer Control: the post-Pure-Goo-Suit research question and the earlier found-first implant conversation, the Alftand Animonculory chest, the visible quest and the three Fortify effects carried by the Dwemer Implant. |
| [quests/nicoles-ring.md](quests/nicoles-ring.md) | Nicole's Ring: marrying Nicole after 14 days together, the vanilla ceremony and spouse lines, her permanent ring, the player's control of her devices, and the protection watcher. |

## Scope

1. **Goo-Steel Chastity Belt:** the belt, its key, its inescapability, and its goo
   blocking.
2. **Goo Protection quest:** the guard prompt, Wylandriah, Nicole's farmhouse, the journal,
   the gated belt recipe, the repeatable Soul Key sale, and the optional post-quest Goo-Steel
   Chastity Bra.
3. **Belt evolution:** the Warded Goo-Steel set, the Goo Evolution quest and the
   Trapped in Wards quest.
4. **Packaging and walkthrough:** FOMOD packaging, CI, and the player walkthrough.
5. **Marriage:** Nicole's Ring: the proposal, the vanilla wedding and spouse features,
   the ring and its control of Nicole's devices.
6. **Dwemer Implant:** a slotless implant acquired from the Alftand Animonculory chest or the
   console/debug path, with manual, auto-pleasure, auto-shock and high-arousal modes; a worn
   chastity belt seals its removal and controls; it carries one constant "Dwemer Implant"
   enchantment with three visible Fortify effects (+50 Health, Magicka and Stamina).
7. **Autonomous Master:** a text-only implant contract with start-time options, strictness and
   confinement, six tasks, denial and earned orgasms, a mandatory belt with built-in invisible
   plugs, Steel-set integration and a gold deactivation reward.
8. **Dwemer Control:** the post-Pure-Goo-Suit research question, the Alftand chest, the
   found-first implant conversation and the visible quest that completes after Nicole examines the implant.

## Dependencies and compatibility

- **Required:** Skyrim SE/AE including the Dawnguard and Dragonborn DLC (both are masters),
  SKSE64, PapyrusUtil (`StorageUtil`), SexLab (a master; no script calls it), Devious Devices NG with the DD SE/AE 5.2
  assets (`zadLibs`, `zadNativeFunctions`), Unforgiving Devices (`UDCustomDeviceMain`), and Fuz Ro D-oh (silent lines for the guards and Wylandriah: their added lines have no voice files and need it to play; Nicole's lines are voiced). Address Library for SKSE Plugins
  is needed directly only by the optional tempering plugin ([Tempering](devices/soul-goo.md#tempering-optional)).
- **Masters, in order:** `Skyrim.esm`, `Dawnguard.esm`, `Dragonborn.esm`, `SexLab.esm`,
  `Devious Devices - Assets.esm`, `Devious Devices - Integration.esm`,
  `Devious Devices - Expansion.esm` (the DD NG version, for the Black Soul-Goo
  items, [Soul-Goo set](devices/soul-goo.md#soul-goo-set); also a master of Unforgiving Devices), `UnforgivingDevices.esp`.
  Nicole's Ring adds `HearthFires.esm` between `Dawnguard.esm` and `Dragonborn.esm`
  ([Nicole's Ring](quests/nicoles-ring.md#dependencies)).
- **Optional:** Devious Curses (soft dependency: the plugin does not master it, and runtime code
  guards use of it with `Game.GetModByName("Devious Curses.esp") != 255`); KS Hairdos SSE (soft dependency: `GooBelt.esp` does not master `KS Hairdo's.esp`; the FOMOD step "Nicole's hair" offers "Vanilla hair" (selected by default unless `KS Hairdo's.esp` is active) or "KS Hairdos hair" (selected by default when it is), which installs the optional patch `GooBelt - KS Hair.esp`, a records-only override giving Nicole the KS hair "0Nomi"; the patch masters `KS Hairdo's.esp`); powerofthree's Papyrus Extender (puts back plugs and piercings removed from
  under the Warded belt and bra, [put-back](devices/warded.md#covered-devices-are-put-back); also the Devious Interests
  compatibility of the armored catsuits, see [Soul-Goo](devices/soul-goo.md)); Devious Interests (soft dependency, guarded with
  `Game.GetModByName("DeviousInterests.esp") != 255`; it only enables the ArmorCuirass hide of the armored catsuits); Nether's Follower Framework
  (soft dependency, guarded with `Game.GetModByName("nwsFollowerFramework.esp") != 255`; its Elope and Divorce paths,
  [Nicole's Ring](quests/nicoles-ring.md#nff-paths); Nicole's voice for NFF: optional installer choice, needs `nwsFollowerFramework.esp`);
  Devious Lore (Nicole's voice for Devious Lore: optional installer choice, needs `Devious Lore.esp`); SexLab Romance (Nicole's voice
  for SexLab Romance: optional installer choice, needs `SexLab Romance.esp`). Unforgiving Devices is required, and its Nicole lines
  have their own optional installer voice choice; Nicole's own lines are an optional "Core voice" choice as well
  ([voice options](npcs-and-places.md#nicoles-voice-for-other-mods)).
- **No other-mod edits:** do not edit the UnforgivingDevices, DeviousDevicesNG, or Devious
  Curses checkouts, or any other external mod. The only intended fallback that would
  touch another mod is a PR into Unforgiving Devices, and only with explicit user approval.
- The belt is **female-only**. The worn model has no male variant.
- **License:** MIT ([LICENSE](../../LICENSE)); see the README's License section for what it does not cover.

## Related Detail Documents

- `docs/custom-texture.md` — texture/ArmorAddon research, the Lustrous Black base, and the
  future-editing workflow.
- `docs/manual-ck-residue.md` — definition, residue, and the CK/SSEEdit process.
- `docs/ck-nicole-face.md` — Nicole's exported-face workflow and Speed Mult.
- `docs/ck-reference.md` — CK placement, farmhouse exterior/interior, navmesh, the source-owned
  house location and map-marker binding, and the manual-source/build-merge workflow.
- `assets/ck/README.md` — the manual CK source layout.
- `BUILDING.md` — build commands and prerequisites.
- `PLAN.md` — implementation status, evidence, known-unknowns, and feature checklists.
- Git history (`git log`, `git show`) — version and build history and historical justifications.
- `AGENTS.md` — the batch/verification loop contract and review policy.
- `docs/mutagen-notes.md` — verified Mutagen/record-tool facts and focused inspection commands.
- `packaging/TESTPLAN.txt` — the shipped ~35-minute smoke test; `docs/testplan-full.txt` — the detailed regression plan (test IDs) and debug/console commands
  (rendered into release packages).

## References

- [Quest Data Tab](https://ck.uesp.net/wiki/Quest_Data_Tab) — quest type None, Start Game
  Enabled, SEQ requirement.
- [SEQ format reference](https://github.com/Avick3110/houseCARL/pull/91).
- [CK navmesh guidance](https://skyrimck.uesp.net/wiki/Category:Navmesh).
- [NAVCUT](https://skyrimck.uesp.net/wiki/NAVCUT).
- [xEdit deleted-navmesh tool](https://www.nexusmods.com/skyrimspecialedition/mods/89312).
- [Template Data](https://skyrimck.uesp.net/wiki/Template_Data).
- [Bethesda Tutorial: Dialogue](https://ck.uesp.net/wiki/Bethesda_Tutorial_Dialogue) — response
  text limit and dialogue structure.
- [Topic Info](https://skyrimck.uesp.net/wiki/Topic_Info) — multiple responses per Info.
- [Extended dialogue length tutorial](https://www.nexusmods.com/skyrim/mods/30423) — default
  80-character player-topic limit.
- [Fuz Ro D-oh](https://www.nexusmods.com/skyrimspecialedition/mods/15109).
