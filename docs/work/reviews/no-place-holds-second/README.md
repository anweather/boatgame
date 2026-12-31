# No place that holds a player, the rest (brief 619)

Most of what brief 601 left is mended: the rock's hollows, the castle's sea cliff and the ship city's nooks. All five great cities of each of worlds 2 to 6 were asked, and the check of world 1 takes 7 minutes 25 seconds.

**No Unity was here.** Nothing below was seen or walked in the game. The program goes by the shapes the game collides with. The pictures are those bare shapes in plain colours, not the game's look.

| Look at | before on the left, now on the right |
|---|---|
| `1-rock-hollow.jpg` | island 539426768: a boulder now fills the pocket (dark, left of the middle) from which one could not climb |
| `2-ship-nooks.jpg` | two nooks between a ship's houses, from above: hatch covers on casks now stand in them as stairs |

## Before and after

How many places hold a player, and their area together.

| Place, world 1 | after 601 | now |
|---|---|---|
| Island 539426768 | 3, 131 m² | 0 |
| Castle town, sea cliff | 13, 236 m² | 1, 12 m² |
| Bird mountain 538115952 | 14, 92 m² | 0 |
| Home | 4, 8.8 m² | 0 |
| 536018800 | 5, 3.7 m² | 2, 0.9 m² |
| Ship city | 12, 24 m² | 3, 2.1 m² |
| Bird cliff city | 17, 26 m² | 1, 0.4 m² (most were never real, see below) |
| Volcano city | 7, 30 m² | 1, 2.4 m² (partly the same) |
| Chalk city | 6, 11 m² | 1, 0.9 m² (the same) |
| Bone city, world 3 | 6, 47 m² | 0 (never real) |

The start files share one world, so "start file 2" is the castle town above.

## The mends

1. **Rock: a second look** at the very surface a player stands on, with the player's own steps. Where one is still held, under a lip or behind a thin wall, a fallen stone is wedged in, high enough to climb out over. A cave underneath is left open.
2. **It waits until the island stands**, so an island takes no longer to appear (the guard on that passes). The work itself is some 3 to 7 seconds on four cores for a rocky island, about 13 for home, the first time only; then it is kept with the rock. It was timed in .NET, not in Unity, where it will be slower. The castle's rock is not kept in a file, so there it runs at every start.
3. **Ship decks**: a stair of hatch covers on casks in each nook; one too narrow for a stair is covered.
4. **A fault of brief 601 mended**: its stones were missing from the rock drawn from some way off, so an island just made and the same island read from its file were not alike. Two players could have had different rock.

No unseen wall, and nobody is put back to safety.

## What was never real

The program's grid is a quarter of a metre. A narrow doorway that crosses it at a slant looked shut. Now every find must also hold on a grid twice as fine.

- **The rib houses of the bone city**: one walks out by the door, onto the paving.
- **The ground behind the retaining walls** of the bird cliff city: one walks or jumps out. In the open the game lets a player jump up even a steep wall, bit by bit. Two of these ways out were followed step by step; the rest is the program's word.

## Worlds 2 to 6

- **All 25 great cities**: 15 hold nobody. The other ten hold in one to three small spots each, the largest 4.6 m².
- **Home in each**: nobody, but 0.3 m² in world 2.
- **Islands**: only 537198560 and 538247136 in world 2, 539426800 and 535756944 in world 3. None holds. Some 300 islands a world were not asked.
- The valley (`-worn-valley`, `-river-to-follow`) and 130 great rocks at sea hold nobody. **`-torn-falls` was not asked.**

## Boats

There is no tide in the game, so where a raft floats in she floats out the same way. She is shut in only where a swell lifts her over a bar and the sea then lies flat. Asked with a round as wide as the raft, in seven places and the rocks at sea of worlds 1 and 5:

| Where | Pools |
|---|---|
| Home | (-488, 456) 74 m², (522, -297) 7 m² |
| Castle island | (-252, -234) 38 m², (-107, -227) 16 m², (338, 61) 8 m² |
| Stilt city, world 5 | (-317, 271) 434 m² |
| Ship city, castle town, home village, bird cliff city, rocks at sea | none |

The same swell lifts her out, and two hands can heave a raft over sand. So nothing was changed. That is reasoned from the rules, not tried. Her length, her mast and the push of a current were not asked.

## What is left, worst first

Metres from the island's middle, east, up, north. World 1 unless said.

| Where | What |
|---|---|
| Castle town (-424, 75, 32) | 12 m² of cave under a wall tower, dropped into by a crack at the wall's foot; the tower shuts the way out |
| Chalk city, world 6 (313, 16, 185) | 4.6 m² of ground |
| Mushroom city, world 6 (-322, 8, 415) | 3.6 m² of ground, 8.5 m deep, and two smaller |
| Volcano city, world 4 (87, 5, -343), (-108, 3, -383) | 3.4 and 1.8 m² of ground |
| Volcano city (-165, 8, -547) | 2.4 m² of ground |
| Chalk city, world 4 (-496, 18, 208) | 2.3 m² behind a retaining wall |
| Ship city, world 6 (723, 5, 368) | 2.3 m² of deck where no stair was found |
| Volcano city, world 5 | three, under 1.5 m² |
| Half-sunk hulls of the ship city (-480, 1, 367), (-478, 1, 369) | 0.8 m² each |
| Others, in `core/Tests.Integration.Holds/left.txt` | under 1 m² |

The pits in the cities' ground have no mend by kind yet: I did not find out what digs them.

## The check

- World 1: `dotnet test core/Tests.Integration.Holds -c Release --filter "FullyQualifiedName~NoPlaceHoldsTests"`: 16 places, 7 min 25 s on four cores. It lays the next place while it walks the last.
- The other worlds: `NoPlaceHoldsInOtherWorldsTests`, 20 places, 11 min 36 s with other work beside it. Eighteen passed at once. The ship cities of worlds 2 and 6 did not: a hollow of 0.4 m² in world 2, and 5 and 6 single metres of shore more than 40 m from a way out of the water, as the ship city of world 1 has 4. They are rows in `left.txt` now and pass by them; those shores were looked into no further.
- One place: `dotnet run --project core/Experiments/NoPlaceHolds -c Release -- ask 1/castle`; `way` shows a way out step by step, `raft` asks for a raft.

## Not right

- A hatch cover can poke a few centimetres through a cambered roof, and sailcloth is drawn over some nooks, so there one falls through cloth onto the stair.
- `TheRockOfAWornHillReadBackIsTheRockThatWasMade` (`WornGorgeWholeTests`) fails by 2 cm. It failed before brief 601 too and was left alone.
- The recorded prints in `BrokenCliffsTests` and `StartsQuicklyTests` were taken anew, for the rock has changed.
- The cities kept in files (above the clouds, in the cave) were not asked again.
