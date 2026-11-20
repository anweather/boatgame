# B170. The player's intent as data, then the player's file split

**Size:** M · **Milestone:** M1

## Goal

From the architecture review (`docs/studies/architecture-review.md`, §6, step 5; the user, 2026-11-20: "that's the plan"). The user favours ports and adapters: complex parts behind a narrow port, composed, not reached through globals. A refactor: nothing the player sees or feels changes unless the step says so, and the checks prove it.

- **What**: a `SailorIntent` struct (move, look, hands, jump, rest, run) produced by an
  `IIntentSource`: `Devices` (keyboard, mouse, gamepad, settings, invert-Y), `Scripted` (today's
  `TestTake`/`TestLook`/`TestHands`/`TestMove`/...), and a `MenuGate`. `Sailor.Update` reads one
  intent. Then split `Sailor.cs` into feet, in-the-water and hands parts (§3).
- **Gain**: removes the biggest file's main tangle; the scripted run and tests drive the same path
  as a player; it opens the door to core tests of walking and jumping.
- **Risk**: medium, because `Probe` and `TourRunner` lean on the `Test*` hooks' exact timing within
  a frame.
- **Size**: M, about 400 lines moved.
- **Proof**: the tour hash unchanged (it is scripted through these hooks); `jump.mjs`, `rest.mjs`,
  `footing.mjs`, `landing.mjs`; `net.mjs` with two players.
