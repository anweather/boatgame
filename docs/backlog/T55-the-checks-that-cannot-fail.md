# T55. The checks that cannot fail are made to fail

**Size:** S · **Milestone:** M1 · **Needs:** nothing · **From the audit of 2026-11-22** (`docs/studies/audit-2026-11-22/plan.md`)

## Goal

The audit found three nightly headlines that pass whatever happens: two players "agree" whenever both copies wrote a report (`tools/lib/reports.mjs:105-128`), the frame rate is held only against last night (it halved in a week, 443 to 236 aboard, each step within 7%), and a golden view with no approved picture counts as passed.

## Build

1. Two players: compare the two copies' numbers (where each boat and player is, the clock, the sail and tiller) within stated limits; a copy that disagrees fails.
2. Frame rate: a kept line a view (`tools/bench-lines.txt`, set from the median of three on the tip's build with no Editor open); a view more than 7% under its line fails in `bench.mjs`, the batch and the nightly. The line moves only by the curator's commit.
3. Golden views: a view with no approved picture is reported as `NOT APPROVED` and the nightly's headline says how many; it no longer reads "as approved".

## Done when

- A report with one boat moved 20 m fails two players (a tool test).
- A view's line raised 10% fails the bench (a tool test).
- `tools/bench-lines.txt` with today's numbers, in the log.
- The check layers the change touches.

## Not in this task

- Making the game faster.
