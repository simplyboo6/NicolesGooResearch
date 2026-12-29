# Autonomous Master

A text-only, player-only contract mode for the slotless Goo Vibrating Implant
([implant](implant.md)). The Autonomous Master does not add a quest or a recipe: the
contract is entered from the implant's Special menu. It summons a mandatory
Steel belt, vaginal/anal plugs and a genital piercing, sets tasks and denial sessions, holds its own Steel set in place, and pays the player gold when it deactivates.

**Status:** implemented in 0.3.183; review fixes through 0.3.188; plugs and piercings driven by UD's own vibrator scripts in 0.3.189. Play-test tracking lives in `PLAN.md`.

## Entry and contract options

The implant's Special menu gains an **Autonomous Master** button (index 6; `(Back)`
moves to index 7, since the implant has no Remove entry). With no active contract it opens a short, text-only option
flow; nothing is locked until the final confirmation.

1. **Early release** — "Allow early release" or "No early release".
   - Allowed: the player can end the contract at any time from the implant's AM
     status entry (or the MCM's early-release action).
   - Not allowed: only natural completion ends it in character. The MCM debug
     override remains available as a safety valve.
2. **Strictness** — Lenient, Standard, Strict or Merciless.
3. **Confinement** — Anywhere, Fence, Hold or Cell. Hold and Cell are validated at
   selection; an unavailable choice shows a notice and repeats the step.
4. **Confirm** — a dynamic summary (`Debug.MessageBox`) of the choices, then a
   confirmation MESG with Seal / Back / Cancel.

The Autonomous Master's Steel belt, vaginal/anal plugs and genital piercing are mandatory and fitted before the contract
seals. There is no No-belt choice. If Seal is clicked while the implant is missing, a blocking belt/plug/piercing is worn,
gear removal is pending or the player is in combat, a blocking `Debug.MessageBox` reports the reason and the whole contract
flow exits; no contract state changes and the terms/confinement menus do not reopen.

All choices are stored with the contract, survive saves, and are shown in the
MCM. They cannot be changed while the contract is active.

### The Autonomous Master entry while the belt is worn

A worn belt still seals the implant's modes, strength and removal controls, but the Autonomous Master entry is always
available, belt or not. With no contract it starts the contract flow: the Master's own belt (left from a past contract) is
kept and the contract starts; any other chastity belt (Goo-Steel, Warded, another DD belt) makes the Master refuse before the
terms with "Take off your chastity belt first; the Autonomous Master fits its own." While a contract is active it opens the
status/gear menu; Back returns to the implant Special menu. Early release is offered only when the contract allows it.

## Strictness

Strictness sets the schedule, sentence range and penalties. The Master picks
the implant's vibration strength randomly and hides the implant's Set strength
entry while the contract runs; strength is therefore not player-controlled
during the contract.

| Strictness | Sentence roll (days) | Directive interval | Success Favor | Failure Favor | Failure effect |
| --- | --- | --- | --- | --- | --- |
| Lenient | 1–4 | 5–8 min | 6 | -5 | 1 shock |
| Standard | 1–7 | 3–6 min | 5 | -12.5 | 1 shock |
| Strict | 2–9 | 2–4 min | 4 | -25 | 1 shock + 1 inflation |
| Merciless | 3–10 | 1–2 min | 3 | -50 | 2 shocks + inflation |

- Each punishment shock (the Failure effect column; directive, Pet and confinement discipline only) also damages 15% of the
  player's maximum Health, but never takes Health below 10% of the maximum, so a punishment cannot kill; nothing is damaged
  while the player is dead or bleeding out. Denial and auto-shocks do no health damage.
- Failure Favor is `FavorPerDay` (50) times 0.10 / 0.25 / 0.50 / 1.00 days, the worth the old sentence extension had; a failure
  no longer extends the sentence. Favor may go below 0.
- `MaxSentenceDays = 30`; confinement extensions can extend the sentence past
  its roll up to the cap.
- Earned-release cadence: Lenient 2, Standard 3, Strict 4, Merciless 5
  successful directives per release credit (see Denial below).
- Steel-set Favor is fixed by piece and full-set bonus, so gear is equally valuable at every strictness.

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
  confinement extensions and days bought with Favor. It drives the gold
  completion reward.
- Favor is the single economy and exists only inside a contract: it starts at 0 and is reset again when the contract ends.
  Directive successes, kept-gear Favor and gear purchases add Favor; a directive or Pet failure takes its Failure Favor, and the balance may go negative (new Favor adds on top, and while it is below a price both purchases are refused). Nothing converts Favor
  automatically; the player spends it from the status menu's **Spend Favor** (`GooBelt_AutonomousSpendMsg`, loops until Back):
  - **Remove a day (50 Favor):** subtracts one day from the remaining sentence (clamped at 0; the normal tick then completes
    the contract) and credits the removed time to `ServedDays`, so a Favor-bought day counts toward the gold reward. Refused
    with a notification below 50 Favor.
  - **Allow an orgasm (25 Favor):** refused without a charge while a release is already active or when nothing is
    preventing the orgasm. An active denial is ended first without the random credit release, then a release starts. A paid
    release (`ReleasePaid`) never consumes a release credit, so the credit count is unchanged.
- The status menu (`GooBelt_AutonomousStatusMsg` / `StatusBackMsg`) shows `Remaining: %.1f days` and `Favor` (rounded to the nearest whole number, halves away from zero, so negatives show their sign)
  and offers End contract (early release, only when allowed), Spend Favor, Manage the Master's gear and Back. A Message box closes on every click, so "staying open" means the menu is shown again at once after each choice: the status menu (with fresh Remaining, and Favor), Spend Favor and the gear menu all re-show until Back, and Back goes up one level (gear menu to status menu to the implant Special menu). Only End contract closes the whole chain. The MCM
  status text shows the same figures; the implant header and notifications show approximations.

## Confinement

Area confinement, enforced by state checks. There is no teleport and no forced
movement.

| Level | Allowed area | Availability |
| --- | --- | --- |
| Anywhere | anywhere | always |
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
| Composure | `!IsSprinting()` | 60 s | Fails at once on the sprint: the controller listens for the player's `SprintStart` behavior event while Composure runs (registered with the directive and again in `OnLoadReset`; the event name is reasoned, unverified in game), and the tick fails it too when it sees a sprint. Stillness only resets its progress. |
| Confine | `GetParentCell()` equals the recorded cell | 90 s | offered only in an interior |
| Attention | after the call, remain still within a 30 s window | 10 s | reactive stillness, no button |
| Pet | reach the placed mark within 180 s | within ~150 units of the mark | see below |

Pet is announced only once it has really started (mark placed and suit fitted). If it is cancelled (a pre-start conflict, no visible mark, or a failed suit fit) nothing is shown, the reason goes to `Papyrus.0.log` and the next task is tried after 15 s. The MCM debug trigger is the exception: a pre-start Pet conflict is reported in a notification and the current task keeps running. Placement waits up to 1 s for each candidate mark's 3D. The timer starts after the instruction popup, so the player gets the full three minutes after dismissing it; Pet start and every success/abort path trace the elapsed and remaining time.

Every directive is announced by one popup, "The Autonomous Master: <instruction>" (Pet: "crawl to the mark within three minutes."); Pet shows no separate notification.

Success grants the strictness Favor value and a short tease pulse (the worn plugs and piercings).
Failure takes the strictness Failure Favor (no sentence extension) and applies the strictness discipline
effect; each discipline shock also costs 15% of max Health down to a 10% floor (see the strictness table).

### Pet

Pet is offered only when it can be set up safely:

- The shared safety gate passes.
- The current location has at least one safe social keyword: `LocTypeCity`,
  `LocTypeTown`, `LocTypeInn`, `LocTypeDwelling` (homes and farms),
  `LocTypeHouse` or `LocTypePlayerHouse`.
- A mark can be placed in the player's current safe location and cell, 2,400–4,000 units ahead
  in a 120° forward arc. There is no line-of-sight requirement: the mark only
  has to be reachable. With powerofthree's Papyrus Extender, the mark is snapped
  to the nearest navmesh so it sits on walkable ground; without PO3 the
  forward-arc point is used and the log traces that the mark was not snapped. A
  candidate whose cell, current safe location or snapped distance falls outside
  the reachable window (2,000–4,800 after the PO3 snap) is discarded with a trace naming
  the failed check (cell, location or reach). After 8 primary attempts in a location
  too small for the doubled range, Pet falls back to 4 attempts at 1,800–2,400
  (reachable 1,500–2,800) and then 4 at 1,200–1,800 (reachable 1,000–2,200) before
  skipping the task. Rejecting a location mismatch keeps the mark from landing
  outside a city/town boundary.

The pet suit's force-walk mode caps the player at DD NG's `Movement.afMaxSpeed`
(20 units/s by default; the same enchantment's `Movement.afMaxSpeedMult` also
truncates input to 0.15, 0.4 while sprinting). The mark range is doubled to
2,400–4,000 units; the 180 s timer is unchanged (a 1,500-unit run took about
21–30 s in the 0.3.220/0.3.221 play-tests), so the far end remains the hard target.

**The suit.** The Master locks a temporary Autonomous Master's Pet Suit on the
player. It is a deep copy of DD Expansion's Black Leather Pet Suit
(`zadx_PetSuit_Black_Inventory` `0x04ACE8` / `_Rendered` `0x04ACE9`, ARMA
`0x04A780`), with new FormKeys/EditorIDs, an Autonomous Master name/description,
`GooBelt_EquipScript` on the inventory record and
`GooBelt_AutonomousPetSuitRenderScript` on the rendered record. The copy preserves
the standard petsuit's existing slow effect and Armature/model/keywords; **no
additional speed effect or SpeedMult MGEF/SPEL is added.** The source slow
effect is the `zadx_EnchHobbleSkirt` enchantment; its `zadx_effForcedWalk` effect
carries DD NG's `zadNG_EffectWalk` keyword, so DD NG's movement manager caps the
player at `Movement.afMaxSpeed` (20 units/s by default) while the suit is worn.

The suit is unremovable: `NoLocks=true`, `DestroyOnRemove=true`,
`ObeysWardedLockout=false`, and the script overrides `unlockRestrain`,
`LockMinigameAllowed` and the menu so every key, lockpick, repair and UD-menu
removal is refused. Only the Master's authorized scripted removal takes it off.

**The mark.** A new visible Activator using the bright vanilla glow mesh
`Effects\FXGlowFillRoundXBrt.nif` (no new art), with explicit non-zero
`ObjectBounds` and placed at 2.5× scale so the engine does not cull it at range.
With PO3 the mark snaps to the nearest navmesh; it is not required to be in line
of sight. The controller quest also carries optional Reference alias 0
`PetMark` and objective 10 “Reach the mark” targeting that alias:
`ShowPetMarkObjective` force-fills the alias and displays the objective when
the suit is fitted, so the compass and map point at the mark around corners;
`RemoveMark` clears the alias/objective, and `RefreshPetMarkObjective` restores
it after a reload mid-Pet. The mark's X/Y/Z coordinates are stored with
`PetMark`; success is measured from those coordinates rather than only from
`GetDistance(mark)`, so a disabled or unloaded reference cannot report zero and
end the task early. The mark and its compass objective are removed on success,
failure, safety abort and contract end.

**Success.** Reach the mark within 180 s with the standard petsuit slowdown
still in effect. Remove the suit and mark; grant `+8 Favor`; count a directive
success for release credits.

**Ordinary failure** (timeout, leaving the safe cell/location, mark lost): take the Failure Favor,
apply the discipline effect, and leave the suit on for the MCM's Pet failure
linger (default 3 minutes; 0 removes it immediately). The linger is real time and pauses in menus/sleep. During it the
suit remains unremovable, the Master issues no new directives or denial
sessions, and the suit is scripted-removed at expiry. The linger is persisted
and resumes after a load. The duration is the MCM value
`GooBelt_Config_AutonomousPetLingerMinutes` (StorageUtil, default 3). Pet suit removal uses the direct force path
`GooBelt_Utils.ForceRemoveOwnedDevice` (UD's authorized unlock does not remove this
quest-item suit): it strips the UD entry and the rendered/inventory copies, makes a
second pass after `RemoveSettleSeconds` if DD re-added the inventory item, and leaves
the mark/objective to clear with the release. `PetLingerRemaining` is only cleared
after removal is confirmed, and a failed attempt retries on the next tick. If the
suit is left without an active Pet task or linger (a failed cleanup or an older
save), the one-second ticker force-removes the orphan.

**Safety abort** (combat, a dungeon/hostile location, or death): remove the suit, mark and linger immediately, with no Favor penalty.
If the suit is force-removed during the task, the **Pet task only** fails; the contract continues and the no-penalty path removes the mark and clears the directive without awarding Favor. Leaving the safe cell/location or losing the mark is an ordinary failure, not a safety abort.

The suit occupies the chest slot (46), so the rest of the Autonomous Master's set and any body suit or catsuit (body/forearm/calf slots) coexist with it. Pet is skipped only when heavy bondage or another pet suit is worn, or when the pet suit's own chest slot is already occupied.

## Teasing, denial and earned orgasms

- Between tasks, the Master may start a denial session (randomly every
  ~4–8 minutes of safe active play, or after a task). It sets its own
  `eOfPreventOrgasm` bit, vibrates the worn plugs and piercings (or the implant, when none is worn),
  brings the player near the edge, and stops without release. Plug inflation is used as an additional tease.
- The prevent-orgasm bit is re-asserted each tick and on load, cleared on
  deactivation, and cleared only if the Master set it.
- **Earned releases:** each successful directive counts toward a release credit
  (2/3/4/5 successes by strictness). The Master may hold credits. At a denial
  peak with a credit available, it may clear the prevent flag and run the
  vaginal plug/implant at high intensity for ~20 seconds; an orgasm consumes the
  credit, otherwise the credit remains. The Master then re-arms denial.
- The MCM shows release credits and the denial state. No health damage or tears.

## The Autonomous Master's gear

The contract's mandatory gear is the **Autonomous Master's Steel belt**, the **Autonomous Master's vaginal/anal plugs** and the
**Autonomous Master's genital piercing**. Optional gear is the **Autonomous Master's Steel bra**, **posture steel collar**, **arm
cuffs**, **leg cuffs** and the free **nipple piercings** added with the bra. Every player-facing name uses "Autonomous Master's
X" to distinguish these records from DD/UD's existing Autonomous devices.

The belt, bra, collar and cuffs are Autonomous Master's variants of the DD Steel set. Plugs use the DD Iron Plug models;
piercings use the DD piercing models. No DD art is copied or shipped.

- Optional gear costs 100 Septims once per contract unless it is already worn. A removed piece is destroyed.
- Nipple piercings are free with the bra and grant no Favor. Plugs and piercings grant no Favor.
- Gear Favor is capped per contract at `GearFavorCap() = 50 * min(0.5 * rolled sentence, 3 days)` (the rolled sentence is
  stored as `SentenceDays` at contract start). Each piece pays `cap * weight / 40`: bra 12, collar 6, arm cuffs 6, leg
  cuffs 6, full Steel set 10. The belt is mandatory and pays nothing. Full Steel set = belt, bra, collar, arm cuffs and
  leg cuffs, so wearing everything pays exactly the cap.
- Gear kept at contract start grants its Favor with the kept-devices popup (which reports the rounded total) and is not
  charged again.
- The gear menu (`GooBelt_AutonomousGearMsg`) is shown again immediately after each pick, until Back (button 4). Each of the
  four buttons has two ANDed conditions: its piece is not worn (`GetItemCount(rendered) == 0` on the player) and its pending
  global is 0 (`GetGlobalValue`, `GooBelt_Autonomous{Bra,Collar,ArmCuffs,LegCuffs}Pending`, 0.3.195). A pick validates
  synchronously (contract active, slot free, not worn, 100 Septims unless already paid; a refusal notifies and re-shows the menu),
  sets the pending global (the button disappears at once), shows the bra popup for the bra, queues the piece (StorageUtil int
  list) and wakes a background fitter (mod event `GooBelt_AutonomousFitGear`, `OnFitGearEvent`). The fitter fits one piece at a
  time (the shared fit-wait list is cleared per lock), then pays, fits the nipple piercings for the bra and awards Favor; it then
  clears the pending global (the worn check now hides the button). A failed fit clears the pending global and notifies "The
  Autonomous Master's <piece> would not settle." with nothing charged. The queue, busy flag and pending globals are cleared at
  contract start, at contract end and on every load (a load loses the in-flight thread; nothing is re-queued). When all four are
  worn or pending only Back remains and the menu is still shown until the player leaves it (no early exit). Fitting the bra shows its squeeze text ("The bra squeezes tightly around your chest. ...") as a blocking
  popup (`GooBelt_AutonomousBraFittedMsg`, one OK button, `Message.Show`), not a notification, so it cannot stack under a menu. Whether hidden buttons keep their `Show` index is reasoned, unverified in game.
- The nipple piercings are DD NG's Jeweled Rings (Nipples) (Soulgem) (`Devious Devices - Expansion.esm`: inventory
  `zadNG_RingsNsoulInventory` `0xA10076`, rendered `zadNG_ringsNSoul_scriptInstance` `0xA10077`, slot 51, addon
  `zadNG_RingsNSoulAA` `0xA10075`, slot 51, `devious\devices\ringsNSoul_1.nif`); the item name stays "Autonomous Master's
  Nipple Piercings". DD NG ships no new genital piercing mesh, so that one is unchanged.
- The Autonomous bra hides the nipple piercings because its rendered record links its own copy of DD's Steel bra addon
  `zad_braPaddedAA` (Assets `0x0012C7`, slot 56 only) with slot 51 added (`GooBelt_AutonomousBraAA`, `0x000B1C`): DD's Black
  Lustrous bra addon (Expansion `0x0012D3`, mesh `Devious\Devices\braPadded_1.nif`) claims slots 51 and 56, and an addon on
  slot 51 masks the piercing addon there. The bra ARMO keeps slot 56 only, as ARMO slots drive equip conflicts and would
  unequip the piercings.
- No Autonomous item, description or notification mentions goo; the set is steel (the verifier checks names and
  descriptions).
- The belt checks belt, both plug slots and the genital-piercing slot; the bra checks the bra and nipple-pair slot. Only
  foreign conflicts block fitting. The bra fitting shows its nipple-piercing popup.
- The Autonomous-specific equip filter lets our own belt/bra and their separate plugs/piercings coexist; foreign devices are
  still refused.
- While the contract is active the gear is held against UD/DD removal. After the contract ends nothing is auto-removed:
  the MCM offers an individual Remove action for each Autonomous Master's item, and removal destroys that item. With no
  contract active, clicking a worn piece's inventory item (belt, bra, collar, both cuffs, both piercings, both plugs) shows
  the same "Remove this item from the Autonomous Master's set?" confirmation (`GooBelt_McmRemoveAutonomousGearMsg`) and,
  on Remove, queues the same deferred destroy-removal as the MCM; Back opens UD's normal device menu. During a contract
  the item behaves as before (`GooBelt_AutonomousEquipScript.DeviceMenu`).
- The MCM's Remove actions (including the implant's) are debug options and also work during a contract (scripted removals pass the seal); removing the implant ends the contract on the Master's next tick. The Master
  re-fits a removed mandatory piece (belt, plugs, genital piercing) on its next retry while the contract runs.
- **Conjuring effect.** The Master's summoning plays GooBelt's conjuration pulse (`GooBelt_ConjureSpell`) around the
  player once per scripted action that adds a new piece: sealing a contract, buying optional gear (the bra and its
  free nipple piercings are one action), and starting a Pet. A contract start where the belt and all mandatory gear
  are already worn plays none, and the tick's mandatory-gear recovery re-fit plays none.
  `GooBelt_Utils.CastConjureEffect` resolves the spell at runtime and casts it with the player as both source and
  target.
- While the belt is worn the implant keeps prevent-orgasm asserted outside a granted release and auto-shocks high
  progress; there are no unauthorized-orgasm penalties.

## Completion, deactivation and reward

- The contract completes when `RemainingDays <= 0`.
- `Complete()` (or an allowed early release) sets the contract inactive, stops
  all AM effects, clears the Master's prevent-orgasm bit, sets the implant back
  to Off, removes any Pet suit/mark/linger, and notifies the player. The AM removal hold lifts; the Autonomous Master's belt becomes keyless and removable.
- **Reward**, automatic on natural completion, on an allowed early release and
  on the MCM debug Complete (never on the MCM debug End or an abort):
  - a gold purse based on the player's level and `ServedDays`, with `Mult`
    0.8 / 1.0 / 1.25 / 1.5 by strictness:
    `Round((75 + 15 × PlayerLevel + 100 × ServedDays) × Mult)`;
  - no orgasm and no afterglow is forced at any contract end; the Favor
    "Allow an orgasm" purchase remains the only way to buy a release;
  - clear the Master's prevent/effects first; defer if the player is dead or
    in a menu, then retry on the next tick or load so it still pays exactly
    once;
  - the gold form is read from the `Gold` VMAD property, with a `skyrim.esm`
    fallback for controller instances created before 0.3.200 (their saved script
    instance never picked the new property up);
  - no reward if `ServedDays < 0.1`.
- The reward does not depend on removing the belt or any other device. The
  belt, if worn, is still on when the reward fires; the player removes it
  afterward.

## MCM

The MCM infrastructure is in [mcm](../mcm.md). Add an **Autonomous Master** page:

| Option | Default | Range / behavior |
| --- | --- | --- |
| Pet failure linger | 3 minutes | 0–10, step 0.5, `GooBelt_Config_AutonomousPetLingerMinutes` |
| Release contract (early) | — | shown while active only when early release was allowed; scaled gold reward |
| Remove belt | — | under the Autonomous Master's Gear header; keyless scripted removal, destroys the belt; the other items have Remove steel bra, Remove posture collar, Remove arm cuffs, Remove leg cuffs, Remove genital piercing, Remove nipple piercings, Remove vaginal plug, Remove anal plug and Remove pet suit (force-removal fallback) |
| End contract (debug) | — | shown while active only; ends without reward; cleans up Pet |
| Complete contract (debug) | — | shown while active only; credits the unserved remainder to `ServedDays`, sets the sentence to 0 and runs the normal completion/gold reward |
| Task to trigger (debug) | — | shown while active only; Random, Stillness, Kneel, Composure, Confine, Attention, Pet, Denial session or Allow release |
| Cancel current task (debug) | — | shown while active only; cancels the current directive/Pet linger/denial/release without a penalty or credit spend |
| Status | — | active/completed, exact remaining days, Favor, strictness, confinement, early release, release credits, Pet linger, denial state |

The task triggers, End/Complete debug actions, gear/ring/implant removals and
implant/ring installs are queued, not run in the MCM thread: the controller/ticker
processes them after the MCM closes. Any clicked action immediately changes to
`In Progress` and is disabled; page resets derive `In Progress`, `Not worn`,
`Installed`, `Stopped`, `Trigger` or `Remove` from actual state, and the ticker
clears the pending request once done. The debug trigger shows `In Progress` only
while its queued action is pending and disabled; once no action is queued it
reads `Trigger` and remains clickable even while another event is active (Cancel
is enabled in that state). The controller processes
`GooBelt.Autonomous.DebugAction` from its one-second ticker after the MCM closes
and clears it on load. A triggered directive replaces the current one without a
penalty; directives and denial still refuse in danger and a debug Confine still
needs an interior cell, while a release is allowed and never consumes an earned
release credit.

The page is added to the existing MCM quest and config script; it calls the
controller's public API. It must not grant the reward for the debug end.

## Persistence

Contract state lives in `StorageUtil` on the player under `GooBelt.Autonomous.*`:
`Active`, `Completed`, `Starting`, `StartFittedBelt`, `RemainingDays`,
`ServedDays`, `Favor`, `Strictness`, `Confinement`, `EarlyRelease`,
`Directive`, `DirectiveProgress`, `DirectiveDeadline`,
`DirectiveCell`, `DirectiveX/Y/Z`, `NextIn`, `NextDenial`, `LastTickReal`,
`LastTickGame`, `PreventOwned`, `ShockCooldownRemaining`, `MandatoryGearRetryRemaining`,
`ReleaseCredits`, `ReleaseProgress`, `ReleaseActive`, `ReleaseOrgasmStart`,
`DenialActive`, `DenialRemaining`, `ReleaseRemaining`, `TeaseRemaining`,
`PetMark`, `PetCell`, `PetMarkX/Y/Z`, `PetStartedReal`, `PetRemaining`, `PetLingerRemaining`,
`ConfinementGrace`, `ConfinementNext`, `ConfineWarned`, `StartX/Y/Z`,
`StartLocation`, `StartCell`, `RewardPending`, `DebugAction`.

The state uses no script-level arrays (the repo's save gotcha). The denial,
release and tease timers are remaining-duration floats, not absolute
real-time deadlines, because real time restarts each session. On load, reset the
tick stamps, stop any running tease, drop the release state, re-assert denial
prevention if a denial was active, resume the Pet linger, validate the Pet mark's stored cell, clean an interrupted start, and leave a completed contract ready for
its keyless belt removal. A save made mid-start must clean up partial devices.

## Compatibility

- Player only; no NPC contracts.
- The Autonomous Master's belt is a real DD belt, so DD/UD's hider and belt checks see it. The separate Autonomous Master's
  plugs and piercings carry their normal DD type keywords and are fitted through the Autonomous-specific equip filter.
- The Autonomous Master's gear is held against UD/DD removal while the contract is active; the MCM removes each piece
  individually after the contract and destroys it. Nothing is auto-removed.
- The Soul-Goo monitor exempts devices carrying `GooBelt_DeviceKeyword`; the
  Autonomous Master's belt and pet suit carry it. The Warded monitor's cover list does not
  include the Autonomous Master's belt, so it does not put anything back for it.
- The standard petsuit's slow effect is preserved and not duplicated.
- Other mods' belts/plugs/piercings are never removed or modified; the belt
  option refuses instead of overwriting them.
- No health damage, no tears, no bundled DD/UD assets.

## Records, scripts and verification

Shipped records (`Data/FormIds.cs`; the MCM block is `0xAF7`-`0xAF9`, the Autonomous block is
`0xAFA`-`0xB1A`, and the next free ID is `0xB1B`):

| FormID | Record | Purpose |
| --- | --- | --- |
| `0x000AFA` / `0x000AFB` | `AutonomousBeltInventory` / `AutonomousBeltRendered` | the mandatory Steel belt (DD Steel texture/ARMA, `GooBelt_AutonomousBeltRenderScript`) |
| `0x000AFC` | `AutonomousMasterQuest` | start-game-enabled controller quest, Type None, no stages; optional alias 0 `PetMark` and objective 10 “Reach the mark” target the runtime Pet mark for the compass |
| `0x000AFD`-`0x000B01` | `AutonomousTermsMsg`, `AutonomousStrictnessMsg`, `AutonomousConfinementMsg`, `AutonomousConfirmMsg` | contract option MESGs |
| `0x000B02` | `AutonomousStatusMsg` | early-release status entry |
| `0x000B03` / `0x000B04` | `AutonomousPetSuitInventory` / `AutonomousPetSuitRendered` | deep copy of DD Expansion's Black Leather Pet Suit |
| `0x000B05` | `AutonomousPetMark` | the visible Pet destination Activator |

No new armor addons, textures, spells or magic effects. The belt reuses DD Steel's texture and ArmorAddon; the new `GooBelt_AutonomousGear` keyword marks the set. The pet suit keeps DD Expansion's ArmorAddon, keywords, world model and
rendered `ObjectEffect`; that source enchantment is the suit's slow effect, so no SpeedMult script or
second effect is added. The mark uses the bright vanilla `Effects\FXGlowFillRoundXBrt.nif` mesh with non-zero
`ObjectBounds` and is placed at 2.5× scale.

Expected verifier counts after the feature: **190 armors**, **15 armor addons**, **5 keywords**,
**23 messages**, **17 quests**, **14 globals**, 7 textures and 34 constructible objects.

Scripts:

- `GooBelt_AutonomousMasterScript.psc` — contract, options, strictness, confinement, tasks,
  denial/release credits, Pet, reward and StorageUtil state. It is a `Quest Conditional` script
  because the implant's Set strength MESG reads its `ActiveState`.
- `GooBelt_AutonomousBeltRenderScript.psc` — the belt: removal guard and the discipline shock (`PlugShock`); it vibrates and inflates nothing.
- `GooBelt_AutonomousPlugRenderScript.psc` — extends UD's inflatable plug; vibrated and inflated only by the Master.
- `GooBelt_AutonomousPiercingRenderScript.psc` — extends UD's piercing; vibrated only by the Master.
- `GooBelt_AutonomousPetSuitRenderScript.psc` — unremovable temp suit; it adds no speed effect and
  relies on the source enchantment.
- `GooBelt_DeviceRenderScript.psc` — the `ObeysAutonomousLock` hold while the contract is active.
- `GooBelt_ImplantRenderScript.psc` — AM entry/status, early-release carve-out and exit. The AM
  controller is driven only by the one-second ticker alias, not by UD's device update.
- `GooBelt_Utils.psc` — `AutonomousMaster()`, shared keys, the shared `unlockRestrain` gate (`UnlockPermitted`,
  `PrepareRemovalToken`, `BeginTrackedRemoval`/`EndTrackedRemoval`) and the vibration lease helpers.
- `GooBelt_MCMConfigScript.psc` — the AM MCM page.

Verifier work: `AutonomousMasterVerifier` (records, MESGs/buttons, belt, pet suit/mark, source contract,
safety gate, confinement, strictness, StorageUtil keys, denial/release credits, the gold reward and
no forced orgasm at contract end); `ImplantVerifier` (AM entry, early-release carve-out, mode/strength lockout); `McmVerifier`
(AM page/version); `EspVerifier` counts; `WardedMenuVerifier`/`NicoleMarriageVerifier.Controls`
message counts; `SuitDevicesVerifier` no-UD_LockList list; `BondageVerifier` (47); and
`WardedLockoutVerifier` (57, unchanged because the AM belt does not obey the Warded lockout).

## Open in-game checks

- The options flow, Back/Cancel, and the confirmed choices surviving a save.
- Early release from the implant while belted; gold reward scaled by player
  level, days served (including Favor-bought days) and strictness, with no
  forced orgasm; debug end with no reward.
- Strictness ranges, directive intervals, Failure Favor and failure effects.
- Confinement warnings/grace/extensions for Anywhere/Fence/Hold/Cell; no teleport.
- No directive/denial starts in a dungeon, hostile lair or combat; an active
  task pauses and resumes safely.
- Pet only in the safe locations; mark placement/LOS; standard petsuit slowdown
  (and no duplicate); success, timeout, cell change, safety abort, force
  removal, 3-minute linger and the MCM value; save/reload during Pet and linger.
- Separate Autonomous Master's plug and piercing models/inventory copies; mandatory slot checks.
- All four plugs/piercings show their UD icons and blink during a tease; both plugs inflate and deflate; nothing vibrates or inflates outside the contract.
- Optional Autonomous Master's Steel gear cost/Favor, kept-gear popup and individual removal/destruction.
- Inflation/release-credit/denial cycle, denial-until-blocked and the Master holding credits.
- Gold reward automatic on completion/early release, scaled by level, days and
  strictness, with no forced orgasm; no reward on debug or abort.
- The MCM page and `GooBelt_Config_AutonomousPetLingerMinutes`.

## Open verification items

- Confirm UD's vibrator icon color/blink and inflation magnitude colors in
  game; the implementation must use the UD status-effect API, not custom UI.
- Confirm the `Location.HasCommonParent` behaviour for the Hold confinement and
  the safe-location keyword set.


## As built in 0.3.185

- The implant is now the **Dwemer Implant**, using the unscaled Centurion Dynamo Core model.
- The contract's mandatory gear is the **Steel belt, vaginal/anal plugs and genital piercing**. The belt is always fitted; there is no No-belt option.
- The **Steel bra, posture steel collar, arm cuffs, leg cuffs and nipple-piercing pair** are optional after the contract
  starts. Each optional Steel piece costs 100 Septims, charged once per contract unless the piece is already worn.
  Nipple piercings are free with the bra and grant no Favor. Plugs and piercings grant no Favor.
- Favor (superseded by 0.3.191, see "The Autonomous Master's gear"): the belt grants none; the pieces share a capped total.
- Gear already worn at contract start grants its Favor with the popup "The Autonomous Master is pleased you kept their
  devices and rewards you with N Favor."
- The bra checks the bra and nipple-pair slot; the belt checks the belt, both plug slots and the genital-piercing slot.
  Only genuine conflicts with foreign devices block fitting. The bra shows the required nipple-piercing popup.
- While the contract is active and the belt is worn, the implant keeps prevent-orgasm asserted outside a granted release
  and auto-shocks high progress. There are no unauthorized-orgasm penalties.
- When the contract ends, all AM gear remains worn. The MCM lists each item with its own Remove action; a removed piece is
  destroyed. Nothing is auto-removed.
- Denial lasts until at least one orgasm is blocked, not a fixed timer. Status Back returns to the implant Special menu.
- Tasks show an instruction popup and a short start grace before enforcement.
- The AM gear uses an Autonomous-specific equip filter so its own belt/bra can coexist with the separate plugs and piercings;
  foreign devices are still refused. Jail/repair moves and restores the set without ending the contract.

### 0.3.185 record block

| FormID | Record |
| --- | --- |
| `0x000B06` / `0x000B07` | Autonomous Master's Steel Bra inventory/rendered |
| `0x000B08` / `0x000B09` | Autonomous Master's Posture Collar |
| `0x000B0A` / `0x000B0B` | Autonomous Master's Steel Cuffs (Arms) |
| `0x000B0C` / `0x000B0D` | Autonomous Master's Steel Cuffs (Legs) |
| `0x000B0E` / `0x000B0F` | Autonomous Master's Genital Piercing |
| `0x000B10` / `0x000B11` | Autonomous Master's Nipple Piercings |
| `0x000B12` / `0x000B13` | Autonomous Master's Vaginal Plug |
| `0x000B14` / `0x000B15` | Autonomous Master's Anal Plug |
| `0x000B16` | Autonomous Master's gear menu |
| `0x000B17` | active-contract status/back menu |
| `0x000B18` | MCM remove-implant confirmation |
| `0x000B19` | MCM remove-gear confirmation |
| `0x000B1A` | Autonomous gear keyword |
| `0x000B1B` | Favor spending menu (`GooBelt_AutonomousSpendMsg`, 0.3.191) |
| `0x000B1C` | Autonomous bra ArmorAddon copy (slots 51 and 56) |
| `0x000B1D` | bra-fitted popup (`GooBelt_AutonomousBraFittedMsg`, 0.3.194) |
| `0x000B1E` / `0x000B1F` | bra / posture collar fit-pending globals (short, 0; `GooBelt_Autonomous{Bra,Collar}Pending`, 0.3.195) |
| `0x000B20` / `0x000B21` | arm cuffs / leg cuffs fit-pending globals (`GooBelt_AutonomousArmCuffsPending`, `GooBelt_AutonomousLegCuffsPending`) |
| `0x000B22` | next free |

All player-facing names use **Autonomous Master's X** to distinguish them from DD/UD's existing Autonomous devices.

## UD-driven plugs and piercings (0.3.189)

Replaces the belt's earlier built-in invisible plugs (a faked widget, orgasm change, DD sound and inflation globals).

- The four devices (vaginal plug, anal plug, genital piercing, nipple piercings) are real UD devices:
  `GooBelt_AutonomousPlugRenderScript` extends `UD_CustomInflatablePlug_RenderScript` and `GooBelt_AutonomousPiercingRenderScript`
  extends `UD_CustomPiercing_RenderScript`. UD owns the widget icon, blink, sound and rates. The belt is only a belt.
- **All four vibrate and both plugs inflate**, for teases, denial and release. The Master calls `AutonomousVibrate(strength)`,
  `AutonomousStopVibration()` and, on the plugs, `SetInflationLevel(0-5)`. Records carry `UD_VibStrength` 40, `UD_EdgingMode` 0
  and, on the plugs, `UD_DeflateRate` 0 (no drift); `UD_VibDuration` stays at UD's positive default, never -1.
- **`canVibrate()` and `canBeActivated()` are permanently False**, which blocks every UD autonomous start (startVibFunction, the
  activatable-vibrator lists, `zadlibs_UDPatch.VibrateEffect`, the inflatable plug's random `activateDevice`, the vibrator menu
  buttons). UD shows the vibration icon only when `canVibrate()` is true, so `InitPostPost` shows it explicitly. The pump,
  deflate, struggle and forced-out entries are refused or hidden, and `patchDevice` is a no-op so UD's patcher does not
  randomize the records.
- **Inflation is raise-only during a tease.** Every `inflatePlug` call adds a `MakeUniqueKey` orgasm change with flags `0x6000C` (`OrgasmSystem.psc:55-58`: 0x4 timed, 0x8 linear decay, bits 16-31 = 6 s duration) at rate 13.5*level or 7.5*level (`UD_CustomInflatablePlug_RenderScript.psc:352-424`), so each change expires after 6 s but every step 0 to L adds one and every re-roll adds more. Decision: tease and discipline re-rolls are raise-only (`SetInflationLevel(level, abRaiseOnly)` / `InflateAutonomousPlugs(level, True)` do nothing when the target is below the current level); only `StopTease`, `StopAllEffects` and removal deflate (to 0).
- **Lease model.** UD durations are seconds (UD subtracts `Round(UDG_NPCOrgasmUpT)` seconds per update, `UD_OrgasmUpdater.psc:24-29`), and a loop only ends on an update. The Master keeps each device on a short lease
  (three ticks of UD's orgasm updater) and renews it every tick while a tease, denial or release runs, restarting a device whose
  loop was winding down or that a jail re-fit replaced. Never a forever vibrator and never `stopVibratingAndWait`.
- **Passive arousal accepted.** UD's plug adds a passive "arousing movement" orgasm change while worn
  (`UD_CustomPlug_RenderScript.psc:36-38`). It stays; the Master's prevent-orgasm flag, unchanged, stops the orgasm unless a
  release is granted.
- **Removal.** Only our scripted removal or UD's own "Unlock all" takes the devices off (the shared gate in `GooBelt_Utils`; no key
  route). A plug deflates and resets the DD inflation globals and event before it leaves.
