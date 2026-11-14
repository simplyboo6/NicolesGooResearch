# Nicole's Goo Research — Specification

This is the authoritative requirements document for the mod. Implementation status, evidence,
and open task tracking live in `PLAN.md`.

The mod is an independent Skyrim SE/AE add-on built on **Devious Devices NG** and
**Unforgiving Devices**, with **Devious Curses** support in Phase 3. It must not modify those
mods in place. All record edits go into this mod's own plugin; other plugins are read-only
sources.

## 1. Phases

1. **Phase 1 — Goo-Steel Chastity Belt:** the belt, its key, its inescapability, and its goo
   blocking.
2. **Phase 2 — Goo Protection quest:** the guard prompt, Wylandriah, Nicole's farmhouse, the journal,
   the gated belt recipe, the repeatable Soul Key sale, and the optional post-quest Goo-Steel
   Chastity Bra.
3. **Phase 3 — Belt evolution:** the Warded Goo-Steel set, the Goo Evolution quest and the
   Trapped in Wards quest.
4. **Phase 4 — Packaging and walkthrough:** FOMOD packaging, CI, and the player walkthrough.

Phase 3 (the Warded set, ward charm, removal lockout, Goo Evolution and Trapped in Wards) is implemented and awaiting in-game acceptance. Phase 4 covers packaging and the player walkthrough.

## 2. Dependencies and compatibility

- **Required:** Skyrim SE/AE including the Dawnguard and Dragonborn DLC (both are masters),
  SKSE64 with Address Library, PapyrusUtil, SexLab, Devious Devices NG with the DD SE/AE 5.2
  assets, and Unforgiving Devices.
- **Masters, in order:** `Skyrim.esm`, `Dawnguard.esm`, `Dragonborn.esm`, `SexLab.esm`,
  `Devious Devices - Assets.esm`, `Devious Devices - Integration.esm`,
  `Devious Devices - Expansion.esm` (since 0.3.86; the DD NG version, for the Black Soul-Goo
  items, 5.3; also a master of Unforgiving Devices), `UnforgivingDevices.esp`.
- **Optional:** Devious Curses (soft dependency: the plugin does not master it, and runtime code
  guards use of it with `Game.GetModByName("Devious Curses.esp") != 255`); Fuz Ro D-oh (covers
  unvoiced lines); powerofthree's Papyrus Extender (puts back plugs and piercings removed from
  under the Warded belt and bra, 5.1.4).
- **No other-mod edits:** do not edit the UnforgivingDevices, DeviousDevicesNG, or Devious
  Curses checkouts, or any other external mod. The only intended fallback that would
  touch another mod is a PR into Unforgiving Devices, and only with explicit user approval.
- The belt is **female-only**. The worn model has no male variant by user decision.
- Existing saves with Phase 1 belts and Soul Keys must continue to work. Phase 2 disables the
  key forge recipe but does not invalidate already-owned keys.

## 3. Phase 1 — Goo-Steel Chastity Belt

### 3.1 Core behaviour

- Adds the **Goo-Steel Chastity Belt**, a black latex/steel chastity belt.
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
- The Soul Key forge recipe is removed from the final plugin. The belt recipe remains, but is
  journal-gated in Phase 2.

### 3.3 Inescapability and removal

- The rendered device carries the normal DD/UD device keywords and a quest-device marker; the
  inventory device carries the removal token and `zad_QuestItem`.
- A private removal token is registered into `UDCustomDeviceMain.UD_QuestKeywords` so UD's own
  quest-device path can remove the belt when authorized.
- `unlockRestrain` is overridden: the parent implementation is called only when removal is
  authorized: during UD's key-unlock minigame with the Soul Key (the `_keyUnlockDevice` override;
  merely holding the key does not authorize removal); through the scripted-removal path, which
  sets the player StorageUtil flag `GooBelt_RemovalAuthorized` (the Goo Evolution belt swap and
  Nicole's removal of the Warded belt; belts only); or during UD's MCM debug **Unlock all**
  (`UD_blockSlotUpdate`), which is always allowed.
  A belt UD has left marked unlocked while still worn is freed by the Soul Key when not sealed, and by
  scripted removals and UD's "Unlock all"; UD skips the key minigame in that state, so holding the key
  is the only check available.
- The token must be injected on demand as well as at init because UD can drop the registration
  after `UpdateQuestKeywords` or a reload.
- UD MCM debug **Remove All Devices** can remove the belt through its debug path. This is not an
  intended normal unlock.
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

- Custom texture set `GooBelt_LatexBlackTS` (`00080C`), using DD's **Lustrous Black** maps
  referenced by their DD paths (belt source TS `zadx_chastitybelt_ls_blackTS`,
  `000D62:Devious Devices - Expansion.esm`); the mod ships no copies.
- Custom female-only ArmorAddon `GooBelt_LatexBlackAA` (`00080D`), copied from DD's
  `zadx_chastitybelt_Padded_ls_BlackAA` (`058633:Devious Devices - Expansion.esm`) with the
  source female model and alternate textures.
- Ground/world model: DD's own `Devious\Devices\beltPadded_go.nif` with the ARMO world-model
  alternate textures (`MO2S`/`MO4S`) copied from DD's inventory ARMO and pointed at the mod's
  texture set. Both the inventory and rendered armors use it, so the inventory preview and the
  dropped model match the worn model. No patched NIF is shipped.
- TextureSet paths are relative to `Data\Textures`; do **not** prefix them with `textures\`.
- Do not change DD's own belt textures or add a global texture override. The mod ships no
  Goo-Steel DDS files; only the generated Warded textures are mod-owned.
- The belt must use the Lustrous Black appearance consistently in the world and in the
  inventory. If the inventory or world model shows a different texture, fix the relevant
  model/ArmorAddon/TextureSet rather than accepting a mismatch.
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
| Farmhouse | Snowy `Farmhouse01Snow` exterior northwest of **Yngol Barrow**, Tamriel grid 37,10 |
| Interior | `GooBeltNicoleHouseInterior` (**Nicole's House**), based on the Loreius Farm layout |
| Placement | Manual source `assets/ck/GooBelt.esp`: exterior cell override, interior cell, doors, and placed refs; editable in Creation Kit |
| Ownership | `GooBelt_NicoleHouseFaction` (code-owned `0x000854`, `Can Be Owner`) with Nicole's rank-0 membership; the player joins at rank 0 when Nicole returns at stage 50. `GooBelt_NicoleHouseLocation` is source-owned (manual FormID, currently `0x002B94`); both cells link it, and `GooBelt_NicoleHouseMapMarker` (`0x002630`) is its fast-travel marker |
| House contents | Smelter, forge, enchanting table, desk, journal, bookshelf, dresser, bed, candles/lighting, then clutter |
| Guard prompt | Generic guards only, never named guards |
| Visibility | Devices visible to NPCs; clothing-hidden devices do not count |
| Journal access | The journal can be read before the guard or Wylandriah; reading it starts the quest and skips to stage 30 |
| Alternate entry | Wylandriah can be spoken to before a guard; she starts the quest at stage 20 |
| Belt recipe | Unlocked by reading Nicole's journal |
| Nicole return | **3 game days** after the belt is equipped |
| Goo test | Nicole offers **"Okay (eat goo)"** or **"Maybe later"**. **Okay** force-feeds one exact `UD_ConcentratedBlackGoo` (`1553DF:UnforgivingDevices.esp`) via `EquipItem`; **Maybe later** leaves the quest at stage 50 and can be retried. |
| Nicole after test | Nicole equips the Goo-Steel Chastity Belt and wears it from then on |
| Key source | Nicole sells the actual Soul Key item for 1 filled Black Soul Gem + 500 septims |
| Key recipe | Removed/disabled; the Phase 1 key recipe is unavailable |
| Key purchase limit | Repeatable, no cap |
| Bra unlock | Stage-70+ Nicole dialogue; not journal-gated |
| Bra recipe | 1 Steel Chastity Bra (Padded) + 1 Concentrated Black Goo at a forge, gated by `GooBelt_BraRecipeUnlocked` |
| Bra blocking | Other chastity bras and nipple piercings only; plugs and genital piercings remain belt-only |
| Bra mechanics | Female-only, inescapable, reusable Soul Key |
| Devious Curses | Soft dependency preferred; hard dependency only if the soft route cannot work |

### 4.2 Quest entry and guard prompt

The main quest is hidden until the player hears a guard comment, speaks to Wylandriah, or reads
Nicole's journal.

There are three entry paths:

1. **Guard entry:** a generic guard offers the player topic
   **"I hate the traps in these damned ruins."**
   The guard replies:
   **"I hear Wylandriah in Riften does research into a lot of strange things. Perhaps she can help."**
   This starts `Goo Protection` at stage 10 through `TIF_GooBelt_GuardComment`.
2. **Wylandriah entry:** the player can speak to Wylandriah before ever talking to a guard. Her
   topic is available at stage 0 and starts `GooProtection` at stage 20, skipping stage 10. If
   the guard already started the quest, the same topic advances stage 10 → 20.
3. **Journal entry:** reading `GooBelt_Journal` before stage 20 starts `GooProtection` directly
   at stage 30, completing/skipping objectives 10 and 20. This can be done before speaking to a
   guard or Wylandriah.

The main quest can therefore start at:

- **stage 10** from the guard;
- **stage 20** from Wylandriah;
- **stage 30** from the journal.

Guard and Wylandriah topics are removed as soon as their stage window closes:
the guard topic is gone at stage 10+, and the Wylandriah topic is gone at stage 20+.

Guard topic conditions:

- the speaker is in `GuardDialogueFaction` (`0002BE3B`);
- `GooBelt_VisibleDD` is 1;
- `GooProtection` has not reached stage 10 (so the topic disappears after the quest starts,
  including when Wylandriah or the journal sets a later stage);
- the speaker is not in combat.

The guard question is a player-chosen topic, not a greeting: nothing force-greets the player. The guard response points the
player to Wylandriah and starts the quest.

The guard and pre-guard Wylandriah topics must be hosted by a running Start Game Enabled quest.
Phase 2 uses `GooBelt_GuardMonitor` for visibility sampling and both entry topics; keep it for
this phase.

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
result in `GooBelt_VisibleDD` (0/1). The guard topic is only offered when the guard is not in
combat (4.2). Equip/unequip events are optional; the timer is sufficient.

### 4.4 Quest stages and objectives

`GooProtection` is a non-Start-Game-Enabled **Side Quest** named **Goo Protection**. It can start
at stage 10 from the guard, stage 20 from Wylandriah, or stage 30 from the journal shortcut.

| Stage | Entry | Objective | Marker | Side effects |
| --- | --- | --- | --- | --- |
| 10 | Guard comment | Talk to Wylandriah in Riften | Wylandriah | Main quest appears in the journal |
| 20 | Wylandriah dialogue, from guard or direct entry | Find Nicole's farmhouse in the wilderness near Yngol Barrow | `GooBelt_JournalRef` | Nicole remains disabled; direct Wylandriah entry skips stage 10 |
| 30 | Journal read at the farmhouse | Craft and wear the Goo-Steel Chastity Belt | None | Belt recipe unlocked; journal shortcut starts here |
| 40 | Belt equipped after stage 30 | Return to Nicole's farmhouse in a few days | **None** | Three-game-day Nicole return timer starts |
| 50 | Return timer expires | Talk to Nicole | Nicole | Nicole is enabled; the "put on the belt" conversation and the goo-test choices are available |
| 60 | Player chooses "Okay (eat goo)" | Eat the Concentrated Black Goo | Nicole | Nicole force-feeds exactly one `UD_ConcentratedBlackGoo`; the quest advances automatically to stage 65 |
| 65 | Goo test result | Talk to Nicole about the goo test | Nicole | The stage-65 result conversation plays Nicole's success lines and advances to stage 70 |
| 70 | Stage-65 result conversation completes | Ask Nicole for a Soul Key | Nicole | Key purchase, the three top-level topics, and the bra-unlock topic become available; Nicole equips the belt |
| 100 | First successful key purchase | None | None | Quest completes; repeat purchases remain available |

Rules:

- Stage 100 is set immediately after the first successful key purchase.
- The stage-40 objective has no alias target and no visible marker.
- Nicole enables only after `Utility.GetCurrentGameTime()` reaches the stored return time
  (`GooBelt_NicoleReturnTime`), three game days after the belt is equipped; stage 50 is set at
  that point.
- Stage 50 adds the player to `GooBelt_NicoleHouseFaction` at rank 0 so Nicole's house is no
  longer trespass; do not grant membership before Nicole returns.
- If the player is already wearing the belt when stage 30 is set, advance directly to stage 40.
- Reading the journal at any stage below 20 starts `GooProtection` at stage 30 (or advances an
  already-running quest to 30), completes/skips objectives 10 and 20, and displays objective 30.
  It must not require the guard or Wylandriah conversation first.
- Reading the journal at stage 20 advances normally to stage 30.
- Reading the journal at stage 30 or later only ensures the recipe is unlocked; it must not
  reset objectives or the return timer.
- The stage-20 objective targets the placed journal reference; there is no separate visible
  marker ref.
- The guard topic must be removed once `GooProtection` reaches stage 10. Wylandriah's topic must
  be available only at stage 0 or 10 and removed once the quest reaches stage 20. Do not leave
  either option available after its relevant stage.
- The stage-50 prompt and both goo-test choices must be removed after stage 50.
- **"Maybe later"** closes the conversation without changing stage; the player can speak to
  Nicole again and retry.
- **"Okay (eat goo)"** adds and immediately consumes one exact `UD_ConcentratedBlackGoo` through
  `EquipItem`. No inventory handoff, manual eating, or event-based consumption detection is
  required. The item is not left in the player's inventory.
- Stage 60 is transient: it is set when the forced feed starts, then stage 65 is set so the
  player can talk to Nicole about the result. The goo effect finishes equipping its devices
  before that next conversation.

Quest description:

> A reclusive researcher near Yngol Barrow may know more about the goo. Read her journal, craft
> her belt, and earn her help.

### 4.5 Dialogue style and line lengths

Skyrim's dialogue editor has hard limits and vanilla dialogue is written in short spoken lines:

- A **response** is limited to 150 characters in the Creation Kit; keep each response to one or
  two short sentences (roughly 15–30 words).
- A **player topic** is limited to 80 characters by default; keep it to one short sentence.
- An Info may contain several responses, but they are sequential spoken lines, not a paragraph.
  Split long exposition into multiple short responses, or put it in the journal.
- Do not use a single wall of text for Wylandriah, Nicole, or any other NPC. Split the supplied
  lore into the short lines listed below.
- The player dialogue topics in this spec are all within the 80-character limit.

Sources: [Bethesda Tutorial: Dialogue](https://ck.uesp.net/wiki/Bethesda_Tutorial_Dialogue)
(150-character response limit), [Topic Info](https://skyrimck.uesp.net/wiki/Topic_Info)
(multiple responses per Info), and the [extended dialogue length tutorial](https://www.nexusmods.com/skyrim/mods/30423)
(80-character player-topic limit).

### 4.6 Wylandriah

- Vanilla Wylandriah in Riften.
- Dialogue is available at stage 0 or 10 and must disappear once the quest reaches stage 20.
- If spoken to before the guard: start `GooProtection` at stage 20, skipping stage 10.
- If spoken to after the guard: advance stage 10 → 20.
- Player topic:
  **"Do you know anything about the traps in the ruins?"**
- Wylandriah responses (each a short line, delivered after the player prompt):
  - **"They're interesting. They're set to go off randomly when you're aroused enough."**
  - **"Nobody knows who created the curse or the source of the goo."**
  - **"The old Nords set goo traps in their burial sites, but nobody knows why."**
  - **"The goo can take any shape, but it innately forms restraints. The possibilities are endless."**
  - **"When I was at Winterhold, my colleague Nicole planned to study it further at Yngol Barrow with her close friend. She's likely still there."**
- The pre-guard topic must be hosted by a running Start Game Enabled quest; it cannot live on
  the non-running `GooProtection` quest. Its fragment starts `GooProtection` at stage 20 and
  displays the farmhouse objective. The stage-10 topic can be hosted by `GooProtection`.
- Her alias is required and forced to her placed reference. It must use `AllowDisabled` and
  `AllowReserved`: `FreeformRiften14` reserves Wylandriah's reference, and omitting
  `AllowReserved` prevents the required alias from filling and stops the quest at stage 0.
- No new voice assets; use existing Wylandriah voice lines or Fuz Ro D-oh silent voice.

### 4.7 Nicole

- New NPC `GooBelt_Nicole`, name **Nicole**.
- Female Nord, essential, unique. Has no template: her face is exported from CK and the
  `FaceGeom` NIF and `FaceTint` DDS are tracked in `assets/` and packaged (the verifier requires
  no template and head parts present; the build script requires the two files). Her voice is
  `FemaleSultry` (`Skyrim.esm:0x00013AE0`), and custom dialogue stays unvoiced via Fuz Ro D-oh.
  Code owns voice, class, combat style, stats, level, flags, factions, spells/perks, AI data,
  packages, outfit, scripts, and quest bindings.
- Levels with the player using PC-level scaling, with sensible minimum and maximum levels for a
  researcher rather than a fixed low-level NPC.
- Her class, combat style, perks, and spell list focus on **Alteration**, **Conjuration** and
  **Restoration**: Alteration armour/utility spells (including Ash Shell), Conjuration summons
  (including Conjure Seeker and Conjure Ash Spawn), and Restoration heals and undead damage
  (Dawnguard Sun Fire and Vampire's Bane, Dragonborn Poison Rune). She has no Destruction spells
  and is not a Destruction mage. Her spell list is a static tiered list: she carries all
  tiers, and the AI uses the highest suitable spell that her magicka, skill, and combat state
  allow. There is no runtime spell removal or swapping in Phase 2.
- Initially disabled; enabled three game days after the belt is equipped.
- Lives and works at the farmhouse, with her journal, stations, and bed inside. Her 24-hour routine
  is four code-owned packages: `GooBelt_NicoleWorkForgePackage` (08:00-14:00, vanilla
  `AlvorWork8x12` source with the `SandboxWorking` template, target the placed `GooBelt_Forge` ref,
  radius 600), `GooBelt_NicoleWorkSmelterPackage` (14:00-20:00, same source and template, target
  the placed `GooBelt_Smelter` ref, radius 600), `GooBelt_NicoleRelaxPackage` (20:00-00:00,
  vanilla `AlvorSigridDortheEat20x1` source with the `Eat` template, target the
  `GooBeltNicoleHouseInterior` cell, radius 500, covering eating, sitting, and relaxing inside),
  and `GooBelt_NicoleSleepPackage` (00:00-08:00, vanilla `AlvorSleepPackage` source with the
  `Sleep` template, target the `GooBeltNicoleHouseInterior` cell, radius 500). All four clear the
  vanilla `OffersServices` flag, so Nicole does not become a vendor. The sleep package clears its
  door-lock data (`Warn Before Locking?` and `Lock Doors?` false) so Nicole cannot lock the player
  out of the house.
- The stage-50 conversation and its two goo-test choices are the only Nicole conversations
  available at that stage. The stage-70 topics unlock after the forced goo test.

#### Stage 50: player returns

When the return timer expires, the controller enables Nicole, sets stage 50, and adds the player
to `GooBelt_NicoleHouseFaction` at rank 0 so the interior is no longer trespass. The controller
shows "Nicole has returned to the farmhouse.".

Player: **"I, err... put on the belt in your journal."**

Nicole (split into short responses, not one long speech):

- **"I can't believe you put on a chastity belt without having the key..."**
- **"Putting aside how angry I am at you for reading my journal, perhaps you hate the goo as much as me."**
- **"Or perhaps you just have poor decision-making skills."**
- **"Luckily for you, I think I've figured out how to make the key."**
- **"Though since you were so willing to put it on, you can help with my test first."**
- **"Eat this concentrated black goo and I'll help you get out."**

After the sixth line, Nicole presents two player choices:

- **"Okay (eat goo)"** — Nicole replies **"Down the hatch."**, then force-feeds one exact
  `UD_ConcentratedBlackGoo` ingredient via `EquipItem` and closes the conversation while the goo
  equips its devices. The quest advances through stage 60 to stage 65. The reply is required:
  a zero-response linked INFO does not render in the dialogue list.
- **"Maybe later"** — Nicole replies **"Suit yourself. I'll be here when you're ready."** and
  the conversation closes without changing stage. The player can speak to Nicole again and
  retry. No goo is added until they choose Okay.

The choices are available only at stage 50. The force-feed runs in the Okay INFO's `OnEnd`
fragment so the goo devices can finish equipping before the next conversation.

#### Stage 65: the goo test result

Once the goo has finished equipping its devices, stage 65 adds the top-level topic
**"The test worked, can I have the key please?"**. Nicole's response (split into short
responses):

- **"You really are a very trusting person..."**
- **"I'm happy to hear the test was a success."**
- **"If you give me a filled Black Soul Gem and five hundred septims, I'll craft you a key."**

Choosing it advances the quest to stage 70, equips Nicole's belt, and unlocks the key purchase
and the three stage-70 top-level topics. The stage-65 topic is removed once the quest reaches
stage 70.

#### Stage 70+ top-level topics

**"How are you doing? It must be lonely out here."**

- **"I sometimes get to Windhelm, but most days are the same."**
- **"At least researching alone means I won't lose anyone else, but yes, it's lonely here."**
- **"Thank you, by the way. Your testing really made me feel safer. I'll be wearing the belt from now on."**

**"Where do you think the research could go from here?"**

- **"The goo-infused belt seems to react to plugs and piercings. It gets warmer and resonates slightly."**
- **"I'm curious to explore that and strengthen it. It could even repel other devices in the future."**
- **"A soul gem conduit might do it, or forcing enough exposure."**

**"Why does the key need a soul gem?"**

- **"The goo has some form of basic sentience. It remembers why it was created and can react."**
- **"The soul trapped within the key negotiates and reassures the goo, allowing the lock to open."**
- **"Heating it seemed to reset its memory and give it a new purpose."**

The three topics above, plus the post-evolution "Do you have any other ideas for your research?"
topic (5.1.1), are the only post-test top-level lore topics: four in all. Do not add generic
versions of "Why did you make the belt?" or "What happened at Yngol Barrow?"

The separate bra-unlock topic is available at stage 70+:

**"Do you know how to make a goo-steel chastity bra to block piercings?"**

- **"You already know. It's the same process as the chastity belt."**

It disappears once `GooBelt_BraRecipeUnlocked` is set.

#### Nicole's belt

After the forced goo test, Nicole equips the Goo-Steel Chastity Belt and wears it
permanently. Her outfit and rendered equipment must show the belt. This is narrative payoff for
the test and must persist across save/reload. The player must not be able to take the belt by
pickpocketing; any theft of the inventory or rendered belt is reverted and Nicole re-equips it.

#### Key sale

At stage 70+, Nicole offers the key sale. The purchase topic is **"I need a Soul Key."** and the
response remains the existing price explanation. The original "I put on the belt" prompt and
both goo-test choices must no longer be available after stage 50.

Nicole is not a vendor-faction merchant for this transaction; the sale is dialogue/script
driven.

### 4.8 Nicole's backstory

Nicole was a field researcher attached to the College of Winterhold, studying how the black goo
found in Nordic ruins reacts to enchanted metals and restraint fittings. Her close friend and
colleague **Amelia** accompanied her to Yngol Barrow. The expedition ended badly: a containment
vessel failed, both women were restrained by the goo, and Amelia was killed so Nicole could
escape. Nicole has lived with the guilt and a stubborn need to understand what happened ever
since.

The farmhouse is part laboratory, part forge, part apology. Nicole's journal records failed alloys,
the corrosive behaviour of raw goo, and the breakthrough: worked into steel while still warm, the
goo softens the metal just enough to make a skin-tight seal without losing its strength. She is
short with visitors, precise about materials, and uncomfortable being thanked. She keeps a
smelter, forge, and enchanting table because she refuses to depend on a city she no longer
trusts.

When the player first arrives she is away gathering concentrated goo and black soul gems. She
returns after the player has equipped the crafted belt, which is when she realises the player is
wearing her unfinished work. She tests the belt on the player because she cannot bear to test it
on herself yet. She will sell the Soul Key because she needs the Black Soul Gem for her own
research, not because she is generous.

### 4.9 The farmhouse

- Use static placed references in the `wilderness cell 37,10` (`0000B474`) exterior cell override.
- Replace the modular `GooBelt_ShackPart_*` shell with the vanilla snowy farmhouse static
  `Farmhouse01Snow` and a matching exterior door. Delete the shell refs but keep the four
  crafting stations, journal, and Nicole with their existing EditorIDs and FormIDs.
- Add `GooBeltNicoleHouseInterior` (**Nicole's House**) as a loading-cell copy of the Loreius Farm
  interior layout, with the vanilla lighting template, image space, acoustic space, no location,
  and `GooBelt_NicoleHouseFaction` ownership.
- The cell override is intentional. Preserve the master cell fields and add only the GooBelt
  references; accept that other mods editing the same cell need conflict resolution. Do not
  create a partial override with missing master data.
- Author the interior, door link, furnishings, lighting, clutter, and navmesh in the tracked
  manual source. Link both doors with teleport, keep both persistent, and confirm the portal after
  finalizing the navmesh.
- Move the journal and Nicole inside with CK's FormID-preserving move-paste. Keep
  `GooBelt_JournalRef` (`00000832`) and `GooBelt_NicoleRef` (`00000833`) persistent, and keep
  Nicole initially disabled until the stage-50 return.
- Include a reachable double bed owned by the faction.
- The house contains the smelter, forge, enchanting table, desk/table with Nicole's journal,
  bookshelf, dresser, bed, and candle/table lighting.
- Add clutter only after the structural furniture and lighting are placed and checked.
- The farmhouse is a workshop and home, not a grand laboratory.
- If the existing exterior navmesh cannot support Nicole's pathing, use `L_NAVCUT` collision
  primitives or manual placement. Do not edit the vanilla navmesh if `NAVCUT` is sufficient.
- The CK-authored worldspace, exterior cell, interior cell, terrain, navmesh, furniture,
  decoration, and final placed references are preserved in the tracked manual source
  `assets/ck/GooBelt.esp`. The source uses the same ModKey as the output and contains only manual
  scene records plus three code-visible stubs (`GooBelt_Nicole` 0x811, `GooBelt_Journal` 0x810,
  and `GooBelt_NicoleHouseFaction` 0x854). The build copies the world/cell/ref/new records
  generically, copies the source NPC for appearance/template ownership, skips the source journal
  and faction stubs, applies Nicole's gameplay fields, and injects the code-owned scripts and
  quest bindings.

### 4.10 Journal and belt recipe

- New book `GooBelt_Journal`, displayed name **Nicole's Journal**, placed on the desk.
- The journal uses a vanilla book model and custom text; no custom meshes or textures.
- The journal is readable as soon as the farmhouse is present, including before the guard or
  Wylandriah conversation.
- On read:
  - unlock the belt recipe (`GooBelt_BeltRecipeUnlocked = 1`);
  - if the quest is below stage 20, start or advance it to stage 30, complete/skip objectives
    10 and 20, and display objective 30;
  - if the quest is at stage 20, advance normally to stage 30;
  - if the player already wears the Goo-Steel Chastity Belt, immediately advance to stage 40 and start the
    three-game-day timer;
  - show `Nicole's notes have unlocked the Goo-Steel Chastity Belt recipe.`
- Reading at stage 30 or later must be idempotent: unlock the recipe if needed, do not reset the
  quest stage, objectives, or return timer.
- The Phase 1 belt `ConstructibleObject` remains and gains a condition requiring
  `GooBelt_BeltRecipeUnlocked == 1`.
- The Phase 1 Soul Key `ConstructibleObject` is removed entirely. There must be no craftable
  key recipe in the final plugin.
- Do not set the Nicole return timer from the journal read unless the belt is already equipped;
  the authoritative timer starts when the belt is equipped.

#### Journal text

The journal dates are deliberately **pre-game**: Skyrim begins on 17th Last Seed, 4E 201, so
the expedition is set in 4E 199. There is a deliberate grieving gap between the 20th and 27th.

> **17th of Last Seed, 4E 199**
>
> Me and Amelia have arrived at the ruins. It's perfect for our research, near Winterhold for
> supplies and next to Yngol Barrow for a reliable source of goo. We'll start delving tomorrow.
>
> **18th of Last Seed, 4E 199**
>
> Our first delve went well and we've cleared out the Draugr for now. Those bastards always come
> back. We've located the goo traps and we now need to work on a vessel to safely transport it out
> of the ruins.
>
> **19th of Last Seed, 4E 199**
>
> I don't even know what just happened. I've just managed to get out of the arm restraints. My
> body's still wrapped in restraints and I can feel unwelcome intruders inside of me and see dried
> blood on the catsuit locked onto me, Amelia's blood.
>
> **20th of Last Seed, 4E 199**
>
> Yesterday is still fresh and raw in my mind. I've been in a daze while escaping the rest of the
> restraints but I'm finally free. They destroy themselves when removed. Good. I never want to see
> them again.
>
> **27th of Last Seed, 4E 199**
>
> Today I went back in to fetch Amelia's lifeless body. The beautiful person I once knew is gone
> from my life forever, all because of the goo. The containment vessel broke as it fell from her
> shocked hands, splashing the dark substance all over both of our bodies, leaving us both
> restrained and helpless as the Draugr moved towards us. We'd be too slow to escape with our legs
> bound. Amelia looked at me pleading and gesturing as she could for me to go. She died so that I
> could live.
>
> **28th of Last Seed, 4E 199**
>
> I've decided to continue with the research. I want to focus on making sure this doesn't happen
> to anyone again. I feel like the goo is the key. I'm going to work on merging it into metal as a
> first step to see the results. It feels right to try and merge it into a chastity belt first, it
> will offer the most protection against the goo's violation.
>
> **18th of Hearthfire, 4E 199**
>
> I've done it! I've figured out how to work the goo into a goo-steel alloy. Heating both together
> and pouring the hot goo onto the hot metal caused the metal to have an almost rubbery texture to
> it while still being as hard as steel. The goo-steel also forms a skin-tight layer that I think
> should block any additional goo from entering.
>
> **19th of Hearthfire, 4E 199**
>
> I'm off to gather more resources before I can test further. I should be back in a few days.

### 4.11 Key sale

Nicole sells the actual `GooBelt_SoulKey` item for:

- 1 × `SoulGemBlackFilled` (`Skyrim.esm` `0002E504`);
- 500 × `Gold001` (`Skyrim.esm` `0000000F`).

The transaction is atomic:

1. Check both counts.
2. Remove both.
3. Add one `GooBelt_SoulKey` to the player.
4. If the quest is at stage 70, complete objective 70 and set stage 100.

On success the player sees "Nicole hands you a Soul Key."; if either item is missing, no items
are removed, no stage changes, and the notification "Nicole needs one filled Black Soul Gem and
500 septims." is shown. Repeat purchases after
completion are allowed and do not change the quest stage.

The goo test itself is not a purchase. When the player chooses **"Okay (eat goo)"** at stage 50,
the controller adds one exact **`UD_ConcentratedBlackGoo`** ingredient
(`1553DF:UnforgivingDevices.esp`) and immediately calls `EquipItem` on the player, matching the
forced-feed pattern used by Unforgiving Skyrim's Urah quests. This is specifically Unforgiving
Devices' **Concentrated Black Goo**, not `UD_BlackGoo` and not a generic "black goo". No manual
inventory consumption or event-based detection is required; **"Maybe later"** leaves the quest at
stage 50 so the choice can be retried.

### 4.12 Record and script contract

The FormID table is in §7 (the single FormID table; `Data/FormIds.cs` is the code source).

All GooBelt FormIDs are fixed in `tools/GooBelt.Records/Data/FormIds.cs`.
`tools/GooBelt.Records/Data/FormIdManifest.cs` is the checked-in authoritative snapshot, and
`Verify/FormIdAudit.cs` fails if an ID moves, is missing, or is duplicated. EditorIDs remain the record
identity, but FormIDs are no longer allocation-dependent. Topic EditorIDs:

- `GooBelt_GuardQuestionTopic`
- `GooBelt_WylandriahTopic`
- `GooBelt_NicoleBeltTopic` (stage 50, "I, err... put on the belt in your journal.")
- `GooBelt_NicoleEatGooTopic` (stage 50, "Okay (eat goo)")
- `GooBelt_NicoleLaterTopic` (stage 50, "Maybe later")
- `GooBelt_NicoleGooDoneTopic` (stage 65, "The test worked, can I have the key please?")
- `GooBelt_NicoleKeyTopic` (stage 70+, key sale)
- `GooBelt_NicoleCheckInTopic` ("How are you doing? It must be lonely out here.")
- `GooBelt_NicoleResearchTopic` ("Where do you think the research could go from here?")
- `GooBelt_NicoleKeyLoreTopic` ("Why does the key need a soul gem?")
- `GooBelt_NicoleBraTopic` (stage 70+, "Do you know how to make a goo-steel chastity bra to block piercings?")


Topic priority: quest-progress topics (guard, Wylandriah and the stage-driven Nicole topics) use
DIAL priority 70 so they sit at the top of the dialogue list; the lore and bra topics use 50.

Scripts (all 36 in `Scripts/Source`, flat):

Phase 1 and shared device scripts:

- `GooBelt_InitScript` (Quest): registers the private removal token with Unforgiving Devices'
  quest keywords at init and on demand.
- `GooBelt_DeviceRenderScript` (`UD_CustomDevice_RenderScript`): the shared base of all device
  render scripts (belt, bra, collar, cuffs, Soul-Goo): inescapability, the authorized-removal gate
  (3.3) and the Warded seal. Our devices are inert to UD activation (`UD_ActiveEffectName` "none",
  `canBeActivated` false, `activateDevice` a no-op): the belt no longer passes a Share activation
  or modifier outcome on to a worn plug, nor the bra to nipple piercings. The property
  `KeyUnlockable` (default True) is False only on the Soul-Goo panel gag (5.3.1): its Soul Key,
  lockpick and repair menu entries are hidden, `LockMinigameAllowed` returns 0 and key unlocks are
  refused. The authorized-removal check (`StorageUtil` `GooBelt_RemovalAuthorized`) is in the base
  for every device (it was belt-only). It also carries the Warded Special menu's bondage buttons
  (5.1.3, 5.3.2): `TiesArms` (set on the Warded arm cuffs only; the cuffs are also recognised by
  their record, since an old item lacks the property), `OffersArmRelease`, `ShowArmsReturnNotice` and
  `ProcessWardedChoice`, which the wearer's and the helper's menu paths share.
- `GooBelt_Utils` (no parent, global functions): since 0.3.96 also the shared device helpers
  (`TrackLockedDevice`, `WaitForLockedEvent`, `LockDeviceAndWait`, `IsDevicePresent`,
  `RemoveDeviceOnce`, `FinishUDRemoval`), the removal-authorization count (`AuthorizeRemoval`,
  `RevokeRemoval`, `ResetRemoval`, `IsRemovalAuthorized`) and `NotifyMinutesLeft`. DD/UD/own form lookups, rendered form IDs,
  `BlockableKeywords` and `HasAnyKeyword`, used by both monitors, `GooBelt_EquipScript` and
  `GooBelt_InitScript`. `BondageMonitor()` finds quest `0008AD`; `GagPlugged(actor)` is the panel
  gag's plug test (DD's panel faction rank, the same as UD's `isPlugged`). Bondage mode (5.3.2):
  `IsBondageActive`, the arm restraints' inventory and rendered records by kind (0 armbinder, 1
  boxbinder, 2 butterfly, 3 the binding), `WornArmRestraintKind` (-1 when none) and
  `WearsWardedArmCuffs`.
- `GooBelt_BeltRenderScript` (`GooBelt_DeviceRenderScript`): adds the Goo Evolution scripted
  removal, spell exposure and stale-unlock recovery.
- `GooBelt_EquipScript` (`UD_CustomDevice_EquipScript`): notifies the controller when the player
  equips the belt (the bra reuses it without the quest property) and counts lockouts for Warded
  pieces. The property `RequiresBondageMode` (set on the panel gag and the arm restraints) makes
  `OnEquippedFilter` return 2 (refuse and unequip) unless the bondage monitor has set the
  `GooBelt_BondageEquipAuthorized` flag around its own lock; a refusal shows "The goo answers only
  to the wards." (5.3.2).
- `GooBelt_SoulGooRenderScript` (`GooBelt_DeviceRenderScript`): the Soul-Goo pieces' device type
  (by keyword), inescapability and seal.
- `GooBelt_BraRenderScript` (`GooBelt_DeviceRenderScript`): the bra's Soul Key/token removal
  gate.
- `GooBelt_SoulGooGagRenderScript` (`GooBelt_DeviceRenderScript`): the Black Soul-Goo Panel Gag
  (5.3.1): no key route, the panel gag's plug Special menu, drool and the monitor wake-up.
- `GooBelt_BondageRenderScript` (`GooBelt_DeviceRenderScript`): the four arm restraints of bondage
  mode (5.3.2): UD device type by property, the restraint's Special menu "Release your arms for an
  hour" and the AI priority of a hand restraint.
- `GooBelt_BondageMonitorScript` (Quest `GooBelt_BondageMonitor`) and `GooBelt_BondagePlayerAlias`
  (ReferenceAlias on the player; restarts the monitor loop on every game load): the plug
  timers and combat handling (5.3.1) and bondage mode itself: engaging, releasing, the gag and arm
  restraints (5.3.2).

Phase 2:

- `GooBelt_GuardMonitorScript` (Quest): owns visibility sampling and hosts the guard topic plus
  the pre-guard Wylandriah topic. It starts `GooProtection` at stage 10 from the guard, or stage
  20 from Wylandriah.
- `GooBelt_QuestController` (Quest, on `GooProtection`): handles stages 30-100 (stages 10 and 20
  come from `GooBelt_GuardMonitorScript`), the journal shortcut, recipe unlock, the
  three-game-day Nicole timer, the forced goo test, `NicoleFeedGoo()`, `NicoleLater()`,
  `NicoleTestComplete()`, `TryBuySoulKey()`, `UnlockBraRecipe()` and `EquipNicoleSet()`.
- `GooBelt_JournalScript` (ObjectReference, on the placed journal reference): `OnRead`
  starts/skips the quest, advances stage 20 -> 30, unlocks the recipe, and shows the
  notification.
- `GooBelt_NicoleScript` (Actor): the pickpocket recovery guard for Nicole's belt and Warded set.
- Dialogue fragments: `TIF_GooBelt_GuardComment`, `TIF_GooBelt_Wylandriah`,
  `TIF_GooBelt_Nicole` (key sale), `TIF_GooBelt_NicoleEatGoo` ("Okay (eat goo)"),
  `TIF_GooBelt_NicoleLater` ("Maybe later"), `TIF_GooBelt_NicoleGooDone` (stage-65
  result conversation), and `TIF_GooBelt_NicoleBra` (bra recipe unlock).

Phase 3:

- `GooBelt_CollarRenderScript` and `GooBelt_CuffsRenderScript` (`GooBelt_DeviceRenderScript`):
  the Warded collar and both cuffs' device type and seal.
- `GooBelt_WardedMonitorScript` (Quest `GooBelt_WardedMonitor`) and `GooBelt_WardedPlayerAlias`
  (ReferenceAlias on the player): the ward charm, removal lockout, Trapped in Wards driving and
  put-back of covered devices (5.1).
- `GooBelt_EvolutionQuestScript` (Quest) and `GooBelt_EvolutionPlayerAlias` (ReferenceAlias that
  resumes the quest on game load): the Goo Evolution quest (5.1.1).
- Dialogue fragments: `TIF_GooBelt_EvolutionStart` (the "Okay" start), `TIF_GooBelt_EvolutionBriefing`,
  `TIF_GooBelt_EvolutionAnalyse` ("Something weird happened..."), `TIF_GooBelt_EvolutionResult`
  ("What did you find?"), `TIF_GooBelt_TrappedRelease` and `TIF_GooBelt_TrappedHowLong` (5.1.1.1).

Rules:

- The two stage-50 choice topics must be linked from the stage-50 response so they appear
  immediately as player options. They are not top-level topics.
- No `GooBelt_GooConsumed` global or player-alias consumption detection is required.
- All scripts use `GooBelt:` trace prefixes and fail closed with a trace when required forms or
  properties are missing.

Quest aliases:

| ID | Name | Flags / target |
| --- | --- | --- |
| 0 | Player | optional, unique player |
| 1 | Wylandriah | required, forced ref, `AllowDisabled \| AllowReserved` |
| 2 | Nicole | optional, `AllowDisabled`, forced to placed Nicole ref |
| 3 | Journal | optional, forced to placed journal ref |
| 4 | HouseObjective | optional, `AllowReuseInQuest`, forced to placed journal ref |

Masters: keep the Phase 1 master order. Devious Curses is **not** a master on the soft path. The
plugin should carry `Skyrim.esm`, `Dawnguard.esm`, `Dragonborn.esm`, `SexLab.esm`, `Devious Devices - Assets.esm`,
`Devious Devices - Integration.esm`, and `UnforgivingDevices.esp` as required by the Phase 1
records.

Dialogue records must carry valid `SNAM` subtype names (`CUST`/`HIT_` as appropriate). All
`QUST` `QuestFormVersion` fields stay `0` for this plugin.

### 4.13 Persistence and edge cases

- Save/reload at every stage.
- Quest already running, completed, or reset.
- Guard comment delivered twice; stage and quest checks prevent duplicates.
- Player reads the journal before meeting Wylandriah: start at stage 30 and skip objectives
  10/20.
- Player reads the journal before hearing the guard comment: same shortcut; guard and
  Wylandriah topics must remain unavailable.
- Player equips the belt before reading the journal.
- Player chooses "Maybe later", leaves, and returns to retry.
- Player chooses "Okay (eat goo)" repeatedly through console/reload paths; exactly one goo is
  force-fed per completed choice.
- Player has no filled Black Soul Gem or not enough septims.
- Player buys a key repeatedly.
- Player already owns a Soul Key from a Phase 1 save.
- Nicole disabled/enabled across save/reload.
- Nicole's belt remains equipped across save/reload.
- Console `SetStage` jumps.
- No key recipe is available at any forge.
- Belt recipe is unavailable before the journal is read and available afterwards.
- The guard and Wylandriah topics are gone once the quest leaves their stage windows.
- Clothing-hidden devices do not trigger the guard prompt.
- Bra recipe is unavailable before the stage-70 dialogue and available afterwards.
- The bra topic disappears after it unlocks the recipe and cannot appear before stage 70.
- The bra blocks a second bra and nipple piercings, but not plugs or genital piercings.
- The bra remains removable with the reused Soul Key after stage 100.
- The bra and its recipe unlock persist across save/reload.

### 4.14 Automated verification

`tools/GooBelt.Records` must generate and re-read the plugin, and its verifier must assert:

- one `wilderness cell 37,10` cell override with the farmhouse and merged CK data;
- the journal and Nicole by EditorID; functional structural checks cover the interior cell,
  navmesh, doors, and ownership, while the forge/smelter/enchanting table/desk are CK-owned scene
  content rather than verifier-required;
- the code-owned `GooBelt_NicoleHouseFaction` at `000854` with `Can Be Owner` and one rank;
- no runtime spawner quest or script;
- no Soul Key recipe;
- the belt recipe has the unlock condition;
- quest stages 10, 20, 30, 40, 50, 60, 65, 70, and 100, objectives, aliases, scripts, and
  properties;
- guard, Wylandriah, and Nicole dialogue conditions and fragments;
- guard topic removed by stage 10; Wylandriah topic available at stage 0/10 and removed at
  stage 20; stage-50 response and both choice topics removed after stage 50;
- the journal has the eight dated entries and no old one-day text;
- journal shortcut sets stage 30 from below stage 20 and does not reset later stages;
- Nicole's essential flag, outfit, template, initially-disabled state, PC-level scaling, and
  belt equip behavior, including the pickpocket recovery guard;
- Nicole's class/combat style/perks and spell list use Alteration, Conjuration and Restoration only, with no Destruction;
- the "Okay (eat goo)" topic has an OnEnd fragment, and `GooBelt_QuestController` has the exact
  `UD_ConcentratedBlackGoo` (`1553DF`) as its `ConcentratedGoo` property (not the TIF fragment); the stage-65 result topic exists with the three success lines; "Maybe
  later" is a goodbye choice; no player-alias consumption detection or consumed-state global is
  present;
- four top-level Nicole lore topics (three stage-70+ topics plus the post-evolution "other ideas" topic) and no generic lore topics;
- the stage-70+ bra topic, its exact prompt/response, conditions, fragment, and view branch;
- the bra inventory/rendered records, `zad_DeviousBra`, Soul Lock/token properties, custom
  TS/ARMA, and ground NIF;
- the bra recipe uses one Steel Chastity Bra (Padded) + one Concentrated Black Goo and is gated
  by `GooBelt_BraRecipeUnlocked`;
- the bra has no plug or genital-piercing keywords; the belt still has them;
- globals, fixed texture/ArmorAddon FormIDs, and the absence of a key recipe;
- generated SEQ entries for Start Game Enabled quests.

Papyrus scripts must compile, and the package build must succeed.

### 4.15 Phase 2 manual acceptance

- Guard comments only with visible DD; clothing-hidden devices do not trigger it.
- The quest is absent from the journal before the guard comment unless the journal shortcut is
  used.
- Reading the journal before the guard/Wylandriah starts the quest at stage 30, unlocks the
  recipe, and skips objectives 10/20.
- Speaking to Wylandriah before a guard starts the quest at stage 20 and skips stage 10.
- Wylandriah directs the player to Nicole's farmhouse and her topic disappears afterwards.
- The guard topic disappears after the quest starts.
- The house contains the smelter, forge, enchanting table, desk, journal, bookshelf, dresser,
  bed, and candle lighting inside.
- Clutter is present only after the structural furniture and lighting are checked.
- The journal shows the dated entries and unlocks the belt recipe; the key recipe is unavailable
  at a forge.
- Equipping the belt advances to the return stage with no visible marker.
- Nicole appears after three game days, is essential, wears mage robes, and levels with the
  player.
- Nicole uses Alteration, Conjuration and Restoration spells in combat, with no Destruction
  loadout.
- The stage-50 "I, err... put on the belt in your journal." conversation offers
  "Okay (eat goo)" and "Maybe later"; "Maybe later" leaves the quest at stage 50 and can be
  retried.
- Choosing "Okay (eat goo)" force-feeds exactly one Unforgiving Devices
  `UD_ConcentratedBlackGoo` and advances through stage 60 to stage 65; no manual inventory
  eating is required. The stage-65 "The test worked, can I have the key please?" conversation
  plays the three success lines, advances to stage 70, equips Nicole's belt, and unlocks the key
  purchase.
- The stage-50 response and both choices disappear after stage 50; the stage-65 result topic
  disappears after stage 70.
- The key purchase and all three top-level topics are available at stage 70.
- Nicole equips the belt after the test and keeps it across save/reload.
- The key sale removes exactly one filled Black Soul Gem and 500 septims, adds one key, and is repeatable.
- Missing ingredients remove nothing and change no stage.
- Save/reload works at every stage.
- Fuz Ro D-oh subtitles work if used.
- Nicole's exported face renders correctly (no dark/gray face or tint mismatch), she moves at
  normal speed, and the house map marker supports fast travel; all survive save/reload.

### 4.16 Goo-Steel Chastity Bra (post-quest)

The Goo-Steel Chastity Bra is an optional post-quest item. It is not required for the
Goo Protection quest and adds no quest stage or objective.

#### Unlock

At `GooProtection` stage 70 or later, Nicole offers the top-level topic
**"Do you know how to make a goo-steel chastity bra to block piercings?"**
(68 characters). Nicole replies:
**"You already know. It's the same process as the chastity belt."** (61 characters).

The topic requires Nicole as the subject and `GooBelt_BraRecipeUnlocked == 0`. It disappears
once the recipe is unlocked, which shows "Nicole's instructions have unlocked the Goo-Steel
Chastity Bra recipe.". The topic is available at the same time as the key sale and the
three stage-70 lore topics.

#### Recipe

The forge recipe creates one Goo-Steel Chastity Bra from:

- 1 × **Steel Chastity Bra (Padded)** (`zad_braPaddedInventory`,
  `01775A:Devious Devices - Integration.esm`);
- 1 × **Concentrated Black Goo** (`UD_ConcentratedBlackGoo`,
  `1553DF:UnforgivingDevices.esp`).

The recipe is gated by `GooBelt_BraRecipeUnlocked == 1` and is unavailable before the dialogue.

#### Mechanics and blocking scope

- Female-only, matching the belt.
- Inescapable: struggle, cutting, lockpicking, weapon hits, and ordinary device-menu removal
  must not reduce durability or unlock it.
- Quest-device tagged with the private removal token, exactly like the belt. The reusable
  **Soul Key** is the authorized removal path.
- Blocks **other chastity bras and nipple piercings only**.
  - `zad_DeviousBra` on the rendered bra blocks equipping another bra and makes UD's
    `EquipFilterPiercingN` refuse menu-driven nipple piercings.
  - `zad_DeviousPiercingsNipple` (`Devious Devices - Assets.esm:0x00CA39`) on the rendered bra
    stops UD's Abadon outfit/goo routes, which only check that keyword and run silent equips
    that the bra filter allows. DD therefore counts the bra wearer as having nipple piercings
    for vibration effects.
  - The rendered ArmorAddon occupies slots 56 + 51 (`BODY` flags `0x04200000`) to hide nipple
    piercings.
- The belt must **not** carry `zad_DeviousPiercingsNipple`; nipple piercings are not blocked by
  the belt.
- The bra must **not** carry `zad_DeviousPlugAnal`, `zad_DeviousPlugVaginal`,
  `zad_DeviousPiercingsVaginal`, or `zad_BraNoBlockPiercings`.
- Anal plugs, vaginal plugs, and vaginal/genital piercings remain solely the belt's
  responsibility. The bra does not block those.
- The bra must not block collars, gags, hand restraints, or other device categories.

#### Visuals

- Custom `GooBelt_BraLatexBlackTS` (`00085A`) and `GooBelt_BraLatexBlackAA` (`00085B`).
- Female-only ARMA template copied from DD's `zadx_chastitybra_Padded_LS_BlackAA`
  (`0012D3:Devious Devices - Expansion.esm`), preserving its female model and its single
  `braPadded` index-0 alternate texture.
- The texture source is DD's **Lustrous Black** bra set (`zadx_chastitybra_ls_blackTS`,
  `05862A:Devious Devices - Expansion.esm`): `braPadded_ls_black_d.dds`,
  `braPadded_ls_n.dds`, `braPadded_ls_em.dds`, environment `devious\cubemaps\zad_chitin_e.dds`.
  The texture set names DD's own files; the mod ships no copies.
- Ground/world model: DD's `Devious\Devices\braPadded_go.nif` with ARMO world-model alternate
  textures copied from DD's inventory ARMO and pointed at the mod's texture set.
- Both the inventory and rendered armors use it so inventory, ground, and worn appearances
  match.
- No global DD texture override; DD's own bra keeps its own texture.
- TextureSet paths are relative to `Data\Textures`; never prefix them with `textures\`.

#### Persistence and edge cases

- The recipe unlock, worn bra, and Soul Key removal persist across save/reload.
- The topic is absent before stage 70 and after the recipe is unlocked.
- The bra remains removable with the Soul Key after the quest reaches stage 100.
- Console `SetStage` jumps cannot make the topic appear before stage 70.
- If the player owns a Soul Key from Phase 1, it removes the bra too.

#### Manual acceptance

- At stage 70+, Nicole offers the exact bra question and gives the exact response; the topic
  disappears after unlocking the recipe.
- The bra recipe appears at a forge only after the dialogue and consumes exactly one Steel
  Chastity Bra (Padded) and one Concentrated Black Goo.
- The bra equips, renders in the Lustrous Black appearance in inventory, on the ground, and
  worn.
- The bra blocks a second chastity bra and nipple piercings.
- The bra does **not** block anal/vaginal plugs or genital piercings; those remain belt-only.
- The bra cannot be struggled out of, cut, or lockpicked; the Soul Key removes it and remains
  in inventory.
- Save/reload preserves the bra, the lock, and the recipe unlock.

## 5. Phase 3 — Belt Evolution

Implemented; in-game acceptance is pending.

### 5.1 Warded Goo-Steel set

| Item | Blocks | Inventory / rendered FormID |
| --- | --- | --- |
| **Warded Goo-Steel Chastity Belt** | Same as the Goo-Steel belt: anal plugs, vaginal plugs, and vaginal/genital piercings | `000805` / `000806` |
| **Warded Goo-Steel Chastity Bra** | Same as the Goo-Steel bra: other bras and nipple piercings | `000807` / `000808` |
| **Warded Goo-Steel Collar** | Other collars only, through `zad_DeviousCollar` | `000863` / `000864` |
| **Warded Goo-Steel Cuffs (Arms)** | Nothing; they carry `zad_DeviousArmCuffs` (slot 59) and obey a lockout without starting one | `00086C` / `00086D` |
| **Warded Goo-Steel Cuffs (Legs)** | Nothing; they carry `zad_DeviousLegCuffs` (slot 53) and obey a lockout without starting one | `00086E` / `00086F` |

- All five use the Soul Lock, are inescapable, and use the GooBelt scripts. The collar has its
  own render script and both cuffs share `GooBelt_CuffsRenderScript`; like every device script,
  both extend `GooBelt_DeviceRenderScript`.
- Item descriptions (exact text; the verifier only checks they are non-empty):
  - Belt: "Engraved with fire-orange runes that ward against cursed chests and locks. Goo worked into the steel makes it soft and skin-tight, stopping any goo from entering under the belt and blocking plugs and piercings."
  - Bra: "Engraved with fire-orange runes that ward against cursed chests and locks. Goo worked into the steel makes it soft and skin-tight, stopping any goo from entering under it and blocking nipple piercings."
  - Collar: "A goo-steel collar engraved with fire-orange runes that ward against cursed chests and locks. Its metal is soft and skin-tight."
  - Both cuffs: "Goo-steel cuffs engraved with fire-orange runes that ward against cursed chests and locks. Their metal is soft and skin-tight."
- Each item uses its Devious Devices padded Lustrous Black mesh and texture slots.
- Textures are procedural, with material levels matching the Lustrous Black look and no pixels from
  DD. They add fire-like orange Daedric letters engraved into the item, spelling CHASTE, DENIED and
  LOCKED. They do not glow, so the worn meshes need no change. They are generated by
  `tools/generate-warded-textures.py`.
- The five forge recipes exist (5.1.1) but stay hidden until `GooBelt_WardedRecipesUnlocked` is 1;
  the Goo Evolution quest sets it, and the console command in `packaging/TESTPLAN.txt` unlocks them
  for testing. Equipping the Warded belt
  must not advance the Goo Protection quest.

### 5.1.1 Goo Evolution quest

Implementation details are in the last subsection below ("Implementation").

**Start.** At Goo Protection stage 70+, the existing topic "Where do you think the research could
go from here?" gains a final line until the quest has started: "Actually, I have an experiment I
want to try if you're willing?". The player answers "Okay" or "Maybe later". Once the quest has
started, the topic gives its original lines only. Once the quest is complete, the topic is replaced
by "Do you have any other ideas for your research?", and Nicole answers "I'm working with the idea of
shaping the heated goo using a soul gem without metal to make something more comfortable."

- "Maybe later": Nicole says "Suit yourself. I'll be here when you're ready." The offer stays.
- "Okay" while the player wears any device carrying `zad_Lockable`: Nicole says "I can't
  start the test while you're wearing any restraints." Nothing is removed, the quest does not
  start, and the offer stays.
- "Okay" with no restraints: Nicole says "Hold still, this won't take long." and the quest starts.

**Fitting.** Nicole locks these on, in this order because the belt's keywords block the others:

1. Cursed Inflatable Abadon Plug (Anal), `UnforgivingDevices.esp` `0x13C471`.
2. Cursed Inflatable Abadon Plug (Vaginal), `0x0120CA`.
3. Abadon Jeweled Piercings (Clitoral), `0x13FFB7`.
4. The quest's special Goo-Steel Chastity Belt.

The special belt is its own record, named and drawn like the normal Goo-Steel belt; only it can
evolve, and it does not advance Goo Protection. It cannot be removed during the quest: no Locks
section, and the Soul Key is refused.

Fitting is sequential: each device is locked only after Unforgiving Devices has finished setting up
the previous one (`UDEvent_DeviceLocked` per device), falling back to the worn check after a
timeout. The evolution swap does not wait for that event on removal; it finishes UD's cleanup of the special
belt itself (see 5.1.1) before the Warded belt is locked.

**Briefing.** The objective becomes "Talk to Nicole". She does not greet the player: the player
starts the conversation by asking "What the hell did you just put on me?". She says:

> This is a special belt that I've been running some tests on with no luck so far. I've
> hypothesized that exposing the belt to devices it's meant to block could have an interesting
> effect. It's difficult to say for sure what could trigger it, so it needs to be exposed to various
> environmental factors. Explore a bit, visit some ruins, fight some necromancers.

The objective becomes "Explore until something interesting happens...".

**Exposure.** The special belt totals magic damage from UD's per-device `spellHit` callback. The
threshold is `250 + 25 × player level`, read when the experiment starts (about 500 at level 10, 1000
at 30, 1500 at 50). UD's figure is an estimate from the spell's magnitude and the caster's
Destruction skill, so it ignores the player's resistances and wards. It counts hostile Destruction
spells and enchantments (fire, frost, shock); other schools do not count. The global `GooBelt_EvolutionThresholdOverride` replaces the threshold with any positive value;
set it before accepting the experiment (for example for testing). The threshold will be
configurable once the mod has an MCM.

Notifications at 25%, 50% and 75% of the threshold, growing in intensity (draft wording):

- 25%: "The belt feels faintly warm against your skin."
- 50%: "The belt hums with a low heat, and the goo shifts beneath the steel."
- 75%: "The belt throbs with heat, the goo straining as if it is about to burst."

**Evolution.** At the threshold the special belt is replaced by the Warded Goo-Steel Chastity Belt,
locked over the plugs and piercing, which stay on; this does not start a removal lockout. When Nicole
takes the belt at the end, the plugs and piercing remain on the player. The objective becomes
"Return to Nicole".

**Analysis.** The player says "Something weird happened...". Nicole replies "Let me analyze the
changes." and casts a spell with no effect on the player. She does not resume the conversation herself:
the player asks "What did you find?". She says:

> Interesting... It seems that exposing it to enough magicka caused it to evolve. It has an
> enchantment attached for blocking against the cursed chests and locks. I think you should be able
> to craft it with a tweak to the Goo-Steel recipes. Include a filled Black Soul Gem and channel
> your intent into the process. This one might also be handy in a collar or bracelet form. I'll let you out
> now.

"Bracelet" is deliberate: Nicole sees the cuffs as decorative rather than restraints.

She takes (removes) the player's Warded belt; the plugs and piercing stay on the player and are
removed through Unforgiving Devices afterwards, a deliberate complication. The Warded recipes
unlock ("Nicole's findings have unlocked the Warded Goo-Steel recipes.") and the quest completes.
A day later Nicole gets her own full Warded set (belt, bra, collar and both cuffs) in place of her
Goo-Steel belt, under her mage robes; the visible collar and cuffs hint at the set. Pickpocket
recovery covers the Warded belt from stage 100 and every worn piece after that.

**Warded recipes.** At a forge, gated by one unlock global:

| Item | Ingredients |
| --- | --- |
| Warded Goo-Steel Chastity Belt | Steel Chastity Belt (Padded), Concentrated Black Goo, filled Black Soul Gem |
| Warded Goo-Steel Chastity Bra | Steel Chastity Bra (Padded), Concentrated Black Goo, filled Black Soul Gem |
| Warded Goo-Steel Collar | Steel Collar (Padded), Concentrated Black Goo, filled Black Soul Gem |
| Warded Goo-Steel Cuffs (Arms) | Steel Cuffs (Padded) (Arms), Concentrated Black Goo, filled Black Soul Gem |
| Warded Goo-Steel Cuffs (Legs) | Steel Cuffs (Padded) (Legs), Concentrated Black Goo, filled Black Soul Gem |

The filled gem is `SoulGemBlackFilled` (`Skyrim.esm` `0002E504`). The Goo-Steel recipes are
unchanged. The unlock global is `GooBelt_WardedRecipesUnlocked` (`000874`, default 0); the Goo Evolution
quest sets it to 1 when it completes (`Complete`). The recipes are `000875`-`000879` (belt, bra, collar, arms, legs).

**Implementation.** The quest is `GooBelt_GooEvolution` (`00087A`), not start-game-enabled,
with `GooBelt_EvolutionQuestScript` and a player alias script (alias 1) so it sees game loads; alias 0
is Nicole, the target of the "Talk to Nicole" objectives. There are no force-greet packages: the player
starts both conversations from the quest objectives.

- Stages: 10 fitting (hidden), 20 fitted (objective "Talk to Nicole"), 30 briefed (objective
  "Explore until something interesting happens..."), 40 evolved (objective "Return to Nicole"),
  50 analysed (objective 40 completes when Nicole casts the spell; objective 50 "Talk to Nicole"
  asks for "What did you find?"), 100 complete. Exposure counts only at
  stage 30, after Nicole's briefing.
- The offer is a second INFO on the existing research topic, ordered first; "Okay" and "Maybe later"
  are topics on the Goo Protection quest. The briefing, "Something weird happened..." and "What did
  you find?" topics are on the Goo Evolution quest; the player picks each prompt (the objectives
  point at Nicole).
- Evolution mirrors UD's own evolution outcome (`UD_ModOutcome_Evolution`) for the belt only: the
  evolving belt is unlocked through UD with the destroy and evolution flags, the script waits only
  until the belt is off, settles for one second because DD can re-equip a device, then finishes UD's
  cleanup itself (`removeDevice` and unregistering the slot entry) because UD often does not, then checks it is neither worn nor in the inventory, re-checks and retries the removal up to 3 times, then casts UD's EvolveExplosion
  spell (`UD_ModEvolveHitEffect_SPELL`, `UnforgivingDevices.esp` `0150E9`) on the player and shows
  "The Goo-Steel Chastity Belt has evolved into the Warded Goo-Steel Chastity Belt!". The player int
  `UD_blockSlotUpdate` is set while the removal runs (as UD's "Unlock all" does) and cleared before
  the Warded belt is locked on. The plugs and piercing are never touched. The evolving belt must be
  verifiably gone before the Warded belt is locked and stage 40 is set; otherwise the attempt is traced,
  the stage stays and the next hit retries. Lockout counting is skipped by a separate player form flag,
  `GooBelt_SkipLockoutCount`, set to the Warded belt's inventory item just before the lock;
  `GooBelt_EquipScript.LockDevice` consumes it only for that device and only when its rendered device
  is not yet worn (it counts before equipping the rendered belt), so an evolution never starts a
  lockout and a stray LockDevice cannot eat the flag.
- Nicole casts the analysis spell herself (the speaker of the dialogue line), delivered directly to
  the player (target-actor delivery, no projectile) with a copied vanilla hit visual.
- The recipe-unlock notification waits for the Dialogue Menu to close, as a notification shown while
  it is open is lost.
- The evolving belt is `GooBelt_EvolvingBelt_Inventory`/`_Rendered` (`00087C`/`00087D`), sharing the
  Goo-Steel belt's texture set and armature. `ObeysEvolutionLock` is set on it and on the Warded belt
  rendered record only; `EvolutionQuest` on the evolving rendered record only.
- The quest lock is the player int `GooBelt_EvolutionLocked` (set at the start of the fitting, cleared
  when Nicole frees the player). Our own scripted removals set the player int
  `GooBelt_RemovalAuthorized` around the unlock and clear it right after; it bypasses the quest lock
  and the Warded seal on the belts only, is used for removals only, and `LockDevice` never reads
  or clears it.
  They call UD's `unlockRestrain(abForceDestroy, True, bEvolution = True)`, whose evolution flag
  suppresses the evolving belt's own unlock modifiers.
- The threshold override global is `GooBelt_EvolutionThresholdOverride` (`00087B`, default 0).
- Trapped in Wards objective 20 reads "Ask Nicole how long until the goo relaxes".
- Nicole's set is chosen by `GooBelt_QuestController.EquipNicoleSet`, which swaps in the five Warded
  pieces once `GooBelt_NicoleSetTime` (stored on Nicole, one game day after completion) has passed.

### 5.1.1.1 Trapped in Wards quest

It applies to the player only, and only once Goo
Evolution is complete, so Nicole is known to be reachable.

- The player's first removal lockout starts the quest, with the objective "Talk to Nicole". The
  start popup in 5.1.3 always shows when the quest starts, even if another lockout was already
  running.
- Until the player has talked to Nicole, the lockout does not count down: its rolled days are held
  (and further rolls add to them), and every Warded piece stays sealed.
- The player says "I, err... did something I shouldn't have...". Nicole replies: "The goo still
  retains some level of awareness after evolving, it seems. It's likely it got agitated by the
  devices it's meant to protect against and blocked the locks to protect you. I can probably
  guess how long it'll take to relax." The held days start counting down from now.
- That removes the option and unlocks "How long do you think until the goo relaxes?", shown only
  while a lockout is active. She replies "Probably about..." and a popup shows "Less than a day"
  under one day, "1 day" from 1.0 to 1.99 days, otherwise "N days" with N the whole days left (so 2.0 to 2.99 days is
  "2 days"). The first time this is asked, the quest completes; the topic stays for later
  lockouts.
- Later lockouts count down from the start as in 5.1.3.

Implementation: `GooBelt_TrappedInWards` (`000895`) has no script and is not
start-game-enabled; `GooBelt_WardedMonitorScript` starts it (`ExtendLockout` -> `HoldLockout`) when
Goo Evolution `IsCompleted()` and Trapped in Wards is at stage 0, and drives its stages and
objectives. Held days live in the player's StorageUtil float `GooBelt_WardedLockHeldDays`;
`GooBelt_WardedLockUntil` is untouched while held, `IsSealed` is true while held days are above 0, and
`CheckExpiry` does nothing while held. The release function (`ReleaseHeldLockout`) sets
`until = max(now, until) + held`, clears the held days, arms the expiry and moves to stage 20. The
global `GooBelt_WardedLockUntilPlayer` (`000896`) mirrors the player's expiry so the how-long topic can
test `GetGlobalValue(GameDaysPassed) < GooBelt_WardedLockUntilPlayer` (a Mutagen `ConditionGlobal`);
the message itself reads the StorageUtil value. The how-long topic is gated on stage >= 20, so it also
works after the quest completes (the first answer at stage 20 completes it).

### 5.1.1.2 Warded cuffs

Warded Goo-Steel Cuffs (Arms) and (Legs) complete the set visually. They use DD's padded cuff
meshes (`cuffsPaddedArms_go.nif`, `cuffsPaddedLegs_go.nif`), procedural Warded textures, and the
Soul Lock, and unlock with the other Warded recipes. They behave like the Warded collar: they grant
the ward and are sealed by a lockout, but never start or extend one.

The special belt (the Goo Evolution belt) and the Warded belt also put back plugs and piercings that
are removed from under them by anything but a debug path; see 5.1.4.

### 5.1.2 Warding scope

The warding protects only against chest and lock warding. It does not protect against people
locking devices on the player.

The mechanism is Devious Curses' own activation path. While any Warded piece
is locked on the player, a quest-flagged Devious Curses Warding Charm is placed in the inventory
(one charm however many pieces are worn); Devious Curses consumes it when it wards a trap, and the
mod restores it so the ward is non-consuming. The charm is held by the monitor's quest-object `WardCharm` alias and is taken back when the
last piece is gone; when the mod restores a consumed charm it shows "The runes flare, and the
charm reforms." The actual scope is therefore whatever Devious Curses' activation check covers (chest traps).
Without Devious Curses nothing happens. Players only; NPCs get no wards.

The Warded belt and bra also put back a plug or piercing removed from under them (5.1.4).

### 5.1.3 Removal lockout

- If the belt or bra is put on while a device it is meant to block is attached, it cannot be
  removed for a period of time.
- The period is one roll of 1 to 3.5 game days per equip (fractional), multiplied by the number
  of such devices (all four devices across belt and bra give 4 to 14 days).
- Lockouts add together: attaching the belt over plugs and then the bra over piercings gives a
  total equal to both periods added.
- When a lockout begins for the player, a popup reads "The goo fiercely reacts to the devices it's
  meant to protect you from and has blocked the locks to protect you."; it shows once, not when an
  active lockout is extended.
- The belt counts anal plugs, vaginal plugs and vaginal piercings; the bra counts nipple
  piercings. Counting reads DD's plug and piercing slots (48, 57, 50, 51) and never counts our own
  devices (the Soul-Goo catsuit carries those keywords). A single device carrying two of those keywords (DD's Plug (Pair)) counts once.
- Time is added to one timer per wearer: `expiry = max(now, expiry) + days`.
- All five Warded pieces (belt, bra, collar, arm cuffs, leg cuffs) obey the shared timer. The
  collar and cuffs count nothing and never start or extend a lockout, but one worn or equipped
  during a lockout is sealed until the same expiry. The Goo-Steel belt, the Goo-Steel bra and the
  evolving belt (0.3.84, user decision) behave the same way: sealed, never counting, no charm.
- While sealed the Locks button is hidden and the key, lockpick and repair minigames (including NPC
  auto-unlock) are unavailable. The Soul Key cannot remove the piece either; UD's own maintenance
  path (`UD_blockSlotUpdate`) is still allowed.
- Expiry does not authorize removal: the Soul Key is still needed afterwards. The player gets one
  notification at expiry ("The Warded device has regained its normal state and can be unlocked.");
  there is no time display, because Nicole tells the player in the Trapped in Wards quest
  (5.1.1.1).
- Works for any wearer, since the check is a timestamp. The Goo-Steel items are unaffected.
- Every lockout is capped at 30 game days from now (`MaxLockoutDays`): device-triggered rolls,
  days held for Nicole (held days never exceed 30 minus the days already running), Nicole's
  release, and manual extensions are all clamped. A clamp that cuts days shows "The wards can
  hold you no longer than a month." (top-left) and is traced.

#### Warded Special menu (start or extend the lockout)

- The five Warded rendered pieces (belt, bra, collar, arm cuffs, leg cuffs) add a Special entry
  to Unforgiving Devices' device menu: `GooBelt_WardedSpecialMsg` (`0008A9`). Since 0.3.95 its
  buttons are, in this order: "Engage bondage mode" (`currentDeviceMenu_switch1`), "Release bondage
  mode" (`switch2`), "Release your arms for an hour" (`switch4`, the arm cuffs only), "Extend the
  ward lockout" (`switch3`, only while a lockout runs), "Start a ward lockout" (`switch5`, since 0.3.99,
  only while none runs) and "(Back)". Each is shown through its UD `currentDeviceMenu_switchN`
  (conditioned on the UD quest variable `::currentDeviceMenu_switchN_var` == 1, as UD's own
  special MESGs do); the scripts resolve buttons by absolute index, so the MESG order is fixed.
  The bondage buttons are described in 5.3.2; the pieces and the helper menu share
  `ProcessWardedChoice`.
- "Extend the ward lockout" and "Start a ward lockout" both open `GooBelt_WardedLockoutMsg` (`0008AA`): up to a day (1 hour to
  1 day), 1-3 days, 3-7 days, 7-14 days. The extension is a random roll within the chosen range,
  added after any running lockout (`expiry = max(now, expiry) + days`), with no confirmation. A
  companion using the helper menu can extend it too.
- If no lockout was running, the usual start popup (5.1.3) shows; otherwise a top-left
  notification says roughly how much longer the lockout lasts.
- The extension option is offered only on the player's own devices, only once Nicole has released the first
  held lockout (Trapped in Wards at stage 20 or later), and never while new rolls are held for
  her. It is therefore unavailable before Goo Evolution and until the first Trapped in Wards
  release (`CanExtendManually`).
- The pieces find the monitor through `GooBelt_Utils.WardedMonitor()` (quest `00086B`); no ARMO
  carries a monitor property.

### 5.1.4 Covered devices are put back

The Warded belt, the Warded bra, the Goo Evolution belt (the "special belt", 5.1.1), the Goo-Steel
belt and bra, the Soul-Goo belt and every Soul-Goo catsuit (the Black one and the armoured Heavy and Light ones, 5.3) cover the devices they block: the
belts cover anal and vaginal plugs and vaginal piercings, the bras cover nipple piercings, and the
catsuit covers all of them (it carries all four keywords).

- If a covered plug or piercing is removed from the player by anything except a debug path (for
  example the Devious Curses Magic Key, which destroys all restraints, Devious Curses' "Remove All
  Restraints" or another mod's remove-all), the mod locks a fresh copy of the same inventory item
  back on, one device at a time, and shows "The goo under your belt/bra/catsuit blocks removing the <device>." ("bra" when the
  cover is a bra, "catsuit" when it is any Soul-Goo catsuit). The covers are quest items, so they survive those removals themselves.
- Exempt (nothing happens): Unforgiving Devices' debug "Unlock all" (`UD_blockSlotUpdate` set on the
  player), the MCM's single-device debug unlock (read as the Journal Menu being open at removal
  time; a heuristic), and our own scripted removals (`GooBelt_RemovalAuthorized`). Exemptions are
  read when the removal happens. Players only, never Nicole.
- Exempt (not put back): a covered plug or piercing whose inventory or rendered record carries
  `zad_QuestItem` or `zad_BlockGeneric` (the DD keywords the Soul-Goo monitor's exemption checks). Another
  mod owns such a device (e.g. Laura's Teaser, Devious Curses' Madness Plug, Unforgiving Devices'
  Abadon plugs) and stops tracking it once it removes it, so a put-back copy would be an orphan.
  Generic DD plugs and piercings are still put back.
- powerofthree's Papyrus Extender is a soft dependency. The cover must briefly lose the blocked
  keyword for UD to accept the lock (UD aborts a lock when the wearer already wears a device with
  the same type keyword); the extender strips and restores it. Without the extender nothing is put
  back (a single trace line). The keyword is restored whether or not the lock succeeds, and after a
  game load.
- Every worn cover carrying the device's blocked keyword (the catsuit included) has it stripped for
  the re-lock and restored afterwards (5.3). Covered devices also have zero lock accessibility and no
  struggle or cut while covered (5.3, "Covered devices").
- The re-lock never starts, extends or changes the Warded removal lockout or the held lockout, never
  changes the ward charm, and never counts toward Goo Evolution.
- The copy is fresh: UD state on the device (inflation, modifiers and so on) starts again, and
  Abadon modifiers may roll again. One attempt per removed device; a failed lock is not retried.
- Each re-lock waits for Unforgiving Devices to finish removing the old device (its `UDEvent_DeviceUnlocked`
  mod event, with a timeout) so the old device's late HUD icon hide does not overwrite the new device's icon.

### 5.2 Soul Key

There is only one Soul Key: the reusable key Nicole sells (Phase 2).

### 5.3 Soul-Goo set

Five Black items (a sixth, the panel gag, is in 5.3.1) built from Devious Devices NG's Black Ebonite devices, for any gender. Their rendered
records link DD's own ArmorAddons in `Devious Devices - Expansion.esm` (a master), so meshes,
textures and footsteps are DD's, with no copies and no shipped files (user decision 2026-11-13). For now they are
obtained only with `player.additem`: no recipe, quest or vendor (user decision 2026-11-13). Six armoured Heavy and Light sets in
Black, Red and White follow this table ("Armoured sets", 0.3.103), and bondage mode's arm restraints come in Red and White to match
the worn catsuit (5.3.2, "Colours"). Everything below that says "the catsuit", "the gloves", "the boots" or "the hood" applies to
the Black piece and to every armoured piece of that type, unless it says otherwise.

| Item | DD source (inventory, `Devious Devices - Expansion.esm`) | Blocks by keyword | Blocks by monitor | Inventory / rendered FormID |
| --- | --- | --- | --- | --- |
| **Black Soul-Goo Chastity Belt** | `zadNG_beltEboniteBlack_ID` `A2001E` | Same as the Goo-Steel belt: anal and vaginal plugs, vaginal piercings | none | `00089E` / `00089F` |
| **Black Soul-Goo Catsuit** | `zadNG_CatsuitLatexBlack_ID` `A1001B` | suits, belts, bras, harnesses, corsets (via UD's harness check), anal and vaginal plugs, vaginal and nipple piercings, arm cuffs | heavy bondage (armbinders, yokes, elbow binders, straitjackets) | `0008A0` / `0008A1` |
| **Black Soul-Goo Gloves** | `zadx_catsuit_gloves_black_Inventory` `03D2C6` | gloves | bondage mittens | `0008A2` / `0008A3` |
| **Black Soul-Goo Ballet Boots** | `zadx_catsuit_balletboots_black_Inventory` `03D2D4` | boots, leg cuffs | hobble skirts, ankle shackles | `0008A4` / `0008A5` |
| **Black Soul-Goo Hood** | `zadx_hood_rubber_openeyesmouth_black_Inventory` `03D859` ("Black Ebonite Mask (Open)") | hoods, collars (its mask has a collar-like band) | gags, blindfolds | `0008A6` / `0008A7` |

#### Enchanting (0.3.105)

Only the 24 armoured Heavy and Light pieces (below) are enchantable by the player at an arcane enchanter. The
original Black Soul-Goo catsuit, gloves, ballet boots and hood are not: since 0.3.105 their inventory records carry
`MagicDisallowEnchanting` again and no clothing keyword, like every other device (0.3.102 had made them enchantable;
a play-test showed enchanting works both worn and unworn, the enchantment appears under Active Effects and survives
a re-lock, and the user then decided the originals "just count as normal restraints"). The armoured inventory records
drop `MagicDisallowEnchanting` and carry the vanilla armour slot keyword, which the enchanter's worn-restriction lists
match. DD equips the inventory item as well as the rendered one while the device is locked, so the enchantment applies
while worn. The rendered records, the belt and every other device keep `MagicDisallowEnchanting`. The armoured
inventory records carry no description, because a DESC may replace the enchantment text on the item card and in the
enchanter (reasoned, unverified; TESTPLAN EN8).

#### Armoured sets (0.3.103)

Six armoured sets, Heavy and Light in Black, Red and White, each a catsuit, gloves, ballet boots and hood (24
devices, 48 ARMO records). Every piece behaves like the Black Soul-Goo piece of its type (same device keywords,
slots, `GooBelt_SoulGooRenderScript`, Soul Lock and Soul Key, `ObeysWardedLockout`, blocking, put-back cover and
lock-suppression for the catsuits), and adds armour stats and an enchantable inventory item, which the Black pieces do
not have. The Black Soul-Goo pieces above are unchanged. Obtained only with `player.additem` for now (no recipes).

- **Inventory record** (the one DD keeps equipped while locked, slotless): `HeavyArmor` or `LightArmor`, the armour rating
  and weight of the vanilla class piece (Heavy: Daedric; Light: Dragonscale; read from Skyrim.esm and asserted by the
  verifier), so the item card shows the rating and the carried weight is the vanilla weight. It carries `ArmorHeavy` `06BBD2`
  or `ArmorLight` `06BBD3` and the vanilla slot keyword (`ArmorCuirass` `06C0EC`, `ArmorGauntlets` `06C0EF`, `ArmorBoots`
  `06C0ED`, `ArmorHelmet` `06C0EE`) in place of `MagicDisallowEnchanting`, which is what makes it enchantable. No `Clothing*`
  keyword, no material keyword, no `EITM`, no description. The game ignores the armour rating of a slotless record (verified in
  game on 0.3.105: the item card shows the rating, the inventory armour total stays 0), so the rating here is for the card
  only and is never counted twice.
- **Rendered record** (slotted; the Black piece's record plus): the same `HeavyArmor`/`LightArmor` type, the same rating, and
  the class and slot keywords, so the game counts the rating and perks that check item or worn keywords (Juggernaut, Agile
  Defender, Well Fitted, Custom Fit) see it, and (0.3.108) the material keyword of the matching stats: `ArmorMaterialDaedric`
  `06BBD4` on Heavy, `ArmorMaterialDragonscale` `06BBD6` on Light. Vanilla Matching Set needs four worn pieces with one such
  material keyword and the pieces had none; only the rendered record carries it (Matching Set counts worn apparel and the rendered
  record is the counted armour), so it cannot be double-counted or affect enchanting. The Black originals and every other device
  have none. A material keyword may also gate smithing improvement perks when tempering recipes come later. It keeps `MagicDisallowEnchanting` (the enchanter lists only the
  inventory record) and weighs 0, so the worn total equals the vanilla weight (DD puts both records in the inventory). Both
  records are playable (no NonPlayable flag), the rendered one nameless with the default race like DD's own; nothing there
  should stop the game counting the rating; verified in game on 0.3.106/0.3.107: the inventory armour total rises with the pieces
  locked on, Heavy/Light Armor skill XP is gained when hit, and Well Fitted, Custom Fit, Juggernaut and Agile Defender raise the
  armour value. Matching Set did not before the material keyword (TESTPLAN AR3, to test on 0.3.108).
- The monitors recognise the pieces through four form lists (`GooBelt_SoulGooCatsuitsRendered` `0008F0`,
  `GooBelt_SoulGooGlovesRendered` `0008F1`, `GooBelt_SoulGooBootsRendered` `0008F2`, `GooBelt_SoulGooHoodsRendered`
  `0008F3`), each holding the Black rendered piece first, then the six armoured ones. Every catsuit in `0008F0` is a
  put-back cover and a lock-suppression cover.
- Red and white hoods have no Argonian, Khajiit or Orc armatures in DD, so those races get the default mesh.
- **Devious Interests compatibility.** Devious Interests' naked-time handler (`din_PlayerScript.psc:65-73`,
  `OnObjectEquipped`) waits 0.5 s after an equip and unequips the item when its base form has `ClothingBody` or
  `ArmorCuirass`, and DD re-equips a quest item, which looped. The armoured catsuits keep `ArmorCuirass` permanently
  (Matching Set, Well Fitted, enchanting), but `GooBelt_EquipScript` removes it from the base form with PO3
  (`RemoveKeywordOnForm`), only when `DeviousInterests.esp` is loaded (`Game.GetModByName`, looked up once per load; without
  it the keyword is never touched), at the start of `OnEquipped`, `OnUnequipped` (DD's re-equip runs from the parent) and
  `LockDevice`, through its `HideOnEquipKeyword` property (set only on those six inventory records), and the
  Soul-Goo monitor puts it back 5 s after the last equip and on every game load (`GooBelt_SoulGooArmouredCatsuits`
  `000903` lists the six inventory and the six rendered catsuits, both of which carry `ArmorCuirass` since 0.3.106). Both log `GooBelt: hid ...` and `GooBelt: restored ...`. Devious Interests' other check,
  `WornHasKeyword` on the worn catsuit for starting its strip events (`din_Main.psc:790`), still sees `ArmorCuirass`,
  so an armoured catsuit counts as clothing for that trigger, by user decision.
- The rendered record's rating, skill XP and perks other than Matching Set are verified in game (above); the fixed armour
  enchantment fallback (as Trapped in Rubber) is not needed.

| Piece | DD source inventory, inventory/armature IDs | Armour | Weight | Inventory / rendered |
| --- | --- | --- | --- | --- |
| Heavy Black Soul-Goo Catsuit | Tight Ebonite/Latex, `A1001B/A1001D` | 49 | 50 | `0008C0` / `0008C1` |
| Heavy Black Soul-Goo Gloves | `zadx_catsuit_gloves`, `03D2C6/03D2C2` | 18 | 6 | `0008C2` / `0008C3` |
| Heavy Black Soul-Goo Ballet Boots | Tight Ebonite long ballet boots, `A20085/A20084` | 18 | 10 | `0008C4` / `0008C5` |
| Heavy Black Soul-Goo Hood | `zadx_hood_rubber_openeyesmouth`, `03D859/03D854+20025B+200264+20026C` | 23 | 15 | `0008C6` / `0008C7` |
| Heavy Red Soul-Goo Catsuit | Tight Ebonite/Latex, `A10023/A10025` | 49 | 50 | `0008C8` / `0008C9` |
| Heavy Red Soul-Goo Gloves | `zadx_catsuit_gloves`, `03D91A/03D8A7` | 18 | 6 | `0008CA` / `0008CB` |
| Heavy Red Soul-Goo Ballet Boots | Tight Ebonite long ballet boots, `A200A4/A20096` | 18 | 10 | `0008CC` / `0008CD` |
| Heavy Red Soul-Goo Hood | `zadx_hood_rubber_openeyesmouth`, `001843/00183E` | 23 | 15 | `0008CE` / `0008CF` |
| Heavy White Soul-Goo Catsuit | Tight Ebonite/Latex, `A10027/A10029` | 49 | 50 | `0008D0` / `0008D1` |
| Heavy White Soul-Goo Gloves | `zadx_catsuit_gloves`, `03D91E/03D8A9` | 18 | 6 | `0008D2` / `0008D3` |
| Heavy White Soul-Goo Ballet Boots | Tight Ebonite long ballet boots, `A200AC/A200A0` | 18 | 10 | `0008D4` / `0008D5` |
| Heavy White Soul-Goo Hood | `zadx_hood_rubber_openeyesmouth`, `05850A/05850C` | 23 | 15 | `0008D6` / `0008D7` |
| Light Black Soul-Goo Catsuit | Tight Ebonite/Latex, `A1001B/A1001D` | 41 | 10 | `0008D8` / `0008D9` |
| Light Black Soul-Goo Gloves | `zadx_catsuit_gloves`, `03D2C6/03D2C2` | 12 | 3 | `0008DA` / `0008DB` |
| Light Black Soul-Goo Ballet Boots | Tight Ebonite long ballet boots, `A20085/A20084` | 12 | 3 | `0008DC` / `0008DD` |
| Light Black Soul-Goo Hood | `zadx_hood_rubber_openeyesmouth`, `03D859/03D854+20025B+200264+20026C` | 17 | 4 | `0008DE` / `0008DF` |
| Light Red Soul-Goo Catsuit | Tight Ebonite/Latex, `A10023/A10025` | 41 | 10 | `0008E0` / `0008E1` |
| Light Red Soul-Goo Gloves | `zadx_catsuit_gloves`, `03D91A/03D8A7` | 12 | 3 | `0008E2` / `0008E3` |
| Light Red Soul-Goo Ballet Boots | Tight Ebonite long ballet boots, `A200A4/A20096` | 12 | 3 | `0008E4` / `0008E5` |
| Light Red Soul-Goo Hood | `zadx_hood_rubber_openeyesmouth`, `001843/00183E` | 17 | 4 | `0008E6` / `0008E7` |
| Light White Soul-Goo Catsuit | Tight Ebonite/Latex, `A10027/A10029` | 41 | 10 | `0008E8` / `0008E9` |
| Light White Soul-Goo Gloves | `zadx_catsuit_gloves`, `03D91E/03D8A9` | 12 | 3 | `0008EA` / `0008EB` |
| Light White Soul-Goo Ballet Boots | Tight Ebonite long ballet boots, `A200AC/A200A0` | 12 | 3 | `0008EC` / `0008ED` |
| Light White Soul-Goo Hood | `zadx_hood_rubber_openeyesmouth`, `05850A/05850C` | 17 | 4 | `0008EE` / `0008EF` |

Both classes use the same DD sources (the Tight Ebonite catsuit and long ballet boots, the catsuit gloves and the open hood), so
Heavy and Light look identical and differ only in their stats (user decision, 0.3.107; 0.3.103-0.3.106 used the Tight Leather
catsuit and boots for Light).

##### Planned: crafting

Not built yet. The user's design: crafted at the forge from several Concentrated Black Goo (the count scaled by item
size), a filled black soul gem and Ebonite ingots, with more ingots for the Heavy variant. Red variants also need a
Red Mountain Flower, white variants Tundra Cotton.

Improvement (tempering) is deferred to the crafting batch (user decision). With the armour rating on the rendered
copy, a workbench improvement would land on the slotless inventory instance, which the game ignores, and it would not
carry over: DD replaces the rendered copy on every unlock and relock. Plan: when the forge recipes go in, add temper
COBJ recipes plus a script that copies the inventory item's improvement onto the worn rendered copy (SKSE
`WornObject.SetItemHealthPercent` by slot). Reading the inventory instance's improvement from script is reasoned,
unverified and needs an in-game probe first. Rejected: giving the inventory item a spare biped slot, because DD and UD
occupy most spare slots, another device in that slot would knock ours off, and DD would re-equip it in a loop.

#### Mechanics

- All five Black pieces, and the armoured pieces (which share every mechanic in this section), are inescapable, use the
  Soul Lock and are removed only with the Soul Key, like the Goo-Steel belt. They obey a Warded removal lockout (sealed) but
  never start or extend one, carry no ward charm (`ObeysWardedLockout` only). The belt and every Soul-Goo catsuit (the Black
  one and the Heavy and Light ones in all colours, the entries of `GooBelt_SoulGooCatsuitsRendered`) are put-back covers
  (5.1.4); lock-suppression (Covered devices, below) covers the Warded belt and bra, the Goo Evolution belt and every
  Soul-Goo catsuit.
- **Primary keyword and slots.** Each rendered device's primary (UD/DD type) keyword and worn slots
  are those of its DD source: belt `zad_DeviousBelt` slot 49; catsuit `zad_DeviousSuit` slots 32, 34
  and 38 plus slot 58 (below); gloves `zad_DeviousGloves` slot 33; boots `zad_DeviousBoots` slot 37; hood `zad_DeviousHood`
  slots 31 and 42 (the hood keeps DD's `zad_PermitOral`). No two of our devices share a primary
  keyword or a slot, except the Soul-Goo belt and the other belts (slot 49), which never coexist.
- **Keyword blocking** works as for the belt: UD and DD refuse to lock a device whose primary
  keyword the wearer already wears (`UD_CustomDevice_EquipScript.psc:678`; DD `zadEquipScript.psc:181`),
  silent equips included. So while the catsuit is worn, other mods' cuffs, belts and bras are refused
  too, and while the hood is worn, other mods' collars.
- **Catsuit as chastity belt and bra.** The rendered catsuit carries `zad_DeviousBelt` (DD's
  masturbation and sex blocks, UD's plug filter) and `zad_DeviousBra`, like UD's Punisher Suit. It
  does not occupy slot 49 or 56, so it can be worn with any of our belts and bras.
- **Catsuit in slot 58.** The catsuit also occupies slot 58, DD's shared
  harness and corset slot (`zadLibs.psc:612-655`), and carries `zad_DeviousHarness` (not
  `zad_DeviousCorset`), so other harnesses are refused by keyword and corsets by UD's `EquipFilterCorset`, which refuses a
  corset while `zad_DeviousHarness` is worn (`UD_CustomDevice_EquipScript.psc:482`; plain DD corsets are unverified, reasoned,
  unverified; user decision 2026-11-14). It renders only the Tight catsuit
  (`A1001D`); no harness or corset model is shown in slot 58 (user decision 2026-11-13).
  Slot 58 is what makes the harness keyword safe: UD's `ActorBelted` looks up the device in slot 58
  whenever a harness keyword is worn (`UDCustomDeviceMain.psc:2218-2238`), and finds the catsuit,
  so the wearer counts as belted (plugs stay unreachable) with or without one of our belts. A slot
  cannot be shared, so the catsuit refuses to go on while another mod's device is in slot 58 ("The
  Soul-Goo cannot close over the <device>."), the one exception to "devices already worn stay on".
- **Plugs and piercings under the catsuit** are also made inaccessible by the mod itself (see
  "Covered devices" below); DD's SexLab checks still look for a belt in slot 49
  (`zadBQ00.psc:815-858`).
- **Wearing the families together.** Our equip script overrides `CheckConflict` for our own
  devices only. A Soul-Goo, Goo-Steel or Warded device is not refused because of a keyword carried by
  another of our devices, with one exception: the Soul-Goo belt and the Goo-Steel, Warded and
  evolving belts refuse each other (one worn belt at a time). Devices from other mods are still
  refused as above. UD's equip filters (plug under a
  belt, piercing under a bra) still apply to other mods' devices.
- **Devices already worn** when a Soul-Goo piece is put on stay on (except slot 58 for the catsuit,
  above); only new ones are blocked.
  Nothing is counted and no lockout starts.

#### Monitor

A monitor quest (fallback ladder step 2, `PLAN.md`) removes a device in a monitor-blocked category
that locks onto the player while the covering Soul-Goo piece (the Black piece or an armoured Heavy or Light piece of that type) is worn:

- Triggers: UD's `UDEvent_DeviceLocked` (after UD registered the device) for UD devices, DD's
  `DDI_DeviceEquipped` for DD-only devices.
- Leaves alone (never removes) any device whose inventory or rendered form carries
  `zad_QuestItem` or `zad_BlockGeneric`, or a keyword in `UDCustomDeviceMain.UD_QuestKeywords`,
  and our own devices. Players only.
- Removal: UD devices through `UDCDmain.getDeviceByInventory(...).unlockRestrain()` (the path that
  unregisters the device from UD's slot) after a short settle wait; DD-only devices through
  `libs.UnlockDevice(actor, inventory, rendered, keyword)`. The removed item stays in the player's
  inventory (user decision 2026-11-13) unless the device itself is destroy-on-remove (its
  `DestroyOnRemove` property or UD's "DOR" modifier, for example Abadon devices): the monitor
  unlocks without forcing destruction and leaves that decision to UD/DD's own unlock path. A stale UD entry afterwards is cleaned with `getNPCSlot(actor).removeUnusedDevices`.
- The player sees "The Soul-Goo pushes the <device> off." once per removal.
- A blocked device can be visible for a moment before it comes off.

#### Covered devices

- A plug or piercing worn under any Soul-Goo catsuit, or under the Warded belt or bra or the Goo Evolution belt (5.1.4), has every
  lock's accessibility set to 0 and its struggle and cut disabled (`UD_durability_damage_base` and
  `UD_CutChance` 0) while covered. The original values are stored and restored when the last cover
  over it is removed, and re-applied after a re-lock (a new device instance starts fresh).
- This stops the wearer alone. A free-handed helper or telekinesis still reaches the locks; that is
  UD's own rule and is accepted.
- The put-back rule (5.1.4) also works while any Soul-Goo catsuit is worn, and each is itself a cover:
  the re-lock strips the blocked keyword from every worn cover carrying it, and restores them all.

#### Accepted side effects

- DD's catsuit sweat event and suit struggle animations fire for the catsuit (it is a DD suit).
- The hood carries `zad_DeviousCollar` without occupying slot 45, so DD's collar struggle
  animations play with the hood alone (`zadEventStruggle.psc:33,124`) and DD's slot-45 collar
  lookups return None (null-guarded where checked, e.g. `zadEventPostureCollar.psc:8-11`;
  other callers unverified).
- Removing the catsuit resets the wearer's arousal exposure rate while a belt is still worn (UD
  `removeDevice` resets it for any device with belt or bra keywords). Cosmetic.

### 5.3.1 Black Soul-Goo Panel Gag (bondage mode, part 1)

A sixth Black Soul-Goo piece: a black ebonite harness panel gag, for any gender. It exists in black only, whatever the
catsuit colour (DD's red and white panel gags have no armature to render; 5.3.2, "Colours"). The rendered record
links DD Expansion's ArmorAddon `0116DE` (enchantment `00DFD3`), the same mesh as UD's Abadon panel
gag, in slot 44 (`0x4000`), so it needs no copied files. Since 0.3.95 it comes only from bondage mode
(5.3.2): it refuses every manual equip (`RequiresBondageMode`), so console `additem` plus equip is
refused too. Item, rendered form and script details are unchanged.

| Item | Inventory / rendered FormID |
| --- | --- |
| **Black Soul-Goo Panel Gag** | `0008AB` / `0008AC` |

- **Keywords.** DD's gag (`7EB8`), panel (`1F306`) and lockable (`3894`) keywords plus our Soul-Goo
  keywords. It is destroy-on-remove (DD `DestroyOnRemove` true on the inventory script).
- **No key route.** `GooBelt_SoulGooGagRenderScript` sets `KeyUnlockable` false (4.12, the shared base): the Soul Key, lockpick and repair entries are hidden, the lock minigame is
  refused and key unlocks do nothing. Only our own scripted removals (`GooBelt_RemovalAuthorized`)
  and UD's `UD_blockSlotUpdate` maintenance pass remove it. It obeys a Warded lockout
  (`ObeysWardedLockout` only; it never starts or extends one).
- **Plug menu.** UD's panel-gag Special menu (UD MESG `15289C`) offers Insert plug and Remove plug.
  Either needs free hands: the wearer's, where bondage mittens count as no hands, or a helper's in the
  helper menu. Removing the plug is allowed during a Warded lockout. The plug state is DD's panel
  faction rank (`GooBelt_Utils.GagPlugged`).
- **Drool** like UD's gags (`OnUpdateHourPost`, 34 percent).
- **Hood.** The Soul-Goo hood does not conflict: `CheckConflict` refuses only another mod's gag, the
  Soul-Goo monitor exempts our keyword, and the slots differ (hood `0x1002`, gag `0x4000`). The hood's
  `zad_PermitOral` is reasoned (unverified) to let a gag through DD's own equip-time check; that
  code is only stubs in `tools/deps` (`PLAN.md`, Active known-unknowns).

#### Bondage monitor

Quest `GooBelt_BondageMonitor` (`0008AD`), player only, with `GooBelt_BondagePlayerAlias` restarting
it on load:

- Event-driven since 0.3.98, with no polling loop. It is awake only while the gag is worn or bondage
  mode is on (5.3.2): the gag's `InitPostPost` and `onRemoveDevicePost` wake it (`Wake`), and the
  alias restarts it on load (`Setup`). Every lock and removal happens in one `Reconcile` pass
  (busy/dirty: an event arriving mid-pass makes it run once more, passes never stack), woken by:
  the combat ability (below); inventory changes of the player (forwarded by
  `GooBelt_WardedPlayerAlias`, compared by identity against the cached gag, restraint, binding and
  Warded forms) and UD's `UDEvent_DeviceUnlocked`, 0.1 real seconds later; one real-time wake (the
  5 s after-combat delay, the soon-reconcile after a menu action, backoff retries; a sooner wake is
  never pushed later); and one game-time wake at the earliest manual return, which also fires after
  waiting or sleeping (reasoned, unverified).
- **Combat detection.** While awake, the hidden ability `GooBelt_BondageCombatAbility` (`0008B7`, a
  constant self ability, MGEF `GooBelt_BondageCombatEffect` `0008B8` with script
  `GooBelt_BondageCombatEffect`) is on the player. Its one effect carries the condition
  `IsInCombat == 1` on the subject, so the effect starts and finishes with combat and reports to the
  monitor (`OnCombatChanged`). It is removed again when the monitor goes idle. Reasoned, unverified:
  that the engine re-evaluates the condition about once a second and fires `OnEffectStart` /
  `OnEffectFinish` on the transitions for the player (PLAN.md Active known-unknowns). A finish that never arrives is covered:
  while in combat the monitor rechecks every 5 real seconds (the pass re-reads `IsInCombat`), which costs nothing
  outside combat; a start that never arrives is noticed only at the next event or wake. `IsInCombat` is also read
  once when the monitor wakes and at the start of every pass. A pass that holds the monitor busy for over 150 real
  seconds (a lost thread) is treated as stale and reset, and events are ignored until `Setup` has run after a load.
- **Failures back off.** A failed push-off, fit or release is not repeated at once (not within 5
  real seconds, whatever events arrive) and is retried after 60 real seconds, doubling to 600, reset
  by a clean pass, as well as on the next relevant event. A foreign device that cannot be removed at
  all (quest or generic-blocked) is waited out by events only, with no timer.
- **Combat.** Entering combat pulls the plug at once (state "combat"), unless the goo is mid-way
  through fitting or removing a device, in which case right after (up to about 15 to 45 real seconds);
  it goes back after 5 real seconds out of combat.
- **Manual removal.** A plug the wearer removes returns after 1 game hour, but only once combat has
  also ended (a manual removal keeps its timer through a fight). A plug removed by anything else is
  treated as a manual removal (noticed at the next reconcile, not instantly). Waiting or sleeping past the hour re-plugs right after (the game-time wake).
- Opening the gag's menu with the plug out and a timer running shows "The goo will seal your gag
  again in about N minutes." top-left.

### 5.3.2 Bondage mode (part 2)

Bondage mode keeps the Soul-Goo panel gag and an arm restraint on the player. It is player-only and
is run by `GooBelt_BondageMonitor` (5.3.1). State is StorageUtil on the player (no script-level
arrays, which an old save's quest instance cannot create): `GooBelt_BondageActive`, the release
and arms-out states and the return time in game days.

| Item | Inventory / rendered FormID | Used |
| --- | --- | --- |
| **Black Soul-Goo Armbinder** | `0008AE` / `0008AF` | random pick |
| **Black Soul-Goo Boxbinder** | `0008B0` / `0008B1` | random pick |
| **Black Soul-Goo Butterfly Binder** | `0008B2` / `0008B3` | random pick |
| **Soul-Goo Binding** (nameless) | `0008B4` / `0008B5` | the Warded arm cuffs' tie-up |
| `GooBelt_BondageSpecialMsg` | `0008B6` | the restraints' Special menu |
| `GooBelt_BondageCombatAbility` / `GooBelt_BondageCombatEffect` | `0008B7` / `0008B8` | combat detection (5.3.1) |

#### Engaging

- Engaged from the Special menu of any of the five Warded pieces, the "intelligent" pieces: "Engage
  bondage mode" (5.1.3). Only the player can engage it (a companion's helper-menu press on the
  player's piece counts, since the wearer is the player).
- Refused with a top-left message, and nothing changes, while another mod's heavy bondage
  (`zad_DeviousHeavyBondage`) or gag (`zad_DeviousGag`) is worn. Our own restraint or gag left over
  from an earlier session does not count.
- Engaging only sets the state; the next reconcile (0.1 real seconds later) fits the gag and then the arms, and only once
  combat is over (the same rule as every later re-bind).

#### The restraints

- **Which.** While the Warded arm cuffs are worn, the arms are tied by the cuffs' tie-up: the
  nameless Soul-Goo Binding (an invisible heavy bondage, UD's own invisible armbinder `156EEB`
  pattern: no model, no name). Otherwise a random Soul-Goo armbinder, boxbinder or butterfly binder
  (DD Expansion's black ebonite models, no copied files). Every re-bind rolls again.
- **Real UD devices.** The four records are heavy bondage (DD keywords, the quest item and UD
  device keywords) on `GooBelt_BondageRenderScript`, so UD's menus and its heavy-bondage lookup
  (`getHeavyBondageDevice`) find them. The binding's rendered record does not carry `zad_InventoryDevice` (Devious Interests re-locks a removed item with it alone, 0.3.100). Rendered and inventory records of the binding have empty
  names, which keeps it out of the inventory list; the render script reports its own device name
  to UD's menus.
- **Not removable by hand.** No key route (`KeyUnlockable` false: Soul Key, lockpick, struggle and
  cut never remove them) and `RequiresBondageMode` on their inventory scripts refuses any equip not
  made by the monitor (also the gag). All of them are destroy-on-remove, obey a Warded lockout
  (`ObeysWardedLockout` only) and are never sold or crafted.
- **Release your arms for an hour.** Offered on each restraint's own Special menu
  (`GooBelt_BondageSpecialMsg`, button "Release your arms for an hour", "(Back)"), which also works
  in UD's inventory-disabled mode, where UD opens the heavy-bondage device's menu directly. It is
  also on the Warded arm cuffs' Special menu, but only while the cuffs tie the arms (a Soul-Goo
  restraint is the one worn). It is allowed during a Warded lockout. Releasing destroys a Soul-Goo
  restraint or unties the cuffs (removes the binding); the cuffs stay on. The notification "The goo
  lets go of your arms. It will take hold again in an hour." shows. The menus of the cuffs and the
  restraints show "The goo will bind your arms again in about N minutes." while the hour runs.
- **Re-bind.** After 1 game hour a new random restraint (the cuffs' tie-up whenever the Warded cuffs
  are worn) is fitted, once combat is also over. Waiting or sleeping past the hour re-binds right
  after.
- **Another mod's restraint.** When a re-bind (random restraint or the cuffs' tie-up) is due and
  another mod's heavy bondage is worn, the goo pushes it off first, through the Soul-Goo monitor's
  blocking removal (5.3.1): destroy-on-remove devices are destroyed, others stay in the inventory.
  Quest and generic-blocked devices are never removed: the goo waits, with no fit attempt, until
  one comes off (its inventory or unlock event wakes the monitor) and binds then. "The goo cannot reach your arms through that."
  shows once per such device, and "The goo closes around your arms again." only when the
  restraint is actually worn and only on a re-bind (after a combat or manual release, or when the
  goo replaces the cuffs' tie-up); the first fit after engaging shows only the engage message.
- **Combat.** Entering combat frees the arms at once (and pulls the plug), unless the goo is mid-way
  through fitting or removing a device, in which case right after; about 5 real seconds
  after combat the arms are bound again. A manual release keeps its own hour through a fight.
- **Cuffs mid-mode.** Warded cuffs removed while they tie the arms: the goo swaps to a random
  Soul-Goo restraint at the next reconcile out of combat. Cuffs put on while a Soul-Goo restraint is
  worn: the restraint stays until the next re-bind, which then uses the cuffs' tie-up.

#### Colours (0.3.104)

Bondage mode locks its devices in the colour of the worn Soul-Goo catsuit: Red catsuits (Heavy or Light Red) give red
restraints, White give white, and the original Black catsuit, the Heavy and Light Black ones and no catsuit at all give
black. The colour is read when the goo locks a restraint (the first bind, every re-bind and the swap after the Warded
cuffs come off); a restraint already on keeps its colour until it is next bound. The reconcile does not swap a worn
restraint, since a swap means a removal and a lock, so changing the catsuit while bound shows at the next re-bind.
The monitor reads the colour from two form lists, `GooBelt_SoulGooRedCatsuitsRendered` `000900` and
`GooBelt_SoulGooWhiteCatsuitsRendered` `000901` (Heavy then Light catsuit of that colour); `GooBelt_BondageRestraints`
`000902` holds every arm restraint of every colour and the binding (inventory then rendered; the monitor wakes on any of
them). Red and White restraints are the Black one with another DD source and armature, and are otherwise identical
(keywords, scripts, properties, enchantment, `RequiresBondageMode`, `DestroyOnRemove`, no `zad_InventoryDevice` on the
rendered record):

| Restraint | DD source inventory | DD armature | Inventory / rendered |
| --- | --- | --- | --- |
| Black Soul-Goo Armbinder / Boxbinder / Butterfly Binder | `00D4D6` / `A2006E` / `A1009D` | `00D4D4` / `A20071` / `A1009F` | `0008AE`-`0008B3` |
| Red Soul-Goo Armbinder | `zadx_RDEarmbinderInventory` `0110F2` | `0110EE` | `0008F4` / `0008F5` |
| Red Soul-Goo Boxbinder | `zadNG_BoxbinderEboniteRed_ID` `A20074` | `A20072` | `0008F6` / `0008F7` |
| Red Soul-Goo Butterfly Binder | `zadNG_ButterflyRedEbonite_ID` `A100A5` | `A100A3` | `0008F8` / `0008F9` |
| White Soul-Goo Armbinder | `zadx_WTEarmbinderInventory` `00F016` | `00F014` | `0008FA` / `0008FB` |
| White Soul-Goo Boxbinder | `zadNG_BoxbinderEboniteWhite_ID` `A20076` | `A20073` | `0008FC` / `0008FD` |
| White Soul-Goo Butterfly Binder | `zadNG_ButterflyWhiteEbonite_ID` `A100A7` | `A100A4` | `0008FE` / `0008FF` |

**Missing colour: the panel gag.** DD's red and white panel gags (`zadx_RDEGagEbHarnPanelInventory` `011130`,
`zadx_WTEGagEbHarnPanelInventory` `00F054`) exist, but their rendered records (`01112E`, `00F052`) have no armature
at all, so there is nothing to render when worn. The gag stays black in every colour. The invisible binding has no model
and no colour.

#### Releasing

- "Release bondage mode" is on every Warded piece's Special menu while bondage mode is on, and only
  while no Warded lockout runs (`GooBelt_WardedMonitorScript.IsSealed`); a press during a lockout
  is refused with "The wards hold the goo fast until the lockout ends." It destroys the gag and the
  arm restraint on the next reconcile.
- When the last Warded piece is removed, bondage mode ends the same way (a lockout cannot still be
  running then) with "With the wards gone, the goo falls away."
- A companion using the helper menu may do each action the wearer could (engage, release bondage
  mode, release the arms, extend the lockout).

#### Monitor details

- The monitor is awake while bondage mode is on or the gag is worn; every lock and removal happens
  in its reconcile pass (5.3.1). Its forms (zadLibs, UD main, the monitors, the gag, restraints and
  binding) are resolved once in `Setup`. A device is fitted by DD `LockDevice` with the `GooBelt_BondageEquipAuthorized` flag set and
  the monitor waits for UD's `UDEvent_DeviceLocked`; removal is UD `unlockRestrain` with
  `GooBelt_RemovalAuthorized` set, retried up to three times, then UD's cleanup is finished
  (`FinishUDRemoval`). Waits time out at 15 real seconds.
- State survives save/load (the alias's `Setup` re-registers the mod events and wakes the monitor; a
  load is not treated as a fight just ended).
- The monitor's lock/removal sequence is shared with Goo Evolution through `GooBelt_Utils`
  (`LockDeviceAndWait`, `RemoveDeviceOnce`, `FinishUDRemoval`); each quest keeps its own
  `UDEvent_DeviceLocked` registration. `GooBelt_RemovalAuthorized` is a count (`AuthorizeRemoval`,
  `RevokeRemoval`). If a gag or restraint will not come off, bondage mode stays on with the release
  pending and the reconcile retries after a backoff or the next device event.

### 5.4 Phase 3 questions

Open:

- Whether the earlier idea that the Goo-Steel belt can be struggled out of, destroying it, still
  applies.

Resolved:

- Chest and lock warding uses Devious Curses' charm check (5.1.2).
- The threshold and counted schools; Nicole declines to start while any restraint is worn; the
  Warded recipes; Nicole keeps her robes on; Trapped in Wards holds the first lockout until the
  player talks to her; the cuffs act like the collar (5.1.1 to 5.1.1.2). The soul gem step is the
  Warded recipes' filled Black Soul Gem, and Nicole hands over no collar. The player can still
  craft the Goo-Steel items with their existing recipes.
- Only the Warded belt and bra start or extend the lockout. The Warded collar and cuffs and the
  Goo-Steel belt, Goo-Steel bra and evolving belt obey it only (sealed, never counting). The
  lockout counts devices before the rendered device is
  equipped, and the Soul Key cannot bypass it (5.1.3). Counting (`GetWornDeviceFuzzyMatch`) is
  verified in game for three separate belt devices and a nipple piercing; only Plug (Pair)
  counting once is unverified (that test was skipped).
- Evolution and Nicole's removal of the Warded belt authorize `unlockRestrain` through the player
  StorageUtil flag `GooBelt_RemovalAuthorized` plus the evolution flag, on the belts only (3.3,
  5.1.1).

## 6. Cross-Cutting Implementation Contract

### 6.1 Build and packaging

- Build MO2 packages with `tools/build-package.sh <version>`; do not hand-zip stale staging
  files. Commands, prerequisites and environment variables are in `BUILDING.md`.
- The tracked manual source is `assets/ck/GooBelt.esp`, with the same ModKey as the output; its
  layout and editing workflow are in `assets/ck/README.md`. It is CK-editable and contains the
  manual world scene, the interior, new CK records, the source-owned house location and map
  marker, and the three code-visible stubs (`GooBelt_Nicole` 0x811, `GooBelt_Journal` 0x810,
  `GooBelt_NicoleHouseFaction` 0x854). Nicole's `FaceGeom`/`FaceTint` files are exported from CK
  and copied into `assets/` (see `docs/ck-nicole-face.md`); they must match the source NPC.
- The build copies every source worldspace/cell/placed ref/new record generically. It copies the
  source NPC (appearance, no template) and applies code gameplay fields, skips the source
  journal and faction stubs, and injects the code-owned VMAD and quest bindings. No manual
  coordinates or per-item names live in code.
- Code-owned FormIDs stay below `0x1000`; new source records use `>= 0x1000`; legacy placed refs
  `0x82E`-`0x833` keep their IDs for save stability.
- `HEDR.NumRecords` is computed from the final file as records excluding TES4 plus groups, not
  copied from the source.
- The package stages `assets/meshes` and `assets/textures` recursively (Nicole's exported face
  files and the generated Warded textures; no DD files). The build fails if either face file is
  missing.
- Do not commit generated ESPs, PEX, zips, dependency checkouts, or compiler binaries. The
  manual CK source and its assets are the exception: they are tracked source.
- CI builds with the same pinned dependencies: `tools/deps.lock` is the pin source.

### 6.2 Manual CK residue

Manual CK residue is any final artifact that cannot be produced deterministically by Mutagen,
Papyrus, or this repo's scripts and must be authored or regenerated in Creation Kit or an
equivalent editor because it is editor-generated binary or spatial data. Record the artifact,
reason, researched workaround, fallback, and verification for each item.

Expected residue:

1. **Worldspace/cell/object placement and navmesh** — author the farmhouse exterior, house
   interior, doors, furniture, lighting, clutter, and navmesh in the tracked manual source
   `assets/ck/GooBelt.esp`. Creation Kit is the practical generator/finaliser; xEdit fixes
   deleted navmesh, not generates it.
2. **Nicole source appearance/template** — authored on the source `GooBelt_Nicole` NPC as the
   no template and an exported face (copy the `FaceGeom`/`FaceTint` files into `assets/` after any
   face change); code applies gameplay fields after the merge.
3. **Visual polish** — lighting, clutter, occlusion, and fine placement.

Not CK residue:

- NPC gameplay records: class, combat style, stats, level, flags, factions, spells/perks, AI
  data, packages, outfit, scripts, and quest bindings;
- the journal record and its text;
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
| `000800` | `GooBelt_RemovalToken` |
| `000801` | `GooBelt_DeviceKeyword` |
| `000802` | `GooBelt_SoulKey` |
| `000803` | Goo-Steel belt inventory |
| `000804` | Goo-Steel belt rendered |
| `000805` | Warded belt inventory |
| `000806` | Warded belt rendered |
| `000807` | Warded bra inventory |
| `000808` | Warded bra rendered |
| `000809` | `GooBelt_InitQuest` |
| `00080A` | belt forge recipe |
| `00080B` | Soul Key forge recipe (removed in Phase 2) |
| `00080C` | `GooBelt_LatexBlackTS` |
| `00080D` | `GooBelt_LatexBlackAA` |

Phase 2 core records (fixed; do not renumber):

| FormID | Record |
| --- | --- |
| `00080E` | `GooBelt_VisibleDD` global |
| `00080F` | `GooBelt_BeltRecipeUnlocked` global |
| `000810` | `GooBelt_Journal` book |
| `000811` | `GooBelt_Nicole` NPC |
| `000812` | `GooProtection` quest |
| `000813` | `GooBelt_GuardMonitor` quest |

Dialogue records `000834`–`000851`, Nicole's class/combat style `000852`/`000853`, and
`GooBelt_NicoleHouseFaction` `000854` are fixed in `Data/FormIds.cs`; `Data/FormIdManifest.cs` is
authoritative for code-owned records. The house location is not code-owned:
`GooBelt_NicoleHouseLocation` is source-authored at a manual FormID (currently `0x002B94`), with
`GooBelt_NicoleHouseMapMarker` at `0x002630`; the old code-owned `000855` is retired.

Goo-Steel Chastity Bra records (fixed; do not renumber):

| FormID | Record |
| --- | --- |
| `000856` | `GooBelt_BraRecipeUnlocked` global |
| `000857` | Goo-Steel Chastity Bra inventory |
| `000858` | Goo-Steel Chastity Bra rendered |
| `000859` | `GooBelt_Recipe_Bra` |
| `00085A` | `GooBelt_BraLatexBlackTS` |
| `00085B` | `GooBelt_BraLatexBlackAA` |
| `00085C` | `GooBelt_NicoleBraTopic` |
| `00085D` | `GooBelt_NicoleBraBranch` |
| `00085E` | `GooBelt_NicoleBraInfo` |

Nicole AI package records (fixed; do not renumber):

| FormID | Record |
| --- | --- |
| `00085F` | `GooBelt_NicoleWorkForgePackage` |
| `000860` | `GooBelt_NicoleWorkSmelterPackage` |
| `000861` | `GooBelt_NicoleRelaxPackage` |
| `000862` | `GooBelt_NicoleSleepPackage` |

Warded Goo-Steel set records (fixed; `000805`-`000808` are in the first table above):

| FormID | Record |
| --- | --- |
| `000863` | Warded Goo-Steel Collar inventory |
| `000864` | Warded Goo-Steel Collar rendered |
| `000865` | `GooBelt_WardedBeltTS` |
| `000866` | `GooBelt_WardedBeltAA` |
| `000867` | `GooBelt_WardedBraTS` |
| `000868` | `GooBelt_WardedBraAA` |
| `000869` | `GooBelt_WardedCollarTS` |
| `00086A` | `GooBelt_WardedCollarAA` |
| `00086B` | `GooBelt_WardedMonitor` |
| `00086C` | Warded Goo-Steel Cuffs (Arms) inventory |
| `00086D` | Warded Goo-Steel Cuffs (Arms) rendered |
| `00086E` | Warded Goo-Steel Cuffs (Legs) inventory |
| `00086F` | Warded Goo-Steel Cuffs (Legs) rendered |
| `000870` | `GooBelt_WardedArmCuffsTS` |
| `000871` | `GooBelt_WardedArmCuffsAA` |
| `000872` | `GooBelt_WardedLegCuffsTS` |
| `000873` | `GooBelt_WardedLegCuffsAA` |
| `000874` | `GooBelt_WardedRecipesUnlocked` global |
| `000875` | `GooBelt_Recipe_WardedBelt` |
| `000876` | `GooBelt_Recipe_WardedBra` |
| `000877` | `GooBelt_Recipe_WardedCollar` |
| `000878` | `GooBelt_Recipe_WardedArmCuffs` |
| `000879` | `GooBelt_Recipe_WardedLegCuffs` |
| `00087A` | `GooBelt_GooEvolution` quest |
| `00087B` | `GooBelt_EvolutionThresholdOverride` global |
| `00087C` | `GooBelt_EvolvingBelt_Inventory` |
| `00087D` | `GooBelt_EvolvingBelt_Rendered` |
| `00087E` | `GooBelt_AnalysisEffect` (magic effect) |
| `00087F` | `GooBelt_AnalysisSpell` |
| `000880` | retired (was the briefing force-greet package) |
| `000881` | retired (was the analysis force-greet package) |
| `000882` | `GooBelt_EvolutionOfferInfo` (second INFO on the research topic) |
| `000883` | `GooBelt_EvolutionOkayTopic` |
| `000884` | `GooBelt_EvolutionOkayRestrainedInfo` |
| `000885` | `GooBelt_EvolutionOkayStartInfo` |
| `000886` | `GooBelt_EvolutionMaybeLaterTopic` |
| `000887` | `GooBelt_EvolutionMaybeLaterInfo` |
| `000888` | `GooBelt_NicoleOtherIdeasTopic` |
| `000889` | `GooBelt_NicoleOtherIdeasInfo` |
| `00088A` | `GooBelt_NicoleOtherIdeasBranch` |
| `00088B` | `GooBelt_EvolutionBriefingTopic` |
| `00088C` | `GooBelt_EvolutionBriefingInfo` |
| `00088D` | `GooBelt_EvolutionBriefingBranch` |
| `00088E` | `GooBelt_EvolutionWeirdTopic` ("Something weird happened...") |
| `00088F` | `GooBelt_EvolutionWeirdInfo` |
| `000890` | `GooBelt_EvolutionWeirdBranch` |
| `000891` | `GooBelt_EvolutionResultTopic` ("What did you find?") |
| `000892` | `GooBelt_EvolutionResultInfo` |
| `000893` | `GooBelt_EvolutionResultBranch` |
| `000894` | `GooBelt_GooEvolutionView` |
| `000895` | `GooBelt_TrappedInWards` quest |
| `000896` | `GooBelt_WardedLockUntilPlayer` global (float) |
| `000897` | `GooBelt_TrappedReleaseTopic` ("I, err... did something I shouldn't have...") |
| `000898` | `GooBelt_TrappedReleaseInfo` |
| `000899` | `GooBelt_TrappedReleaseBranch` |
| `00089A` | `GooBelt_TrappedHowLongTopic` ("How long do you think until the goo relaxes?") |
| `00089B` | `GooBelt_TrappedHowLongInfo` |
| `00089C` | `GooBelt_TrappedHowLongBranch` |
| `00089D` | `GooBelt_TrappedInWardsView` |

Soul-Goo set records (5.3; the Black set; fixed once allocated):

| FormID | Record |
| --- | --- |
| `00089E` | Black Soul-Goo Chastity Belt inventory |
| `00089F` | Black Soul-Goo Chastity Belt rendered |
| `0008A0` | Black Soul-Goo Catsuit inventory |
| `0008A1` | Black Soul-Goo Catsuit rendered |
| `0008A2` | Black Soul-Goo Gloves inventory |
| `0008A3` | Black Soul-Goo Gloves rendered |
| `0008A4` | Black Soul-Goo Ballet Boots inventory |
| `0008A5` | Black Soul-Goo Ballet Boots rendered |
| `0008A6` | Black Soul-Goo Hood inventory |
| `0008A7` | Black Soul-Goo Hood rendered |
| `0008A8` | `GooBelt_SoulGooMonitor` quest |
| `0008A9` | `GooBelt_WardedSpecialMsg` message (Warded Special menu) |
| `0008AA` | `GooBelt_WardedLockoutMsg` message (lockout extension ranges) |

The Soul-Goo rendered records link DD's ArmorAddons directly (no copies).

Bondage mode records (5.3.1, 5.3.2; range `0008AB`-`0008BF`; the range is full):

| FormID | Record |
| --- | --- |
| `0008AB` | Black Soul-Goo Panel Gag inventory |
| `0008AC` | Black Soul-Goo Panel Gag rendered |
| `0008AD` | `GooBelt_BondageMonitor` quest |
| `0008AE` | Black Soul-Goo Armbinder inventory |
| `0008AF` | Black Soul-Goo Armbinder rendered |
| `0008B0` | Black Soul-Goo Boxbinder inventory |
| `0008B1` | Black Soul-Goo Boxbinder rendered |
| `0008B2` | Black Soul-Goo Butterfly Binder inventory |
| `0008B3` | Black Soul-Goo Butterfly Binder rendered |
| `0008B4` | Soul-Goo Binding inventory (nameless) |
| `0008B5` | Soul-Goo Binding rendered (nameless) |
| `0008B6` | `GooBelt_BondageSpecialMsg` message (the restraints' Special menu) |
| `0008B7` | `GooBelt_BondageCombatAbility` ability (hidden; `IsInCombat == 1`) |
| `0008B8` | `GooBelt_BondageCombatEffect` magic effect (script `GooBelt_BondageCombatEffect`) |

Placed references `00082E`–`000833` are manual-source owned but keep their existing FormIDs for
save stability. Code-owned FormIDs stay below `0x1000`; new records created in Creation Kit use
`>= 0x1000`. Code-owned ranges, as in `tools/GooBelt.Records/Data/FormIds.cs`: Phase 1
`000800`-`00080D`, Phase 2 `00080E`-`000879` (including the Warded recipes), Phase 3
`00087A`-`00089D` (Goo Evolution and Trapped in Wards), Soul-Goo set `00089E`-`0008A8`, Warded Special menu `0008A9`-`0008AA`, Bondage mode `0008AB`-`0008BF`, bondage colours `0008F4`-`000902` (the 12 Red and White arm restraints `0008F4`-`0008FF` in the order Red then White, armbinder, boxbinder, butterfly, each inventory then rendered; then the form lists `000900`, `000901`, `000902`), armoured Soul-Goo sets `0008C0`-`0008F3` (48 armours in the order class Heavy then Light, colour Black, Red, White, piece Catsuit, Gloves, Boots, Hood, each inventory then rendered, then the four form lists `0008F0`-`0008F3`); the next
free ID is `000903`. The Warded
set's records are numbered within these ranges as listed above. Do not reuse or renumber existing
records. New records should use stable EditorIDs and the `GooBelt_` prefix where possible.

## 8. Verification Policy

- Verify every library/API/framework behavior claim before code depends on it (see `AGENTS.md`).
- Automated checks must not be treated as engine proof. The plugin verifier and Papyrus compile
  are necessary but not sufficient; play-test checklists cover runtime behavior.
- Each phase round ends with plan checkboxes updated, verification evidence recorded, and manual
  residue listed for the user.
- Save/reload and console `SetStage` paths are part of the acceptance surface, not optional
  polish.

## 9. Related Detail Documents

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
- `packaging/TESTPLAN.txt` — the player-facing test checklist and debug/console commands
  (rendered into release packages).

## 10. References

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
