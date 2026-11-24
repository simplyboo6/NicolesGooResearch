# Nicole's Ring: P1 headless probe results

Raw evidence for [Nicole's Ring](spec/quests/nicoles-ring.md) Phase 5, probed on 2026-11-24. The build batches copy conditions,
fragments and header values from this file. The summary table comes first; the listings after it are generated from the dumps.

## Method and caveats

- **Plugins read** (read-only, with a throwaway Mutagen probe outside the repo, `Mutagen.Bethesda.Skyrim` 0.54.4, binary overlays):
  `Skyrim.esm`, `Update.esm`, `Dawnguard.esm`, `HearthFires.esm`, `Dragonborn.esm` and `kinggathcreations_kallax.esm` from the game's
  `Data` folder, plus `unofficial skyrim special edition patch.esp` (USSEP) for a second pass. `nwsFollowerFramework.esp` was not
  needed (the NFF facts are P2 in-game probes). "Winner" means the last plugin in that load order that holds the record; the
  chain is printed as `Skyrim.esm>HearthFires.esm`. `Update.esm` appears in **no** chain below, so it overrides none of the probed records.
- **Localized strings.** `HearthFires.esm`, `Dawnguard.esm` and `Dragonborn.esm` keep their strings in string tables inside BSAs, which the probe
  does not read. Their INFO response text, prompts and topic names print as empty. `Skyrim.esm`, `Update.esm` and Kallax print their text.
  Conditions, flags, links and script names are unaffected.
- **Papyrus sources** are the Creation Kit `Scripts.zip` (`Data/Scripts.zip`, `Source/Scripts/*.psc`), which includes the `BYOH_*` HearthFires
  fragments. Where a fragment names a script that has a source there, the listings print it with the script name replaced by `<SCRIPT>`.
  Kallax's `kgkx_TIF__*` scripts have no source (PEX only), so they are listed by name. *Reasoned, unverified:* the zip's source is the same as the
  shipped PEX.
- **Conditions.** Printed as `Function(parameters) [on RunOn] operator value`, `OR` marks an OR-ed condition. The probe's printer drops
  parameters it does not model; the voice-type condition (`GetIsVoiceType`) is left out of the listings (every vanilla INFO has one that
  we do not mirror) and one example is shown where it matters. The raw per-record dumps were kept outside the repo; the probe is a throwaway Mutagen read-only program (re-create it from this section if a value needs re-checking).
- **Unit of an INFO group.** Vanilla INFOs repeat once per voice type. The listings group INFOs that share conditions, fragment code, flags and
  links and print the first member's response. Flag values: `Goodbye`, `SayOnce`, `InvisibleContinue`, `ForceSubtitle`. `resetHours` is the
  raw stored float (24 on the cooking INFOs, about 0.5 on the hellos); its unit is not decoded, copy it verbatim.
- **USSEP** is a typical load order member. It overrides the courting, wedding and FIN quests, the wedding scene, and some INFOs (see
  "USSEP differences"). Our records must not depend on USSEP being absent or present.

## Results summary

| # | Question | Answer |
| --- | --- | --- |
| 1 | Break-up quest `07431B` | Event-started (`CHRR`, relationship rank with the player below 0). Its `LoveInterest` alias is an external alias to courting `074793` alias 0 with no conditions, so a runtime-faction Nicole fills it whenever courting alias 0 holds her. A failed wedding sets rank -2 (wedding stage 200). |
| 2 | Alias fill | Courting alias 0: no conditions; only `ForceRefTo` fills it (`TIF__00074DE3`). Wedding `07404E` and FIN `021382` alias 0: story-event fill with one condition, `GetInFaction(PotentialMarriageFaction) == 1`. |
| 3 | Kallax kids topic | Kallax is installed (`kinggathcreations_kallax.esm`, a Creation Club mod). Topic `00A021` in its own `TopLevel` branch `00A022`, quest `BYOHRelationshipAdoption`, two INFOs with SharedInfo and prompts, no fragment. |
| 4 | HearthFires house topics | Topic records belong to `Skyrim.esm` (`0C57DF`-`0C57EE`) and `HearthFires.esm` (`CCHouseTopic`, Falkreath/Hjaalmarch/Pale). `HearthFires.esm` supplies the winning INFOs. `Update.esm` owns none. Three spec topics are not house topics (`0C57E4`, `0C57E6`, `0C57EC`). |
| 5 | Wedding scene `074791` | Vow line `07478E` is action 9, phase 8 (list index 8). The phase completes on `IsSceneActionComplete(action 9)`. No timers or timeouts in phases 0-9. |
| 6 | Cooking `0C6446` | The daily limit is the INFO's reset field (24), not script. The fragment only does `Game.GetPlayer().AddItem(FoodMarriageMeal)`. |
| 7 | FIN hello `02137B` | Store announcements are `0479F5` and `0CCD5A`-`0CCD5F` (`SayOnce`, rank 4 plus five house locations). `0C5D0B` and `0C644A` are plain greetings. |
| 8 | Quest EditorIDs | See the table below. |
| 9 | Winning headers and mirrored INFO conditions | See the table and listings below. |
| 10 | Master change | `HearthFires.esm` between Dawnguard and Dragonborn regenerates and verifies, but Mutagen lists the master only once a record references it. |
| 11 | `zadLibs.LockDevice` | It adds the inventory device (`AddItem(deviceInventory, 1, true)`) when the actor lacks it. |

## Quest EditorIDs (probe 8)

| Quest | FormKey | EditorID | Topics we override |
| --- | --- | --- | --- |
| Courting | `Skyrim.esm:074793` | `RelationshipMarriage` | hello `026AF5` |
| Wedding | `Skyrim.esm:07404E` | `RelationshipMarriageWedding` | blocking `075CA1`, vow topic `074785` (voice file only) |
| Break-up | `Skyrim.esm:07431B` | `RelationshipMarriageBreakUp` | `074313`, `074314`, `074315` |
| Post-wedding FIN | `Skyrim.esm:021382` | `RelationshipMarriageFIN` | `02E118`, `003D71`, `003D72`, `02137B`, `0C6446`, `0C57DE`, `0C57DF`-`0C57EE`, the CC and homestead house topics |
| Adoption | `HearthFires.esm:0042B4` | `BYOHRelationshipAdoption` | `008772` (and our own topic) |
| Bandit attack 2 | `HearthFires.esm:0008A8` | `BYOHHouseBanditAttack2` | topic `000884` (INFOs `0008A2`-`0008A5`, `000973`) |
| Skeever infestation | `HearthFires.esm:010A44` | `BYOHHouseSkeeverInfestation` | topic `000887` (INFO `0008A7`) |

FormIDs in the spec such as `0008A2`, `000973`, `0008A7`, `008772`, `0042B4` are **`HearthFires.esm`** local IDs (the same number in `Skyrim.esm` or `Dawnguard.esm` is a different
record). *Reasoned, unverified:* the voice folder for those INFOs is `Sound/Voice/HearthFires.esm/<voice type>/`.

## Winning headers of every overridden topic (probe 9)

Header fields of the topic record we must copy (`Quest`, `Branch`, `Priority`, `Category`, `Subtype` four-letter code, topic flags). Kallax overrides most
of these topics with a stub header (quest and branch null, priority 0, only INFOs); the table gives the last non-stub header, which is what our override copies (Kallax is not a master).
Mutagen prints some `SubtypeEnum` names oddly (`Hello` or `RechargeExit` for `HELO`), so the four-letter code is authoritative.

| Topic | EditorID | Quest | Branch | Pri | Category/code | Flags | Header from | Chain |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| `000B75 (HF)` | RelationshipMarriageWeddingCCHouseTopic20 | RelationshipMarriageFIN | 02E436 RelationshipMarriageCeremonyPostLoveInterestBlocking | 50 | Topic/CUST | 0 | HearthFires | HearthFires>kallax |
| `000B76 (HF)` | RelationshipMarriageWeddingCCHouseTopic19 | RelationshipMarriageFIN | 02E436 RelationshipMarriageCeremonyPostLoveInterestBlocking | 50 | Topic/CUST | 0 | HearthFires | HearthFires>kallax |
| `000B77 (HF)` | RelationshipMarriageWeddingCCHouseTopic18 | RelationshipMarriageFIN | 02E436 RelationshipMarriageCeremonyPostLoveInterestBlocking | 50 | Topic/CUST | 0 | HearthFires | HearthFires>kallax |
| `000B78 (HF)` | RelationshipMarriageWeddingCCHouseTopic17 | RelationshipMarriageFIN | 02E436 RelationshipMarriageCeremonyPostLoveInterestBlocking | 50 | Topic/CUST | 0 | HearthFires | HearthFires>kallax |
| `000B79 (HF)` | RelationshipMarriageWeddingCCHouseTopic16 | RelationshipMarriageFIN | 02E436 RelationshipMarriageCeremonyPostLoveInterestBlocking | 50 | Topic/CUST | 0 | HearthFires | HearthFires>kallax |
| `000B7A (HF)` | RelationshipMarriageWeddingCCHouseTopic15 | RelationshipMarriageFIN | 02E436 RelationshipMarriageCeremonyPostLoveInterestBlocking | 50 | Topic/CUST | 0 | HearthFires | HearthFires>kallax |
| `000B7B (HF)` | RelationshipMarriageWeddingCCHouseTopic14 | RelationshipMarriageFIN | 02E436 RelationshipMarriageCeremonyPostLoveInterestBlocking | 50 | Topic/CUST | 0 | HearthFires | HearthFires>kallax |
| `000B7C (HF)` | RelationshipMarriageWeddingCCHouseTopic13 | RelationshipMarriageFIN | 02E436 RelationshipMarriageCeremonyPostLoveInterestBlocking | 50 | Topic/CUST | 0 | HearthFires | HearthFires>kallax |
| `000B7D (HF)` | RelationshipMarriageWeddingCCHouseTopic12 | RelationshipMarriageFIN | 02E436 RelationshipMarriageCeremonyPostLoveInterestBlocking | 50 | Topic/CUST | 0 | HearthFires | HearthFires>kallax |
| `000BC1 (HF)` | RelationshipMarriageWeddingCCHouseTopic11 | RelationshipMarriageFIN | 02E436 RelationshipMarriageCeremonyPostLoveInterestBlocking | 50 | Topic/CUST | 0 | HearthFires | HearthFires>kallax |
| `000BC4 (HF)` | RelationshipMarriageWeddingCCHouseTopic10 | RelationshipMarriageFIN | 02E436 RelationshipMarriageCeremonyPostLoveInterestBlocking | 50 | Topic/CUST | 0 | HearthFires | HearthFires>kallax |
| `000BCB (HF)` | RelationshipMarriageWeddingCCHouseTopic09 | RelationshipMarriageFIN | 02E436 RelationshipMarriageCeremonyPostLoveInterestBlocking | 50 | Topic/CUST | 0 | HearthFires | HearthFires>kallax |
| `000BD8 (HF)` | RelationshipMarriageWeddingCCHouseTopic08 | RelationshipMarriageFIN | 02E436 RelationshipMarriageCeremonyPostLoveInterestBlocking | 50 | Topic/CUST | 0 | HearthFires | HearthFires>kallax |
| `000BD9 (HF)` | RelationshipMarriageWeddingCCHouseTopic07 | RelationshipMarriageFIN | 02E436 RelationshipMarriageCeremonyPostLoveInterestBlocking | 50 | Topic/CUST | 0 | HearthFires | HearthFires>kallax |
| `000C1D (HF)` | RelationshipMarriageWeddingCCHouseTopic06 | RelationshipMarriageFIN | 02E436 RelationshipMarriageCeremonyPostLoveInterestBlocking | 50 | Topic/CUST | 0 | HearthFires | HearthFires>kallax |
| `000C42 (HF)` | RelationshipMarriageWeddingCCHouseTopic05 | RelationshipMarriageFIN | 02E436 RelationshipMarriageCeremonyPostLoveInterestBlocking | 50 | Topic/CUST | 0 | HearthFires | HearthFires>kallax |
| `000C43 (HF)` | RelationshipMarriageWeddingCCHouseTopic04 | RelationshipMarriageFIN | 02E436 RelationshipMarriageCeremonyPostLoveInterestBlocking | 50 | Topic/CUST | 0 | HearthFires | HearthFires>kallax |
| `000C56 (HF)` | RelationshipMarriageWeddingCCHouseTopic03 | RelationshipMarriageFIN | 02E436 RelationshipMarriageCeremonyPostLoveInterestBlocking | 50 | Topic/CUST | 0 | HearthFires | HearthFires>kallax |
| `000C57 (HF)` | RelationshipMarriageWeddingCCHouseTopic02 | RelationshipMarriageFIN | 02E436 RelationshipMarriageCeremonyPostLoveInterestBlocking | 50 | Topic/CUST | 0 | HearthFires | HearthFires>kallax |
| `000C58 (HF)` | RelationshipMarriageWeddingCCHouseTopic01 | RelationshipMarriageFIN | 02E436 RelationshipMarriageCeremonyPostLoveInterestBlocking | 50 | Topic/CUST | 0 | HearthFires | HearthFires>kallax |
| `003D71 (HF)` | RelationshipMarriageCeremonyPostLoveInterestBlockingWithAdoptionTopic | RelationshipMarriageFIN | 003F71 RelationshipMarriageCeremonyPostLoveInterestBlockingWithAdoption | 50 | Topic/CUST | 0 | HearthFires | HearthFires |
| `003D72 (HF)` | RelationshipMarriageAdoptionLimiterTopic | RelationshipMarriageFIN | 003F71 RelationshipMarriageCeremonyPostLoveInterestBlockingWithAdoption | 50 | Topic/CUST | 0 | HearthFires | HearthFires |
| `008772 (HF)` | RelationshipAdoption_AskKidsTopic | BYOHRelationshipAdoption | 008789 RelationshipAdoption_AskSpouseReKids | 30 | Topic/CUST | 0 | HearthFires | HearthFires |
| `00A021:kinggathcreations_kallax.esm` | kgcKalx_DIAL_RelationshipAdoption_AskSpouseReKids | BYOHRelationshipAdoption | 00A022 kgcKalx_Branch_RelationshipAdoption_AskSpouseReKids | 30 | Topic/CUST | 0 | kinggathcreations_kallax | kallax |
| `02137B` | - | RelationshipMarriageFIN | - | 50 | Misc/HELO | 0 | HearthFires | Skyrim>Dawnguard>HearthFires |
| `026AF5` | - | RelationshipMarriage | - | 50 | Misc/HELO | 0 | Dragonborn | Skyrim>Dragonborn |
| `02E118` | RelationshipMarriagePostWeddingLoveInterestBlockingTopic | RelationshipMarriageFIN | 02E436 RelationshipMarriageCeremonyPostLoveInterestBlocking | 90 | Topic/CUST | 0 | HearthFires | Skyrim>Dawnguard>HearthFires>kallax |
| `074313` | RelationshipMarriageBreakUpHurtful | RelationshipMarriageBreakUp | 07431E RelationshipMarriageBreakUpBlocking | 50 | Topic/CUST | 0 | Skyrim | Skyrim>kallax |
| `074314` | RelationshipMarriageBreakUpReconcile | RelationshipMarriageBreakUp | 07431E RelationshipMarriageBreakUpBlocking | 50 | Topic/CUST | 0 | Skyrim | Skyrim>kallax |
| `074315` | RelationshipMarriageBreakUpBlockingTopic | RelationshipMarriageBreakUp | 07431E RelationshipMarriageBreakUpBlocking | 50 | Topic/CUST | 0 | Skyrim | Skyrim>kallax |
| `074785` | - | RelationshipMarriageWedding | - | 50 | Scene/SCEN | 0 | Skyrim | Skyrim |
| `075CA1` | RelationshipMarriageWeddingSceneBlockingTopic | RelationshipMarriageWedding | 075CBF RelationshipMarriageWeddingSceneBlocking | 90 | Topic/CUST | 0 | Skyrim | Skyrim>kallax |
| `0C57DE` | - | RelationshipMarriageFIN | - | 50 | Misc/GBYE | 0 | Skyrim | Skyrim |
| `0C57DF` | RelationshipMarriageWeddingSpouseHouse | RelationshipMarriageFIN | 02E436 RelationshipMarriageCeremonyPostLoveInterestBlocking | 50 | Topic/CUST | 0 | HearthFires | Skyrim>Dawnguard>HearthFires>kallax |
| `0C57E0` | RelationshipMarriageWeddingWhiterunHouse | RelationshipMarriageFIN | 02E436 RelationshipMarriageCeremonyPostLoveInterestBlocking | 50 | Topic/CUST | 0 | HearthFires | Skyrim>Dawnguard>HearthFires>kallax |
| `0C57E1` | RelationshipMarriageWeddingRiftenHouse | RelationshipMarriageFIN | 02E436 RelationshipMarriageCeremonyPostLoveInterestBlocking | 50 | Topic/CUST | 0 | HearthFires | Skyrim>Dawnguard>HearthFires>kallax |
| `0C57E2` | RelationshipMarriageWeddingMarkarthHouse | RelationshipMarriageFIN | 02E436 RelationshipMarriageCeremonyPostLoveInterestBlocking | 50 | Topic/CUST | 0 | HearthFires | Skyrim>Dawnguard>HearthFires>kallax |
| `0C57E3` | RelationshipMarriageWeddingHouseWindhelm | RelationshipMarriageFIN | 02E436 RelationshipMarriageCeremonyPostLoveInterestBlocking | 50 | Topic/CUST | 0 | HearthFires | Skyrim>Dawnguard>HearthFires>kallax |
| `0C57E4` | - | RelationshipMarriageWedding | - | 50 | Misc/IDAT | 0 | Skyrim | Skyrim |
| `0C57E5` | RelationshipMarriageWeddingHouseSolitude | RelationshipMarriageFIN | 02E436 RelationshipMarriageCeremonyPostLoveInterestBlocking | 50 | Topic/CUST | 0 | HearthFires | Skyrim>Dawnguard>HearthFires>kallax |
| `0C57E7` | RelationshipMarriageFINSpouseHouse | RelationshipMarriageFIN | 0C57FF RelationshipMarriageFINHouseChoice | 50 | Topic/CUST | 0 | HearthFires | Skyrim>Dawnguard>HearthFires>kallax |
| `0C57E8` | RelationshipMarriageFINWhiterunHouse | RelationshipMarriageFIN | 0C57FF RelationshipMarriageFINHouseChoice | 50 | Topic/CUST | 0 | HearthFires | Skyrim>Dawnguard>HearthFires>kallax |
| `0C57E9` | RelationshipMarriageFINRiftenHouse | RelationshipMarriageFIN | 0C57FF RelationshipMarriageFINHouseChoice | 50 | Topic/CUST | 0 | HearthFires | Skyrim>Dawnguard>HearthFires>kallax |
| `0C57EA` | RelationshipMarriageFINMarkarthHouse | RelationshipMarriageFIN | 0C57FF RelationshipMarriageFINHouseChoice | 50 | Topic/CUST | 0 | HearthFires | Skyrim>Dawnguard>HearthFires>kallax |
| `0C57EB` | RelationshipMarriageFINWindhelmHouse | RelationshipMarriageFIN | 0C57FF RelationshipMarriageFINHouseChoice | 50 | Topic/CUST | 0 | HearthFires | Skyrim>Dawnguard>HearthFires>kallax |
| `0C57EC` | - | RelationshipMarriageFIN | - | 50 | Misc/IDAT | 0 | HearthFires | Skyrim>Dawnguard>HearthFires |
| `0C57ED` | RelationshipMarriageFINSolitudeHouse | RelationshipMarriageFIN | 0C57FF RelationshipMarriageFINHouseChoice | 50 | Topic/CUST | 0 | HearthFires | Skyrim>Dawnguard>HearthFires>kallax |
| `0C57EE` | RelationshipMarriageFINHouseChoiceTopic | RelationshipMarriageFIN | 0C57FF RelationshipMarriageFINHouseChoice | 50 | Topic/CUST | 0 | HearthFires | Skyrim>Dawnguard>HearthFires>kallax |
| `0C6446` | RelationshipMarriageFINCookingTopic | RelationshipMarriageFIN | 0C646F RelationshipMarriageFINCooking | 40 | Topic/CUST | 0 | Skyrim | Skyrim>kallax |
| `0D0651` | RelationshipMarriageFINStoreTopic | RelationshipMarriageFIN | 0D065A RelationshipMarriageFINStore | 70 | Topic/CUST | 0 | Skyrim | Skyrim>kallax |

## P1-1 Break-up quest `07431B`

#### 07431B => 07431B:Skyrim.esm <RelationshipMarriageBreakUp> Quest chain=Skyrim.esm
- QUEST flags=0 priority=90 event=CHRR type=Misc name='Player Has Broken Up with the Love Interest'
- eventCond: OR GetRelationshipRank(TargetNpc=000014:Skyrim.esm) on EventData[12882] LessThan 0
- eventCond: OR GetRelationshipRank(TargetNpc=000014:Skyrim.esm) on EventData[12626] LessThan 0
- ALIAS 0 LoveInterest: Type=Reference | Flags=AllowReserved | External=ExternalAliasReference
- qscript QF_RelationshipMarriageBreakU_0007431B
- stagefrag stage=0 QF_RelationshipMarriageBreakU_0007431B.Fragment_0
- stagefrag stage=200 QF_RelationshipMarriageBreakU_0007431B.Fragment_2
- stagefrag stage=100 QF_RelationshipMarriageBreakU_0007431B.Fragment_1
- STAGE 0 flags=StartUpStage entries= cond=0
- STAGE 100 flags=0 entries= cond=0
- STAGE 200 flags=0 entries= cond=0
- BRANCH 07431E:Skyrim.esm<RelationshipMarriageBreakUpBlocking> in Skyrim.esm flags=Blocking category=Player startingTopic=074315:Skyrim.esm<RelationshipMarriageBreakUpBlockingTopic>
- other aliases: 0 LoveInterest

- The `LoveInterest` alias is **External**: quest `RelationshipMarriage` `074793`, alias 0. It has no conditions of its own.
- Quest event `CHRR` (change of relationship rank): both event conditions are `GetRelationshipRank(Player) < 0` run on event data, so any NPC whose rank with the player drops below 0 starts it.
  The quest is not start-game enabled and not run-once.
- **What starts it after a failed wedding.** Wedding fragment `Fragment_1` (stage 200, the player walked out or said "stop the wedding") runs
  `Alias_LoveInterest.GetActorReference().SetRelationshipRank(Game.GetPlayer(), -2)`, which fires the event.
- Stage fragments (`QF_RelationshipMarriageBreakU_0007431B`):
  - stage 0: `Alias_LoveInterest...RemoveFromFaction(RelationshipCourtingFaction)` (`MarriageCourtingFaction`), `RelationshipMarriage.SetStage(250)`;
  - stage 100 (reconcile): rank 3, `AddtoFaction(RelationshipCourtingFaction)`, `RelationshipMarriage.SetStage(20)`, `Stop()`;
  - stage 200 (hurtful): rank -2, `AddToFaction(MarriageExcludedFaction)`, `Stop()`.
- The topic INFOs are listed below. Each requires `GetIsAliasRef(0)`; the blocking INFO also `GetStage(BreakUp) == 0`. The INFO fragments:
  `TIF__00074316` (reconcile) `GetOwningQuest().SetStage(100)`, `TIF__00074317` (hurtful) `GetOwningQuest().SetStage(200)`; the blocking INFO has no fragment.


#### 074313 => 074313:Skyrim.esm <RelationshipMarriageBreakUpHurtful> DialogTopicBinary chain=Skyrim.esm>kinggathcreations_kallax.esm
- HDR[Skyrim.esm] name='I never loved you, anyway.' quest=07431B:Skyrim.esm<RelationshipMarriageBreakUp> branch=07431E:Skyrim.esm<RelationshipMarriageBreakUpBlocking> priority=50 topicFlags=0 category=Topic subtype=Custom subtypeName=CUST infosHere=7
- HDR[kinggathcreations_kallax.esm] name='' quest=Null branch=Null priority=0 topicFlags=0 category=Topic subtype=Custom subtypeName=     infosHere=1

- INFO 074317, 0CD862, 0CD863, 0CD864, 0CD865, 0CD866, 0CD867 (7): flags=Goodbye resetHours=0
  - resp#1 [Anger/100] "Get out of my sight!" script='jilted lover'
  - cond: GetIsAliasRef(ReferenceAliasIndex=0) EqualTo 1
  - script: TIF__00074317 props=[]
  - fragment source (TIF__00074317):
    ```papyrus
    Scriptname <SCRIPT> Extends TopicInfo Hidden
    Function Fragment_0(ObjectReference akSpeakerRef)
    Actor akSpeaker = akSpeakerRef as Actor
    GetOwningQuest().SetStage(200)
    EndFunction
    ```
- INFO 008EA1[kinggathcreations_kallax.esm] (1): flags=Goodbye resetHours=0
  - SharedInfo: 009228:kinggathcreations_kallax.esm<kgcKalx_INFO_Marriage_Kallax_RejectionGiveUp>
  - cond: GetIsAliasRef(ReferenceAliasIndex=0) EqualTo 1
  - script: kgkx_TIF__0A008EA1 props=[]
  - fragment: file=kgkx_TIF__0A008EA1 begin=. end=kgkx_TIF__0A008EA1.Fragment_0 (no source available)

#### 074314 => 074314:Skyrim.esm <RelationshipMarriageBreakUpReconcile> DialogTopicBinary chain=Skyrim.esm>kinggathcreations_kallax.esm
- HDR[Skyrim.esm] name='It was a mistake. Can we start over?' quest=07431B:Skyrim.esm<RelationshipMarriageBreakUp> branch=07431E:Skyrim.esm<RelationshipMarriageBreakUpBlocking> priority=50 topicFlags=0 category=Topic subtype=Custom subtypeName=CUST infosHere=6
- HDR[kinggathcreations_kallax.esm] name='' quest=Null branch=Null priority=0 topicFlags=0 category=Topic subtype=Custom subtypeName=     infosHere=1

- INFO 074316, 0CD86A, 0CD86B, 0CD86C, 0CD86D, 0CD86E (6): flags=Goodbye resetHours=0
  - resp#1 [Sad/100] "All right, just because it's you, we'll try again." script='jilted lover'
  - cond: GetIsAliasRef(ReferenceAliasIndex=0) EqualTo 1
  - script: TIF__00074316 props=[]
  - fragment source (TIF__00074316):
    ```papyrus
    Scriptname <SCRIPT> Extends TopicInfo Hidden
    Function Fragment_0(ObjectReference akSpeakerRef)
    Actor akSpeaker = akSpeakerRef as Actor
    GetOwningQuest().SetStage(100)
    EndFunction
    ```
- INFO 008E95[kinggathcreations_kallax.esm] (1): flags=Goodbye resetHours=0
  - SharedInfo: 009229:kinggathcreations_kallax.esm<kgcKalx_INFO_Marriage_Kallax_RejectionTryAgain>
  - cond: GetIsAliasRef(ReferenceAliasIndex=0) EqualTo 1
  - script: kgkx_TIF__0A008E95 props=[]
  - fragment: file=kgkx_TIF__0A008E95 begin=. end=kgkx_TIF__0A008E95.Fragment_0 (no source available)

#### 074315 => 074315:Skyrim.esm <RelationshipMarriageBreakUpBlockingTopic> DialogTopicBinary chain=Skyrim.esm>kinggathcreations_kallax.esm
- HDR[Skyrim.esm] name='' quest=07431B:Skyrim.esm<RelationshipMarriageBreakUp> branch=07431E:Skyrim.esm<RelationshipMarriageBreakUpBlocking> priority=50 topicFlags=0 category=Topic subtype=Custom subtypeName=CUST infosHere=7
- HDR[kinggathcreations_kallax.esm] name='' quest=Null branch=Null priority=0 topicFlags=0 category=Topic subtype=Custom subtypeName=     infosHere=1

- INFO 074318, 0CD85B, 0CD85C, 0CD85D, 0CD85E, 0CD85F, 0CD860, 008E88[kinggathcreations_kallax.esm] (8): flags=0 resetHours=0
  - resp#1 [Sad/100] "I can't believe you're speaking to me, after what you've done. You broke my heart." script='jilted lover'
  - cond: GetStage(Quest=07431B:Skyrim.esm<RelationshipMarriageBreakUp>) EqualTo 0
  - cond: GetIsAliasRef(ReferenceAliasIndex=0) EqualTo 1
  - linkTo: 074314:Skyrim.esm<RelationshipMarriageBreakUpReconcile>
  - linkTo: 074313:Skyrim.esm<RelationshipMarriageBreakUpHurtful>


## P1-2 Alias fill conditions

#### 074793 => 074793:Skyrim.esm <RelationshipMarriage> Quest chain=Skyrim.esm
- QUEST flags=25 priority=50 event= type=Misc name='The Bonds of Matrimony'
- ALIAS 0 LoveInterest: Type=Reference | Flags=Optional, StoresText, UsesStoredText | Factions=[07431A:Skyrim.esm<MarriageCourtingFaction>] | VoiceTypes=047A00:Skyrim.esm<VoicesMarriageAll>
- qscript QF_RelationshipMarriageCourti_00074793
- qscript RelationshipMarriageQuestScript
- stagefrag stage=20 QF_RelationshipMarriageCourti_00074793.Fragment_28
- stagefrag stage=5 QF_RelationshipMarriageCourti_00074793.Fragment_24
- stagefrag stage=250 QF_RelationshipMarriageCourti_00074793.Fragment_34
- stagefrag stage=10 QF_RelationshipMarriageCourti_00074793.Fragment_29
- stagefrag stage=100 QF_RelationshipMarriageCourti_00074793.Fragment_33
- stagefrag stage=15 QF_RelationshipMarriageCourti_00074793.Fragment_31
- stagefrag stage=30 QF_RelationshipMarriageCourti_00074793.Fragment_32
- STAGE 0 flags=0 entries= cond=0
- STAGE 5 flags=0 entries= cond=0
- STAGE 10 flags=0 entries= cond=0
- STAGE 15 flags=0 entries= cond=0
- STAGE 20 flags=0 entries= cond=0
- STAGE 30 flags=0 entries= cond=0
- STAGE 100 flags=0 entries= cond=0
- STAGE 250 flags=0 entries= cond=0
- OBJ 10 'Speak to Maramal about arranging your wedding'
- OBJ 20 'Attend your wedding ceremony'
- BRANCH 026BBC:Skyrim.esm<RelationshipMarriageTempleArrangement> in Skyrim.esm flags=TopLevel category=Player startingTopic=026AE7:Skyrim.esm<RelationshipMarriageTempleArrangementTopic>
- BRANCH 026BAB:Skyrim.esm<RelationshipMarriageIntroSymbolofMara> in Skyrim.esm flags=TopLevel category=Player startingTopic=026B2F:Skyrim.esm<RelationshipMarriageIntroSymbolofMaraTopic>
- BRANCH 075CC3:Skyrim.esm<RelationshipMarriageMaramalWeddingRestartBranch> in Skyrim.esm flags=TopLevel category=Player startingTopic=075C9F:Skyrim.esm<RelationshipMarriageMaramalWeddingRestartBranchTopic>
- BRANCH 074DEC:Skyrim.esm<RelationshipMarriageIntroDialogueCourtingIntro> in Skyrim.esm flags=TopLevel category=Player startingTopic=074DDB:Skyrim.esm<RelationshipMarriageIntroDialogueCourtingIntroTopic>
- BRANCH 074DEA:Skyrim.esm<RelationshipMarriageIntroDialogueMaramalWedding> in Skyrim.esm flags=TopLevel category=Player startingTopic=074DDF:Skyrim.esm<RelationshipMarriageIntroDialogueMaramalWeddingTopic>
- BRANCH 074DE9:Skyrim.esm<RelationshipMarriageIntroDialogueMaramal> in Skyrim.esm flags=TopLevel category=Player startingTopic=074DE0:Skyrim.esm<RelationshipMarriageIntroDialogueMaramalTopic>
- other aliases: 0 LoveInterest, 2 TemplePriest, 6 TempleofMara, 7 TempleCenter

#### 07404E => 07404E:Skyrim.esm <RelationshipMarriageWedding> Quest chain=Skyrim.esm
- QUEST flags=4096 priority=90 event=SCPT type=Misc name='Wedding Ceremony Scene'
- eventCond: GetEventData(Member=Keyword, Record=075CC0:Skyrim.esm<RelationshipMarriageWeddingKeyword>) EqualTo 1
- ALIAS 0 LoveInterest: Type=Reference | Flags=ReservesLocationOrReference, AllowReserved, Protected | FindMatchingRefFromEvent=FindMatchingRefFromEvent | Conditions=[GetInFaction(Faction=019809:Skyrim.esm<PotentialMarriageFaction>) EqualTo 1] | PackageData=[047A18:Skyrim.esm<MarriageCeremonyLoverTravelPackage>]
- qscript RelationshipMarriageWeddingScript
- qscript QF_RelationshipMarriageWeddin_0007404E
- stagefrag stage=0 QF_RelationshipMarriageWeddin_0007404E.Fragment_5
- stagefrag stage=100 QF_RelationshipMarriageWeddin_0007404E.Fragment_3
- stagefrag stage=500 QF_RelationshipMarriageWeddin_0007404E.Fragment_15
- stagefrag stage=20 QF_RelationshipMarriageWeddin_0007404E.Fragment_2
- stagefrag stage=200 QF_RelationshipMarriageWeddin_0007404E.Fragment_1
- stagefrag stage=30 QF_RelationshipMarriageWeddin_0007404E.Fragment_6
- stagefrag stage=10 QF_RelationshipMarriageWeddin_0007404E.Fragment_0
- stagefrag stage=1000 QF_RelationshipMarriageWeddin_0007404E.Fragment_17
- stagefrag stage=150 QF_RelationshipMarriageWeddin_0007404E.Fragment_8
- STAGE 0 flags=StartUpStage entries= cond=0
- STAGE 10 flags=0 entries= cond=0
- STAGE 20 flags=0 entries= cond=0
- STAGE 30 flags=0 entries= cond=0
- STAGE 100 flags=0 entries= cond=0
- STAGE 150 flags=0 entries= cond=0
- STAGE 200 flags=0 entries= cond=0
- STAGE 500 flags=0 entries= cond=0
- STAGE 1000 flags=0 entries= cond=0
- BRANCH 075CC7:Skyrim.esm<RelationshipMarriageWeddingSceneVowsNO> in Skyrim.esm flags=0 category=Player startingTopic=075C9C:Skyrim.esm<RelationshipMarriageWeddingSceneVowsNOTopic>
- BRANCH 075CC6:Skyrim.esm<RelationshipMarriageWeddingSceneVowsYES> in Skyrim.esm flags=0 category=Player startingTopic=075C9D:Skyrim.esm<RelationshipMarriageWeddingSceneVowsYESTopic>
- BRANCH 075CC5:Skyrim.esm<RelationshipMarriageWeddingScenePlayerVows> in Skyrim.esm flags=Blocking category=Player startingTopic=075C9E:Skyrim.esm<RelationshipMarriageWeddingScenePlayerVowsTopic>
- BRANCH 075CBF:Skyrim.esm<RelationshipMarriageWeddingSceneBlocking> in Skyrim.esm flags=Blocking category=Player startingTopic=075CA1:Skyrim.esm<RelationshipMarriageWeddingSceneBlockingTopic>
- other aliases: 0 LoveInterest, 1 TemplePriest, 2 PlayerWitness01, 4 PlayerWitness02, 5 PlayerWitness03, 6 LoverWitness01, 7 LoverWitness02, 8 LoverWitness03, 9 TempleofMara, 10 TempleCenterMarker, 12 Dinya, 13 Briehl, 14 Player, 15 Altar

#### 021382 => 021382:Skyrim.esm <RelationshipMarriageFIN> Quest chain=Skyrim.esm>HearthFires.esm
- QUEST flags=0 priority=45 event=SCPT type=Misc name=''
- eventCond: GetEventData(Member=Keyword, Record=021383:Skyrim.esm<RelationshipMarriageFINKeyword>) EqualTo 1
- ALIAS 0 LoveInterest: Type=Reference | Flags=AllowReserved, Protected | FindMatchingRefFromEvent=FindMatchingRefFromEvent | Conditions=[GetInFaction(Faction=019809:Skyrim.esm<PotentialMarriageFaction>) EqualTo 1] | Factions=[0C6472:Skyrim.esm<PlayerMarriedFaction>; 0F2073:Skyrim.esm<PlayerBedOwnership>] | PackageData=[07D3A8:Skyrim.esm<MarriageLoveInterestPostWeddingForcegreet>]
- qscript RelationshipMarriageSpouseHouseScript
- qscript QF_RelationshipMarriageFIN_00021382
- stagefrag stage=0 QF_RelationshipMarriageFIN_00021382.Fragment_4
- stagefrag stage=200 QF_RelationshipMarriageFIN_00021382.Fragment_2
- stagefrag stage=5 QF_RelationshipMarriageFIN_00021382.Fragment_5
- stagefrag stage=10 QF_RelationshipMarriageFIN_00021382.Fragment_0
- stagefrag stage=25 QF_RelationshipMarriageFIN_00021382.Fragment_3
- stagefrag stage=20 QF_RelationshipMarriageFIN_00021382.Fragment_1
- STAGE 0 flags=StartUpStage entries= cond=0
- STAGE 5 flags=0 entries= cond=0
- STAGE 10 flags=0 entries= cond=0
- STAGE 20 flags=0 entries= cond=0
- STAGE 25 flags=0 entries= cond=0
- STAGE 200 flags=0 entries= cond=0
- OBJ 10 ''
- BRANCH 0D065A:Skyrim.esm<RelationshipMarriageFINStore> in Skyrim.esm flags=TopLevel category=Player startingTopic=0D0651:Skyrim.esm<RelationshipMarriageFINStoreTopic>
- BRANCH 0C646F:Skyrim.esm<RelationshipMarriageFINCooking> in Skyrim.esm flags=TopLevel category=Player startingTopic=0C6446:Skyrim.esm<RelationshipMarriageFINCookingTopic>
- BRANCH 0C57FF:Skyrim.esm<RelationshipMarriageFINHouseChoice> in Skyrim.esm flags=TopLevel category=Player startingTopic=0C57EE:Skyrim.esm<RelationshipMarriageFINHouseChoiceTopic>
- BRANCH 02E436:Skyrim.esm<RelationshipMarriageCeremonyPostLoveInterestBlocking> in Skyrim.esm flags=Blocking category=Player startingTopic=02E118:Skyrim.esm<RelationshipMarriagePostWeddingLoveInterestBlockingTopic>
- BRANCH 003F71:HearthFires.esm<RelationshipMarriageCeremonyPostLoveInterestBlockingWithAdoption> in HearthFires.esm flags=Blocking category=Player startingTopic=003D71:HearthFires.esm<RelationshipMarriageCeremonyPostLoveInterestBlo
- other aliases: 0 LoveInterest, 1 house, 3 Door, 11 Bed, 12 HouseCenter, 4 WhiterunHouse, 17 CCHouse01, 18 CCHouse02, 19 CCHouse03, 20 CCHouse04, 21 CCHouse05, 22 CCHouse06, 23 CCHouse07, 24 CCHouse08, 25 CCHouse09, 26 CCHouse10, 27 CCHouse11, 28 CCHouse12, 29 CCHouse13, 30 CCHouse14, 31 CCHouse15, 32 CCHouse16, 33 CCHouse17, 34 CCHouse18, 35 CCHouse19, 36 CCHouse20, 5 MarkarthHouse, 6 WindhelmHouse, 7 SolitudeHouse, 8 RiftenHouse, 14 FalkreathHouse, 16 HjaalmarchHouse, 15 PaleHouse, 9 SpouseHouse, 10 CurrentMarriageHouse, 13 Player

- Courting `074793`: alias 0 is Optional with no fill type, no conditions and no forced reference, so it is filled only by `ForceRefTo`.
  The vanilla "yes" INFOs (`TIF__00074DE3`, `TIF__000CDA0A`, `0B`, `0C`) run `akspeaker.AddtoFaction(MarriageAskedFaction); LoveInterest.ForceRefTo(akspeaker); GetOwningQuest().SetStage(20)`.
  The alias adds the filled actor to `MarriageCourtingFaction`. Courting stage 30 (`Fragment_32`, booked at Maramal) sends the wedding story event
  with `akref1 = Alias_LoveInterest.GetActorReference()`.
- Wedding `07404E`: alias 0 `FindMatchingRefFromEvent` (event `SCPT`, from the story-event keyword `RelationshipMarriageWeddingKeyword` `075CC0`),
  condition `GetInFaction(PotentialMarriageFaction `019809`) == 1`. Wedding stage 100 (`Fragment_3`) sends the FIN story event
  (`RelationshipMarriageFIN.SendStoryEvent(akref1 = Alias_LoveInterest.GetActorRef())`) and removes `RelationshipCourtingFaction`
  and `PotentialHireling`, **not** `PotentialMarriageFaction`.
- FIN `021382`: alias 0 `FindMatchingRefFromEvent` (event `SCPT`, keyword `RelationshipMarriageFINKeyword` `021383`), the same single condition,
  factions `PlayerMarriedFaction` and `PlayerBedOwnership`, package `MarriageLoveInterestPostWeddingForcegreet` `07D3A8`.
- No rank condition anywhere: membership (`GetInFaction == 1`, rank 0 or higher) of `PotentialMarriageFaction` at the moment of each story event is enough.
  A faction added by script satisfies it. Nothing between the courting yes-line and the FIN start removes the faction.


## P1-3 Kallax "How are the kids?" and the HearthFires original

#### @kgcKalx_DIAL_RelationshipAdoption_AskSpouseReKids => 00A021:kinggathcreations_kallax.esm <kgcKalx_DIAL_RelationshipAdoption_AskSpouseReKids> DialogTopicBinary chain=kinggathcreations_kallax.esm
- HDR[kinggathcreations_kallax.esm] name='' quest=0042B4:HearthFires.esm<BYOHRelationshipAdoption> branch=00A022:kinggathcreations_kallax.esm<kgcKalx_Branch_RelationshipAdoption_AskSpouseReKids> priority=30 topicFlags=0 category=Topic subtype=Custom subtypeName=CUST infosHere=2

- INFO 0091B6[kinggathcreations_kallax.esm] (1): flags=0 resetHours=0
  - prompt: How's <Alias.ShortName=Child1> doing?
  - SharedInfo: 0091E2:kinggathcreations_kallax.esm<kgcKalx_INFO_Marriage_Kallax_TheyreDoingSplendidly>
  - cond: GetInCurrentLocAlias(LocationAliasIndex=24) EqualTo 1
  - cond: GetIsAliasRef(ReferenceAliasIndex=1) EqualTo 1
  - cond: GetVMQuestVariable(Quest=0042B4:HearthFires.esm<BYOHRelationshipAdoption>, VariableName=::numChildrenAdopted_var) EqualTo 1
  - voice cond (example): GetIsVoiceType(VoiceTypeOrList=000397:kinggathcreations_kallax.esm<kgcKalx_VTYP_Kallax>) EqualTo 1
- INFO 0091B7[kinggathcreations_kallax.esm] (1): flags=0 resetHours=0
  - prompt: How are the kids?
  - SharedInfo: 0091E2:kinggathcreations_kallax.esm<kgcKalx_INFO_Marriage_Kallax_TheyreDoingSplendidly>
  - cond: GetInCurrentLocAlias(LocationAliasIndex=24) EqualTo 1
  - cond: GetIsAliasRef(ReferenceAliasIndex=1) EqualTo 1
  - cond: GetVMQuestVariable(Quest=0042B4:HearthFires.esm<BYOHRelationshipAdoption>, VariableName=::numChildrenAdopted_var) GreaterThan 1
  - voice cond (example): GetIsVoiceType(VoiceTypeOrList=000397:kinggathcreations_kallax.esm<kgcKalx_VTYP_Kallax>) EqualTo 1

#### 008772 => 008772:HearthFires.esm <RelationshipAdoption_AskKidsTopic> DialogTopicBinary chain=HearthFires.esm
- HDR[HearthFires.esm] name='' quest=0042B4:HearthFires.esm<BYOHRelationshipAdoption> branch=008789:HearthFires.esm<RelationshipAdoption_AskSpouseReKids> priority=30 topicFlags=0 category=Topic subtype=Custom subtypeName=CUST infosHere=48

- INFO 008AF3[HearthFires.esm] (1): flags=0 resetHours=0
  - SharedInfo: 00891C:HearthFires.esm<RelationshipAdoption_HowreKids_ArrogantSolitude>
  - cond: GetInCurrentLocAlias(LocationAliasIndex=24) EqualTo 1
  - cond: GetIsAliasRef(ReferenceAliasIndex=1) EqualTo 1
  - cond: GetVMQuestVariable(Quest=0042B4:HearthFires.esm<BYOHRelationshipAdoption>, VariableName=::numChildrenAdopted_var) EqualTo 1
  - cond: GetVMQuestVariable(Quest=0042B4:HearthFires.esm<BYOHRelationshipAdoption>, VariableName=::currentHome_var) EqualTo 1
  - voice cond (example): OR GetIsVoiceType(VoiceTypeOrList=004D8B:HearthFires.esm<VoicesMarriageAdoptionArrogant>) EqualTo 1
  - voice cond (example): OR GetIsVoiceType(VoiceTypeOrList=017FDE:HearthFires.esm<VoicesMarriageAdoptionRough>) EqualTo 1
- INFO 008AF4[HearthFires.esm], 008AFA[HearthFires.esm], 008B00[HearthFires.esm], 008B06[HearthFires.esm] (4): flags=0 resetHours=0
  - SharedInfo: 00891D:HearthFires.esm<RelationshipAdoption_HowreKids_ArrogantWindhelm>
  - cond: GetVMQuestVariable(Quest=0042B4:HearthFires.esm<BYOHRelationshipAdoption>, VariableName=::currentHome_var) EqualTo 2
  - cond: GetInCurrentLocAlias(LocationAliasIndex=24) EqualTo 1
  - cond: GetIsAliasRef(ReferenceAliasIndex=1) EqualTo 1
  - cond: GetVMQuestVariable(Quest=0042B4:HearthFires.esm<BYOHRelationshipAdoption>, VariableName=::numChildrenAdopted_var) EqualTo 1
  - voice cond (example): OR GetIsVoiceType(VoiceTypeOrList=004D8B:HearthFires.esm<VoicesMarriageAdoptionArrogant>) EqualTo 1
  - voice cond (example): OR GetIsVoiceType(VoiceTypeOrList=017FDE:HearthFires.esm<VoicesMarriageAdoptionRough>) EqualTo 1
- INFO 008AF5[HearthFires.esm], 008AFB[HearthFires.esm], 008B01[HearthFires.esm], 008B07[HearthFires.esm] (4): flags=0 resetHours=0
  - SharedInfo: 00891E:HearthFires.esm<RelationshipAdoption_HowreKids_ArrogantMarkarth>
  - cond: GetVMQuestVariable(Quest=0042B4:HearthFires.esm<BYOHRelationshipAdoption>, VariableName=::currentHome_var) EqualTo 3
  - cond: GetInCurrentLocAlias(LocationAliasIndex=24) EqualTo 1
  - cond: GetIsAliasRef(ReferenceAliasIndex=1) EqualTo 1
  - cond: GetVMQuestVariable(Quest=0042B4:HearthFires.esm<BYOHRelationshipAdoption>, VariableName=::numChildrenAdopted_var) EqualTo 1
  - voice cond (example): OR GetIsVoiceType(VoiceTypeOrList=004D8B:HearthFires.esm<VoicesMarriageAdoptionArrogant>) EqualTo 1
  - voice cond (example): OR GetIsVoiceType(VoiceTypeOrList=017FDE:HearthFires.esm<VoicesMarriageAdoptionRough>) EqualTo 1
- INFO 008AF6[HearthFires.esm], 008AFC[HearthFires.esm], 008B02[HearthFires.esm], 008B08[HearthFires.esm] (4): flags=0 resetHours=0
  - SharedInfo: 00891F:HearthFires.esm<RelationshipAdoption_HowreKids_ArrogantRiften>
  - cond: GetVMQuestVariable(Quest=0042B4:HearthFires.esm<BYOHRelationshipAdoption>, VariableName=::currentHome_var) EqualTo 4
  - cond: GetInCurrentLocAlias(LocationAliasIndex=24) EqualTo 1
  - cond: GetIsAliasRef(ReferenceAliasIndex=1) EqualTo 1
  - cond: GetVMQuestVariable(Quest=0042B4:HearthFires.esm<BYOHRelationshipAdoption>, VariableName=::numChildrenAdopted_var) EqualTo 1
  - voice cond (example): OR GetIsVoiceType(VoiceTypeOrList=004D8B:HearthFires.esm<VoicesMarriageAdoptionArrogant>) EqualTo 1
  - voice cond (example): OR GetIsVoiceType(VoiceTypeOrList=017FDE:HearthFires.esm<VoicesMarriageAdoptionRough>) EqualTo 1
- INFO 008AF7[HearthFires.esm], 008AFD[HearthFires.esm], 008B03[HearthFires.esm], 008B04[HearthFires.esm], 008B09[HearthFires.esm] (5): flags=0 resetHours=0
  - SharedInfo: 008920:HearthFires.esm<RelationshipAdoption_HowreKids_ArrogantWhiterun>
  - cond: GetVMQuestVariable(Quest=0042B4:HearthFires.esm<BYOHRelationshipAdoption>, VariableName=::currentHome_var) EqualTo 5
  - cond: GetInCurrentLocAlias(LocationAliasIndex=24) EqualTo 1
  - cond: GetIsAliasRef(ReferenceAliasIndex=1) EqualTo 1
  - cond: GetVMQuestVariable(Quest=0042B4:HearthFires.esm<BYOHRelationshipAdoption>, VariableName=::numChildrenAdopted_var) EqualTo 1
  - voice cond (example): OR GetIsVoiceType(VoiceTypeOrList=004D8B:HearthFires.esm<VoicesMarriageAdoptionArrogant>) EqualTo 1
  - voice cond (example): OR GetIsVoiceType(VoiceTypeOrList=017FDE:HearthFires.esm<VoicesMarriageAdoptionRough>) EqualTo 1
- INFO 008AF8[HearthFires.esm], 008AFE[HearthFires.esm], 008B0A[HearthFires.esm] (3): flags=0 resetHours=0
  - SharedInfo: 008921:HearthFires.esm<RelationshipAdoption_HowreKids_ArrogantBYOH>
  - cond: GetVMQuestVariable(Quest=0042B4:HearthFires.esm<BYOHRelationshipAdoption>, VariableName=::currentHome_var) GreaterThan 5
  - cond: GetInCurrentLocAlias(LocationAliasIndex=24) EqualTo 1
  - cond: GetIsAliasRef(ReferenceAliasIndex=1) EqualTo 1
  - cond: GetVMQuestVariable(Quest=0042B4:HearthFires.esm<BYOHRelationshipAdoption>, VariableName=::numChildrenAdopted_var) EqualTo 1
  - voice cond (example): OR GetIsVoiceType(VoiceTypeOrList=004D8B:HearthFires.esm<VoicesMarriageAdoptionArrogant>) EqualTo 1
  - voice cond (example): OR GetIsVoiceType(VoiceTypeOrList=017FDE:HearthFires.esm<VoicesMarriageAdoptionRough>) EqualTo 1
- INFO 008AF9[HearthFires.esm], 008AFF[HearthFires.esm], 008B05[HearthFires.esm] (3): flags=0 resetHours=0
  - SharedInfo: 008922:HearthFires.esm<RelationshipAdoption_HowreKids_NeutralSolitude>
  - cond: GetVMQuestVariable(Quest=0042B4:HearthFires.esm<BYOHRelationshipAdoption>, VariableName=::currentHome_var) EqualTo 1
  - cond: GetInCurrentLocAlias(LocationAliasIndex=24) EqualTo 1
  - cond: GetIsAliasRef(ReferenceAliasIndex=1) EqualTo 1
  - cond: GetVMQuestVariable(Quest=0042B4:HearthFires.esm<BYOHRelationshipAdoption>, VariableName=::numChildrenAdopted_var) EqualTo 1
  - voice cond (example): GetIsVoiceType(VoiceTypeOrList=004D8C:HearthFires.esm<VoicesMarriageAdoptionNeutral>) EqualTo 1
- INFO 008B0B[HearthFires.esm] (1): flags=0 resetHours=0
  - SharedInfo: 00891C:HearthFires.esm<RelationshipAdoption_HowreKids_ArrogantSolitude>
  - cond: GetInCurrentLocAlias(LocationAliasIndex=24) EqualTo 1
  - cond: GetIsAliasRef(ReferenceAliasIndex=1) EqualTo 1
  - cond: GetVMQuestVariable(Quest=0042B4:HearthFires.esm<BYOHRelationshipAdoption>, VariableName=::numChildrenAdopted_var) EqualTo 2
  - cond: GetVMQuestVariable(Quest=0042B4:HearthFires.esm<BYOHRelationshipAdoption>, VariableName=::currentHome_var) EqualTo 1
  - voice cond (example): OR GetIsVoiceType(VoiceTypeOrList=004D8B:HearthFires.esm<VoicesMarriageAdoptionArrogant>) EqualTo 1
  - voice cond (example): OR GetIsVoiceType(VoiceTypeOrList=017FDE:HearthFires.esm<VoicesMarriageAdoptionRough>) EqualTo 1
- INFO 008B0C[HearthFires.esm], 008B12[HearthFires.esm], 008B18[HearthFires.esm], 008B1E[HearthFires.esm] (4): flags=0 resetHours=0
  - SharedInfo: 00891D:HearthFires.esm<RelationshipAdoption_HowreKids_ArrogantWindhelm>
  - cond: GetVMQuestVariable(Quest=0042B4:HearthFires.esm<BYOHRelationshipAdoption>, VariableName=::currentHome_var) EqualTo 2
  - cond: GetInCurrentLocAlias(LocationAliasIndex=24) EqualTo 1
  - cond: GetIsAliasRef(ReferenceAliasIndex=1) EqualTo 1
  - cond: GetVMQuestVariable(Quest=0042B4:HearthFires.esm<BYOHRelationshipAdoption>, VariableName=::numChildrenAdopted_var) EqualTo 2
  - voice cond (example): OR GetIsVoiceType(VoiceTypeOrList=004D8B:HearthFires.esm<VoicesMarriageAdoptionArrogant>) EqualTo 1
  - voice cond (example): OR GetIsVoiceType(VoiceTypeOrList=017FDE:HearthFires.esm<VoicesMarriageAdoptionRough>) EqualTo 1
- INFO 008B0D[HearthFires.esm], 008B13[HearthFires.esm], 008B19[HearthFires.esm], 008B1F[HearthFires.esm] (4): flags=0 resetHours=0
  - SharedInfo: 00891E:HearthFires.esm<RelationshipAdoption_HowreKids_ArrogantMarkarth>
  - cond: GetVMQuestVariable(Quest=0042B4:HearthFires.esm<BYOHRelationshipAdoption>, VariableName=::currentHome_var) EqualTo 3
  - cond: GetInCurrentLocAlias(LocationAliasIndex=24) EqualTo 1
  - cond: GetIsAliasRef(ReferenceAliasIndex=1) EqualTo 1
  - cond: GetVMQuestVariable(Quest=0042B4:HearthFires.esm<BYOHRelationshipAdoption>, VariableName=::numChildrenAdopted_var) EqualTo 2
  - voice cond (example): OR GetIsVoiceType(VoiceTypeOrList=004D8B:HearthFires.esm<VoicesMarriageAdoptionArrogant>) EqualTo 1
  - voice cond (example): OR GetIsVoiceType(VoiceTypeOrList=017FDE:HearthFires.esm<VoicesMarriageAdoptionRough>) EqualTo 1
- INFO 008B0E[HearthFires.esm], 008B14[HearthFires.esm], 008B1A[HearthFires.esm], 008B20[HearthFires.esm] (4): flags=0 resetHours=0
  - SharedInfo: 00891F:HearthFires.esm<RelationshipAdoption_HowreKids_ArrogantRiften>
  - cond: GetVMQuestVariable(Quest=0042B4:HearthFires.esm<BYOHRelationshipAdoption>, VariableName=::currentHome_var) EqualTo 4
  - cond: GetInCurrentLocAlias(LocationAliasIndex=24) EqualTo 1
  - cond: GetIsAliasRef(ReferenceAliasIndex=1) EqualTo 1
  - cond: GetVMQuestVariable(Quest=0042B4:HearthFires.esm<BYOHRelationshipAdoption>, VariableName=::numChildrenAdopted_var) EqualTo 2
  - voice cond (example): OR GetIsVoiceType(VoiceTypeOrList=004D8B:HearthFires.esm<VoicesMarriageAdoptionArrogant>) EqualTo 1
  - voice cond (example): OR GetIsVoiceType(VoiceTypeOrList=017FDE:HearthFires.esm<VoicesMarriageAdoptionRough>) EqualTo 1
- INFO 008B0F[HearthFires.esm], 008B15[HearthFires.esm], 008B1B[HearthFires.esm], 008B1C[HearthFires.esm], 008B21[HearthFires.esm] (5): flags=0 resetHours=0
  - SharedInfo: 008920:HearthFires.esm<RelationshipAdoption_HowreKids_ArrogantWhiterun>
  - cond: GetVMQuestVariable(Quest=0042B4:HearthFires.esm<BYOHRelationshipAdoption>, VariableName=::currentHome_var) EqualTo 5
  - cond: GetInCurrentLocAlias(LocationAliasIndex=24) EqualTo 1
  - cond: GetIsAliasRef(ReferenceAliasIndex=1) EqualTo 1
  - cond: GetVMQuestVariable(Quest=0042B4:HearthFires.esm<BYOHRelationshipAdoption>, VariableName=::numChildrenAdopted_var) EqualTo 2
  - voice cond (example): OR GetIsVoiceType(VoiceTypeOrList=004D8B:HearthFires.esm<VoicesMarriageAdoptionArrogant>) EqualTo 1
  - voice cond (example): OR GetIsVoiceType(VoiceTypeOrList=017FDE:HearthFires.esm<VoicesMarriageAdoptionRough>) EqualTo 1
- INFO 008B10[HearthFires.esm], 008B16[HearthFires.esm], 008B22[HearthFires.esm] (3): flags=0 resetHours=0
  - SharedInfo: 008921:HearthFires.esm<RelationshipAdoption_HowreKids_ArrogantBYOH>
  - cond: GetVMQuestVariable(Quest=0042B4:HearthFires.esm<BYOHRelationshipAdoption>, VariableName=::currentHome_var) GreaterThan 5
  - cond: GetInCurrentLocAlias(LocationAliasIndex=24) EqualTo 1
  - cond: GetIsAliasRef(ReferenceAliasIndex=1) EqualTo 1
  - cond: GetVMQuestVariable(Quest=0042B4:HearthFires.esm<BYOHRelationshipAdoption>, VariableName=::numChildrenAdopted_var) EqualTo 2
  - voice cond (example): OR GetIsVoiceType(VoiceTypeOrList=004D8B:HearthFires.esm<VoicesMarriageAdoptionArrogant>) EqualTo 1
  - voice cond (example): OR GetIsVoiceType(VoiceTypeOrList=017FDE:HearthFires.esm<VoicesMarriageAdoptionRough>) EqualTo 1
- INFO 008B11[HearthFires.esm], 008B17[HearthFires.esm], 008B1D[HearthFires.esm] (3): flags=0 resetHours=0
  - SharedInfo: 008922:HearthFires.esm<RelationshipAdoption_HowreKids_NeutralSolitude>
  - cond: GetVMQuestVariable(Quest=0042B4:HearthFires.esm<BYOHRelationshipAdoption>, VariableName=::currentHome_var) EqualTo 1
  - cond: GetInCurrentLocAlias(LocationAliasIndex=24) EqualTo 1
  - cond: GetIsAliasRef(ReferenceAliasIndex=1) EqualTo 1
  - cond: GetVMQuestVariable(Quest=0042B4:HearthFires.esm<BYOHRelationshipAdoption>, VariableName=::numChildrenAdopted_var) EqualTo 2
  - voice cond (example): GetIsVoiceType(VoiceTypeOrList=004D8C:HearthFires.esm<VoicesMarriageAdoptionNeutral>) EqualTo 1

#### @BYOHRelationshipAdoption => 0042B4:HearthFires.esm <BYOHRelationshipAdoption> Quest chain=HearthFires.esm
- QUEST flags=0 priority=50 event= type=Misc name=''
- ALIAS 1 Spouse: Type=Reference | Flags=Optional, StoresText | External=ExternalAliasReference | Factions=[0042B0:HearthFires.esm<BYOHRelationshipAdoptionFaction>] | PackageData=[004001:HearthFires.esm<BYOHAdoptionOR_MovedToggle>] | VoiceTypes=004D8A:HearthFires.esm<VoicesMarriageAdoptionAll>
- ALIAS 24 CurrentHomeHouse: Type=Location | Flags=Optional
- qscript BYOH_QF_BYOHRelationshipAdopt_010042B4
- qscript BYOHrelationshipadoptionscript
- stagefrag stage=0 BYOH_QF_BYOHRelationshipAdopt_010042B4.Fragment_5
- stagefrag stage=10 BYOH_QF_BYOHRelationshipAdopt_010042B4.Fragment_1
- STAGE 0 flags=StartUpStage entries= cond=0
- STAGE 10 flags=0 entries= cond=0


- Kallax plugin: `kinggathcreations_kallax.esm` (in the game's `Data`, Creation Club). Topic `00A021` (`kgcKalx_DIAL_RelationshipAdoption_AskSpouseReKids`), quest
  `BYOHRelationshipAdoption` `HearthFires.esm:0042B4`, own branch `00A022` (`kgcKalx_Branch_RelationshipAdoption_AskSpouseReKids`, flags `TopLevel`, category `Player`,
  `StartingTopic = 00A021`), priority 30, topic flags 0, category Topic, code `CUST`. The HearthFires original `008772` (`RelationshipAdoption_AskKidsTopic`) sits in branch `008789`
  (`RelationshipAdoption_AskSpouseReKids`, `TopLevel`), priority 30, with 48 INFOs.
- Kallax's two INFOs (`0091B6`, `0091B7`) carry the prompt on the INFO (the topic name is empty), use **SharedInfo** (`ResponseData`) `0091E2` for the response, have no fragment and flags 0.
  Conditions: `GetInCurrentLocAlias(24)` (alias `CurrentHomeHouse`), `GetIsAliasRef(1)` (alias `Spouse`), `GetVMQuestVariable(BYOHRelationshipAdoption, ::numChildrenAdopted_var)` `== 1` or `> 1`, and the voice type.
- The vanilla INFOs add `GetVMQuestVariable(..., ::currentHome_var)` (`== 1`..`5`, `> 5`) and `numChildrenAdopted_var` (`== 1`, `== 2`); the home number picks the response (the spec's per-home table).
  The vanilla prompts are not readable (localized); the "How's <Alias.ShortName=Child1> doing?" / "How are the kids?" prompts are Kallax's.
- The adoption quest's `Spouse` alias (alias 1) is External to FIN `021382` alias 0 (flags Optional, StoresText, factions `BYOHRelationshipAdoptionFaction`, voice types `VoicesMarriageAdoptionAll` `004D8A`),
  and FIN fragment 4 also does `AdoptionSpouse.ForceRefTo(Alias_LoveInterest.GetActorRef())` when the adoption quest runs.


## P1-4 HearthFires house-choice topics and fragments

Topic records: `Skyrim.esm` owns `0C57DF`-`0C57EE` (and `0C57DE`); `HearthFires.esm` (and Dawnguard with an empty header-only override) overrides each topic header and
**replaces the INFOs** (chain `Skyrim.esm>HearthFires.esm`), so the HearthFires versions below win. `HearthFires.esm` also owns the topics for the three homesteads and the
20 Creation Club houses (EditorIDs below). `Update.esm` appears in no chain.

Not every spec number is a house topic: `0C57E4` (an `IDAT` topic) and `0C57E6` belong to the wedding quest and have no INFOs, and `0C57EC` is a Misc `IDAT` topic with 21 spoken INFOs
(spouse lines after a move), not a destination choice. The topics that exist:

| Choice | Wedding-day topic (after the ring) | Move-later destination topic |
| --- | --- | --- |
| Player's house (spouse's own) | `0C57DF` `RelationshipMarriageWeddingSpouseHouse` | `0C57E7` `RelationshipMarriageFINSpouseHouse` |
| Whiterun / Riften / Markarth / Windhelm / Solitude | `0C57E0` / `0C57E1` / `0C57E2` / `0C57E3` / `0C57E5` | `0C57E8` / `0C57E9` / `0C57EA` / `0C57EB` / `0C57ED` |
| Falkreath / Hjaalmarch / Pale (HearthFires homesteads) | `HearthFires.esm:003D6E` / `003D6F` / `003D70` | `HearthFires.esm:003D6B` / `003D6C` / `003D6D` |
| Creation Club houses 01-20 | `RelationshipMarriageWeddingCCHouseTopic01`-`20` = `HearthFires.esm:000C58`, `000C57`, `000C56`, `000C43`, `000C42`, `000C1D`, `000BD9`, `000BD8`, `000BCB`, `000BC4`, `000BC1`, `000B7D`, `000B7C`, `000B7B`, `000B7A`, `000B79`, `000B78`, `000B77`, `000B76`, `000B75` | `RelationshipMarriageFINCCHouseTopic01`-`20` = `HearthFires.esm:000B60`, `000B5F`, `000B56`, `000B53`, `000B52`, `000B50`, `000B4E`, `000B4C`, `000B4B`, `000A1A`, `000A16`, `000A15`, `000A0A`, `000A07`, `0009F9`, `0009F4`, `0009EF`, `0009EE`, `0009B9`, `0009AD` |
| "Move somewhere else" | - | `0C57EE` `RelationshipMarriageFINHouseChoiceTopic` (branch `0C57FF` `RelationshipMarriageFINHouseChoice`) |

The wedding-day topics are in branch `02E436` (`RelationshipMarriageCeremonyPostLoveInterestBlocking`), quest FIN, priority 50. The move-later topics are in branch `0C57FF`.
Fragment code is shared by name pattern: every house INFO calls `GetOwningQuest().SetStage(10)` and `(GetOwningQuest() as RelationshipMarriageSpouseHouseScript).MoveSpouse(akspeaker, <house alias>)`.
Only the player-house INFOs (`0C57DF`, `0C57E7`; e.g. `TIF__000CD52C`) also run `GetOwningQuest().SetStage(20)` after the move; the city, homestead and CC INFOs run `SetStage(10)` and `MoveSpouse` only. The alias property names (`SpouseHouse` alias 9, `WhiterunHouse` alias 4, `CCHouse01`...) are in the listings.


#### 0C57DF => 0C57DF:Skyrim.esm <RelationshipMarriageWeddingSpouseHouse> DialogTopicBinary chain=Skyrim.esm>Dawnguard.esm>HearthFires.esm>kinggathcreations_kallax.esm
- HDR[Skyrim.esm] name='Living with you would be perfect.' quest=021382:Skyrim.esm<RelationshipMarriageFIN> branch=02E436:Skyrim.esm<RelationshipMarriageCeremonyPostLoveInterestBlocking> priority=50 topicFlags=0 category=Topic subtype=Custom subtypeName=CUST infosHere=7
- HDR[Dawnguard.esm] name='' quest=021382:Skyrim.esm<RelationshipMarriageFIN> branch=02E436:Skyrim.esm<RelationshipMarriageCeremonyPostLoveInterestBlocking> priority=50 topicFlags=0 category=Topic subtype=Custom subtypeName=CUST infosHere=0
- HDR[HearthFires.esm] name='' quest=021382:Skyrim.esm<RelationshipMarriageFIN> branch=02E436:Skyrim.esm<RelationshipMarriageCeremonyPostLoveInterestBlocking> priority=50 topicFlags=0 category=Topic subtype=Custom subtypeName=CUST infosHere=7
- HDR[kinggathcreations_kallax.esm] name='' quest=Null branch=Null priority=0 topicFlags=0 category=Topic subtype=Custom subtypeName=     infosHere=1

- INFO 0C57F3[Skyrim.esm>HearthFires.esm], 0CD52C[Skyrim.esm>HearthFires.esm], 0CD530[Skyrim.esm>HearthFires.esm], 0CD53C[Skyrim.esm>HearthFires.esm], 0CD53D[Skyrim.esm>HearthFires.esm], 0CD565[Skyrim.esm>HearthFires.esm], 0CD566[Skyrim.esm>HearthFires.esm] (7): flags=Goodbye resetHours=0
  - SharedInfo: 0C57F8:Skyrim.esm<RelationshipMarriageWeddingSharedNeutral>
  - cond: GetInFaction(Faction=0042B0:HearthFires.esm<BYOHRelationshipAdoptionFaction>) on Reference[-1] 000014:Skyrim.esm EqualTo 0
  - cond: GetIsAliasRef(ReferenceAliasIndex=0) EqualTo 1
  - script: TIF__000C57F3 props=[SolitudeHouse=021382:Skyrim.esm<RelationshipMarriageFIN>#alias7, SpouseHouse=021382:Skyrim.esm<RelationshipMarriageFIN>#alias9]
  - fragment source (TIF__000C57F3):
    ```papyrus
    Scriptname <SCRIPT> Extends TopicInfo Hidden
    Function Fragment_0(ObjectReference akSpeakerRef)
    Actor akSpeaker = akSpeakerRef as Actor
    GetOwningQuest().SetStage(10)
    (GetOwningQuest() as RelationshipMarriageSpouseHouseScript).MoveSpouse(akspeaker, SpouseHouse)
    GetOwningQuest().SetStage(20)
    EndFunction
    ReferenceAlias Property SolitudeHouse  Auto
    ReferenceAlias Property SpouseHouse  Auto
    ```
- INFO 000318[kinggathcreations_kallax.esm] (1): flags=Goodbye resetHours=0
  - SharedInfo: 000356:kinggathcreations_kallax.esm<kgcKalx_INFO_Marriage_Kallax_MoveHouse>
  - cond: GetInFaction(Faction=0042B0:HearthFires.esm<BYOHRelationshipAdoptionFaction>) on Reference[-1] 000014:Skyrim.esm EqualTo 0
  - cond: GetIsAliasRef(ReferenceAliasIndex=0) EqualTo 1
  - script: kgkx_TIF__0A000318 props=[SpouseHouse=021382:Skyrim.esm<RelationshipMarriageFIN>#alias9, SolitudeHouse=021382:Skyrim.esm<RelationshipMarriageFIN>#alias7]
  - fragment: file=kgkx_TIF__0A000318 begin=. end=kgkx_TIF__0A000318.Fragment_0 (no source available)

#### 0C57E0 => 0C57E0:Skyrim.esm <RelationshipMarriageWeddingWhiterunHouse> DialogTopicBinary chain=Skyrim.esm>Dawnguard.esm>HearthFires.esm>kinggathcreations_kallax.esm
- HDR[Skyrim.esm] name='We could live in my house in Whiterun.' quest=021382:Skyrim.esm<RelationshipMarriageFIN> branch=02E436:Skyrim.esm<RelationshipMarriageCeremonyPostLoveInterestBlocking> priority=50 topicFlags=0 category=Topic subtype=Custom subtypeName=CUST infosHere=7
- HDR[Dawnguard.esm] name='' quest=021382:Skyrim.esm<RelationshipMarriageFIN> branch=02E436:Skyrim.esm<RelationshipMarriageCeremonyPostLoveInterestBlocking> priority=50 topicFlags=0 category=Topic subtype=Custom subtypeName=CUST infosHere=0
- HDR[HearthFires.esm] name='' quest=021382:Skyrim.esm<RelationshipMarriageFIN> branch=02E436:Skyrim.esm<RelationshipMarriageCeremonyPostLoveInterestBlocking> priority=50 topicFlags=0 category=Topic subtype=Custom subtypeName=CUST infosHere=7
- HDR[kinggathcreations_kallax.esm] name='' quest=Null branch=Null priority=0 topicFlags=0 category=Topic subtype=Custom subtypeName=     infosHere=1

- INFO 0C57F4[Skyrim.esm>HearthFires.esm] (1): flags=Goodbye resetHours=0
  - SharedInfo: 0C57F8:Skyrim.esm<RelationshipMarriageWeddingSharedNeutral>
  - cond: GetIsAliasRef(ReferenceAliasIndex=0) EqualTo 1
  - cond: GetVMQuestVariable(Quest=004291:HearthFires.esm<BYOHRelationshipAdoptable>, VariableName=::BYOHAdoption_PlayerOwns_BYOHHjaalmarch_var) GreaterThanOrEqualTo 1
  - cond: OR GetInFaction(Faction=0042B0:HearthFires.esm<BYOHRelationshipAdoptionFaction>) on Reference[-1] 000014:Skyrim.esm EqualTo 0
  - cond: OR GetVMQuestVariable(Quest=004291:HearthFires.esm<BYOHRelationshipAdoptable>, VariableName=::BYOHAdoption_HasChildBedroom_BYOHHjaalmarch_var) EqualTo 1
  - script: TIF__000C57F4 props=[HjaalmarchHouse=021382:Skyrim.esm<RelationshipMarriageFIN>#alias16]
  - fragment source (TIF__000C57F4):
    ```papyrus
    Scriptname <SCRIPT> Extends TopicInfo Hidden
    Function Fragment_0(ObjectReference akSpeakerRef)
    Actor akSpeaker = akSpeakerRef as Actor
    GetOwningQuest().SetStage(10)
    (GetOwningQuest() as RelationshipMarriageSpouseHouseScript).MoveSpouse(akspeaker, HjaalmarchHouse)
    EndFunction
    ReferenceAlias Property HjaalmarchHouse Auto
    ```
- INFO 0CD595[Skyrim.esm>HearthFires.esm], 0CD599[Skyrim.esm>HearthFires.esm], 0CD59A[Skyrim.esm>HearthFires.esm] (3): flags=Goodbye resetHours=0
  - SharedInfo: 0CCD40:Skyrim.esm<RelationshipMarriageWeddingSharedNord>
  - cond: GetIsAliasRef(ReferenceAliasIndex=0) EqualTo 1
  - cond: GetVMQuestVariable(Quest=004291:HearthFires.esm<BYOHRelationshipAdoptable>, VariableName=::BYOHAdoption_PlayerOwns_BYOHFalkreath_var) GreaterThanOrEqualTo 1
  - cond: OR GetInFaction(Faction=0042B0:HearthFires.esm<BYOHRelationshipAdoptionFaction>) on Reference[-1] 000014:Skyrim.esm EqualTo 0
  - cond: OR GetVMQuestVariable(Quest=004291:HearthFires.esm<BYOHRelationshipAdoptable>, VariableName=::BYOHAdoption_HasChildBedroom_BYOHFalkreath_var) EqualTo 1
  - script: TIF__000CD595 props=[FalkreathHouse=021382:Skyrim.esm<RelationshipMarriageFIN>#alias14]
  - fragment source (TIF__000CD595):
    ```papyrus
    Scriptname <SCRIPT> Extends TopicInfo Hidden
    Function Fragment_0(ObjectReference akSpeakerRef)
    Actor akSpeaker = akSpeakerRef as Actor
    GetOwningQuest().SetStage(10)
    (GetOwningQuest() as RelationshipMarriageSpouseHouseScript).MoveSpouse(akspeaker, FalkreathHouse)
    EndFunction
    ReferenceAlias Property FalkreathHouse Auto
    ```
- INFO 0CD59D[Skyrim.esm>HearthFires.esm], 0CD59E[Skyrim.esm>HearthFires.esm] (2): flags=Goodbye, ForceSubtitle resetHours=0
  - SharedInfo: 0CD591:Skyrim.esm<RelationshipMarriageWeddingSharedDrunk>
  - cond: GetIsAliasRef(ReferenceAliasIndex=0) EqualTo 1
  - cond: GetVMQuestVariable(Quest=004291:HearthFires.esm<BYOHRelationshipAdoptable>, VariableName=::BYOHAdoption_PlayerOwns_BYOHFalkreath_var) GreaterThanOrEqualTo 1
  - cond: OR GetInFaction(Faction=0042B0:HearthFires.esm<BYOHRelationshipAdoptionFaction>) on Reference[-1] 000014:Skyrim.esm EqualTo 0
  - cond: OR GetVMQuestVariable(Quest=004291:HearthFires.esm<BYOHRelationshipAdoptable>, VariableName=::BYOHAdoption_HasChildBedroom_BYOHFalkreath_var) EqualTo 1
  - script: TIF__000CD59D props=[FalkreathHouse=021382:Skyrim.esm<RelationshipMarriageFIN>#alias14]
  - fragment source (TIF__000CD59D):
    ```papyrus
    Scriptname <SCRIPT> Extends TopicInfo Hidden
    Function Fragment_0(ObjectReference akSpeakerRef)
    Actor akSpeaker = akSpeakerRef as Actor
    GetOwningQuest().SetStage(10)
    (GetOwningQuest() as RelationshipMarriageSpouseHouseScript).MoveSpouse(akspeaker, FalkreathHouse)
    EndFunction
    ReferenceAlias Property FalkreathHouse Auto
    ```
- INFO 0CD5A0[Skyrim.esm>HearthFires.esm] (1): flags=Goodbye, ForceSubtitle resetHours=0
  - SharedInfo: 0CD594:Skyrim.esm<RelationshipMarriageWeddingSharedRough>
  - cond: GetIsAliasRef(ReferenceAliasIndex=0) EqualTo 1
  - cond: GetVMQuestVariable(Quest=004291:HearthFires.esm<BYOHRelationshipAdoptable>, VariableName=::BYOHAdoption_PlayerOwns_BYOHHjaalmarch_var) GreaterThanOrEqualTo 1
  - cond: OR GetInFaction(Faction=0042B0:HearthFires.esm<BYOHRelationshipAdoptionFaction>) on Reference[-1] 000014:Skyrim.esm EqualTo 0
  - cond: OR GetVMQuestVariable(Quest=004291:HearthFires.esm<BYOHRelationshipAdoptable>, VariableName=::BYOHAdoption_HasChildBedroom_BYOHHjaalmarch_var) EqualTo 1
  - script: TIF__000CD5A0 props=[HjaalmarchHouse=021382:Skyrim.esm<RelationshipMarriageFIN>#alias16]
  - fragment source (TIF__000CD5A0):
    ```papyrus
    Scriptname <SCRIPT> Extends TopicInfo Hidden
    Function Fragment_0(ObjectReference akSpeakerRef)
    Actor akSpeaker = akSpeakerRef as Actor
    GetOwningQuest().SetStage(10)
    (GetOwningQuest() as RelationshipMarriageSpouseHouseScript).MoveSpouse(akspeaker, HjaalmarchHouse)
    EndFunction
    ReferenceAlias Property HjaalmarchHouse Auto
    ```
- INFO 003E51[HearthFires.esm], 003E52[HearthFires.esm], 003E53[HearthFires.esm], 003E54[HearthFires.esm] (4): flags=Goodbye resetHours=0
  - SharedInfo: 0C57F8:Skyrim.esm<RelationshipMarriageWeddingSharedNeutral>
  - cond: GetIsAliasRef(ReferenceAliasIndex=0) EqualTo 1
  - cond: GetVMQuestVariable(Quest=0A7B33:Skyrim.esm<HousePurchase>, VariableName=::WhiterunHouseVar_var) GreaterThanOrEqualTo 1
  - cond: OR GetVMQuestVariable(Quest=004291:HearthFires.esm<BYOHRelationshipAdoptable>, VariableName=::BYOHAdoption_HasChildBedroom_Whiterun_var) EqualTo 1
  - cond: OR GetInFaction(Faction=0042B0:HearthFires.esm<BYOHRelationshipAdoptionFaction>) on Reference[-1] 000014:Skyrim.esm EqualTo 0
  - script: BYOH_TIF__01003E51 props=[SolitudeHouse=021382:Skyrim.esm<RelationshipMarriageFIN>#alias7, WhiterunHouse=021382:Skyrim.esm<RelationshipMarriageFIN>#alias4]
  - fragment source (BYOH_TIF__01003E51):
    ```papyrus
    Scriptname <SCRIPT> Extends TopicInfo Hidden
    Function Fragment_0(ObjectReference akSpeakerRef)
    Actor akSpeaker = akSpeakerRef as Actor
    GetOwningQuest().SetStage(10)
    (GetOwningQuest() as RelationshipMarriageSpouseHouseScript).MoveSpouse(akspeaker, WhiterunHouse)
    EndFunction
    ReferenceAlias Property SolitudeHouse  Auto
    ReferenceAlias Property WhiterunHouse  Auto
    ```
- INFO 003E55[HearthFires.esm], 003E56[HearthFires.esm], 003E57[HearthFires.esm] (3): flags=Goodbye, ForceSubtitle resetHours=0
  - SharedInfo: 0CD591:Skyrim.esm<RelationshipMarriageWeddingSharedDrunk>
  - cond: GetIsAliasRef(ReferenceAliasIndex=0) EqualTo 1
  - cond: GetVMQuestVariable(Quest=0A7B33:Skyrim.esm<HousePurchase>, VariableName=::WhiterunHouseVar_var) GreaterThanOrEqualTo 1
  - cond: OR GetVMQuestVariable(Quest=004291:HearthFires.esm<BYOHRelationshipAdoptable>, VariableName=::BYOHAdoption_HasChildBedroom_Whiterun_var) EqualTo 1
  - cond: OR GetInFaction(Faction=0042B0:HearthFires.esm<BYOHRelationshipAdoptionFaction>) on Reference[-1] 000014:Skyrim.esm EqualTo 0
  - script: BYOH_TIF__01003E55 props=[SolitudeHouse=021382:Skyrim.esm<RelationshipMarriageFIN>#alias7, WhiterunHouse=021382:Skyrim.esm<RelationshipMarriageFIN>#alias4]
  - fragment source (BYOH_TIF__01003E55):
    ```papyrus
    Scriptname <SCRIPT> Extends TopicInfo Hidden
    Function Fragment_0(ObjectReference akSpeakerRef)
    Actor akSpeaker = akSpeakerRef as Actor
    GetOwningQuest().SetStage(10)
    (GetOwningQuest() as RelationshipMarriageSpouseHouseScript).MoveSpouse(akspeaker, WhiterunHouse)
    EndFunction
    ReferenceAlias Property SolitudeHouse  Auto
    ReferenceAlias Property WhiterunHouse  Auto
    ```
- INFO 000319[kinggathcreations_kallax.esm] (1): flags=Goodbye, ForceSubtitle resetHours=0
  - SharedInfo: 000356:kinggathcreations_kallax.esm<kgcKalx_INFO_Marriage_Kallax_MoveHouse>
  - cond: GetIsAliasRef(ReferenceAliasIndex=0) EqualTo 1
  - cond: GetVMQuestVariable(Quest=0A7B33:Skyrim.esm<HousePurchase>, VariableName=::WhiterunHouseVar_var) GreaterThanOrEqualTo 1
  - cond: OR GetVMQuestVariable(Quest=004291:HearthFires.esm<BYOHRelationshipAdoptable>, VariableName=::BYOHAdoption_HasChildBedroom_Whiterun_var) EqualTo 1
  - cond: OR GetInFaction(Faction=0042B0:HearthFires.esm<BYOHRelationshipAdoptionFaction>) on Reference[-1] 000014:Skyrim.esm EqualTo 0
  - script: kgkx_TIF__0A000319 props=[SolitudeHouse=021382:Skyrim.esm<RelationshipMarriageFIN>#alias7, WhiterunHouse=021382:Skyrim.esm<RelationshipMarriageFIN>#alias4]
  - fragment: file=kgkx_TIF__0A000319 begin=. end=kgkx_TIF__0A000319.Fragment_0 (no source available)

#### 0C57E1 => 0C57E1:Skyrim.esm <RelationshipMarriageWeddingRiftenHouse> DialogTopicBinary chain=Skyrim.esm>Dawnguard.esm>HearthFires.esm>kinggathcreations_kallax.esm
- HDR[Skyrim.esm] name='I have a house in Riften.' quest=021382:Skyrim.esm<RelationshipMarriageFIN> branch=02E436:Skyrim.esm<RelationshipMarriageCeremonyPostLoveInterestBlocking> priority=50 topicFlags=0 category=Topic subtype=Custom subtypeName=CUST infosHere=7
- HDR[Dawnguard.esm] name='' quest=021382:Skyrim.esm<RelationshipMarriageFIN> branch=02E436:Skyrim.esm<RelationshipMarriageCeremonyPostLoveInterestBlocking> priority=50 topicFlags=0 category=Topic subtype=Custom subtypeName=CUST infosHere=0
- HDR[HearthFires.esm] name='' quest=021382:Skyrim.esm<RelationshipMarriageFIN> branch=02E436:Skyrim.esm<RelationshipMarriageCeremonyPostLoveInterestBlocking> priority=50 topicFlags=0 category=Topic subtype=Custom subtypeName=CUST infosHere=7
- HDR[kinggathcreations_kallax.esm] name='' quest=Null branch=Null priority=0 topicFlags=0 category=Topic subtype=Custom subtypeName=     infosHere=1

- INFO 0C57FD[Skyrim.esm>HearthFires.esm], 0CD5AE[Skyrim.esm>HearthFires.esm], 0CD5AF[Skyrim.esm>HearthFires.esm], 0CD5B0[Skyrim.esm>HearthFires.esm], 0CD5B9[Skyrim.esm>HearthFires.esm], 0CD5C1[Skyrim.esm>HearthFires.esm], 0CD5FB[Skyrim.esm>HearthFires.esm] (7): flags=Goodbye resetHours=0
  - SharedInfo: 0C57F8:Skyrim.esm<RelationshipMarriageWeddingSharedNeutral>
  - cond: GetIsAliasRef(ReferenceAliasIndex=0) EqualTo 1
  - cond: GetVMQuestVariable(Quest=0A7B33:Skyrim.esm<HousePurchase>, VariableName=::RiftenHouseVar_var) GreaterThanOrEqualTo 1
  - cond: OR GetVMQuestVariable(Quest=004291:HearthFires.esm<BYOHRelationshipAdoptable>, VariableName=::BYOHAdoption_HasChildBedroom_Riften_var) EqualTo 1
  - cond: OR GetInFaction(Faction=0042B0:HearthFires.esm<BYOHRelationshipAdoptionFaction>) on Reference[-1] 000014:Skyrim.esm EqualTo 0
  - script: TIF__000C57FD props=[SolitudeHouse=021382:Skyrim.esm<RelationshipMarriageFIN>#alias7, RiftenHouse=021382:Skyrim.esm<RelationshipMarriageFIN>#alias8]
  - fragment source (TIF__000C57FD):
    ```papyrus
    Scriptname <SCRIPT> Extends TopicInfo Hidden
    Function Fragment_0(ObjectReference akSpeakerRef)
    Actor akSpeaker = akSpeakerRef as Actor
    GetOwningQuest().SetStage(10)
    (GetOwningQuest() as RelationshipMarriageSpouseHouseScript).MoveSpouse(akspeaker, RiftenHouse)
    EndFunction
    ReferenceAlias Property SolitudeHouse  Auto
    ReferenceAlias Property RiftenHouse  Auto
    ```
- INFO 00031A[kinggathcreations_kallax.esm] (1): flags=Goodbye resetHours=0
  - SharedInfo: 000356:kinggathcreations_kallax.esm<kgcKalx_INFO_Marriage_Kallax_MoveHouse>
  - cond: GetIsAliasRef(ReferenceAliasIndex=0) EqualTo 1
  - cond: GetVMQuestVariable(Quest=0A7B33:Skyrim.esm<HousePurchase>, VariableName=::RiftenHouseVar_var) GreaterThanOrEqualTo 1
  - cond: OR GetVMQuestVariable(Quest=004291:HearthFires.esm<BYOHRelationshipAdoptable>, VariableName=::BYOHAdoption_HasChildBedroom_Riften_var) EqualTo 1
  - cond: OR GetInFaction(Faction=0042B0:HearthFires.esm<BYOHRelationshipAdoptionFaction>) on Reference[-1] 000014:Skyrim.esm EqualTo 0
  - script: kgkx_TIF__0A00031A props=[SolitudeHouse=021382:Skyrim.esm<RelationshipMarriageFIN>#alias7, RiftenHouse=021382:Skyrim.esm<RelationshipMarriageFIN>#alias8]
  - fragment: file=kgkx_TIF__0A00031A begin=. end=kgkx_TIF__0A00031A.Fragment_0 (no source available)

#### 0C57E2 => 0C57E2:Skyrim.esm <RelationshipMarriageWeddingMarkarthHouse> DialogTopicBinary chain=Skyrim.esm>Dawnguard.esm>HearthFires.esm>kinggathcreations_kallax.esm
- HDR[Skyrim.esm] name='My house in Markarth would be perfect.' quest=021382:Skyrim.esm<RelationshipMarriageFIN> branch=02E436:Skyrim.esm<RelationshipMarriageCeremonyPostLoveInterestBlocking> priority=50 topicFlags=0 category=Topic subtype=Custom subtypeName=CUST infosHere=7
- HDR[Dawnguard.esm] name='' quest=021382:Skyrim.esm<RelationshipMarriageFIN> branch=02E436:Skyrim.esm<RelationshipMarriageCeremonyPostLoveInterestBlocking> priority=50 topicFlags=0 category=Topic subtype=Custom subtypeName=CUST infosHere=0
- HDR[HearthFires.esm] name='' quest=021382:Skyrim.esm<RelationshipMarriageFIN> branch=02E436:Skyrim.esm<RelationshipMarriageCeremonyPostLoveInterestBlocking> priority=50 topicFlags=0 category=Topic subtype=Custom subtypeName=CUST infosHere=7
- HDR[kinggathcreations_kallax.esm] name='' quest=Null branch=Null priority=0 topicFlags=0 category=Topic subtype=Custom subtypeName=     infosHere=1

- INFO 0C57F0[Skyrim.esm>HearthFires.esm], 0CD567[Skyrim.esm>HearthFires.esm], 0CD56B[Skyrim.esm>HearthFires.esm], 0CD56C[Skyrim.esm>HearthFires.esm], 0CD571[Skyrim.esm>HearthFires.esm], 0CD573[Skyrim.esm>HearthFires.esm], 0CD574[Skyrim.esm>HearthFires.esm] (7): flags=Goodbye resetHours=0
  - SharedInfo: 0C57F8:Skyrim.esm<RelationshipMarriageWeddingSharedNeutral>
  - cond: GetIsAliasRef(ReferenceAliasIndex=0) EqualTo 1
  - cond: GetVMQuestVariable(Quest=0A7B33:Skyrim.esm<HousePurchase>, VariableName=::MarkarthHouseVar_var) GreaterThanOrEqualTo 1
  - cond: OR GetVMQuestVariable(Quest=004291:HearthFires.esm<BYOHRelationshipAdoptable>, VariableName=::BYOHAdoption_HasChildBedroom_Markarth_var) EqualTo 1
  - cond: OR GetInFaction(Faction=0042B0:HearthFires.esm<BYOHRelationshipAdoptionFaction>) on Reference[-1] 000014:Skyrim.esm EqualTo 0
  - script: TIF__000C57F0 props=[SolitudeHouse=021382:Skyrim.esm<RelationshipMarriageFIN>#alias7, MarkarthHouse=021382:Skyrim.esm<RelationshipMarriageFIN>#alias5]
  - fragment source (TIF__000C57F0):
    ```papyrus
    Scriptname <SCRIPT> Extends TopicInfo Hidden
    Function Fragment_0(ObjectReference akSpeakerRef)
    Actor akSpeaker = akSpeakerRef as Actor
    GetOwningQuest().SetStage(10)
    (GetOwningQuest() as RelationshipMarriageSpouseHouseScript).MoveSpouse(akspeaker, MarkarthHouse)
    EndFunction
    ReferenceAlias Property SolitudeHouse  Auto
    ReferenceAlias Property MarkarthHouse  Auto
    ```
- INFO 00031B[kinggathcreations_kallax.esm] (1): flags=Goodbye resetHours=0
  - SharedInfo: 000356:kinggathcreations_kallax.esm<kgcKalx_INFO_Marriage_Kallax_MoveHouse>
  - cond: GetIsAliasRef(ReferenceAliasIndex=0) EqualTo 1
  - cond: GetVMQuestVariable(Quest=0A7B33:Skyrim.esm<HousePurchase>, VariableName=::MarkarthHouseVar_var) GreaterThanOrEqualTo 1
  - cond: OR GetVMQuestVariable(Quest=004291:HearthFires.esm<BYOHRelationshipAdoptable>, VariableName=::BYOHAdoption_HasChildBedroom_Markarth_var) EqualTo 1
  - cond: OR GetInFaction(Faction=0042B0:HearthFires.esm<BYOHRelationshipAdoptionFaction>) on Reference[-1] 000014:Skyrim.esm EqualTo 0
  - script: kgkx_TIF__0A00031B props=[SolitudeHouse=021382:Skyrim.esm<RelationshipMarriageFIN>#alias7, MarkarthHouse=021382:Skyrim.esm<RelationshipMarriageFIN>#alias5]
  - fragment: file=kgkx_TIF__0A00031B begin=. end=kgkx_TIF__0A00031B.Fragment_0 (no source available)

#### 0C57E3 => 0C57E3:Skyrim.esm <RelationshipMarriageWeddingHouseWindhelm> DialogTopicBinary chain=Skyrim.esm>Dawnguard.esm>HearthFires.esm>kinggathcreations_kallax.esm
- HDR[Skyrim.esm] name='How about my house in Windhelm?' quest=021382:Skyrim.esm<RelationshipMarriageFIN> branch=02E436:Skyrim.esm<RelationshipMarriageCeremonyPostLoveInterestBlocking> priority=50 topicFlags=0 category=Topic subtype=Custom subtypeName=CUST infosHere=7
- HDR[Dawnguard.esm] name='' quest=021382:Skyrim.esm<RelationshipMarriageFIN> branch=02E436:Skyrim.esm<RelationshipMarriageCeremonyPostLoveInterestBlocking> priority=50 topicFlags=0 category=Topic subtype=Custom subtypeName=CUST infosHere=0
- HDR[HearthFires.esm] name='' quest=021382:Skyrim.esm<RelationshipMarriageFIN> branch=02E436:Skyrim.esm<RelationshipMarriageCeremonyPostLoveInterestBlocking> priority=50 topicFlags=0 category=Topic subtype=Custom subtypeName=CUST infosHere=7
- HDR[kinggathcreations_kallax.esm] name='' quest=Null branch=Null priority=0 topicFlags=0 category=Topic subtype=Custom subtypeName=     infosHere=1

- INFO 0C57FA[Skyrim.esm>HearthFires.esm], 0CC9EB[Skyrim.esm>HearthFires.esm], 0CCB56[Skyrim.esm>HearthFires.esm], 0CD5FC[Skyrim.esm>HearthFires.esm], 0CD5FD[Skyrim.esm>HearthFires.esm], 0CD5FE[Skyrim.esm>HearthFires.esm], 0CD5FF[Skyrim.esm>HearthFires.esm] (7): flags=Goodbye resetHours=0
  - SharedInfo: 0C57F8:Skyrim.esm<RelationshipMarriageWeddingSharedNeutral>
  - cond: GetIsAliasRef(ReferenceAliasIndex=0) EqualTo 1
  - cond: GetVMQuestVariable(Quest=0A7B33:Skyrim.esm<HousePurchase>, VariableName=::WindhelmHouseVar_var) GreaterThanOrEqualTo 1
  - cond: OR GetVMQuestVariable(Quest=004291:HearthFires.esm<BYOHRelationshipAdoptable>, VariableName=::BYOHAdoption_HasChildBedroom_Windhelm_var) EqualTo 1
  - cond: OR GetInFaction(Faction=0042B0:HearthFires.esm<BYOHRelationshipAdoptionFaction>) on Reference[-1] 000014:Skyrim.esm EqualTo 0
  - script: TIF__000C57FA props=[WindhelmHouse=021382:Skyrim.esm<RelationshipMarriageFIN>#alias6, SolitudeHouse=021382:Skyrim.esm<RelationshipMarriageFIN>#alias7]
  - fragment source (TIF__000C57FA):
    ```papyrus
    Scriptname <SCRIPT> Extends TopicInfo Hidden
    Function Fragment_0(ObjectReference akSpeakerRef)
    Actor akSpeaker = akSpeakerRef as Actor
    GetOwningQuest().SetStage(10)
    (GetOwningQuest() as RelationshipMarriageSpouseHouseScript).MoveSpouse(akspeaker, WindhelmHouse)
    EndFunction
    ReferenceAlias Property SolitudeHouse  Auto
    ReferenceAlias Property WindhelmHouse  Auto
    ```
- INFO 00031C[kinggathcreations_kallax.esm] (1): flags=Goodbye resetHours=0
  - SharedInfo: 000356:kinggathcreations_kallax.esm<kgcKalx_INFO_Marriage_Kallax_MoveHouse>
  - cond: GetIsAliasRef(ReferenceAliasIndex=0) EqualTo 1
  - cond: GetVMQuestVariable(Quest=0A7B33:Skyrim.esm<HousePurchase>, VariableName=::WindhelmHouseVar_var) GreaterThanOrEqualTo 1
  - cond: OR GetVMQuestVariable(Quest=004291:HearthFires.esm<BYOHRelationshipAdoptable>, VariableName=::BYOHAdoption_HasChildBedroom_Windhelm_var) EqualTo 1
  - cond: OR GetInFaction(Faction=0042B0:HearthFires.esm<BYOHRelationshipAdoptionFaction>) on Reference[-1] 000014:Skyrim.esm EqualTo 0
  - script: kgkx_TIF__0A00031C props=[WindhelmHouse=021382:Skyrim.esm<RelationshipMarriageFIN>#alias6, SolitudeHouse=021382:Skyrim.esm<RelationshipMarriageFIN>#alias7]
  - fragment: file=kgkx_TIF__0A00031C begin=. end=kgkx_TIF__0A00031C.Fragment_0 (no source available)

#### 0C57E5 => 0C57E5:Skyrim.esm <RelationshipMarriageWeddingHouseSolitude> DialogTopicBinary chain=Skyrim.esm>Dawnguard.esm>HearthFires.esm>kinggathcreations_kallax.esm
- HDR[Skyrim.esm] name='Let's live in my house in Solitude.' quest=021382:Skyrim.esm<RelationshipMarriageFIN> branch=02E436:Skyrim.esm<RelationshipMarriageCeremonyPostLoveInterestBlocking> priority=50 topicFlags=0 category=Topic subtype=Custom subtypeName=CUST infosHere=7
- HDR[Dawnguard.esm] name='' quest=021382:Skyrim.esm<RelationshipMarriageFIN> branch=02E436:Skyrim.esm<RelationshipMarriageCeremonyPostLoveInterestBlocking> priority=50 topicFlags=0 category=Topic subtype=Custom subtypeName=CUST infosHere=0
- HDR[HearthFires.esm] name='' quest=021382:Skyrim.esm<RelationshipMarriageFIN> branch=02E436:Skyrim.esm<RelationshipMarriageCeremonyPostLoveInterestBlocking> priority=50 topicFlags=0 category=Topic subtype=Custom subtypeName=CUST infosHere=7
- HDR[kinggathcreations_kallax.esm] name='' quest=Null branch=Null priority=0 topicFlags=0 category=Topic subtype=Custom subtypeName=     infosHere=1

- INFO 0C57F5[Skyrim.esm>HearthFires.esm], 0CCD42[Skyrim.esm>HearthFires.esm], 0CCD43[Skyrim.esm>HearthFires.esm], 0CCD44[Skyrim.esm>HearthFires.esm], 0CCD45[Skyrim.esm>HearthFires.esm], 0CCD46[Skyrim.esm>HearthFires.esm], 0CCD47[Skyrim.esm>HearthFires.esm] (7): flags=Goodbye resetHours=0
  - SharedInfo: 0C57F8:Skyrim.esm<RelationshipMarriageWeddingSharedNeutral>
  - cond: GetIsAliasRef(ReferenceAliasIndex=0) EqualTo 1
  - cond: GetVMQuestVariable(Quest=0A7B33:Skyrim.esm<HousePurchase>, VariableName=::SolitudeHouseVar_var) GreaterThanOrEqualTo 1
  - cond: OR GetVMQuestVariable(Quest=004291:HearthFires.esm<BYOHRelationshipAdoptable>, VariableName=::BYOHAdoption_HasChildBedroom_Solitude_var) EqualTo 1
  - cond: OR GetInFaction(Faction=0042B0:HearthFires.esm<BYOHRelationshipAdoptionFaction>) on Reference[-1] 000014:Skyrim.esm EqualTo 0
  - script: TIF__000C57F5 props=[SolitudeHouse=021382:Skyrim.esm<RelationshipMarriageFIN>#alias7]
  - fragment source (TIF__000C57F5):
    ```papyrus
    Scriptname <SCRIPT> Extends TopicInfo Hidden
    Function Fragment_0(ObjectReference akSpeakerRef)
    Actor akSpeaker = akSpeakerRef as Actor
    GetOwningQuest().SetStage(10)
    (GetOwningQuest() as RelationshipMarriageSpouseHouseScript).MoveSpouse(akspeaker, SolitudeHouse)
    EndFunction
    ReferenceAlias Property SolitudeHouse  Auto
    ```
- INFO 00031D[kinggathcreations_kallax.esm] (1): flags=Goodbye resetHours=0
  - SharedInfo: 000356:kinggathcreations_kallax.esm<kgcKalx_INFO_Marriage_Kallax_MoveHouse>
  - cond: GetIsAliasRef(ReferenceAliasIndex=0) EqualTo 1
  - cond: GetVMQuestVariable(Quest=0A7B33:Skyrim.esm<HousePurchase>, VariableName=::SolitudeHouseVar_var) GreaterThanOrEqualTo 1
  - cond: OR GetVMQuestVariable(Quest=004291:HearthFires.esm<BYOHRelationshipAdoptable>, VariableName=::BYOHAdoption_HasChildBedroom_Solitude_var) EqualTo 1
  - cond: OR GetInFaction(Faction=0042B0:HearthFires.esm<BYOHRelationshipAdoptionFaction>) on Reference[-1] 000014:Skyrim.esm EqualTo 0
  - script: kgkx_TIF__0A00031D props=[SolitudeHouse=021382:Skyrim.esm<RelationshipMarriageFIN>#alias7]
  - fragment: file=kgkx_TIF__0A00031D begin=. end=kgkx_TIF__0A00031D.Fragment_0 (no source available)

#### 0C57E7 => 0C57E7:Skyrim.esm <RelationshipMarriageFINSpouseHouse> DialogTopicBinary chain=Skyrim.esm>Dawnguard.esm>HearthFires.esm>kinggathcreations_kallax.esm
- HDR[Skyrim.esm] name='Your old place would suit us just fine.' quest=021382:Skyrim.esm<RelationshipMarriageFIN> branch=0C57FF:Skyrim.esm<RelationshipMarriageFINHouseChoice> priority=50 topicFlags=0 category=Topic subtype=Custom subtypeName=CUST infosHere=7
- HDR[Dawnguard.esm] name='' quest=021382:Skyrim.esm<RelationshipMarriageFIN> branch=0C57FF:Skyrim.esm<RelationshipMarriageFINHouseChoice> priority=50 topicFlags=0 category=Topic subtype=Custom subtypeName=CUST infosHere=0
- HDR[HearthFires.esm] name='' quest=021382:Skyrim.esm<RelationshipMarriageFIN> branch=0C57FF:Skyrim.esm<RelationshipMarriageFINHouseChoice> priority=50 topicFlags=0 category=Topic subtype=Custom subtypeName=CUST infosHere=7
- HDR[kinggathcreations_kallax.esm] name='' quest=Null branch=Null priority=0 topicFlags=0 category=Topic subtype=Custom subtypeName=     infosHere=1

- INFO 0C57F9[Skyrim.esm>HearthFires.esm], 0CC882[Skyrim.esm>HearthFires.esm], 0CC883[Skyrim.esm>HearthFires.esm], 0CC884[Skyrim.esm>HearthFires.esm], 0CC885[Skyrim.esm>HearthFires.esm], 0CC886[Skyrim.esm>HearthFires.esm], 0CC887[Skyrim.esm>HearthFires.esm] (7): flags=0 resetHours=0
  - SharedInfo: 0C57F7:Skyrim.esm<RelationshipMarriageFINSharedNeutral>
  - cond: GetVMQuestVariable(Quest=021382:Skyrim.esm<RelationshipMarriageFIN>, VariableName=::SpouseCurrentHome_var) NotEqualTo -1
  - cond: GetInFaction(Faction=0042B0:HearthFires.esm<BYOHRelationshipAdoptionFaction>) on Reference[-1] 000014:Skyrim.esm EqualTo 0
  - cond: GetIsAliasRef(ReferenceAliasIndex=0) EqualTo 1
  - script: TIF__000C57F9 props=[SpouseHouse=021382:Skyrim.esm<RelationshipMarriageFIN>#alias9]
  - fragment source (TIF__000C57F9):
    ```papyrus
    Scriptname <SCRIPT> Extends TopicInfo Hidden
    Function Fragment_0(ObjectReference akSpeakerRef)
    Actor akSpeaker = akSpeakerRef as Actor
    (GetOwningQuest() as RelationshipMarriageSpouseHouseScript).MoveSpouse(akspeaker, SpouseHouse)
    GetOwningQuest().SetStage(20)
    EndFunction
    ReferenceAlias Property SpouseHouse  Auto
    ```
- INFO 00031E[kinggathcreations_kallax.esm] (1): flags=0 resetHours=0
  - SharedInfo: 000356:kinggathcreations_kallax.esm<kgcKalx_INFO_Marriage_Kallax_MoveHouse>
  - cond: GetVMQuestVariable(Quest=021382:Skyrim.esm<RelationshipMarriageFIN>, VariableName=::SpouseCurrentHome_var) NotEqualTo -1
  - cond: GetInFaction(Faction=0042B0:HearthFires.esm<BYOHRelationshipAdoptionFaction>) on Reference[-1] 000014:Skyrim.esm EqualTo 0
  - cond: GetIsAliasRef(ReferenceAliasIndex=0) EqualTo 1
  - script: kgkx_TIF__0A00031E props=[SpouseHouse=021382:Skyrim.esm<RelationshipMarriageFIN>#alias9]
  - fragment: file=kgkx_TIF__0A00031E begin=. end=kgkx_TIF__0A00031E.Fragment_0 (no source available)

#### 0C57E8 => 0C57E8:Skyrim.esm <RelationshipMarriageFINWhiterunHouse> DialogTopicBinary chain=Skyrim.esm>Dawnguard.esm>HearthFires.esm>kinggathcreations_kallax.esm
- HDR[Skyrim.esm] name='Breezehome, my house in Whiterun.' quest=021382:Skyrim.esm<RelationshipMarriageFIN> branch=0C57FF:Skyrim.esm<RelationshipMarriageFINHouseChoice> priority=50 topicFlags=0 category=Topic subtype=Custom subtypeName=CUST infosHere=7
- HDR[Dawnguard.esm] name='' quest=021382:Skyrim.esm<RelationshipMarriageFIN> branch=0C57FF:Skyrim.esm<RelationshipMarriageFINHouseChoice> priority=50 topicFlags=0 category=Topic subtype=Custom subtypeName=CUST infosHere=0
- HDR[HearthFires.esm] name='' quest=021382:Skyrim.esm<RelationshipMarriageFIN> branch=0C57FF:Skyrim.esm<RelationshipMarriageFINHouseChoice> priority=50 topicFlags=0 category=Topic subtype=Custom subtypeName=CUST infosHere=7
- HDR[kinggathcreations_kallax.esm] name='' quest=Null branch=Null priority=0 topicFlags=0 category=Topic subtype=Custom subtypeName=     infosHere=1

- INFO 0C57F2[Skyrim.esm>HearthFires.esm], 0CCB58[Skyrim.esm>HearthFires.esm], 0CCBA8[Skyrim.esm>HearthFires.esm], 0CCBAD[Skyrim.esm>HearthFires.esm], 0CCBAE[Skyrim.esm>HearthFires.esm], 0CCBAF[Skyrim.esm>HearthFires.esm], 0CCBB0[Skyrim.esm>HearthFires.esm] (7): flags=0 resetHours=0
  - SharedInfo: 0C57F7:Skyrim.esm<RelationshipMarriageFINSharedNeutral>
  - cond: GetVMQuestVariable(Quest=021382:Skyrim.esm<RelationshipMarriageFIN>, VariableName=::SpouseCurrentHome_var) NotEqualTo 6
  - cond: GetVMQuestVariable(Quest=004291:HearthFires.esm<BYOHRelationshipAdoptable>, VariableName=::BYOHAdoption_PlayerOwns_BYOHFalkreath_var) GreaterThanOrEqualTo 1
  - cond: GetIsAliasRef(ReferenceAliasIndex=0) EqualTo 1
  - cond: OR GetInFaction(Faction=0042B0:HearthFires.esm<BYOHRelationshipAdoptionFaction>) on Reference[-1] 000014:Skyrim.esm EqualTo 0
  - cond: OR GetVMQuestVariable(Quest=004291:HearthFires.esm<BYOHRelationshipAdoptable>, VariableName=::BYOHAdoption_HasChildBedroom_BYOHFalkreath_var) EqualTo 1
  - script: TIF__000C57F2 props=[FalkreathHouse=021382:Skyrim.esm<RelationshipMarriageFIN>#alias14, WindhelmHouse=021382:Skyrim.esm<RelationshipMarriageFIN>#alias6, SolitudeHouse=021382:Skyrim.esm<RelationshipMarriageFIN>#alias7, MarkarthHouse=021382:Skyrim.esm<RelationshipMarriageFIN>#alias5, WhiterunHouse=021382:Skyrim.esm<RelationshipMarriageFIN>#alias4, RiftenHouse=021382:Skyrim.esm<RelationshipMarriageFIN>#alias8]
  - fragment source (TIF__000C57F2):
    ```papyrus
    Scriptname <SCRIPT> Extends TopicInfo Hidden
    Function Fragment_0(ObjectReference akSpeakerRef)
    Actor akSpeaker = akSpeakerRef as Actor
    (GetOwningQuest() as RelationshipMarriageSpouseHouseScript).MoveSpouse(akspeaker, FalkreathHouse)
    EndFunction
    ReferenceAlias Property SolitudeHouse  Auto
    ReferenceAlias Property WindhelmHouse  Auto
    ReferenceAlias Property MarkarthHouse  Auto
    ReferenceAlias Property RiftenHouse  Auto
    ReferenceAlias Property WhiterunHouse  Auto
    ReferenceAlias Property FalkreathHouse  Auto
    ```
- INFO 003E2A[HearthFires.esm], 003E2B[HearthFires.esm], 003E2C[HearthFires.esm], 003E2D[HearthFires.esm], 003E2E[HearthFires.esm], 003E2F[HearthFires.esm], 003E30[HearthFires.esm] (7): flags=0 resetHours=0
  - SharedInfo: 0C57F7:Skyrim.esm<RelationshipMarriageFINSharedNeutral>
  - cond: GetVMQuestVariable(Quest=021382:Skyrim.esm<RelationshipMarriageFIN>, VariableName=::SpouseCurrentHome_var) NotEqualTo 5
  - cond: GetVMQuestVariable(Quest=0A7B33:Skyrim.esm<HousePurchase>, VariableName=::WhiterunHouseVar_var) GreaterThanOrEqualTo 1
  - cond: GetIsAliasRef(ReferenceAliasIndex=0) EqualTo 1
  - cond: OR GetInFaction(Faction=0042B0:HearthFires.esm<BYOHRelationshipAdoptionFaction>) on Reference[-1] 000014:Skyrim.esm EqualTo 0
  - cond: OR GetVMQuestVariable(Quest=004291:HearthFires.esm<BYOHRelationshipAdoptable>, VariableName=::BYOHAdoption_HasChildBedroom_Whiterun_var) EqualTo 1
  - script: BYOH_TIF__01003E2A props=[WindhelmHouse=021382:Skyrim.esm<RelationshipMarriageFIN>#alias6, SolitudeHouse=021382:Skyrim.esm<RelationshipMarriageFIN>#alias7, MarkarthHouse=021382:Skyrim.esm<RelationshipMarriageFIN>#alias5, WhiterunHouse=021382:Skyrim.esm<RelationshipMarriageFIN>#alias4, RiftenHouse=021382:Skyrim.esm<RelationshipMarriageFIN>#alias8]
  - fragment source (BYOH_TIF__01003E2A):
    ```papyrus
    Scriptname <SCRIPT> Extends TopicInfo Hidden
    Function Fragment_0(ObjectReference akSpeakerRef)
    Actor akSpeaker = akSpeakerRef as Actor
    (GetOwningQuest() as RelationshipMarriageSpouseHouseScript).MoveSpouse(akspeaker, WhiterunHouse)
    EndFunction
    ReferenceAlias Property SolitudeHouse  Auto
    ReferenceAlias Property WindhelmHouse  Auto
    ReferenceAlias Property MarkarthHouse  Auto
    ReferenceAlias Property RiftenHouse  Auto
    ReferenceAlias Property WhiterunHouse  Auto
    ```
- INFO 00031F[kinggathcreations_kallax.esm] (1): flags=0 resetHours=0
  - SharedInfo: 000356:kinggathcreations_kallax.esm<kgcKalx_INFO_Marriage_Kallax_MoveHouse>
  - cond: GetVMQuestVariable(Quest=021382:Skyrim.esm<RelationshipMarriageFIN>, VariableName=::SpouseCurrentHome_var) NotEqualTo 5
  - cond: GetVMQuestVariable(Quest=0A7B33:Skyrim.esm<HousePurchase>, VariableName=::WhiterunHouseVar_var) GreaterThanOrEqualTo 1
  - cond: GetIsAliasRef(ReferenceAliasIndex=0) EqualTo 1
  - cond: OR GetInFaction(Faction=0042B0:HearthFires.esm<BYOHRelationshipAdoptionFaction>) on Reference[-1] 000014:Skyrim.esm EqualTo 0
  - cond: OR GetVMQuestVariable(Quest=004291:HearthFires.esm<BYOHRelationshipAdoptable>, VariableName=::BYOHAdoption_HasChildBedroom_Whiterun_var) EqualTo 1
  - script: kgkx_TIF__0A00031F props=[MarkarthHouse=021382:Skyrim.esm<RelationshipMarriageFIN>#alias5, WhiterunHouse=021382:Skyrim.esm<RelationshipMarriageFIN>#alias4, WindhelmHouse=021382:Skyrim.esm<RelationshipMarriageFIN>#alias6, SolitudeHouse=021382:Skyrim.esm<RelationshipMarriageFIN>#alias7, RiftenHouse=021382:Skyrim.esm<RelationshipMarriageFIN>#alias8]
  - fragment: file=kgkx_TIF__0A00031F begin=. end=kgkx_TIF__0A00031F.Fragment_0 (no source available)

#### 0C57E9 => 0C57E9:Skyrim.esm <RelationshipMarriageFINRiftenHouse> DialogTopicBinary chain=Skyrim.esm>Dawnguard.esm>HearthFires.esm>kinggathcreations_kallax.esm
- HDR[Skyrim.esm] name='Honeyside, my house in Riften.' quest=021382:Skyrim.esm<RelationshipMarriageFIN> branch=0C57FF:Skyrim.esm<RelationshipMarriageFINHouseChoice> priority=50 topicFlags=0 category=Topic subtype=Custom subtypeName=CUST infosHere=7
- HDR[Dawnguard.esm] name='' quest=021382:Skyrim.esm<RelationshipMarriageFIN> branch=0C57FF:Skyrim.esm<RelationshipMarriageFINHouseChoice> priority=50 topicFlags=0 category=Topic subtype=Custom subtypeName=CUST infosHere=0
- HDR[HearthFires.esm] name='' quest=021382:Skyrim.esm<RelationshipMarriageFIN> branch=0C57FF:Skyrim.esm<RelationshipMarriageFINHouseChoice> priority=50 topicFlags=0 category=Topic subtype=Custom subtypeName=CUST infosHere=7
- HDR[kinggathcreations_kallax.esm] name='' quest=Null branch=Null priority=0 topicFlags=0 category=Topic subtype=Custom subtypeName=     infosHere=1

- INFO 0C57F6[Skyrim.esm>HearthFires.esm], 0CC888[Skyrim.esm>HearthFires.esm], 0CC88D[Skyrim.esm>HearthFires.esm], 0CC896[Skyrim.esm>HearthFires.esm], 0CC89A[Skyrim.esm>HearthFires.esm], 0CC89B[Skyrim.esm>HearthFires.esm], 0CC89C[Skyrim.esm>HearthFires.esm] (7): flags=0 resetHours=0
  - SharedInfo: 0C57F7:Skyrim.esm<RelationshipMarriageFINSharedNeutral>
  - cond: GetVMQuestVariable(Quest=021382:Skyrim.esm<RelationshipMarriageFIN>, VariableName=::SpouseCurrentHome_var) NotEqualTo 4
  - cond: GetVMQuestVariable(Quest=0A7B33:Skyrim.esm<HousePurchase>, VariableName=::RiftenHouseVar_var) GreaterThanOrEqualTo 1
  - cond: GetIsAliasRef(ReferenceAliasIndex=0) EqualTo 1
  - cond: OR GetInFaction(Faction=0042B0:HearthFires.esm<BYOHRelationshipAdoptionFaction>) on Reference[-1] 000014:Skyrim.esm EqualTo 0
  - cond: OR GetVMQuestVariable(Quest=004291:HearthFires.esm<BYOHRelationshipAdoptable>, VariableName=::BYOHAdoption_HasChildBedroom_Riften_var) EqualTo 1
  - script: TIF__000C57F6 props=[WindhelmHouse=021382:Skyrim.esm<RelationshipMarriageFIN>#alias6, SolitudeHouse=021382:Skyrim.esm<RelationshipMarriageFIN>#alias7, MarkarthHouse=021382:Skyrim.esm<RelationshipMarriageFIN>#alias5, WhiterunHouse=021382:Skyrim.esm<RelationshipMarriageFIN>#alias4, RiftenHouse=021382:Skyrim.esm<RelationshipMarriageFIN>#alias8]
  - fragment source (TIF__000C57F6):
    ```papyrus
    Scriptname <SCRIPT> Extends TopicInfo Hidden
    Function Fragment_0(ObjectReference akSpeakerRef)
    Actor akSpeaker = akSpeakerRef as Actor
    (GetOwningQuest() as RelationshipMarriageSpouseHouseScript).MoveSpouse(akspeaker, RiftenHouse)
    EndFunction
    ReferenceAlias Property SolitudeHouse  Auto
    ReferenceAlias Property WindhelmHouse  Auto
    ReferenceAlias Property MarkarthHouse  Auto
    ReferenceAlias Property RiftenHouse  Auto
    ReferenceAlias Property WhiterunHouse  Auto
    ```
- INFO 000320[kinggathcreations_kallax.esm] (1): flags=0 resetHours=0
  - SharedInfo: 000356:kinggathcreations_kallax.esm<kgcKalx_INFO_Marriage_Kallax_MoveHouse>
  - cond: GetVMQuestVariable(Quest=021382:Skyrim.esm<RelationshipMarriageFIN>, VariableName=::SpouseCurrentHome_var) NotEqualTo 4
  - cond: GetVMQuestVariable(Quest=0A7B33:Skyrim.esm<HousePurchase>, VariableName=::RiftenHouseVar_var) GreaterThanOrEqualTo 1
  - cond: GetIsAliasRef(ReferenceAliasIndex=0) EqualTo 1
  - cond: OR GetInFaction(Faction=0042B0:HearthFires.esm<BYOHRelationshipAdoptionFaction>) on Reference[-1] 000014:Skyrim.esm EqualTo 0
  - cond: OR GetVMQuestVariable(Quest=004291:HearthFires.esm<BYOHRelationshipAdoptable>, VariableName=::BYOHAdoption_HasChildBedroom_Riften_var) EqualTo 1
  - script: kgkx_TIF__0A000320 props=[MarkarthHouse=021382:Skyrim.esm<RelationshipMarriageFIN>#alias5, WhiterunHouse=021382:Skyrim.esm<RelationshipMarriageFIN>#alias4, WindhelmHouse=021382:Skyrim.esm<RelationshipMarriageFIN>#alias6, SolitudeHouse=021382:Skyrim.esm<RelationshipMarriageFIN>#alias7, RiftenHouse=021382:Skyrim.esm<RelationshipMarriageFIN>#alias8]
  - fragment: file=kgkx_TIF__0A000320 begin=. end=kgkx_TIF__0A000320.Fragment_0 (no source available)

#### 0C57EA => 0C57EA:Skyrim.esm <RelationshipMarriageFINMarkarthHouse> DialogTopicBinary chain=Skyrim.esm>Dawnguard.esm>HearthFires.esm>kinggathcreations_kallax.esm
- HDR[Skyrim.esm] name='Vlindrel Hall, my house in Markarth.' quest=021382:Skyrim.esm<RelationshipMarriageFIN> branch=0C57FF:Skyrim.esm<RelationshipMarriageFINHouseChoice> priority=50 topicFlags=0 category=Topic subtype=Custom subtypeName=CUST infosHere=7
- HDR[Dawnguard.esm] name='' quest=021382:Skyrim.esm<RelationshipMarriageFIN> branch=0C57FF:Skyrim.esm<RelationshipMarriageFINHouseChoice> priority=50 topicFlags=0 category=Topic subtype=Custom subtypeName=CUST infosHere=0
- HDR[HearthFires.esm] name='' quest=021382:Skyrim.esm<RelationshipMarriageFIN> branch=0C57FF:Skyrim.esm<RelationshipMarriageFINHouseChoice> priority=50 topicFlags=0 category=Topic subtype=Custom subtypeName=CUST infosHere=7
- HDR[kinggathcreations_kallax.esm] name='' quest=Null branch=Null priority=0 topicFlags=0 category=Topic subtype=Custom subtypeName=     infosHere=1

- INFO 0C57FC[Skyrim.esm>HearthFires.esm], 0CCD6C[Skyrim.esm>HearthFires.esm], 0CCD6D[Skyrim.esm>HearthFires.esm], 0CCD6E[Skyrim.esm>HearthFires.esm], 0CCD6F[Skyrim.esm>HearthFires.esm], 0CCD70[Skyrim.esm>HearthFires.esm], 0CCD71[Skyrim.esm>HearthFires.esm] (7): flags=0 resetHours=0
  - SharedInfo: 0C57F7:Skyrim.esm<RelationshipMarriageFINSharedNeutral>
  - cond: GetVMQuestVariable(Quest=021382:Skyrim.esm<RelationshipMarriageFIN>, VariableName=::SpouseCurrentHome_var) NotEqualTo 3
  - cond: GetVMQuestVariable(Quest=0A7B33:Skyrim.esm<HousePurchase>, VariableName=::MarkarthHouseVar_var) GreaterThanOrEqualTo 1
  - cond: GetIsAliasRef(ReferenceAliasIndex=0) EqualTo 1
  - cond: OR GetInFaction(Faction=0042B0:HearthFires.esm<BYOHRelationshipAdoptionFaction>) on Reference[-1] 000014:Skyrim.esm EqualTo 0
  - cond: OR GetVMQuestVariable(Quest=004291:HearthFires.esm<BYOHRelationshipAdoptable>, VariableName=::BYOHAdoption_HasChildBedroom_Markarth_var) EqualTo 1
  - script: TIF__000C57FC props=[WindhelmHouse=021382:Skyrim.esm<RelationshipMarriageFIN>#alias6, SolitudeHouse=021382:Skyrim.esm<RelationshipMarriageFIN>#alias7, MarkarthHouse=021382:Skyrim.esm<RelationshipMarriageFIN>#alias5, WhiterunHouse=021382:Skyrim.esm<RelationshipMarriageFIN>#alias4, RiftenHouse=021382:Skyrim.esm<RelationshipMarriageFIN>#alias8]
  - fragment source (TIF__000C57FC):
    ```papyrus
    Scriptname <SCRIPT> Extends TopicInfo Hidden
    Function Fragment_0(ObjectReference akSpeakerRef)
    Actor akSpeaker = akSpeakerRef as Actor
    (GetOwningQuest() as RelationshipMarriageSpouseHouseScript).MoveSpouse(akspeaker, MarkarthHouse)
    EndFunction
    ReferenceAlias Property SolitudeHouse  Auto
    ReferenceAlias Property WindhelmHouse  Auto
    ReferenceAlias Property MarkarthHouse  Auto
    ReferenceAlias Property RiftenHouse  Auto
    ReferenceAlias Property WhiterunHouse  Auto
    ```
- INFO 000321[kinggathcreations_kallax.esm] (1): flags=0 resetHours=0
  - SharedInfo: 000356:kinggathcreations_kallax.esm<kgcKalx_INFO_Marriage_Kallax_MoveHouse>
  - cond: GetVMQuestVariable(Quest=021382:Skyrim.esm<RelationshipMarriageFIN>, VariableName=::SpouseCurrentHome_var) NotEqualTo 3
  - cond: GetVMQuestVariable(Quest=0A7B33:Skyrim.esm<HousePurchase>, VariableName=::MarkarthHouseVar_var) GreaterThanOrEqualTo 1
  - cond: GetIsAliasRef(ReferenceAliasIndex=0) EqualTo 1
  - cond: OR GetInFaction(Faction=0042B0:HearthFires.esm<BYOHRelationshipAdoptionFaction>) on Reference[-1] 000014:Skyrim.esm EqualTo 0
  - cond: OR GetVMQuestVariable(Quest=004291:HearthFires.esm<BYOHRelationshipAdoptable>, VariableName=::BYOHAdoption_HasChildBedroom_Markarth_var) EqualTo 1
  - script: kgkx_TIF__0A000321 props=[MarkarthHouse=021382:Skyrim.esm<RelationshipMarriageFIN>#alias5, WhiterunHouse=021382:Skyrim.esm<RelationshipMarriageFIN>#alias4, WindhelmHouse=021382:Skyrim.esm<RelationshipMarriageFIN>#alias6, SolitudeHouse=021382:Skyrim.esm<RelationshipMarriageFIN>#alias7, RiftenHouse=021382:Skyrim.esm<RelationshipMarriageFIN>#alias8]
  - fragment: file=kgkx_TIF__0A000321 begin=. end=kgkx_TIF__0A000321.Fragment_0 (no source available)

#### 0C57EB => 0C57EB:Skyrim.esm <RelationshipMarriageFINWindhelmHouse> DialogTopicBinary chain=Skyrim.esm>Dawnguard.esm>HearthFires.esm>kinggathcreations_kallax.esm
- HDR[Skyrim.esm] name='Hjerim, my house in Windhelm.' quest=021382:Skyrim.esm<RelationshipMarriageFIN> branch=0C57FF:Skyrim.esm<RelationshipMarriageFINHouseChoice> priority=50 topicFlags=0 category=Topic subtype=Custom subtypeName=CUST infosHere=7
- HDR[Dawnguard.esm] name='' quest=021382:Skyrim.esm<RelationshipMarriageFIN> branch=0C57FF:Skyrim.esm<RelationshipMarriageFINHouseChoice> priority=50 topicFlags=0 category=Topic subtype=Custom subtypeName=CUST infosHere=0
- HDR[HearthFires.esm] name='' quest=021382:Skyrim.esm<RelationshipMarriageFIN> branch=0C57FF:Skyrim.esm<RelationshipMarriageFINHouseChoice> priority=50 topicFlags=0 category=Topic subtype=Custom subtypeName=CUST infosHere=7
- HDR[kinggathcreations_kallax.esm] name='' quest=Null branch=Null priority=0 topicFlags=0 category=Topic subtype=Custom subtypeName=     infosHere=1

- INFO 0C57EF[Skyrim.esm>HearthFires.esm] (1): flags=0 resetHours=0
  - SharedInfo: 0C57F7:Skyrim.esm<RelationshipMarriageFINSharedNeutral>
  - cond: GetVMQuestVariable(Quest=021382:Skyrim.esm<RelationshipMarriageFIN>, VariableName=::SpouseCurrentHome_var) NotEqualTo 2
  - cond: GetIsAliasRef(ReferenceAliasIndex=0) EqualTo 1
  - cond: GetVMQuestVariable(Quest=0A7B33:Skyrim.esm<HousePurchase>, VariableName=::WindhelmHouseVar_var) GreaterThanOrEqualTo 1
  - cond: OR GetInFaction(Faction=0042B0:HearthFires.esm<BYOHRelationshipAdoptionFaction>) on Reference[-1] 000014:Skyrim.esm EqualTo 0
  - cond: OR GetVMQuestVariable(Quest=004291:HearthFires.esm<BYOHRelationshipAdoptable>, VariableName=::BYOHAdoption_HasChildBedroom_Windhelm_var) EqualTo 1
  - script: TIF__000C57EF props=[WindhelmHouse=021382:Skyrim.esm<RelationshipMarriageFIN>#alias6, SolitudeHouse=021382:Skyrim.esm<RelationshipMarriageFIN>#alias7, MarkarthHouse=021382:Skyrim.esm<RelationshipMarriageFIN>#alias5, WhiterunHouse=021382:Skyrim.esm<RelationshipMarriageFIN>#alias4, RiftenHouse=021382:Skyrim.esm<RelationshipMarriageFIN>#alias8]
  - fragment source (TIF__000C57EF):
    ```papyrus
    Scriptname <SCRIPT> Extends TopicInfo Hidden
    Function Fragment_0(ObjectReference akSpeakerRef)
    Actor akSpeaker = akSpeakerRef as Actor
    (GetOwningQuest() as RelationshipMarriageSpouseHouseScript).MoveSpouse(akspeaker, WindhelmHouse)
    EndFunction
    ReferenceAlias Property SolitudeHouse  Auto
    ReferenceAlias Property WindhelmHouse  Auto
    ReferenceAlias Property MarkarthHouse  Auto
    ReferenceAlias Property RiftenHouse  Auto
    ReferenceAlias Property WhiterunHouse  Auto
    ```
- INFO 0CCD48[Skyrim.esm>HearthFires.esm], 0CCD49[Skyrim.esm>HearthFires.esm], 0CCD4A[Skyrim.esm>HearthFires.esm], 0CCD4B[Skyrim.esm>HearthFires.esm], 0CCD4C[Skyrim.esm>HearthFires.esm], 0CCD4D[Skyrim.esm>HearthFires.esm] (6): flags=0 resetHours=0
  - SharedInfo: 0CCBDA:Skyrim.esm<RelationshipMarriageFINSharedNord>
  - cond: GetVMQuestVariable(Quest=021382:Skyrim.esm<RelationshipMarriageFIN>, VariableName=::SpouseCurrentHome_var) NotEqualTo 2
  - cond: GetVMQuestVariable(Quest=0A7B33:Skyrim.esm<HousePurchase>, VariableName=::WindhelmHouseVar_var) GreaterThanOrEqualTo 1
  - cond: GetIsAliasRef(ReferenceAliasIndex=0) EqualTo 1
  - cond: OR GetInFaction(Faction=0042B0:HearthFires.esm<BYOHRelationshipAdoptionFaction>) on Reference[-1] 000014:Skyrim.esm EqualTo 0
  - cond: OR GetVMQuestVariable(Quest=004291:HearthFires.esm<BYOHRelationshipAdoptable>, VariableName=::BYOHAdoption_HasChildBedroom_Windhelm_var) EqualTo 1
  - script: TIF__000CCD48 props=[WindhelmHouse=021382:Skyrim.esm<RelationshipMarriageFIN>#alias6, SolitudeHouse=021382:Skyrim.esm<RelationshipMarriageFIN>#alias7, MarkarthHouse=021382:Skyrim.esm<RelationshipMarriageFIN>#alias5, WhiterunHouse=021382:Skyrim.esm<RelationshipMarriageFIN>#alias4, RiftenHouse=021382:Skyrim.esm<RelationshipMarriageFIN>#alias8]
  - fragment source (TIF__000CCD48):
    ```papyrus
    Scriptname <SCRIPT> Extends TopicInfo Hidden
    Function Fragment_0(ObjectReference akSpeakerRef)
    Actor akSpeaker = akSpeakerRef as Actor
    (GetOwningQuest() as RelationshipMarriageSpouseHouseScript).MoveSpouse(akspeaker, WindhelmHouse)
    EndFunction
    ReferenceAlias Property SolitudeHouse  Auto
    ReferenceAlias Property WindhelmHouse  Auto
    ReferenceAlias Property MarkarthHouse  Auto
    ReferenceAlias Property RiftenHouse  Auto
    ReferenceAlias Property WhiterunHouse  Auto
    ```
- INFO 000322[kinggathcreations_kallax.esm] (1): flags=0 resetHours=0
  - SharedInfo: 000356:kinggathcreations_kallax.esm<kgcKalx_INFO_Marriage_Kallax_MoveHouse>
  - cond: GetVMQuestVariable(Quest=021382:Skyrim.esm<RelationshipMarriageFIN>, VariableName=::SpouseCurrentHome_var) NotEqualTo 2
  - cond: GetVMQuestVariable(Quest=0A7B33:Skyrim.esm<HousePurchase>, VariableName=::WindhelmHouseVar_var) GreaterThanOrEqualTo 1
  - cond: GetIsAliasRef(ReferenceAliasIndex=0) EqualTo 1
  - cond: OR GetInFaction(Faction=0042B0:HearthFires.esm<BYOHRelationshipAdoptionFaction>) on Reference[-1] 000014:Skyrim.esm EqualTo 0
  - cond: OR GetVMQuestVariable(Quest=004291:HearthFires.esm<BYOHRelationshipAdoptable>, VariableName=::BYOHAdoption_HasChildBedroom_Windhelm_var) EqualTo 1
  - script: kgkx_TIF__0A000322 props=[MarkarthHouse=021382:Skyrim.esm<RelationshipMarriageFIN>#alias5, WhiterunHouse=021382:Skyrim.esm<RelationshipMarriageFIN>#alias4, WindhelmHouse=021382:Skyrim.esm<RelationshipMarriageFIN>#alias6, SolitudeHouse=021382:Skyrim.esm<RelationshipMarriageFIN>#alias7, RiftenHouse=021382:Skyrim.esm<RelationshipMarriageFIN>#alias8]
  - fragment: file=kgkx_TIF__0A000322 begin=. end=kgkx_TIF__0A000322.Fragment_0 (no source available)

#### 0C57ED => 0C57ED:Skyrim.esm <RelationshipMarriageFINSolitudeHouse> DialogTopicBinary chain=Skyrim.esm>Dawnguard.esm>HearthFires.esm>kinggathcreations_kallax.esm
- HDR[Skyrim.esm] name='Proudspire Manor, my house in Solitude.' quest=021382:Skyrim.esm<RelationshipMarriageFIN> branch=0C57FF:Skyrim.esm<RelationshipMarriageFINHouseChoice> priority=50 topicFlags=0 category=Topic subtype=Custom subtypeName=CUST infosHere=7
- HDR[Dawnguard.esm] name='' quest=021382:Skyrim.esm<RelationshipMarriageFIN> branch=0C57FF:Skyrim.esm<RelationshipMarriageFINHouseChoice> priority=50 topicFlags=0 category=Topic subtype=Custom subtypeName=CUST infosHere=0
- HDR[HearthFires.esm] name='' quest=021382:Skyrim.esm<RelationshipMarriageFIN> branch=0C57FF:Skyrim.esm<RelationshipMarriageFINHouseChoice> priority=50 topicFlags=0 category=Topic subtype=Custom subtypeName=CUST infosHere=7
- HDR[kinggathcreations_kallax.esm] name='' quest=Null branch=Null priority=0 topicFlags=0 category=Topic subtype=Custom subtypeName=     infosHere=1

- INFO 0C57FE[Skyrim.esm>HearthFires.esm], 0CCD54[Skyrim.esm>HearthFires.esm], 0CCD55[Skyrim.esm>HearthFires.esm], 0CCD56[Skyrim.esm>HearthFires.esm], 0CCD57[Skyrim.esm>HearthFires.esm], 0CCD58[Skyrim.esm>HearthFires.esm], 0CCD59[Skyrim.esm>HearthFires.esm] (7): flags=0 resetHours=0
  - SharedInfo: 0C57F7:Skyrim.esm<RelationshipMarriageFINSharedNeutral>
  - cond: GetVMQuestVariable(Quest=021382:Skyrim.esm<RelationshipMarriageFIN>, VariableName=::SpouseCurrentHome_var) NotEqualTo 1
  - cond: GetIsAliasRef(ReferenceAliasIndex=0) EqualTo 1
  - cond: GetVMQuestVariable(Quest=0A7B33:Skyrim.esm<HousePurchase>, VariableName=::SolitudeHouseVar_var) GreaterThanOrEqualTo 1
  - cond: OR GetInFaction(Faction=0042B0:HearthFires.esm<BYOHRelationshipAdoptionFaction>) on Reference[-1] 000014:Skyrim.esm EqualTo 0
  - cond: OR GetVMQuestVariable(Quest=004291:HearthFires.esm<BYOHRelationshipAdoptable>, VariableName=::BYOHAdoption_HasChildBedroom_Solitude_var) EqualTo 1
  - script: TIF__000C57FE props=[WindhelmHouse=021382:Skyrim.esm<RelationshipMarriageFIN>#alias6, SolitudeHouse=021382:Skyrim.esm<RelationshipMarriageFIN>#alias7, MarkarthHouse=021382:Skyrim.esm<RelationshipMarriageFIN>#alias5, WhiterunHouse=021382:Skyrim.esm<RelationshipMarriageFIN>#alias4, RiftenHouse=021382:Skyrim.esm<RelationshipMarriageFIN>#alias8]
  - fragment source (TIF__000C57FE):
    ```papyrus
    Scriptname <SCRIPT> Extends TopicInfo Hidden
    Function Fragment_0(ObjectReference akSpeakerRef)
    Actor akSpeaker = akSpeakerRef as Actor
    (GetOwningQuest() as RelationshipMarriageSpouseHouseScript).MoveSpouse(akspeaker, SolitudeHouse)
    EndFunction
    ReferenceAlias Property SolitudeHouse  Auto
    ReferenceAlias Property WindhelmHouse  Auto
    ReferenceAlias Property MarkarthHouse  Auto
    ReferenceAlias Property RiftenHouse  Auto
    ReferenceAlias Property WhiterunHouse  Auto
    ```
- INFO 000323[kinggathcreations_kallax.esm] (1): flags=0 resetHours=0
  - SharedInfo: 000356:kinggathcreations_kallax.esm<kgcKalx_INFO_Marriage_Kallax_MoveHouse>
  - cond: GetVMQuestVariable(Quest=021382:Skyrim.esm<RelationshipMarriageFIN>, VariableName=::SpouseCurrentHome_var) NotEqualTo 1
  - cond: GetIsAliasRef(ReferenceAliasIndex=0) EqualTo 1
  - cond: GetVMQuestVariable(Quest=0A7B33:Skyrim.esm<HousePurchase>, VariableName=::SolitudeHouseVar_var) GreaterThanOrEqualTo 1
  - cond: OR GetInFaction(Faction=0042B0:HearthFires.esm<BYOHRelationshipAdoptionFaction>) on Reference[-1] 000014:Skyrim.esm EqualTo 0
  - cond: OR GetVMQuestVariable(Quest=004291:HearthFires.esm<BYOHRelationshipAdoptable>, VariableName=::BYOHAdoption_HasChildBedroom_Solitude_var) EqualTo 1
  - script: kgkx_TIF__0A000323 props=[MarkarthHouse=021382:Skyrim.esm<RelationshipMarriageFIN>#alias5, WhiterunHouse=021382:Skyrim.esm<RelationshipMarriageFIN>#alias4, WindhelmHouse=021382:Skyrim.esm<RelationshipMarriageFIN>#alias6, SolitudeHouse=021382:Skyrim.esm<RelationshipMarriageFIN>#alias7, RiftenHouse=021382:Skyrim.esm<RelationshipMarriageFIN>#alias8]
  - fragment: file=kgkx_TIF__0A000323 begin=. end=kgkx_TIF__0A000323.Fragment_0 (no source available)

#### 0C57EE => 0C57EE:Skyrim.esm <RelationshipMarriageFINHouseChoiceTopic> DialogTopicBinary chain=Skyrim.esm>Dawnguard.esm>HearthFires.esm>kinggathcreations_kallax.esm
- HDR[Skyrim.esm] name='I'd like us to move somewhere else.' quest=021382:Skyrim.esm<RelationshipMarriageFIN> branch=0C57FF:Skyrim.esm<RelationshipMarriageFINHouseChoice> priority=50 topicFlags=0 category=Topic subtype=Custom subtypeName=CUST infosHere=7
- HDR[Dawnguard.esm] name='' quest=021382:Skyrim.esm<RelationshipMarriageFIN> branch=0C57FF:Skyrim.esm<RelationshipMarriageFINHouseChoice> priority=50 topicFlags=0 category=Topic subtype=Custom subtypeName=CUST infosHere=0
- HDR[HearthFires.esm] name='' quest=021382:Skyrim.esm<RelationshipMarriageFIN> branch=0C57FF:Skyrim.esm<RelationshipMarriageFINHouseChoice> priority=50 topicFlags=0 category=Topic subtype=Custom subtypeName=CUST infosHere=7
- HDR[kinggathcreations_kallax.esm] name='' quest=Null branch=Null priority=0 topicFlags=0 category=Topic subtype=Custom subtypeName=     infosHere=1

- INFO 0C57F1[Skyrim.esm>HearthFires.esm], 0CD5A3[Skyrim.esm>HearthFires.esm], 0CD5A5[Skyrim.esm>HearthFires.esm], 0CD5A7[Skyrim.esm>HearthFires.esm], 0CD5A8[Skyrim.esm>HearthFires.esm], 0CD5A9[Skyrim.esm>HearthFires.esm], 0CD5AA[Skyrim.esm>HearthFires.esm], 000324[kinggathcreations_kallax.esm] (8): flags=0 resetHours=0
  - SharedInfo: 002F47:HearthFires.esm<RelationshipMarriageFIN_MoveNeutral>
  - cond: OR GetVMQuestVariable(Quest=004291:HearthFires.esm<BYOHRelationshipAdoptable>, VariableName=::BYOHAdoption_PlayerOwnsAnyHouse_var) EqualTo 1
  - cond: GetVMQuestVariable(Quest=000DDB:HearthFires.esm<CCHouseQuest>, VariableName=PlayerOwns_AnyCCHouse) EqualTo 1
  - cond: GetIsAliasRef(ReferenceAliasIndex=0) EqualTo 1
  - cond: OR GetInFaction(Faction=0042B0:HearthFires.esm<BYOHRelationshipAdoptionFaction>) EqualTo 0
  - cond: OR GetVMQuestVariable(Quest=004291:HearthFires.esm<BYOHRelationshipAdoptable>, VariableName=::BYOHAdoption_HasChildBedroom_Multiple_var) EqualTo 1
  - cond: OR GetVMQuestVariable(Quest=000DDB:HearthFires.esm<CCHouseQuest>, VariableName=HasChildBedroom_Multiple) EqualTo 1
  - cond: GetVMQuestVariable(Quest=004291:HearthFires.esm<BYOHRelationshipAdoptable>, VariableName=::BYOHAdoption_HasChildBedroom_Any_var) EqualTo 1
  - cond: OR GetInFaction(Faction=0042B0:HearthFires.esm<BYOHRelationshipAdoptionFaction>) EqualTo 0
  - cond: OR GetVMQuestVariable(Quest=004291:HearthFires.esm<BYOHRelationshipAdoptable>, VariableName=::BYOHAdoption_HasChildBedroom_Multiple_var) EqualTo 1
  - cond: OR GetVMQuestVariable(Quest=000DDB:HearthFires.esm<CCHouseQuest>, VariableName=HasChildBedroom_Multiple) EqualTo 1
  - cond: OR GetVMQuestVariable(Quest=000DDB:HearthFires.esm<CCHouseQuest>, VariableName=HasChildBedroom_Any) EqualTo 1
  - linkTo: 0C57ED:Skyrim.esm<RelationshipMarriageFINSolitudeHouse>
  - linkTo: 0C57EB:Skyrim.esm<RelationshipMarriageFINWindhelmHouse>
  - linkTo: 0C57EA:Skyrim.esm<RelationshipMarriageFINMarkarthHouse>
  - linkTo: 0C57E9:Skyrim.esm<RelationshipMarriageFINRiftenHouse>
  - linkTo: 0C57E8:Skyrim.esm<RelationshipMarriageFINWhiterunHouse>
  - linkTo: 0C57E7:Skyrim.esm<RelationshipMarriageFINSpouseHouse>
  - linkTo: 003D6B:HearthFires.esm<RelationshipMarriageFINFalkreathHouse>
  - linkTo: 003D6C:HearthFires.esm<RelationshipMarriageFINHjaalmarchHouse>
  - linkTo: 003D6D:HearthFires.esm<RelationshipMarriageFINPaleHouse>
  - linkTo: 000B60:HearthFires.esm<RelationshipMarriageFINCCHouseTopic01>
  - linkTo: 000B5F:HearthFires.esm<RelationshipMarriageFINCCHouseTopic02>
  - linkTo: 000B56:HearthFires.esm<RelationshipMarriageFINCCHouseTopic03>
  - linkTo: 000B53:HearthFires.esm<RelationshipMarriageFINCCHouseTopic04>
  - linkTo: 000B52:HearthFires.esm<RelationshipMarriageFINCCHouseTopic05>
  - linkTo: 000B50:HearthFires.esm<RelationshipMarriageFINCCHouseTopic06>
  - linkTo: 000B4E:HearthFires.esm<RelationshipMarriageFINCCHouseTopic07>
  - linkTo: 000B4C:HearthFires.esm<RelationshipMarriageFINCCHouseTopic08>
  - linkTo: 000B4B:HearthFires.esm<RelationshipMarriageFINCCHouseTopic09>
  - linkTo: 000A1A:HearthFires.esm<RelationshipMarriageFINCCHouseTopic10>
  - linkTo: 000A16:HearthFires.esm<RelationshipMarriageFINCCHouseTopic11>
  - linkTo: 000A15:HearthFires.esm<RelationshipMarriageFINCCHouseTopic12>
  - linkTo: 000A0A:HearthFires.esm<RelationshipMarriageFINCCHouseTopic13>
  - linkTo: 000A07:HearthFires.esm<RelationshipMarriageFINCCHouseTopic14>
  - linkTo: 0009F9:HearthFires.esm<RelationshipMarriageFINCCHouseTopic15>
  - linkTo: 0009F4:HearthFires.esm<RelationshipMarriageFINCCHouseTopic16>
  - linkTo: 0009EF:HearthFires.esm<RelationshipMarriageFINCCHouseTopic17>
  - linkTo: 0009EE:HearthFires.esm<RelationshipMarriageFINCCHouseTopic18>
  - linkTo: 0009B9:HearthFires.esm<RelationshipMarriageFINCCHouseTopic19>
  - linkTo: 0009AD:HearthFires.esm<RelationshipMarriageFINCCHouseTopic20>

#### 0C57DE => 0C57DE:Skyrim.esm <> DialogTopicBinary chain=Skyrim.esm
- HDR[Skyrim.esm] name='' quest=021382:Skyrim.esm<RelationshipMarriageFIN> branch=Null priority=50 topicFlags=0 category=Misc subtype=Recharge subtypeName=GBYE infosHere=7

- INFO 0C57FB, 0CCD4E, 0CCD4F, 0CCD50, 0CCD51, 0CCD52, 0CCD53 (7): flags=0 resetHours=0
  - resp#1 [Happy/50] "Goodbye, my love." script=''
  - cond: GetIsAliasRef(ReferenceAliasIndex=0) EqualTo 1

#### CC house wedding-day topics (`RelationshipMarriageWeddingCCHouseTopic01`-`20`)

The 20 topics have the same shape (7 HearthFires INFOs plus Kallax's). Topic 01 in full; the others differ only in the house number in `PlayerOwns_CCHouseNN` / `HasChildBedroom_CCHouseNN`, the alias `CCHouseNN` and the INFO IDs.

#### ~^RelationshipMarriageWeddingCCHouseTopic => 000C58:HearthFires.esm <RelationshipMarriageWeddingCCHouseTopic01> DialogTopicBinary chain=HearthFires.esm>kinggathcreations_kallax.esm
- HDR[HearthFires.esm] name='' quest=021382:Skyrim.esm<RelationshipMarriageFIN> branch=02E436:Skyrim.esm<RelationshipMarriageCeremonyPostLoveInterestBlocking> priority=50 topicFlags=0 category=Topic subtype=Custom subtypeName=CUST infosHere=7
- HDR[kinggathcreations_kallax.esm] name='' quest=Null branch=Null priority=0 topicFlags=0 category=Topic subtype=Custom subtypeName=     infosHere=1

- INFO 000D29[HearthFires.esm], 000D2A[HearthFires.esm], 000D2B[HearthFires.esm] (3): flags=Goodbye resetHours=0
  - SharedInfo: 0C57F8:Skyrim.esm<RelationshipMarriageWeddingSharedNeutral>
  - cond: GetIsAliasRef(ReferenceAliasIndex=0) EqualTo 1
  - cond: GetVMQuestVariable(Quest=000DDB:HearthFires.esm<CCHouseQuest>, VariableName=PlayerOwns_CCHouse01) GreaterThanOrEqualTo 1
  - cond: OR GetInFaction(Faction=0042B0:HearthFires.esm<BYOHRelationshipAdoptionFaction>) on Reference[-1] 000014:Skyrim.esm EqualTo 0
  - cond: OR GetVMQuestVariable(Quest=000DDB:HearthFires.esm<CCHouseQuest>, VariableName=HasChildBedroom_CCHouse01) EqualTo 1
  - script: TIF__02000D29 props=[CCHouseAlias=021382:Skyrim.esm<RelationshipMarriageFIN>#alias17]
  - fragment source (TIF__02000D29):
    ```papyrus
    Scriptname <SCRIPT> Extends TopicInfo Hidden
    Function Fragment_0(ObjectReference akSpeakerRef)
    Actor akSpeaker = akSpeakerRef as Actor
    GetOwningQuest().SetStage(10)
    (GetOwningQuest() as RelationshipMarriageSpouseHouseScript).MoveSpouse(akspeaker, CCHouseAlias)
    EndFunction
    ReferenceAlias Property CCHouseAlias  Auto
    ```
- INFO 000D2C[HearthFires.esm] (1): flags=Goodbye resetHours=0
  - SharedInfo: 0CD590:Skyrim.esm<RelationshipMarriageWeddingSharedArgonian>
  - cond: GetIsAliasRef(ReferenceAliasIndex=0) EqualTo 1
  - cond: GetVMQuestVariable(Quest=000DDB:HearthFires.esm<CCHouseQuest>, VariableName=PlayerOwns_CCHouse01) GreaterThanOrEqualTo 1
  - cond: OR GetInFaction(Faction=0042B0:HearthFires.esm<BYOHRelationshipAdoptionFaction>) on Reference[-1] 000014:Skyrim.esm EqualTo 0
  - cond: OR GetVMQuestVariable(Quest=000DDB:HearthFires.esm<CCHouseQuest>, VariableName=HasChildBedroom_CCHouse01) EqualTo 1
  - script: TIF__02000D2C props=[CCHouseAlias=021382:Skyrim.esm<RelationshipMarriageFIN>#alias17]
  - fragment source (TIF__02000D2C):
    ```papyrus
    Scriptname <SCRIPT> Extends TopicInfo Hidden
    Function Fragment_0(ObjectReference akSpeakerRef)
    Actor akSpeaker = akSpeakerRef as Actor
    GetOwningQuest().SetStage(10)
    (GetOwningQuest() as RelationshipMarriageSpouseHouseScript).MoveSpouse(akspeaker, CCHouseAlias)
    EndFunction
    ReferenceAlias Property CCHouseAlias Auto
    ```
- INFO 000D2D[HearthFires.esm], 000D2E[HearthFires.esm], 000D2F[HearthFires.esm] (3): flags=Goodbye, ForceSubtitle resetHours=0
  - SharedInfo: 0CD591:Skyrim.esm<RelationshipMarriageWeddingSharedDrunk>
  - cond: GetIsAliasRef(ReferenceAliasIndex=0) EqualTo 1
  - cond: GetVMQuestVariable(Quest=000DDB:HearthFires.esm<CCHouseQuest>, VariableName=PlayerOwns_CCHouse01) GreaterThanOrEqualTo 1
  - cond: OR GetInFaction(Faction=0042B0:HearthFires.esm<BYOHRelationshipAdoptionFaction>) on Reference[-1] 000014:Skyrim.esm EqualTo 0
  - cond: OR GetVMQuestVariable(Quest=000DDB:HearthFires.esm<CCHouseQuest>, VariableName=HasChildBedroom_CCHouse01) EqualTo 1
  - script: TIF__02000D2D props=[CCHouseAlias=021382:Skyrim.esm<RelationshipMarriageFIN>#alias17]
  - fragment source (TIF__02000D2D):
    ```papyrus
    Scriptname <SCRIPT> Extends TopicInfo Hidden
    Function Fragment_0(ObjectReference akSpeakerRef)
    Actor akSpeaker = akSpeakerRef as Actor
    GetOwningQuest().SetStage(10)
    (GetOwningQuest() as RelationshipMarriageSpouseHouseScript).MoveSpouse(akspeaker, CCHouseAlias)
    EndFunction
    ReferenceAlias Property CCHouseAlias Auto
    ```
- INFO 00034D[kinggathcreations_kallax.esm] (1): flags=Goodbye, ForceSubtitle resetHours=0
  - SharedInfo: 000356:kinggathcreations_kallax.esm<kgcKalx_INFO_Marriage_Kallax_MoveHouse>
  - cond: GetIsAliasRef(ReferenceAliasIndex=0) EqualTo 1
  - cond: GetVMQuestVariable(Quest=000DDB:HearthFires.esm<CCHouseQuest>, VariableName=PlayerOwns_CCHouse01) GreaterThanOrEqualTo 1
  - cond: OR GetInFaction(Faction=0042B0:HearthFires.esm<BYOHRelationshipAdoptionFaction>) on Reference[-1] 000014:Skyrim.esm EqualTo 0
  - cond: OR GetVMQuestVariable(Quest=000DDB:HearthFires.esm<CCHouseQuest>, VariableName=HasChildBedroom_CCHouse01) EqualTo 1
  - script: kgkx_TIF__0A00034D props=[CCHouseAlias=021382:Skyrim.esm<RelationshipMarriageFIN>#alias17]
  - fragment: file=kgkx_TIF__0A00034D begin=. end=kgkx_TIF__0A00034D.Fragment_0 (no source available)

INFO IDs per CC topic:

- `000B75:HearthFires.esm` RelationshipMarriageWeddingCCHouseTopic20: 000DB0, 000DB1, 000DB2, 000DB3, 000DB4, 000DB5, 000DB6, 00033A[kallax]
- `000B76:HearthFires.esm` RelationshipMarriageWeddingCCHouseTopic19: 000DC5, 000DC6, 000DC7, 000DC8, 000DC9, 000DCA, 000DCB, 00033B[kallax]
- `000B77:HearthFires.esm` RelationshipMarriageWeddingCCHouseTopic18: 000CEB, 000CEC, 000CED, 000CEE, 000CEF, 000CF0, 000CF1, 00033C[kallax]
- `000B78:HearthFires.esm` RelationshipMarriageWeddingCCHouseTopic17: 000DA9, 000DAA, 000DAB, 000DAC, 000DAD, 000DAE, 000DAF, 00033D[kallax]
- `000B79:HearthFires.esm` RelationshipMarriageWeddingCCHouseTopic16: 000DBE, 000DBF, 000DC0, 000DC1, 000DC2, 000DC3, 000DC4, 00033E[kallax]
- `000B7A:HearthFires.esm` RelationshipMarriageWeddingCCHouseTopic15: 000CA3, 000CA4, 000CA5, 000CA6, 000CA7, 000CA8, 000CA9, 00033F[kallax]
- `000B7B:HearthFires.esm` RelationshipMarriageWeddingCCHouseTopic14: 000D4B, 000D4C, 000D4D, 000D4E, 000D4F, 000D50, 000D51, 000340[kallax]
- `000B7C:HearthFires.esm` RelationshipMarriageWeddingCCHouseTopic13: 000D14, 000D15, 000D16, 000D17, 000D18, 000D19, 000D1A, 000341[kallax]
- `000B7D:HearthFires.esm` RelationshipMarriageWeddingCCHouseTopic12: 000D0B, 000D0C, 000D0D, 000D0E, 000D0F, 000D10, 000D11, 000342[kallax]
- `000BC1:HearthFires.esm` RelationshipMarriageWeddingCCHouseTopic11: 000D7F, 000D80, 000D81, 000D82, 000D83, 000D84, 000D85, 000343[kallax]
- `000BC4:HearthFires.esm` RelationshipMarriageWeddingCCHouseTopic10: 000D52, 000D53, 000D54, 000D55, 000D56, 000D57, 000D58, 000344[kallax]
- `000BCB:HearthFires.esm` RelationshipMarriageWeddingCCHouseTopic09: 000D22, 000D23, 000D24, 000D25, 000D26, 000D27, 000D28, 000345[kallax]
- `000BD8:HearthFires.esm` RelationshipMarriageWeddingCCHouseTopic08: 000D78, 000D79, 000D7A, 000D7B, 000D7C, 000D7D, 000D7E, 000346[kallax]
- `000BD9:HearthFires.esm` RelationshipMarriageWeddingCCHouseTopic07: 000D70, 000D71, 000D72, 000D73, 000D75, 000D76, 000D77, 000347[kallax]
- `000C1D:HearthFires.esm` RelationshipMarriageWeddingCCHouseTopic06: 000CC6, 000CC7, 000CC8, 000CC9, 000CCA, 000CCB, 000CCC, 000348[kallax]
- `000C42:HearthFires.esm` RelationshipMarriageWeddingCCHouseTopic05: 000D69, 000D6A, 000D6B, 000D6C, 000D6D, 000D6E, 000D6F, 000349[kallax]
- `000C43:HearthFires.esm` RelationshipMarriageWeddingCCHouseTopic04: 000C98, 000C99, 000C9A, 000C9B, 000C9C, 000C9D, 000C9E, 00034A[kallax]
- `000C56:HearthFires.esm` RelationshipMarriageWeddingCCHouseTopic03: 000C89, 000C8A, 000C8B, 000C8C, 000C8D, 000C8E, 000C8F, 00034B[kallax]
- `000C57:HearthFires.esm` RelationshipMarriageWeddingCCHouseTopic02: 000CFB, 000CFC, 000CFD, 000CFE, 000CFF, 000D00, 000D01, 00034C[kallax]
- `000C58:HearthFires.esm` RelationshipMarriageWeddingCCHouseTopic01: 000D29, 000D2A, 000D2B, 000D2C, 000D2D, 000D2E, 000D2F, 00034D[kallax]

#### Post-wedding blocking topic `02E118` and the adoption variants `003D71`, `003D72`

`003D71` and `003D72` are **topics** (`HearthFires.esm`), not INFOs; the matching INFOs in `Dawnguard.esm` with the same local IDs are unrelated records. `003D71`
(`RelationshipMarriageCeremonyPostLoveInterestBlockingWithAdoptionTopic`) and `003D72` (`RelationshipMarriageAdoptionLimiterTopic`) sit in branch `003F71`. `02E118`'s own INFOs carry
`OR GetInFaction(BYOHRelationshipAdoptionFaction) == 0` (on the player), so for a player with children they do not play; INFOs `0CD60D` and `0CD610` appear under `02E118` in `Skyrim.esm` and under
`003D71` in `HearthFires.esm` (HearthFires re-parents them, so they are effectively `003D71`'s: reasoned from the two placements). `003D71`'s INFO has flag `InvisibleContinue` and links to `003D72`,
whose INFOs link to every house topic except the player-house topic `0C57DF`.

#### 02E118 => 02E118:Skyrim.esm <RelationshipMarriagePostWeddingLoveInterestBlockingTopic> DialogTopicBinary chain=Skyrim.esm>Dawnguard.esm>HearthFires.esm>kinggathcreations_kallax.esm
- HDR[Skyrim.esm] name='RelationshipMarriagePostWeddingLoveInterestBlockingTopic' quest=021382:Skyrim.esm<RelationshipMarriageFIN> branch=02E436:Skyrim.esm<RelationshipMarriageCeremonyPostLoveInterestBlocking> priority=90 topicFlags=0 category=Topic subtype=Custom subtypeName=CUST infosHere=7
- HDR[Dawnguard.esm] name='' quest=021382:Skyrim.esm<RelationshipMarriageFIN> branch=02E436:Skyrim.esm<RelationshipMarriageCeremonyPostLoveInterestBlocking> priority=90 topicFlags=0 category=Topic subtype=Custom subtypeName=CUST infosHere=0
- HDR[HearthFires.esm] name='' quest=021382:Skyrim.esm<RelationshipMarriageFIN> branch=02E436:Skyrim.esm<RelationshipMarriageCeremonyPostLoveInterestBlocking> priority=90 topicFlags=0 category=Topic subtype=Custom subtypeName=CUST infosHere=7
- HDR[kinggathcreations_kallax.esm] name='' quest=Null branch=Null priority=0 topicFlags=0 category=Topic subtype=Custom subtypeName=     infosHere=1

- INFO 02E11A[Skyrim.esm>HearthFires.esm], 0CD60C[Skyrim.esm>HearthFires.esm], 0CD60E[Skyrim.esm>HearthFires.esm], 0CD611[Skyrim.esm>HearthFires.esm], 003E62[HearthFires.esm], 003E5F[HearthFires.esm] (6): flags=0 resetHours=0
  - resp#1 [Happy/50] "" script=''
  - cond: GetStageDone(Quest=07404E:Skyrim.esm<RelationshipMarriageWedding>, Stage=100) EqualTo 1
  - cond: GetStageDone(Quest=07404E:Skyrim.esm<RelationshipMarriageWedding>, Stage=200) EqualTo 0
  - cond: GetStageDone(Quest=021382:Skyrim.esm<RelationshipMarriageFIN>, Stage=10) EqualTo 0
  - cond: GetIsAliasRef(ReferenceAliasIndex=0) EqualTo 1
  - cond: OR GetInFaction(Faction=0042B0:HearthFires.esm<BYOHRelationshipAdoptionFaction>) on Reference[-1] 000014:Skyrim.esm EqualTo 0
  - linkTo: 0C57E5:Skyrim.esm<RelationshipMarriageWeddingHouseSolitude>
  - linkTo: 0C57E3:Skyrim.esm<RelationshipMarriageWeddingHouseWindhelm>
  - linkTo: 0C57E2:Skyrim.esm<RelationshipMarriageWeddingMarkarthHouse>
  - linkTo: 0C57E1:Skyrim.esm<RelationshipMarriageWeddingRiftenHouse>
  - linkTo: 0C57E0:Skyrim.esm<RelationshipMarriageWeddingWhiterunHouse>
  - linkTo: 0C57DF:Skyrim.esm<RelationshipMarriageWeddingSpouseHouse>
  - linkTo: 003D6E:HearthFires.esm<RelationshipMarriageWeddingFalkreathHouse>
  - linkTo: 003D6F:HearthFires.esm<RelationshipMarriageWeddingHjaalmarchHouse>
  - linkTo: 003D70:HearthFires.esm<RelationshipMarriageWeddingPaleHouse>
  - linkTo: 000C58:HearthFires.esm<RelationshipMarriageWeddingCCHouseTopic01>
  - linkTo: 000C57:HearthFires.esm<RelationshipMarriageWeddingCCHouseTopic02>
  - linkTo: 000C56:HearthFires.esm<RelationshipMarriageWeddingCCHouseTopic03>
  - linkTo: 000C43:HearthFires.esm<RelationshipMarriageWeddingCCHouseTopic04>
  - linkTo: 000C42:HearthFires.esm<RelationshipMarriageWeddingCCHouseTopic05>
  - linkTo: 000C1D:HearthFires.esm<RelationshipMarriageWeddingCCHouseTopic06>
  - linkTo: 000BD9:HearthFires.esm<RelationshipMarriageWeddingCCHouseTopic07>
  - linkTo: 000BD8:HearthFires.esm<RelationshipMarriageWeddingCCHouseTopic08>
  - linkTo: 000BCB:HearthFires.esm<RelationshipMarriageWeddingCCHouseTopic09>
  - linkTo: 000BC4:HearthFires.esm<RelationshipMarriageWeddingCCHouseTopic10>
  - linkTo: 000BC1:HearthFires.esm<RelationshipMarriageWeddingCCHouseTopic11>
  - linkTo: 000B7D:HearthFires.esm<RelationshipMarriageWeddingCCHouseTopic12>
  - linkTo: 000B7C:HearthFires.esm<RelationshipMarriageWeddingCCHouseTopic13>
  - linkTo: 000B7B:HearthFires.esm<RelationshipMarriageWeddingCCHouseTopic14>
  - linkTo: 000B7A:HearthFires.esm<RelationshipMarriageWeddingCCHouseTopic15>
  - linkTo: 000B79:HearthFires.esm<RelationshipMarriageWeddingCCHouseTopic16>
  - linkTo: 000B78:HearthFires.esm<RelationshipMarriageWeddingCCHouseTopic17>
  - linkTo: 000B77:HearthFires.esm<RelationshipMarriageWeddingCCHouseTopic18>
  - linkTo: 000B76:HearthFires.esm<RelationshipMarriageWeddingCCHouseTopic19>
  - linkTo: 000B75:HearthFires.esm<RelationshipMarriageWeddingCCHouseTopic20>
  - script: TIF__0002E11A props=[]
  - fragment source (TIF__0002E11A):
    ```papyrus
    Scriptname <SCRIPT> Extends TopicInfo Hidden
    Function Fragment_0(ObjectReference akSpeakerRef)
    Actor akSpeaker = akSpeakerRef as Actor
    GetOwningQuest().SetStage(5)
    EndFunction
    ```
- INFO 0CD60D[Skyrim.esm>HearthFires.esm], 0CD610[Skyrim.esm>HearthFires.esm] (2): flags=InvisibleContinue resetHours=0
  - resp#1 [Happy/50] "" script=''
  - cond: GetInFaction(Faction=0042B0:HearthFires.esm<BYOHRelationshipAdoptionFaction>) on Reference[-1] 000014:Skyrim.esm EqualTo 1
  - cond: GetStageDone(Quest=07404E:Skyrim.esm<RelationshipMarriageWedding>, Stage=100) EqualTo 1
  - cond: GetStageDone(Quest=07404E:Skyrim.esm<RelationshipMarriageWedding>, Stage=200) EqualTo 0
  - cond: GetStageDone(Quest=021382:Skyrim.esm<RelationshipMarriageFIN>, Stage=10) EqualTo 0
  - cond: GetIsAliasRef(ReferenceAliasIndex=0) EqualTo 1
  - linkTo: 003D72:HearthFires.esm<RelationshipMarriageAdoptionLimiterTopic>
  - script: TIF__000CD60D props=[]
  - fragment source (TIF__000CD60D):
    ```papyrus
    Scriptname <SCRIPT> Extends TopicInfo Hidden
    Function Fragment_0(ObjectReference akSpeakerRef)
    Actor akSpeaker = akSpeakerRef as Actor
    GetOwningQuest().SetStage(5)
    EndFunction
    ```
- INFO 0CD60F[Skyrim.esm>HearthFires.esm] (1): flags=0 resetHours=0
  - resp#1 [Happy/50] "" script=''
  - cond: GetStageDone(Quest=07404E:Skyrim.esm<RelationshipMarriageWedding>, Stage=100) EqualTo 1
  - cond: GetStageDone(Quest=07404E:Skyrim.esm<RelationshipMarriageWedding>, Stage=200) EqualTo 0
  - cond: GetStageDone(Quest=021382:Skyrim.esm<RelationshipMarriageFIN>, Stage=10) EqualTo 0
  - cond: GetIsAliasRef(ReferenceAliasIndex=0) EqualTo 1
  - cond: OR GetInFaction(Faction=0042B0:HearthFires.esm<BYOHRelationshipAdoptionFaction>) on Reference[-1] 000014:Skyrim.esm EqualTo 0
  - linkTo: 0C57E5:Skyrim.esm<RelationshipMarriageWeddingHouseSolitude>
  - linkTo: 0C57E3:Skyrim.esm<RelationshipMarriageWeddingHouseWindhelm>
  - linkTo: 0C57E2:Skyrim.esm<RelationshipMarriageWeddingMarkarthHouse>
  - linkTo: 0C57E1:Skyrim.esm<RelationshipMarriageWeddingRiftenHouse>
  - linkTo: 0C57E0:Skyrim.esm<RelationshipMarriageWeddingWhiterunHouse>
  - linkTo: 0C57DF:Skyrim.esm<RelationshipMarriageWeddingSpouseHouse>
  - linkTo: 003D6E:HearthFires.esm<RelationshipMarriageWeddingFalkreathHouse>
  - linkTo: 003D6F:HearthFires.esm<RelationshipMarriageWeddingHjaalmarchHouse>
  - linkTo: 003D70:HearthFires.esm<RelationshipMarriageWeddingPaleHouse>
  - linkTo: 000C58:HearthFires.esm<RelationshipMarriageWeddingCCHouseTopic01>
  - linkTo: 000C57:HearthFires.esm<RelationshipMarriageWeddingCCHouseTopic02>
  - linkTo: 000C56:HearthFires.esm<RelationshipMarriageWeddingCCHouseTopic03>
  - linkTo: 000C43:HearthFires.esm<RelationshipMarriageWeddingCCHouseTopic04>
  - linkTo: 000C42:HearthFires.esm<RelationshipMarriageWeddingCCHouseTopic05>
  - linkTo: 000C1D:HearthFires.esm<RelationshipMarriageWeddingCCHouseTopic06>
  - linkTo: 000BD9:HearthFires.esm<RelationshipMarriageWeddingCCHouseTopic07>
  - linkTo: 000BD8:HearthFires.esm<RelationshipMarriageWeddingCCHouseTopic08>
  - linkTo: 000BCB:HearthFires.esm<RelationshipMarriageWeddingCCHouseTopic09>
  - linkTo: 000BC4:HearthFires.esm<RelationshipMarriageWeddingCCHouseTopic10>
  - linkTo: 000BC1:HearthFires.esm<RelationshipMarriageWeddingCCHouseTopic11>
  - linkTo: 000B7D:HearthFires.esm<RelationshipMarriageWeddingCCHouseTopic12>
  - linkTo: 000B7C:HearthFires.esm<RelationshipMarriageWeddingCCHouseTopic13>
  - linkTo: 000B7B:HearthFires.esm<RelationshipMarriageWeddingCCHouseTopic14>
  - linkTo: 000B7A:HearthFires.esm<RelationshipMarriageWeddingCCHouseTopic15>
  - linkTo: 000B79:HearthFires.esm<RelationshipMarriageWeddingCCHouseTopic16>
  - linkTo: 000B78:HearthFires.esm<RelationshipMarriageWeddingCCHouseTopic17>
  - linkTo: 000B77:HearthFires.esm<RelationshipMarriageWeddingCCHouseTopic18>
  - linkTo: 000B76:HearthFires.esm<RelationshipMarriageWeddingCCHouseTopic19>
  - linkTo: 000B75:HearthFires.esm<RelationshipMarriageWeddingCCHouseTopic20>
  - script: TIF__000CD60F props=[]
  - fragment source (TIF__000CD60F):
    ```papyrus
    Scriptname <SCRIPT> Extends TopicInfo Hidden
    Function Fragment_1(ObjectReference akSpeakerRef)
    Actor akSpeaker = akSpeakerRef as Actor
    GetOwningQuest().SetStage(5)
    EndFunction
    ```
- INFO 000314[kinggathcreations_kallax.esm] (1): flags=0 resetHours=0
  - SharedInfo: 008F3A:kinggathcreations_kallax.esm<kgcKalx_INFO_Marriage_Kallax_YouAndIAreWed>
  - cond: GetStageDone(Quest=07404E:Skyrim.esm<RelationshipMarriageWedding>, Stage=100) EqualTo 1
  - cond: GetStageDone(Quest=07404E:Skyrim.esm<RelationshipMarriageWedding>, Stage=200) EqualTo 0
  - cond: GetStageDone(Quest=021382:Skyrim.esm<RelationshipMarriageFIN>, Stage=10) EqualTo 0
  - cond: GetIsAliasRef(ReferenceAliasIndex=0) EqualTo 1
  - linkTo: 0C57E5:Skyrim.esm<RelationshipMarriageWeddingHouseSolitude>
  - linkTo: 0C57E3:Skyrim.esm<RelationshipMarriageWeddingHouseWindhelm>
  - linkTo: 0C57E2:Skyrim.esm<RelationshipMarriageWeddingMarkarthHouse>
  - linkTo: 0C57E1:Skyrim.esm<RelationshipMarriageWeddingRiftenHouse>
  - linkTo: 0C57E0:Skyrim.esm<RelationshipMarriageWeddingWhiterunHouse>
  - linkTo: 0C57DF:Skyrim.esm<RelationshipMarriageWeddingSpouseHouse>
  - linkTo: 003D6E:HearthFires.esm<RelationshipMarriageWeddingFalkreathHouse>
  - linkTo: 003D6F:HearthFires.esm<RelationshipMarriageWeddingHjaalmarchHouse>
  - linkTo: 003D70:HearthFires.esm<RelationshipMarriageWeddingPaleHouse>
  - linkTo: 000C58:HearthFires.esm<RelationshipMarriageWeddingCCHouseTopic01>
  - linkTo: 000C57:HearthFires.esm<RelationshipMarriageWeddingCCHouseTopic02>
  - linkTo: 000C56:HearthFires.esm<RelationshipMarriageWeddingCCHouseTopic03>
  - linkTo: 000C43:HearthFires.esm<RelationshipMarriageWeddingCCHouseTopic04>
  - linkTo: 000C42:HearthFires.esm<RelationshipMarriageWeddingCCHouseTopic05>
  - linkTo: 000C1D:HearthFires.esm<RelationshipMarriageWeddingCCHouseTopic06>
  - linkTo: 000BD9:HearthFires.esm<RelationshipMarriageWeddingCCHouseTopic07>
  - linkTo: 000BD8:HearthFires.esm<RelationshipMarriageWeddingCCHouseTopic08>
  - linkTo: 000BCB:HearthFires.esm<RelationshipMarriageWeddingCCHouseTopic09>
  - linkTo: 000BC4:HearthFires.esm<RelationshipMarriageWeddingCCHouseTopic10>
  - linkTo: 000BC1:HearthFires.esm<RelationshipMarriageWeddingCCHouseTopic11>
  - linkTo: 000B7D:HearthFires.esm<RelationshipMarriageWeddingCCHouseTopic12>
  - linkTo: 000B7C:HearthFires.esm<RelationshipMarriageWeddingCCHouseTopic13>
  - linkTo: 000B7B:HearthFires.esm<RelationshipMarriageWeddingCCHouseTopic14>
  - linkTo: 000B7A:HearthFires.esm<RelationshipMarriageWeddingCCHouseTopic15>
  - linkTo: 000B79:HearthFires.esm<RelationshipMarriageWeddingCCHouseTopic16>
  - linkTo: 000B78:HearthFires.esm<RelationshipMarriageWeddingCCHouseTopic17>
  - linkTo: 000B77:HearthFires.esm<RelationshipMarriageWeddingCCHouseTopic18>
  - linkTo: 000B76:HearthFires.esm<RelationshipMarriageWeddingCCHouseTopic19>
  - linkTo: 000B75:HearthFires.esm<RelationshipMarriageWeddingCCHouseTopic20>
  - script: kgkx_TIF__0A000314 props=[]
  - fragment: file=kgkx_TIF__0A000314 begin=kgkx_TIF__0A000314.Fragment_0 end=kgkx_TIF__0A000314.Fragment_1 (no source available)

#### 003D71 => 003D71:HearthFires.esm <RelationshipMarriageCeremonyPostLoveInterestBlockingWithAdoptionTopic> DialogTopicBinary chain=HearthFires.esm
- HDR[HearthFires.esm] name='' quest=021382:Skyrim.esm<RelationshipMarriageFIN> branch=003F71:HearthFires.esm<RelationshipMarriageCeremonyPostLoveInterestBlockingWithAdoption> priority=50 topicFlags=0 category=Topic subtype=Custom subtypeName=CUST infosHere=5

- INFO 0CD610[Skyrim.esm>HearthFires.esm], 003E31[HearthFires.esm], 003E32[HearthFires.esm], 0CD60D[Skyrim.esm>HearthFires.esm], 01819F[HearthFires.esm] (5): flags=InvisibleContinue resetHours=0
  - resp#1 [Happy/50] "" script=''
  - cond: GetInFaction(Faction=0042B0:HearthFires.esm<BYOHRelationshipAdoptionFaction>) on Reference[-1] 000014:Skyrim.esm EqualTo 1
  - cond: GetStageDone(Quest=07404E:Skyrim.esm<RelationshipMarriageWedding>, Stage=100) EqualTo 1
  - cond: GetStageDone(Quest=07404E:Skyrim.esm<RelationshipMarriageWedding>, Stage=200) EqualTo 0
  - cond: GetStageDone(Quest=021382:Skyrim.esm<RelationshipMarriageFIN>, Stage=10) EqualTo 0
  - cond: GetIsAliasRef(ReferenceAliasIndex=0) EqualTo 1
  - linkTo: 003D72:HearthFires.esm<RelationshipMarriageAdoptionLimiterTopic>
  - script: TIF__000CD610 props=[]
  - fragment source (TIF__000CD610):
    ```papyrus
    Scriptname <SCRIPT> Extends TopicInfo Hidden
    Function Fragment_0(ObjectReference akSpeakerRef)
    Actor akSpeaker = akSpeakerRef as Actor
    GetOwningQuest().SetStage(5)
    EndFunction
    ```

#### 003D72 => 003D72:HearthFires.esm <RelationshipMarriageAdoptionLimiterTopic> DialogTopicBinary chain=HearthFires.esm
- HDR[HearthFires.esm] name='' quest=021382:Skyrim.esm<RelationshipMarriageFIN> branch=003F71:HearthFires.esm<RelationshipMarriageCeremonyPostLoveInterestBlockingWithAdoption> priority=50 topicFlags=0 category=Topic subtype=Custom subtypeName=CUST infosHere=4

- INFO 003EBF[HearthFires.esm], 003EBA[HearthFires.esm], 003EBB[HearthFires.esm], 003EBC[HearthFires.esm] (4): flags=0 resetHours=0
  - resp#1 [Neutral/50] "" script=''
  - cond: GetIsAliasRef(ReferenceAliasIndex=0) EqualTo 1
  - linkTo: 0C57E5:Skyrim.esm<RelationshipMarriageWeddingHouseSolitude>
  - linkTo: 0C57E3:Skyrim.esm<RelationshipMarriageWeddingHouseWindhelm>
  - linkTo: 0C57E2:Skyrim.esm<RelationshipMarriageWeddingMarkarthHouse>
  - linkTo: 0C57E1:Skyrim.esm<RelationshipMarriageWeddingRiftenHouse>
  - linkTo: 0C57E0:Skyrim.esm<RelationshipMarriageWeddingWhiterunHouse>
  - linkTo: 003D6E:HearthFires.esm<RelationshipMarriageWeddingFalkreathHouse>
  - linkTo: 003D6F:HearthFires.esm<RelationshipMarriageWeddingHjaalmarchHouse>
  - linkTo: 003D70:HearthFires.esm<RelationshipMarriageWeddingPaleHouse>
  - linkTo: 000C58:HearthFires.esm<RelationshipMarriageWeddingCCHouseTopic01>
  - linkTo: 000C57:HearthFires.esm<RelationshipMarriageWeddingCCHouseTopic02>
  - linkTo: 000C56:HearthFires.esm<RelationshipMarriageWeddingCCHouseTopic03>
  - linkTo: 000C43:HearthFires.esm<RelationshipMarriageWeddingCCHouseTopic04>
  - linkTo: 000C42:HearthFires.esm<RelationshipMarriageWeddingCCHouseTopic05>
  - linkTo: 000C1D:HearthFires.esm<RelationshipMarriageWeddingCCHouseTopic06>
  - linkTo: 000BD9:HearthFires.esm<RelationshipMarriageWeddingCCHouseTopic07>
  - linkTo: 000BD8:HearthFires.esm<RelationshipMarriageWeddingCCHouseTopic08>
  - linkTo: 000BCB:HearthFires.esm<RelationshipMarriageWeddingCCHouseTopic09>
  - linkTo: 000BC4:HearthFires.esm<RelationshipMarriageWeddingCCHouseTopic10>
  - linkTo: 000BC1:HearthFires.esm<RelationshipMarriageWeddingCCHouseTopic11>
  - linkTo: 000B7D:HearthFires.esm<RelationshipMarriageWeddingCCHouseTopic12>
  - linkTo: 000B7C:HearthFires.esm<RelationshipMarriageWeddingCCHouseTopic13>
  - linkTo: 000B7B:HearthFires.esm<RelationshipMarriageWeddingCCHouseTopic14>
  - linkTo: 000B7A:HearthFires.esm<RelationshipMarriageWeddingCCHouseTopic15>
  - linkTo: 000B79:HearthFires.esm<RelationshipMarriageWeddingCCHouseTopic16>
  - linkTo: 000B78:HearthFires.esm<RelationshipMarriageWeddingCCHouseTopic17>
  - linkTo: 000B77:HearthFires.esm<RelationshipMarriageWeddingCCHouseTopic18>
  - linkTo: 000B76:HearthFires.esm<RelationshipMarriageWeddingCCHouseTopic19>
  - linkTo: 000B75:HearthFires.esm<RelationshipMarriageWeddingCCHouseTopic20>


## P1-5 Wedding scene `074791` (`RelationshipMarriageWeddingSceneView`)

- Quest `07404E`. Vow line INFO `07478E` ("I do. Now and forever.", Happy, script note "reciting wedding vows", **no conditions**, no fragment) is the only INFO of topic `074785`
  (no EditorID, quest `07404E`).
- Scene action `Index 9` (list position 8): actor ID 0 (the `LoveInterest` alias), `Flags FaceTarget`, `StartPhase 8`, `EndPhase 8`, topic `074785`, headtrack actor 1 (priest).
- **Phase 8** (list index 8, name "Set Stage 30 on complete"): completion condition `IsSceneActionComplete(074791, SceneActionIndex=9) == 1`; the phase fragment with `Index 8` runs `Fragment_1` on completion (`GetOwningQuest().setstage(30)`).
  Phase 9 ("Priest Forcegreet phase") completes on action 8 (the Maramal force-greet package) and scene `OnEnd` runs `Fragment_0` (`if stage < 100: SetStage(150)`).
  Phase 1 ("Complete when player arrives, set stage 20") completes on `GetDistance(player, ...) <= 1000`, fragment `Fragment_2` sets stage 20.
- Phases have only name, start/completion conditions and editor width: **no timer or timeout** exists in phases 0-9 (USSEP adds action 30 with `TimerSeconds 0.35` in a new phase 10).
- So the phase waits on the vow line finishing. A voiceless line plays on a timed subtitle in the engine, so the phase should complete without audio. *Reasoned, unverified:* confirm in the play test (spec "Unverified" list). If it stalls, the vow voice file is mandatory; the spec already ships it.
- Scene actors are all `DeathEnd, CombatEnd, DialoguePause`; the player actor (ID 14) travels to the altar (`MarriageWeddingPlayerTraveltoAltarPackage`).



## P1-6 Cooking topic `0C6446`

#### 0C6446 => 0C6446:Skyrim.esm <RelationshipMarriageFINCookingTopic> DialogTopicBinary chain=Skyrim.esm>kinggathcreations_kallax.esm
- HDR[Skyrim.esm] name='Would you mind cooking something for me?' quest=021382:Skyrim.esm<RelationshipMarriageFIN> branch=0C646F:Skyrim.esm<RelationshipMarriageFINCooking> priority=40 topicFlags=0 category=Topic subtype=Custom subtypeName=CUST infosHere=7
- HDR[kinggathcreations_kallax.esm] name='' quest=Null branch=Null priority=0 topicFlags=0 category=Topic subtype=Custom subtypeName=     infosHere=1

- INFO 0C6447, 0CD57D, 0CD57E, 0CD581, 0CD587, 0CD58B, 0CD58C (7): flags=0 resetHours=24
  - resp#1 [Happy/50] "Here, this is fresh. I'll have another meal ready tomorrow." script=''
  - cond: GetIsAliasRef(ReferenceAliasIndex=0) EqualTo 1
  - script: TIF__000C6447 props=[LItemIngredientFoodPrepared=087135:Skyrim.esm<LItemIngredientFoodPrepared>, FoodMarriageMeal=0CD614:Skyrim.esm<FoodMarriageMeal>]
  - fragment source (TIF__000C6447):
    ```papyrus
    Scriptname <SCRIPT> Extends TopicInfo Hidden
    Function Fragment_0(ObjectReference akSpeakerRef)
    Actor akSpeaker = akSpeakerRef as Actor
    Game.GetPlayer().AddItem(FoodMarriageMeal)
    EndFunction
    LeveledItem Property LItemIngredientFoodPrepared  Auto
    Potion Property FoodMarriageMeal  Auto
    ```
- INFO 000325[kinggathcreations_kallax.esm] (1): flags=0 resetHours=24
  - resp#1 [Happy/50] "Of course! A nourishing meal, freshly prepared with shelfy love!" script=''
  - cond: GetIsAliasRef(ReferenceAliasIndex=0) EqualTo 1
  - script: kgkx_TIF__0A000325 props=[FoodMarriageMeal=0CD614:Skyrim.esm<FoodMarriageMeal>, LItemIngredientFoodPrepared=087135:Skyrim.esm<LItemIngredientFoodPrepared>]
  - fragment: file=kgkx_TIF__0A000325 begin=. end=kgkx_TIF__0A000325.Fragment_0 (no source available)

- The daily limit is **not** in the fragment: every cooking INFO has the reset field (`resetHours`) 24 and no `SayOnce` flag. Our INFO copies `resetHours = 24`.
- The fragment (End slot, `Fragment_0`) is `Game.GetPlayer().AddItem(FoodMarriageMeal)`; properties `FoodMarriageMeal` = `Skyrim.esm:0CD614` (Potion) and `LItemIngredientFoodPrepared` = `Skyrim.esm:087135` (unused by the code).
- Topic header: quest FIN, branch `0C646F` (`RelationshipMarriageFINCooking`), priority 40, player topic "Would you mind cooking something for me?". Update.esm and HearthFires.esm do not touch it (Kallax adds one INFO).


## P1-7 FIN hello `02137B`

#### 02137B => 02137B:Skyrim.esm <> DialogTopicBinary chain=Skyrim.esm>Dawnguard.esm>HearthFires.esm
- HDR[Skyrim.esm] name='' quest=021382:Skyrim.esm<RelationshipMarriageFIN> branch=Null priority=50 topicFlags=0 category=Misc subtype=RechargeExit subtypeName=HELO infosHere=21
- HDR[Dawnguard.esm] name='' quest=021382:Skyrim.esm<RelationshipMarriageFIN> branch=Null priority=50 topicFlags=0 category=Misc subtype=RechargeExit subtypeName=HELO infosHere=0
- HDR[HearthFires.esm] name='' quest=021382:Skyrim.esm<RelationshipMarriageFIN> branch=Null priority=50 topicFlags=0 category=Misc subtype=Hello subtypeName=HELO infosHere=7

- INFO 0479F5[Skyrim.esm>HearthFires.esm], 0CCD5A[Skyrim.esm>HearthFires.esm], 0CCD5B[Skyrim.esm>HearthFires.esm], 0CCD5C[Skyrim.esm>HearthFires.esm], 0CCD5D[Skyrim.esm>HearthFires.esm], 0CCD5E[Skyrim.esm>HearthFires.esm], 0CCD5F[Skyrim.esm>HearthFires.esm] (7): flags=SayOnce resetHours=0
  - resp#1 [Happy/50] "" script=''
  - cond: GetRelationshipRank(TargetNpc=000014:Skyrim.esm) EqualTo 4
  - cond: GetIsAliasRef(ReferenceAliasIndex=0) EqualTo 1
  - cond: OR GetInCurrentLoc(Location=05E0FD:Skyrim.esm<RiftenHoneysideLocation>) EqualTo 1
  - cond: OR GetInCurrentLoc(Location=01F313:Skyrim.esm<MarkarthVlindrelHallLocation>) EqualTo 1
  - cond: OR GetInCurrentLoc(Location=01F86F:Skyrim.esm<WhiterunBreezehomeLocation>) EqualTo 1
  - cond: OR GetInCurrentLoc(Location=020555:Skyrim.esm<WindhelmHjerimLocation>) EqualTo 1
  - cond: OR GetInCurrentLoc(Location=020098:Skyrim.esm<SolitudeProudspireManorLocation>) EqualTo 1
  - script: BYOH_TIF__000479F5 props=[]
  - fragment source (BYOH_TIF__000479F5):
    ```papyrus
    Scriptname <SCRIPT> Extends TopicInfo Hidden
    Function Fragment_0(ObjectReference akSpeakerRef)
    Actor akSpeaker = akSpeakerRef as Actor
    EndFunction
    ```
- INFO 0C5D0B, 0CCD60, 0CCD61, 0CCD62, 0CCD63, 0CCD64, 0CCD65 (7): flags=0 resetHours=0.49988556
  - resp#1 [Happy/50] "Hello, my love. Back from some adventure I bet." script=''
  - cond: GetIsAliasRef(ReferenceAliasIndex=0) EqualTo 1
- INFO 0C644A, 0CCD66, 0CCD67, 0CCD68, 0CCD69, 0CCD6A, 0CCD6B (7): flags=0 resetHours=0
  - resp#1 [Happy/50] "Yes, my love? What do you need?" script=''
  - cond: GetIsAliasRef(ReferenceAliasIndex=0) EqualTo 1

- Winning header: `HearthFires.esm` (Dawnguard's override is empty). Skyrim.esm lists 21 INFOs; HearthFires re-publishes the seven store announcements with five house-location conditions.
- **Store announcements** (leave out): `0479F5`, `0CCD5A`-`0CCD5F` (`SayOnce`, `GetRelationshipRank(Player) == 4`, `OR GetInCurrentLoc` of Honeyside, Vlindrel Hall, Breezehome, Hjerim, Proudspire Manor; fragments `BYOH_TIF__000479F5` / `BYOH_TIF__000CCD5A`-`5F`, which are empty).
- **Greetings** (mirror): `0C5D0B` and its variants `0CCD60`-`0CCD65` (reset about 0.5, "Hello, my love. Back from some adventure I bet."), and `0C644A` with `0CCD66`-`0CCD6B` (no reset, "Yes, my love? What do you need?"). Their only non-voice condition is `GetIsAliasRef(0) == 1`.


## P1-9 Conditions of the vanilla INFOs the spec mirrors

Each listing below includes every INFO of the topic (grouped); the INFO to mirror is named in the heading. The voice-type condition is dropped in every case.
`USSEP` changes some of them (next section).

#### Courting hello `026AF5` (INFOs `026B5B` engaged and `0CD87B` booked)

#### 026AF5 => 026AF5:Skyrim.esm <> DialogTopicBinary chain=Skyrim.esm>Dragonborn.esm
- HDR[Skyrim.esm] name='' quest=074793:Skyrim.esm<RelationshipMarriage> branch=Null priority=50 topicFlags=0 category=Misc subtype=RechargeExit subtypeName=HELO infosHere=22
- HDR[Dragonborn.esm] name='' quest=074793:Skyrim.esm<RelationshipMarriage> branch=Null priority=50 topicFlags=0 category=Misc subtype=Hello subtypeName=HELO infosHere=23

- INFO 075CA3[Skyrim.esm>Dragonborn.esm] (1): flags=0 resetHours=0.49988556
  - resp#1 [Anger/50] "" script=''
  - cond: IsInDialogueWithPlayer() EqualTo 1
  - cond: GetStageDone(Quest=07404E:Skyrim.esm<RelationshipMarriageWedding>, Stage=200) EqualTo 1
  - cond: GetIsAliasRef(ReferenceAliasIndex=2) EqualTo 1
- INFO 026B3E[Skyrim.esm>Dragonborn.esm], 0CD86F[Skyrim.esm>Dragonborn.esm], 0CD870[Skyrim.esm>Dragonborn.esm], 0CD871[Skyrim.esm>Dragonborn.esm], 0CD872[Skyrim.esm>Dragonborn.esm], 0CD873[Skyrim.esm>Dragonborn.esm], 0CD874[Skyrim.esm>Dragonborn.esm] (7): flags=0 resetHours=0.49988556
  - resp#1 [Surprise/50] "" script='noticing a person wearing jewelry that signals they're looking for a spouse'
  - cond: GetQuestRunning(Quest=07404E:Skyrim.esm<RelationshipMarriageWedding>) EqualTo 0
  - cond: GetStageDone(Quest=074793:Skyrim.esm<RelationshipMarriage>, Stage=10) EqualTo 1
  - cond: GetInFaction(Faction=0FF7F3:Skyrim.esm<MarriageAskedFaction>) EqualTo 0
  - cond: IsInDialogueWithPlayer() EqualTo 1
  - cond: GetEquipped(ItemOrList=0C891B:Skyrim.esm<ReligiousMaraLove>) on Target[-1] EqualTo 1
  - cond: GetRelationshipRank(TargetNpc=Null) GreaterThanOrEqualTo 1
  - cond: GetInFaction(Faction=019809:Skyrim.esm<PotentialMarriageFaction>) EqualTo 1
  - script: TIF__00026B3E props=[]
  - fragment source (TIF__00026B3E):
    ```papyrus
    Scriptname <SCRIPT> Extends TopicInfo Hidden
    Function Fragment_0(ObjectReference akSpeakerRef)
    Actor akSpeaker = akSpeakerRef as Actor
    EndFunction
    ```
- INFO 026B5B[Skyrim.esm>Dragonborn.esm], 0CD875[Skyrim.esm>Dragonborn.esm], 0CD876[Skyrim.esm>Dragonborn.esm], 0CD877[Skyrim.esm>Dragonborn.esm], 0CD878[Skyrim.esm>Dragonborn.esm], 0CD879[Skyrim.esm>Dragonborn.esm], 0CD87A[Skyrim.esm>Dragonborn.esm] (7): flags=0 resetHours=0.49988556
  - resp#1 [Happy/50] "" script='discussing the wedding with your fiance'
  - cond: GetStageDone(Quest=074793:Skyrim.esm<RelationshipMarriage>, Stage=30) EqualTo 0
  - cond: GetStageDone(Quest=074793:Skyrim.esm<RelationshipMarriage>, Stage=20) EqualTo 1
  - cond: GetIsAliasRef(ReferenceAliasIndex=0) EqualTo 1
- INFO 0CD87B[Skyrim.esm>Dragonborn.esm] (1): flags=0 resetHours=0.49988556
  - resp#1 [Happy/50] "" script='discussing the wedding with your fiance'
  - cond: IsInDialogueWithPlayer() EqualTo 1
  - cond: GetStageDone(Quest=074793:Skyrim.esm<RelationshipMarriage>, Stage=100) EqualTo 0
  - cond: GetStageDone(Quest=07404E:Skyrim.esm<RelationshipMarriageWedding>, Stage=10) EqualTo 0
  - cond: GetStageDone(Quest=074793:Skyrim.esm<RelationshipMarriage>, Stage=30) EqualTo 1
  - cond: GetIsAliasRef(ReferenceAliasIndex=0) EqualTo 1
- INFO 0CD87C[Skyrim.esm>Dragonborn.esm], 0CD87D[Skyrim.esm>Dragonborn.esm], 0CD87E[Skyrim.esm>Dragonborn.esm], 0CD87F[Skyrim.esm>Dragonborn.esm], 0CD880[Skyrim.esm>Dragonborn.esm], 0CD881[Skyrim.esm>Dragonborn.esm] (6): flags=0 resetHours=0.49988556
  - resp#1 [Happy/50] "" script='discussing the wedding with your fiance'
  - cond: GetStageDone(Quest=07404E:Skyrim.esm<RelationshipMarriageWedding>, Stage=10) EqualTo 0
  - cond: IsInDialogueWithPlayer() EqualTo 1
  - cond: GetStageDone(Quest=074793:Skyrim.esm<RelationshipMarriage>, Stage=100) EqualTo 0
  - cond: GetStageDone(Quest=074793:Skyrim.esm<RelationshipMarriage>, Stage=30) EqualTo 1
  - cond: GetIsAliasRef(ReferenceAliasIndex=0) EqualTo 1
- INFO 03841E[Dragonborn.esm] (1): flags=0 resetHours=0
  - resp#1 [Neutral/50] "" script='Surprised, intrigued, and even flirting a bit. The amulet is a symbol that the PC finds you attractive. You feel flattered to see it.'
  - cond: GetIsID(Object=018FA9:Dragonborn.esm<DLC2SVMorwen>) EqualTo 1
  - cond: GetQuestRunning(Quest=07404E:Skyrim.esm<RelationshipMarriageWedding>) EqualTo 0
  - cond: GetStageDone(Quest=074793:Skyrim.esm<RelationshipMarriage>, Stage=10) EqualTo 1
  - cond: GetInFaction(Faction=0FF7F3:Skyrim.esm<MarriageAskedFaction>) EqualTo 0
  - cond: IsInDialogueWithPlayer() EqualTo 1
  - cond: GetEquipped(ItemOrList=0C891B:Skyrim.esm<ReligiousMaraLove>) on Target[-1] EqualTo 1
  - cond: GetRelationshipRank(TargetNpc=Null) GreaterThanOrEqualTo 1
  - cond: GetInFaction(Faction=019809:Skyrim.esm<PotentialMarriageFaction>) EqualTo 1


#### Wedding blocking `075CA1` (INFOs `075CAB` wedding day, `075CAC` walked out)

#### 075CA1 => 075CA1:Skyrim.esm <RelationshipMarriageWeddingSceneBlockingTopic> DialogTopicBinary chain=Skyrim.esm>kinggathcreations_kallax.esm
- HDR[Skyrim.esm] name='' quest=07404E:Skyrim.esm<RelationshipMarriageWedding> branch=075CBF:Skyrim.esm<RelationshipMarriageWeddingSceneBlocking> priority=90 topicFlags=0 category=Topic subtype=Custom subtypeName=CUST infosHere=17
- HDR[kinggathcreations_kallax.esm] name='' quest=Null branch=Null priority=0 topicFlags=0 category=Topic subtype=Custom subtypeName=     infosHere=2

- INFO 075CAB, 0CCBB1, 0CCBB2, 0CCBB3, 0CCBB4, 0CCBB5, 0CCBB6, 008F3B[kinggathcreations_kallax.esm] (8): flags=Goodbye resetHours=0
  - resp#1 [Happy/50] "It's our wedding day. I feel like all of Skyrim is focused on just the two of us." script=''
  - cond: GetStage(Quest=07404E:Skyrim.esm<RelationshipMarriageWedding>) LessThan 100
  - cond: GetInCell(Cell=016BD7:Skyrim.esm<RiftenTempleofMara>) EqualTo 1
  - cond: GetIsAliasRef(ReferenceAliasIndex=0) EqualTo 1
- INFO 075CAC, 0CCBB7, 0CCBB9, 0CCBBC, 0CCBCD, 0CCBD0, 0CCBD5, 008F3C[kinggathcreations_kallax.esm] (8): flags=Goodbye resetHours=0
  - resp#1 [Sad/100] "How could you? Just go." script=''
  - cond: GetStageDone(Quest=07404E:Skyrim.esm<RelationshipMarriageWedding>, Stage=10) EqualTo 1
  - cond: GetStageDone(Quest=07404E:Skyrim.esm<RelationshipMarriageWedding>, Stage=150) EqualTo 1
  - cond: GetIsAliasRef(ReferenceAliasIndex=0) EqualTo 1
- INFO 075CAE (1): flags=Goodbye resetHours=0
  - resp#1 [Anger/50] "Get out." script=''
  - cond: GetInCell(Cell=016BD7:Skyrim.esm<RiftenTempleofMara>) EqualTo 1
  - cond: GetStageDone(Quest=07404E:Skyrim.esm<RelationshipMarriageWedding>, Stage=10) EqualTo 1
  - cond: GetStageDone(Quest=07404E:Skyrim.esm<RelationshipMarriageWedding>, Stage=150) EqualTo 1
  - cond: GetIsAliasRef(ReferenceAliasIndex=1) EqualTo 1
- INFO 067E83 (1): flags=Goodbye resetHours=0
  - resp#1 [Happy/50] "Congratulations on your wedding. I'm so happy for both of you." script=''
  - cond: GetInCell(Cell=016BD7:Skyrim.esm<RiftenTempleofMara>) EqualTo 1
  - cond: GetStageDone(Quest=07404E:Skyrim.esm<RelationshipMarriageWedding>, Stage=0) EqualTo 1
  - cond: GetStageDone(Quest=07404E:Skyrim.esm<RelationshipMarriageWedding>, Stage=150) EqualTo 0
  - cond: OR GetIsAliasRef(ReferenceAliasIndex=6) EqualTo 1
  - cond: OR GetIsAliasRef(ReferenceAliasIndex=7) EqualTo 1
  - cond: OR GetIsAliasRef(ReferenceAliasIndex=8) EqualTo 1
  - cond: OR GetIsAliasRef(ReferenceAliasIndex=2) EqualTo 1
  - cond: OR GetIsAliasRef(ReferenceAliasIndex=4) EqualTo 1
  - cond: OR GetIsAliasRef(ReferenceAliasIndex=5) EqualTo 1
  - cond: OR GetIsAliasRef(ReferenceAliasIndex=12) EqualTo 1
  - cond: OR GetIsAliasRef(ReferenceAliasIndex=13) EqualTo 1
- INFO 067E84 (1): flags=Goodbye resetHours=0
  - resp#1 [Anger/50] "Just leave." script=''
  - cond: GetInCell(Cell=016BD7:Skyrim.esm<RiftenTempleofMara>) EqualTo 1
  - cond: GetStageDone(Quest=07404E:Skyrim.esm<RelationshipMarriageWedding>, Stage=0) EqualTo 1
  - cond: GetStageDone(Quest=07404E:Skyrim.esm<RelationshipMarriageWedding>, Stage=150) EqualTo 1
  - cond: OR GetIsAliasRef(ReferenceAliasIndex=6) EqualTo 1
  - cond: OR GetIsAliasRef(ReferenceAliasIndex=7) EqualTo 1
  - cond: OR GetIsAliasRef(ReferenceAliasIndex=8) EqualTo 1
  - cond: OR GetIsAliasRef(ReferenceAliasIndex=2) EqualTo 1
  - cond: OR GetIsAliasRef(ReferenceAliasIndex=4) EqualTo 1
  - cond: OR GetIsAliasRef(ReferenceAliasIndex=5) EqualTo 1
  - cond: OR GetIsAliasRef(ReferenceAliasIndex=12) EqualTo 1
  - cond: OR GetIsAliasRef(ReferenceAliasIndex=13) EqualTo 1


#### Goodbye `0C57DE`

#### 0C57DE => 0C57DE:Skyrim.esm <> DialogTopicBinary chain=Skyrim.esm
- HDR[Skyrim.esm] name='' quest=021382:Skyrim.esm<RelationshipMarriageFIN> branch=Null priority=50 topicFlags=0 category=Misc subtype=Recharge subtypeName=GBYE infosHere=7

- INFO 0C57FB, 0CCD4E, 0CCD4F, 0CCD50, 0CCD51, 0CCD52, 0CCD53 (7): flags=0 resetHours=0
  - resp#1 [Happy/50] "Goodbye, my love." script=''
  - cond: GetIsAliasRef(ReferenceAliasIndex=0) EqualTo 1


#### FIN store topic `0D0651` (not mirrored)

#### 0D0651 => 0D0651:Skyrim.esm <RelationshipMarriageFINStoreTopic> DialogTopicBinary chain=Skyrim.esm>kinggathcreations_kallax.esm
- HDR[Skyrim.esm] name='Has the store made any money?' quest=021382:Skyrim.esm<RelationshipMarriageFIN> branch=0D065A:Skyrim.esm<RelationshipMarriageFINStore> priority=70 topicFlags=0 category=Topic subtype=Custom subtypeName=CUST infosHere=7
- HDR[kinggathcreations_kallax.esm] name='' quest=Null branch=Null priority=0 topicFlags=0 category=Topic subtype=Custom subtypeName=     infosHere=1

- INFO 0D0652, 0D0653, 0D0654, 0D0655, 0D0656, 0D0657, 0D0658 (7): flags=0 resetHours=0
  - resp#1 [Happy/50] "We have a cozy little profit. Here. This is your share, love." script='handing over part of your store's profits to your spouse'
  - cond: GetGlobalValue(Global=0D065B:Skyrim.esm<MarriageGoldEarned>) GreaterThan 0
  - cond: GetIsAliasRef(ReferenceAliasIndex=0) EqualTo 1
  - cond: GetInFaction(Faction=051596:Skyrim.esm<JobMerchantFaction>) EqualTo 1
  - script: TIF__000D0652 props=[LoveInterest=021382:Skyrim.esm<RelationshipMarriageFIN>#alias0]
  - fragment source (TIF__000D0652):
    ```papyrus
    Scriptname <SCRIPT> Extends TopicInfo Hidden
    Function Fragment_1(ObjectReference akSpeakerRef)
    Actor akSpeaker = akSpeakerRef as Actor
    LoveInterest.GiveGold()
    EndFunction
    LoveInterestFINScript Property LoveInterest  Auto
    ```
- INFO 000326[kinggathcreations_kallax.esm] (1): flags=0 resetHours=0
  - resp#1 [Happy/50] "Indeed! Here's my earnings. Don't spend it all at once, sugarplum!" script='handing over part of your store's profits to your spouse'
  - cond: GetGlobalValue(Global=0D065B:Skyrim.esm<MarriageGoldEarned>) GreaterThan 0
  - cond: GetIsAliasRef(ReferenceAliasIndex=0) EqualTo 1
  - cond: GetInFaction(Faction=051596:Skyrim.esm<JobMerchantFaction>) EqualTo 1
  - script: kgkx_TIF__0A000326 props=[LoveInterest=021382:Skyrim.esm<RelationshipMarriageFIN>#alias0]
  - fragment: file=kgkx_TIF__0A000326 begin=. end=kgkx_TIF__0A000326.Fragment_1 (no source available)


#### Kidnapped (BanditAttack2) INFOs `0008A2`-`0008A5`, shared INFO `000973`, and skeever INFO `0008A7` (all `HearthFires.esm`)

Only the `HearthFires.esm` records are the real ones; the other plugins' same-numbered records in this dump are unrelated placed refs or cameras. `0008A2`-`0008A5` live in topic `000884`
(`BYOHHouseBanditAttack2SpouseTopic`, quest `BYOHHouseBanditAttack2` `0008A8`); `0008A7` lives in topic `000887` of quest `BYOHHouseSkeeverInfestation` `010A44` and has **no** `GetIsAliasRef`, only
`GetInCurrentLocAlias(3) == 1` and `GetInFaction(PlayerMarriedFaction) == 1`, so ours adds `GetIsID Nicole`. Fragments: `BYOH_TIF__010008A4` `GetOwningQuest().SetStage(100)` (Fragment_0, End);
`BYOH_TIF__010008A5` `GetOwningQuest().SetStage(100)` (Fragment_1, Begin slot).

```
===== 0008A2 => 0008A2:HearthFires.esm <> DialogResponsesBinary chain=HearthFires.esm =====
  INFO 0008A2<> chain=HearthFires.esm flags=Goodbye resetHours=0
    resp#1 [Fear/25] "" script=''
    cond: GetIsAliasRef(ReferenceAliasIndex=19) EqualTo 1
    cond: GetStageDone(Quest=0008A8:HearthFires.esm<BYOHHouseBanditAttack2>, Stage=10) EqualTo 1
    cond: GetStageDone(Quest=0008A8:HearthFires.esm<BYOHHouseBanditAttack2>, Stage=100) EqualTo 1
    cond: GetInCurrentLocAlias(LocationAliasIndex=13) EqualTo 1
    cond: GetIsVoiceType(VoiceTypeOrList=047A00:Skyrim.esm<VoicesMarriageAll>) EqualTo 1
  parentTopic: 000884:HearthFires.esm<BYOHHouseBanditAttack2SpouseTopic> in HearthFires.esm quest=0008A8:HearthFires.esm<BYOHHouseBanditAttack2>
===== 0008A3 => 0008A3:HearthFires.esm <> DialogResponsesBinary chain=HearthFires.esm =====
  INFO 0008A3<> chain=HearthFires.esm flags=Goodbye resetHours=0
    ResponseData(SharedInfo): 000973:HearthFires.esm<BYOHHouseBanditAttackSpouseRescue>
    resp#1 [Happy/100] "" script=''
    cond: GetIsAliasRef(ReferenceAliasIndex=19) EqualTo 1
    cond: GetStageDone(Quest=0008A8:HearthFires.esm<BYOHHouseBanditAttack2>, Stage=10) EqualTo 1
    cond: GetStageDone(Quest=0008A8:HearthFires.esm<BYOHHouseBanditAttack2>, Stage=100) EqualTo 0
    cond: IsInDialogueWithPlayer() EqualTo 0
    cond: GetIsVoiceType(VoiceTypeOrList=047A00:Skyrim.esm<VoicesMarriageAll>) EqualTo 1
  parentTopic: 000884:HearthFires.esm<BYOHHouseBanditAttack2SpouseTopic> in HearthFires.esm quest=0008A8:HearthFires.esm<BYOHHouseBanditAttack2>
===== 0008A4 => 0008A4:HearthFires.esm <> DialogResponsesBinary chain=HearthFires.esm =====
  INFO 0008A4<> chain=HearthFires.esm flags=Goodbye resetHours=0
    ResponseData(SharedInfo): 000973:HearthFires.esm<BYOHHouseBanditAttackSpouseRescue>
    cond: GetIsAliasRef(ReferenceAliasIndex=19) EqualTo 1
    cond: GetStageDone(Quest=0008A8:HearthFires.esm<BYOHHouseBanditAttack2>, Stage=10) EqualTo 1
    cond: GetStageDone(Quest=0008A8:HearthFires.esm<BYOHHouseBanditAttack2>, Stage=100) EqualTo 0
    cond: GetRestrained() EqualTo 0
    cond: GetIsVoiceType(VoiceTypeOrList=047A00:Skyrim.esm<VoicesMarriageAll>) EqualTo 1
    script: BYOH_TIF__010008A4 props=[]
    fragments: file=BYOH_TIF__010008A4 begin=. end=BYOH_TIF__010008A4.Fragment_0
  parentTopic: 000884:HearthFires.esm<BYOHHouseBanditAttack2SpouseTopic> in HearthFires.esm quest=0008A8:HearthFires.esm<BYOHHouseBanditAttack2>
===== 0008A5 => 0008A5:HearthFires.esm <> DialogResponsesBinary chain=HearthFires.esm =====
  INFO 0008A5<> chain=HearthFires.esm flags=Goodbye resetHours=0
    resp#1 [Happy/100] "" script=''
    cond: GetIsAliasRef(ReferenceAliasIndex=19) EqualTo 1
    cond: GetRestrained() EqualTo 1
    cond: GetStageDone(Quest=0008A8:HearthFires.esm<BYOHHouseBanditAttack2>, Stage=10) EqualTo 1
    cond: GetStageDone(Quest=0008A8:HearthFires.esm<BYOHHouseBanditAttack2>, Stage=100) EqualTo 0
    cond: IsInDialogueWithPlayer() EqualTo 1
    cond: GetIsVoiceType(VoiceTypeOrList=047A00:Skyrim.esm<VoicesMarriageAll>) EqualTo 1
    script: BYOH_TIF__010008A5 props=[]
    fragments: file=BYOH_TIF__010008A5 begin=BYOH_TIF__010008A5.Fragment_1 end=.
  parentTopic: 000884:HearthFires.esm<BYOHHouseBanditAttack2SpouseTopic> in HearthFires.esm quest=0008A8:HearthFires.esm<BYOHHouseBanditAttack2>
===== 000973 => 000973:HearthFires.esm <BYOHHouseBanditAttackSpouseRescue> DialogResponsesBinary chain=HearthFires.esm =====
  INFO 000973<BYOHHouseBanditAttackSpouseRescue> chain=HearthFires.esm flags=Goodbye resetHours=0
    resp#1 [Happy/100] "" script=''
    cond: GetIsAliasRef(ReferenceAliasIndex=19) EqualTo 1
    cond: GetIsVoiceType(VoiceTypeOrList=047A00:Skyrim.esm<VoicesMarriageAll>) EqualTo 1
  parentTopic: 00087B:HearthFires.esm<> in HearthFires.esm quest=0008A8:HearthFires.esm<BYOHHouseBanditAttack2>
===== 0008A7 => 0008A7:HearthFires.esm <> DialogResponsesBinary chain=HearthFires.esm =====
  INFO 0008A7<> chain=HearthFires.esm flags=0 resetHours=3.999817
    ResponseData(SharedInfo): 000897:HearthFires.esm<BYOHHouseSkeeverInfestationSpouseHello>
    cond: GetInCurrentLocAlias(LocationAliasIndex=3) EqualTo 1
    cond: GetInFaction(Faction=0C6472:Skyrim.esm<PlayerMarriedFaction>) EqualTo 1
  parentTopic: 000887:HearthFires.esm<> in HearthFires.esm quest=010A44:HearthFires.esm<BYOHHouseSkeeverInfestation>
```


#### USSEP differences that touch mirrored INFOs

USSEP overrides `075CAB` and `075CAC` with different conditions (the other mirrored INFOs are untouched):

- `075CAB` vanilla: `GetStage(Wedding) < 100`, `GetInCell(RiftenTempleofMara) == 1`, voice type, `GetIsAliasRef(0)`.
- `075CAB` USSEP: `GetStageDone(Wedding, 10) == 1`, `GetStageDone(Wedding, 150) == 0`, `OR GetStageDone(FIN, 0) == 0`, `GetStageDone(FIN, 10) == 1`, `GetInCell(RiftenTempleofMara) == 1`, voice type, `GetIsAliasRef(0)`.
- `075CAC` vanilla and USSEP: `GetStageDone(Wedding, 10) == 1`, `GetStageDone(Wedding, 150) == 1`, voice type, `GetIsAliasRef(0)`.
- The scene gains phase 10 and two actions; quest scripts gain properties; courting alias 0 loses `UsesStoredText`; FIN alias 0 gains the package `MarriageLoveInterestPostWeddingForcegreetBYOH`
  (`ussep:047B8E`). The alias fill conditions and the vow phase are the same.

## P1-10 Master change

See the section in the repository `PLAN.md` ("Nicole's Ring (Phase 5 probes)") for the evidence. Result summary:

- Scratch worktree, `HearthFires.esm` inserted between `Dawnguard` and `Dragonborn` in `GameForms.Masters` only (plus its `ModKey`), then `tools/quick-check.sh`:
  build succeeded and the verifier failed exactly two checks: `master HearthFires.esm is present` and `masters are in load order`. The written ESP's master list had no `HearthFires.esm`:
  Mutagen writes only masters that some record references (the generator's load-order list only orders them).
- With one probe-only reference to `HearthFires.esm:0042B0` (`BYOHRelationshipAdoptionFaction`) on an existing faction, `quick-check.sh` passed: `PASS: 7230 checks`; the ESP masters were
  `Skyrim.esm, Dawnguard.esm, HearthFires.esm, Dragonborn.esm, SexLab.esm, Devious Devices - Assets.esm, Devious Devices - Integration.esm, Devious Devices - Expansion.esm, UnforgivingDevices.esp`.
- Our own records keep their object IDs (`0x000809`...); their file-index byte becomes 9 (the master count, was 8), as designed. `SeqFile` and the verifier both use `GameForms.Masters.Count`, so the SEQ
  FormIDs became `0x09xxxxxx` and matched. Consequence: B3 must reference at least one `HearthFires.esm` form (it does: topic overrides), or the SEQ high byte (9) would not match the ESP's
  real master count (8).

## P1-11 `zadLibs.LockDevice`

`DeviousDevicesNG/dist/scripts/source/zadLibs.psc:383-396` (checkout at the pinned commit `f521932`; the `tools/deps/PAPYRUS/SRC_DD` copy has no `LockDevice`, and `tools/deps/DeviousDevicesNG` is sparse):

```papyrus
Bool Function LockDevice(actor akActor, armor deviceInventory, bool force = false)
	...
	if akActor.GetItemCount(deviceInventory) <= 0
		akActor.AddItem(deviceInventory, 1, true)
	EndIf
	akActor.EquipItemEx(deviceInventory, 0, false, true)
	return true
EndFunction
```

`LockDevice` adds the inventory device when the actor does not hold one (`:391-393`) and then equips it; `force = true` goes through `SwapDevices` first.
With UD installed, `zadLibs.LockDevice` is routed to `LockDevicePatched` (`tools/deps/UnforgivingDevices/Scripts/Source/zadlibs_UDPatch.psc:40`), which does the same on the non-force path
(`:121-123` `if !akActor.GetItemCount(deviceInventory) ... akActor.AddItem(deviceInventory, 1, true)`, then `EquipItemEx` at `:125`). It aborts and returns false instead when the argument is none, not a `zad_InventoryDevice`,
the actor is invalid or dead, or the rendered device is already equipped (`:51-71`). Our helper calls exactly this: `GooBelt_Utils.LockDeviceAndWait` runs `akLibs.LockDevice(akActor, akInventory)` (`Scripts/Source/GooBelt_Utils.psc:422`).
So `WearNicolePiece` does not need its own `AddItem`; it only needs the inventory form to still exist as a record (a destroyed item is just an unheld form).
