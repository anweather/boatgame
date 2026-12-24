# D32. The world atlas is a chart in a browser (2026-11-23)

**Status:** Accepted (the user, 2026-12-23, #1710: for us who build, not for players; proposed 2026-11-23, "let's see what
it would take to get a medium fidelity html version of the generated world map")

- **Decision:** `dotnet run --project core/Islands -c Release -- atlas [seed] [folder]` renders every island of a
  world once from above (the island maker's own heights, grounds, crops and ways; its deep water clear), each at
  2 to 8 m a pixel up to 256 pixels, packed onto 2048-pixel sheets; writes `world.json`, a first line for the world
  (its size, the five great cities, the sea lanes and their traders' timetables) and a line an island (where it is,
  its biome, size, profile, points, draw, sites with rooms and parts, ways, cave mouths and landings); and copies
  `tools/atlas/index.html` beside them. The page is a canvas chart: pan, zoom, wrap east to west, dots far out and
  the island pictures near, sites, labels, ways, the cities' lanes and their traders moving on a day slider, a card
  for each island, the biomes' legend to pick one out, the five cities to fly to. The output goes to
  `tools/atlas/out/` (not in git).
- **What it took:** about 47 s on 4 cores for seed 1's 521 islands; 11 sheets and 1.8 MB of data, 14.6 MB in all.
  Medium fidelity: an island's picture is at most 256 pixels, so a huge island is 8 m a pixel and its streets are
  the data's lines drawn over it; the hand-made home, wreck and forest islands are drawn from their heights alone.
- **Next, for high fidelity:** pictures in tiles at two or three levels (as a slippy map), the sea's depth and the
  lanes' routes round the land, the weather and the storms from the seed at the slider's hour, and the chart the
  players draw (D25's charted share) laid over the true one.
- **Built by:** `core/Islands/Atlas.cs`, `tools/atlas/index.html`.
- **Since 2026-12-24 (#1710):** `tools/world-page/`: any seed, made in the browser by the game's own C# compiled to WebAssembly, so
  nothing is made beforehand; asked in plain words, and a passage timed by raft and ship. `tools/atlas/` stays, with its
  drawn views of the sights, which the new page has not.
