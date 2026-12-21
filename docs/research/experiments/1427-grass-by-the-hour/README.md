# #1427: the valley's grass catches by the hour and the weather

**Verdict: take it, the core's half. The signs need Unity.** Treat the grass as a 1-hour fuel: its water follows the
air's balance by the hour (the game's own `Warmth.Air`), dew and fog wet it, rain soaks it, and an hour's lag
smooths it all. Add the water above or below the clear day's mean to every grass cell's `Wetness`, 300 65536ths a
point. Then the same fire on the broad meadow burns **2.8 times** as much ground in two minutes at 16:00 on a dry
day as at 06:00 after fog (1.7 times in a light wind), and the dawn fire stalls on more patches. The aim was two to
three times. The clear day's mean is today's grass, so nothing changes on the average. Whether a player reads it
from a dew sheen and a dry crunch is Unity's to tell.

## The question

Issue #1427, after Fire Safe Marin's "Understanding Wildfire Behavior": would the valley's grass catch more or less
easily by the hour and the weather? It would be dew-wet and slow at dawn and in fog, driest in the late afternoon,
and soaked by rain but dry again an hour or so after. That would make when to light a meadow, or to cross one near a
fire, a choice. Today each patch's dryness is fixed by its place for ever (`ValleyCells.Wetness`).

## What was built

`core/Experiments/E1427/`, its own console program; it reads the core and changes nothing.

- `DrynessTrial`: the fine dead grass's water (%) through a day, stepped a minute at a time over three days until it
  repeats. It follows Simard's equilibrium (the US fire-danger rating's fine-fuel balance) from the air's warmth at
  the valley by the hour (`Warmth.Air`, island ground: 14.9 degrees at 05:00, 27.2 at 14:00). Humidity comes from a
  dew point at the night's coldest, so the air saturates toward dawn. Over 97% humidity, or in fog, the grass is
  wetted toward 30% (dew). Rain soaks it toward 35% with a quarter-hour lag; otherwise the lag is an hour. The game
  has no humidity, so the dew point is the trial's own assumption. Fog and rain are given by the hour here. In play
  they would come from the weather over the isle.
- The water's distance from the clear day's mean (15.4%) is added to every grass cell's `Wetness`, `PerPoint`
  65536ths a point, before `DryBelow` and `LushFrom` are read (`DrynessTrial.GrassAt`). In the run, the awake
  cells' grass is re-typed after the first step, as a real task would re-type awake chunks when the hour moves the
  offset.
- The fire is the one of `AMeadowFireBurnsARaggedFrontLongerDownwind`: a 3 x 3 on the broad meadow (474, 1258),
  here for two minutes (720 ticks), still and in 4 m/s east. It was run at the offsets for 06:00 after fog, 16:00
  clear and today (0), and from -16000 to +16000. `PerPoint` was swept from 150 to 1000 and the nearest to the aim
  taken. The dice's stream was checked untouched after every run.

Run: `dotnet run -c Release --project core/Experiments/E1427 -- docs/research/experiments/1427-grass-by-the-hour`
(about 2 minutes). All rows: [numbers.md](numbers.md).

## What was measured

![The grass's water by the hour: clear, a foggy morning, rain at noon](grass-water-by-hour.png)

| hour | clear | fog 03:00 to 08:00 | rain 12:00 to 13:00 |
|---|---|---|---|
| 06:00 | 29.1% | 29.5% | 29.1% |
| 08:00 | 25.4% | **29.8%** | 25.4% |
| 10:00 | 16.8% | 17.4% | 16.8% |
| 14:00 | 9.3% | 9.3% | **18.1%** |
| 16:00 | **8.6%** | 8.6% | 9.8% |

How strong (`PerPoint`), as the burn at 16:00 over the burn at 06:00 after fog:

| PerPoint | still | 4 m/s east |
|---|---|---|
| 150 | 1.7 | 1.3 |
| 200 | 2.0 | 1.4 |
| **300** | **2.8** | **1.7** |
| 400 | 4.6 | 2.0 |
| 700 | 13.2 | 3.7 |
| 1000 | 52.4 | 7.1 |

At 300, the broad meadow (121 x 121 cells round the fire):

| when | offset | dry / plain / lush | burnt in 2 min, still | in 4 m/s |
|---|---|---|---|---|
| 06:00 after fog | +4224 | 11% / 59% / 30% | 9,398 (0.50 of today) | 22,436 (0.64) |
| today, the clear day's mean | 0 | 22% / 63% / 16% | 18,674 | 34,817 |
| 16:00, clear | -2058 | 29% / 61% / 10% | 26,652 (1.43) | 38,865 (1.12) |

![The meadow at dawn after fog, as today, and at 16:00, each with two minutes' burn](meadow-dawn-and-afternoon.png)

- **Dawn stalls, the afternoon runs**, 2.8 times the ground still and 1.7 in a light wind. The dawn fire leaves
  more unburnt grass hemmed in by its burn: 4.3% of its area against 2.7% at 16:00.
- **Dew alone does most of it.** A clear dawn is nearly as wet as a foggy one (29.1% against 29.5%). Fog's mark is
  how long it lasts: at 08:00 the fogged grass is still 29.8% where the clear is 25.4%.
- **Rain at noon** soaks the grass to 35%. It is back under today's mean about an hour and a half after the rain
  stops, and as dry as a clear day's by 17:00.
- **The strength is a choice.** At 1000 a point, the dawn fire nearly dies (730 cells) and a meadow is safe to cross
  at dawn. At 300 it only slows. The user rules which they want.
- **The grass changes type through the day.** Dry, plain and lush grass already differ in colour
  (`materials.json`), so the meadow would yellow in the afternoon and green at dawn. That may be the sign itself, or
  a shift the look must hide.

## Verdict

**Take it, the core's half.** It is a sum of the clock and the weather, with no draw (D2). It keeps today's isle as
the clear day's mean, and gives the crew a reason to wait for the dew or to hurry before the afternoon.

**The real task:** `ValleyCells` takes a whole-isle `Dryness` offset added to `Wetness` before the thresholds.
`ValleyChemistry` works it out from `HomeHour` and the weather over the isle in the last hours (fog, rain; the 5e
game's own weather still never acts). It re-types the awake chunks' unburnt grass a chunk at a time when the offset
crosses a threshold, and a chunk that wakes is made with the offset of its hour. Tests: the same fire burns 2 to 3
times more at 16:00 than at dawn after fog, and the clear day's mean is today's grass. Slopes facing the sun drier
(aspect) can follow #1426's heights.

**For a Unity builder:** a dew sheen on the grass at dawn and after fog, a drier, crisper footstep in dry grass, and
whether the grass's own colour shift reads or jars. Show the meadow at dawn and at 16:00 side by side, then a play:
does a player wait for the dew, or hurry before the afternoon?
