# D57. The world has warmth, and the sun by place (2026-12-14)

**Status:** Accepted

- **Decision:** the user, 2026-12-14, on the study `../studies/temperature-and-ice.md` (W08):
  - **The sun by place.** Longitude sets the local hour: home's hour plus an hour for every 10 km east, so night sweeps
    round the wrapping world. Latitude sets the sun's height and shapes the biome a little. Home is kept at its
    present 15 degrees, so home's views are unchanged; the ice wall is at 60 (a low sun, long shadows, long nights)
    and the sand coast at 0 (overhead).
  - **The world's warmth** is one plain function every module reads: latitude, the local hour, sun or cloud, height,
    with the sea lagging the air. The study's table as written: frost only in the last 15 km before the wall, home
    warm (29 by day), the sand coast hot (41 on the sand).
  - **Ice melts by its size**, on the game's day as fish spoil: a bare 1 m block lasts about an hour of play at home.
    Melting goes by the open surface and lasting by the mass; it is far faster in water than in air, faster in sun.
    It is exact, never rolled (D2), and seen: dripping, rounding, the puddle, the meltwater in the bilge.
    **Packing** is softened from the real: a cover slows it 3 times, below deck 4, straw 15, sawdust 40.
  - **Snow only where it is cold:** rain above about 1 degree, so at home snow lies only on high peaks.
  - **The great winds follow the heat at the edges first:** a trade wind by the hot coast and an ice wind off the
    wall; the middle's belts stay as now. **Storms born where hot meets cold:** later, after a measure of where the
    stormy seas are today.
  - **The iceberg spell stays a spell** (X25, its 20 minutes), not the world's ice.
  - **The ice hauler** (the ice run) is tried on paper first (P8), then built.
  - **Seasons later:** a tilted world, the season from how directly the sunlight falls; nothing now closes that off.
- **Why:** the user wants a world whose north is cold and south hot, where night sweeps round, heat shapes the
  weather as on Earth, and ice is a cargo that melts by real rules: a run south that rewards reading the world (route,
  shade, cloud, packing) with no new button (D7). Keeping home's sun keeps every view of home as approved.
- **Reopen if:** P8 shows racing the melt is no fun at these numbers; the local hour makes two players' play
  together worse; the warmth's cost in frames or code is out of proportion to what it adds.
