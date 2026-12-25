# C67: a bone city nearest the start, the passage to it, and a hurried passage through dawn and dusk

The owner's answers, 2026-11-28 (`docs/work/RULINGS.md` on `u1-sailing-test`, "The bone city, walked in pictures"):
"Put a bone city near the start"; a hurried passage: "No stops at dawn and dusk". This is the core half (no Unity):
C65's first part (C65.1, the passage printed) and the rule that makes the city nearest the start a bone city. Built on
`7f4a4f3c` (`integrate/core-waiting-2026-11-29`) with `task/C65-sail-to-the-city` merged in, with .NET only.

## In short

- **Seed 1's Rik is now a bone city.** It stays where it was (21.8 km from home, 20.9 km from the starting island at
  bearing 327, the same island, the same quay's end); only its kind changed, chalk to bone. The other four cities of
  seed 1 and every city of every other seed are as they were.
- **Its plan is laid by the bone city's rules, as Mawas's is:** 336 people in 223 homes, a rib wall 1,688 m long with
  4 gates and a coastal tower at both flanks (one on a 32 m sea cliff), 5 play greens, 92 open plots, every bone
  works laid. Its name is still Rik: a city's name is the world's, made from the island's key whatever its kind
  (`CityNames.For`), so there is no other "bone naming" to give it.
- **Chalk's worked example is now seed 6's Tonos** (18.9 km from home, the nearest city on its world as Rik was; 182
  homes, a bank with four gates), in the crowd, evening, shore and furnishing tools and their tests. Seed 15's Fapa was
  tried first and misses four checks Rik passed (houses for all its people, a workshop row, its great building on a
  major road, a way round for everyone in the crowd), so it was not taken. The chalk guide (`docs/design/cities/chalk/`) says so
  at its top; its pages about Rik describe the chalk Rik before C67.
- **The passage is printed** by `dotnet run --project core/Islands -c Release -- passage [seed] [kind] [--hours]`:
  20.69 km by sea from off the starting island, bearing 327, one straight leg of open sea. In the world's own wind,
  which is light on this way, the raft takes 620 real minutes plain and **276 hurried** setting off at the start's hour
  (157 to 316 for other departures), the ship 252 and 108; far more than C65's 45 to 60 (section 3).
- **A hurried passage no longer stops at dawn and dusk** (`Hurry.StopsFor`, core, tested); it still stops for land,
  weather and danger, and four times stays the top. Taking the now-dead dawn-and-dusk check out of `Hurrying` (Unity) is
  written out for the PC builder in section 5.

## 1. The rule, and why this one

`WorldSites.Make` gives the five cities their kinds by `CityThemes.Assign` (the giant's city the giant's, the hulks'
where the ground fits, the rest by the greatest fit, nearer home first, no kind twice). C67 adds one step after it,
**on the game's own seed only** (`WorldSites.GameSeed`, 1):

> `CityThemes.NearestTakes`: the city nearest home that is not the giant's or the hulks' becomes the bone city
> (`WorldSites.GameSeedsNearestCity`); if another city held bone, it takes the nearest city's old kind (the two trade).

Why this rule (the least change):

- **Only the game's own seed.** On seeds 1 to 20 the nearest city is chalk on 14 of them (the downs are near home on
  most worlds; `themes 1 20`), so the same rule on every seed would change one or two cities on nearly every world,
  Mawas among them (on seed 13 the nearest is the cone's Rar: it would become bone and Mawas cone), and most of the
  kept table's chalk and bone rows. On seed 1 alone it changes one city.
- **A trade, not a new fit.** Laying the kinds again by the fit with Rik held out could move another city's kind (the
  greedy fit's order); trading after the fit can change at most two cities, and on seed 1, which has no bone city, it
  changes only Rik.
- **Not the giant's or the hulks'.** The giant's city is on the giant's back by rule; the hulks' needs the reef that fits
  it. Neither is Rik.
- **The island, its place and the quay stay.** Rik's island (Green downs, Large Rolling, 620 m) and its quay's end
  (-10,885, 18,478) are the same; the bone city's plan is laid on the island's own ground.

Tests (`core/Tests.Islandmaker/GameSeedCityTests.cs`): the trade, the hulks passed over, a nearest already bone left alone; seed 1:
Rik bone, the other four as the fit gives them (Per giant, Niras cone, Magoth hulks, Fan cliff); seeds 2 to 20: every
city as the fit gives it (long); Rik's plan laid as Mawas's (long).

## 2. Rik, the bone city of seed 1, beside Mawas

From `citytable`, `households`, `walls`, `open` and `furnishing` (core/Islands) on the branch; Rik as chalk from the
same tools at `f745f778` (before C67).

| | Rik (bone, seed 1) | Mawas (bone, seed 13) | Rik as chalk, before |
|---|---|---|---|
| homes (buildings) | 223 | 296 | 224 |
| households | 223 | 296 | 224 |
| people | 336 | 454 | 339 |
| homes of more than one household | 0 | 0 | 0 |
| house plots laid, built, open | 330, 223, 92 | 407, 296, 92 | 272, 224, 32 |
| open plots' uses | 40 garden patch, 29 yard, 23 bone midden | 37 garden patch, 32 yard, 23 bone midden | 10 drying green, 9 kitchen garden, 8 apple garth, 5 hurdle fold |
| play greens | 5 | 6 | 5 |
| the wall | a rib wall, 1,688 m, 1 run | a rib wall, 1,520 m, 1 run | a bank and ditch, 1,562 m, 1 run |
| gates (on the land side) | 4 (4) | 4 (2) | 3 (3) |
| piers | 9 | 8 | 7 |
| towers | 2: one carried 62 m down to the water, one on the top of a 32 m sea cliff (28 m over the sea, 2.5 m back from its edge) | 2, both carried down to the water (76 and 48 m) | 2: one on the cliff top (29 m over the sea) |
| turrets | 0 | 0 | 0 |
| homes outside the wall | 18 | 42 | 24 |
| works | spine slip, try-works, baleen screen-house, oil store, kelp drying racks, bone store, bone garden, fish landing | the same | shipyard slip, tithe barn, loom hall, windmill, tannery, tar shed, warehouse, burial ground, fish landing |
| buildings by type | 167 rib houses, 56 kelp huts, 12 workshops, a rib hall, an inn and the rest one each | (C61) | 168 flint houses, 56 lean-to cottages |
| roads: major, minor, lane (m) | 1,809, 8,156, 19,756 | 1,903, 3,750, 7,252 | 1,277, 2,745, 20,035 |
| street furniture | 144 (73 lamp posts, 29 benches, 16 bollards, an inn lamp) | 145 | 115 |
| working; at the big works; at home | 303; 27; 50 (17%) | 409; 60; 81 (20%) | 305; 31; 36 (12%) |
| materials (the plan's words) | walls of chalk, frames of oak, roofs of wildflowers, panels of hawthorn, footings of sarsen | the bone city's own | the same as now |

The plan from above (`walls 1:bone --png`): [bone-seed1-plan.png](bone-seed1-plan.png): the wall white, its towers
magenta, its gates red; the quay and the waterfront's moorings green.

Its people (`crowd 1:bone 13:bone --out docs/design/studies/C67`): at noon [bone-seed1-noon.png](bone-seed1-noon.png),
the day strip [bone-seed1-day.png](bone-seed1-day.png), the counts [crowd-bone-seed1.md](crowd-bone-seed1.md);
Mawas's the same run beside it ([bone-seed13-noon.png](bone-seed13-noon.png), [crowd-bone-seed13.md](crowd-bone-seed13.md)).

| at noon | Rik | Mawas |
|---|---|---|
| out of doors | 318 of 336 (95%), 267 on a street | 428 of 454 (94%), 358 on a street |
| at work | 212 | 263 |
| at a home craft before their door | 53 (33 net, 15 cord, 3 quern, 2 basket) | 104 |
| playing (children on the greens and open plots) | 27 | 34 |
| the most on one street | 26, Popa Lane | 28, Hata Road |
| in the sea, in the wall, inside a building, over the day | 0, 0, 0 | 0, 0, 0 |

**What the owner would see that differs from Mawas:**

- **The ribs pack close.** On Rik's broad, gentle downs the bone layout's rib streets run as many long arcs a few
  metres apart (8.2 km of minor streets and 19.8 km of lanes, against Mawas's 3.8 and 7.3), with a knot of them by the
  quay in the south. Perinen (seed 3's bone city, 71.5 km of lanes) does the same; Mawas, on a narrow crescent, does
  not. It is the same rule as Mawas's, not a fault of C67, but it is the first thing the picture shows: question 1.
- **The island is green downs, not a whalefall.** The ground, its grass and its chalk cliff are the downs'; the plan's
  material words are the downs' (chalk, oak, hawthorn), since a city's materials are always its own island's biome's
  (C30). In play nothing draws them for a building the bone kit has a recipe for (`plan.materials` only colours the
  plain blocks, `CityHouses`), so the houses, wall and towers are Mawas's bone: question 2.

## 3. The passage (C65.1)

`dotnet run --project core/Islands -c Release -- passage 1 bone --hours --speeds <file>` (core/Islands/PassageTool.cs,
core/World/Passage.cs; tests `core/Tests/PassageTests.cs`). The full print: [passage-seed1.md](passage-seed1.md);
Mawas, seed 13, the same: [passage-seed13.md](passage-seed13.md).

**The way** (seed 1, Rik; checked, printed by the tool):

| from | straight | bearing | by sea | legs | islands passed within 600 m of their reach |
|---|---|---|---|---|---|
| the starting island's middle (559, 895) | 20.92 km | 327 | 20.69 km from (415, 1075), 180 m off its shore | 1: a straight line clear of every island's ground shoaler than 3 m, 120 m off | home, the starting island |
| the village's dock head (159, 325) | 21.19 km | 329 | 20.91 km from (15, 575) | 1 | (home, the starting island) |

To off the quay's end: (-10,835, 18,445), 60 m out from the quay's end (-10,885, 18,478) along its seaward
(0.84, -0.54); the same quay's end as the chalk Rik's. C65's grid way (22.70 km) ran long by the grid's steps; drawn
straight between its turns it is one straight leg.

**Sailed, setting off at 7:00 of a new world** (the start's hour; checked: printed by the tool; the speeds are the
core's, the minutes inferred from them):

| boat | km | plain, real min | hurried now, real min | hurried before C67 | land stops | weather stops | dawns and dusks passed (each a stop before C67) | wind level met | made no way |
|---|---|---|---|---|---|---|---|---|---|
| the raft | 20.69 | 620 | **276** | 285 | 1 | 36 | 62 (40) | 0 to 3.6, mean 0.5 | 86 min |
| the village canoe | 20.69 | 721 | **313** | 323 | 1 | 41 | 72 (42) | 0 to 3.6 | 100 min |
| the ship | 20.69 | 252 | **108** | 112 | 1 | 15 | 25 (14) | 0 to 3.6 | 38 min |

**Setting off later** ([passage-seed1-departures.md](passage-seed1-departures.md)), the raft plain and hurried:
2 h after 7:00, 725 and 316 min; 4 h, 703 and 306; 8 h, 545 and 230; 16 h, 387 and 157. The ship: 451 and 200 to
229 and 94.

**Mawas, seed 13** (for comparison, [passage-seed13.md](passage-seed13.md)): 102.88 km straight at bearing 77, 105.47 km
by sea in 12 legs past seven islands; the raft 2,276 min plain, 1,228 hurried, 126 stops; the ship 1,280 and 710.

What it says (inferred):

- **The passage is far longer than C65 estimated** (144 to 184 min plain by raft, 45 to 60 hurried). C65 took the
  raft's kept speed in a fresh wind (level 2, 4.0 to 4.7 knots); the world's own wind along this way is mostly light:
  level 0.5 on the average for the raft's passage, a fresh wind only in its first two world hours, and calm (no way
  made) for 86 minutes of it. The raft makes good 1.1 knots on the average. The speeds below level 1 are not measured:
  the tool takes them in a straight line from nothing at level 0 to level 1's (`PassageTool.SpeedOf`), so the light-air
  minutes are an estimate.
- **The hurry is held back by the weather, not the light.** Of the raft's 276 hurried minutes most are sailed at the
  plain pace while a weather's first signs are within their lead (36 stops, one every 8 real minutes); without them the
  passage would be about 155 min hurried. Dawn and dusk, before C67, added 40 stops but only 9 minutes: the owner's answer
  takes away the interruptions more than the time.
- **The way is open sea.** One land stop, at the end, the harbour within `Hurry.Ahead`; nothing else within 600 m.
- **The canoe's speed at level 3 and 90 degrees (0.69 knots) stands out** against 4.37 at 75 degrees and 5.73 at 135:
  the village canoe across a strong wind likely lies over or ships water in `SailsAt` (not looked into here).

**How it is sailed** (`Passage.Sail`): the way is walked in 10 s steps of the world's time; the wind is the world's own
where the boat is (`CrossingSea.At`, read every 60 s); the speed made good is the boat's speed off the wind at that
level from the core's own sailing (`QuickRun.SailsAt`, every sail set and steered, at wind levels 1, 2 and 3, between
them in a straight line), beating where the way lies closer to the wind than the boat sails (`Passage.MadeGood`: the
best of each angle's speed times the cosine to the way). Hurried, the world runs at 4 times except where a reason
stops it: land or a reef within `Hurry.Ahead` at the speed made good (`Hurry.LandAhead` on every island's ground), or a
weather's first signs within its lead (as `Hurrying.Signs`, every 10 s), each stop costing 6 s of real time (the fall,
the crew standing and sitting again, the rise). "Before C67" adds a stop at every dawn and dusk. The start's gust, the
hull touching, tipping and water aboard are not sailed (they are the boat's and the crew's, not the way's).

## 4. The hurry's dawn and dusk (core)

`Hurry.StopsFor(Why)`: `None` and `Light` are no reason to stop; `Step` asks it. Tests (`HurryTests`):
`DawnAndDuskPassWithoutStoppingAHurriedPassage` (ten seconds of `Why.Light` at the top: still at 4 times, nothing
stopped, nothing held), `EveryOtherReasonStillStopsItAndFourTimesStaysTheTop` (warning, land, touched, tipped, water each
drop it to once and hold it; `Hurry.Top` is 4). Passing time while resting (L16, `PassingTime`) still stops at dawn
and dusk: the owner's answer is about a hurried passage.

## 5. What the Unity half must do

1. **`unity/Assets/Boat/Scripts/Play/Hurrying.cs`, `Why(Boat boat)`:** take out `bool light = Hurry.LightTurns(hourWas,
   hour); hourWas = hour;` and the `hour` it reads, and end with `return Hurry.Why.None;` in place of
   `return light ? Hurry.Why.Light : Hurry.Why.None;`; take `hourWas` out of the fields; in its top comment take out
   "dawn or dusk" from the reasons. Then in `Play/Hurry.cs` take out `LightTurns`, `Crosses` and `Why.Light` (keep
   `Dawn` and `Dusk`: `PassingTime` reads them), `StopsFor` becoming `reason != Why.None`, and in `HurryTests` the
   `LightTurns` lines and the `Why.Light` test's steps. Until then nothing changes in play but a little dead code: the
   core already lets `Why.Light` pass. Proof: `node tools/measure/play/hurry.mjs` across a dawn with no `HURRY stopped`
   line for the light.
2. **`-city-at chalk:1` now finds no city** (seed 1 has none); `-city-at bone:1` lays Rik. The city's scene's default
   (`bone:13`, Mawas) is unchanged. The arrive guard's `city@-11471,18858` is still Rik's middle.
3. **The generated islands on seed 1 change with Rik's kind:** Rik's island is shaped by the bone city's plan (its
   levels, harbour, wall and ways), and the towns of its region take after a bone city (`TownPlans`'s fading rule). With
   generated islands on for everyone (the owner's answer, a Unity task), the sea game's kept numbers and golden views that
   reach Rik's region move with it, on top of the switch itself.
4. **C65.2 (Rik in the city's scene)** now lays a bone Rik with the bone kit's recipes (houses, wall, towers, paving),
   not C39's plain chalk blocks: walk its kinds into (`city-kind`'s list for bone), its wall, its two towers (one on a
   cliff top), and weigh it beside Mawas. The PC builder's rooms and light work on the bone city's kit applies to it as
   is.

## 6. What this changes in C65's later tasks

- **C65.2:** Rik is bone, not chalk; the question "Rik reads as plain blocks with no wall" (C65's risk table) is gone;
  the triangles and MB to weigh are a second bone city's (about Mawas's, 4.8 M triangles, to be measured).
- **C65.3 to C65.5:** unchanged in shape; the passage's minutes to judge C65.5 against are section 3's (within 15%), and
  its `HURRY stopped` lines should show no stop for the light.
- **C65's estimate:** the "two to three rounds more for a bone city on seed 1" are partly done here (the rule, the plan,
  its numbers); the Unity half (walking Rik's kinds, its wall and towers in the scene) stays one round, inside C65.2.
- **C65's sailing times** (its section 3: the raft 45 to 60 min hurried) were the kept fresh-wind speeds; in the
  world's own wind they are 157 to 316 min hurried by raft and 94 to 200 by the ship (section 3). C65.5's measured
  passage should be judged against these, for the same departure.
- **C65's risk "the raft cannot make Rik's bearing"** does not arise: the wind on this way is mostly from the south-east
  to south, abaft the beam for a passage to the north-north-west (135 to 180 degrees off). The risk that does is light
  air and weather signs.
- **C65's question 1** is answered (a bone city) and **question 3** is built in the core.

## 7. The 36 cities before and after

`citytable`, `households`, `walls`, `open` and `furnishing` over the 36 (`FurnishingTool.Chosen` as it was, with seed
1's chalk city read as seed 1's bone city after), before (`f745f778`) and after (this branch), compared line by line:

- **Changed kind:** Rik (seed 1), chalk to bone. Its row in every table changes (section 2), and the theme sums of
  `furnishing` move with it (bone 579 to 723 pieces, chalk 438 to 323).
- **Changed plan:** Rik, and two other bone cities a little, by a fix C67 needed. Rik laid two rib houses whose ground
  a back lane's bank, laid after them in an infill round, had turned into a cliff (a 2 m step at the house's edge;
  `CityPlanTests.NoPlotInTheSeaOnACliffOrAcrossAStreet` failed on Rik). `CityLayouts.OffCliffs` now takes such houses
  out, the houses are filled in again (`Infill`, up to `InfillRounds` times) and a last sweep follows, before `Houses`
  leaves its spare plots open. Perinen (seed 3) and Nelo (seed 15) had the same fault unseen (no plan test lays them):
  their homes, people, walls and greens are as before; only who works where moves (Perinen at the big works 94 to 95,
  at home the same 75; Nelo at the big works 36 to 39, at home 27 to 30) and Nelo's lanes 13,708 m to 13,722. Mawas and
  the other 33 are unchanged. No plot of Rik, Perinen, Nelo or Mawas stands on a cliff now.
- **The other 33:** the same in every column of the five tables but one: `walls`' "plan ms (settle)", the processor time
  of laying the plan, which differs on every row between any two runs.
- `households`' sum: 10,042 people in 6,675 households and 6,258 homes before, 10,039 in 6,674 and 6,257 after (Rik's
  3 people and 1 home fewer as bone).

The kept lists: `FurnishingTool.Chosen`, `ShoreTool.Seeds` and `CityShoreTests` take seed 6's chalk city (Tonos) for seed 1's
(four chalk cities still; the 36's tables in this section were made before that change, with seed 1's city in its row),
`WallTool.Chosen` adds seed 1's bone city (`CityShoreTests` keeps four of each kind, so not there); `CityWallTests`' walled,
outlying and cliff-topped lists take seed 1's bone city where they had its chalk one, and seed 11's chalk Ken as a
chalk cliff-top tower; `CrowdTests`' two long cases run Mawas, Rik and Tonos (the great building's evening held at Mawas's kept 5, and at
least one for any other bone city: Rik has 2); `CityHouseFormsTests` takes Tonos for seed 1's city 3; `TalkCityTests` and
`PeopleCityTests` read seed 1's nearest city by `WorldSites.GameSeedsNearestCity`.

## 8. Kept numbers that move

- **The economy's:** none. Its model places (`EconomyTests`, `PlayedCrewTests`: home, "Rik", the downs, the cove, the
  harbour) are by kind of settlement, not by a city's kind, and the economy does not read `WorldSites`' kinds; its tests
  pass unchanged.
- **The walls':** Rik's row (section 2); no other city's; no test held the chalk Rik's numbers (they were printed in studies C52 to C60,
  which stay as they were written).
- **The people's:** Rik's 339 people become 336; the 36 cities' sum 10,042 becomes 10,039; Perinen's and Nelo's
  workers move a little between workplaces (the cliff fix, section 7); the crowd's Rik rows
  (K33's study) are a bone city's now (section 2).
- **The Editor's kept answers** (`core/Tests/editor-numbers.txt`): none name a city's kind; unchanged.

## 9. Questions for the owner

1. **Rik's rib streets pack close on its broad downs** (the plan picture): keep it as the bone rules lay it (Perinen
   does the same), or space the ribs out where the island is broad (a change to the bone layout that moves Perinen and
   Nelo too)? Recommended: look at C65.2's pictures of Rik first.
2. **Rik's island stays green chalk downs** under a bone city (the houses, wall and towers are bone; the ground, its
   plants and the plan's material words are the downs'). Keep it, or make the game's seed's bone city take the bone
   city's own materials and ground? Recommended: keep it for the first sail-in; a whalefall's ground is a larger change
   to the island maker.
3. **The passage is long:** by raft about 2.5 to 5 real hours hurried, the ship 1.5 to 3.5, because the world's wind on
   this way is mostly light and a weather's signs hold the hurry back about one minute in four. Is that the passage
   wanted, or should the hurry's top, the light-air speeds or the weather's signs while hurried be looked at?
