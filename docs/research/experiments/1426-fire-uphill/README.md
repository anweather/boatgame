# #1426: a valley fire that runs uphill

**Verdict: take it, the core's half. The look and the play need Unity.** If each cell above a burning one is owed an
upslope share, counted in thousandths with no draw, a fire on a made hillside reaches 2.0 times as far up as down at
10 degrees and 4.2 times at 20. Those are the issue's aims, and flat ground is as before. On the valley isle's own
grass hill (14 degrees), a still fire lit at the foot runs 65 cells up in a minute where today it runs 39, and burns
3.7 times the ground. A fire lit 90 m up spreads uphill no faster than downhill. Half the isle's grass lies on 5
degrees or more, so the rule would show often. It has three limits: it doesn't slow a fire going down, it doesn't act
under about 7 degrees, and the uphill front comes out a little smoother than the ragged meadow fire.

## The question

Issue #1426, after Fire Safe Marin's "Understanding Wildfire Behavior": would a valley fire that runs uphill faster
than down make a hillside fire something a crew reads and keeps below? Today the cells carry no height
(`ValleyChem/CLAUDE.md`: "the core's fire and water know no slope"), so a fire climbs a hill no faster than it
crosses a flat.

## What was built

`core/Experiments/E1426/`, its own console program; it reads the core and changes nothing.

- `SlopeTrial`: before each tick (beside the valley's `Blow` and `Throw`), every grass or brush cell next to a
  burning cell and higher than it is owed a share in thousandths: `Gain x rise / run`. The share is weighted by its
  catch over plain grass's (1.43 on dry grass, 0.63 on lush), so dry patches run and lush ones hold. When a cell's
  owed share reaches a thousand, it is lit (`world.Apply`, not direct, as the embers are). No draw is made: the
  dice's stream is checked untouched after every run. Heights come from the isle file (`IsleFileGround.HeightOf`).
- `HillSource`: a made hillside, 384 x 384 cells of the valley's own ragged grass (`ValleyCells.Wetness`, Mid grass)
  on a plane at a set slope. It was run at six corners of the grass noise, the hill rising north and turned south
  (12 fires a slope), in calm air, for a minute (360 ticks). `Gain` was bisected for 2 : 1 at 10 degrees: 990, so 175
  thousandths a tick at 10 degrees, 360 at 20 and 572 at 30, on plain grass.
- The isle: a grass hillside found from the file's heights, with grass the whole way, a meadow at its foot and 14
  degrees on the mean, at cells (1232, 156) to (1242, 215), 24 m to 46 m high, above the north beach. A line of five
  3 x 3 fires across the slope was lit at the foot and again 90 m up, for a minute, still and in a 6 m/s wind up the
  hill, today and with the trial.

Run: `dotnet run -c Release --project core/Experiments/E1426 -- docs/research/experiments/1426-fire-uphill`
(about 2 minutes). All rows: [numbers.md](numbers.md).

## What was measured

**The made hillside**, cells reached in a minute (the mean of 12):

| slope | today: up / down | with the share: up / down | up : down | burnt, against today |
|---|---|---|---|---|
| 0 degrees | 24 / 24 | 24 / 24 | 1.0 : 1 | 1.0 |
| 5 degrees | 24 / 24 | 24 / 24 | 1.0 : 1 | 1.0 |
| 10 degrees | 24 / 24 | 53 / 26 | **2.0 : 1** | 1.7 |
| 15 degrees | 24 / 24 | 91 / 28 | 3.2 : 1 | 2.7 |
| 20 degrees | 24 / 24 | 120 / 28 | **4.2 : 1** | 3.5 |
| 30 degrees | 24 / 24 | 168 / 29 | 5.8 : 1 | 5.0 |

![Up to down by slope, against the rule of thumb](up-to-down.png)

![The made hill after a minute (uphill is up)](made-hill.png)

**The isle's hill**, in cells along the hill, a minute:

| fire | up | down | burnt |
|---|---|---|---|
| lit at the foot, still, today | 39 | 17 | 2,005 |
| lit at the foot, still, with the slope | **65** | 31 | **7,351** |
| lit at the foot, 6 m/s up the hill, today | 78 | 32 | 7,722 |
| lit at the foot, 6 m/s up the hill, with the slope | **94** | 33 | 9,877 |
| lit 90 m up, still, today | 54 | 41 | 6,686 |
| lit 90 m up, still, with the slope | 64 | 41 | 8,879 |

The beach caps how far down the foot fire can go: the sand is 17 to 30 cells below it.

![The isle's hill: fires at the foot and 90 m up, still (the foot is orange, the white mark is 90 m up)](isle-hill.png)

![The same in a 6 m/s wind up the hill](isle-hill-wind.png)

- **The rule of thumb is met** at 10 and 20 degrees, and from 10 to 30 degrees the curve keeps near "twice for each
  10 degrees". The steps in it (5 to 10, 20 to 25) come from counting whole thousandths against a grass cell that
  burns only 7 to 10 ticks.
- **Under about 7 degrees nothing changes.** A burning cell lights the one above it only if the share owed over its
  7 to 10 burning ticks reaches a thousand. At 5 degrees it is 86 a tick. A sixth of the isle's grass lies between 5
  and 10 degrees. The real task could carry the owed share over from the cell below, or owe it from the diagonals as
  well, so gentle slopes count a little.
- **Wind and slope add up**: up the hill in a 6 m/s wind, the foot fire runs furthest (94 cells), as the issue
  wished.
- **Downhill is not slowed.** The core's own spread is the same every way, and slowing it means a change to the
  chemistry core's `SpreadChance`, a package change. Up : down comes from the uphill run alone, so "creeps down"
  only means "no faster than on the flat".
- **The front.** On the made hill, the uphill head is rounder and smoother than today's ragged fire. The catch
  weighting keeps the dry and lush patches showing, but less than on the flat.

## Verdict

**Take it, the core's half.** A crew can learn it in one line: a fire runs up a slope, and a fire above you is
safe, below you is not. It draws nothing, needs only the heights the drawing already reads, and costs one pass
over the burning cells a tick, like `Throw`'s.

**The real task:** `ValleyChemistry` keeps the isle's heights per cell and runs the upslope share before each tick
beside `Blow` and `Throw`. It saves the owed shares with the world, and its counted pass keeps the tick the same
whole or in parts. A test like `AStrongerWindDrivesTheFireFurtherDownwind` asserts 2 : 1 at 10 degrees, 4 : 1 at
20 and level on the flat. `ValleyChem/CLAUDE.md` then says the fire knows the slope. Gentle slopes and a slower
downhill are the user's to rule on.

**For a Unity builder:** film the valley's hill from the boat, with a fire lit at the foot and one on the top. Then
a play: can a player tell, before lighting it, which way the fire will run and where it is safe to stand?
