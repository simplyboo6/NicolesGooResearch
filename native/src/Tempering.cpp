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
//
// Safety: every step runs on the main thread (checked, not assumed), never while a loading menu or a pausing menu is open or the
// player's 3D is missing, and one sync runs at a time per actor. The 0.3.161 play test crashed walking an inventory list during
// the post-load re-initialization, so the plugin now waits for the game to settle and abandons an actor's round on churn.

#include "Tempering.h"

#include "ArmoredPairs.generated.h"

#include <cmath>
#include <condition_variable>
#include <deque>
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
        // UD and DD re-initialize their devices after a save loads; the 0.3.161 crash came 2 s after the load.
        constexpr auto kPostLoadDelay = 10000ms;
        // Equip changes are applied over later frames. The probe's verified timing: unequip at +0.5 s, re-equip 1 s later.
        constexpr auto kUnequipDelay = 500ms;
        constexpr auto kReequipDelay = 1000ms;
        // Pending entries are released after this final read of the result, so the re-equip's own equip event is ignored.
        constexpr auto kVerifyDelay = 1000ms;
        // Between one actor's syncs: a pair that needed no sync only has to let the frame pass, a real sync lets the equip settle.
        constexpr auto kNextPairDelay = 100ms;
        constexpr auto kNextSyncDelay = 500ms;
        // A step blocked by the game state is retried this often. Only blocks that may never clear (wrong thread, no player 3D)
        // count toward the limit; a menu is waited out however long it stays open.
        constexpr auto kDeferDelay = 1000ms;
        constexpr unsigned kMaxDeferrals = 30;

        struct Pair
        {
            RE::TESObjectARMO* inventory;
            RE::TESObjectARMO* rendered;
        };

        // Captured in Install(), which SKSE calls from kDataLoaded on the main thread (reasoned, unverified: the SKSE source is not
        // available here). Every step compares against it.
        std::thread::id mainThreadId;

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

        // Per-actor queues of pairs to sync, one sync at a time per actor. pending holds the (actor, rendered copy) pairs that are
        // queued or in flight, so the same pair is never queued twice. Touched from game-thread tasks and event handlers only, but
        // locked because SKSE does not promise which thread an event arrives on.
        struct ActorQueue
        {
            std::deque<const Pair*> waiting;
            bool                    running{ false };
        };

        std::mutex                                    pendingMutex;
        std::set<std::pair<RE::FormID, RE::FormID>>  pending;
        std::unordered_map<RE::FormID, ActorQueue>   queues;

        // Returns false when the pair is already pending. a_startPump is true when the actor had no round running.
        bool Enqueue(RE::FormID a_actor, const Pair& a_pair, bool& a_startPump)
        {
            std::lock_guard lock(pendingMutex);
            if (!pending.emplace(a_actor, a_pair.rendered->GetFormID()).second) {
                return false;
            }
            auto& queue = queues[a_actor];
            queue.waiting.push_back(&a_pair);
            a_startPump = !queue.running;
            queue.running = true;
            return true;
        }

        // The next pair to sync for the actor, or null (and the round ends) when the queue is empty.
        const Pair* PopNext(RE::FormID a_actor)
        {
            std::lock_guard lock(pendingMutex);
            auto& queue = queues[a_actor];
            if (queue.waiting.empty()) {
                queue.running = false;
                return nullptr;
            }
            const Pair* next = queue.waiting.front();
            queue.waiting.pop_front();
            return next;
        }

        void EndPending(RE::FormID a_actor, RE::FormID a_rendered)
        {
            std::lock_guard lock(pendingMutex);
            pending.erase({ a_actor, a_rendered });
        }

        // Drops everything still queued for the actor; the next trigger starts a fresh round.
        void ClearActor(RE::FormID a_actor)
        {
            std::lock_guard lock(pendingMutex);
            auto& queue = queues[a_actor];
            for (const auto* waiting : queue.waiting) {
                pending.erase({ a_actor, waiting->rendered->GetFormID() });
            }
            queue.waiting.clear();
            queue.running = false;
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
            // CommonLib offers no locked inventory access (InventoryChanges and TESObjectREFR expose no lock), so every pointer is
            // checked and nothing is held across a step.
            auto* changes = a_actor->GetInventoryChanges();
            if (!changes || !changes->entryList) {
                return nullptr;
            }
            for (auto* entry : *changes->entryList) {
                if (!entry || !entry->object || entry->object != a_armor || !entry->extraLists) {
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

        // How many of the item the actor holds, or -1 when the inventory cannot be read.
        std::int32_t ItemCount(RE::Actor* a_actor, RE::TESBoundObject* a_object)
        {
            auto* changes = a_actor->GetInventoryChanges();
            return changes ? changes->GetItemCount(a_object) : -1;
        }

        // One sync in flight: the values each step carries to the next. The actor and its inventory entries are re-resolved at
        // every step, never held.
        struct Sync
        {
            RE::FormID   actorId;
            const Pair*  pair;
            float        target{ kBaseHealth };
            std::int32_t renderedCount{ 0 };
            std::int32_t inventoryCount{ 0 };
        };

        std::string Describe(const Sync& a_sync)
        {
            return std::format("actor {:08X} piece {:08X}", a_sync.actorId, a_sync.pair->rendered->GetFormID());
        }

        struct Block
        {
            const char* reason{ nullptr };
            // True when the block may never clear, so waiting for it is bounded.
            bool        bounded{ false };
        };

        // Why the game is not in a state to touch inventories right now, if it is not.
        Block CurrentBlock()
        {
            if (std::this_thread::get_id() != mainThreadId) {
                return { "not running on the main thread", true };
            }
            auto* ui = RE::UI::GetSingleton();
            if (!ui) {
                return { "the UI singleton is null", true };
            }
            if (ui->IsMenuOpen(RE::LoadingMenu::MENU_NAME)) {
                return { "the loading menu is open", false };
            }
            if (ui->GameIsPaused()) {
                return { "the game is paused by a menu", false };
            }
            const auto* player = RE::PlayerCharacter::GetSingleton();
            if (!player || !player->Is3DLoaded()) {
                return { "the player's 3D is not loaded", true };
            }
            return {};
        }

        void Pump(RE::FormID a_actorId);
        void Check(const Sync& a_sync);

        // Runs a_step once the game state allows it; otherwise re-queues it. a_pair is the pair in flight, or null for the
        // round-level Pump. Logs the first deferral and the outcome, not every retry.
        void Guarded(RE::FormID a_actorId, const Pair* a_pair, const char* a_stage, unsigned a_tries, bool a_logged,
            std::function<void()> a_step)
        {
            const auto block = CurrentBlock();
            if (!block.reason) {
                if (a_logged) {
                    SKSE::log::info("actor {:08X}: {} resumed after being deferred.", a_actorId, a_stage);
                }
                a_step();
                return;
            }
            if (block.bounded && a_tries >= kMaxDeferrals) {
                SKSE::log::warn("actor {:08X}: {} dropped after {} deferrals ({}); the actor's round is abandoned.", a_actorId, a_stage,
                    a_tries, block.reason);
                if (a_pair) {
                    EndPending(a_actorId, a_pair->rendered->GetFormID());
                }
                ClearActor(a_actorId);
                return;
            }
            if (!a_logged) {
                SKSE::log::info("actor {:08X}: {} deferred ({}).", a_actorId, a_stage, block.reason);
            }
            Scheduler::Get().After(kDeferDelay, [=]() {
                Guarded(a_actorId, a_pair, a_stage, block.bounded ? a_tries + 1 : a_tries, true, a_step);
            });
        }

        // Runs a_step after a_delay, through the guards.
        void Later(std::chrono::milliseconds a_delay, RE::FormID a_actorId, const Pair* a_pair, const char* a_stage, std::function<void()> a_step)
        {
            Scheduler::Get().After(a_delay, [=]() { Guarded(a_actorId, a_pair, a_stage, 0, false, a_step); });
        }

        // The pair is done (synced or not needed): the actor's next queued pair follows.
        void Finish(const Sync& a_sync, std::chrono::milliseconds a_delay)
        {
            EndPending(a_sync.actorId, a_sync.pair->rendered->GetFormID());
            const auto actorId = a_sync.actorId;
            Later(a_delay, actorId, nullptr, "next pair", [actorId]() { Pump(actorId); });
        }

        // Something changed under us: the actor's whole queue is dropped and nothing more is touched until the next trigger.
        void Abort(const Sync& a_sync, const char* a_reason)
        {
            SKSE::log::warn("{}: {}; the actor's round is abandoned.", Describe(a_sync), a_reason);
            EndPending(a_sync.actorId, a_sync.pair->rendered->GetFormID());
            ClearActor(a_sync.actorId);
        }

        // Last step: logs what the rendered copy ended up with, and checks the counts did not change.
        void Verify(const Sync& a_sync)
        {
            auto* actor = ResolveActor(a_sync.actorId);
            if (!actor) {
                Abort(a_sync, "actor no longer resolves at the verify");
                return;
            }
            if (const auto* list = FindList(actor, a_sync.pair->rendered, true)) {
                SKSE::log::info("{}: after re-equip the rendered copy reads {:.4f} (wanted {:.4f}).", Describe(a_sync), HealthOf(list), a_sync.target);
            } else {
                SKSE::log::info("{}: after re-equip the rendered copy is not worn.", Describe(a_sync));
            }
            const auto rendered = ItemCount(actor, a_sync.pair->rendered);
            const auto inventory = ItemCount(actor, a_sync.pair->inventory);
            if (rendered != a_sync.renderedCount || inventory != a_sync.inventoryCount) {
                SKSE::log::warn("{}: counts changed during the sync (rendered {} -> {}, inventory item {} -> {}).", Describe(a_sync),
                    a_sync.renderedCount, rendered, a_sync.inventoryCount, inventory);
                Abort(a_sync, "item counts changed");
                return;
            }
            Finish(a_sync, kNextSyncDelay);
        }

        void Reequip(const Sync& a_sync)
        {
            const char* failure = "";
            auto* actor = ResolveActor(a_sync.actorId, failure);
            if (!actor) {
                Abort(a_sync, failure);
                return;
            }
            const auto renderedNow = ItemCount(actor, a_sync.pair->rendered);
            if (renderedNow != a_sync.renderedCount || ItemCount(actor, a_sync.pair->inventory) != a_sync.inventoryCount) {
                Abort(a_sync, "rendered copy or inventory item count changed after the unequip");
                return;
            }
            if (!FindList(actor, a_sync.pair->inventory, true)) {
                SKSE::log::info("{}: inventory item not worn before the re-equip; dropped.", Describe(a_sync));
                Finish(a_sync, kNextPairDelay);
                return;
            }
            if (FindList(actor, a_sync.pair->rendered, true)) {
                SKSE::log::info("{}: rendered copy was already re-equipped by someone else; left alone.", Describe(a_sync));
                Finish(a_sync, kNextPairDelay);
                return;
            }

            // The copy that holds the written health. Without one (the extra list was merged away) the item is equipped bare, so the
            // actor is never left without the armor; the log line says so.
            auto* list = FindList(actor, a_sync.pair->rendered, false, a_sync.target);
            if (!list) {
                SKSE::log::warn("{}: no unworn copy holding {:.4f}; equipping without extra data.", Describe(a_sync), a_sync.target);
            }
            // No queue, forced (the equip "prevent removal" flag), silent, applied now.
            RE::ActorEquipManager::GetSingleton()->EquipObject(actor, a_sync.pair->rendered, list, 1, nullptr, false, true, false, true);
            SKSE::log::info("{}: re-equipped the rendered copy.", Describe(a_sync));
            Later(kVerifyDelay, a_sync.actorId, a_sync.pair, "verify", [a_sync]() { Verify(a_sync); });
        }

        void Unequip(const Sync& a_sync)
        {
            const char* failure = "";
            auto* actor = ResolveActor(a_sync.actorId, failure);
            auto* list = actor ? FindList(actor, a_sync.pair->rendered, true) : nullptr;
            if (!list || !FindList(actor, a_sync.pair->inventory, true)) {
                const char* reason = !actor ? failure : !list ? "rendered copy not worn" : "inventory item not worn";
                SKSE::log::info("{}: {} before the unequip; dropped.", Describe(a_sync), reason);
                Finish(a_sync, kNextPairDelay);
                return;
            }
            const bool removed = RE::ActorEquipManager::GetSingleton()->UnequipObject(actor, a_sync.pair->rendered, list, 1, nullptr, false, true, false, true);
            SKSE::log::info("{}: unequipped the rendered copy (returned {}).", Describe(a_sync), removed);
            Later(kReequipDelay, a_sync.actorId, a_sync.pair, "re-equip", [a_sync]() { Reequip(a_sync); });
        }

        // The sync rule: the rendered copy's worn health must equal the inventory item's.
        void Check(const Sync& a_sync)
        {
            const char* failure = "";
            auto* actor = ResolveActor(a_sync.actorId, failure);
            // The player is never skipped as dead: only other actors are tested.
            if (actor && a_sync.actorId != kPlayerId && actor->IsDead()) {
                failure = "actor is dead";
                actor = nullptr;
            }
            if (!actor) {
                SKSE::log::info("{}: {}; skipped.", Describe(a_sync), failure);
                Finish(a_sync, kNextPairDelay);
                return;
            }
            auto* inventoryList = FindList(actor, a_sync.pair->inventory, true);
            auto* renderedList = FindList(actor, a_sync.pair->rendered, true);
            if (!inventoryList || !renderedList) {
                // Not an error: the common case for a pair that simply is not worn (the crafting-menu check covers all 24).
                Finish(a_sync, kNextPairDelay);
                return;
            }

            const float target = HealthOf(inventoryList);
            const float current = HealthOf(renderedList);
            if (std::abs(target - current) <= kHealthEpsilon) {
                Finish(a_sync, kNextPairDelay);
                return;
            }

            SKSE::log::info("{}: syncing temper {:.4f} -> {:.4f}.", Describe(a_sync), current, target);
            SetHealth(renderedList, target);
            Sync next = a_sync;
            next.target = target;
            next.renderedCount = ItemCount(actor, a_sync.pair->rendered);
            next.inventoryCount = ItemCount(actor, a_sync.pair->inventory);
            Later(kUnequipDelay, a_sync.actorId, a_sync.pair, "unequip", [next]() { Unequip(next); });
        }

        // Starts the actor's next queued pair, or ends the round when none is left.
        void Pump(RE::FormID a_actorId)
        {
            if (const auto* pair = PopNext(a_actorId)) {
                Check({ a_actorId, pair });
            }
        }

        void ScheduleCheck(RE::FormID a_actorId, const Pair& a_pair, std::chrono::milliseconds a_delay)
        {
            bool startPump = false;
            if (!Enqueue(a_actorId, a_pair, startPump)) {
                SKSE::log::info("actor {:08X} piece {:08X}: a sync is already pending; skipped.", a_actorId, a_pair.rendered->GetFormID());
                return;
            }
            if (startPump) {
                Later(a_delay, a_actorId, nullptr, "check", [a_actorId]() { Pump(a_actorId); });
            }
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
        mainThreadId = std::this_thread::get_id();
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
