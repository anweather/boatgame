# The first three minutes (brief 696)

The game runs at 120 to 220 pictures a second on the user's PC, but in the first two or three minutes at 56 to 81, with stops of up to 0.7 s and once 3 s. This is what runs then, and what was done about it.

**No Unity was here: nobody has walked this and no picture was timed.** What is worked out was timed under .NET on a cloud machine with four cores; the game's own runtime is slower and the PC has more cores. What Unity and the card do is read from the code, and only the PC can time it.

## In short

1. **The likeliest reason for 56 to 81: some twenty pieces of work each had 1 to 5 ms a picture of their own**, beside the one budget of 2 ms they should have shared. In these minutes most of them work at once. Now all share the 2 ms, and a picture that is long already gets less.
2. **The other threads left the picture no cores.** On 8 cores six worked beside the game, and some seventy more places used every core at the game's own priority. Now four work beside it once one plays, and those places are among them.
3. **What is thrown away in those minutes:** 3.2 GB at a usual start where it was 3.9, and 13.0 GB where it was 23.9 at the first start of a new build. The files that come out are the same to the byte, and it takes no longer.
4. **The stops of 0.7 and 3 s I cannot explain for certain.** The likeliest is the driver compiling shaders at first sight, which nobody has recorded on this PC (`unity/docs/first-met.md`); next a full sweep of the collector. **Neither is mended for sure.** The log now says of each stop what it was.
5. **The price:** everything stands somewhat later. In a made-up start all is there after 5.3 s where it took 3.4, and no picture is over 8.6 ms where they took 16.2.

## 1. What still runs after the first picture

"Work" is seconds of one core at a second start under .NET, "asked" the memory asked for on the way, before and now. "In front" is what is then handed over on the game's own thread, a slice a picture.

**At home, in the order it is begun:**

| When | What | Work | Asked, MB: before | now | In front |
|---|---|---|---|---|---|
| until one can move | the wake-up island | 1.0 | 52 | 52 | as much as fits while it is dark |
| at once | home: ground, palms, rocks, plants | 10 to 11 | 1,096 | 940 | in steps under 2 ms, from then on |
|  | home from afar | 0.1 | 65 | 39 | one mesh |
|  | the village's shapes | 2 | 289 | 274 | while it is dark |
|  | the light in home's rooms, how low the eaves hang | 0.6 | 22 | 23 | small |
| once the village is laid | its shade in squares | 2 | 758 | 479 | meshes read, then joined, in turns |
|  | what its fire meets, and the sun | 0.6 to 1 | 221 | 101 | in turns |
|  | its squares in the picture, its solid faces | 0.3 | 83 | 83 | in turns |
| beside it | the people: files, day, moves, bodies | 0.6 | 161 | 130 | a build a turn |
|  | the animals | 2 to 3 | 140 | 140 | one a picture |
|  | the ship's shapes and sails | 1.2 | 113 | 113 | in turns |
|  | sounds made from numbers | 1.6 | 26 | 23 | small |
| once home stands | its rock from near | 0.2 | 106 | 95 | in turns of 1.2 ms |
| later | home's lane, the board's sea, known shores, the crew's wall | 4 | 165 | 167 | a mesh a picture |
| only if it comes | the great storm over home | 3 to 4 | 334 | 334 |  |

Not in the table, for only Unity can tell: textures sent to the card, shadows drawn anew, shaders compiled at first sight, recorded sounds read.

**At the other starts**, on top of home's, which is made there too. Seconds are of the clock with other work beside it, so read them as a ceiling:

| Place | What | Seconds | Asked, MB | Kept, MB |
|---|---|---|---|---|
| Valley | the island, 649 across | 42 | 1,454 | 177 |
| Great fall | its sea laid out, its island planned | 14 | 84 | 7 |
| | the island, 377 across | 35 | 812 | 163 |
| Castle town | the sea and its island planned | 36 | 991 | 339 |
| | the island, 817 across | 27 | 1,290 | 115 |
| | the town's 1.5 million faces laid | 7 | 1,041 | 248 |
| | cut in 325 squares | 2 | 656 | 63 |
| | 13 builds' moves, first start | 4 | 983, now about 80 | 43 |

In the valley and at the great fall the island is made and raised **after** the ship is put there, so all of it falls in these minutes. That fits the 56 to 77 read at the river's mouth.

## 2. The game's own thread

| Who had a budget of his own | ms a picture, before |
|---|---|
| each raised island's later steps, every island at once | 1 to 4 each |
| each island's colliders, every island at once | one step each |
| plants' shapes, in rivers, brooks and on islands | 4 |
| castle town, its rooms | 2, and 1.5 |
| castle island | 2.5 |
| the towns: on the peak, in the caps, in the cave, under the sea, the way up | 2.5 to 5 |
| a great city: its pieces, its colliders, its copies let go | 2, 0.5, 1 |
| river, cliffs near by, plants near by, stones of the paths | 1.2, 2, 1, one piece |
| the village's shade, its new day, the reef | 1.5, one step, as much as came |

- **All of them ask `FrameShare` now.** Of several islands the nearest goes first. Whoever has waited three pictures is owed the next.
- **The budget knows the picture** (`PictureRoom`): it is told when each picture starts and how long the last ones worked. It gives 2 ms at most, less when the picture is long, and nothing but what is owed when no room is left. A slow machine is measured by its own usual picture, so everything still comes.
- **Counted on made-up streams** (`PictureRoomTests`): the longest picture 8.6 ms where it was 16.2; to a picture that is long already 1.0 ms is added where it would be 2.9.
- **A step is not cut in two.** One that takes 3 ms still takes 3 ms. The islands' steps are held under 2 ms by their bytes, by older tests.
- **Not under it:** the valley's fire and wet ground (3 to 4 ms while it steps; that is play, not bringing in), and shaders made ready (3 ms, only where a recording is).

## 3. The other threads

| Cores | Beside the game before | now, once one plays |
|---|---|---|
| 4 | 3 | 3 |
| 8 | 6, and up to 8 more at the game's own priority | **4** |
| 16 | 14, and up to 16 more | 12 |

- While the screen is dark all of them work, as before, so one waits no longer to be let in.
- All run below the game's priority, as before. What stays at its own: the weather's plans, the wake, the sky's tables, and short looks that are wanted at once.
- **For the PC:** `-low-threads 6` gives the old number, to tell this piece from the others.

## 4. Order

- Islands are made and raised nearest first, as before; now their later steps and colliders are too.
- The castle town hangs what is in view first and what is more than 40 m behind one last. The great cities did so already; islands do not.
- Between different things (an island, the castle, the people) the turn goes round. **There is no one list yet that puts what is in view before what is behind.**
- Nothing is shown half made that was not before: each part is shown by the same rule as it was. Nobody has looked.

## 5. The collector

The ten largest at a second start, MB, all plain code:

| What | Before | Now |
|---|---|---|
| leaves of the village's plants, face by face | 244 | 192 |
| what the village's fire meets | 206 | 92 |
| files of kept rock unpacked | 189 | 102 |
| the shade in squares: its sheets | 146 | 110 |
| a whole list for every loose part of the village | 118 | **7** |
| the shade in squares: put together | 110 | 63 |
| the animals' ways | 67 | 67 |
| a boat's painting, where its file is missing | 64 | 64 |
| rocks welded | 60 | **6** |
| home's ground in squares | 49 | 54 |

At the very first start of a build, GB: what the sun meets first **10.4, now 1.9**; home's rock from near 4.7, now 3.8; the near village 2.4, not touched; home itself 1.5.

- Unity's sweep is spread over pictures, 1 ms each (`-gc-slice`). When more is asked for than it keeps up with, it may have to stop the game to finish. I take that for the second likeliest reason for the stops; I have not seen it.

## 6. For the PC

The old build says nothing of its minutes, so it gets four small changes to its log and nothing else:

```
git worktree add ../before origin/stack/play-full-speed-6
git -C ../before apply <this clone>/docs/research/speed/the-first-three-minutes/minutes-for-the-build-before.patch
```

Build both. Then, some 55 minutes, nobody at the keyboard, the window in front:

```
node tools/measure/play/first-minutes.mjs <the build before> <the build of this branch>
```

It opens home, the castle town, the valley and the great fall in each, and prints **one line a minute for the first five**: pictures a second, the middle and the slowest hundredth, the longest, the stops, what was brought in, memory asked for, sweeps, cores at work. Below it are the five longest stops of each with what the game says of them. Try it with `--places valley --minutes 3` first.

**One number cannot be compared:** "brought in" counts only what asks the shared budget, so in the old build it leaves out all that had a budget of its own. Judge by the pictures a second and the slowest hundredth.

Then, on this branch's build alone, to learn which piece did it:

| Add after `--` | Asks |
|---|---|
| `-low-threads 6` | is it the threads? |
| `-gc-slice 3` | is it the collector? Fewer long stops would say so |

**How to read a stop:** a `STOP` line naming new shaders means the driver; then record the forms (three hours, `tools/measure/play/forms-tour.mjs`). One with nothing of ours by name, in a minute with many sweeps, means the collector. One naming a part of ours is that part's.

I tried the command's reading on made-up logs only; it has never started a game.

## What is right, what is not, what comes next

**Right:**

- **The islands are the same.** The homes and the great cities of worlds 1 to 20 have the same print, all 40, in the code before and in this; the 20 near isles have the prints that are kept.
- All 88 assemblies compile for the Editor, Windows and the Mac; the lint ends "no errors"; the patch for the old build applies and compiles.
- Some 4,700 tests pass, of the modules whose plain code changed, but for those named next. Those of the land, the castle, the looks, the legends and the animals ran after the first of the three pieces; what came later was tested where it was changed. Not run: the rest of the long island tests, and those of the sea, the sky, the sound and the boats, where only the thread a piece of work runs on changed.

**Red before this work, and still:** the kept prints of 19 homes and 20 cities (the sixth build moved them, or its merge did; somebody must take them anew, on purpose), and `PavingTests.TheLibrarysNoiseIsTheBrokenRocksOwn`. `PlantsComeTests` wants under 2 ms and takes 2.1 to 2.3 on this machine, in the old code too.

**Not right:**

1. Nothing of it was seen or timed in Unity.
2. The stops of 0.7 and 3 s are not explained for certain.
3. All comes later than it did, by how much on the PC nobody knows. If the castle or the valley now comes too slowly, raise `BudgetMs` in `FrameShare` before anything else.
4. Between unlike things, what is in view does not go before what is behind one.
5. A second start still asks for some 3 GB.

**Next:** the PC's lines. Then the shaders' recording if they say so. Then an order by what is in view, and the shade in squares kept on the disk, the largest thing still worked out at every start.
