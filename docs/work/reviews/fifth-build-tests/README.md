# The fifth build's long tests

Brief 671, 31 December 2026, branch `bugfix/fifth-build-tests`, from `stack/play-full-speed-5` at a0d56fcb8. **No Unity was here: run, read and counted, nothing was seen.**

**In short.** Of the 149 long classes 144 have run whole and one in part; the two about places that hold a player were asked by hand, place by place; two, the ship in a great storm and no stone in the air, had not come to their end when the six hours were up. **Do not play the fifth build without this branch: its ground had holes one falls through, along rivers and brooks.** That and turf hanging in the air before a city's cliffs are mended. The two slots of world 5's cone city were never in the game. Two islands still hold a player.

## What a player would have met

1. **Holes in the ground along rivers and brooks.** 5,470 spots of a quarter metre on the Valley Island of world 1, 745 on one island of world 3; now none on either. From 664, the last piece merged: it re-cuts the edge of the finer ground so that no black dashes show, and knew only squares split one way. Along a bank they are split along it, and there one face was turned over and one gone. `develop` does not have 664. Its test now lays banks too; it was red on them and is green.
2. **Old hillside in the air before cut cliffs, in the cone and chalk cities.** Where the rock is cut away, the hill as it was stayed as a sheet: in world 1's cone city 26 squares of 4 m, up to 10.6 m clear of the cliff, near -142, -586. Now 6, 2.3 m at most, by streets, which are left alone. In world 5 one got behind it and not out. By its code this is older than the fifth build.
3. **Not mended: the same beside brooks.** On island 535756944 of world 3 the bank hangs 13 m over the rock, with two holes of 30 and 18 m² behind it; on 537198560 of world 2 three, the largest 7 m². Water runs close by, so the rule for cities would leave half of it. Somebody has to say where a brook may cross cut rock.

## The two slots of world 5's cone city

**They were the check's own.** Where people worked the ground the game takes the wide grid away and carries the feet on a finer skin; the check stood its player on the grid that is no longer there, and laid the houses on it too. On the right ground both are gone, and so are the ones in the cone city of world 1 and the chalk city of world 6. What the check could not see before is points 1 to 3 above.

Asked again on that ground, cone cities of worlds 1 to 5: nobody is held but in world 4, two gaps of 1.1 and 0.3 m² between walls. Besides, the bone city of world 3 has one of 1.6 m² between a street's edge and the wall that holds it. Both are in `left.txt`, with what was known.

## Every red

| Test | `develop` | From | Would a player meet it | Now |
|---|---|---|---|---|
| The islands of seeds 1 to 20 made the same (39 of 60) | not run | 664's new outline. With the old outline all 20 cities had their old numbers; the homes were not asked that way | no, but for point 1 | new numbers; all 60 green |
| Two worlds side by side, the switch off (world 12) | not run | a counter in the island's own memory, one more or less by which thread came first | no | left out of what is compared and kept; green |
| No place holds a player, in other worlds | not run | points 1 and 3 | **yes** | holes gone; two islands listed |

Everything else that ran is green.

## What ran

| | |
|---|---|
| Whole | 144 of 149 classes: green, or in the table above |
| By hand | the two `NoPlaceHolds` classes, all 37 places: as `left.txt` says |
| In part | the whole voyage: five of six worlds green |
| Not to their end | `ShipInAStormTests` after 39 minutes on three cores, `NoStoneInTheAirTests` after 105 minutes on one. Neither had said anything yet: they speak only at the end |

All 149, with seconds: [all-long-classes.md](all-long-classes.md) (one class more than 645 counted). They ran on the build as it stood, with 625's three commits laid over for the speed (not on this branch). **After the mends** only what they touch ran again: the prints, the ground's edge, the land, the sea's sums, the kept islands. All 88 assemblies compile; `lint`: no errors.

**My own fault:** I built beside running tests and memory ran out three times. That stopped both `NoPlaceHolds` classes and the whole voyage. All 37 places were asked by hand instead, one at a time, on the last code but for the cities and villages with no brook, asked before the outline's mend. The voyage's fifth world was run again and is green; its sixth was not.

## Where the time goes

**The whole set is about 16 or more hours of one core: some 3.9 or more hours on four, so it fits six** if nothing else runs and 625's `slow.mjs` runs it. The ten dearest:

| Class | Work, min | |
|---|--:|---|
| `EveryWorldStartsTests` | 119 | the same 200 worlds three times: mended below |
| `NoStoneInTheAirTests` | over 106 | 95 islands' rock, each in two kinds of stone |
| `ShipInAStormTests` | over 93 | 96 sailings of 12 minutes, each another |
| `VillageOverADayTests` | 64 | settles the islands of 40 worlds: now read from the disk |
| `WornGorgeWholeTests` | 59 | the rock of every worn island of three worlds; 625 had no time for it |
| `PlayedVoyageTests` | 58 | some fifty voyages; worlds made anew in each part: now read from the disk |
| `TheWholeVoyageTests` | 44 | four crews in six worlds |
| `ShipSailsTests` | 37 | a sailing for each course and set of sails |
| `ShipPlanTests` | 24 | three sailings a course |
| `ShipWithEverybodyTests` | 21 | 19 minutes of it one sailing test |

**Done twice, and mended:**

| | Before | Now |
|---|---|---|
| Three tests each raised the same 200 worlds | 6,184 s | about 2,060: one test asks everything. Tried on six worlds, not on 200 |
| An island kept on the disk was refused and made again: 171 of 190 | 104 s for one world's islands | 54 s from the second run on. 625's line, taken as it is; the tests' cache may grow to 4 GB, for a full one threw each island out before it was asked for again |
| The sea at a ship's hull | 38.9 s of work | 34.0: sixteen places at once where the processor can, breaking crests eight at once; the same bits |

**A tenth of the time was not to be had.** The ships' sailing is one long sum that has to be made anew when the boats or the sea change.

**The times seen,** a test at a time, in the form `slow.mjs` reads: [slow-times.txt](slow-times.txt), for `tools/check/slow-times.txt` once 625 is in. Taken beside other tests, so on the high side; the ship's storm and no stone in the air are still 625's guesses.

**When 625 comes in,** `EveryWorldStartsTests.cs` will clash: keep the single test.

## What comes next

1. The Mac takes this branch before anybody plays the fifth build. Kept islands are made anew once.
2. **To look at:** the Valley Island's river banks on foot (right: whole ground; wrong: one sinks or sees the sea through it), and the cliff at -142, -586 in world 1's cone city (right: broken rock down to the street; wrong: a sheet of grass before it, or a gap at the rock's edge).
3. A task for the brooks over cut rock (point 3).
4. Alone, before a release: `ShipInAStormTests`, `NoStoneInTheAirTests`, and the sixth world of the whole voyage.
