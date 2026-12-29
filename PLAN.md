# Nicole's Goo Research — Plan & Status

Goal: an independent Skyrim SE/AE mod built on Devious Devices NG + Unforgiving Devices,
delivering the features in `docs/spec/README.md`. Version history and historical justifications: git history (`git log`). Build, bootstrap and
environment commands: `BUILDING.md`; live MO2 path and sibling-repo facts: `WORKSPACE.md`.

## Status

Last packaged build 0.3.226 (`main`): verifier PASS 10628, 91 PEX, ESP sha256
`ac7ef522a7b006fba81a05dcc6eb9be9554d4ff64d9f485f751dbe9550fe1c02`, ZIP sha256
`dcb0efd38ac5f4935a9baf978328e51e9edb64cecb636cd8c4233de7aea0a11e`; the version history and package gates are in
git history (`git log`). Only part of the mod has been play-tested: the open in-game checks are listed in "Open work" below, with
their steps in `docs/testplan-full.txt` and the shipped smoke run `packaging/TESTPLAN.txt`.

0.3.226 (`main`, 2026-12-29): installer voice choices are all optional on the "Nicole's voice" page: Core voice (Nicole's 284 files, default) and Unforgiving Devices (17 files, selected when its plugin is active), plus the existing external packs; nothing voice-related remains in 00 Core. Bondage mode color now follows the priority catsuit -> boots -> gloves -> hood (Red before White per kind; black when none), with eight color lists and the same order for the jail-strip lock-record fallback. Verifier PASS 10628, 91 PEX, ESP sha256 `ac7ef522a7b006fba81a05dcc6eb9be9554d4ff64d9f485f751dbe9550fe1c02`, ZIP sha256 `dcb0efd38ac5f4935a9baf978328e51e9edb64cecb636cd8c4233de7aea0a11e`. In-game re-test pending.

0.3.225 (`main`, 2026-12-29): hides the Dwemer Implant's Set strength button while any `zad_DeviousBelt` chastity belt is worn (added ANDed `WornHasKeyword` condition alongside the AM ActiveState check); ProcessImplantChoice already refused it. Verifier PASS 10609, 91 PEX, ESP sha256 `5ccd7921c4350390d79d8a7520afc8d988b0b6d155885fda6efa0aa9e3e7a5e6`, ZIP sha256 `6f00e70145ef2bf3c084d6c43cceaaa18f924004264d3d872f6ecdc55b0c72d6`. In-game re-test pending.

0.3.224 (`main`, 2026-12-29): fixes the Autonomous Master debug trigger label: `Trigger` is shown whenever the control is clickable (including while another task is active), and `In Progress` with disabled flags appears only while a debug action is queued. Verifier PASS 10609, 91 PEX, ESP sha256 `255e3d09482b2e08e58512afbc1a4ffb6ebd62ced7f564dabdbfea4f37b023ca` (unchanged: scripts/verifier only), ZIP sha256 `d24e9ce2a0f766f29ae54a4c4caccca3950b5d37685d99f8f1a91c6343523853`. In-game re-test pending.

0.3.223 (`main`, 2026-12-29): when the doubled 2,400-4,000 range has no valid mark in the same safe location/cell, Pet now falls back through 1,800-2,400 and 1,200-1,800 rings instead of cancelling; every rejected candidate traces whether cell, location or reach failed. Verifier PASS 10609, 91 PEX, ESP sha256 `255e3d09482b2e08e58512afbc1a4ffb6ebd62ced7f564dabdbfea4f37b023ca` (unchanged: script/verifier only), ZIP sha256 `d76860b5b4555d72d5e0aa67ff65816585100d02333b5a3fa3d6e20849c1d7db`. In-game re-test pending.

0.3.222 (`main`, 2026-12-29): doubles the Autonomous Pet mark range to 2,400-4,000 units (reachable window 2,000-4,800 after the PO3 snap) and tightens the MCM action states: clickable actions show In Progress and disable while queued, trigger/cancel/end/complete queue on the ticker, gear/ring removals show queued/in-progress and Not worn, implant and ring installs defer to the ticker, and ring/implant states disable when unavailable. Verifier PASS 10609, 91 PEX, ESP sha256 `255e3d09482b2e08e58512afbc1a4ffb6ebd62ced7f564dabdbfea4f37b023ca` (unchanged: scripts/verifier only), ZIP sha256 `25230e6d34652246bdbe93b858a1e6da1ecb4d4feabc3e0fa10a7e65de7949e1`. In-game re-test pending.

0.3.221 (`main`, 2026-12-29): the Pet suit now uses direct `GooBelt_Utils.ForceRemoveOwnedDevice` removal (with a second settle pass for DD's re-added inventory copy) so success releases the player immediately instead of spending a minute in UD retries; `RemovePetDevices` clears the mark/objective after the suit attempt; Pet instruction/objective text no longer says "glowing". Verifier PASS 10608, 91 PEX, ESP sha256 `255e3d09482b2e08e58512afbc1a4ffb6ebd62ced7f564dabdbfea4f37b023ca`, ZIP sha256 `49c65c65422da465046cd1205d965eaf9654f47ac1a8f74d97e7052c64a50e06`. In-game re-test pending.

0.3.220 (`main`, 2026-12-29): adds a compass/map objective marker for the Autonomous Master Pet destination (alias 0 `PetMark`, objective 10 "Reach the glowing mark", restored on reload) and a Debug-page MCM `Remove pet suit` action using the Pet suit force-removal/cleanup path. Also includes the 0.3.219 Pet/Seal fixes. Verifier PASS 10608, 91 PEX, ESP sha256 `d39903aa74876f5d5aa41f820f9a316990112ad294058ea7a96c3da78f66900c`, ZIP sha256 `330d953ce64a20873d944091652a22146ff8faad94af2601184735e64f1167bb`. In-game re-test pending.

0.3.219 (`main`, 2026-12-29): fixes the Autonomous Master Pet and Seal failures: the Pet mark uses a bright vanilla glow with non-zero bounds and scale, candidate marks must share the player's safe location, the mark stores X/Y/Z for distance, the 180 s timer starts after the instruction and outcomes trace elapsed/remaining; Pet suit removal retries a failed linger, falls back to `GooBelt_Utils.ForceRemoveOwnedDevice` and cleans orphaned suits; Seal blockers show a popup and exit the contract flow instead of a toast and reopened menus. Verifier PASS 10607, 91 PEX, ESP sha256 `5e4482237e5451afbde8d0df85508762452e6ad5e86214342f76d93cccfb26cb`, ZIP sha256 `95a41341565910ba83ef7999322a6a640e69f7842d4518261450751de4d01e2e`. In-game re-test pending.

0.3.218 (`fresh-game-test-fixes`, 2026-12-29): if UD leaves Nicole's old Black Soul-Goo Catsuit worn when EquipNicoleSet tries to replace it, the controller now strips the leftover rendered/inventory copies and its UD entry directly before fitting the Red or chosen Light catsuit. Verifier PASS 10604, 91 PEX, ESP sha256 `2a615bace18116e57df27c9f92443aaf2823d64f7639950f3878d381e8d55afd` (unchanged: script/verifier only), ZIP sha256 `57a06a3d2db6baeed7a492187c289c2970288d059898398945d244d4e410c96c`. In-game re-test pending.

0.3.217 (`fresh-game-test-fixes`, 2026-12-29): replaces the Dwemer Control runtime marker swap with two fixed-target
objectives: objective 10 targets the persistent Animonculory door and objective 11 targets the chest, shown only after
the manager fills the unforced chest alias. The 0.3.216 run proved the alias moved to the chest but Skyrim did not
re-resolve the already-displayed objective's marker. Also includes the 0.3.216 fixes: GooBelt's own target-delivered
conjuration pulse and The Pure Goo Suit's completion guard on the wearing topic. Verifier PASS 10603, 91 PEX, ESP sha256
`2a615bace18116e57df27c9f92443aaf2823d64f7639950f3878d381e8d55afd`, ZIP sha256
`f2afd39cb34cfee5a177468eedb7bf2714ec5b65bbfad55ce305efd52f16798f`. In-game re-test pending.

0.3.201 (`goo-vibrating-implant`, 2026-12-04): Autonomous Master review fixes — the gold reward resolves its form through a `skyrim.esm` fallback for controller instances older than the `Gold` VMAD property; the MCM debug Complete credits the unserved remainder to `ServedDays`; a debug Confine needs an interior cell and is refused before the current event is cancelled; `StartPet` traces when PO3 is absent so an unsnapped mark is diagnosable; verifier PASS 10534, 87 PEX, ESP sha256 `53aaaf92cc817318541229b7cf175574c9143c07bf2b66de840aa9227ae87c4b`, ZIP sha256 `e74429aa75c520b9104b246ae40c09dd267e71c8daaafecb2cb34d6c7097091f`. Unverified in game (TESTPLAN 0.3.200 steps, AM7/AM10/AM14/AM18).
0.3.200 (`goo-vibrating-implant`, 2026-12-04): the Autonomous Master's completion reward is now `Round((75 + 15 × PlayerLevel + 100 × ServedDays) × RewardMult)` gold, with no forced orgasm at any contract end (the Favor "Allow an orgasm" purchase is unchanged); `RemoveDayForFavor` credits bought days to `ServedDays`; verifier PASS 10532, 87 PEX, ESP sha256 `53aaaf92cc817318541229b7cf175574c9143c07bf2b66de840aa9227ae87c4b`, ZIP sha256 `76db089820de05ba2279cc8eee87485c27b058b5b083cd67734faea57cef2200`. Unverified in game (TESTPLAN 0.3.200 steps, AM10).
0.3.199 (`goo-vibrating-implant`, 2026-12-04): Pet marks are placed 1,200-2,000 units ahead in a forward arc and snapped to the navmesh with PO3, with no `HasLOS` gate, so the DD NG pet-suit force-walk cap (~20 units/s) gives a 60-100 s crawl inside the 180 s timer; the MCM `Task to trigger` menu now only selects and a separate `Trigger selected task` button queues the task; verifier PASS 10530, 87 PEX, ESP sha256 `5424fe11d0fc421b77aebdc4c779ee2d359e8813c6486f581bd6b40614cc8c93`, ZIP sha256 `60e7d50afeb46474f043082e80e310dc6f184cb3fb52ccc1f209ac31355d6ab4`. Unverified in game (TESTPLAN AM13-AM18, AM7-AM8).
0.3.198 (`goo-vibrating-implant`, 2026-12-04): Autonomous Master debug triggers on the MCM page (queued random/specific directive, denial and credit-free release, plus cancel-and-replace), processed by the one-second ticker after the MCM closes; the redundant "sealed by belt" corner toast is removed while the Special menu's red line stays; verifier PASS 10530, 87 PEX, ESP sha256 `5424fe11d0fc421b77aebdc4c779ee2d359e8813c6486f581bd6b40614cc8c93`, ZIP sha256 `bc594ded20fbe17a1ccd064ad61888c875d340fbf695aab5ed349cdca464fb7b`. Unverified in game (TESTPLAN AM13-AM18, IM8).
0.3.197 (`goo-vibrating-implant`, 2026-12-01): `FinishUDRemoval` waits only `UDRemovalGoneWaitSeconds()` (2 s) once the rendered armor is off the actor (full 10 s while it is still on); MCM removals of Autonomous items drop from ~15-20 s to ~3-5 s each (Utils.psc); verifier PASS 10526, 87 PEX, ESP sha256 `5424fe11d0fc421b77aebdc4c779ee2d359e8813c6486f581bd6b40614cc8c93`, ZIP sha256 `29074f5e743d9f08f9c114f341826acf1802b5dc2524398ea297d6fa76c9d046`. Unverified in game (TESTPLAN 0.3.197 steps).
0.3.196 (`goo-vibrating-implant`, 2026-12-01): Pet popup says "crawl to the glowing mark within three minutes." (`DirectiveInstruction`, with a traced full-sentence fallback); `StartPet` returns Bool, the popup is skipped when Pet is cancelled, each bail-out traces, and mark placement waits up to 1 s for `Is3DLoaded()` before `HasLOS` (reasoned, unverified that this was the cause); verifier PASS 10526, 87 PEX, ESP sha256 `5424fe11d0fc421b77aebdc4c779ee2d359e8813c6486f581bd6b40614cc8c93`, ZIP sha256 `c8491a31e49d35d98a13bbe61c80f43e84743f812cf4a95444804c78b6a6e6dd`. Unverified in game (TESTPLAN 0.3.196 steps).

0.3.195 (`goo-vibrating-implant`, 2026-12-01): Autonomous menus stay open (status, Spend Favor and gear menus re-show until Back; End contract closes all); gear fits queue to a background mod-event fitter with `GooBelt_Autonomous*Pending` globals (`0x000B1E`-`0x000B21`) hiding picked buttons; Demerits replaced by a Favor penalty that may go negative; punishment shocks damage 15% max Health down to a 10% floor; verifier PASS 10524, 87 PEX, ESP sha256 `5424fe11d0fc421b77aebdc4c779ee2d359e8813c6486f581bd6b40614cc8c93`, ZIP sha256 `428da60ae633ae51f53c309ab5dc851e989011f0f7545c2ed24055c9367c7d2a`. Unverified in game (TESTPLAN 0.3.195 steps).

0.3.194 (`goo-vibrating-implant`, 2026-12-01): the Autonomous bra squeeze text is a blocking popup (`GooBelt_AutonomousBraFittedMsg` `0x000B1D`, `Message.Show` in `FitOptionalGear`); verifier PASS 10513, 87 PEX, ESP sha256 `bb122cbcdc988d7563725618d87619ff04605892415e3c06e4778714000ab81f`, ZIP sha256 `8842748be7e9d677779c96f007fc636e2e0fdbd402285a897d27f307955bbd3d`. Unverified in game (TESTPLAN 0.3.194 step).

0.3.193 (`goo-vibrating-implant`, 2026-12-01): the Autonomous gear pick closes the whole menu chain (`ManageAutonomousGear`/`OpenStatus` return True); the MCM implant removal works during a contract and the contract then ends on the Master's next tick (`GooBelt_AutonomousMasterScript.psc` `TickInternal`, `!ImplantWorn()` -> `Complete(False, True)`); verifier PASS 10509, 87 PEX, ESP sha256 `76af3b78ff003ae41ce7ca167911a4637a2102a4c65270fa08f8fc5edc6c40ff`, ZIP sha256 `3f48caccf051203f02419ec9716062ff24b6799fa221166562afd19c92b5521d`. Unverified in game (TESTPLAN 0.3.193 steps).

0.3.192 (`goo-vibrating-implant`, 2026-12-01): MCM text as `$GooBelt_` translation keys, no one-word Papyrus display literals, Dwemer Implant wording, no denial cycle notices, single-open gear menu, Composure fails on `SprintStart`, MCM/inventory removal of Autonomous gear, stale-removal guards, bra slot 51 addon and Jeweled Rings nipple piercings, Autonomous entry under any belt; verifier PASS 10509, 87 PEX, ESP sha256 `76af3b78ff003ae41ce7ca167911a4637a2102a4c65270fa08f8fc5edc6c40ff`, ZIP sha256 `b8a9c7f901c91ec79fd3935048e7d5014e4468a38a1fc2c6945829a79521d99c`. Unverified in game (TESTPLAN 0.3.192 steps).

0.3.191 (`goo-vibrating-implant`, 2026-11-30): Autonomous Master play-test fixes (UD locked-event fits, `RegisteredDevice`, NG nipple mesh, hiding gear menu, contract-only Favor with Spend Favor, MCM casing, no goo wording on the set); unverified in game (TESTPLAN AM/AS 0.3.191 block).

0.3.190 (`goo-vibrating-implant`, 2026-11-30): renamed our Abadon Master feature to the Autonomous Master (scripts, EditorIDs, StorageUtil keys `GooBelt.Autonomous.*`, MCM page, item names, verifier, spec `docs/spec/devices/autonomous-master.md`); FormIDs unchanged; Unforgiving Devices' own Abadon content keeps its name.

0.3.189 (`goo-vibrating-implant`, 2026-11-30): the Autonomous plugs and piercings are real UD vibrator devices (`GooBelt_AutonomousPlugRenderScript`, `GooBelt_AutonomousPiercingRenderScript`) driven only by the Master; the belt is only a belt; the shared `unlockRestrain` gate moved into `GooBelt_Utils`; verifier PASS 10451, 87 PEX, ESP sha256 `de17bf36fab09502f51dca402c8624ebf6711e60485c442d86a5a5615624b562`, ZIP sha256 `ffef40f32692aac6f4678fd046e5f527af80ddbe33d561b07357856c1cf42c5d`. Unverified in game (TESTPLAN AS11-AS16).

0.3.188 (`goo-vibrating-implant`, 2026-11-30): removed pre-branch backward-compatibility work (MCM page-version rebuild, old-save MCM test, old-save menu-index workaround); saves made on `main` (0.3.179) load without migration; verifier PASS 10426, 85 PEX, ESP sha256 `28ce749d0022dd7fb3dfa01519312be62226938cd6c2724e8a0c3305649edf21`, ZIP sha256 `d319b055795e38f46d7eee08d514e0cdd9849d5b72948868425d358d13a703c4`. Unverified in game (TESTPLAN AM/AS/IM/MC).

0.3.187 (`goo-vibrating-implant`, 2026-11-30): review-3 fixes: the shock cooldown now runs after the real delta is computed, the Pet completion race checks `_completing`, MCM removals use parallel lists instead of one slot, the nine Autonomous gear slots are pinned in the verifier, and the implant/Autonomous docs and packaged test plan are current; verifier PASS 10426, 85 PEX, ESP sha256 `28ce749d0022dd7fb3dfa01519312be62226938cd6c2724e8a0c3305649edf21`, ZIP sha256 `bedf94709eb7c0bc88e64d2387bf5e003f09a336c76bd203dfedef7378184781`. Unverified in game (TESTPLAN AM/AS/IM/MC).

0.3.186 (`goo-vibrating-implant`, 2026-11-30): review-2 fixes for the Autonomous Master and Dwemer Implant, text-only strength labels, deferred MCM removals, read-safe cooldown, Pet safety abort, gear timing/backoff, denial re-roll, kept-belt Favor at activation, and the 2x orgasm constant; verifier PASS 10424, 85 PEX, ESP sha256 `39f309f9f114bc36c7ffbda6459e5a008a5327906cb0defe5b64235cfda2f81d`, ZIP sha256 `7c5c4dbed22253732ab9ae194109a1eed6670264710f93a31659407aa60979d4`. Unverified in game (TESTPLAN AM/AS/IM/MC).

0.3.185 (`goo-vibrating-implant`, 2026-11-30): Dwemer Implant rename/Centurion Core model; Autonomous Master's Steel set, separate plugs/genital and nipple piercings; mandatory belt/plugs/piercing, optional 100-Septim gear with belt/bra/full-set Favor; always-on contract prevention and Auto-shock; denial-until-blocked, task popup/grace, Status Back; MCM implant and individual gear removal; jail/duplicate cleanup. Verifier PASS 10328, 85 PEX, ESP sha256 `77956c63a4bf762f26eb458257c068a422db8402a34d89f83ec1c7f815dcf12c`, ZIP sha256 `c49cbd7a2c2e42abb6fd1fd24cb6fdcd23ab20a3a6a4369738fa3a8224bf8459`. Unverified in game (TESTPLAN AM/IM/MC).

0.3.184 (`goo-vibrating-implant`, 2026-11-29): Autonomous Master review fixes (real Pet mark mesh, one-driver re-entrancy-safe tick, load ownership, Conditional script, player-only Warded hold, Set strength/belt vibration/tease pacing, MCM versioning, verifier/docs/test-plan corrections); verifier PASS 10034, 84 PEX, ESP sha256 `d4e6a52da8278dc69020bca990d220a4b27a128a997f22010b07df18a70827dc`, ZIP sha256 `5553adec6518825e9451f1ff67efdde2395c0a7d5f693b2a34e1d8b6dfc6bc7e`. Unverified in game (TESTPLAN AM1-AM12, IM1-IM14, MC1-MC14).

0.3.183 (`goo-vibrating-implant`, 2026-11-29): the Autonomous Master contract (options, strictness, confinement, six directives, denial/release credits, the optional belt with UD-widget plugs, Warded holds and bonuses, the Pet suit/mark, the reward and the MCM page); verifier PASS 10031, 84 PEX, ESP sha256 `5cc4cb60bff8e8fa53e05271edabcaea05cbb448f2c926902cf5b65b34434052`, ZIP sha256 `f4a876810286da1e25e3bd9a1c18cc0ab77eed2e2350ec06bd92b81f0aa07bd7`. Unverified in game (TESTPLAN AM1-AM12).

0.3.181 (`goo-vibrating-implant`, 2026-11-29): the SkyUI MCM (Implant, Quests and Debug pages), the one-second implant ticker, both Nicole waits (3 and 4 days) and the implant review fixes; verifier PASS 9749, 81 PEX, ESP sha256 `b1e40c9c45f52facaf35be5f8e4d571914e94d9d80e63a1565bd1a9fe7091ead`, ZIP sha256 `8bb2388b0c026f34dde9e6758651828844fbdbd531b1115d7cd7524b53a60c9a`. Unverified in game (MC1-MC12, IM1-IM12).

0.3.180 (`goo-vibrating-implant`, 2026-11-29): the slotless Goo Vibrating Implant, console-only, with Manual, Auto relief (max orgasm-rate vibration that stops on orgasm), Auto shock (3 s cadence) and Denial (always prevents orgasms, 90%/50% edge cycle); a worn chastity belt seals removal and controls while the active mode keeps running; verifier PASS 9723, 79 PEX, ESP sha256 `f5b22260d727a5dbc2137e569c43c5ddedeed4add5f2fc57b8255e39b5ee7f90`, ZIP sha256 `0e9e0fbd628418ab36834755a0a84c8d6a9d6b19e9ab3f2c92a8b86d9305558a`. Unverified in game (TESTPLAN IM1-IM12).

0.3.179 (`main`, 2026-11-28): the theft recovery's inventory re-equip sets `UD_ignoreEvent` 0x111 around UD's `EquipItem`, so UD no longer logs its harmless "already in inventory. Aborting" warning; verifier PASS 9679, 78 PEX, ESP sha256 `766ecb8010f896bb934f78fbbbd49cbb86cf311a0d13ae0d4cebf226746a4f7e`, ZIP sha256 `d65b788e93b42fa7ee8f62ae4329ddecf44544213b3d085e3711c0f6d434b36a`. Unverified in game (TESTPLAN E9, SM16).

0.3.178 (`main`, 2026-11-28): review fixes for 0.3.177: the theft-recovery re-apply obligation is stored in `RecoveryRestoreKey` across updates and a save, and `WearNicolePiece` re-equips the pulled inventory item when the rendered copy stayed worn; verifier PASS 9679, 78 PEX, ESP sha256 `766ecb8010f896bb934f78fbbbd49cbb86cf311a0d13ae0d4cebf226746a4f7e`, ZIP sha256 `27745469240af8e23a3dd49b7fd85e6abfc49a6702caa34b056f48c772fe45e9`. Unverified in game (TESTPLAN E9, SM16).

0.3.177 (`main`, 2026-11-28): review fixes for 0.3.176: the theft-recovery queue passes `allowDuplicate = True` on all four parallel lists, and `ResumeNicoleReturn` rebases a pending notice and drops `_hoodLingerAt` on load; the journal cap is `StartMaxAttempts` and the guard makes 20 start calls; verifier PASS 9679, 78 PEX, ESP sha256 `766ecb8010f896bb934f78fbbbd49cbb86cf311a0d13ae0d4cebf226746a4f7e`, ZIP sha256 `a65453eef46f0cefed37e52b50534de81a38ff214e8ae152f26da12d429d3b2c`. Unverified in game (TESTPLAN E9, RL14, SM16).

0.3.176 (`main`, 2026-11-28): the full Papyrus review fixes: a stored deadline plus a load recovery for Nicole's stage-40 return, the guard poll re-armed on load, a 0.05 h game-time floor, a repair generation guard, per-device removal-in-progress bookkeeping (lock records survive an aborted removal and the belt's stale-unlock cleanup drops them), deferred-dialogue notices, an honest retry for Nicole's rejected devices, a deferred theft recovery, and the Evolution/Start and guarded-fit fixes. Verifier PASS 9679, 78 PEX, ESP sha256 `766ecb8010f896bb934f78fbbbd49cbb86cf311a0d13ae0d4cebf226746a4f7e`, ZIP sha256 `38f1320b48e93777259d0ad175554f43ed38f111df1ead4e13fd845bd4229744`. Unverified in game (TESTPLAN RL8-RL15, SM16).

0.3.175 (`main`, 2026-11-28): a worn heavy-bondage or gag keyword that no device can be named for stops blocking the fit after 10 s (it hid the Warded pieces' arms release after another mod's armbinder was removed); the Warded repair defers a gag/arm restraint while a named foreign device of the same kind is worn; new `ForeignUnnamedTimeoutSeconds` and `RepairDeferredKey`; verifier PASS 9680, 78 PEX, ESP sha256 `1e055a07537605dfd5e06a85da6fa08ccbf7e9aa26a97fee1f545a7d8eaa95a6`, ZIP sha256 `d6bf807b8ae8a120a8ac510e69eb29a1e242bdb7e7f7677ee4d2f0239246485f`. Unverified in game (TESTPLAN BM24, SM10d).

0.3.174 (`main`, 2026-11-28): the Soul-Goo catsuit leaves alone a plug or piercing a worn put-back cover (belt or bra) blocks, so the catsuit and the cover no longer loop (catsuit removes, belt re-locks, repeat; 2026-11-28 log); new `IsHeldByWornCover` and `IsPutBackPending`; verifier PASS 9680, 78 PEX, ESP sha256 `1e055a07537605dfd5e06a85da6fa08ccbf7e9aa26a97fee1f545a7d8eaa95a6`, ZIP sha256 `4c0cf19e9d51253e1af36fb8ec7b5e5623845b2ca8b385b968af456468f24625`. Unverified in game (TESTPLAN S7b, SM10c).

0.3.173 (`nicole-external-voice`, 2026-11-28): the Warded pieces' Special menu (`GooBelt_WardedSpecialMsg`, all five pieces and the helper menu) offers "Remove gag for an hour" and "Release arm bindings for an hour" again, seven buttons, with the shared menu's visibility rules (`CanRemoveGag` / `CanReleaseArms`), allowed during a lockout, plus the minutes-left notices, so the invisible binding is releasable from the cuffs' menu; verifier PASS 9680, 78 PEX, ESP sha256 `1e055a07537605dfd5e06a85da6fa08ccbf7e9aa26a97fee1f545a7d8eaa95a6`, ZIP sha256 `23050d3ac8e16e5f9195a9db4e8a0cafeeaddaf1ddd1dfb69011437ba70edfa4`. Unverified in game (TESTPLAN SM9, WS2, BG3, BM10).

0.3.172 (`nicole-external-voice`, 2026-11-28): bondage mode waits for another mod's gag to come off instead of pushing it off, like the arm restraints ("The goo cannot reach your mouth through that." once per device); `PushOffDevice` removed; verifier PASS 9678, 78 PEX, ESP sha256 `9c40c6e670240250c2ad5a94fdb61ccc317a60273693ab90b4fee21a94aed2bb`, ZIP sha256 `78503c7347da3a8d89b6762835269e6aa3cc910e3fb79367732e9c28b60fc6ed`. Unverified in game (TESTPLAN SM9b, SM13b, BM6, BG10, TW11, TW12, RL3).

0.3.171 (`nicole-external-voice`, 2026-11-28): the legacy Black Soul-Goo Panel Gag, its records (`0x0008AB`/`0x0008AC` retired), script and migration are removed (saves from before 0.3.170 with a worn panel gag are unsupported); the bondage monitor's combat pass now runs on its own update, not on the combat effect's thread, and logs pass and wake traces, and always leaves a wake pending after combat so the gag and arms are refitted (observed in 0.3.170: not refitted for 2 minutes after a combat that ended mid-removal); Nicole's release reply says "...your arm restraints and gag." (re-voiced). Verifier PASS 9677, 78 PEX, ESP sha256 `9c40c6e670240250c2ad5a94fdb61ccc317a60273693ab90b4fee21a94aed2bb`, ZIP sha256 `3b531cf924058761563f49ccc3f1d60c723a266efcb5ccf6dfb14937349450e8`. Unverified in game (TESTPLAN SM9b, SM9d, SM9e, BG19).

0.3.170 (`nicole-external-voice`, 2026-11-28): bondage mode fits a large ball gag in the catsuit's color, shared with Nicole, removed in combat with the arms and removable for an hour from one shared Special menu (the Warded menu loses its arms button; the panel gag and its plug are retired, the records removed in 0.3.171); Heavy armored Soul-Goo pieces weigh 40/6/6/6; Nicole's release reply names "your gag" (re-voiced). Verifier PASS 9743 checks, 79 PEX, ESP sha256 `14faadb079555f69bf95f75d1d0c0183d3e95e02916d029dbfb6bfe01ad04c87`, ZIP sha256 `5d091825240503ae25d81cd75f29e189c34205f676d795cf53f433a7c8391fc1`. Unverified in game (TESTPLAN SM9, SM9b-SM9d, SM11, SM8).

0.3.169 (`nicole-external-voice`, 2026-11-28): Nicole leaves the Warded bra off in her Soul-Goo and Red outfits, as her line after The Pure Goo Belt says; unverified in game (TESTPLAN PG8, PS9, NR28).

0.3.168 (`nicole-external-voice`, 2026-11-28): Nicole wears a belt and a bra under her robes at every stage (Goo-Steel from Goo Protection stage 70, Warded from the Warded stage), hidden by DD NG's hider; unverified in game (TESTPLAN P5b, E9).

0.3.165 (`nicole-external-voice`, 2026-11-27): our locked devices are moved straight back out of the jail chest (`GooBelt_EquipScript.OnContainerChanged`), and the Warded repair keeps the best copy (`RemoveWeakestCopies`); unverified in game (TESTPLAN TM5c).

0.3.164 (`nicole-external-voice`, 2026-11-27): tempering survives the jail (per-actor temper record, `SetWornTemper`/`GetMaxTemper`), the sync re-equip is verified and hides Devious Interests' keyword for the catsuit; unverified in game (TM5b).

0.3.163 (`nicole-external-voice`, 2026-11-27): the tempering DLL is now Papyrus natives only (no threads, tasks or event sinks) and the sync runs in `GooBelt_SoulGooPlayerAlias`; unverified in game (TESTPLAN TM1-TM8, SM11b).

0.3.160 (`nicole-external-voice`, 2026-11-27): optional armored Soul-Goo tempering (SKSE plugin `GooBeltNative.dll` plus the ESL recipe plugin `GooBelt - Tempering.esp`, one FOMOD option, off by default in 0.3.160, selected by default from 0.3.161); GooBelt.esp and the scripts unchanged from 0.3.159; verifier PASS 9679. Unverified in game (TESTPLAN TM1-TM8, SM11b).

0.3.159 (`nicole-external-voice`, 2026-11-27): 0.3.153-0.3.159 bring faster restraint removal, the jail repair of lost rendered copies, bondage-mode engages over another mod's devices, the removal of PlayerLocks and tempering, and the review fixes (repair judging, loose arm restraint cleanup, stray-item rule). Unverified in game: the jail repair (TESTPLAN SM10d, JR1-JR3); history is in `git log`.

0.3.152 (`nicole-external-voice`, 2026-11-27): Nicole voiced for Devious Lore, SexLab Romance, Unforgiving Devices and NFF dialogue (all 260 lines, optional installer packs except UD; guard-failed takes listened to and accepted); gagged-noise lines play at 60% volume (`gaggedGain`); verifier PASS 9664, 534 voice files. Unverified in game: the packs play (TESTPLAN NV17).

0.3.149 (`nicole-farmhouse-no-home`, 2026-11-27): no spouse-house choices for Nicole (her farmhouse never becomes a player home) and a no-house line that keeps her at the farmhouse; her outfit stays visible while bound (zad_NoHide removed); one mood per uninterrupted speech, enforced by the verifier; verifier PASS 9654, 77 PEX, ESP sha256 `abce8226a0995b739af1678ee2f4cb10556a9a6d67315e62b0139c5dba8eb550`. Unverified in game: the no-house and has-house post-wedding paths (NR15-NR17), her outfit while bound with the "naked NPCs when bound" hider setting (NR36), the re-voiced Elope lines.

0.3.148 (`soul-goo-catsuit-blocks-belts`, 2026-11-26): the Soul-Goo catsuit pushes off forced chastity belts and bras, The Pure Goo Suit stage 50 advances before the suit removal (no speech replay), and every Nicole speech keeps one voice mood (39 lines re-voiced); verifier PASS 9668, 79 PEX, ESP sha256 `016ea095162bcdb45bb02991578cc48de280059b922a286ec8fc7bb1c04272cf`. Unverified in game: belt and bra push-off (TESTPLAN S4b, SM10c), no replay during the removal, the re-voiced lines (listen).

0.3.146 (`nicole-new-look`, 2026-11-26): Nicole's new look (vanilla hair, re-exported FaceGen) and the farmhouse interior door owned by her household; verifier PASS 9646, ESP sha256 `90fa84b7abaa9331f19089cd1d6012d3922042473f914328707560e1670ba07c`. Unverified in game: her new face renders without a dark-face mismatch.

0.3.145 (`nicole-blocking-quest-lines`, 2026-11-25): Nicole's seven quest-progress lines are prompt-less Blocking topics and her follower quest's favor and gagged-talk starting INFOs step aside at those stages; verifier PASS 9646, 79 PEX, 275 voice files, ESP sha256 `cd70fc459729cef15bbd78c9404496a710f82def38fa5b247ca70d0680dd13ba`, ZIP sha256 `78cd101ac5409892997cc01f52f8af1e95c5bbb50a683422ab24882e219e8d21`. Unverified in game: the Blocking behavior (TESTPLAN PG14-PG15 and the other six lines).

Nicole's Ring is built on `nicole-marriage` and packaged as 0.3.143 (2026-11-25): verifier PASS 9624, ESP
sha256 `3a77a6a69d9584917804b24767b461af1003fa5ea69a77959b0a3e75a3002d2b`, ZIP sha256 `804118110c0dce1b193ebc321a51740fea00dd821dbf4fce3a00439de090c4cc`, 79 PEX, 272 voice files. 0.3.143 applies review fixes (a mid-run `EquipNicoleSet` call is re-run, no stale off bark). 0.3.142 makes the ring show the controls with `Message.Show` (UD's special-menu box crashed UDNative). 0.3.140 adds Nicole's gagged talk (a gated Blocking branch with a muffled greeting and four essential choices; its six voice takes failed the speaker guard and are accepted pending a listen; NR43). 0.3.139 removes the ring follow-up, opens the controls straight from the ring's Special button, wears Nicole's Soul-Goo belt in her Color and applies her gag expression from script. 0.3.138 adds Nicole's bondage mode
(a Bondage toggle in the ring's device menu: a large ball gag and an arm restraint in her Color, arms freed in combat and bound again after, cleared on divorce), the
post-wedding rehire fix and the Color round's controls. 0.3.134 fixed the 0.3.133 in-game bug
(the Elope chain played on any talk): the four chain and farmhouse branches are plain, not Blocking; 0.3.135 also gates every chained INFO and the farmhouse INFO like vanilla. Nothing in Nicole's Ring is
play-tested: TESTPLAN NR1-NR43, NR-W1-NR-W6 and the deferred P2 probes NR-P1-NR-P5 in `docs/testplan-full.txt`, smoke SM15
in `packaging/TESTPLAN.txt`. One reviewer pass run (2026-11-25), findings applied. Unverified in game: DD's gag and heavy bondage on an NPC (speech, a bound follower still following, the gag's mouth: NR42).

## Feature status

- [x] **Tooling spike:** Mutagen generation/read-back, Mono+Wine Papyrus compile,
  and the UD/DD/Devious Curses API surfaces were inventoried.
- [x] **Goo-Steel Chastity Belt:** the Goo-Steel belt, female-only Lustrous Black
  appearance, quest-tag removal gate, Soul Key, and in-game tests are complete.
- [ ] **"Goo Protection" quest:** core dialogue, stages, journal shortcut, goo test,
  key sale, belt visuals, Nicole's NPC and the CK farmhouse are implemented. Open: in-game
  acceptance only ("Open work" below).
- [ ] **Goo-Steel Chastity Bra:** post-quest optional bra unlocked by Nicole at
  stage 70+ (`docs/spec/devices/goo-steel.md` "Goo-Steel Chastity Bra"). Open: in-game acceptance.
- [ ] **Warded set, Goo Evolution and Trapped in Wards (`docs/spec/devices/warded.md`):**
  - [x] Warded Goo-Steel belt, bra, collar and both cuffs with procedural rune textures.
  - [x] Non-consuming Devious Curses ward charm and the shared removal lockout.
  - [x] Five Warded forge recipes gated by `GooBelt_WardedRecipesUnlocked`; the Soul Key costs a
    filled Black Soul Gem.
  - [x] Goo Evolution quest (offer, fitting, quest lock, exposure, evolution, analysis,
    completion, recipe unlock, Nicole's Warded set) and the Trapped in Wards quest.
  - [ ] In-game acceptance of all of the above ("Open work" below, `docs/testplan-full.txt`).
  - [ ] Evolution threshold (and the other tunables) in an MCM.
  - [x] Batch C (0.3.93): Warded Special menu to extend the lockout, 30-day lockout cap
    (`docs/spec/devices/warded.md` "Removal lockout"); needs play-testing (TESTPLAN WS1-WS8).
  - [x] Batch A (0.3.94): Soul-Goo panel gag and `GooBelt_BondageMonitor`; built, superseded in 0.3.170 by the large ball gag
    (`docs/spec/devices/bondage-mode.md` "Soul-Goo Large Ball Gag (bondage mode, part 1)"; TESTPLAN SM9b-SM9e). The BG1-BG12 plug tests are obsolete. Since 0.3.95 the gag comes only from bondage mode.
  - [x] Batch B (0.3.95): bondage mode (`docs/spec/devices/bondage-mode.md` "Bondage mode (part 2)"), built; needs play-testing (TESTPLAN
    BM1-BM23). Engaged from the Warded pieces' Special menu; since 0.3.170 "Release arm bindings for an hour" and
    "Remove gag for an hour" are on the shared `GooBelt_BondageSpecialMsg` of the gag and each arm restraint (Soul-Goo armbinder/boxbinder/butterfly, or the nameless
    binding when the Warded cuffs tie the arms; UD opens it directly in inventory-disabled mode); since 0.3.173 the Warded pieces' menu offers "Remove gag for an hour" and "Release arm bindings for an hour" again (all five pieces, same rules).
  - [x] Batch 0.3.170: large ball gag shared by the player and Nicole (records `0x000AD6-0x000ADB`, FormList `GooBelt_BondageGags`), combat and manual removal,
    shared Special menu, plug logic removed, legacy panel gag kept for migration (removed in 0.3.171); Heavy armored weights 40/6/6/6. Needs play-testing (TESTPLAN SM9, SM9b-SM9d, SM11, SM8).
  - [x] Batch 0.3.171: legacy panel gag and migration removed; combat pass on the monitor's own update with pass and wake traces and a guaranteed after-combat wake; release line "...arm restraints and gag." Needs play-testing (TESTPLAN SM9d, SM9e, BG19).
- [ ] **Soul-Goo set (`docs/spec/devices/soul-goo.md`):** the Black set built in 0.3.85 (2026-11-13); the armored Heavy/Light sets in Black, Red and White (0.3.103-0.3.106) and the Red/White bondage restraints (0.3.104) are built; in-game acceptance open (TESTPLAN S1-S9, EN1-EN8, AR1-AR9, BC1-BC8, DI1).
  - [x] Batch A: five items (DD Black Ebonite sources, keyword blocking), `CheckConflict` override
    across our families (Soul-Goo belt vs other belts refused), verifier assertions.
  - [x] Batch B: covered devices (zero lock accessibility, no struggle/cut, restore, re-apply on
    re-lock) and the put-back re-lock stripping the catsuit's keywords.
  - [x] Batch C: `GooBelt_SoulGooMonitor` (remove monitor-blocked devices, quest items exempt).
  - [ ] In-game acceptance (Open work, "Black Soul-Goo set").
- [ ] **The Pure Goo Belt (`docs/spec/quests/the-pure-goo-belt.md`):** implemented in 0.3.110
  (quest, prototype belt, goo test, refit, doubled threshold, release and recipe, Nicole's Soul-Goo outfit,
  cover lists). In-game acceptance pending (TESTPLAN PG1-PG13).
- [ ] **The Pure Goo Suit (`docs/spec/quests/the-pure-goo-suit.md`):** implemented in 0.3.117 (recipes in 0.3.116). Ruin field test with Nicole as a temporary companion, her Red Light
  Soul-Goo outfit, 24 armored Soul-Goo forge recipes, Nicole as a vanilla follower.
  - [x] Probes of `Skyrim.esm` and the vanilla sources (recorded in the spec and Verified facts); the claims that remain unverified are in Active known-unknowns.
  - [x] Build: quest, ruin aliases, companion packages and timers, dialogue, outfit state, recipes, follower.
  - [x] 0.3.118 play-test fixes: ruin name in the objective (`StoresText`), no marker on the Visit objective, "Let's go.",
    the player's spare suit (Nicole's Spare Soul-Goo set, `0x000965`-`0x000970`), her hood only while companion state > 0,
    and her own quest-unique devices (`0x000971`-`0x00098A`) so UD's help menu can no longer unlock them.
  - [ ] In-game acceptance (TESTPLAN PS1-PS25).
  - [x] 0.3.123 location comments as a follower (spec "Location comments"): three Story-Manager commentary quests
    (`0x00098E`-`0x0009A2`, one-line scenes, 12 lines) and the `WIFollowerCommentNode` override, Serana-style.
  - [ ] In-game acceptance of the location comments (TESTPLAN LC1-LC6).
- [ ] **Packaging and walkthrough:** FOMOD, release workflow, and walkthrough.
- [ ] **Nicole's Ring (`docs/spec/quests/nicoles-ring.md`):** spec written; not built.
  - [x] Research: vanilla/HearthFires marriage flow, spouse lines, slot survey, UD ring device, NFF, Devious Curses
    follower selection and lock-source detection (findings and evidence in the spec).
  - Batch rules: each build batch brings its own records, scripts, verifier assertions (in a new
    `Verify/NicoleMarriageVerifier.cs`, except B1) and voice lines (`tools/voice/nicole-moods.tsv`), runs
    `tools/quick-check.sh` once, and ends with one packaged `0.3.13x` build. The voice-manifest check probably fails a
    Nicole INFO without audio (reasoned, unverified), so voice cannot wait for the last batch. The next free FormID is
    `0x000A05`.
  - Decisions (2026-11-24): the protection watcher starts when the quests first put the Warded collar on her, not at the
    marriage; the menu's "Wards" choice switches only the watcher; turning the wards back on does not sweep devices
    locked meanwhile; divorce turns the wards back on; menu choices made while she is away apply on her next `OnLoad`.
  - [x] **P1 — headless probes (done 2026-11-24; results in `docs/nicoles-ring-probes.md`, facts under "Nicole's Ring probes" below)** (Mutagen dumps of the vanilla, HearthFires, Kallax and NFF plugins; record results in the
    spec and in Verified facts). If a check fails, the next step is in parentheses.
    - [x] Break-up quest `07431B`: how its love-interest alias fills and when it starts after a failed wedding. Result: external alias to
      courting alias 0, no conditions, started by `CHRR` when wedding stage 200 sets rank -2; Nicole fills it, so the vanilla topics are used.
    - [x] Alias fill conditions of the courting (`074793`), wedding (`07404E`) and post-wedding (`021382`) quests for a
      runtime-faction love interest. Result: courting alias 0 has none (`ForceRefTo` only); wedding and FIN need `GetInFaction(PotentialMarriageFaction) == 1`.
    - [x] Kallax's "How are the kids?" topic: quest, branch, conditions and SharedInfo use, as the template for ours. Result: installed; own `TopLevel` branch, prompts on the INFOs, SharedInfo, no fragment.
    - [x] HearthFires house-choice and move-later fragments, and the `CCHouseTopic01`-`20` INFOs: the exact fragment code to
      copy, the condition lists, and which plugin owns the CC topics. Result: `HearthFires.esm` owns the CC, homestead topics and the winning INFOs of the Skyrim topics; `Update.esm` owns none. `0C57E4`/`0C57E6`/`0C57EC` are not choices.
    - [x] Wedding scene `074791`: which phase waits on the vow line, and whether it has a timeout. Result: phase 8 on action 9; no timers, so a voiceless line should not stall (reasoned, unverified); the vow file stays shipped.
    - [x] Vanilla cooking TIF: its daily limit, which we copy. Result: the INFO reset field (24), not script; the fragment only adds `FoodMarriageMeal`.
    - [x] `02137B` hello INFOs: confirm which are the store announcement, so we leave those out. Result: `0479F5`, `0CCD5A`-`0CCD5F`; `0C5D0B` and `0C644A` are plain greetings.
    - [x] EditorIDs of every vanilla/HearthFires quest whose topics we override (for `VoiceManifest.VanillaQuestEditorIds`). Result: table in `docs/nicoles-ring-probes.md`.
    - [x] Master change: adding `HearthFires.esm` between `Dawnguard.esm` and `Dragonborn.esm` regenerates cleanly.
      FormIDs keep their local indexes, and the master order matches the load order. Result: PASS 7230 once a record references the master (Mutagen drops an unreferenced master); object IDs unchanged, file-index byte 8 to 9.
    - [x] `zadLibs.LockDevice` with an inventory item the actor does not hold: adds it or fails. Result: adds it (`zadLibs.psc:391-393`, UD's patched copy `zadlibs_UDPatch.psc:121-123`), so `WearNicolePiece` needs no `AddItem`.
  - [ ] **P2 — in-game probe build.** Deferred (2026-11-24): no game on this host; each check is folded into the final
    play-test, and the batches were built on the spec's assumption with the listed fallback. A throwaway debug ESP or console script, not packaged; write TESTPLAN NR-P steps.
    Each check and what we do if it fails:
    - [ ] Slotless UD ring on the player: equips, shows UD's menu with the Special button, survives a save reload, and isn't
      stripped by UD undress or SexLab. (If it fails: an invisible slotless plain ring whose menu opens from a lesser
      power.)
    - [ ] Ring finger visual: an art object on a finger node, following the Jewelry Limiter 3.0 tutorial. (If it fails: no
      visual on the hand.)
    - [ ] NFF Wait keeps Nicole a player teammate. (If not: also count `nwsFF_WaitFaction` time, using its runtime form.)
    - [ ] NFF outfit reset on dismiss, and whether `EquipNicoleSet` recovers.
    - [ ] Arrival stamp: trading a device through DD's container path and UD's in-menu equip prompt both stamp before the
      lock event. (If not: add a ContainerMenu-close check.)
  - [x] **B1 — protection watcher** (4bc97d3, 0.3.131 packaged in a worktree, not released) (independent of the marriage; changes the earlier features' behavior, so it ships and is
    play-tested first).
    - `GooBelt_NicoleScript`: an inventory event filter for `zad_InventoryDevice` and `OnItemAdded` stamping items from the
      player while the ContainerMenu is open (StorageUtil `GooBelt_PlayerGiven`); stale stamps cleared on load.
    - Listeners for `UDEvent_DeviceLocked` (wearer Nicole) and `DDI_DeviceEquipped`, active while the collar is due
      (`IsWardedSetDue` or a later set) and the wards flag (StorageUtil, default on) is set. Skip `zad_QuestItem` and
      events during `EquipNicoleSet`/`SetNicoleHood`.
    - The reject queue (`RegisterForSingleUpdate`): wait out `IsUdBusy`, UD `unlockRestrain(False, True, False)` or the
      DD `UnlockDevice(..., destroyDevice = true)` fallback added to `GooBelt_Utils.RemoveDeviceWithRetries`, destroy the
      leftover item, notify. That helper is shared, so re-run the Warded and Soul-Goo removal tests.
    - Verifier: the script properties the watcher needs are filled.
    - **Accept:** a Devious Curses follower curse or a console-script lock on Nicole is removed with the notification; a
      device traded to her is kept; her own set changes are untouched. Earlier test plans gain this check.
  - [x] **B2 — timer and proposal.** (d4afe45)
    - `Records/NicoleMarriage.cs` (new): quest `GooBelt_NicoleMarriage` (hidden, start-game enabled) with Player and
      Nicole aliases, and the proposal topic with its three choices. Vanilla factions and quests go in
      `Data/GameForms.cs`.
    - `GooBelt_NicoleMarriageScript.psc` (new): the state int, flags and 14-day teammate timer (hourly tick plus the load
      hook on a Player alias script). `TIF_GooBelt_MarriagePropose`/`Decline`: the runtime factions
      (`PotentialMarriageFaction`, `JobMiscFaction`, `MarriageAskedFaction`), the courting alias and stage 20, the gag
      notice, the declined state.
    - `Verify/NicoleMarriageVerifier.cs` (new): quest flags and aliases; the proposal conditions; every INFO has
      `GetIsID` Nicole, at least one response and legal line lengths; her NPC record lacks `PotentialMarriageFaction` and
      `JobMiscFaction`.
    - **Accept:** after 14 teammate days the proposal appears; accepting it shows Maramal's booking line with no amulet.
  - [x] **B3 — wedding and spouse lines.** (3d3e52e, fa125a4)
    - Add the `HearthFires.esm` master (`GameForms.Masters`); verifier asserts the master order.
    - One override helper (the `DialoguePureGooSuit.cs` dismiss-override pattern: copy the winning header, drop copied
      INFOs) for every vanilla and HearthFires topic in the spec: courting hellos, wedding blocking, break-up topics
      (with the hurtful-choice spurn), the post-wedding greeting with the ring lines, player-house and CC-house choices,
      "Stay at your farmhouse for now", moving later, greetings, cooking, goodbye, kids, wedding-with-children,
      kidnapping and skeever lines. Fragments copy the P1 code.
    - Wedding tracking in the quest script: while the wedding quest runs, a few-second `RegisterForSingleUpdate` check
      (the hourly tick misses stage 10) for the gag notice, the `EquipNicoleSet` re-run after each dismiss, and re-hire
      through `DialogueFollower.SetFollower`; whether she follows is snapshotted on every tick while the wedding is booked.
    - `VoiceManifest`: the new vanilla quest EditorIDs, and output under `Skyrim.esm/` for the vow file (today it only
      writes `GooBelt.esp/`).
    - Verifier: each override holds only our INFOs, mirrors the vanilla conditions minus the voice-type check, and has the
      right fragment script; the farmhouse choice has no `MoveSpouse`.
    - **Accept:** a full wedding run with Nicole voiced throughout. Lover's Comfort works while she follows and with the
      farmhouse choice. There's no store income.
  - [x] **B4 — the ring.** (37fcacd; finger visual not built)
    - `GooBelt_DeviousRing` keyword (`Items/Keywords.cs`); the slotless ring pair through `DeviceFactory` (`NoLocks`,
      `zad_QuestItem`, sealed, Special menu; no biped flags on the ARMO or ARMA); the visual only if P2 passed.
    - `GooBelt_RingRenderScript.psc` (new, extends `GooBelt_DeviceRenderScript`): the "Nicole's devices" Special button,
      gated on the controls-unlocked flag. The post-wedding fragment locks the ring through the quest script
      (`RegisterForSingleUpdate`, `FitDeviceAndWait`); the authorized-removal path for divorce.
    - The "I really love the ring" topic with its follow-up, and the controls-unlocked flag.
    - Verifier: no biped flags, `zad_DeviousDevice` = `GooBelt_DeviousRing`, the keywords and seal flags.
    - **Accept:** the ring locks after the ceremony, can't be removed, and the button appears only after the conversation.
  - [x] **B5 — device controls.** (b44a8ae; B6 merges the arm and leg cuff groups to keep the main menu at 10 buttons)
    - New Nicole-only `SoulGooBelt` and `GooSteelBra` copies in `Items/NicoleDevices.cs`; the menu MESGs in
      `Records/RingMenu.cs` (after `WardedMenu.cs`); the bark topics.
    - `GooBelt_QuestController`: a first `EquipNicoleSet` branch that reads the `GooBelt_RingCtl_<Group>` choices once the
      controls unlock; `IsNicoleSetPiece` and `IsHoodDue` follow the choices (else `OnItemRemoved` theft recovery pulls a
      removed piece back); `WearNicolePiece` relies on `LockDevice` adding a missing inventory item (P1 verified); the change queue with the
      `IsUdBusy` guard. Choices made while she is away are stored and applied on her next `OnLoad`. The Wards choice
      flips the B1 watcher flag only.
    - Verifier: the new pieces carry the same flags as the existing thirteen; the MESG button counts and the
      collar entry (removed in the Color round: no collar button or bark).
    - **Accept:** every choice applies and survives reload and dismiss, including choices made while she is away; she
      wears her best armor when the catsuit is off; the collar can never be removed; wards off lets a curse through and
      wards on again keeps it but blocks the next one.
  - [x] **B6 — the NFF paths.** (066bc26 cuffs-group menu fix, a5cb0bd NFF paths; divorce detection runs only with NFF installed)
  - [x] **B6b — forcegreet line chaining.** (88bdb0d) A force-greet plays only the first line of a multi-line INFO (`Data/FormIds.cs:121-122`),
    so the post-wedding `02E118` INFO, its children variant and the Elope INFO become one-line INFOs chained with `InvisibleContinue`.
    - All NFF use guarded with `Game.GetModByName("nwsFollowerFramework.esp") != 255`.
    - Elope: detection on the tick, on load and on location change (`OnLocationChange` on the Player alias); the
      forcegreet package on the Nicole alias (copying `07D3A8`) with its lines; then the ring lock.
    - Divorce: the lines, the authorized ring removal, choices cleared, the wards turned back on, `EquipNicoleSet` restores
      the stage-based set.
    - Verifier: the forcegreet package flags (MustComplete, OncePerDay) and alias.
    - **Accept:** Elope and Divorce behave as specified; without NFF nothing NFF-related runs.
  - [x] **B7 — integration.** (0.3.132 packaged 2026-11-25)
    - Generate any voice lines still missing; TESTPLAN NR1-NRn in `docs/testplan-full.txt` and the shipped smoke test.
    - Player-doc note: don't give Nicole an NFF outfit, and Lover's Comfort works only after a house choice.
    - version/build history in the commit message, and a packaged `0.3.x` build through `tools/build-package.sh`.
  - [ ] **In-game acceptance** (TESTPLAN NR1-NRn), including runs with and without NFF, and with and without
    Devious Curses follower curses.
  - [x] Farmhouse interior door (`001AED`) owned by `GooBelt_NicoleHouseFaction` instead of the vanilla
    `TownLoreiusFarmFaction` (`0284B8`) left from the Loreius copy (CK fix, 0.3.146).
- [ ] **Goo Vibrating Implant (`docs/spec/devices/implant.md`):** implemented in 0.3.180; console-only,
  slotless, any gender, permanent (removed only by an authorized script; an MCM action is planned).
  - [x] Records: `GooBelt_DeviousImplant` keyword (`0x000AF1`), inventory/rendered
    (`0x000AF2`/`0x000AF3`), empty ARMA (`0x000AF4`), Special and strength MESGs (`0x000AF5`/`0x000AF6`).
  - [x] `GooBelt_ImplantRenderScript`: strength 1-5 on UD's scale 10/25/40/65/85 with UD's rate
    formulas and DD vibration sounds (strength 3 = standard vibrating piercing); Manual (both
    rates), Auto relief (max 85, orgasm rate only, stops on orgasm, re-arms below 40 + 30 s),
    Auto shock (>30 arousal or >30% progress, visible shock every 3 s, no health damage), and
    Denial (both rates, always sets `eOfPreventOrgasm`, 90%/50% edge cycle with a single shock).
    A worn `zad_DeviousBelt` seals removal and all controls while the active mode keeps running.
    The Special menu header shows mode, state, strength, arousal and progress.
  - [x] Console install: `player.additem` + `player.equipitem`, or
    `cqf GooBelt_InitQuest InstallImplant`.
  - [ ] In-game acceptance (TESTPLAN IM1-IM14): registration/menu reachability, the four modes,
    Auto relief, the denial prevent-flag and edge cycle, the belt seal and save/reload.
- [ ] **MCM (`docs/spec/mcm.md`):** implemented in 0.3.181.
  - [x] Hidden SGE `GooBelt_MCM` with `GooBelt_MCMConfigScript`, a one-second `GooBelt_ImplantTickerScript` player alias, and
    the two ring confirmation MESGs.
  - [x] Implant page (strength, sound, relief/shock/denial tunables), Quests page (Warded lockout min/max/cap, Goo
    Protection return 3 d, The Pure Goo Suit research 4 d, Evolution/Pure Goo overrides), Debug page (install/stop implant,
    remove/install Nicole's Ring).
  - [x] Per-save `StorageUtil` settings read through `GooBelt_Utils`; the MCM compiles against the pinned `SRC_SKYUI` source. Saves made on `main` load without migration; earlier branch builds are unsupported.
  - [ ] In-game acceptance (TESTPLAN MC1-MC14), including without SkyUI.
- [x] **Autonomous Master (`docs/spec/devices/autonomous-master.md`):** implemented in 0.3.183 with review fixes in 0.3.184; the implant's Special menu entry (index 6,
  Back 7) opens the text-only contract, the mandatory belt and its built-in UD-widget plugs, the six directives, denial/release
  credits, Warded holds and bonuses, the Pet suit/mark, and the gold deactivation reward. The MCM page is part of the same batch.
  - [x] Records: belt pair (`0x000AFA`/`0x000AFB`), controller (`0x000AFC`), six MESGs (`0x000AFD`-`0x000B02`), pet suit
    pair (`0x000B03`/`0x000B04`), pet mark activator (`0x000B05`).
  - [x] `GooBelt_AutonomousMasterScript`: options, strictness/confinement, safety gate, sentence/Favor, directives, denial,
    release credits, Warded bonuses, belt, Pet, gold reward and StorageUtil state.
  - [x] `GooBelt_AutonomousBeltRenderScript` and `GooBelt_AutonomousPetSuitRenderScript`; the implant entry/status carve-out and
    tick delegation; the Warded hold in `GooBelt_DeviceRenderScript`; the MCM page.
  - [x] MCM debug triggers (0.3.198; trigger button 0.3.199): a selecting `Task to trigger` menu (random, each directive,
    denial, release) with a separate `Trigger selected task` button and `Cancel current task`, processed by the ticker
    after the MCM closes; cancel-and-replace without a penalty, danger gate kept, debug release spends no credit.
  - [x] Pet mark placement (0.3.199; 2,400-4,000 units since 0.3.222): forward arc, no HasLOS, PO3 navmesh snap, same-cell and
    reachable-distance checks; the pet suit's DD NG force-walk cap is ~20 units/s, so the crawl is 60-100 s inside the
    180 s timer.
  - [x] Gold completion reward (0.3.200): `Round((75 + 15 × PlayerLevel + 100 × ServedDays) × RewardMult)` gold, no forced
    orgasm at any contract end, and Favor-bought days credited to `ServedDays`; the Favor "Allow an orgasm" purchase stays.
    The 0.3.201 fixes add a `skyrim.esm` form fallback for pre-0.3.200 controller instances and credit the debug Complete's
    unserved remainder to `ServedDays`.
  - [x] Scripted conjuration effect (0.3.215; own spell 0.3.216): `GooBelt_Utils.CastConjureEffect` plays
    `GooBelt_ConjureSpell` around the player once per Autonomous Master action that adds new gear (contract seal, optional
    purchase, Pet start). Goo Evolution's belt transformation uses the same helper; physical fittings/formations and
    recovery paths are excluded (`docs/spec/conventions.md` "Scripted conjuration effect").
  - [ ] In-game acceptance (TESTPLAN AM1-AM19): options, early release while belted, strictness/confinement, danger pause,
    Pet/linger/abort, UD plug widgets, Warded hold/bonuses, the level/days gold reward (including Favor-bought days) with
    no forced orgasm, keyless belt removal, save/reload, the debug triggers and the conjuration effect.
- [ ] **Dwemer Control (`docs/spec/quests/dwemer-control.md`):** built in 0.3.204; in-game acceptance open. The visible quest
  starts from the post-Pure-Goo-Suit research question; the found-first conversation is available from Goo Protection stage 70 when the implant is worn and lives on the hidden manager quest; the implant is findable in the Alftand Animonculory chest from game start; the implant carries three **Dwemer Implant** wellness abilities
  with three visible Fortify effects (+50 Health, Magicka and Stamina).
  - [x] Spec: Alftand chest and manager quest, merged research topic, found-first/final conversation, visible stages
    10/20/100 and aliases, wellness abilities, verifier/doc/test-plan updates, voice plan.
  - [x] Implementation (0.3.204): manager/chest/aliases/scripts, post-suit research INFO and stage-70 found-first topic, ten voiced lines, wellness effects on the implant, `DwemerControlVerifier` and the existing verifier counts.
  - [x] 0.3.216-0.3.217 test fixes: two fixed-target stage-10 objectives (10 door / 11 chest), unforced manager-filled chest aliases, objective switching and chest seeding; verifier updated; in-game marker re-test pending.
  - [ ] In-game acceptance (DC1, DC1a, DC2-DC12).

## Locked decisions

- The Goo-Steel belt, Goo-Steel bra and evolving belt obey a Warded removal lockout (sealed, like the
  collar and cuffs) but never start or extend one: no `WardedMonitor` or lockout keywords on their
  inventory scripts and no charm. Driven by `DeviceSpec.ObeysWardedLockout`.
- Black Soul-Goo set (`docs/spec/devices/soul-goo.md`): belt, catsuit, gloves, ballet
  boots and hood from DD NG's Black Ebonite devices, linking DD's ArmorAddons directly (any gender), additem only,
  Goo-Steel rules (Soul Key, sealed by a lockout, never starts one, no charm). Blocking split by
  region; categories whose keyword would apply an effect (gag, blindfold, heavy bondage, mittens,
  hobble, shackles) go through a monitor that never touches other mods' quest
  items; devices already worn stay. All our families stack, except that the Soul-Goo belt and the
  other belts refuse each other. Devices the monitor pushes off
  stay in the player's inventory unless they are destroy-on-remove. The hood, not the catsuit, blocks
  collars (its mask has a collar-like band).
- `Devious Devices - Expansion.esm` (DD NG) is a master; the Soul-Goo items link DD's ArmorAddons directly. Unforgiving Devices masters it too.
- The Soul-Goo catsuits are not chastity devices: they occupy slots 32/34/38 only (no slot 58), carry no belt, bra, plug, piercing or harness keyword, never refuse over a slot-58 device, and cover nothing. The Soul-Goo monitor instead pushes off chastity belts and bras, plugs, piercings, harnesses and corsets that a non-player source locks on a catsuit wearer (deliberate player equips allowed; belts and bras added by user decision 2026-11-26); plug and piercing removal is not blocked.
- Independent mod: do not edit `UnforgivingDevices`, `DeviousDevicesNG`, or other mods.
- The belt is female-only (user decision 2026-11-02).
- Belt goo blocking covers Abadon and Purified Goo for anal/vaginal plugs and vaginal piercings;
  nipple piercings are intentionally not blocked by the belt.
- The Goo-Steel Chastity Bra is post-quest at stage 70+, female-only, inescapable, and Soul
  Key-removable. It blocks only other chastity bras and nipple piercings; plugs and genital
  piercings remain solely the belt's responsibility.
- User-facing text is Goo-Steel. Existing belt EditorIDs/FormIDs (`GooBelt_GooResistant_*`) stay
  unchanged for save stability; new bra IDs use `GooSteel`. ESP and repo name stay `GooBelt`.
- Belt and bra texture sets name DD's own **Lustrous Black** files and chitin cubemap; the mod
  ships no copies, so it requires an installed Devious Devices that contains them. No global DD
  texture override.
- The Goo Protection quest uses a 3-game-day Nicole return, an early journal shortcut, a forced stage-50 goo
  choice, a stage-65 result conversation, and a repeatable stage-70 Soul Key sale. The Soul Key
  is reusable, and since 0.3.73 authorizes a removal only during UD's key unlock.
- Nicole uses a custom Alteration/Conjuration/Restoration class and `csHumanMagic`-derived
  combat style, a static tiered spell list (no runtime swaps) and a code-owned four-package daily
  routine. Her set pieces cannot be kept by pickpocketing: the placed-NPC script recovers the inventory
  or rendered piece that is due now and re-equips it (since 0.3.168 she wears a belt and a bra under her robes at every stage, DD NG's hider hides them; since 0.3.169 no bra in the Soul-Goo and Red outfits).
- Manual CK work lives in the CK-editable partial source `assets/ck/GooBelt.esp` (same ModKey as
  the output) and is the only place manual placement, navmesh, decoration, the house interior and
  Nicole's appearance are authored; layout and rules in `assets/ck/README.md`. Code IDs stay below
  `0x1000`; new manual records use `>= 0x1000`; the legacy manual refs (`GooBelt_JournalRef`, `GooBelt_NicoleRef`,
  `GooBeltNicoleHouseInterior`, `GooBelt_NicoleHouseMapMarker`, `GooBelt_Forge`, `GooBelt_Smelter`) remain fixed for
  save stability. Required refs are resolved by EditorID.
- The farmhouse is the vanilla snowy static `Farmhouse01Snow` in grid 37,10 with a cleaned-up
  copy of the Loreius Farm interior in `GooBeltNicoleHouseInterior`, both owned by the code-owned
  `GooBelt_NicoleHouseFaction` (mirrored by a source stub with `Can Be Owner`).
  Nicole's rank-0 membership is added in code (`Records/Npcs.cs` `AddHouseFactionRank`) because CK
  crashed on that edit. CK how-to: `docs/ck-reference.md`.
- Nicole has no template; her face is exported from CK. Code owns voice, class, combat style,
  stats, level, flags, factions, spells/perks, AI data, packages, outfit, scripts and quest
  bindings.

0.3.147 (`nicole-new-look`, 2026-11-26): the optional `GooBelt - KS Hair.esp` patch (KS Hairdos hair "0Nomi") and the FOMOD packaging; verifier PASS 9668. Unverified in game: the KS hair renders without a dark face, and the FOMOD installs correctly in MO2.

## Active known-unknowns

- Jail returns a second copy of a plug or piercing (reasoned from DD NG and vanilla, not ours; not tested without our mod): when the jail strips a worn plug or piercing, DD NG's `zadEquipScript.psc:353-357` `EquipItem` re-creates the stripped worn device on the player, and the vanilla jail then returns the original, so the player ends with two copies. No workaround, by decision. Reasoned, unverified.
- Large ball gag under the Soul-Goo hood and the 0.3.170 combat and menu flow (TESTPLAN SM9b-SM9e; reasoned, unverified): that DD accepts the ball gag with the hood's
  `zad_PermitOral`, that the shared menu opens from the gag in UD's inventory-disabled mode, and that the game-time wake re-gags after waiting.

- Jail with bondage mode (0.3.166, TM5d): the bondage monitor and temper sync wait while `GooBelt_Utils.IsJailStripRecent` (30 s real time after the last move-back) or a repair is pending; untested in game. A bondage restraint of the wrong color that is fitted anyway keeps its color until it is next bound; no swap exists (not built). Reasoned, unverified: the strip events all fall within the 30 s window.

- Foreign devices on Nicole (0.3.165, `GooBelt_SoulGooMonitorScript.IsNicole`, the slot check in `GooBelt_QuestController.WearNicolePiece`) are untested in game (NF1-NF6). Reasoned, unverified: what DD does when a lock hits a slot a foreign device holds (refuse or displace); whether a foreign blindfold coexists with her hood; whether a foreign device on a body mesh slot without the catsuit's keyword conflicts (bounded to 3 attempts of 15 s per refresh). The protection watcher (`GooBelt_NicoleScript.JudgeDevice`) still rejects a device not handed over through the container menu while her Wards are on.

In-game, unless stated. Test steps are in "Open work" below and `docs/testplan-full.txt`.

- Dwemer Control wellness (built 0.3.204; abilities 0.3.214; in-game unverified): three constant ability spells named **Dwemer Implant** (`0x000B32`-`0x000B34`) carry the three +50 Fortify effects; the armor records carry no enchantment and the rendered record stays nameless. The render script and the one-second ticker add the abilities while the implant is worn and remove them when it is gone; a console `dispelallspells` is repaired within a second. Verify Active Effects lists Fortify Health, Fortify Magicka and Fortify Stamina exactly once with source **Dwemer Implant**, the inventory lists one implant, the effects survive a save reload, and MCM Remove (or a console removal) removes them while MCM Stop leaves them. Also verify an existing 0.3.213 implant instance gains the abilities on load (runtime lookups, no new property). See `docs/spec/quests/dwemer-control.md`.

- Dwemer Control stage-10 marker (0.3.207; reworked 0.3.216-0.3.217; in-game re-test pending): the 0.3.207 forced-reference swap did not update the visible marker, and 0.3.216 showed the alias moving to the chest while Skyrim kept the already-displayed objective's marker because it does not re-resolve an objective target when the alias changes. In 0.3.217 objective 10 targets the persistent door (alias 2) and objective 11 targets the chest (alias 1); the manager fills the unforced chest alias first, then switches which objective is displayed. The in-game DC1/DC1a re-test (outside, `coc Alftand02`, leave/re-enter, save/reload, old stage-10 save) remains open; see `docs/spec/quests/dwemer-control.md`.

- Optional tempering (0.3.160; reworked in 0.3.163 to Papyrus natives, `native/src/Tempering.cpp`, `GooBeltNative.psc`, the sync in
  `GooBelt_SoulGooPlayerAlias.psc`; `GooBelt - Tempering.esp`, FOMOD option "Tempering support") worked in a play test on 0.3.163
  (2026-11-27, GooBeltNative.log and Papyrus.0.log): the post-load sync raised the boots and catsuit to 1.1, tempering at the workbench
  synced 1.4 after the menu closed, and a fresh re-lock of the catsuit (new rendered copy at 1.0) was synced back to 1.4; no crash. The
  0.3.161 build crashed 2 s after a save load because its sync ran from SKSE's AddTask queue (see Verified facts). Observed: the natives ran
  on several different thread ids (1224, 3540, 1004, 3520, 1932), none of them the kDataLoaded thread (3072), so they run on Papyrus VM
  threads, not the main thread: the same context as SKSE's own SetItemHealthPercent/EquipItemEx, but not proven safe. Also seen: the
  catsuit's quiet re-equip took 6-20 s against about 1 s for the boots, and two UD errors "Cannot call removeLostRenderDevices() on a None
  object" (`GooBelt_SoulGooRenderScript._UnregisterInvalid`, UD_CustomDevice_RenderScript.psc line 8473) came during the post-load catsuit
  re-equip. Still untested: followers and Nicole, the jail repair keeping the temper, and installs without the option. The CI native build (LLVM 19 from apt.llvm.org,
  cached xwin/vcpkg) has not been run: CI cannot be run locally. During a sync the rendered copy is unworn for about 1 s; the Warded
  repair is deferred while pending, but the unequip itself sends no inventory event (reasoned, unverified).
- Tempering through the jail (0.3.164): the play test on 0.3.163 lost the catsuit's and boots' temper after release (gloves kept 1.5). The
  record-and-restore fix (`GooBelt_Temper_<form>` float on the actor, `SetWornTemper`, `GetMaxTemper`) is unverified in game (TESTPLAN TM5b); that
  Papyrus `EquipItem` adds an item the actor does not have is reasoned from CK docs, unverified. The catsuit re-equip is now verified by polling and
  timestamped in the trace; the Devious Interests keyword hide before it is unverified.
- Jail move-back (0.3.165, rework 0.3.167): `GooBelt_EquipScript.OnContainerChanged` is untested in game (TESTPLAN TM5c, TM5c-b). The event order against DD's
  OnUnequipped "Caught" branch is a race: if DD's fresh copy exists first, the `GetItemCount(deviceInventory) == 0` guard fails, DD takes its
  "Not last copy" branch and the original stays in the chest; two copies then only appear on release or via the OnUnequipped-versus-move-back race, and
  the native trims extras to one right after the move-back or in the repair (`RemoveWeakestCopies`, interface version 2, only with a recent jail strip or a double
  rendered return; never a spare outside a jail). The move-back is by base form, so with a plain spare it may return the spare and leave the
  original in the chest: temper recovers through the record, an enchantment only by fetching the original. Which copy a null-extra-list RemoveItem takes is
  reasoned, unverified. Rendered copies left in the chest are destroyed (0.3.167). The jail scene and outfit swap interaction is untested.
  `RemoveWeakestCopies` removing a worn list from a VM job thread is reasoned, unverified. A stale temper re-equip pass returns without re-equipping (a rare
  unworn rendered copy is then left to the Warded repair; reasoned).
- Jail repair (0.3.159) is unverified in game after the review fixes (TESTPLAN SM10d, `docs/testplan-full.txt` JR1-JR3).
- The armored catsuit repair timed out once in an older build (Papyrus log, the build with tempering): re-measure before tuning the repair timeout.
- `NeedsRepair` can judge a device that is being locked right now as "not a live UD device": UD's locked event arrives about 1 second after `LockDevice` records it. A grace period was not added (reasoned, unverified).
- Arm restraint detection on Nicole is still count-based.
- KS Hairdos permissions: the KS FaceGen NIF embeds KS's Nomi hair mesh; check before any public release.
- Before any public release: ask the authors of Devious Lore, SexLab Romance, Unforgiving Devices and NFF about shipping Nicole voice files for their dialogue (0.3.150 external voice packs).
- External voice (0.3.150; reasoned, unverified in game, TESTPLAN NV17): that the engine finds a shared-response (DNAM) INFO's file under the file name of the INFO that owns the response, as the rule assumes for the shared NFF/Devious Lore lines; and that Unforgiving Devices INFO `014F9E`, whose record has response number 0, asks for `ud_dialogu_ud_dialogue_npc_00014f9e_0.fuz`. Both files ship; if a line stays silent in game, check these first.

- Cross-quest Blocking priority (0.3.145, TESTPLAN PG14; reasoned, unverified): that between Blocking branches on different quests the higher quest priority wins, so the follower quest (60) would beat our quests (50) and the favor and gagged-talk starting INFOs carry the seven stage exclusions; and that DD's `zadGag` (quest priority 0) loses to our 50. If the engine orders by topic priority instead, the exclusions are harmless but the ordering needs rechecking.
- Same-conversation replay of a Blocking line (0.3.145, TESTPLAN PG15; reasoned, unverified): the non-Goodbye lines (stage 65, Pure Goo 35/45/60, Evolution 20/50) return to her menu; if the engine re-picks Blocking topics then while the `OnEnd` stage advance is still pending or has failed, she could repeat the speech in the same conversation. No design change made. Seen in game on 2026-11-26 for The Pure Goo Suit stage 50 during the ~43 s spare-suit removal; fixed in 0.3.148 by advancing the stage before the removal. The other lines are still unverified.

- GetVMQuestVariable on our own quest script's variables did not make the proposal show in game (0.3.136; the values were confirmed by sqv: TeammateDays about 38, MarriageState 0); replaced by globals in 0.3.137. Unclear whether the Float type or the lookup failed.

- Nicole's Ring (not built): P1 headless probes are done (`docs/nicoles-ring-probes.md`); the claims still reasoned, unverified are
  in the spec's "Unverified until play-tested" section (P2 in-game probes next).
  - Accepted risk: `RemoveRing` holds the player-wide removal authorization (`GooBelt_Utils.AuthorizeRemoval`) for the removal window, so other GooBelt devices on the player are removable during it.
  - Accepted risk: the watcher's arrival stamps are cleared on load, so a device handed over less than 60 s before a save/reload is rejected.

- Nicole's voice (TESTPLAN NV1-NV16; reasoned, unverified): that the facial emotion from each response's
  Emotion/EmotionValue reads right for all ten moods in game (the audio mood and the facial mood are set from the same
  `nicole-moods.tsv` row); that the lips follow the Fonix `.lip` produced by LipGenerator under wine; that her own follower
  quest's topics, favor mode and barks behave in game (NV9-NV16).
- Nicole's location comments (TESTPLAN LC1-LC6; reasoned, unverified): a Story Manager quest node tries its
  quests in order and stops at the first that starts (inferred from Dawnguard putting Serana's quests first); a quest
  whose event-filled alias fails to fill does not start, so other followers fall through; a scene whose topic has no
  valid INFO ends at once and stops the quest; `LocationHasKeyword`/`GetInCurrentLoc` on the speaker see the dungeon's
  location from inside sub-cells; Fuz Ro D-oh covers the unvoiced scene lines; whether a spent trigger re-arms on cell
  reset; triggers do not fire for her on The Pure Goo Suit's own follow package (`GooBelt_PureGooSuitFollowPackage`) during the adventure, only as a
  vanilla follower. Another mod overriding `WIFollowerCommentNode` would win or lose by load order.

- The Pure Goo Suit (TESTPLAN PS1-PS25; all reasoned, unverified): quest stages and objectives reset on `Start()`
  after `Stop()`; `IsInLocation` includes child locations, and the timing of `OnLocationChange`; a teammate with an alias
  follow package comes along on fast travel; the wait package keeps Nicole at the marker; the dismiss override's missing
  FULL merges with the master; the override INFO is ordered ahead of `07A1EA` with no PNAM; swapping the Black pieces for
  the Red ones does not trip the Soul-Goo monitor; a completed-but-running quest answers `GetQuestRunning` == 1;
  `Cell.Reset` respawns the boss; `GetRelationshipRank` with a null target compares against the player.
- The Pure Goo Suit boss and vanilla quest (TESTPLAN PS3; reasoned, unverified): vanilla `dunYngolBarrowQST` (`0434A3`) still starts on the
  player's first entry while our quest runs, because none of our aliases reserves the location or the boss (its location alias
  10 lacks `AllowReserved`); Yngol's Shade and the Helm of Yngol still work; on later runs, once the vanilla quest has stopped,
  the boss returns as a plain draugr boss and the Coral Dragon Claw door stays open.
- The Pure Goo Suit, Nicole's own devices (TESTPLAN PS17-PS24; all reasoned, unverified): UD's debug "Unlock all" on Nicole sets
  `UD_blockSlotUpdate` and loops `unlockRestrain` until she is empty, so her sealed devices refuse and that UD thread may
  spin; UD with no Locks section on these devices (Nicole's
  copies and the spare suit); the spare suit's fitting after `Start()` and its retry on load; the `OnItemRemoved` guard
  signals (`UDLockOperations`, `UD_blockSlotUpdate`, the event container); a piece the player takes in trade is returned to
  Nicole.

- Nicole's gag quiet window (TESTPLAN GS1-GS2; reasoned, unverified): that Nicole's unprompted gag line
  after a conversation came from DD resetting `canTalk` on menu close, and that the 5-game-minute
  `GooBelt_NicoleGagQuietUntil` window stops it without hiding the line at the next conversation.
- Quiet panel-gag re-plug (TESTPLAN BG8/BM20): superseded in 0.3.170, the plug logic is gone.
- Nicole's gag branch (TESTPLAN GS1-GS3; reasoned, unverified): that a Blocking branch on a priority-50
  quest is chosen over DD's priority-0 `zadGag` (if both show, the player gets two choices), and that DD's
  `canTalk` resets when the Dialogue Menu closes (its PEX registers for "Dialogue Menu" in `enableTalk`; the
  OnMenuClose body was not decompiled).
- The Pure Goo Belt (TESTPLAN PG1-PG13; all reasoned, unverified): `Actor.SetOutfit` with the empty outfit may
  strip the mage robes Nicole already wears on a loaded Nicole; the Soul-Goo gloves and boots may overlap the Warded
  cuffs' slots on Nicole; the 5 s goo-settle window (`GooSettleSeconds`) may be too short or long for the goo's devices.

- Armored Soul-Goo sets (TESTPLAN AR3): whether Matching Set (heavy 00107832 / light 00051B17) applies now that the
  rendered records carry ArmorMaterialDaedric / ArmorMaterialDragonscale (the armor total, skill XP and the other perks are
  verified, see "Armor rating needs a slotted record").
- Farmhouse: placement, exterior/interior navmesh and portals, follower traversal, trespass and
  container-ownership checks after the stage-50 welcome. The `REL` record is not authored.
- Nicole: exported face (no dark/gray face), normal speed, routine (door pathing, forge 08:00-14:00,
  smelter 14:00-20:00, eating/relaxing 20:00-00:00, sleeping 00:00-08:00, no door locking, save/reload
  continuity), AI spell selection, and the house map marker with fast travel.
- Belt and bra: visuals match DD's Lustrous Black worn, in the inventory and on the ground; bra
  second-bra and nipple-piercing blocking, belt-only plug/genital-piercing blocking, Soul Key
  removal, inescapability, save/reload.
- Ward charm: own-charm count preservation (TESTPLAN R-F) and the granted charm being undroppable
  and unsellable (R-G), which depends on the quest-object flag surviving Devious Curses' engine
  `RemoveItem`.
- Lockout: a collar added mid-lockout, and the expiry notification surviving sleep and reload
  (TESTPLAN L4, L7). L1 (Plug (Pair) counting once) was skipped by the user.
- Goo Evolution: the belt-only swap, the belt removal retry, UD's evolve explosion
  (`UnforgivingDevices.esp` `0150E9`), Nicole's visible analysis cast, the deferred recipe
  notification (E6-E8); UD calling `onSpellHitPost` for the player's belt and which hits count (E5);
  `LockDevice`/`unlockRestrain` timing including the 15 second polls and a load part-way through
  `FitAll` (E2, E6, E10); calling the non-running Goo Evolution quest's script from a Goo Protection
  fragment (E8); the UD event waits in the fitting and belt swap (below).
- Trapped in Wards: the `GetGlobalValue(GameDaysPassed)` against `GooBelt_WardedLockUntilPlayer`
  condition for "How long..." round-trips through the ESP but is unverified in game (TW6).
- Warded cuffs: two rune bands per cuff are rotated 180 degrees in atlas space; correct on the body
  is reasoned, unverified (W10). Nicole's five-piece Warded set under her robes (E9).
- Re-lock (covered devices put back): that `RemoveKeywordOnForm` makes
  `WornHasKeyword` false at once, that the DC Magic Key's removal raises `OnItemRemoved` on the
  rendered device and that an unfiltered alias is cheap enough; a same-session reload needs the
  restore in `ResetRelockState`. Source evidence is in Verified facts (R1-R7).
- HUD icon timing: the re-lock waits for `UDEvent_DeviceUnlocked` so UD's shared per-type
  icon is not hidden after the new device showed it (R1).
- UD event wait in the Goo Evolution fitting: the fitting waits on `UDEvent_DeviceLocked` instead of a fixed settle delay
  (reasoned, unverified, E2, E6); removals do not wait for an event.
- Soul Key key-only gate: the Soul Key still removes the belts and bra through UD's key
  unlock, and nothing else (Magic Key, remove-all, debug unlock) is authorized by it.
- Nicole's Warded belt pickpocket: an equipped item needs Perfect Touch to be stolen, and
  nameless rendered items are hidden from the pickpocket list (both reasoned, unverified).
- Nicole's Dragonborn spells: whether she casts Poison Rune in NPC AI is unverified; so is whether Ash
  Shell or Poison Rune has any effect on Dwemer.
- Goo Evolution removals: why UD's `removeDevice` does not run after these scripted removals is unknown (not dialogue, destroy or `UD_blockSlotUpdate`; all three varied and it still failed). `FinishUDRemoval` finishes the cleanup and prevents the stale entry; `RecoverStaleUnlock` frees a save already affected, on the belt only. "Unlock all" on a stale belt is reasoned, not re-tested.

- Black Soul-Goo set (source-read, needs in-game checks, TESTPLAN S1-S8):
  - With the catsuit and no belt in slot 49, `zadBQ00.IsBlockedAnal`/`IsBlockedVaginal`
    (`DeviousDevicesNG/dist/scripts/source/zadBQ00.psc:815-858`) call on a None slot-49 device;
    that SexLab anal/vaginal are still blocked is reasoned, unverified.
  - The hood's collar keyword without slot 45: DD's collar struggle animation plays with the hood
    alone (`zadEventStruggle.psc:33,124`); a DD/UD caller that dereferences the slot-45 collar
    without a None check would error (none found; unverified).
  - The monitor removing a device from the `UDEvent_DeviceLocked` handler while UD's `InitPostPost`
    may still run, and no stale UD slot entry afterward (reasoned: separate lock/unlock mutexes,
    `UD_CustomDevice_NPCSlot.psc:1994-2045`).
  - Zero lock accessibility surviving save/load (script properties on the device instance,
    reasoned) and its effect via `isEscapable()` on UD's AI and menus (unchecked).
  - Lockout counting reads only DD's plug/piercing slots 48, 57, 50, 51 (`zadLibs.psc:612-655`)
    instead of `GetWornDeviceFuzzyMatch` (reasoned, unverified in game); devices in other slots are deliberately not counted.
  - The monitor's DD-event path (`DDI_DeviceEquipped`, then `libs.UnlockDevice`) for devices UD never
    registers, and the heavy-bondage removal through `unlockRestrain(False)`.
  - Lock order: a plug or piercing locked from the menu after the catsuit is refused by UD's equip
    filters (wanted); a silent re-lock passes them (`UD_CustomDevice_EquipScript.psc:452-474`).

- Lag fixes: that vanilla `HasKeyword`/`GetItemCount` calls cost about a frame each from
  scripts is reasoned; the equip-time improvement is unmeasured (compare log timestamps).

- Destroy-on-remove: UD's `unlockRestrain` passes `zad_DestroyOnRemove || hasModifier("DOR") ||
  abForceDestroy` (`UD_CustomDevice_RenderScript.psc:1461,1466`); DD's `UnlockDevice` destroys only through
  its parameter (`zadLibs.psc:448-450`), its `DestroyOnRemove` is honored only in `zadEquipScript.RemoveDevice`
  (`zadEquipScript.psc:525`), so the DD-only path reads it with `GetPropertyBool` (reasoned from UD `:1116`).

- Soul-Goo panel gag with the Soul-Goo hood: DD's own equip-time hood/gag conflict code could not be
  read (stubs only in `tools/deps/PAPYRUS/SRC_DD`); the hood carries `ZadPermitOral`, which is reasoned
  (unverified) to let a gag through. Needs an in-game check with the large ball gag (TESTPLAN SM9b, since 0.3.170).

- Bondage mode (reasoned, unverified, needs play-testing, TESTPLAN BM1-BM24):
  - DD `LockDevice` with a nameless inventory item (the binding): that it locks, equips and UD
    registers it.
  - UD's inventory-disabled popup opening the binding's or restraint's menu with the Special button.
  - The guarded `StopBoundEffects` after the last arm restraint is removed (DD's removal path is not in
    the sources here).
  - A reconcile pass blocking up to about 15 s during a lock or removal.
  - **Combat ability (reasoned, unverified, TESTPLAN BM20):** that the engine re-evaluates the
    hidden ability's `IsInCombat == 1` condition about once a second and fires `OnEffectStart` /
    `OnEffectFinish` on the transitions for the player, so the monitor learns of combat without
    polling. A missed finish is covered by a safety net: while in combat (or without the ability) `FinishReconcile`
    schedules a 5 s real-time recheck that re-reads `IsInCombat`. A missed START (the effect never fires) is still
    caught only at the next event or wake; a combat-only poll is not implemented. Also unverified: that
    `RegisterForSingleUpdateGameTime` fires after waiting or sleeping (BM17).

## Open work

"TESTPLAN <ID>" references are items in `docs/testplan-full.txt`; the shipped smoke run is `packaging/TESTPLAN.txt` (steps SM1...).

Test labels (T, P, B, W, G, R, L, TW, E, S, WS, BG, BM, BC, AR, EN, RS, RL) are sections of `docs/testplan-full.txt`. Tags:
**[code]** Papyrus/Mutagen/verifier work. **[CK]** Creation Kit or manual-source work. **[test]**
requires an in-game check.

- [ ] **[test]** MCM (0.3.181; TESTPLAN MC1-MC14): the four pages load, defaults match, each Implant/Quests slider changes the
  live behavior or the next wait, the Debug install/stop and ring remove/install work, settings persist per save, and the mod
  still works without SkyUI. In-game unverified: SkyUI registration, the ticker alias, and the ring re-hire side effect.
- [ ] **[test]** Goo Vibrating Implant (0.3.180; TESTPLAN IM1-IM14): install from the console, the UD menu registers and shows
  the Special button, Manual, Auto relief, Auto shock, Denial, the dynamic status header, the belt seal and removal block, the
  denial prevent-orgasm flag and edge cycle, and save/reload. In-game unverified: Auto relief's orgasm detection, the 3 s shock
  cadence, the prevent flag's interaction with other mods, and whether UD registers a slotless non-quest device (the same open
  question as the ring's P2 probe).
- [ ] **[test]** Refactor smoke (0.3.129; the Papyrus changes are reasoned, unverified in game): one fit and one removal per
  device family, a Warded lockout, a Goo Evolution step, the Pure Goo Belt exposure rise and a dialogue notification after
  dialogue closes (TESTPLAN RS1-RS6 and RS7; shipped as SM13b in `packaging/TESTPLAN.txt`).
- [ ] **[test]** Load-resume and monitor checks (0.3.129; TESTPLAN RL1-RL7; reasoned, unverified in game):
  - [ ] RL1 Bondage load mid-pass: no hang, the "bondage monitor pass from before the load stopped" trace at most once, no
    interleaved duplicate fit/removal, no "pass stale for over 150 s".
  - [ ] RL2 Soul-Goo load mid-drain: the next blocked device is pushed off, "Soul-Goo block pass from before the load
    stopped" at most once, blocking not stuck.
  - [ ] RL3 Another mod's gag under the catsuit (changed 0.3.172): it stays on, the notice shows once, no "push-off deferred" line.
  - [ ] RL4 Charm cache: the Warded charm reforms after Devious Curses consumes it; the not-loaded/not-found traces at most once
    per session.
  - [ ] RL5 Evolution needs Nicole: at stage 50 with the Nicole alias empty the quest stays at stage 50 and retries; with Nicole
    present it completes and a day later she wears the Warded collar and cuffs.
  - [ ] RL6 Key price: the Soul Key text still reads "... and 500 septims.".
  - [ ] RL7 No cover-migration lines or missing-property/function warnings from `GooBelt_SoulGooMonitorScript` after loading a
    current save.
- [ ] **[decision]** Whether to regenerate the committed Warded DDS files with the now-deterministic
  generator (user's decision). The differences from a fresh run are tiny DXT block-fit noise.

### The Pure Goo Belt (0.3.110; TESTPLAN PG1-PG13)

- [ ] **[test]** Implemented; in-game acceptance pending: start, goo test, refit, 10% notifications, outfit change,
  release, recipe and the after-quest topic (TESTPLAN PG1-PG13). Claims in Active known-unknowns.

### The Pure Goo Suit (0.3.117, fixes 0.3.118; TESTPLAN PS1-PS25)

- [ ] **[test]** Implemented; in-game acceptance pending: offer, Yngol Barrow and boss reset, companion follow, wait and
  resume, timeouts, the research wait, Red outfit, recipes at the forge, follower recruit and dismiss, UD menu refusals
  and save/reload (TESTPLAN PS1-PS16), plus the 0.3.118 fixes: the objective text, the spare suit and its
  refusals and removal, Nicole's hood, and her own devices in the UD menu and trade inventory (PS17-PS24). Claims in
  Active known-unknowns.

- [ ] **[test]** 0.3.118 fixes (TESTPLAN PS17-PS24): the ruin name in the objective, the spare suit (fitted, refused by every
  key and struggle route, removed after the test and by the fallback topic), Nicole's hood on and off, her own devices
  visible in her trade inventory but not takeable, with no unlock, struggle or cut in UD's help menu and no animation loop
  (a new game or a save made on a current build is required; PS24 is a note only).

### Nicole's voice (0.3.124-0.3.125; TESTPLAN NV1-NV16)

- [ ] **[test]** Implemented; in-game acceptance pending: her lines play in one consistent voice, lips move, subtitles match,
  facial emotion matches the mood (e.g. the angry "I can't believe you put on a chastity belt..." and the warm "Be safe"
  dismiss line), the dismiss line and location comments are voiced. Claims in Active known-unknowns.
- [x] **[code]** Batch 2 (0.3.125): finish Nicole's follower-related voice lines and add them to the mod. They replace what the
  stock `VoicesFollowerNeutral` voice list and the vanilla generic lines gave her under `FemaleSultry`, all generated by
  `tools/generate-voice.sh` in her `GooBelt_NicoleVoice` voice:
  - [x] Inventory what she lost, read-only from `Skyrim.esm`, and record it here with evidence:
    - the follower INFOs gated on `VoicesFollowerNeutral` (`0D23AC`);
    - re-recruit (`0B0EE9`);
    - the generic shared barks (greetings, idles, combat, hits, detection, farewells) and their voice-type gating;
    - any Devious Devices, Unforgiving Devices or Devious Curses dialogue that is voice-gated.
  - [x] Decide which to replace and which to leave silent. Settle the "Allow Default Dialog" flag question first, since
    it changes which vanilla lines she can use.
  - [x] Author her own INFOs (GetIsID Nicole, our own quest or quests) for:
    - the follower menu (wait, follow, trade, favor);
    - re-recruit after dismissal;
    - dismissal;
    - the barks chosen above.
    Write them in her voice and arc, and give each a mood in `tools/voice/nicole-moods.tsv`.
  - [x] Generate the audio:
    - `tools/generate-voice.sh lines`;
    - reroll any line that fails its guards or sounds off;
    - commit the `.fuz` files with `state.json`;
    - `tools/quick-check.sh` and the package build must stay green.
  - [x] Add in-game tests to TESTPLAN/testplan-full (NV9-NV16): the follower menu, re-recruit, barks, and that the menu survives
    Nicole's own follower framework flow (`SetFollower`, `PotentialFollowerFaction`). Hold releases until this batch lands.
- [ ] **[test]** NV9-NV16 in game: follower menu, favor mode, re-recruit, greetings, staged greetings, rate-limited barks, gag silence.

### Nicole's location comments (0.3.123; TESTPLAN LC1-LC6)

- [ ] **[test]** Implemented; in-game acceptance pending: her own lines at Yngol Barrow, the covered entrance types, views
  and danger; silence at uncovered entrances and while gagged; no stock FemaleSultry line (she no longer has that voice type from 0.3.124); other followers and Serana
  unchanged; the quest stops after each line. Claims in Active known-unknowns.

### Nicole gag speak (0.3.113; TESTPLAN GS1-GS3)

- [ ] **[test]** Implemented; in-game acceptance pending: "Mmph!" while gagged, the reopened conversation, and
  Devious Interests staying silent on Nicole (TESTPLAN GS1-GS3). Claims in Active known-unknowns.

### Nicole engages bondage mode (0.3.114; TESTPLAN TW9-TW12)

- [ ] **[test]** Implemented; in-game acceptance pending: bondage mode is hidden and refused before Trapped in
  Wards stage 20, Nicole's extended release reply engages it, another mod's gag and heavy bondage are waited out
  (0.3.172: the gag is no longer pushed off; TESTPLAN TW9-TW12).

### Warded Goo-Steel set (in-game acceptance)

- [ ] **[test]** `player.additem` each Warded item (`help "Warded Goo-Steel" 4` for the form IDs)
      and equip it; each locks, is inescapable and is removable with the Soul Key (W1, W4).
- [ ] **[test]** Blocking per item: belt blocks plugs and genital piercings; bra blocks other bras
      and nipple piercings; collar blocks only other collars and collar harnesses (W3).
- [ ] **[test]** Equipping the Warded belt does not advance Goo Protection (W5).
- [ ] **[test]** Save/reload with each Warded item equipped.
- [ ] **[test]** Shell gloss, brushed metal parts and the Goo-Steel look reading DD's own files (G1, W2).
- [ ] **[test]** Ward charm and removal lockout checks (R-F, R-G, L4, L7; claims in Active
      known-unknowns); the ward test rig and W6-W9.
- [ ] **[code]** Add MCM support (the mod has none today) to configure (a) the Warded lockout min and
      max days per device (`LockoutMinDaysPerDevice` 1.0 and `LockoutMaxDaysPerDevice` 3.5 in
      `GooBelt_WardedMonitorScript`), (b) how long the player waits for Nicole to return in the Goo
      Protection quest (3.0 game days, `GooBelt_NicoleReturnTime` set in
      `Scripts/Source/GooBelt_QuestController.psc:79`), and (c) the Goo Evolution exposure threshold
      (`250 + 25 * level`, or `GooBelt_EvolutionThresholdOverride`; `GooBelt_EvolutionQuestScript`).

### Warded cuffs, recipes, Goo Evolution and Trapped in Wards (in-game acceptance)

- [ ] **[test]** Warded cuffs (arms and legs): runes legible and the right way up on the body, since
      two rune bands per cuff are rotated 180 degrees in atlas space (W10); the ward is granted while
      either cuff is worn (W11); the cuffs are sealed by a lockout but never start one (L4).
- [ ] **[test]** Warded forge recipes: hidden until `GooBelt_WardedRecipesUnlocked` is 1, then all
      five listed; each consumes its base item, Concentrated Black Goo and one filled Black Soul Gem
      (an empty one is refused); the Goo-Steel recipes are unchanged (W12).
- [ ] **[test]** Goo Evolution offer, refusal while wearing any DD device, and the fitting order
      (E1, E2).
- [ ] **[test]** The player starts the briefing and result talks from the "Talk to Nicole"
      objectives (no force-greets); Nicole visibly casts the analysis spell (E3, E7).
- [ ] **[test]** Evolution swaps only the belt: plugs and piercing stay on under the Warded belt, no
      lockout or Trapped in Wards starts, UD's HUD icons stay correct, UD's evolve explosion plays and
      the evolved message shows; Nicole's removal of the Warded belt is not refused and leaves the
      plugs and piercing on; the recipe notification shows after the dialogue closes (E6, E8).
- [ ] **[test]** Quest lock on the evolving and Warded belts, including the refused Soul Key and the
      scripted removal authorization (E4, E6, E8).
- [ ] **[test]** UD calls `onSpellHitPost` for the player's belt; exposure counts hostile Destruction
      hits and the 25/50/75% notifications fire (E5).
- [ ] **[test]** The `LockDevice`/`unlockRestrain` timing, completion calling the non-running Goo
      Evolution quest's script from a Goo Protection fragment, and the recipe unlock (E6, E8).
- [ ] **[test]** UD event waits in the fitting and the belt swap: no fixed-delay races, no
      stuck wait (E2, E6).
- [ ] **[test]** Covered devices are put back (0.3.67): Magic Key or remove-all under the Warded
      belt, bra and special belt re-locks the plugs/piercings serially; lockout time and charm
      unchanged; UD debug unlock exempt; nothing without PO3 (R1-R7).
- [ ] **[test]** Quest and generic-blocked covered devices are not put back (0.3.109, R10): a Laura's
      Teaser or Devious Curses Madness Plug removed by the owning mod's own removal under the Warded belt stays off
      (log "is a quest or generic-blocked device; not put back"); a generic DD plug is still put back.
      Reasoned, unverified in game.
- [ ] **[test]** HUD icon after a re-lock (0.3.71): UD's per-type HUD icon shows after the new device
      locks (R1).
- [ ] **[test]** Soul Key key-only gate (0.3.73): the Soul Key removes the Goo-Steel and Warded belts
      and bra through UD's key unlock, and the Magic Key, remove-all and debug unlock do not remove
      them (T5, T6, W4, R1-R5).
- [ ] **[test]** Nicole Warded-belt pickpocket (0.3.73): the Warded belt is not handed over and the
      set stays on her (E9).
- [ ] **[test]** Nicole's theft recovery stays aligned when two set pieces are taken in one trade (0.3.177, E9):
      both return, one "recovered Nicole's set piece" trace each.
- [ ] **[test]** Recovery of an inventory item whose rendered copy stayed worn, and after a deferred piece gives up
      (0.3.178, E9): the pulled inventory item is equipped again and the earlier pulled piece is still re-applied.
- [ ] **[test]** Save immediately after a queued notice (Soul Key or bra recipe) and load (0.3.177, RL14): the
      notice shows once shortly after the load, never later from the previous session's real-time offset.
- [ ] **[test]** Nicole's Dragonborn spells (0.3.73, 0.3.208): Poison Rune and Ash Shell cast without
      errors in the log (Poison Rune in NPC AI is unverified); no Sun Fire, Vampire's Bane, Turn
      Undead, Turn Greater Undead or Repel Undead spells; no Destruction spells.
- [ ] **[test]** Nicole wears the Warded belt, bra, collar and both cuffs a day after completion (the Goo-Steel pair gone) and the pickpocket
      recovery works with those pieces (E9).
- [ ] **[test]** Nicole's robes (0.3.168): she wears the Goo-Steel belt and bra from stage 70 and the Warded belt and bra from the Warded stage, and the robes stay on with the belt and bra not drawn over them under DD's default hider settings (P5b, E9).
- [ ] **[test]** Save and reload at each Goo Evolution stage (E10).
- [ ] **[test]** Trapped in Wards: the first lockout after Goo Evolution is held across time and
      reload, the "I, err..." release starts the countdown, and "How long..." shows "Less than a
      day", "1 day" or "N days" (TW1-TW7).

### Warded Special menu and 30-day cap (0.3.93; TESTPLAN WS1-WS8)

- [ ] **[test]** Option absent before Goo Evolution and before the first Trapped in Wards release;
      present after; each range extends within its range; cap at 30 days; held rolls hide it;
      companion can extend; Papyrus.log clean.

### Optional armored Soul-Goo tempering (0.3.160; TESTPLAN TM1-TM8, SM11b)

- [ ] **[test]** Install with "Tempering support": the 24 temper recipes appear at an armor workbench; a worn locked piece's armor
      rises a few seconds after the menu closes and after a relock; it survives save/reload and the jail repair; a follower or Nicole
      wearing a tempered piece gets it too. Without the option there are no temper recipes and no Papyrus or record difference.

### Black Soul-Goo set (0.3.85; TESTPLAN S1-S8)

- [ ] **[test]** `player.additem` each Soul-Goo item; each locks, is inescapable, Soul Key-removable,
      and sealed (never started) by a Warded lockout.
- [ ] **[test]** All Soul-Goo pieces worn together and with the full Warded set; the Goo-Steel belt
      and bra with the catsuit; the Soul-Goo belt refused over a Goo-Steel/Warded belt and vice versa.
- [ ] **[test]** Keyword blocking per piece (other mods' collars, cuffs, belts, bras, gloves, boots, hoods refused
      by keyword; plugs, piercings, harnesses and corsets under the catsuit are pushed off by the monitor, 0.3.128).
- [ ] **[test]** Monitor: an Abadon/trap gag, blindfold, armbinder, mittens, hobble or shackles is
      removed with the message; another mod's quest device is left on; no stale UD device-menu entry.
- [ ] **[test]** Catsuit without chastity function (0.3.128, S4b, S6, S7): a trap- or script-locked plug, piercing, harness or
      corset is pushed off (player and Nicole); deliberate equips and plug/piercing removal work; a save with a
      previously covered device gets normal Difficulty back on load.
- [ ] **[test]** Catsuit and a worn cover do not fight (0.3.174, S7b): a plug or piercing under the Warded belt or bra is
      left alone (log "Soul-Goo leaves ...; a worn belt or bra holds it"); the log does not repeat
      "Soul-Goo blocks"/"queued covered device".
- [ ] **[test]** Papyrus log for `zadBQ00` None errors with only the catsuit worn.

### Black Soul-Goo Panel Gag and bondage monitor (0.3.94; TESTPLAN BG1-BG12; superseded by the large ball gag in 0.3.170, TESTPLAN SM9b-SM9d)

Superseded: the plug items below (BG3-BG11) no longer apply; the gag is now removed in combat and manually for an hour (SM9b).

- [ ] **[test]** Console-spawn and equip the gag, with and without the Soul-Goo hood (BG1).
- [ ] **[test]** No key route: Soul Key, lockpick, struggle and cut never remove it; no Locks entries (BG2).
- [ ] **[test]** Plug insert/remove via Special with free hands, refused with mittens or an armbinder,
      allowed for a companion, allowed during a Warded lockout (BG3-BG5).
- [ ] **[test]** Plug timers: manual removal returns after about a game hour; the notification shows
      the minutes left; combat pulls the plug at once and returns it about 5 s after; a manual removal
      is not returned early by combat ending; save/load mid-timer (BG6-BG11).
- [ ] **[test]** Papyrus.log clean for the new scripts (BG12).
- Console-spawning and equipping the gag is now refused (0.3.95): BG1 starts from bondage mode (BM1).

### Bondage mode (0.3.95; TESTPLAN BM1-BM24)

- [ ] **[test]** Engage from each Warded piece's Special menu, with and without the Warded arm cuffs;
      random restraint over several re-binds; the binding is absent from the inventory list (BM1-BM4).
- [ ] **[test]** UD's inventory-disabled popup opens the restraint's menu with "Release arm bindings for an
      hour" (BM5; the menu is shared with the gag since 0.3.170, SM9b).
- [ ] **[test]** Refusals: another mod's armbinder or gag; no manual equip of the gag or restraints;
      no key/struggle/cut/lockpick removal (BM6-BM8).
- [ ] **[test]** Release arms for an hour (restraint and cuffs menus, minutes notification), combat free
      and re-bind about 5 s after, a manual release keeping its hour through a fight (BM9-BM12).
- [ ] **[test]** "Release bondage mode": absent/refused during a Warded lockout, works after; last Warded
      piece removed ends the mode; companion actions (BM13-BM15).
- [ ] **[test]** Cuffs removed or put on mid-mode; save/load; wait/sleep past the hour; Papyrus.log
      clean (BM16-BM18).
- [ ] **[test]** Foreign armbinder, jail/container strip and the cuffs' tie-up (0.3.175, BM24): the repair
      defers the binding while the foreign device is worn, then fits it; the collar and cuffs' Special menu
      shows "Release arm bindings for an hour"; no endless "cannot name the worn device" wait.
- [x] **[code]** Follow-up: `GooBelt_BondageMonitorScript` duplicated Goo Evolution's `FitDevice`,
      `RemoveDevice` and `FinishUDRemoval`; done in 0.3.96: the shared halves live in
      `GooBelt_Utils` (event registration stays per quest). Needs the TESTPLAN E11 regression smoke.

### Goo-Steel items

- [ ] **[test]** The item name, quest text, recipe notification and packaging all say Goo-Steel.
- [ ] **[test]** Belt and bra visuals (G1) and bra blocking, Soul Key removal, inescapability and
      save/reload (B1-B5); claims in Active known-unknowns.

### Nicole and the farmhouse

- [ ] **[test]** Nicole's face, speed and routine, including after save/reload (details in Active
      known-unknowns).
- [ ] **[test]** House map marker and fast travel, navmesh and rocks, follower traversal across the
      door, and trespass/container ownership after the stage-50 welcome.
- [ ] **[CK]** Optional: author the `REL` record for the welcome mechanic (not authored today).

## Verified facts the build relies on

- **DDI_DeviceRemoved arguments (0.3.159).** DD NG `zadLibs.SendDeviceRemovedEventVerbose` pushes the inventory device, the device keyword and the actor, in that order, as forms (`../DeviousDevicesNG/dist/scripts/source/zadLibs.psc:1400-1408`), so the handler is `OnDDDeviceRemoved(Form, Form, Form)` (`GooBelt_BondageMonitorScript.psc`).
- **Nicole's gag expression (0.3.139, probed in source).** DD NG shows a gag's mouth on an NPC only from its native update: `UpdateManager::UpdateCharacter` calls `UpdateGagExpressionTimed` for every loaded playable-race NPC when `GagExpression.bNPCsEnabled` is true (`DeviousDevicesNG/src/UpdateManager.cpp:87-98`; `dist/SKSE/Plugins/DeviousDevices.ini:28-37`), which registers the actor, then every `iNPCUpdateTime` (120) frames sets the phoneme keyframes (`src/Expression.cpp:392-424`, `ApplyGagExpression` 278-310). The gag is found as the worn armor in slot 44 (`kModMouth`) with `zad_DeviousGag` (`Expression.cpp:495-515`), and its type by keyword (`zad_DeviousGagLarge` is registered, `zadexpressionlibs.psc:300-304`); the legacy `zadNPCGagUpdater` quest script holds only properties (`zadNPCGagUpdater.psc`) and UD adds nothing for NPC expressions (no gag expression code in `UnforgivingDevices/Scripts/Source` apart from `UD_CustomDevice_EquipScript.psc:240` calling `RemoveGagEffect`). Nicole's gag records have all of that (slot 44, `zad_DeviousGag`, `zad_DeviousGagLarge`, `zad_enchGag`; `NicoleGagVerifier`), her race is Nord (playable, `013746`), and no other piece of hers uses slot 44 (the hood is `0x2802`, the collar `0x8000`), so nothing in our records differs from DD's own ball gag. Added (reasoned, unverified): `GooBelt_SoulGooRenderScript.ApplyNicoleGagExpression` calls `libs.ApplyGagEffect` at `InitPostPost` and `OnUpdatePost` for Nicole's gag. DD does not stop NPC speech, and lip-sync overrides the mouth while she talks. Whether the mouth now shows in game is the open probe NR42; if not, the cause is the engine resetting the phoneme keyframes between the 2-second updates (reasoned) or `bNPCsEnabled`/`iNPCUpdateTime` in the player's `DeviousDevices.ini`.
- **The ring's Special menu (0.3.142).** The ring overrides `_specialMenu`/`_specialMenuWH` and shows `GooBelt_ControlsMainMsg` with `Message.Show` through `GooBelt_NicoleMarriageScript.ShowDeviceControls` (`GooBelt_RingRenderScript.psc:34-40`, `GooBelt_NicoleMarriageScript.psc:428-434`); it no longer uses `UD_SpecialMenuInteraction`, `proccesSpecialMenu` or `_GetSpecialActionsMenuText`.
- **`CheckAndDisableSpecialMenu` needs a switch (0.3.141).** `UDCDmain.CheckAndDisableSpecialMenu` clears `allowSpecialMenu` unless one of `switch1`-`switch6` is set (`tools/deps/UnforgivingDevices/Scripts/Source/UDCustomDeviceMain.psc:389`).
- **UD's `_specialMenu` crashes on a null message (0.3.142).** `_specialMenu` (`UD_CustomDevice_RenderScript.psc:3091`) shows `UD_SpecialMenuInteraction` through UDNative's `ShowArrayNonBlockingTemplate`, which dereferences the message's buttons natively (`UnforgivingDevicesNative/src/UD_Messagebox.cpp:56-70`, in the parent folder, `../UnforgivingDevicesNative`). A crash there with a null message was seen in game on 0.3.141 (`crash-2026-11-25-17-17-30.log`); the stale retired MESG `0xA80` in the save's ring script is the likely cause (reasoned, unverified).

Evidence is `file:line` into `Scripts/Source` and the pinned `tools/deps` sources unless stated.

- **FaceGen is looked up under the origin plugin folder (0.3.147; reasoned for the game side, unverified in game).** The KS FaceGen NIF `assets/optional/ks-hair/meshes/actors/character/facegendata/facegeom/GooBelt.esp/00000811.nif` embeds the tint path `Data\Textures\actors\character\FaceGenData\FaceTint\GooBelt.esp\00000811.dds`, although CK wrote the export under a `GooBelt - KS Hair.esp/` folder. The game resolves an NPC's FaceGen by its origin plugin (`GooBelt.esp`), so the KS option ships the files under `GooBelt.esp/` and they overwrite Core's.

### Deliberate equips (0.3.127; reasoned, unverified in game, TESTPLAN S5b/SM10b)

- A player's inventory equip of a UD device runs UD's item script `OnEquipped` (`UD_CustomDevice_EquipScript.psc:253-279`, which ends in `LockDevice`; the filter at `:434` and `OnEquippedPre/Post` at `:320`/`:221` run inside it), and UD's `UDEvent_DeviceLocked` is sent "after the Unforgiving device is fully locked" (`UD_Events.psc:5-9`). DD's `DDI_DeviceEquipped` is pushed from `zadLibs` (`GooBelt_SoulGooMonitorScript.OnDDDeviceEquipped`). The engine's `OnObjectEquipped` on the player alias (`GooBelt_SoulGooPlayerAlias.psc`) therefore is expected to fire first, as the lock and settle waits take far longer than the event dispatch (the ordering between two engine events is not documented: reasoned, unverified). Signal used: `OnObjectEquipped` plus an open `InventoryMenu`/`ContainerMenu` (UD itself uses a container-menu check for the same purpose, `UD_CustomDevice_EquipScript.psc:268`); the stamp is a StorageUtil float on the player, valid 60 real seconds, cleared on `UDEvent_DeviceUnlocked`.
- DD NG's "(New)" ebonite armbinders are the armbinder sources (0.3.127, read from the pinned Expansion ESM with Mutagen): inventory / rendered / ARMA Black `zadNG_BLEArmbinderNewInventory` `A00001` / `A00000` / `A00013`, Red `A0001C` / `A0001D` / `A00022`, White `A00016` / `A00017` / `A00018`. Versus the old `zadx_*` ones (`00D4D6`/`00D4D5`/`00D4D4` and the Red/White equivalents) the keywords, slot 65536 on the rendered record, ARMA slots, armor type, value and the `zad_EnchHeavyBondage` enchantment are identical. Differences: mesh `Devious\AudHol\ArmbEboniteNew_go.nif` (ARMA `ArmbEboniteNew_1.nif`, female-only: the ARMA male model is none) instead of `Devious\Expansion\ArmbEbonite_*`, and three alternate textures (Fabric, Laces, Metal) instead of four. Our records only copy the ARMO world model and link the ARMA, so nothing else carries over.
- Nicole's combat hood (0.3.127; reasoned, unverified in game): `GooBelt_QuestController` has no other `OnUpdate`, so `SetNicoleInCombat` uses `RegisterForSingleUpdate(10.0)` for the linger and `OnUpdate` re-checks `IsInCombat()`; the flag is a plain script Bool reset by `ResetNicoleCombatHood` from `GooBelt_NicoleScript.OnLoad`.
- Bondage mode waits for another mod's heavy bondage and, since 0.3.172, its gag instead of pushing it off (`GooBelt_BondageMonitorScript.ClearForeignDevice`, arms and gag paths, "The goo cannot reach your arms/mouth through that." once per device); `PushOffDevice` and the `PushOffDone/Exempt/Failed` helpers are removed.
- **An unnameable worn keyword is waited on for only 10 s (0.3.175; 2026-11-28 log).** After the other mod's armbinder was removed, `WornHasKeyword(zad_DeviousHeavyBondage)` stayed true while no inventory device could be named, and `ClearForeignDevice` logged `cannot name the worn foreign device ... waiting` for minutes; the binding was never refitted (`armKind=-1`), so the Warded pieces' "Release arm bindings for an hour" stayed hidden. `ForeignUnnamedTimeoutSeconds` (10 s) now bounds that wait and the fit is tried (the usual backoff covers a device that really is still worn). The same log showed the Warded repair fitting the binding at 02:00:05 while the foreign armbinder was still being removed (it ended at 02:01:04), so `RepairOne` now defers a gag/arm restraint while a named foreign device of the same kind is worn (`RepairDeferredKey`, no failure counted). Reasoned, unverified in game (TESTPLAN BM24, SM10d).

### Save load and the monitors' generation guards

- **On load Skyrim resumes every saved Papyrus stack** (CreationKit wiki "Save Files Notes (Papyrus)",
  https://ck.uesp.net/wiki/Save_Files_Notes_(Papyrus); archived copy
  https://web.archive.org/web/20241210082014/https://ck.uesp.net/wiki/Save_Files_Notes_(Papyrus)). A function whose code
  changed runs its old version from the save to completion, and loading mid-session discards the current session's stacks
  and restores the save's. The 2026-11-28 log line "Soul-Goo block pass from before the load stopped" observed a pre-load
  pass resuming past its UD waits, not just reasoned. TESTPLAN RL1, RL2, RL11.
- **Generation guards (design, 0.3.129; play-test RL1/RL2; the Warded repair added 0.3.176):** a pass that was running when a
  save was made resumes on load and could clear flags the new session owns or run a removal twice, so each monitor bumps a
  counter whenever it clears its busy flag from outside the pass that holds it, and every pass captures the counter when it
  starts and returns, touching nothing, once it differs. `GooBelt_BondageMonitorScript.psc`: `_passGeneration` (`:115`)
  bumped by `Setup` (`:213`) and by the stale watchdog (`:580`), captured by `Reconcile` at `:585` and checked after every
  step (`:591-607`) through `IsStalePass` (`:616`, trace "bondage monitor pass from before the load stopped").
  `GooBelt_SoulGooMonitorScript.psc`: `_blockGeneration` (`:62`) bumped on every `Setup` (`:95`) and by its stale-busy reset
  (`:474`), captured by `ProcessBlocks` (`:482`) and checked through `IsStaleBlockPass` (`:524`, trace "Soul-Goo block pass
  from before the load stopped"). `GooBelt_WardedMonitorScript.psc` reuses `_generation` (`:100`, bumped by
  `ResetRelockState` `:900`): `RepairMissingRenders` captures it (`:1047`) and checks it after each pass (`:1052`) and before
  clearing the burst keys (`:1060`), and `RepairOne` checks it after its latent steps (`:1195`, `:1309`). All counters are
  plain Ints, never arrays.
- **Single-update timers are not durable state (0.3.176).** SKSE's `ClearInvalidRegistrations` only removes invalid entries
  from the repeating `RegisterForUpdate`/`RegisterForUpdateGameTime` holders (`skse64/PapyrusVM.cpp:188-207`; Arthmoor's
  statement), and practitioner guidance is to renew the registration in `OnPlayerLoadGame` (CK Complete Example Scripts;
  PossiblyChesko). The mod now treats game-time timers as an optimisation: Goo Protection stores the return deadline before
  it sets stage 40 (`QuestController:228`) and `GooBelt_WardedPlayerAlias.Setup` calls `ResumeNicoleReturn` after every
  load (`QuestController:292`); a stage-40 save with no deadline returns Nicole at once. The same alias re-arms the guard's
  poll (`GooBelt_GuardMonitorScript.Resume:22`). `OnPlayerLoadGame` is only sent to the player actor, player aliases and
  effects on the player, and a new alias added to an already-running quest may not fill on an old save (CK note), which is
  why the existing Warded alias carries the recovery.
- **The game can save between any two script lines** (CK Save Files Notes), so a deadline must be stored before the stage
  that announces it; `NotifyBeltEquipped` now does that (`:228-235`). TESTPLAN RL8.
- **A game-time re-arm below about 0.0238-0.0244 hours inside OnUpdateGameTime can freeze the game** (CK
  RegisterForSingleUpdateGameTime caveat). `GooBelt_Utils.MinRearmHours` is 0.05 h (`:299`), and every game-time re-arm
  unregisters first. TESTPLAN RL10.
- **Papyrus events can run concurrently with their caller** (CK Threading Notes; Talk:OnItemAdded), so a direct `RemoveItem`
  on a player quest device can be undone by DD's `OnUnequipped`, and a `Utility.Wait` in an inventory event does not hold
  the other threads out. Direct removals use `SetIgnoreUnequip`, and Nicole's theft recovery is deferred to `OnUpdate`
  (`GooBelt_NicoleScript:45`). TESTPLAN RL15.
- **Parallel StorageUtil lists must add with `allowDuplicate = True` (0.3.177, 2026-11-28 review).** `StorageUtil.FormListAdd`/`IntListAdd`
  (`tools/deps/PAPYRUS/SRC_PAPUTIL/StorageUtil.psc:24-27`) drop an add whose value is already in that list when the flag is
  `False`, so four index-aligned lists desync whenever destination, count or attempt repeats. `GooBelt_NicoleScript`'s theft
  recovery queue now passes `True` on all four adds at both sites; `GooBelt_SoulGooMonitorScript.EnqueueBlock` already did.
  The recovery loop also pulls every queued piece first and calls `EquipNicoleSet` once after the queue is drained, so the
  first re-equip cannot fill another stolen piece's slot with a fresh copy before it is pulled back. The "re-apply owed"
  flag is a StorageUtil int on Nicole (`RecoveryRestoreKey`), so it survives a deferred entry, a give-up and a save; and
  `WearNicolePiece` re-equips the pulled inventory item when the rendered copy stayed worn (UD's trade handler behavior,
  `UD_CustomDevice_EquipScript.psc:127-134`), with `UD_ignoreEvent` 0x111 set around that equip (existing bits preserved) so
  UD's `LockDevice` does not log its harmless "already in inventory. Aborting" warning (`:670-674`). TESTPLAN E9.
- **Real-time deadlines do not survive a load (0.3.177).** `Utility.GetCurrentRealTime()` restarts with the session, so
  `GooBelt_QuestController._noticeAt`/`_hoodLingerAt` are rebased/cleared by `ResumeNicoleReturn` on load: a pending notice
  is moved to now + `NoticeDelaySeconds` and the hood deadline is dropped (`ResetNicoleCombatHood`/`ScheduleNextWake`).
  TESTPLAN RL14.
- **OnCombatStateChanged fires on a change only**, so combat that starts while Nicole is unloaded never reaches the
  controller; `GooBelt_NicoleScript.OnLoad` now calls `SetNicoleInCombat(True)` from the current state. TESTPLAN RL11.
- **`SetStage` starts a non-running quest** (CK), and `Start()` is true only when it started, so the fitting quests mirror
  the Suit's `IsRunning()` + `if !Start()` guard (`Evolution:96`, `PureGooBelt:97`).
- **Push-off deferral (superseded 0.3.172):** `PushOffDevice` deferred when the Soul-Goo was already removing that device; the function is gone with the bondage gag push-off. RL3 now checks the gag is waited out.
- **Warded charm cache:** `GooBelt_WardedMonitorScript` resolves the Devious Curses charm form once per session (`_charmResolved`,
  `:73`, `:86-109`), so the not-loaded and not-found traces appear at most once. RL4.
- **Goo Evolution needs Nicole:** `GooBelt_EvolutionQuestScript.Complete` stays at stage 50 and retries when the Nicole alias is empty
  (`:270`). RL5.

### Tooling and records

- **UD already makes plugs and piercings inaccessible under belts, harnesses and bras:** a plug is inaccessible when the wearer is belted (`UD_CustomPlug_RenderScript.psc:101-108`; `ActorBelted` needs the belt keyword and then reads a harness in slot 58, `UDCustomDeviceMain.psc:2218-2238`), a piercing through `wearerHaveBelt` (belt or harness keyword, `UD_CustomDevice_RenderScript.psc:1180-1184`) or `wearerHaveBra` (`UD_CustomPiercing_RenderScript.psc:47`). Accessibility 0 blocks struggle (`UD_CustomDevice_RenderScript.psc:1228`), cut (`:4082`) and key/lockpick/repair (`:4131`). The only gap was a nipple piercing under a suit with no bra (UD gives 0.75, `UD_CustomPiercing_RenderScript.psc:56-57`). Since 0.3.128 the Soul-Goo catsuits carry none of these keywords, so plugs and piercings under them follow these rules as if no catsuit were worn.
- **UD's inventory lookup fails for unregistered NPCs:** `UDCustomDeviceMain.getDeviceByInventory` (`UnforgivingDevices/Scripts/Source/UDCustomDeviceMain.psc:2423-2429`) falls back, for an actor outside UD's NPC slots, to `StorageUtil.GetFormValue(akActor, "UD_RenderDevice" + inventory)`, but UD only writes `UD_RenderDevice` on the inventory form (`UD_CustomDevice_EquipScript.psc:323`), so it always returns None and logs `getDeviceScriptByRender() - deviceRendered = None!!`. Seen 2026-11-20: Nicole's Goo-Steel belt, locked through DD at 10:39, could not be removed at 11:44 and the Warded belt was refused. `getDeviceScriptByRender(actor, rendered)` (`UDCustomDeviceMain.psc:2718`) finds the script natively, and `unlockRestrain` (`UD_CustomDevice_RenderScript.psc:1422`) needs no slot; `GooBelt_Utils.FindUdDevice` uses it for unregistered wearers.
- **Follower comment triggers (probed with Mutagen 2026-11-19, `Skyrim.esm`/`Dawnguard.esm`/`Dragonborn.esm`):** placed
  triggers run `WICommentTriggerScript` (`Data/Source/Scripts/WICommentTriggerScript.psc`: fires once for
  `FollowerFaction` or `FollowerPackage`, then `CommentKeyword.SendStoryEvent(akRef1 = actor)`); base `defaultWICommentTRIG`
  sets `WIFollowerCommentFaction`/`PlayerFollowerPackage`. 15 `WICommentEntrances` (`04C5BA`), 63 `WICommentSetPiece`
  (`04C5D6`), 85 `WICommentDanger` (`04C6D2`), none in cities or inns. `WIFollowerCommentNode` (`04C729`, parent
  `01379A`, previous sibling `047AE9`, flags 0) is overridden by Dawnguard (Version2 5) to list `DLC1NPCCommentary03`-`01`
  (`015AA5`-`015AA3`, gated by `DLC1NPCMentalModel::IsFollowing_var`) ahead of `FollowerCommentary01`-`03`; each quest's
  event condition is `GetEventData` GetIsID Keyword, its alias is filled from event data 12626 (Ref1), and vanilla's needs
  `PotentialFollowerFaction`. Lines are voice-type gated; `FemaleSultry` (Nicole's voice until 0.3.123) has five (Voices_en0.bsa). The scene
  (`WIFollowerChatter01Scene` `04C6D3`) is Begin on Quest Start + Stop Quest on End with one dialogue action.
- **Verifier scope:** the verifier checks wiring and load-bearing values only; exact player-facing text lives in docs/spec/ and is not asserted (0.3.75). Exceptions: from 0.3.117 The Pure Goo Suit and from 0.3.123 Nicole's location-comment verifiers assert their lines literally, so a wording change there also needs the verifier updated.
- **Manual source merge:** the source needs only `Skyrim.esm`; Mutagen refuses to write a plugin
  whose filename does not match its ModKey, so it must be named `GooBelt.esp` in its own directory.
  `EnumerateMajorRecords()` also yields nested placed refs, landscape and navmesh, so a generic
  copier must skip `IPlacedGetter`/`ILandscapeGetter`/`INavigationMeshGetter` and worldspaces/cells
  before `GetTopLevelGroup`. `ManualSource.Apply` copies only the `GooBeltNicoleHouseInterior`
  interior cell; the generator copies the source NPC, skips the source journal and faction stubs, and
  injects VMAD. The verifier requires only the journal and Nicole refs plus structural checks; the
  forge, smelter, enchanting table and desk are CK-owned scene content.
- **Bootstrap:** `tools/bootstrap-deps.sh` clones each lock entry sparse and checks out the pinned
  SHA (`tools/bootstrap-deps.sh:196-218`; pins and scopes `tools/deps.lock:9-11`); compile defaults
  point at these checkouts (`tools/compile-papyrus.sh:16,20`).
- Papyrus build speed (0.3.76, 12 cores, 27 scripts): `PapyrusCompiler.exe <dir> -all` under Mono takes ~397 s;
  one `mono PapyrusCompiler.exe <Name>.psc` per script (cwd `Scripts/Source`) takes ~2.7 s each, ~10 s with
  12 jobs, and the `.pas` output is identical to `-all` except the `.compileTime` line (27/27 compared).
  Parallel Wine assembly is ~1.6 s (serial ~6 s). Mono always exits non-zero (cannot launch the native
  assembler), so failure = no `.pas`. Each mono process peaks ~0.4-0.7 GB RSS. Evidence: `tools/compile-papyrus.sh`
  header; full `tools/build-package.sh` gate 29 s wall, cold Wine prefix run 21.6 s.
- **DD permissions:** `Docs/Devious Devices/Devious Devices Readme.txt` in DD 5.2 allows use as a
  dependency and forbids bundling, posting or patching its files or derived works without permission;
  art assets follow their creators' terms.
- **Model paths and world models:** Model.File values are raw paths relative to `Data\Meshes`;
  TextureSet paths are relative to `Data\Textures`, no `textures\` prefix. ARMO world-model alternate
  textures: `docs/mutagen-notes.md`. All ten Goo-Steel and Warded armors use DD's
  `Devious\Devices\*_go.nif` with entries copied from DD's inventory ARMOs (`0x058630` belt,
  `0x058626` bra, `0x001856` collar). No patched NIF ships.

### Goo-Steel devices and the shared render base

- **Devices:** the inventory ARMO uses `UD_CustomDevice_EquipScript`, the rendered ARMO uses
  our scripts on `GooBelt_DeviceRenderScript` (not `UD_CustomBelt_RenderScript`), and the removal token is registered in
  `UDCustomDeviceMain.UD_QuestKeywords` and injected on demand. Soul Lock value `0x7FE400` encodes
  difficulty 255 and accessibility 100.
- **Inescapability:** DD/UD's struggle, cut, lockpick and durability paths are script-level;
  `GooBelt_BeltRenderScript`/`GooBelt_EquipScript` override the relevant gates and force zero
  durability/lock chances. Keep the inventory VMAD (`UD_CustomDevice_EquipScript`) and rendered VMAD
  (`GooBelt_DeviceRenderScript` subclasses) property contracts in `Records/Items.cs` unchanged unless the
  device API changes.
- **Shared render base and UD activation (0.3.92):** all device render scripts extend
  `GooBelt_DeviceRenderScript` (`UD_CustomDevice_RenderScript`); `GooBelt_Utils` holds the global
  helpers. Devices are inert to activation (`UD_ActiveEffectName` "none", `canBeActivated` False,
  `activateDevice` no-op). Evidence (`tools/deps/UnforgivingDevices/Scripts/Source`): `isNotShareActive`
  is False for "none" as for "Share" (`UD_CustomDevice_RenderScript.psc:1525`), so a direct activation
  of a "none" device passes it on to another device (`UDCustomDeviceMain.psc:1061`); Share picks require
  `canBeActivated() && isNotShareActive()` (`UD_CustomDevice_NPCSlot.psc:1639`); modifier outcomes
  call `activateDevice()` directly (`UD_ModOutcome_ActivateDevice.psc:46`); UD's typed
  belt/bra/collar scripts only add device type, active-effect name, belt AI priority +10
  (`UD_CustomBelt_RenderScript.psc:10-11`) and plug/nipple-piercing activation
  (`UD_CustomBelt_RenderScript.psc:18-61`, `UD_CustomBra_RenderScript.psc:14-61`); the collar only
  sets its device type (`UD_CustomCollar_RenderScript.psc:2-4`). Properties moved into the base are not filled on old
  saves' script instances: test on a new save.

### Goo Protection quest, Nicole and the farmhouse

- **Nicole:** custom class `GooBelt_NicoleClass` (Alteration/Conjuration/Restoration = 3 each,
  Destruction = 0), custom `GooBelt_NicoleCombatStyle` copied from `csHumanMagic`, no template and an
  exported face (race Nord `Skyrim.esm:0x00013746`; Speed Mult 100), `PcLevelMult` 1.0 with min 10 /
  max 50, +50 health / +500 magicka, the four-package routine and a static tiered spell/perk list.
  No Destruction spells or perks.
- **Nicole exported face (0.3.50):** the source NPC `GooBelt_Nicole` has no template and
  no template flags; head parts, morphs and tints started as `NordFemalePreset09` (`Skyrim.esm:0x10AB8D`) and since 0.3.146
  are her own (`HairFemaleNord17` `0x0EAA74`, `HairColor04HoneyBlond` `0x0A042E`, head texture `SkinHeadFemaleNord` `0x03B522`; `assets/ck/GooBelt.esp`),
  voice `FemaleSultry` (`Skyrim.esm:0x00013AE0`) until 0.3.123; `GooBelt_NicoleVoice` `0x9A3` from 0.3.124 (`Data/FormIds.cs:372`). `00000811.nif` (FaceGeom) and `00000811.dds`
  (FaceTint) are tracked under `assets/`. CK writes them on plugin save only with CKPE `bDisableAutoFaceGen=false`
  (`CreationKitPlatformExtended.toml` `[FaceGen]`; a 2026-11-26 save with `true` wrote none; after setting `false` the next export wrote both — save vs `Ctrl+F4` not recorded, so reasoned, unverified for save alone). 0 of the 200 vanilla presets have FaceGen files in the
  BSAs, so a preset template cannot supply a baked face. "The engine builds a preset-templated head
  without baked morphs/tint" is reasoned, unverified.
- **Nicole daily routine:** packages in order: `GooBelt_NicoleWorkForgePackage` (vanilla
  `AlvorWork8x12` `Skyrim.esm:0x01CB07`, template `SandboxWorking` `0x0604EE`, 08:00 for 360 min,
  target placed `GooBelt_Forge`, radius 600), `GooBelt_NicoleWorkSmelterPackage` (14:00 for 360 min, target `GooBelt_Smelter`), `GooBelt_NicoleRelaxPackage` (
  `AlvorSigridDortheEat20x1` `0x01CB09`, template `Eat` `0x019714`, 20:00 for 240 min, target
  `GooBeltNicoleHouseInterior`, radius 500) and `GooBelt_NicoleSleepPackage` (
  `AlvorSleepPackage` `0x0350FB`, template `Sleep` `0x019717`, 00:00 for 480 min). All four clear
  `OffersServices`, so she is not a vendor; the sleep package clears door-lock data (index 13 "Warn
  Before Locking?" and 15 "Lock Doors?").
- **House welcome:** `GooBelt_QuestController.WelcomePlayerToHouse` adds the player to
  `GooBelt_NicoleHouseFaction` at rank 0 at stage 50 and again on load for saves at stage 50 or
  later (`Scripts/Source/GooBelt_QuestController.psc:157`, `Records/Quests.cs:60`).
- **Belt recovery:** `GooBelt_NicoleScript` on `GooBelt_NicoleRef` watches `OnItemRemoved` and
  returns/re-equips either the inventory or rendered form of a piece she should wear now;
  `GooBelt_QuestController` re-equips on player load. The quest-object flag is alias-based, so the script guard is the reliable block.
- **Dialogue:** player topics require a `DialogBranch`/`DialogView`; topics carry `SNAM`; linked
  choices need at least one NPC response line. `build/seq/GooBelt.seq` covers start-game-enabled
  quests and is regenerated automatically.
- **House location and marker:** `GooBelt_NicoleHouseLocation` is source-authored at a manual FormID;
  the map marker `GooBelt_NicoleHouseMapMarker` (base `MapMarker`
  `0x00000010`, persistent, flags none so it starts undiscovered, "Nicole's Farmhouse"), the location's
  `WorldLocationMarkerRef`; both cells link the location. The old code-owned house-location ID is
  retired. `--repair-house-marker` repairs the binding (`docs/ck-reference.md`).
- **Nicole's undead-only spells removed (0.3.208):** the combat AI selects a spell by combat
  style/cost/damage and does not evaluate MagicEffect conditions (reasoned, unverified; the engine
  selection code is not decompiled here), so Sun Fire and Vampire's Bane (Dawnguard
  `DLC1SunDamageFFAimed` `0x02003F50` / `DLC1SunDamageFFAimedArea` `0x0200844B`, CTDA
  `Subject HasKeyword ActorTypeUndead` `0x00013796` == 1) are cast at any target and do nothing on
  non-undead. The Turn Undead spells use the `TurnUndead` archetype, which is hard-coded to require
  `ActorTypeUndead` for the effect to function (CreationKit wiki, Magic Effect), but the AI does not
  appear to target-gate that either (reasoned, unverified); the established way to cast an
  undead-only spell only when undead are present is a combat-override package with a Combat Target
  condition. All five were therefore removed from `Npcs.Spells` in 0.3.208 (`Records/Npcs.cs:33`
  `UndeadOnlySpells` lists them; `Verify/NicoleVerifier.cs:39` asserts their absence). The vanilla
  `csHumanMagic` style has `EquipmentScoreMultMagic` 4.05, so the no-Destruction static list had
  made the sun spells her ranged auto-attack.
- **Play-test log (2026-11-05):** Nicole cast Revenant, Close Wounds, Oakflesh/Stoneflesh and
  Conjure Flame Atronach and no Destruction spell; the pickpocket guard logged recovery after a
  removal attempt.
- **Player-filled Black Soul Gems (`Skyrim.esm`):** the empty `SoulGemBlack` `0x2E500` has NAM0
  (Linked To) = `0x2E504` (`SoulGemBlackFilled`), so soul trapping yields `0x2E504`; vanilla relies
  on it (Rising at Dawn VC01 INFO `0x05DB9C`). Our `0x2E504` checks (Soul Key sale, Warded recipes)
  therefore accept player-filled gems.

- **Gag dialogue (2026-11-15):** DD's gag dialogue is Blocking branch `zadGag` (Integration `02B07B`) on
  `zadGagQuest` (`02B5EF`, priority 0); its INFOs require player `zad_DeviousGag` and not `zad_DeviousGagQuest`
  (`02B07E`) and `::canTalk_var` == 0, and only `CurrentFollowerFaction` (or IsChild) speakers auto-answer "I
  understand you." (`zadGagTif05`, which calls `enableTalk`, PEX strings). Devious Interests' blocking
  `din_Restraints_Start` skips GetPlayerTeammate, `PlayerMarriedFaction`, `zadDisableDialogueFaction` (`04653B`)
  and canTalk; its help, bondage-offer and prostitution starts also skip that faction. Evidence: CTDA/CIS2 read
  from the installed plugins (2026-11-15).

### Nicole's voice (0.3.124)

- External voice path rule (0.3.150): `Sound/Voice/<plugin that defines the INFO>/<voice type>/<quest 10>_<topic 16>_<INFO id 8 hex>_<response>.fuz`,
  checked against shipped voice files: DeviousInterests 224 of 249 and NFF 66 of 68 match it exactly; the plugin folder is the
  defining plugin (the USSEP BSA evidence from the research agrees). Identical to
  `VoiceManifest.cs:85-98`. The 260 external lines are in `tools/voice/external-lines.tsv` (rules checked by
  `ExternalVoiceVerifier.cs` and `generate-voice.sh check`).

- **Voice file names:** `<quest>_<topic>_<INFO id & 0xFFFFFF, x8>_<ResponseNumber>.fuz`, lowercased. The quest and topic
  EditorIDs share a 25-character budget; when over, the quest is cut to at most 10 and the topic to 25 minus the quest's
  length. The folder is the plugin that defines the INFO, not one that overrides it. The number is the response's
  `ResponseNumber`, not its position. Proven against 74,685 of 74,789 vanilla voice files (99.86%; the rest are stale or junk
  names), by the 2026-11-19 probe and by the verifier self-checks of seven vanilla-derived cases
  (`Verify/VoiceVerifier.cs:156-177`; the function `Voice/VoiceManifest.cs:55-70`).
- **ESL:** GooBelt.esp is not ESL-flagged, so the voice folder is `assets/sound/voice/GooBelt.esp/GooBelt_NicoleVoice/`.
- **FUZ layout:** `FUZE`, uint32 version 1, uint32 lipSize, the lip data, then the xWMA (`tools/voice/generate.py:39-40`;
  the verifier checks the `FUZE` magic, `Verify/VoiceVerifier.cs:270`). Vanilla audio is 44.1 kHz mono xWMA at 32 kbps
  (`tools/voice/voices/nicole.json` `output`).
- **Wine:** `xWMAEncode.exe` runs under a fresh 32-bit prefix (the default `~/.wine` is broken here; the pipeline uses
  `~/.wine-goobelt-voice`, `WINEARCH=win32`, `generate.py:222-229`) and is byte-deterministic. `LipGenerator.exe` runs and needs
  `FonixData.cdf` beside it (`generate.py:233-235`), but its output is not byte-identical between runs, so `fuzSha256` can change
  on a rerun.
- **Qwen3-TTS:** the same seed gives bit-identical audio on the RTX 3080 with default settings.
  `torch.use_deterministic_algorithms(True)` raises errors in both models (`generate.py:395`). Offline loading must use the
  local snapshot path: with `HF_HUB_OFFLINE` a repo id fails in transformers' tokenizer path (`generate.py:374-386`). The
  pinned revisions of both models are in `tools/voice/voices/nicole.json`.
- **Voice type:** `GooBelt_NicoleVoice` is `0x9A3` with the Female flag (`Data/FormIds.cs:372`, `Records/Npcs.cs:22-26`),
  set on Nicole at `Npcs.cs:114`; the verifier checks both (`Verify/VoiceVerifier.cs:181-188`, `Verify/NicoleVerifier.cs:62`).
- Pipeline and moods: `tools/voice/README.md`, `BUILDING.md` "Voice generation (local only)".

- **Allow Default Dialog is deliberately off (resolved 2026-11-20).** The CK wiki semantics: with the flag a voice type is also
  eligible for INFOs of other voice types that carry no voice condition. `FemaleSultry` has the flag; about 618 generic
  `Skyrim.esm` INFOs with no conditions would apply to her and play silent with no voice
  file. `Npcs.cs:26` sets only Female, and `Verify/NicoleFollowerVerifier.cs:196` asserts the flag is absent.
- **Vanilla follower INFO conditions we mirror** (`Skyrim.esm`, read 2026-11-20; ours are in `Records/DialogueNicoleFollower.cs`): the menu
  topics follow `DialogueFollower` INFOs (follow 07A1EB, wait 07A1E9) with `CurrentFollowerFaction` == 1, `PotentialHireling` == 0 and
  `WaitingForPlayer` 1 or 0; favor blocking `DialogueFollowerDoingFavorBlockingTopic` with `IsInFavorState` == 1; re-recruit
  `0B0EE9`/`05C829` (`PotentialFollowerFaction`, relationship rank >= 1, `PlayerFollowerCount`); HELO `0284F6`, GBYE `026B30`;
  FEXT `026F64` (not at the Shrine of Boethiah); the Favors subtypes SHOW 026ED0, AGRE 026EC9, REFU 026EC3, FEXT 026E81, MREF 026E7D.
- **DIAL category/subtype codes** (Mutagen enum name to 4-letter code, as the builder uses them and the verifier asserts): Favors
  SHOW, AGRE, REFU, FEXT (`ExitFavorState`), MREF (`MoralRefusal`); Misc HELO (`RechargeExit`) and GBYE (`Recharge`); Detection NOTC
  (`VoicePowerEndShort`), COTN (`AlertIdle`), ALTN (`VoicePowerEndLong`), LOTN (`NormalToAlert`) (`Records/DialogueNicoleFollower.cs:204-338`,
  `Verify/NicoleFollowerVerifier.cs` table).
- **GetRandomPercent <= 35 on vanilla detection barks:** of the vanilla INFOs of subtype NOTC, 64 of 246 carry GetRandomPercent
  (Subject, ConditionFloat), 31 of 119 COTN; the values are mostly `LessThanOrEqualTo` 30 or 35, e.g. NOTC INFO 06CED2.
  ALTN (61) and LOTN (51) INFOs have none, so our 35% on those two is our own choice for consistency. The ESP reads back identically
  to a vanilla INFO through the same probe (`GetRandomPercent runOn=Subject LessThanOrEqualTo 35`); our use is at
  `DialogueNicoleFollower.cs:421-422`, verified at `NicoleFollowerVerifier.cs:27,307`.
- **WaitingForPlayer is actor value 0x5F** (`ActorValue.WaitingForPlayer`, read from the Mutagen enum), used by the follow/wait topics and
  greetings (`DialogueNicoleFollower.cs:444-446`).
- **Re-recruit gating** comes from `GooBelt_PureGooSuitQuestScript.psc:437-440`, which adds Nicole to `PotentialFollowerFaction` and
  raises her relationship rank with the player to 1 at suit completion.
- **No DD/UD/DC dialogue is voice-gated:** the full inventory of `Devious Devices - Assets/Contraptions/Expansion/Integration`,
  `UnforgivingDevices`, `Devious Curses` and `Devious Curses UD` DIAL/INFO conditions (2026-11-20) has no `GetIsVoiceType` condition.
- **Gag and the favor-blocking branch:** DD's gag quest is priority 0 (branch Blocking), so our priority-60 quest's favor-blocking INFO carries the
  no-gag condition too (`DialogueNicoleFollower.cs:133`); the verifier checks it at `NicoleFollowerVerifier.cs:355-358`.
- **Quest priorities for Blocking branches (0.3.145):** the favor Blocking topic's own priority is 50 (`NicoleFollowerVerifier.cs:91`); the 60 is the
  follower quest's priority (`DialogueNicoleFollower.cs:37`); our four quest-progress quests are 50 (`Quests.cs:82,191,233`, `PureGooSuit.cs:73`) and DD's `zadGagQuest` 0.
  Across quests the higher quest priority is assumed to win (reasoned, unverified), so the favor and gagged-talk starting INFOs carry seven
  `GetStage <quest> != <stage>` conditions from one list (`Dialogue.cs:146-158`; applied at `DialogueNicoleFollower.cs:137,181`), asserted at
  `NicoleFollowerVerifier.cs:30,94,120` and `DialogueVerifier.cs:164-200`.
- **Forge greeting gate:** the stage-B line "Mind the forge. It's still hot." has `GetInCell` on `GooBeltNicoleHouseInterior`
  (`GooBelt.esp` `001AC8`, `DialogueNicoleFollower.cs:302,424-429`), asserted at `NicoleFollowerVerifier.cs:137,312`.

### Goo Evolution and Trapped in Wards

- **Exposure source (read from the pinned UD sources):** a hit on the player's slot goes
  `UD_CustomDevice_NPCSlot.OnHit` (`:1198`), whose spell and staff-enchantment branches
  (`:1235-1262`) call `CalculateMagDamage` (`:2399`) and then `OnSpellHit` (`:1274`) for each worn UD
  device, which calls `UD_CustomDevice_RenderScript.onSpellHitPost` (`:1495-1500`).
  `CalculateMagDamage` returns -1 unless the spell or enchantment is hostile and its costliest effect
  is a hostile Destruction effect, otherwise magnitude (clamped 5-100) times `1 + 0.02 * skill`
  (`:2399-2434`), and `OnSpellHit` is only called for a positive value. So only hostile Destruction
  hits count. `GooBelt_BeltRenderScript.onSpellHitPost` (`:82-87`) adds the damage to the quest
  when the wearer is the player. The threshold is `250 + 25 * level` or the override global
  (`GooBelt_EvolutionQuestScript.psc:78-85`); exposure counts only at stage 30 (0.3.83) (`:118-121`).
- **Evolution waits on UD's locked event (reasoned):** `UD_Events.psc:21-31` sends
  `UDEvent_DeviceLocked` from `UD_CustomDevice_RenderScript.psc:1040`, after abilities, timers,
  Ready/Update and Procces_UpdateModifiers_Added (`:1008-1036`) and before InitPostPost;
  `UDEvent_DeviceUnlocked` is sent at the end of removeDevice (`:8087`), where belts also restore the
  arousal exposure rate (`:8072-8075`), so a late old-belt cleanup can undo a belt locked right after.
  `GooBelt_EvolutionQuestScript` registers both (`RegisterUDEvents`, from `StartFitting` and
  `OnGameLoaded`), records player-worn rendered forms in the StorageUtil lists
  `GooBelt_EvolutionUDLocked`/`GooBelt_EvolutionUDUnlocked` (cap 16, deduped), and `WaitForDevice` waits
  for the `libs.GetRenderedDevice` form (as `UDCustomDeviceMain.psc:3361-3366`) in the locked list. Removals
  do not wait for `UDEvent_DeviceUnlocked`: `FinishUDRemoval` finishes UD's cleanup itself (below).
- **Global-to-global dialogue condition:** the "How long..." INFO compares
  `GetGlobalValue(GameDaysPassed)` (`Skyrim.esm:0x39`) with a global, which Mutagen models as
  `ConditionGlobal` (`Records/Dialogue.cs:597-608`); `TrappedVerifier` reads it back
  (`Verify/TrappedVerifier.cs:63-67`) and `--dump` prints it as `global <FormKey>` (`Dump.cs:424-429`).
- **Stale unlocked device (0.3.77-0.3.79, in-game log 2026-11-09):** UD's `minigame()` calls
  `unlockRestrain` directly at zero durability (`UD_CustomDevice_RenderScript.psc:6141-6143`), before any
  animation and outside `_keyUnlockDevice`. UD's `unlockRestrain` aborts when `IsUnlocked` (`:1423-1428`), so
  `removeAllDevices` (`UD_CustomDevice_NPCSlot.psc:988-1003`) loops forever on such an entry while its items
  are held. `GooBelt_BeltRenderScript.RecoverStaleUnlock` calls `libs.RemoveQuestDevice`; confirmed by
  `DeviceRemovedbelt` on the affected save.
  0.3.81 `GooBelt_EvolutionQuestScript.FinishUDRemoval` calls `removeDevice` then `UD_CustomDevice_NPCSlot.unregisterDevice`; in-game log 2026-11-09 shows `remove-after entries=0`, a re-lock with one healthy entry, and a normal Soul Key unlock. Goo Evolution no longer waits for `UDEvent_DeviceUnlocked`. The remaining swap delay in combat (about 34 s) is UD's `OnActorAction` backlog: `LockDevicePatched` waited at `zadlibs_UDPatch.psc:79` with 80 stacks queued at `UD_ModifierManager_Script.psc:238`.

### Removal authorization and the Warded lockout

- **Scripted removal authorization:** `GooBelt_DeviceRenderScript.unlockRestrain`
  (`GooBelt_DeviceRenderScript.psc:136-174`) accepts a removal when `IsScriptedRemoval` is true, which
  only the belt overrides: the wearer carries the StorageUtil flag `GooBelt_RemovalAuthorized`
  (`GooBelt_BeltRenderScript.psc:20-22`). So the quest can remove the evolving and Warded belts while
  `ObeysEvolutionLock` seals every player-driven path (`GooBelt_DeviceRenderScript.psc:98-104`). The quest lock flag is the
  player's StorageUtil `GooBelt_EvolutionLocked` (`GooBelt_EvolutionQuestScript.psc:30,56`).
- **Soul Key and the Magic Key (0.3.73):** the Devious Curses Magic Key (`DeviousCurses.dll`
  `RemoveAllRestraints`) calls `zadLibs.UnlockDevice` and skips devices whose `deviceKey` is not a DD
  key or that carry `zad_QuestItem`/`zad_BlockGeneric`. `zadlibs_UDPatch.psc:267` aborts
  `UnlockDevice` on `zad_QuestItem`. UD's `_keyUnlockDevice` calls `unlockRestrain` synchronously
  (`UD_CustomDevice_RenderScript.psc:5459`). UD callers of `unlockRestrain` that bypass the key:
  `UD_ModOutcome_UnlockDevice.psc:46-55`, `UD_CustomDevice_NPCSlot.psc:1340-1341` (per-device
  debug), and `removeAllDevices` (`:988-1005`, sets `UD_blockSlotUpdate` and loops until empty).
- **Lockout roll (0.3.61):** one `RandomFloat(1.0, 3.5)` per equip times the device count (max four
  devices, at most 14 days); `LockoutMinDaysPerDevice`/`LockoutMaxDaysPerDevice` in
  `GooBelt_WardedMonitorScript.psc`.
- **Lockout hooks (0.3.58):** UD `_deviceMenuInit`/`_deviceMenuInitWH`
  (`UD_CustomDevice_RenderScript.psc:2957`, `:3102`) call `onDeviceMenuInitPost(bool[])`/
  `onDeviceMenuInitPostWH(bool[])`; `LockMinigameAllowed(Float)` (`:4182`) gates the minigames
  including NPC auto-unlock (`:1579-1600`); `UD_CustomDevice_EquipScript.LockDevice` (`:634`) is
  overridable. DD `zadLibs.GetWornDeviceFuzzyMatch` is at `zadLibs.psc:743`.
- **Confirmed in game (user play-tests 2026-11-07, 0.3.59-0.3.60):** the ward regenerates with no
  charm accumulation (explicit `_charmGranted`/`_ignoreRemovals` tracking); the lockout blocks
  removal, hides the Locks button while sealed, refuses the Soul Key while sealed, lifts and lets the
  devices be removed, shows the expiry notification and the start popup; counting works for three
  separate belt devices and one nipple piercing (bra counted 1), and time adds across belt and bra
  (expiry 65.19 to 70.19); a collar equipped before the lockout began was tested. An old Warded belt
  logged `monitor=None keywords=-1` in the `GooBelt: LockDevice` trace while a fresh one logged a
  monitor and `keywords=3`: items from before a property was added keep a script instance without
  it, so `CountBlockedDevices` never ran for them.

#### Removal authorization (0.3.96)

- `GooBelt_RemovalAuthorized` is a StorageUtil count on the player (`GooBelt_Utils.AuthorizeRemoval`
  +1, `RevokeRemoval` -1 and unset at 0, `IsRemovalAuthorized` > 0), so Goo Evolution and the bondage
  monitor can overlap without one clearing the other's flag. Reasoned, unverified: `StorageUtil.AdjustIntValue`
  returns the new value (used the same way for `GooBelt_NicoleBeltRecovery`,
  `GooBelt_QuestController.psc:224`), and the load-time `ResetRemoval` calls are only for threads a
  load lost, so a revoke from a still-running thread afterward just floors at 0.

### Warded set, textures and the ward charm

- **Devious Curses ward (0.3.57):** the native DLL's activation check looks for
  `Devious Curses.esp` `0x845` (`DCurses_WardingGem`), removes one with no destination, plays its ward
  effect and cancels the trap; there is no outgoing event. The mod resolves it at runtime with
  `Game.GetFormFromFile(0x845, "Devious Curses.esp")` (`GooBelt_WardedMonitorScript.psc` `GetCharm`),
  so Devious Curses is never a master (`EspVerifier.cs` master check).
- **Inventoried references (0.3.58 play-test):** `GetParentCell()`/`IsDeleted()` inference does not
  detect a reference in the player's inventory (`IsCharmHeld()` returned False while held), so the
  charm state is tracked explicitly (`_charmGranted`, `_ignoreRemovals`) and charm references are
  never deleted.
- **Warded cuffs sources:** device keywords `zad_DeviousArmCuffs` `0x3DF9` and `zad_DeviousLegCuffs`
  `0x3DF8` (`Devious Devices - Assets.esm`); visual ARMA sources `zadx_cuffs_Padded_Arms_ls_BlackAA`
  `0x184D` and `..._Legs_ls_BlackAA` `0x1855` (`Devious Devices - Expansion.esm`), world-model
  sources the Lustrous Black inventory ARMOs `0x1862` (arms) and `0x185C` (legs); ground models are
  DD's `cuffsPaddedArms_1.nif`/`cuffsPaddedLegs_1.nif` (`Data/GameForms.cs:71-72,85-93,158-159`). Both
  cuffs run `GooBelt_CuffsRenderScript` (`:1`), which extends `UD_CustomDevice_RenderScript` directly:
  UD's own cuff base adds tie-up behavior this mod does not want.
- **Collar:** worn slot 45 (`0x8000`; DD's Lustrous padded collar has flags 32768), device keyword
  `zad_DeviousCollar` (`0x3DF7`, Assets ESM).
- **Rune normal maps:** the user confirmed in game that the runes look right, so the green-channel
  direction is correct.
- **Warded textures:** DD padded UVs have outer-shell islands and inner-padding islands; the large
  textured atlas panels face the body (inner padding), the sparse black islands are the visible
  outer shell. Found with `tools/textures/export-uv-template.py`; runes go on the outer shell only.
- **Daedric letters:** the game's `Daedric` font (`$DaedricFont`) is in `interface/fonts_en.swf`
  (uncompressed in `Skyrim - Interface.bsa`) with vector outlines in a DefineFont3 tag; the same SWF
  has `Dragon_script`, `Dwemer`, `Falmer` and `Mage Script`.
- **Lustrous materials:** on DD's atlases the outer shell is a constant: diffuse 0, specular 255,
  environment about 74, flat normal. Inner padding: diffuse about 16, specular 33, environment about
  12. Metal parts: diffuse above about 25. `tools/textures/warded-materials.json` records the levels per
  island; the generator rasterizes in Python because ImageMagick's policy here blocks `@file` input.
- **UV layouts:** DD's `_go` ground meshes have the same islands as the worn belt, bra and collar, so
  the generator reads `_go` meshes for UVs. They ship in DD 5.2 but not in the DD NG mod alone.
- **Bra sources (2026-11-06):** recipe base `zad_braPaddedInventory` is `01775A:Devious Devices -
  Integration.esm`; keyword `zad_DeviousBra` is `00003DFA:Devious Devices - Assets.esm`; visual ARMA
  `zadx_chastitybra_Padded_LS_BlackAA` is `0012D3:Devious Devices - Expansion.esm` (female-only, one
  `braPadded` index-0 alternate texture, `BOD2` `0x04200000` = slots 56 + 51); rendered ARMO slot
  `0x04000000`.
- **Lustrous Black texture base:** belt TS `zadx_chastitybelt_ls_blackTS` is `000D62` and bra TS
  `zadx_chastitybra_ls_blackTS` is `05862A` (both `Devious Devices - Expansion.esm`), naming
  `devious\devices\Naaitsab\lustrous\{belt,bra}Padded_ls_*` and `devious\cubemaps\zad_chitin_e.dds`.
  Our texture sets name these paths directly (since 0.3.55). Details: `docs/custom-texture.md`.
- **Bra blocking scope:** two layers. `zad_DeviousBra` blocks another bra and makes UD's
  `EquipFilterPiercingN` refuse menu-driven nipple piercings (`UD_CustomDevice_EquipScript.psc:588-598`),
  but that filter allows silent equips (`zadEquipScript.psc:153`). UD's Abadon routes only check
  `WornHasKeyword(zad_DeviousPiercingsNipple)` (`UD_Outfit.psc:206-219`, `UDItemManager.psc:15`), and
  the Papyrus log showed `UD_OutfitAbadon` locking a piercing with the bra worn. So the rendered bra
  also carries `zad_DeviousPiercingsNipple` (`Devious Devices - Assets.esm:0x00CA39`), which makes DD
  count the wearer as having nipple piercings for vibration (`zadLibs.psc:1961`, `2057`). The body
  slot stays `0x04000000` only (a slot clash would displace worn items, not refuse them). It must not
  carry `zad_DeviousPlugAnal`, `zad_DeviousPlugVaginal`, `zad_DeviousPiercingsVaginal` or
  `zad_BraNoBlockPiercings`; the belt never carries the nipple keyword.

- **Warded DDS encoding is deterministic only single-threaded (2026-11):** ImageMagick 7.1.1-43's DDS
  encoder (`dds:cluster-fit`) is nondeterministic when multithreaded and byte-stable with
  `-limit thread 1` (`tools/textures/generate-warded-textures.py` `write_dds`). Probed by encoding the
  same 2048x2048 RGBA buffer three times each way: 3 distinct md5s multithreaded against 1 with the
  limit.

### Put-back and covered devices

The rule: `docs/spec/devices/warded.md` "Covered devices are put back". Source evidence follows.

- **Covered devices are put back (0.3.67; re-lock logic in this section unverified in game):**
  `GooBelt_WardedMonitorScript.psc:386-640` (`OnRestraintRemoved` `:451`, `RelockOne` `:535`,
  `ResetRelockState` `:608`), fed (0.3.69) by `GooBelt_WardedPlayerAlias.OnItemRemoved` on the Player
  alias with no inventory filter. Read from the pinned sources:
  - On a UD unlock the rendered device is what leaves the inventory
    (`UD_CustomDevice_EquipScript.psc:943`), so `OnItemRemoved` receives the rendered form.
  - UD aborts a lock when the wearer already wears the new device's type keyword
    (`UD_CustomDevice_EquipScript.psc:678`; `CheckConflict` true by default `:1022`). Our covers carry
    those keywords (`Records/Items.cs:44-57,64-72`), so the cover keyword is stripped for the lock.
  - `libs.LockDevice(force=true)` swaps out the worn device with the keyword
    (`zadlibs_UDPatch.psc:113-116`), i.e. our cover, so the lock is never forced.
  - UD's "belt prevents this plug" filter (`UD_CustomDevice_EquipScript.psc:452`) and the piercing
    filters (`:539,579`) return 0 when silent. `LockDevicePatched` adds the actor to `zad_AlwaysSilent`
    (`zadlibs_UDPatch.psc:110,135`) and DD's `ShouldEquipSilently` returns true for it
    (`DeviousDevicesNG/dist/scripts/source/zadEquipScript.psc:147-150`, outside the pinned sparse
    scope); `UD_CustomDevice_EquipScript.psc:1078` ORs more silent cases.
  - PO3 `RemoveKeywordOnForm`/`AddKeywordToForm` exist (`tools/deps/PAPYRUS/SRC_PO3/PO3_SKSEFunctions.psc:152-153`);
    UD detects the plugin with `PluginInstalled("po3_PapyrusExtender.dll")`
    (`UnforgivingDevicesMain.psc:596`); `tools/compile-papyrus.sh:62` includes `SRC_PO3`.
  - UD stores `UD_InventoryDevice` on the rendered form (`UD_CustomDevice_EquipScript.psc:324`);
    fallback `zadNativeFunctions.GetInventoryDevice` (`zadNativeFunctions.psc:39`).
  - Lockout, charm and quest isolation: `ExtendLockout` has one caller,
    `GooBelt_EquipScript.LockDevice` (`:66`), which only runs on our Warded inventory records
    (`Records/Items.cs:596-599`); the re-lock does not touch `_charmGranted`/`_ignoreRemovals`;
    `AddExposure` is called only by our belt render script (`GooBelt_BeltRenderScript.psc:16`).
  - The strip is on the shared base form, so Nicole wearing the same Warded record would briefly lose
    the keyword too (reasoned).
- **Quest and generic-blocked devices are not put back (0.3.109):** `GooBelt_WardedMonitorScript.OnRestraintRemoved` skips a
  covered device whose inventory or rendered record carries `zad_QuestItem` or `zad_BlockGeneric` (check at
  `GooBelt_WardedMonitorScript.psc:705-713`, trace "quest or generic-blocked device; not put back"). It mirrors the two DD
  keywords `GooBelt_SoulGooMonitorScript.IsExempt` checks, not its `UDCDmain.UD_QuestKeywords` loop: that would need a new
  script property, which existing saves' script instances do not pick up (AGENTS.md durable gotchas), so it is a deliberate
  non-goal. Evidence: DD's own remove-all helpers skip both keywords (`Devious Devices NG/Source/Scripts/zadLibs.psc:3058,3085,3101,3326`
  in the installed mod); the default `UnlockDevice` (genericonly False) still removes a BlockGeneric device
  (`zadLibs.psc:402-410`), which is the path the owning mod takes; the Magic Key skip is the 0.3.73 "Soul Key and the Magic
  Key" fact above (rests on `DeviousCurses.dll`, not re-probed). The owning mod then stops tracking the device, so a put-back
  copy would be an orphan. Devices carrying these keywords come from a one-off Mutagen scan of the maintainer's MO2 load order
  (scratch script, not in the repo): Laura's `Laura_PlugVagOrgasmInventory` ("Laura's Pleaser") and
  `Laura_PlugVagTeaserInventory` (BlockGeneric); Devious Curses `DCurses_NocturnalPiercing_Inventory`,
  `DCurses_MadnessPlug_Inventory`, `DCurses_MadnessPiercings_Inventory` (BlockGeneric); Unforgiving Devices
  `UD_ArmorSet01_PlugVag_Inventory`, `UD_ArmorSet01_PlugAnal_Inventory`, `UD_AbadonPlug_Inventory`,
  `UD_AbadonPlugAnal_Inventory` (`zad_QuestItem` on the inventory record only); the scan read each display name from its record.
  In-game behavior reasoned, unverified (R10).
- **Other mods' forced locks over our devices fail (load-order analysis, 0.3.109):** DD NG `zadLibs.psc:383-396`
  (`LockDevice(force=True)` goes through `SwapDevices`), `:457-489` (`SwapDevices` aborts when `UnlockDevice` of the worn device
  fails), `:406-410` (`UnlockDevice` refuses `zad_QuestItem`); UD `tools/deps/UnforgivingDevices/Scripts/Source/zadlibs_UDPatch.psc:36-180,186-217,267`
  (patched `LockDevice(force)` -> `SwapDevicesPatched` -> `UnlockDevice`, same refusals). Our inventory devices carry both
  keywords: generator `tools/GooBelt.Records/Records/Items.cs:88` (`ZadQuestItem` on the device keyword lists; also `:109,:123,:139,:152`)
  and `:999` (`ZadBlockGeneric`); verifier `tools/GooBelt.Records/Verify/ContentVerifier.cs:1181-1182`. Callers in the user's
  installed mods: Laura's Bondage Shop `mods/Laura/.../Laura_DeliveryIntro_QuestScript.psc` `EquipBelt` (`LockDevice(..., True)`,
  sets `RemoveBelt = 1` regardless of the result) and Trapped in Rubber `mods/trapped/Source/Scripts/tir_main_scr.psc`
  `AddOneDeviceToActor`/`SwapOneDevice` (~lines 617-670). Non-forced locks return True even when UD then refuses the item, so
  those quests continue without the device. Reasoned from source, unverified in game.
- **UD HUD icon vs re-lock timing (0.3.70 play-test: the icon stayed hidden; cause reasoned):** UD's
  per-type icon slot is shared (`UD_CustomVibratorBase_RenderScript.psc:81-95`); the new device shows
  it in InitPostPost (`:205-215`) while the old device hides it in `onRemoveDevicePost`
  (`:1199-1205`), which `removeDevice` (`UD_CustomDevice_RenderScript.psc:8040-8087`) runs after
  endScript, RemoveAllAbilities and Procces_UpdateModifiers_Remove, and only then sends
  `UD_Events.SendEvent_DeviceUnlocked` (`UD_Events.psc:50-61`: ModEvent `UDEvent_DeviceUnlocked`,
  String source, Form wearer, Form inventory, Form rendered). 0.3.71 `RelockOne` waits for that event
  (StorageUtil list `GooBelt_RelockUnlocked`) before locking.
- **Script-level arrays on old instances (0.3.69):** `Armor[] _queuedRendered` added to
  `GooBelt_WardedMonitorScript` in 0.3.67 logged `Cannot cast from None to Armor[]` and `Cannot create
  an array into a non-array variable` on a pre-existing save. The cause (variable absent from the old
  instance) is reasoned; 0.3.70 uses StorageUtil form lists (`StorageUtil.psc:27-77`) instead.
- **Put-back covers:** nine covers, in `GooBelt_WardedMonitorScript.PutBackCoverAt` order (`GooBelt_WardedMonitorScript.psc:535-562`):
  Warded belt, Goo Evolution belt, Goo-Steel belt, Soul-Goo belt, Pure Goo belt, Warded bra, Goo-Steel bra, then the Red and White
  Soul-Goo belts (ids in `GooBelt_Utils.psc` `GooSteelBeltRenderedId` etc.). The Soul-Goo catsuits are not covers. `FindPutBackCover`
  returns the first worn cover with the keyword; `RelockOne` strips the keyword from every worn cover carrying it (up to 16
  pairs) and `ResetRelockState` restores them all.
- **A worn cover and the Soul-Goo catsuit fought over the same plug (2026-11-28 log; fixed in 0.3.174):** with the Light Red
  Soul-Goo Catsuit and the Warded belt/bra worn, a trap added the vaginal and anal plugs. The catsuit blocked and removed
  them (`GooBelt_SoulGooMonitorScript.IsBlockedBySoulGoo`), the Warded monitor saw a covered removal and re-locked them
  (`OnRestraintRemoved`/`RelockOne`), and the re-lock raised another lock event. The log had 38
  `Soul-Goo blocks`/`Soul-Goo removing UD device` and 45 `queued covered device` lines and was still looping after a
  reload. The Soul-Goo monitor now leaves alone any device a worn put-back cover blocks
  (`GooBelt_SoulGooMonitorScript.IsHeldByWornCover`, through `GooBelt_WardedMonitorScript.IsPutBackCovered`), including a
  put-back already in progress (`IsPutBackPending`, for the window where `RelockOne` strips the cover keyword). Only the
  player has put-back covers. In-game unverified (TESTPLAN S7b).

### The Pure Goo Belt (0.3.110)

- `Actor.SetOutfit(Outfit akOutfit, Bool abSleepOutfit = False)` is native: `tools/deps/PAPYRUS/SRC/Actor.psc:170`.
- `zadNativeFunctions.GetWornDevice(Actor, Keyword, Bool fuzzy = False)` returns the worn inventory device for a
  keyword: `tools/deps/PAPYRUS/SRC_DD/zadNativeFunctions.psc:78`.
- UD's `LockDevice` adds the inventory item back when it is missing, so a destroyed quest belt can be refitted from the
  inventory item: `tools/deps/UnforgivingDevices/Scripts/Source/zadlibs_UDPatch.psc:121-122,210-211`.
- Concentrated black goo locks a UD Abadon outfit: `UD_ConcBlackGoo_AME.psc:15` calls
  `UD_AbadonQuest_script.AbadonEquipSuit` (`UD_AbadonQuest_script.psc:147-151`), which calls
  `UDOTM.LockAbadonOutfit`; the suit chosen is `final_finisher_pref`.

### The Pure Goo Suit (0.3.117)

- The wearing-topic offer is gated on `GetQuestRunning == 0`, `GetStage < 100` and `GooBelt_SoulGooArmorRecipesUnlocked == 0` (0.3.216): completion unlocks the recipes and reaches stage 100, hiding the topic, while a wait-timeout `Stop()` leaves both completion markers unset and the offer returns. `PureGooSuitVerifier` asserts the guards; the 0.3.215 run showed the offer returning after completion.
- **Black catsuit replacement (0.3.218):** the 2026-12-29 log showed UD leaving Nicole's Black Soul-Goo Catsuit worn after three removal attempts (`unlock ... did not remove it`, no UD `unlockDevice` call), then the Red catsuit lock failing on the old rendered record `3000097E`. `EquipNicoleSet` and `EquipNicoleChosenSet` now call `ForceRemoveStuckPiece` after the normal removal attempt, directly stripping leftover rendered/inventory copies and removing the UD entry before fitting the replacement. `NicoleMarriageVerifier.Controls` checks the source path; in-game re-test pending.
- Follower INFOs are gated on the `VoicesFollowerNeutral` voice list (`Skyrim.esm` `0D23AC`), which includes
  `FemaleSultry`, Nicole's voice type until 0.3.123 (read from `Skyrim.esm` records, 2026-11-18); `GooBelt_NicoleVoice` is not in the list, so the follower INFOs and the recruit topic no longer apply to her from 0.3.124.
- The recruit topic `DialogueFavorGenericFollowBranchTopic` (`0B0EE6`, INFO `0B0EE9`) is conditioned on
  `PotentialFollowerFaction`, `GetRelationshipRank` >= 1 and `PlayerFollowerCount` (`0BCC98`) == 0 (`Skyrim.esm`
  records).
- The dismiss topic `DialogueFollowerDismissTopic` (`05C80C`) has the generic INFO `07A1EA`, whose fragment properties
  our `TIF_GooBelt_NicoleDismiss` repeats (`DismissFollower(0, 0)`, `Scripts/Source/TIF_GooBelt_NicoleDismiss.psc:10`).
- `DialogueFollowerScript` (`SetFollower`, lines 26-38; `DismissFollower`, lines 89-138 in the vanilla source): only the
  stripped stub is in `tools/deps/PAPYRUS/SRC_LAL/DialogueFollowerScript.psc`, so those line numbers are not confirmable
  in this checkout; our calls are `TIF_GooBelt_PureGooSuitFollow.psc:9` and `TIF_GooBelt_NicoleDismiss.psc:10`.
- Vanilla uses `Cell.Reset()` on a quest's cell (`CR02QuestScript.psc:14`) and `SetPlayerTeammate(true, false)` for a quest
  companion (`CR12QuestScript.psc:20`); neither vanilla source is in the checkout, so these citations are from the
  spec, not confirmed here. Ours: `GooBelt_PureGooSuitQuestScript.psc:67,83`.
- UD treats a member of `CurrentFollowerFaction` as a follower: `UnforgivingDevicesMain.psc:1493-1501`
  (`ActorIsFollower`, `isInFaction(UDCDmain.FollowerFaction)` at line 1500; `UDCustomDeviceMain.psc:123`).
- Mutagen's `DialogTopic.DeepCopy` carries the master's INFOs/Responses, so the override clears `Responses` first
  (`Records/DialoguePureGooSuit.cs:127-129`).

- UD's help menu lists every device registered on the actor and has no flag that hides one
  (`UD_CustomDevice_NPCSlot.psc:222-286`, `GetUserSelectedDevice`). Its key route counts the helper's inventory as well as the
  wearer's (`UD_CustomDevice_RenderScript.psc:4135-4136`, in `NthLockMinigamesAllowed`, line 4113).
- `zadlibs_UDPatch.psc` counts lock operations per actor in the StorageUtil key `UDLockOperations` (`+1` at lines 74, 240, 374;
  `-1` at lines 181, 340, 450); `GooBelt_NicoleScript.psc:49-58` reads it.

### Soul-Goo set, armored sets and enchanting

- A hood hides an NPC's FaceGen hair only with slot 41 (Long Hair); the player's hair hides with slot 31 alone. Evidence
  (records): UD's Abadon hood ARMA `zadNG_ExtremeHoodEboniteBlack_AA` is 0x02004802, the vanilla hood ARMAs
  (MageApprenticeHood*, MonkHood*) are 0x2802, and DD's `03D854` is 0x1002 (our hood hid only the player's hair in 0.3.110).
  Since 0.3.113 the hoods take 31, 41 and 43 (0x2802, as the vanilla hoods; since 0.3.112 with 41, not Circlet, so
  circlets can be worn) via our `GooBelt_SoulGooHood_*AA` copies
  (the six `GooBelt_SoulGooHood_*AA` records). Reasoned from records; in-game confirmation pending.

#### Black Soul-Goo set sources (2026-11-13)

- **DD sources and keywords** (probe of `Devious Devices NG` ESMs): rendered `zadNG_beltEboniteBlack_RD`
  `A2001F` (`zad_DeviousBelt`, slot 49), `zadNG_CatsuitLatexBlack_RD` `A1001C` (`zad_DeviousSuit`, slots
  32/34/38), `zadx_catsuit_gloves_black_Rendered` `03D2C7` (`zad_DeviousGloves`, 33),
  `zadx_catsuit_balletboots_black_Rendered` `03D2D5` (`zad_DeviousBoots`, 37),
  `zadx_hood_rubber_openeyesmouth_black_Rendered` `03D85A` (`zad_DeviousHood` + `zad_PermitOral`, 31/42).
  The Tight catsuit and the belt exist only in DD NG's Expansion ESM (`A1xxxx`/`A2xxxx`).
- **Punisher Suit** `UD_PunisherCatsuit_ScriptInstance` `UnforgivingDevices.esp:1342DC` carries
  `zad_DeviousBelt`, `zad_DeviousGloves`, `zad_DeviousSuit`, `zad_DeviousBondageMittens` and occupies
  slot 49 among others; its belt behavior is the keyword.
- **Type conflict:** UD refuses a lock when `WornHasKeyword(zad_DeviousDevice)` and `CheckConflict`
  (`UD_CustomDevice_EquipScript.psc:678`, default true except heavy bondage/hobble `:988-1023`); it runs
  for silent equips. DD-only devices: `zadEquipScript.psc:181`, no hook. `GooBelt_EquipScript` extends
  `UD_CustomDevice_EquipScript`, so it can override `CheckConflict` for its own incoming devices.
- **Slot-based belt lookup:** `GetWornRenderedDeviceByKeyword` returns the device in DD's fixed slot
  (`zadlibs_UDPatch.psc:502-529`); `ActorBelted` prefers the harness slot when `zad_DeviousHarness` is
  worn (`UDCustomDeviceMain.psc:2218-2238`), so a harness keyword on a non-slot-58 item makes plugs
  reachable (`UD_CustomPlug_RenderScript.psc:101-112`).
- **Per-type StorageUtil state** keys on the primary keyword (`zadEquipScript.psc:1599-1608`,
  `zadLibs.psc:3011`); safe while no two worn devices share one.
- **Lock accessibility:** `UD_LockList` bits 8-14 (`UD_CustomDevice_RenderScript.psc:325-349`);
  `GetNthLockAccessibility` (`:2440`), `UpdateLockAccessibility(i, delta)` (`:2621-2633`, mutexed).
  Zero blocks key, lockpick and repair for the wearer alone (`:4113-4146`) but not a helper or
  telekinesis (`:3575-3594`); struggle/cut use `UD_durability_damage_base`/`UD_CutChance`
  (`:1223-1259`). A new instance re-patches its locks (`:974-978`).
- **Monitor signals and removal:** `UDEvent_DeviceLocked` is sent after registration (`:1038`,
  `UD_Events.psc:21-32`); `DDI_DeviceEquipped` fires before UD's `_Init` (`zadLibs.psc:1379-1398`).
  There is no pre-lock veto. `unlockRestrain` (`:1422-1470`) is the path that unregisters; it removes
  quest devices listed in `UD_QuestKeywords` (`:1456-1464`), so quest items are filtered first.

#### Enchantable Soul-Goo clothing (0.3.102)

- Skyrim.esm keywords, checked by `SoulGooVerifier.VerifyEnchantKeywords` (EditorID per FormID): `0C27BD`
  `MagicDisallowEnchanting` (was mislabeled `ArmorClothingKeyword`), `0FF9FB` `VendorNoSale` (was
  `VendorItemArmorKeyword`), `0A8657` `ClothingBody`, `10CD13` `ClothingHands`, `10CD12` `ClothingFeet`,
  `10CD11` `ClothingHead`; also `06C0EC` ArmorCuirass, `06C0EF` ArmorGauntlets, `06C0ED` ArmorBoots, `06C0EE`
  ArmorHelmet, `06BBE8` ArmorClothing (`GameForms.cs:69-76`).
- Enchant options are keyword-gated: every `EnchArmor*Base` ENCH has a worn-restriction FLST of item keywords.
  Every one that lists an `Armor*` slot keyword (Cuirass/Gauntlets/Boots/Helmet) also lists the matching `Clothing*`
  one (checked over all 34 `EnchArmor*Base` ENCHs, 2026-11-14). `ClothingBody`: Health, HealRate, Stamina,
  StaminaRate, MagickaRate, ResistPoison/Disease and schools (Alteration, Conjuration, Destruction, Illusion,
  Restoration), Smithing, LightArmor, HeavyArmor. `ClothingHands`: OneHanded, TwoHanded, Block, Unarmed, Sneak,
  Pickpocket, Lockpicking, Carry, Alchemy, Marksman, Magicka, Smithing, LightArmor, HeavyArmor. `ClothingFeet`:
  Muffle, ResistFire/Frost/Shock, Sneak, Carry, OneHanded, TwoHanded, Stamina, StaminaRate, Pickpocket.
  `ClothingHead`: Waterbreathing, Alchemy, Marksman, Magicka, MagickaRate, Lockpicking, schools, Restoration.
- DD equips the inventory device too while locked (`zadEquipScript.psc:232-235`), so an enchantment on it applies
  while worn (reasoned, unverified in-game). Armor type does not affect enchantability; our items stay
  `ArmorType.Clothing`, rating 0. TIR keeps `MagicDisallowEnchanting` and a fixed EITM instead.
- Verified in game on 0.3.102 (user play-test, Black catsuit): the enchanter lists a slotless (BOD2 0) item, enchanting
  unworn and while worn works, the enchantment shows in Active Effects and survives a re-lock (EN2, EN3, EN5). Since 0.3.105 only
  the armored pieces are enchantable. Still open: EN4 and the enchantment text on the item card (EN8). TIR requires Equip
  Enchantment Fix (Nexus 42839) because script-equipped enchantments can fail to apply.
- (The items above are historical: they describe the 0.3.102 Black clothing keywords, `ClothingBody` etc., which 0.3.105
  removed; the current scheme is in "Armored Soul-Goo sets" and "Enchanting scope and Devious Interests" below.)

#### Armored Soul-Goo sets (0.3.103)

- Vanilla stats read from Skyrim.esm by parsing the ARMO `DATA`/`DNAM` records (2026-11-14; the verifier now asserts them,
  `SoulGooVerifier.VerifyEnchantKeywords`): ArmorDaedricCuirass `01396B` rating 49 weight 50, Gauntlets `01396C` 18 / 6,
  Boots `01396A` 18 / 10, Helmet `01396D` 23 / 15 (0.3.170: the verifier still asserts these for the rating source, and asserts our Heavy inventory records' own weights 40/6/6/6); ArmorDragonscaleCuirass `01393E` 41 / 10, Gauntlets `01393F` 12 / 3,
  Boots `01393D` 12 / 3, Helmet `013940` 17 / 4. Keyword FormIDs asserted by EditorID: ArmorHeavy `06BBD2`, ArmorLight
  `06BBD3`, ArmorCuirass `06C0EC`, ArmorGauntlets `06C0EF`, ArmorBoots `06C0ED`, ArmorHelmet `06C0EE` (`GameForms.cs`).
- DD Expansion sources (inventory record / armature, local IDs, read from the ESM dump and asserted by the verifier
  against the plugin's links and `Devious Devices - Expansion.esm`), the same for Heavy and Light since 0.3.107 (0.3.103-0.3.106 used the
  Tight Leather catsuit `zadNG_CatsuitLeather*_ID` `A10003`/`A1000B`/`A1000D` and boots `zadNG_BalletBootsLeather*_ID`
  `A2008A`/`A200A8`/`A200B0` for Light): catsuit (Tight Ebonite/Latex `zadNG_CatsuitLatex*_ID`) Black `A1001B`/`A1001D`, Red
  `A10023`/`A10025`, White `A10027`/`A10029`; boots (Tight Ebonite long ballet boots `zadNG_BalletBootsEbonite*_ID`)
  `A20085`/`A20084`, `A200A4`/`A20096`, `A200AC`/`A200A0`; gloves (both classes,
  `zadx_catsuit_gloves_*_Inventory`) `03D2C6`/`03D2C2`, `03D91A`/`03D8A7`, `03D91E`/`03D8A9`; hood (both classes,
  `zadx_hood_rubber_openeyesmouth_*_Inventory`) Black `03D859` with `03D854`+`20025B`+`200264`+`20026C`, Red `001843`/`00183E`,
  White `05850A`/`05850C` (no beast-race armatures for red and white).
- Records: 48 ARMOs (`GooBelt_SoulGoo{Heavy,Light}{Black,Red,White}{Catsuit,Gloves,Boots,Hood}_*`; class, color, piece order; inventory then rendered), four FLSTs (`GooBelt_SoulGoo{Catsuits,Gloves,Boots,Hoods}Rendered`)
  (`Data/FormIds.cs`); the monitors read the lists (`GooBelt_SoulGooMonitorScript.psc`
  `WearsAny`/`IsCover`, `GooBelt_WardedMonitorScript.psc` `CoverAt`/`CoverCount`/`ResetRelockState`).

#### Enchanting scope and Devious Interests (0.3.105)

- Scope decision: the original Black Soul-Goo pieces are not enchantable; only the 24 armored ones are (`Records/Items.cs`,
  `Records/ArmouredSoulGoo.cs`). Play-test of 0.3.102 on the Black catsuit (user report): enchanting works unworn and worn,
  the enchantment shows in Active Effects and survives a re-lock (EN2, EN3, EN5).
- DI check is at equip time: `mods/DeviousInterests_v/Source/Scripts/din_PlayerScript.psc:65-73` (`OnObjectEquipped`,
  `Utility.Wait(0.5)`, then `UnequipItem` if `IsNakedTime` and the base form has `ClothingBody` or `ArmorCuirass`; Papyrus.log
  showed DD's "OnUnequipped ... Attempt to remove quest item" loop). `din_Main.psc:790` (`WornHasKeyword`, strip-event trigger)
  still sees `ArmorCuirass`: accepted by the user. Wiring: `GooBelt_EquipScript.psc` `HideKeywordForEquip` (first statement of
  `OnEquipped`, `OnUnequipped`, `LockDevice`; the parent `zadEquipScript`/UD `OnUnequipped` re-equips a quest item), gated by
  `GooBelt_SoulGooMonitorScript.DeviousInterestsInstalled` (`Game.GetModByName("DeviousInterests.esp") != 255`, as
  `GooBelt_GuardMonitorScript.psc:75` does for Devious Curses); restore `OnUpdate` 5 s after the last equip and in `Setup`.
- Known-unknown (reasoned, unverified): whether the armored records' missing DESC makes the item card and enchanter show the
  enchantment text and magnitude (EN8); whether PO3's base-form keyword removal is seen by DI's `HasKeyword` 0.5 s later (DI1).

#### Armor rating needs a slotted record (0.3.106)

- Verified in game on 0.3.106 (user): with the armored pieces locked on, the inventory armor total rises (the rating on the
  slotted rendered record counts).
- Verified in game on 0.3.106/0.3.107 (user, god mode off): Heavy/Light Armor skill XP is gained when hit wearing the armored
  pieces; Well Fitted, Custom Fit, Juggernaut and Agile Defender raise the armor value with them. Matching Set did not, as
  expected (see "Matching Set needs a material keyword (0.3.108)" below); the fixed-enchantment fallback is not needed.

#### Matching Set needs a material keyword (0.3.108)

- Source: Skyrim.esm perk records. Vanilla Matching Set perks need `WornApparelHasKeywordCount >= 4` of one material keyword:
  MatchingSetHeavy (`00107832`) ORs ArmorMaterialDaedric / Dragonplate / Dwarven / ImperialHeavy / Orcish / Iron / IronBanded /
  Steel / SteelPlate (vanilla quirk: no Ebony); the light one (`00051B17`) ORs ArmorMaterialDragonscale / Elven / Leather / Glass /
  Hide / Scaled / Stormcloak / ArmorNightingale / ArmorDarkBrotherhood. Well Fitted (`00058F6F`) and Custom Fit (`00051B1B`) count
  the four slot keywords of one class instead (+25% with all four), Juggernaut (`000BCD2A`) and Agile Defender (`000BE123`) the
  class keyword (+20% at rank 1).
- The 24 rendered armored records therefore carry `ArmorMaterialDaedric` `06BBD4` (Heavy) or `ArmorMaterialDragonscale` `06BBD6`
  (Light) (`Records/Items.cs` `BuildRendered`, `Records/ArmouredSoulGoo.cs` `Spec`); inventory records and every other device carry
  none (`Verify/SoulGooVerifier.cs` `VerifyKeywords`, `VerifyEnchantKeywords`). In-game effect of the material keyword is
  unverified until TESTPLAN AR3 on 0.3.108.
- Verified in game on 0.3.105 (user play-test, AR2): the armored inventory items show their armor rating on the item card,
  but the inventory's armor total stays 0 with them locked on. The rating of a slotless (BOD2 0) inventory ARMO is ignored; only
  slotted worn armor counts. The rendered record (slotted, playable, nameless, default race; `Records/Items.cs` `BuildRendered`)
  now carries the type, rating, class and slot keywords; it keeps `MagicDisallowEnchanting` and weight 0. The inventory record keeps
  its rating for the item card only. Because the rendered catsuit now carries `ArmorCuirass`, the Devious Interests hide/restore
  covers it too (`GooBelt_EquipScript.HideKeywordForEquip`, list `GooBelt_SoulGooArmouredCatsuits`, 12 forms).

- Armored Soul-Goo tempering was removed in 0.3.158 after T-probes 1 and 2 failed (play tests 2026-11-27): `GetItemHealthPercent()` and
  `RegisterForMenu` on the scripted inventory instance fail with "no native object bound to the script object", and writing the worn rendered
  copy's health with `WornObject.SetItemHealthPercent` changed the stored value (1.0 to 1.5) but `DamageResist` stayed 13 immediately, after
  3 s and after the inventory menu. The recipes (0x0009ED-0x000A04) and the debug global (0x000AEF) are retired IDs.
- Verified in game 2026-11-27 with the SKSE probe `gbtemper` (`native/src/TemperProbe.cpp`, `docs/native-temper-probe.md`; Light Red
  gloves, inventory 0x340008E2, rendered 0x340008E3): native code reads and writes `ExtraHealth` on the slotless inventory item's worn extra
  list. Copying 1.5 onto the rendered copy's worn list left `DamageResist` at 13, and so did `Actor::WornArmorChanged()`. Unequipping and
  re-equipping the rendered copy (`ActorEquipManager`) raised it to 22 (skill and perks applied by the engine), the inventory menu agreed,
  DD/UD did not react, and it persisted across a save and reload. So the engine counts a worn item's temper on equip only. Scrab's
  `ExtraTextDisplayData::temperFactor` stayed absent on the seeded item, so Scrab's `GetTemperFactor` cannot stand in for the read.
  The plugin builds on Linux with clang-cl + lld-link + xwin (`tools/build-native.sh`, CommonLibSSE `commonlibsse-gg`, as UDN).
- Optional tempering (0.3.160, reworked in 0.3.163) applies that finding. `GooBelt_SoulGooPlayerAlias.SyncTemper` calls the natives of
  `native/src/Tempering.cpp` (`GooBeltNative.psc`): `CopyWornTemper` copies the inventory item's worn `ExtraHealth` onto the rendered copy's
  worn list and returns True on a change; the script then does the quiet re-equip (UD's ignore-unequip guard, `UnequipItemEx`,
  `EquipItemEx`). Triggers: UD's lock event for a Soul-Goo piece (`GooBelt_SoulGooMonitorScript.OnUDDeviceLocked`), the Crafting Menu
  closing and a game load, all in Papyrus. The 24 inventory FormIDs are `GooBelt_FormIds.ArmoredSoulGooInventory` (generated, contiguous
  from 0x8C0 in steps of 2; the generator throws if that stops holding). The 24 recipes live in the ESL plugin `GooBelt - Tempering.esp`
  (own FormIDs 0x800-0x817, `Data/TemperingIds.cs`). Both the DLL and that ESP ship in the FOMOD folder "30 Tempering"; `GooBeltNative.pex`
  is in the core. Spec: `docs/spec/devices/soul-goo.md` "Tempering (optional)".
  CommonLib facts used (vcpkg headers and `ref/clib` sources): `RE/E/ExtraDataList.h:165-198` `GetByType`/`HasType`/`RemoveByType`/`Add`
  (the first three take the list's `BSReadWriteLock`, `ExtraDataList.cpp:88,132,418`), `RE/T/TESObjectREFR.h:408` `GetInventoryChanges(bool
  a_noInit)` (null when not initialized and a_noInit, `TESObjectREFR.cpp:506-515`), `RE/I/InventoryChanges.h:100` `entryList`,
  `RE/I/InventoryEntryData.h:64` `extraLists`, `RE/I/IVirtualMachine.h:147` `RegisterFunction(..., a_callableFromTasklets = false)`,
  `SKSE/Interfaces.h:226-245` `PapyrusInterface::Register`.
- **Vanilla jail and the engine Quest Item flag (2026-11-29; behavior unverified in game):** the base-record Quest Item flag is `0x00000400` (UESP record flags; `SkyrimMajorRecordFlag` in Mutagen 0.54.4 does not name it, so it is set through `MajorRecordFlagsRaw`). This is **not** the CK "Quest Object" reference-alias flag described in AGENTS.md. The expected jail behavior is that `RemoveAllItems` with the default `abRemoveQuestItems=false` leaves quest-flagged items on the player and stores no copy in the evidence chest; a modded jail that passes `abRemoveQuestItems=true` or calls `RemoveItem` directly is not covered. `DeviceFactory.BuildDevice` sets the flag on both records of every non-`NicoleOnly` spec; `Items.Implant.cs` sets it on the implant pair. `DeviceChecks.VerifyQuestItemFlags` only proves the bit is present. `GooBelt_EquipScript.OnContainerChanged` is the move-back fallback; the implant uses it, so IM14 verifies both the engine flag and the move-back. If IM14 fails, add the implant move-back/alias fallback rather than claiming the flag works.
- **Dropping `zad_Lockable` (2026-11-29):** the ring and implant rendered records no longer carry `zad_Lockable`; UD still locks and manages them through `UnforgivingDevice` (`UD_CustomDevice_EquipScript.psc:730` requires only that keyword) and the ring/implant stay non-removable through `zad_QuestItem` plus our render guard. Side effects: UD's `ShowUndressArmorMenu`/`UndressAllArmor` (`UDCustomDeviceMain.psc:1657`, `1765`) and `PlayerIsRestrained`-style `WornHasKeyword(zad_Lockable)` checks no longer see them, and our own Pure-Goo/Evolution "Okay" restraint conditions (`Dialogue.cs:692-700`) stop counting them. Both are slotless and carry `SexLabNoStrip`. UD's `UnlockDevice`/`RemoveQuestDevice` warn and locally null the rendered argument for a non-`zad_Lockable` device (`zadlibs_UDPatch.psc:233`, `:360`) but fall back to `libs.GetRenderedDevice(inventory)`; the ring divorce removal must be play-tested.
- Jail temper loss (play test 2026-11-27, reasoned from source): when the jail strips a locked quest device, DD NG `zadEquipScript.psc` OnUnequipped
  (~270-290, "Caught and prevented unauthorized removal attempt!") calls `akActor.EquipItem(deviceInventory, false, true)` when the inventory item is
  not equipped. The tempered instance had already moved to the evidence chest, so the player is given a new untempered copy (Papyrus `EquipItem`
  adds the item when the actor has none: CK docs, unverified). The tempered copy may return on release as an extra copy that the Warded repair
  can remove. Hence the per-actor temper record restored by `SyncTemper`.
- Jail destroys locked devices in the chest (Papyrus.0.log 2026-11-27 10:26:49-10:28:54, P:715-760, P:752, P:757-760, P:893, P:904, P:1016, P:1022;
  DD NG source): `zadEquipScript.OnContainerChanged` (`DeviousDevicesNG/dist/scripts/source/zadEquipScript.psc:380-430`, the "switching containers"
  branch at :425-427) calls `akNewContainer.RemoveItem(deviceInventory, 1, true)` with no destination, destroying the chest instance with its
  ExtraHealth and enchantment; `OnUnequipped` "Caught" (:281-289) then `EquipItem`s a new copy. Which branch wins is a race (`unequipMutex`/`avoidRaceCondition`,
  :272, :387); gloves and binder survived, six devices were destroyed. UD's pattern for moving a device back is
  `UD_CustomDevice_EquipScript.psc:190-195` (`removeItem(..., giver)`). CommonLib `TESObjectREFR::RemoveItem(obj, count, reason, ExtraDataList*, moveToRef)`
  is at `RE/T/TESObjectREFR.h:266`; `GetInventory(filter)` at :404 gives the counts. 0.3.165 fixes it (see Active known-unknowns).
- Natives run on Papyrus VM job threads (observed, 0.3.163 play test: thread ids 1224, 3540, 1004, 3520, 1932; kDataLoaded 3072).
- Why the 0.3.161 sync crashed (research 2026-11-27, reasoned from sources): SKSE64 v2.2.6 `skse64/Hooks_Threads.cpp:19-54` drains the AddTask
  queue from both `Main::Update` (AE id 36564, main thread) and AE id 36588, which the "Job_Post_process" BSJobs worker calls (ids
  39092/69344/68445 per AddressLibraryDatabase skyrimae.rename), so `SKSE::TaskInterface::AddTask` callbacks may run on a job thread; the
  crash was an access violation walking `InventoryChanges::entryList` while UD re-rendered devices after a load. No inventory lock exists
  (`InventoryChanges.h:63-71`); `ExtraDataList` has its own `_lock` that CommonLib's accessors take.
- Natives and threads: CommonLib `IVirtualMachine.h:126` `RegisterFunction` defaults `callableFromTasklets=false`; SKSE `PapyrusVM.h:207` NoWait
  flag is "set this only if your function is thread-safe"; SKSE registers EquipItemEx/UnequipItemEx/SetItemHealthPercent without it and po3
  keeps its inventory functions default. Observed in the 0.3.163 play test: natives without the flag ran on several different Papyrus VM threads, not
  the kDataLoaded one (different thread ids do not show whether the main thread is blocked meanwhile); the context is the same as SKSE's own
  SetItemHealthPercent/EquipItemEx (`PapyrusWornObject.cpp:526`, `:384-390`, `:103-118`), which is why the DLL now only exposes natives.
- SKSE `PapyrusActor.cpp:242-345` `EquipItemEx`, when the item is not equipped, equips `extendDataList->GetNthItem(0)` (the first extra list), so
  with a single stack the tempered list is re-equipped; with the in-game probe above (copy the value to the worn list, then unequip and
  re-equip: 13 to 22, persists across save and load) this is why the quiet re-equip works; `WornArmorChanged()` alone does nothing.

### Panel gag and bondage mode

#### Warded Special menu and panel gag source (2026-11-14)

- **UD Special menu:** the Special MESG is shown by `_specialMenu()`
  (`UD_CustomDevice_RenderScript.psc:3091-3099`) from `UD_SpecialMenuInteraction(WH)` (`:290`,
  `:295`); `proccesSpecialMenu` returning True closes the device menu. The Special button appears
  only if `allowSpecialMenu` and some `currentDeviceMenu_switch1-6` is set
  (`UDCustomDeviceMain.psc:389-400`); all switches are reset before `onDeviceMenuInitPost`
  (`resetCondVar`, `UDCustomDeviceMain.psc:338-360`), so the device sets its switch there. Our
  MESG is conditioned like UD's own (`GetVMQuestVariable` on UD quest `0x15E73C`,
  `::currentDeviceMenu_switch3_var` == 1, e.g. `UD_DefaultCustomPanelGag_SpecialInteractionMsg`
  `0x15289C`). `Message.Show` returns the absolute button index, including hidden buttons.
- **Warded menu plumbing:** `HasWardedMenu`, `WardedLockoutMsg` and `UD_SpecialMenuInteraction(WH)`
  are set only on the five Warded rendered records; the monitor is found via
  `GooBelt_Utils.WardedMonitor()` (the Warded monitor quest). Gate: `CanExtendManually` = Trapped in Wards
  stage >= 20 and not `ShouldHold()`; cap: `MaxLockoutDays` = 30 on every lockout path
  (`ExtendLockout`, `HoldLockout`, `ReleaseHeldLockout`, manual).
- **Panel gag model source (batch A):** DD Expansion `zadx_GagEboniteHarnessPanel_scriptInstance`
  `0x00D4F2` (ArmorAddon `0x0116DE`, enchantment `0x00DFD3`, panel-gag keyword in Assets
  `0x01F306`); inventory `zadx_GagEbonitePanelInventory` `0x00D4F3` with `zadGagPanelScript`, plug
  `0x00D4FB`. UD's `UD_AbadonGagPanel_ScriptInstance` (`UnforgivingDevices.esp` `0x13FFBA`) uses
  the same mesh but has no ArmorAddon of its own, and its inventory sets DestroyOnRemove=True.

#### Panel gag and bondage monitor (0.3.94)

- **Plug state (retired 0.3.170):** UD's `isPlugged` is the panel faction rank test, a rank of 0 meaning the plug is out
  (`UD_CustomPanelGag_RenderScript.psc:223-229`); `GooBelt_Utils.GagPlugged` used the same test.
- **Device init:** `InitPostPost` runs after the lock (`UD_CustomDevice_RenderScript.psc:1038-1044`),
  where the gag wakes the monitor.
- **Removal hook:** `onRemoveDevicePost` is called from `UD_CustomDevice_RenderScript.psc:8083` and
  `UD_CustomDevice_NPCSlot.psc:1022`, where the gag wakes the monitor again.
- **Drool:** UD gags drool from `UD_CustomGag_RenderScript.psc:19-29`; our gag copies the hourly 34
  percent roll.
- **Scripted removal:** `GooBelt_RemovalAuthorized` is now checked in `GooBelt_DeviceRenderScript.IsScriptedRemoval`
  for every device; `KeyUnlockable` false removes the key route (`LockMinigameAllowed` 0, menu sealed).

#### Bondage mode (0.3.95)

- **Bound effects:** DD's lock path starts the bound idle only when `CanApplyBoundEffect` is true:
  `UD_CustomDevice_EquipScript.psc:881-882` calls `libs.StartBoundEffects`, and `CanApplyBoundEffect`
  (`:980-985`) is true for any device with `zad_DeviousHeavyBondage`, hobble skirt or pony gear.
- **UD's invisible armbinder:** `UnforgivingDevices.esp` `0x156EEB` is a nameless, scriptless ARMO (slot
  46, enchantment `0x068BDB`, keywords `0x05226C`, `0x00CA3A`, `0x156EEE`, `0x02B5F0`, `0x043F84` and
  SexLab `0x02F16E`), equipped by `UDCustomDeviceMain.AddInvisibleArmbinder`
  (`UDCustomDeviceMain.psc:577-596`); our binding copies its keywords except `zad_InventoryDevice` (0.3.100, below).
- **Names:** DD's rendered records and UD's invisible armbinder have empty names, which keeps them out of
  the inventory list; the render script reports `DisplayName` to UD's menus.
- **Inventory-disabled menu:** UD opens the heavy-bondage device's menu through `getHeavyBondageDevice`
  (`UD_CustomDevice_NPCSlot.psc:1415-1428`), which is why the arm release is on the restraint's own menu.
- **Equip gate:** `GooBelt_EquipScript.OnEquippedFilter` returns 2 (refuse and unequip) unless
  `GooBelt_BondageEquipAuthorized` is set around the monitor's own `LockDevice`
  (`GooBelt_EquipScript.psc`, `RequiresBondageMode`).
- **Records and gate:** verifier PASS 2443 checks, 36 PEX; the Soul-Goo binder and binding records (`GooBelt_SoulGoo{Armbinder,Boxbinder,Butterfly,Binding}_*`) and `GooBelt_BondageSpecialMsg`.

#### Event-driven bondage monitor (0.3.98)

- **Records:** SPEL `GooBelt_BondageCombatAbility` (Ability, constant, self, one effect with
  exactly one condition `IsInCombat == 1` on the subject) and MGEF `GooBelt_BondageCombatEffect`
  (Script archetype, constant, self, hide in UI, script `GooBelt_BondageCombatEffect`, no
  properties); built in `tools/GooBelt.Records/Records/BondageCombat.cs`, asserted in
  `BondageVerifier.VerifyCombatAbility`. Mutagen's `IsInCombatConditionData` is the condition
  (`Mutagen.Bethesda.Skyrim` 0.54.4). The monitor quest still sets two properties; the ability is
  resolved with `GooBelt_Utils.BondageCombatAbility` (old-save safe). Verifier PASS 2452, 37 PEX.
- **Cached forms and state:** `GooBelt_BondageMonitorScript.EnsureForms` resolves zadLibs, UD main, both
  monitors, the combat ability and the four restraints (scalar variables only, so an old save's
  instance takes them); the Warded rendered forms are compared through
  `GooBelt_WardedMonitorScript.IsWardedRendered` (its own cached properties).
- **Wakes:** `ScheduleReal` never replaces a sooner pending real-time wake; `FinishReconcile` plans the
  wakes still needed (backoff retry, after-combat delay, earliest manual return on game time). Item
  events come from `GooBelt_WardedPlayerAlias` (unfiltered, `NotifyItemChanged`); a failed step is held
  for 5 real seconds so its own inventory events do not retry it.
- **Due return during a pass (0.3.99, seen in game):** a manual arms release followed at once by the
  Wait menu let game time pass the hour before `FinishReconcile` read it, so no game-time wake was
  registered and the arms stayed off until an unrelated event (pulling the plug) started a pass.
  `FinishReconcile` now schedules a soon pass for a return already due, outside combat, the
  after-combat delay and any retry hold (Papyrus.0.log 2026-11-14 13:02:37-13:03:20: unlock, save,
  no re-bind).
- **Devious Interests re-locks removed inventory devices (0.3.100, seen in game):** with bondage
  addiction level 3, `din_PlayerScript.OnItemRemoved` re-locks any removed item that carries
  `zad_InventoryDevice` and lacks `zad_BlockGeneric` (Devious Interests `din_PlayerScript.psc:17-40`, MO2 mod
  `DeviousInterests_v`). The binding's rendered record had copied `zad_InventoryDevice` from UD's invisible
  armbinder, so when UD removed the binding DI re-locked the rendered record alone; UD then logged "Aborting
  Init ... because no inventory device is present" and bondage mode failed 3 attempts per pass (Papyrus.0.log
  2026-11-14 01:52:03). The rendered record now omits the keyword (`Records/Items.cs` `SoulGooBindingKind`;
  verifier `BondageVerifier.cs` asserts none of the gag or restraints carries it).
  `GooBelt_Utils.RemoveDeviceOnce` removes an orphaned rendered device directly so a stuck save recovers
  (reasoned, unverified in-game, TESTPLAN BM23).
- **UD device list columns:** UD's device list shows accessibility, then health, per device
  (`tools/deps/UnforgivingDevices/Scripts/Source/UD_CustomDevice_NPCSlot.psc:348-371`, `TableRowWide(name,
  acc, health, ...)`). Our devices report 100% health (`GooBelt_DeviceRenderScript.getRelativeDurability`);
  0% accessibility on the other devices while the arms are bound is UD's normal reach rule, left as is
  (the user agreed, 2026-11-14).

#### Bondage colors (0.3.104)

- DD Expansion sources read from the ESM dump (2026-11-14), inventory / armature: Red armbinder `zadx_RDEarmbinderInventory`
  `0110F2` (rendered `0110F1`) / `0110EE`; White armbinder `zadx_WTEarmbinderInventory` `00F016` (`00F015`) / `00F014`; Red
  boxbinder `zadNG_BoxbinderEboniteRed_ID` `A20074` (`A20075`) / `A20072`; White `A20076` (`A20077`) / `A20073`; Red butterfly
  `zadNG_ButterflyRedEbonite_ID` `A100A5` (`A100A6`) / `A100A3`; White `A100A7` (`A100A8`) / `A100A4`. The verifier asserts each.
- **DD NG's hider: NoHide sends an armor through the naked-NPC check, so ours do not carry it (decision 2026-11-27):** an armor is hide-valid when it has a lockable or plug keyword and no Integration NoHide `0x043F84` (DD NG `src/Hider.cpp:125-129`). A hide-valid armor goes through `ProcessHider` and is hidden only by slot filters (`Hider.cpp:149-175`, `:277-301`); any other armor goes to `CheckNPCArmor` (`Hider.cpp:255-263`, called at `:344-354`), which with the MCM setting `sBoundNakedNPCs` refuses to render it on a non-player NPC wearing `zad_DeviousHeavyBondage`. NoHide on Nicole's renders (0.3.126-0.3.148) therefore made her whole outfit invisible, though equipped, under any armbinder or the Soul-Goo binding. DD's default filters make slot 32 hide only slots 49, 51, 56 and 58 (`zadDevicesUnderneathScript.psc:62-77`); our catsuit renders hold slots 32, 34 and 38 (`SoulGooCatsuitKind`, `DeviceCatalog.Kinds.cs`), so a catsuit cannot hide itself and Nicole's other pieces (gloves 33, boots 37, hood 31/41/43, gag 44, collar 45, binders 46, leg cuffs 53, arm cuffs 59) are untouched; only her belt (49) and bra (56) are hidden under the catsuit, like the player's. No catsuit render and none of Nicole's renders carries NoHide; the modelless Soul-Goo binding keeps it (`SoulGooBindingKind`, mirroring UD's invisible armbinder). Verifier: `SoulGooVerifier.VerifyNoHide`, `BondageVerifier` (binding).
- **Missing: red and white panel gags (the reason for the 0.3.170 switch to the large ball gag, which has all three colors).** `zadx_RDEGagEbHarnPanelInventory` `011130` and `zadx_WTEGagEbHarnPanelInventory`
  `00F054` exist, but their rendered records `01112E` and `00F052` have no ARMA (and no `zadx_*Panel*AA` exists for them); the
  black one's is `0116DE`. The gag stays black.
- Color rule and lists: `GooBelt_BondageMonitorScript.psc` `CatsuitColour`/`BindArms`/`IsRelevantForm`, `GooBelt_Utils.psc`
  `BondageRestraintId`/`WornArmRestraintKind`/`WearsAnyOf`; records in `Records/BondageColours.cs`, `Data/FormIds.cs`.

### Nicole's Ring probes

- GetIsAliasRef reads the alias of the quest that owns the INFO's topic; conditions copied from a vanilla topic into our own quest's topic must remap the alias index (0.3.135 copied FIN's alias 0 into topics of `GooBelt_NicoleMarriage`, whose alias 0 is the player; fixed in 0.3.136 with `MarriageNicoleAliasId`). Guarded in `NicoleMarriageVerifier.cs`, `VerifyBranchAndView`.

- A Blocking DLBR's starting topic plays on activation whenever its INFO conditions pass; vanilla 02E436/003F71 are Blocking but FIN-gated (HearthFires.esm/Skyrim.esm DNAM=2). Chain continuations go in plain branches. Seen in game 0.3.133. The verifier now requires every INFO of a Blocking branch's starting topic to have a condition beyond GetIsID (`NicoleMarriageVerifier.cs`, `VerifyBranchAndView`).

Probed 2026-11-24 with a throwaway read-only Mutagen program (`Mutagen.Bethesda.Skyrim` 0.54.4 binary overlays) over the game's `Skyrim.esm`, `Update.esm`,
`Dawnguard.esm`, `HearthFires.esm`, `Dragonborn.esm`, `kinggathcreations_kallax.esm` and USSEP; Papyrus sources from the CK `Data/Scripts.zip`. Full per-INFO
conditions and fragment code: `docs/nicoles-ring-probes.md`. HearthFires/Dawnguard/Dragonborn strings are localized, so their texts are unread (conditions, flags and scripts are unaffected).

- `Update.esm` is in no override chain of any probed quest, topic, INFO or scene. `HearthFires.esm` holds the winning INFOs of the `0C57DF`-`0C57EE` topics and of `02137B`, `02E118` and `0C57xx` house choices; `Dragonborn.esm` holds the winning `026AF5` header and INFOs.
- Break-up quest `Skyrim.esm:07431B` (`RelationshipMarriageBreakUp`): `CHRR` event with two `GetRelationshipRank(Player) < 0` conditions on event data; alias 0 `LoveInterest` is External to `074793` alias 0, no conditions.
  Wedding fragment `Fragment_1` (`QF_RelationshipMarriageWeddin_0007404E`, stage 200) does `SetRelationshipRank(Game.GetPlayer(), -2)`; break-up stages: 0 removes `MarriageCourtingFaction` and sets courting stage 250,
  100 (`TIF__00074316`) rank 3 + courting faction + courting stage 20, 200 (`TIF__00074317`) rank -2 + `MarriageExcludedFaction`.
- Courting `074793` alias 0 (`LoveInterest`): Optional, no conditions or fill type, adds the actor to `MarriageCourtingFaction`; filled only by `LoveInterest.ForceRefTo(akspeaker)` in the yes-INFOs (`TIF__00074DE3`, `TIF__000CDA0A`).
  Wedding `07404E` and FIN `021382` alias 0: `FindMatchingRefFromEvent` (`SCPT` story events from courting stage 30 and wedding stage 100) with one condition, `GetInFaction(PotentialMarriageFaction `019809`) == 1`. Wedding stage 100 removes `RelationshipCourtingFaction` and `PotentialHireling`, not `PotentialMarriageFaction`.
- Kallax (`kinggathcreations_kallax.esm`, installed): topic `00A021` in own branch `00A022` (`TopLevel`, Player, `StartingTopic` the topic), quest `BYOHRelationshipAdoption` (`HearthFires.esm:0042B4`), priority 30, INFOs `0091B6`/`0091B7` with the prompt on the INFO, SharedInfo `0091E2`, conditions `GetInCurrentLocAlias(24)`, `GetIsAliasRef(1)`, `numChildrenAdopted_var` `== 1` / `> 1`.
  The adoption quest's `Spouse` alias (1) is External to FIN alias 0. The HearthFires original is `008772` (branch `008789`, 48 INFOs by `currentHome_var` and child count).
- House topics: wedding-day `0C57DF`, `0C57E0`-`0C57E3`, `0C57E5` (Skyrim.esm), `HearthFires.esm:003D6E`-`003D70` (homesteads) and `000B75`-`000C58` (`RelationshipMarriageWeddingCCHouseTopic01`-`20`); move-later `0C57E7`-`0C57EB`, `0C57ED`, `HearthFires.esm:003D6B`-`003D6D`,
  `0009AD`-`000B60` (`RelationshipMarriageFINCCHouseTopic01`-`20`), `0C57EE` (choice). Fragments: `SetStage(10)` then `RelationshipMarriageSpouseHouseScript.MoveSpouse(akspeaker, <alias>)`; `SetStage(20)` only on the player-house topics (e.g. `TIF__000CD52C`).
  `003D71` and `003D72` are HearthFires topics (adoption variants of `02E118`), not INFOs.
- Wedding scene `074791`: vow INFO `07478E` (topic `074785`, no conditions) is action 9, phases 8-8; phase 8 completes on `IsSceneActionComplete(action 9)` and its fragment sets quest stage 30; phases have no timers (USSEP adds a 0.35 s timer action in a new phase 10).
- Cooking `0C6446`: INFO reset field 24, no say-once; fragment `Game.GetPlayer().AddItem(FoodMarriageMeal)` (`FoodMarriageMeal` `Skyrim.esm:0CD614`). FIN hello `02137B`: store announcements `0479F5`, `0CCD5A`-`0CCD5F` (`SayOnce`, `GetRelationshipRank(Player) == 4`, five house locations); greetings `0C5D0B`, `0C644A`.
- Quest EditorIDs: `RelationshipMarriage` (courting), `RelationshipMarriageWedding`, `RelationshipMarriageBreakUp`, `RelationshipMarriageFIN`, `BYOHRelationshipAdoption`, `BYOHHouseBanditAttack2` (`HearthFires.esm:0008A8`), `BYOHHouseSkeeverInfestation` (`HearthFires.esm:010A44`). The `0008xx`/`0009xx` spec IDs are `HearthFires.esm` local IDs.
- USSEP overrides `075CAB` (conditions: stage 10 done, 150 not done, FIN stage 10 done, in the temple cell) and the courting, wedding and FIN quests and wedding scene; alias fill conditions and the vow phase are unchanged.
- Master change (scratch worktree, `GameForms.Masters` with `HearthFires.esm` between Dawnguard and Dragonborn): with no record referencing it the written ESP omits the master and the verifier fails `master HearthFires.esm is present` and `masters are in load order` (2 of 7230); with one reference to `HearthFires.esm:0042B0` the verifier passes (7230), the master list is
  `Skyrim, Dawnguard, HearthFires, Dragonborn, SexLab, DD Assets, DD Integration, DD Expansion, UnforgivingDevices`, own object IDs unchanged (`0x000809`...), file-index byte 9, and the SEQ (`SeqFile.Write` uses `GameForms.Masters.Count`) matches (`xxd`: `09080009 ...`).
- `zadLibs.LockDevice` (`DeviousDevicesNG/dist/scripts/source/zadLibs.psc:383-396`, pinned commit `f521932`) does `if akActor.GetItemCount(deviceInventory) <= 0: akActor.AddItem(deviceInventory, 1, true)` (`:391-393`) then `EquipItemEx` (`:394`); with UD the call goes to `LockDevicePatched` (`zadlibs_UDPatch.psc:40`), which does the same (`:121-123`, `:125`)
  and returns false if the device is none, not a `zad_InventoryDevice`, the actor invalid, or the rendered device already equipped (`:51-71`). `GooBelt_Utils.LockDeviceAndWait` calls it (`Scripts/Source/GooBelt_Utils.psc:422`).

### Autonomous Master (0.3.183; review fixes 0.3.184)

- **Records:** the belt pair `0x000AFA`/`0x000AFB`, the SGE controller `0x000AFC`, the option/status MESGs `0x000AFD`-`0x000B02`, the DD Expansion Black Leather Pet Suit deep copy `0x000B03`/`0x000B04` and the visible mark activator `0x000B05`. The belt reuses the Warded belt texture/ArmA; the pet suit keeps DD's ArmA and `ObjectEffect` (the source slow effect) and adds no SpeedMult record.
- **Controller:** `GooBelt_AutonomousMasterScript` is a `Quest Conditional` script and stores state under `GooBelt.Autonomous.*` in `StorageUtil`; duration timers are remaining seconds, not absolute real time. The one-second ticker alias is the only driver of `Tick()` (not UD's implant update), with a re-entrancy guard and a completion guard; it also ticks when the implant has been forced off so the contract can end. `Set strength` is hidden and blocked while `ActiveState` is true, and the Master picks the strength randomly. The source declares the contract flow, strictness/confinement, six directives, denial/release credits, Warded hold/first-wear/full-set, Pet/linger/abort, belt removal and the reward.
- **Debug triggers (0.3.198; trigger button 0.3.199):** the MCM queues `GooBelt.Autonomous.DebugAction` and the one-second ticker runs it in `ProcessDebugAction` (`GooBelt_AutonomousMasterScript.psc:1276`, called from `TickInternal` `:773`), so a Pet fit or task popup never runs on the MCM thread; the action is cleared on load. `StartDirectiveKind` (`:1119`) backs both the random picker and a specific trigger, and `DebugCancelCurrentTask` (`:1238`) ends the current directive/Pet linger/denial/release without a penalty or credit spend. The MCM adds `$GooBelt_Header_TasksDebug`, `TaskOptions` (`GooBelt_MCMConfigScript.psc:113,554`), a `Task to trigger` menu that only selects, and a `Trigger selected task` button that queues (`:117,234`); `Cancel current task` queues the cancel. There are no console entry points. Directives/denial still refuse in danger, a debug Confine also needs an interior cell and is refused before the current event is cancelled, while a debug release is allowed anywhere and sets `ReleasePaid` so it spends no earned credit. The redundant belt toast is gone; the Special menu's red `Sealed by belt` line remains (`GooBelt_ImplantRenderScript.psc:413`).
- **Belt and Pet:** the belt's built-in plugs use UD's `dd-plug-*` status-effect slots, inflation globals and fixed orgasm keys; it is keyless, `NoLocks`, destroyed on removal and has no `ObeysWardedLockout`. The pet suit is unremovable, `DestroyOnRemove`, and its mark is a persistent Activator with a vanilla glow mesh. The Pet task uses `PetTaskSafe` (danger/safe location/stored cell) so the heavy-bondage suit does not abort itself.
- **Pet compatibility (0.3.212):** the pet suit occupies chest slot 46 (DD Expansion `zadx_PetSuit_Black_Rendered` `flags=65536`), so body suits and catsuits (slots 32/34/38; `DeviceCatalog.Kinds.cs:87-90`) are compatible. `PetBlockReason` (`GooBelt_AutonomousMasterScript.psc`) refuses only danger, an unsafe location, an existing pet suit, heavy bondage, or a worn item in the pet suit's own `GetSlotMask()`; `CanStartPet` calls it and the debug Pet trigger reports the reason before cancelling the current task. The earlier blanket `zad_DeviousSuit` refusal blocked a worn Soul-Goo catsuit (Papyrus.0.log 2026-12-08 19:16:36, `CanStartPet is false`).
- **Bondage color priority (0.3.226):** the player's bondage color reads the first worn Soul-Goo piece in the order catsuit, boots, gloves, hood (Red before White within each kind), defaulting to black; the eight Heavy/Light red/white rendered lists are `GooBelt_SoulGoo{Red,White}{Catsuits,Boots,Gloves,Hoods}Rendered` (new lists `0x000B37`-`0x000B3C`), and the jail-strip lock-record fallback uses the same priority.

- **Installer voice choices (0.3.226):** `00 Core` no longer carries voice files; the FOMOD "Nicole's voice" page offers Core voice (`20 Voice - Core`), Unforgiving Devices (`21 Voice - Unforgiving Devices`), Devious Lore (`22`), SexLab Romance (`23`) and NFF (`24`), all optional.

- **Pet mark, timer and suit removal (0.3.219; compass and MCM removal 0.3.220; direct release 0.3.221; range/MCM states 0.3.222):** the 2026-12-29 run showed no visible mark (the activator had all-zero `ObjectBounds` and a dim `FXGlowFillRoundMid` mesh), an early finish with no outcome trace, and a Pet suit left on after failure (`Papyrus.0.log`: `OnUnequipped` + `Caught and prevented unauthorized removal attempt`; no `authorized unlock` for the suit). The 10:07 Pet log showed success at 21.8 s but `RemovePetSuit` spent three UD retries (~60 s) before forcing removal and needed a second cleanup tick; `RemovePetSuit` now calls `ForceRemoveOwnedDevice` directly, which makes up to two settle passes around DD's re-added quest inventory, and `RemovePetDevices` clears the mark/objective after the suit attempt. The mark range is now `PetDistanceMin=2400`/`PetDistanceMax=4000` with `PetReachMin=2000`/`PetReachMax=4800` validation and requested/placed distance in the start trace (0.3.222); the MCM action rows compute `In Progress`, `Not worn`, `Installed`, `Stopped` or `Trigger` from persisted/runtime state, disable pending rows via `SetOptionFlags`, defer End/Complete/Trigger/Cancel, ring/gear/implant actions to the ticker, and use `RequestRingLock()` instead of blocking `LockRing()` in the MCM thread. The mark is `FXGlowFillRoundXBrt.nif` with ±128 `ObjectBounds` and 2.5× placement scale; the controller quest carries optional Reference alias 0 `PetMark` and objective 10 "Reach the glowing mark" targeting it, shown on the compass/map when the suit fits (`ShowPetMarkObjective`), cleared in `RemoveMark`/`StartContract`, and restored by `RefreshPetMarkObjective` on load; the MCM Debug page adds `Remove pet suit` (`_oidAutonomousRemovePetSuit`), which routes through `RemoveAutonomousGear` -> `RemovePetSuit` and its force-removal fallback; candidates must match the player's safe location, cell and reachable distance; `PetMarkX/Y/Z` are stored and `PetDistance` uses them for the 150-unit success check. `StartDirectiveKind` starts `PetRemaining` after the instruction popup and sets `PetStartedReal`; `SucceedPet`/`AbortPet` trace elapsed/remaining. `RemovePetSuit` falls back to `GooBelt_Utils.ForceRemoveOwnedDevice`, `TickPetLinger` clears `PetLingerRemaining` only after confirmed removal and retries with 1 s, and `CleanupOrphanPetSuit` force-strips a suit with no Pet task/linger. `SealBlockReason` runs before contract state changes; a blocker shows `Debug.MessageBox`, exits `BeginContractFlow` and never reopens the terms/confinement menus.
- **Pet speed and mark placement (0.3.199):** the pet suit keeps DD Expansion's `zadx_EnchHobbleSkirt` enchantment; its `zadx_effForcedWalk` effect carries `zadNG_EffectWalk`, so DD NG's movement manager caps the player at `Movement.afMaxSpeed` (20 units/s default; input `afMaxSpeedMult` 0.15, sprint 0.4) (`DeviousDevicesNG/src/MovementManager.cpp:46-50`, `include/Hooks.h:104-113`, `dist/SKSE/Plugins/DeviousDevices.ini:61-69`). `StartPet` (`GooBelt_AutonomousMasterScript.psc:1640`) places 1,200-2,000 units ahead in a 120° arc, snaps to the navmesh with PO3, requires the same cell and a snapped distance of 1,000-2,400, and never uses `HasLOS` (camera-clipped); the 180 s timer leaves a 3-minute fail window while the mark is a 60-100 s crawl. Without PO3 the mark is not snapped and `StartPet` traces that so the log explains an unreachable mark.
- **Gold completion reward (0.3.200):** `TryReward` (`GooBelt_AutonomousMasterScript.psc:668`) grants `Round((75 + 15 × PlayerLevel + 100 × ServedDays) × RewardMult)` gold (`:50-52`, `:683-689`) and no longer calls `ForceOrgasm` or adds an afterglow; the paid release (`BuyOrgasm` `:907`, `StartRelease` `:1402`) is unchanged. `RemoveDayForFavor` (`:934`) adds the removed time to `ServedDays` (`:948`), so Favor-bought days increase the payout. The level term approximates one full ~10-device UD Abadon set: the installed UD's GOLD+ "Rewarding with gold" preset Ground tier is `5,25,1,5` (A + B × device level; `UD_ModOutcome_AddGold.psc:52`, `DataStrOffset = 7` in `UD_ModOutcome.psc:51`) and `UD_Level` tracks the wearer's level (`UD_CustomDevice_RenderScript.psc:152,963-972`), so ~5 GOLD+ devices average `75 + 15 × level`. 0.3.201 adds a `skyrim.esm` `GetFormFromFile(0x0000000F)` fallback for controller instances created before the `Gold` VMAD property existed (their saved instance never picked it up), and `CompleteDebug` credits the unserved remainder to `ServedDays` so the MCM button pays the full formula.
- **Counts:** 190 armors, 23 messages, 17 quests, 14 globals, 15 ARMAs, 5 keywords, 7 textures, 34 recipes, 2 spells, 2 MGEF; `BondageVerifier` 47, `WardedLockoutVerifier` 57. The MCM has four pages (Implant, Autonomous Master, Quests, Debug).
- **Conjuration effect (0.3.215; own spell 0.3.216):** `GooBelt_Utils.CastConjureEffect` resolves GooBelt's `GooBelt_ConjureSpell` (`0x000B36`, with `GooBelt_ConjureEffect` `0x000B35`) at runtime through `GooBelt_FormIds.ConjureSpellId()` and calls `Cast(player, player)` so the target-delivered visual lands on the player. The effect is a harmless Script-archetype MGEF with no script, no projectile, a vanilla conjuration hit visual (`HitEffectArt`/`HitShader`) and HideInUI. The 0.3.215 UD spell cast only a source argument and showed no visible effect in the 2026-12-29 run; its log call was present. `GooBelt_AutonomousMasterScript` calls the helper once per action that fits a new piece (contract seal at `StartContract`, optional gear at `FitQueuedGear`, Pet at `StartPet`); Goo Evolution's belt transformation calls it too. `AutonomousMasterVerifier` and `EvolutionVerifier` assert the call sites, helper target, and record visuals.

### Goo Vibrating Implant (0.3.180)

- **A slotless, permanent UD device is built like the ring** (`Records/Items/Implant.cs`): empty biped flags on both armors and the ARMA, `zad_InventoryDevice`/UD inventory keyword and `zad_QuestItem`/removal token on the inventory record, `zad_QuestItem` and `UnforgivingDevice` (no `zad_Lockable`) on the rendered record, the engine Quest Item flag (`0x400`) on both, and the custom `GooBelt_DeviousImplant` keyword only as the equip script's `zad_DeviousDevice` and the render script's `UD_DeviceKeyword`. No `zad_BlockGeneric`; it carries `GooBelt_DeviceKeyword`, so the Soul-Goo monitor exempts it and it is not a Warded cover. It extends `GooBelt_DeviceRenderScript`, so only an authorized removal bypasses the guard; `KeyUnlockable` is false.
- **Shock uses DD's own spell and UD's arousal lowering:** `libs.shockeffect` is declared in `zadLibs.psc:222`; UD's `ShockActorPatched` casts it and adds a timed negative-arousal `OrgasmSystem` change with `AddOrgasmChange(..., 0x80024, 0x200, -2.0)` and `UpdateOrgasmChangeVar(..., 9, -(aiArousalUpdate/8.0), 1)` (`zadlibs_UDPatch.psc:697-722`). The implant uses the same math with a fixed key and `0x80004` (8 s timed, no `mMakeKey`) so the per-update shock refreshes instead of stacking, and no `damageAV("Health")` (`Scripts/Source/GooBelt_ImplantRenderScript.psc`).
- **Arousal and forced orgasm are `OrgasmSystem` calls:** `GetOrgasmVariable(actor, 8)` is the arousal value (`UD_API.psc:659-660`) and `ForceOrgasm` is the compatibility path (`OrgasmSystem.psc:118`). The belt seal uses `Actor.WornHasKeyword(libs.zad_DeviousBelt)`, the same test UD uses (`UDCustomDeviceMain.psc:2220`).
- **The controls are a custom UD Special MESG** with five mode buttons, Set strength, the Autonomous Master entry (index 6) and Back (index 7); there is no Remove entry because the implant is permanent. Set strength is conditioned on the AM controller's `ActiveState` being false and no worn `zad_DeviousBelt` (0.3.225), so the Master owns the strength during a contract and any chastity belt seals the control. UD's `currentDeviceMenu_switchN` flags are set in `onDeviceMenuInitPost` and the script resolves absolute MESG indices, as the Warded menu does.
- **Console install:** `player.additem` + `player.equipitem` locks through UD, or `cqf GooBelt_InitQuest InstallImplant` calls `zadLibs.LockDevice` (`zadlibs_UDPatch.psc:36`, which adds the inventory item when missing at `:121-123`).
- **Orgasm rate does not raise arousal (verified in UD's native source, 2026-11-29):** `UpdateArousal` applies only `ArousalRate * ArousalRateMult` (`UnforgivingDevicesNative/src/OrgasmSystem/OrgasmData.cpp:399-404`), while `CalculateOrgasmRate` returns a positive orgasm rate only when arousal is at least `Arousal.fOrgasmThreshold` (default 35) and feeds `CalculateOrgasmProgress`, not arousal (`:538-556`, `:513`). Auto relief deliberately adds orgasm rate only, so it does not raise arousal; Denial adds both rates and holds the prevent-orgasm bit. The implant's strength 1-5 maps to UD's vibrator keywords 10/25/40/65/85 (VeryWeak, Weak, Vibrating, Strong, VeryStrong) and uses UD's `UD_ArousalMultiplier`/`UD_VibrationMultiplier`; strength 3 equals a standard vibrating piercing (0.05/0.10 defaults give 2.0 A/s and 4.0 O/s). Auto shock triggers on `GetOrgasmProgress(actor, 1) > 0.30`; Denial uses the 0.90 edge and 0.50 resume.
- **Denial's orgasm lock and Auto relief's stop (verified in `OrgasmSystem.psc`):** `eOfPreventOrgasm` is flag `0x1` (`OrgasmSystem.psc:91`), read/written with the `GetOrgasmFlags`/`SetOrgasmFlags` natives (`:126-127`). The implant holds that bit for the whole Denial mode, reasserts it on load and each Denial update, and clears only its own bit on exit. Auto relief records `GetOrgasmingCount` (`:120`) when it starts its max-strength orgasm-rate change and stops when the count increases or `IsOrgasming` is true. Shock drops arousal and orgasm progress through the fixed-key timed change; no health damage.

### Weightless quest devices

- **Nicole's Ring and the Dwemer Implant add no carry weight:** both ARMO records weigh 0. The ring uses `DeviceSpec.Weightless` (0 on both records, `Records/Items/DeviceTypes.cs`, `Records/Items/DeviceFactory.cs`); the implant is set to 0 directly (`Records/Items/Implant.cs`). `NicoleMarriageVerifier.Ring` and `ImplantVerifier` assert it.

### Soul-Goo player-caused locks and the Red hood (0.3.203)

- **Player-caused Soul-Goo locks:** the Concentrated Black Goo (`UnforgivingDevices.esp:1553DF`) applies `UD_ConcBlackGoo_AME` → `UD_AbadonQuest.AbadonEquipSuit` → `UD_OutfitManager.LockAbadonOutfit` (`tools/deps/UnforgivingDevices/Scripts/Source/UD_ConcBlackGoo_AME.psc:10-16`, `UD_AbadonQuest_script.psc:147-154`, `UD_OutfitManager.psc:93-97`). The Soul-Goo monitor was destroying that suit (Papyrus log 2026-12-05, load order index 0x2F: `UD_AbadonFiddle` `UnforgivingDevices.esp:0150C8`, Abadon Soulgem piercings `13E4CA`/`13FFB7`, `UD_AbadonHarness` `1579C5`, Abadon Inflatable plugs `13BF09`/`15D072`). `GooBelt_SoulGooPlayerAlias.OnObjectEquipped` stamps `ConcentratedGoo`, and `GooBelt_SoulGooMonitorScript.IsPlayerGooCaused` exempts every device locked on the player within 60 real seconds of the stamp: the goo outfit's regular `UD_Belt`/plugs/corset-harness (which lack the Abadon keywords) and the Abadon-specific pieces are all left. The 0.3.206 fix removed the `AbadonDevice_KW`/`AbadonPlugkw` filter; a device another actor locks in the same short window is also left, and outside the window it is still pushed off. When the `ConcentratedGoo` property is empty on a save made before 0.3.203, `NotePlayerGoo` resolves it at runtime through `GooBelt_Utils.ConcentratedGoo()` (the `PapyrusFormIds.ConcentratedGooId` export), and `SoulGooVerifier` links the property, asserts the fallback is present and asserts `IsPlayerGooCaused` no longer references the Abadon keywords (`Scripts/Source/GooBelt_SoulGooMonitorScript.psc`, `Records/Quests.cs`).
- **Red outfit hood:** the stage-based Red outfit (`PureGooSuit >= 70`) now uses `NicoleLightRedHood*` in `GooBelt_QuestController.ApplyNicoleHood`, `EquipNicoleSet` and `IsNicoleSetPiece`; the Black hood stays the Black Soul-Goo outfit's. `NicoleMarriageVerifier.Controls` asserts the source.

### Dwemer Control (0.3.204; review fixes 0.3.205; marker 0.3.206; interior marker 0.3.207; chest seeding 0.3.209; wellness abilities 0.3.214; fixed-target marker objectives 0.3.216-0.3.217)

- **Records:** the hidden manager `GooBelt_DwemerControlMonitor` (`0x000B22`, SGE/run-once, Type None) and the visible `GooBelt_DwemerControl` (`0x000B23`, side quest); the found/discussed globals `0x000B24`/`0x000B25`; the three acquisition messages `0x000B26`-`0x000B28`; the three Fortify MGEFs `0x000B2A`-`0x000B2C`; the research INFO `0x000B2D`; the found-first topic/INFO/branch `0x000B2E`-`0x000B30`; the manager view `0x000B31`; the three wellness ability spells `0x000B32`-`0x000B34`. `0x000B29` (the old wellness ObjectEffect) is retired.
- **Chest:** `GameForms.AlftandAnimonculoryChest` is `Skyrim.esm:0925B4`, the unlocked `TreasDwarvenChestSmall` in the Alftand Animonculory entry bedroom (probed 2026-12-06; the cell is `Alftand02`, `Skyrim.esm:056C1B`, whose location is `AlftandLocation` `018EE1`). The chest reference is temporary, so a forced alias stays empty while the cell is unloaded. Since 0.3.217 the manager's and visible quest's chest aliases are optional and unforced (`Specific Reference: None`); `EnsureChestItem` resolves the chest by ID (`GooBelt_Utils.AlftandChest()`, with the manager chest alias as fallback), only writes when the player and the chest share a loaded cell, and force-fills both chest aliases on success. The load/`OnLocationChange` update seeds it once the cell is loaded; a one-second watch, run only while the player is in `AlftandLocation` and the quest is at stage 10 or the found global is 0, also seeds it for a player who enters the Animonculory before starting the quest (found-first path).
- **Chest seeding (0.3.209):** the forced chest aliases are empty on this save and never refill. Evidence: the 0.3.206 build logged `GooBelt: not seeding the Alftand chest; the chest alias is empty` on the same character (Papyrus.1.log 2026-12-06 19:46/20:09/20:10), and 0.3.208's log only ever has `moved the Dwemer Control marker to its cell target`, never `placed the Dwemer Implant in the Alftand chest`. `EnsureChestItem` now resolves the chest by ID (`GooBelt_Utils.AlftandChest()`, alias fallback), writes only when the player and chest share a loaded cell (the watch also runs in `Alftand01`), and force-fills the manager's chest alias on success. In-game unverified.
- **Stage-10 marker:** the visible quest has two same-text objectives with fixed targets: objective 10 targets forced alias 2 `Alftand`, the persistent Animonculory door `Alftand02To01Ref` (`GameForms.AlftandAnimonculoryDoor`, `Skyrim.esm:05704B`, destination `092809` in `Alftand01`); objective 11 targets unforced alias 1 `Chest`. The manager fills the chest alias with `GooBelt_Utils.AlftandChest()` while the player and chest share a loaded cell, and only after the alias reflects the chest hides objective 10 and shows objective 11. Leaving the cell hides objective 11 and shows objective 10 again. This replaces the 0.3.207/0.3.216 runtime `ForceRefTo` swap of one objective's target: the 2026-12-29 log showed the alias moved to `000925B4` and the objective refreshed, but the visible marker stayed on the door because Skyrim does not re-resolve an already-displayed objective target when its alias changes. `EnsureMarker` runs on quest start from the research TIF, on load, on every player location change, and on a one-second watch while the player is in `AlftandLocation` and the quest is at stage 10 (because `Alftand01`/`Alftand02` share `AlftandLocation`); the surface map marker `015D4A` remains only as the last-resort lookup fallback.
- **Flow:** the manager's player alias forwards `OnItemAdded`/`OnPlayerLoadGame`/`OnLocationChange`; every location change (and the stage-10 one-second watch) arms a short update that seeds the chest once loaded and re-picks the marker target. The acquisition defers until the container menu closes, plays the three popups around `zadLibs.LockDevice`, sets the found global and advances the visible quest 10 → 20 with the objective swap (`GooBelt_DwemerControlMonitorScript.psc`). The implant ticker starts the manager on older saves (`GooBelt_ImplantTickerScript.OnPlayerLoadGame`). An already-worn implant sets the found global on load; the 0.3.205 load check also re-queues the acquisition for an inventory-only implant (`RequestAcquire`), and the research fragment starts the manager if it is stopped before `EnsureChestItem`. A failed `zadLibs.LockDevice` sets `_acquireFailed` so the watch does not retry and re-show the popups; a retry remains on load or a new item-add event, and the player can equip the item by hand.
- **Dialogue:** the merged research topic's prompt is **"Where will your research go from here?"** (`Dialogue.cs`; the 0.3.205 review fix; `DialogueVerifier` now asserts both prompts and the final top-level branch). The post-suit research INFO (`GooBelt_DwemerResearchInfo`) is inserted first on `GooBelt_NicoleResearchTopic` (ahead of the Evolution offer) and is gated on Goo Protection 70, The Pure Goo Suit 100, the found global 0, no implant held, the quest not running and Nicole; its `OnEnd` starts the visible quest at stage 10 with the Animonculory door/chest objective displayed (`TIF_GooBelt_DwemerResearch` calls `EnsureMarker` after starting it). The found-first `GooBelt_DwemerImplantInfo` is a priority-70 top-level topic on the manager view, gated on Goo Protection 70, found 1, discussed 0 and the visible quest not at 100; its `OnEnd` sets discussed and completes the quest if it is running (`DialogueDwemerControl.cs`). Ten lines are voiced (`curious` research, `wry` final; `tools/voice/nicole-moods.tsv`).
- **Wellness abilities (0.3.214):** the three constant `PeakValueModifier` +50 Fortify MGEFs (`0x000B2A`-`0x000B2C`, copied from the vanilla constant-self effects `0493AA`/`049504`/`049507`) are carried by three `SpellType.Ability`/`ConstantEffect`/`Self` spells named **Dwemer Implant** (`0x000B32`-`0x000B34`) in `Records/DwemerControl.cs`. The armor records carry no `ObjectEffect`; 0x000B29 is retired. `GooBelt_ImplantRenderScript` adds the abilities from `InitPostPost`, `OnEquipped` and `FastTick`, removes them in its `OnContainerChanged` when the rendered item leaves the wearer, and `GooBelt_ImplantTickerScript` adds or removes them from the player every second based on whether the rendered item is equipped, so a dispel, an unequip or a removal path that skips the device events is repaired within a second. The spell forms are resolved at runtime by `GooBelt_Utils` (no new script property, so an existing implant instance in a save needs no healing). The inventory and rendered records stay as in 0.3.213: the inventory is named and described, the rendered record is nameless so it cannot surface as a second inventory item. The 0.3.204–0.3.212 record-enchantment history is in git history (`git log`); `ImplantVerifier` asserts the three spell records, their one +50 effect each, the cleared `MagicSkill`/`ResistValue`, no armor `ObjectEffect` and the nameless rendered record.
- **Arousal read (0.3.210):** Auto shock, Auto relief and the status header read the wearer's live arousal through the DD/SLA API `libs.aroused.GetActorArousal` when `OrgasmSystem.UseArousalFallback()` is false (OSL Aroused loaded), falling back to `OrgasmSystem.GetOrgasmVariable(actor, 8)` otherwise (`Scripts/Source/GooBelt_ImplantRenderScript.psc`, `WornArousal`). Reason: UD's `vArousal` is the cached `_RDATA.Arousal` (`../UnforgivingDevicesNative/src/OrgasmSystem/OrgasmData.cpp:253`) and is only refreshed when UD itself pushes an arousal change (`OrgasmData.cpp:421-426`); OSL's baseline/time updates and other mods move the real value without refreshing it, so Auto shock stopped once the cache fell below 30 while the real arousal climbed. With OSL, Baseline Arousal and Libido are state values ("Libido ... very slowly move[s] towards your Current Arousal"; `OSL Aroused/Scripts/Source/OSLAroused_Main.psc:36-42`), so holding current arousal low is what lowers Libido over time.
- **Verifier:** `DwemerControlVerifier` checks the manager/visible quests, the Nicole/chest/Animonculory-door aliases, fixed-target objectives 10 (door alias 2), 11 (chest alias 1) and 20 (Nicole alias 0), globals, messages, chest link, manager script properties, player alias script and view, the marker source (chest alias fill before objective 11, door/chest objective switching), and that the manager has no stages/objectives; `DialogueVerifier` checks both INFOs, the manager view, both prompts and the final top-level branch; `ImplantVerifier` checks the three wellness abilities, the nameless rendered record, no armor `ObjectEffect`, the effects and their `MagicSkill`/`ResistValue`, the add/remove script path and the live-arousal source path; `GooSteelVerifier` asserts the Init quest `DwemerImplantFound` link and `McmVerifier` the ticker's manager start; the record counts and SEQ are unchanged apart from the three Dwemer ability spells and the conjure effect/spell (19 quests, 20 globals, 166 topics, 28 messages, 6 spells, 6 MGEFs, 10 SGE quests). PASS 10584 at 0.3.206, 10585 at 0.3.207, 10586 at 0.3.209 (the chest-seeding source check), 10587 at 0.3.210 (the live-arousal source check), 10589 at 0.3.213 (the inventory-only source check), 10597 at 0.3.214 (the wellness ability checks) and 10603 at 0.3.216-0.3.217 (the conjure and two-objective marker fixes).

### MCM and implant review fixes (0.3.181)

- **SkyUI MCM:** the quest is `GooBelt_MCM` (`0x000AF7`), Start Game Enabled, Type None, script `GooBelt_MCMConfigScript extends SKI_ConfigBase`. The MCM compiles against the pinned `SRC_SKYUI` source (`tools/deps/PAPYRUS/SRC_SKYUI/SKI_ConfigBase.psc`); SkyUI supplies the runtime PEX. The package's PEX list comes from `Scripts/Source`, so the MCM PEX ships automatically.
- **Settings:** each option is `StorageUtil` on the player under `GooBelt_Config_<name>`, read through `GooBelt_Utils.ConfigFloat/ConfigInt/ConfigBool` with the old constants as defaults. Saves made on `main` (0.3.179) load without migration; earlier branch builds are unsupported. The two threshold overrides write the existing `GooBelt_EvolutionThresholdOverride` and `GooBelt_PureGooThresholdOverride` globals.
- **Two Nicole waits:** Goo Protection's return is `GooBelt_QuestController.NicoleReturnTime` set to `GooBelt_Utils.NicoleReturnDays()` (default 3.0; `Scripts/Source/GooBelt_QuestController.psc:239`). The Pure Goo Suit research is `GooBelt_Utils.PureGooResearchDays()` (default 4.0; `Scripts/Source/GooBelt_PureGooSuitQuestScript.psc:374`, originally `ResearchDays = 4.0`). Both are on the MCM Quests page.
- **One-second implant ticker:** UD's device update defaults to `UD_UpdateTime = 5.0` (`tools/deps/UnforgivingDevices/Scripts/Source/UD_Config.psc:136`), so the implant's 3 s shock/denial timers were not real. The MCM's forced player alias runs `GooBelt_ImplantTickerScript` every second and calls `GooBelt_ImplantRenderScript.FastTick()`; `FastTick` is also called from UD's `OnUpdatePost`. The Autonomous Master is driven only by the ticker alias, so its Pet fit/completion waits cannot be re-entered by UD's device update; the ticker also ticks AM when the implant has been forced off, so the contract can end and lift its holds.
- **Review fixes:** the implant no longer calls `libs.SetVibrating`/`libs.StopVibrating`, so it cannot stop other UD vibrators; `ResetAfterLoad` detects `Utility.GetCurrentRealTime()` restarting and resets deadlines and the sound instance; `ApplyShock` uses a fixed 35-arousal drop rather than `_strength`; the belt menu disables Struggle/Cut/Escape and a refused removal calls `ResetHealth()`; Back returns false so UD's device menu stays open.
- **Debug ring actions:** Remove uses `GooBelt_NicoleMarriageScript.RemoveRing()` (authorized, destroy, leaves marriage state and ring controls) and Install uses `LockRing()` (post-wedding path, may re-hire Nicole). Both are behind confirmation MESGs.

### MCM translation keys and removal races (0.3.192)

- **SkyUI translation files:** `Interface/Translations/<name>_ENGLISH.txt`, UTF-16 LE with BOM, CRLF, `$KEY<TAB>Text` per line, `;` comments; the name need not match the plugin. Evidence in the installed mods: the Unforgiving Devices file `UnforgivingDevices_ENGLISH.txt` has `$UD_GENERAL<TAB>General`, `${0} s<TAB>{0} s` and the 3BBB file is `3BBB_english.txt`. That `OnPageReset` receives the page key rather than the translated text is reasoned from UD's `UD_MCM_Module.ResetPages` comparing `PageName == asPage` and its `$UD_GENERAL` page keys; the pinned `SKI_ConfigBase.psc` is a stub with no body, so it could not be read; reasoned, unverified in game.
- **Why one-word literals:** the VM's string table is shared and case-insensitive (reasoned, standard Papyrus behavior; play-test 0.3.191 showed "status", "cooldown" and "pet" lowercase though the PEX was capitalized).
- **Removal race (Papyrus.0.log, 0.3.191 play-test):** the MCM belt removal at 20:23:13 was still inside `RemoveDeviceOnce` when a new contract fitted a fresh belt at 20:23:28; at 20:23:41 `FinishUDRemoval` forced cleanup and the retry pass ("retry 2/3 removing") unlocked the new belt, because `RemoveDeviceWithRetries`/`IsDevicePresent` identify the device by base form. The two "authorized unlock" lines in the same second are not explained (the queue could not run two removals at once: the ticker runs them one after the other); not pinned.
- **Foreign nipple piercings unequipped (same log, 20:19-20:22):** the player's own Jeweled Rings (Nipples) (Soulgem) were unequipped by DD 15 s after equipping, twice, while the stale Autonomous piercing entry's forced cleanup was pending (20:20:10). Our removal code acts by our own inventory/rendered forms and UD instance (`FindUdDevice` by inventory), so no path that unequips by keyword was found; cause not pinned, left for a log from the TESTPLAN step. `zadlibs_UDPatch` (the conflicting-device unlock before a lock, `:195-205`) is the only keyword-based path found.
- **Autonomous gear keeps the Warded seal rules:** scripted removals pass `UnlockPermitted` (`GooBelt_Utils.psc`), so the MCM removal works during a contract; the Master re-fits mandatory pieces on its next retry.

### Autonomous Master review 2 and strength labels (0.3.186)

- **ObeysAutonomousLock:** `DeviceFactory.BuildRendered` now writes the bool for every Autonomous rendered record; `AutonomousMasterVerifier` checks the nine-piece table and the property. Before this the Steel hold was inert in the ESP.
- **No-belt removal:** `BeginContractFlow` now has four steps; the belt option record (`0xB00`, retired), `BeltOption` key and `WornBelt` gate are gone. A worn Master's belt is allowed at activation and paid +12 kept Favor by `AwardKeptGear` before `FitBelt`; a script-fitted belt is not seen there.
- **Cooldown and denial:** the belt's shock cooldown is `ShockCooldownRemaining` (remaining seconds) instead of an absolute real-time deadline; denial's expired tease calls `TeasePulse` again, so the strength re-rolls rather than sticking. `ImplantOrgasmBoost = 2.0` names the implant's deliberate double orgasm rate; strength 3 is 2.0 arousal/s and 8.0 orgasm/s.
- **Contract safety:** the Pet danger abort runs before the generic danger pause; `FitMandatoryGear` runs only after the play-state guards and backs off 10 s after a failure; a Pet suit that finishes fitting after `Complete` is removed; duplicate UD entries are unregistered without `removeDevice`, preserving the kept implant's shared orgasm keys.
- **MCM removals:** the Debug page queues the implant and Autonomous gear removal in StorageUtil; the one-second ticker calls `ProcessPendingRemovals` after the menu closes.
- **Strength UI:** the in-game strength MESG, toast and status header use text labels only (`Very weak`/`Weak`/`Vibrating`/`Strong`/`Very strong`); the MCM default-strength menu uses the same labels. The 1–5 mapping is internal.
- **Docs/verifier:** next free ID `0xB1B`; counts 190 armors, 23 messages, 17 quests, 5 keywords; AS1–AS10 test steps added; the verifier covers the nine gear pairs, the four MESGs and the deferred removal/ticker.

### Autonomous review 3 (0.3.187)

- **Shock cooldown ordering:** `ManageOrgasmControl` must run after `loc_realDelta` is computed and the 0–10 s / game-delta guard has passed; `AutonomousMasterVerifier` now checks the source order. The prior call passed 0.0, so `ShockCooldownRemaining` never drained and the belt auto-shock died.
- **MCM removal queue:** the Debug removals use parallel StorageUtil form lists (`GooBelt_MCM_RemovalInventory`/`Rendered`) and pop one entry per tick after the menu closes; the old single-slot keys overwrote a second request.
- **Pet completion:** `FitPetSuit` checks `(!IsActive() || _completing)` after the fit; `TickDirective` owns the danger abort and `UpdatePet` no longer duplicates it.
- **Verifier:** pins the nine Autonomous gear slots (belt `0x80000`, bra `0x04000000`, collar `0x8000`, arm cuffs `0x20000000`, leg cuffs `0x00800000`, genital `0x00100000`, nipple `0x00200000`, vaginal plug `0x08000000`, anal plug `0x00040000`).
- **Docs/test plan:** the implant spec now says `GooBelt_EquipScript`, the jail move-back, `GooBelt_DeviceKeyword` (Soul-Goo exempt, not a Warded cover), and the MCM removal; `packaging/TESTPLAN.txt` is 0.3.187+ with AS1–AS10; the Autonomous header/status/banner are current.

### Main-save compatibility (0.3.188)

- Saves made on `main` (0.3.179) load without migration; saves from earlier builds of this branch are unsupported. A `main` save has no MCM quest/Autonomous controller, so the branch-only page-version and menu-index workarounds are removed.
- A `main` save without MCM values uses the defaults from `ConfigFloat`/`ConfigInt`/`ConfigBool`, which match the old constants.
- The Quest Item flag (`0x400`) applies to existing non-Nicole records, so a `main` save sees it on items already held; the main-save test plan checks enchanting, tempering, selling, dropping and jail before that behavior is trusted.
- The MCM removal queue discriminates the implant through the `ImplantInventory` property; the MCM quest does not exist on `main`, so no `main` save has an unfilled instance.
- Docs and TESTPLAN headings now say 0.3.188+/0.3.188.

### UD-driven Autonomous plugs and piercings (0.3.189; reasoned from the pinned UD sources, unverified in game)

- UD only shows a vibrator's icon in `InitPostPost` when `canVibrate()` is true (`UD_CustomVibratorBase_RenderScript.psc:205-215`), and the same `canVibrate()` gates every autonomous start, so our scripts return False and show the icon themselves (`VibrationEffectSlot` is derived from `UD_DeviceKeyword`, `:84-97`).
- Vibration durations are seconds: `VibrateUpdate` subtracts `Round(UDG_NPCOrgasmUpT)` seconds per update (`:846-884`; `UD_OrgasmUpdater.psc:24-29`). `stopVibrating()` only zeroes the counter (`:495-497`); `VibLoopOn` stays true until the next tick's `_VibrateEnd`, a `vibrate()` before then returns silently (`:764-766`) and the tick wipes the forced values (`:918-920`). So `GooBelt_Utils.AutonomousVibrateDevice` does nothing while the loop winds down and the Master's per-tick `ServiceTease` retries.
- `ForceDuration` adds to a running vibrator and only stores for a stopped one (`:580-598`); `ForceStrength` restarts the sound each call (`:539`), so it is called only when the strength changes. A -1 duration is never used: `TurnOffAllVibrators` skips forever vibrators (`UD_CustomDevice_NPCSlot.psc:1663-1678`) and the -1 init path bypasses `canVibrate` (`:208-210`).
- UD's debug "Unlock all" loops on `unlockRestrain` until the slot is empty (`UD_CustomDevice_NPCSlot.psc:988-1002`), so the gate (`GooBelt_Utils.UnlockPermitted`) must always let a forced removal reach UD. UD sets `_IsUnlocked`/`UpdatePaused` before it matches quest keywords (`UD_CustomDevice_RenderScript.psc:1435`, `:1456-1463`), hence the removal token is injected first (`PrepareRemovalToken`).
- The inflatable plug drifts down only in `onUpdatePost` through `UD_DeflateRate` (`UD_CustomInflatablePlug_RenderScript.psc:506-518`), so the records set it to 0. Its pump, the vibrator buttons and the key route are removed in the menu hooks; `UD_CustomPlug_RenderScript.psc:73-85` prints "forced out" even when the minigame is refused, so `struggleMinigame` is refused silently.
- `zad_PermitAnal` is KYWD `0x00FACA` in `Devious Devices - Assets.esm` (EDID read from the pinned checkout); the verifier asserts the Autonomous belt does not carry it.
- Inflation rate stacking (answered from the sources): Every `inflatePlug` call adds a `MakeUniqueKey` orgasm change with flags `0x6000C` (`OrgasmSystem.psc:55-58`: 0x4 timed, 0x8 linear decay, bits 16-31 = 6 s duration) at rate 13.5*level or 7.5*level (`UD_CustomInflatablePlug_RenderScript.psc:352-424`), so each change expires after 6 s but every step 0 to L adds one and every re-roll adds more. Decision: tease and discipline re-rolls are raise-only (`SetInflationLevel(level, abRaiseOnly)` / `InflateAutonomousPlugs(level, True)` do nothing when the target is below the current level); only `StopTease`, `StopAllEffects` and removal deflate (to 0).

### Autonomous Master play-test fixes (0.3.191)

- Fit waits: `GooBelt_AutonomousMasterScript` fed `GooBelt.Autonomous.PetFit/BeltFit/GearFit` through `FitDeviceAndWait` but nothing ever added to those lists (no `OnUDDeviceLocked`/`RegisterForModEvent` in the script before 0.3.191), so each fit hit `DeviceTimeoutSeconds` (15 s, seen in Papyrus.0.log). The same pattern is used by `GooBelt_PureGooBeltQuestScript.psc:69-80` and `GooBelt_BondageMonitorScript.psc:238,323`; the controller now registers in `OnInit` and `OnLoadReset` (mod event registrations do not survive a load).
- UD error: `UDCustomDeviceMain.getDeviceByRender` (`UDCustomDeviceMain.psc:2444-2454`) falls back to `getDeviceScriptByRender` when the NPC slot lacks the device; that native lookup logs an error while UD is still setting up a just-locked device. `GooBelt_Utils.RegisteredDevice` uses `isRegistered` (`:716`), `getNPCSlot` (`:733`) and `UD_CustomDevice_NPCSlot.getDeviceByRender` (`UD_CustomDevice_NPCSlot.psc:1403`) only. The removal path (`GooBelt_Utils.FindUdDevice`) is unchanged.
- DD NG nipple mesh (0.3.192, supersedes the 0.3.191 `zadNG_PiercingNippleNewAA` `0xA00024` link): the Autonomous nipple piercings are DD NG's Jeweled Rings (Nipples) (Soulgem) in `Devious Devices - Expansion.esm`: inventory `0xA10076`, rendered `0xA10077` (slot 51), addon `zadNG_RingsNSoulAA` `0xA10075` (slot 51, `devious\devices\ringsNSoul_1.nif`). DD NG ships no new genital piercing mesh.
- Bra hides nipple piercings (0.3.192, verified by parsing DD's records): DD's Black Lustrous bra addon `zadx_chastitybra_Padded_LS_BlackAA` (Expansion `0x0012D3`, `Devious\Devices\braPadded_1.nif`) has BOD2 slots 51 and 56, so it masks a piercing addon on slot 51; the Assets Steel bra addon `zad_braPaddedAA` (`0x0012C7`) has slot 56 only, so piercings showed through our Autonomous bra. The Autonomous bra now links its own copy (`GooBelt_AutonomousBraAA`, `0x000B1C`, slots 51 and 56); the bra ARMO stays slot 56 (ARMO slots drive equip conflicts). The Goo-Steel and Warded bras link copies of Expansion `0x0012D3` (generator `BuildBraLatexAssets`, `BuildArmature` in `Items/Warded.cs:62`), not `0x0012C7`, so they already carry slots 51 and 56; unchanged. The mesh paths are as reported from the DD NG plugin by the maintainer's spec; reasoned, unverified in game.
- Papyrus has no `Math.Min`: the compiler rejects it (`GooBelt_AutonomousMasterScript.psc` `GearFavorCap` uses an `if`).
- Reasoned, unverified in game: hidden message buttons keep their `Show` index (the gear menu relies on it), a MESG button condition can read a global (`GetGlobalValue`), and a mod event handler runs on its own thread (the gear fitter relies on it); max Health for the punishment clamp is current / `GetActorValuePercentage` because SKSE-only `GetActorValueMax` does not compile against the pinned sources; `Message.Show(float...)` fills `%.1f`/`%.0f` in the status and spend texts.
