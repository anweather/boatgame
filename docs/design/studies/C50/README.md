# C50: open space in a city: open plots and a play green in each quarter

The owner: "we can have empty plots too ... we shouldn't try to fill every single plot of land. There should be some
empty space in the city, open space like a park or something for the kids to play in, the bone people's kids"; asked how
big, one small open green in each residential quarter, about the size of three or four house plots, its play things of
the city's own stuff (for bone: a rib swing, vertebra stepping stones), several across a city, not one large park. Before,
the plan filled every plot it could lay, and a shallow plot took a side-on rib house only because nothing else fitted.

Measured on four seeds of each of the nine cities with the island tool:

```sh
dotnet run --project core/Islands -c Release -- open [seed:which ...] [--png <folder> <tag>] [--things]
```

(`core/Islands/OpenSpaceTool.cs`; by default the 36 cities of C46 and C47, about three minutes with the walk measured
twice.) Before is the plan of `task/C47-plots-by-form`, this branch's base, measured with the same tool (its open plots
and greens none).

## What the plan does now

`unity/Assets/Boat/Scripts/IslandMaker/CityOpen.cs`, called at the end of `CityLayouts.Houses`:

- **More plots laid.** The plan lays `CityOpen.Spare` house plots more than it needs: a sixth more (`SpareShare`), and
  four for each play green. A city that cannot lay even what it needs (Ran, Motar, Nir, the small grids, Sagok, the stilt
  Niras: 12 of the 36) has no spare.
- **A play green in each residential quarter.** The homes are taken in turn round the market and cut into quarters of
  about 60 (`HomesAQuarter`; at most 6). In each, the run of three or four house plots side by side along one street
  (fronts within 18 degrees, gaps up to 6 m: the form plots of C47 stand 3 to 4 m apart where a place was passed)
  nearest the quarter's middle and off the major roads is the green, if its rectangle holds no other plot, street or
  market and takes no house form over a third of its street. The seed says whether it tries four or three first. Where no
  such run is found: two plots back to back (the white grid's half cells), two side by side or one plot of 150 m2 or more
  (`SingleLeast`). The green (`CityArea` of kind `play green`) is kept whole; its play things stand in rows from the back,
  1.2 m apart and 1.5 m off the street (`CityOpen.Play`).
- **Open plots by the seed.** The house plots are taken in the seed's order weighted by their **share**: 1% at the market
  to 24% at the city's radius (`InnerShare`, `OuterShare`), half that on a major road, a fifth on the main street; each
  is left open until the city is back to the houses it needs, but never more than half a street front, nor on a front of
  one plot. Each open plot is given a use from the city's own life (`CityOpen.UsesOf`: by the water, at the edge,
  downwind or anywhere, picked by the seed among those that suit it); it stays a `CityPlot` in `CityPlan.open`, its cells
  kept, so nothing is built on it.
- **No shallow-only house form.** Along a street (`HouseForms.FrontAlong`) a rib house plot laid side-on after a deeper
  form was refused there by the ground (not by the mix rules) is `fallback`, and is left open where it is laid
  (`CityOpen.Keep`); the plan goes on and lays the house elsewhere. So that side-on is still about a quarter, the
  seed's order tries side-on first at 8% of the places (`HouseForm.lean`, `HouseForms.SideOnLean`).
- **Cross lanes through the open plots.** After the plots are left open, `CityOpen.Across` lays cross lanes again with
  the open plots free (`CityLayouts.Rungs` with a detour of 1.4 rather than 1.6), and a plot a lane crosses is no longer
  open: a lane through a yard.

## The nine cities, four seeds each

"House plots laid" counts every plot laid for a house: the houses (with the poor houses, before the shops and the inn
are taken from them), the open plots and the greens' plots. "Built" is the houses at the end. "Buildings" is every plot
(C47's count).

By theme (sums of the four):

| theme | house plots laid, before | after | built, before | after | left open | of them shallow-form | play greens | buildings, before | after |
|---|---|---|---|---|---|---|---|---|---|
| giant | 1048 | 1263 | 1048 | 1048 | 140 | 0 | 22 | 1226 | 1226 |
| cone | 585 | 709 | 585 | 583 | 85 | 0 | 12 | 686 | 706 |
| chalk | 629 | 707 | 629 | 617 | 51 | 0 | 12 | 743 | 718 |
| hulks | 589 | 602 | 589 | 568 | 5 | 0 | 10 | 650 | 621 |
| cliff | 662 | 780 | 662 | 652 | 80 | 0 | 14 | 785 | 770 |
| grid | 311 | 342 | 311 | 308 | 25 | 0 | 6 | 419 | 398 |
| bone | 919 | 1243 | 919 | 918 | 265 | 175 | 18 | 1040 | 1035 |
| caps | 767 | 943 | 767 | 767 | 122 | 0 | 16 | 904 | 894 |
| stilt | 823 | 899 | 823 | 797 | 57 | 0 | 14 | 916 | 890 |

Each city:

| city | houses wanted | house plots laid, before | after | built, before | after | left open | of them shallow-form | play greens | their sizes (m, house plots) | buildings, before | after |
|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 giant Per | 291 | 291 | 350 | 291 | 291 | 38 | 0 | 6 | 29.3 x 8 (4), 21 x 8 (3), 21 x 8 (3), 29.3 x 8 (4), 29.3 x 8 (4), 21 x 8 (3) | 339 | 339 |
| 2 giant Lori | 280 | 280 | 336 | 280 | 280 | 36 | 0 | 6 | 29.3 x 8 (4), 21 x 8 (3), 26.5 x 8 (4), 21 x 8 (3), 21 x 8 (3), 18.3 x 8 (3) | 327 | 327 |
| 3 giant Marith | 298 | 298 | 358 | 298 | 298 | 39 | 0 | 6 | 29.2 x 8 (4), 29.2 x 8 (4), 21 x 8 (3), 29.2 x 8 (4), 21 x 8 (3), 21 x 8 (3) | 347 | 347 |
| 4 giant Sunosel | 178 | 179 | 219 | 179 | 179 | 27 | 0 | 4 | 21 x 8 (3), 21 x 8 (3), 29.3 x 8 (4), 21 x 8 (3) | 213 | 213 |
| 1 cone Niras | 201 | 202 | 243 | 202 | 202 | 27 | 0 | 4 | 25 x 11 (3), 33.6 x 14 (4), 31 x 14 (3), 40.6 x 14 (4) | 233 | 241 |
| 2 cone Kekil | 199 | 199 | 244 | 199 | 199 | 30 | 0 | 4 | 40.2 x 14 (4), 27 x 14 (3), 43 x 14 (4), 43.6 x 14 (4) | 222 | 236 |
| 3 cone Petath | 154 | 154 | 192 | 154 | 154 | 28 | 0 | 3 | 30.1 x 14 (3), 43 x 14 (4), 31 x 14 (3) | 185 | 185 |
| 4 cone Magoth | 223 | 30 | 30 | 30 | 28 | 0 | 0 | 1 | 19 x 14 (2) | 46 | 44 |
| 1 chalk Rik | 223 | 224 | 272 | 224 | 224 | 32 | 0 | 5 | 45 x 15.6 (4), 31 x 13 (3), 30.3 x 26 (3), 31 x 15.6 (3), 35 x 15.6 (3) | 267 | 252 |
| 2 chalk Wolo | 131 | 131 | 161 | 131 | 131 | 19 | 0 | 3 | 35 x 26 (3), 48.5 x 26 (4), 44 x 26 (4) | 164 | 164 |
| 4 chalk Ran | 249 | 131 | 131 | 131 | 126 | 0 | 0 | 2 | 35 x 15.6 (3), 19 x 16 (2) | 148 | 144 |
| 5 chalk Sagorith | 281 | 143 | 143 | 143 | 136 | 0 | 0 | 2 | 32.1 x 26 (3), 31 x 16 (4) | 164 | 158 |
| 1 hulks Magoth | 183 | 183 | 196 | 183 | 183 | 5 | 0 | 3 | 34 x 30 (3), 24 x 30 (2), 28.8 x 30 (3) | 205 | 197 |
| 2 hulks Motar | 267 | 203 | 203 | 203 | 194 | 0 | 0 | 3 | 34.3 x 30 (3), 39 x 27 (3), 39 x 30 (3) | 217 | 208 |
| 5 hulks Topath | 212 | 187 | 187 | 187 | 178 | 0 | 0 | 3 | 39 x 30 (3), 39 x 30 (3), 35.2 x 27 (3) | 202 | 193 |
| 6 hulks Mahogo | 242 | 16 | 16 | 16 | 13 | 0 | 0 | 1 | 33 x 30 (3) | 26 | 23 |
| 1 cliff Fan | 221 | 221 | 271 | 221 | 221 | 32 | 0 | 5 | 36.1 x 5 (4), 31 x 8 (3), 31 x 5 (4), 27 x 8 (3), 43.4 x 8 (4) | 259 | 256 |
| 2 cliff Nelor | 142 | 143 | 174 | 143 | 143 | 21 | 0 | 3 | 26.4 x 8 (3), 31 x 5 (3), 34.8 x 8 (4) | 173 | 173 |
| 4 cliff Nir | 237 | 148 | 148 | 148 | 138 | 0 | 0 | 3 | 28.4 x 8 (3), 30.9 x 8 (4), 21.7 x 5 (3) | 179 | 169 |
| 8 cliff Sun | 150 | 150 | 187 | 150 | 150 | 27 | 0 | 3 | 43 x 8 (4), 31 x 8 (3), 23 x 5 (3) | 174 | 172 |
| 3 grid Niri | 189 | 62 | 62 | 62 | 61 | 0 | 0 | 1 | 19 x 9 (1) | 81 | 80 |
| 8 grid Magoth | 243 | 30 | 30 | 30 | 29 | 0 | 0 | 1 | 19 x 9 (1) | 63 | 54 |
| 9 grid Nineduk | 166 | 166 | 197 | 166 | 166 | 25 | 0 | 3 | 19 x 19 (2), 19 x 19 (2), 19 x 19 (2) | 199 | 193 |
| 10 grid Topath | 168 | 53 | 53 | 53 | 52 | 0 | 0 | 1 | 19 x 9 (1) | 76 | 71 |
| 3 bone Perinen | 292 | 292 | 374 | 292 | 291 | 67 | 67 | 5 | 28.5 x 7.2 (3), 23.3 x 10 (3), 33.1 x 12 (4), 27.5 x 7.2 (3), 26.7 x 7.2 (3) | 321 | 312 |
| 9 bone Woval | 191 | 192 | 257 | 192 | 192 | 50 | 24 | 4 | 45.1 x 12 (4), 20.3 x 10 (3), 37.4 x 12 (4), 34 x 7.2 (4) | 229 | 227 |
| 13 bone Mawas | 295 | 296 | 407 | 296 | 296 | 92 | 47 | 6 | 27.9 x 7.2 (3), 35 x 12 (4), 28.6 x 12 (3), 22 x 12 (3), 26 x 12 (3), 25 x 12 (3) | 325 | 331 |
| 15 bone Nelo | 139 | 139 | 205 | 139 | 139 | 56 | 37 | 3 | 28.6 x 12 (3), 35 x 10 (4), 23.1 x 10 (3) | 165 | 165 |
| 3 caps Kath | 150 | 150 | 187 | 150 | 150 | 26 | 0 | 3 | 43 x 10 (4), 31 x 10 (4), 31 x 7 (3) | 180 | 180 |
| 4 caps Vidukin | 166 | 166 | 205 | 166 | 166 | 30 | 0 | 3 | 23.2 x 7 (3), 27.5 x 7 (3), 24 x 10 (3) | 193 | 183 |
| 6 caps Lolo | 218 | 219 | 270 | 219 | 219 | 35 | 0 | 5 | 23 x 10 (3), 31 x 7 (3), 40.5 x 10 (4), 31 x 7 (3), 31 x 10 (3) | 258 | 258 |
| 7 caps Kath | 231 | 232 | 281 | 232 | 232 | 31 | 0 | 5 | 31 x 10 (4), 43 x 7 (4), 31 x 7 (3), 31 x 10 (4), 31 x 10 (3) | 273 | 273 |
| 5 stilt Kes | 205 | 205 | 254 | 205 | 205 | 39 | 0 | 3 | 25.7 x 9 (3), 28.4 x 9 (3), 35.7 x 12 (4) | 244 | 244 |
| 7 stilt Sagok | 267 | 207 | 207 | 207 | 194 | 0 | 0 | 4 | 25.7 x 9 (3), 35.1 x 9 (4), 24.8 x 9 (3), 21 x 12 (3) | 220 | 207 |
| 26 stilt Taho | 133 | 133 | 160 | 133 | 133 | 18 | 0 | 3 | 21.3 x 9 (3), 27 x 12 (3), 25.9 x 9 (3) | 162 | 162 |
| 46 stilt Niras | 296 | 278 | 278 | 278 | 265 | 0 | 0 | 4 | 21 x 12 (3), 22.9 x 12 (3), 31.6 x 12 (4), 27.6 x 12 (3) | 290 | 277 |

The bone city's rib houses by form (the plots of the house type only; C47's table also counted the kelp huts, shops and
inn on form plots):

| city | rib houses by form, before | after |
|---|---|---|
| 3 bone Perinen | low end-on 54, loft 53, side-on 67, double 45; side-on 31% of 219 | low end-on 58, loft 52, side-on 63, double 45; side-on 29% of 218 |
| 9 bone Woval | low end-on 36, loft 38, side-on 38, double 32; side-on 26% of 144 | low end-on 34, loft 35, side-on 46, double 29; side-on 32% of 144 |
| 13 bone Mawas | low end-on 58, loft 55, side-on 61, double 48; side-on 27% of 222 | low end-on 59, loft 71, side-on 41, double 51; side-on 18% of 222 |
| 15 bone Nelo | low end-on 29, loft 30, side-on 31, double 14; side-on 30% of 104 | low end-on 34, loft 28, side-on 25, double 17; side-on 24% of 104 |

Over the four: side-on 197 of 689 (28.6%) before, 175 of 688 (25.4%) after.

The open plots' uses:

| city | open plots' uses |
|---|---|
| 1 giant Per | 12 a weed meadow, 10 a net-mending ground, 8 a goat tether, 8 a lashing ground for loose gear |
| 2 giant Lori | 13 a weed meadow, 9 a net-mending ground, 8 a goat tether, 6 a lashing ground for loose gear |
| 3 giant Marith | 12 a weed meadow, 11 a goat tether, 9 a net-mending ground, 7 a lashing ground for loose gear |
| 4 giant Sunosel | 9 a net-mending ground, 7 a goat tether, 6 a weed meadow, 5 a lashing ground for loose gear |
| 1 cone Niras | 9 a fern patch, 8 a terrace garden, 6 an ash heap, 4 a sulphur drying floor |
| 2 cone Kekil | 10 a sulphur drying floor, 9 a fern patch, 9 a terrace garden, 2 an ash heap |
| 3 cone Petath | 10 a fern patch, 8 an ash heap, 6 a terrace garden, 4 a sulphur drying floor |
| 4 cone Magoth | - |
| 1 chalk Rik | 10 a drying green, 9 a kitchen garden, 8 an apple garth, 5 a hurdle fold |
| 2 chalk Wolo | 6 a kitchen garden, 5 a drying green, 5 an apple garth, 3 a hurdle fold |
| 4 chalk Ran | - |
| 5 chalk Sagorith | - |
| 1 hulks Magoth | 2 a net-drying float, 2 a salvage raft, 1 a stripped hull kept for her timbers |
| 2 hulks Motar | - |
| 5 hulks Topath | - |
| 6 hulks Mahogo | - |
| 1 cliff Fan | 12 a cleit yard where birds dry, 10 an egg-sorting ground, 6 a turf patch, 4 a rope coiling ground |
| 2 cliff Nelor | 10 a turf patch, 6 an egg-sorting ground, 3 a rope coiling ground, 2 a cleit yard where birds dry |
| 4 cliff Nir | - |
| 8 cliff Sun | 11 a cleit yard where birds dry, 8 an egg-sorting ground, 4 a rope coiling ground, 4 a turf patch |
| 3 grid Niri | - |
| 8 grid Magoth | - |
| 9 grid Nineduk | 10 a date-palm court, 7 a salt heap, 5 a shaded mat court, 3 a goat yard |
| 10 grid Topath | - |
| 3 bone Perinen | 30 a yard, 18 a bone midden, 18 a garden patch, 1 a boat hauled up |
| 9 bone Woval | 27 a garden patch, 15 a yard, 6 a bone midden, 1 a boat hauled up, 1 a kelp drying ground |
| 13 bone Mawas | 37 a garden patch, 32 a yard, 23 a bone midden |
| 15 bone Nelo | 27 a yard, 21 a garden patch, 7 a bone midden, 1 a kelp drying ground |
| 3 caps Kath | 10 a puffball patch, 6 a spore drying floor, 5 a spawn bed, 4 a stone fire pit clear of the flesh, 1 a boat drawn up |
| 4 caps Vidukin | 10 a puffball patch, 8 a spawn bed, 7 a spore drying floor, 3 a stone fire pit clear of the flesh, 2 a boat drawn up |
| 6 caps Lolo | 11 a spawn bed, 9 a puffball patch, 9 a spore drying floor, 5 a stone fire pit clear of the flesh, 1 a boat drawn up |
| 7 caps Kath | 16 a spawn bed, 10 a puffball patch, 4 a stone fire pit clear of the flesh, 1 a spore drying floor |
| 5 stilt Kes | 12 a fish drying deck, 12 a stack of crab pots, 8 a hive log stand, 6 a mud garden, 1 a canoe berth |
| 7 stilt Sagok | - |
| 26 stilt Taho | 6 a mud garden, 5 a fish drying deck, 4 a hive log stand, 3 a stack of crab pots |
| 46 stilt Niras | - |


The water's uses are rare (a boat hauled up 2, a kelp drying ground 2 in the bone cities; none in the others): a plot
counts as by the water only where the sea lies within 24 m of it (`WaterWithin`), and the open plots lie mostly toward
the city's edge inland.

The play things of the bone city (`unity/Assets/Boat/Scripts/IslandMaker/City/BonePlay.cs`, `open --things`). The
core's kind picture tool (`core/Islands/KindPicture.cs`) is on `integrate/core-waiting-2026-11-29`, not on this branch,
so this is their table in its place:

| play thing | plot (m) | stands (m, w x d, high) | parts | solids by look | rests | what it is |
|---|---|---|---|---|---|---|
| sand ring | 3.6 x 3.6 | 3.58 x 3.58, 0.28 | 1 Floor, 1 Footing | 1 bone.bonesand, 12 bone.vertebra | 0 | a round of beaten bone sand edged by a ring of vertebrae |
| rib swing | 2.8 x 1.6 | 2.58 x 0.34, 2.64 | 1 Arch, 2 Beam, 1 Footing | 8 bone.rib, 3 bone.vertebra, 2 kit.rope | 1 | a rib arch on vertebra feet, a flat vertebra hung on two cords from its crown for the seat; sit |
| vertebra stepping stones | 5.0 x 1.2 | 4.80 x 1.10, 0.45 | 1 Footing | 7 bone.vertebra | 0 | seven vertebrae set in the sand in a bow, rising to the middle |
| jaw-bone climbing arch | 3.4 x 1.4 | 3.23 x 1.02, 1.66 | 2 Arch, 5 Beam | 21 bone.rib | 1 | two low jaw arches side by side with rib rungs across them |

The rib swing stands 0.34 m deep in a plot 1.6 m deep: the room it swings through. Every bone green on the four seeds
holds all four.

## What moved, and why

- **Houses:** every city that could house its people (24) builds exactly the houses it built before, but Perinen,
  292 to 291 (its wanted count is 292 with the shops; it ends a house short of the spare). A city that could not (12)
  loses the plots of its greens: 1 to 13 houses
  (Sagok 207 to 194, the stilt Niras 278 to 265, Nir 148 to 138, Topath of the hulks 187 to 178, Motar 203 to 194,
  Sagorith 143 to 136, Ran 131 to 126, Mahogo 16 to 13, cone Magoth 30 to 28, the grid's Niri 62 to 61, Magoth 30 to 29,
  Topath 53 to 52).
- **Buildings:** besides those houses, the workshops (C37) move, as they are laid on frontage left free among the
  houses: the over-laid rows and their open plots change where it is free (Kekil +14, Niras +8, Mawas +6; Rik -15,
  Vidukin -10, the grid's Magoth -8, Perinen -8, the hulks' Magoth -8; the rest within 6).
- **The walk between two doors** (`CityPlanTests.AWalkBetweenTwoDoorsIsAtMostAboutHalfAgainTheStraightLine`, C35): its
  bound moves from 1.4 to **1.45** at the middle and from 60% to **55%** within 1.5, for the cliff city of seed 1, Fan:
  1.37 and 69% before, 1.42 and 56% after, by the test's 600 pairs of doors (with 6,000 pairs, 1.35 and 73% before, 1.40
  and 60% after). Fan's 32 open plots and 5 greens (18 house plots) push 50 of its houses onto rows further out along the cliff, where no
  cross lane can be laid. Tried and not kept: fewer spare plots (a tenth: 1.43), the open plots weighted to those laid
  last (1.40 and 59.8%) or to those farthest by walk (1.43), cross lanes through the open plots at a lower detour (1.40 at
  6,000 pairs either way), plots left open as the street is laid, not after (1.44, and the short cities lost a tenth of
  their houses), the spare beyond the city's radius not laid (1.36, but no open plot in any city). The walk is otherwise
  no worse: of the nine cities of the test, three shorter (Mawas 1.34 to 1.27, Niras 1.29 to 1.27, Vidukin 1.19 to
  1.17), three the same, three longer (Rik 1.23 to 1.27, Per 1.20 to 1.21, Fan); over the 36 at 6,000 pairs, 20 shorter,
  9 the same, 7 longer, Kekil 1.52 to 1.33, Marith 1.41 to 1.33 and Mawas 1.35 to 1.27 most. Both still under the user's "about half again" (1.5).
- **No form more than a third of a street** (C47) holds: a plot is left open, or a run made a green, only if no form is
  then over a third of its street's houses (`HouseForms.Spared`); before that check Perinen's Vime Rib kept 3 side-on of 4.
- Everything else kept: no major road inside another, the furniture's counts (`StreetFurnitureStands...`), the shore, the
  yards, the networks, the people and the talk of the cities pass unchanged.

## Pictures

The bone city of seed 13 (Mawas) from above, 1 m a pixel, as `shore` draws it (its embankments green), the houses grey,
the open plots orange, the play greens magenta with their play things as white dots, the market ringed white:

- [before](bone-seed13-before.png): every house plot built.
- [after](bone-seed13-after.png): 92 open plots, most toward the edge and few on the spine, and 6 play greens of 3 or 4
  plots, one in each quarter round the market, each holding the sand ring, the rib swing, the stepping stones and the
  climbing arch.

## Proof

`core/Tests.Islandmaker/CityOpenTests.cs`:

- `EveryThemeHasItsOpenUsesAndTheBoneCityTheOwnersFive`, `TheShareLeftOpenGrowsTowardTheEdgeAndIsLeastOnTheMainStreet`,
  `TheBonePlayThingsAreItsOwnBoneAndSandAndFitAPlayGreen` (quick): the rule's numbers and the recipes. They test code
  this task adds, so they cannot compile on the old plan (inferred to fail).
- Long, on the 36 cities: `EveryCityThatHousesItsPeopleLeavesOpenPlotsEachWithAUseOfItsOwnLife`,
  `NoStreetFrontIsLeftWholeOpenByTheSeedAndTheMainStreetAndTheMiddleHaveFewest` (23 of 810 house plots on the main
  street open, 632 of 6,103 elsewhere; 110 of 1,772 in the inner half, 545 of 5,141 in the outer),
  `EveryResidentialQuarterWithRoomHasAPlayGreenOfThreeOrFourHousePlotsAndNothingBuiltOnIt` (124 greens, 9 of under three
  plots), `NoRibHouseIsSideOnOnlyBecauseNothingElseFitsAndSideOnIsNearAQuarter` (175 of 688),
  `TheBoneCitysPlayGreensHoldItsPlayThingsInsideAndClearOfEachOther`. Run on the old plan (this branch with `Leave` and
  the spare taken out, the shallow-only plots kept as houses and the lean at 0): the first four fail (Per houses its
  people and leaves no plot open; Per has no play green; Perinen has a plot laid side-on only because no deeper form
  fitted; no plot open on any street); the last passes with no green to look at.
