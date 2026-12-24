# The land and what grows on it, at half the cost (#1647, brief 231)

Branch `chore/land-at-half-the-cost`, cut from `stack/1223-in-play`. Counted and pictured without Unity: **no frame has been timed and nothing here has been seen in the game.** The Mac's numbers rule.

## Where the triangles were, and are

Thousands of triangles, 1920x1080, seed 1, field of view 60. "Shadows" adds up the sun's four shadow squares.

| | everything on, before | after | nothing on, before | after |
|---|---|---|---|---|
| island 700 m off, noon: land | 1,547 | **498** (32%) | 1,503 | **403** (27%) |
| the same: plants | 533 | 448 | 1,967 | 1,387 |
| beach, looking inland: land | 1,144 | **410** (36%) | 1,096 | **346** (32%) |
| the same: plants | 872 | 586 | 2,756 | 1,745 |
| the same: all shadows | 3,740 | **1,312** (35%) | 1,202 | **459** (38%) |
| the same: plants' covered pixels | 9,865 | **5,385** (55%) | 10,274 | **5,794** (56%) |
| beach, looking down: land | 140 | 53 | 132 | 51 |
| the same: all shadows | 3,667 | **1,142** (31%) | 1,002 | 280 (28%) |
| the same: plants' covered pixels | 16,553 | 73 | 16,553 | 73 |
| open sea at sunset, 1.5 km off: land | 320 | 320 | 161 | 161 |
| the same: land's shadows | 639 | 380 | 642 | 323 |

What was found:

1. **Three quarters of the land drawn lay behind a hill** (1,122k of 1,547k at 700 m), and most of the rest was smaller than two pixels. 18k were seen.
2. **The land has nearly as many triangles with nothing on as with everything on** (1,503k and 1,547k). So the Mac's 16 ms for 7 is not the count. The likeliest cause is the broken cliffs' shader, some 220 draws: it could leave dots out, which on Apple's cards stops one rock hiding another. That is a guess for the Mac to test; the word is now compiled in only while a rock fades.
3. **The made village was three quarters of the beach's shadows:** 2,775k. All of it went into each of the four squares, with no far form.
4. **Grass was most of the plants' covered pixels.** All eight layers were worked out over bare sand, where no blade can grow.

The whole table, part by part: `dotnet tools/ashore-bench/build/laid/ashorelaid.dll where 1 [-all-new]` (half a minute).

## What was cut

| Cut | Helps today's game too |
|---|---|
| What the island's hills hide is not drawn: ground, rocks, path stones, cliffs, palms, forest, plants. It still throws its shadow. `-no-hills-hide` turns this off | yes |
| Ground in squares of 64 instead of 128, with fewer triangles from 220, 480 and 900 m, off by half a pixel at most | yes |
| Loose rocks and path stones: the ones under about a pixel or two are left out. Far rocks throw no shadow | yes |
| The village's shadow: one mesh a 10 m square, whole within 9 m of the eye, lighter past 9 and 21 m. The village itself is untouched | yes |
| Palms' shadows: each square takes only its own palms, each leaf once and not once a side: the same shadow | yes |
| Grass is not laid on squares where no blade can grow, and its shader stops at a pixel with no blade | yes |
| Trees, palms and cliffs may leave dots out only in a draw where something fades | trees and palms; cliffs are new |

## Was it seen?

- **Ground, rocks, stones and grass:** the old code's pictures beside the new at five eyes (the dock, behind the village, the weather side, the shore, the path's last bend) differ by 0.01 of 255 or less on average. The new code with and without its squares, walked in from 1,500 m by 1,000, 700, 450 and 250 m, and from the hilltop: 0.02 or less.
- **The village's shadows** (`village-shade-was-now-difference.jpg`: before, after, the difference four times over): 0.2 to 2.4 of 255 on average, along the edges of shadows. Most from the look-out in the tree, under the thatch's courses.
- **Undone because it was seen:** the village drawn light as the other towns are (`TownLight`): thatch and leaves changed. And two first forms of the light shadow, which darkened the awnings and laid a weave on the drying mat.
- **Not pictured:** the palms' new shadows, the cliffs, and the moment a shape changes. The bench has no such film: the walk was in steps.

## For the Mac to time

With the light clouds, `-all-new -clouds-light`, and with nothing on, at the same places as before:

| Place | Part | Expect |
|---|---|---|
| 700 m off, noon, also at 720p | land | clearly less; `-no-hills-hide` tells what the hiding gives |
| beach, inland | the sun's shadows | towards today's 3 ms |
| beach, inland and down | plants | less, most of all with nothing on |
| open sea | all | no change |

Look at, in the game: walking up to the fire, shadows changing at 9 and 21 m; the hill's edge while walking and jumping; a palm's shadow on sand; a cliff changing its fineness; the village by firelight. Look at the main thread too: there are more draws (land at 700 m 297 to 390).

## Left out, and not known

- The beach's shadows came to 35%, not the third aimed for: awnings, mats and boards need both their sides laid, or they lie in their own shade.
- Palms and trees far off are still mostly under two pixels (309k of 448k at 700 m).
- The village itself is not culled in parts: 638k are handed over looking at one's feet. Cutting it means many more draws, and the Mac puts it at 0 ms there.
- Only the home island is counted: not the raft, the people or other islands. With nothing on, the old village's houses are not counted either, so its shadows are really higher in both columns. The Mac's exact places were not written down; these are the nearest to its words.
- **Found on the way, not checked in the game:** `VillageStandIns` merges the parts the weather later swaps (`HomeVillageWeatherShown`), so a mat taken in for rain may stay drawn.

## Proof

- The game compiles as Unity does (67 assemblies; the four shaders for D3D11 and Metal), and the lint ends "no errors".
- Passed: `Tests.Landplan`, `Look`, `Land`, `World`, and every class of `Tests.Integration.Islands`.
- `RaisedTheSameTests`: its 59 digests were taken again **from the code before this change** with only the drawing's cuts left out, and the new code meets all 59.
- `StrewnTests.TheRestLieOnDrySandNearAndApart` failed once when the whole project ran together, and passes by its class, before and after. Whether it fails so without this change was not tried.
