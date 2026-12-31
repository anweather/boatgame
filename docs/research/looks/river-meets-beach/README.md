# Where the river meets the beach (brief 650)

On top of 642. At the river's mouth the three pale chips and the hard line across the wet sand are gone, the river's edge runs in tongues round small bars, and the surf now washes over the river.
**Not seen in Unity, nor timed.** All pictures are the benches'.

**Look first at** `1-by-the-games-own-sea.jpg`, then `2-the-same-eyes-as-642.jpg`.

| Picture | What it shows |
|---|---|
| `1-by-the-games-own-sea.jpg` | the mouth from 1 and 2 m, a wave in and a wave out, before left, now right |
| `2-the-same-eyes-as-642.jpg` | the eyes the strangers of 642 complained of, and one looking upriver |
| `3-raft-low-and-high-sea.jpg` | from the raft 30 m out; the sea 35 cm lower and higher |
| `4-an-ordinary-island.jpg` | a pine island's river over shingle |
| `5-beaches-with-no-river.jpg` | pale and black sand with no river: nothing there was changed |

## What it was, and what was done

1. **The chips and the level line were one fault: a jump of up to 40 cm in the ground, straight across the mouth.** The fill a river lays was taken away toward the sea only where it stood above the old beach. Where it lay just below, it still lifted the ground. The water's sheet and the ground then split their squares along different diagonals, and corners of dry sand came through.
   The sum has no jump now (`RiverLand.Base`), and the sheet splits its squares as the ground does (`RiverWater`).
2. **It was in many rivers, not only this one.** Triangles where dry sand came through the water, on sand:

   | | before | now |
   |---|---|---|
   | Valley Island | 35 | 0 |
   | worlds 1 to 3, 296 rivers and brooks counted | 1,909, at 90 rivers | 0 |

   A beach with no river has no such sheet, so it cannot have the chips.
3. **A fault nobody had seen: the river lay on top of the sea.** Its water was drawn after the sea's, so a grey plate with straight edges covered the surf. No bench could show it, for none drew the game's sea and the river together. The sea bench now can (`--beach mouth`). The river's material is drawn last of the solid things, so the surf runs over it and is seen through to it.
4. **The river's edge.** Thin water over sand is cut by noise into tongues and small bars, ends in a faint broken glint, and is clearer. The sand it bares stays wet and dries upward.

## The sea's edge at 1 m

The ruler-straight line before the surf in 642's picture is the ashore bench's stand-in sea, and it is still in picture 2. By the game's own sea the edge is curved and torn, with foam (pictures 1 and 5), so nothing in the sea's or the beach's shaders was touched. On pale and black beaches the wet sand already fades. I saw no hard line there.

## What strangers said

Six fresh readers, two a round, three rounds, sides mixed, none told which was which. The river was changed after rounds 1 and 2.

| Round | for now | for before | no difference |
|---|---|---|---|
| 1 | 8 | 2 | 2 (from the raft) |
| 2 | 10 | 0 | 0 |
| 3, as it stands | 10 | 0 | 0 |

The two for before were on one picture of the stand-in sea. On the ordinary island both chose now, but weakly.

## What it costs

| Eye | Sums before | Sums now |
|---|---|---|
| 2 m | 4,124 | 4,179 |
| 1 m | 4,219 | 4,259 |
| 1 m, looking upriver | 4,115 | 4,188 |
| 5 m, straight down | 3,953 | 4,081 |
| 20 m, straight down | 4,050 | 4,135 |
| the raft | 4,116 | 4,163 |

Sums at a dot of river water: 1.0 to 3.2 in a hundred more. Texture reads are the same; no form and no shader word more. Where surf covers the river, the river's dots are now worked out too and then hidden; that is not in the table.

## What is not right yet

1. **Not seen in Unity.** Look above all at the new drawing order: a boat in the river, and the river seen from under water.
2. The glint at the water's edge still looks drawn in places and closes into small loops. Both strangers of the last round name it.
3. Shallow water is still close to the sand's colour, with flat blue patches from 1 m looking upriver.
4. The river meets the surf without mixing: no standing ripples, and small pointed notches in the sea's edge.
5. No dark, shining band follows the last wave across the river's own wet sand.
6. On the ordinary island the bars are smooth and cigar-shaped.
7. The high sea (35 cm up) hides the river wholly in the stand-in. The game has no tide.
8. No river over black sand was drawn; black sand was looked at only on a beach without one.

## Checked

- Three new tests in `RiverMouthTests`: no jump across the mouth, no dry sand through the sheet, the river drawn before the sea. All three fail on the code of before.
- 47 tests of the valley's river, life and worn rock, and 35 of the islands' mouths and rivers, passed with the ground as it is now; after the last shader change, the 29 of the mouth and the river again.
- The valley's kept rock (`rock.bin`) is made anew, for the ground under it moved; its test asked for it.
- All 87 assemblies compile as Unity does it; the river's shader compiles by the newer and the older compiler; the lint ends "no errors".
- The sea bench's and the ashore bench's own tool tests pass. The sky bench's were not run to their end (its filmed flight takes over half an hour here); nothing of the sky bench was changed.
- Worlds 4 to 6 were not counted for chips; their islands' mouths are in the tests above.

Draw it again: `node tools/sea-bench/bench.mjs draw --out a.png --look noon --weather humidity=0.45 --set _BeachLook=1 --beach mouth --along -3 --inland 17 --up 2 --face 180 --pitch -8`; as before the new order with `BENCH_RIVER_LAST=1`. Chips: `ashorelaid.dll sheet-edges valley 1 2 3`.

## Next

1. On the PC, `-river-to-follow`: stand at the mouth and wait for a few waves.
2. The surf and the river mixing: ripples and foam where they meet.
3. The same new order for the gorge's, the lake's and the castle's water, if any of them reaches the sea: they are drawn after it still.
