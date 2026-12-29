# MCM

SkyUI MCM for Nicole's Goo Research. Settings are **per save**, stored in `StorageUtil` on the player under
`GooBelt_Config_*`; defaults preserve the documented behavior, so a save without any MCM values behaves as before. The
MCM itself needs SkyUI; without it the MCM quest logs a missing-script error and the rest of the mod still runs.

## Text and translation keys

Every string the MCM shows (page names, headers, option labels, constant option values, slider formats and the
strength names) is a `$GooBelt_` translation key. The UTF-8 source is `assets/interface/translations/GooBelt_ENGLISH.txt`
(`$KEY<TAB>Text`, `;` comments); `tools/build-package.sh` writes it as `Interface/Translations/GooBelt_ENGLISH.txt`
in UTF-16 LE with a BOM and CRLF, which SkyUI reads. Papyrus interns strings case-insensitively across scripts, so a
one-word literal such as "Status" can display in another script's casing; keys and any literal containing a space or
punctuation are immune. `OnPageReset` compares `a_page` with the page key. Text built at runtime (status message
boxes, notifications) is plain Papyrus text and each literal must contain a space or punctuation. The verifier
(`McmTextVerifier`) rejects untranslated MCM strings, undefined or dead keys, lowercase starts and single-word Papyrus
display literals.

## Pages

### Implant

| Option | Default | Range |
| --- | --- | --- |
| Default strength | Vibrating (level 3) | Very weak–Very strong |
| Vibration sound | On | toggle |
| Auto relief threshold | 50 arousal | 10–100, step 5 |
| Auto relief resume | 40 arousal | 0–90, step 5 |
| Auto relief cooldown | 30 s | 0–120, step 5 |
| Auto shock arousal | 30 | 0–100, step 5 |
| Auto shock orgasm progress | 30% | 5–100, step 5 |
| Auto shock visible interval | 3 s | 1–10, step 1 |
| Denial edge | 90% | 50–100, step 5 |
| Denial resume | 50% | 10–90, step 5 |
| Denial cooldown | 3 s | 1–10, step 1 |

The default strength applies to a newly installed implant; an existing device keeps the strength set through the device
menu. The in-game and MCM strength pickers use text labels only; the 1–5 levels are internal. Thresholds, cooldowns and the sound toggle apply live. The implant runs its timers from a one-second ticker on the
MCM quest's player alias, so the 3 s shock/denial intervals are real even when UD's device update is 5 s.

### Autonomous Master

The page is part of the Autonomous Master contract. The start-time choices
(early release, strictness, confinement and belt) are made in the implant's
contract flow, not here; the page shows the current contract and its
settings.

| Option | Default | Range / behavior |
| --- | --- | --- |
| Pet failure linger | 3 minutes | 0–10, step 0.5; `GooBelt_Config_AutonomousPetLingerMinutes` |
| Status | — | active/completed, exact remaining days, Favor, strictness, confinement, early release and release credits |
| Release contract (early) | — | shown while active only when early release was allowed; automatic days-served gold reward |
| End contract (debug) | — | ends without reward and cleans up a Pet suit and mark |
| Complete contract (debug) | — | credits the unserved remainder to `ServedDays`, sets the sentence to 0 and runs the normal completion and gold reward |
| Task to trigger (debug) | — | selects Random, Stillness, Kneel, Composure, Confine, Attention, Pet, Denial session or Allow release; the menu itself does not start anything |
| Trigger selected task (debug) | — | queues the selected task and runs it on the next tick after the MCM closes |
| Cancel current task (debug) | — | queues a cancel of the current directive, Pet task/linger, denial or release without a Favor penalty or credit spend |

The task trigger is queued in `GooBelt.Autonomous.DebugAction` instead of
running in the MCM thread, so a Pet fit cannot block the menu. The controller
processes the queue from its one-second ticker after the MCM closes; the action
is cleared on load. A triggered directive replaces the current one without a
penalty, and directives/denial still refuse to start in combat or a
dungeon/hostile lair, while a debug Confine also needs an interior cell (a
release is allowed anywhere). A debug Pet reports a pre-start conflict (heavy
bondage, another pet suit, or its chest slot in use) and leaves the current task
running; a body suit or catsuit is compatible. A debug release never consumes an
earned release credit.

The page calls the controller's public API; it does not change a live contract
except through early release, the linger setting and the debug actions. The
contract rules are in [Autonomous Master](devices/autonomous-master.md).

### Quests

| Option | Default | Range |
| --- | --- | --- |
| Warded lockout min per device | 1.0 day | 0–7, step 0.5 |
| Warded lockout max per device | 3.5 days | 0–14, step 0.5 |
| Warded lockout cap | 30 days | 1–60, step 1 |
| Goo Protection: Nicole return | 3 days | 1–14, step 1 |
| The Pure Goo Suit: Nicole's research | 4 days | 1–14, step 1 |
| Goo Evolution threshold override | Off | toggle + 100–2000, step 25 |
| Pure Goo Belt threshold override | Off | toggle + 100–4000, step 25 |

The lockout minimum is clamped to the maximum. The two override toggles write the existing
`GooBelt_EvolutionThresholdOverride` and `GooBelt_PureGooThresholdOverride` globals; turning an override off sets the global
to 0. Threshold changes affect the next quest start, not one already running.

### Debug

| Option | Behavior |
| --- | --- |
| Install Dwemer Implant | Runs `GooBelt_InitScript.InstallImplant`; it also sets the Dwemer Control found global and does not replay the three chest popups. |
| Stop Dwemer Implant | Safe word: stops vibration, shock, relief and denial and sets the implant to Off; the device stays worn, even under a belt, and the three Fortify effects stay. |
| Remove Nicole's Ring | Confirmation → `GooBelt_NicoleMarriageScript.RemoveRing()`. Authorized removal; the ring is destroyed and the marriage state and ring-controls flag are unchanged. |
| Install Nicole's Ring | Confirmation → `GooBelt_NicoleMarriageScript.LockRing()`. Re-locks the ring; this is the post-wedding path and may re-hire Nicole. |

The ring and implant actions detect “not worn”, “already worn” and “installed” and show the corresponding disabled value. Clicks queue the work for the one-second ticker after the MCM closes; the clicked row shows `In Progress` and is disabled immediately, and the ring uses `RequestRingLock()` rather than running a blocking fit in the MCM callback.

## Deliberately not exposed

- Global notification muting.
- Quest skips, recipe gates or device blocking/quest-tag changes.
- Duplicating the ring's Wards/Bondage controls.
- Shock health damage.
- Bondage-mode combat behavior.

## Architecture

- Hidden Start Game Enabled quest `GooBelt_MCM` (`0x000AF7`), Type None, no stages/objectives.
- `GooBelt_MCMConfigScript extends SKI_ConfigBase` on the quest.
- Player alias 0 (forced `PlayerRef`) with `GooBelt_ImplantTickerScript`, which calls the worn implant's `FastTick()` every
  second and re-registers on `OnPlayerLoadGame`. On load it also starts the hidden Dwemer Control
  manager quest if it is missing, so older saves receive the Alftand chest and the found-first
  conversation ([Dwemer Control](quests/dwemer-control.md)).
- The MCM compiles against the pinned `SRC_SKYUI` source; no compatibility stub is needed.
- Two confirmation MESGs: `GooBelt_MCMRemoveRingMsg` (`0x000AF8`) and `GooBelt_MCMInstallRingMsg` (`0x000AF9`).
- The Autonomous Master page is another page on the same quest and config script; it resolves the controller through
  `GooBelt_Utils.AutonomousMaster()` and adds no new MCM quest.
- Existing scripts read the settings through `GooBelt_Utils.ConfigFloat/ConfigInt/ConfigBool` with their old constants as
  defaults; no new properties were added to existing script instances.

## Verification

`McmVerifier` checks the quest, SGE flag, script and linked properties, the ticker alias and its script, both confirmation
MESGs, and the source's pages, options, waits and Debug actions; it
also checks the Autonomous Master page and its linger setting and the ticker's hidden Dwemer Control
manager start. `tools/compile-papyrus.sh` compiles the MCM against the pinned SkyUI source; the package
derives its PEX list from `Scripts/Source`.

- Debug page: install, stop and remove the Dwemer Implant. Install sets the Dwemer Control found global; Stop leaves the implant and its three Fortify effects worn. Removal is authorized and destroys the implant and its wellness abilities; it works regardless of contract state, as the backup if something is bugged (an active contract then ends on the Master's next tick, which finds no implant).
- Debug page: individual Remove actions for every Autonomous Master’s gear piece, including the Pet suit (also during a contract), plus the implant and Nicole's Ring. Each action queues and runs after the MCM closes, then destroys that piece; the Pet suit uses the force-removal fallback. Rows show `In Progress` (disabled) while queued/removing and `Not worn`/`Not installed` when absent. Install actions queue on the same ticker; Stop reflects the implant's current `Stopped` state.
