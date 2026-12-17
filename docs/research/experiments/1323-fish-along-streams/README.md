# #1323: the open sea's fish gathered along the currents' foam lines

**Verdict: take it to grooming, beside W18 (#783) and W19 (#784); it waits for currents in play.** With the same
number of open-sea shoals as today, a rule that gathers them along each stream's foam line and in the eddies off
islands' down-current points and channels' mouths strings them along the foam lines, plain on the chart. A 20 km
straight run along a foam line passes **3.1 times** the open-sea shoals of a run across open water, counting those
within 250 m (3.3 times within 100 m, 2.9 times within 500 m). Today it passes 0.9 times. The open sea still holds
plenty: 45 shoals a square kilometre in thin water against 57 today. A line dropped at a spot of thin water is inside a
shoal 17% of the time (21% today), and within about 470 m of a foam line 50% (20% today). So the foam line and its
birds become a place a crew can learn to fish, fixed by the seed and found by looking (D2), and the open sea is
thinned, not emptied.

Two things for grooming to decide:

- **How thin the thin water should be.** The rule's floor (its weight in thin water, against 1 on a foam line) sets
  it. At 0.25, the floor used here, fishing anywhere still pays nearly as well as today. At 0.1 the foam run passes 6
  times the open run's shoals and thin water keeps 36 a square kilometre. At 0 the open sea is all but empty (4), which
  is what the issue warns against. The table is under "What was measured".
- **It needs the currents in play.** W15's currents (`core/World/SeaCurrents.cs`) are a study, and nothing in play
  builds the fishing grounds yet: `FishingGrounds` is used by the hand line, the fish signs and the fight, but only the
  core's tests construct it. So the rule has nothing to switch on in the game today, and no command-line switch was
  added (a switch read by nothing fails the lint, R43). The grounds only gained an optional hook (below), off unless
  given.

## The question

Issue #1323, after CrashCourse Geography #9 ("How Do Oceans Circulate?") and Saga47swan Sailing's Atlantic Circuit:
in the real ocean the catch gathers where waters meet and where deep water wells up. Ours spreads it evenly: past
400 m from an island every 50 m square of open sea may hold a shoal of an open-sea kind, chosen by the seed from the
bed's depth alone. Would open-sea shoals gathered along the streams' edges and just off islands' down-current points,
and thin elsewhere, make reading the water pay twice: a road and a meal?

## What was built

- **A hook in the fishing grounds,** `unity/Assets/Boat/Scripts/Life/FishingGrounds.cs`: an optional third argument
  to the constructor, a gathering (a function of the place). When it is given, each kind's share at a square's middle
  is multiplied by it. When it is not given, the shoals are as before. Two core tests in
  `core/Tests.Life/FishingTests.cs`:
  - a gathering of 1 everywhere gives the very same shoals (id, kind and place) as none;
  - a gathering that is higher in one half moves the shoals there, and a gathering of 0 empties the sea.
- **The rule,** `core/Experiments/E1323/Gathering.cs`, built from W15's `SeaCurrents` on the islands' plan (the
  islands `PlanWater` reads). A square within an island's waters (400 m) gets 1, as today. An open-sea square gets
  `scale x (floor + edge + eddy)`:
  - **edge:** a band along each stream's foam line (where W15's stream fades to half, 2 km either side of its middle),
    a bell 300 m wide each way;
  - **eddy:** for each island whose waters the current runs past at 0.2 m/s or more, a patch 800 m down-current of its
    shore, 700 m long and 400 m wide or more; for each channel current, a patch past its mouth, 600 m long and as wide
    as 400 m plus 0.4 of the gap;
  - **floor** 0.25, and `scale` found by halving so that the count of open-sea shoals in the sea is exactly today's.
- **The measure,** `core/Experiments/E1323/Program.cs`, its own console program. Seed 1. The sea is 20 km square,
  centred east-west on home, with the stream nearest home 6 km up from its south edge. Run with
  `dotnet run --project core/Experiments/E1323 -c Release -- docs/research/experiments/1323-fish-along-streams`
  (about 15 s on 4 cores). It writes `numbers.md` (the whole print) and the two charts.

## What was measured

The sea holds 6 islands, one channel current (between home and its neighbour) and 5 eddies (4 off islands, 1 off the
channel). Today: 22,900 shoals, 22,012 of them in open sea. With the rule: 22,902, and the same 22,012 in open sea.
The 2 more are squares on the edge of an island's waters, where the rule reads the shoal's place and the count reads
the square's middle. The kinds hardly change: flying fish 11,833 → 11,948, skipjack 7,204 → 7,128, tuna 2,975 → 2,936.

**Where the fish are, open sea only:**

| | area km² | shoals a km², today | with the rule |
|---|---|---|---|
| within about 470 m of a foam line | 33.8 | 55 | **157** |
| an eddy off a point or a channel's mouth | 2.6 | 58 | **150** |
| thin water (neither) | 327.0 | 57 | **45** |
| all open sea | 386.0 | 57 | 57 |

**A line dropped at a spot** (every 25 m), the share of spots inside a shoal's reach (`LineShoal.Holds`):

| | today | with the rule |
|---|---|---|
| within about 470 m of a foam line | 20% | **50%** |
| an eddy | 21% | **47%** |
| thin water | 21% | **17%** |

**Along a 20 km straight run,** the open-sea shoals within reach. Runs 1 and 2 follow the stream's two foam lines (the
straight line strays at most 334 m from the curved line). Runs 3 to 6 are open water 5 to 9 km from the stream.
Run 7 crosses the belts north to south. Today and with the rule:

| run | within 100 m | within 250 m | within 500 m |
|---|---|---|---|
| 1, along the north foam line (24% of it in islands' waters) | 180 → 515 | 416 → 1,241 | 889 → 2,357 |
| 2, along the south foam line | 223 → 608 | 532 → 1,502 | 1,055 → 2,680 |
| 3, open water 7 km north | 229 → 181 | 597 → 476 | 1,146 → 905 |
| 4, open water 5 km north | 231 → 167 | 567 → 437 | 1,127 → 884 |
| 5, open water 9 km north | 198 → 165 | 503 → 407 | 1,045 → 820 |
| 6, open water 5 km south | 217 → 167 | 553 → 443 | 1,116 → 875 |
| 7, across the belts | 212 → 228 | 539 → 574 | 1,060 → 1,128 |
| **foam runs over open runs** | **0.9 → 3.3** | **0.9 → 3.1** | **0.9 → 2.9** |

**The floor tried,** the same count of open-sea shoals each time (thin water today: 57 a km²):

| floor | thin water, shoals a km² | on a foam line's band | foam run over open run, within 250 m |
|---|---|---|---|
| 1 | 53 | 88 | 1.5 times |
| 0.5 | 50 | 116 | 2.0 times |
| **0.25** (used) | **45** | **157** | **3.1 times** |
| 0.1 | 36 | 234 | 6.0 times |
| 0.05 | 28 | 296 | 9.7 times |
| 0 | 4 | 401 | 117 times |

What it says:

- **The foam line does nearly all the work.** The eddies are few and small (2.6 km² of 386 here). They gather fish,
  but a crew meets them only off the islands a current passes. The foam line runs the whole belt.
- **Run 7, across the stream,** gains a little (539 → 574). A crew crossing a stream crosses two short rich bands, and
  only a crew that turns to run along the line gets the meal.
- **The open sea today is already rich.** One 50 m square in seven holds a shoal, and a line dropped anywhere is in
  one a fifth of the time. A rule that keeps the count can only take from thin water what it gives the foam line, so
  the contrast a crew feels is the floor's choice, above.

## The charts

North up, 20 m a pixel. Each yellow pixel is an open-sea shoal, each pink pixel a shoal in an island's waters. The
sea is bluer and greener the faster its current, with pale-cyan arrows for the current's way. White lines are the
foam lines, land is green-brown, shallows sand. The runs are dashed and numbered at their west ends (7 at the
bottom).

- `docs/research/experiments/1323-fish-along-streams/today.png`: today. The shoals are even everywhere.
- `docs/research/experiments/1323-fish-along-streams/gathered.png`: with the rule. Dense yellow bands lie along both
  foam lines, with a faint plume past the channel by home, and the rest is thinner.

## What waits for Unity or for players

- **Currents in play** (W18, W19): until the sea's currents are built, the rule has nothing to read in the game.
- **Whether the birds show it.** The fish signs (`FishSigns`) read the shoals near the boat, so birds over the foam
  line should follow the shoals with no new code. Whether a crew sees them gathered there from the deck, and
  learns that "foam and birds" means fish, is for a Unity build and for players.
- **The floor.** 0.25 keeps the open sea worth fishing. 0.1 makes the foam line plainly the place. That is the user's
  call, and a playtest's.

## Checks (cloud, no Unity)

- `dotnet test core`: all 34 projects pass, `Tests.Life` 40 tests with the two new ones.
- `node tools/check/long.mjs --run`: the one long class naming the change (`EditorNumbersTests`, by the name
  `Program`) passes, 5 of 5.
- `node tools/work/lint.mjs`: no errors.
- `node --test "tools/**/*.test.mjs"`: 453 pass, 3 fail, the same 3 as on develop (the two picture comparisons and
  the release dry run).
- **Unity-side C# compiled with Roslyn.** `Boat.Life` and the 15 assemblies it references, 389 files, were compiled
  against the stand-in `UnityEngine.Modules` 2021.3.33, without `UNITY_EDITOR`, on develop and on this branch. The
  errors are the same 108, message by message, none new: all are Unity.Mathematics and URP types the stand-ins lack,
  and none is in `Life/`.
- **For a Unity builder to compile:** `unity/Assets/Boat/Scripts/Life/FishingGrounds.cs` (an optional constructor
  argument; no caller in Unity changes).
