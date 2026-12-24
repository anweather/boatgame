# What home's beach costs a weak card (#1647, brief 371)

Counted without a card: triangles by `ashorelaid.dll where 1 --at beach-walk,beach-down,sunset [-all-new]`, sums a dot by `tools/ashore-bench/bench.mjs ... --count land`. Milliseconds are the Mac's (M2 Pro, 1920x1080); a sum counted here is not a time.

## Looking down on the beach (39.3 ms with everything new, 28.0 with nothing new, 21.3 in 0.0.13)

- **It is not leaves.** The ground covers the whole picture once. No leaf, no blade of grass and nothing of the village is in it.
- **It is the sand.** What the ground's shader does at a dot:

| sums a dot | looking down | walking (62% of the picture is ground) |
|---|---|---|
| 0.0.13 | 2,854 | 2,808 |
| nothing new, before | 3,785 | 3,931 |
| everything new, before | 8,580 | 8,621 |
| **nothing new, now** | **1,573** | **1,767** |
| **everything new, now** | **3,327** | **3,481** |

Every dot of sand worked out turf, path, rock, reef, wet and the old sand's ridges, then threw them away; and every stick, shell, crab's hole and wave's line, though hardly any dot holds one.

- Behind it, by triangles: the made village, 343 thousand handed over though all of it is behind the eye, and 150 thousand into the sun's shadow squares; the palms are fewer than before.

## What was mended

Each picture is the same: no dot differs by more than 1 of 255 (`ashore-bench`, the two places, look on and off; `sea-bench --beach home`, crouched over the high water's line with the true wet sand, look on and off, not one dot).

1. The ground asks first what lies at a place and works out only that: 8,580 to 6,022.
2. The sand works out a strand, a shell or a wave's line only where one lies: 6,022 to 3,327.
