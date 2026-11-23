# R08. The player's moving, hands and view are parts that do not edit each other

**Size:** M · **Milestone:** M1 · **Needs:** R01 · **The user, 2026-11-22** (D22)

## Goal

`Sailor.cs` has had 53 commits and the most lines removed of any file; moving, jumping, diving, carrying, resting, flying, hands and the view all pass through two functions. Split once (B170) and filling again.

## Build

1. Each way of being (walking, swimming, diving, flying, aboard, at a hold, resting) a part with its own file that the player hands the frame to; adding one adds a file.
2. The view (first and third person) apart from moving.

## Done when

- Nothing a player sees or does changes: both scripted runs' hashes the same to the bit, the golden views and the horizon set within their limits against the tip, two players agree.
- The `body`, `hands`, `jump`, `walk` guards as on the tip.
- The longest function in `Sailor.cs`, before and after; the files a new way of being would touch (one).
- The check layers the change touches.

## Not in this task

- Any change to how the player moves.
