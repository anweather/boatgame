# Gravel by the streams (#1819, brief 540)

Behind `-gravel-streams`, off, with `-land-first`. The settled dirt is not in it. Each picture is a pair at full size (1920x1080): today above, the new one below.

**No Unity was here. These pictures are the bench's** (the game's own shaders and island, a stand-in sea), and nobody has seen this in the game yet. The PC's own ten pictures did not say where they were taken from, so these are twelve places of mine by the same streams on the same kind of island (chalk, seed 21, world 1's wind).

| Place | New beside today |
|---|---|
| `01-bay-from-above` | the same; inland the thin blue line is pale |
| `02-stream-on-the-sand` | the same, to the dot: on sand nothing is touched |
| `03-in-the-grass`, `05-below-the-town` | better: today no stream is seen there but blue specks in the grass |
| `04-in-the-wood`, `09-second-wood` | better |
| `06-by-the-houses` | better: today a flat plate with a straight edge |
| `07-to-the-sea` | better: today a blue staircase of squares |
| `08-reeds-and-a-path` (3 m up) | better, by a little: the reeds hide most of it |
| `10-valley-from-above` (14 m up) | better |
| `11-where-the-sand-begins`, `12-another-mouth` | better; where the new water gives way to today's one can still find the place |

None is worse, by my eye.

## What is right

- **The land is today's.** A test compares every point of the island with the switch and without: heights, kinds of ground, sand and ways are equal to the bit, and only the stream's own colour differs. The city, the plants and the stones are not asked at all.
- **Gravel:** stones of four sizes, the large ones by the water; a broad bar inside a bend and little outside it; grass comes in from the edge in tufts, and the blades stop there too.
- **Water:** the sums of the river to follow (#1756): clear, the bed seen through it, ripples running downhill along the stream's line, the sky at a low look, a little white where it is steep. It is drawn on the ground itself and not as that river's sheet: the ground is drawn every four metres here and may not be moved, so a sheet would have cut through it in a saw's edge.
- **Where it ends:** at the first sand. A stream that runs over grass down to the sea keeps its gravel all the way, for today's squares there are plainly worse.
- **The wait:** 0.05 to 0.22 s more on 4 cores, and 1.9 MB of pictures handed to the card.
- **Off:** the word is not compiled into any material that is drawn, no map is made, and the ground's colours are today's. The lines of the streams are kept with an island either way, a few kilobytes.

## What is not right, worst first

1. **It costs more to draw.** The ground near a stream takes 12 to 79% more sums a dot than today's (about half more in most of the views), within 300 m and only in the squares a stream runs through. This is counted, not timed: **measure it on the PC**.
2. **The water follows the ground's four metre facets.** Where the bed drops there is a crease across the water (`04`).
3. **Past 300 m, and at low detail,** the stream is still today's blurred line, only paler. The change from one to the other was not looked at while moving.
4. Ripples were seen in still pictures only.
5. Where two streams meet or a bend is very sharp the ripples are calmed, or they made rings.
6. Reeds, flowers, driftwood and shells stand and lie in the water as they do today.
7. Creeks in tidal flats, and the streams of islands that are not made land first, are as today.

## What comes next

- The PC: build with `-land-first -life-first -gravel-streams`, stand at `03`, `05` and `07`, walk along one stream, and take the frame time there with the switch and without.
- If it holds, the same bed could go to the ordinary islands' streams.

## Checked

`GravelStreamsTests`, `LandFirstTests` (42 together), all of `Tests.Look` (238) and `Tests.World` (96), and the switch's own test pass; `unity-compile.mjs` compiles all 79 assemblies, and `Land` and `Grass` for Windows and the Mac with the older compiler too; the lint ends "no errors". The rest of the tests were not run.

## Again

```sh
BENCH_GAME_WIND=1 BENCH_GAME_STREAMS=1 node tools/ashore-bench/bench.mjs draw 21 fresh <folder> --city lived --houses --land-first --life-first --plants --trodden --underfoot --whole --size 1920x1080 --gravel-streams \
  --eyes "570:-340:70>420:-240:0,run2:100:4:1.7:20,run0:140:3:1.7:-10,run1:120:3:1.7:8,run0:200:3:1.7:-8,run0:286:4:1.7:14,run0:315:5:1.7:14,run0:60:5:3:14,run3:150:0:1.7:8,run0:215:5:14:-20,run1:172:4:1.7:12,run3:236:4:1.7:10"
```
