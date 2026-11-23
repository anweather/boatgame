# I01, split: the island maker's islands in play, in four steps (I07 to I10)

The user, 2026-11-23: start building in Unity and see the generated islands come up; what play teaches goes back
into the island maker. The core half is built and tested without Unity: `MadeIslands.Use()` installs the made
islands as `IslandPlan.Source` (K02), and every system that asks the plan gets the made island. Since 2026-11-23 a
made island's ground is worked out once on the ground mesh's own grid, in tiles of 32 x 32 points as they are first
asked for, and read between them by the mesh's own triangles (`MadeGround`): the ground step costs what it does
today (a large city island, 235,000 points at 4 m: about 1.4 s on a worker thread on the cloud's machine) and every
read after it is about sixty times cheaper (`islands ground 1 exact|tiles|error`).

Each step changes only the Unity side; the island maker's dials (`unity/Assets/Boat/Scripts/IslandMaker/CLAUDE.md`)
are tuned in the core, and a change there shows in play on the next run.

## I07: the made islands at sea, behind a switch (S, about a day)

- A switch, off by default: `-made-islands` on the command line, and a row on the menu's Debug page that takes effect
  on a new game. On: `MadeIslands.Use()` before the first `IslandPlan.Near`; home, the wreck cay and the forest
  island stay the plan's own. Off: nothing changes (the scripted run's lines and the golden views as before).
- What is seen: the made islands' shapes, sizes and layout (the seascapes, D31), raised by today's steps with
  today's colours and plants.
- Proof: with the switch off, `tour.mjs quick` and the golden views unchanged. With it on: `bench.mjs` arrivals at
  three made islands (a city, a jungle island with a gorge, an islet; `islands atlas` gives their centres) with the
  slowest frame against today's `arrive` guard (50 ms); `views.mjs` pictures of six made islands from the deck at
  1 to 2 km and from 300 m up; the errors guard none. Name what is slow, if anything, with `Cost.Of`.

## I08: the ground looks like its biome; rivers and lakes are water (M, 2 to 4 days)

- The ground step's colours from the biome's grounds (`Biome.Look(IslandGround)`: beach, low, mid, high, cliff, lake,
  road, field and the crops, river) instead of `GroundPalette.For(kind)`. The landplan module cannot see the island
  maker: the core adds one face on `IMadeGround` for a ground's look at a point (the curator's or the cloud's, a small
  core change with its test), and the step reads it.
- Rivers (`IslandGround.River`) and lakes drawn as water at their level; the falls left for I10.
- Proof: `views.mjs` of one island of each of eight biomes (palms, downs, jungle, cone, salt, whalefall, glowmoss,
  rust) beside the chart's pictures of the same islands (`islands atlas`, the card's mock-ups where it has them).

## I09: plants by biome and the ways drawn (M, about a week)

- Plants from the biome: its `canopy` (forest height: jungle 25 m, pines 18, bamboo and fungus 14, palms 12) to the
  forest and palm steps, grass where the biome's low ground is open, none on cliffs or ways; a biome's growth list
  mapped to the kinds the steps already draw, a placeholder look where none fits.
- The ways (`IslandShape.ways`: main streets, streets, ramps, paths, tracks) drawn by the path step, the fields' plots
  and hedges by the ground's colours.
- Proof: walk a made island's trail from its landing to its first sight's vantage (`Views`, `plan.views` from
  `MadeIslands.SitesOf`): the footing guard's pace on it, and from the vantage the sight in view.

## I10: the gorge walk, the sights and the anchorage (M, about a week)

- The rope bridge (`WayKind.Bridge`: planks, two ropes, its sag) from the building kit; the falls as a sheet of water
  from the lip to the pool with mist (`GorgePlan`: `Gorge.Lip`, `Pool`); the cave mouth in the gorge's wall a dark
  mouth (no interior yet: I05).
- Each sight a placeholder of its kind at its place (`SightPlace`: a column, an arch, a tree, a mouth, a patch of
  colour, a plume of steam), its tell where it has one (a sound source, a plume), and its hour (`SightShows`) honoured
  where play has it (night, dawn, dusk); the ship's anchorage (`ShipAccess.Best`) a mooring buoy.
- Proof: the user's walk: from the landing through the forest to the rim, along it, onto the bridge; from its middle
  the falls' lip above and the pool below (a picture from the player's eyes beside the chart's mock-up).

## What play will teach, to take back

Keep a list as you go, for the core: trails too steep or too long, forest too thick to find anything, views too close
or too small, islands too big or too many on the horizon, the gorge's proportions, raising hitches by island size.
Each is a dial in the island maker or a rule in its tests.
