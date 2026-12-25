# #1329: where the log raft stops coming back, and whether a wider raft rides out the scripted storm

**The question:** where does the log raft stop coming back (her righting lever from upright to upside down, with
nobody, one and two aboard, and two on her high side), is she as steady upside down as upright, and how high a
breaking crest beam-on puts her over? So would her 2.4 m beam, the crew's weight on the high side, or a wider raft
(3 m, 3.5 m) ride out the scripted storm?

**Verdict: don't** widen the raft or make the crew's weight a tool for this. In the core the 2.4 m raft already rides
out the scripted storm adrift beam-on, with or without crew, wherever they kneel: across 540 five-minute runs, no raft
of any beam flipped over once she had been afloat for 2 seconds. Every flip came in her first 2 seconds, when she had
just been put down on a storm sea that was already running, before any crest reached her. Why the raft in the game
ends upside down **needs Unity to tell** (see "What a Unity builder must still do"). The likeliest cause is that same
first moment, when the scripted run puts the storm's whole sea under her at once.

## What was built

`core/Experiments/E1329` is a console program that reads the core (`World.csproj`) and changes nothing in the game.
It takes `lever`, `storm`, `storm-sloped`, `storm-now` or `all`, and a folder.

- **The righting lever in still water.** The raft's own `HullWater` on a flat `OpenSea` is held at each heel from 0
  to 180 degrees, one degree at a time. At each heel she is raised or lowered until the water's push carries her
  weight, and the turning part of that push about her weight's middle (`TorqueByKind[0]`) is divided by her weight,
  which gives the lever in metres. Above 0 the lever rights her; below 0 it turns her the rest of the way over. Her
  weight is summed as the game sums it (`CoreBoat.Weigh`, `BoatWeight`). With nobody aboard she weighs 745 kg (the
  design's 820 kg less one crew), and each crew member weighs 75 kg, kneeling 0.55 m above the deck (`CrewHigh`). A
  crew on the middle kneels on her centreline; a crew on the high side kneels 0.3 m in from the gunwale that rises as
  she heels. The crew stay where they are in the raft's frame, as `CoreBoat` keeps them, even past 90 degrees.
- **Wider rafts** come from the public API: `BoatDesign.Raft` with `beam` set to 3 m or 3.5 m, her mass scaled by
  the logs added (820 kg becomes 1025 kg or 1196 kg), and `BoatDesign.Finned` run again. No game type is copied.
- **The ship** (`BoatDesign.Ship`, 143 t) gets the same lever curve for comparison.
- **The storm runs** reuse #1350's setup (`E1327Forced`): the sea built from the world's seed at (2600, -2600), the
  wind toward (-0.6, -0.8), twelve starts 97 s apart from 10 minutes into the run's clock, the raft laid beam-on to
  the wind and left adrift for 5 minutes, stopped when her heel (`Tipped`) passes 90 degrees and then watched 30 s
  more to see whether she stays over. Each start is run for each beam (2.4, 3, 3.5 m) and each crew (nobody, one or
  two on her middle, one or two on her weather side), which makes 180 runs a storm, all run with `Parallel.For`.
  The storms are:
  - **before B515** (`storm`, `storm-sloped`): level 5.4 with a 6 m swell 260 m long, the sea built at the wind's own
    level (Hs 12.9 m, 1 in 9). This was the scripted storm when the issue was written. It is run twice: once with the
    raft laid level and still, as #1350 laid her, and once laid along the sea's slope and moving with its water.
  - **since B515** (`storm-now`): `ForcedStorm.Over`, which is the scripted run's storm on develop today. That is level
    5.4 with the sea built a level under it and a 6 m swell 320 m long (Hs 9.9 m). The raft is laid along the sea.

  Every step logs the sea's height along her weather gunwale and her lee gunwale (from the hull's own corners) and
  how hard the sea breaks at her weather gunwale (`HullWater.BreakingOf`, 0 to 1). When she flips over, the log keeps
  the time, those values at that moment, the most of them in the 3 seconds before, her heel a second before, and
  which side went up.

Every number comes from the world's seed. Nothing is drawn by chance.

## The righting lever

![The 2.4 m raft's lever by her crew, and the wider rafts](levers.png)

| raft | greatest lever (m) | at (deg) | the lever vanishes at (deg) | greatest lever holding her upside down (m) | stiffness upright / upside down (m a radian) |
|---|---|---|---|---|---|
| 2.4 m, nobody aboard | 0.78 | 24 | 90 | 0.79 | 5.9 / 6.2 |
| 2.4 m, one on her middle | 0.74 | 23 | 86 | 0.80 | 5.3 / 5.7 |
| 2.4 m, two on her middle | 0.71 | 22 | 82 | 0.81 | 4.8 / 5.2 |
| 2.4 m, two on her high side | 0.85 | 21 | 83 | 0.94 | 4.8 / 5.2 |
| 3 m, nobody aboard | 1.02 | 22 | 90 | 1.02 | 9.1 / 9.5 |
| 3 m, two on her middle | 0.95 | 20 | 85 | 1.02 | 7.8 / 8.3 |
| 3.5 m, nobody aboard | 1.21 | 20 | 90 | 1.22 | 12.2 / 12.9 |
| 3.5 m, two on her middle | 1.15 | 19 | 86 | 1.21 | 10.8 / 11.4 |
| the ship, nobody aboard | 0.92 | 66 | 117 | 0.53 | 1.3 / 1.5 |

- **She is very stiff early and gives up at about 90 degrees.** The lever climbs to most of its height within 10
  degrees and peaks at 20 to 24 degrees. It vanishes at 90 degrees with nobody aboard, which is what a box with its
  weight at half its depth must do, and at 82 to 86 degrees with crew kneeling 0.55 m above her deck. **A wider raft
  has a longer lever but vanishes at the same angle**: 3.5 m makes the lever half as long again (0.78 to 1.21 m) and
  doubles her stiffness, but the angle she can come back from stays at 90 degrees.
- **The crew's weight on the high side** moves the whole curve up by about 0.15 m near upright, a sixth more lever at
  20 degrees. By 60 degrees it is gone, because a crew kneeling up off the deck is then above her middle, not out to
  the side. It moves the vanishing angle only from 82 to 83 degrees. So it helps against a gust, not against a flip.
- **Upside down she is as steady as upright, or a little steadier.** The curve past 90 degrees mirrors the curve
  before it. The lever holding her over (0.79 m with nobody aboard) equals the one that rights her, and crew make it
  greater, because upside down their weight hangs below her. Once over, a raft stays over. All 8 rafts that flipped
  over in the storm runs were still upside down 30 s later.
- **The ship is the other way round.** She is soft upright (1.3 m a radian), her lever peaks at 66 degrees, she comes
  back from as far as 117 degrees, and she holds herself upside down less hard (0.53 m) than upright (0.92 m).

![The raft beside the ship](raft-and-ship.png)

## Adrift beam-on in the scripted storm

Each cell is one start. Red cells flipped over, at the time shown (m:ss); the dark red ones stayed over. Green to grey
cells rode it out, and the number is her greatest heel in degrees.

**The storm before B515, the raft laid level and still (as #1350 did it):**

![Storm before B515, laid level](storm-w30-level.png)

**The same storm, the raft laid along the sea's slope and moving with its water:**

![Storm before B515, laid along the sea](storm-w30-sloped.png)

**The scripted storm on develop today (since B515), laid along the sea:**

![Storm since B515](storm-now-sloped.png)

| storm and start | 2.4 m flipped over (of 60) | 3 m (of 60) | 3.5 m (of 60) | most heel, medians by crew (deg) | greatest crest at her weather edge, medians (m above the still level) | hardest breaking at her weather edge, medians |
|---|---|---|---|---|---|---|
| before B515, laid level | 6, all in the first second | 0 | 0 | 33 to 49 | 6.2 to 7.8 | 0.75 to 1.0 |
| before B515, laid along the sea | 2, both at 0:02 | 0 | 0 | 34 to 43 | 6.7 to 7.6 | 0.77 to 0.97 |
| since B515, laid along the sea | 0 | 0 | 0 | 31 to 40 | 5.5 to 6.0 | 0.70 to 0.85 |

The 2.4 m raft's flips, by crew (of 12 starts each):

| storm and start | nobody | one on her middle | two on her middle | one on her weather side | two on her weather side |
|---|---|---|---|---|---|
| before B515, laid level | 0 | 2 (0:01, 0:00) | 2 (0:01, 0:00) | 1 (0:00) | 1 (0:00) |
| before B515, laid along the sea | 0 | 1 (0:02) | 1 (0:02) | 0 | 0 |
| since B515, laid along the sea | 0 | 0 | 0 | 0 | 0 |

**At the moment she went over** (the full table is in `numbers.md`), every one of the 8 flips was the same:

- It came in her first 2 seconds, at start 6 or 8 when laid level and at start 2 when laid along the sea.
- She was in a trough, with the sea at her weather gunwale 3.1 to 4.6 m below the still level (0.6 m below it at
  start 2).
- Nothing was breaking at her weather gunwale: 0.00 at that moment, and at most 0.16 in the 3 seconds before.
- The sea's slope across her was 6 degrees or less.
- She went over **to weather** (her lee side came up), the wrong way for a crest that knocks her down.
- Only a raft with crew kneeling on her flipped. The empty raft and the wider rafts never did.

So none of these flips is a crest putting her over. Each one is a raft with her weight raised by crew, put down still
on water that was already moving in a big sea, and thrown over before she could settle. That also explains #1350's
"2 of 12 with one aboard" in the same storm with the same starts: in this experiment those are starts 6 and 8, at 0:00
and 0:01.

**After her first 2 seconds, no raft flipped over in any of the 540 runs, or 45 hours of drifting beam-on.** That
held for every beam, every crew place and both storms. Her greatest heel had a median of 31 to 49 degrees and topped
out at 61 degrees, against a lever that vanishes at 82 to 90 degrees. She took crests reaching 5.5 to 7.8 m (medians; 11.3 m at most) above the
still level at her weather gunwale, and breaking there at its hardest (a median of 0.7 to 1.0), and came back each
time. A wider raft heels a little less (medians 31 to 41 degrees at 3 to 3.5 m against 34 to 49 degrees at 2.4 m),
and crew on the weather side save only a few degrees. Neither changes the outcome, because she already rides it
out. This experiment found no crest in the game's scripted storm that puts her over.

## What this means

- In the core, the raft's beam is not why she ends up upside down: 2.4 m is enough for the scripted storm, old or
  new. A wider raft or a crew-weight tool would not change the answer, so neither is worth building for this.
- The one way the core puts her over is being dropped, crew aboard, onto a big sea that is already running. The
  scripted run does something close to that when it forces its storm: the sea is built at once from the forced
  weather, under a raft that was on a calmer sea a moment before. That is the first thing to check in Unity.
- Once she is over she stays over (equally steady upside down, as the issue guessed). Whatever puts her over in the
  game, she will not right herself, so a crew must right her by hand or swim for her.
- If the game's flips turn out to come from crests rather than the start, the answer is the sea's (#1327) or that a
  raft must run before a storm, not her beam, because a wider raft vanishes at the same 90 degrees.

## What a Unity builder must still do

The core lacks things the game has: the players' bodies standing rather than kneeling, the sail set and the mast
leaning her, steering, and the moment the scripted run forces the storm. So:

1. In the scripted run (`Castaway.Storm`), log the moment the raft first passes 90 degrees of heel: the seconds since
   the storm was forced, her heel a second before, which side went up, the sail set and the mast, each player's place
   and pose (standing, kneeling), and the sea's height and its breaking at her weather gunwale.
2. If she goes over within the first seconds after the storm comes on, the fix is in how the storm starts: raise the
   forced sea over some seconds, or lay the raft along the new sea and moving with its water. The raft's shape is not
   the fix.
3. If she goes over later and under sail, the answer is the sail (reefing or striking it in a storm) and the run's
   helm. If she goes over later, adrift, with nobody standing, the core and Unity disagree, and that disagreement is
   the bug to find.

## Files

- `core/Experiments/E1329/`: `Program.cs` (the levers, the storms and the pictures), `Plot.cs` (the curves),
  `Png.cs` and `Font.cs` (from E1293).
- `numbers.md`: every table, including the lever every 5 degrees for each raft and the ship, and every flip's row.
- `levers.png`, `raft-and-ship.png`, `storm-w30-level.png`, `storm-w30-sloped.png`, `storm-now-sloped.png`.
