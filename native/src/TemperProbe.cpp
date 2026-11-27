// T-probe 2: can native code read the temper (ExtraHealth) of the slotless armored Soul-Goo inventory item, and does
// the same value on the worn slotted rendered item raise the armor rating the game counts?
//
//   gbtemper [read]  Logs every worn GooBelt.esp armor with its ExtraHealth and temperFactor, and the player's armor
//                    figures.
//   gbtemper seed <value>
//                    Simulates the forge: writes ExtraHealth=<value> (1.0-2.0, default 1.5) onto each worn slotless
//                    inventory item that pairs with a worn slotted rendered piece, then reads. Rendered items are
//                    untouched.
//   gbtemper apply   Also copies each inventory item's ExtraHealth onto its rendered item's worn extra list, asks the
//                    engine to recount worn armor, then unequips and re-equips the rendered items, logging at each step.
//
// Output goes to the console and to GooBeltNative.log in the SKSE log folder. This is a probe: it has no hooks besides
// the console command and changes nothing until `seed` or `apply` is typed.

#include "TemperProbe.h"

#include <cstdlib>
#include <format>

namespace GooBelt::TemperProbe
{
    namespace
    {
        constexpr std::string_view kPluginFile = "GooBelt.esp";
        // An unused vanilla console command (it only ever did anything in Bethesda's internal builds), which is the
        // usual one for SKSE plugins to take over.
        constexpr std::string_view kReplacedCommand = "BetaComment";
        constexpr const char*      kCommandName = "gbtemper";
        constexpr const char*      kCommandHelp = "GooBelt temper probe: gbtemper [read|apply|seed <1.0-2.0>]";

        // Delays between the apply steps that need the engine to settle (equip changes are applied over frames).
        // Health written by `seed` when no value is given, and the range the forge's temper can produce.
        constexpr float kDefaultSeedHealth = 1.5F;
        constexpr float kMinSeedHealth = 1.0F;
        constexpr float kMaxSeedHealth = 2.0F;

        constexpr auto kUnequipDelay = 500ms;
        constexpr auto kEquipDelay = 1000ms;
        constexpr auto kFinalReadDelay = 2000ms;

        enum class Piece
        {
            Body,
            Hands,
            Feet,
            Head,
        };

        struct PieceKeywords
        {
            Piece            piece;
            std::string_view name;
            // Carried by the slotless inventory item and by the slotted rendered item respectively.
            std::string_view inventoryKeyword;
            std::string_view renderedKeyword;
        };

        constexpr PieceKeywords kPieces[] = {
            { Piece::Body, "body", "ClothingBody", "ArmorCuirass" },
            { Piece::Hands, "hands", "ClothingHands", "ArmorGauntlets" },
            { Piece::Feet, "feet", "ClothingFeet", "ArmorBoots" },
            { Piece::Head, "head", "ClothingHead", "ArmorHelmet" },
        };

        // Logged when present so the record layout can be checked against the design without SSEEdit.
        constexpr std::string_view kLoggedKeywords[] = {
            "ClothingBody", "ClothingHands", "ClothingFeet", "ClothingHead",
            "ArmorCuirass", "ArmorGauntlets", "ArmorBoots", "ArmorHelmet",
            "ArmorLight", "ArmorHeavy", "ArmorClothing",
        };

        struct WornItem
        {
            RE::TESObjectARMO*      armor;
            RE::InventoryEntryData* entry;
            RE::ExtraDataList*      wornList;
            bool                    slotless;
            std::optional<Piece>    piece;
        };

        RE::SCRIPT_PARAMETER commandParams[] = {
            { "read|apply|seed", RE::SCRIPT_PARAM_TYPE::kChar, true },
            { "value", RE::SCRIPT_PARAM_TYPE::kChar, true },
        };

        void Report(const std::string& a_line)
        {
            SKSE::log::info("{}", a_line);
            if (auto* console = RE::ConsoleLog::GetSingleton()) {
                console->Print("%s", a_line.c_str());
            }
        }

        std::optional<float> GetHealth(const RE::ExtraDataList* a_list)
        {
            const auto* health = a_list ? a_list->GetByType<RE::ExtraHealth>() : nullptr;
            return health ? std::optional<float>(health->health) : std::nullopt;
        }

        std::string FormatHealth(std::optional<float> a_health)
        {
            return a_health ? std::format("{:.4f}", *a_health) : "none";
        }

        // The temper factor Scrab's Papyrus Extender GetTemperFactor reads; set by the forge alongside ExtraHealth.
        std::optional<float> GetTemperFactor(const RE::ExtraDataList* a_list)
        {
            const auto* display = a_list ? a_list->GetByType<RE::ExtraTextDisplayData>() : nullptr;
            return display ? std::optional<float>(display->temperFactor) : std::nullopt;
        }

        bool IsWornList(const RE::ExtraDataList* a_list)
        {
            return a_list && (a_list->HasType(RE::ExtraDataType::kWorn) || a_list->HasType(RE::ExtraDataType::kWornLeft));
        }

        // Keywords first, as the records are designed; the biped slot is a fallback for a rendered item whose
        // keywords do not match (logged, so a mismatch is visible).
        std::optional<Piece> ClassifyPiece(RE::TESObjectARMO* a_armor)
        {
            for (const auto& keywords : kPieces) {
                if (a_armor->HasKeywordString(keywords.inventoryKeyword) || a_armor->HasKeywordString(keywords.renderedKeyword)) {
                    return keywords.piece;
                }
            }
            using Slot = RE::BGSBipedObjectForm::BipedObjectSlot;
            if (a_armor->HasPartOf(Slot::kBody)) {
                return Piece::Body;
            }
            if (a_armor->HasPartOf(Slot::kHands)) {
                return Piece::Hands;
            }
            if (a_armor->HasPartOf(Slot::kFeet)) {
                return Piece::Feet;
            }
            if (a_armor->HasPartOf(Slot::kHead) || a_armor->HasPartOf(Slot::kHair)) {
                return Piece::Head;
            }
            return std::nullopt;
        }

        std::string_view PieceName(std::optional<Piece> a_piece)
        {
            if (!a_piece) {
                return "unknown";
            }
            for (const auto& keywords : kPieces) {
                if (keywords.piece == *a_piece) {
                    return keywords.name;
                }
            }
            return "unknown";
        }

        std::string_view ArmorTypeName(RE::TESObjectARMO* a_armor)
        {
            if (a_armor->IsHeavyArmor()) {
                return "heavy";
            }
            if (a_armor->IsLightArmor()) {
                return "light";
            }
            return "clothing";
        }

        // Every worn armor from GooBelt.esp, read from the player's InventoryChanges (where tempering stores
        // ExtraHealth), one row per worn extra list.
        std::vector<WornItem> CollectWorn(RE::PlayerCharacter* a_player)
        {
            std::vector<WornItem> items;
            auto*                 changes = a_player->GetInventoryChanges();
            if (!changes || !changes->entryList) {
                return items;
            }
            for (auto* entry : *changes->entryList) {
                if (!entry || !entry->object || !entry->extraLists) {
                    continue;
                }
                auto* armor = entry->object->As<RE::TESObjectARMO>();
                if (!armor) {
                    continue;
                }
                const auto* file = armor->GetFile(0);
                if (!file || file->GetFilename() != kPluginFile) {
                    continue;
                }
                for (auto* list : *entry->extraLists) {
                    if (IsWornList(list)) {
                        items.push_back({ armor, entry, list, armor->GetSlotMask().underlying() == 0, ClassifyPiece(armor) });
                    }
                }
            }
            return items;
        }

        // The worn slotted rendered item of the same piece as a slotless inventory item, or end() when none.
        std::vector<WornItem>::const_iterator FindRendered(const std::vector<WornItem>& a_items, const WornItem& a_inventory)
        {
            return std::ranges::find_if(a_items, [&](const WornItem& a_item) {
                return !a_item.slotless && a_item.piece && a_item.piece == a_inventory.piece;
            });
        }

        void LogArmorFigures(RE::PlayerCharacter* a_player, std::string_view a_label)
        {
            const float damageResist = a_player->AsActorValueOwner()->GetActorValue(RE::ActorValue::kDamageResist);
            Report(std::format(
                "[{}] DamageResist={:.2f} CalcArmorRating={:.2f} runtime armorRating={:.2f}",
                a_label,
                damageResist,
                a_player->CalcArmorRating(),
                a_player->GetActorRuntimeData().armorRating));
        }

        void LogItems(RE::PlayerCharacter* a_player, const std::vector<WornItem>& a_items)
        {
            if (a_items.empty()) {
                Report("No worn armor from GooBelt.esp.");
                return;
            }
            for (const auto& item : a_items) {
                std::string keywords;
                for (const auto keyword : kLoggedKeywords) {
                    if (item.armor->HasKeywordString(keyword)) {
                        keywords += keywords.empty() ? "" : ",";
                        keywords += keyword;
                    }
                }
                // Other copies of the same record (not worn) can carry their own ExtraHealth; list them too.
                std::string otherLists;
                for (auto* list : *item.entry->extraLists) {
                    if (list && list != item.wornList) {
                        otherLists += std::format(" {}", FormatHealth(GetHealth(list)));
                    }
                }
                Report(std::format(
                    "{:08X} '{}' {} slots={:08X} type={} piece={} keywords=[{}] base={:.2f} itemArmorValue={:.2f} "
                    "worn ExtraHealth={} temperFactor={} otherLists=[{}]",
                    item.armor->GetFormID(),
                    item.armor->GetName(),
                    item.slotless ? "slotless" : "slotted",
                    item.armor->GetSlotMask().underlying(),
                    ArmorTypeName(item.armor),
                    PieceName(item.piece),
                    keywords,
                    item.armor->GetArmorRating(),
                    a_player->GetArmorValue(item.entry),
                    FormatHealth(GetHealth(item.wornList)),
                    FormatHealth(GetTemperFactor(item.wornList)),
                    otherLists));
            }
        }

        void Read(RE::PlayerCharacter* a_player, std::string_view a_label)
        {
            LogItems(a_player, CollectWorn(a_player));
            LogArmorFigures(a_player, a_label);
        }

        // Copies each tempered inventory item's ExtraHealth onto the worn rendered item of the same piece; returns the
        // rendered FormIDs written and the health given to each.
        std::vector<std::pair<RE::FormID, float>> WriteRenderedHealth(const std::vector<WornItem>& a_items)
        {
            std::vector<std::pair<RE::FormID, float>> written;
            for (const auto& inventory : a_items) {
                if (!inventory.slotless) {
                    continue;
                }
                const auto pieceName = PieceName(inventory.piece);
                const auto health = GetHealth(inventory.wornList);
                if (!health) {
                    Report(std::format("{:08X} ({}): inventory item has no ExtraHealth (not tempered); skipped.", inventory.armor->GetFormID(), pieceName));
                    continue;
                }
                const auto rendered = FindRendered(a_items, inventory);
                if (rendered == a_items.end()) {
                    Report(std::format("{:08X} ({}): no worn slotted GooBelt.esp item for this piece; skipped.", inventory.armor->GetFormID(), pieceName));
                    continue;
                }
                if (auto* existing = rendered->wornList->GetByType<RE::ExtraHealth>()) {
                    existing->health = *health;
                } else {
                    // TES_HEAP_REDEFINE_NEW: allocated on the game heap, which the extra list frees with the item.
                    rendered->wornList->Add(new RE::ExtraHealth(*health));
                }
                written.emplace_back(rendered->armor->GetFormID(), *health);
                Report(std::format(
                    "{:08X} -> {:08X} ({}): wrote ExtraHealth={:.4f}, worn list now reads {}",
                    inventory.armor->GetFormID(),
                    rendered->armor->GetFormID(),
                    pieceName,
                    *health,
                    FormatHealth(GetHealth(rendered->wornList))));
            }
            return written;
        }

        // Simulates the forge: writes the health onto each paired slotless inventory item's worn extra list. Rendered
        // items are not touched.
        void Seed(RE::PlayerCharacter* a_player, float a_health)
        {
            const auto items = CollectWorn(a_player);
            for (const auto& inventory : items) {
                if (!inventory.slotless) {
                    continue;
                }
                const auto pieceName = PieceName(inventory.piece);
                if (FindRendered(items, inventory) == items.end()) {
                    Report(std::format("{:08X} ({}): no worn slotted GooBelt.esp item for this piece; skipped.", inventory.armor->GetFormID(), pieceName));
                    continue;
                }
                if (auto* existing = inventory.wornList->GetByType<RE::ExtraHealth>()) {
                    existing->health = a_health;
                } else {
                    inventory.wornList->Add(new RE::ExtraHealth(a_health));
                }
                Report(std::format(
                    "{:08X} ({}): seeded ExtraHealth={:.4f}, worn list now reads {}",
                    inventory.armor->GetFormID(),
                    pieceName,
                    a_health,
                    FormatHealth(GetHealth(inventory.wornList))));
            }
            Read(a_player, "after seed");
        }

        // The extra list of the rendered item that carries the written health, preferring the worn one.
        RE::ExtraDataList* FindRenderedList(RE::PlayerCharacter* a_player, RE::FormID a_formID, bool a_wantWorn)
        {
            auto* changes = a_player->GetInventoryChanges();
            if (!changes || !changes->entryList) {
                return nullptr;
            }
            for (auto* entry : *changes->entryList) {
                if (!entry || !entry->object || entry->object->GetFormID() != a_formID || !entry->extraLists) {
                    continue;
                }
                for (auto* list : *entry->extraLists) {
                    if (list && IsWornList(list) == a_wantWorn && (a_wantWorn || GetHealth(list))) {
                        return list;
                    }
                }
            }
            return nullptr;
        }

        void UnequipRendered(const std::vector<std::pair<RE::FormID, float>>& a_written)
        {
            auto* player = RE::PlayerCharacter::GetSingleton();
            auto* equipManager = RE::ActorEquipManager::GetSingleton();
            for (const auto& [formID, health] : a_written) {
                auto* armor = RE::TESForm::LookupByID<RE::TESObjectARMO>(formID);
                auto* list = FindRenderedList(player, formID, true);
                if (!armor || !list) {
                    Report(std::format("{:08X}: not worn any more before the unequip; skipped.", formID));
                    continue;
                }
                // No queue, forced (the equip "prevent removal" flag), silent, applied now.
                const bool removed = equipManager->UnequipObject(player, armor, list, 1, nullptr, false, true, false, true);
                Report(std::format("{:08X}: UnequipObject returned {}", formID, removed));
            }
            LogArmorFigures(player, "after unequip");
        }

        void EquipRendered(const std::vector<std::pair<RE::FormID, float>>& a_written)
        {
            auto* player = RE::PlayerCharacter::GetSingleton();
            auto* equipManager = RE::ActorEquipManager::GetSingleton();
            for (const auto& [formID, health] : a_written) {
                auto* armor = RE::TESForm::LookupByID<RE::TESObjectARMO>(formID);
                if (!armor) {
                    continue;
                }
                auto* list = FindRenderedList(player, formID, false);
                if (!list) {
                    // UD or DD may already have re-equipped it, or the unequip merged the stack; log what is there.
                    Report(std::format("{:08X}: no unworn copy with ExtraHealth; worn copy reads {}", formID, FormatHealth(GetHealth(FindRenderedList(player, formID, true)))));
                    continue;
                }
                Report(std::format("{:08X}: re-equipping the copy with ExtraHealth={}", formID, FormatHealth(GetHealth(list))));
                equipManager->EquipObject(player, armor, list, 1, nullptr, false, true, false, true);
            }
        }

        void Apply(RE::PlayerCharacter* a_player)
        {
            const auto items = CollectWorn(a_player);
            LogItems(a_player, items);
            LogArmorFigures(a_player, "before write");

            const auto written = WriteRenderedHealth(items);
            LogArmorFigures(a_player, "after write");
            if (written.empty()) {
                Report("Nothing written; the recount and re-equip steps are skipped.");
                return;
            }

            // The engine's own "worn armor changed" handler: the closest CommonLib exposes to an armor recount that
            // does not go through an equip event, so UD and DD do not see it.
            a_player->WornArmorChanged();
            LogArmorFigures(a_player, "after WornArmorChanged");

            // Equip changes are applied over later frames, so each step runs as a game-thread task after a delay
            // counted on a worker thread; the game thread never sleeps.
            std::thread([written]() {
                const auto* tasks = SKSE::GetTaskInterface();
                std::this_thread::sleep_for(kUnequipDelay);
                tasks->AddTask([written]() { UnequipRendered(written); });
                std::this_thread::sleep_for(kEquipDelay);
                tasks->AddTask([written]() { EquipRendered(written); });
                std::this_thread::sleep_for(kFinalReadDelay);
                tasks->AddTask([]() { Read(RE::PlayerCharacter::GetSingleton(), "after re-equip"); });
            }).detach();
        }

        bool Execute(
            const RE::SCRIPT_PARAMETER*          a_paramInfo,
            RE::SCRIPT_FUNCTION::ScriptData*     a_scriptData,
            RE::TESObjectREFR*                   a_thisObj,
            RE::TESObjectREFR*                   a_containingObj,
            RE::Script*                          a_scriptObj,
            RE::ScriptLocals*                    a_locals,
            [[maybe_unused]] double&             a_result,
            std::uint32_t&                       a_opcodeOffsetPtr)
        {
            // The engine's parser fills a kChar parameter into a caller buffer; 512 matches its line buffer.
            char argument[512]{};
            char valueArgument[512]{};
            RE::Script::ParseParameters(a_paramInfo, a_scriptData, a_opcodeOffsetPtr, a_thisObj, a_containingObj, a_scriptObj, a_locals, argument, valueArgument);
            const std::string_view mode{ argument };

            auto* player = RE::PlayerCharacter::GetSingleton();
            if (!player) {
                Report("gbtemper: no player.");
                return true;
            }
            if (mode.empty() || mode == "read") {
                Report("gbtemper read");
                Read(player, "read");
            } else if (mode == "apply") {
                Report("gbtemper apply");
                Apply(player);
            } else if (mode == "seed") {
                float health = kDefaultSeedHealth;
                if (valueArgument[0] != '\0') {
                    char* end = nullptr;
                    health = std::strtof(valueArgument, &end);
                    if (end == valueArgument || *end != '\0' || !(health >= kMinSeedHealth && health <= kMaxSeedHealth)) {
                        Report(std::format("gbtemper seed: '{}' is not a number from {:.1f} to {:.1f}.", valueArgument, kMinSeedHealth, kMaxSeedHealth));
                        return true;
                    }
                }
                Report(std::format("gbtemper seed {:.4f}", health));
                Seed(player, health);
            } else {
                Report(kCommandHelp);
            }
            return true;
        }
    }

    void Install()
    {
        auto* command = RE::SCRIPT_FUNCTION::LocateConsoleCommand(kReplacedCommand);
        if (!command) {
            SKSE::log::error("Console command {} not found; gbtemper is not installed.", kReplacedCommand);
            return;
        }
        command->functionName = kCommandName;
        command->shortName = kCommandName;
        command->helpString = kCommandHelp;
        command->referenceFunction = false;
        command->SetParameters(commandParams);
        command->executeFunction = &Execute;
        command->conditionFunction = nullptr;
        SKSE::log::info("Installed console command {} in place of {}.", kCommandName, kReplacedCommand);
    }
}
