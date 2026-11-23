# T64. The slow set runs after each batch, in the nightly's clone

**Size:** S · **Milestone:** M1 · **Needs:** nothing · **The user, 2026-11-22** ("Can't have hours per batch." "Regression test the batch. Bisect to find regressions.")

## Goal

The slow checks leave the builder's batch (`docs/backlog/README.md`, "The batch's regression test") and run after
the merge in the nightly's own clone, so a batch turns round in minutes and a slow failure is still found the
same hour and bisected.

## Now

`tools/nightly.mjs` (T42) runs at 03:00 in `C:\Users\Andrew\Nightly\boatgame`. It waits for the graphics lock to be
free and then holds it for its whole run (about 50 minutes), which would stop a builder's next batch.

## Build

1. `node tools/nightly.mjs --after-batch`: the slow set on the tip (the core's whole long set, every guard, the
   full scripted run, two and three players, every picture; not the playthrough's films, and the frame rate only
   when no builder's tool has held the lock in the last ten minutes), taking the graphics lock a step at a time
   and giving it up between steps, so a builder's tools take their turn.
2. It names the range of commits since its last pass, what failed first, and prints the bisect command for that
   check over that range (`node tools/stack.mjs bisect <base> -- <the check>`).
3. One line a run in `C:\Users\Andrew\Nightly\summary.md`, and the report page as the night's.
4. Started by the curator after a batch's push (say in `tools/CLAUDE.md` how), and skipped with a line when one is
   already running.

## Done when

- A run after a batch beside a builder's tool taking pictures: both finish, each waiting its turn (the two logs'
  lock lines).
- A commit that breaks a guard on purpose, pushed to a scratch branch the run is pointed at: the run names the
  range and the bisect command, and the bisect lands on that commit.
- The run's time alone on the PC, in the log.
- The check layers the change touches.

## Not in this task

- A second Editor for the slow set beside a builder's.


