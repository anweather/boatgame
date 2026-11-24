# 2026-11-16: the boat speed table measured again (no players)

Not a playtest: the boats on autopilot (`tools/polar.sh`) after everything
that changed under them since the first measuring run (`2026-11-14-U1-probe.md`):
every boat's inertia was found wrong and put right (`Boat.SetUpBody`); the
raft got a bigger sail, much less drag and lighter oars (now `slips` 0.1, 12 m2,
150 a rower: B22); the crew are weighed where they stand (B27: the measuring
run's boats carry one crew member at the middle of the floor, standing for the
autopilot); and `--wind` now holds (it was set back by the weather at once,
so every earlier run sailed the weather's own wind). Wind fresh (wind level 2,
8 m/s), a 1.2 m sea, full sail, unless noted. Run by B20.

## The boats now

| Boat | Close reach (55°) | Beam reach (90°) | Run (180°) | Best | Upwind | Heel close-hauled | Rowing (flat) | Water shipped |
|---|---|---|---|---|---|---|---|---|
| Log raft | 4.3 kn, sideways drift 38° | 3.8 kn | 3.9 kn | 4.5 kn at 140° | can't | 3 to 4° | 2.9 kn | none |
| Dugout canoe | 2.4 kn, sideways drift 8° | 3.4 kn | 3.3 kn | 3.9 kn at 165° | 0.7 kn | 20 to 25° | 4.4 kn | 2 to 5% at 40°, 55°, 140° |
| Longship | 3.4 kn, sideways drift 11° | 5.4 kn | 4.7 kn | 5.8 kn at 140° | 0.9 kn | 4 to 6° | 4.2 kn | none |
| Canoe with outrigger | 2.4 kn, sideways drift 8° | 2.8 kn | 3.2 kn | 3.8 kn at 140° | 0.8 kn | 3 to 5° | | none; beam strain 20 to 25% |

The motor canoe at full throttle into the waves (`tools/fast.sh 2 0 60`, run
in open water: from the old start it ran up on the home island): 18 to 19 kn
for the whole minute, clear of the water 5.3 s in all, the longest flight
0.75 s, the hardest landing 8.3 weights, nothing shipped.

## What changed since the first measuring run

- **The raft is three to four times as fast** under sail (1.2 to 4.3 kn on a
  close reach; 1.1 to 3.9 on a run) and a little faster rowed (2.5 to 2.9 kn).
  That is B22's raft. It still cannot make any way upwind, and its sideways
  drift is as large as ever (it slides off downwind; the crossing is laid dead
  before the wind for that reason).
- **The canoe heels far more** close-hauled (11° then, 20 to 25° now) and ships
  a little water at three angles: its crew member is weighed kneeling on the
  floor, higher than the boat stats' old lump of crew at its keel. It sails a
  little faster on a reach (2.7 to 3.4 kn on the beam). It does not flip over.
  With crew weighed standing (0.9 m up, B27's first try) it flipped over at
  every angle.
- **The longship** is a little faster on a reach (4.6 to 5.4 kn on the beam)
  and points about as before (0.7 to 0.9 kn upwind). Rowed in flat water,
  unchanged (4.2 kn).
- **The outrigger** (not in the first measuring run): steady (heel 3 to 5°), a
  little slower than the canoe alone, its beams at a quarter of what breaks
  them.
- Nothing flips over or will not sail. No boat broke its mast (strain at most
  26%).
