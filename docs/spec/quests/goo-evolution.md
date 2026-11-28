# Goo Evolution quest

Implementation details are in the last subsection below ("Implementation").

**Start.** At Goo Protection stage 70+, the existing topic "Where do you think the research could
go from here?" gains a final line until the quest has started: "Actually, I have an experiment I
want to try if you're willing?". The player answers "Okay" or "Maybe later". Once the quest has
started (the player said "Okay"), the topic is no longer offered, and it does not come back. Once the
quest is complete, Nicole offers instead "Do you have any other ideas for your research?", and Nicole answers "I'm working with the idea of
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

The special belt is its own record, the **Prototype Goo-Steel Chastity Belt**, drawn like the normal
Goo-Steel belt; only it can evolve, and it does not advance Goo Protection. It cannot be removed during the quest: no Locks
section, and the Soul Key is refused.

Fitting is sequential: each device is locked only after Unforgiving Devices has finished setting up
the previous one (`UDEvent_DeviceLocked` per device), falling back to the worn check after a
timeout. The evolution swap does not wait for that event on removal; it finishes UD's cleanup of the special
belt itself (see [Goo Evolution quest](#goo-evolution-quest)) before the Warded belt is locked.

**Briefing.** The objective becomes "Talk to Nicole". She does not greet the player, and there is no
player prompt: this is a Blocking line ([Blocking quest lines](../conventions.md#blocking-quest-lines)), so when the player talks to her at stage 20 she
speaks first. She says:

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
set it before accepting the experiment (for example for testing).

Notifications at 25%, 50% and 75% of the threshold, growing in intensity:

- 25%: "The belt feels faintly warm against your skin."
- 50%: "The belt hums with a low heat, and the goo shifts beneath the steel."
- 75%: "The belt throbs with heat, the goo straining as if it is about to burst."

**Evolution.** At the threshold the special belt is replaced by the Warded Goo-Steel Chastity Belt,
locked over the plugs and piercing, which stay on; this does not start a removal lockout. When Nicole
takes the belt at the end, the plugs and piercing remain on the player. The objective becomes
"Return to Nicole".

**Analysis.** The player says "Something weird happened...". Nicole replies "Let me analyze the
changes." and casts a spell with no effect on the player. She does not resume the conversation herself:
the result is a Blocking line ([Blocking quest lines](../conventions.md#blocking-quest-lines)), so the next time the player talks to her at stage 50 she
speaks first, with no prompt. ("Something weird happened..." stays an ordinary player topic.) She says:

> Interesting... It seems that exposing it to enough magicka caused it to evolve. It has an
> enchantment attached for blocking against the cursed chests and locks. I think you should be able
> to craft it with a tweak to the Goo-Steel recipes. Include a filled Black Soul Gem and channel
> your intent into the process. This one might also be handy in a collar or bracelet form. I'll let you out
> now.

"Bracelet" is deliberate: Nicole sees the cuffs as decorative rather than restraints.

She takes (removes) the player's Warded belt; the plugs and piercing stay on the player and are
removed through Unforgiving Devices afterward, a deliberate complication. The Warded recipes
unlock ("Nicole's findings have unlocked the Warded Goo-Steel recipes.") and the quest completes.
A day later Nicole swaps her Goo-Steel belt and bra (worn under her robes since Goo Protection stage 70) for her own Warded
belt and bra, and gets the Warded collar and both cuffs; she keeps her mage robes, and DD NG's hider keeps the belt and bra
from drawing over them. Pickpocket recovery covers every worn piece after that.

**Warded recipes.** At a forge, gated by one unlock global:

| Item | Ingredients |
| --- | --- |
| Warded Goo-Steel Chastity Belt | Steel Chastity Belt (Padded), Concentrated Black Goo, filled Black Soul Gem |
| Warded Goo-Steel Chastity Bra | Steel Chastity Bra (Padded), Concentrated Black Goo, filled Black Soul Gem |
| Warded Goo-Steel Collar | Steel Collar (Padded), Concentrated Black Goo, filled Black Soul Gem |
| Warded Goo-Steel Cuffs (Arms) | Steel Cuffs (Padded) (Arms), Concentrated Black Goo, filled Black Soul Gem |
| Warded Goo-Steel Cuffs (Legs) | Steel Cuffs (Padded) (Legs), Concentrated Black Goo, filled Black Soul Gem |

The filled gem is `SoulGemBlackFilled` (`Skyrim.esm` `0002E504`). The Goo-Steel recipes are
unchanged. The unlock global is `GooBelt_WardedRecipesUnlocked` (default 0); the Goo Evolution
quest sets it to 1 when it completes (`Complete`). The recipes are the five `GooBelt_Recipe_Warded*` records (belt, bra, collar, arms, legs).

**Implementation.** The quest is `GooBelt_GooEvolution`, not start-game-enabled,
with `GooBelt_EvolutionQuestScript` and a player alias script (alias 1) so it sees game loads; alias 0
is Nicole, the target of the "Talk to Nicole" objectives. There are no force-greet packages: the player
starts both conversations from the quest objectives.

- Stages: 10 fitting (hidden), 20 fitted (objective "Talk to Nicole"), 30 briefed (objective
  "Explore until something interesting happens..."), 40 evolved (objective "Return to Nicole"),
  50 analyzed (objective 40 completes when Nicole casts the spell; objective 50 "Talk to Nicole"
  speaks the Blocking result lines when the player talks to her), 100 complete. Exposure counts only at
  stage 30, after Nicole's briefing. The completion at stage 50 (Nicole takes the Warded belt) needs Nicole's alias filled: with
  it empty the quest stays at stage 50, traces "Goo Evolution cannot complete, the Nicole alias is empty; staying at stage 50
  to retry", and the topic is offered again; the same happens when the belt will not come off.
- The offer is a second INFO on the existing research topic, ordered first; "Okay" and "Maybe later"
  are topics on the Goo Protection quest. The briefing, "Something weird happened..." and "What did
  you find?" topics are on the Goo Evolution quest; the player picks each prompt (the objectives
  point at Nicole).
- Evolution mirrors UD's own evolution outcome (`UD_ModOutcome_Evolution`) for the belt only: the
  evolving belt is unlocked through UD with the destroy and evolution flags, the script waits only
  until the belt is off, settles for one second because DD can re-equip a device, then finishes UD's
  cleanup itself (`removeDevice` and unregistering the slot entry) because UD often does not, then checks it is neither worn nor in the inventory, re-checks and retries the removal up to 3 times, then casts UD's EvolveExplosion
  spell (`UD_ModEvolveHitEffect_SPELL`, `UnforgivingDevices.esp` `0150E9`) on the player and shows
  "The Prototype Goo-Steel Chastity Belt has evolved into the Warded Goo-Steel Chastity Belt!". The player int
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
- The evolving belt is `GooBelt_EvolvingBelt_Inventory`/`_Rendered`, sharing the
  Goo-Steel belt's texture set and armature. `ObeysEvolutionLock` is set on it and on the Warded belt
  rendered record only; `EvolutionQuest` on the evolving rendered record only.
- The quest lock is the player int `GooBelt_EvolutionLocked` (set at the start of the fitting, cleared
  when Nicole frees the player). Our own scripted removals set the player int
  `GooBelt_RemovalAuthorized` around the unlock and clear it right after; it bypasses the quest lock
  and the Warded seal on the belts only, is used for removals only, and `LockDevice` never reads
  or clears it.
  They call UD's `unlockRestrain(abForceDestroy, True, bEvolution = True)`, whose evolution flag
  suppresses the evolving belt's own unlock modifiers.
- The threshold override global is `GooBelt_EvolutionThresholdOverride` (default 0).
- Trapped in Wards objective 20 reads "Ask Nicole how long until the goo relaxes".
- Nicole's set is chosen by `GooBelt_QuestController.EquipNicoleSet`, which swaps the Goo-Steel belt and bra for the Warded
  belt, bra, collar and cuffs once `GooBelt_NicoleSetTime` (stored on Nicole, one game day after completion) has passed.
