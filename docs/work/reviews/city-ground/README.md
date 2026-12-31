# The great cities' ground (brief 606, 30 December 2026)

Branch `bugfix/city-ground`, from `stack/play-full-speed-2`, with `bugfix/yards-and-banks` merged in. **No Unity was here: nobody has seen this in the game.** It compiles as Unity compiles it, and the bench drew it.

**In short.** The four red tests are green and no limit was raised. Every road of the 40 great cities of worlds 1 to 8 was walked at a player's feet: 1,079 steps over 25 cm before, **229** now. People lifted or dropped as they walk: 216 before, **93** now. **Not finished:** the bird cliff cities still have a few drops of 3 to 9 m in their galleries, and in two places I made it worse.

## 1. The four red tests

It was not only the longer brooks. Four things in the plan's order were wrong, and each is mended there:

| What a player met | Why | Now |
|---|---|---|
| Forge Road's hump at the bridge | two roads cross one brook side by side, each at its own height | where two ways lie over each other they lie at one height |
| A bare bank 26 m high in the black cone's city | a quarry's benches stopped at a fixed distance, whatever hill was left | benched all the way up |
| The bare steps in the city on dikes | a dike's bank began at one fixed height, not at the dike's top; walls stood in the flats behind it | the bank begins at the top; those walls are gone |
| Many small bare steps in the cone's city | a retaining wall under 3.5 m long was not built | from 2.5 m where it joins another; 546 bare spots of 600 allowed (1,004 before) |

## 2. People lifted at a ledge

**They are the new planner's cities**, so it was ours to mend. Worlds 1 to 6, about 9,870 people, every half hour of a day:

| | before | now |
|---|---|---|
| bird cliff | 110 | **43** |
| black cone | 70 | **33** |
| chalk | 26 | **11** |
| all | 216 | **93** |

- **The real fault was in the ground.** A street on a lower ledge cut a bank 14 m to each side, through the yards and house floors of the ledge above: trenches up to 5 m deep between a house and its own street. On ground the planner has levelled, a street now shapes only itself.
- People went from street to street wherever two were close on the map. Now only where one can step across, and a door goes by the street on its own ledge.
- A pier has steps down to its landing. In the caps' and the stilts' cities its deck hung up to 1.25 m over the ground.
- Wells and benches in the cliff cities stand on a ledge, not on the slope under it.

## 3. Every road walked, worlds 1 to 8

40 cities, 139 km. Each cell is before / **now**. The salt city does not occur in these worlds; the brief's nine are all here.

| city (how many) | steps over 25 cm | too steep | gaps | humps | bare banks | door over a drop |
|---|---|---|---|---|---|---|
| black cone (7) | 768 / **123** | 2 / **0** | 20 / **14** | 123 / **15** | 323 / **247** | 33 / **28** |
| bird cliff (4) | 135 / **57** | 0 / **0** | 45 / **21** | 27 / **13** | rock | 10 / **0** |
| chalk (7) | 118 / **11** | 0 / **0** | 3 / **1** | 19 / **3** | 83 / **64** | 5 / **5** |
| old ships (6) | 18 / **18** | 0 / **0** | 0 / **0** | 0 / **0** | none | not asked |
| great caps (4) | 16 / **9** | 0 / **0** | 5 / **1** | 0 / **0** | none | 0 / **0** |
| bones (1) | 13 / **2** | 0 / **0** | 0 / **0** | 0 / **0** | 2 / **2** | 1 / **1** |
| stilts (2) | 10 / **9** | 0 / **0** | 2 / **2** | 0 / **0** | none | 14 / **14** |
| dikes (1) | 1 / **0** | 0 / **0** | 0 / **1** | 2 / **3** | 4 / **0** | 0 / **0** |
| giant (8) | 0 / **0** | 0 / **0** | 3 / **3** | 12 / **12** | none | on posts |
| **all (40)** | 1079 / **229** | 2 / **0** | 78 / **43** | 183 / **46** | 412 / **313** | 63 / **48** |

**No bridge ends in the air and no stream runs under a house**, before or now.

How high the steps are: 25 to 36 cm (a player walks up them) 283 / **83**; 36 cm to 1 m 670 / **112**; 1 to 3 m 108 / **26**; over 3 m 18 / **8**.

A gap is a dip over 25 cm within 2 m, a hump the same upward within 4 m. A bare bank is over 1 m high and at least four spots of half a metre wide. A door's own steps, which the game does lay, are not seen by the reader, so "door over a drop" says more than is wrong.

`dotnet run --project core/Experiments/E1794 -c Release -- walk 1 2 3` prints every fault with its place; `day 1` the people.

## 4. Pictures

From the bench, at eye height, 1600 by 900, the same place each time.

| | before | after |
|---|---|---|
| The quarry, black cone, world 1 | ![](01-quarry-before.jpg) | ![](01-quarry-after.jpg) |
| A town's road shut off by the city's wall | ![](02-road-walled-off-before.jpg) | ![](02-road-walled-off-after.jpg) |
| Two roads at two heights, chalk, world 2 | ![](03-two-roads-chalk-before.jpg) | ![](03-two-roads-chalk-after.jpg) |
| Two roads side by side, black cone | ![](04-two-roads-cone-before.jpg) | ![](04-two-roads-cone-after.jpg) |
| The great stair, now with landings | ![](05-great-stair-before.jpg) | ![](05-great-stair-after.jpg) |
| Forge Road's bridge | ![](06-forge-road-bridge-before.jpg) | ![](06-forge-road-bridge-after.jpg) |
| The pier, caps, world 4 | ![](07-pier-before.jpg) | ![](07-pier-after.jpg) |
| A gallery with a stair across it, cliff, world 1 | ![](08-gallery-freed-before.jpg) | ![](08-gallery-freed-after.jpg) |
| A gallery cut by a stair | ![](09-gallery-whole-before.jpg) | ![](09-gallery-whole-after.jpg) |
| The dike, world 8 | ![](10-dike-before.jpg) | ![](10-dike-after.jpg) |
| **Worse:** a stair now crosses this gallery | ![](11-worse-gallery-blocked-before.jpg) | ![](11-worse-gallery-blocked-after.jpg) |
| A cleft in the cliff, world 8: hardly better to look at | ![](12-cleft-before.jpg) | ![](12-cleft-after.jpg) |

These are ten places I could show plainly and two that did not come out well, not strictly the ten highest steps: most of those are in the cliff cities, where a picture shows only rock.

## What is not right, worst first

1. **The bird cliff cities.** Ledge Gallery in world 4 still has a stair crossing under it, 9 m down (8.6 before); it is the only way that holds that gallery to its city. World 1 has two of 4 m, **one of them new: Fowler Gallery, pictured.** 57 steps are left in four cities.
2. **New in the black cone, world 4:** a stair ends 2 to 3 m over Gannet Terrace at (246, -488).
3. **One test is red and came with the merge:** the giant's landing is crowded, 71 people shoulder to shoulder where 50 are allowed; 72 before I changed anything.
4. The cone's market is a broad flight with stairs in some places only, and people walk straight over its levels. In world 3 that is five of the eight lifted.
5. On Forge Road's bridge a low lip is left between the two decks. The ships' gangways (27 to 30 cm) and the giant's rope walks were not touched.
6. In the day's long test world 3 has 7 people in a building where 6 are known; it had 7 before.

## Proved

| | |
|---|---|
| `Tests.Freshcity`, all of it, in parts | 353 green |
| The cities' ground, floors, ways, page of starts, people, signs, the giant (`Tests.Integration.Islands`) | green but the giant's crowd |
| `Tests.Islandmaker`: streets, walls, squares, stairs, talk, crowds | 301 green on the last state |
| New: `CityWaysWalkedTests` (seven kinds walked, house floors not dug away), `LedgeWalksTests` | green |
| All 87 assemblies as Unity compiles them; the lint | compile; no errors |

**Not run:** the rest of `Tests.Integration.Islands` and of `Tests.Islandmaker`, and the long tests. The people's day was counted with the same reader and its known numbers tightened from 70 to 24 by hand.

**Changed on purpose:** four cities held to the bit have new sums, one line of the handed-out islands is new, the page for the PC has Glassface at 390 m, and the chalk city's ship yard stands clear of its stream, so that test no longer asks for the stream to be led round it.

## For whoever merges

- The giant's headland is in, as `bugfix/yards-and-banks` has it: folds of the ground. The second play build had left the face out.
- Saves stay at 51, the network at 23. Kept islands are made anew once.
- The time the planner takes was not measured.

## What comes next

1. In Unity: the landing in the caps' city, the great stair in world 1, and one cliff city on foot.
2. The cliff city's stairs: they need room of their own beside a gallery, kept free when the galleries are laid.
3. The cone's market: people go by its stairs.
4. The giant's landing: fewer people at one place, or more places.
