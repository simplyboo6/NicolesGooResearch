# Trapped in Wards quest

It applies to the player only, and only once Goo
Evolution is complete, so Nicole is known to be reachable.

- The player's first removal lockout starts the quest, with the objective "Talk to Nicole". The
  start popup in [Removal lockout](../devices/warded.md#removal-lockout) always shows when the quest starts, even if another lockout was already
  running.
- Until the player has talked to Nicole, the lockout does not count down: its rolled days are held
  (and further rolls add to them), and every Warded piece stays sealed.
- The player says "I, err... did something I shouldn't have...". Nicole replies: "The goo still
  retains some level of awareness after evolving, it seems. It's likely it got agitated by the
  devices it's meant to protect against and blocked the locks to protect you. I can probably
  guess how long it'll take to relax." The held days start counting down from now.
- In the same reply she goes on: "I've also figured out how to get the warded devices to keep you
  bound. Since you're feeling devious I've turned it on. You should be able to turn it off yourself
  when the lockout ends. You can ask the goo to temporarily remove your arm restraints or the plug
  in your gag. They'll do it automatically during combat so you stay safe. I don't want you to get
  hurt. You remind me a lot of Amelia." When the reply ends she engages
  [bondage mode](../devices/bondage-mode.md#bondage-mode-part-2) for the player
  ([Engaged by Nicole](../devices/bondage-mode.md#engaged-by-nicole)), and from then on the Warded
  Special menu offers "Engage bondage mode" as well as "Extend the ward lockout" / "Start a ward
  lockout" (both gated on stage 20 or later).
- That removes the option and unlocks "How long do you think until the goo relaxes?", shown only
  while a lockout is active. She replies "Probably about..." and a popup shows "Less than a day"
  under one day, "1 day" from 1.0 to 1.99 days, otherwise "N days" with N the whole days left (so 2.0 to 2.99 days is
  "2 days"). The first time this is asked, the quest completes; the topic stays for later
  lockouts.
- Later lockouts count down from the start as in [Removal lockout](../devices/warded.md#removal-lockout).

Implementation: `GooBelt_TrappedInWards` (`000895`) has no script and is not
start-game-enabled; `GooBelt_WardedMonitorScript` starts it (`ExtendLockout` -> `HoldLockout`) when
Goo Evolution `IsCompleted()` and Trapped in Wards is at stage 0, and drives its stages and
objectives. Held days live in the player's StorageUtil float `GooBelt_WardedLockHeldDays`;
`GooBelt_WardedLockUntil` is untouched while held, `IsSealed` is true while held days are above 0, and
`CheckExpiry` does nothing while held. The release function (`ReleaseHeldLockout`) sets
`until = max(now, until) + held`, clears the held days, arms the expiry and moves to stage 20. The release fragment (`TIF_GooBelt_TrappedRelease`) then calls
`EngageBondage(player, abByNicole = True)` on the bondage monitor (its `Bondage` property, [Engaged by Nicole](../devices/bondage-mode.md#engaged-by-nicole));
the gag, arm restraint and any removals happen in the monitor's reconcile after the dialogue, not in the
fragment. The extra lines are further responses of the same release INFO (`TrappedReleaseInfo`). The
global `GooBelt_WardedLockUntilPlayer` (`000896`) mirrors the player's expiry so the how-long topic can
test `GetGlobalValue(GameDaysPassed) < GooBelt_WardedLockUntilPlayer` (a Mutagen `ConditionGlobal`);
the message itself reads the StorageUtil value. The how-long topic is gated on stage >= 20, so it also
works after the quest completes (the first answer at stage 20 completes it).
