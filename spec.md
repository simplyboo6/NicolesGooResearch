I've cloned a few repositories to this folder with the goal of creating a Skyrim mod that does the following:

# Phase 1
* Adds a new chastity belt to the game
* This belt it completely inescapable through struggling and can only be unlocked with a special unique key called the Soul Key
* It should block abadon goo from traps or potions spawning in plugs or genital piercings
* It should also block Purified Goo, which spawns non-abadon devices, from spawning devices onto the wearer while the belt is on
* The belt should be craftable at a forge using a Steel Chastity Belt and Concentrated Goo
* The key should be craftable at the forge using a Black Soul Gem and an Iron Ingot
* The belt will be called the Goo Resistant Chastity Belt, the description will be along the lines of: A chastity belt with Goo worked into the metal, softening it and
  making it skin tight, stopping any goo from entering under the belt, blocking plugs and piercings.

# Phase 2
This is poorly defined but will involve a quest where when the player is wearing devious devices visibly NPCs will have a conversation prompt
to point you to one of the court wizards. Accepting starts a quest "Goo Protection". The court wizard will direct you to a secluded researcher
near a draugr ruin living in a small hut. On her desk you find a journal where she expresses her frustrations about the goo in draugr ruins
and works towards finding a solution. She's not there and is currently out gathering materials and she says she'll be back later.

The player then receives the crafting recipe for the belt. Once it has been crafted and
equipped, the quest tells the player to return to the hut tomorrow. Nicole returns after one
game day; the player must tell her they put on the belt, after which she offers to sell them the
Soul Key in exchange for a Black Soul Gem and gold.

## Phase 2 clarifications

- The court wizard is **Wylandriah** in Riften.
- The researcher is **Nicole**. She is essential and wears vanilla mage robes.
- Nicole's shack is an exterior-only static shack in the wilderness cell at Tamriel grid 37,10,
  northwest of **Yngol Barrow**. It contains a smelter, forge, enchanting table, and a desk under
  the roof with Nicole's journal. It is a deliberate cell override, has no interior cell, and no
  loading door.
- The main quest does not appear in the journal until the player asks a guard about the goo.
- Nicole returns one game day after the belt is equipped. The player must tell her they put it on
  before she offers the **actual Soul Key** for 1 Black Soul Gem + 500 gold, repeatably. The Phase
  1 key crafting recipe is disabled.
- Devious Curses is a soft dependency for visibility detection; Fuz Ro D-oh is an accepted voice
  soft dependency.
- `PHASE2_SPEC.md` is the authoritative implementation specification for Phase 2.

### Nicole's backstory

Nicole was a field researcher attached to the College of Winterhold, studying how the black goo
found in Nordic ruins reacts to enchanted metals and restraint fittings. An expedition into
Yngol Barrow ended badly: a containment vessel failed, a colleague was lost to the goo, and
Nicole was left with a lifelong fear of crowded halls and a stubborn need to understand what
happened. She has lived in a small field shack near the ruin ever since.

The shack is part laboratory, part forge, part apology. Nicole's journal records failed alloys,
the corrosive behaviour of raw goo, and the breakthrough: worked into steel while still warm, the
goo softens the metal just enough to make a skin-tight seal without losing its strength. She is
short with visitors, precise about materials, and uncomfortable being thanked. She keeps a
smelter, forge, and enchanting table because she refuses to depend on a city she no longer trusts.

When the player first arrives she is away gathering concentrated goo and black soul gems. She
returns after the player has equipped the crafted belt, which is when she realises the player is
wearing her unfinished work. She will sell the Soul Key because she needs the Black Soul Gem for
her own research, not because she is generous.

# Phase 3
This will generally cover more quests involving the belt evolving into a Belt of Lesser Warding that will also work like a Warding Charm, blocking
devices from Devious Curses NG being equipped. The soul key part of the quest will be pushed, at this point the Goo Resistant Chastity belt can be struggled out of, though
hard and will be destroyed. Each time the warding is applied the user gets a notification saying the belt has absorbed the power of the warding charm. After 10 times
the belt will evolve. At this point you can go to the researcher who will put a collar on you that will be to measure the evolution of the black goo within the belt.
She asks you keep it on to observe if the belt evolves further. Once it does evolve further, after 10 more warding triggers into the Belt of Warding (Greater) the user
can return to the researcher. She'll talk about developing a key that can negotiate with the sentient belt called the Soul Key. 

The quest then progresses by the user bringing a black soul gem to the researcher which produces a Soul Key (Lesser), this allows the belt to be removed but in return
it locks on a random device that cannot be removed until the belt is locked back on. The researcher asks for some more time to overcome the issue and removes the collar.
When you return to her in a few days you find her naked other than wearing a belt the same as yours and also trapped, as she tries to use herself as a research subject.

She believes she's found a way but it requires a Dragon Soul, an empty Black Soul Gem and Concentrated Goo to craft. She will craft the key for you. Each will cost two
of the item. Once she has crafted one key it takes 2 weeks of in game time before she can craft another greater key. The greater key is destroyed upon use but the lesser
key can be reused.
