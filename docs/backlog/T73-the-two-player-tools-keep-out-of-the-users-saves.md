# T73. The two-player and nightly tools never touch the user's own saves

**Size:** S · **Milestone:** M1 · **Needs:** nothing · **Found by the PC's builder; the user's saves were emptied once by a probe**

## Goal

`net.mjs` copies the user's save folder out, deletes it and copies it back, and the nightly's slow set runs two players in that same folder. A run that dies between the two leaves the folder empty, as happened on 2026-11-23 (the copy kept at `unity/Builds/saves-kept-0304/`).

## Build

1. Every tool that starts the game gives it a save folder of its own (the game takes its save path from the command line or the environment), and never reads, moves or deletes the user's.
2. A guard in the tools' tests: no tool names the user's save folder but to refuse it.
3. A view whose direction is `ship` in a list that lays no ship says so and quits, where today the picture-taker crashes and `views.mjs` waits out its timeout.

## Done when

- `net.mjs`, the nightly's slow set and the scripted run each run with the user's save folder made read-only for the test: all pass, the folder's listing the same before and after.
- The tools' tests with the new guard.
- A `ship` view in a list without a ship: the tool's line and its exit within 30 s.
- The check layers the change touches.

## Not in this task

- Putting the user's saves back (the user's).
