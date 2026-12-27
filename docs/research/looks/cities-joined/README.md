# The cities joined, and the chalk city up close (brief 502, #1785, #1783)

All pictures are the **test bench's**, no Unity. **No build was seen, walked or timed.** Look at [houses.jpg](houses.jpg) and [ground.jpg](ground.jpg): before (the commit JOINED, e798fc3c6) beside now.
Start: `-city -city-at chalk:6 -paved-streets -chalk-houses` (Tonos); the other cities `-city -city-at <kind>:<seed> -city-houses-whole`.

## What was wrong, and what is there now

| | Cause | Now |
|---|---|---|
| a. sunk houses | a street lies on its own bank, up to metres over the land; a house asked only the land under its front wall | the floor rises toward the street beside it, with steps from the door; where that is not enough it is lifted further or, if the city has homes to spare, taken off |
| b. bare long walls | none was ever given anything | windows, a side door, stacked wood under a small straw roof, a ladder on pegs, openings bricked up in chalk, by what the house is, only on walls a street sees |
| c. flint | tones near black, tinted blue | black, grey, honey and white stones in pale lime; field flint is a second picture |
| d. field walls | two kinds: level pieces laid on slopes, and the yards' walls, which never got the flint picture | flint, chalk piers, a rounded cap, along the slope, broken down in places; none on a bank or a cut |
| e. street walls, kerb | it is the shape, not the picture: the paving's edge jumped 24 cm in and out from row to row, and threw that shadow on the wall | the edge moves in gradually; the wall's stones are measured along the wall itself |
| f. orange patches | my best reading: bare earth laid for empty plots, 11 of Tonos's 21 on slopes falling 2 to 5 m | none on a slope, and chalk-coloured elsewhere |
| f. flap of turf; h. torn mound | one thing: a rib of hill left between the shore square and the main street | dug away |
| f. grey slabs | stained chalk drawn far darker than the rest | near the chalk's own tone |
| g. people | two cloths | undyed cream, grey and brown; about a third in dull madder, weld or woad |
| h. smoke | the far sign of land drawn up to the shore | develop's cooking smoke (a12cd7719, its Far part only) |
| h. lit windows | nearly white light, every pane alike | warm, each its own strength; a house's other panes lit four times in ten |
| h. strip round the market | earth meant for an unpaved market | gone where the market is paved |
| i. 5.4 s standstill | a picture with no file was painted and pressed on the main thread | on a worker, the wall in its mean colour until then; every painting the kit's walls and roofs wear |

## Sunk houses, two cities a kind

More than 1.6 m under a street within 3 m, and more than 2.3 m (a cottage's eaves):

| | chalk | bone | stilt | caps | cone | cliff | giant | salt | hulks |
|---|---|---|---|---|---|---|---|---|---|
| over 1.6 m, before → now | 27 → 4 | 34 → 34 | 1 → 0 | 12 → 2 | 20 → 3 | 28 → 10 | 12 → 0 | 7 → 0 | 0 |
| over 2.3 m, before → now | 10 → 2 | 17 → 17 | 1 → 0 | 5 → 1 | 8 → 1 | 19 → 7 | 2 → 0 | 3 → 0 | 0 |

Tonos alone: 26 houses over 1 m, the worst 4.3 m; now 12, the worst 1.3 m. It has 289 buildings where it had 291.
**The bone city is not mended:** its doors have no steps, and taking houses off left it short of homes.

## Triangles

Round the market, houses 326,826 → 349,410 (7% more); by the shore square 285,202 → 296,470 (4%); the fine ground 199,808 → 189,696. Field walls near an eye are about a quarter dearer each, from 150 m about as before by my sum; not measured in a view.

## Not right, or not known

- **The dark zigzag under the water by the quay** does not show on the bench. Nothing was done.
- **Bare sides of streets over a dip** are still there; in the game they wear flint.
- **The cut beside a side street** still ends in a leaning slab.
- **Lit windows, smoke, people and the pictures' coming** are proved by tests and compilers only; no picture shows them.
- One poor cottage in Tonos stands at the foot of a bank of almost 7 m: 3 m under the lane, on a tall footing with steps.
- `Paint.cs`'s small pictures (plait, bark, planks) are painted where they were.
- The brief's names: the squares and their things were left alone, but for the shore square's rim, whose stones were smeared down its side.

## For the PC

1. Build from the last commit. Noon and dusk in Tonos: smoke, windows, clothes, the orange patches, the zigzag.
2. The first start: does it still stand still when straw and flint first show?
3. Frames in the main street and the market. All players need the same version: some houses and the ground by the shore moved.

## Checked

All 68 assemblies compile; the lint ends "no errors"; the older compiler takes `DeepRock`, `CloudsBefore` and `FarSpecks`. All of `Tests.Kit` and `Tests.Materials`; the far smoke's; in `Tests.Islandmaker` the classes of cities, houses, streets,
squares, walls, shores, plans, kits, people and colours. After the last change (the bone city left as it was) only the plan, shore, main street, bone, export and gate tests were run again. New: `CityUpCloseTests`, `PaintingPackedTests`.
**Loosened:** `CityShoreTests` lists a third wet stretch (Sagorith, 4 m, 8 cm). **Not run:** the rest of the core projects.
