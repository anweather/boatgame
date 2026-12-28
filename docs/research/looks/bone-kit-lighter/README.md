# The bone kit lighter (#1794, brief 509, part A)

**The bone city's worst view is now 749 thousand triangles where the game would have drawn 1,371; with plants and ground about 810, and 900 are allowed.** Nothing was taken away: no house, person, flame or plant. Counted by plain code and pictured on the bench; no build has been seen or timed.

Look at `hut-pairs.jpg` (the kelp hut from 3, 8 and 20 m by day and at dusk, before beside now) and `stilt-pairs.jpg`.

## What the game draws, and what the bench said

The bench's 2,055 thousand was no view of anybody's: it drew every house whole that lies within 150 m of **any** of its eight eyes, and left out nothing behind the eye. The game draws a city in tiles of 64 m: whole while the tile's middle is within 150 m, in its large parts to 600 m, then some sixty triangles a house; and only tiles in the picture. Counted so (`CityWeighed`), at a place every 8 m of every street, twelve ways round, bone drew 1,371 thousand at its worst, so the kit had to be mended. `make-city.mjs` now counts as the game does, and names the worst place. What the sun's shadows draw again is not in the number, before or now.

## What was waste

- **A small round bone cost as much as a great one:** 160 triangles for a vertebra of 12 cm and of a metre. Under 60 cm it has 6 sides, under 30 cm 5, one waist in place of two rings; three-sided knobs, none under 30 cm.
- **Drums under a hut's feet, in the ground,** were as fine as those in sight, and in up to four courses. Now straight, without their ends, and no lower than half a metre.
- **Kelp plaits side by side** hid each other's edges and what lay under them: those faces are not laid (`BoneForm.InARow`, `OverARow`).
- **Long poles** (five times as long as thick) have 5 or 6 sides under 60 cm; a roll or a pot on a counter keeps its eight, because one looks at its end.

## Triangles of a house, before and now

| Kind | Its commonest houses | Before | Now | The city's worst view, thousands |
|---|---|---|---|---|
| **bone** | kelp hut | 4,573 | **1,614** | 1,371 to **749** |
| | rib house | 4,247 | 2,378 | |
| | (a stretch of rib wall) | 2,385 | 1,737 | |
| **stilt** | stilt house | 2,077 | **1,666** | 470 to 407 |
| | raft hut | 1,547 | **1,337** | |
| salt | courtyard house | 1,490 | 1,460 | 213 to 206 |
| | row house | 832 | 748 | |
| cone | terrace house | 1,336 | 1,245 | 360 to 344 |
| chalk | lean-to cottage | 1,125 | 1,077 | 368 to 358 |
| hulks | middling hull (not laid, the bare kit) | 1,717 | 1,685 | see part B |
| cliff | gallery house (bare kit) | 1,059 | 1,051 | no recipe yet |
| giant | flank hut (bare kit) | 949 | 917 | no recipe yet |
| caps | root hut (bare kit) | 252 | 252 | no recipe yet |

The two heaviest of the others are the stilt city's two houses, and both are lighter by the same rules. The salt courtyard house is all square blocks and lattices seen from both sides: there is no waste of this sort in it.

## What moved in the tests

- The parts of all kits drawn plain are now 0.55 of the whole ones, not under half: the whole ones got lighter and the plain ones did not. The test's limit is 0.58.
- One rib house's far outline overlaps 0.858 (0.86 asked before, 0.85 now), against its lighter self.
- `NoGroundDrawnOverTheSeaOnTheBoneCitysIslandLooksLikeTheSea` fails here and failed the same before this work.

## Do it again

`BENCH_MADE_OF="kelp hut" node tools/ashore-bench/bench.mjs draw ... --city lived --recipe <file>` says what a kind's houses are made of; `ashorelaid.dll kinds-weighed <city> [type]` weighs a kit's houses with no city.
