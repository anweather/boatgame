# The dam and its lake in the game (702)

2026-12-31, round two. The island of 701 (`docs/design/places/the-dam/`) stands in the game's code behind `-dam-isle`, off; `-dam-start` begins a voyage off its beach.
**It compiles for Unity and its rules are tested, but nobody has opened it in Unity: no frame is timed, no hand has held the wheel.**
The pictures are the test bench's, by the game's own shaders, on the ground, rock and grass the game raises.

![](01-foot-full-and-open.jpg)

The lake full, and let down:

![](02-the-lake-full-and-down.jpg)

![](03-the-street-dry.jpg)

More: [boat, beach, crest, the open sluice from the stair, overflow, wheel](04-boat-beach-crest-stair-overflow-wheel.jpg), [evening, and one in mist](05-evening-and-mist.jpg).

## Beside the page

![](06-beside-the-page.jpg)

Left the page of 701, right the game's shaders. The rock, the lake and the jets are better than the page's. The page's stream and its cobbled path are still better.

## What is in the game

- **Where:** 45 to 80 km from home. Tested in twenty worlds beside every other new kind and in twelve alone. To keep within 80 km it stands nearer to the other kinds where it must, never under 12 km.
- **The ground** is handed to the islands' plan as the castle's is. Its cliffs are the game's own broken rock in tilted beds, up to the wall. The page's stuck-on ledges are left out.
- **The lake** is one level sheet that rises and falls. It mirrors what the picture already shows, and the street shows through it green. The overflow and the two jets are the game's falling water; a high lake throws the jets farther. What does not run is not drawn.
- **One lake for the crew.** The host steps it on the world's clock and tells the others: five times a second while somebody turns, else every two to five seconds. So whoever joins later has it within five seconds. The save keeps level, gate, flood and barge (save version 56).
- **The wheel:** look at its rim and hold it. The side one holds comes down: right lifts the gate, left lets it down. One takes 60 s, two together 30 s, two against each other nothing.
- **Swimming:** the player's feet ask for this water as they do for a river's. The flood carries a swimmer to the beach.
- **Debug menu:** "Sail to the dam and its lake". A start file, "12 The dam and its lake" in `docs/work/reviews/dam-in-game/folder/`.

| After the gate is wholly open | |
|---|---|
| The first roofs dry | 1.5 minutes |
| The street dry | 6.9 minutes (was 13.8) |
| Full again, once the gate is shut | 18.2 minutes, a game day is 20 (was 81) |

For that the two mouths are larger (4.2 m wide, 4 m high), and the spring runs harder the less water stands on it.
**Read as:** "if nobody touches it" means with the gate shut. A gate left open stays open, and the lake stays down.

## The faults named in the brief

| | |
|---|---|
| Smooth cliffs, ledges stuck on | mended by the game's broken rock. It is not 684's outcrop blocks as such |
| One kind of brick in level rows | long and short stones, split ones, stones that stand into the next course, worn and chipped edges, pale and dark bands |
| The bed a bare sheet | mud that cracks as it dries, wet at the water's edge; stones, weed, 22 fallen trees or fewer; a cart with its wheel off, a sunk boat, millstones, a trough, a bench, a plough, a ladder, a hearth, jars |
| Round bushes at the foot | gone; low thickets and tufts. The foot may now be too bare |

## What is not right, worst first

1. Never run in Unity: speed, colliders, the hands on the wheel and two players are untried.
2. One patch of turf pokes through the road at the landing.
3. The flooded stream has blotches of foam like camouflage.
4. The lake mirrors only what is in the picture; toward its sides the mirror fades into sky.
5. The small boat rises with the lake but cannot be rowed. One cannot dive to the street with the sea's underwater look.
6. The horn's sound was heard by nobody. The path is plain earth.
7. The mist is the bench's air made thick by hand, under a clear sky. It is not the game's fog.

## Does it hold anybody

No, by two ways of asking. The island's own walker tried 190,000 places with the lake full, half way and down. The game's check, with its broken rock standing, walked 342,000 square metres of world 1's dam island: no place holds, and no shore is far from a way out (`noplaceholds.dll ask 1/dam-isle --cell 0.35`). That check knows the sea but not the lake, so it walked the basin dry.

## What it costs

Counted, not timed: 80,000 triangles built, 27,000 for the ground close by, 8,200 plants and stones in the castle's five distances. With `-dam-isle` off nothing of it is made. Three things reach further: the player's feet ask one empty question more, every fall multiplies by one number at each corner, and the castle's water has a few numbers where it had constants.

## To do it again

    node tools/ashore-bench/bench.mjs draw 1 dam <folder> --laid <kept> --eyes foot,landing,street --cliffs --layers --plants --underfoot --dam 24.3,1,0.8

`--dam` is the level, the gate and the flood. After a change to the dam alone it takes seconds with `--laid`.

## Checks

- All 90 assemblies and every shader touched compile for Unity, for Windows and the Mac. The lint ends "no errors"; the sky's five long lines are mended with the sixth build's own line breaks.
- The core's 67 test projects were run. `Tests.Islandmaker` needs up to 9 GB here and was run in parts.
- **Red on the starting branch too, and not touched here:** `TheLibrarysNoiseIsTheBrokenRocksOwn`, `PlacedSplitIsPlacedOnOneThread(False)`, `NothingOnTheFirstCrossingsAndCitiesIsDrawnWithoutItsLook`, and `MakingAnIslandAsksForNoMoreMemoryThanATenthMore`, which stands at its limit (419.4 MB of 419.1).
- **Not finished:** two of four parts of `Tests.Integration.Islands` stopped early, one for want of memory and one at 40 minutes. Ten more tests about home's plants and reef failed in them; run without the rest, they pass.
- Of the tools' tests three fail as they did before: two name files the starting branch does not have, and `Sea/Breakers.cs` does not cross to the browser.
- The save is version 56 and the network speaks 29. Another branch that raised either will meet this one there.
