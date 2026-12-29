# Dwemer Implant

A slotless goo implant worn by the player. It occupies no body slot, hides nothing, and blocks no
other device. It is acquired from the unlocked chest in the Alftand Animonculory, which is findable
before the [Dwemer Control](../quests/dwemer-control.md) quest starts, or through the console/debug
path below. There is no recipe.

## Design

- **Slotless.** The inventory and rendered armors and the ArmorAddon all have empty biped flags.
  The worn model is invisible; the inventory/ground and rendered world model is the vanilla Centurion Dynamo Core (`Clutter\Dwemer\CenturionDynamoCore01.nif`), unscaled.
- **Weightless.** Both records weigh nothing, so the implant never adds to the player's carry weight.
- **Any gender.** It uses `OrgasmSystem`'s default ero zone (`0x200`); no gender check.
- **Permanent.** It has no ordinary removal route: no menu entry, key, lockpick, repair or jail
  route. It is removed by the MCM Debug-page **Remove Dwemer Implant** action through the authorized removal path; UD's debug
  'Unlock all' (`UD_blockSlotUpdate`) can still force it off, as it can for every non-`NicoleOnly`
  device. The engine Quest Item record flag is expected to make the vanilla jail leave it on; the
  behavior is play-tested in IM14. `zad_QuestItem` and the removal token are for UD's authorized
  removal. The implant uses our `GooBelt_EquipScript`, so the jail move-back covers it as a second
  layer; it carries `GooBelt_DeviceKeyword` on both records, so the Soul-Goo monitor exempts it.
  It is not in the Warded cover list and the Warded repair does not put it back. It has no
  `zad_Lockable`, no `zad_BlockGeneric`, no Soul Lock and no Warded/Evolution/Pure-Goo seal. Its
  device type is `GooBelt_DeviousImplant`, which is only the equip script's `zad_DeviousDevice` and
  the render script's `UD_DeviceKeyword`, never a type keyword on the armor, so it neither blocks
  nor swaps other devices. It extends our `GooBelt_DeviceRenderScript`, so only an authorized
  removal bypasses the guard.
- **Wellness.** Three constant abilities, each named **Dwemer Implant**, carry one visible
  `ValueModifier` effect: Fortify Health +50, Fortify Magicka +50 and Fortify Stamina +50. The armor
  records carry no enchantment and the rendered record stays nameless (a named rendered armor shows
  as a second, non-interactable inventory item). The render script adds the abilities to the wearer
  and the one-second ticker re-adds them if a dispel removes them; the render script removes them
  when the rendered item leaves the wearer, and the ticker also removes them when it is no longer
  equipped, covering an unequip or a removal path that skipped the device events. The spell names
  supply the Active Effects source, so each effect is listed once with the implant as its source
  while worn. The MCM Debug Remove destroys them with the implant, while Stop
  leaves the implant and the abilities worn. Console installs get the same abilities. The item
  description names the fortification.
- **A worn chastity belt seals its controls.** While any worn device carries `zad_DeviousBelt`:
  - its controls cannot be changed (no mode or strength change; removal is already impossible);
  - the current mode keeps running (including Auto relief and Denial);
  - the device menu's lock controls are disabled, but the Special menu and its Autonomous Master entry stay available
    (starting a contract, or an active contract's status and gear menu; see [Autonomous Master](autonomous-master.md));
  - the Special menu shows "Sealed by belt" in red. There is no corner notification when the menu opens or when a
    sealed choice is clicked; the menu itself carries the explanation.
  Removing the belt restores the controls. The menu's Struggle, Cut and Escape entries are also
  disabled. Off stays Off if a belt goes on while the implant is Off. The check uses `Actor.WornHasKeyword(zad_DeviousBelt)`, so our belts and other mods' DD
  belts behave the same.

## Acquisition

The normal acquisition is the unlocked chest in the Alftand Animonculory's entry bedroom, placed by
the hidden manager quest ([Dwemer Control](../quests/dwemer-control.md)). Taking it plays the three
popups, equips and locks it, and sets `GooBelt_DwemerImplantFound`.

The console/debug path remains:

```
player.additem <GooBelt_Implant_Inventory> 1
player.equipitem <GooBelt_Implant_Inventory>
```

Equipping the inventory item locks the device through UD permanently. The deterministic debug path is:

```
cqf GooBelt_InitQuest InstallImplant
```

The debug install sets the found global but does not replay the three chest popups.

## Controls

Eight buttons, in fixed order (the script resolves absolute indices):

| Index | Button | Shown when |
| --- | --- | --- |
| 0 | Off | mode is not Off |
| 1 | Manual | mode is not Manual |
| 2 | Auto relief | mode is not Auto relief |
| 3 | Auto shock | mode is not Auto shock |
| 4 | Denial | mode is not Denial |
| 5 | Set strength | no Autonomous Master contract is active and no chastity belt (`zad_DeviousBelt`) is worn |
| 6 | Autonomous Master | always (a worn belt does not hide it) |
| 7 | `(Back)` | always |

There is no Remove entry in the implant menu: the implant is permanent in play, but the MCM Debug page can remove it. The [Autonomous
Master](autonomous-master.md) entry opens its contract flow, or its status/early-release entry when a contract is active.

Selecting a mode turns it on. "Set strength" only changes the stored strength; it does not change
the mode. It refreshes Manual or Denial if either is active.

### Dynamic status

The Special menu header shows the current mode and state, the stored strength, arousal and orgasm
progress. Examples:

- `Mode: Manual` / `State: Vibrating`
- `Mode: Auto relief` / `State: Armed: fires at arousal 50`
- `Mode: Auto shock` / `State: Watching: arousal > 30 or progress > 30%`
- `Mode: Denial` / `State: Vibrating; orgasm prevented`

Under a belt the notice names the current mode; the Special menu still shows the full status, with Set strength hidden like the sealed mode buttons.

### Strength

The five levels use UD's vibrator scale. The in-game picker labels them by name (`Very weak`, `Weak`,
`Vibrating`, `Strong`, `Very strong`); the numbers 1-5 are internal. Strength 3 matches a standard
vibrating genital piercing's arousal rate; the implant deliberately doubles the orgasm rate with
`ImplantOrgasmBoost = 2.0`.

| Level | Keyword | Strength | Arousal/s | Orgasm/s |
| --- | --- | --- | --- | --- |
| Very weak | VeryWeak | 10 | 0.50 | 2.00 |
| Weak | Weak | 25 | 1.25 | 5.00 |
| Vibrating (default) | Vibrating | 40 | 2.00 | 8.00 |
| Strong | Strong | 65 | 3.25 | 13.00 |
| Very strong | VeryStrong | 85 | 4.25 | 17.00 |

The rates are UD's formulas: `arousal = strength × UDCDmain.UD_ArousalMultiplier` and
`orgasm = strength × UDCDmain.UD_VibrationMultiplier × ImplantOrgasmBoost`. Manual and Denial vibrate with both rates and
play DD's matching vibration sound. Auto relief plays the VeryStrong sound while it runs; Auto shock
plays only DD's shock effect.

## Modes

- **Off** (0): no vibration, no shock, no rates or sound.
- **Manual** (1): vibrates at the selected strength with both rates; natural orgasms are allowed.
- **Auto relief** (2): does not add arousal rate. At arousal above **50** it starts the implant at
  **maximum (85 / VeryStrong)** with **orgasm rate only** and the VeryStrong sound. It stops when
  the wearer orgasms (`GetOrgasmingCount` increases or `IsOrgasming` is true), then re-arms only
  below **40** arousal and after a **30-second** cooldown. Below 50 or while cooling down it does
  nothing.
- **Auto shock** (3): no vibration. When arousal is above **30** or orgasm progress is above
  **30%**, it shocks and lowers arousal and progress. A visible shock plays at most every **3 s**
  while the condition holds; the fixed-key 8-second change stays active between shocks. No health
  damage.
- **Denial** (4): vibrates at the selected strength with both rates. While the mode is active it
  always sets `OrgasmSystem.eOfPreventOrgasm`, so no orgasm can finish from the implant or any other
  device or scene; the flag is re-asserted each update and on load. At **90% orgasm progress** it
  stops the vibration and sound, casts one ShockEffect, and enters the denied state. It resumes
  when progress is below **50%** and **3 seconds** have passed, clearing the denial shock and
  restarting vibration. The prevent-orgasm flag stays set throughout. No arousal-based shock.

"Orgasm progress" is `OrgasmSystem.GetOrgasmProgress(actor, 1)` (0-1, shown by UD as a percentage),
not the Op/s orgasm rate.

The implant's timers run from a one-second ticker on the MCM quest's player alias, so the 3 s shock and
denial intervals are real even though UD's device update defaults to 5 s. The thresholds, cooldowns
and sound toggle are exposed on the MCM's Implant page ([MCM](../mcm.md)); the script defaults are
the values above.

### Shock lowering

Both shock uses (Auto shock and the Denial edge) cast DD's own `ShockEffect` (`libs.shockeffect`) and
apply one timed `OrgasmSystem` change with the fixed key `GooBelt.Implant.Shock`: 8 seconds, a
fixed -35/8 arousal rate and `-2.0` orgasm rate. It lowers arousal and orgasm progress; the drop does
not scale with the selected vibration strength. The fixed key refreshes the change instead of stacking
it. No health damage and no tears.

Auto shock, Auto relief and the status header read the wearer's live arousal from the arousal
framework (`libs.aroused.GetActorArousal`, which OSL and SexLab Aroused expose through the DD/SLA
API) instead of UD's cached `OrgasmSystem` value. UD only refreshes that cache when it pushes an
arousal change itself, so other mods raising arousal would otherwise leave Auto shock blind and it
would stop shocking while the real value climbed back. With OSL Aroused, the live value is the
current OSL arousal; Baseline Arousal and Libido are OSL state values that a single shock does not
lower. Holding current arousal below Libido is what makes Libido fall over time, and a raised
baseline returns when the devices or states that raised it are removed.

## Autonomous Master contract

The implant is also the host for the **Autonomous Master** contract: a text-only,
player-only mode with start-time options, strictness, confinement, six tasks,
denial and earned orgasms, a mandatory belt with built-in invisible plugs, and a
deactivation gold reward. While a contract is active the implant is non-removable and
its usual controls are locked; the contract's own status and early-release
entry are described in [Autonomous Master](autonomous-master.md). Completion returns the
implant to Off.

## Compatibility

- No body slot, no `zad_Devious*` type keyword, no hider keyword: it cannot hide or displace a
  belt, bra, plug, piercing, suit or collar, and DD's hider does not touch it.
- It is not a Warded or Pure-Goo cover and is not put back by the Warded monitor.
- Orgasm, arousal and the prevent-orgasm flag use `OrgasmSystem`, the same system UD's own vibrators
  and shock effects use. The arousal thresholds and status read the live framework value through
  `libs.aroused.GetActorArousal` when an external arousal mod is active, because UD's `OrgasmSystem`
  arousal is only a cache of the values UD itself changed.

## Verification

`ImplantVerifier` asserts the records, the exact keyword sets, the engine Quest Item flag, the
scripts and their properties, the eight menu buttons, the three **Dwemer Implant** wellness abilities
and their Fortify effects, and the script source's belt control seal, Auto relief cycle, Denial
prevent-orgasm flag, shock cadence, dynamic status header and absence of health damage. The focused
gate is `tools/quick-check.sh`; the full gate is `tools/build-package.sh <version>`.

## Open in-game checks

- The Alftand Animonculory chest has the implant from game start and restores one copy after a chest
  reset until it has been taken.
- The implant equips, survives a save reload, is invisible worn, and cannot be removed by any
  player route (belted or not).
- The player's inventory lists exactly one **Dwemer Implant** while it is worn.
- The three Fortify effects appear in the active magic effects list with source **Dwemer Implant**
  while worn, exactly once each; the abilities are added on equip and survive a save reload.
- The +50 is removed with the implant (MCM Remove or console removal) and stays while the implant is
  worn after MCM Stop; a console `dispelallspells` is repaired within one second.
- The UD device menu exposes the Special button; the dynamic header shows the mode, state, strength,
  arousal and progress.
- Strength 3 feels like a standard vibrating genital piercing; strength 5 is stronger and uses the
  VeryStrong sound.
- Auto relief does nothing below 50; above 50 it runs at maximum, forces an orgasm, stops, and does
  not fire again until below 40 plus the cooldown.
- Auto shock shocks above 30 arousal or 30% progress at most every 3 s, with no health loss.
- Denial prevents every orgasm while active and repeats the 90%/50% edge cycle every 3 s or more.
- Wearing a belt hides the controls while the active mode continues; the notice names the mode;
  removing the belt restores control.
- Serving a jail sentence leaves the implant worn and puts no copy in the evidence chest (the
  engine Quest Item flag).
