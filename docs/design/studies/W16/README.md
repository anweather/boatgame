# W16: the wind belts in the weather, the passages measured again

The user, 2026-11-29 (`docs/work/RULINGS.md`, "Wind belts", "Belts at home"): W14's belts as proposed, everywhere
including home, strength and width behind the pace's settings. W16 puts them into the weather's own wind
(`WeatherCells.Wind`), which every reader takes: the wind ahead, the sky's wind here, the sea's memory of the wind, the
breezes on top. The breezes reach 6 km out (`breezeKm`, 3 before). The how is in `unity/docs/weather-and-storms.md`
("The wind belts"); the class is `unity/Assets/Boat/Scripts/Sea/WindBelts.cs`.

Printed by one tool line, on this branch with .NET alone (12 minutes on 4 cores):

```
dotnet run --project core/Islands -c Release -- winds 1 docs/design/studies/W16
```

Its whole print is [passages-seed1.md](passages-seed1.md); the charts [belts-seed1.png](belts-seed1.png) and
[belts-seed1-rik.png](belts-seed1-rik.png) are W14's, drawn again (the belts lie where the study put them: 17,412 m
wide on seed 1, the first edge 8,822 m north of z = 0, its wave twice round). "Before W16" is the same weather with
`beltShare` 0 and `breezeKm` 3: its headwind table and every one of its passage times are W14's "today" to the minute,
so the model is the study's and only the wind differs.

## The passages: hurried real minutes, median of 32 departures

Hurried by C70's rules, as W14 (checked: printed by the tool; the minutes inferred from the core's speeds, W14's
`speeds-seed1.txt`).

| # | boat | before W16 | W14's belts (the study) | in play (W16) | range in play | plain world h, in play |
|---|---|---|---|---|---|---|
| 1 (Rik) | the raft | 85 | 41 | **59** | 50 to 69 | 6.7 |
| | the ship | 43 | 23 | **36** | 29 to 43 | 4.0 |
| 2 | the raft | 185 | 108 | **140** | 128 to 143 | 16.9 |
| | the ship | 102 | 58 | **82** | 71 to 89 | 8.7 |
| 3 | the raft | 180 | 161 | **196** | 179 to 206 | 24.4 |
| | the ship | 109 | 87 | **116** | 109 to 136 | 14.2 |
| 4 | the raft | 305 | 190 | **246** | 220 to 259 | 25.5 |
| | the ship | 173 | 122 | **148** | 136 to 155 | 13.3 |

Mean wind level on the shortest way to Rik: 0.7 before, 1.4 in the study's belts, **1.0** in play.

## Why play's belts are slower than the study's

The study blended the belt into the wind after a calm or a fog had stilled it, so its belt blew through every calm and
fog. In play a calm must still the wind (its signs say "the wind dies"), and a fog's sign is the wind falling light, so
the belt is blended in before the calm and the fog scale the wind. Along the way to Rik the calm's regional factor
averages 0.84 and the fog's easing 0.76 (checked: a probe over 400 moments and 21 points of the way, on the branch's first blend, before
the fronts' and the edges' changes; the probe is not kept); together they take about a third of the study's wind (the study's model gives a mean level 1.24 on the same
points, play's 0.80). The other changes from the study (the belt gives way across a front's band, a front's rise and
squall come on top of the belt, the belt's own wind dies away over the slack's inner quarter) are small beside it.

The third city is slower than before W16 (raft 196 against 180, ship 116 against 109): its planned way (W14's, 9 km longer, for a crew that
knows the belts) was planned on the study's belt wind, which in play is weaker, and the shortest way meets a headwind
40% of the time (8% before).

## What changed from the study's class, and why

- **The belt gives way at a front** (`front`, from 9 km ahead of a warm front to 3 km behind it, 6 km either side of a
  cold front), as it does in a storm, and takes the place of the systems' broad flow only: a warm front's rising wind
  and a cold front's squall come on top. Without it the wind fell under a warm front's rain sheet (2.5 m/s against 3.6
  before it, `WeatherTests.TheWindRisesInTheRainAndTurnsAtTheColdFront`) and hardly turned at the cold front (10
  degrees): two storm signs lost.
- **The belt's own wind dies away at an edge** (over the slack's inner quarter, 375 m): the study's slack kept level
  0.6 to the edge and flipped from one way to the other there, a 3.1 m/s leap in 50 m once blended
  (`WeatherTests.NothingJumps`).
- **Calms and fogs are planned on the wind without the belts** (`WeatherCells.Unbelted`): a fog forms only where the
  wind is under 7 m/s and a calm only where it is under 8, and the belt keeps it over that, so with the belts fogs
  stopped coming (`WorldWrapTests.ACalmAndAFogOnTheSeam`: no fog in six days). They keep their places and times; when
  one comes it stills the belt too.
- **The settings:** `beltTrade` 2.2, `beltReturn` 1.8, `beltShare` 0.65, `beltKm` 19 (each world 3 km either way by its
  seed: the study's 16 to 22 km); `breezeKm` 6. On the debug panel, in pace.json, the flags and the save, from the
  declarations; the host sends them with the pace.

## The kept lines that moved

`dotnet test core` on the branch, against the base (`origin/u1-sailing-test`, whose plain set passes but for
`StormSwellTests.ItCostsLittle`, a timing test that failed there too on this busy machine):

| Test | Before | Now | Why |
|---|---|---|---|
| `EditorNumbersTests` (13 answers: `count` village, wreck, crossing, across20/40/60, seasout, village with home share 1; `home` village, 12km@120; `calm` village, across60; `ahead seas`) | the Editor's kept answers | the pace's description gains the belts' line and says the breezes reach 6 km; `count village ... --home-share 1` its sea heights 2.59 → 2.57, 3.48 → 3.50, 1.66 → 2.07; `home village` 2.28 → 2.27, a moment 1920 → 2400 s; `home 12km@120` 3.63 → 3.64; `ahead seas` its first line that differs is the pace's | the storms' counts, the calms and the home waters' storms are unchanged; the sea's heights move with the wind. Written again only from the Editor (`weather.mjs kept`, W17) |
| `CrossingSeaTests.TheWindAndTheWavesAlongTheCrossingAreAsInPlay` (3 of 5 points) | play's wind level 2.43 at 22 s, 2.27 at 1371 s, 2.29 at 2721 s (measured in Unity, 2026-11-21) | 3.06 at 22 s, the others off by more than 0.05 | the crossing's wind is the belts' now; play must be measured again in Unity (`measure/sea/crossing-sea.mjs`, W17) |
| `ForestIslandTests.TheBearingIsAReachBothWaysInTheEarlyWindAndTheHomeSwell` | the best reach from the dock 25 degrees (`IslandPlan.ForestBearing`) | 155 | home lies in a return belt (from 250); the forest island was placed for the early wind before the belts. A question below |
| `WeatherTests.TheSwellStandsOutFromTheWindSeaOnTheFirstCrossing` | the swell's period over 1.5 times the wind sea's | at minute 38, 1.498 times | the belt's stronger wind lengthens the wind sea's period; 0.2% short |
| `BreezeTests.AFifthByThreeKilometresOutNoneByFive` | the breeze under a fifth 3 km out, none by 5 | (pinned to `breezeKm` 3, passes) | its question is the reach's shape; with 6 km the same shape is twice as far out |
| `HomeWindTests.TheFirstHoursWindAtTheDockAndTheWreckIsAsBefore` | the first hour's wind at the dock and the wreck as before W02 | (pinned to no belts and `breezeKm` 3, passes) | its question is W02's home grid; the belts change home's wind by the ruling |

The long set (`--settings core/Tests/long.runsettings`), the projects whose kept lines the wind moves:

| Test | Before | Now | Why |
|---|---|---|---|
| `EditorNumbersTests`' long answers (`count seas 30 1 1`, `fog village 30 1`, `fog across60 30 1`, `ahead crossing 3 --reach 3.9 --storm-in 600`, `waves 100`) | the Editor's kept answers | the pace's text as above; the fogs' times and counts unchanged, the wind during each fog higher (village 1.79 → 2.10, 2.46 → 3.05 wind levels; the fog stills the belt to 0.4 of it as it does the rest); the stormy seas' heights 9.35 → 9.43, 7.07 → 7.08, 10.00 → 9.99 m | the wind; written again from the Editor (W17) |
| `StormSeaRaftTests.TheRaftRidesATenMetreSea` (`seas`, `seasout`) | the raft heaves over 0.8 of the 10 m sea | 6.2 m and 7.8 m on the same 10.00 m seas; never thrown off (0.23 m) nor driven under (0.19 m) | the biggest storm sea is as high but made by another wind before it (its memory holds the belts' minutes before the storm), so its waves' make-up differs; the curator's to judge |
| `WeatherTests.NothingJumps` | no leap in the wind | (passes since the belt's edges were made still) | the study's slack flipped the belt's wind at an edge |

## What the Unity half (W17) needs

- Compile and run the EditMode tests in the Editor; write the Editor's kept answers again (`node
  tools/measure/weather/weather.mjs kept`) and commit them.
- Measure the crossing's wind and sea in play again (`measure/sea/crossing-sea.mjs`) and move
  `CrossingSeaTests`' numbers with it.
- The scripted run's kept lines (the first crossing's wind and the sea) and the golden views (the sea's waves) will
  move: the curator's commit, after the run (`tools/check/tour.mjs`, `check/golden.mjs`).
- The signs: the belts' cloud lines, the slack's heaped cloud and glassy water (W14 section 2), and the chart.
- `WindBelts.cs.meta` was written by hand (a new GUID); Unity takes it as it is.
- The starting wind still wins until the crew has landed (unchanged); a bench view's held weather has no belts.

## Questions for the user

1. **Should a calm and a fog still the belt too?** Today they do: a calm's sign is "the wind dies", a fog's "the wind
   falls light", and both would be untrue in a belt otherwise. It costs the passages most of the gap to the study
   (raft to Rik 59 real minutes against the study's 41, the ship 36 against 23; still under your "about an hour").
   **Recommended: yes, as built**; if the passages should be shorter, raise `beltShare` or the belts' levels on the
   debug panel in the playtest rather than let a belt blow through a calm.
2. **The forest island's place:** it was set 25 degrees from the dock, the best reach both ways in the early wind
   before the belts; home lies in a return belt (from 250 degrees), where the best is 155. **Recommended: leave it**
   (25 degrees is still a broad reach out, and close-hauled at 45 degrees home), and let the curator restate the test.
3. **The third city** is slower with the belts than without (raft 196 against 180 real minutes) along W14's planned
   way. A crew sailing it well will find a better way; is that cost of the belts acceptable? **Recommended: yes**, it
   is W14's "some ways get worse" and W18's currents run that way.
