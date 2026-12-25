# D55. The valley isle is fixed from home, the fifth island not made from a recipe; amends D26 (2026-12-05)

**Status:** Accepted (the user, 2026-12-04, `docs/work/RULINGS.md`, "The valley isle comes into the boat world in two
milestones": "Fixed from home like the forest island: one bearing and distance, the same in every world (an ADR amends
D26)"; and 2026-12-05, "Chalk round 3 answers", I21: "the valley isle lands on its beach at 135°, picked by bearing for
this isle only; the maker's islands stay as they are"). Built by I22.

D26 made every island but three from a recipe and a biome: the home island, the wreck cay and the forest island stay
hand-made. The valley isle is the 5e game's spell valley on its island, read from its file (the isle's file, I20, I21),
not made by the island maker from the seed.

- **Decision:**
  - **The valley isle is a fourth fixed island beside the three hand-made ones** (so with the home island, the wreck
    cay and the forest island the plan's own; with the island maker's islands the fifth kind of island in the sea):
    its ground is the isle's file, not a recipe, and it is in every world.
  - **Where:** one bearing and distance from the home island's middle (`World.HomeCentre`), not from its dock head, so
    the place is the same in every seed to the centimetre: **12,250 m at 315 degrees** (north-west), its middle at
    (-8,662, 8,962) (`IslandPlan.ValleyCentre`; `ValleyAway`, `ValleyBearing`). Its ground is the file's square,
    2,592 m a side (`ValleyHalf` 1,296 m); its reach for keeping others off is the square's corner, 1,840 m
    (`ValleyReach`), the land itself reaching 1,527 m.
  - **Why there:** the place was searched over every 5 degrees and 250 m from 5 to 16 km for the one farthest clear of
    every island of seeds 1 to 20, then held against seeds 1 to 60: at 315 degrees and 12,250 m it lies across the
    corner where four of the island squares meet (the plan's own islands keep about 2 km off a square's edge), and only
    seeds 40 and 47 have an island maker's island nearer it than `IslandLayout.Apart`. And its landing then faces home:
    the valley's beach is on the isle's south-east side, and home lies at 135 degrees from it.
  - **The others make way, but only where they must:** its place is kept whether or not its ground is handed in. The
    plan's own squares drop an island whose ground would come within `ValleyClear` (250 m) of its reach
    (`IslandPlan.CrowdsValley`, as the forest island's `Crowds`), and the island maker lays its islands clear of it as of
    the hand-made ones (`IslandWorld.HandMade(seed)`, the one list the game and the tools hand `IslandLayout.All`). In
    the seeds tested (1 to 20 by their fingerprints, and 1, 6, 13, 15, 24 by `ValleyIsleTests`) no island moves or is
    dropped; in another seed one may, as for the forest island.
  - **Its landing** is the valley's own beach, picked by bearing for this isle only: the ray in at 135 degrees
    (`ValleyLanding`), which lands at (385, -385) m from the isle's middle with beach 2 m in. The island maker's islands
    keep their landing at the middle of each arc of good bearings (D26's check).
  - **Nothing is laid inside the valley** (the middle square): it plays as the file has it. The island maker dresses
    only the land outside it (I23).
- **Why:** the user wants the 5e game's valley in the boat's sea as the 5e game makes it, and the same in every world so
  it can be found again; a recipe could not make it, and a place from the seed would move it.
- **Reopen if:** a seed in play has an island dropped or moved by it that matters (then a place clear of more seeds, or
  the isle's reach cut to its land's); the 5e game's isle changes size; the isle should stand nearer or farther from home
  for the voyage it makes (12 km is about twice the forest island's).
- **Amends:** D26 ("The home island, the wreck cay and the forest island stay hand-made" now also names the valley isle,
  fixed from its file).
