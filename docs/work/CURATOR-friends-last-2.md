# From the curator, 09:32 (UTC-7), for the one who joins. Take this file out when it is read

**The Mac compiles the long shaders ahead** (the ground, the sea, the houses, the grass: 20 to 40 minutes), from this branch at 576496abc with c37351fa1, 73a6546bc, da2b2848a, bb645f43d and its own 64c4240d0. What has the same text in your closed commit is there already. So, where they meet, please the same text as the Mac's:

- **Land.shader, 73a6546bc against bb645f43d: take bb645f43d's three lines whole** ("bool bedAlone = allBeach && overSea < 0.0, wetNear = ..., longDry = false; ..."): they hold the other's condition already. In tools/sea-bench take the side of 73a6546bc.
- **The heaps (b48cf54a7) and the storm (0b4e4d1e2) meet c37351fa1** in ClearAir, PlainHeaps, SkyCommon and Sky.shader: that is yours to settle, by the bench; the sky compiles in five minutes.
- After that no line of Land.shader, Sea.shader, Kit*.hlsl or Grass.shader changes but for a fault: each costs the gate ten minutes. (perf/the-first-beach has a newer commit than the one I named, 864c0b463: leave it out unless it mends a fault.)
- The guard that flies from place to place must pass on your closed commit: 64c4240d0 holds its mend.
