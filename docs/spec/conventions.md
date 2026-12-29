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
- Code-owned FormIDs stay below `0x1000`; new source records use `>= 0x1000` (see "Record and FormID Conventions").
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

### Packaging and walkthrough

- The package is a FOMOD built from a clean tree (`packaging/fomod/`, built by `tools/build-package.sh`) with a "Nicole's hair" step: Vanilla hair (default unless KS Hairdo's.esp is active) or the KS Hairdos hair (default when it is) (`GooBelt - KS Hair.esp`).
- A GitHub Actions workflow (`.github/workflows/build.yml`) builds a CI-versioned package from
  pinned dependencies and uploads it.
- The player-facing instructions are `packaging/README.txt`; the shipped smoke test is
  `packaging/TESTPLAN.txt` and the detailed regression plan is `docs/testplan-full.txt`.

### Blocking quest lines

Some of Nicole's quest-progress lines are `Blocking` dialogue rather than player prompts. The topic has no
player prompt: when the player activates Nicole at the right stage she speaks first, immediately, with no hello
and no menu first (reasoned, unverified; in-game check in the PG-series of `docs/testplan-full.txt`).

- The INFO's condition is "quest stage == X". The stage advances in the existing end-of-line (`OnEnd`)
  fragment, as it did for the prompt version. If the speech is interrupted, or a device removal fails, the stage
  does not advance and she gives the whole speech again the next time the player talks to her. That repeat is
  the retry. Exception: The Pure Goo Suit stage 50 advances to stage 60 before it removes the spare suit (the removal
  is slow and the speech replayed during it); a failed removal is covered by that quest's "Can you get me out of this
  suit?" fallback topic instead of a repeat.
- Topic priority 70 orders these topics within their quest. Across quests the higher quest priority is assumed to
  win between Blocking branches (reasoned, unverified; see `AGENTS.md` known caveats). Nicole's follower quest (priority
  60) outranks these quests (50), so the starting INFOs of its favor Blocking branch and its gagged-talk Blocking
  branch carry seven `GetStage <quest> != <stage>` conditions, one per line below, and step aside exactly when one of
  these lines is eligible. DD's gag quest (priority 0) loses to our quests (50). These lines therefore win even
  while the player is gagged or in favor mode.
- Goodbye flags are unchanged: some lines end the conversation, the others drop into her normal topic menu.
- The quest objective that points at Nicole stays.
- No prompt for these topics shows in her menu.

The seven Blocking lines: Goo Protection stage 65 (`GooBelt_NicoleGooDoneTopic`), The Pure Goo Belt stages 35,
45 and 60 (`GooBelt_PureGooResultTopic`, `GooBelt_PureGooBriefingTopic`, `GooBelt_PureGooReleaseTopic`), Goo
Evolution stages 20 and 50 (`GooBelt_EvolutionBriefingTopic`, `GooBelt_EvolutionResultTopic`) and The Pure Goo
Suit stage 50 (`GooBelt_PureGooSuitTestTopic`).

### Scripted conjuration effect

A device a script conjures plays a GooBelt conjuration pulse: `GooBelt_ConjureSpell` carries a
harmless `GooBelt_ConjureEffect` copied from a vanilla conjuration hit visual. It is delivered to
the target actor, and `GooBelt_Utils.CastConjureEffect` calls `Cast(player, player)` so the visual
lands on the player. The helper resolves the spell at runtime and plays it once per successful
scripted action, only when that action fitted at least one new piece. Goo Evolution's belt
transformation and the Autonomous Master gear use the same helper.

Included: the Autonomous Master's summoned contract gear, optional gear and Pet suit, and Goo
Evolution's belt transformation. Excluded because the plot has the device physically fitted or
formed rather than conjured: Goo Evolution's initial fitting, The Pure Goo Belt and The Pure Goo
Suit (Nicole fits them), bondage mode (the goo forms over the wearer), Nicole's Ring, the Dwemer
Implant, NPC equipment, manual equips, and repair, jail-recovery, load-retry or re-lock paths.

## Record and FormID Conventions

`tools/GooBelt.Records/Data/FormIds.cs` (named `FormKey` fields) is the single list of code-owned record IDs and
their EditorIDs; `Data/ManualIds.cs` lists the manual/CK-owned ones and `Data/GameForms.cs` other plugins' IDs
(never literals). IDs are fixed once allocated: never renumber or reuse one. `Verify/FormIdAudit.cs` rejects
undeclared, ungenerated or duplicate IDs. The house location is not code-owned: `GooBelt_NicoleHouseLocation` is
source-authored at a manual FormID, with `GooBelt_NicoleHouseMapMarker`. IDs the generator no longer creates stay
retired and are recorded in `FormIds.cs` comments.

Reused IDs: `0x000AD6-0x000ADB` were Nicole-only gag records until 0.3.170; they keep their FormIDs and are now the shared
`GooBelt_SoulGoo{Black,Red,White}Gag_*` large ball gags (EditorIDs `GooBelt_SoulGoo{Black,Red,White}Gag_Inventory` / `_Rendered`), and the FormList
`GooBelt_BondageGags` has its own ID at `0x000AF0` (`0x000AEE` and `0x000AEF` stay retired).

`0x0008AB` and `0x0008AC` (the Black Soul-Goo Panel Gag, `GooBelt_SoulGooGag_Inventory` / `_Rendered`) are retired since 0.3.171: never reuse them.

The Autonomous Master block is `0x000AFA`-`0x000B21` (belt pair, controller, contract messages, pet suit pair and mark, Steel gear pairs, MCM gear messages, the gear keyword, the Favor menu, the bra addon copy, the bra-fitted popup and the four gear fit-pending globals). The Dwemer Control block is `0x000B22`-`0x000B34` (manager and visible quests, globals, acquisition messages, the three Fortify MGEFs, research INFO, found-first topic/INFO/branch, manager view and the three wellness ability spells); `0x000B29` was the wellness ObjectEffect and is retired since 0.3.214. The conjuration visual is `0x000B35`/`0x000B36` (`GooBelt_ConjureEffect`/`GooBelt_ConjureSpell`). The bondage color lists are `0x000B37`-`0x000B3C` (`SoulGooRed/WhiteBoots/Gloves/HoodsRenderedList`). The next free code-owned ID is `0x000B3D`.

The placed references `GooBelt_JournalRef`, `GooBelt_NicoleRef`, `GooBeltNicoleHouseInterior`,
`GooBelt_NicoleHouseMapMarker`, `GooBelt_Forge` and `GooBelt_Smelter` are manual-source owned and keep their
FormIDs for save stability. Code-owned FormIDs stay below `0x1000`; new records created in Creation Kit use
`>= 0x1000`. New records use stable EditorIDs and the `GooBelt_` prefix where possible.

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
- The verifier checks wiring and load-bearing values only; exact player-facing text lives in `docs/spec/` and is not
  asserted, except The Pure Goo Suit and Nicole's location-comment verifiers assert their lines literally, so a wording
  change there also needs the verifier updated.
- Automated checks must not be treated as engine proof. The plugin verifier and Papyrus compile
  are necessary but not sufficient; play-test checklists cover runtime behavior.
- Each batch ends with the owning docs updated, verification evidence recorded, and manual
  residue listed for the user.
- Save/reload and console `SetStage` paths are part of the acceptance surface, not optional
  polish.
