# Conventions

## Cross-Cutting Implementation Contract

### Build and packaging

- Build MO2 packages with `tools/build-package.sh <version>`; do not hand-zip stale staging
  files. Commands, prerequisites and environment variables are in `BUILDING.md`.
- The tracked manual source is `assets/ck/GooBelt.esp`, with the same ModKey as the output; its
  layout and editing workflow are in `assets/ck/README.md`. It is CK-editable and contains the
  manual world scene, the interior, new CK records, the source-owned house location and map
  marker, and the three code-visible stubs (`GooBelt_Nicole`, `GooBelt_Journal`,
  `GooBelt_NicoleHouseFaction`). Nicole's `FaceGeom`/`FaceTint` files are exported from CK
  and copied into `assets/` (see `docs/ck-nicole-face.md`); they must match the source NPC.
- The build copies every source worldspace/cell/placed ref/new record generically. It copies the
  source NPC (appearance, no template) and applies code gameplay fields, skips the source
  journal and faction stubs, and injects the code-owned VMAD and quest bindings. No manual
  coordinates or per-item names live in code.
- Code-owned FormIDs stay below `0x1000`; new source records use `>= 0x1000`; the legacy placed refs
  (`GooBelt_JournalRef`, `GooBelt_NicoleRef`, `GooBeltNicoleHouseInterior`,
  `GooBelt_NicoleHouseMapMarker`, `GooBelt_Forge`, `GooBelt_Smelter`) keep their IDs for save stability.
- `HEDR.NumRecords` is computed from the final file as records excluding TES4 plus groups, not
  copied from the source.
- The package stages `assets/meshes` and `assets/textures` recursively (Nicole's exported face
  files and the generated Warded textures; no DD files). The build fails if either face file is
  missing.
- Do not commit generated ESPs, PEX, zips, dependency checkouts, or compiler binaries. The
  manual CK source and its assets are the exception: they are tracked source.
- CI builds with the same pinned dependencies: `tools/deps.lock` is the pin source.

### Manual CK residue

Manual CK residue is any final artifact that cannot be produced deterministically by Mutagen,
Papyrus, or this repo's scripts and must be authored or regenerated in Creation Kit or an
equivalent editor because it is editor-generated binary or spatial data. Record the artifact,
reason, researched workaround, fallback, and verification for each item.

Expected residue:

1. **Worldspace/cell/object placement and navmesh** — author the farmhouse exterior, house
   interior, doors, furniture, lighting, clutter, and navmesh in the tracked manual source
   `assets/ck/GooBelt.esp`. Creation Kit is the practical generator/finalizer; xEdit fixes
   deleted navmesh, not generates it.
2. **Nicole source appearance/template** — authored on the source `GooBelt_Nicole` NPC as the
   no template and an exported face (copy the `FaceGeom`/`FaceTint` files into `assets/` after any
   face change); code applies gameplay fields after the merge.
3. **Visual polish** — lighting, clutter, occlusion, and fine placement.

Not CK residue:

- NPC gameplay records: class, combat style, stats, level, flags, factions, spells/perks, AI
  data, packages, outfit, scripts, and quest bindings;
- the journal record and its text;
- quests, dialogue, aliases, globals, and recipe conditions;
- SEQ generation (`tools/GooBelt.Records` writes `build/seq/GooBelt.seq`);
- Papyrus compilation.

### Phase 4 — Packaging and walkthrough

- Build a FOMOD from a clean tree.
- Add/retain a GitHub Actions workflow that builds a CI-versioned package from pinned
  dependencies and uploads it.
- Write `WALKTHROUGH.md` covering the manual residue and the player-facing walkthrough/test
  path.

## Record and FormID Conventions

Phase 1 records (IDs are fixed; never renumber):

| Record | Description |
| --- | --- |
| `GooBelt_RemovalToken` |  |
| `GooBelt_DeviceKeyword` |  |
| `GooBelt_SoulKey` |  |
| `GooBelt_GooResistant_Inventory` | Goo-Steel belt inventory |
| `GooBelt_GooResistant_Rendered` | Goo-Steel belt rendered |
| `GooBelt_WardedBelt_Inventory` | Warded belt inventory |
| `GooBelt_WardedBelt_Rendered` | Warded belt rendered |
| `GooBelt_WardedBra_Inventory` | Warded bra inventory |
| `GooBelt_WardedBra_Rendered` | Warded bra rendered |
| `GooBelt_InitQuest` |  |
| `GooBelt_Recipe_Belt` | belt forge recipe |
| Soul Key forge recipe | removed in Phase 2 |
| `GooBelt_LatexBlackTS` |  |
| `GooBelt_LatexBlackAA` |  |

Phase 2 core records (fixed; do not renumber):

| Record | Description |
| --- | --- |
| `GooBelt_VisibleDD` | global |
| `GooBelt_BeltRecipeUnlocked` | global |
| `GooBelt_Journal` | book |
| `GooBelt_Nicole` | NPC |
| `GooProtection` | quest |
| `GooBelt_GuardMonitor` | quest |

The dialogue records, Nicole's class/combat style and `GooBelt_NicoleHouseFaction` are fixed in
`Data/FormIds.cs`, which is authoritative for code-owned records. The house
location is not code-owned: `GooBelt_NicoleHouseLocation` is source-authored at a manual FormID, with
`GooBelt_NicoleHouseMapMarker`; the old code-owned house-location ID is retired.

Goo-Steel Chastity Bra records (fixed; do not renumber):

| Record | Description |
| --- | --- |
| `GooBelt_BraRecipeUnlocked` | global |
| `GooBelt_GooSteelBra_Inventory` | Goo-Steel Chastity Bra inventory |
| `GooBelt_GooSteelBra_Rendered` | Goo-Steel Chastity Bra rendered |
| `GooBelt_Recipe_Bra` |  |
| `GooBelt_BraLatexBlackTS` |  |
| `GooBelt_BraLatexBlackAA` |  |
| `GooBelt_NicoleBraTopic` |  |
| `GooBelt_NicoleBraBranch` |  |
| `GooBelt_NicoleBraInfo` |  |

Nicole AI package records (fixed; do not renumber):

| Record | Description |
| --- | --- |
| `GooBelt_NicoleWorkForgePackage` |  |
| `GooBelt_NicoleWorkSmelterPackage` |  |
| `GooBelt_NicoleRelaxPackage` |  |
| `GooBelt_NicoleSleepPackage` |  |

Warded Goo-Steel set records (fixed; the Warded belt and bra are in the first table above):

| Record | Description |
| --- | --- |
| `GooBelt_WardedCollar_Inventory` | Warded Goo-Steel Collar inventory |
| `GooBelt_WardedCollar_Rendered` | Warded Goo-Steel Collar rendered |
| `GooBelt_WardedBeltTS` |  |
| `GooBelt_WardedBeltAA` |  |
| `GooBelt_WardedBraTS` |  |
| `GooBelt_WardedBraAA` |  |
| `GooBelt_WardedCollarTS` |  |
| `GooBelt_WardedCollarAA` |  |
| `GooBelt_WardedMonitor` |  |
| `GooBelt_WardedArmCuffs_Inventory` | Warded Goo-Steel Cuffs (Arms) inventory |
| `GooBelt_WardedArmCuffs_Rendered` | Warded Goo-Steel Cuffs (Arms) rendered |
| `GooBelt_WardedLegCuffs_Inventory` | Warded Goo-Steel Cuffs (Legs) inventory |
| `GooBelt_WardedLegCuffs_Rendered` | Warded Goo-Steel Cuffs (Legs) rendered |
| `GooBelt_WardedArmCuffsTS` |  |
| `GooBelt_WardedArmCuffsAA` |  |
| `GooBelt_WardedLegCuffsTS` |  |
| `GooBelt_WardedLegCuffsAA` |  |
| `GooBelt_WardedRecipesUnlocked` | global |
| `GooBelt_Recipe_WardedBelt` |  |
| `GooBelt_Recipe_WardedBra` |  |
| `GooBelt_Recipe_WardedCollar` |  |
| `GooBelt_Recipe_WardedArmCuffs` |  |
| `GooBelt_Recipe_WardedLegCuffs` |  |
| `GooBelt_GooEvolution` | quest |
| `GooBelt_EvolutionThresholdOverride` | global |
| `GooBelt_EvolvingBelt_Inventory` |  |
| `GooBelt_EvolvingBelt_Rendered` |  |
| `GooBelt_AnalysisEffect` | (magic effect) |
| `GooBelt_AnalysisSpell` |  |
| retired record | was the briefing force-greet package |
| retired record | was the analysis force-greet package |
| `GooBelt_EvolutionOfferInfo` | (second INFO on the research topic) |
| `GooBelt_EvolutionOkayTopic` |  |
| `GooBelt_EvolutionOkayRestrainedInfo` |  |
| `GooBelt_EvolutionOkayStartInfo` |  |
| `GooBelt_EvolutionMaybeLaterTopic` |  |
| `GooBelt_EvolutionMaybeLaterInfo` |  |
| `GooBelt_NicoleOtherIdeasTopic` |  |
| `GooBelt_NicoleOtherIdeasInfo` |  |
| `GooBelt_NicoleOtherIdeasBranch` |  |
| `GooBelt_EvolutionBriefingTopic` |  |
| `GooBelt_EvolutionBriefingInfo` |  |
| `GooBelt_EvolutionBriefingBranch` |  |
| `GooBelt_EvolutionWeirdTopic` | ("Something weird happened...") |
| `GooBelt_EvolutionWeirdInfo` |  |
| `GooBelt_EvolutionWeirdBranch` |  |
| `GooBelt_EvolutionResultTopic` | ("What did you find?") |
| `GooBelt_EvolutionResultInfo` |  |
| `GooBelt_EvolutionResultBranch` |  |
| `GooBelt_GooEvolutionView` |  |
| `GooBelt_TrappedInWards` | quest |
| `GooBelt_WardedLockUntilPlayer` | global (float) |
| `GooBelt_TrappedReleaseTopic` | ("I, err... did something I shouldn't have...") |
| `GooBelt_TrappedReleaseInfo` |  |
| `GooBelt_TrappedReleaseBranch` |  |
| `GooBelt_TrappedHowLongTopic` | ("How long do you think until the goo relaxes?") |
| `GooBelt_TrappedHowLongInfo` |  |
| `GooBelt_TrappedHowLongBranch` |  |
| `GooBelt_TrappedInWardsView` |  |

Soul-Goo set records ([Soul-Goo set](devices/soul-goo.md#soul-goo-set); the Black set; fixed once allocated):

| Record | Description |
| --- | --- |
| `GooBelt_SoulGooBelt_Inventory` | Black Soul-Goo Chastity Belt inventory |
| `GooBelt_SoulGooBelt_Rendered` | Black Soul-Goo Chastity Belt rendered |
| `GooBelt_SoulGooCatsuit_Inventory` | Black Soul-Goo Catsuit inventory |
| `GooBelt_SoulGooCatsuit_Rendered` | Black Soul-Goo Catsuit rendered |
| `GooBelt_SoulGooGloves_Inventory` | Black Soul-Goo Gloves inventory |
| `GooBelt_SoulGooGloves_Rendered` | Black Soul-Goo Gloves rendered |
| `GooBelt_SoulGooBoots_Inventory` | Black Soul-Goo Ballet Boots inventory |
| `GooBelt_SoulGooBoots_Rendered` | Black Soul-Goo Ballet Boots rendered |
| `GooBelt_SoulGooHood_Inventory` | Black Soul-Goo Hood inventory |
| `GooBelt_SoulGooHood_Rendered` | Black Soul-Goo Hood rendered |
| `GooBelt_SoulGooMonitor` | quest |
| `GooBelt_WardedSpecialMsg` | message (Warded Special menu) |
| `GooBelt_WardedLockoutMsg` | message (lockout extension ranges) |

The Soul-Goo rendered records link DD's ArmorAddons directly (no copies).

Bondage mode records ([panel gag](devices/bondage-mode.md#black-soul-goo-panel-gag-bondage-mode-part-1), [bondage mode](devices/bondage-mode.md#bondage-mode-part-2)):

| Record | Description |
| --- | --- |
| `GooBelt_SoulGooGag_Inventory` | Black Soul-Goo Panel Gag inventory |
| `GooBelt_SoulGooGag_Rendered` | Black Soul-Goo Panel Gag rendered |
| `GooBelt_BondageMonitor` | quest |
| `GooBelt_SoulGooArmbinder_Inventory` | Black Soul-Goo Armbinder inventory |
| `GooBelt_SoulGooArmbinder_Rendered` | Black Soul-Goo Armbinder rendered |
| `GooBelt_SoulGooBoxbinder_Inventory` | Black Soul-Goo Boxbinder inventory |
| `GooBelt_SoulGooBoxbinder_Rendered` | Black Soul-Goo Boxbinder rendered |
| `GooBelt_SoulGooButterfly_Inventory` | Black Soul-Goo Butterfly Binder inventory |
| `GooBelt_SoulGooButterfly_Rendered` | Black Soul-Goo Butterfly Binder rendered |
| `GooBelt_SoulGooBinding_Inventory` | Soul-Goo Binding inventory (nameless) |
| `GooBelt_SoulGooBinding_Rendered` | Soul-Goo Binding rendered (nameless) |
| `GooBelt_BondageSpecialMsg` | message (the restraints' Special menu) |
| `GooBelt_BondageCombatAbility` | ability (hidden; `IsInCombat == 1`) |
| `GooBelt_BondageCombatEffect` | magic effect (script `GooBelt_BondageCombatEffect`) |

Nicole's location comments ([Location comments](quests/the-pure-goo-suit.md#location-comments); fixed once allocated):

| Record | Description |
| --- | --- |
| `GooBelt_NicoleCommentaryEntrances` | quest (Story Manager Script Event, entrance comments) |
| `GooBelt_NicoleCommentarySetPiece` | quest (Story Manager Script Event, view comments) |
| `GooBelt_NicoleCommentaryDanger` | quest (Story Manager Script Event, danger comments) |
| `GooBelt_NicoleCommentaryEntrancesScene` | scene (one line) |
| `GooBelt_NicoleCommentarySetPieceScene` | scene (one line) |
| `GooBelt_NicoleCommentaryDangerScene` | scene (one line) |
| `GooBelt_NicoleCommentaryEntrancesTopic` | scene topic |
| `GooBelt_NicoleCommentarySetPieceTopic` | scene topic |
| `GooBelt_NicoleCommentaryDangerTopic` | scene topic |
| `GooBelt_NicoleCommentaryYngolEntranceInfo` | INFO |
| `GooBelt_NicoleCommentaryNordicRuinInfo` | INFO |
| `GooBelt_NicoleCommentaryDwemer1Info` | INFO |
| `GooBelt_NicoleCommentaryDwemer2Info` | INFO |
| `GooBelt_NicoleCommentaryFalmer1Info` | INFO |
| `GooBelt_NicoleCommentaryFalmer2Info` | INFO |
| `GooBelt_NicoleCommentaryWarlockLairInfo` | INFO |
| `GooBelt_NicoleCommentaryVampireLairInfo` | INFO |
| `GooBelt_NicoleCommentaryYngolViewInfo` | INFO |
| `GooBelt_NicoleCommentaryViewInfo` | INFO |
| `GooBelt_NicoleCommentaryYngolDangerInfo` | INFO |
| `GooBelt_NicoleCommentaryDangerInfo` | INFO |
| `WIFollowerCommentNode` (Skyrim `04C729`) | Story Manager quest node override: our three quests first, then Dawnguard's six |

The legacy placed references (`GooBelt_JournalRef`, `GooBelt_NicoleRef`, `GooBeltNicoleHouseInterior`,
`GooBelt_NicoleHouseMapMarker`, `GooBelt_Forge`, `GooBelt_Smelter`) are manual-source owned but keep
their existing FormIDs for save stability. Code-owned FormIDs stay below `0x1000`; new records created
in Creation Kit use `>= 0x1000`. Never reuse or renumber an existing ID. New records should use stable
EditorIDs and the `GooBelt_` prefix where possible.

The single source of truth for IDs is `tools/GooBelt.Records/Data/FormIds.cs` (named `FormKey` fields),
`Data/ManualIds.cs` (manual/CK-owned) and `Data/GameForms.cs` (other plugins' IDs, never literals);
`Verify/FormIdAudit.cs` rejects undeclared, ungenerated or duplicate IDs. There are no per-area range constants.

### Allocating a new FormID

1. Add a named `FormKey` field in `Data/FormIds.cs` using the highest existing ID plus one.
2. Create the record in its `Records/` builder.
3. Reference it as `FormIds.X` everywhere (builders, verifiers); never type its ID as a literal. IDs from
   other plugins go in `Data/GameForms.cs`, never as literals.
4. Only if Papyrus looks it up, add an `Entry` in `Papyrus/PapyrusFormIds.cs` and regenerate
   `Scripts/Source/GooBelt_FormIds.psc` with
   `dotnet run --project tools/GooBelt.Records -- --write-papyrus-ids`.

## Verification Policy

- Verify every library/API/framework behavior claim before code depends on it (see `AGENTS.md`).
- Automated checks must not be treated as engine proof. The plugin verifier and Papyrus compile
  are necessary but not sufficient; play-test checklists cover runtime behavior.
- Each phase round ends with plan checkboxes updated, verification evidence recorded, and manual
  residue listed for the user.
- Save/reload and console `SetStage` paths are part of the acceptance surface, not optional
  polish.
