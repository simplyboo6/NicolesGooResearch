# Abadon Master

A text-only, player-only contract mode for the slotless Goo Vibrating Implant
([implant](implant.md)). The Abadon Master does not add a quest or a recipe: the
contract is entered from the implant's Special menu. It can summon an optional
belt with built-in invisible plugs, sets tasks and denial sessions, locks worn
Warded pieces in place, and rewards the player when it deactivates.

**Status:** implemented in 0.3.183. Play-test tracking lives in `PLAN.md`.

## Entry and contract options

The implant's Special menu gains an **Abadon Master** button (index 6; `(Back)`
moves to index 7, since the implant has no Remove entry). With no active contract it opens a short, text-only option
flow; nothing is locked until the final confirmation.

1. **Early release** — "Allow early release" or "No early release".
   - Allowed: the player can end the contract at any time from the implant's AB
     status entry (or the MCM's early-release action).
   - Not allowed: only natural completion ends it in character. The MCM debug
     override remains available as a safety valve.
2. **Strictness** — Lenient, Standard, Strict or Merciless.
3. **Confinement** — None, Fence, Hold or Cell. Hold and Cell are validated at
   selection; an unavailable choice shows a notice and repeats the step.
4. **The Master's belt** — "Wear the belt" or "No belt".
5. **Confirm** — a dynamic summary (`Debug.MessageBox`) of the choices, then a
   confirmation MESG with Seal / Back / Cancel.

All choices are stored with the contract, survive saves, and are shown in the
MCM. They cannot be changed while the contract is active.

### Early release while the Master's belt is worn

The belt is a chastity belt, so it normally hides the implant's Special menu.
When an AB contract is active **and** early release was allowed, the belt seal
is relaxed only enough to show the AB status entry: the menu contains the
"Abadon Master" entry and `(Back)`, and nothing else. Selecting it shows
`GooBelt_AbadonStatusMsg` with "End contract (early release)" and `(Back)`.
When early release was not allowed, the normal belt seal applies and the entry
is unavailable until the contract ends.

## Strictness

Strictness sets the schedule, sentence range and penalties. The Master picks
the implant's vibration strength randomly and hides the implant's Set strength
entry while the contract runs; strength is therefore not player-controlled
during the contract.

| Strictness | Sentence roll (days) | Directive interval | Success Favor | Demerit days | Failure effect |
| --- | --- | --- | --- | --- | --- |
| Lenient | 1–4 | 5–8 min | 6 | 0.10 | 1 shock |
| Standard | 1–7 | 3–6 min | 5 | 0.25 | 1 shock |
| Strict | 2–9 | 2–4 min | 4 | 0.50 | 1 shock + 1 inflation |
| Merciless | 3–10 | 1–2 min | 3 | 1.00 | 2 shocks + inflation |

- `MaxSentenceDays = 30`; demerits and confinement can extend the sentence past
  its roll up to the cap.
- Earned-release cadence: Lenient 2, Standard 3, Strict 4, Merciless 5
  successful directives per release credit (see Denial below).
- Warded one-time bonuses are fixed (`+8` per piece, `+10` full set), so gear
  is equally valuable at every strictness.

## Sentence, Favor and time

- A contract starts with a hidden sentence rolled from the strictness range.
  It is measured in **game days of active service**; status shows `~N days`.
- Time is served only on counted service ticks:
  - not in a menu (`Utility.IsInMenuMode()`);
  - not sleeping (`Actor.GetSleepState() == 0`; the values are a play-test item);
  - `Is3DLoaded()`, not dead, and not in a UD minigame;
  - the real-time delta is at most 10 s and the game-time delta at most
    0.01 day, so load screens, fast travel, waiting and script stalls are not
    counted.
- The sentence clock continues in dungeons and combat; only tasks and denial
  pause there (see Safety).
- `ServedDays` accumulates every counted service day, including time served on
  demerit and confinement extensions. It drives the deactivation reward.
- Favor is the single economy: `50 Favor = 1 game day` removed automatically.
  Directive successes, the Warded first-wear bonuses and a full Warded set add
  Favor; a demerit adds its sentence days.
- The exact remaining days and Favor are shown in the MCM; the implant header
  and notifications show approximations.

## Confinement

Area confinement, enforced by state checks. There is no teleport and no forced
movement.

| Level | Allowed area | Availability |
| --- | --- | --- |
| None | anywhere | always |
| Fence | within ~3000 units of the contract start | always |
| Hold | the current hold/location hierarchy | `GetCurrentLocation()` is not `None` |
| Cell | the interior cell where the contract started | start cell is interior (`Cell.IsInterior()`) |

- Checks use stored start X/Y/Z and `Math.Sqrt` (Fence),
  `GetCurrentLocation().HasCommonParent(startLocation)` (Hold; reasoned,
  unverified in game), or `GetParentCell()` (Cell).
- Leaving: one warning, then a grace period, then a repeated discipline event
  and sentence extension every interval until the player returns. The counter
  resets on return.
- Defaults by strictness:

| Strictness | Grace | Extension | Discipline |
| --- | --- | --- | --- |
| Lenient | 60 s | +0.05 day / 30 s | none |
| Standard | 30 s | +0.10 day / 20 s | 1 shock per interval |
| Strict | 15 s | +0.25 day / 10 s | shock |
| Merciless | 10 s | +0.50 day / 10 s | shock + inflation |

- The temporary **Confine** task remains available at every confinement level.

## Safety gate

The Master is deliberately cautious about danger:

- No directive, Pet task or denial session starts while the player is in
  combat, in a `LocTypeDungeon` location, or in a known hostile-lair location
  (`LocTypeFalmerHive`, `LocTypeWarlockLair`, `LocTypeVampireLair`).
- An active directive pauses while any of those is true: no progress, no
  deadline expiry, no failure. It resumes when the player is safe.
- A denial session's physical tease stops in danger and resumes only when safe.
- The sentence clock is not paused by this gate; only task/denial activity is.
- If the current location is `None` (wilderness), directives are allowed unless
  the player is in combat, but Pet is not.

Location keywords added to `Data/GameForms.cs`:

| Keyword | FormID | Use |
| --- | --- | --- |
| `LocTypeDungeon` | `0x000130DB` | never start tasks here |
| `LocTypeCity` | `0x00013168` | safe Pet location |
| `LocTypeTown` | `0x00013166` | safe Pet location |
| `LocTypeInn` | `0x0001CB87` | safe Pet location |
| `LocTypeDwelling` | `0x000130DC` | homes and farms; safe Pet location |
| `LocTypeHouse` | `0x0001CB85` | safe Pet location |
| `LocTypePlayerHouse` | `0x000FC1A3` | safe Pet location |

The three hostile-lair keywords are already declared in `GameForms`.

## Directives

One directive at a time, chosen on a strictness-scaled countdown. No directive
starts in danger; an active one pauses there. There is no Edge directive.

| Task | State check | Hold / target | Notes |
| --- | --- | --- | --- |
| Stillness | position delta under ~40 units and not sprinting | 20 s | |
| Kneel | `IsSneaking()` | 15 s | |
| Composure | `!IsSprinting()` | 60 s | |
| Confine | `GetParentCell()` equals the recorded cell | 90 s | offered only in an interior |
| Attention | after the call, remain still within a 30 s window | 10 s | reactive stillness, no button |
| Pet | reach the placed mark within 180 s | within ~150 units of the mark | see below |

Success grants the strictness Favor value and a short tease pulse (the belt's
built-in plugs, or the implant when no belt is worn).
Failure adds a demerit, its sentence extension, and the strictness discipline
effect. No task deals health damage.

### Pet

Pet is offered only when it can be set up safely:

- The shared safety gate passes.
- The current location has at least one safe social keyword: `LocTypeCity`,
  `LocTypeTown`, `LocTypeInn`, `LocTypeDwelling` (homes and farms),
  `LocTypeHouse` or `LocTypePlayerHouse`.
- A visible mark can be placed in the same cell, 800–1500 units from the
  player, with `Actor.HasLOS` after up to ~8 position attempts. If no valid
  point is found, Pet is skipped and another task is chosen.

**The suit.** The Master locks a temporary Abadon Master's Pet Suit on the
player. It is a deep copy of DD Expansion's Black Leather Pet Suit
(`zadx_PetSuit_Black_Inventory` `0x04ACE8` / `_Rendered` `0x04ACE9`, ARMA
`0x04A780`), with new FormKeys/EditorIDs, an Abadon Master name/description,
`GooBelt_EquipScript` on the inventory record and
`GooBelt_AbadonPetSuitRenderScript` on the rendered record. The copy preserves
the standard petsuit's existing slow effect and Armature/model/keywords; **no
additional speed effect or SpeedMult MGEF/SPEL is added.** Verify whether the
standard slowdown is an enchantment or script-applied and preserve that path
exactly.

The suit is unremovable: `NoLocks=true`, `DestroyOnRemove=true`,
`ObeysWardedLockout=false`, and the script overrides `unlockRestrain`,
`LockMinigameAllowed` and the menu so every key, lockpick, repair and UD-menu
removal is refused. Only the Master's authorized scripted removal takes it off.

**The mark.** A new visible Activator using a simple vanilla glow/goo mesh (no
new art), placed in the same cell. The mark is removed on success, failure,
safety abort and contract end.

**Success.** Reach the mark within 180 s with the standard petsuit slowdown
still in effect. Remove the suit and mark; grant `+8 Favor`; count a directive
success for release credits.

**Ordinary failure** (timeout, leaving the safe cell, mark lost): add a demerit,
apply the discipline effect, and leave the suit on for the MCM's Pet failure
linger (default 3 minutes; 0 removes it immediately). The linger is real time and pauses in menus/sleep. During it the
suit remains unremovable, the Master issues no new directives or denial
sessions, and the suit is scripted-removed at expiry. The linger is persisted
and resumes after a load. The duration is the MCM value
`GooBelt_Config_AbadonPetLingerMinutes` (StorageUtil, default 3).

**Safety abort** (combat, a dungeon/hostile location, or death): remove the suit, mark and linger immediately, with no demerit.
If the suit is force-removed during the task, the **Pet task only** fails; the contract continues and the no-demerit path removes the mark and clears the directive without awarding Favor. Leaving the safe cell/location or losing the mark is an ordinary failure, not a safety abort.

The suit can coexist with the Master's belt and worn Warded pieces unless a real
body-slot conflict exists; if a conflicting suit/heavy bondage is already worn,
Pet is skipped.

## Teasing, denial and earned orgasms

- Between tasks, the Master may start a denial session (randomly every
  ~4–8 minutes of safe active play, or after a task). It sets its own
  `eOfPreventOrgasm` bit, uses the belt's built-in plugs or the implant's
  vibration, brings the player near the edge, and stops without release.
  Inflation is used as an additional tease.
- The prevent-orgasm bit is re-asserted each tick and on load, cleared on
  deactivation, and cleared only if the Master set it.
- **Earned releases:** each successful directive counts toward a release credit
  (2/3/4/5 successes by strictness). The Master may hold credits. At a denial
  peak with a credit available, it may clear the prevent flag and run the
  vaginal plug/implant at high intensity for ~20 seconds; an orgasm consumes the
  credit, otherwise the credit remains. The Master then re-arms denial.
- The MCM shows release credits and the denial state. No health damage or tears.

## The Master's belt and built-in plugs

The belt is optional (contract option "Wear the belt"). When chosen it is the
only summoned AB device: a belt pair with the Warded belt's model and texture
(source `BeltLatexBlackInventory`, `FormIds.WardedBeltTextureSet`,
`FormIds.WardedBeltArmature`), slot 49 and the DD belt/plug/piercing blocking
keywords: `zad_DeviousBelt`, `zad_DeviousPlugAnal`, `zad_DeviousPlugVaginal`,
`zad_DeviousPiercingsVaginal`, `zad_Lockable`, `zad_QuestItem`,
`Ud_UnforgivingDevice`. It is **not** Warded: no charm, no lockout, no Warded
menu, `ObeysWardedLockout=false`. Its flavor text says the wearer is plugged.

### Built-in invisible plugs

The belt has built-in vaginal and anal plugs with **no plug armor records, no
ARMAs and no models**. They are part of the belt script and appear only in the
UD widget, using UD's own mechanism:

- `dd-plug-vaginal` and `dd-plug-anal` are the registered device icons
  (`UD_WidgetControl.psc:497-502`). The belt shows both while worn.
- Vibration uses the same status-effect calls as UD's vibrator base
  (`UD_CustomVibratorBase_RenderScript.psc:1025-1036, 1204-1205`):
  `StatusEffect_SetVisible`, `StatusEffect_SetMagnitude(slot, strength)` and
  `StatusEffect_SetBlink(slot, strength > 0)`, where `slot` is the matching
  `dd-plug-vaginal`/`dd-plug-anal` icon. The active color and blink are UD's own.
- Inflation uses `dd-plug-vag-inflation` / `dd-plug-anal-inflation` with
  `StatusEffect_SetVisible` and `StatusEffect_SetMagnitude(slot, level * 20)`,
  matching UD's inflatable plug (`UD_CustomInflatablePlug_RenderScript.psc:302,
  359, 401, 618-629`). The colors follow UD's magnitude scale; no custom UI.

The Master script alone calls the plug functions: `SetPlugVibration`,
`SetPlugInflation`, `PlugShock` and `StopPlugEffects`. Nothing runs
autonomously.

- **Vibration:** the implant's selected strength through UD's own rate formulas
  and matching DD sound.
- **Inflation:** reuse UD's inflation mechanics rather than inventing a new
  effect. At level 1–5, add `+0.25` orgasm rate and `+0.25` arousal rate per
  level on the movement key (mAdd), then a timed change of `13.5 × level`
  orgasm rate and `6.0 × level` arousal rate for the vaginal plug, or
  `7.5 × level` / `3.0 × level` for the anal plug, with the matching ero zones.
  Update `libs.zadInflatablePlugStateVaginal`/`Anal` and
  `libs.SendInflationEvent`, as UD's inflatable plug does
  (`UD_CustomInflatablePlug_RenderScript.psc:350-420`). The built-in plugs use
  fixed keys and are removed on deflate, deactivation and load cleanup.
- **Shock:** DD's `shockeffect` plus a fixed-key timed negative arousal/orgasm
  change. No health damage.

### Summoning, removal and conflicts

- With the belt option: refuse if any belt is worn (including the Warded belt),
  any anal/vaginal plug or vaginal piercing is worn, the player is in combat,
  or the implant is not worn. A belt left over from a completed contract must
  be removed through the MCM first; sealing a new contract is refused until it
  is. Remove a belt this start fitted, then fit the belt through
  `GooBelt_Utils.FitDeviceAndWait`/`RemoveDeviceWithRetries`; abort and clean up
  on failure. Starting again does not clear `Completed` until the new contract
  actually seals, and cancelling does not remove a pre-existing completed belt.
- The belt is non-removable while the contract is active. It uses `NoLocks=true`
  (the AB guard is its only lock).
- After deactivation it is **keyless and destroyed on removal**: the MCM's
  Abadon Master page offers "Remove the Master's belt", which authorizes the
  scripted removal without a Soul Key; `DestroyOnRemove=true` destroys it. No
  Soul Key is granted.
- With "No belt": no belt, no built-in plugs and no plug widgets. The Master
  uses the implant's own vibration/shock for tasks and denial. The Warded belt
  may be worn later (see below).

## Warded set integration

- While an AB contract is active, all five Warded pieces are held: key,
  lockpick, repair and UD-menu removal are refused until the contract ends
  (scripted and UD-debug removals keep their existing exemptions). The Warded
  lockout, charm and put-back rules are otherwise unchanged.
- First wear of a Warded piece during the contract grants `+8 Favor` once (the
  five slots: belt, bra, collar, arm cuffs, leg cuffs).
- **Full set:** all five Warded pieces, **or** the Master's belt plus the four
  non-belt Warded pieces. The Master's belt counts as the belt slot for both
  its piece bonus and the `+10` full-set bonus. A slot's bonus is never
  double-granted.
- With "No belt", adding the Warded belt later credits its piece bonus and
  completes the set. With the Master's belt, the Warded belt cannot be worn but
  the Master's belt already supplies the belt slot.
- No per-minute credit and no refund if a Warded piece is later removed by a
  quest or debug path.

## Completion, deactivation and reward

- The contract completes when `RemainingDays <= 0`.
- `Complete()` (or an allowed early release) sets the contract inactive, stops
  all AB effects, clears the Master's prevent-orgasm bit, sets the implant back
  to Off, removes any Pet suit/mark/linger, and notifies the player. The Warded
  and AB removal holds lift; the Master's belt becomes keyless and removable.
- **Reward**, automatic on natural completion and on an allowed early release
  (never on the MCM debug override or an abort):
  - based on `ServedDays`, with `Mult` 0.8 / 1.0 / 1.25 / 1.5 by strictness;
  - `AfterglowSeconds = Clamp(10 + 5 × ServedDays × Mult, 10, 60)`;
  - arousal rate `(5 + 2 × ServedDays) × Mult`; orgasm rate
    `(10 + 4 × ServedDays) × Mult`;
  - one `OrgasmSystem.ForceOrgasm(wearer)` followed by a fixed-key timed
    afterglow;
  - clear the Master's prevent/effects first; defer if the player is dead or
    in a menu, then retry on the next tick or load so it still pays exactly
    once;
  - no reward if `ServedDays < 0.1`.
- The reward does not depend on removing the belt or any other device. The
  belt, if worn, is still on when the reward fires; the player removes it
  afterward.

## MCM

The MCM infrastructure is in [mcm](../mcm.md). Add an **Abadon Master** page:

| Option | Default | Range / behavior |
| --- | --- | --- |
| Pet failure linger | 3 minutes | 0–10, step 0.5, `GooBelt_Config_AbadonPetLingerMinutes` |
| Release contract (early) | — | shown while active only when early release was allowed; scaled reward |
| Remove Master's belt | — | shown when the contract is completed and the belt is worn; keyless scripted removal, destroys the belt |
| End contract (debug) | — | shown while active only; ends without reward; cleans up Pet |
| Complete contract (debug) | — | shown while active only; sets the sentence to 0 and runs the normal completion/reward |
| Status | — | active/completed, exact remaining days, Favor, demerits, strictness, confinement, belt choice, early release, Warded credits, release credits, Pet linger, denial state |

The page is added to the existing MCM quest and config script; it calls the
controller's public API. It must not grant the reward for the debug end.

## Persistence

Contract state lives in `StorageUtil` on the player under `GooBelt.Abadon.*`:
`Active`, `Completed`, `Starting`, `StartFittedBelt`, `RemainingDays`,
`ServedDays`, `Favor`, `Demerits`, `Strictness`, `Confinement`, `EarlyRelease`,
`BeltOption`, `Directive`, `DirectiveProgress`, `DirectiveDeadline`,
`DirectiveCell`, `DirectiveX/Y/Z`, `NextIn`, `NextDenial`, `LastTickReal`,
`LastTickGame`, `WardedMask`, `WardedSetGranted`, `PreventOwned`,
`ReleaseCredits`, `ReleaseProgress`, `ReleaseActive`, `ReleaseOrgasmStart`,
`DenialActive`, `DenialRemaining`, `ReleaseRemaining`, `TeaseRemaining`,
`PetSuit`, `PetMark`, `PetCell`, `PetRemaining`, `PetLingerRemaining`,
`ConfinementGrace`, `ConfinementNext`, `ConfineWarned`, `StartX/Y/Z`,
`StartLocation`, `StartCell`, `RewardPending`.

The state uses no script-level arrays (the repo's save gotcha). The denial,
release and tease timers are remaining-duration floats, not absolute
real-time deadlines, because real time restarts each session. On load, reset the
tick stamps, stop any running tease, drop the release state, re-assert denial
prevention if a denial was active, resume the Pet linger, validate the Pet mark's stored cell, clean an interrupted start, and leave a completed contract ready for
its keyless belt removal. A save made mid-start must clean up partial devices.

## Compatibility

- Player only; no NPC contracts.
- The Master's belt is a real DD belt, so DD/UD's hider and belt checks see it;
  its built-in plugs are not separate devices. The belt carries the plug
  keywords, so UD/DD count the wearer as plugged and DD's hider sees it as a
  belt; our Warded/Soul-Goo monitors do not treat it as a cover.
- The built-in plugs are invisible and do nothing without the Abadon Master
  script. They are not UD plug/vibrator/inflatable scripts and never run
  inflation, vibration or modifiers on their own.
- The Soul-Goo monitor exempts devices carrying `GooBelt_DeviceKeyword`; the
  Master's belt and pet suit carry it. The Warded monitor's cover list does not
  include the Master's belt, so it does not put anything back for it.
- The standard petsuit's slow effect is preserved and not duplicated.
- Other mods' belts/plugs/piercings are never removed or modified; the belt
  option refuses instead of overwriting them.
- No health damage, no tears, no bundled DD/UD assets.

## Records, scripts and verification

Planned records (named fields in `Data/FormIds.cs`; the MCM now uses
`0xAF7`–`0xAF9`, so the next free ID is `0xAFA`; the values below are a
proposed block, not a range):

| Record | Purpose |
| --- | --- |
| `AbadonBeltInventory` / `AbadonBeltRendered` | the optional belt (Warded assets, `GooBelt_AbadonBeltRenderScript`) |
| `AbadonMasterQuest` | start-game-enabled controller quest, Type None, no stages/objectives |
| `AbadonTermsMsg`, `AbadonStrictnessMsg`, `AbadonConfinementMsg`, `AbadonBeltChoiceMsg`, `AbadonConfirmMsg` | contract option MESGs |
| `AbadonStatusMsg` | early-release status entry |
| `AbadonPetSuitInventory` / `AbadonPetSuitRendered` | deep copy of the standard Black Leather Pet Suit |
| `AbadonPetMark` | visible Activator for the Pet destination |

No new armor addons, keywords, textures, spells or magic effects. The belt
reuses the Warded ARMA/texture; the pet suit links DD Expansion's ARMA and
preserves its existing enchantment/slow effect.

Expected verifier counts after the feature: **174 armors** (170 + two pairs),
**15 armor addons**, **4 keywords**, **20 messages** (14 + six AB MESGs),
**17 quests** (16 + the controller; the MCM already counted), **14 globals**
(unchanged; the linger setting is a per-save MCM value), 7 textures and 34
constructible objects.

Scripts:

- `GooBelt_AbadonMasterScript.psc` — contract, options, strictness,
  confinement, tasks, denial/release credits, Pet, reward, StorageUtil state.
- `GooBelt_AbadonBeltRenderScript.psc` — belt removal guard, built-in plug
  vibration/inflation/shock and UD widget calls; no autonomous effects.
- `GooBelt_AbadonPetSuitRenderScript.psc` — unremovable temp suit and its
  standard slow path.
- `GooBelt_DeviceRenderScript.psc` — the Warded removal hold while AB is active.
- `GooBelt_ImplantRenderScript.psc` — AB mode entry/status, early-release
  carve-out, tick delegation and exit.
- `GooBelt_Utils.psc` — `AbadonMaster()` lookup and shared keys.
- `GooBelt_InitScript.psc` — console test entries, if wanted.
- `GooBelt_MCMConfigScript.psc` — the AB MCM page.

Verifier work: a new `AbadonMasterVerifier` (records, MESGs/buttons, belt,
pet suit/mark, safety gate, Fence/confinement, strictness, StorageUtil keys,
denial/release credits, reward, no health damage); `ImplantVerifier` (AB entry,
early-release carve-out, mode/exit); `McmVerifier` (AB page); `EspVerifier`
counts; `WardedMenuVerifier`/`NicoleMarriageVerifier.Controls` message counts;
`SuitDevicesVerifier` no-UD_LockList list gains the Master's belt and the pet
suit (both use `NoLocks=true`); `BondageVerifier` (47) and
`WardedLockoutVerifier` (57) stay unchanged.

## Open in-game checks

- The options flow, Back/Cancel, and the confirmed choices surviving a save.
- Early release from the implant while belted; reward scaled by days served;
  debug end with no reward.
- Strictness ranges, directive intervals, demerits and failure effects.
- Confinement warnings/grace/extensions for None/Fence/Hold/Cell; no teleport.
- No directive/denial starts in a dungeon, hostile lair or combat; an active
  task pauses and resumes safely.
- Pet only in the safe locations; mark placement/LOS; standard petsuit slowdown
  (and no duplicate); success, timeout, cell change, safety abort, force
  removal, 3-minute linger and the MCM value; save/reload during Pet and linger.
- Built-in plug widget: both icons, UD vibration color/blink, inflation colors
  and magnitudes, shock; no models; no autonomous effects.
- Inflation/release-credit/denial cycle and the Master holding credits.
- Warded hold, first-wear bonuses, full set with the Master's belt, Warded belt
  added later.
- Reward automatic on completion/early release, scaled; no reward on debug or
  abort.
- Keyless destruction of the Master's belt after deactivation.
- The MCM page and `GooBelt_Config_AbadonPetLingerMinutes`.

## Open verification items

- Confirm whether the standard Black Leather Pet Suit slowdown is an
  enchantment on the inventory/rendered record or script-applied, and preserve
  that exact path without adding a second effect.
- Confirm UD's vibrator icon color/blink and inflation magnitude colors in
  game; the implementation must use the UD status-effect API, not custom UI.
- Confirm the `Location.HasCommonParent` behaviour for the Hold confinement and
  the safe-location keyword set.
- The `AbadonMasterQuest`/record FormIDs must be assigned after the MCM block
  (`0xAF7`–`0xAF9`) and must not collide with another batch.
