# T59. A crashed or short run fails, and two players who shared nothing do not "agree"

**Size:** S · **Milestone:** M1 · **Needs:** nothing · **Found by the review of the first audit batch** (`docs/studies/audit-2026-11-22/review-batch1.md`, findings 6 and 7)

## Goal

Checks still pass when the thing under them crashed or did less than asked.

## Build

1. `golden.mjs compare`: a view in the views file with no taken picture fails (`golden.mjs:88` drops it today).
2. `bench.mjs`: a view with a kept line and no row in the table fails; `nightly.mjs:74` does not report a crashed
   bench as "held to its lines".
3. Two players (`tools/lib/reports.mjs:168`): copies that share no boat or no player fail; a count of what was
   compared is printed. After `e5bd97ff` a player trailing 5 m behind along the host's path passes: bound it by time
   as well as by the span (say the limit and why).
4. Takes (`views.mjs`, `golden.mjs take`) set the detail level and the pace they mean, not the machine's saved ones.
5. The shader-global lint finds the five writes the review lists as missed.

## Done when

- Tool tests: a bench table missing a view, a golden take missing a view, two reports with no boat in common, and a
  player trailing 5 m for 10 s each fail.
- The lint's list of shader globals and their writers, with the five now found.

## Not in this task

- The horizon's rules (T58).
