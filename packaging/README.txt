Goo Resistant Chastity Belt — Phase 2 test build @VERSION@
==========================================================

Install: add this archive/folder in MO2 and enable it after:
  Skyrim.esm
  SexLab.esm
  Devious Devices - Assets.esm
  Devious Devices - Integration.esm
  Devious Devices - Expansion.esm   (assets only; not a master)
  UnforgivingDevices.esp
  Devious Curses.esp                (optional soft dependency for visibility)

Contents:
  GooBelt.esp
  docs/manual-ck-residue.md
  Scripts/GooBelt_InitScript.pex
  Scripts/GooBelt_BeltRenderScript.pex
  Scripts/GooBelt_EquipScript.pex
  Scripts/GooBelt_GuardMonitorScript.pex
  Scripts/GooBelt_QuestController.pex
  Scripts/GooBelt_JournalScript.pex
  seq/GooBelt.seq
  Scripts/TIF_GooBelt_GuardComment.pex
  Scripts/TIF_GooBelt_Wylandriah.pex
  Scripts/TIF_GooBelt_Nicole.pex
  meshes/goobelt/beltPadded_go_black.nif
  textures/goobelt/latex_2/belt_latex_d.dds
  textures/goobelt/latex_2/belt_latex_n.dds
  textures/goobelt/latex_2/belt_latex_em.dds
  textures/goobelt/latex_2/zad_chitin_e_001.dds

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
  style, levels with the player, and sandboxes around the farmhouse.
- Nicole sells the actual Soul Key repeatedly for 1 Black Soul Gem + 500 gold.
- Nicole's belt cannot be kept by pickpocketing; theft is reverted and she
  re-equips it.
- The Phase 1 Soul Key forge recipe is removed.

Manual residue for this build:
- The generated `seq/GooBelt.seq` is included in this package; it is produced by
  `tools/GooBelt.Records` and covers the init, guard monitor, quest controller, journal, and dialogue fragments
  quests.
- Exterior navmesh, Nicole facegen, and Nicole AI/belt/pickpocket checks are
  conditional: see `docs/manual-ck-residue.md`.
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
6. Save, reload, and confirm quest stage, Nicole, and repeat purchases persist.
7. Check Papyrus.log for GooBelt errors.
