# D3. The sea is one function on a shared clock (2026-11-14)

**Status:** Proposed (built: `SeaClock`, the host's clock shared through `Net/NetWorld`; two copies on one machine put the raft within half a metre of each other; never two machines)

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
