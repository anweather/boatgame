# The island with the Japanese castle (`Boat.CastleIsle`, #1823)

One granite island worked out as plain sums, land first: rock, water, forest, then what people made of it. No Unity component is in it; the game
shows it by `Shown/` (`Boat.CastleShown`), behind `-castle-isle`; its page is `tools/castle-page/`, what is right and what is not `docs/research/looks/the-castle-island/README.md`.

- **Faces:** `ICastleBuilt` (`CastleFaces.cs`): what is built, its waters, what is firm; `CastleIsle` wears it. `CastleIsle` makes the whole island (about a second), `CastleWalker` walks it, `CastleKoi` swims, `CastleIsleFolk` says who lives here and
  `CastleFolkGoes` how they go about, `CastleWild` the deer and the herons (these four on the page only so far).
- **May reference:** `Boat.World` (`Seeded`) and `Boat.LandPlan` (the erosion, `LongAges`, `StreamBeds`).
- **In this order, each asking the one before:** `CastleIsleRock` the granite, `CastleIsleWorn` after 12,000 years of water, `CastleIslePlan` the places and why each lies there (`CastleIsleRoute`
  finds the easiest line, `CastleIsleWay` bends and grades it), `CastleIsleRaised` the ground dug and raised for them, `CastleGranite` the bare rock's joints, `CastleIsleFields` the terraces on the contour (`CastleFieldEdges` what grows on their walls), `CastleWaters` the streams, the channel and the
  pond (`CastlePond` its shape), then the buildings (`CastleKeep`, `CastleHouses`, `CastleRooms`, `CastleIsleGates`, `CastleSmall`, `CastleSites` where they stand, `CastleSteps` the stones across steep ways with the earth behind each, `CastleSpout` the bamboo that tips), `CastleIsleWoods` what grows before people and after,
  `CastleCover` what lies on the ground, `CastleIsleFar` all that is built as 1,400 triangles.
- **Strokes:** `CastleShape` (faces, walls with openings, stairs; `CastleRoofs` the swept roofs) carries a stuff a corner (`CastleIsleStuff`) and tells what is firm (`CastleSolid`) as it draws; `CastlePlant` cards cut
  from the sheet `Kit/IslandSprayCastle.cs` paints, `CastlePlants` each kind at its levels, `CastlePlantForms` the crowns.
- **A place, a way or a field that cannot say why it lies there is moved.** A way joins two places (`CastleIslePlan.Lay` throws when an end meets nothing).
- **A cloth is `CastleShape.Hung`:** it has a face on both sides. A `Quad` or `Placed` has one, and the game does not draw its back (the page does): every banner was once missing so.
- **What is heard** is `CastleHeard`: where and when each of its own sounds is, by the world's clock, the hour and the wind; the recipes are `Sound/CastleRecipes`, the names the same.
- **Tests:** `core/Tests.Castleisle/` (a second): every way walked both ways, every door, every storey, the raft through the sea gate. The page's own: `node --test tools/castle-page/page.test.mjs`.
- **Prove a change:** `node tools/castle-bench/bench.mjs` for its look in the game's own shaders and light; `node tools/castle-page/make.mjs`, then `look.mjs`; `node tools/check/picked.mjs <base> --run`; the lint.
- **The ground has a corner a metre:** what is narrower than two metres (a channel, a kerb) is laid on it as a shape, never cut into it.
