# Goo-Steel Chastity Belt

## Core behavior

- Adds the **Goo-Steel Chastity Belt**, a black latex/steel chastity belt.
- Description: a chastity belt with goo worked into the metal, softening it and making it
  skin-tight, stopping goo from entering under the belt and blocking plugs and piercings.
- The belt cannot be escaped through struggling, cutting, or lockpicking. The
  only legitimate unlock is the **Soul Key**.
- The belt is protected as a DD/UD quest device. Removal must go through the mod's authorized
  path, not through ordinary DD/UD removal menus.
- The Soul Key is reusable; using it does not consume it. There is no Soul Key forge recipe: the key is
  bought from Nicole ([Goo Protection](../quests/goo-protection.md)).
- User-facing text is Goo-Steel. Existing belt EditorIDs/FormIDs (`GooBelt_GooResistant_*`) stay
  unchanged for save stability; new bra IDs use `GooSteel`. The ESP and repo name stay `GooBelt`.

## Crafting

- Belt recipe at a forge:
  - 1 × **Steel Chastity Belt (Padded)** (`zad_beltPaddedInventory`,
    `009A7B:Devious Devices - Integration.esm`).
  - 1 × **Concentrated Black Goo** (`UD_ConcentratedBlackGoo`,
    `1553DF:UnforgivingDevices.esp`). This is the spec's "Concentrated Goo".
- The belt recipe is journal-gated ([Goo Protection](../quests/goo-protection.md)).

## Inescapability and removal

- The rendered device carries the normal DD/UD device keywords and a quest-device marker; the
  inventory device carries the removal token and `zad_QuestItem`.
- A private removal token is registered into `UDCustomDeviceMain.UD_QuestKeywords` so UD's own
  quest-device path can remove the belt when authorized.
- `unlockRestrain` is overridden: the parent implementation is called only when removal is
  authorized: during UD's key-unlock minigame with the Soul Key (the `_keyUnlockDevice` override;
  merely holding the key does not authorize removal); through the scripted-removal path, which
  sets the player StorageUtil flag `GooBelt_RemovalAuthorized` (the Goo Evolution belt swap and
  Nicole's removal of the Warded belt; belts only); or during UD's MCM debug **Unlock all**
  (`UD_blockSlotUpdate`), which is always allowed.
  A belt UD has left marked unlocked while still worn is freed by the Soul Key when not sealed, and by
  scripted removals and UD's "Unlock all"; UD skips the key minigame in that state, so holding the key
  is the only check available.
- The token must be injected on demand as well as at init because UD can drop the registration
  after `UpdateQuestKeywords` or a reload.
- UD MCM debug **Remove All Devices** can remove the belt through its debug path. This is not an
  intended normal unlock.
- Weapon hits, struggle attempts, lockpicking, and ordinary device-menu removal must not reduce
  durability, health, or unlock state.

## Goo blocking

The belt blocks new devices from both goo paths:

- **Abadon goo** from traps and potions.
- **Purified Goo**, which spawns non-Abadon devices.

Blocked categories are:

- anal plugs;
- vaginal plugs;
- vaginal/genital piercings.

The rendered belt carries `zad_DeviousPlugAnal`, `zad_DeviousPlugVaginal`, and
`zad_DeviousPiercingsVaginal`.

The belt deliberately does **not** block nipple piercings; the [Goo-Steel Chastity Bra](#goo-steel-chastity-bra)
does. The belt does not block other device categories either (collars, gags, hand restraints and other bondage). The broader
protection comes from later sets: the [Warded set](warded.md) wards cursed chests and locks and its collar blocks
other collars, and the [Soul-Goo set](soul-goo.md) blocks heavy bondage, gags, blindfolds, mittens, hobbles and more.

Existing devices are not removed when the belt is equipped. DD's conflict handling only
unequips the new device on a slot conflict, so a plug or piercing equipped before the belt can
remain under it; the belt's worn keywords then block new ones.

## Visuals

- Custom texture set `GooBelt_LatexBlackTS`, using DD's **Lustrous Black** maps
  referenced by their DD paths (belt source TS `zadx_chastitybelt_ls_blackTS`,
  `000D62:Devious Devices - Expansion.esm`); the mod ships no copies.
- Custom female-only ArmorAddon `GooBelt_LatexBlackAA`, copied from DD's
  `zadx_chastitybelt_Padded_ls_BlackAA` (`058633:Devious Devices - Expansion.esm`) with the
  source female model and alternate textures.
- Ground/world model: DD's own `Devious\Devices\beltPadded_go.nif` with the ARMO world-model
  alternate textures (`MO2S`/`MO4S`) copied from DD's inventory ARMO and pointed at the mod's
  texture set. Both the inventory and rendered armors use it, so the inventory preview and the
  dropped model match the worn model. No patched NIF is shipped.
- TextureSet paths are relative to `Data\Textures`; do **not** prefix them with `textures\`.
- Do not change DD's own belt textures or add a global texture override. The mod ships no
  Goo-Steel DDS files; only the generated Warded textures are mod-owned.
- The belt must use the Lustrous Black appearance consistently in the world and in the
  inventory. If the inventory or world model shows a different texture, fix the relevant
  model/ArmorAddon/TextureSet rather than accepting a mismatch.
- Fine visual polish belongs to manual CK work, not automated records.

## Belt acceptance

- The belt equips, renders black on a female character, and hides the body slot correctly.
- Struggling, cutting, lockpicking, and ordinary removal are unavailable or ineffective.
- The Soul Key removes the belt and remains in inventory.
- The belt recipe consumes exactly one Steel Chastity Belt (Padded) and one Concentrated Black
  Goo.
- Abadon and Purified Goo cannot add anal/vaginal plugs or vaginal piercings while the belt is
  worn; nipple piercings can still be added.
- Pre-existing plugs/piercings stay equipped; new ones are blocked.
- Save/reload preserves the lock, the removal token, and the key behavior.
- Papyrus logs contain no GooBelt script errors during equip, struggle, removal, or reload.

## Goo-Steel Chastity Bra (post-quest)

The Goo-Steel Chastity Bra is an optional post-quest item. It is not required for the
Goo Protection quest and adds no quest stage or objective.

### Unlock

At `GooProtection` stage 70 or later, Nicole offers the top-level topic
**"Do you know how to make a goo-steel chastity bra to block piercings?"**
(68 characters). Nicole replies:
**"You already know. It's the same process as the chastity belt."** (61 characters).

The topic requires Nicole as the subject and `GooBelt_BraRecipeUnlocked == 0`. It disappears
once the recipe is unlocked, which shows "Nicole's instructions have unlocked the Goo-Steel
Chastity Bra recipe.". The topic is available at the same time as the key sale and the
three stage-70 lore topics.

### Recipe

The forge recipe creates one Goo-Steel Chastity Bra from:

- 1 × **Steel Chastity Bra (Padded)** (`zad_braPaddedInventory`,
  `01775A:Devious Devices - Integration.esm`);
- 1 × **Concentrated Black Goo** (`UD_ConcentratedBlackGoo`,
  `1553DF:UnforgivingDevices.esp`).

The recipe is gated by `GooBelt_BraRecipeUnlocked == 1` and is unavailable before the dialogue.

### Mechanics and blocking scope

- Female-only, matching the belt.
- Inescapable: struggle, cutting, lockpicking, weapon hits, and ordinary device-menu removal
  must not reduce durability or unlock it.
- Quest-device tagged with the private removal token, exactly like the belt. The reusable
  **Soul Key** is the authorized removal path.
- Blocks **other chastity bras and nipple piercings only**.
  - `zad_DeviousBra` on the rendered bra blocks equipping another bra and makes UD's
    `EquipFilterPiercingN` refuse menu-driven nipple piercings.
  - `zad_DeviousPiercingsNipple` (`Devious Devices - Assets.esm:0x00CA39`) on the rendered bra
    stops UD's Abadon outfit/goo routes, which only check that keyword and run silent equips
    that the bra filter allows. DD therefore counts the bra wearer as having nipple piercings
    for vibration effects.
  - The rendered ArmorAddon occupies slots 56 + 51 (`BODY` flags `0x04200000`) to hide nipple
    piercings.
- The belt must **not** carry `zad_DeviousPiercingsNipple`; nipple piercings are not blocked by
  the belt.
- The bra must **not** carry `zad_DeviousPlugAnal`, `zad_DeviousPlugVaginal`,
  `zad_DeviousPiercingsVaginal`, or `zad_BraNoBlockPiercings`.
- Anal plugs, vaginal plugs, and vaginal/genital piercings remain solely the belt's
  responsibility. The bra does not block those.
- The bra must not block collars, gags, hand restraints, or other device categories.

### Visuals

- Custom `GooBelt_BraLatexBlackTS` and `GooBelt_BraLatexBlackAA`.
- Female-only ARMA template copied from DD's `zadx_chastitybra_Padded_LS_BlackAA`
  (`0012D3:Devious Devices - Expansion.esm`), preserving its female model and its single
  `braPadded` index-0 alternate texture.
- The texture source is DD's **Lustrous Black** bra set (`zadx_chastitybra_ls_blackTS`,
  `05862A:Devious Devices - Expansion.esm`): `braPadded_ls_black_d.dds`,
  `braPadded_ls_n.dds`, `braPadded_ls_em.dds`, environment `devious\cubemaps\zad_chitin_e.dds`.
  The texture set names DD's own files; the mod ships no copies.
- Ground/world model: DD's `Devious\Devices\braPadded_go.nif` with ARMO world-model alternate
  textures copied from DD's inventory ARMO and pointed at the mod's texture set.
- Both the inventory and rendered armors use it so inventory, ground, and worn appearances
  match.
- No global DD texture override; DD's own bra keeps its own texture.
- TextureSet paths are relative to `Data\Textures`; never prefix them with `textures\`.

### Persistence and edge cases

- The recipe unlock, worn bra, and Soul Key removal persist across save/reload.
- The topic is absent before stage 70 and after the recipe is unlocked.
- The bra remains removable with the Soul Key after the quest reaches stage 100.
- Console `SetStage` jumps cannot make the topic appear before stage 70.

### Manual acceptance

- At stage 70+, Nicole offers the exact bra question and gives the exact response; the topic
  disappears after unlocking the recipe.
- The bra recipe appears at a forge only after the dialogue and consumes exactly one Steel
  Chastity Bra (Padded) and one Concentrated Black Goo.
- The bra equips, renders in the Lustrous Black appearance in inventory, on the ground, and
  worn.
- The bra blocks a second chastity bra and nipple piercings.
- The bra does **not** block anal/vaginal plugs or genital piercings; those remain belt-only.
- The bra cannot be struggled out of, cut, or lockpicked; the Soul Key removes it and remains
  in inventory.
- Save/reload preserves the bra, the lock, and the recipe unlock.

## Soul Key

There is only one Soul Key: the reusable key Nicole sells (Goo Protection).
