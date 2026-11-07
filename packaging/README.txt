Goo-Steel Chastity Belt — Phase 2 test build @VERSION@
=====================================================

Install: add this archive/folder in MO2 and enable it after:
  Skyrim.esm
  SexLab.esm
  Devious Devices - Assets.esm
  Devious Devices - Integration.esm
  Devious Devices - Expansion.esm   (assets only; not a master)
  UnforgivingDevices.esp
  Devious Curses.esp                (optional; visibility, and the Warded ward charm)

Required Devious Devices files: the Goo-Steel textures, the Warded items' ground/inventory
models and the worn meshes all come from an installed Devious Devices that contains
`textures/devious/devices/Naaitsab/lustrous/` and `meshes/devious/devices/*_go.nif` (present in
the Devious Devices SE/AE 5.2 mod; not in the DD NG mod on its own). This package ships no
copies of them.

Upgrading from 0.3.50 or earlier: if a save holds the removed Belt of Lesser Warding or Belt of
Warding (Greater), remove them before loading this build. FormIDs 0x805-0x808 now belong to the
Warded belt and bra.

Contents:
  GooBelt.esp
  docs/manual-ck-residue.md
  docs/manual-shack-placement.md
  Scripts/GooBelt_InitScript.pex
  Scripts/GooBelt_BeltRenderScript.pex
  Scripts/GooBelt_BraRenderScript.pex
  Scripts/GooBelt_CollarRenderScript.pex
  Scripts/GooBelt_EquipScript.pex
  Scripts/GooBelt_GuardMonitorScript.pex
  Scripts/GooBelt_WardedMonitorScript.pex
  Scripts/GooBelt_WardedPlayerAlias.pex
  Scripts/GooBelt_QuestController.pex
  Scripts/GooBelt_JournalScript.pex
  Scripts/GooBelt_NicoleScript.pex
  seq/GooBelt.seq
  meshes/actors/character/facegendata/facegeom/GooBelt.esp/00000811.nif
  textures/actors/character/facegendata/facetint/GooBelt.esp/00000811.dds
  Scripts/TIF_GooBelt_GuardComment.pex
  Scripts/TIF_GooBelt_Wylandriah.pex
  Scripts/TIF_GooBelt_Nicole.pex
  Scripts/TIF_GooBelt_NicoleBra.pex
  Scripts/TIF_GooBelt_NicoleEatGoo.pex
  Scripts/TIF_GooBelt_NicoleGooDone.pex
  Scripts/TIF_GooBelt_NicoleLater.pex
  textures/goobelt/warded1/belt_wards_{d,n,em}.dds
  textures/goobelt/warded1/bra_wards_{d,n,em}.dds
  textures/goobelt/warded1/collar_ward_{d,n,em}.dds

Phase 2:
- Generic guards comment when the player is visibly wearing Devious Devices.
- The main "Goo Protection" quest is hidden until that comment is overheard.
- Wylandriah in Riften points the player to Nicole's exterior farmhouse near
  Yngol Barrow. The house, furniture, journal, and Nicole are static references
  in the wilderness cell override and interior cell; they are not spawned at
  runtime.
- The house contains a smelter, forge, enchanting table, desk, and Nicole's
  journal.
- Reading the journal unlocks the belt recipe.
- Equipping the belt enables Nicole and adds the unmarked "Find a way to remove
  the belt" objective.
- Nicole uses a custom Alteration/Conjuration/Restoration class and combat
  style, levels with the player, and follows a daily routine: forge 08:00-14:00,
  smelter 14:00-20:00, eats/relaxes inside 20:00-00:00, and sleeps inside
  00:00-08:00. She does not lock the house door.
- Nicole sells the actual Soul Key repeatedly for 1 Black Soul Gem + 500 gold.
- At stage 70+, Nicole can unlock the Goo-Steel Chastity Bra recipe. The bra is
  female-only, inescapable, Soul Key-removable, and blocks only other bras and
  nipple piercings; plugs and genital piercings remain belt-only.
- Nicole's belt cannot be kept by pickpocketing; theft is reverted and she
  re-equips it.
- The Phase 1 Soul Key forge recipe is removed.
- Console-spawned Warded Goo-Steel Chastity Belt, Bra and Collar (fire-orange runes). Same
  behaviour as the Goo-Steel belt and bra (Soul Lock, inescapable); the collar blocks only
  collars. They are not craftable, have no dialogue, and the Warded belt does not advance the
  Goo Protection quest.
- Ward charm: while any Warded piece is locked on the player, a Devious Curses Warding Charm
  appears in the inventory (quest-flagged, so it cannot be dropped or sold). It is what
  Devious Curses uses to ward chest traps; each trap is warded without a net charm loss, and
  the charm is taken back after the last Warded piece is removed. Needs Devious Curses.esp;
  without it nothing happens.
- Removal lockout: equipping a Warded belt over a plug or genital piercing, or a Warded bra over a
  nipple piercing, seals every Warded piece worn (collar included) for 1 to 3.5 game days (one roll per
  equip) times the blocked devices beneath, up to 14 days with all four, added to any lockout already running. While sealed the Locks button is hidden, the
  key, lockpick and repair minigames are unavailable and the Soul Key cannot remove the piece.
  When it ends a notification says so; the Soul Key is still required to remove the piece. A
  plain piece, or the collar alone, starts no lockout. The Goo-Steel items are unaffected.

Manual residue for this build:
- The generated `seq/GooBelt.seq` is included in this package; it is produced by
  `tools/GooBelt.Records` and covers the init, guard monitor, Warded monitor, quest controller, journal, and dialogue fragments
  quests.
- Exterior navmesh, Nicole's exported-face appearance and normal movement speed, and Nicole
  AI/belt/pickpocket checks are conditional: see `docs/manual-ck-residue.md`.
- Voice uses Fuz Ro D-oh or bundled silent voice files.

Full test plan: TESTPLAN.txt
Log: .../Documents/My Games/Skyrim Special Edition/Logs/Script/Papyrus.0.log

Quick smoke test
----------------
1. Load a save with a visible Devious Device equipped. A generic guard should
   comment; the journal should NOT show Goo Protection before that comment.
2. Follow the objective to Wylandriah in Riften, then to the farmhouse near
   Yngol Barrow.
3. Read Nicole's journal on the desk inside the house. The belt recipe should
   unlock; the Soul Key recipe must NOT appear at a forge.
4. Craft and equip the belt. The quest should update to "Find a way to remove
   the belt" with no marker; Nicole should appear.
5. Buy a Soul Key from Nicole. Confirm 1 Black Soul Gem and 500 gold are removed
   and one Soul Key is added. Repeat the purchase.
6. At stage 70+, ask Nicole about the goo-steel chastity bra, craft it at a forge,
   equip it, and confirm it blocks a second bra and nipple piercings but not plugs
   or genital piercings. Remove it with the Soul Key.
7. Save, reload, and confirm quest stage, Nicole, the bra recipe, and repeat
   purchases persist.
8. Warded set: run `help "Warded Goo-Steel" 4` in the console and `player.additem <id> 1` for
   each of the belt, bra and collar (the load-order prefix varies, so use the IDs the console
   prints). Equip each, check the runes, and remove each with the Soul Key. See TESTPLAN.txt W1-W5.
9. Check Papyrus.log for GooBelt errors.
