#include "Tempering.h"

// SKSEPlugin_Version and SKSEPlugin_Query come from the declaration add_commonlibsse_plugin() generates.
SKSEPluginLoad(const SKSE::LoadInterface* a_skse)
{
    SKSE::Init(a_skse);
    SKSE::log::info("GooBeltNative loaded.");

    const auto* papyrus = SKSE::GetPapyrusInterface();
    if (!papyrus || !papyrus->Register(GooBelt::Tempering::RegisterPapyrus)) {
        SKSE::log::error("Could not register the Papyrus natives; tempering is not active.");
        return false;
    }

    const auto* messaging = SKSE::GetMessagingInterface();
    if (messaging) {
        messaging->RegisterListener([](SKSE::MessagingInterface::Message* a_message) {
            if (a_message->type == SKSE::MessagingInterface::kDataLoaded) {
                GooBelt::Tempering::LogDataLoadedThread();
            }
        });
    }
    return true;
}
