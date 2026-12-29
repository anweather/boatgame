# The cities joined, for a build on the PC (#1794, brief 507, part A)

`batch/cities-joined`: develop (267018cf3), the squares and the recipes (`feature/city-recipes`, 906663806) and the ground of all cities (`feature/cities-ground`, bd4f378bf).
**No Unity was here: nothing below was built, walked or timed.** Today's planner lays the cities; the new one (land first) is in the code and nothing in the game asks for it yet.

## Start the game with

- **Chalk (Tonos):** `-city -city-at chalk:6 -paved-streets -squares-lived-in -chalk-houses`
- **Any other city:** `-city -city-at <kind>:<seed> -paved-streets -squares-lived-in -city-houses-whole`
- **In the world, all of them:** `-paved-streets -squares-lived-in -chalk-houses -city-houses-whole`

All four are off without being asked for. Everybody in one game needs the same: they change where ground and houses are. `-town-nights` (the cities' own evening light) is on in a build.

## Look at

| Where | What |
|---|---|
| `chalk:6`, the market from the fountain, at noon and at seven | the full square: walk under the houses, stalls with goods, warm lamps, a few people out in the evening |
| `chalk:6`, up by the wool hall | the small square with the Haho Stone: is it a place? |
| `chalk:6`, the main street up from the water | houses stand at the street's height, flags, kerbs, field walls on the slope |
| `stilt:26`, the five views the user circled | level boards from post to post, worn earth beside them, no torn grey ground |
| `hulks:6`, the market | decks lashed together, a rain sail, stalls |
| `bone:13`, a side street | flagged middle, worn earth with a ragged edge, steps at the doors |
| `cone:13` and `cliff:13`, any stair | landings, rails; some still begin with too high a step |
| `giant:13`, `caps:6`, `grid:9`, the market | the same worn ground, each city's own stuff |

## Must be timed

1. Frames in the markets of `chalk:6`, `cone:13` and `cliff:13`, with the switches and without. The fine ground is 380,000, 486,000 and 418,000 triangles, over the 250,000 allowed.
2. The wait for a city, and any stop as it comes up: paving's colliders, the first straw and flint, and the stilt town's 1,857 small meshes of loose bits.
3. After dark in `chalk:6`'s market: lamps, panes and flames.
4. The cloud on home's peak, and the cloth on the sleeping hill (`-sleeping-hill`): two branches had changed that one shader, and it was put together by hand here.

## Checked

- All 78 assemblies compile for the Editor, a Windows and a Mac player, and the 20 shaders the join touched, for Windows and the Mac.
- Unity's older compiler takes the four shaders put together by hand or moved (peak's cloud, tone curve, beam, still water).
- The lint ends "no errors", after the numbers below were written down.
- **In full:** the core's tests of the fresh city (53), city kinds, kit (221), wing, dark places, people, light, base, faces, climate, far view, player (822), land plan and sky (760).
  **City, street, square, paving and kit classes** of the island maker (833) and the worn streets, trodden places and storm walks on raised islands (68). All pass now but the three named below.
- **Home and the isles near it are the same to the bit as on develop** (kept prints of seeds 1, 2 and 3). The twenty great cities are not: briefs 495, 502 and 503 changed today's planner. Their prints were taken again.
- The other core projects were built and not run. The whole island maker's set, the long tests (but for the cities' prints) and the tools that draw were not run.

- **The tools' own tests** (1,242): 22 were red, all but three of them on the cities' branches already; ten are mended (four pages made again from the game's shaders and rules, a page's hand-over of the air, git's lists too long for a buffer, lists of modules). Left, twelve:
  `see.mjs` has no door to the new pages; 5 page files hand out no shaders to the check; shaders of the deep and the cave still compile twice for what never changes; three tools start the game without its save folder;
  paths of docs and tools that are named and not there; two C# files the page's turner no longer takes (`PaceKept`, `Learnt`); the diver's rules on the walking page are an older copy (made again, the page gives NaN).
  The walking page's clouds must be made again on a machine with the Vulkan tools: `node tools/walk-page/clouds.mjs`.
- **Four test classes no project listed had never run.** They do now: 25 pass, one is red (`TheRowStandsUnderAWallBesideTheWayWithOnePegFree(90210)`, the island of pools, off).

**The tests known red:**

| Test | Now |
|---|---|
| `OnlyTheChalkCityIsPavedSoFar` | gone: 503 took it out, for every city has a floor |
| `NoCityOnAnyGroundItCanBeLaidOnFallsToTheStandIn` | **mended:** twelve plants had no colour as a dried roof, so such a city's far roofs were a brown stand-in; each has one now |
| `EveryStreetLiesLevelAcrossAndNoGroundStandsAboveOne` (chalk) | kept, with today's count: Toth Street drops between two heights nearer than it can climb, and stands under its ground at 49 points where it was 42; the worst is 2.16 m, as before |
| `FewStreetsSeeNoLandmarkAndTheOnesLaidStandClear` (cliff, seed 1) | left: 5 of 28 streets see no landmark and 4 are allowed; most likely because the streets were moved into their hill after its landmarks were placed (not proved). It is today's planner, which gets no more mending |
| `NoGroundDrawnOverTheSeaOnTheBoneCitysIslandLooksLikeTheSea` | **red, and on `feature/city-recipes` too, though no brief named it:** one spot of 2 m by the bone city's shore is painted as sea bed 0.2 m over the water |

**Mended on the way:** `SeedOneMakesTheKeptIslands` was red on the cities' branches: the islands are the same to the bit, but new empty fields of a plan were counted. Three render passes would have written this machine's path into a build. An experiment and the erosion both had a class `StormHours`; `-paved-streets` was in two lists of what friends must share.

## The 39 files that lay in the base

| To | Files |
|---|---|
| `Boat.Wing`, new | the ten of the wing of sailcloth |
| `Boat.Dark`, new | the twelve of the dark places and their laid light, with their five shaders out of the air's folder. Not in `Boat.Light`: their shaders read the air, and the lights may not |
| `Boat.People` | `HeldFast`, `FirmPlaces`, `SetFree`, `OverTheEdge` |
| `Boat.Faces` | `CavesHere`, `LandOverhead`, `ShutIn`, `HillSwitch`, `FarTownsKept` |
| the lowest who asks | `StreetWind` (climate), `WindTurned` (sea), `SwumPlace` (land), `FairPlace`, `ComesAndGoes`, `ReadWhileNear` (city) |
| stay in the base | `CommandSwitch`, `CitySwitches`, beside the command line |

## Numbers that rose, for the curator to say yes or no to

Nothing here was made longer by the join itself: the cities' branches brought it and their own lists had it.

- **The faces' limit, 1,600 → 1,750 lines** (`bases.txt`): what friends are told of the wing, the chair, the rope, the baskets and the bell came into `Shared`, and four small faces more.
- **`inside-known.txt`,** files over 400 lines, long methods, changing statics, unused: base 0 → 1 file (`CommandLine`, 52 switches more); faces 71 → 85 statics (what is handed in); land plan 7/105/34/7 → 9/115/36/17; city 15/59/81/33 → 16/58/87/46; player 3/10/45 → 5/13/45; sea 42 → 43 and land 81 → 82 statics; unused: games 1 → 3, island maker 156 → 159, sky 10 → 13, land 14 → 15, wing 1. New: the fresh city, 1 file and 15 methods.
- **Built without Unity** (`core-share.txt`): island maker 99.9 → 99.8, sea 51.6 → 51.5, sky 70.1 → 69.6. **Runs in the browser** (`browser-first.txt`): island maker 63.2 → 61.3, land 69.5 → 68.9, save 15.9 → 15.8. The numbers that rose were left at develop's.
- **`health.mjs`** is not on develop, only on `chore/1789-slow-mode-green`. It was borrowed and run on develop and on this branch, and not committed. Its kept list is from before the base was emptied, so the two are set beside each other. Scores, develop → here:

| Module | Score | What moved it |
|---|---|---|
| city | 2.8 → 2.1 | 43,579 → 63,072 lines; reaches out 261 → 398 |
| land | 1.2 → 1.0 | asked from outside 472 → 571 |
| island maker | 4.4 → 4.2 | 157,387 → 181,718 lines |
| land plan | 5.1 → 4.9 | 32,420 → 45,164 lines |
| player | 3.5 → 3.3 | 12,751 → 14,898 lines |
| faces | 6.4 → 6.1 | 71 → 85 statics |
| sky, sea, sound, menu, world | each 0.2 less | more lines, one or two modules more used |
| boats, net, crossing, far | each 0.1 less | the same |
| materials 9.5 → 9.3, talk 7.7 → 7.8, games 9.4 → 9.5 | | |
| new | fresh city 8.3, wing 9.1, dark 9.8 | |

## Two worlds side by side (#1794, brief 517)

**Two players in one world see and stand on the same land,** with `-land-first` off and on. What was red was the test: an island's print counted `IslandPlan.taken` (7136d66f9, the water a city of ships has taken) where it is empty. No island moved, and no kept print was taken again for it.

| | |
|---|---|
| off | seeds 1 to 20 print what develop (23de77597) prints. Seeds 4 and 9 were red on develop itself: their kept prints were old, and ecaba8a0c took them again |
| on | worlds 1, 2, 12 and 26, each with its five cities: a host and a guest asking in opposite orders, a world opened again in one run, two made at once (1 and 2), an island's choice handed out, found, or read back: `TwoWorldsLandFirstTests` |

**Left:** Unity on a Mac beside Unity on Windows was not tried. `KeptCatalogs.Shallow` writes `string.GetHashCode()`, which .NET makes anew at every start, so the core's kept islands with a catalog's thing in them are never read back in the next run; it costs time and changes no island, and Unity's Mono was not tried.
