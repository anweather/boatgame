# No place that holds a player (brief 601)

A program walks every kind of place of the play build with the player's own measures and says where one can get in and not out again. What it found is mended by kind, and it is now a check in the slow set.

**No Unity was here.** The program goes by the shapes the game collides with, not by the game running. Pictures: the castle by its own page, the rock by the ashore bench, which draws with the game's own shaders.

| Look at | before on the left, now on the right |
|---|---|
| `3-quay-and-yards.jpg` | the castle's quay with its new steps; two shut back yards |
| `2-ditch-ramps.jpg` | the castle's dry ditch with an earth ramp out of it |
| `1-clefts-filled.jpg` | two clefts choked with fallen stone, and the same cliff from a player's height, where one hardly sees it |
| `4-gates.jpg` | the stone beside a gate's bridge, where one fell through |

## How it asks

The place is laid as start file 1 lays it, then cut into columns of 25 cm (a large one first by 50 cm, then by 25 cm wherever something is near). A body steps, jumps, falls, leaps up to 1.1 m, swims, hauls itself out and climbs ladders, by the numbers of `BodyNumbers` and `TownStride`. A place holds when it can be come to and not left.

- One place: `dotnet run --project core/Experiments/NoPlaceHolds -c Release -- ask 1/castle`
- The check: `NoPlaceHoldsTests` in `core/Tests.Integration.Holds`, long set. Its places are in `places.txt`; what may still hold is in `left.txt`, and a row there may only shrink. **A place without a row must hold nobody.**

## Before and after

| Place, world 1 | held before | now |
|---|---|---|
| Home island | 50 | 4, 8.8 m² |
| Bird mountain 538115952 | 165, 874 m² | 14, 92 m² |
| 536018800 | 44, 1,709 m² | 5, 3.7 m² |
| 539426768 | 87, 636 m² | 3, 131 m² |
| 536280944 | 18, 260 m² | 2, 4.1 m² |
| 537460768 | 22, 122 m² | 0 |
| Castle town | 75 | 13, 236 m², all in the rock on the sea side; none in the town |

Nobody is held in the near village, the home village, the starting cay, the castle island, on the giant's back, in the stilt city, the white salt city or either part of the city above the clouds.

## The mends

1. **Clefts in the rock are choked with fallen stone** up to the height one can climb out from, on every island with broken cliffs, the valley's kept rock too. It costs 1 to 3 s an island, the first time only; it is kept with the rock.
2. **A swimmer gets out of the water anywhere** the bank is under 1.9 m, not only where the game had thought of it, and no longer swims into a wall.
3. **The castle's dry ditches have earth ramps**, in the long straight stretches, none beside a gate. The stone kerb breaks where a ramp comes up.
4. **The castle's gates and tower**: stone where one fell between bridge and gatehouse; the tower's top reaches over its hollow wall.
5. **Steps**: in three back yards, and two flights down the quay, which had 280 m without a way up.

No unseen wall, and nobody is put back to safety.

## What is left, worst first

Metres from the island's middle, east, up, north. All in world 1 and start file 1 unless said.

| Where | What |
|---|---|
| Island 539426768 (500, 74, 409) | 122 m² of rock, 1.6 m under its lowest lip; and (156, 90, 82), 8 m² |
| Castle town, start file 2: (-443, 48, 231), (-429, 76, 315), (-444, 14, -69), (-438, 56, 208), (-441, 5, -135) | caves in the sea cliff, 109 to 11 m², and eight smaller |
| Bird mountain 538115952 (261, 14, 468), (-483, 10, -283), (41, 29, -461), (505, 12, -146) | 20 to 13 m², and ten smaller |
| Volcano city (-13, 115, -178) | 18 m², and six smaller |
| World 2, 538247136 (88, 9, -345) | 17 m² |
| Valley, start file 4 (-242, 37, 155) | 13 m² |
| Bone city, world 3: (71, 13, -428), (76, 14, -426), (101, 12, -442) | a hollow in a rib house, 1.5 to 2.2 m under the lowest way out; six such |
| Bird cliff city (342, 67, 325), (316, 65, 369) | ground shut in behind a retaining wall, 10 and 4 m²; fifteen smaller |
| Home (-449, 13, -501) | 5 m² of rock, and three smaller |
| Ship city (-501, 4, 263), (-499, 4, 354), (-594, 5, 319) | a nook of deck between cabins, dropped into from a roof, 2.2 m deep, under 5 m²; twelve in world 1, sixteen in world 5 |
| Chalk city (-324, 4, -317), mushroom city, world 3 (-98, 30, 210) | pits in the ground under 4 m² |
| City in the cave, start file 6 (122, 0, -108) | one spot with no floor under it, and three nooks, 3 m² together |

What is left in rock is mostly narrow: the filling works in cubes of a metre and does not see a crack finer than that.

## What was not asked, or only sampled

- **Worn islands**: at least one of each of the kinds worn by years in worlds 2 and 3 (22 islands), and of each in world 1 (13 islands). About 270 others were not asked.
- **Cities**: each of the nine kinds once, the ship city twice; not each in every world. The salt city is asked in world 8, the first that has one.
- **Rocks at sea**: ten of each of the 13 forms, 130 rocks; no rock holds.
- **The city under the sea** was not walked by this program. One swims everywhere there, so whatever is swum into can be swum out of; that is reasoned, not measured.
- **The way through the caves**: only that its eleven legs can be gone there and back, by its own older test. Side pockets were not asked.
- **The raft**: her deck and the water under her were not asked; no file of hers was changed.
- **The three cities kept in files** (above the clouds, in the cave) are asked by the tool, not by the check: the test project does not have what lays them.
- **Doors too low and ladders that end short** show only where they hold somebody. There is no list of their own.
- In the castle's moat one walks on the bed: the painted water is not water to the player. That was so before.

## A fault of the program's own

For most of the day it called the ship city the worst place, with 50 and 92 holds. It let the body fall through whole decks into the closed water of the hulls. A test holds that now, and the true numbers are the ones above. Boards I had begun to lay over gaps there are not in.
