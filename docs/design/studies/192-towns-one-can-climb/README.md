# Every ladder, door and stair of the ten towns, tried by somebody (2026-12-23)

The user: "Check that things like ladders don't end or start in walls." `dotnet run --project core/Islands -c Release -- tried <key>`
(`core/Islands/TownTried.cs`, held by `TownsTriedTests`) tries every door, stair, ladder, gangway, bridge and way by itself, on the town as it is
drawn, both ways, with a body of the player's size (0.4 m across, 1.7 m tall) and then with a log on its shoulder (0.6 m across from 1.15 m up).

| Town | Doors | Stairs | Ladders | Gangways, bridges, planks | Ways, in pieces of 3 m | Failed before | Fails now | Stops a log now |
|---|---|---|---|---|---|---|---|---|
| the caps | 58 | 40 | 0 | 17 | 1183 | 2 | 0 | 1 |
| the smoking cone | 46 | 0 | 0 | 0 | 825 | 0 | 0 | 2 |
| the chalk harbour | 47 | 61 | 1 | 0 | 711 | 0 | 0 | 1 |
| the salt city | 45 | 37 | 0 | 0 | 758 | 0 | 0 | 0 |
| the bone city | 61 | 41 | 0 | 45 | 582 | 0 | 0 | 1 |
| the fjord town | 111 | 48 | 0 | 0 | 1072 | 0 | 0 | 1 |
| the lashed ships | 44 | 1 | 33 | 143 | 437 | 2 | 0 | 2 |
| the sleeping giant | 39 | 29 | 5 | 0 | 614 | 1 | 0 | 0 |
| the cliff city | 38 | 21 | 0 | 0 | 734 | 2 | 0 | 0 |
| the stilt city | 55 | 32 | 40 | 0 | 379 | 10 | 0 | 0 |

"Failed before" is this same trial on the towns as they were, but for the stilt city's 379 ways, tried only after. The older walk (`walked`) also
failed the giant's pontoon store, no room to stand at its ladder's head; it finds none of these now. The game's own climbing rule goes up and down
every ladder of the three towns, 41, 33 and 5 (`town-hands`).

![before and after](before-after.jpg)

## What was wrong in the rules

- **Baskets had no height.** The stilt rooms measure a thing by its solid boxes; baskets have been drawn as grown skins since the small things were
  shared, so a stack of them fitted anywhere: in four doorways and on the two stores' stairs. A thing is now measured by all it is drawn with (`KitRecipe.Extent`).
- **The stilt houses' eaves** hung to 1.5 m before four doors of the houses that stand side on. The porch roof is never lower than 1.8 m now, and
  the leaves are cut short over a door.
- **The ladder to the watch** stood past the edge of its raft, over the sea. The raft goes under it.
- **The flagship's gangway** was crossed by the plank to the lantern maker's hull (its ropes are what the film met). The plank now lands
  further forward and passes over the gangway's lower end: 28 m from its foot to the market, 40 before.
- **The giant's store:** its ladder came up beside the ridge, under 1.4 m of roof. It comes up under the ridge.
- **The giant's big family** had 1.2 m over the loft at the ladder's head. Their house is 0.7 m higher and the children's beds stand back.
- **The cliff city's great stair:** the wall of the flight above shut two of its landings but for a slit. The wall is left out where the two flights are level.
- **Two cap houses' paths** were laid through the house itself. They go round.

## The walk, so that it cannot be fooled again

- It made each building again by itself: without the rooms and yards of the whole town, and not the same making as is drawn. It now takes the one town that
  is drawn, each triangle with its owner, and fails if one is left over.
- The town is made a second time and set against the first, part by part; one part that differs is a fault with its name. All ten are the same twice.
- Its body was 24 cm wide on its grid, not the 30 it said. It still says where one can come to; what stops a true body is the new trial's, on a 3 cm grid.

## Not mended

- **With a log only:** the stairs round the mast of the flagship and the stem of the queen cap's hall, and the listeners' loft stair in the bone city, are
  too narrow to turn in; the doors of the cider house (chalk), the bead maker's and the fire-keepers' (cone) and the rope walker's hull (ships) are a
  few centimetres too low or narrow; a rack stands beside one lane of the fjord town. Widening them would change how those houses look. The log's length
  is not tried, only its width.
- **Eleven `TownKeptTests`** (the ordinary islands' farmsteads, hamlets and villages) crash with no place found. They did before this branch.
- Not seen in Unity: compiled against it, pictured by the kit bench.

## From afar

No town looks different: `from-afar.jpg`, the same eyes before and after. Close by, the stilt city holds about a hundred baskets fewer (487 a hand can
take, 587 before): those that stood inside something else and had no free place. The stores are still heaped.
