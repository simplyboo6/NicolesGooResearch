#include "TemperProbe.h"

// SKSEPlugin_Version and SKSEPlugin_Query come from the declaration add_commonlibsse_plugin() generates.
SKSEPluginLoad(const SKSE::LoadInterface* a_skse)
{
    SKSE::Init(a_skse);

    // The console command table is only safe to patch once the game data has loaded.
    const auto* messaging = SKSE::GetMessagingInterface();
    if (!messaging || !messaging->RegisterListener([](SKSE::MessagingInterface::Message* a_message) {
            if (a_message->type == SKSE::MessagingInterface::kDataLoaded) {
                GooBelt::TemperProbe::Install();
            }
        })) {
        SKSE::log::error("Could not register for SKSE messages; the gbtemper command is not installed.");
        return false;
    }
    return true;
}
