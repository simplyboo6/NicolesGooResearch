Nicole's Goo Research — test build @VERSION@
==============================================

Requires: SKSE64, PapyrusUtil, SexLab, Devious Devices NG (plus the Devious Devices SE/AE 5.2 assets, below)
and Unforgiving Devices. Address Library for SKSE Plugins is needed by the optional Tempering plugin (below); Devious
Devices NG and Unforgiving Devices normally need it as well. Dawnguard.esm, HearthFires.esm and Dragonborn.esm are also
masters; they ship with every Skyrim SE/AE install.

Install: add this archive in MO2 (mod name "Nicole's Goo Research"). A FOMOD installer opens with three
pages. Page 1, "Nicole's hair":
  Vanilla hair             Nicole keeps her vanilla hairstyle. Nothing extra is installed. Selected by default
                           unless KS Hairdo's.esp is active.
  KS Hairdos hair          Gives Nicole the KS Hairdos hair "0Nomi" through the optional patch
                           GooBelt - KS Hair.esp and matching face files. Needs KS Hairdos SSE; the option
                           is greyed out unless KS Hairdo's.esp is active, and is selected by default when it is.
                           Enable GooBelt - KS Hair.esp after both GooBelt.esp and KS Hairdo's.esp (tick it in
                           MO2's plugin list if MO2 leaves it unticked after install). To go back to vanilla hair,
                           reinstall and choose Vanilla hair.
Page 2, "Nicole's voice" (optional checkboxes; every voice choice is optional):
  Core voice               Nicole's own 284 spoken lines; selected by default. Unchecking leaves her lines silent.
  Unforgiving Devices      Nicole's voice for Unforgiving Devices dialogue; selected by default when UnforgivingDevices.esp
                           is active.
  Devious Lore             Nicole's voice for Devious Lore dialogue; needs Devious Lore.esp.
  SexLab Romance           Nicole's voice for SexLab Romance dialogue; needs SexLab Romance.esp.
  Nether's Follower Framework  Nicole's voice for NFF dialogue; needs nwsFollowerFramework.esp.
Voice files only; no plugin is added. The other-mod options are preselected only when their plugin is active.
Page 3, "Tempering" (checkbox, selected by default):
  Tempering support        Lets you temper the armored Soul-Goo pieces at an armor workbench (one Ebony Ingot each) and makes the
                           tempered armor count while a piece is worn and locked (a few seconds after it locks or after you leave the
                           menu; the catsuit can take up to ~20 s). Installs the SKSE plugin SKSE/Plugins/GooBeltNative.dll and the light plugin
                           GooBelt - Tempering.esp (enable it after GooBelt.esp; tick it in MO2's
                           plugin list if MO2 leaves it unticked after install). Supports Skyrim SE 1.5.97 and AE 1.6.x
                           (tested on 1.6.1170); not Skyrim VR. Needs the SKSE64 build for your game version and Address
                           Library for SKSE Plugins. Without it nothing changes: the armored pieces cannot be tempered. Log: GooBeltNative.log in
                           the SKSE log folder. The plugin is built with CommonLibSSE and other open-source libraries linked into the
                           DLL (nothing to install); their licenses are in SKSE/Plugins/GooBeltNative-THIRD-PARTY-NOTICES.txt.
Then enable GooBelt.esp after its masters, in this order:
  Skyrim.esm
  Dawnguard.esm                     (Skyrim DLC, included with SE/AE: the Dawnguard commentary)
  HearthFires.esm                   (Skyrim DLC, included with SE/AE: the adoption and house topics of the marriage)
  Dragonborn.esm                    (Skyrim DLC, included with SE/AE: some of Nicole's spells)
  SexLab.esm
  Devious Devices - Assets.esm
  Devious Devices - Integration.esm
  Devious Devices - Expansion.esm   (the Devious Devices NG version: the Black Soul-Goo items use
                                     its Black Ebonite armor addons and texture sets; it is also a
                                     master of Unforgiving Devices)
  UnforgivingDevices.esp            (its dialogue lines that Nicole speaks are voiced by the optional installer voice choice)
  Fuz Ro D-oh                       (silent lines for the guards and Wylandriah: their added lines have no
                                     voice files and need it to play. Nicole's own lines are voiced)
Optional:
  Devious Curses.esp                (guard visibility, and the Warded ward charm)
  powerofthree's Papyrus Extender   (SKSE plugin; puts back plugs and piercings removed from
                                     under the Warded belt, bra or Goo Evolution belt, including
                                     while the Soul-Goo catsuit is worn, and, with Devious Interests, keeps
                                     the armored Soul-Goo catsuits worn. Without it neither happens)
  Devious Interests                 (DeviousInterests.esp, detected at runtime: with it and powerofthree's Papyrus
                                     Extender the armored catsuits are kept from being stripped as body armor)
  Nether's Follower Framework (NFF)  (soft dependency, detected at runtime: its Elope and Divorce options with Nicole run
                                     her ring paths. Without it neither Elope nor Divorce happens.
                                     Nicole's voice for NFF: optional installer choice, needs nwsFollowerFramework.esp)
  Devious Lore                      (Nicole's voice for Devious Lore: optional installer choice, needs Devious Lore.esp)
  SexLab Romance                    (Nicole's voice for SexLab Romance: optional installer choice, needs SexLab Romance.esp)
  KS Hairdos SSE                    (KS Hairdo's.esp; only for the installer's "KS Hairdos hair" option, which
                                     installs the optional patch GooBelt - KS Hair.esp: Nicole gets the hair
                                     "0Nomi". It masters KS Hairdo's.esp; GooBelt.esp does not)

Required Devious Devices files: the Goo-Steel textures, the Warded items' ground/inventory
models and the worn meshes all come from an installed Devious Devices that contains
`textures/devious/devices/Naaitsab/lustrous/` and `meshes/devious/devices/*_go.nif` (present in
the Devious Devices SE/AE 5.2 mod; not in the DD NG mod on its own). This package ships no
copies of them.

Saves: saves from before 0.3.128 are not supported. Start a new game or load a save made on 0.3.128 or later.

License: MIT (see LICENSE in the source repository). Skyrim and the mods this one needs are not included and keep their own terms; the libraries linked into GooBeltNative.dll keep their own licenses (SKSE/Plugins/GooBeltNative-THIRD-PARTY-NOTICES.txt).

Contents (the archive holds fomod/ plus folders: "00 Core" is always installed, "10 KS Hair" only
with the KS Hairdos hair option, "30 Tempering" only with the Tempering support option, and the "20 Voice - Core" and
"2x Voice - ..." folders only with their voice options; paths below are inside "00 Core"):
  GooBelt.esp
  Scripts/GooBelt_InitScript.pex
  Scripts/GooBelt_BeltRenderScript.pex
  Scripts/GooBelt_BraRenderScript.pex
  Scripts/GooBelt_CollarRenderScript.pex
  Scripts/GooBelt_CuffsRenderScript.pex
  Scripts/GooBelt_EquipScript.pex
  Scripts/GooBelt_GuardMonitorScript.pex
  Scripts/GooBelt_WardedMonitorScript.pex
  Scripts/GooBelt_WardedPlayerAlias.pex
  Scripts/GooBelt_QuestController.pex
  Scripts/GooBelt_EvolutionQuestScript.pex
  Scripts/GooBelt_EvolutionPlayerAlias.pex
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
  Scripts/TIF_GooBelt_EvolutionStart.pex
  Scripts/TIF_GooBelt_EvolutionBriefing.pex
  Scripts/TIF_GooBelt_EvolutionAnalyse.pex
  Scripts/TIF_GooBelt_EvolutionResult.pex
  Scripts/TIF_GooBelt_TrappedRelease.pex
  Scripts/TIF_GooBelt_TrappedHowLong.pex
  textures/goobelt/warded1/belt_wards_{d,n,em}.dds
  textures/goobelt/warded1/bra_wards_{d,n,em}.dds
  textures/goobelt/warded1/collar_ward_{d,n,em}.dds
  textures/goobelt/warded1/armcuffs_ward_{d,n,em}.dds
  textures/goobelt/warded1/legcuffs_ward_{d,n,em}.dds
  (also textures/ and meshes/ files, README.txt and TESTPLAN.txt; voice files are staged in the optional "20 Voice - Core" and other voice folders)
"10 KS Hair" (KS Hairdos hair option only):
  GooBelt - KS Hair.esp
  meshes/actors/character/facegendata/facegeom/GooBelt.esp/00000811.nif   (overwrites the Core copy)
  textures/actors/character/facegendata/facetint/GooBelt.esp/00000811.dds (overwrites the Core copy)
"30 Tempering" (Tempering support option only):
  GooBelt - Tempering.esp
  SKSE/Plugins/GooBeltNative-THIRD-PARTY-NOTICES.txt
  SKSE/Plugins/GooBeltNative.dll

Goo Protection and the evolution quests:
- Generic guards comment when the player is visibly wearing Devious Devices.
- The main "Goo Protection" quest is hidden until that comment is overheard, the player speaks
  to Wylandriah (she starts it at stage 20 even before a guard has commented), or reads Nicole's
  journal (reading it starts the quest and skips to stage 30).
- Wylandriah in Riften points the player to Nicole's exterior farmhouse near
  Yngol Barrow. The house, furniture, journal, and Nicole are static references
  in the wilderness cell override and interior cell; they are not spawned at
  runtime. The farmhouse has an interior cell.
- The house contains a smelter, forge, enchanting table, desk, and Nicole's
  journal.
- Reading the journal unlocks the belt recipe.
- Equipping the belt sets stage 40, "Return to Nicole's farmhouse in a few days" (no marker).
  Three game days later Nicole appears (stage 50) and the player talks to her ("I, err... put on
  the belt in your journal"). She offers the goo test: "Okay (eat goo)" force-feeds one
  Concentrated Black Goo (stage 60, then 65) and "Maybe later" leaves it at stage 50. At stage 65
  Nicole speaks first when the player talks to her (no prompt to pick; stage 70), after which the key
  purchase below is available.
- Nicole uses a custom Alteration/Conjuration/Restoration class and combat
  style, levels with the player, and follows a daily routine: forge 08:00-14:00,
  smelter 14:00-20:00, eats/relaxes inside 20:00-00:00, and sleeps inside
  00:00-08:00. She does not lock the house door.
- Nicole sells the actual Soul Key repeatedly for 1 filled Black Soul Gem + 500 septims.
- At stage 70+, Nicole can unlock the Goo-Steel Chastity Bra recipe. The bra is
  female-only, inescapable, Soul Key-removable, and blocks only other bras and
  nipple piercings; plugs and genital piercings remain belt-only.
- Nicole's belt cannot be kept by pickpocketing; theft is reverted and she
  re-equips it.
- The original Soul Key forge recipe is removed.
- Warded Goo-Steel Chastity Belt, Bra, Collar and Cuffs (Arms) and (Legs) (fire-orange runes).
  Same behavior as the Goo-Steel belt and bra (Soul Lock, inescapable); the collar blocks only
  collars and the cuffs block nothing. Five forge recipes exist (Steel Chastity Belt, Bra, Collar,
  Cuffs (Arms) or Cuffs (Legs), each from the Steel (Padded) item + 1 Concentrated Black Goo + 1
  filled Black Soul Gem) but stay hidden until the Goo Evolution quest unlocks them. For
  testing, the console command `set GooBelt_WardedRecipesUnlocked to 1` unlocks them. The Warded
  belt does not advance the Goo Protection quest.
- Goo Evolution quest (Goo Protection stage 70+): Nicole's lore topic "Where will your
  research go from here?" ends with an offer. "Okay" is refused while the player wears any
  Devious Devices restraint ("Maybe later" changes nothing). Otherwise Nicole locks on a Cursed
  Inflatable Abadon Plug (Anal), a Cursed Inflatable Abadon Plug (Vaginal), Abadon Jeweled
  Piercings (Clitoral) and a special Goo-Steel Chastity Belt, in that order, and briefs the player
  (follow the objective to her and talk to her; she speaks first, with no prompt to pick). While the quest runs the
  special belt and then the Warded belt cannot be removed: no Locks button, and the Soul Key is
  refused. The special belt totals the magic damage of hostile Destruction spells and enchantments
  (fire, frost, shock; other schools do not count) from Unforgiving Devices; notifications show at
  25%, 50% and 75% of the threshold, 250 + 25 x player level, fixed when the quest starts. At the
  threshold the special belt is removed (no lockout starts), Unforgiving Devices'
  evolve explosion plays, "The Goo-Steel Chastity Belt has evolved into the Warded Goo-Steel
  Chastity Belt!" shows and the player is locked into a Warded Goo-Steel Chastity Belt over the
  plugs and piercing, which stay on. Tell Nicole
  "Something weird happened..."; she casts a harmless analysis spell, then talk to her again; she speaks first
  (a new objective) and she takes the Warded belt (the plugs and piercing remain on the player; remove them through
  Unforgiving Devices) and unlocks the Warded recipes
  (the notification shows once the dialogue closes; the Warded belt is not handed to Nicole). A game day later Nicole wears
  the whole Warded set (belt, bra, collar, both cuffs) under her robes in place of her Goo-Steel
  belt. After the quest, "Where will your research go from here?" is replaced by "Do
  you have any other ideas for your research?". Test helper: `set
  GooBelt_EvolutionThresholdOverride to 10` makes the threshold 10 (0 restores the normal formula;
  it is read when the quest starts, so set it before saying "Okay").
- Ward charm: while any Warded piece is locked on the player, a Devious Curses Warding Charm
  appears in the inventory (quest-flagged, so it cannot be dropped or sold). It is what
  Devious Curses uses to ward chest traps; each trap is warded without a net charm loss, and
  the charm is taken back after the last Warded piece is removed. Needs Devious Curses.esp;
  without it nothing happens.
- Removal lockout: equipping a Warded belt over a plug or genital piercing, or a Warded bra over a
  nipple piercing, seals every Warded piece worn (collar and cuffs included) for 1 to 3.5 game days (one roll per
  equip) times the blocked devices beneath, up to 14 days with all four, added to any lockout already running. While sealed the Locks button is hidden, the
  key, lockpick and repair minigames are unavailable and the Soul Key cannot remove the piece.
  When it ends a notification says so; the Soul Key is still required to remove the piece. A
  plain piece, or the collar or cuffs alone, start no lockout. The Goo-Steel items are unaffected.
- Trapped in Wards quest: once Goo Evolution is complete, the first lockout starts this quest
  ("Talk to Nicole") and does not count down, and the lockout popup always shows when it starts; its days are held, further rolls add to them, and
  every Warded piece stays sealed. Tell Nicole "I, err... did something I shouldn't have..." and
  the held days start counting down. She can then be asked "How long do you think until the goo
  relaxes?", which shows "Less than a day", "1 day" or "N days" while a lockout is running; the first
  answer completes the quest. Later lockouts count down at once. Lockouts before Goo Evolution is
  complete are unaffected.

Manual residue for this build:
- The generated `seq/GooBelt.seq` is included in this package; it is produced by
  `tools/GooBelt.Records` and covers only the start-game-enabled quests: Init, GuardMonitor and WardedMonitor.
- Exterior navmesh, Nicole's exported-face appearance and normal movement speed, and Nicole
  AI/belt/pickpocket checks are conditional: see `docs/manual-ck-residue.md` in the source repository (not packaged).
- Nicole is voiced by default: all her lines are synthetic voice acting (Qwen3-TTS, Apache-2.0; no real voice is cloned),
  shipped as Sound/voice/GooBelt.esp/GooBelt_NicoleVoice/*.fuz in the optional "20 Voice - Core" folder. Unchecking
  "Core voice" leaves her lines silent. Her voice type replaces the stock one, so her vanilla follower menu
  (wait, follow, trade, favor), re-recruit after dismissal and generic barks are missing until her own follower lines
  are added. Wylandriah's and the guards' added lines stay unvoiced and use Fuz Ro D-oh.

Nicole's Ring notes:
- After The Pure Goo Suit, 14 game days of Nicole traveling with you as a teammate unlock her proposal. The wedding ends with her
  locking a sealed, invisible ring on you; "I really love the ring." then unlocks the "Nicole's devices" button in the ring's
  Unforgiving Devices menu (her belt, bra, cuffs, catsuit, gloves, boots, hood and wards).
- Do not give Nicole an NFF (Nether's Follower Framework) outfit: it fights her devices and her set. Her set is managed
  through the ring's "Nicole's devices" menu.
- Lover's Comfort (the rested bonus from sleeping near your spouse): after the wedding Nicole asks where you will live. Any
  answer turns it on: one of your houses, or "Stay at your farmhouse for now". You don't need to buy a house for it.
- NFF is optional. Without it Elope and Divorce do not happen, and Nicole's ring stays on for good.
- Protection watcher: from her Warded collar stage, devices another mod locks on Nicole (for example Devious Curses'
  follower curses) are removed with a notification. Devices you hand her through her trade menu are kept. The ring menu's
  Wards choice switches the watcher off (and on again).

Smoke test (about 35 minutes): TESTPLAN.txt
Log: .../Documents/My Games/Skyrim Special Edition/Logs/Script/Papyrus.0.log

Quick smoke test
----------------
1. Load a save with a visible Devious Device equipped. A generic guard should
   comment; the journal should NOT show Goo Protection before that comment.
2. Follow the objective to Wylandriah in Riften, then to the farmhouse near
   Yngol Barrow.
3. Read Nicole's journal on the desk inside the house. The belt recipe should
   unlock; the Soul Key recipe must NOT appear at a forge.
4. Craft and equip the belt. The quest should update to "Return to Nicole's farmhouse in a few
   days" with no marker. Wait three game days: Nicole appears (stage 50). Talk to her, choose
   "Okay (eat goo)", then talk to her again at stage 65; she speaks first (stage 65 to 70).
5. Buy a Soul Key from Nicole. Confirm 1 filled Black Soul Gem and 500 septims are removed
   and one Soul Key is added. Repeat the purchase.
6. At stage 70+, ask Nicole about the goo-steel chastity bra, craft it at a forge,
   equip it, and confirm it blocks a second bra and nipple piercings but not plugs
   or genital piercings. Remove it with the Soul Key.
7. Save, reload, and confirm quest stage, Nicole, the bra recipe, and repeat
   purchases persist.
8. Warded set: run `help "Warded Goo-Steel" 4` in the console and `player.additem <id> 1` for
   each of the belt, bra, collar and both cuffs (the load-order prefix varies, so use the IDs the console
   prints). Equip each, check the runes, and remove each with the Soul Key. See TESTPLAN.txt SM7.
9. Check Papyrus.log for GooBelt errors.
