#pragma once

namespace GooBelt::Tempering
{
    // Registers the Papyrus script GooBeltNative (Scripts/Source/GooBeltNative.psc). Passed to the SKSE Papyrus interface, which
    // calls it when the VM is ready.
    bool RegisterPapyrus(RE::BSScript::IVirtualMachine* a_vm);

    // Logs the thread the data-loaded message arrives on, once, to compare with the thread of the first Papyrus call.
    void LogDataLoadedThread();
}
