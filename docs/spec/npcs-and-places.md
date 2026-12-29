# NPCs and places

## Wylandriah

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
- No new voice assets for Wylandriah or the guards; use existing Wylandriah voice lines or Fuz Ro D-oh silent voice (a required dependency). (Nicole's
  own lines are voiced: see "Nicole".)

## Nicole

- New NPC `GooBelt_Nicole`, name **Nicole**.
- Female Nord, essential, unique. Has no template: her face is exported from CK and the
  `FaceGeom` NIF and `FaceTint` DDS are tracked in `assets/` and packaged (the verifier requires
  no template and head parts present; the build script requires the two files). Her voice is
  the new voice type `GooBelt_NicoleVoice` (Female flag) and every response line of hers is voiced (see
  "Voice" below).
  Code owns voice, class, combat style, stats, level, flags, factions, spells/perks, AI data,
  packages, outfit, scripts, and quest bindings.
- Levels with the player using PC-level scaling (`PcLevelMult` 1.0, minimum 10, maximum 50), with
  sensible minimum and maximum levels for a researcher rather than a fixed low-level NPC; +50
  health and +500 magicka. Her class is `GooBelt_NicoleClass` (Alteration, Conjuration and
  Restoration 3 each, Destruction 0) and her combat style `GooBelt_NicoleCombatStyle`, copied
  from `csHumanMagic`.
- Her class, combat style, perks, and spell list focus on **Alteration**, **Conjuration** and
  **Restoration**: Alteration armor/utility spells (including Ash Shell), Conjuration summons
  (including Conjure Seeker and Conjure Ash Spawn), and Restoration heals, wards and Poison Rune.
  She has no Destruction spells and is not a Destruction mage. Undead-only spells (Sun Fire,
  Vampire's Bane and the Turn Undead spells) are deliberately absent: their effects only work on
  undead, but the combat AI does not target-gate them, so it casts them at living targets (and
  Dwemer) where they do nothing. Her spell list is a static tiered list: she carries all tiers,
  and the AI uses the highest suitable spell that her magicka, skill, and combat state allow.
  There is no runtime spell removal or swapping in the Goo Protection quest.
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

### Stage 50: player returns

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

### Stage 65: the goo test result

Once the goo has finished equipping its devices, stage 65 enables a Blocking topic: Nicole speaks first when
the player talks to her, with no player prompt ([Blocking quest lines](conventions.md#blocking-quest-lines)). Her response (split into short
responses):

- **"It looks like the test was a success. I don't see any plugs peeking out."**
- **"You really are a very trusting person..."**
- **"If you give me a filled Black Soul Gem and five hundred septims, I'll craft you a key."**

The end of the speech advances the quest to stage 70 and unlocks the key purchase
and the three stage-70 top-level topics. If the speech is interrupted she repeats it next time. The
stage-65 topic stops playing once the quest reaches stage 70.

### Stage 70+ top-level topics

**"How are you doing? It must be lonely out here."**

- **"I sometimes get to Windhelm, but most days are the same."**
- **"At least researching alone means I won't lose anyone else, but yes, it's lonely here."**
- **"Thank you, by the way. Your testing really made me feel safer. I'll be wearing the belt from now on."**

This topic is retired once [The Pure Goo Suit](quests/the-pure-goo-suit.md) completes (its stage < 100), since Nicole can
then travel with the player.

**"Where will your research go from here?"**

- **"The goo-infused belt seems to react to plugs and piercings. It gets warmer and resonates slightly."**
- **"I'm curious to explore that and strengthen it. It could even repel other devices in the future."**
- **"A soul gem conduit might do it, or forcing enough exposure."**

The prompt was renamed from "Where do you think the research could go from here?" by the merge with
the post-suit Dwemer research question. After The Pure Goo Suit completes, the same topic gains the
five-line question that starts [Dwemer Control](quests/dwemer-control.md); the old three lines and
the Goo Evolution offer remain before Goo Evolution starts. A player who finds and equips the
implant early can raise it with Nicole from Goo Protection stage 70; that found-first conversation
lives on the hidden manager, not on this topic.

**"Why does the key need a soul gem?"**

- **"The goo has some form of basic sentience. It remembers why it was created and can react."**
- **"The soul trapped within the key negotiates and reassures the goo, allowing the lock to open."**
- **"Heating it seemed to reset its memory and give it a new purpose."**

The three topics above, plus the post-evolution "Do you have any other ideas for your research?"
topic ([Goo Evolution quest](quests/goo-evolution.md#goo-evolution-quest)), are the only post-test top-level lore topics: four in all. Do not add generic
versions of "Why did you make the belt?" or "What happened at Yngol Barrow?"

The Dwemer Control final topic **"Something dug under my skin..."** is a quest-progress topic on the
hidden manager quest, not a Goo Protection lore topic. It is the found-first conversation and does
not add a fifth lore topic; the merged research topic is still one of the four.

The separate bra-unlock topic is available at stage 70+:

**"Do you know how to make a goo-steel chastity bra to block piercings?"**

- **"You already know. It's the same process as the chastity belt."**

It disappears once `GooBelt_BraRecipeUnlocked` is set.

### Nicole's belt

After the forced goo test, Nicole wears a belt and a bra under her robes at every stage. From Goo Protection stage 70 she
wears the Goo-Steel belt and bra; in the Warded stage the Goo-Steel pair comes off first and she wears the Warded belt and bra
with the Warded collar and both cuffs; the Soul-Goo pieces come only with her Soul-Goo outfit, where she leaves the Warded
bra off (as she says after The Pure Goo Belt) but keeps the belt, collar and cuffs. Her dialogue still refers to the belt.

Her belt and bra sit under her robes, and DD NG's device hider hides them there by default (none of her rendered devices
carries `zad_NoHide`, and the hider hides slots 49 and 56 under body slot 32 for NPCs too). A player who turns DD's hider or
its NPC hiding off sees them drawn over her robes.

Every device Nicole wears is her own quest-unique copy ("Nicole's Warded Goo-Steel Collar" and so on) that
no key, lockpick, struggle or cut can remove, and that shows in her inventory and trade menu but cannot be taken (a piece the
player takes is returned to her) ([The Pure Goo Suit](quests/the-pure-goo-suit.md#nicoles-worn-pieces)).

Devices the player puts on Nicole (other mods' belts, bras, gags, armbinders, plugs) stay on: the Soul-Goo monitor never pushes anything off her
and her set skips a piece whose slot a foreign device holds, filling the gap on the next refresh once the player removes it
([Foreign devices on Nicole](quests/nicoles-ring.md#foreign-devices-on-nicole)).

### Key sale

At stage 70+, Nicole offers the key sale. The purchase topic is **"I need a Soul Key."** and the
response remains the existing price explanation. The original "I put on the belt" prompt and
both goo-test choices must no longer be available after stage 50.

Nicole is not a vendor-faction merchant for this transaction; the sale is dialogue/script
driven.

### Gag speak

Nicole always understands a gagged player, as companions do. Until
[The Pure Goo Suit](quests/the-pure-goo-suit.md#follower) completes she is not a follower: she
must not join `CurrentFollowerFaction` before then, because it brings follower dialogue and
behavior, and she is a player teammate only during that quest's ruin adventure. From then on she is a vanilla follower,
and her gag branch below is still chosen ahead of DD's.

- **Devious Interests.** Nicole is in DD's `zadDisableDialogueFaction` (`Devious Devices -
  Integration.esm` `04653B`) at rank 0. Devious Interests skips members of that faction in its
  gag (`din_Restraints_Start`), help, bondage-offer and prostitution dialogue.
- **Devious Devices.** DD's gag dialogue is the blocking branch `zadGag` on `zadGagQuest`
  (priority 0). Only followers get its automatic "I understand you." Nicole gets her own blocking
  branch on the Goo Protection quest (priority 50, so it is chosen before DD's):
  - **"Mmph!"**
  - > I've heard enough people gagged from traps to follow you. Go on.

  The response's conditions copy DD's: the speaker is Nicole, the player wears `zad_DeviousGag`
  but not `zad_DeviousGagQuest`, and `zadGagQuest`'s `::canTalk_var` is 0. Its `OnBegin`
  fragment calls `zadGagQuestScript.enableTalk()`, as DD's own "I understand you." does
  (`zadGagTif05`). That sets `canTalk`, which hides both DD's and Devious Interests' gag
  branches. Nicole's normal topics then show for the rest of the conversation, and DD resets
  `canTalk` when the Dialogue Menu closes.
- **Said once per conversation.** Reasoned, unverified: once DD resets `canTalk` as the Dialogue
  Menu closes, the blocking branch is valid again, so Nicole started the line unprompted right after
  a conversation (the player still gagged). Its fragment then set `canTalk` with no menu left to
  reset it, so the next conversation skipped the line. The fragment therefore also sets the global
  `GooBelt_NicoleGagQuietUntil` (float, default 0) to the game time plus 5 game minutes
  (`0.0035` days), and the response needs `GetGlobalValue(GameDaysPassed) >= GooBelt_NicoleGagQuietUntil`.
  Talking to her again inside that window while gagged gives DD's own gag branch instead.

Pending in-game confirmation: that the higher-priority blocking branch wins over DD's, and that
`canTalk` resets on menu close.

## Nicole's voice

- All 146 of Nicole's response lines have synthetic voice acting; no real voice is cloned (a deliberate decision for an
  adult mod). The voice is designed from text with Qwen3-TTS VoiceDesign (Apache-2.0): "a woman in her early thirties,
  an academic; deep, low alto; precise, measured, dry wit, slightly haughty". American English: a Nordic accent was tried
  and the model cannot do it. The lines are spoken by the Qwen3-TTS Base model cloning that synthetic anchor.
- Each line has a mood (clinical, cold, angry, sarcastic, grief, curious, wry, warm, playful, alert), hand-edited in
  `tools/voice/nicole-moods.tsv` and defined in `tools/voice/voices/nicole.json`. A mood picks the anchor clip and sets the
  response's in-game Emotion and EmotionValue (so her face matches). The arc runs from blunt and grieving to fond.
- Her voice type is `GooBelt_NicoleVoice` (Female flag, no "Allow Default Dialog"). It is not
  in vanilla's `VoicesFollowerNeutral` list, so vanilla's follower menu, re-recruit topic and generic barks do not apply to
  her. Her own voiced versions live in the quest `GooBelt_NicoleFollower`: see
  [the-pure-goo-suit.md](quests/the-pure-goo-suit.md#follower).
- Wylandriah's and the guards' added lines stay unvoiced (Fuz Ro D-oh).
- Pipeline and files: `BUILDING.md` "Voice generation (local only)", `tools/voice/README.md`.

### Nicole's voice for other mods

Other mods' dialogue that Nicole speaks (she uses the voice type `GooBelt_NicoleVoice`) would be silent without voice
files, so the mod ships synthetic ones as optional FOMOD choices on the "Nicole's voice" page: "Core voice" for Nicole's
own lines (selected by default), and one option per external plugin — Unforgiving Devices (a hard dependency; preselected
when active), Devious Lore, SexLab Romance and Nether's Follower Framework (each preselected only when its plugin is
active). Unchecking any option only omits those voice files; no plugin is added or changed, and the affected lines are
silent.

- The lines are listed in `tools/voice/external-lines.tsv` (format in `tools/voice/README.md`); the files are generated with
  the same pipeline as her own lines, from the mood's anchor, and committed under `assets/voice-packs/<pack>/sound/voice/`.
- Path rule: `Sound/Voice/<plugin that defines the INFO>/GooBelt_NicoleVoice/<quest, 10 characters>_<topic, up to 16
  characters>_<INFO id, 8 hex digits>_<response number>.fuz`. The folder is the defining plugin, not the one that overrides.
- One mood per speech, as for her own lines: all responses of one INFO share a mood, and INFOs chained without player input
  (`InvisibleContinue`) share one. Identical text and mood is recorded once and copied.
- Lines written for other characters (a housecarl's "Thane" lines, Thelia's lines) are excluded.
- A recording that fails the pitch/speaker guards on every attempt is not shipped (that line stays unvoiced); `check` lists
  them as warnings.

## Nicole's backstory

Nicole was a field researcher attached to the College of Winterhold, studying how the black goo
found in Nordic ruins reacts to enchanted metals and restraint fittings. Her close friend and
colleague **Amelia** accompanied her to Yngol Barrow. The expedition ended badly: a containment
vessel failed, both women were restrained by the goo, and Amelia was killed so Nicole could
escape. Nicole has lived with the guilt and a stubborn need to understand what happened ever
since.

The farmhouse is part laboratory, part forge, part apology. Nicole's journal records failed alloys,
the corrosive behavior of raw goo, and the breakthrough: worked into steel while still warm, the
goo softens the metal just enough to make a skin-tight seal without losing its strength. She is
short with visitors, precise about materials, and uncomfortable being thanked. She keeps a
smelter, forge, and enchanting table because she refuses to depend on a city she no longer
trusts.

When the player first arrives she is away gathering concentrated goo and black soul gems. She
returns after the player has equipped the crafted belt, which is when she realizes the player is
wearing her unfinished work. She tests the belt on the player because she cannot bear to test it
on herself yet. She will sell the Soul Key because she needs the Black Soul Gem for her own
research, not because she is generous.

## The farmhouse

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
  `GooBelt_JournalRef` and `GooBelt_NicoleRef` persistent, and keep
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
  scene records plus three code-visible stubs (`GooBelt_Nicole`, `GooBelt_Journal`,
  and `GooBelt_NicoleHouseFaction`). The build copies the world/cell/ref/new records
  generically, copies the source NPC for appearance/template ownership, skips the source journal
  and faction stubs, applies Nicole's gameplay fields, and injects the code-owned scripts and
  quest bindings.
