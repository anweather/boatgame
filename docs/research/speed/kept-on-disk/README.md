# What an island keeps on the disk (brief 572)

An island one comes back to is read from a file and not made again. The same island comes out, to the last bit. **No Unity was here:** the numbers are .NET on a cloud machine with four cores, and nobody has seen this in the game.

## In short

| Coming back, seconds until every step is made | before | now | files, MB before | now |
|---|---|---|---|---|
| a small pine island (282 m) | 1.42 | **0.80** | 4.9 | 5.5 |
| the moor (425 m) | 0.64 | **0.37** | 4.1 | 5.9 |
| a pine island (556 m) | 1.44 | **0.43** | 5.6 | 9.5 |
| the organ island (785 m), 7 MB of it its neighbours' | 2.13 | **0.71** | 21.2 | 27.3 |
| the great downs (994 m) | 2.20 | **0.89** | 3.4 | 12.2 |
| home, the program cold | 5.9 | **4.4** | 11.4 | 11.4 |

- **The moor's beach was slow because of its grass, not its flowers.** The grass now takes half the sums for the same picture, and the land 300,000 triangles a frame where it took 1,650,000. Whether that reaches 120 frames only the PC can say.
- **The first two islands** go out with the build: 4.3 MB more to download, and each stands in 0.15 s where it took 1 s.
- **A hundred islands: about 510 MB.** The limit is 512 MB; the one longest not visited goes first.
- A first visit is as long as before, but for the surf's shore (below).

## 1. What is kept

Each island has one file, its parts packed and checked each by itself, read by as many cores as there are (`LandKept`).

| Part | Made, s of one core | MB an island |
|---|---|---|
| the ground's tiles | 0.1 to 0.7 | 0.86 |
| its points and layers | 0.1 to 0.6 | 0.22 |
| the broken rock, and its foot (the foot is new) | rock 1 to 5, foot 0.04 to 0.2 | 1.36 |
| trees and plants, already set on the rock (a small island's in a file beside it, as before) | 0.2 to 0.6 | 1.4 |
| **the surf's shore** | 0.1 to 0.5 | 0.67 |
| **the ground's squares with fewer triangles from far off** | 1 to 2 | 0.14 |
| the footpath | 0.02 to 0.2 | nothing |

The last two dear ones stand in no table of the last round: the shore is made in the half only Unity compiles, the squares while the island is being raised. The table above counts the shore (before: one after the other; now: beside the rest). The squares come on top, 0.3 s before and 0.1 to 0.15 now.
The shore's own sums are also shared out over the cores: on a first visit it takes 0.15 to 0.2 s where it took 0.35 to 0.5.

**Heights are not in 16 bits.** Rounded to 16 bits they would not be the same to the bit. They are told by how they differ from their neighbours, bit for bit, and take 2 to 8 bits a point.

**When a file is not used:** another build, another switch or another world has another name. A part cut short or changed is made again, and the others are still read. Files are written beside and then put in place.

**Not kept,** because it saves little for its size: the fine ground round homes and brooks (up to 4.5 MB for 0.15 s), the paths' stones (62 MB unpacked on the small pine island), rocks, homes, rivers and brooks.

### On the disk

24 islands, every third by nearness to home: 5.1 MB each, half of them under 3, the largest 15.6. The shapes' own files (0.4 MB each) had no limit; they now have one of 160 MB, there the one made longest ago first.

Writing costs a worker 0.7 s on the small pine island and 2.5 s on the organ island, the near rock included, once the island stands.

## 2. With the game

`island-files.mjs` already put home's files in a build. It now also has the game make the two islands nearest home (two small jungle isles, 6 km off) with `-keep-first-islands 2`, and waits for them. **That run was not tried here:** it needs a build. The making itself is held by a test, which finds nothing left for the player to work out.

## 3. Handed over on the game's own thread

Counted, not timed: by the 0.35 ms a megabyte that `HandedOver` keeps from the PC.

| | points across | pieces | MB | frames at 2 ms | pieces over 2 ms, before | now | the largest, ms, before | now |
|---|---|---|---|---|---|---|---|---|
| small pines | 325 | 248 | 139 | 23 | 10 | **0** | 4.6 | 1.4 |
| pines | 793 | 528 | 220 | 34 | 4 | **2** | 5.3 | 3.4 |
| organ | 857 | 965 | 261 | 41 | 3 | **2** | 4.2 | 3.9 |
| great downs | 917 | 522 | 312 | 50 | 6 | **2** | 7.0 | 4.5 |
| small jungle | 297 | 112 | 57 | 10 | 2 | **0** | 3.4 | 1.0 |

- **Cut:** the fine ground, a small island's ground, the rocks seen from farther off, the paths' stones (twelve went over at once), the rocks (eight at once). The rocks' corners are packed on a worker. What one stands on is given its places alone, a sixth of the bytes.
- **Not cut:** the sea bed's two pictures. Unity sends a picture whole.
- Small pieces were not joined: a frame takes as many as fit already.

At 120 frames a second that is 0.1 to 0.4 s an island, so by this count the raising is not the longest link.

## 4. The moor's beach

![the moor's beach before and now](moor.jpg)

World 1's moor, 538247296, from its beach looking in, the lower part of 2560 x 1440. 241 of 3.7 million dots differ, all from the far ground's squares.

| At that beach | the moor before | the moor now | a pine beach (537591856) |
|---|---|---|---|
| sums for grass, a dot of the picture | 4,800 | **2,500** | 0: none grows near |
| the ground's own, a dot of the picture | 1,370 | 1,370 | not counted |
| the land's triangles with its shadows, thousands | 1,650 | **300** | 1,090 |
| the plants', thousands | 540 | 540 | 760 |
| draws | 223 | 241 | 697 |

- The heather is 34,000 triangles and about 300 sums a dot: not the dear kind.
- **The grass** lies in eight layers, and each dot of each layer worked out a dozen noises before asking whether a blade reaches that high. Now it asks first. Grass alone: not one dot differs at four places on the moor, one dot by 4 of 255 on the downs. Every island with grass gains.
- **The ground** of this moor, though over 400 m, was still one piece, drawn whole into each of the sun's four shadow squares. It is now in squares, as larger ones were.

## What is not right

1. **Nothing here ran in Unity.** It all compiles, the grass by the older compiler too. The cut handing over is the part to watch: an island half handed over must not show.
2. **The moor's frames are reckoned.** If it is still under 120, the grass is still the dearest thing there.
3. Small islands (under 400 m) still draw their ground as one piece.
4. Home still takes 4.4 s in a cold program.
5. The great downs take 12 MB where they took 3.
6. **`perf/memory-at-start` meets this branch in three files.** `RocksStep`: take mine, it is theirs in slices. `BrokenCliffs`: take theirs, and have `RockFeet` tell and take their `heaps`. `MadeIslands`: take theirs, ending in my `Put`. `GroundTilesKept` should then share its sea tiles as theirs does.

## What comes next

1. The PC's numbers (below).
2. The ground before the plants, as the last round proposed.
3. The paths' stones on small islands laid only near the eye, as on big ones: 62 of the small pine island's 139 MB.
4. Small islands' ground in squares, if the PC says their beaches weigh.

## For the PC

Build this branch and `04de52bf6`. For each, the first line twice, the second time with its files there:

```
node tools/measure/land/home-try.mjs docs/research/speed/kept-on-disk/pc-isles.isle.txt <folder> --minutes 18 -- -land-first -life-first -river-to-follow -gravel-streams -old-land
node tools/make/island-files.mjs --build <folder> --islands
```

- `ISLE <name> stands near after <s>` of the **second** run is what this brief is about. Delete `IslandCache` beside the game before the first.
- The worst frame while an island is raised: it should be shorter.
- The moor's beach at 2560 x 1440, the same view that gave 72.
- The second line should end with `none again on the last start`.

## Measured with

```
LAID=...   # the folder "dotnet build -c Release tools/ashore-bench/Laid" says it wrote to
D="dotnet $LAID/ashorelaid.dll"; S="-all-new -land-first -life-first -river-to-follow -gravel-streams -old-land"
$D stand-again 1 537460770,537591856 --steps $S     # made, then read back twice
$D stand-print 1 537460770,537591856 --kept $S      # its lines are those without --kept
$D stand-disk 1 24 --every 3 $S                     # what islands weigh
$D stand-raise 1 537460770,537591856 --pieces $S    # what is handed over; --was as before
$D isle-where 1 538247296 "120.3:2.3:371.5>-8.4:68.0:127.6" -all-new -land-first -life-first -river-to-follow -gravel-streams
BENCH_COUNT_THROWN=1 BENCH_GRASS_LAYERS=8 node tools/ashore-bench/bench.mjs draw 1 538247296 out --plants --cliffs --underfoot --trodden --gravel-streams --size 1280x720 --count grassfoot --eyes "120.3:371.5:2.3>-8.4:127.6:68.0"
```

`stand-print` was held together over seven islands and the moor, the near rock, the low plants, the shore and the squares among it. Two islands with homes differ in one line, `laid`: a recipe that is one thing when made is two when read. The numbers in it are the same, and it was so before this brief.

## Tests

None failed: the land's plan 808, the islands 1,535, the sea 291, the land 257, the world 105, the legend 55, the starts 5, and the 192 of the island maker's in the classes this touches. Not run: the tests marked long, the rest of the island maker's, and the sailing, voyage, save, free and patches suites.
The islands' suite did not end in 25 minutes here beside the others, so it was run a class at a time.
