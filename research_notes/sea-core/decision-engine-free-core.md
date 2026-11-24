# D4. An engine-free core for water and boats (2026-11-14)

**Status:** Accepted

- **Decision:** the sea and the boats are a plain C# library (`core/Sea/`,
  netstandard2.1, C# 9, no dependencies) with every number in `rules/*.json`.
  Unity will draw it and feed it input, using the same source; it never decides
  what the water does. Tests (`core/Sea.Tests`) and a scenario runner
  (`core/Sea.Runner`) run it without the Editor. Physics is in doubles at a
  fixed 100 Hz step; the host runs each boat (D1, D3), so it needn't be
  bit-identical across machines, only the same on the host from run to run.
- **Why:** the water is the game's core and needs fast, repeatable checks: "does
  the coracle swamp in a strong sea", "does the longship gain to windward". In
  Unity each of those is a play session; here it's a test. It's the 5e game's
  chemistry core pattern.
- **Reopen if:** the per-triangle model is too slow for the boat count we want
  (today about 0.6 ms per boat per step on one core), in which case move the hull
  sum to Burst jobs in Unity with the core as its reference.
