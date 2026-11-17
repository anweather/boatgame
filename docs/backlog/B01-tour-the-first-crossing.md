# B01. The scripted run sails the whole first crossing and says how long it took

**Size:** S · **Milestone:** M1 · **Needs:** nothing

## Goal

One line in `tools/tour.txt` that says how many minutes the first crossing
takes (the starting island to the village's dock) and how it went, so Q1 (how long
should it be) can be answered with a number, and so nobody ever again makes
the raft slower without seeing it.

## Now

- The scripted run (`tools/tour.sh`) plays eight test scenes of about a
  minute each; test scene 2 only sails the first 60 s from the starting
  island.
- The measurer (`Play/Probe.cs`) follows the raft between `Begin(name, way)` and `Report()`.
- Nothing steers: the test scenes hold the tiller amidships. Over 1.5 km the
  raft will not arrive by itself.
- Time can be hurried (`SeaClock.Speed`, F5), but that hurries the weather
  and the day, not the boat: the crossing has to be sailed in real time, or
  the physics run faster.

## Build

1. **A helmsman for tests**, in `Probe`: `SteerTo(Vector3? mark)`. While a
   target is set, each `Update` it sets the raft's `Boat.steer` from the angle
   between the raft's heading and the bearing to the target (proportional,
   clamped to -1..1; full helm at 40 degrees off). `null` lets go. It must
   not fight a player: only while a target is set.
2. **Report arrival:** `Probe` records the time at which the raft first came
   within a given distance of the target (`ArriveWithin`, 30 m), and `Report`
   says "arrived in M min S s" or "not arrived: N m short".
3. **Run the physics faster for this test scene only:** `Time.timeScale = 8`
   for the leg (set back to 1 after, whatever happens). Check first that the
   raft's speed at timeScale 8 is within 5% of its speed at 1 over the same
   60 s (the first-minute numbers are in `tools/tour.txt`); if it is not,
   use the highest scale that is, and say which in the line.
4. **A new test scene 9 in `tools/tour.sh`:** wrecked start, `SkipToRaft`, sail
   up, `SteerTo` the village's dock head (`Village.Instance.DockHead`), until
   arrival or 40 minutes of game time. Print the line. Then put timeScale
   back and let go the helm.
5. The line also carries what the measurer (`Probe`) already measures (aground seconds,
   tilt, share of the time aboard), plus **the least distance to the village the raft
   reached** if it did not arrive.

## Done when

- `tools/tour.sh` prints a ninth line of the form
  `9 the first crossing: arrived in 24 min 10 s | ...` (or says honestly that
  it did not arrive and how near it got), and the whole scripted run still takes
  under ten minutes of wall time.
- Run twice, the crossing time differs by under 3% (the world is fixed by
  its seed and clock: D2, D3).
- `Time.timeScale` is 1 after the scripted run, including when the test scene is
  interrupted (check with an eval after killing the script mid-leg).
- The other eight lines are unchanged within their usual run-to-run noise.

## Not in this task

- Changing the crossing's length or the raft's speed (that is B22, after Q1).
- A helmsman in the game itself.

## Notes

- If the raft cannot reach the dock because the wind has backed (it blows
  toward the north after about 40 minutes of world time), that is a finding:
  report it in the log with the wind at the time. Do not fix it here.
- The reef's gap is on the north-east (`IslandPlan.Home`, `gapBearing` 131);
  the dock head is inside the lagoon. Running aground on the reef on the way
  in is also a finding worth a line.
