# Nicole's Goo Research — Plan & Status

Goal: an independent Skyrim SE/AE mod built on Devious Devices NG + Unforgiving Devices,
delivering the four phases in `docs/SPEC.md`.

Current status: see [`CHANGELOG.md`](CHANGELOG.md) for version history. Build 0.3.65 (unreleased build pending) makes Goo Evolution replace only the belt; plugs and piercing stay on. Build 0.3.67 puts back plugs and piercings removed from under the Warded belt/bra/special belt (needs PO3). As of `0.3.63`
(2026-11-07), Phase 2 is implemented through the farmhouse conversion; the Goo-Steel bra adds
the post-quest device, and Nicole's exported face, daily routine, and voice are in place. The full
Warded Goo-Steel set (belt, bra, collar and both cuffs) exists with generated rune textures, a
non-consuming Devious Curses ward charm and a shared removal lockout, and is craftable once the
Goo Evolution quest unlocks the five forge recipes. The Goo Evolution and Trapped in Wards quests
are implemented. The last recorded gate is verifier **PASS 1694** with 28 PEX (0.3.67). Open work
is in-game acceptance of everything added in 0.3.63, Nicole's exported face/voice/routine, the bra
visuals and blocking, the Warded set, the house map marker/fast travel, and polish; see `TODO.md`
and `docs/manual-ck-residue.md`.

## Build and dependencies

- `tools/bootstrap-deps.sh` fetches the pinned external sources into this repo at
  `tools/deps` (PAPYRUS, UnforgivingDevices, DeviousDevicesNG; pins and sparse scope in
  `tools/deps.lock`). Use `--check` to verify, `--refresh[=NAME]` to re-fetch after a pin
  change, and `--install-dotnet` to install the SDK locally. Papyrus compiles against the
  pinned UD GitHub tree at `tools/deps/UnforgivingDevices/Scripts/Source`; no sibling
  clones are required (setting `UD_SRC_DIR` opts back into a live checkout).
- `tools/quick-check.sh` is the fast inner loop: it builds the records tool, regenerates the
  ESP, and runs the verifier without compiling Papyrus or packaging. `--verify-only` checks the
  existing `build/GooBelt.esp` when only verifier code changed.
- `tools/build-package.sh <version>` runs the Mutagen generator, compiles Papyrus, stages the
  package, zips it, and prints one manifest (verifier, PEX list, ESP hash, ZIP hash). Build once
  per batch, at the end; do not rebuild for docs. `NO_PACKAGE=1` runs generate + compile + verify
  without staging or zipping.
- `GOOBELT_SKYRIM_SOURCE` points at the game's `Data/Skyrim.esm` for class/combat-style
  records copied by the generator; without it the generator falls back to
  `tools/deps/Skyrim.esm`, then `../Skyrim.esm` (on this box:
  `/mnt/NVME2/SteamLibrary/steamapps/common/Skyrim Special Edition/Data/Skyrim.esm`).
- CI is `.github/workflows/build.yml`; it runs the pinned bootstrap and uploads the package.
- Record inspection: `dotnet run --project tools/GooBelt.Records -- --dump [plugin]`; use
  `--dump-area <areas> [plugin]` to print only the relevant sections. See `docs/mutagen-notes.md`.
- Existing-plugin verification: `dotnet run --project tools/GooBelt.Records -- --verify [plugin]`.
- Manual CK workflow: edit `assets/ck/GooBelt.esp` in CK and rebuild. Source validation:
  `dotnet run --project tools/GooBelt.Records -- --verify-source assets/ck/GooBelt.esp`.
  Insert a missing code-owned stub with `--add-source-stubs`.
  Bootstrap from a full output: `--bootstrap-source <full-plugin> <source>`.
  The build copies the world/cell/ref/new records generically, copies the source NPC for
  appearance/template ownership, skips the source journal and faction stubs, and injects code
  bindings.
- Live MO2 instance: `/mnt/NVME2/skyrim_se_adult_new`. Use its SSEEdit installation
  (`/mnt/NVME2/skyrim_se_adult_new/SSEEdit 4.1.5f/`), not `/usr/bin/xedit`, and do not inspect
  `/mnt/Disky`.

## Phase status

- [x] **Phase 0 — tooling spike:** Mutagen generation/read-back, Mono+Wine Papyrus compile,
  and the UD/DD/Devious Curses API surfaces were inventoried.
- [x] **Phase 1 — Goo-Steel Chastity Belt:** the Goo-Steel belt, female-only Lustrous Black
  appearance, quest-tag removal gate, Soul Key, and in-game tests are complete.
- [ ] **Phase 2 — "Goo Protection" quest:** core dialogue, stages, journal shortcut, goo test,
  key sale, belt visuals, Nicole's custom NPC code, and the farmhouse code prerequisites are
  implemented. Open: the farmhouse CK conversion and in-game acceptance.
  See `TODO.md`.
- [ ] **Phase 2b — Goo-Steel Chastity Bra:** post-quest optional bra unlocked by Nicole at
  stage 70+, with a texture base from DD's own Lustrous Black files, a forge recipe, and Soul Key removal.
  Open: in-game acceptance. See `TODO.md`.
- [ ] **Phase 3 — Warded set, Goo Evolution and Trapped in Wards (`docs/SPEC.md` 5.1):**
  - [x] Warded Goo-Steel belt, bra and collar with rune textures (in-game acceptance partly done,
    see `TODO.md`).
  - [x] Non-consuming Devious Curses ward charm and the shared removal lockout (play-tested in
    part).
  - [x] Warded Goo-Steel Cuffs (Arms) and (Legs) with procedural rune textures.
  - [x] Five Warded forge recipes gated by `GooBelt_WardedRecipesUnlocked`; the Soul Key costs a
    filled Black Soul Gem.
  - [x] Goo Evolution quest: offer, fitting, quest lock, exposure, evolution, analysis,
    completion, recipe unlock and Nicole's Warded set.
  - [x] Trapped in Wards quest.
  - [ ] In-game acceptance of all of the above (`TODO.md`, `packaging/TESTPLAN.txt`).
  - [ ] Evolution threshold (and the other tunables) in an MCM.
- [ ] **Phase 4 — packaging and walkthrough:** FOMOD, release workflow, and walkthrough.

## Locked decisions

- Independent mod: do not edit `UnforgivingDevices`, `DeviousDevicesNG`, or other mods.
- The belt is female-only (user decision 2026-11-02).
- Belt goo blocking covers Abadon and Purified Goo for anal/vaginal plugs and vaginal piercings;
  nipple piercings are intentionally not blocked by the belt.
- The Goo-Steel Chastity Bra is post-quest at stage 70+, female-only, inescapable, and Soul
  Key-removable. It blocks only other chastity bras and nipple piercings; plugs and genital
  piercings remain solely the belt's responsibility.
- User-facing text is renamed to Goo-Steel. Existing belt EditorIDs/FormIDs
  (`GooBelt_GooResistant_*`) stay unchanged for save stability; new bra IDs use `GooSteel`.
- Belt and bra texture sets name DD's own **Lustrous Black** files and chitin cubemap
  (`devious\devices\Naaitsab\lustrous\...`); the mod ships no copies, so it requires an
  installed Devious Devices that contains them. No global DD texture override.
- Phase 2 uses a 3-game-day Nicole return, an early journal shortcut, a forced stage-50 goo
  choice, a stage-65 result conversation, and a repeatable stage-70 Soul Key sale. The Soul Key
  is reusable.
- Nicole uses a custom Alteration/Conjuration/Restoration class and `csHumanMagic`-derived
  combat style, a static tiered spell list (no runtime swaps), and a code-owned four-package daily
  routine (see Nicole daily routine below).
- Nicole's belt cannot be retained after pickpocketing: the placed-NPC script recovers the
  inventory or rendered belt and re-equips it.
- Manual CK work lives in the CK-editable partial source `assets/ck/GooBelt.esp` with the same
  ModKey as the output. It contains the manual world scene, the interior, and three
  code-visible stubs (`GooBelt_Nicole` 0x811, `GooBelt_Journal` 0x810,
  `GooBelt_NicoleHouseFaction` 0x854). The build copies world/cell/ref/new records
  generically, copies the source NPC for appearance/template ownership, skips the source journal
  and faction stubs, applies Nicole's gameplay fields, and injects code bindings. There is no
  per-item code or coordinate list.
- The source is the only place manual placement, navmesh, decoration, house interior, and Nicole's
  appearance/template are authored. The full `assets/ck/GooBelt.ck-edited.esp` donor is retired.
- Code IDs stay below `0x1000`; new manual records use `>= 0x1000`; legacy manual refs
  `0x82E`-`0x833` remain fixed for save stability. Required refs are resolved by EditorID.
- The exterior-only shack rule is replaced: a house interior and loading door are allowed, with
  the interior CK-authored in the manual source.
- Exterior conversion is decided: the modular `GooBelt_ShackPart_*` shell is replaced by the
  vanilla snowy farmhouse static `Farmhouse01Snow` in the same grid 37,10 cell, and the interior
  is a cleaned-up copy of the Loreius Farm layout in a new `GooBeltNicoleHouseInterior` cell. Cell and
  furniture are owned by `GooBelt_NicoleHouseFaction` so the player can be welcomed later through
  faction membership. The faction is code-owned at `0x000854` and mirrored by a source stub, with
  `Can Be Owner` ticked so CK lists it in the Owner dropdown. CK re-points ownership only against
  the existing stub; Nicole's rank-0 membership is added in code (`Records/Npcs.cs`
  `AddHouseFactionRank`) because CK crashed on that edit. `GooBelt_JournalRef` and `GooBelt_NicoleRef` move
  inside with CK's FormID-preserving `Ctrl+M`, keeping `00000832`/`00000833`. Guides:
  `docs/ck-farmhouse-exterior.md`, `docs/ck-farmhouse-interior.md`; work items in `TODO.md`.
- Nicole has no template; her face is exported from CK and its `FaceGeom`/`FaceTint` files are
  tracked in `assets/`. Code owns voice, class, combat style,
  stats, level, flags, factions, spells/perks, AI data, packages, outfit, scripts, and quest
  bindings.

## Active known-unknowns

- In-game farmhouse placement, exterior/interior navmesh/portals, and Nicole's pathing.
- Nicole's AI spell selection, in-game daily routine, belt rendering, and pickpocket guard need
  play-testing.
- In-game validation of the converted interior: door portal, lighting, Nicole's routine pathing,
  and follower traversal across the exterior/interior cells.
- In-game Nicole routine: pathing through the farmhouse door, forge work 08:00-14:00, smelter work
  14:00-20:00, eating/relaxing inside 20:00-00:00, sleeping inside 00:00-08:00, no door locking,
  and continuity after save/reload.
- Welcome mechanic: stage 50 now adds the player to `GooBelt_NicoleHouseFaction` at rank 0 (and
  reapplies it on load for existing stage-50 saves); in-game trespass and container-ownership
  checks remain play-test items. The related `REL` record is still not authored.
- In-game checks: Nicole's exported face (no dark/gray face), normal movement speed, the house map
  marker and fast travel, and navmesh/rocks.
- In-game visual check: the belt and bra must match DD's Lustrous Black items worn, in the
  inventory preview, and on the ground.
- In-game bra checks: second-bra and nipple-piercing blocking, belt-only plug/genital-piercing
  blocking, Soul Key removal, inescapability, and save/reload.
- Confirmed in game (user play-test, 2026-11-07): the ward regenerates with no charm accumulation
  (0.3.59 explicit `_charmGranted`/`_ignoreRemovals` tracking).
- Still open for the ward charm: own-charm count preservation (TESTPLAN R-F) and the granted
  charm being undroppable and unsellable (R-G), which depends on the quest-object flag surviving
  Devious Curses' engine `RemoveItem`.
- Confirmed in game for the lockout (user play-test, 2026-11-07): it blocks removal; the Locks
  button is hidden while sealed; the Soul Key is refused while sealed; the lockout lifts and the
  devices can then be removed; the expiry notification shows; the start popup appears; counting
  works for three separate belt devices and one nipple piercing, and time adds across belt and
  bra. A collar equipped before the lockout began was tested in the same session.
- Still open for the lockout: a collar added mid-lockout, and the expiry notification surviving
  sleep and reload (TESTPLAN L4, L7). Plug (Pair) counting once (L1) was deliberately skipped by
  the user: neither passed nor failed.
- Goo Evolution force-greet packages (`0x880`/`0x881`) were removed in 0.3.64 (a force-greet plays
  only the first line of a multi-line INFO); the player starts both talks from the objectives.
  0.3.65 (unreleased build pending) changes the design: evolution removes only the evolving belt and locks the Warded belt over the plugs and piercing, which stay on (the plug/piercing removal struggled and left UD's genital-piercing HUD icon on). Unverified in game: that swap, the belt removal retry, UD's
  evolve explosion (`UnforgivingDevices.esp` `0150E9`), Nicole's visible analysis cast and the
  deferred recipe notification (E6-E8).
- UD calling `onSpellHitPost` for the player's belt (the exposure source) and which hits count:
  read from source, unverified in game (E5).
- `LockDevice`/`unlockRestrain` timing during the fitting and removal, including the 15 second
  polls, and a load part-way through `FitAll` (E2, E6, E10).
- Calling the non-running Goo Evolution quest's script from a Goo Protection fragment: unverified
  in game (E8).
- The dialogue condition comparing `GetGlobalValue(GameDaysPassed)` against a global
  (`GooBelt_WardedLockUntilPlayer`) for "How long...": round-trips through the ESP but is
  unverified in game (TW6).
- Warded cuff rune orientation: two rune bands per cuff are rotated 180 degrees in atlas space;
  correct on the body is reasoned, unverified (cuffs W6).
- Nicole's five-piece Warded set: equip under her robes and pickpocket recovery, unverified in
  game (E9).

## Verified facts the build relies on

- **Goo Evolution exposure source (0.3.63, read from the pinned UD sources):** a hit on the
  player's slot goes `UD_CustomDevice_NPCSlot.OnHit` (`:1198`), whose spell and staff-enchantment
  branches (`:1235-1262`) call `CalculateMagDamage` (`:2399`) and then `OnSpellHit` (`:1274`) for
  each worn UD device, which calls `spellHit` and so `UD_CustomDevice_RenderScript.onSpellHitPost`
  (`:1495-1500`). `CalculateMagDamage` returns -1 unless the spell or enchantment is hostile and
  its costliest effect is a hostile Destruction effect, otherwise magnitude (clamped 5-100) times
  `1 + 0.02 * skill` (`:2399-2434`), and `OnSpellHit` is only called for a positive value. So
  only hostile Destruction hits count; the base `onSpellHitPost` only forwards to the modifier
  manager (`:7906`). `GooBelt_BeltRenderScript.onSpellHitPost`
  (`Scripts/Source/GooBelt_BeltRenderScript.psc:82-87`) adds the damage to the quest when the
  wearer is the player. The threshold is `250 + 25 * level` or the override global
  (`GooBelt_EvolutionQuestScript.psc:78-85`); exposure counts only at stages 20 and 30
  (`:118-121`). That UD calls this for the player's belt in a live game is unverified.
- **Warded cuffs source records (0.3.63):** device keywords are `zad_DeviousArmCuffs`
  `0x3DF9` and `zad_DeviousLegCuffs` `0x3DF8` (`Devious Devices - Assets.esm`); the visual ARMA
  sources are `zadx_cuffs_Padded_Arms_ls_BlackAA` `0x184D` and `..._Legs_ls_BlackAA` `0x1855`
  (`Devious Devices - Expansion.esm`, `cuffsPaddedArms`/`cuffsPaddedLegs` index-0 alternate
  texture), and the world-model sources are the Lustrous Black inventory ARMOs `0x1862` (arms) and
  `0x185C` (legs); the ground models are DD's `cuffsPaddedArms_1.nif`/`cuffsPaddedLegs_1.nif`
  (`tools/GooBelt.Records/Data/GameForms.cs:71-72,85-93,158-159`). Both cuffs run
  `GooBelt_CuffsRenderScript` (`Scripts/Source/GooBelt_CuffsRenderScript.psc:1`), which extends
  `UD_CustomDevice_RenderScript` directly: UD's own cuff base adds tie-up behavior this mod does
  not want.
- **Global-to-global dialogue condition (0.3.63):** the "How long..." INFO compares
  `GetGlobalValue(GameDaysPassed)` (`Skyrim.esm:0x39`) with a global, which Mutagen models as
  `ConditionGlobal` rather than `ConditionFloat`
  (`tools/GooBelt.Records/Records/Dialogue.cs:597-608`). `TrappedVerifier` reads it back from the
  written ESP and checks operator, `GameDaysPassed` and the `GooBelt_WardedLockUntilPlayer`
  comparison global (`Verify/TrappedVerifier.cs:63-67`), and `--dump` prints it as
  `global <FormKey>` (`Dump.cs:424-429`). The engine evaluating it is unverified.
- **Scripted removal authorization (0.3.63):** `GooBelt_BeltRenderScript.unlockRestrain`
  (`Scripts/Source/GooBelt_BeltRenderScript.psc:120-126`) accepts a removal when the wearer carries
  the StorageUtil flag `GooBelt_RemovalAuthorized` (or the script's own `_removalAuthorized`), so
  the quest can remove the evolving and Warded belts while `ObeysEvolutionLock` seals every
  player-driven path (`:64-79`). The quest lock flag is the player's StorageUtil
  `GooBelt_EvolutionLocked` (`GooBelt_EvolutionQuestScript.psc:30,56`).
- **Warded rune normal maps (user, in game):** the user reports the runes look great, so the
  green-channel direction is accepted as correct.
- **Script-level arrays on old instances (observed in game, 0.3.69):** `Armor[] _queuedRendered` added to
  `GooBelt_WardedMonitorScript` in 0.3.67 logged `Cannot cast from None to Armor[]` and `Cannot create an array
  into a non-array variable` at `OnRestraintRemoved` on a pre-existing save, then `re-lock queue full`. The root
  cause (variable absent from the old instance) is reasoned, unverified; 0.3.70 replaces the arrays with
  StorageUtil form lists (`StorageUtil.psc:27-77`), to be confirmed in a 0.3.70 play-test.
- **UD HUD icon vs re-lock timing (observed 0.3.70 play-test: the icon stayed hidden; cause reasoned, consistent
  with the log, unverified in game until 0.3.71):** UD's per-type icon slot is shared
  (`UD_CustomVibratorBase_RenderScript.psc:81-95`); the new device shows it in InitPostPost (`:205-215`) while the
  old device hides it in `onRemoveDevicePost` (`:1199-1205`), which `removeDevice`
  (`UD_CustomDevice_RenderScript.psc:8040-8087`) runs after endScript, RemoveAllAbilities and
  Procces_UpdateModifiers_Remove, and only then sends `UD_Events.SendEvent_DeviceUnlocked`
  (`UD_Events.psc:50-61`: ModEvent `UDEvent_DeviceUnlocked`, String source, Form wearer, Form inventory, Form
  rendered). 0.3.71 `RelockOne` waits for that event (StorageUtil list `GooBelt_RelockUnlocked`) before locking.
- **Evolution waits on UD events (0.3.72, reasoned, unverified in game):** `UD_Events.psc:21-31` sends
  `UDEvent_DeviceLocked` (String source, Form wearer, Form inventory, Form rendered) from
  `UD_CustomDevice_RenderScript.psc:1040`, after abilities, timers, Ready/Update and
  Procces_UpdateModifiers_Added (`:1008-1036`) and before InitPostPost; `UD_Events.psc:50-61` sends
  `UDEvent_DeviceUnlocked` at the end of removeDevice (`:8087`), where belts also restore the arousal exposure rate
  (`:8072-8075`), so a late old-belt cleanup can undo a belt locked right after. `GooBelt_EvolutionQuestScript`
  registers both (`RegisterUDEvents`, from `StartFitting` and `OnGameLoaded`), records player-worn rendered forms in the
  StorageUtil lists `GooBelt_EvolutionUDLocked`/`GooBelt_EvolutionUDUnlocked` (cap 16, deduped), `WaitForDevice` waits
  for the `libs.GetRenderedDevice` form (same call as `UDCustomDeviceMain.psc:3361-3366`) in the locked list, and
  `RemoveDevice` waits for it in the unlocked list instead of `RemoveSettleSeconds` (kept as the fallback). Lists are
  cleared before each `LockDevice`/`unlockRestrain` and on load.
- **Stale script instances (confirmed in game, 0.3.60):** an old Warded belt logged
  `monitor=None keywords=-1` in the `GooBelt: LockDevice` trace, while a freshly spawned one logged a
  monitor and `keywords=3`. Items that existed in a save before the properties were added keep a
  script instance without them, so `CountBlockedDevices` never ran; only such items are affected.
  Also confirmed in 0.3.60: the start popup appears; the belt counted 3 separate devices and the
  bra 1; the second lockout added to the first (expiry 65.19 to 70.19). The remaining lockout
  results and what is still open are listed under Active known-unknowns.
- **Lockout roll (0.3.61):** one `RandomFloat(1.0, 3.5)` per equip times the device count (max four
  devices, so at most 14 days); `LockoutMinDaysPerDevice`/`LockoutMaxDaysPerDevice` in
  `Scripts/Source/GooBelt_WardedMonitorScript.psc`.
- **Devious Curses ward (0.3.57):** the native DLL's activation check looks for
  `Devious Curses.esp` `0x845` (`DCurses_WardingGem`), removes one with no destination, plays its
  ward effect and cancels the trap; there is no outgoing event. The mod resolves it at runtime with
  `Game.GetFormFromFile(0x845, "Devious Curses.esp")` (`Scripts/Source/GooBelt_WardedMonitorScript.psc`
  `GetCharm`), so Devious Curses is never a master (`EspVerifier.cs` master check).
- **Inventoried references (play-test 0.3.58):** `GetParentCell()`/`IsDeleted()` inference does not
  detect a reference that is in the player's inventory (`IsCharmHeld()` returned False while the
  charm was held), so the charm state is tracked explicitly in `GooBelt_WardedMonitorScript`
  (`_charmGranted`, `_ignoreRemovals`) and charm references are never deleted.
- **Lockout hooks (0.3.58):** UD `_deviceMenuInit` / `_deviceMenuInitWH`
  (`UD_CustomDevice_RenderScript.psc:2957`, `:3102`) call `onDeviceMenuInitPost(bool[])` /
  `onDeviceMenuInitPostWH(bool[])` after setting `UDCDmain.currentDeviceMenu_allow*`;
  `LockMinigameAllowed(Float)` (`:4182`) gates the minigames including NPC auto-unlock
  (`:1579-1600`); `UD_CustomDevice_EquipScript.LockDevice` (`:634`) is overridable.
  DD `zadLibs.GetWornDeviceFuzzyMatch` is at `zadLibs.psc:743`.

- **Warded set textures:** the DD padded UVs have outer-shell islands and inner-padding islands.
  The large textured atlas panels have normals facing the body (inner padding); the sparse black
  islands are the visible outer shell. Found with `tools/export-uv-template.py`; runes go on the
  outer shell islands only.
- **Daedric letters:** the game's font is `Daedric` (`$DaedricFont`) in `interface/fonts_en.swf`,
  stored uncompressed in `Skyrim - Interface.bsa`, with vector outlines in a DefineFont3 tag. The
  same SWF also has `Dragon_script`, `Dwemer`, `Falmer` and `Mage Script`.
- **Lustrous materials:** on DD's atlases the outer shell is a constant: diffuse 0, specular 255,
  environment about 74, flat normal. Inner padding has diffuse about 16, specular 33, environment
  about 12. Metal parts have diffuse above about 25. `tools/warded-materials.json` records one set
  of levels per island, and the generator builds all surfaces from those, rasterising in Python
  because ImageMagick's policy here blocks `@file` draw input.
- **UV layouts:** DD's `_go` ground meshes have the same islands as the worn belt, bra and collar
  (same island counts; every island box in a `_go` mesh also appears in the worn mesh), so the
  generator can read `_go` meshes for UVs. They ship in DD 5.2 but not in the DD NG mod on its own.
- **DD permissions:** `Docs/Devious Devices/Devious Devices Readme.txt` in the DD 5.2 mod allows
  use as a dependency and forbids bundling, posting or patching its files or derived works without
  permission; art assets follow their creators' terms.
- **Collar:** the worn collar slot is 45 (`0x8000`, DD's rendered Lustrous padded collar has
  flags 32768) and the device keyword is `zad_DeviousCollar` (`0x3DF7` in the Assets ESM).

- **Model paths:** ArmorAddon/ARMO `Model.File` values are raw paths relative to `Data\Meshes`;
  TextureSet paths are relative to `Data\Textures` and must not include a `textures\` prefix.
- **ARMO world-model visuals:** ArmorAddon alternates do not carry to the ARMO `WorldModel`
  (inventory preview and ground model), but ARMO world models have their own `MO2S`/`MO4S`
  alternates (Mutagen `ArmorModel.Model.AlternateTextures`), verified in vanilla, in DD's records
  and in game on 0.3.54. All ten Goo-Steel and Warded armors use DD's `Devious\Devices\*_go.nif`
  with entries copied from DD's inventory ARMOs (`0x058630` belt, `0x058626` bra, `0x001856`
  collar) pointed at our texture sets. No patched NIF ships.
- **Dialogue:** player topics require a `DialogBranch`/`DialogView`; topics carry `SNAM`;
  linked choices need at least one NPC response line to render in-game. `build/seq/GooBelt.seq`
  covers start-game-enabled quests and is regenerated automatically.
- **Manual source implementation (2026-11-05):** `assets/ck/GooBelt.esp` is the tracked CK
  source (same ModKey, Skyrim-only master; the current CK source reserves up to `0x20CE`). `--bootstrap-source` creates it
  from a full output; `--verify-source` validates it; `--add-source-stubs` inserts or repairs the
  code-owned stub, including `Can Be Owner`. The generator copies the world/cell/ref/new records, copies the source NPC,
  skips the source journal and faction stubs, applies code gameplay, injects VMAD, and binds
  aliases by EditorID. `0.3.31` built with **PASS 536** and 13 PEX; the baseline comparison showed
  only the corrected HEDR count changed. The `0.3.34` source adds the CK farmhouse conversion, and
  `ManualSource.Apply` now copies only the `GooBeltNicoleHouseInterior` interior cell.
- **Manual source house location/map marker (0.3.47):** `GooBelt_NicoleHouseLocation` is authored
  in `assets/ck/GooBelt.esp` at manual FormID `0x002B94`; the source map marker
  `GooBelt_NicoleHouseMapMarker` is `0x002630` (base vanilla MapMarker `0x00000010`, persistent,
  `Visible` + `Can Travel To`, name "Nicole's Farmhouse"), and both the exterior grid 37,10 cell
  and `GooBeltNicoleHouseInterior` link the location. The old code-owned location `0x000855` is
  retired/deallocated. `--repair-house-marker` binds the location's marker and removes a moved
  override of vanilla XMarker `0x000FB1D0`; `--prune-test-overrides` removes saved non-house
  interior-cell overrides. The CK smoke test is complete: the source opens/saves in CK, keeps only
  `Skyrim.esm` as a master, and the stray test-cell override was pruned.
- **Nicole exported face (0.3.50):** the source NPC `GooBelt_Nicole` (`0x000811`) has no
  template and no template flags; head parts, morphs and tints equal `NordFemalePreset09`
  (`Skyrim.esm:0x10AB8D`), race Nord (`Skyrim.esm:0x00013746`), Speed Mult 100, voice
  `FemaleSultry` (`Skyrim.esm:0x00013AE0`). `00000811.nif` (FaceGeom) and `00000811.dds`
  (FaceTint) are tracked under `assets/`. The earlier 0.3.47 claim that a preset template needs
  no facegen is **disproved**: 0 of the 200 vanilla presets have FaceGen files in the BSAs, and
  only 1 of 1602 vanilla NPCs with Use Traits pointing directly at an NPC targets a preset. The
  0.3.49 preset voice override is removed. "The engine builds a preset-templated head without
  baked morphs/tint" is reasoned, unverified.
- **Nicole daily routine (0.3.48):** Nicole's code-owned packages, in order, are
  `GooBelt_NicoleWorkForgePackage` (`0x00085F`; vanilla `AlvorWork8x12`
  `Skyrim.esm:0x01CB07`, template `SandboxWorking` `Skyrim.esm:0x0604EE`, 08:00 for 360
  minutes, target placed `GooBelt_Forge` `0x00082E`, radius 600),
  `GooBelt_NicoleWorkSmelterPackage` (`0x000860`; same source/template, 14:00 for 360 minutes,
  target placed `GooBelt_Smelter` `0x00082F`, radius 600), `GooBelt_NicoleRelaxPackage`
  (`0x000861`; vanilla `AlvorSigridDortheEat20x1` `Skyrim.esm:0x01CB09`, template `Eat`
  `Skyrim.esm:0x019714`, 20:00 for 240 minutes, target `GooBeltNicoleHouseInterior`
  `0x001AC8`, radius 500, covering eating, sitting, and relaxing inside), and
  `GooBelt_NicoleSleepPackage` (`0x000862`; vanilla `AlvorSleepPackage`
  `Skyrim.esm:0x0350FB`, template `Sleep` `Skyrim.esm:0x019717`, 00:00 for 480 minutes,
  target `GooBeltNicoleHouseInterior` `0x001AC8`, radius 500). All four clear the vanilla
  `OffersServices` flag, so Nicole does not become a vendor; the sleep package clears its
  door-lock data (index 13 "Warn Before Locking?" and index 15 "Lock Doors?") so she cannot lock
  the player out.
- **Farmhouse code prerequisites (2026-11-05):** the verifier no longer requires station refs;
  journal and Nicole plus functional structural checks (cells, navmesh, doors, ownership) are kept,
  while the forge, smelter, enchanting table, and desk are CK-owned scene content. The station
  sweep no longer blocks shell deletion. `GooBelt_NicoleHouseFaction` is code-owned at `0x000854`
  with a source stub carrying `Can Be Owner`; `--add-source-stubs` inserts or repairs the stub and
  `ManualSource.Apply` skips it so the code record wins. `0.3.39` builds with the reduced **562** checks and 13 PEX after dropping the station/desk checks, adding the stage-50 player welcome, removing the duplicate belt-equip return notification, switching Nicole to `FemaleSultry`, and rewording the stage-50 opening line.
- **Manual source/merge spike (headless PASS, 2026-11-05):** a partial `GooBelt.esp` with the
  target cell, `GooBelt_Nicole`/`GooBelt_Journal` stubs, a new interior cell, a new static, and a
  placed ref was written and read back, then merged into a code-only target. The source needed
  only `Skyrim.esm`; the merged output kept the five real masters, code NPC/book won over the
  stubs, new records copied, no duplicate FormKeys appeared, `NextFormID` ended at `0x1003`, and
  HEDR counts matched records+groups (source 57, merged 129). Artifacts:
  `build/manual-source-spike/`. CK/xEdit smoke-open was completed in the 0.3.47 source pass.
- **Mutagen filename/ModKey rule (verified in spike):** Mutagen refuses to write a plugin whose
  filename does not match its ModKey (`GooBelt.esp != GooBelt.source.esp`). The manual source must
  therefore be named exactly `GooBelt.esp` in its own directory.
- **Generic top-level copy caveat (verified in spike):** `EnumerateMajorRecords()` also yields
  nested placed refs, landscape, and navmesh records. A generic copier must skip
  `IPlacedGetter`/`ILandscapeGetter`/`INavigationMeshGetter` plus worldspaces/cells before calling
  `GetTopLevelGroup`, or it throws `Unknown major record type`.
- **HEDR record counting (verified by parsing binaries, 2026-11-05):** `HEDR.NumRecords` equals
  file records excluding TES4 plus groups. Checked against the former donor
  `assets/ck/GooBelt.ck-edited.esp` (97 records + 39 groups = 136), `Skyrim.esm`
  (869687 + 50494 = 920181), and `Update.esm` (16487 + 4898 = 21385). `build/GooBelt.esp`
  `0.3.30` stamped 136 but actually contained 88 records + 32 groups = 120 because `HeaderFix`
  copied the donor count. `0.3.31` computes and writes the real count (120).
- **The former legacy donor was not a manual-only source (verified by parsing, 2026-11-05):**
  `assets/ck/GooBelt.ck-edited.esp` was a full ~0.3.18 snapshot with 9 masters (including
  `Update.esm`, `Dragonborn.esm`, `SexLabAroused.esm`, and DD Expansion/Contraptions), stale
  QUST/ARMO/DIAL/BOOK/NPC records, `GooBelt_ShackMarkerRef` at `0x833`, and `GooBelt_NicoleRef`
  at `0x834`. Copying it wholesale would collide with current records and regress content; the
  new source must be bootstrapped/cleaned first.
- **Legacy placement ownership (pre-0.3.31):** `Records/World.cs` created the cell and refs from
  hard-coded coordinates, while `Infrastructure/PluginIO.cs` copied only landscape/navmesh/
  placement from the donor. Both were removed in 0.3.31.
- **Devices:** the inventory ARMO uses `UD_CustomDevice_EquipScript`, the rendered ARMO uses
  `UD_CustomBelt_RenderScript`, and the removal token is registered in
  `UDCustomDeviceMain.UD_QuestKeywords` and injected on demand. Soul Lock value `0x7FE400`
  encodes difficulty 255 and accessibility 100.
- **Records:** all GooBelt FormIDs are explicit in `Data/FormIds.cs` and checked against the
  `Data/FormIdManifest.cs` snapshot on every build. Phase 1 uses `000800`–`00080D`, Phase 2
  `00080E`–`000862`, Nicole's class/combat style are `000852`/`000853`,
  `GooBelt_NicoleHouseFaction` is `000854`. `GooBelt_NicoleHouseLocation` is no longer
  code-owned: `000855` is retired/deallocated, and the location is source-authored at manual
  FormID `0x002B94` with the map marker `GooBelt_NicoleHouseMapMarker` at `0x002630`.
  The Goo-Steel Chastity Bra reserves `000856`–`00085E`
  (`BraRecipeUnlocked` 0x856, bra inventory/rendered 0x857/0x858, recipe 0x859, bra TS 0x85A,
  bra ARMA 0x85B, bra topic/branch/info 0x85C–0x85E); Nicole's routine packages occupy
  `0x00085F`–`0x000862`; the Warded collar, texture sets and armatures take `000863`–`00086A`, the
  `GooBelt_WardedMonitor` quest is `00086B`, and the cuffs, recipe unlock global, five recipes, Goo Evolution quest and Trapped in Wards quest take
`00086C`–`00089D` (`FormIds.Phase3End`), and the next free ID is `00089E`. The
  written output `NextFormID` follows the CK source (currently `0020CE`), so the manual range and
  all CK-created records stay reserved. No
  `NextKey`/`AssignKey` allocator remains. Masters are written in explicit load order with
  `Skyrim.esm` first. The source migration keeps code IDs `< 0x1000`, moves the existing placed
  refs `0x82E`-`0x833` to manual ownership (IDs unchanged), and reserves `>= 0x1000` for new CK
  records.
- **Nicole:** custom class `GooBelt_NicoleClass` (Alteration/Conjuration/Restoration = 3 each,
  Destruction = 0), custom `GooBelt_NicoleCombatStyle` copied from `csHumanMagic`, no template and
  an exported face (race Nord `Skyrim.esm:0x00013746`; Speed Mult 100), `PcLevelMult` 1.0 with min 10 /
  max 50, +50 health / +500 magicka, the four-package daily routine, and a static tiered
  spell/perk list. No Destruction spells or perks.
- **House welcome:** `GooBelt_QuestController.WelcomePlayerToHouse` adds the player to
  `GooBelt_NicoleHouseFaction` at rank 0 when stage 50 is set and again on load for saves at
  stage 50 or later; the controller property is bound to `0x000854` and checked in
  `ContentVerifier` (`Scripts/Source/GooBelt_QuestController.psc:157`,
  `tools/GooBelt.Records/Records/Quests.cs:60`).
- **Belt recovery:** `GooBelt_NicoleScript` on `GooBelt_NicoleRef` watches `OnItemRemoved` and
  returns/re-equips either the inventory or rendered belt; `GooBelt_QuestController` re-equips on
  player load. Skyrim's quest-object flag is alias-based, so the script guard is the reliable
  block for this dynamically equipped inventory item.
- **Play-test log (2026-11-05):** Nicole cast Revenant (`00096D94`), Close Wounds (`000B62EF`),
  Oakflesh/Stoneflesh (`0005AD5C`/`0005AD5D`), and Conjure Flame Atronach (`000204C3`); no
  Destruction spells appeared. The pickpocket guard logged recovery after a removal attempt. The
  08:58 stack dump was UD_ModifierManager/UD slot load, not a GooBelt error.
- **In-repo dependency fetch (verified 2026-11-05):** `tools/bootstrap-deps.sh` clones each lock
  entry with `--filter=blob:none --no-checkout --sparse`, applies the lock's no-cone patterns,
  then fetches and checks out the pinned SHA (`tools/bootstrap-deps.sh:196-218`; pins and scopes
  in `tools/deps.lock:9-11`). A clean `--pin` into `/tmp/opencode/deps` measured PAPYRUS 9.9 MB
  (compiler/assembler/Flags/SRC only, no `Natural Docs`/`GeneratedDocu`), UnforgivingDevices
  4.1 MB with 203 `.psc` under `Scripts/Source`, and DeviousDevicesNG 4.5 MB
  (`Devious Devices - Expansion.esm`, 3,828,110 bytes). `--check` re-validated the same tree
  without network; `--refresh` and `--refresh=PAPYRUS` re-fetched after removal; a second
  `--pin` stayed on the same three SHAs. Compile defaults now point at these checkouts
  (`tools/compile-papyrus.sh:16,20`) and `tools/GooBelt.Records` still builds against Mutagen
  0.54.4 with 0 warnings.
- **Inescapability:** DD/UD's struggle, cut, lockpick, and durability paths are script-level;
  `GooBelt_BeltRenderScript`/`GooBelt_EquipScript` override the relevant gates and force zero
  durability/lock chances. Keep the inventory VMAD (`UD_CustomDevice_EquipScript`) and rendered
  VMAD (`UD_CustomBelt_RenderScript`) property contracts in `Records/Items.cs` unchanged unless the
  device API changes.

- **Goo-Steel Chastity Bra sources (verified 2026-11-06):** recipe base
  `zad_braPaddedInventory` is `01775A:Devious Devices - Integration.esm` (Steel Chastity Bra
  (Padded)); device keyword `zad_DeviousBra` is `00003DFA:Devious Devices - Assets.esm`;
  visual ARMA template `zadx_chastitybra_Padded_LS_BlackAA` is `0012D3:Devious Devices -
  Expansion.esm` (female-only, one `braPadded` index-0 alternate texture, `BOD2` flags
  `0x04200000` = slots 56 + 51); rendered ARMO slot is `0x04000000`.
- **Lustrous Black texture base (verified 2026-11-07):** belt TS `zadx_chastitybelt_ls_blackTS`
  is `000D62:Devious Devices - Expansion.esm` (diffuse/normal/env mask
  `devious\devices\Naaitsab\lustrous\beltPadded_ls_black_d.dds`, `beltPadded_ls_n.dds`,
  `beltPadded_ls_em.dds`; environment `devious\cubemaps\zad_chitin_e.dds`); bra TS
  `zadx_chastitybra_ls_blackTS` is `05862A:Devious Devices - Expansion.esm` using
  `braPadded_ls_black_d.dds`, `braPadded_ls_n.dds`, `braPadded_ls_em.dds` and the same chitin
  environment. Since 0.3.55 our texture sets reference these DD paths directly; the mod no
  longer ships copies (formerly in `assets/textures/goobelt/latex_2`).
- **Bra blocking scope:** two layers. `zad_DeviousBra` blocks another bra and makes UD's
  `EquipFilterPiercingN` refuse menu-driven nipple piercings (`UD_CustomDevice_EquipScript.psc:588-598`),
  but that filter returns 0 (allow) for silent equips (no menu open; DD `zadEquipScript.psc:153`).
  UD's Abadon routes only check `WornHasKeyword(zad_DeviousPiercingsNipple)`
  (`UD_Outfit.psc:206-219`, `UDItemManager.psc:15`), and the Papyrus log showed `UD_OutfitAbadon`
  locking a piercing with the bra worn. So the rendered bra also carries
  `zad_DeviousPiercingsNipple` (`Devious Devices - Assets.esm:0x00CA39`), which makes DD count the
  wearer as having nipple piercings for vibration (DD `zadLibs.psc:1961`, `2057`). The body slot
  stays 0x04000000 only (plus ARMA 56 + 51); a slot clash would displace worn items, not refuse
  them. It must not carry `zad_DeviousPlugAnal`, `zad_DeviousPlugVaginal`,
  `zad_DeviousPiercingsVaginal`, or `zad_BraNoBlockPiercings`; the belt never carries the nipple
  keyword.
- **`agy` texture CLI (research history, 2026-11-06):** the local Antigravity CLI is `agy`
  1.4.12 at `~/.local/bin/agy`; the old `gemini` CLI fails with `IneligibleTierError`. `agy` has
  a built-in `generate_image` tool/image-generator subagent. The final assets do **not** use
  `agy`; they use the programmatic conversion tool below. The `agy` path produced a high-gloss
  env mask and unreliable normals.
- **Player-filled Black Soul Gems (verified 2026-11-08, `Skyrim.esm`):** the empty Black Soul Gem SLGM
  `0x2E500` (`SoulGemBlack`) has NAM0 (Linked To) = `0x2E504` (`SoulGemBlackFilled`, SOUL=5, SLCP=5), so
  soul trapping into an empty black gem yields the filled base form `0x2E504`. Vanilla relies on it:
  Rising at Dawn VC01 INFO `0x05DB9C` (`VC01FilledBlackSoulGemTopic`) is conditioned on
  GetItemCount `0x2E504` >= 1. Our `0x2E504` checks (Soul Key sale, Warded recipes) therefore accept
  player-filled gems.
- **Covered devices are put back (0.3.67; unverified in game):** logic in
  `GooBelt_WardedMonitorScript.psc:386-640` (`OnRestraintRemoved` `:451`, `RelockOne` `:535`,
  `ResetRelockState` `:608`), fed (0.3.69) by `GooBelt_WardedPlayerAlias.OnItemRemoved`, now unfiltered (the 0.3.67 `Restraints` alias
  was dropped: reasoned, unverified that a running quest does not gain a new alias or its script on an old
  save; the play-test of 0.3.68 logged nothing on such a save). Read from the pinned sources:
  - On a UD unlock the rendered device is what leaves the inventory: `UD_CustomDevice_EquipScript.psc:943`
    (`akActor.RemoveItem(deviceRendered, ...)`), so `OnItemRemoved` receives the rendered form (0.3.69).
  - UD aborts a lock when the wearer already wears the new device's type keyword:
    `UD_CustomDevice_EquipScript.psc:678` (`WornHasKeyword(zad_DeviousDevice) && CheckConflict`), and
    `CheckConflict` returns true by default (`:1022`). Our covers carry those keywords
    (`Records/Items.cs:44-57,64-72`), so the cover keyword is stripped for the lock.
  - `libs.LockDevice(force=true)` swaps out the worn device with the keyword
    (`zadlibs_UDPatch.psc:113-116`), i.e. our cover, so the lock is never forced.
  - UD's "belt prevents this plug" filter (`UD_CustomDevice_EquipScript.psc:452`) and the piercing
    filters (`:539,579`) return 0 when silent. `LockDevicePatched` adds the actor to `zad_AlwaysSilent`
    (`zadlibs_UDPatch.psc:110,135`), and DD's `ShouldEquipSilently` returns true for it
    (`DeviousDevicesNG/dist/scripts/source/zadEquipScript.psc:147-150`; that file is not in the
    pinned sparse scope, the sibling clone was read). `UD_CustomDevice_EquipScript.psc:1078` ORs more
    silent cases. So a silent lock under our belt/bra passes the filters.
  - PO3 `RemoveKeywordOnForm`/`AddKeywordToForm` exist (`tools/deps/PAPYRUS/SRC_PO3/PO3_SKSEFunctions.psc:152-153`,
    `AddKeywordToForm` as used by UD at `UD_Modifier_Armor.psc:84`); UD detects the plugin with
    `PluginInstalled("po3_PapyrusExtender.dll")` (`UnforgivingDevicesMain.psc:596`), the same native we
    call (`zadNativeFunctions.psc:81`). `tools/compile-papyrus.sh:62` already includes `SRC_PO3`.
  - Rendered to inventory: UD stores `UD_InventoryDevice` on the rendered form when a device is
    equipped (`UD_CustomDevice_EquipScript.psc:324`); fallback `zadNativeFunctions.GetInventoryDevice`
    (`zadNativeFunctions.psc:39`).
  - Lockout, charm and quest isolation: `ExtendLockout` has one caller, `GooBelt_EquipScript.LockDevice`
    (`GooBelt_EquipScript.psc:66`), which only runs on our own inventory records carrying `WardedMonitor`
    (`Records/Items.cs:596-599`), never on a plug or piercing. `SetLockUntil` is reached only from
    `ExtendLockout` and `ReleaseHeldLockout`. The re-lock does not touch `_charmGranted`/`_ignoreRemovals`
    (only `RefreshOnce` and the charm functions do, and the alias events that call `Refresh` filter on
    our five Warded rendered forms). `AddExposure` is called only by our belt render script
    (`GooBelt_BeltRenderScript.psc:86`), and `NotifyBeltEquipped` only by our equip script.
  - Unverified (reasoned): `RemoveKeywordOnForm` takes effect for `WornHasKeyword` immediately; an alias
    with no inventory filter receives `OnItemRemoved` for every item and the Magic Key's removal raises
    it for the rendered device; form edits made through the extender last for the session (so a
    same-session reload needs the restore in `ResetRelockState`); papyrus threads resume after a load
    (handled by the `_generation` counter either way). The strip is on the shared base form, so Nicole
    wearing the same Warded record would briefly lose the keyword too.

## Goo-Steel Chastity Bra (post-quest)

- **Unlock:** Nicole's top-level topic at `GetStage GooProtection >= 70`, subject Nicole,
  `GooBelt_BraRecipeUnlocked == 0`; the topic hides once the recipe is unlocked.
- **Prompt:** "Do you know how to make a goo-steel chastity bra to block piercings?"
  (68 characters).
- **Response:** "You already know, it's the same process as the chastity belt." (61 characters).
- **Recipe:** forge, 1 × Steel Chastity Bra (Padded) `01775A:Devious Devices - Integration.esm`
  + 1 × Concentrated Black Goo `1553DF:UnforgivingDevices.esp`, gated by
  `GooBelt_BraRecipeUnlocked == 1`.
- **Mechanics:** female-only, inescapable, quest-device token, Soul Key removal. Blocks only
  other chastity bras and nipple piercings. Plugs and genital piercings remain belt-only.
- **Visuals:** mod-owned `GooBelt_BraLatexBlackTS`/`AA` naming DD's Lustrous Black bra files,
  and DD's `braPadded_go.nif` with ARMO alternate textures for the ground model, so ground and
  worn models match DD's Lustrous Black appearance. No global DD texture override.

### Texture base (2026-11-07)

`0.3.46` replaced the generated Goo-Steel atlas with DD's **Lustrous Black** maps, copied into
the mod's own paths. Superseded in 0.3.55: those copies were deleted and the texture sets now
name DD's own files, so there are no mod-owned Goo-Steel DDS files to edit.

### Historical texture conversion (programmatic, 0.3.45)

The `0.3.45` bra maps were generated by `tools/convert-goo-latex-textures.py` from the
**Steel Chastity Bra (Padded)** maps using the generated belt as the style reference. This is
no longer the shipped asset base; the tool was deleted in 0.3.55. The Gemini/`agy`
path was abandoned earlier: it produced a high-gloss white env mask and unreliable normals.

```bash
python3 tools/convert-goo-latex-textures.py \
  --reference-d assets/textures/goobelt/latex_2/belt_latex_d.dds \
  --reference-n assets/textures/goobelt/latex_2/belt_latex_n.dds \
  --reference-em assets/textures/goobelt/latex_2/belt_latex_em.dds \
  --target-d path/to/steel_d.dds \
  --target-n path/to/steel_n.dds \
  --target-em path/to/steel_em.dds \
  --output-dir build/texture-research/device \
  --prefix device_latex --write-dds
```

Transformations:

- Diffuse: flat reference-interior colour plus a tiny amount of reference-interior noise,
  filling the target UV islands with the belt's smooth material. `--diffuse-mode tone` keeps the
  older blur + tone-map mode.
- Normal: flatten the target normal RGB to the reference belt normal's covered-region mean/sd
  (the belt normal is much flatter than the steel source); flatten the covered-region alpha/gloss
  to the reference belt normal's nonzero median (230/255), background 0. `--normal-rgb keep`
  disables the RGB flattening.
- Env: luminance mean/max map to the reference belt env, then `--env-scale 0.30` (the bra is 40%
  darker than the matched reference, then a further 50% darker). Use a different scale for other
  devices.

The tool writes PNGs and optional DXT5/DXT5/DXT1 DDS files. The normal DDS is composed in two
steps so ImageMagick does not premultiply/darken the normal RGB.

**Build result (2026-11-07):** `0.3.46` swapped the DDS contents to the Lustrous Black base and
`tools/build-package.sh 0.3.46` passed **688 checks** with **15 PEX**; ESP SHA-256
`84e7635c...` (unchanged from 0.3.45). The 0.3.45 generated-art build used the programmatic
conversion tool with ZIP `0469e5f8...`. In-game bra texture/blocking acceptance remains.

## Reproduction checklist

- `0.3.30` reorganises the records tool into `Records/`, `Data/`, `Verify/`, and
  `Infrastructure/`, adds `--verify`/`--help`, and keeps the ESP hash unchanged.

1. Run `tools/bootstrap-deps.sh`; it fetches the pinned sources into `tools/deps`.
2. Set `GOOBELT_SKYRIM_SOURCE` to the live game's `Data/Skyrim.esm` (path above), or copy
   that file to `tools/deps/Skyrim.esm`.
3. Goo-Steel textures come from the installed Devious Devices (no mod-owned copies since
   0.3.55); Warded textures are generated (`tools/generate-warded-textures.py`). The
   generated-art `agy`/`convert-goo-latex-textures.py` flows above are historical, and that tool
   was deleted in 0.3.55 with the `latex_2` files it needed as a reference.
4. Build with `tools/build-package.sh <version>` and install the resulting ZIP in MO2.
5. Use `--dump` for record checks; the verifier's FormID audit rejects moved or duplicate IDs.
6. Use the live MO2 logs for play-test failures.
