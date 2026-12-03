# D28. Every island has sites in three tiers, and a reason to go there (2026-11-23)

**Status:** Accepted by the user, 2026-11-23. First proposed (the user, 2026-11-23: "each island needs to have a reason to be there and a reason for
existing ... categorize things in different ... tiers of sites ... major, minor, and great ... at most one great
site ... per island ... Not everyone needs a great site ... up to two major sites or maybe two or three ...
depending on the size of the island ... and then 5 to 10 minor sites ... assign point values ... there can be
islands that are more barren and have no great or major sites and just have a handful of minor sites ... but every
island should have something on it worth going to or discovering.")

- **Decision:** a **site** is a place on an island worth going to, in three **tiers**, each worth **points**:
  - **Minor** (1 point): a thing to find. A shrine on a hill or in the trees, a lookout cairn, a standing stone, a
    spring, a hermit's hut, a carved rock, a wreck on the beach, tide pools, a rookery, a sea cave, a blowhole, a
    giant old tree, a waterfall pool, a fallen statue; and some only in their biome (a lightning-glass tree, a
    glowing pool, a spinning compass stone, a giant's rib arch).
  - **Major** (4 points): a place with a few rooms or a few people. A small village, a cave of two or three rooms,
    a ruined keep, temple ruins, a lighthouse, a cliff monastery, an old mine, a harbour fort, a stargazer's tower,
    terraced gardens, a quarry, a drowned temple, pearl beds; and by biome a whaling station, a crater-lake islet,
    a whale-skeleton cathedral, a vent forge, a spore-hall, an ice-carved hall.
  - **Great** (12 points): a set piece the island is known for. A city with a port (its port, commercial,
    residential and industrial quarters, and some of an old town, a temple quarter, shipyards, a market square,
    gardens, a citadel), a great tower of 6 to 14 floors, a giant castle, a cave network of 10 to 25 chambers, a
    temple complex, a half-drowned city, the great library, a stone labyrinth, a ship graveyard; and by biome a
    stilt city, a town in the mushroom caps, a glass cathedral, the crystal cavern, a town in a crater, an ice
    fortress, a village on the sleeping giant's back, the cliff city of the birds.
- **The rules,** checked on every island (`SiteRules`):
  - an island's **size** by its land: tiny (under 2.5 ha), small (8 ha), medium (25 ha), large;
  - its **profile**, seeded and leaning on size: **barren** (only minor sites, 3 to 5), **outpost** (1 or more
    majors and minors), **destination** (one great site, majors and minors). Large islands are destinations three
    times in four, tiny ones never;
  - **at most one great site**; majors at most 1 (tiny), 2 (small, medium) or 3 (large); minors 5 to 10 by size
    (5 to 6 tiny, up to 8 to 10 large), 3 to 5 if barren; at least 3 points;
  - every island has a **draw**, its reason to exist: the great site, else a major, else a minor that is a real
    discovery (a hermit, a carved rock, a sea cave: never a well or a boat shed);
  - each kind of site needs its ground (a summit, a slope, flat land, the shore, near a landing, a cliff, a lake,
    the shallows, deep inland), has a footprint that must be mostly land, and keeps clear of the others;
  - a site belongs to some biomes or to any, and to a range of strangeness; biome-only sites are three times as
    likely, so strange islands look strange.
- **Why:** islands alone are scenery; a crew sails to a place for what is on it. Tiers and points let the world be
  tuned as a whole (how much there is to find, how far apart the great sites are) and every island be compared.
- **Reopen if:** the great sites crowd (then a rule across neighbours: no two great sites of a kind within a
  region); points don't match how long a site takes to explore; barren islands feel like chores.
- **Built by:** `Scripts/IslandMaker/Sites.cs` and `SitePlanner.cs`, `core/Tests.Islandmaker/SiteTests.cs`; the island tool
  draws and counts them. Not in play.
