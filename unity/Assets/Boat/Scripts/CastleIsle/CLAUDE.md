# The island with the Japanese castle (`Boat.CastleIsle`, #1823)

One granite island worked out as plain sums, land first: rock, water, forest, then what people made of it. No Unity component is in it and nothing in the game uses it
yet; its page is `tools/castle-page/`, what is right and what is not `docs/research/looks/the-castle-island/README.md`.

- **Faces:** none; no module uses it. `CastleIsle` makes the whole island (about a second), `CastleWalker` walks it, `CastleKoi` swims.
- **May reference:** `Boat.World` (`Seeded`) and `Boat.LandPlan` (the erosion, `LongAges`, `StreamBeds`).
- **In this order, each asking the one before:** `CastleIsleRock` the granite, `CastleIsleWorn` after 12,000 years of water, `CastleIslePlan` the places and why each lies there (`CastleIsleRoute`
  finds the easiest line, `CastleIsleWay` bends and grades it), `CastleIsleLand` the ground dug and raised for them, `CastleFields` the terraces on the contour, `CastleWaters` the streams, the channel and the
  pond (`CastlePond` its shape), then the buildings (`CastleKeep`, `CastleHouses`, `CastleRooms`, `CastleGates`, `CastleSmall`, `CastleSites` where they stand), `CastleWoods` what grows before people and after,
  `CastleCover` what lies on the ground, `CastleFar` all that is built as 1,400 triangles.
- **Strokes:** `CastleShape` (faces, walls with openings, stairs; `CastleRoofs` the swept roofs) carries a stuff a corner (`CastleStuff`) and tells what is firm (`CastleSolid`) as it draws; `CastlePlant` cards cut
  from the sheet `Kit/IslandSprayCastle.cs` paints, `CastlePlants` each kind at its levels.
- **A place, a way or a field that cannot say why it lies there is moved.** A way joins two places (`CastleIslePlan.Lay` throws when an end meets nothing).
- **Tests:** `core/Tests.Castleisle/` (a second): every way walked both ways, every door, every storey, the raft through the sea gate. The page's own: `node --test tools/castle-page/page.test.mjs`.
- **Prove a change:** `node tools/castle-page/make.mjs`, then `look.mjs`; `node tools/check/picked.mjs <base> --run`; the lint.
- **The ground has a corner a metre:** what is narrower than two metres (a channel, a kerb) is laid on it as a shape, never cut into it.
