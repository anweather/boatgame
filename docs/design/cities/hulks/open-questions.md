# The city of lashed hulks: open questions

What is not decided for this city. Each a plain question, the recommended answer first. A mechanic the game does not
have is written here as a proposal, never in the other files as if it existed.

## Can a crew really bring a wreck in and see it become a street?

Recommended: yes, as the city's one thing done only here, built small: a wreck the island maker already lists on a
coast (`Biome.wrecks`) can be found and towed (a rope in a hand, the boat's own pull, no new button) to the breaking
yard, and the city's plan then lays one more hull at its edge with a new plank street to it, named for the crew. Today
the code has the yard as a building type and the wrecks as names only; there is no towing and the plan never grows.
The pack's growth should be fixed by the world's seed and the crew's deed, never by chance.

## Where does the hulks' city go when no city's ground fits it?

Recommended: keep the code's rule (the hulks go to the best fit at 0.5 or more, else in the general pass), but let the
city lie in the island's most sheltered water. On seed 1 Magoth rides off green downs (a fit of 0.22) by remainder,
not by its ground; the owner may prefer that a world without a lagoon or a crescent bay has no hulks, and an eighth
theme takes its place.

## The breaking yard, the tar boilers, the smokehouses and the drowned bell were not laid at Magoth: should they always be?

Recommended: yes. The `city 1 4` tool prints "shipyard: none", and the buildings by type hold no tar boiler, smokehouse
or drowned bell, so the city's own trades and its fire rule are missing from the example. The plan should reserve the
outer downwind hulls for them before the houses fill the rows.

## The plan's sizes and the kit's sizes differ: which is right?

Recommended: the kit's, which are real hulls' lines (the ship 28 x 7 m, the longship 14 x 3.2 m, the motor canoe 5.5
x 1.15 m), and the plan's berths brought to them. The plan has the flagship 14 x 50 and a middling hull 8 x 26; the kit
has 30 x 8.5 and 15 x 4.7. The plan's great hull is the store; the kit's is the fish market. One of them should change
in the same commit as this file.

## What is the giant hour of this city: does the whole pack move in a storm?

Recommended: the lashings work and the planks rise and fall with the swell only (as the code's `DeckAt` gives), the
hulls never break apart; a storm is seen 15 minutes ahead by its signs and the people make fast, close the hatch stalls
and light no fire. A storm that breaks the pack would be a whole loss, which the rule of almost no chance forbids.

## How long is the walk from the quay to the far edge?

Recommended: the owner's ruling, about eight minutes end to end, for every city; today the code makes every city 600 m
across, 3.1 minutes at the walking pace of 3.2 m/s. For the hulks a bigger pack is also more wrecks to place: decide
with the other cities.

## Does the drowned bell ring?

Recommended: yes, a sound only: a ship's bell hung under the sacred half-sunk hull, rung by the swell, louder as the
sea rises, so the city has its own storm's warning sign (as the dock's bell rings by itself in fog). No mechanic beyond
the sound.

## Can the crew sleep in the berths and sit at the capstan table?

Recommended: yes, through the same sitting and lying the furniture recipes already mark (the berths "lie 2", the sea
chest and thwart bench "sit 2"), as the village's sitting and sleeping to pass time (L16) will be. A game on the capstan
table, if any, waits for the mini games (fireside games, boards), played by hand in full view.

## Can a crew order the ship here?

Recommended: no. The hulks break ships, they do not build them; the ship is ordered at a city with a yard that builds
(the chalk city's slip), and the hulks mend and sell fittings. Today the economy's `Shipyard` is for whichever great
city lies nearest home along the home lane, whatever its theme.
