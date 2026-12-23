# D3. The sea is one function on a shared clock (2026-11-14)

**Status:** Accepted (in force: the game is built on it. Its clock is the one game clock, D17; its waves are D12's; which
machine's sums count where players are apart is D19's)

- **Decision:** the open sea's height is a pure function of position, time,
  the world's seed and the weather. The shader draws it and the CPU samples it
  for buoyancy with the same maths. Its time is the network's shared clock,
  not each machine's own (the 5e game's `Ocean.cs` uses
  `Time.timeSinceLevelLoad`, which differs on each machine). The weather is
  likewise a function of the seed and the time (the 5e game's D10). So the sea
  is never sent: only each boat's position and rotation travel, from the host.
- **Why:** boats must float on the waves players see, and on the same wave on
  every screen. A computed sea costs no bandwidth and nothing to save.
- **Reopen if:** the sea has to react to the world in a shared way (a wave
  made by a landslide everyone must see the same), which needs sea state.
