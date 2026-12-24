# D36. Views: sights, the places to see them from, the ways to reach them, and their tells (2026-11-23)

**Status:** Accepted (the user, 2026-12-23), proposed 2026-11-23 (the user: more scenic views, themed by biome and strange on strange islands; not all
on trails; discovery in the jungle, sights often seen first from far off; views that show you something else.)

- **Decision:**
  - A **sight** is a thing worth seeing (most a minor site of kind Wonder; the biggest a major). It names its ground,
    size, how far off it is seen, and when it shows (always, dusk, night, low water, noon, a set hour, a wind's
    quarter), from the clock, the tide and the weather, never a roll.
  - A **vantage** is where it is seen from (summit, rim, bridge, ledge, headland, climbed tree, tower, cave mouth,
    deck), found by line of sight over the ground, the sight big enough in the eye and in front of you.
  - An **approach** is a trail, a track or wild. The island's lure has a trail; the others about a third of each.
  - A **tell** (a sound, a plume, birds, steam, a glow, a smell) gives a sight away from further than it is seen.
  - Rules: nothing is found by luck alone (each wild sight is seen from a reachable vantage, from the sea, or has a
    tell that reaches a trail or beach); every vantage shows something you can't reach yet; a trail hides its sight
    until its last stretch; what a vantage sees on other islands is marked on the chart; all of it fixed by the seed.
  - Looking from a vantage charts what it sees (the look action, D7); a sight seen goes in the journal.
- **Why:** a walk is worth taking for what it opens onto, and a view that shows the next thing is the loop of
  exploring in one look.
- **The catalogue:** `docs/design/studies/gameplay-loop-2026-11-23.md`, section 16, about four sights a biome.
- **Reopen if:** the share of trails feels wrong in play; vantages crowd one another; tells give too much away.
- **Found in building V1:** the forest must hide things or nothing is found in the jungle (a biome's canopy in every
  line of sight but on cliffs); a lagoon or a lake is seen only from above it; "out of reach" is "no way goes to it",
  and an island's own unvisited sites count; the island's first sight has a trail, or a track where no trail can
  climb; an islet is spared the out-of-reach rule, as what its summit shows is the next island.
- **Built by:** `Scripts/IslandMaker/Sights.cs`, `Views.cs`, `WayKind.Track`, `Biome.canopy`; `core/Tests.Islandmaker/ViewsTests.cs`;
  the island tool's `views` (a picture, and `views <seed> counts <n>`), the chart's views and what each summit sees
  across the sea.
- **To build:** V1 views from the ground as it is (K11, done), V2 sights that shape the ground, V3 tells and timed sights as
  data, V4 drawn in the game (after I01).
- **Built (2026-12-24, #202, #232, `-trails-to-views`):** the near isle's hill path and one ordinary island in three end at a seat, and what is
  seen from it, a raft on a reef, a canoe on a shore, an island behind, is hidden till then and drawn on the chart after:
  `docs/design/studies/trails-to-views/README.md`.
