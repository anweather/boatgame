# D35. Rivers cut gorges, trails lead to views, and rope bridges cross them (2026-11-23)

**Status:** Accepted (the user, 2026-12-23), proposed 2026-11-23 (the user: "I want to be able to have meaningful roads and paths through the
islands with meaningful sites ... I want to be able to have a view. Just take an example here: first path winds
through a jungle, ends up on the edge of a cliff, a walk along the cliff edge at the top, they come to a rope
bridge that you cross over the canyon that you're walking along, and you see a waterfall from the rope bridge
that's coming down from above you, twice as high, down to the river below, twice as low, with lush jungle flora.")

- **Decision:**
  - **Rivers** run from an island's high ground to the sea the way water would (each cell drained to the sea by a
    priority flood, so a river never sticks in a hollow), the bed a metre or so under the ground with gentle banks,
    never more than 4 m deep, always running downhill. Wet islands over 45 m high get one; so does any island with a
    gorge.
  - **A gorge** is a river that falls. The falls stand where the ground drops between the lip and a bridge 90 to
    170 m downstream; the falls' drop is three times that ground's fall, so that from the middle of the bridge the
    lip stands about 20 m above your eye and the river lies about twice as far below. Below the falls the river runs
    in a gorge with walls five to one; between the falls and the bridge the gorge is straight (as a falls retreating
    upstream cuts one), so both the lip and the pool are **in sight** from the bridge (checked by line of sight on
    every gorge).
  - **A rope bridge** spans the gorge rim to rim (20 to 90 m) with a little sag, and leaves the ground under it
    alone.
  - **The trail** is laid for its views: from a landing through the forest to the gorge's rim downstream of the
    bridge, along the rim for up to 140 m (4 m back from the edge), over the bridge, and on to a lookout facing the
    falls. It takes whichever rim a beach can reach.
  - A **gorge and its falls** is a major site (Wonder) of wet, high biomes; where no gorge can be cut the site
    becomes temple ruins, so no island promises what it lacks.
  - A new biome, **Cloud jungle**: rainforest, cloud forest, mossy crags, wet black rock, jade pools; tree ferns,
    strangler figs, orchids, lianas; macaws, tapirs and the jaguar; tall ridges and mesas that make gorges.
  - Ways never fill a gorge: a way's bank is at most 8 m wide and it never raises or lowers the ground past its
    fill and cut limits. A route may start on a low beach (dry land under 0.4 m counted as water before).
- **On the 30 gorges tried:** falls of 46 to 128 m, the lip 15 to 43 m above the bridge's deck, the river 34 to
  88 m below, bridges 28 to 49 m long; the lip and the pool in sight from every one.
- **Why:** a site is better for the way you reach it; a walk that opens onto a view is the reason to land.
- **Reopen if:** gorges look carved rather than worn (they are straight and their walls one steepness); the falls
  want a plunge pool and spray; more set pieces want the same treatment (a ridge walk to a summit shrine, a sea-cliff
  path to a sea arch, a causeway at low tide).
- **Worn, not carved** (#233, 2026-12-24, behind `-worn-gorges`): bends, undercuts, pools, a cave and a way up, on one island first: `../studies/worn-gorge/README.md`.
- **Built by:** `Scripts/IslandMaker/Gorge.cs` (`Gorge`, `GorgePlan`, `RiverWork`), the bridge and the line-following
  trail in `Way.cs`, `IslandMaker.Rivers` and the gorge's trail; `core/Tests.Islandmaker/GorgeTests.cs`; the island tool's
  `gorge` (from above and in section) and the chart.
