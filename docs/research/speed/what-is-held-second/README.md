# What the castle town and the card hold (brief 660)

**No Unity was here.** Plain memory was weighed by the game's own code without Unity, world 1. The pictures are drawn by the game's own shaders on the benches. Nobody has seen this branch in the game.

## In short

1. **The city of lashed ships held some 560 MB for as long as one was there. Now 39.** Its shapes were let go once drawn, but a second list inside each kept every one.
2. **The castle town's houses and people: 218 MB, now 104.** Every square and every room is the same to the bit.
3. **The great storm over home: 49 MB, now 6.** The ship's shapes: 12 MB, now nothing.
4. **The card: home's rocks 156 MB, now 66. The landing sand 34 MB, now 17,** not the 8 hoped for: strangers saw a difference in two of its six pictures, so those stay whole.
5. **Litter:** a great city threw away 21 to 54 KB a second to draw its people. Now none.
6. **The three red tests are green and no kept number changed.** No island had moved.

## The kept print (point 5)

The merge of the bare hill (`c386be25a`, brief 637) gave every island's plan a new word, the woods it wears from afar, and the print counts every public word. Left out of the print, all three tests give the old numbers.
So the change was meant, and the print should not have moved. 645's branch says nothing of this.

## What is held, once it stands (MB of plain memory)

| | Before | Now | What was done |
|---|---|---|---|
| The city of lashed ships, whole | 560 | **39** | the second list; the ships' recipes go once the rain and the rooms have read them |
| The chalk city, whole | 109 | 97 | people's moves, street furniture |
| The cone's city, whole | 71 | 62 | the same |
| The giant's city, whole | 54 | 41 | the same |
| The castle town's houses | 120 | **55** | each corner, way and look kept once a square |
| What stands in its rooms | 35 | **7** | cut when one comes to where a room may be looked into |
| Its people's moves | 22 | **1** | let go once the card has them, but for the neck a cloak hangs from |
| Its people, beasts and the rest | 41 | 41 | its beasts' day is 21 of it |
| The storm over home | 49 | **6** | laid again, the same, if home is drawn again |
| The ship | 19 | 7 | what is left is her light below |

- The castle island's ground and rock (97 MB) are 649's and not in the table.
- The cliff city was weighed only for its people. A city's buildings on their way to the card are not counted, nor is anything Unity holds itself.

## Litter (KB a second)

| | Before | Now |
|---|---|---|
| People of a great city drawn, market at noon: giant, cone, chalk, ships, cliff | 54, 41, 21, 48, 21 | **0** |
| The castle town by day | 41 | **22** |
| A burning raft asked how much of her is burnt | 11 | **0** |

The raft's sound, and what Unity itself throws away, are not counted.

## The card, whole left and packed right

| Picture | |
|---|---|
| `sand-from-two-metres.jpg`, `sand-in-a-low-sun.jpg` | the sand |
| `rock-at-home.jpg`, `rock-with-its-own-colours.jpg` | a rock |

- **Sand.** With all six pictures packed, two strangers who did not know which was which both picked out the gulls' feet: smudged. With the feet whole, one of two more saw the pebbles rougher at knee height. Both pictures are whole now. In the four others nobody named a difference that did not have to be hunted for.
- **A rock's corner** is 28 bytes for 72, and 36 on an island that paints its rocks. Its place is kept to the bit, so no seam can open and nothing can flicker. Two strangers saw nothing between them: only the speckle at a rock's foot falls a little otherwise.
- 649 gives home's rocks as 209 MB; on this branch the same count says 156 before, so 90 are saved and not 130.
- Each is a commit of its own: `d3a5b58fd` the sand, `41e319ff9` the rock.
- **Packing the sand takes some 11 s of four cores, once a build,** in the background; until then a beach shows smooth sand. After that it is read from the disk.

## Joining 655 (`perf/click-to-beach`)

Eight files meet; most are lists where both lines stay. Two want care:

- **`LandingSandShown.cs`:** take this branch's. `LandingSandPacked` keeps the sand on the disk itself, so 655's `LandingSandKept` is not needed.
- **`VillagePeople.cs`, `CrowdBake.cs`:** 655 writes the people's moves to the disk as they are made, and here they go after the card has them. Both may stand, but `halves` must then be a property that can be set.

`CliffsLater.cs` meets 649, not this branch.

## Proved

- Castle: all squares at five finenesses, all rooms, what moves and what is firm have the old print; so has a whole day of its people.
- The packed sand was read by another program's reader and is the same to the bit.
- Tests of what was touched: castle, people (374), fire and patches, storm, ships, sand, rocks, islands raised (60). All 88 assemblies compile, and the 24 shaders that share the sand, for Windows and Mac. The lint has no errors.
- **Not run:** the other long tests, and the whole of every project.

## What is not right

1. Never run in Unity. Look first at the city of lashed ships, then a castle room as one comes to its window: it is cut then, so it may come a few pictures later than before.
2. Strangers named old faults, the same before and after: square grains in near sand, pale confetti on pebbles, green blotches and worm-like cracks on rocks.
3. The chalk city still holds 97 MB, half of it its buildings' recipes. Some may be shared by every city, so they were left alone.

## For the PC

`node tools/measure/held.mjs out/held --before <the fourth build's Boat.exe> --after <this branch's>`, as 649 says. It does not go to the city of lashed ships: fly there by hand.

Without Unity: `tools/start-weight/README.md` (`city`, `castle`, `ship`, `storm`), and `dotnet run --project core/Islands -c Release -- litter cities castle fire`. `BENCH_SAND_WHOLE=1` and `BENCH_ROCKS_WHOLE=1` draw the old way on the benches.

## What comes next

1. The PC's run, and a walk through the city of lashed ships.
2. The chalk city's recipes; the castle's beasts, 21 MB.
3. The ground's corners packed as the rocks' are: 303 MB on the vastest island.
