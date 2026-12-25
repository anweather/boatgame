# C70: a nearer bone city, and a hurried passage only real dangers stop

The owner's answers, 2026-11-28 (`docs/work/RULINGS.md` on `u1-sailing-test`): the sail to Rik was too long, "Both":
a nearer first city and an easier hurry; "Only real dangers" stop a hurried passage; "8x on open sea", easing to 4x then
plain speed as land closes; the first city "about 6 to 8 km from the start". **Later the same day the owner replaced the
last:** "A testing teleport, the map unchanged": Rik at 21 km stays the first city, the 8x hurry that only dangers stop
still stands, and "C70 nearer-island study is kept in reserve and not merged into the world unless the measured passage
is still too long". So this branch **builds the hurry's rules in the core** and **studies the nearer island without
changing the world**: no seed's world or city changes, seed 1's included.

Built on `integrate/core-waiting-2026-11-29` with `task/K37-walk-farther` and `task/C67-bone-city-near-the-start`
merged in, with .NET only.

## In short

- **No island 6 to 8 km from the start takes a great city.** Four islands lie 4 to 10 km from the starting island; the
  only one with its quay in the band is **Tasel** (jungle, Small, 64,000 m2), quay's end 6.81 km at bearing 192 (south
  by west). A bone city laid on it gets 38 homes of 133 wanted, 174 people, no wall (under 60 homes), no spine slip.
  The world's own rules would refuse it three ways (a Small island, 6.2 km from home under the 12 km floor, 27 km from
  Rik under the 30 km apart).
- **The least change that gives a whole bone city there: Rik's island in Tasel's place** (the green downs' Large
  recipe set at Tasel's middle): Rik's whole city, 221 homes of 223, 334 people, a 1,688 m rib wall, 4 gates, 2 towers,
  its quay's end 7.22 km at bearing 186. Growing Tasel itself is not enough: Medium 70 homes of 199, Large 91 of 241,
  each with a wall of 2 gates. Kept in reserve, as the owner said; nothing of it is in the world.
- **The hurry's rules are in the core** (`Hurry`): only a storm's first signs, land or shoals ahead, a boat within
  200 m and something going wrong aboard stop it; an ordinary weather's signs, a change of wind and dawn and dusk are
  told and pass. Its top is 8 times on open sea, easing to 4 between about 3 and 1.5 km of land (at the raft's pace),
  land ahead within 150 m and a minute's sailing stopping it. Play is unchanged until `Hurrying` is changed to match (section 5).
- **To Rik, from 7:00 of a new world, the raft takes 91 real minutes hurried (276 before), the ship 41 (108)**; setting
  off later the raft takes 57 to 109 (157 to 316 before). To Tasel the raft takes 12, the ship 7. With the new hurry,
  Rik itself is about an hour and a half by raft, near the owner's "about an hour".

## 1. The islands 6 to 8 km from the start

`dotnet run --project core/Islands -c Release -- nearer 1 --grown --sail --png docs/design/studies/C70 --speeds
docs/design/studies/C70/speeds-seed1.txt` (core/Islands/NearerTool.cs). The full print: [nearer-seed1.md](nearer-seed1.md).
Each island 4 to 10 km from the starting island's middle (559, 895), laid as a bone city as the island maker lays one
(`IslandMaker.Settle` with a bone order of its own name), the world unchanged; checked, printed by the tool:

| island | biome, size | land m2 | middle km | quay's end km, bearing | homes laid of wanted | people | wall | why the world's rules refuse it |
|---|---|---|---|---|---|---|---|---|
| Pos | jungle, Small | 59,622 | 5.63 | 5.54, 93 | 25 of 263 | 181 | none: under 60 homes | Small; 6.2 km from home; 25.5 km from Rik |
| **Tasel** | jungle, Small | 63,706 | 6.92 | **6.81, 192** | 38 of 133 | 174 | none: under 60 homes | Small; 6.2 km from home; 27.0 km from Rik |
| Sus | mangrove, Tiny | 15,107 | 7.37 | not laid (Tiny) | | | | Tiny; 8.2 km from home; 21.6 km from Rik |
| Raru | jungle, Tiny | 4,020 | 9.34 | not laid (Tiny) | | | | Tiny; 8.5 km from home; 25.9 km from Rik |

The people (174, 181) are more than the homes would hold at about 1.5 a home because a city under 120 households fills
its homes with several each (K35's floor). The best of the band is Tasel (the only one with its quay 6 to 8 km out); it
still is not a great city: 24 rib houses and 14 kelp huts, a rib hall, an inn, every bone works but the spine slip
("no ground in the city fits it"), one play green, no wall. Its plan:
[bone-seed1-Tasel-plan.png](bone-seed1-Tasel-plan.png) (the streets grey, the house plots grey and orange, the works
brown, the quay and the waterfront's moorings green).

**Which nearest fail and why:** every island within 10 km of the start is Small or Tiny (the world gives a city only a
Medium or Large one); none lies 12 km or more from home (`WorldSites.HomeCityBeyondKm`, the world keeps cities out of
home's waters) or 30 km from Rik (`CitiesApartKm`).

## 2. The least change

Kept in reserve, nothing of it in the world; checked, printed by the tool (`--grown`):

| Tasel's island as | radius m | land m2 | reach m | nearest island, m apart | quay's end km, bearing | homes of wanted | people | wall m, gates, towers | homes outside | play greens | works absent |
|---|---|---|---|---|---|---|---|---|---|---|---|
| it is (Small) | | 63,706 | | | 6.81, 192 | 38 of 133 | 174 | none | | 1 | spine slip |
| grown Medium | 278 | 282,537 | 768 | Raru 3,968 | 6.71, 193 | 70 of 199 | 171 | 949, 2, 2 | 0 | 1 | bone garden |
| grown Large | 528 | 1,020,183 | 1,333 | Raru 3,402 | 6.55, 195 | 91 of 241 | 179 | 1,182, 2, 2 | 13 | 2 | bone garden |
| **Rik's island (downs, Large) in its place** | 620 | 1,434,535 | 1,672 | Raru 3,063 | **7.22, 186** | **221 of 223** | **334** | 1,688, 4, 2 | 18 | 5 | none |

Plans: [grown Medium](bone-seed1-Tasel-medium-plan.png), [grown Large](bone-seed1-Tasel-large-plan.png),
[Rik's island in Tasel's place](bone-seed1-Tasel-riks-island-plan.png).

What it says (inferred): Tasel's jungle is steep; grown, its city still lays well under half its homes. Rik's own island
lays the whole city (its plan is Rik's to the house, since a city is laid in the island's own frame from its recipe). If
the owner ever wants the nearer city after all, the least change is, **on seed 1 only**: (1) Tasel's square takes a green
downs Large recipe (Rik's, which would make a twin of Rik's plan under another name, or the downs' Large with another
seed, which lays another plan: to be tried); (2) it is granted a city past `HomeCityBeyondKm` and `CitiesApartKm`, as
C67 passed over the fit for the game's seed; (3) the bone kind goes to it, Rik keeping bone or taking back chalk (two
bone cities on one world is new: a question). Nothing else on seed 1 moves but the towns of the two regions
(`TownPlans`' fading rule), and no other seed changes. The room is there: the nearest island's ground would be over 3 km
off.

## 3. The hurried passage's rules (core)

`unity/Assets/Boat/Scripts/Play/Hurry.cs` (plain C#, built in the core), tests in `HurryTests`:

- **What stops it** (`Hurry.StopsFor`): `Why.Storm` (a storm's first signs within their lead), `Why.Land` (land, a
  reef or a shoal over -2 m within `Ahead(speed)`: 150 m and 60 s at the speed, as before), `Why.Boat` (a boat within
  `BoatStops`, 200 m, `BoatClose`), `Why.Breaking` (something breaking aboard), and as before `Touched`, `Tipped`,
  `Water`, `Warning` (the gust's band), standing and leaving. Test: `OnlyRealDangersStopItAndAnOrdinarySignAChangeOfWindOrTheLightIsTold`
  (each drops it from 8 times to once within a second and holds it).
- **What is told and passes** (`Hurry.Told`): `Why.Sign` (an ordinary weather's first signs: a calm's or fog's),
  `Why.Wind` (a change of wind, `Hurry.WindTurned`: a level or 45 degrees since the last told; test
  `AChangeOfWindIsALevelOrFortyFiveDegrees`), `Why.Light` (dawn and dusk). Same test: ten seconds of each at 8 times,
  no stop, not held.
- **The top** (`Hurry.TopFor(landNear, boatNear, speed)`), the distances: **8 times** (`OpenSea`) with no land within
  `OpenFrom(speed)` = 2,000 m + 600 s at the speed in any direction (`Hurry.LandNear`: 16 rays, a point every 50 m) and
  no boat within `BoatSlows` (1,000 m); **4 times** (`Top`) within `NearFrom(speed)` = 1,000 m + 300 s at the speed, or
  with a boat within 1,000 m; in a straight line between; **plain** where land ahead within `Ahead(speed)` stops it. For
  the raft at 2 m/s: 8x beyond 3.2 km, 4x within 1.6 km, stopped within 270 m; for the ship at 5 m/s: 5.0 km, 2.5 km,
  450 m. Tests: `TheTopEasesFromEightToFourAsLandClosesAndLandAheadStopsIt`, `ABoatNearHoldsItToFourAndOneCloseStopsIt`.
- **Rising and falling**: `Step(..., top)` takes the frame's top; it rises over `Rises` (4 s) and falls over `Falls`
  (1 s) whatever the top (`reached`, the highest since sitting), so from 8 it is down to once in a second and a
  closing coast eases it 8 to 4 in about half a second, without a stop (`OnOpenSeaItRisesToEightTimesInTheSameFourSecondsAndACallerGivingNoTopKeepsFour`).
- **Play unchanged:** the five-argument `Step` (what `Hurrying` calls) keeps 4 as the top, `Most` reads 4 there, the
  log's lines and `PassingTime`'s 4 times are as they were; `Warning` still stops, so `Hurrying`'s signs (every kind's)
  still stop it until it sorts storms from ordinary signs (section 5).
- **Found:** at 8 times B195's rule (a frame carrying over 0.25 s of the world for half a second eases the top) eases it
  at 30 frames a second: 8 times needs 32 or more (`AtEightTimesAFrameOfAThirtiethCarriesTooMuchOfTheWorldAndEasesIt`).

## 4. The passages, before and after

`Passage.Sail` (core/World/Passage.cs) sails C70's rules and C67's side by side; tests in `PassageTests`
(`OnOpenSeaAHurriedPassageRunsAtEightTimesThroughDawnAndDusk`, `AStormsSignsStopItAndAnOrdinaryWeathersAreToldAsC67StoppedForBoth`,
`AsLandClosesItEasesFromEightToFourAndLandAheadStopsIt`, `ATraderUnderWayNearHoldsItToFourTimesAndCloseStopsIt`,
`AChangeOfWindIsToldAndDoesNotStopIt`). The model as C67's: the world's own wind (`CrossingSea`), the core's own speeds
(`QuickRun.SailsAt`, kept in [speeds-seed1.txt](speeds-seed1.txt), the same as C67's table), 10 s steps, 6 s of real
time for each stop; the boats near are the world's traders under way on its sea lanes (`WorldSites.TraderAt`), moored
ones not counted. **The C67 column reproduces C67's study to the minute** (276, 313, 108; the departures 316, 306,
230, 157), so the model is the same and only the rules differ.

From off the starting island at 7:00 of a new world (checked: printed by the tools; the minutes inferred from the
core's speeds):

| to | boat | km by sea | plain, real min | hurried C67 | **hurried C70** | C67's stops: land, weather | C70's stops: land, storm, boat | told: signs, wind, dawn and dusk | world min at 8x, easing, 4x, stopped |
|---|---|---|---|---|---|---|---|---|---|
| Rik (21 km) | the raft | 20.69 | 620 | 276 | **91** | 1, 36 | 1, 0, 0 | 37, 19, 62 | 507, 54, 53, 5 |
| | the village canoe | 20.69 | 721 | 313 | **95** | 1, 41 | 1, 0, 0 | 41, 22, 72 | 680, 14, 25, 2 |
| | the ship | 20.69 | 252 | 108 | **41** | 1, 15 | 1, 0, 0 | 15, 11, 25 | 161, 50, 39, 2 |
| Tasel as it is (6.8 km) | the raft | 6.49 | 52 | 14 | **12** | 1, 0 | 1, 0, 0 | 0, 10, 5 | 13, 6, 31, 1 |
| | the village canoe | 6.49 | 146 | 54 | **32** | 0, 6 | 1, 0, 0 | 6, 15, 14 | 19, 49, 77, 1 |
| | the ship | 6.49 | 26 | 7 | **7** | 1, 0 | 1, 0, 0 | 0, 5, 2 | 6, 0, 19, 1 |
| Rik's island in Tasel's place (7.2 km) | the raft | 7.56 | 132 | 46 | **35** | 2, 3 | 2, 0, 0 | 3, 10, 13 | 7, 13, 107, 5 |
| | the village canoe | 7.56 | 231 | 83 | **51** | 1, 5 | 1, 0, 0 | 5, 15, 23 | 16, 84, 128, 3 |
| | the ship | 7.56 | 29 | 8 | **8** | 1, 0 | 1, 0, 0 | 0, 7, 2 | 0, 6, 21, 1 |

Tasel grown Medium and Large: the raft 12 and 12 hurried (13 by C67's), the ship 7 and 7 ([nearer-seed1.md](nearer-seed1.md)).
Rik, setting off later ([passage-seed1-departures.md](passage-seed1-departures.md)): the raft 109, 100, 74, 57 real
minutes hurried 2, 4, 8 and 16 world hours after 7:00 (316, 306, 230, 157 by C67's); the ship 65, 64, 49, 39 (200, 198,
127, 94). Rik's full print with each game hour's wind, top and nearest land: [passage-seed1-rik.md](passage-seed1-rik.md).

What it says (inferred):

- **The hurry does most of it.** To Rik the raft goes from 276 to 91 real minutes: the 36 weather stops were every one
  an ordinary weather's signs (a calm's or fog's: no storm's signs came on any of these passages), now told; and 507 of
  the raft's 620 world minutes are open sea at 8 times. The aim, "a raft reaches the first city in about an hour or
  less", is met by Tasel (12 min) and nearly by Rik (57 to 109 min by the hour of setting off).
- **On a short passage 8x is rarely reached.** To Tasel the way runs within 3 km of home, the starting island and Tasel
  most of the way: the raft spends 31 of its 52 world minutes at 4 times, 13 at 8. The ship gains nothing (7 minutes
  either way).
- **The way to Rik's island in Tasel's place** turns round its east point (5 legs) and meets light air (13 minutes of
  no way for the raft); 35 minutes hurried.
- **A light wind is still most of the plain time.** The raft makes no way for 86 world minutes to Rik (about 11 real
  minutes at 8 times); the light-air speeds below wind level 1 are still a straight line from nothing (`PassageTool.SpeedOf`), not measured (C67's note stands; the task leaves the light-air speeds out).

## 5. What the Unity half must do

1. **`Play/Hurrying.cs`, `Why(Boat boat)`:** sort the signs: a storm's (`Storms.Weather`) returns `Hurry.Why.Storm`, any
   other kind's `Hurry.Why.Sign` (as `Passage.SignsAt` does); keep the gust's band as `Why.Warning` (it breaks the mast).
   Take out the dawn-and-dusk check as C67's section 5 says. Return `Why.Wind` when `Hurry.WindTurned` says the wind has
   changed since the last told (the sky's wind, looked at every 60 s of the world). `Why.Boat` when another boat (the
   other rafts, the canoe, the ship, a trader drawn) is under way within `Hurry.BoatStops`; `Why.Breaking` when the mast
   breaks, a lashing parts or a sail tears (the boat's own events).
2. **Tell what is told:** for `Hurry.Told(reason)` a `HURRY told: <why>` line and a sound or a crew's line (Talk), once
   each time it begins; it does not call `Step` with a stopping reason.
3. **Give the top:** `hurry.Step(players, aboard, seated, why, real, Hurry.TopFor(landNear, boatNear, speed))` with
   `landNear = Hurry.LandNear(IslandPlan's height, the boat's place, Hurry.OpenFrom(speed))` (16 rays at most 4.4 km in
   50 m steps: about 1,400 height reads; once a second of the world, or on a worker) and `boatNear` the nearest other boat
   under way. The `HURRY at the top` line then says 8; the reports' test reads "4 times" only in its own sample
   (`tools/lib/reports.test.mjs`).
4. **The frame's carry at 8x (risk, inferred from the settings, not measured):** the game speeds up through
   `Time.timeScale` (`GameClock.Apply`), and the project's Maximum Allowed Timestep is 0.1 s (T85), so at 8 times a frame
   longer than 1/80 s is clipped: at 60 frames a second 8x runs as about 6x; and B195 eases the top under 32 frames a
   second. Measure 8 times on the PC and the Mac in a build (`measure/play/hurry.mjs`, `measure/bench.mjs`), with the
   physics' 80 steps a second becoming 640: the owner may want the cap or the frame rule looked at.
5. **How it shows at 8x:** `Hurry.Stretch(8)` is 4.5 (the wake and the wind lines), `Hurry.Lift(8)` meets its most,
   1.25; look and listen (`measure/play/hurry-film.mjs`); the seated body's stroke behind (`Hurry.Behind`) at 8 times
   (`measure/play/hurried-deeds.mjs --times 8`, `hands.mjs --times 8`).
6. **The testing teleport** (the owner's later answer, its own task): unchanged by this; C65.5's measured passage should
   now be judged against section 4's C70 column (raft 91 min to Rik from 7:00), within 15%.
7. **Nothing else:** `PassingTime` stays at 4 times sitting; seeds, cities and saves are as they were.

## 6. The check layers

- `dotnet test core` (the whole set, the merge's files reach every module): 21 projects, 1,106 passed, 0 failed.
- The long ones the change reaches (`--settings core/Tests/long.runsettings`, `PassageTests`, `GameSeedCityTests`,
  `WorldSitesTests`, `HurryTests`): 44 passed, 0 failed (Rik's way on seed 1, every city of seeds 2 to 20 as the fit
  gives it).
- No island maker file changed in C70's own commits, so no city or world moved: the cities' kept numbers are C67's.
- Not run: Unity (none here), the scripted run, the bench, the golden pictures (none could move: play is unchanged).

## 7. Questions for the owner

1. **The nearer city stays in reserve** as you said. With the new hurry the raft reaches Rik in about 1 to 1.75 real
   hours by the hour of setting off (91 min from the start's hour): is that short enough, or bring Tasel's place in?
2. If it ever is: **Rik's island (green downs) in Tasel's place, or a downs island of another seed** (Rik's own would be
   a twin of Rik's plan)? And would Rik keep bone (two bone cities) or go back to chalk?
3. **8 times needs a fast machine** (section 5, 4): keep 8 as the top and let a slow machine ease, or raise the frame
   cap?

## 8. Made again, 2026-12-23 (#1640): a storm stops it

Section 4's "no storm's signs came on any of these passages" was a fault, not the weather: `Passage.SignsAt`, and play's
`HurryWatch.Signs` with it, compared two different objects for the storm's kind, so a storm was told as an ordinary sign and never stopped a
passage. `Storms.Weather` now hands out the listed kind, and every such comparison holds.

The tables were made again from the same speeds, with the storm's kind as it was and as it is, on the world as it is today
(its winds have changed since C70, so section 4's minutes are not today's). From off the starting island at 7:00 of a new world:

| to | boat | plain, real min | hurried, before | **hurried, now** | stops now: land, storm, boat | world min stopped, before and now |
|---|---|---|---|---|---|---|
| Rik (21 km) | the raft | 631 | 91 | **91** | 1, 0, 0 | 3, 3 |
| | the village canoe | 761 | 108 | **108** | 1, 0, 0 | 4, 4 |
| | the ship | 278 | 43 | **43** | 1, 0, 0 | 2, 2 |
| Magoth (52 km) | the raft | 964 | 160 | **235** | 0, 11, 2 | 3, 92 |
| | the village canoe | 1,149 | 188 | **256** | 0, 7, 3 | 4, 87 |
| | the ship | 527 | 97 | **133** | 0, 8, 2 | 2, 45 |

- **The way to Rik is not moved, at any hour tried** (0, 2, 4, 8 and 16 world hours after 7:00): the home waters and the home
  lane (`Storms.HomeKm`, `LaneKm`) keep every storm off it. The raft takes 91, 92, 99, 77 and 67 minutes.
- **Past the lane storms stop it, and the passage is longer for it:** to Magoth 36 to 75 real minutes more. A storm's
  signs hold the hurry to the common pace for as long as they last, 15 minutes at most.
- W14's to W16's passage times come from another model (`WindsTool`) that looks for no weather's signs at all, so they count
  no storm stop either, and stand unchanged.

`dotnet run --project core/Islands -c Release -- passage 1 hulks --speeds docs/design/studies/C70/speeds-seed1.txt` prints Magoth's.
