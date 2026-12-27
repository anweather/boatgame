# The clouds that do not wait, timed on the Mac: closed (#1647, 24 December 2026)

The light clouds' march that asks the card for several places of a ray at once (1a44a3ede, taken out by fba7276ea because Unity's older shader compiler gave up on it), built with the
newer compiler and timed against the march of a step at a time. **It was to come back if two of four views were quicker by a tenth. None is**, and a storm seen whole is slower. It stays out.

| a picture, ms | new march, four runs | old march, four runs | mean new / old | difference |
|---|---|---|---|---|
| fair sea | 47.53 47.68 47.76 47.44 | 52.95 52.70 52.47 52.76 | 47.6 / 52.7 | 9.7% quicker |
| sunset | 56.75 56.75 56.55 56.83 | 60.51 60.59 60.17 60.67 | 56.7 / 60.5 | 6.2% quicker |
| storm near (`storm-near`, 14.8 km) | 58.21 58.43 58.18 58.48 | 62.74 62.67 62.70 62.74 | 58.3 / 62.7 | 7.0% quicker |
| a storm 8.9 km off | 59.54 59.93 59.72 59.69 | 55.82 55.61 55.59 (one run lost) | 59.7 / 55.7 | **7.3% slower** |
| a great storm, 14.8 km (a fifth view) | 62.40 62.29 62.51 62.36 | 55.35 55.42 55.42 55.34 | 62.4 / 55.4 | **12.7% slower** |

No side of a view spreads over more than 0.5 ms, so the differences are real; they are too small, and turn round where a storm fills the picture. There the new march reads up to three quarters more
(counted when it was made: 820 reads a ray to 1,419 with a storm 14 km off), and the waits it saves do not pay for that.

## How it was taken

- M2 Pro, 2560x1440 at full size, light clouds, everything new on, one build for both: `-clouds-together 0` is the old march. New and old in turn, four pairs a view, each a start of its own.
- `bench.mjs` with `-bench-settle 40 -bench-seconds 10`. With the usual 6 s of settling the game is still making the near isle's village on its workers (24 to 27 s), and both marches read 57 to 62 ms.
- The build was fba7276ea's parent with every shader asking the newer compiler, and one mend (below). Its land, grass and palms did not compile so, and are missing on both sides alike.
- The two last views were added to the bench for it, at `storm-near`'s place and heading, sky `HighVeil`: `WithStorm(8f, 315f, 0.75f)` and develop's `great-storm`, `WithStorm(12f, 315f, 1f)`.
  The bench puts a storm at the nearest place the world has for one: 8 km asked came out at 8.9, and both 12 and 14 at 14.8. The fourth view is therefore the one at 8.9 km.
- One old run of the storm 8.9 km off crashed as the game started, in `KitPainting` on a worker thread, before any view.

**The pictures** (1280x720 from 2560x1440, the clock held; the mean of 255 a dot is off, and the dots in a hundred off by more than 10):

| | new against old | two takes of the new | two takes of the old |
|---|---|---|---|
| fair sea | 1.89, 3.0% | 0.29, 0.0% | 0.13, 0.0% |
| sunset | 0.26, 0.1% | 0.15, 0.0% | 0.04, 0.0% |
| storm near | 4.30, 9.4% | 0.51, 0.0% | 0.46, 0.0% |
| 8 km | 2.63, 5.3% | 0.70, 0.0% | 0.59, 0.0% |
| great storm, 12 km | 2.12, 5.0% | 0.55, 0.0% | 0.52, 0.0% |

Side by side the first two and the great storm look the same sky; it is not the same picture, most of all with a storm near. The picture-taker puts a storm just where it is asked, so 8 and 12 km here are 8 and 12.

## What else was learnt

- **The newer compiler refused it too**, with "generated SPIR-V is invalid: Result type (OpTypeVector) does not match the type that results from indexing into the composite". Unity then builds on, says
  "Succeeded" and leaves the job empty: a timing of that build would have measured nothing. Look for `Shader error` in the Editor's log first.
- **Why:** Unity ends the compiler's work with a step that turns numbers into halves (`--convert-relaxed-to-half`). It took `s.column[0]` and `s.column[3]`, read out of an array loaded whole, for halves and left the
  array as it was. Keeping the two in fields of their own (`first`, `last`) cured all of its forms, with the same sums.
- **`unity-compile.mjs --shaders` does not see this:** it asks with `-Od` and `-Vd`, no optimising and no check of what is made. With Unity's own options (`-HV 2018 -Zpc -flegacy-macro-expansion -spirv
  -fspv-target-env=vulkan1.1 -fspv-reflect -Oconfig=-O,--convert-relaxed-to-half`) it gives the same error in four seconds.

## Not timed

- The old march has had fewer sums on develop since (b48cf54a7, 0b4e4d1e2), and the new one here has none of that.
- `look/1647-together-again` (abb1d4cb5) is the same idea on a later sky, written so the older compiler takes it in about a minute; it reads as many places. Before anyone takes it up: the storm seen whole first.
