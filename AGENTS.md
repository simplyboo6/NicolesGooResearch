# AGENTS.md — Nicole's Goo Research

Nicole's Goo Research is an independent Skyrim SE/AE mod (this folder is the mod's repo; `origin` is configured) delivering the features in `docs/spec/README.md`: the Goo-Steel Chastity Belt, the "Goo Protection" quest, the belt-evolution quests and the Warded set, Nicole's Ring, and packaging. Built on Devious Devices NG + Unforgiving Devices, with Devious Curses for the Warded set (the spec calls it "Devious Curses NG"; the 7z in the parent folder is Devious Curses 0.9.0.1's UD-integration build — same mod).

## Read first

1. `docs/spec/README.md` — the consolidated requirements, split into a `docs/spec/` folder (overview and index, `devices/`, `quests/`, NPCs, conventions); `docs/spec/conventions.md` holds the FormID tables and ranges (Record and FormID conventions).
2. `BUILDING.md` — build, bootstrap and environment commands. `WORKSPACE.md` — in-repo snapshot of the workspace-level AGENTS.md: sibling-repo build/CI/release facts and the live MO2 path. Keep it in sync when the workspace layout changes.
3. `docs/mutagen-notes.md` — records-tool commands (`--dump`, `--verify`), versions and verified Mutagen behavior. `assets/ck/README.md` — the manual CK source. `docs/ck-reference.md` — CK how-to. `docs/ck-nicole-face.md` — Nicole's face export.
4. Git history (`git log`, `git show`) — version and build history and historical justifications live in commit messages; keep history out of the specs and notes.
5. `WORKSPACE.local.md` (optional, untracked) — machine-local absolute paths (parent folder, game, MO2 instance, SSEEdit, Papyrus log); read it if present.

## Environment

- Host: **Debian 13 (trixie), no Windows toolchain here.** `mono` runs the managed `PapyrusCompiler.exe` and `wine` runs the native `PapyrusAssembler.exe`; `tools/compile-papyrus.sh` wraps both and uses the pinned checkouts in `tools/deps` (`tools/deps.lock`). CI (UD and DDNG compile on push to `main`; UDN has no CI) remains the authoritative gate. Commands, env vars and SDK versions: `BUILDING.md`, `docs/mutagen-notes.md`.
- Record editing via **Mutagen** (C#/.NET, runs natively on Linux).
- 7-Zip installed (binary is `7z` on this Debian 13 box; `7zz` elsewhere; needed for `../DeviousCurses_0.9.0.1.7z` in the parent folder).
- The user runs the game themselves via MO2 (Proton) — play-testing is a user task; generate play-test checklists for that. Reading `Papyrus.log` from the Proton prefix is fair game for smoke-testing.

## Hard rules

- **Don't modify other mods.** `zad_QuestItem` semantics + our own device scripts should make the belt self-contained; the goo-block hook goes through the fallback ladder (UD API hook → monitor quest → PR into UD only as a last resort, with user approval).
- Record edits go only into this mod's plugin (Mutagen reads other ESPs read-only).
- Don't edit the pinned checkouts under `tools/deps` (or any other mod's files) directly;
  bump `tools/deps.lock` and run `tools/bootstrap-deps.sh --refresh` instead.
- Follow UD/DD conventions explicitly documented in the upstream repos: device scripts via UD's
  `docs/RenderDeviceTemplate.psc` (outside the pinned sparse scope; read it on GitHub); keep our
  own `Scripts/Source` flat; quest devices tagged per `zadLibs` rules (see the device and quest specs).
- **Build MO2 packages with `tools/build-package.sh <version>`.** It generates the ESP, compiles scripts, stages the package templates (version substituted), zips, and verifies the archive ESP hash and contents; do not hand-zip stale staging files.
- **No personal details in commits.** Committed files, commit messages and author/committer
  identities must not contain the maintainer's real name, home-directory username or machine
  hostname. Write paths relative to the repo or its parent folder (`../UnforgivingDevicesNative`),
  or read them from an environment variable or the untracked `WORKSPACE.local.md`; never write an
  absolute `/home/...` path. Commit as the repo's configured identity (`git config user.name`,
  currently `Simplyboo6 <sb6@t3s.uk>`) and never pass `--author` or set `GIT_AUTHOR_*`/`GIT_COMMITTER_*`
  to anything else. A local `pre-commit` hook (untracked, `.git/hooks/`) rejects violations;
  do not bypass it with `--no-verify`.
- **Keep the docs current at batch boundaries, not after every edit.** `docs/spec/` is the authoritative requirements and behavior record; put fixed decisions and behavior there. Put durable technical caveats and unverified assumptions in `AGENTS.md` ("Durable gotchas" and "Known caveats") or `BUILDING.md` (build/tooling), and Mutagen/record-tool facts in `docs/mutagen-notes.md`. Version history and historical justifications belong in commit messages; do not create status or checklist documents or append history to `AGENTS.md`, `BUILDING.md` or `docs/spec/`.

## Workflow

- Branch/commit hygiene: this repo has an `origin` remote and feature branches; follow the user's branch instruction for each change and do not rewrite published history without asking.
- **Maintain the session todo list from the task and the specs:** update it when starting/finishing any task; after a compaction, rebuild it from the current task and `docs/spec/`.
- Any claim about library/API behavior from a review, doc, or memory gets verified against the sources or a minimal dead-simple script before code depends on it ("reasoned, unverified" claims must be labeled as such).
- Each batch ends with: the owning docs updated, verification evidence recorded, and manual residue listed for the user (CK polish, in-game testing).
- **Review mode is manual in this repo; this overrides the workspace auto-review default.** Do not spawn a reviewer on routine iterations or after each fix. When the user asks for a review, run one reviewer pass over the named diff → apply findings → one re-review only if the user asks for "full" or "to completion"; anything unresolved gets surfaced as an open finding and recorded in `AGENTS.md` "Known caveats" or the owning spec.
- **Stop rules:** if a batch needs more than roughly two generator runs to go green, stop and re-plan or ask instead of adding assertions one at a time. Do not edit the verifier after every generator run to discover what to assert next; specify the assertions for the batch up front.
- **Spelling: American English** in player-facing text, docs and comments (color, armor, armored, toward). Existing identifiers and EditorIDs that use British spelling (e.g. `ArmouredCatsuitList`, `aiColour`) keep their names, because renaming script properties breaks saves; new identifiers use American spelling.

## Build and iteration workflow

These are the maintainer's iteration rules for this repo; follow them by default. Commands are in `BUILDING.md`.

- **One batch = one coherent feature or fix with one acceptance criterion.** Specify the intended records, scripts and verifier assertions first (research once, record verified facts in the owning spec, `AGENTS.md` or `docs/mutagen-notes.md`), then make all record, script, verifier and test edits together. Do not regenerate after every individual edit.
- **Fast check inside the batch.** `tools/quick-check.sh` builds the records tool, regenerates the ESP, and runs the verifier without compiling Papyrus or packaging; `--verify-only` when only verifier code changed. Run it once per batch; re-run only after a fix. If the batch is not green after roughly two fix rounds, stop and re-plan or ask.
- **One package build per batch, at the end.** `tools/build-package.sh <version>` runs the full gate; `NO_PACKAGE=1` does generate + Papyrus compile + verify without staging or zipping. Do not run `tools/compile-papyrus.sh` or the Mutagen generator separately unless a gate fails. Do not bump the version or build for a single record field, a doc-only edit, or when `quick-check.sh` answers the question.
- **Never rebuild for docs.** Update `docs/spec/` (and the `AGENTS.md`/`BUILDING.md` caveats) after the gate, batched at the end; they do not affect the ESP/PEX. Commit code, verifier and tests as one change; the docs update may be a separate commit, and the commit message carries the version/build history.
- **Trust the build manifest.** `build-package.sh` prints the verifier result, packaged PEX count/list, ESP hash and ZIP hash. Use that as the iteration report; do not run `sha256sum`, `7z l`, or extract the archive afterward.
- **The archive PEX list is derived from `Scripts/Source/*.psc`.** Adding a script automatically requires its PEX; a missing PEX fails the build.
- **Inspect records with `--dump`/`--dump-area`/`--verify`** (`docs/mutagen-notes.md`) only when debugging or when the user asks for record-level detail; do not create ad-hoc Mutagen projects or reload `Skyrim.esm` for routine checks.
- **Batch tool calls and reads.** Prefer one larger read/grep over repeated small slices, and avoid overlapping reads.
- **Keep numbered, versioned output.** Continue producing and reporting versioned `0.3.x` packages.

## Durable gotchas

- Generator-owned record IDs are explicit in `Data/FormIds.cs` (never renumber; scrutinize it in
  review); manual scene IDs live in `Data/ManualIds.cs`; other plugins' IDs in `Data/GameForms.cs`.
  `Verify/FormIdAudit.cs` rejects undeclared, ungenerated or duplicate IDs. There is no `NextKey`/`AssignKey` allocator.
  `Scripts/Source/GooBelt_FormIds.psc` is generated from `Papyrus/PapyrusFormIds.cs`
  (`--write-papyrus-ids`); the verifier fails when it is stale. There are no range constants: IDs are named fields in `Data/FormIds.cs`; the next free ID is one above the highest there (procedure: `docs/spec/conventions.md` "Record and FormID conventions").
- Manual-source ownership: code IDs stay below `0x1000`; the legacy placed refs
  (`GooBelt_JournalRef`, `GooBelt_NicoleRef`, `GooBeltNicoleHouseInterior`,
  `GooBelt_NicoleHouseMapMarker`, `GooBelt_Forge`, `GooBelt_Smelter`; `Data/ManualIds.cs`)
  keep their IDs but are manual-owned; new CK records use `>= 0x1000`. `GooBelt_NicoleRef` and
  `GooBelt_JournalRef` must be moved (`Ctrl+M`), never deleted/recreated, and both stay
  persistent. See `assets/ck/README.md`, `docs/ck-reference.md`.
- Nicole has no template; her face is exported from CK and shipped under `assets/`. Any face,
  head-part or weight change needs the files re-copied (`docs/ck-nicole-face.md`).
- Nicole's mood (`tools/voice/nicole-moods.tsv`) never changes within one uninterrupted stretch of her speech: one mood per INFO and per `InvisibleContinue` chain; it may change only after the player picks a choice or in another conversation (`tools/voice/README.md` "Moods"; the verifier checks it).
- Nicole's AI packages are code-owned; the sleep package deliberately has its door-lock flags
  cleared so she cannot lock the player out.
- Skyrim's quest-object flag is applied through a reference alias, not an inventory base object.
  Nicole's belt pickpocket block therefore lives in `GooBelt_NicoleScript.OnItemRemoved`.
- A linked dialogue INFO with zero NPC responses did not render in-game: every linked choice needs
  at least one response line.
- ARMO `WorldModel` needs its own alternate textures (ArmorAddon ones do not carry): see
  `docs/mutagen-notes.md`. The Goo-Steel texture sets name DD's own Lustrous files, so the mod
  needs an installed Devious Devices that has them and ships no DD files.
- Warded textures are procedural (`tools/textures/generate-warded-textures.py`); runes go on the outer
  shell islands only. Regenerating rewrites all nine DDS files; the committed DDS files are the
  authoritative copies. Details: `docs/custom-texture.md`.
- The Warded ward charm is Devious Curses `0x845`, resolved at runtime and never a master. Charm
  state is tracked explicitly and charm references are never deleted; the Goo-Steel items obey a
  Warded lockout (sealed, like the collar and cuffs) but must never start or extend one: no
  `WardedMonitor` or lockout-keyword properties and no charm. Details: `docs/spec/devices/warded.md`.
- Papyrus interns strings case-insensitively across all loaded scripts, so a one-word literal can display in another
  script's casing (`"Status"` showed as "status" in the MCM). MCM text uses `$GooBelt_` translation keys
  (`Interface/Translations/GooBelt_ENGLISH.txt`, generated as UTF-16 LE by `build-package.sh` from
  `assets/interface/translations/GooBelt_ENGLISH.txt`); every other player-visible Papyrus literal must contain a
  space or punctuation. The verifier enforces both.
- **Before any public release:** DD's readme forbids bundling or posting its files or derived works
  without permission. Do not add DD files to the package. Git history before 0.3.55 contains DD
  textures and meshes, so publish a clean history. Warded textures are made to fit DD's UV
  layout, so check with the DD team first. The KS Hairdos option's FaceGen NIF embeds KS's Nomi
  hair mesh, and the external voice packs ship recordings for Devious Lore, SexLab Romance,
  Unforgiving Devices and NFF dialogue; get their authors' permission before publishing those.
- Saves from before 0.3.128 are not supported, so new script properties and quest state need no runtime healing for them.
  A Warded item that existed in a save before a script property was added keeps a script instance without it (old
  belt `monitor=None keywords=-1`, fresh one `keywords=3`); test property changes on a freshly spawned item
  (`removeitem`/`additem`).
- Script-level array members added after a save was made cannot be created on that save's existing quest
  instance ("Cannot create an array into a non-array variable"). Use locals or StorageUtil lists; this matters for a save
  made on a current build.
- Live MO2/game instance, SSEEdit, the game's `Skyrim.esm` and the Papyrus log path: `WORKSPACE.local.md` (untracked, machine-local) — read it if present; never inspect drives it marks off-limits.

## Known caveats (reasoned, unverified unless stated)

**Engine, saves and Papyrus**

- On load Skyrim resumes saved Papyrus stacks, so a pass running at save time continues in the old code; the monitors use generation counters to abandon stale passes. Single-update timers (`RegisterForSingleUpdate*`) are not durable state: store deadlines and state in StorageUtil/globals and restore them on load (`ResumeNicoleReturn`, guard poll). Real-time deadlines (`GetCurrentRealTime`) restart each session. `OnPlayerLoadGame` reaches only the player actor, player aliases and effects on the player; a new alias added to an already-running quest may not fill on an old save.
- The game can save between any two script lines, so store a deadline before advancing the stage that announces it. A game-time re-arm below about 0.024 h inside `OnUpdateGameTime` can freeze the game; keep `GooBelt_Utils.MinRearmHours` at 0.05 and unregister before re-arming.
- Papyrus events can run concurrently with their caller: a direct `RemoveItem` can race DD's `OnUnequipped` (direct removals use `SetIgnoreUnequip`; Nicole's theft recovery is deferred to `OnUpdate`). `OnCombatStateChanged` fires only on a change, so re-read combat state on load.
- `SetStage` starts a non-running quest; `Start()` is true only when it actually started. `GetVMQuestVariable` on our own quest script's variables did not work in a dialogue condition (confirmed with `sqv`); use globals. `GetParentCell()`/`IsDeleted()` cannot detect an inventory reference.
- Mod-event registrations do not survive a load; register in `OnInit` and `OnLoad` as the fit helpers do.
- Parallel StorageUtil lists must add with `allowDuplicate = True`; `FormListAdd`/`IntListAdd` otherwise drop a repeat and desync index-aligned lists. `StorageUtil.AdjustIntValue` returns the new value.

**UD / DD and device behavior**

- UD's `getDeviceByInventory` fails for actors outside UD's NPC slots (it only checks `UD_RenderDevice` on the inventory form); `GooBelt_Utils.FindUdDevice` uses `getDeviceScriptByRender`/`unlockRestrain`, which needs no slot. `UDCustomDeviceMain.getDeviceByRender` logs a native-lookup error while UD is still setting up a just-locked device; `GooBelt_Utils.RegisteredDevice` checks `isRegistered`/`getNPCSlot` first.
- `DDI_DeviceRemoved` passes the inventory device, the device keyword and the actor (forms, in that order): the handler is `OnDDDeviceRemoved(Form, Form, Form)`.
- UD's `_specialMenu` needs a `currentDeviceMenu_switch1`-`switch6` set (otherwise `CheckAndDisableSpecialMenu` clears `allowSpecialMenu`) and can crash on a null message through UDNative; our controls use `Message.Show` instead.
- `UDEvent_DeviceLocked` is sent after registration and `DDI_DeviceEquipped` before UD's init; there is no pre-lock veto. `unlockRestrain` aborts when `IsUnlocked`, so a stale unlocked UD entry loops `removeAllDevices` forever until `RecoverStaleUnlock` clears it. UD's debug "Unlock all" loops until the slot is empty, so the shared removal gate must always let forced removals reach UD.
- `NeedsRepair` can classify a device being locked as not live because UD's locked event arrives about 1 second after `LockDevice`; no grace period was added. Arm-restraint detection on Nicole is count-based. The armored-catsuit repair timed out once on an older build; re-measure before tuning the repair timeout. DD's `CanApplyBoundEffect`, `StopBoundEffects` removal path and `unlockRestrain(False)` coverage are reasoned; a reconcile pass can block up to about 15 s.
- Jail: the vanilla jail returns a second copy of a stripped plug or piercing because DD NG's `zadEquipScript.EquipItem` re-creates the stripped worn device; accepted, no workaround. A restraint of the wrong color fitted by bondage mode keeps its color until next bound (no swap). `RemoveWeakestCopies` on a VM job thread and the null-extra-list `RemoveItem` choice are reasoned; a stale temper re-equip pass returns without re-equipping. Tempering natives run on Papyrus VM job threads (same context as SKSE's `EquipItemEx`/`SetItemHealthPercent`), so keep the DLL Papyrus-natives-only; `SKSE::TaskInterface::AddTask` callbacks may also run on a job thread (the 0.3.161 crash), `WornArmorChanged()` alone does not update counted armor, `EquipItemEx` re-equips the first extra list, and `GetItemHealthPercent`/`RegisterForMenu` on scripted inventory instances fail ("no native object bound").
- Black Soul-Goo set (source-read): with a catsuit and no belt in slot 49, `zadBQ00.IsBlockedAnal/IsBlockedVaginal` call on a None slot-49 device (SexLab blocking reasoned); the hood's collar keyword without slot 45 plays DD's collar struggle animation alone and a caller dereferencing the slot-45 collar without a None check would error; the monitor removing a device from `UDEvent_DeviceLocked` while UD's `InitPostPost` may still run relies on separate lock/unlock mutexes; zero lock accessibility on the device instance surviving save/load and `isEscapable()` behavior are unchecked; lockout counting reads only DD's plug/piercing slots 48, 57, 50, 51; the DD-event path for devices UD never registers is reasoned; a silent re-lock passes UD's equip filters.
- Destroy-on-remove: DD's `UnlockDevice` destroys only through its parameter, while `zadEquipScript.RemoveDevice` honors `DestroyOnRemove`; the DD-only path reads it with `GetPropertyBool`.

**Quests, dialogue and voice**

- `GetIsAliasRef` reads the alias of the quest owning the INFO's topic: remap alias indices when copying vanilla conditions. A Blocking line may repeat in the same conversation if `OnEnd` is still pending (the Pure Goo Suit stage 50 was fixed); the other lines are unverified. Across quests the higher quest priority is assumed to win (ours 50/60, DD's gag quest 0). Scene dialogue assumes a topic with no valid INFO ends at once, and location-comment triggers assume whether a spent trigger re-arms on cell reset is unverified.
- Shared-response (DNAM) INFO voice files are assumed to resolve under the owning INFO's name, including response number 0 for Unforgiving Devices INFO `014F9E` (`..._00014f9e_0.fuz`); check these first if a line is silent. Nicole's facial emotion from each response's Emotion/EmotionValue and lips from the generated `.lip` are unverified, as are her follower quest's favor mode and barks.
- Nicole's gag quiet window assumes DD resets `canTalk` on menu close and the 5-game-minute `GooBelt_NicoleGagQuietUntil` window suppresses the unprompted line without hiding the next conversation's line. A Blocking branch on priority-50 quests is assumed to beat DD's priority-0 `zadGag`.
- The Pure Goo Belt assumes `Actor.SetOutfit` with an empty outfit does not strip Nicole's mage robes, Soul-Goo gloves/boots may overlap the Warded cuffs' slots on her, and the 5 s `GooSettleSeconds` window fits the goo's devices. A completed-but-running quest answers `GetQuestRunning == 1`; `Cell.Reset` is assumed to respawn the boss; `GetRelationshipRank` with a null target compares against the player. UD's "Unlock all" on Nicole loops `unlockRestrain` until she is empty, so sealed devices refuse and that UD thread may spin.
- Nicole's Ring accepted risks: `RemoveRing` holds the player-wide removal authorization (`GooBelt_Utils.AuthorizeRemoval`) for the removal window, so other GooBelt devices on the player are removable during it; arrival stamps are cleared on load, so a device handed over less than 60 s before a save/reload is rejected. The finger visual is not built (the ring is invisible when worn). A UD slotless device is assumed to equip, show its menu, survive reload and not be stripped by UD undress or SexLab; NFF's Wait/outfit handling and the arrival stamps are assumed as in the ring probes.
- Goo Evolution and Warded caveats: exposure relies on UD calling `onSpellHitPost` only for positive hostile Destruction damage. UD's removal tracking (`removeDevice`) is not understood after scripted removals; `FinishUDRemoval` cleans up and `RecoverStaleUnlock` frees a stale belt. The `GetGlobalValue(GameDaysPassed)` comparison against `GooBelt_WardedLockUntilPlayer` round-trips through the ESP; whether "How long..." shows the right text is unverified. Warded cuff rune bands are rotated 180 degrees in atlas space (correct on the body is reasoned). Lockout counting uses DD's plug/piercing slots; a collar added mid-lockout and the expiry notification through sleep/reload are unverified. Ward charm own-charm count preservation and undroppable/unsellable behavior depend on the quest-object flag surviving Devious Curses' engine `RemoveItem`.
- Warded put-back: PO3's `RemoveKeywordOnForm` is assumed to make `WornHasKeyword` false at once; a covered device's removed rendered form is assumed to raise `OnItemRemoved`; an unfiltered alias is assumed cheap enough; the re-lock waits for `UDEvent_DeviceUnlocked` so the old device's HUD icon hide cannot overwrite the new device's icon. Other mods' forced locks over our devices fail (DD/UD `SwapDevices`/`UnlockDevice` refuse `zad_QuestItem`), reasoned from source.
- Lockout hook facts: UD's `_deviceMenuInit`/`_deviceMenuInitWH` call `onDeviceMenuInitPost`; `LockMinigameAllowed` gates the minigames including NPC auto-unlock; `UD_CustomDevice_EquipScript.LockDevice` is overridable.

## Current status

The authoritative requirements and behavior are in `docs/spec/`; build and tooling instructions are in `BUILDING.md` and `docs/mutagen-notes.md`; version and build history are in git history (`git log`, `git show`); manual residue is in `docs/manual-ck-residue.md`; test plans are `packaging/TESTPLAN.txt` and `docs/testplan-full.txt`.
