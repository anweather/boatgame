# T06. The frame-rate check's views hold their own weather

**Size:** S · **Group:** process

## Goal

`tools/bench.mjs` measures the frame rate in fixed views, each frozen at
one moment of the world's weather. When a task changes when storms come
(B50, B55), what a view draws changes too, and its number moves with no
change to the cost of drawing: after peaceful home waters (B55) the
island view lost 7.7% only because the village's sky had cleared. A check
that moves for that reason cannot tell a real cost from a different sky.

## Build

1. Each view says the weather it is drawn in (the wind level, the cloud,
   whether a storm stands overhead or in sight and how far, rain), and the
   tool sets that weather directly, without going through the seed's
   storms, the home waters or the pace. The views' weather is written in
   the views' file beside their place and clock.
2. Keep today's seventeen views and their names; give each the weather it
   was meant to show (fair-sea: fair; the-storm: a great storm overhead;
   island: a fair day at the village, with one storm on the horizon).
3. The bench prints, for each view, the weather it drew, so a reader sees
   it was the one asked for.

## Done when

- With the home waters set to 1 and to 0 (`-home-share`), and the storm
  interval at 1.5 and at 3 days: each view's median of three within the
  PC's noise (7%) of the others.
- Three runs on the tip, the new numbers in `unity/docs/tools-and-checks.md` beside the
  old, and the curator's 7% rule written into `docs/backlog/README.md`
  ("One task", the checks) in place of each spec's "within 3%".
- `node --test "tools/**/*.test.mjs"`; lint clean.
