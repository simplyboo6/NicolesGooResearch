# Conventions

## Cross-Cutting Implementation Contract

### Build and packaging

- Build MO2 packages with `tools/build-package.sh <version>`; do not hand-zip stale staging
  files. Commands, prerequisites and environment variables are in `BUILDING.md`.
- The tracked manual source is `assets/ck/GooBelt.esp`, with the same ModKey as the output; its
  layout and editing workflow are in `assets/ck/README.md`. It is CK-editable and contains the
  manual world scene, the interior, new CK records, the source-owned house location and map
  marker, and the three code-visible stubs (`GooBelt_Nicole` 0x811, `GooBelt_Journal` 0x810,
  `GooBelt_NicoleHouseFaction` 0x854). Nicole's `FaceGeom`/`FaceTint` files are exported from CK
  and copied into `assets/` (see `docs/ck-nicole-face.md`); they must match the source NPC.
- The build copies every source worldspace/cell/placed ref/new record generically. It copies the
  source NPC (appearance, no template) and applies code gameplay fields, skips the source
  journal and faction stubs, and injects the code-owned VMAD and quest bindings. No manual
  coordinates or per-item names live in code.
- Code-owned FormIDs stay below `0x1000`; new source records use `>= 0x1000`; legacy placed refs
  `0x82E`-`0x833` keep their IDs for save stability.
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
   `assets/ck/GooBelt.esp`. Creation Kit is the practical generator/finaliser; xEdit fixes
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

Phase 1 records (fixed; do not renumber):

| FormID | Record |
| --- | --- |
| `000800` | `GooBelt_RemovalToken` |
| `000801` | `GooBelt_DeviceKeyword` |
| `000802` | `GooBelt_SoulKey` |
| `000803` | Goo-Steel belt inventory |
| `000804` | Goo-Steel belt rendered |
| `000805` | Warded belt inventory |
| `000806` | Warded belt rendered |
| `000807` | Warded bra inventory |
| `000808` | Warded bra rendered |
| `000809` | `GooBelt_InitQuest` |
| `00080A` | belt forge recipe |
| `00080B` | Soul Key forge recipe (removed in Phase 2) |
| `00080C` | `GooBelt_LatexBlackTS` |
| `00080D` | `GooBelt_LatexBlackAA` |

Phase 2 core records (fixed; do not renumber):

| FormID | Record |
| --- | --- |
| `00080E` | `GooBelt_VisibleDD` global |
| `00080F` | `GooBelt_BeltRecipeUnlocked` global |
| `000810` | `GooBelt_Journal` book |
| `000811` | `GooBelt_Nicole` NPC |
| `000812` | `GooProtection` quest |
| `000813` | `GooBelt_GuardMonitor` quest |

Dialogue records `000834`–`000851`, Nicole's class/combat style `000852`/`000853`, and
`GooBelt_NicoleHouseFaction` `000854` are fixed in `Data/FormIds.cs`; `Data/FormIdManifest.cs` is
authoritative for code-owned records. The house location is not code-owned:
`GooBelt_NicoleHouseLocation` is source-authored at a manual FormID (currently `0x002B94`), with
`GooBelt_NicoleHouseMapMarker` at `0x002630`; the old code-owned `000855` is retired.

Goo-Steel Chastity Bra records (fixed; do not renumber):

| FormID | Record |
| --- | --- |
| `000856` | `GooBelt_BraRecipeUnlocked` global |
| `000857` | Goo-Steel Chastity Bra inventory |
| `000858` | Goo-Steel Chastity Bra rendered |
| `000859` | `GooBelt_Recipe_Bra` |
| `00085A` | `GooBelt_BraLatexBlackTS` |
| `00085B` | `GooBelt_BraLatexBlackAA` |
| `00085C` | `GooBelt_NicoleBraTopic` |
| `00085D` | `GooBelt_NicoleBraBranch` |
| `00085E` | `GooBelt_NicoleBraInfo` |

Nicole AI package records (fixed; do not renumber):

| FormID | Record |
| --- | --- |
| `00085F` | `GooBelt_NicoleWorkForgePackage` |
| `000860` | `GooBelt_NicoleWorkSmelterPackage` |
| `000861` | `GooBelt_NicoleRelaxPackage` |
| `000862` | `GooBelt_NicoleSleepPackage` |

Warded Goo-Steel set records (fixed; `000805`-`000808` are in the first table above):

| FormID | Record |
| --- | --- |
| `000863` | Warded Goo-Steel Collar inventory |
| `000864` | Warded Goo-Steel Collar rendered |
| `000865` | `GooBelt_WardedBeltTS` |
| `000866` | `GooBelt_WardedBeltAA` |
| `000867` | `GooBelt_WardedBraTS` |
| `000868` | `GooBelt_WardedBraAA` |
| `000869` | `GooBelt_WardedCollarTS` |
| `00086A` | `GooBelt_WardedCollarAA` |
| `00086B` | `GooBelt_WardedMonitor` |
| `00086C` | Warded Goo-Steel Cuffs (Arms) inventory |
| `00086D` | Warded Goo-Steel Cuffs (Arms) rendered |
| `00086E` | Warded Goo-Steel Cuffs (Legs) inventory |
| `00086F` | Warded Goo-Steel Cuffs (Legs) rendered |
| `000870` | `GooBelt_WardedArmCuffsTS` |
| `000871` | `GooBelt_WardedArmCuffsAA` |
| `000872` | `GooBelt_WardedLegCuffsTS` |
| `000873` | `GooBelt_WardedLegCuffsAA` |
| `000874` | `GooBelt_WardedRecipesUnlocked` global |
| `000875` | `GooBelt_Recipe_WardedBelt` |
| `000876` | `GooBelt_Recipe_WardedBra` |
| `000877` | `GooBelt_Recipe_WardedCollar` |
| `000878` | `GooBelt_Recipe_WardedArmCuffs` |
| `000879` | `GooBelt_Recipe_WardedLegCuffs` |
| `00087A` | `GooBelt_GooEvolution` quest |
| `00087B` | `GooBelt_EvolutionThresholdOverride` global |
| `00087C` | `GooBelt_EvolvingBelt_Inventory` |
| `00087D` | `GooBelt_EvolvingBelt_Rendered` |
| `00087E` | `GooBelt_AnalysisEffect` (magic effect) |
| `00087F` | `GooBelt_AnalysisSpell` |
| `000880` | retired (was the briefing force-greet package) |
| `000881` | retired (was the analysis force-greet package) |
| `000882` | `GooBelt_EvolutionOfferInfo` (second INFO on the research topic) |
| `000883` | `GooBelt_EvolutionOkayTopic` |
| `000884` | `GooBelt_EvolutionOkayRestrainedInfo` |
| `000885` | `GooBelt_EvolutionOkayStartInfo` |
| `000886` | `GooBelt_EvolutionMaybeLaterTopic` |
| `000887` | `GooBelt_EvolutionMaybeLaterInfo` |
| `000888` | `GooBelt_NicoleOtherIdeasTopic` |
| `000889` | `GooBelt_NicoleOtherIdeasInfo` |
| `00088A` | `GooBelt_NicoleOtherIdeasBranch` |
| `00088B` | `GooBelt_EvolutionBriefingTopic` |
| `00088C` | `GooBelt_EvolutionBriefingInfo` |
| `00088D` | `GooBelt_EvolutionBriefingBranch` |
| `00088E` | `GooBelt_EvolutionWeirdTopic` ("Something weird happened...") |
| `00088F` | `GooBelt_EvolutionWeirdInfo` |
| `000890` | `GooBelt_EvolutionWeirdBranch` |
| `000891` | `GooBelt_EvolutionResultTopic` ("What did you find?") |
| `000892` | `GooBelt_EvolutionResultInfo` |
| `000893` | `GooBelt_EvolutionResultBranch` |
| `000894` | `GooBelt_GooEvolutionView` |
| `000895` | `GooBelt_TrappedInWards` quest |
| `000896` | `GooBelt_WardedLockUntilPlayer` global (float) |
| `000897` | `GooBelt_TrappedReleaseTopic` ("I, err... did something I shouldn't have...") |
| `000898` | `GooBelt_TrappedReleaseInfo` |
| `000899` | `GooBelt_TrappedReleaseBranch` |
| `00089A` | `GooBelt_TrappedHowLongTopic` ("How long do you think until the goo relaxes?") |
| `00089B` | `GooBelt_TrappedHowLongInfo` |
| `00089C` | `GooBelt_TrappedHowLongBranch` |
| `00089D` | `GooBelt_TrappedInWardsView` |

Soul-Goo set records ([Soul-Goo set](devices/soul-goo.md#soul-goo-set); the Black set; fixed once allocated):

| FormID | Record |
| --- | --- |
| `00089E` | Black Soul-Goo Chastity Belt inventory |
| `00089F` | Black Soul-Goo Chastity Belt rendered |
| `0008A0` | Black Soul-Goo Catsuit inventory |
| `0008A1` | Black Soul-Goo Catsuit rendered |
| `0008A2` | Black Soul-Goo Gloves inventory |
| `0008A3` | Black Soul-Goo Gloves rendered |
| `0008A4` | Black Soul-Goo Ballet Boots inventory |
| `0008A5` | Black Soul-Goo Ballet Boots rendered |
| `0008A6` | Black Soul-Goo Hood inventory |
| `0008A7` | Black Soul-Goo Hood rendered |
| `0008A8` | `GooBelt_SoulGooMonitor` quest |
| `0008A9` | `GooBelt_WardedSpecialMsg` message (Warded Special menu) |
| `0008AA` | `GooBelt_WardedLockoutMsg` message (lockout extension ranges) |

The Soul-Goo rendered records link DD's ArmorAddons directly (no copies).

Bondage mode records ([panel gag](devices/bondage-mode.md#black-soul-goo-panel-gag-bondage-mode-part-1), [bondage mode](devices/bondage-mode.md#bondage-mode-part-2); range `0008AB`-`0008BF`; the range is full):

| FormID | Record |
| --- | --- |
| `0008AB` | Black Soul-Goo Panel Gag inventory |
| `0008AC` | Black Soul-Goo Panel Gag rendered |
| `0008AD` | `GooBelt_BondageMonitor` quest |
| `0008AE` | Black Soul-Goo Armbinder inventory |
| `0008AF` | Black Soul-Goo Armbinder rendered |
| `0008B0` | Black Soul-Goo Boxbinder inventory |
| `0008B1` | Black Soul-Goo Boxbinder rendered |
| `0008B2` | Black Soul-Goo Butterfly Binder inventory |
| `0008B3` | Black Soul-Goo Butterfly Binder rendered |
| `0008B4` | Soul-Goo Binding inventory (nameless) |
| `0008B5` | Soul-Goo Binding rendered (nameless) |
| `0008B6` | `GooBelt_BondageSpecialMsg` message (the restraints' Special menu) |
| `0008B7` | `GooBelt_BondageCombatAbility` ability (hidden; `IsInCombat == 1`) |
| `0008B8` | `GooBelt_BondageCombatEffect` magic effect (script `GooBelt_BondageCombatEffect`) |

Placed references `00082E`–`000833` are manual-source owned but keep their existing FormIDs for
save stability. Code-owned FormIDs stay below `0x1000`; new records created in Creation Kit use
`>= 0x1000`. Code-owned ranges, as in `tools/GooBelt.Records/Data/FormIds.cs`:
Goo-Steel Chastity Belt (Phase 1) `000800`-`00080D`, Goo Protection (Phase 2) `00080E`-`000879`
(including the Warded recipes), Goo Evolution and Trapped in Wards (Phase 3) `00087A`-`00089D`, Soul-Goo set `00089E`-`0008A8`, Warded Special menu `0008A9`-`0008AA`, Bondage mode `0008AB`-`0008BF`, bondage colours `0008F4`-`000902` (the 12 Red and White arm restraints `0008F4`-`0008FF` in the order Red then White, armbinder, boxbinder, butterfly, each inventory then rendered; then the form lists `000900`, `000901`, `000902`), armoured Soul-Goo sets `0008C0`-`0008F3` (48 armours in the order class Heavy then Light, colour Black, Red, White, piece Catsuit, Gloves, Boots, Hood, each inventory then rendered, then the four form lists `0008F0`-`0008F3`); The Pure Goo Belt quest `000904`-`000924` (the quest, its globals, the prototype belt, the recipe, Nicole's empty
outfit, the view and the dialogue); the Soul-Goo hood ArmorAddon copies `000925`-`00092A` (Default, Argonian, Khajiit, Orc, Red, White); Nicole gag speak `00092B`-`00092D`
(the dialogue branch, topic and response) and `00092E` (`GooBelt_NicoleGagQuietUntil`); the next free ID is `00092F`. The Warded
set's records are numbered within these ranges as listed above. Do not reuse or renumber existing
records. New records should use stable EditorIDs and the `GooBelt_` prefix where possible.

## Verification Policy

- Verify every library/API/framework behavior claim before code depends on it (see `AGENTS.md`).
- Automated checks must not be treated as engine proof. The plugin verifier and Papyrus compile
  are necessary but not sufficient; play-test checklists cover runtime behavior.
- Each phase round ends with plan checkboxes updated, verification evidence recorded, and manual
  residue listed for the user.
- Save/reload and console `SetStage` paths are part of the acceptance surface, not optional
  polish.
