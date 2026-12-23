# #1323: fish gathered on a current's foam line

**The question:** today every 50 m square of open sea has the same odds of holding a fishing ground
(`FishingGrounds`, `PlanWater.Fish`): past an island's waters the seed picks a shoal of flying fish, skipjack or tuna
by the bed's depth alone, so one stretch of open sea fishes as well as any other. If instead the open sea's fishing
grounds gathered along a stream's edge (its line of foam), in the slack water just off an island's down-current side and
past a channel current's outflow, and were thinner elsewhere, with the same count in all, would the foam line and the
birds over it become a place a crew learns to fish, and not only a sign of a road?

**Verdict: take it**, once the currents are in play. On seed 1, a 20 km run along a stream's foam line passes
**1,047** fishing grounds within 100 m of the boat with the rule, against **240** on a run across open water: **4.4
times as many**. Today the same runs pass 315 and 293. The open sea is not emptied: far from every gathering place it
keeps **0.8** of its odds today (46 fishing grounds a km², against 57 today), and a run across it still passes 240.
The open sea's count stays exactly what it is today (20,595 in the 20 by 20 km sea). On the chart the fishing grounds
line up along both foam lines, and they bunch in the slack water past the islands in the stream.

The currents are still W15's study, not part of play, and the foam line isn't drawn yet (W19, #784). So the rule waits
for them. Whether birds working over the foam line read from the deck as a line is a question for the Unity build that
draws the foam (see "What the real task would be").

## What was built

`core/Experiments/E1323` (own console project, reads the core through `World.csproj`, nothing in play changed):

- `FishingGroundsTrial.cs`: a copy of `FishingGrounds` with one change. In the open sea (a square whose water lists
  only the open sea's fish) each kind's share is multiplied by the square's **gathering** times one **scale**. The
  square's place, depth, drop-off and the order its kinds are tried in are the game's, from the same `Seeded` numbers.
  With a gathering of 1 everywhere it matches `FishingGrounds` square for square: 23,137 fishing grounds each, **0
  squares differ**.
- `Gathering.cs`, the rule, all from W15's `SeaCurrents` (fixed by the seed and the islands' places, no chance):
  - a floor of **0.2** everywhere in the open sea (thin);
  - plus up to 1 along each stream's **foam line** (where the stream's share is a half, 2 km from the belt's middle),
    falling off with distance from it as e^-(d/250 m)²;
  - plus up to 1 in a **slack patch**: 500 m across, 300 m past an island's waters on its down-current side, for each
    island of at least 150 m standing in a stream (scaled by how much of the stream runs there);
  - plus up to 1 past each **channel current's outflow**, 1.25 times its half-width down-current of the gap's middle.
  - The largest of the three is taken, so a square on two of them doesn't count twice.
- The **scale** is found by halving until the open sea's count equals today's exactly: **4.01**. So a square far from
  everything keeps 0.80 of its odds and a square on a foam line has 4.8 times its odds.
- `Program.cs` prints the numbers and draws the charts:
  `dotnet run -c Release --project core/Experiments/E1323 -- docs/research/experiments/1323-fish-on-the-foam-line`
  (about 2 minutes).

The sea: seed 1, from (15, -9) km to (35, 11) km east and north of the line z = 0: 160,000 squares, one whole stream
(a return belt's, running east at 0.9 m/s, about 4 km wide) with its two foam lines across the middle, the still water
of the two belts' sides north and south, and islands: 21 of 150 m or more lie within 20 km of its middle, with 10 channel currents between them. Eight islands stand in the stream and shed a
slack patch, five of them out in the open sea; four of the ten channel outflows lie in the open sea. The rest fall
inside an island's waters (400 m past the island), where the island's own fish already live and the rule does nothing.
The open sea's fish are the ones the core's fishing tests use (flying fish, skipjack, tuna).

## What was measured

### Where the open sea's fishing grounds are

| open sea | km² | now | a km² | with the rule | a km² | times |
|---|---|---|---|---|---|---|
| within 300 m of a foam line | 21.8 | 1,231 | 56.5 | 3,745 | 171.8 | 3.0 |
| a slack patch or a channel outflow | 3.2 | 185 | 57.7 | 571 | 178.0 | 3.1 |
| everywhere else, far from all of them | 317.6 | 18,089 | 57.0 | 14,735 | 46.4 | 0.81 |
| in between | 19.4 | 1,090 | 56.1 | 1,544 | 79.4 | 1.4 |
| **all the open sea** | 362 | **20,595** | | **20,595** | | |

### Fishing grounds passed within 100 m of the boat, on a 20 km run

Each run is a straight 20 km line, sampled every 25 m; a fishing ground counts once if its edge comes within 100 m
of the boat. Runs A to D all head the same way as the stream (8 degrees north of east). A is a chord between two points
on the foam line and never strays more than 138 m from it.

| run | in island waters | now | with the rule |
|---|---|---|---|
| A, along the stream's north foam line | 0% | 315 | **1,047** |
| B, along the south foam line (passes among islands) | 18% | 313 | 962 |
| C, across open water, 5.5 km north of the foam line | 0% | 293 | **240** |
| D, down the stream's middle (among islands) | 5% | 311 | 260 |
| E, north to south across the stream and both foam lines | 0% | 325 | 311 |

**The issue's bar:** the run along an edge passes 3 or more times the fishing grounds of an open run (A / C = **4.4**),
while the open sea still holds a few (C passes 240, 0.82 of today's). **Passed.** Run D shows that the stream's middle
is no richer: the fish are at the edge, where the foam is. Run E shows that a boat crossing the currents on a passage
meets about as many fishing grounds as today. It only gains by turning to run along the foam.

### The rule's two numbers tried

The floor and the width of the foam band, each with the scale found again so the open-sea count stays 20,595:

| floor | foam band | scale | far sea keeps | A, foam line | C, open water | A / C | E, crossing |
|---|---|---|---|---|---|---|---|
| 0.05 | 250 m | 10.97 | 0.55 | 1,884 | 178 | 10.6 | 308 |
| 0.10 | 250 m | 6.83 | 0.68 | 1,478 | 213 | 6.9 | 313 |
| **0.20** | **250 m** | **4.01** | **0.80** | **1,047** | **240** | **4.4** | **311** |
| 0.50 | 250 m | 1.81 | 0.90 | 673 | 263 | 2.6 | 329 |
| 0.20 | 150 m | 4.27 | 0.85 | 918 | 250 | 3.7 | 319 |
| 0.20 | 500 m | 3.44 | 0.69 | 1,037 | 212 | 4.9 | 316 |

Any floor of 0.2 or less passes the bar. 0.5 is too even (2.6 times). The foam band matters less: a narrow band asks
the crew to sail right on the foam, and a wide one thins the open sea more. With a floor of 0.05 the foam line's
squares are nearly all full and the open sea keeps only half: a sharper lesson, but the open sea starts to feel empty.
0.2 with 250 m is the middle choice.

### The charts

Seed 1, north up. Orange dots: open-sea fishing grounds. Pink: those in an island's waters, which the rule leaves alone.
Blue water is brighter the faster the current runs. White lines: the stream's foam lines. Paler discs: an island's
waters. Red dashed lines: the runs A to E.

| now | with the rule |
|---|---|
| ![now](now.png) | ![with the rule](rule.png) |

Close up, 4 by 4 km round the slack patch east of the largest island in the stream (31.3, 0.5 km). The south foam line
crosses it. The rule's fishing grounds bunch along the foam and in the slack water just past the island's waters, with a
channel outflow at the lower left:

| now | with the rule |
|---|---|
| ![close, now](close-now.png) | ![close, with the rule](close-rule.png) |

On the 20 km charts the fishing grounds form a bright orange band along each foam line, and the open sea is a little
thinner. In the close-up the band is about half a kilometre wide.

## What it means for play

- **Reading the water pays twice.** The foam line that shows a crew a road (W15) now also shows where to fish, and
  the birds over the foam (`FishSigns`: birds working, seen 1.2 km off by day) would gather along it, because the
  feeding fishing grounds do. Nothing is rolled: it is all fixed by the seed and the islands' places, and found by
  looking (D2).
- **A passage is no worse off.** A boat crossing the currents (run E) meets as many fishing grounds as today; one that
  stays well away from the streams meets 0.8 of them.
- **The slack water off an island in a stream is the second place to look.** These patches are small (3 km² in this
  sea) but just as rich as the foam line, and a crew finds them by knowing which way the stream runs.

## What the real task would be

Groom it beside W18 (#783) and W19 (#784), after the currents are in play:

1. In `FishingGrounds.Make`, for an open-sea square, multiply each kind's share by `scale × (0.2 + gathering)`.
   `IFishingWater` (or `PlanWater`) gets `Gathering(xz)` from the currents in play: the foam line as
   e^-(d/250 m)², the slack patch past an island's down-current side, the channel outflow, taking the largest. Island
   waters are unchanged.
2. The scale is a world's constant, not counted per sea. On seed 1 it comes out close to
   `1 / (0.2 + 2 × 250 m × √π / belt width)` = 3.99, against the 4.01 counted here, because the foam lines are most of
   the gathering. Either use that, or count it once per world over a few hundred km² and keep it.
3. Tests in `core/Tests.Life`: today's open-sea count is kept within a percent over a wide sea; a run along a foam line
   passes 3 times or more the fishing grounds of an open run; island waters are unchanged square for square; and the
   same seed gives the same grounds.
4. **For a Unity builder**, once the foam line is drawn (W19): sail along a foam line at dawn and by day and check
   that the birds working over the feeding fishing grounds read from the deck as a line along the foam, and not as a
   scatter. Check too that a hand line trailed along the foam is noticeably busier than one trailed in the open. The
   numbers here can't say how that looks.

The note the issue names (`the research note world-2026-12-17-crashcourse-gyres-atlantic-circuit (on chore/T162-video-research)`) isn't in
`develop` yet, so this answer works from the issue's own summary of it.

## As built (#1619)

`FishGathering` in `Scripts/Life/`, its scale from the belts' width (4.05 on seed 1), its currents gathered a 1 km tile at a
time. On this experiment's sea, by `... E1323 -- <folder> built`: 20,769 fishing grounds in the open sea against 20,595
(+0.8%); run A passes 1,060, run C 241 (4.4 times). The same runs in the schools players meet (`Shoal.Near`): 31 and 7, where
they were 12 and 6. Orange: the open sea's schools; white: the foam lines.

| schools before | schools now |
|---|---|
| ![before](schools-before.png) | ![now](schools-now.png) |
