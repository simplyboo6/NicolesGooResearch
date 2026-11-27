#pragma once

namespace GooBelt::Tempering
{
    // Resolves the armored Soul-Goo pairs from GooBelt.esp and registers the equip, menu and load-game triggers.
    // Call once, after kDataLoaded. Does nothing (and logs why) when GooBelt.esp is not loaded.
    void Install();

    // Checks the player's pairs once; called after a save is loaded.
    void OnPostLoadGame();
}
