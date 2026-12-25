# One good rock used a thousand times (#1759)

## Second round: the foot, and a family of four (25 December)

The user: the big rocks look set down on the ground, not grown out of it; and they should not all be jagged. Pictures 8 to 15 are this round, the rest of the page the first.

- **8 and 9**, six rocks at 2 m and 10 m: left as they were, middle now, right the nearest of today's small rocks. **10** the four side by side, and lifted. **11 to 15** the five places, before and now.
- **Why the feet were bare:** not the 5 to 14 m in `BrokenRock.hlsl`. That is height above the sea; with it taken out, no pixel changed at the slope, the outcrop and the cliff's foot, next to none at the small cliff, 1.4% on the beach. Moss there grows only on faces that look up, and a rock's foot is mostly upright.
- **Measured from the ground now:** a point of the stone asks the ground's height right under it and leans it with the slope; for stone on stone it asks up to three neighbours how far they are (a small grid of distances a kind). Out of that come the dark damp band, moss in ragged tongues up cracks and hollows (0.25 to 2 m by the rock's size), soil on the uphill side. Moss is higher on the north side (`Latitude` in `main.js`: south of the line it turns round), lichen on the sunny side and on top, little moss on dry ground, dark weed and no moss by the salt.
- **The ground answers** from a map of how far it is to any stone, drawn only when one has walked 6 m: darker and lusher close in, bare earth and small stones below the rock.
- **Four kinds, chosen by the place:** broken (under cliffs, brows), worn (shore, streams), weathered (old slopes, grass), slab (ledges). The neighbour kind stands among the leading one, 3 to 25 in a hundred. Home: 4,207 broken, 968 worn, 7,259 weathered, 419 slabs.

| Seen at 1600 x 900, noon | rocks alone, ms before / now | a pixel, before / now | triangles, before / now |
|---|---|---|---|
| boulder slope | 228 / 280 | 1.03 / 1.27 us | 27,000 / 27,000 |
| hilltop outcrop | 273 / 530 | 0.98 / 2.07 us | 34,000 / 35,000 |
| foot of a cliff | 298 / 411 | 1.13 / 1.37 us | 24,000 / 24,000 |
| beach | 75 / 88 | 1.28 / 1.61 us | 2,000 / 2,000 |
| small cliff | 834 / 1,030 to 1,120 | 1.22 / 1.6 to 1.7 us | 80,000 / 81,000 |

- **The foot costs a fifth to two fifths more a pixel, twice at the outcrop**, on a software renderer whose runs differ by a tenth or more. No graphics card has timed it. Skipping the soil, the seams or the fine grain each gave back only part of the outcrop's; all of it is near and full of seams.
- **The family beside the one:** shapes 0.43 MB against 0.14, distance grids 0.20 more, the places 0.67 against 0.51: 1.3 MB for the island against 0.65. At most four times the draw calls, one a kind and form in sight (16 against 4). The ground's two maps are 4 MB on the card.
- **Laying the island:** 4.7 s against 2.4 on one thread (buried share counted on twice the points, and the neighbours found); the four rocks with their grids 7 s, once.
- **Not mended:** the ground on the cliffs' own ledges still meets the rock in steps; a face of a coarse rock shows the noise of the moss, not real cushions; slabs lead on few ledges of home, for it has few.

## First round

Left today's rocks, right the new ones, same spot and light: noon, low sun, after rain. Real ground: home of seed 1, with its real rocks and broken
cliffs. Nothing in the game changed. The page to walk in is on `pages/one-good-rock`: 1 today, 2 new, L lifts every rock out and sinks it again, N next
place, T light. Drawn on a software renderer, not in Unity.

**It took one rock.** At full size, in the five places and three lights, I found no rock twice, and I know its shape. No second was made. It is cut by our own breaking rock
(`RockTree`, `WornRock`, `RockSkin`): a slab, a bent ridge, a corner broken in steps, a layered end. Four forms: 1,600, 420, 140 and 56 triangles.

**The laying** (`OneRockLaid`, tests in `Tests/`): any side up, mirrored or not, 1/3 to 2/3 of the stone under the ground, the long side along the slope, big ones at the foot
of steep ground, an outcrop on each brow; within 30 m no two closer than 36 degrees in how they are turned. The world lays the beds, moss, damp foot and drifted soil.

| Seen at 1600 x 900, noon | triangles today: seen + shadows | new | under the ground, today / new | rocks alone, ms, today / new | share of picture, today / new |
|---|---|---|---|---|---|
| boulder slope | 40,000 + 44,000 | 27,000 + 13,000 | 32% / 48% | 46 / 205 | 3% / 15% |
| hilltop outcrop | 102,000 + 10,000 | 34,000 + 6,000 | 31% / 45% | 65 / 225 | 7% / 19% |
| foot of a cliff | 36,000 + 32,000 | 24,000 + 13,000 | 30% / 46% | 58 / 246 | 10% / 18% |
| beach | 200 + 2,300 | 2,000 + 1,000 | 28% / 53% | 4 / 69 | 0.1% / 4% |
| small cliff | 97,000 + 17,000 | 80,000 + 11,000 | 31% / 45% | 59 / 740 | 2% / 47% |

- **It costs more to draw.** The triangles are about half or fewer at the first three places, a fifth fewer at the cliff and slightly more on the beach. But the milliseconds (software renderer, only to compare) are 3 to 17 times today's. The new
  rocks fill more of the picture, and a pixel of them takes about twice the sums at the cliff's foot, where the two can best be compared. In the small cliff they stand in for broken cliff,
  whose cost is not in today's column. No graphics card has timed it.
- **Memory:** 0.65 MB for the whole island (the rock 0.14, its 12,847 places 0.51) against 10 MB for today's 2,762 rocks, both as the page packs them.
- **Time to lay the island:** 2.4 s against 0.25 s on one thread, and 1.1 s once to make the rock.

## What to know when judging

- The new laying also puts more and bigger rocks down than today's. Part of the difference is that, not the shape.
- The small cliff covers a real slope 20 to 26 m high; the broken cliff goes on to the right of it. It reads as a cliff of great blocks, not as one broken wall.
- After rain, the broken cliffs shine too much on the page: its wet sheen is the page's own, not the game's.
- The steps where grass meets the cliff's foot are on both sides: the page does not blend that edge.
- Paths are not kept clear, one walks through rocks, and there are no trees. The rocks change form at a distance without a fade.

Make it again: `e1759 tell <folder>`, then `make.mjs`, `see.mjs --cost`, `windows.mjs` in `core/Experiments/E1759` (each file's first line says how).
