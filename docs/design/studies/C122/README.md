# What a crew can steer by in a great city (C122, #940)

The user (2026-12-05): sight lines from the market, gates and quay to the great building stay clear. The research of
2026-12-22 (The Witcher 3's Beauclair) gives the order kept here: raise the great building, then add a second landmark
for the side that sees nothing, then bend a street, and only last touch the houses.

## The measure

`CitySights` (`unity/Assets/Boat/Scripts/IslandMaker/CitySights.cs`), plain C#: a person's eye 1.6 m over the street, at
the quay's end and landing, just inside each gate, at the market's middle and every 25 m of every street among the
houses. The great building is in sight where at least 2 m of its height, and at least half a degree of the view (the
moon's width), show past the ground as laid, the other buildings (their recipes' far shapes) and the wall. If it is not,
any other landmark: the buildings the city's own guide gives directions by (`CityPlanRules.landmarks`).

**Left out:** trees, the giant caps' stems and caps, haze, night, people, a ship's masts at the quay. Buildings are read as
their own recipes, also where play still draws a plain block (most of chalk's houses): there play's view differs.

`dotnet run --project core/Islands -c Release -- sights [seed:which ...] [--png <folder>] [--table <file>]`

## Before and after

Maps, before on the left and after on the right: green, the great building in sight; blue, only another landmark; red,
none. Black is the great building, dark blue the other landmarks; the ringed dots are the quay, the market and the gates.
[bone](bone.png), [chalk](chalk.png), [cone](cone.png), [salt](grid.png), [giant](giant.png), [stilt](stilt.png),
[caps](caps.png), [cliff](cliff.png), [hulks](hulks.png).

| City | Great building: before | after | See the great building | Another only | See none | Quay | Market | Gates |
|---|---|---|---|---|---|---|---|---|
| bone 1 Rik | 19 m | 19 m | 71% | 17% | 12% | 2 great | another | 2 great, 1 none |
| bone 3 Perinen | 19 m | 19 m | 84% | 4% | 11% | 2 great | great | 1 great |
| bone 13 Mawas | 19 m | 19 m | 92% | 5% | 3% | 2 great | great | 2 great, 1 none |
| chalk 2 Wolo | 21 m | 21 m | 53% | 31% | 17% | great, another | great | 2 great, 1 another |
| chalk 5 Sagorith | 19 m | 19 m | 47% | 26% | 27% | 2 great | great | 2 none, 1 great, 1 another |
| chalk 6 Tonos | 19 m | 19 m | 40% | 39% | 20% | 2 great | great | 1 none |
| cone 1 Niras | 9 m | 16 m | 34% to **61%** | 36% to **25%** | 30% to **14%** | great, another | great | - |
| cone 2 Kekil | 9 m | 16 m | 26% to **56%** | 19% to **31%** | 54% to **12%** | great, another to **2 great** | another to **great** | - |
| cone 5 Kar | 9 m | 16 m | 36% to **38%** | 2% to **42%** | 62% to **20%** | 2 none to **2 another** | great | - |
| grid 3 Niri | 15 m | 15 m | 43% | 18% to **48%** | 40% to **9%** | 2 great | great | - |
| grid 8 Magoth | 15 m | 15 m | 84% | 15% | 1% | 2 great | great | - |
| grid 9 Nineduk | 15 m | 15 m | 54% | 14% to **38%** | 32% to **8%** | another, great | another | - |
| giant 1 Per | 6 m | 16 m | 67% to **79%** | 8% to **6%** | 26% to **16%** | 2 great | great | - |
| giant 2 Lori | 6 m | 16 m | 77% to **86%** | 8% to **4%** | 15% to **10%** | 2 great | great | - |
| giant 3 Marith | 6 m | 16 m | 59% to **79%** | 5% to **3%** | 36% to **19%** | 2 great | great | - |
| stilt 5 Kes | 15 m | 15 m | 79% | 10% | 11% | 2 great | great | - |
| stilt 7 Sagok | 15 m | 15 m | 51% | 17% to **42%** | 32% to **7%** | 2 great | great | - |
| stilt 26 Taho | 15 m | 15 m | 55% | 25% to **42%** | 20% to **3%** | 2 another | great | - |
| caps 3 Kath | lost | 16 m | 0% to **91%** | 0% | 100% to **9%** | 2 none to **2 great** | none to **great** | - |
| caps 4 Vidukin | 11 m | 16 m | 83% to **93%** | 0% | 17% to **7%** | 2 great | great | - |
| caps 6 Lolo | 11 m | 16 m | 73% to **78%** | 0% to **15%** | 27% to **7%** | 2 great | great | - |
| cliff 1 Fan | 9 m | 16 m | 18% to **30%** | 32% to **58%** | 50% to **12%** | 2 another to **2 great** | another to **great** | - |
| cliff 2 Nelor | lost | 16 m | 0% to **63%** | 43% to **28%** | 57% to **9%** | none, another to **2 another** | another | - |
| cliff 4 Nir | lost | 16 m | 0% to **33%** | 26% to **43%** | 74% to **24%** | 2 none to **another, none** | another to **great** | - |
| hulks 1 Magoth | 8 m | 8 m | 79% | 11% | 10% | 2 great | great | - |
| hulks 2 Motar | 8 m | 8 m | 69% | 19% | 11% | 2 great | great | - |
| hulks 5 Topath | 8 m | 8 m | 67% | 17% | 15% | 2 great | great | - |

(The flagship's 8 m are over her keel; her thin masts, which reach 12.7 m, are not counted.)

## What changed, as rules

1. **No city loses its great building.** Kath (caps), Nelor and Nir (cliff) had none: the ground chosen could not be
   reached by a street, or a street's bed cut it into a cliff, and the plan dropped the building without a word. Now the
   city is laid again with that building on other ground, up to three times (`CityLayouts.GreatLays`), until a major road reaches it. A city that kept
   its building is laid once, as before.
2. **A great building stands 15 m or more** (`CityLandmarks.GreatLeast`; 12 m afloat), each in its own guide's words: the
   fire temple's pillars, the queen cap's stem, the brow house's watch mast, the gannet hall's stepped white front.
   The salt store, tide temple, wool hall, rib hall and flagship already did.
3. **A second landmark for the side that sees none** (`CityLandmarks.Lay`, `CityPlanRules.second`): where over 15% of the
   streets, or the quay, the market or a gate, see none, the building named by the city's rules goes where the most of the
   blind places see it, up to four of them: on a plot left open, else on free ground by a street. No street, square or
   house moves. The plume watchtower, the rope lift house (raised from 7 to 13 m), the cap tower (in the kit, never laid
   before), and two new recipes: the salt city's cistern tower and the stilt city's spoke bell.
4. **No street was turned and no house lowered or moved:** the first two steps brought five kinds of
   nine under 15% on every seed or all but one; what is left is said below, and a turned street would move whole plans.

## Not mended

- **Chalk is as it was.** Its hall stands at its guide's height and its two windmills are the user's ruling (C129). Tried
  and not kept: a third mill mends Sagorith (27 to 19% see none) and finds no seat that helps Tonos or Wolo; the hall 8 m
  higher takes Sagorith to 24% and Tonos to 18%. Tonos's gate and two of Sagorith's four see none.
- **Bone, the city in play, is as it was:** 3 to 12% see none; one gate of three in Rik and in Mawas sees none.
- **Nir** (cliff 4) wraps round a ring of hills: 24% see none, and its quay's landing. **Kar** (cone 5): 20%, its outer rim.
  **Marith** (giant 3): 19%, its far flank; the giant's guide names nothing tall to add.

## What it costs, and what was proved

Laying a city that adds a landmark takes about 1.5 s more of a worker's time (Kekil 7.8 to 9.5 s, Niri 11.1 to 12.6, the
whole tool run); one laid again, as Kath, twice as long. The bone city's is unchanged. No kept print changed: the plans
of Rik, Mawas, Tonos, Sagorith, Per and Magoth (hulks) are the same to the byte (`planexport`). The kinds not yet in the
game fail 11 of the city tests when `CityPlanTests.ThemesInPlay` lets them in, the same 11 with the same words before
and after this change.
