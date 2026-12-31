# The play build, seen in Unity (30 December 2026, the PC)

**Safe to play.** All seven start files start, no error in any log, and none touches the player's own saved game. The build lies in
`unity/Builds/play-full-speed-1` of the PC's main clone. Stamp: e45761499.

Which build was seen how: the seven starts below were double-clicks on the build before the last one. The last one adds the mend of the
magenta stone (seen) and merges one changed test. On it, files 1, 2 and 3 were run by script; 4 to 7 were not started again.

## The seven starts

![Each start: 1 the small island, 2 castle town, 3 castle island (before its hour was mended), 4 the river's mouth, 5 black, 6 the cave, 7 the diving bell](pictures/starts.jpg)

| File | From the click to the world | First sight | Private / working memory after two minutes | Longest stop |
|---|---|---|---|---|
| 1 whole game | 60 to 90 s the first time, under 45 s the second | on one's back on the small island: palm, sky, a flag, home's mountain | 5.8 / 4.3 GB; second start 4.6 / 3.1 | 0.33 s |
| 2 castle town | 60 s; the town in view between 80 and 100 s | the ship's wheel, the town ahead | 5.8 / 4.3 GB | not kept |
| 3 castle island | 45 s | the ship's wheel. It began in the dark; the hour is mended, and by script it now begins at 8.4 | 4.7 / 3.4 GB | 0.74 s |
| 4 Valley Island | 45 s, whole by 80 s | the ship's wheel, the river's mouth | 5.6 / 4.2 GB | 2.8 s |
| 5 above the clouds | about 120 s, black with its name till then | the basket rising through cloud | 4.3 / 2.9 GB | 1.7 s |
| 6 in the cave | 80 s | the lamps of the city over dark water | 5.4 / 4.0 GB | 3.3 s |
| 7 under the sea | 60 s | the wooden wall of the diving bell, the pool below | 4.4 / 3.3 GB | 0.09 s |

## Frames a second, 2560x1440 (the line is 120)

| Place | Frames |
|---|---|
| Home, middle of the village, 10:30 | **55** (the graphics card 16 to 17 ms) |
| Home's hill, in the wood | 134 |
| Castle town: bay, quay | 113, 144 |
| Castle town: market by day, after dark | **78**, 103 |
| Castle town: great hall with `-dark-places` | **66** |
| Castle island: gate in the sea, village, red gates, shrine | 124, 209, 121, 128 |
| Two worn islands | not good numbers: the eye stood inside the hill |

Frames at the starts of 4 to 7 were not counted.

![Home](pictures/home-beach.jpg) ![The quay](pictures/town-quay.jpg) ![The market](pictures/town-market.jpg)
![The great hall](pictures/town-hall.jpg) ![The market after dark](pictures/town-market-night.jpg) ![The gate in the sea](pictures/isle-gate.jpg)
![The village](pictures/isle-village.jpg) ![The red gates](pictures/isle-red-gates.jpg)

## Why home's village has 55 to 62 frames: the grass (30 December, 11:00 to 11:47)

**It is the grass, and it is not new.** `play-land-first-3` has the same number, and all 18 switches of this build together cost 0.3 ms. One spot
(`s:0,30`, looking up the path), 10:00, 2560x1440, a fresh start for each row, eight seconds twice; the second reading is the steadier one, as the game is
still making things in the first.

| What was changed | Frames | The card, ms |
|---|---|---|
| nothing (three starts) | 60, 61; 60, 61; 58, 61 | 16.4, 16.2; 16.2, 16.3; 16.3, 16.2 |
| `play-land-first-3` | 57, 64 | 17.2, 15.5 |
| none of the 18 switches | 62, 63 | 16.0, 15.9 |
| without `-dark-places` | 62, 62 | 16.2, 16.2 |
| **`-no-grass`** | **103, 117** | **8.0, 6.6** |
| `-no-grass -clouds-light` | 117, 134 | 8.4, 5.9 |
| `-clouds-light` | 65, 73 | 14.6, 13.6 |
| `-detail 0` (4 layers of grass to 16 m, light clouds and more) | 110, 123 | 7.4, 6.6 |
| `-detail 1` | 58, 62 | 16.6, 16.1 |
| `-not ground-underfoot` | 63, 64 | 15.5, 15.5 |
| `-not trodden-ground` | 62, 63 | 15.9, 15.7 |
| `-not cut-leaves`, `-not home-planted`, `-no-tree-pictures`, `-shade-light`, `-no-ambient`, `-no-ground-shade`, `-no-fire-shadows` | 54 to 62 | 16.1 to 18.4: nothing won |
| a quarter of the dots (1280x720) | 104, 116 | 8.9, 6.7 |

- **The grass costs 7.7 ms of the 16.2** (13.6 to 5.9 with the light clouds in both). It is `GrassPlan.Shells` = 8 layers over each other to 24 m.
- **About 2 ms more are the clouds,** which are worked out more often below 72 frames. They come back by themselves once the grass is cheaper.
- It goes by the number of dots. That fits layers drawn over each other, each asking the whole of `Grass.shader`; the shader's `clip` calls may keep the card
  from skipping hidden ones. This last is a guess, not measured.
- Other ways from the same spot: toward the sea 131, along the shore 146, across the huts 99, straight up 188, straight down 167, from 40 m up 137.
- **`perf/four-slow-places` has not touched the grass**, so by these numbers it cannot bring this view to 120 alone. With no grass at all the view has 117.
- Halo's `tool.exe` took one processor core at 10:59 and was in none of my later looks. The game of before (`-nothing-new`) has no such spot and gave no number.

![The same spot with its grass and without](pictures/village-grass.jpg)

## Memory (for perf/memory-at-start)

**The 17 GB was the graphics driver's cache file of our own game, not the game.** `fc52a93cf3de4b4a.nvph` in NVIDIA's `DXCache` had grown to
16 GB. A working set counts a file that is mapped.

| The whole game | Working set | Private |
|---|---|---|
| with the 16 GB file, build 1, at 20 s and 70 s | 16.2, 17.4 GB | 1.6 to 3.4 GB |
| file moved away, first start, two minutes | 4.3 GB | 5.8 GB |
| second start, two minutes | 3.1 GB | 4.6 GB |

The two rows with and without the file are of two builds and other moments; the size of the fall is the file's own size. The new cache file was 268 MB
that night. A friend starts without such a file. It was not measured beside `play-land-first-3`.

What the whole game itself holds, at home (`BenchMemory`):

| Kind | MB |
|---|---|
| Meshes, 3,919 of them | 1,318, of which 587 are second copies in main memory; colliders read 1.4 of those |
| C# heap | 1,171, 859 in use |
| Render targets | 364 |
| Textures | 213 |
| Sounds | 128 |

The largest meshes are the joined rocks: five of 39 to 69 MB. In the castle town: 5,515 meshes, 1,450 MB; C# heap 2,679 MB, 2,522 in use.
**So the first things to look at are the main-memory copies of meshes nobody reads, and the C# heap in the castle town.**

## Mended here

- **Holes through old land** at the foot of its cliffs and beside its gorges, with the sea's blue in them: the rock now keeps the ground's height at the
  border of its hole (894 places over half a metre, now 3).
- **All dressed and rough stone in the castle town was bright magenta.** Its two looks had colours but were not in the list of shared looks. A test holds it.
- **The castle island began in the night.** Its start hour is 12 at home, morning there.

## Tried

- **A leading mark:** the pole picked up from the sand and planted upright; the white stone picked up and thrown 4 m. The pole was not thrown: it stood out of reach.
- **Sound at home:** 11 sources in ten seconds; surf loudest (0.20), then palms, wood, fire, wind, birds, the quay.
- **Cloud edges in motion:** half-clouded sky, 2560x1440, frames 1, 2, 4, 8 and 30 (8 to 12 ms, about 20, 40, 75 and 200 to 300 ms) after a quick quarter
  turn, in a steady turn of 20 degrees a second, and beside a pole and palms leaving cloud. **No speckle on any of them.** Far heaps have faint
  square-edged patches at their rim, already there in frame 1 and still there in frame 30.

![Cloud edges, enlarged three times without smoothing](pictures/cloud-edges.jpg)

![A mark planted](pictures/mark-planted.jpg)

## Open

1. Two copies joined over the local network.
2. The sea lion. None lives on the two worn islands nearest home; three more are to be asked.
3. A great city's market with `-city-clothes`, by day and after dark: frames, and who pops at 5, 13 or 45 m.
4. Sound of the river, the falls and the castle island. The first runs there said "none"; that was the listener's fault, mended since, not run again.
5. A picture of a worn island from the raft.
6. The grass at home (above); the market at 78, the hall at 66.
7. The first minute's long stops in 4 and 6; the black two minutes of 5.
