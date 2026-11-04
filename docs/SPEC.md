# Goo Resistant Chastity Belt — Consolidated Specification

This is the single authoritative requirements document for the mod. It replaces the separate
Phase 1/2 brief (`docs/spec.md`) and the Phase 2 implementation specification
(`docs/PHASE2_SPEC.md`). Where an earlier document conflicted with a later user decision, the
later decision is recorded here; the implementation evidence and live status remain in
`PLAN.md`.

The mod is an independent Skyrim SE/AE add-on built on **Devious Devices NG** and
**Unforgiving Devices**, with **Devious Curses** support in Phase 3. It must not modify those
mods in place. All record edits go into this mod's own plugin; other plugins are read-only
sources.

## 1. Phases

1. **Phase 1 — Goo Resistant Chastity Belt:** the belt, its key, its inescapability, and its goo
   blocking.
2. **Phase 2 — Goo Protection quest:** the guard prompt, Wylandriah, Nicole's shack, the journal,
   the gated belt recipe, and the repeatable Soul Key sale.
3. **Phase 3 — Belt evolution:** warding variants, the researcher's collar, the Lesser/Greater
   Soul Keys, and Nicole's self-experiment.
4. **Phase 4 — Packaging and walkthrough:** FOMOD packaging, CI, and the player walkthrough.

Phase 3 is design-only at the time of consolidation. Phase 4 is an implementation/packaging
phase, not additional story content.

## 2. Dependencies and compatibility

- **Required:** Skyrim SE/AE, Devious Devices NG, Unforgiving Devices.
- **Phase 2 optional:** Devious Curses. The preferred path is a soft dependency: the plugin does
  not master Devious Curses, and runtime code guards use of it with
  `Game.GetModByName("Devious Curses.esp") != 255`.
- **Voice:** Fuz Ro D-oh is an accepted soft dependency for unvoiced dialogue. Custom voice
  acting is not required.
- **No other-mod edits:** do not edit `../UnforgivingDevices`, `../DeviousDevicesNG`,
  `../DeviousCurses_extracted`, or any other external mod. The only intended fallback that would
  touch another mod is a PR into Unforgiving Devices, and only with explicit user approval.
- The belt is **female-only**. The worn model has no male variant by user decision.
- Existing saves with Phase 1 belts and Soul Keys must continue to work. Phase 2 disables the
  key forge recipe but does not invalidate already-owned keys.

## 3. Phase 1 — Goo Resistant Chastity Belt

### 3.1 Core behaviour

- Adds the **Goo Resistant Chastity Belt**, a black latex/steel chastity belt.
- Description: a chastity belt with goo worked into the metal, softening it and making it
  skin-tight, stopping goo from entering under the belt and blocking plugs and piercings.
- The belt cannot be escaped through struggling, cutting, or lockpicking. During Phase 1 the
  only legitimate unlock is the **Soul Key**.
- The belt is protected as a DD/UD quest device. Removal must go through the mod's authorized
  path, not through ordinary DD/UD removal menus.
- The Phase 1 Soul Key is reusable; using it does not consume it. Phase 2 removes only the
  forge recipe, not existing keys.

### 3.2 Crafting

- Belt recipe at a forge:
  - 1 × **Steel Chastity Belt (Padded)** (`zad_beltPaddedInventory`,
    `009A7B:Devious Devices - Integration.esm`).
  - 1 × **Concentrated Black Goo** (`UD_ConcentratedBlackGoo`,
    `1553DF:UnforgivingDevices.esp`). This is the spec's "Concentrated Goo".
- Phase 1 also has a forge recipe for the Soul Key:
  - 1 × Black Soul Gem.
  - 1 × Iron Ingot.
- **Phase 2 supersedes the key recipe:** the key recipe is removed from the final plugin. The
  belt recipe remains, but becomes journal-gated in Phase 2.

### 3.3 Inescapability and removal

- The rendered device carries the normal DD/UD device keywords and a quest-device marker; the
  inventory device carries the removal token and `zad_QuestItem`.
- A private removal token is registered into `UDCustomDeviceMain.UD_QuestKeywords` so UD's own
  quest-device path can remove the belt when authorized.
- `unlockRestrain` is overridden: the parent implementation is called only when the Soul Key (or
  a later authorized Phase 3 evolution/removal path) is used, or during UD's
  `UD_blockSlotUpdate` debug bulk-cleanup path.
- The token must be injected on demand as well as at init because UD can drop the registration
  after `UpdateQuestKeywords` or a reload.
- UD MCM debug **Remove All Devices** removes the belt through the debug path. This is a known
  consequence of the current token/cleanup design, not an intended normal unlock.
- Weapon hits, struggle attempts, lockpicking, and ordinary device-menu removal must not reduce
  durability, health, or unlock state.

### 3.4 Goo blocking

The belt blocks new devices from both goo paths:

- **Abadon goo** from traps and potions.
- **Purified Goo**, which spawns non-Abadon devices.

Blocked categories are:

- anal plugs;
- vaginal plugs;
- vaginal/genital piercings.

The rendered belt carries `zad_DeviousPlugAnal`, `zad_DeviousPlugVaginal`, and
`zad_DeviousPiercingsVaginal`.

Nipple piercings are deliberately **not** blocked. Other device categories, including collars,
gags, hand restraints, and other bondage, may still spawn unless a later phase adds a broader
warding effect.

Existing devices are not removed when the belt is equipped. DD's conflict handling only
unequips the new device on a slot conflict, so a plug or piercing equipped before the belt can
remain under it; the belt's worn keywords then block new ones.

### 3.5 Visuals

- Custom texture set `GooBelt_LatexBlackTS` (`00080C`).
- Custom female-only ArmorAddon `GooBelt_LatexBlackAA` (`00080D`), copied from DD's
  `zadx_chastitybelt_Padded_ls_BlackAA` (`058633:Devious Devices - Expansion.esm`) with the
  source female model and alternate textures.
- TextureSet paths are relative to `Data\Textures`; do **not** prefix them with `textures\`.
- Do not change DD's own belt textures or add a global texture override.
- Fine visual polish belongs to manual CK work, not automated records.

### 3.6 Phase 1 acceptance

- The belt equips, renders black on a female character, and hides the body slot correctly.
- Struggling, cutting, lockpicking, and ordinary removal are unavailable or ineffective.
- The Soul Key removes the belt and remains in inventory.
- The belt recipe consumes exactly one Steel Chastity Belt (Padded) and one Concentrated Black
  Goo.
- Abadon and Purified Goo cannot add anal/vaginal plugs or vaginal piercings while the belt is
  worn; nipple piercings can still be added.
- Pre-existing plugs/piercings stay equipped; new ones are blocked.
- Save/reload preserves the lock, the removal token, and the key behavior.
- Papyrus logs contain no GooBelt script errors during equip, struggle, removal, or reload.

## 4. Phase 2 — "Goo Protection" Quest

### 4.1 Locked decisions

| Decision | Value |
| --- | --- |
| Court wizard | **Wylandriah**, Riften |
| Researcher | **Nicole**, essential, female, vanilla mage robes |
| Shack | Exterior-only static shack northwest of **Yngol Barrow**, Tamriel grid 37,10 |
| Shack placement | Static placed references in an exterior cell override; editable in Creation Kit; no interior cell or loading door |
| Shack contents | Smelter, forge, enchanting table, desk, journal |
| Guard prompt | Generic guards only, never named guards |
| Visibility | Devices visible to NPCs; clothing-hidden devices do not count |
| Journal visibility | The main quest does not appear in the journal until the guard comment is heard |
| Belt recipe | Unlocked by reading Nicole's journal |
| Key source | Nicole sells the actual Soul Key item for 1 Black Soul Gem + 500 gold |
| Key recipe | Removed/disabled; the Phase 1 key recipe is unavailable |
| Key purchase limit | Repeatable, no cap |
| Devious Curses | Soft dependency preferred; hard dependency only if the soft route cannot work |
| Voice | Fuz Ro D-oh accepted; no custom voice acting required |

### 4.2 Quest entry and guard prompt

The main quest is hidden until the player hears a guard comment.

- `GooBelt_GuardMonitor` is a hidden Start Game Enabled, Run Once quest with type **None**. It
  has no name, objectives, or journal entries.
- The guard prompt is a player-initiated dialogue topic:
  **"I hate the goo in those Nordic ruins."**
- It is available only when:
  - the speaker is in `GuardDialogueFaction` (`0002BE3B`);
  - `GooBelt_VisibleDD` is 1;
  - `GooProtection` has not reached stage 10;
  - the speaker is not in combat.
- The guard reply points the player to **Wylandriah** in Riften and starts
  `Goo Protection` at stage 10 through `TIF_GooBelt_GuardComment`.
- The automatic `Hello` greeting is deliberately removed because it was unreliable.
- The guard question is the only entry point; a separate "accept quest" prompt is not required.
- The monitor's SEQ file is generated from the Start Game Enabled quest list.

### 4.3 Visibility detection

Preferred path when Devious Curses is loaded:

```papyrus
DCursesLib.NumDevicesVisible(player) > 0
```

This is the reference definition of "devices visible to NPCs", including devices hidden by
clothing.

Fallback when Devious Curses is absent or its native call cannot be used:

- check DD-rendered devices in exposed categories: belt, collar, gag, heavy bondage, armbinder,
  yoke, straitjacket, suit, boots, and gloves;
- do not false-positive for plugs or piercings, which are treated as hidden by default;
- accept that the fallback may false-positive when clothing hides an exposed-category device;
  this is a degraded path only.

The monitor samples visibility on a short timer (approximately every 2 seconds), stores the
result in `GooBelt_VisibleDD` (0/1), and must not fire while the player is in combat or already
in dialogue. Equip/unequip events are optional; the timer is sufficient.

### 4.4 Quest stages and objectives

`GooProtection` is a non-Start-Game-Enabled **Side Quest** named **Goo Protection**. It starts at
stage 10 only from the guard monitor.

| Stage | Entry | Objective | Marker | Side effects |
| --- | --- | --- | --- | --- |
| 10 | Guard comment heard | Talk to Wylandriah in Riften | Wylandriah | Main quest appears in the journal |
| 20 | Wylandriah dialogue | Find Nicole's shack in the wilderness near Yngol Barrow | `GooBelt_JournalRef` | Nicole remains disabled |
| 30 | Journal read at the shack | Craft and wear the Goo Resistant Chastity Belt | None | Belt recipe unlocked |
| 40 | Belt equipped after stage 30 | Return to Nicole's shack tomorrow | **None** | One-game-day Nicole return timer starts |
| 50 | Timer expires | Talk to Nicole | Nicole | Nicole is enabled; player tells her they wore the belt |
| 60 | Nicole confrontation | Ask Nicole for a Soul Key | Nicole | Key purchase becomes available |
| 100 | First successful key purchase | None | None | Quest completes; repeat purchases remain available |

Rules:

- Stage 100 is set immediately after the first successful key purchase.
- The stage-40 objective has no alias target and no visible marker.
- Nicole enables only after `Utility.GetCurrentGameTime()` reaches the stored return time
  (`GooBelt_NicoleReturnTime`), one game day after the belt is equipped; stage 50 is set at that
  point.
- If the player is already wearing the belt when stage 30 is set, advance directly to stage 40.
- Journal reads before stage 20 must not advance the quest to 30.
- The stage-20 objective targets the placed journal reference; there is no separate visible
  marker ref.

Quest description:

> A reclusive researcher near Yngol Barrow may know how to survive the goo. Craft her belt and
> wear it to earn her help.

### 4.5 Wylandriah

- Vanilla Wylandriah in Riften.
- Dialogue is available at stage 10 only.
- She explains that a reclusive researcher named Nicole studies the goo near Yngol Barrow and
  that Nicole's shack is the best lead.
- Dialogue advances the quest to stage 20 and displays the shack objective.
- Her alias is required and forced to her placed reference. It must use `AllowDisabled` and
  `AllowReserved`: `FreeformRiften14` reserves Wylandriah's reference, and omitting
  `AllowReserved` prevents the required alias from filling and stops the quest at stage 0.
- No new voice assets; use existing Wylandriah voice lines or Fuz Ro D-oh silent voice.

### 4.6 Nicole

- New NPC `GooBelt_Nicole`, name **Nicole**.
- Female, essential, unique.
- Uses `POIMageYisra` as a **Traits-only** template to avoid custom facegen, with a local mage
  class and mage-robe outfit. Verify effective appearance and template voice in game.
- Initially disabled; enabled one game day after the belt is equipped.
- Lives/works at the shack, under or beside the roof.
- Dialogue:
  - At stage 50, the player says **"I put on the belt."** Nicole reacts with surprise and anger
    at the snooping, then offers to sell a key.
  - At stage 50+, she also answers **"Why did you make the belt?"** and **"What happened at
    Yngol Barrow?"**
  - At stage 60+, she offers the key sale: one Black Soul Gem and 500 gold, with the gem being
    the part she actually needs.
- Nicole is not a vendor-faction merchant for this transaction; the sale is dialogue/script
  driven.

### 4.7 Nicole's backstory

Nicole was a field researcher attached to the College of Winterhold, studying how the black goo
found in Nordic ruins reacts to enchanted metals and restraint fittings. An expedition into
Yngol Barrow ended badly: a containment vessel failed, a colleague was lost to the goo, and
Nicole was left with a lifelong fear of crowded halls and a stubborn need to understand what
happened. She has lived in a small field shack near the ruin ever since.

The shack is part laboratory, part forge, part apology. Nicole's journal records failed alloys,
the corrosive behaviour of raw goo, and the breakthrough: worked into steel while still warm, the
goo softens the metal just enough to make a skin-tight seal without losing its strength. She is
short with visitors, precise about materials, and uncomfortable being thanked. She keeps a
smelter, forge, and enchanting table because she refuses to depend on a city she no longer
trusts.

When the player first arrives she is away gathering concentrated goo and black soul gems. She
returns after the player has equipped the crafted belt, which is when she realises the player is
wearing her unfinished work. She will sell the Soul Key because she needs the Black Soul Gem for
her own research, not because she is generous.

These details are provisional in tone and may be revised without changing the quest structure.

### 4.8 The shack

- Use static placed references in a `wilderness cell 37,10` (`0000B474`) exterior cell override.
- Place the shack, crafting stations, desk, journal, Nicole, and objective target with stable
  EditorIDs so they are editable in Creation Kit.
- The cell override is intentional. Preserve the master cell fields and add only the GooBelt
  references; accept that other mods editing the same cell need conflict resolution. Do not
  create a partial override with missing master data.
- Use an Anise's Cabin modular exterior shell (the `Shack*` pieces) with a roof. Do not copy the
  basement interior (`AnisesCabin01`).
- No interior cell and no loading door.
- Under the roof:
  - smelter;
  - forge;
  - enchanting table;
  - desk/table with Nicole's journal.
- The shack is an exterior-only workshop, not a home.
- If the existing navmesh cannot support Nicole's pathing, use `L_NAVCUT` collision primitives
  or manual placement. Do not edit the vanilla navmesh if `NAVCUT` is sufficient.
- The CK-authored terrain, navmesh, and final `GooBelt_*` reference placements are preserved in
  the tracked donor `assets/ck/GooBelt.ck-edited.esp`; the build merges that donor into the
  generated ESP.

### 4.9 Journal and belt recipe

- New book `GooBelt_Journal`, displayed name **Nicole's Journal**, placed on the desk.
- The journal uses a vanilla book model and custom text; no custom meshes or textures.
- The journal is readable once the shack is present at stage 20.
- On read:
  - unlock the belt recipe (`GooBelt_BeltRecipeUnlocked = 1`);
  - if the quest is at stage 20, advance to stage 30 and display objective 30;
  - if the player already wears the GooBelt, immediately advance to stage 40 and start the
    one-game-day timer;
  - show `Nicole's notes have unlocked the Goo Resistant Chastity Belt recipe.`
- Reading before stage 20 may unlock the recipe but must not advance the quest.
- The Phase 1 belt `ConstructibleObject` remains and gains a condition requiring
  `GooBelt_BeltRecipeUnlocked == 1`.
- The Phase 1 Soul Key `ConstructibleObject` is removed entirely. There must be no craftable
  key recipe in the final plugin.
- Do not set the Nicole return timer from the journal read unless the belt is already equipped;
  the authoritative timer starts when the belt is equipped.

### 4.10 Key sale

Nicole sells the actual `GooBelt_SoulKey` item for:

- 1 × `BlackSoulGem` (`Skyrim.esm` `0002E500`);
- 500 × `Gold001` (`Skyrim.esm` `0000000F`).

The transaction is atomic:

1. Check both counts.
2. Remove both.
3. Add one `GooBelt_SoulKey` to the player.
4. If the quest is at stage 60, complete objective 60 and set stage 100.

If either item is missing, no items are removed and no stage changes. Repeat purchases after
completion are allowed and do not change the quest stage.

### 4.11 Record and script contract (Phase 2)

Reserve new FormIDs from `00080E` onward; do not reuse `000803–00080D`.

| FormID | Record |
| --- | --- |
| `00080E` | `GooBelt_VisibleDD` global |
| `00080F` | `GooBelt_BeltRecipeUnlocked` global |
| `000810` | `GooBelt_Journal` book |
| `000811` | `GooBelt_Nicole` NPC |
| `000812` | `GooProtection` quest |
| `000813` | `GooBelt_GuardMonitor` quest |
| `000834` | Wylandriah dialogue topic |
| `000837` | Nicole key-sale topic |
| `00083A` | Nicole "I put on the belt." topic |
| `00083E` | Nicole "Why did you make the belt?" topic |
| `000840` | Nicole "What happened at Yngol Barrow?" topic |
| `000844` | guard dialogue topic |

Scripts:

- `GooBelt_GuardMonitorScript` (extends Quest): owns visibility sampling, the guard topic
  conditions, and deferred starting of `GooProtection` at stage 10.
- `GooBelt_QuestController` (extends Quest): handles stages, journal unlock, the one-game-day
  Nicole timer, `NicoleConfronted()`, and `TryBuySoulKey()`.
- `GooBelt_JournalScript` (extends ObjectReference, attached to the placed journal reference):
  `OnRead` advances stage 20 → 30, unlocks the recipe, and shows the notification.
- `GooBelt_EquipScript` (extends `UD_CustomDevice_EquipScript`): notifies the controller when
  the player equips the belt.
- `TIF_GooBelt_GuardComment`, `TIF_GooBelt_Wylandriah`, `TIF_GooBelt_Nicole`,
  `TIF_GooBelt_NicoleBelt`: dialogue fragments.
- All scripts use `GooBelt:` trace prefixes and fail closed with a trace when required forms or
  properties are missing.

Quest aliases:

| ID | Name | Flags / target |
| --- | --- | --- |
| 0 | Player | optional, unique player |
| 1 | Wylandriah | required, forced ref, `AllowDisabled \| AllowReserved` |
| 2 | Nicole | optional, `AllowDisabled`, forced to placed Nicole ref |
| 3 | Journal | optional, forced to placed journal ref |
| 4 | ShackObjective | optional, `AllowReuseInQuest`, forced to placed journal ref |

Masters: keep the Phase 1 master order. Devious Curses is **not** a master on the soft path. The
plugin should carry `Skyrim.esm`, `SexLab.esm`, `Devious Devices - Assets.esm`,
`Devious Devices - Integration.esm`, and `UnforgivingDevices.esp` as required by the Phase 1
records.

Dialogue records must carry valid `SNAM` subtype names (`CUST`/`HIT_` as appropriate). All
`QUST` `QuestFormVersion` fields stay `0` for this plugin.

### 4.12 Persistence and edge cases

- Save/reload at every stage.
- Quest already running, completed, or reset.
- Guard comment delivered twice; stage and quest checks prevent duplicates.
- Player reads the journal before meeting Wylandriah.
- Player equips the belt before reading the journal.
- Player has no Black Soul Gem or insufficient gold.
- Player buys a key repeatedly.
- Player already owns a Soul Key from a Phase 1 save.
- Nicole disabled/enabled across save/reload.
- Console `SetStage` jumps.
- No key recipe is available at any forge.
- Belt recipe is unavailable before the journal is read and available afterwards.
- Quest does not appear in the journal before the guard comment.
- Clothing-hidden devices do not trigger the guard prompt.

### 4.13 Automated verification

`tools/GooBelt.Records` must generate and re-read the plugin, and its verifier must assert:

- one `wilderness cell 37,10` cell override with the static shack and merged CK data;
- no runtime spawner quest or script;
- no Soul Key recipe;
- the belt recipe has the unlock condition;
- quest stages, objectives, aliases, scripts, and properties;
- guard, Wylandriah, and Nicole dialogue conditions and fragments;
- Nicole's essential flag, outfit, template, and initially-disabled state;
- globals, fixed texture/ArmorAddon FormIDs, and the absence of a key recipe;
- generated SEQ entries for Start Game Enabled quests.

Papyrus scripts must compile, and the package build must succeed.

### 4.14 Phase 2 manual acceptance

- Guard comments only with visible DD; clothing-hidden devices do not trigger it.
- The quest is absent from the journal before the guard comment.
- Wylandriah directs the player to Nicole's shack.
- The shack contains the smelter, forge, enchanting table, desk, and journal under the roof.
- The journal unlocks the belt recipe; the key recipe is unavailable at a forge.
- Equipping the belt advances to the return stage with no visible marker.
- Nicole appears after one game day, is essential, and wears mage robes.
- The "I put on the belt" conversation advances to the key offer.
- The key sale removes exactly one Black Soul Gem and 500 gold, adds one key, and is repeatable.
- Missing ingredients remove nothing and change no stage.
- Save/reload works at every stage.
- Fuz Ro D-oh subtitles work if used.

## 5. Phase 3 — Belt Evolution and the Soul Key Arc

Phase 3 is not implemented yet. The requirements below preserve the original brief; unresolved
mechanics are called out rather than silently designed around.

### 5.1 Warding belt and evolution

- The Goo Resistant Chastity Belt evolves into a **Belt of Lesser Warding**.
- The warding belt also works like a **Warding Charm**, blocking devices from Devious Curses
  (the original brief calls it "Devious Curses NG"; the bundled build is Devious Curses 0.9.0.1).
- Each time the warding is applied, the player receives a notification that the belt has
  absorbed the power of the warding charm.
- After **10 warding applications**, the belt evolves.
- After the first evolution, the player can take the belt to Nicole, who puts a collar on the
  player to measure the evolution of the black goo within the belt.
- The player keeps the collar on while Nicole observes whether the belt evolves further.
- After **10 more warding triggers**, the belt evolves into the **Belt of Warding (Greater)**;
  the player can then return to Nicole.
- At this point the Soul Key part of the quest is pushed later in the arc.
- The Goo Resistant Chastity Belt can now be struggled out of, but only with difficulty, and it
  is destroyed in the process.

### 5.2 Lesser Soul Key

Nicole develops a key that can negotiate with the sentient belt: the **Soul Key (Lesser)**.

- The player brings Nicole a Black Soul Gem.
- Nicole produces a Soul Key (Lesser).
- The Lesser key removes the belt, but in return it locks on a random device that cannot be
  removed until the belt is locked back on.
- Nicole asks for more time to overcome the side effect and removes the collar.
- The Lesser key is reusable.

### 5.3 Nicole's self-experiment and the Greater Soul Key

- When the player returns to Nicole a few days later, she is naked except for a belt like the
  player's and is trapped; she has used herself as a research subject.
- She believes she has found a way, but it requires:
  - a Dragon Soul;
  - an empty Black Soul Gem;
  - Concentrated Goo.
- Nicole can craft the key for the player. The brief says "each will cost two of the item"; this
  is ambiguous and must be confirmed before implementation (two of each ingredient, or two
  Dragon Souls, etc.).
- After Nicole crafts one greater key, **two in-game weeks** must pass before she can craft
  another Greater Soul Key.
- The Greater Soul Key is destroyed on use.
- The Lesser Soul Key remains reusable.

### 5.4 Phase 3 implementation questions

These are open design questions, not settled requirements:

- How Devious Curses "warding" consumption is detected. The native DLL exposes
  `DCurses_WardingGem` (`000845`) and `wardingCharmChance`, but no confirmed outgoing "ward used"
  event; `DCurses_EventTriggered` is the candidate surface.
- Whether the belt itself consumes a Warding Charm or merely blocks Devious Curses device
  applications.
- Whether the evolution counter is per belt, per player, or persisted separately.
- How the researcher's collar is equipped, observed, and removed, including outfit changes.
- The exact Greater Key ingredient count and whether "two of the item" means two of each
  ingredient.
- How the random locked device from the Lesser Key is selected and how it is released when the
  belt is re-locked.
- How Phase 3 evolution authorizes `unlockRestrain`; the Phase 1 gate blocks it unless an
  evolution authorization path is added.

## 6. Cross-Cutting Implementation Contract

### 6.1 Build and packaging

- Build MO2 packages with `tools/build-package.sh <version>`; do not hand-zip stale staging
  files.
- The generator writes `build/GooBelt.esp`, compiles Papyrus, stages `packaging/` and
  `assets/textures/`, renders the versioned readme/test plan, zips, and verifies the archive ESP
  hash and required entries.
- `GOOBELT_SKYRIM_SOURCE` must point at the game's `Data/Skyrim.esm` for the static cell
  override.
- `build-package.sh` merges the tracked CK donor `assets/ck/GooBelt.ck-edited.esp` by default;
  `GOOBELT_CK_SOURCE` overrides it. The donor supplies terrain, navmesh, and final `GooBelt_*`
  placements. Without it, the generated plugin has the shack refs but no terrain or navmesh
  edits.
- Do not commit generated ESPs, PEX, zips, dependency checkouts, or compiler binaries. The CK
  donor is the exception: it is tracked source.
- CI builds with the pinned dependencies in `tools/deps.lock`.

### 6.2 Manual CK residue

Manual CK residue is any final artifact that cannot be produced deterministically by Mutagen,
Papyrus, or this repo's scripts and must be authored or regenerated in Creation Kit or an
equivalent editor because it is editor-generated binary or spatial data. Record the artifact,
reason, researched workaround, fallback, and verification for each item.

Expected residue:

1. **Exterior navmesh** — only if the existing navmesh plus `L_NAVCUT` cannot support Nicole's
   pathing. Creation Kit is the practical generator/finaliser; xEdit fixes deleted navmesh, not
   generates it.
2. **Nicole facegen** — only if the vanilla template approach fails to produce a correct face.
   Prefer Traits-only template inheritance; CK Ctrl+F4 is the fallback.
3. **Optional visual polish** — lighting, clutter, occlusion, and fine placement. Not required
   for functional acceptance.

Not CK residue:

- static shack/furniture/journal/Nicole records;
- NPC records, essential flag, outfit, and class;
- quests, dialogue, aliases, globals, and recipe conditions;
- SEQ generation (`tools/GooBelt.Records` writes `build/seq/GooBelt.seq`);
- Papyrus compilation.

### 6.3 Phase 4 — Packaging and walkthrough

- Build a FOMOD from a clean tree.
- Add/retain a GitHub Actions workflow that builds a CI-versioned package from pinned
  dependencies and uploads it.
- Write `WALKTHROUGH.md` covering the manual residue and the player-facing walkthrough/test
  path.

## 7. Record and FormID Conventions

Phase 1 records (fixed; do not renumber):

| FormID | Record |
| --- | --- |
| `000800` | `GooBelt_DeviceKeyword` |
| `000801` | `GooBelt_RemovalToken` |
| `000802` | `GooBelt_SoulKey` |
| `000803` | Goo Resistant belt inventory |
| `000804` | Goo Resistant belt rendered |
| `000805` | Lesser Warding belt inventory |
| `000806` | Lesser Warding belt rendered |
| `000807` | Greater Warding belt inventory |
| `000808` | Greater Warding belt rendered |
| `000809` | `GooBelt_InitQuest` |
| `00080A` | belt forge recipe |
| `00080B` | Soul Key forge recipe (removed in Phase 2) |
| `00080C` | `GooBelt_LatexBlackTS` |
| `00080D` | `GooBelt_LatexBlackAA` |

Phase 2 records start at `00080E` as listed in §4.11. Do not reuse or renumber existing records.
New records should use stable EditorIDs and the `GooBelt_` prefix.

## 8. Verification Policy

- Every claim about library/API/framework behavior must be verified against the sources or a
  minimal script before code depends on it; unverified claims must be labelled as such.
- Automated checks must not be treated as engine proof. The plugin verifier and Papyrus compile
  are necessary but not sufficient; play-test checklists cover runtime behavior.
- Each phase round ends with plan checkboxes updated, verification evidence recorded, and manual
  residue listed for the user.
- Save/reload and console `SetStage` paths are part of the acceptance surface, not optional
  polish.

## 9. Related Detail Documents

- `docs/custom-texture.md` — texture/ArmorAddon research and the custom black-latex
  implementation.
- `docs/manual-ck-residue.md` — definition, current residue, and the CK/SSEEdit process.
- `docs/manual-shack-placement.md` — CK placement, terrain, navmesh, and donor-merge workflow.
- `docs/SPEC.md` — this document; the single requirements source.
- `PLAN.md` — current implementation status, evidence, known-unknowns, and phase checklists.
- `packaging/TESTPLAN.txt` — the player-facing test checklist (rendered into release packages).

## 10. References

- [Quest Data Tab](https://ck.uesp.net/wiki/Quest_Data_Tab) — quest type None, Start Game
  Enabled, SEQ requirement.
- [SEQ format reference](https://github.com/Avick3110/houseCARL/pull/91).
- [CK navmesh guidance](https://skyrimck.uesp.net/wiki/Category:Navmesh).
- [NAVCUT](https://skyrimck.uesp.net/wiki/NAVCUT).
- [xEdit deleted-navmesh tool](https://www.nexusmods.com/skyrimspecialedition/mods/89312).
- [Template Data](https://skyrimck.uesp.net/wiki/Template_Data).
- [Fuz Ro D-oh](https://www.nexusmods.com/skyrimspecialedition/mods/15109).
