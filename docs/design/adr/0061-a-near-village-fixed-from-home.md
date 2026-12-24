# D61. A near village on an isle of its own, fixed from home, the first other village a crew reaches (2026-12-23)

**Status:** Accepted (the user, 2026-12-22: yes, a second village on an island of its own, near enough for the first raft,
about ten minutes with time sped up, somewhere to sell coconuts and fish and carry parcels to; it comes before the fjord
village as the first other village a crew reaches). Built in the core by #1571, and raised in play behind `-near-isle`, off.

- **Decision:**
  - **The near isle is the sixth kind of island in the sea,** fixed from the home island's middle (`World.HomeCentre`) as
    the valley isle is (D55): **7,400 m at 335 degrees**, its middle at (-3,127, 7,007), the same in every world
    (`IslandPlan.NearIsleCentre`). Its shape is one shape for every seed, from a `palms` recipe with its numbers fixed
    (`NearIsle.Recipe`): 8 hectares, 24 m high, a reef all round with one gap, one landing.
  - **Why there, and not the 7,000 m at 340 the task named:** at 340 an island maker's island stands in or against the
    place on seeds 13 and 20 of 1 to 60, from 6,800 to 7,600 m out. At 335 every distance from 7,000 m is 250 m clear or
    more on all sixty, more so farther out. At 7,400 m the nearest island on any of the sixty is 444 m past the
    reach the isle keeps clear (330 m), and the lane from home to the first great city passes no nearer than 546 m.
    The wind over the first twelve hours is across the way (45 to 135 degrees off) 0.91 of the time (0.96 at 340), the
    swell never nearer than 57 degrees to dead ahead or astern: a reach out and a reach back.
  - **Its place is kept whether or not its ground is handed in** (`IslandWorld.HandMade`, `CrowdsNearIsle`,
    `NearIsleClear` 250 m). No island of seeds 1 to 60 is dropped or moved by it.
  - **Its beach faces home** (155 degrees), so a crew coming from home sees the village first and sails straight in. The
    wind there blows along the east and west line (from the east on five of eight seeds looked at, the west or south-west
    on two, the north-west on one), so this shore lies out of it, or nearly.
  - **The village is laid by the starting village's own maker** (`HomeVillage.Lay` from a layout, `HomeVillageLayout`),
    on a site ground kept exact in the isle (D56): five homes, twelve people, trades that home has none of (salters, flax
    growers, a rope-maker, reef gleaners, the one who keeps the stall and the ask board).
  - **Its trade:** a small village in the closed economy (`Settlement.Near`) with salt and flax to spare and no coconut,
    no salted fish and no resin. It has no weaver, so its flax stays flax (`Settlement.weaves`).
  - **It comes before the fjord village** (this changes D56's order of work, whose step 3 was the first village in the world).
- **Why:** the nearest other board was 21.8 km off, too far for a raft, and home is a poor market for what grows at home.
  A place that lacks what home has makes each crossing pay both ways (D25).
- **Reopen if:** a seed in play has an island moved by it that matters; the crossing is dull or too long by raft; the
  village's chest, which can pay for only 70 to 120 coins of goods a call and is not filled again by anyone but the crew,
  makes the second week's trade not worth the sail (below); the isle's palms give coconuts to pick, which would sell
  beside the tree they fell from.
- **Known and left open:** in a world of only the two villages, a raft going to and fro earns well for four or five trips
  (about 155, 65, 35 and 45 coins on seed 1's numbers) and then nothing, because both chests are down to what they keep
  back. Nothing but the crew carries coins to the village. A trade ship's call or a barter for goods would mend it; that is
  a choice for the loop, not made here.
- **Measured since (#1728, 2026-12-24):** with the village's own board and a parcel each way a pair earns about a fifth more in the first four hours of play than at home alone, and both chests
  are down to what they keep back by the sixth to eighth hour (`docs/design/studies/near-board-1728/`). What fills them again is still open.
- **Amends:** D56 (the order of work), D26 and D55 (the islands not made from the world's seed now also name the near isle).
