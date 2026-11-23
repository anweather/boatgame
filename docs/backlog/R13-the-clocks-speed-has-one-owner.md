# R13. The clock's speed has one owner

**Size:** S · **Milestone:** M1 · **Needs:** R01 · **Found by R01 (D22)**

## Goal

`GameClock.Speed` is written from four modules (`NetSession`, `NetWorld`, `DebugMenu`, `FrameMeter`, `Helm`), `GameClock.Ahead` from the network, the menu and four measurers, `GameClock.Source` from two measurers. Rule 5 of the audit's rules: one writer for each global. `docs/studies/modules-2026-11-22.md` names each reach and its line.

## Build

1. The clock owns its speed: others ask for a speed with a name and a rank (the network's word over the menu's over a measurer's), and give it up; the clock works out the speed that stands. The same for `Ahead` and `Source`.
2. A test in the core or the Editor: two askers, the higher wins, giving up restores the other.
3. The Debug page says who holds the clock's speed now.

## Done when

- Writers of `GameClock.Speed`, `Ahead` and `Source` outside the clock: the count before, 0 after (a grep in the log).
- The new test.
- Nothing a player sees or hears changes: the quick scripted run's answer, the golden views and two players the same before and after.
- The check layers the change touches.

## Not in this task

- `Sky.driveSea` and `Colony.hourStandsStill` (their own tasks if the count shows them).
