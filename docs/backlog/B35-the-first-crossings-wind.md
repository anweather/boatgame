# B35. The first crossing's wind

**Size:** S · **Milestone:** M1 · **Needs:** nothing

## Goal

No weather can stop the first crossing (the user, 2026-11-16): a steady
wind blows from the starting island straight to the village's dock from the
moment you are wrecked until the raft arrives; after that the weather's own.
The glossary's word is **starting wind** (`breeze` in the code).

## Now

- The raft only runs within some 20 degrees of dead downwind (B22). The
  starting island is laid dead upwind of the dock for the world's *opening*
  wind; by minute 14 of the world's clock that wind has backed 60 degrees
  and risen, and a crew who took a quarter hour to build the raft cannot
  get there.
- **Written already, on the branch `task/B35-the-first-crossings-wind`**
  (commit "B35 in progress", by the curating session; start from it, do not
  begin again):
  - `Sky`: `breezeToward`, `breezeStrength`, `breezeUntil`, and `Breeze()`,
    which replaces the weather's wind with the starting wind before `breezeUntil`
    and gives way over `BreezeFades` (90 s), both for the wind now and for
    the wind the sea remembers (`Past`).
  - `Castaway`: `BreezeUntil` (for ever while it blows; the moment of
    arriving; never after a skip ahead or in an older save), `Blow()` (lets
    it go when the raft is within 60 m of the dock's head or 30 m of the
    home island's shore, and logs a `BREEZE let go` line), kept in the save
    (`Saved.breeze`), followed by a crew member's machine (`BreezeFollow`).
  - `NetWorld`: `breezeUntil` shared by the host.
  - `IslandPlan.BreezeStrength` 1.6 (the opening wind's own wind level).
  - `tools/tour.sh [quick] from <seconds>` and `-tour-from`: the scripted run's
    clock begins later in the world's weather; its lines go to
    `unity/Builds/tour-from.txt`.
  - `TourRunner.cs` had a line break inside a string at `3c3ebc4` and did
    not compile; mended on the branch.
- Measured once: the quick scripted run's crossing in 5 min 53 s (6 min 03 s
  before), the starting wind let go 60 m from the dock's head. **It tilted
  as far as 27 degrees (21 before).**

## Build

1. Read the branch's diff and put right anything wrong in it.
2. Prove it (below). Add what the proofs need (a log line of the wind on
   each machine, a test).
3. Find why the crossing now tilts as far as 27 degrees. The likely cause:
   while the starting wind blows the sea remembers it for all time, so the
   sea is fully raised from the first second, where the world's own sea at 30 s of the
   clock is young. Say what it is with a number. If one small, plain change
   brings it back to 21 or under without slowing the crossing past 6 min
   30 s, make it; if not, leave it and say so for the user (Q8).

## Done when

- `tools/tour.sh quick`, two runs: the crossing arrives in 5 min 30 s to
  6 min 30 s, all of its distance in the intended direction ("the way meant" in
  its line), and the log has the
  `BREEZE let go` line.
- `tools/tour.sh quick from 1200` (the weather's wind 65 degrees off the
  way and wind level 2.3) and `from 1900` (wind level 3.9, 120 degrees off):
  the crossing arrives in the same 5 min 30 s to 6 min 30 s in both.
- The same `from 1200` crossing with the starting wind off (one run, by a flag or
  a constant, not committed) does not arrive: the number that shows the
  starting wind is what gets it there.
- After arriving, the wind where the raft is is the weather's own within
  100 s (direction within 2 degrees, wind level within 0.05), by a number.
- Two copies that both begin wrecked: the joiner's wind is the host's
  (within 1 degree and 0.05 of wind level) while the starting wind blows and after
  it is let go.
- A save made while the starting wind blows loads with it blowing; one made after
  arriving loads without; a test in `tools/tests.cs`.
- The tipping: the cause and the number, and either the fix or the line for
  the user.
- The always-checks of `docs/backlog/README.md`.

## Not in this task

- Changing the raft, its sail or the distance (B22 is done).
- Leaving the village (Q3, B21), the stall in a light wind (B33).
- The sky: it stays the weather's own. If a storm stands overhead while the
  starting wind blows there is rain and a dark sky over a gentle sea; note it if
  seen, do not fix it.

## Notes

- `tools/weather.cs` shows the weather's wind over time; the starting wind's way
  is `IslandPlan.Wreck(seed).villageWay` (toward 215 degrees for seed 1).
- The scripted run's test scene 2 runs after the crossing has arrived, so
  it sails in the weather's own wind: with `from 1200` it will go badly, and that is
  not this task's.
