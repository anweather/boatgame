# B51. The birds keep their daily round in a 20-minute day

**Size:** S · **Milestone:** M1 · **Needs:** B50 (20-minute days)

## Goal

Birds are a warning sign of land (D14): a colony leaves its island after
dawn, fishes by day and flies home by dusk, so a bird seen flying at dusk
shows the way to land. Since the day became 20 minutes (B50), that round
no longer fits: the flight out and home, which takes as long as the
distance and the bird's speed say, now fills the whole day.

## Now

- B50's log: at hour 11 a tern is still on its morning flight. With the
  Editor holding one hour (a tool's still hour) a bird jumps 2.3 km when
  its stream wraps.
- `Colony.Hour` follows the day's length (B43).
  `BirdTests.ABirdsPlaceMovesNoFasterThanItFlies` was set to run at a
  48-minute day, the day it was made for.
- The birds are in `Scripts/Life/` (`Birds`, `Colony`, `BirdKind`).

## Build

1. Fit each kind's round to the day, whatever its length (settings allow
   10 to 60 minutes): out after dawn, fishing grounds by mid-morning,
   home by dusk, in the hours D14 gives. A bird never flies faster than its
   kind flies; where a short day leaves too little time, its fishing
   grounds lie nearer its island instead (say how near, at 20 minutes).
2. No jump when a stream wraps, at a held hour or a running one.
3. Nothing random (D2): the same on every machine.

## Done when

- `BirdTests.ABirdsPlaceMovesNoFasterThanItFlies` runs at a day of 20
  minutes and at 48, and passes at both.
- A test, at days of 20 and 48 minutes: for each kind, the share of its
  birds away from the island at dawn + 1 hour, at noon, and at dusk −
  1 hour, and at home 30 minutes of game time after dusk (a table in the
  log). At both lengths: most away at noon, nearly all home after dusk.
- The largest step any bird's place takes in one frame, over a whole day
  at a held hour and at a running one, is under what it can fly in that
  frame (a number).
- The scripted run: no number worse that this task did not mean to change;
  the always-checks; both lint rules clean.

## Not in this task

- New kinds of bird, or how they look.
