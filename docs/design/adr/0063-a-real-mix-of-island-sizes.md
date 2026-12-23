# D63. The islands are a real mix of sizes: broad and vast islands, big city islands, archipelagos a minority (2026-12-23)

**Status:** Accepted (2026-12-23, by the user's standing rule: there are no players yet, so what changes worlds is taken). Amends D33 (the seascapes' shares and the islands in them) and D29's C95 (how big a city's island
is). Built in the island maker and always on, with no switch; not yet seen in the game.

- **The user, 2026-12-04:** "I'm surprised that the islands are so small ... a mix of bigger islands, especially the
  islands with cities on them feel like they should be bigger ... not everything should be [an] archipelago."
- **What was there (seeds 1 to 20):** 533 islands a world, 63% of them islets or small, three in four in an
  archipelago; 8 huge ones a world, a middle one 26 minutes to walk across; a city's island 63 to 195 ha; from the
  deck a middle count of 20 islands in sight on the way between places.
- **Decision, two classes more** (`IslandScale`): **broad**, 950 to 1,350 m in radius (2 to 6 km2 of land), and
  **vast**, 1,450 to 1,850 m (5 to 11 km2: 4 km and 40 minutes straight across, over two hours round the shore, an evening
  with its hills and its sites). No larger: an island must keep inside its 6 km square with 125 m to spare, which is how
  the game finds it and how land keeps 250 m apart.
- **The seascapes' shares:** open ocean 55% and scattered seas 35% of the squares, as they were; **archipelagos 3%**
  (10% before); and a fourth, the **big lands, 7%**: the squares that ring an archipelago, each holding one island, large
  (25%), huge (30%), broad (29%) or vast (16%) in place of a cluster.
- **A lone island's class:** islet 6%, small 14%, medium 26%, large 27%, huge 17%, broad 7%, vast 3% (14, 30, 32, 18 and 6%
  before). It comes from the roll the island already had, so an island only ever grows and stays where it stood.
- **The least a city's island may be: 300 ha**, 360 ha wanted (195 ha before, and 12 of 100 fell short of it), so that districts can differ and fields lie
  round them. The hulks' city keeps the user's answer of C95: it lives by trade alone and may fill its island.
- **A big island is not a small one stretched:** a landform of its own, **valleys**: a hill to every 20 ha or so, each a
  hill's own size, some along the coast so the low ground between them does not see the sea; streams that join on their
  way down; bays and coves of a bay's own size; 4 to 8 beaches; 12 to 22 minor sites and up to 8 majors, one great site.
  Low biomes (mangrove, salt, whalefall, dry reef), the bird mountain and the sleeping giant are never broad or vast.
- **What stays:** home, the forest island, the wreck cay and the valley isle; the five cities of every seed, where they
  stood, their own ground cell for cell; the way by sea from home to the nearest city (no longer on any of 20 seeds);
  no big island within 400 m of the straight way there.
- **Home's waters:** within 12 km of home (the raft's reach) no island changes, and within 24 km (the canoe's) no cluster
  is thinned: the first boats are paced by those stepping stones, and taking them away cost a crew its canoe for 14 hours.
- **What came of it (seeds 1 to 20):** 329 islands a world; 38% islets or small; 19 broad and 7 vast a world; 42% of
  the islands and 8% of the way sailed between places in archipelagos (74% and 27%); a middle count of 14 in sight;
  over half the way has an island filling 20 degrees of the horizon or more (30% before). Making the dearest takes 9.2 s
  against 6.5 and holds 45 MB of ground against 34. The numbers and pictures: `docs/design/studies/935-mix-of-sizes/`.
- **Why the cities are chosen first:** the choice reads every island's size, so sizes given before it would have moved
  every seed's cities, their plans and the voyage to the nearest one.
- **Open (the user's):** a city is now 5 to 7% of its island, where C95 asked about 10% "in most cases"; whether the
  hulks' island should have a floor too; whether seven vast islands a world is right; whether the waters
  round home should hold a big island too, which the pace of the first hours was tuned without; the economy's one missed
  target on seed 5 (the study).
- **Reopen if:** the frame time on a vast island, or its far stand-in, cannot be held (then fewer or smaller, or the
  ground in parts); a big island feels empty between its sites; the sea feels crowded with land in the big lands.
- **Built by:** `Scripts/IslandMaker/IslandSizes.cs`, `IslandValleys.cs`, `IslandLayout.cs`, `CityIslands.cs`;
  `core/Tests.Islandmaker/IslandSizesTests.cs`; measured and drawn by `core/Islands/SizesTool.cs`.
