# How to make a city

For somebody who has never done it. You write one file and look at pictures. You write no code, as long as the city stands on a sort of ground that is there already: hills (chalk), a steep mountain (cone), mud and tide (stilt), tidal flats people have diked (salt), a shore where whales lie (bone), a steep face out of the sea (cliff), or ground that may not be cut (giant).

You need: a kit (its houses, squares and people) that exists, a machine set up as `tools/sky-bench/README.md` says, and a quarter of an hour.

1. **Read the city's guide** in `docs/design/cities/<city>/`: who lives there, what they make, what is done only there. Say in one line how its people build on their ground. That line is the city.
2. **Begin from the nearest recipe:** `node tools/cities/make-city.mjs <kind> --new --theme <kit> --from <kind on the nearest sort of ground>`. It writes `unity/Assets/Resources/CityRecipes/<kind>.json` with the new kit's own houses, great building, trades and street things in it, so no name is wrong at the first try, and it lays at once. A wrong kit is answered with the list of them. Then change `name` and `land`. Every value has a default; `CityRecipe.cs` says in a line what each is and between what it may lie.
3. **Say why.** Each district needs its reason, and each main way. If you cannot say why the market lies there, the planner cannot find the place. Words in braces are filled in from the land: `{deep}`, `{shut}`, `{high}`, `{over}`, `{seen}`, `{stream}`, `{wind}`, `{lee}`, `{wet}`.
4. **Lay it on several islands, with no pictures** (half a minute):
   `node tools/cities/make-city.mjs <kind> --no-pictures --seeds 6`
   A mistake in the recipe is told with its line and what may stand there. The best island is named: put its number in the recipe as `seed`.
5. **Make the sheet** (a minute): `node tools/cities/make-city.mjs <kind>`, then open `tools/cities/build/<kind>/sheet.jpg`.
6. **Look at the pictures, not the plan.** Go through all twelve at full size and write down what is wrong in plain words. Then the table: whatever is not `ok` says what and where. Change the recipe, make the sheet again. Five rounds.
7. **Hold the grey plan** (`plan.png`) beside the other kinds'. If a stranger could take it for one of them, it is not done: go back to the line of step 1.
8. **Beside today's city:** add `--today`, then `python3 tools/cities/pairs.py tools/cities/build/<kind> <picture.jpg>`.
9. **Ask whether the game can use its island:** `dotnet run --project core/Experiments/E1794 -c Release -- stands <kind> 24`. The game has another wind than the bench. Take a `seed` that says `taken` and `slip` there and has nothing wrong in step 4 too; then `... -- choices 1` writes the islands handed out with the game again.
10. **Before you push:** `dotnet test core/Tests.Freshcity` asks every recipe in the folder what it promises.

## What grew there first

`-life-first` (#1807): add `--life-first` to `make-city.mjs`. A recipe on one of the eight grounds there are gets its growth, old trees and tracks from that ground's table (`FreshCity/LandLife.cs` and the files `Life*.cs` beside it); a new ground needs a table of its own, its plants (`LandPlan/PlantRulesLivingKinds.cs`) and its tones (`IslandMaker/IslandGroundCoversLiving.cs`). `dotnet run --project core/Experiments/E1792 -c Release -- life-kind <folder> <kind>` says which places lie where they do because of it: three at the least. A city that is tight on its islands may name others for this switch, `land.standsAlive`, from `stands <kind> 40 -life-first`. A town's recipe says what grows where its way out goes with `"seeks": "wood"` in its `town`, and names a way laid only with this switch with `"afterLife": true`; every town should have two places that lie where they do because of what grew (`LifeAndGravelTests`).

## A town of a city

A town is a file `unity/Assets/Resources/TownRecipes/<city>-<word>.json` that says only where it differs from its city's recipe: its `name`, two or three `districts` (`market` and `old core` it must have), 40 to 70 homes, its `ways`, its `trades`, its chief building (`great`), and `town`:

- `by`, its reason: `ford`, `spring`, `quarry`, `shore`, `pass`, `channel` or `firmground`. No two towns of a city take the same.
- `least` and `most`, how far from the city's market; `room`, how much level ground it wants; `thing`, what of the kit stands where it came to be.

Its ways may go to three more places: `quay` is where the road comes in, `city` where it leaves the city, `thing` its reason. `node tools/cities/make-city.mjs chalk --town ford` makes its sheet. `dotnet run --project core/Experiments/E1794 -c Release -- towns chalk ford,quarry 21,18` says how they fare on several islands under the game's wind. After it stands: `... -- choices 1 26`.

## What makes a kind its own

Set these before the small numbers; they are what the grey plan shows.

| Value | What it does | Who uses it |
|---|---|---|
| `market.square`, `great.square`: `shape` with `length`, `wide` | the square's own outline: a wedge, a flight of broad steps, water between decks, a closed yard | all but bone |
| `landing`: `shape`, `length`, `wide` | the landing, long along the shore | all |
| `market.hall` | whether a great roof stands in the market | off in cone, stilt and giant |
| `ground.rows` | rows along the slope or straight up it | cone |
| `land.body`, `ground.by`: `ropes`, a way `"by": "spine"` | the game's own body in place of an island; nothing cut or raised, rows of houses along ropes down both sides of one walk along its back | giant |
| `market.middle` | a building of the kit in the middle of the market | giant |
| `ground.by`: `dikes`, `boards` | `dikes`: a grid of raised dikes with a pan between every four; `boards`: decks over the mud | salt, stilt |
| `land.whales`, a way `"by": "spine"` | whales on the shore before anybody comes, the main street under the greatest | bone |
| `land.face`, `brow`, `foot` | the island goes up from the sea as one bare face: how steep, how high, behind how broad a foot | cliff |
| `terraces.storey`, `houses.above` | galleries by height, one every so many metres; the lowest a home stands | cliff |
| `ground.rock`, `things.edge` | what is behind a cut is living rock and not a wall; what is stood along a drop | cliff |
| `land.caps`, `ground.by`: `footings` | great caps grown where it is wet, sheltered and old before anybody comes, a ring lane and houses round each; nothing cut, each house on its own footing | caps |
| `above` | a second level: how high its decks hang, how wide, how long a bridge may be, how far one walks to a stair, how many homes hang there | caps |
| `things.stalls`, `stall`, `shade` | rounds of stalls in a market without a hall, and what grows between them | caps |
| `land.stands` | the seeds of the islands the game can use, so that a new world looks among no others; from `stands <kind> 40` | caps |

## What to change for what you see

| You see | Change |
|---|---|
| too few homes | `ground.wallHigh`, `terraces.steepest` up, or `terraces.oneRow` down |
| terraces with nobody on them | `homes` of that district up |
| houses far apart where it should be crowded | `apart` of the district down, `terraces.coreRow` down |
| streets too broad | `streets.mainHalf`, `rowHalf`, `laneHalf` (half the width; people need 1.7 between houses on boards) |
| a stair too steep | another seed, or `great.most` up so that the way is longer |
| the great building hidden, or in the wrong place | `great.seen`, `great.height`, `great.faces` up |
| the city hidden from the sea | another seed: the table says how much of it a boat sees |
| a thing in purple blocks | the kit has not got it; the recipe's `things` should name what it has |

**When it cannot be done by a recipe:** ground of a new sort needs a rule. Put it in a class of its own beside the planner's steps, as `Stairways` and `TideFlats` are, ask it by a value of the recipe, and give it a test. Which kinds need which: `docs/research/looks/city-recipes/the-rest.md`.

## A city that floats

The city of old ships has no ground, so it has a planner and a recipe of its own (`Resources/HulkRecipes/hulks.json`). The command is the same: `node tools/cities/make-city.mjs hulks`, with `--seeds 6`, `--no-pictures` and `--today` as above. A recipe with `tiers` in it is one of these. `HulkRecipe.cs` says in a line what each value is.

| Value | What it does |
|---|---|
| `tiers` | the rows of ships, from the weather side to the lee: whose they are (`fine`, `lived`, `halves`, `gutted`), the row their sterns open on, how long, and why they lie there |
| `street`, `through` of a tier | where the main street crosses it; whether it runs through a dead ship |
| `masts` of a tier | how many of its ships still carry one. Few, or the great ship no longer stands over them |
| `yards` of a tier | berths kept for everybody: `green`, `play`, `gardens`, and how far along the row |
| `water` | how deep, and how much swell the place may get. Over about 1.3 m planks tear |
| `pack.crest`, `half`, `ragged`, `lanes` | how round the rows are, how long, how unlike their ends, how often a lane |
| `basin` | the quiet water for small boats |

If the table says that ships lie across the swell, take another island: the sea there comes from two sides.
What it is and what is weak in it: `docs/research/looks/city-of-hulks/README.md`.

## A castle town

A lord's castle, his road and a walled town have a planner of their own too: two walls with gates and moats, a road that must climb, alleys under the houses. Its recipe is `Resources/CastleRecipes/castle.json`; `CastleRecipe.cs` says in a line what each value is. `node tools/castle-town/make.mjs` lays it and makes its page. The lines of its streets, walls and shore are given in the recipe, not found on the land: another island wants other lines. What it is: `docs/research/looks/the-castle-town/README.md`; the code: `unity/Assets/Boat/Scripts/CastleTown/CLAUDE.md`.
