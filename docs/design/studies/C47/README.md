# C47: house plots as wide as their forms, and no major road inside another

Two changes to a great city's plan (`CityLayouts.Lay`, in the core). The owner chose four forms for the bone city's rib
house (low end-on, loft, side-on, double); the plan laid every house plot one width (the rib house 5 m wide in a 6 m
plot, 4.5 m where it squeezed), so a side-on house (9 m along its street) or a double (7.6 m) had no plot to stand on.
And C46 found the plan's major roads lying inside one another's width (Mawas: Wome, Nene and Sakir Streets 6 to 10 m
apart, each 12 m wide; Loholon, Suparik and Mawath Streets wholly inside others), so a lamp had no kerb to stand on.

Measured on four seeds of each of the nine cities with the island tool:

```sh
dotnet run --project core/Islands -c Release -- plots [seed:which ...] [--png <folder> <tag>]
```

(`core/Islands/PlotsTool.cs`; by default C46's 36 cities, about a minute.) Before is the plan of
`task/C46-furniture-clear-of-the-street` (this branch with `CityMajors.Apart`, `HouseForms.Balance` and the bone house's
forms taken out, which is that plan exactly: the forms' path runs only for a house that has forms).

## What the plan does now

- **Plots by form** (`unity/Assets/Boat/Scripts/IslandMaker/HouseForms.cs`). A house type may carry its **house forms**
  (`BuildingType.forms`, each a `HouseForm`: its name and the plot it needs, width along the street by depth back from
  it). The bone city's rib house has four: low end-on 5 x 9, loft 5 x 9, side-on 9 x 5, double 7.6 x 9
  (`HouseForms.Bone`). Along a street (`CityWork.FrontAlong`, for a house with forms) each plot is laid for a form and a
  **hand** (mirrored or not): the seed gives each place along the street an order of the eight (four forms by two hands,
  `HouseForms.Order`), and the first that fits the ground, is not the form and hand of a plot beside it
  (`HouseForms.SideBySide`) and keeps every form to a third of the houses laid along that street (`MostOfOne`) is laid,
  its plot exactly its form's width and at least its depth. The plot carries `form`, `mirrored` and the `street` it was
  laid along; `CityPlot.BuildingWidth` and `BuildingDepth` are the form's. Where none of the eight fits, the place is
  passed (half the narrowest form on), as before. A theme whose house has no forms lays its plots as before, to the
  plot: the eight other cities' rows below are the same with and without the bone house's forms.
- Because the rows of form plots stand closer (fewer passed places), a **cross lane through the rows** (`Through`, C35)
  that moves houses may, for a house with forms, move three rather than two (`HouseForms.RungMostHouses`), lay what
  it moved on any of the 40 nearest streets with room (`HouseForms.Elsewhere`) and not along its own lane only, and is
  not laid where moving them would leave a form more than a third of its street (`Spared`). Without these the bone city
  of seed 13 lost six cross lanes and its middle walk between two doors went from 1.33 to 1.44 times the straight line
  (`CityPlanTests.AWalkBetweenTwoDoorsIsAtMostAboutHalfAgainTheStraightLine` holds it to 1.4); with them it is 1.34.
  At the end `HouseForms.Balance` narrows a plot to another form where a street's houses lost since would leave one
  form over its third.
- **Major roads apart** (`unity/Assets/Boat/Scripts/IslandMaker/CityMajors.cs`). A point of a major road's middle (every
  2 m) is **inside** another major road where it lies on that road's paving (closer than the two half widths), but where
  the two meet: within 24 m of a place where their middles cross at 20 degrees or more or where one ends on the other's
  paving, and in the market and 24 m round it, where every major road meets. `CityMajors.Apart` runs after the majors are
  joined (`JoinMajors`), again after the works and their spurs (`Ensure`) and once more after the last `Knit`: it lifts
  (`CityWork.Take`) the later of two roads where it lies inside the earlier (the island's own main street, cut into the
  ground, is never lifted: the other gives way), lays its pieces outside again, each still ending on the road it ran
  inside, and drops a piece shorter than a street (`LeastStreet`) or lying wholly on others' paving. The shape held in the
  head stays (the spine and its cross, the chalk's cross, the stilts' fan of walkways, the caps' ring): what goes is a
  later road run along an earlier one, mostly the road out along a theme's own street, a works spur along the main
  street, and the bone city's fan of spurs from the quay, which stays a fan with its rays spread.

## The nine cities, four seeds each

By theme (sums of the four):

| theme | buildings, before | after | change | major road inside another (m), before | after |
|---|---|---|---|---|---|
| giant | 1226 | 1226 | +0 | 738 | 0 |
| cone | 690 | 686 | -4 | 956 | 0 |
| chalk | 741 | 743 | +2 | 1126 | 0 |
| hulks | 650 | 650 | +0 | 0 | 0 |
| cliff | 787 | 785 | -2 | 36 | 0 |
| grid | 419 | 419 | +0 | 72 | 0 |
| bone | 1058 | 1040 | -18 | 998 | 0 |
| caps | 904 | 904 | +0 | 46 | 0 |
| stilt | 914 | 916 | +2 | 508 | 0 |

Each city ("houses" are the plots laid for houses, the poor ones with them; "buildings" every plot):

| city | houses, before | after | house plots by width (m), before | after | buildings, before | after | change | major road inside another (m), before | after |
|---|---|---|---|---|---|---|---|---|---|
| 1 giant Per | 291 | 291 | 23 at 3.5, 268 at 4.5 | 23 at 3.5, 268 at 4.5 | 339 | 339 | +0 | 0 | 0 |
| 2 giant Lori | 280 | 280 | 18 at 3.5, 262 at 4.5 | 18 at 3.5, 262 at 4.5 | 327 | 327 | +0 | 0 | 0 |
| 3 giant Marith | 298 | 298 | 32 at 3.5, 266 at 4.5 | 32 at 3.5, 266 at 4.5 | 347 | 347 | +0 | 644 | 0 |
| 4 giant Sunosel | 179 | 179 | 11 at 3.5, 168 at 4.5 | 12 at 3.5, 167 at 4.5 | 213 | 213 | +0 | 94 | 0 |
| 1 cone Niras | 201 | 202 | 6 at 5.5, 195 at 7.0 | 6 at 5.5, 196 at 7.0 | 233 | 233 | +0 | 276 | 0 |
| 2 cone Kekil | 199 | 199 | 199 at 7.0 | 199 at 7.0 | 225 | 222 | -3 | 36 | 0 |
| 3 cone Petath | 155 | 154 | 7 at 5.5, 148 at 7.0 | 9 at 5.5, 145 at 7.0 | 186 | 185 | -1 | 308 | 0 |
| 4 cone Magoth | 30 | 30 | 17 at 5.5, 13 at 7.0 | 17 at 5.5, 13 at 7.0 | 46 | 46 | +0 | 336 | 0 |
| 1 chalk Rik | 224 | 224 | 103 at 7.0, 121 at 8.0 | 103 at 7.0, 121 at 8.0 | 267 | 267 | +0 | 354 | 0 |
| 2 chalk Wolo | 131 | 131 | 3 at 7.0, 128 at 8.0 | 3 at 7.0, 128 at 8.0 | 164 | 164 | +0 | 342 | 0 |
| 4 chalk Ran | 131 | 131 | 99 at 7.0, 32 at 8.0 | 99 at 7.0, 32 at 8.0 | 148 | 148 | +0 | 0 | 0 |
| 5 chalk Sagorith | 143 | 143 | 61 at 7.0, 82 at 8.0 | 62 at 7.0, 81 at 8.0 | 162 | 164 | +2 | 430 | 0 |
| 1 hulks Magoth | 183 | 183 | 17 at 7.5, 166 at 9.0 | 17 at 7.5, 166 at 9.0 | 205 | 205 | +0 | 0 | 0 |
| 2 hulks Motar | 203 | 203 | 30 at 7.5, 173 at 9.0 | 30 at 7.5, 173 at 9.0 | 217 | 217 | +0 | 0 | 0 |
| 5 hulks Topath | 187 | 187 | 23 at 7.5, 164 at 9.0 | 23 at 7.5, 164 at 9.0 | 202 | 202 | +0 | 0 | 0 |
| 6 hulks Mahogo | 16 | 16 | 3 at 7.5, 13 at 9.0 | 3 at 7.5, 13 at 9.0 | 26 | 26 | +0 | 0 | 0 |
| 1 cliff Fan | 221 | 221 | 6 at 5.5, 215 at 7.0 | 6 at 5.5, 215 at 7.0 | 259 | 259 | +0 | 0 | 0 |
| 2 cliff Nelor | 143 | 143 | 53 at 5.5, 90 at 7.0 | 53 at 5.5, 90 at 7.0 | 174 | 173 | -1 | 16 | 0 |
| 4 cliff Nir | 149 | 148 | 63 at 5.5, 86 at 7.0 | 64 at 5.5, 84 at 7.0 | 180 | 179 | -1 | 20 | 0 |
| 8 cliff Sun | 150 | 150 | 150 at 7.0 | 150 at 7.0 | 174 | 174 | +0 | 0 | 0 |
| 3 grid Niri | 62 | 62 | 62 at 19.0 | 62 at 19.0 | 81 | 81 | +0 | 0 | 0 |
| 8 grid Magoth | 30 | 30 | 30 at 19.0 | 30 at 19.0 | 63 | 63 | +0 | 72 | 0 |
| 9 grid Nineduk | 166 | 166 | 166 at 19.0 | 166 at 19.0 | 199 | 199 | +0 | 0 | 0 |
| 10 grid Topath | 53 | 53 | 53 at 19.0 | 53 at 19.0 | 76 | 76 | +0 | 0 | 0 |
| 3 bone Perinen | 292 | 292 | 98 at 4.5, 194 at 6.0 | 136 at 5.0, 64 at 7.6, 92 at 9.0 | 332 | 321 | -11 | 0 | 0 |
| 9 bone Woval | 192 | 192 | 26 at 4.5, 166 at 6.0 | 100 at 5.0, 40 at 7.6, 52 at 9.0 | 229 | 229 | +0 | 84 | 0 |
| 13 bone Mawas | 297 | 296 | 162 at 4.5, 135 at 6.0 | 143 at 5.0, 65 at 7.6, 88 at 9.0 | 330 | 325 | -5 | 806 | 0 |
| 15 bone Nelo | 139 | 139 | 5 at 4.5, 134 at 6.0 | 73 at 5.0, 24 at 7.6, 42 at 9.0 | 167 | 165 | -2 | 108 | 0 |
| 3 caps Kath | 150 | 150 | 7 at 5.5, 89 at 7.0, 54 at 8.0 | 8 at 5.5, 88 at 7.0, 54 at 8.0 | 180 | 180 | +0 | 6 | 0 |
| 4 caps Vidukin | 166 | 166 | 19 at 5.5, 97 at 7.0, 50 at 8.0 | 19 at 5.5, 97 at 7.0, 50 at 8.0 | 193 | 193 | +0 | 0 | 0 |
| 6 caps Lolo | 219 | 219 | 15 at 5.5, 121 at 7.0, 83 at 8.0 | 15 at 5.5, 121 at 7.0, 83 at 8.0 | 258 | 258 | +0 | 0 | 0 |
| 7 caps Kath | 232 | 232 | 19 at 5.5, 154 at 7.0, 59 at 8.0 | 19 at 5.5, 154 at 7.0, 59 at 8.0 | 273 | 273 | +0 | 40 | 0 |
| 5 stilt Kes | 205 | 205 | 21 at 4.5, 184 at 6.0 | 20 at 4.5, 185 at 6.0 | 244 | 244 | +0 | 270 | 0 |
| 7 stilt Sagok | 206 | 207 | 109 at 4.5, 97 at 6.0 | 110 at 4.5, 97 at 6.0 | 219 | 220 | +1 | 164 | 0 |
| 26 stilt Taho | 133 | 133 | 7 at 4.5, 126 at 6.0 | 8 at 4.5, 125 at 6.0 | 162 | 162 | +0 | 8 | 0 |
| 46 stilt Niras | 277 | 278 | 69 at 4.5, 208 at 6.0 | 68 at 4.5, 210 at 6.0 | 289 | 290 | +1 | 66 | 0 |

The bone city's plots by form and hand (every plot laid for a house, the kelp huts, shops and the inn on them included):

| city | low end-on | loft | side-on | double |
|---|---|---|---|---|
| 3 bone Perinen | 70 (42 + 28 mirrored) | 69 (37 + 32 mirrored) | 93 (44 + 49 mirrored) | 65 (30 + 35 mirrored) |
| 9 bone Woval | 52 (27 + 25 mirrored) | 49 (28 + 21 mirrored) | 55 (27 + 28 mirrored) | 40 (19 + 21 mirrored) |
| 13 bone Mawas | 75 (39 + 36 mirrored) | 70 (35 + 35 mirrored) | 89 (41 + 48 mirrored) | 66 (28 + 38 mirrored) |
| 15 bone Nelo | 36 (18 + 18 mirrored) | 38 (21 + 17 mirrored) | 44 (20 + 24 mirrored) | 26 (11 + 15 mirrored) |

The bone city's buildings by role:

| city | before | after |
|---|---|---|
| 3 bone Perinen | 219 House, 73 PoorHouse, 1 Great, 5 Shop, 31 Works, 1 Shipyard, 2 Store | 219 House, 73 PoorHouse, 1 Great, 5 Shop, 20 Works, 1 Shipyard, 2 Store |
| 9 bone Woval | 144 House, 48 PoorHouse, 1 Great, 5 Shop, 28 Works, 1 Shipyard, 1 Store, 1 Sacred | 144 House, 48 PoorHouse, 1 Great, 5 Shop, 28 Works, 1 Shipyard, 1 Store, 1 Sacred |
| 13 bone Mawas | 223 House, 74 PoorHouse, 1 Great, 5 Shop, 24 Works, 1 Shipyard, 1 Store, 1 Sacred | 222 House, 74 PoorHouse, 1 Great, 5 Shop, 20 Works, 1 Shipyard, 1 Store, 1 Sacred |
| 15 bone Nelo | 104 House, 35 PoorHouse, 1 Great, 5 Shop, 18 Works, 1 Shipyard, 2 Store, 1 Sacred | 104 House, 35 PoorHouse, 1 Great, 5 Shop, 16 Works, 1 Shipyard, 2 Store, 1 Sacred |

## What moved, and why

- **The bone city:** every house plot is now 5, 7.6 or 9 m wide (before 6, or 4.5 on the narrower plots of the infill).
  Houses wanted are met as before (Mawas 296 against 297; each city at its wanted count). Its buildings fall by 18 over
  the four cities, all **workshops** (Perinen 31 works to 20, Mawas 24 to 20, Nelo 18 to 16, Woval the same): workshops
  are laid in rows of two on frontage left free among the houses (C37), and the form plots leave less of it; every city
  still lays some, and in rows. The infill's "narrower plots" round lays a few more houses at the forms' widths instead
  (Mawas: 4, from 20 at 5.5 m), and the second row fewer (99 from 125). Major roads 1,903 m in 16 pieces on seed 13.
- **The others** move only by the major roads (part 2): buildings by -4 to +2 a theme (7 of the 32: Kekil -3, Petath -1, Nelor -1, Nir -1, Sagok +1, Niras of the stilts +1, Sagorith +2; the rest the same), as a
  lifted road frees or takes a few metres of frontage for a house, a works or a workshop. Houses: within one of before.
- **Furniture:** fewer major roads lie together, so the lamps and benches along them (C46) are laid where each road is its
  own; `StreetFurnitureStandsClearOfEveryWayDoorMooringAndWalledBuildingAndKeepsItsCounts` passes unchanged.

## Pictures

The bone city of seed 13 (Mawas) from above, 1 m a pixel, as `shore` draws it, the house plots by form (orange low
end-on, purple loft, blue side-on, green double; paler the mirrored hand; grey where the theme has no forms), the major
roads yellow and red where one lies inside another, the market's square ringed white:

- [before](bone-seed13-before.png): every house plot grey and one width; red where the fan of spurs from the quay lie inside one
  another, and where Saval Street runs inside Hata Road south-west of the market (806 m in all).
- [after](bone-seed13-after.png): the plots in the four forms mixed along each street; no red; the fan from the quay kept,
  its rays apart.

## Proof

- `CityHouseFormsTests` (`core/Tests.Islandmaker/CityHouseFormsTests.cs`): the order is every form and hand once; the bone house has
  its four forms and no other theme's house has any; (long, four bone cities) every rib house's plot is laid for a form
  and a hand, its width its form's and its depth at least its form's, every form in either hand laid; no two of one form
  and hand side by side; no form more than a third of the houses laid along a street; (long, the eight cities of
  `CityPlanTests` but the bone) a theme without forms lays no plot for one. Run on the old plan (the forms taken off the
  bone house): `TheBoneCitysHouseHasItsFourForms` and `EveryRibHousesPlotIsLaidForAFormAndAHandAsWideAsItNeeds` fail.
- `CityMajorsTests` (`core/Tests.Islandmaker/CityMajorsTests.cs`): the measure finds a road laid 8 m beside another and none where
  roads cross or one starts on another; (long, the 36 cities) no metre of major road inside another. Run on the old plan
  (`Apart` taken out) it fails at seed 3's giant city, Marith: 644 m (Vimeth Walk and Powas Road 296 m each).
