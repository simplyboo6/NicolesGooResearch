#include "Tempering.h"

// SKSEPlugin_Version and SKSEPlugin_Query come from the declaration add_commonlibsse_plugin() generates.
SKSEPluginLoad(const SKSE::LoadInterface* a_skse)
{
    SKSE::Init(a_skse);
    SKSE::log::info("GooBeltNative loaded.");

    const auto* messaging = SKSE::GetMessagingInterface();
    if (!messaging || !messaging->RegisterListener([](SKSE::MessagingInterface::Message* a_message) {
            // The forms and event sources are only safe to use once the game data has loaded.
            if (a_message->type == SKSE::MessagingInterface::kDataLoaded) {
                GooBelt::Tempering::Install();
            } else if (a_message->type == SKSE::MessagingInterface::kPostLoadGame) {
                GooBelt::Tempering::OnPostLoadGame();
            }
        })) {
        SKSE::log::error("Could not register for SKSE messages; tempering is not active.");
        return false;
    }
    return true;
}
