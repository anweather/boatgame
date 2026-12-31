# The slow checks in a third of the time

Brief 625, 30 to 31 December 2026, branch `chore/slow-checks`, from `develop` at 6e6c1a924. Measured on a cloud machine with four cores; nothing
here ran on the Mac or on Windows.

**In short.** A third is reached for small rounds, **not for a big one.** `node tools/check/slow.mjs` runs only what can come out otherwise, on all
cores, and ends with one page. Of the last 19 merges into `develop`, the rule of before ran all 141 long classes for 14; the new one runs all, or nearly, for 7, a
third or so of the work for 3, and a fifth or less for 9. A round of hundreds of files still runs everything, and over half of that is the ship and the boats sailing: I reckon
about two and a half hours on eight cores like these. How that compares with the Mac's three hours only the Mac can say.

**115 of 141 classes passed on this code, 3 are red (all three on `develop` too), 23 were not run to their end here,** among them the two dearest: the ship in a storm and no stone in the air (list at the end).

## What took the time

| What | Cost | Now |
|---|---|---|
| **A great city kept on the disk could not be read by another process.** The sum that guards it began with a number .NET makes anew in every process. So since 29 November every test process threw the kept cities away and made them again | Rik 13.6 s each time | 2.4 s. `CityPlanTests` 110 s of work, now 16; `CityMajorsTests` 98, now 19 |
| **Two lists of test cases built 22 towns and 58 buildings** before the first test of any run of the island maker's tests, the everyday ones too | 97 s a run | 2 s |
| **The tests of many worlds waited for each other:** the shared islands' world lets one seed through at a time, and the waiting burnt the processor | `CityThemesTests` 636 s | about 420 |
| The two hundred worlds' starts were raised once for each of three questions | 219 s for twelve worlds | 180, the same three faults found |
| Processes side by side made the same city at the same moment | not measured alone | one makes it, the others wait and read it |
| Each test process held up to 3 GB | | 0.7, by .NET's lighter collector: that many more fit side by side |
| **What is left: the ship and the boats sail.** 60% of it is asking the sea at the hull's corners | about half of all the work | sine and cosine from one sum, the same bits; no more was found that keeps the bits |

The fifty dearest tests: [fifty.md](fifty.md). What each class ever found: [found.md](found.md) (36 of 141 found something).

**In play the kept cities most likely always worked,** for Unity's own .NET gives the same number each start; I could not run that. The game's kept islands are
made once more at the first start, as after any change to that code.

## The one command

```
node tools/check/slow.mjs            what can come out otherwise since it last passed on this machine
node tools/check/slow.mjs --week     and all that has not passed for a week: once a week at least
node tools/check/slow.mjs --plan     what it would run, why, and how long; runs nothing
```

- **What was red goes first, then what has found faults for its time, then the longest.** A class over four minutes is cut into parts by its tests.
- **The page** (`.cache/slow/page.md`) is written anew after each part: each red test, what it said, why it ran, how to run it by itself. `--first-red` stops there.
- **The first run on a machine runs nearly everything,** for it knows no passes yet. The second is the quick one.

## Which tests a change can touch

Before, one row added to a shared list of files (nearly every merge adds one) ran all 141. Now each run notes the files whose code it ran, and a class runs again only when one
of those changed, a data file they name, how its tests are built, or a constant, a field or a base in a file it can reach.

| Merge | C# files changed | Before | Now, share of the work |
|---|--:|--:|--:|
| 10a0d8a13, six views at home | 8 | 141 classes | 4% |
| 341d2ced4, a hedge stops a walker | 10 | 141 | 2% |
| 50c58787b, the Mac's round 29 | 15 | 141 | 4% |
| e1b74405a, no village without its people | 13 | 141 | 20% |
| 5565b5b5d, the low work's threads | 2 | 141 | 33% |
| 2fe52305d, the new cities' ground | 18 | 141 | 40% |
| a11a0be1b, one new switch | 3 | 141 | **98%** |
| f20eb8431, 6e6c1a924, 7a0539bcb: the big rounds | 146 to 511 | 141 | **100%** |

Reckoned from what the 115 classes that passed ran. **A new switch in `CommandLine.cs` runs everything,** for every test reads that list as it starts.

## What each could hide, and what holds it

| | It could hide | Held by |
|---|---|---|
| Only what it ran | a reach the runtime does not tell of, as an unusual reflection | `--week`; `tools/lib/longran.test.mjs` plants each kind of changed line and asks for the class again. Tried on the real tree: a changed line in the grass plan runs the few that ran it (and those never passed here), a new file with its row none |
| A city read, not made | a fault in the making that the kept one does not show | the print of the code: a changed line in the island maker makes every city again; `IslandsKeptTests` compares the two |
| A class cut into parts | a test nobody listed; a fault that shows only after another test | the last part is "all the others", held by a test. **The second is a real loss:** the voyage's reds of 26 December came only after other tests. `--whole` cuts nothing |
| Side by side | a test that times itself fails on a busy machine | none did here |

## Dear, and never found anything

Over two minutes of work and no fault on record. Nothing was taken out. Many are a week old, so "never" is short.

| Class | Minutes of work | My word |
|---|--:|---|
| `ShipSailsTests` | 47 | **fewer:** courses that lie side by side; all of them weekly |
| `ShipPlanTests` | 30 | **fewer:** one start a course and not three |
| `NoStoneInTheAirTests` | over 60, not ended | **fewer:** five worlds a round, twenty weekly |
| `MateRescueTests` | 17 | **fewer:** two of the four delays; it is about a life saved, so not out |
| `ShipSpeedTests` | 11 | keep: caught a planted fault |
| `FirstEveningsTests` | 11 | **fewer:** its long part is a table that holds one number, over four new places a crew; one of its two ways |
| `BreakingCrestsTests` | 11 | keep |
| `HomePlacesWalkTests` | 6 | **fewer:** the island has one shape for every seed: five, not twenty |
| `IslandPlantsTests` | 6 | keep, young |
| `HillWaterTests`, `DinosaurTests`, `KeelLiftTests` | 4 each | **fewer** worlds for the first two (ten, twenty); keep the keel |
| `ShipFireTests` | 4 | keep |
| `AfternoonStormsMeasureTests` | 3 | **out of the checks:** it holds only that a world has over 100 islands; the rest is a measurement, so a tool |
| `HomeWindTests`, `LastVoyageTests` | 3, 2 | keep; ten worlds of forty for the second |

`ShipInAStormTests` has found a fault and is not on the list, but it is the dearest: 96 sailings of 12 minutes, over an hour on four cores. Twelve starts a way in a round
and all 24 weekly would save half; its bars would need setting for twelve. The curator's to say.

## Red now, and on `develop` as well

- **`EveryWorldStartsTests`: three of 200 worlds.** World 115: a cat a metre within the ground at seven in the evening. World 168: a hen 1.2 m in the air. World 200: two villagers stand in
  the wall of the fishers' long house. The same three on `develop`. Nobody had run it since the village moved.
- **`CityLandmarksTests`** (the cliff city of world 1) and **`TownCoreTests`** (the chalk city's lanes): known, today's city planner's (`docs/work/cities-joined.md`, `../stack-of-the-evening/README.md`).

## Not done

- **Not run to their end on the last code:** `GreatStormTests`, `WorldWrapTests`, `AshoreLandingTests`, `BigIslandTests`, `GrownDressingTests`, `ShipWithEverybodyTests`, `TheWholeVoyageTests`, `TwoWorldsLandFirstTests`, `WornCityTests`, `BoatFireTests`, `WheelOrdersTests`, `BoneVillageTests`, `CityMainStreetTests`, `CitySquaresWholeTests`, `FjordIslandTests`, `TownsTriedTests`, `GrownExtentEverySeedTests`, `GrownHillPathEverySeedTests`, `GrownHillPathTests`, `HomePlacesEverySeedTests`, `NoStoneInTheAirTests`, `GrassWaterTests`, `ShipInAStormTests`. Fourteen of them were green earlier the same night, before the cache's mend. The times of the ship's storm, the sea anchor, no stone in the air and the whole voyage in `slow-times.txt` are my guesses.
- **The whole everyday set was not run,** only the classes I changed: 155 of the island maker's, the sea's sums, the new tests. `EveryWorldStartsTests` was tried on twelve worlds after its change, not on 200.
- **Not on Windows or the Mac.** On Windows the work of a part is taken as its time.
- **The nightly still uses** `picked.mjs --all --long`.

**Next:** the first run on the Mac with `--all --keep-times`, for its own times; the nightly on `slow.mjs --week`; the shorter ship's storm, if the curator says so; the list of switches out of what every test reads.
