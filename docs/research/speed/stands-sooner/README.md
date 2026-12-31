# An island that stands sooner (brief 561)

What a player waits for between coming near an island and it standing there. **No Unity was here**: every number is .NET on a cloud machine with four cores, three of them the low work's, and the raising on the game's own thread was not timed at all. The same islands come out, to the last bit. Nobody has seen this in the game.

## In short

| Come before it at once, neighbours and all | before | now |
|---|---|---|
| a pine island among five others | 9.1 | **5.7** |
| the great cliffs of the organ island | 25.1 | **17.4** |
| the great downs | 8.6 | **6.9** |
| the chalk city, its first time | 18.2 | **15.7** |
| the chalk city, once it is in its file | | about 7.5 (reckoned: 8 to 9 s less settling) |

Seconds until every step is made. A first run and a second differ by up to a tenth.

**Kept in memory after leaving four islands:** 209 MB, now 57 MB and no more with each island.

**The moor's beach at 72 frames** is a second piece of work, at the foot of this page: it is the grass by one's feet, not the heather, and its dots now ask a third less work. What that gives in frames only the PC can say; I do not expect it to reach 120 by itself.

## Who waited for whom

One worker made every island, one job at a time, and could not put a job down. What it had made then asked the same few threads for its ground, its cliffs and its plants, first come first served. So an island at hand waited three times over:

1. **Behind the job in hand.** A great city is settled in 9 s, an island whose trail looks out on its neighbours' homes took 9 to 10 s: all that time nothing else is begun, however near. On the way to the pines the worker sat 9.8 s in one such job on a palm island.
2. **Behind its own neighbours.** Settling five neighbours, one after another, on one core, to know whether a lamp of theirs shows from a seat: 8.8 of the organ island's 10.4 s.
3. **Behind those raised beside it.** The pines at 147 m were begun first and done last: 7.3 s of making where alone it takes 3. One 722 m off, begun later, stood 5.5 s before.

**Why 78 s:** I could not see that run. What fits is all three in a row on the PC's slower runtime: a job of a city or of a trail in hand, the pines' own steps, and several islands begun at once with every thread in others' hands. The line in the log now names each stage (below), so the next one can be read off.

The longest chain, for the pine island of 556 m alone, in seconds (it is a chain: each waits for the one before):

shape and sites 0.4 -> the ground's tiles 0.1 -> what grows 0.1 -> the ground and where its rock breaks 1.4 -> the rock's pieces 1.0 (now beside the next) -> rocks 0.1 -> plants 0.5 -> **raised on the game's own thread, 2 ms a frame** (not timed here) -> cooked to stand on -> solid.

## What was done

**Order**
- The nearest shore first; what lies ahead counts half as far and what lies astern half as far again; the island one stands on before all (`WhoComesFirst`). The worker and the raising ask the same rule.
- A second worker takes what is within 3.2 km while the first is in a long job.
- What is near runs before all other work, with everything it asks for in turn.
- On a machine with fewer than six such threads, farther islands wait until the nearer one is made; with more, two are made at once.
- The worker rested half a second at a time *on* one of those threads, all game long. It no longer does.
- An island flown past is not made to its end.
- The meshes one stands on are cooked as each step is raised, not after the last.
- With nothing else to do, the nearest city that has no file yet is settled into one. This one only on machines with six such threads or more.

**The dear steps, the same to the bit**
- On every core: the ground's tiles, the look for landings, the neighbours' homes.
- The half metre cubes a stone or a ledge plant rests on were worked out anew for each; now once. It was a quarter of all that was asked of the rock.
- What the first step settled is handed to the next, where it was settled twice.
- A lock asked at every height of a worn island is gone.
- The cliffs' pieces are made beside the steps that do not read them.

| Each step alone, second run, s | pines 282 m | pines 556 m | organ 785 m | downs 994 m |
|---|---|---|---|---|
| shape and sites | 0.30 -> 0.19 | 1.49 -> 0.44 | 0.56 -> 0.35 | 0.47 -> 0.27 |
| the ground's tiles | 0.10 -> 0.03 | 0.59 -> 0.13 | 0.67 -> 0.18 | 0.57 -> 0.15 |
| what grows | 0.03 -> 0.03 | 0.14 -> 0.08 | 0.21 -> 0.21 | 0.26 -> 0.26 |
| homes | 0.12 -> 0.12 | - | - | 0.20 -> 0.11 |
| rivers and brooks | - | 0.07 -> 0.05 | 0.03 -> 0.03 | 0.15 -> 0.10 |
| the trail and its view | 0.02 -> 0.02 | 0.05 -> 0.04 | 8.80 -> 3.08 | 1.15 -> 0.48 |
| ground, and where rock breaks | 0.71 -> 0.71 | 1.71 -> 1.44 | 4.06 -> 3.39 | 1.70 -> 1.46 |
| the broken rock's pieces | 0.82 -> 0.41 | 1.51 -> 0.98 | 3.63 -> 2.47 | 0.25 -> 0.14 |
| rocks | 0.09 -> 0.12 | 0.08 -> 0.07 | 0.10 -> 0.07 | 0.19 -> 0.10 |
| the island's own plants | 1.08 -> 1.10 | 0.33 -> 0.23 | 0.15 -> 0.09 | 0.36 -> 0.20 |
| other plants | 0.05 -> 0.05 | 0.30 -> 0.22 | 0.53 -> 0.40 | 0.39 -> 0.31 |
| **all, one after another** | 3.95 -> 3.44 | 7.03 -> 4.15 | 19.29 -> 10.73 | 6.51 -> 4.22 |

On one core, all of it, second run: the pines of 282 m 13.2 -> 8.4, those of 556 m 16.0 -> 13.1. So the gain is part less work and part more cores; a machine with more of them gains more from the second.

The chalk city alone 11.6 -> 9.8, of it 4.3 settling (8.8 the first time). The small jungle by home 2.52 -> 1.61, the downs of 254 m 1.92 -> 1.47. Each island was made twice in one program; the first run, with the code still cold, is up to twice as long. The rows before "ground" are the worker's.

## What is kept, and what is made again

| | Kept | Read back | Made again each time |
|---|---|---|---|
| an island's shape, sites and city (`IslandsKept`) | in a file a build and world | chalk 9.2 s -> 0.2, hulks 2.4 -> 0.06, organ 0.8 -> 0.01; the three 10 MB | |
| the broken rock, the planting (`WorkKept`) | in a file, once the island stands | not timed here | |
| the ground's tiles, what grows, rivers, brooks, trails, the ground's points, rocks | no | | yes, 1 to 4 s here |

The second group could be kept the same way. I left it: it is a new file format for each, and the ground alone is 20 bytes a point.

## Memory

The 18 GB were not seen here. What was found and mended:
- **A brook, a gorge or a pool tells the ear where it is heard the moment it is made, and was only forgotten when a *raised* island was dropped.** One flown past before it was raised held its whole ground and rock for good.
- Each worker thread held on to the rock of the last island it had asked.

While an island is made, 160 to 280 MB are held here, most of it let go at the end; Unity's runtime does not give such memory back to the machine. Meshes and pictures on the card are Unity's and were not looked at: if the PC still climbs, look there first. The new half metre cubes are let go as the rock is done, the settled island as soon as it is whole.

## The moor's beach

The PC's island and as near as can be its eye (`538247296`, two metres in from the landing), beside the pine beach (`537460770`), counted at 1920 x 1080:

| | moor | pines |
|---|---|---|
| triangles handed over for the picture | 561k | 716k |
| and for the sun's shade | 1,101k | 1,061k |
| draws, all | 245 | 304 |
| **dots the grass by one's feet covers, its eight layers together** | **6.8 million** | 0.8 million |
| dots of heather, leaf over leaf | 1.8 million | 0.2 million |
| dots of trees | - | 3.6 million |

So it is neither triangles nor draws, and **not the heather**: a dot of heather asks at most 900 sums, a dot of grass asked 13,500 over its eight layers. On the pine beach one stands on sand and stones, where no such grass grows; at the moor it fills the lower half of the picture.

**What was dear:** every layer worked out all its noise, and for each blade near a worn path read the path's map and its ragged edge, before it asked whether a blade could be there at all.

**What was changed** (`Grass.shader`, and one line each of `PathKit.hlsl` and `Underfoot.hlsl`): the same questions, the cheap ones first.
- The height of the tuft is asked before all else: the upper layers are mostly empty and leave at once.
- A blade that cannot reach the dot is left out before its path is read.
- The noise of kept ground, burnt ground, trodden ground and the floor under trees is worked out only where it can alter something.

| Over the grass, a dot, eight layers together | before | now |
|---|---|---|
| sums | 13,545 | **8,723** |
| reads of a picture | 30 | 26 |
| the dearest dot of each 8 by 8 (nearer to how a card works) | 22,361 | 14,519 |

It is counted with no blade hiding a lower layer, so the true work is less, before and after. It counts work, not time.

**The same picture:** 24 views before and after, on the moor, the pines, the jungle and at home, with and without the ground underfoot, and with gravel streams: 20 the same to the last dot, four with 7 to 9 stray dots of 921,600 at blades' edges (rounding; they stay when no blade is left out early). A first try painted black patches at the landing; the pictures caught it, and `GrassLeavesEarlyTests` holds it now.

**If it is not enough:** what is left is mostly the three lowest layers, up to about 2,000 sums each. Much less than that means fewer layers or a shorter reach, which is seen, so it was not done.

```
node tools/measure/land/home-try.mjs docs/research/speed/stands-sooner/pc-moor.isle.txt <folder>
node tools/measure/land/home-try.mjs docs/research/speed/stands-sooner/pc-moor.isle.txt <folder> -- -no-grass
```

`FPS moor-beach` and `FPS pines-beach`, on this branch and on `04de52bf6`, which has all but this. The second line proves or refutes the cause: without the grass the moor should run about as the pines do.

Counted by `ashorelaid.dll where-beach 1 538247296,537460770 -all-new` and `bench.mjs draw 1 538247296 <folder> --eyes "120.6:371.35:1.7>-8.44:7.56:63" --plants --underfoot --size 1280x720 --hour 12 --count grassfoot` (`tools/ashore-bench/README.md`). Unity's older compiler has taken `Grass.shader` whole and the fullest form of `Land.shader`, which reads the same path file.

## The branch itself

Joined as the brief asks: `stack/life-and-gravel` with `feature/1756-one-kind-of-stream` and `feature/1770-old-land`. Two things to know:
- `life-and-gravel` had left the settled dirt (`-dirt-stays`) out. The rivers are painted with its code, so it is back, off as before. With it and `-life-first` both on, the city's life follows the tables of `life-and-gravel`; the list of chosen islands was written again for that pair of switches alone.
- Mended on the way, all from the river branch: seven files that no longer ran in the browser, an over-long shader line, a red test about slopes taken from the eye.

Run and green: all of `Tests.World`, `Tests.Land`, `Tests.Landplan` and `Tests.Freshcity` but the long ones, 461 of `Tests.Integration.Islands` and 85 of `Tests.Islandmaker` that touch islands. **Not run:** the long ones, the rest of those two, and the other projects, which only compile. All of Unity's code compiles, and the two shaders touched, not by the older compiler.

## What is not right

1. **An island still appears all at once.** Ground, shore and the trees near by do not stand before the rest. The far shape stands in until then, and one cannot walk on it. See below.
2. The raising on the game's own thread is untouched and untimed: 2 ms a frame, 12 hundredths of a second in each second. It may well be the longest link on the PC.
3. The organ island is still slow: 6 of its seconds are broken rock on every core.
4. A first visit to a city met within minutes of the start is hardly sooner.
5. With few threads far islands come later than before while a near one is made.
6. The second worker, the jobs ahead and the early cooking were compiled for Unity and never run in it.

## What comes next

1. **The ground before the plants.** `GroundStep` to `PathStonesStep` could be raised while the plants are still made. It is not done because `owner` set on an island is read elsewhere as "all of it is made" (animals, dinosaurs, the surf, #1800), and I could not run Unity to see what breaks. Wanted: a mark of its own for "raising", those four places asking for `making` instead, and `GroundLookStep` and all after it waiting for the rest, since the plants' step gives it the shade and reads the layers it lets go.
2. Let the raising take more than 2 ms a frame while one stands on an island that is not solid, as was done for cities (`LayingPace`).
3. Keep the ground's tiles and points in a file, if the PC says they weigh.

## For the PC

Build this branch and `7b98f8ba4`, whose build is given this branch's try file (the same three branches joined, without this work). For each, the first line twice (the second time the files are there), then the others:

```
node tools/measure/land/home-try.mjs docs/research/speed/stands-sooner/pc-isles.isle.txt <folder> --minutes 15 -- -no-island-cache -land-first -life-first -river-to-follow -gravel-streams -old-land
node tools/measure/land/home-try.mjs docs/research/speed/stands-sooner/pc-isles.isle.txt <folder> --minutes 15 -- -land-first -life-first -river-to-follow -gravel-streams -old-land
node tools/measure/bench.mjs 2560 1440 "-made-islands -land-first -life-first -river-to-follow -gravel-streams -old-land" -bench-sail "pines@22580,9742;downs@17026,18448;cliffs@29658,17732;organ@30058,23543;chalk@-11471,18858" -bench-sail-past -bench-weigh
```

- `ISLE <name> stands near after <s>` in the first two: **the number this brief is about.**
- `ISLAND RAISED ... made in <s> ( each step ), raised and solid <s> after` in the log: how much of it is the game's own thread.
- The `#` lines of the third: the heap before and after each island, and what is still held. Watch the process in the task manager too; the heap is not the card's memory.
- The worst frame in the first two: it must not be longer than before.

The rest of what is new is on in a build without a word. `-no-island-cache` leaves the settled islands out of their files, not the broken rock and the planting (`WorkKept`): for a true first time delete the `IslandCache` folder beside the game before each first run.

## Measured with

```
dotnet build tools/ashore-bench/Laid/Laid.csproj -c Release
LAID=...   # the folder "dotnet build -c Release tools/ashore-bench/Laid" says it wrote to
D="dotnet $LAID/ashorelaid.dll"; S="-all-new -land-first -life-first -river-to-follow -gravel-streams -old-land"
$D stand-steps 1 537460770,537591856,537591872,537329712 $S     # each step, twice; `taskset -c 0` before it for one core
$D stand-play 1 537591872 come $S                               # the wait in play's own order, and what stood before it
$D stand-print 1 537591872 --played $S                          # a sum over all of it: the same lines from two builds are the same island
$D stand-kept 1 536674352,537853872 $S                          # made against read back
$D stand-held 1 536936480,537460770,537591856,537591872 $S      # what stays in memory
```

The sums were held together over eight islands, 185 of them, before and after, made on one thread's order and by the worker that runs in play. Tests: `StandsSoonerTests` (the same island, let go meanwhile, the landings, the city settled ahead, nothing held after), `WhoComesFirstTests` (the order), `LowWorkTests`, `BrokenCliffsTests` (the cubes).
