# D29. Great sites are spread over the world, five great cities are joined by sea lanes, and a great site shapes its island (2026-11-23)

**Status:** Accepted by the user, 2026-11-23. First proposed (the user, 2026-11-23: "neighboring or adjacent islands shouldn't have great sites ... spread
things out a little bit more evenly throughout the world ... create maybe five different large city great sites
across the world ... spread out pretty evenly ... eventually ... people in the world doing jobs traveling around the
world between cities ... the great sites should definitely shape the island ... a large city that's surrounded by
mountains ... If it's caves ... how the cave hole in the height map meshes to the height map itself. I don't want to
have any gaps.")

- **Decision:**
  - **A world pass** (`WorldSites`) decides which islands may hold a great site before any island is shaped, from
    recipes alone (an island's size is estimated from its recipe, so the pass is cheap).
  - **Five great cities** first: marks one in each fifth of the world east to west, turn about north and south of
    the middle, shifted by the seed; each on the island nearest its mark, a large island before a medium one up to
    30 km nearer, never within four squares of another city. A city is a great site only the five have.
  - **Then the other great sites**, in an order fixed by the seed: an island that would be a destination keeps its
    great site only if no island in a neighbouring square (the eight round it, across the world's wrap) has one,
    and none within two squares of a city. Others become outposts. On seed 1 (before D30's island sizes): 5 cities and 77 other great sites, the
    nearest two 12 km apart, the median 13 km; after D30, 85 in all, the same spacing.
  - **Sea lanes** join each city to its two nearest; traders (1 to 3 a lane) sail them on a timetable from the seed
    (3 m/s, six hours in port at each end): where a trader is is a sum of the time, the same on every machine (D2).
    A lane is a straight line for now; it will need to go round islands and reefs.
  - **A great site shapes its island** (`Earthwork`, applied after the island's own shape, so the checks, the
    drawing and the ground all see one island):
    - a **city** levels its land in three terraces stepping up toward its rim, and beyond the rim the island's own
      hills stand round it (a city in a bowl); a **harbour** is dredged to 4 m off its nearest landing, but water
      shallower than 0.6 m is left, so the beach stays;
    - a **castle** or ice fortress stands on a flat-topped **crag** (at least 14 m over its ground, 22 m high);
    - a **tower** on a knoll 8 m up;
    - a **temple**, labyrinth, library, glass cathedral, crater town or the giant's-back village on a level
      **platform**;
    - if an earthwork takes the island's last landing, the harbour is dropped (the landing rule of D26 wins).
  - **Caves meet the height map with no gap** (`CaveMouth`): the ground stays one grid of quads; a cave's mouth
    removes whole cells (the **cut**), and the cut's edge is one closed loop of the grid's own corners (the
    **collar**), at the heights the ground mesh gives them. The cave mesh starts at the collar: each collar vertex
    joins one vertex of the **throat**, a ring pushed into the hill below the ground, and the cave's rooms hang from
    the throat. Every edge of the hole belongs to one ground quad and one cave quad, so the seam is watertight by
    construction, with no filling and no T-joins. The cut is closed so cells never touch only at a corner, so the
    collar is always one simple loop. A cave network has 2 to 4 mouths, a cave, mine or ice hall one, each on the
    steepest ground of its site, facing downhill.
  - **The rule for drawing:** the hole and the cave mesh appear together, on the ground's near grid only; the far
    and coarse grids keep the ground whole (a mouth of 5 to 8 m is not seen from where they are drawn). The cave
    mesh must take its rim from the ground's vertices, never resample the height.
- **Why:** great sites side by side would make neither special and leave empty quarters; cities joined by lanes give
  the world travellers to meet and follow (the asks of D25, traders as moving stalls); a city that ignores its
  ground looks pasted on; a height map can't hold a cave, but it can hold a hole whose edge the cave owns.
- **Reopen if:** the five cities fall on islands too small for a city (one stands on a sleeping giant by the user's
  wish, D30); straight lanes cross land; caves need mouths in overhangs a height map can't make (then the mouth's hill
  is its own mesh, stitched the same way).
- **Amended (2026-11-25, K29):** the nearest great city to home lies within the canoe's reach of it (24 km); when none
  does, the one nearest home moves nearer (D34's amendment says how, and which seeds' charts change).
- **Amended (2026-11-30, C95, the user: "The islands should be bigger if they have a large city ... City should be like
  10% of the island area in most cases"):** once a world's five cities and their kinds are drawn, each city's island is
  grown until its land is about ten times the city, but a city that lives by trade alone, which may fill its island
  (the hulks, the user's answer); the growth stops short of any other island, of its square's edge and of home, so only
  the cities' islands change. The user's answer on the first try (which grew the whole island and broke the cities laid
  on it): **the island grows away from the city**: the island as placed keeps its recipe and the city is laid on it as
  before; the new land, the **grown land**, is a rolling island of its biome joined to its far side and held down under
  the city's own ground, so every city's plan and its ground are as they were. The rest of the island is the city's
  **hinterland**, planned by the city's kind (`Hinterland`, drawn in play by C96); islands grown to about 225 ha (a
  city 7 to 13% of its land) are close enough. The user, seeing that the far-side lobe read as a second island on a
  thin neck: **the island grows outward round the city, as one island**: the grown land is a broad island centred
  inland of the city's harbour, its shore just inside the city's and round both its flanks, held down seaward of the
  harbour, so the harbour still opens on the sea; the giant's island grows as a bigger giant (its own form and lie, its
  farmland on its own back). Grown to 195 ha (no city under 7% of its land: the giant's, 14.5 ha, is the smallest).
  `CityIslands.cs`, `IslandNeck.cs`, `CityKeep.cs`, `Hinterland.cs`, `CityExtent.cs`;
  `core/Tests.Islandmaker/CityIslandsTests.cs`.
- **Amended (2026-12-23, #1558):** a lane's ships no longer sail its straight line: each lane has a **way** round every
  island between, 400 m off its reach, by the islands' circles alone (`SeaWays`); the straight line stays for what else
  reads it. The timetable is by the game's own clock: 4.8 m/s, a ship from each end every two game days, at least six
  hours of the game's day in port, 6 to 20 ships a lane instead of 1 to 3.
  A raft on home's calm lane, there and back, meets one under way every 38, 57, 65, 19 and 344 minutes of play on seeds
  1 to 5: always near the city's end, for the calm lane itself is no sea lane.
- **Built by:** `Scripts/IslandMaker/WorldSites.cs`, `Earthwork.cs`, `CaveMouth.cs`, the planner's grants and mouths;
  `core/Tests.Islandmaker/WorldSitesTests.cs`; the island tool's `census`, `world`, `cities` and `mouth`.
