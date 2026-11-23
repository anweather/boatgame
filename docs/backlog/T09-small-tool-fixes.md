# T09. Small tool fixes

**Size:** S · **Milestone:** M1

## Goal

Found on the way, `docs/backlog/LOG.md`: several small faults in the tools, found by T07, B58, B53 and B62.

## Build

1. `tools/tour-editor.mjs` parses (an apostrophe in its usage text).
2. `flax.mjs` and `loom.mjs` take the graphics lock while they save in Play mode (two clones share the save).
3. `bench.mjs` waits while another Editor is in Play mode or drawing (T06 found it halved the numbers).
4. `editview.mjs` works on its first run after a recompile (2 of 7 failed); `surf.mjs shots` no longer builds the removed `FrameMeter.View`; `sky.mjs` stops Play mode when it is done unless told not to.

Also (found by B87): `tools/calm.cs` labels the small waves' wind "wind 1.00 m/s" in a calm beside the sail's 0.00; label it as the waves' wind.

Also (found merging H02): `tools/tests.mjs` can lose the FAIL lines (it showed only "3 failed"; the class alone showed them); and no bench view draws the swell the game now draws (they fix it at 0.6 m): add one that does.

Also (found by H02): in the Editor `Castaway.SkipToSea` does nothing until the game is begun
(`Castaway.Begin`, as `glass.mjs` does); make every tool that skips begin first, or make the skip begin it.

Also (found by the second batch merge, 2026-11-18): an idle open Editor beside the bench costs the sea views about 8% (graphics card), so the bench must close the Editor or say it is open; the full run's kept file goes stale when a merge runs only the quick run (rewrite it whenever the full run is run); `tools/lib/machine.mjs` throws on Linux when loaded, so `weather.mjs --core` cannot run in the cloud.

Also (found by B129): the under-water look follows the player, not the camera being drawn, so a filming camera on the hilltop showed all under water while the player swam off the village; key it to the drawn camera.

Also (found by B124): `tools/water.mjs` cannot run (it uses `FrameMeter.View`, now `BenchView` with `ViewWeather`); a changed component default does not take effect in the open Editor's scene until the scene is reopened from disk (make the tools reopen it, or say so).

## Done when

- Each tool run once, by name, with its output in the log; `node --test "tools/**/*.test.mjs"` with a test where one fits; lint clean.
