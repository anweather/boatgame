# The whole game in half the memory (brief 567)

**No Unity was here.** What is said of plain memory was measured by running the game's own code; what is said of meshes was counted; what is said of the 17 GB as a whole is an argument, and the PC can settle it in two minutes.

## In short

1. **The islands do not explain the 17 GB.** All that a start makes and keeps in plain memory is about half a gigabyte, and it did not grow: home held 423 MB on 25 December, 424 on develop today, 424 in the play build with every switch of "The whole game" on.
2. **What I can add up is 2 to 4 GB. Some 13 GB I cannot explain from the code.** The likeliest is not the game's at all: on 16 December this same PC showed 12.2 GB, of which **10 GB were the graphics driver's own cache files** (`docs/research/experiments/1277-build-memory/`). After they were cleared the game stood at 1.4 GB at home and 3.2 at a city. That cache fills again with every build. A friend's PC has none of it. **This is not proved for tonight's 17 GB.**
3. **Made lighter, the same to the bit:** home 424 MB to 304 while it is made, the vastest island 178 to 158 (#1763, limit 200), and what each worker thread kept for good, 10 MB a thread, is given back.
4. A test fails when a start grows again.

**So whether the game is under 8 GB on a friend's PC is still open.** The first line of "For the PC" answers it.

## Who holds it

Home, the largest thing in a start. Before and now, MB of plain memory while it is made; then what stays once Unity has it.

| What | Before | Now | Once it stands | The line that keeps it |
|---|---|---|---|---|
| its rocks, cut in squares at every distance | 121 | 15 | 0 | `Land/Raising/RocksStepMade.cs` `cut` |
| its rocks, whole | 40 | 40 | 0.4 | `RocksStepMade.cs` `rocks` |
| its ground: corners, triangles, squares, solid tiles | 91 | 91 | 8 | `GroundStepMade.cs`, `RaisedIslandMade.cs` |
| its broken rock | 61 | 45 | **45** | `BrokenCliffsStep.Made.rock`, and home's plan (`IslandPlan.Break`) |
| its paths' stones, plants, fall, hills and the rest | 111 | 109 | about 25 | each step's `Made` |
| **home** | **424** | **304** | **about 80** | |
| the island one wakes on | 10 | 10 | not read | |
| the home village's shapes | 38 | 38 | let go when drawn | `HomeVillageShapes` |
| the great storm over home, only once it has begun | 49 | 49 | 49 | `HomeStormInPlay.Storm` |
| the seas, 84 islands far off | 6 | 6 | 6 | `MadeIslands` |
| 25 far shapes | 0 | 0 | 0 | |

"The rest" is what is left of the sum; "once it stands" is read from the code that lets go, not measured in Unity.

**Other islands:** none near home is made whole at a start; five stand coarse, 16 as shapes from afar. A made island holds 80 to 210 MB while it is made.

**Meshes**, by the shapes the game makes:

| | On the card | A second copy in memory |
|---|---|---|
| home's rocks | 156 MB | let go for the near ones; the joined far ones are rewritten and keep it |
| home's ground | 64 | kept: its parts are written again as one walks |
| home's paths' stones | 12 | the farther shapes kept it; now let go |
| what feet touch, ground and rocks | | 21 and 36; the rocks' now 8 |
| far shapes | 13 | 13; now let go |

**Not counted here, from Unity's own report of 16 December at home:** textures 390 MB, picture buffers at 2560x1440 266 MB, driver 464 MB as Unity counts it, Mono's heap 702 MB set aside with 125 in use. In the code I found no large texture or sound kept twice: the pictures are pressed and handed over, the sounds stay packed.

**The sum:** some 0.3 to 0.7 GB of plain memory with the heap round it, about 0.5 GB of home's meshes and their copies, 1.1 GB of pictures, buffers and driver, and what the village, its people and the sea add. That is 2 to 4 GB. **Not explained: about 13.**

### Two suspects I ruled out, one I could not

- **Late December's commits:** ruled out for home and all that is made with it (three versions weighed, above). Cities, people and textures were not compared.
- **The player's garbage collector never gives memory back**, so a start that throws away much could leave a huge heap. I ran home's making on Mono with the same family of collector: 490 MB kept with the island one wakes on, 656 for the whole program at that point, **740 at the most** (now 293 and 469). So no. But Unity drives its own a millisecond a frame (`Play/Collector.cs`), and that I could not run.
- **The driver:** see "In short". It fits the size, the PC, and that it is there within a minute, stays level, and grows a little with each new place. It does not fit "a city alone 3 to 7 GB" unless that was read another way.

## What was let go

| What | Saves | What it costs |
|---|---|---|
| Rocks cut a square at a time as they are raised, on every island | 105 MB of home's peak | the same cutting, done beside the raising, eight squares ahead |
| A stone the broken rock spares kept once, not in every square it touches | 18 MB of home for good | one more step at each asking; not measurable in home's 15 s |
| Heaps and the deep sea's ground kept only where they say something | 18 MB of the vastest island | nothing seen |
| The hold's scratch on one shelf, not one a thread, and given back when no island is made | 10 MB a thread: 220 to 300 MB on a PC of 24 to 32 threads | made anew with the next island |
| The birds remember 64 islands, not 400; each remembers its whole island | up to 48 MB an island | an island asked for after 64 others is laid out again |
| The last island's rock no longer held by each thread (brief 561's, joined here) | 45 MB and more | |
| Farther shapes', the fall's and the far islands' second copies | 20 to 40 MB | the handing over comes at once instead of at the first drawing |
| The rocks feet touch are corners and triangles alone | 28 MB | nothing |

Nothing is drawn differently and nothing less. Frame times were not measured: no Unity.

**After flying over four islands** 54, 55 and 56 MB stay, level from the second on.

**#1763:** the two machines may differ by their threads, for that memory grew with them. Here the test read 178 before and 158 now, where the PC and the Mac read 237 to 250. It must be read again there.

## The check

`core/Tests.Integration.Starts/StartHeldTests`: the island one wakes on under 20 MB, home under 310, and at most 75 left once home is let go. It names the eight largest. `ColonyKnownTests` holds the birds. `tools/start-weight` weighs any world, island and switches in half a minute.

## Proved

- All 60 kept digests (20 homes, 20 near isles, 20 cities) the same to the bit, before 561 was joined and after.
- After joining: the islands' raising, cliffs, draws, big islands and what 561 holds (33 tests), how a start's stones lie (8), all of `Tests.Land` (267), all of `Tests.World` and the made islands' and cliffs' of `Tests.Landplan`; before it all of `Tests.Landplan` (783).
- **Not run:** the long tests but the digests, the 20 worlds of `EveryWorldStartsTests`, the cities' own projects.
- Unity's compiler takes all 79 assemblies for the Editor, Windows and the Mac; the lint has no errors.
- **Never run in Unity:** everything in the table above that touches a mesh.

## For the PC, the first line first

1. **Is it the driver?** With the game a minute old, in PowerShell:
   `Get-Process Boat | select @{n='private GB';e={$_.PrivateMemorySize64/1GB}}, @{n='working set GB';e={$_.WorkingSet64/1GB}}` and
   `(Get-ChildItem $env:LOCALAPPDATA\NVIDIA\DXCache | measure Length -Sum).Sum/1GB`.
   **Private far under the working set, and a cache of many GB: it is the driver, and a friend will not have it.** Private near 17: it is ours, and line 2 says whose.
   To be sure, the user may clear the game's files there (it is their folder) and start once more.
2. `node tools/measure/bench.mjs 2560 1440 <out> -bench-views fair-sea -made-islands -bench-memory -bench-heap`, with the start file's switches, on a development build. Beside home's old report above: what grew.
3. The same with `-gc-slice 3`: if Mono's heap set aside is much smaller, the collector is too slow for a start.
4. Walk over home's rocks and paths, and look at the waterfall and at home from the sea. A mesh let go too soon would be missing, or one would fall through a rock.
5. `TheVastestIslandIsHeldInItsShare`, for #1763.

## What is not right

1. The 13 GB are not explained, only narrowed.
2. Nobody has seen this branch in the game.
3. The village's merged meshes, its people and the city's were not weighed. The village keeps a second copy of all it is built from, for a storm merges it anew.
4. Home's rock, 45 MB, stays for the whole game, also far from home.
5. The meshes feet stand on keep their second copy, about 30 MB at home. Unity may not need it once they are cooked. I left it: if I am wrong one falls through the ground.
6. The gravel that goes round a ship's yard with its stream is mended in the play build and not in 561's branch, so not here either.

## What comes next

1. The PC's first line. If it is the driver: a word to friends is all that is needed.
2. If it is ours: the report's largest kind.
3. A rock's corner is 72 bytes, 40 of them colours and looks as whole floats. A third would do, about 90 MB at home on the card; it changes the last bit of a colour, so it wants the user's yes.
4. The solid meshes' copies, tried in Unity by walking.
