// Makes the temper of an armored Soul-Goo piece count.
//
// Each armored piece is two ARMO records: a slotless inventory item (the one the player tempers, and the one DD keeps equipped)
// and a slotted rendered copy whose armor rating is the one the game counts. The forge writes the temper (ExtraHealth) onto the
// inventory item's worn extra list only. The engine reads a worn item's temper when it is equipped, so this plugin copies the
// value onto the rendered copy's worn list and then quietly unequips and re-equips that copy. Verified in game (PLAN.md,
// docs/native-temper-probe.md): writing the value alone, or Actor::WornArmorChanged(), does not change the counted armor.
//
// Triggers: an actor equipping a rendered copy (DD/UD locks, relocks, jail repair, followers, Nicole), the crafting menu closing
// (the player just tempered something) and a save being loaded.

#include "Tempering.h"

#include "ArmoredPairs.generated.h"

#include <cmath>
#include <condition_variable>
#include <format>
#include <functional>
#include <mutex>
#include <queue>
#include <set>
#include <unordered_map>

namespace GooBelt::Tempering
{
    namespace
    {
        constexpr std::string_view kPluginFile = "GooBelt.esp";

        // An item without ExtraHealth has the base health factor.
        constexpr float kBaseHealth = 1.0F;
        // The forge's temper values are far apart (multiples of 0.01 or more); this only absorbs float noise.
        constexpr float kHealthEpsilon = 0.001F;

        // DD and UD finish a lock over a few hundred milliseconds; checking later lets them settle first.
        constexpr auto kEquipSettleDelay = 1000ms;
        // After the crafting menu closes the temper is already written; this only lets the menu tear down.
        constexpr auto kMenuCloseDelay = 500ms;
        constexpr auto kPostLoadDelay = 2000ms;
        // Equip changes are applied over later frames. The probe's verified timing: unequip at +0.5 s, re-equip 1 s later.
        constexpr auto kUnequipDelay = 500ms;
        constexpr auto kReequipDelay = 1000ms;
        // Pending entries are released after this final read of the result, so the re-equip's own equip event is ignored.
        constexpr auto kVerifyDelay = 1000ms;

        struct Pair
        {
            RE::TESObjectARMO* inventory;
            RE::TESObjectARMO* rendered;
        };

        // Filled once at kDataLoaded and read-only afterwards, so the game thread needs no lock.
        std::vector<Pair>                              pairs;
        std::unordered_map<RE::FormID, const Pair*>    pairByRendered;

        // Runs closures on the game thread after a delay. The wait happens on its own thread, never on the game thread.
        class Scheduler
        {
        public:
            static Scheduler& Get()
            {
                // Never destroyed: the worker thread outlives static destruction at process exit.
                static auto* instance = new Scheduler();
                return *instance;
            }

            void After(std::chrono::milliseconds a_delay, std::function<void()> a_task)
            {
                {
                    std::lock_guard lock(_mutex);
                    _queue.push({ std::chrono::steady_clock::now() + a_delay, _sequence++, std::move(a_task) });
                }
                _wake.notify_one();
            }

        private:
            struct Entry
            {
                std::chrono::steady_clock::time_point due;
                std::uint64_t                         sequence;
                std::function<void()>                 task;

                bool operator>(const Entry& a_rhs) const { return std::tie(due, sequence) > std::tie(a_rhs.due, a_rhs.sequence); }
            };

            Scheduler() { std::thread([this]() { Run(); }).detach(); }

            void Run()
            {
                std::unique_lock lock(_mutex);
                while (true) {
                    if (_queue.empty()) {
                        _wake.wait(lock);
                        continue;
                    }
                    const auto due = _queue.top().due;
                    if (std::chrono::steady_clock::now() < due) {
                        _wake.wait_until(lock, due);
                        continue;
                    }
                    auto task = std::move(const_cast<Entry&>(_queue.top()).task);
                    _queue.pop();
                    lock.unlock();
                    // The game's task queue runs it on the game thread at the next frame.
                    SKSE::GetTaskInterface()->AddTask(std::move(task));
                    lock.lock();
                }
            }

            std::mutex                                                      _mutex;
            std::condition_variable                                         _wake;
            std::priority_queue<Entry, std::vector<Entry>, std::greater<>>  _queue;
            std::uint64_t                                                   _sequence{ 0 };
        };

        // (actor, rendered copy) pairs with a sync in flight. Touched from game-thread tasks and event handlers only, but locked
        // because SKSE does not promise which thread an event arrives on.
        std::mutex                                       pendingMutex;
        std::set<std::pair<RE::FormID, RE::FormID>>     pending;

        bool TryBeginPending(RE::FormID a_actor, RE::FormID a_rendered)
        {
            std::lock_guard lock(pendingMutex);
            return pending.emplace(a_actor, a_rendered).second;
        }

        void EndPending(RE::FormID a_actor, RE::FormID a_rendered)
        {
            std::lock_guard lock(pendingMutex);
            pending.erase({ a_actor, a_rendered });
        }

        bool IsWornList(const RE::ExtraDataList* a_list)
        {
            return a_list && (a_list->HasType(RE::ExtraDataType::kWorn) || a_list->HasType(RE::ExtraDataType::kWornLeft));
        }

        float HealthOf(const RE::ExtraDataList* a_list)
        {
            const auto* health = a_list ? a_list->GetByType<RE::ExtraHealth>() : nullptr;
            return health ? health->health : kBaseHealth;
        }

        // The worn (or, when a_worn is false, one not worn and holding a_health) extra list of an item in the actor's inventory.
        RE::ExtraDataList* FindList(RE::Actor* a_actor, const RE::TESObjectARMO* a_armor, bool a_worn, float a_health = kBaseHealth)
        {
            auto* changes = a_actor->GetInventoryChanges();
            if (!changes || !changes->entryList) {
                return nullptr;
            }
            for (auto* entry : *changes->entryList) {
                if (!entry || entry->object != a_armor || !entry->extraLists) {
                    continue;
                }
                for (auto* list : *entry->extraLists) {
                    if (!list || IsWornList(list) != a_worn) {
                        continue;
                    }
                    if (a_worn || std::abs(HealthOf(list) - a_health) <= kHealthEpsilon) {
                        return list;
                    }
                }
            }
            return nullptr;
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

        constexpr RE::FormID kPlayerId = 0x14;

        // On failure a_failure names the condition that failed, so the log says why. The player comes from its singleton: the
        // 0.3.160 play test dropped every player check at the form lookup or the deleted test (which one is unknown).
        RE::Actor* ResolveActor(RE::FormID a_actorId, const char*& a_failure)
        {
            if (a_actorId == kPlayerId) {
                auto* player = RE::PlayerCharacter::GetSingleton();
                if (!player) {
                    a_failure = "the player singleton is null";
                }
                return player;
            }
            auto* form = RE::TESForm::LookupByID(a_actorId);
            if (!form) {
                a_failure = "form lookup returned null";
                return nullptr;
            }
            auto* actor = form->As<RE::Actor>();
            if (!actor) {
                a_failure = "form is not an Actor";
            }
            return actor;
        }

        RE::Actor* ResolveActor(RE::FormID a_actorId)
        {
            const char* failure = "";
            return ResolveActor(a_actorId, failure);
        }

        std::string Describe(RE::FormID a_actorId, const Pair& a_pair)
        {
            return std::format("actor {:08X} piece {:08X}", a_actorId, a_pair.rendered->GetFormID());
        }

        // Last step: logs what the rendered copy ended up with, and releases the pending entry.
        void Verify(RE::FormID a_actorId, const Pair& a_pair, float a_target)
        {
            if (auto* actor = ResolveActor(a_actorId)) {
                if (const auto* list = FindList(actor, a_pair.rendered, true)) {
                    SKSE::log::info("{}: after re-equip the rendered copy reads {:.4f} (wanted {:.4f}).", Describe(a_actorId, a_pair), HealthOf(list), a_target);
                } else {
                    SKSE::log::info("{}: after re-equip the rendered copy is not worn.", Describe(a_actorId, a_pair));
                }
            }
            EndPending(a_actorId, a_pair.rendered->GetFormID());
        }

        void Reequip(RE::FormID a_actorId, const Pair& a_pair, float a_target)
        {
            const char* failure = "";
            auto* actor = ResolveActor(a_actorId, failure);
            if (!actor || !FindList(actor, a_pair.inventory, true)) {
                SKSE::log::info("{}: {} before the re-equip; dropped.", Describe(a_actorId, a_pair),
                    actor ? "inventory item not worn" : failure);
                EndPending(a_actorId, a_pair.rendered->GetFormID());
                return;
            }
            if (FindList(actor, a_pair.rendered, true)) {
                SKSE::log::info("{}: rendered copy was already re-equipped by someone else; left alone.", Describe(a_actorId, a_pair));
                EndPending(a_actorId, a_pair.rendered->GetFormID());
                return;
            }
            auto* changes = actor->GetInventoryChanges();
            if (!changes || changes->GetItemCount(a_pair.rendered) <= 0) {
                SKSE::log::info("{}: rendered copy no longer in the inventory; dropped.", Describe(a_actorId, a_pair));
                EndPending(a_actorId, a_pair.rendered->GetFormID());
                return;
            }

            // The copy that holds the written health. Without one (the extra list was merged away) the item is equipped bare, so the
            // actor is never left without the armor; the log line says so.
            auto* list = FindList(actor, a_pair.rendered, false, a_target);
            if (!list) {
                SKSE::log::warn("{}: no unworn copy holding {:.4f}; equipping without extra data.", Describe(a_actorId, a_pair), a_target);
            }
            // No queue, forced (the equip "prevent removal" flag), silent, applied now.
            RE::ActorEquipManager::GetSingleton()->EquipObject(actor, a_pair.rendered, list, 1, nullptr, false, true, false, true);
            SKSE::log::info("{}: re-equipped the rendered copy.", Describe(a_actorId, a_pair));
            Scheduler::Get().After(kVerifyDelay, [a_actorId, &a_pair, a_target]() { Verify(a_actorId, a_pair, a_target); });
        }

        void Unequip(RE::FormID a_actorId, const Pair& a_pair, float a_target)
        {
            const char* failure = "";
            auto* actor = ResolveActor(a_actorId, failure);
            auto* list = actor ? FindList(actor, a_pair.rendered, true) : nullptr;
            if (!list || !FindList(actor, a_pair.inventory, true)) {
                const char* reason = !actor ? failure : !list ? "rendered copy not worn" : "inventory item not worn";
                SKSE::log::info("{}: {} before the unequip; dropped.", Describe(a_actorId, a_pair), reason);
                EndPending(a_actorId, a_pair.rendered->GetFormID());
                return;
            }
            const bool removed = RE::ActorEquipManager::GetSingleton()->UnequipObject(actor, a_pair.rendered, list, 1, nullptr, false, true, false, true);
            SKSE::log::info("{}: unequipped the rendered copy (returned {}).", Describe(a_actorId, a_pair), removed);
            Scheduler::Get().After(kReequipDelay, [a_actorId, &a_pair, a_target]() { Reequip(a_actorId, a_pair, a_target); });
        }

        // The sync rule: the rendered copy's worn health must equal the inventory item's.
        void Check(RE::FormID a_actorId, const Pair& a_pair)
        {
            const char* failure = "";
            auto* actor = ResolveActor(a_actorId, failure);
            // The player is never skipped as dead: only other actors are tested.
            if (actor && a_actorId != kPlayerId && actor->IsDead()) {
                failure = "actor is dead";
                actor = nullptr;
            }
            if (!actor) {
                SKSE::log::info("{}: {}; skipped.", Describe(a_actorId, a_pair), failure);
                EndPending(a_actorId, a_pair.rendered->GetFormID());
                return;
            }
            auto* inventoryList = FindList(actor, a_pair.inventory, true);
            auto* renderedList = FindList(actor, a_pair.rendered, true);
            if (!inventoryList || !renderedList) {
                // Not an error: the common case for a pair that simply is not worn (the crafting-menu check covers all 24).
                EndPending(a_actorId, a_pair.rendered->GetFormID());
                return;
            }

            const float target = HealthOf(inventoryList);
            const float current = HealthOf(renderedList);
            if (std::abs(target - current) <= kHealthEpsilon) {
                EndPending(a_actorId, a_pair.rendered->GetFormID());
                return;
            }

            SKSE::log::info("{}: syncing temper {:.4f} -> {:.4f}.", Describe(a_actorId, a_pair), current, target);
            SetHealth(renderedList, target);
            Scheduler::Get().After(kUnequipDelay, [a_actorId, &a_pair, target]() { Unequip(a_actorId, a_pair, target); });
        }

        void ScheduleCheck(RE::FormID a_actorId, const Pair& a_pair, std::chrono::milliseconds a_delay)
        {
            if (!TryBeginPending(a_actorId, a_pair.rendered->GetFormID())) {
                SKSE::log::info("{}: a sync is already pending; skipped.", Describe(a_actorId, a_pair));
                return;
            }
            Scheduler::Get().After(a_delay, [a_actorId, &a_pair]() { Check(a_actorId, a_pair); });
        }

        void ScheduleAllForPlayer(std::chrono::milliseconds a_delay)
        {
            const auto* player = RE::PlayerCharacter::GetSingleton();
            if (!player) {
                return;
            }
            for (const auto& pair : pairs) {
                ScheduleCheck(player->GetFormID(), pair, a_delay);
            }
        }

        class Sink :
            public RE::BSTEventSink<RE::TESEquipEvent>,
            public RE::BSTEventSink<RE::MenuOpenCloseEvent>
        {
        public:
            RE::BSEventNotifyControl ProcessEvent(const RE::TESEquipEvent* a_event, RE::BSTEventSource<RE::TESEquipEvent>*) override
            {
                if (a_event && a_event->equipped && a_event->actor) {
                    const auto found = pairByRendered.find(a_event->baseObject);
                    if (found != pairByRendered.end() && a_event->actor->As<RE::Actor>()) {
                        SKSE::log::info("Equip event: actor {:08X} equipped rendered piece {:08X}; scheduling a check.",
                            a_event->actor->GetFormID(), a_event->baseObject);
                        ScheduleCheck(a_event->actor->GetFormID(), *found->second, kEquipSettleDelay);
                    }
                }
                return RE::BSEventNotifyControl::kContinue;
            }

            RE::BSEventNotifyControl ProcessEvent(const RE::MenuOpenCloseEvent* a_event, RE::BSTEventSource<RE::MenuOpenCloseEvent>*) override
            {
                if (a_event && !a_event->opening && a_event->menuName == RE::CraftingMenu::MENU_NAME) {
                    SKSE::log::info("Crafting menu closed; scheduling a check of all pairs for the player.");
                    ScheduleAllForPlayer(kMenuCloseDelay);
                }
                return RE::BSEventNotifyControl::kContinue;
            }
        };

        // Lives for the whole process; the game keeps the pointer.
        Sink sink;
    }

    void Install()
    {
        auto* data = RE::TESDataHandler::GetSingleton();
        if (!data || !data->LookupModByName(kPluginFile)) {
            SKSE::log::info("{} is not loaded; tempering is inactive.", kPluginFile);
            return;
        }

        for (const auto& ids : kArmoredPairs) {
            auto* inventory = data->LookupForm<RE::TESObjectARMO>(ids.inventory, kPluginFile);
            auto* rendered = data->LookupForm<RE::TESObjectARMO>(ids.rendered, kPluginFile);
            if (inventory && rendered) {
                pairs.push_back({ inventory, rendered });
            } else {
                SKSE::log::error("Pair {:06X}/{:06X} did not resolve in {}; skipped.", ids.inventory, ids.rendered, kPluginFile);
            }
        }
        // Built after the vector is complete so the pointers stay valid.
        for (const auto& pair : pairs) {
            pairByRendered.emplace(pair.rendered->GetFormID(), &pair);
        }
        SKSE::log::info("Resolved {} of {} armored Soul-Goo pairs.", pairs.size(), kArmoredPairs.size());
        if (pairs.empty()) {
            return;
        }

        RE::ScriptEventSourceHolder::GetSingleton()->AddEventSink<RE::TESEquipEvent>(&sink);
        RE::UI::GetSingleton()->AddEventSink<RE::MenuOpenCloseEvent>(&sink);
        SKSE::log::info("Tempering sync active.");
    }

    void OnPostLoadGame()
    {
        if (!pairs.empty()) {
            SKSE::log::info("Game loaded; scheduling a check of all pairs for the player.");
            ScheduleAllForPlayer(kPostLoadDelay);
        }
    }
}
