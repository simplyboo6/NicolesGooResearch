// Papyrus natives that make the temper of an armored Soul-Goo piece count.
//
// Each armored piece is two ARMO records: a slotless inventory item (the one the player tempers, and the one DD keeps equipped)
// and a slotted rendered copy whose armor rating is the one the game counts. The forge writes the temper (ExtraHealth) onto the
// inventory item's worn extra list only. The engine reads a worn item's temper when it is equipped, so CopyWornTemper copies the
// value onto the rendered copy's worn list and the Papyrus caller then quietly unequips and re-equips that copy. Verified in game
// (PLAN.md, docs/native-temper-probe.md): writing the value alone, or Actor::WornArmorChanged(), does not change the counted armor.
//
// The plugin has no threads, event sinks or tasks of its own. Everything runs inside a Papyrus call. Natives registered without
// the callable-from-tasklets flag (the default here) run on Papyrus VM job threads (observed: the play test showed several
// different thread ids, not the kDataLoaded one). Different ids do not show whether the main thread is blocked meanwhile. The
// context matches SKSE's own WornObject.SetItemHealthPercent and EquipItemEx (SKSE PapyrusWornObject.cpp:526, :384-390,
// :103-118), which walk the inventory the same unlocked way and edit ExtraHealth, here through CommonLib's locking
// ExtraDataList accessors. RemoveWeakestCopies also calls Actor::RemoveItem on a worn list from this context (reasoned,
// unverified: removing a worn entry off the main thread). Remaining risk (reasoned, unverified): another VM
// thread changing the same actor's entryList mid-walk, as with the vanilla and SKSE natives. The 0.3.161 plugin ran from SKSE's
// AddTask queue, which SKSE also drains from a BSJobs worker, and crashed walking an inventory list while UD re-rendered devices
// after a load.

#include "Tempering.h"

#include <atomic>
#include <algorithm>
#include <cmath>

namespace GooBelt::Tempering
{
    namespace
    {
        constexpr std::string_view kScript = "GooBeltNative"sv;
        constexpr std::int32_t     kVersion = 2;

        // An item without ExtraHealth has the base health factor.
        constexpr float kBaseHealth = 1.0F;
        // The forge's temper values are far apart (multiples of 0.01 or more); this only absorbs float noise.
        constexpr float kHealthEpsilon = 0.001F;
        // Returned by GetWornTemper when the item is not worn or the arguments are unusable.
        constexpr float kNotWorn = -1.0F;
        // The most copies one RemoveWeakestCopies call removes.
        constexpr int kMaxRemovals = 16;

        std::atomic<std::thread::id> dataLoadedThread{};
        std::atomic_bool             firstCallLogged{ false };

        // Logs the thread of the first native call once, beside the kDataLoaded one.
        void NoteFirstCall()
        {
            if (!firstCallLogged.exchange(true)) {
                std::ostringstream first;
                first << std::this_thread::get_id();
                std::ostringstream loaded;
                loaded << dataLoadedThread.load();
                SKSE::log::info("First native call on thread {}; kDataLoaded was on thread {}.", first.str(), loaded.str());
            }
        }

        bool IsWornList(const RE::ExtraDataList* a_list)
        {
            // HasType takes the list's own lock.
            return a_list && (a_list->HasType(RE::ExtraDataType::kWorn) || a_list->HasType(RE::ExtraDataType::kWornLeft));
        }

        float HealthOf(const RE::ExtraDataList* a_list)
        {
            // GetByType takes the list's own lock.
            const auto* health = a_list->GetByType<RE::ExtraHealth>();
            return health ? health->health : kBaseHealth;
        }

        // The worn extra list of an item in the actor's inventory. The pointer is used within the one native call and never kept.
        // The inventory is not force-initialized (a_noInit): an actor without one has nothing worn that we could read.
        RE::ExtraDataList* FindWornList(RE::Actor* a_actor, const RE::TESObjectARMO* a_armor)
        {
            auto* changes = a_actor->GetInventoryChanges(true);
            if (!changes || !changes->entryList) {
                return nullptr;
            }
            for (auto* entry : *changes->entryList) {
                if (!entry || !entry->object || entry->object != a_armor || !entry->extraLists) {
                    continue;
                }
                for (auto* list : *entry->extraLists) {
                    if (list && IsWornList(list)) {
                        return list;
                    }
                }
            }
            return nullptr;
        }

        // The highest ExtraHealth over every extra list of the item's inventory entries, worn or not.
        // Returns kBaseHealth when none carries one.
        float MaxHealthOf(RE::Actor* a_actor, const RE::TESObjectARMO* a_armor)
        {
            float best = kBaseHealth;
            auto* changes = a_actor->GetInventoryChanges(true);
            if (!changes || !changes->entryList) {
                return best;
            }
            for (auto* entry : *changes->entryList) {
                if (!entry || entry->object != a_armor || !entry->extraLists) {
                    continue;
                }
                for (auto* list : *entry->extraLists) {
                    if (list) {
                        best = std::max(best, HealthOf(list));
                    }
                }
            }
            return best;
        }

        void SetHealth(RE::ExtraDataList* a_list, float a_health)
        {
            if (std::abs(a_health - kBaseHealth) <= kHealthEpsilon) {
                a_list->RemoveByType(RE::ExtraDataType::kHealth);
            } else if (auto* existing = a_list->GetByType<RE::ExtraHealth>()) {
                existing->health = a_health;
            } else {
                // The extra list takes ownership and frees it with the item.
                a_list->Add(new RE::ExtraHealth(a_health));
            }
        }

        float GetWornTemper(RE::StaticFunctionTag*, RE::Actor* a_actor, RE::TESObjectARMO* a_item)
        {
            NoteFirstCall();
            if (!a_actor || !a_item) {
                SKSE::log::info("GetWornTemper: bad arguments.");
                return kNotWorn;
            }
            const auto* list = FindWornList(a_actor, a_item);
            if (!list) {
                SKSE::log::info("GetWornTemper: actor {:08X} item {:08X} is not worn.", a_actor->GetFormID(), a_item->GetFormID());
                return kNotWorn;
            }
            const auto health = HealthOf(list);
            SKSE::log::info("GetWornTemper: actor {:08X} item {:08X} reads {:.4f}.", a_actor->GetFormID(), a_item->GetFormID(), health);
            return health;
        }

        // Writes the temper onto the item's worn entry; the caller re-equips the item when it is rendered. True only on change.
        bool SetWornTemper(RE::StaticFunctionTag*, RE::Actor* a_actor, RE::TESObjectARMO* a_item, float a_health)
        {
            NoteFirstCall();
            if (!a_actor || !a_item || !std::isfinite(a_health) || a_health <= 0.0F) {
                SKSE::log::info("SetWornTemper: bad arguments.");
                return false;
            }
            auto* list = FindWornList(a_actor, a_item);
            if (!list) {
                SKSE::log::info("SetWornTemper: actor {:08X} item {:08X} is not worn.", a_actor->GetFormID(), a_item->GetFormID());
                return false;
            }
            const auto current = HealthOf(list);
            if (std::abs(a_health - current) <= kHealthEpsilon) {
                return false;
            }
            SetHealth(list, a_health);
            SKSE::log::info("SetWornTemper: actor {:08X} item {:08X}: {:.4f} -> {:.4f}.", a_actor->GetFormID(), a_item->GetFormID(), current,
                a_health);
            return true;
        }

        float GetMaxTemper(RE::StaticFunctionTag*, RE::Actor* a_actor, RE::TESObjectARMO* a_item)
        {
            NoteFirstCall();
            if (!a_actor || !a_item) {
                SKSE::log::info("GetMaxTemper: bad arguments.");
                return kNotWorn;
            }
            const auto best = MaxHealthOf(a_actor, a_item);
            SKSE::log::info("GetMaxTemper: actor {:08X} item {:08X} reads {:.4f}.", a_actor->GetFormID(), a_item->GetFormID(), best);
            return best;
        }

        bool CopyWornTemper(RE::StaticFunctionTag*, RE::Actor* a_actor, RE::TESObjectARMO* a_inventory, RE::TESObjectARMO* a_rendered)
        {
            NoteFirstCall();
            if (!a_actor || !a_inventory || !a_rendered) {
                SKSE::log::info("CopyWornTemper: bad arguments.");
                return false;
            }
            const auto* source = FindWornList(a_actor, a_inventory);
            auto*       target = FindWornList(a_actor, a_rendered);
            if (!source || !target) {
                SKSE::log::info("CopyWornTemper: actor {:08X} {:08X}/{:08X}: not both worn (inventory item {}, rendered copy {}).",
                    a_actor->GetFormID(), a_inventory->GetFormID(), a_rendered->GetFormID(), source != nullptr, target != nullptr);
                return false;
            }
            const auto wanted = HealthOf(source);
            const auto current = HealthOf(target);
            if (std::abs(wanted - current) <= kHealthEpsilon) {
                SKSE::log::info("CopyWornTemper: actor {:08X} {:08X}/{:08X}: already {:.4f}; no change.", a_actor->GetFormID(),
                    a_inventory->GetFormID(), a_rendered->GetFormID(), current);
                return false;
            }
            SetHealth(target, wanted);
            SKSE::log::info("CopyWornTemper: actor {:08X} {:08X}/{:08X}: {:.4f} -> {:.4f}; the caller must re-equip.", a_actor->GetFormID(),
                a_inventory->GetFormID(), a_rendered->GetFormID(), current, wanted);
            return true;
        }

        // How much a copy is worth keeping: enchanted first, then the higher temper, then the worn one on a tie.
        struct CopyRank
        {
            bool  enchanted{ false };
            float health{ kBaseHealth };
            bool  worn{ false };
        };

        // True when a is worse than b.
        bool IsWeaker(const CopyRank& a, const CopyRank& b)
        {
            if (a.enchanted != b.enchanted) {
                return !a.enchanted;
            }
            if (std::abs(a.health - b.health) > kHealthEpsilon) {
                return a.health < b.health;
            }
            return !a.worn && b.worn;
        }

        // The number of copies of the item in the actor's inventory (0 when it has none).
        std::int32_t CountOf(RE::Actor* a_actor, RE::TESObjectARMO* a_armor)
        {
            std::int32_t total = 0;
            const auto   items = a_actor->GetInventory([a_armor](RE::TESBoundObject& a_object) { return &a_object == a_armor; });
            for (const auto& [object, data] : items) {
                if (object == a_armor) {
                    total += data.first;
                }
            }
            return total;
        }

        // Removes the one weakest copy of the item. Rescanned for every removal, so no list pointer outlives the call that
        // removes one. A copy with no extra list (no temper, no enchantment, not worn) ranks below every listed copy.
        bool RemoveOneWeakest(RE::Actor* a_actor, RE::TESObjectARMO* a_armor)
        {
            const auto total = CountOf(a_actor, a_armor);
            auto*      changes = a_actor->GetInventoryChanges(true);
            if (total <= 0 || !changes || !changes->entryList) {
                return false;
            }
            RE::ExtraDataList* weakest = nullptr;
            CopyRank           weakestRank;
            std::int32_t       listed = 0;
            for (auto* entry : *changes->entryList) {
                if (!entry || entry->object != a_armor || !entry->extraLists) {
                    continue;
                }
                for (auto* list : *entry->extraLists) {
                    if (!list) {
                        continue;
                    }
                    // One list can stand for a stack of identical copies (ExtraDataList::GetCount).
                    listed += list->GetCount();
                    const CopyRank rank{ list->HasType(RE::ExtraDataType::kEnchantment), HealthOf(list), IsWornList(list) };
                    if (!weakest || IsWeaker(rank, weakestRank)) {
                        weakest = list;
                        weakestRank = rank;
                    }
                }
            }
            if (total > listed) {
                // A plain copy exists; the engine takes one without extra data when none is named.
                weakest = nullptr;
            }
            if (!weakest && total <= listed) {
                return false;
            }
            const auto before = total;
            a_actor->RemoveItem(a_armor, 1, RE::ITEM_REMOVE_REASON::kRemove, weakest, nullptr);
            const auto after = CountOf(a_actor, a_armor);
            if (weakest) {
                SKSE::log::info("RemoveWeakestCopies: actor {:08X} item {:08X}: removed a listed copy (enchanted {}, temper {:.4f}, worn {}); {} -> {}.",
                    a_actor->GetFormID(), a_armor->GetFormID(), weakestRank.enchanted, weakestRank.health, weakestRank.worn, before, after);
            } else {
                SKSE::log::info("RemoveWeakestCopies: actor {:08X} item {:08X}: removed a plain copy; {} -> {}.", a_actor->GetFormID(),
                    a_armor->GetFormID(), before, after);
            }
            return after < before;
        }

        // Keeps the aiKeep best copies of the item and removes the rest. True when it removed anything.
        bool RemoveWeakestCopies(RE::StaticFunctionTag*, RE::Actor* a_actor, RE::TESObjectARMO* a_item, std::int32_t a_keep)
        {
            NoteFirstCall();
            if (!a_actor || !a_item || a_keep < 0) {
                SKSE::log::info("RemoveWeakestCopies: bad arguments.");
                return false;
            }
            bool removedAny = false;
            // Bounded: a stuck removal cannot spin the VM thread.
            for (int i = 0; i < kMaxRemovals && CountOf(a_actor, a_item) > a_keep; ++i) {
                if (!RemoveOneWeakest(a_actor, a_item)) {
                    break;
                }
                removedAny = true;
            }
            return removedAny;
        }

        std::int32_t GetVersion(RE::StaticFunctionTag*)
        {
            NoteFirstCall();
            return kVersion;
        }
    }

    bool RegisterPapyrus(RE::BSScript::IVirtualMachine* a_vm)
    {
        // The default callableFromTasklets=false: they run on Papyrus VM job threads (observed; see the file header).
        a_vm->RegisterFunction("GetWornTemper"sv, kScript, GetWornTemper);
        a_vm->RegisterFunction("CopyWornTemper"sv, kScript, CopyWornTemper);
        a_vm->RegisterFunction("SetWornTemper"sv, kScript, SetWornTemper);
        a_vm->RegisterFunction("GetMaxTemper"sv, kScript, GetMaxTemper);
        a_vm->RegisterFunction("RemoveWeakestCopies"sv, kScript, RemoveWeakestCopies);
        a_vm->RegisterFunction("GetVersion"sv, kScript, GetVersion);
        SKSE::log::info("Registered the {} Papyrus natives.", kScript);
        return true;
    }

    void LogDataLoadedThread()
    {
        dataLoadedThread.store(std::this_thread::get_id());
        std::ostringstream id;
        id << std::this_thread::get_id();
        SKSE::log::info("kDataLoaded on thread {}.", id.str());
    }
}
