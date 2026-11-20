# Nicole's Goo Research — Specification

This is the authoritative requirements document for the mod. Implementation status, evidence,
and open task tracking live in `PLAN.md`.

The mod is an independent Skyrim SE/AE add-on built on **Devious Devices NG** and
**Unforgiving Devices**, with **Devious Curses** support in Phase 3. It must not modify those
mods in place. All record edits go into this mod's own plugin; other plugins are read-only
sources.

## Index

| File | Contents |
| --- | --- |
| [conventions.md](conventions.md) | Build and packaging contract, manual CK residue, Phase 4 packaging, record and FormID conventions, verification policy. |
| [npcs-and-places.md](npcs-and-places.md) | Wylandriah, Nicole, Nicole's backstory and the farmhouse. |
| [devices/goo-steel.md](devices/goo-steel.md) | The Goo-Steel Chastity Belt (Phase 1), the Goo-Steel Chastity Bra and the Soul Key. |
| [devices/warded.md](devices/warded.md) | The Warded Goo-Steel set, warding scope, the removal lockout and put-back of covered devices. |
| [devices/soul-goo.md](devices/soul-goo.md) | The Soul-Goo set: armored sets, enchanting, mechanics, monitor and covered devices. |
| [devices/bondage-mode.md](devices/bondage-mode.md) | The Black Soul-Goo Panel Gag and bondage mode. |
| [quests/goo-protection.md](quests/goo-protection.md) | The Goo Protection quest (Phase 2): decisions, stages, dialogue style, journal, key sale, contract and acceptance. |
| [quests/goo-evolution.md](quests/goo-evolution.md) | The Goo Evolution quest (Phase 3). |
| [quests/trapped-in-wards.md](quests/trapped-in-wards.md) | The Trapped in Wards quest (Phase 3). |
| [quests/the-pure-goo-belt.md](quests/the-pure-goo-belt.md) | The Pure Goo Belt quest (implemented, acceptance pending): the Soul-Goo belt test, the doubled magic threshold, the Black Soul-Goo belt recipe and Nicole's Soul-Goo outfit. |
| [quests/the-pure-goo-suit.md](quests/the-pure-goo-suit.md) | The Pure Goo Suit quest (implemented, acceptance pending): the ruin field test with Nicole as a temporary companion, her Red Soul-Goo outfit, the 24 armored Soul-Goo recipes and Nicole as a vanilla follower. |

## Phases

1. **Phase 1 — Goo-Steel Chastity Belt:** the belt, its key, its inescapability, and its goo
   blocking.
2. **Phase 2 — Goo Protection quest:** the guard prompt, Wylandriah, Nicole's farmhouse, the journal,
   the gated belt recipe, the repeatable Soul Key sale, and the optional post-quest Goo-Steel
   Chastity Bra.
3. **Phase 3 — Belt evolution:** the Warded Goo-Steel set, the Goo Evolution quest and the
   Trapped in Wards quest.
4. **Phase 4 — Packaging and walkthrough:** FOMOD packaging, CI, and the player walkthrough.

Phase 3 (the Warded set, ward charm, removal lockout, Goo Evolution and Trapped in Wards) is implemented and awaiting in-game acceptance. Phase 4 covers packaging and the player walkthrough.

### Phase 3 — Belt Evolution


Implemented; in-game acceptance is pending.

## Dependencies and compatibility

- **Required:** Skyrim SE/AE including the Dawnguard and Dragonborn DLC (both are masters),
  SKSE64 with Address Library, PapyrusUtil, SexLab, Devious Devices NG with the DD SE/AE 5.2
  assets, and Unforgiving Devices.
- **Masters, in order:** `Skyrim.esm`, `Dawnguard.esm`, `Dragonborn.esm`, `SexLab.esm`,
  `Devious Devices - Assets.esm`, `Devious Devices - Integration.esm`,
  `Devious Devices - Expansion.esm` (since 0.3.86; the DD NG version, for the Black Soul-Goo
  items, [Soul-Goo set](devices/soul-goo.md#soul-goo-set); also a master of Unforgiving Devices), `UnforgivingDevices.esp`.
- **Optional:** Devious Curses (soft dependency: the plugin does not master it, and runtime code
  guards use of it with `Game.GetModByName("Devious Curses.esp") != 255`); Fuz Ro D-oh (covers
  the unvoiced Wylandriah and guard lines; Nicole's lines are voiced); powerofthree's Papyrus Extender (puts back plugs and piercings removed from
  under the Warded belt and bra, [put-back](devices/warded.md#covered-devices-are-put-back)).
- **No other-mod edits:** do not edit the UnforgivingDevices, DeviousDevicesNG, or Devious
  Curses checkouts, or any other external mod. The only intended fallback that would
  touch another mod is a PR into Unforgiving Devices, and only with explicit user approval.
- The belt is **female-only**. The worn model has no male variant by user decision.
- Saves from before 0.3.110 are not supported (old-save compatibility code was removed). Phase 2
  disables the key forge recipe but does not invalidate already-owned keys.

## Open questions

Open:

- Whether the earlier idea that the Goo-Steel belt can be struggled out of, destroying it, still
  applies.

Resolved:

- Chest and lock warding uses Devious Curses' charm check ([Warding scope](devices/warded.md#warding-scope)).
- The threshold and counted schools; Nicole declines to start while any restraint is worn; the
  Warded recipes; Nicole keeps her robes on; Trapped in Wards holds the first lockout until the
  player talks to her; the cuffs act like the collar ([Goo Evolution quest](quests/goo-evolution.md#goo-evolution-quest) to [Warded cuffs](devices/warded.md#warded-cuffs)). The soul gem step is the
  Warded recipes' filled Black Soul Gem, and Nicole hands over no collar. The player can still
  craft the Goo-Steel items with their existing recipes.
- Only the Warded belt and bra start or extend the lockout. The Warded collar and cuffs and the
  Goo-Steel belt, Goo-Steel bra and evolving belt obey it only (sealed, never counting). The
  lockout counts devices before the rendered device is
  equipped, and the Soul Key cannot bypass it ([Removal lockout](devices/warded.md#removal-lockout)). Counting (`GetWornDeviceFuzzyMatch`) is
  verified in game for three separate belt devices and a nipple piercing; only Plug (Pair)
  counting once is unverified (that test was skipped).
- Evolution and Nicole's removal of the Warded belt authorize `unlockRestrain` through the player
  StorageUtil flag `GooBelt_RemovalAuthorized` plus the evolution flag, on the belts only ([Inescapability and removal](devices/goo-steel.md#inescapability-and-removal),
  [Goo Evolution quest](quests/goo-evolution.md#goo-evolution-quest)).

## Related Detail Documents

- `docs/custom-texture.md` — texture/ArmorAddon research, the Lustrous Black base, and the
  future-editing workflow.
- `docs/manual-ck-residue.md` — definition, residue, and the CK/SSEEdit process.
- `docs/ck-nicole-face.md` — Nicole's exported-face workflow and Speed Mult.
- `docs/ck-reference.md` — CK placement, farmhouse exterior/interior, navmesh, the source-owned
  house location and map-marker binding, and the manual-source/build-merge workflow.
- `assets/ck/README.md` — the manual CK source layout.
- `BUILDING.md` — build commands and prerequisites.
- `PLAN.md` — implementation status, evidence, known-unknowns, and phase checklists.
- `CHANGELOG.md` — version and build history.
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
