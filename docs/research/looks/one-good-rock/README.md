# One good rock used a thousand times (#1759)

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
