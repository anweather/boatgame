# From the click to the beach (brief 655)

What the game does between the click and one's first step at home, and after it until nothing more comes in; and the five dearest parts of it mended.

**No Unity was here, and nobody has seen this in the game.** The numbers are the game's own code run by .NET on a cloud machine with four cores. Unity's runtime is slower and the PC has more cores, so read them against each other, not as seconds on the PC.

## In short

- **At every start the game worked out, for 37 to 50 seconds on four cores, which faces of the village the sun meets first. It is now read in 0.04 s.** That was two thirds of all the work of a second start.
- **A second start is about 24 s of one core's work where it was about 125.** Most of it ran while one already played.
- **What the player waits for** is one thing, the small island one wakes on: **0.45 s where it was 1.3** (0.95 at a first start). On the PC the rest of that wait is Unity's.
- **The first start of a new build** is hardly shorter by this. Its files can come with the game: 44 MB in all, 27 MB of it new. **As the build tool stands, the next release ships them by itself**; see 4.
- **A saved game waits longest and needlessly:** it makes the island one wakes on, waits until *home* stands, up to 60 s, and only then goes to where one was. Not mended, for it wants Unity; it is what I would do next.

## 1 and 2. What happens, and what it is for

Kinds: **A** needed before one sees, **B** before one walks there, **C** can wait until near, **D** made again though the disk could have it, **E** made twice, **F** for a place one may never reach. "Work" is seconds of one core at the second start, before and now; "first" is the first start of a build, now.

### Until one can move

| What | Where it runs | Work before | now | First | Kind | How the log shows it |
|---|---|---|---|---|---|---|
| Windows, the engine, Unity's own splash | Unity | | | | A | `START one can move ...: the engine` |
| the scene loaded, every part awake | the drawing thread | | | | A | `... the scene` |
| **home planned, the wake-up island planned by it, and made** | workers, ahead of all | **1.5** | **0.85** | 1.4 | A, D in part | `... the cay solid` |
| raised and made solid | the drawing thread, 60 ms a frame while dark | | | | A | the same |
| home as bare land from afar | workers | 0.06 | 0.07 | 1.7 | A | `... let go` |
| the shaders made ready, 5 s at most | Unity and the driver | | | | A | `WARM AHEAD` |

### After that, while one plays

| What | Work before | now | First | Kind | How the log shows it |
|---|---|---|---|---|---|
| **what the sun meets first in the village** | **81** | **0.03** | 90 | C, was D | `SHADE of the village` |
| **home's rock from near** | **13** | **0.2** | 65 | B, was D | |
| home made | 9 | 9 | 41 | B; a third of it still D | `ISLAND RAISED High ... made in`, each step |
| **the picture of the sand one lands on** | **6.0** | **0.25** | 5.7 | B, was D | |
| **the people's moves for the crowd** | **2.9** | **0.16** | 3.0 | C, was D | `PEOPLE ... their moves baked in` |
| the village's houses and what stands between | 1.8 | 2.2 | 7.4 | B; D in part | |
| the village's shade in squares, and what its fire meets | 1.9 | 2.6 | 2.2 | C, D | |
| the village's animals | 1.8 | 2.2 | 1.6 | C, D | |
| home's lane to its city | 1.3 | 1.2 | 1.1 | F, D | |
| the ship's shapes, begun when she is first shown | 1.2 | 1.0 | 0.9 | F, D, same in every new game | |
| the crew's wall | 1.0 | 0.9 | 0.9 | C, D | `WALL` |
| the sea the ask board sends crews over | 0.8 | 0.9 | 0.9 | C, D | `TRADE the sea` |
| how low the eaves hang | 0.4 | 0.5 | 0.4 | C, D | |
| the air's two tables | 0.3 | 0.3 | 0.3 | A, D, same in every game | |
| the shores somebody knows | 0.3 | 0.3 | 0.4 | F, D | |
| the ask board's places | 0.2 | 0.2 | 0.2 | C, **E**: the crew's book works them out too, but the second time costs 0.03 | |
| the light in home's rooms (647) | 0.14 | 0.2 | 5.6 | B | |
| the raft's shapes, the people's day, their bodies, a meteor's rules, the storms' swell, places to rest | 0.4 | 0.4 | 0.4 | C | |
| nine loops of sound made from numbers | 1.5 | 1.5 | 1.5 | C, D, same in every game | |
| the recorded sounds read and mixed | not timed: Unity reads them | | | C | |

Rows not made bold did not change; where they differ, that is how much two runs differ here.

**Only when it comes near or happens:** the near village 8.4 the first time, then nothing; an island's leaves 2 to 2.7 for each kind of island **at every start (D)**; the great storm over home 2.7 (D).

**Threads:** the workers are all cores but two, three at least. Handing over to the card and making solid is the drawing thread's, 2 ms a frame once one can move. How long that takes only Unity can tell.

### The other starts

From the code, not timed:

- **A new game** is as above. Every new game opens on world 1.
- **Going on from a save:** the same start, wake-up island and all (**F**), then it waits until *everything* round the wake-up island stands, home with it, and then loads. If the save is in a great city, that city is begun at once and the screen is dark with its name.
- **Joining a friend:** where the two games' switches differ, the game **starts anew** (`START again as the friend's game was started`), so Windows, the engine and the scene come twice. Then the wake-up island, then aboard with the crew.

## 3. The five mended

Each is a commit with its test, and each gives the same to the last bit. Every file has the build's own name in it, so a new build throws it away, as 647's.

| | Work saved at every start | On the disk |
|---|---|---|
| 1. The sun over the village: the bits are kept, a file for each shape of the village (after the great storm it has another) | 81 s | 0.5 MB |
| 2. Home's rock from near. Home's alone: for all islands it would push their own files out of the 512 MB | 13 s | 13.2 MB |
| 3. The picture of the sand | 6 s | 8.2 MB |
| 4. The people's moves, a file for each of 13 bodies | 2.7 s, and 800 MB asked for and thrown away | 5.6 MB |
| 5. The wake-up island: home's hill path is read, and the plants' shapes are made beside the plan where they were made after it | 0.6 s, and 0.85 s **of the player's wait** | 5 KB |

- **On the drawing thread nothing was added:** each file is looked for, read and written by a worker.
- What 649 changed was not touched. None of its files is among mine.
- The fifth helps the first start too: 0.95 s where it was 1.3.

## 4. The first start of a new build

247 s of one core's work, four fifths of it home and the sun. **All of it is the same for everybody**, for every new game opens on world 1.

| | MB | |
|---|---|---|
| home: ground, rock, plants, palms, itself and its houses from afar | 16.4 | came with the game already |
| home's rock from near, the sun over the village | 13.6 | new, the same in world 1 |
| the picture of the sand, the people's moves | 13.8 | new, the same in **every** world |
| the light in home's rooms, the hill path, the near village from afar | 0.1 | |
| **together** | **44** | |

- `tools/make/island-files.mjs` puts into a build whatever a start has kept. **So the next release grows by some 27 MB with no more said.** If that is too much, the rock from near goes first: it is the largest, and the player's first start makes it unseen.
- What could still come with the game: the leaves of ten kinds of islands, about 9 MB for 2 to 2.7 s each time one comes to such an island.

## 5. What stands on the screen

How long, only the PC can say. It last told 9.6 to 14.9 s from the click until one can move, with the islands' files there, and 23 s without (`docs/play/next-release-checked.md`).

1. **From the click:** nothing, then Unity's own splash.
2. **Then black,** near the foot *The islands are being made.* and a thin line that grows with the work. Then one lies on the beach. The line does not reach its end: it counts home too, and one is let go before.
3. **From the beach** home is bare land first, and its woods come all at once some seconds later; the village's people come by themselves.

**What looks as if it hung:** the time before the first word, for nothing moves there; and the line, where it stands still while the shaders are made ready, 5 s at most. And in a saved game one lies on the wrong beach for a while with nothing said, and is then somewhere else.

## For the PC

One command, some ten minutes, nobody at the keyboard:

```
node tools/measure/play/two-starts.mjs <the build of 012bfcd82> <the build of this branch>
```

It starts each twice, first with its own kept files set aside (and put back at the end), and prints seconds from the click until one can move, home stands, the people live and the village's shade is known, and all the work done in 150 s. **The last two rows are what this brief is about.** Use builds without shipped island files, or the first start is not a first one.

I tried the command only against a pretend game that writes the log's lines.

## Right, not right, next

**Right:** after joining the fifth play build as it stands: all of `Tests.People` (371), `Tests.Look` (258) and `Tests.Land` (365); of `Tests.Landplan` 989 of 992; what a start holds in memory; 164 of the islands' tests, those that read islands from files, the cay, the village's people and its animals. All 88 assemblies compile as Unity would, and the lint has no errors. No shader was touched.

**Red, and not by this:** three tests that compare islands with prints kept long ago (`SeedOneMakesTheKeptIslands` and the two of two worlds in `IslandWorldTests`). They are as red, with the very same prints, on `stack/play-full-speed-5` without my work, and were red already on `012bfcd82`. Somebody who knows which island was meant to change should lay the prints anew. That my prints are the play build's to the last letter also says that none of my changes moved an island.

**Not run:** the tests marked long, the rest of the islands' and all other projects.

**Not right, worst first**

1. Nothing ran in Unity. The shade of the village now comes for all hours at once and not hour by hour; its lists are still written a few squares a frame.
2. The village as I built it for the sun is the houses and what stands between them. In the game some of the village's older parts are in it too, so the real work was rather more.
3. If the village is ever joined in another shape than the last time, the sun is worked out anew, once for each shape. How often that is, the log says: `read from its file` at the end of the line, or not.
4. The first start of a build with no files from us is as long as it was, but for 0.4 s.
5. The list is what I found by reading. Work that Unity does by itself at a start (pictures, sounds, the scene) is not in it.

**Next**

1. **A saved game goes where one was at once:** begin the saved place's island and not the wake-up one, and do not wait for home. Nothing else shortens so long a wait. It wants somebody in Unity.
2. Home itself, 4 s until it stands: the village's ground is worked out anew each time (1.4 s) and so are the palms and rocks (1.8 s).
3. The leaves of an island kept as the paintings are.
4. The line on the dark screen counting only what one waits for.
5. The ship's shapes and the lane to the city begun when somebody first needs them.

## Measured with

```
dotnet run --project tools/click-to-beach -c Release -- <an empty folder>     # a first start; the same again is a second one
dotnet run --project tools/click-to-beach -c Release -- <folder> 1 only "the cay"
```

"Before" is an earlier form of the same program on `012bfcd82`. One run each, but for the wake-up island, three; all before the last merge. The sun took 37 s, 49 s and 52 s on four cores in three runs, so a tenth or two either way means nothing here.
