# The brown water after rain, mended (26 December 2026, #1748)

Left the game before (35d9a642c with `-after-the-rain`), right the new one: a quick build of f391820ae with `-all-new` alone, so the part is in for everybody. Seed 1, home 27.58 hours into the world, some 12 minutes after rain; the jungle dome at 53.75 hours.

- **`beach.jpg`:** a shallow brown rill wanders over the sand to the water, wet sand beside it; nothing among the trees, where home has no stream there. Where an island has a river (the dome) the brown water runs in its whole bed.
- **`mouth-from-60-m.jpg`:** no white line round the stain: its front is thin and frayed, with a few short threads of foam. The mud hides the bed in the shallows.
- **`from-above.jpg`:** the same tongue, its front soft.
- **`from-300-m.jpg`:** still a thin band, a little browner. From 8 m up the whole stain lies within one degree under the beach; only a higher eye sees more.
- **`dome.jpg`:** the river is brown nearly to its edges and no longer lies on the sea. Left as they were: small blue pools at its bends (the river painted on the ground) and the pale foam in the shallows by the mouth.
- **`dry.jpg`:** in dry weather nothing of it; and from 3.5 km after rain, nothing to see.

## What it costs

60 m off home's mouth, a view held at 2560x1440, everything new on. In each run the four arms take turns, 5 seconds each, 7 or 8 turns an arm; ms a picture, the median. A held view is slower than play and the build is a quick one: read the differences.

| | stain and streams | stain alone | streams alone | neither |
|---|---|---|---|---|
| no storm about, run 1 | 91.8 | 90.8 | 81.2 | 81.7 |
| run 2 | 90.8 | 91.6 | 81.2 | 81.6 |
| run 3 | 91.3 | 91.5 | 81.6 | 82.3 |
| with the sea of storms (one run) | 92.5 | 92.6 | 90.3 | 90.4 |
| turned away, 300 m off, no storm (mean of three) | 64.6 | 64.5 | 64.6 | 64.6 |

The falls and streams cost nothing that can be told. The stain itself costs some 2 ms. The other 8 are the form of the sea it comes in (`SEA_MET`): a storm anywhere about has that form on already, so then only the 2 are added.
With no storm it is some 10 ms, 12 in the hundred, while a stain is in the picture; it was so wherever one looked within 5 km, and is now only while a stain is in the picture and within 3 km.
