# B172. The weather's rules out of the sky into the core

**Size:** M · **Milestone:** M1

## Goal

From the architecture review (`docs/studies/architecture-review.md`, §6, step 7; the user, 2026-11-20: "that's the plan"). The user favours ports and adapters: complex parts behind a narrow port, composed, not reached through globals. A refactor: nothing the player sees or feels changes unless the step says so, and the checks prove it.

- **What**: a core `WeatherHere` (`Felt`, `Breeze`, `FeltStrength`, `SeaStrength`, `Past`'s maths,
  the `Summary` words, `ForcedAt`) and `CloudNoise` (the noise tables as arrays). `Sky` keeps the
  drawing and the probes, at about 700 lines.
- **Gain**: the wind a sailor feels gets tested in the core, and `QuickRun` can use the real felt
  wind in place of its own.
- **Risk**: low-medium.
- **Size**: M.
- **Proof**: core tests against `editor-numbers.txt`; `node tools/weather.mjs kept`; the tour
  hash; `sailing.mjs` (the core run against the Unity run).
