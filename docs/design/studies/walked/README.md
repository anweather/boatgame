# Can a person walk it? The new towns walked by a body (2026-12-23)

The user, 2026-12-22: "Check that things like ladders don't end or start in walls." A person 0.30 m wide and 1.62 m tall, who steps up 0.30 m, is set down on
each town's first way and walks all of the town as it is drawn: ground, ways, houses with their doors open, furniture, bridges, ladders. What the person can't come to is a fault.

`dotnet run --project core/Islands -c Release -- walked <key> [folder]` says it for one town, with a picture a fault (`core/Islands/TownWalk*.cs`). It is there and not in the game's own
scripts because it is a tool: the game never runs it, and the tests take its files from there. A town takes 7 to 40 s.

## The table

Wrong first as each town came, then as it is now.

| Town | Homes | Stairs and ladders | Bridges | Doors | Windows | Now |
|---|---|---|---|---|---|---|
| The caps | 58, 2 not entered | 41, 8 wrong | 16, 10 wrong | 57, 54 wrong | 264, 19 blocked | 0 wrong |
| The stilts | 55, 5 wrong | 72, 15 wrong | (its 20 ways, 0) | 44, 0 | 173, 0 | 0 wrong |
| The fjord town | 111, 31 wrong | 42, 24 wrong | (its 108 ways, 1) | 126, 0 | - | 0 wrong, but 2 doors of the old village |
| The lashed ships | 44, 17 wrong | 33, 5 wrong | (95 ways, 10) | 45, 17 wrong | 363, 61 blocked | 0 wrong |
| The giant | 39, 4 wrong | 34, 3 wrong | (64 ways, 0) | 40, 4 wrong | 113, 2 blocked | 0 wrong |
| The bird cliffs | 38, 0 | 25, 16 wrong | (71 ways, 2) | 45, 21 wrong | - | 0 wrong |
| The home village | 10, 0 | - | (20 ways, 0) | - | - | 0 wrong |

The stilts' numbers are from after its two halves were put together; before that most ladders of the one half led to houses the other half had redrawn. A row that says "-" was not counted:
the recipes don't say it.

The old villages' cottages have no rooms the body can judge, so only their ways and front doors were walked, and nobody was asked to mend them:

| Village | Front doors | Ways |
|---|---|---|
| coastal | 52, 19 wrong (mostly pigsties, wash-houses and lean-tos) | 27, 0 |
| fjord | 39, 2 wrong | 29, 0 |
| mountain | 16, 2 wrong | way 4 not come to |
| forest | 15, 1 wrong | 0 |
| field | 41, 0 | 2 wrong, one not come to |
| tundra | 8, 0 | way 7 not come to |
| valley quarter | 65, 0 | 72, 0 |

## The worst, before and after

**The queen's hall in the caps: nobody could go in.** Its great steps ended 1.3 m above the ground.

![The queen's hall](queens-hall.jpg)

**The tide temple in the stilts: nobody could go in.** A post and a rail stood across the middle of its stair, and the stair stopped short of the boardwalk.

![The tide temple](tide-temple.jpg)

**Twelve wharf stores in the fjord town: the stair went up into its own gallery's floor.** The floor has a hatch now.

![A wharf store's stair](wharf-store.jpg)

**And a fence through a cottage's room**, at the fjord town's middle farm. Fences stop at a house now.

![A fence in a cottage](fence-in-a-cottage.jpg)

## The ships, the giant and the bird cliffs

Each left before, right after, from the same eye (`ships.json`, `giant.json`, `cliffs.json` are the views, `node tools/kit-bench/scenes.mjs`). Every fault: the quarters' `WALKED.md`.

**The ships' lookout: flags across the stair and a hole too small for a head; now open, with a rope round it.**

![The ships' lookout: flags across the stair and a hole too small for a head; now open, with a rope round it](ships-lookout.jpg)

**The stair round the mast, the flags lifted off it.**

![The stair round the mast, the flags lifted off it](ships-mast-stair.jpg)

**A High Plank that ended against a stern board.**

![A High Plank that ended against a stern board](ships-stern-board.jpg)

**Every loft had a post in its doorway.**

![Every loft had a post in its doorway](ships-loft-door.jpg)

**The half hulls' brows went to a side with no door.**

![The half hulls' brows went to a side with no door](ships-half-hull.jpg)

**Rafts joined by a step.**

![Rafts joined by a step](ships-raft-step.jpg)

**The cliffs' house stair: its foot in the back wall, turned about for every house.**

![The cliffs' house stair: its foot in the back wall, turned about for every house](cliffs-house-stair.jpg)

**The Count Stair's foot, walled off.**

![The Count Stair's foot, walled off](cliffs-count-stair-foot.jpg)

**The Nest Stair's foot, 0.6 m above its lane.**

![The Nest Stair's foot, 0.6 m above its lane](cliffs-nest-stair-foot.jpg)

**The giant's hut ladders: washing across them, no hand rope.**

![The giant's hut ladders: washing across them, no hand rope](giant-hut-ladder.jpg)

**Back walls whose last rib was never drawn.**

![Back walls whose last rib was never drawn](giant-back-of-a-room.jpg)

**A loft's ladder, and the rib behind it.**

![A loft's ladder, and the rib behind it](giant-family-ladder.jpg)

## A first walk

A **first walk** is a stranger's first quarter of an hour in a town: from the quay to the great building, the best room, the highest place, and back another way
(`tools/kit-bench/walks/ships.json`, `giant.json`, `cliffs.json`: places by name in the ground's metres, how high, where to look, what a guide would say).
`dotnet run --project core/Islands -c Release -- route <file>` walks it and prints each leg's metres and climb; a leg with no way is a fault. Measuring the legs found
what the points had missed: a lane walked at both ends and shut in its middle. So every way is now walked from end to end too.

## Held

`TownsWalkedTests` walks all six new towns whole, each in under a minute, and follows the first walks of the ships, the giant and the cliffs, and `.claude/skills/make-a-place/town.md` says a place is not done until a person walks all of it.

## What it doesn't see

- Rock: the ground is the drawn ground, so a cave or an overhang in it is not walked.
- Climbing by hand up a net or a cliff: only what a recipe names as a stair or a ladder.
- What a thing looks like: a way that can be walked may still look wrong.
