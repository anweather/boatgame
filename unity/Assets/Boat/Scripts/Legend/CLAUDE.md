# The creatures of legend (`Boat.Legend`)

The three that are met (K43 to K45, D37 amended; the user, 2026-12-22: "a few, rarely seen"), as plain sums of the seed,
the clock and the weather over the island maker's ground: where each is, when, and the sign it gives. Nothing here draws,
sounds or sends: the dinosaurs are drawn by `Drawn/` (`Boat.LegendDrawn`), the shadow and the tracks by `Shown/` (`Boat.LegendShown`), each with its own `CLAUDE.md`. The other creatures of myth are told of and never met (`Natures`, `Animal.met`). Sheets and tables:
`docs/design/studies/creatures-of-legend/`.

## As a module (R25)

- **Is:** `Boat.Legend`: plain C#, in the core. Not which island is the dinosaurs' (the island maker's `DinosaurIsland`,
  `WorldSites.dinosaurKey`, `SiteGrant.Wild`), nor the birds' hush (life's `ColonyHush`).
- **Faces:** none; what it needs comes in as arguments (a ground, solids, the pace, the hour's shift, the storm).
- **May reference:** `Boat.World`, `Boat.Faces`, `Boat.Leaves`, `Boat.Climate`, `Boat.LandPlan`, `Boat.Sky`, `Boat.Air` (the outline), `Boat.IslandMaker` (its `.asmdef`, held to `tools/work/modules.txt` by the lint).
- **Shaders:** none (the dinosaurs' in `Drawn/`). **Tests:** `core/Tests.Legend/` (`RocTests`, `UnicornTests`, `DinosaurTests`,
  `PackRushTests`, `DinosaurIsleTests` on the island as raised, `BeastBodyTests`, `PackToldTests`; the
  sixty worlds' is long); none in Unity. **Scene parts:** `Drawn/Editor/DinosaurPart.cs`, `Editor/LegendPart.cs`.
- **Prove a change:** `dotnet test core/Tests.Legend`, `node tools/work/lint.mjs`,
  `dotnet run --project core/Islands -c Release -- legend <shadow|dinosaurs|unicorn> <folder> [seed]`, and
  `legend table 1 20`, `legend isles 1 60`.

## What is where

- `LegendSettings`: every number. `core/World/LegendGrounds` builds each creature's island for the tests and the tool: read
  it first, it is what the Unity half does with the raised island's own ground, rocks and trunks.
- **`LegendGround`**: a grid of open and shut cells (sea, stream, tarn, slope, solids), the one piece of land walked
  (`Open`: the piece with most wooded ground), stream banks (`Bank`), `Route` and `Eased`. Slow to make (0.1 to 2 s): a worker's.
- **`Trail`**: a line by distance along it. Places are round the island's middle everywhere, never the world's.
- **The giant bird's shadow** (K43): `RocIsland.Among` (the islands of a world: every one strange enough, or the strangest), `In(slot)`, `Now(world)`, `Next(world)` give a `RocPassing`:
  `Shade(p, height, world)` (0 to 1) is all a drawer needs; `silent`, `flat` and `rises` go to `Colony.Now` as a
  `ColonyHush`. `RocOutline` is its shape (with `RocSquare`, its small picture, in the air's module), `Lift` its one beat, `Rush` the air under it, `RocCookie` the sun's cookie, `RocSigns` its crag and ledge. The bird is nowhere.
- **The dinosaurs** (K44): `DinosaurRange` (stands, waters, landings), `LongNecks.At(herd, member, world, storm)`,
  `Shake`, `Treads`, `Prints`, `Stripped`; `RaptorPack.At(member, world)`, `Hunting`; `PackRush.Step` (the one stepped
  thing: the machine that masters the place runs it, D19). `DayRounds` is one animal's day. `Gait` puts the feet.
- **The unicorn's tracks** (K45): `UnicornIsland.Has`, `HasWater`, `Now(world)` give a `HoofTrack`; `Glow(print, world)` is
  each print's light, dark by day; `HoofPrint.Holds` is its shape.

## The dinosaurs in play (#1634)

- **Ground:** `HerdWays`: a herd's water, at most six stands, the streets between them, the places to stand with the tree each
  faces and its own way out. Nobody leaves them, so the wood is planted beside them. `DinosaurIsle` (`IWildWood`, asked by
  `IslandPlantsStep.Make` through `PlantedIsland.wild`) clears them, strips, leans and fells the trees about them, opens the
  wood toward the sea the ship comes from (`FromTheSea`), then makes the pack's ground between the trunks, the nest, the camp.
- **Bodies:** `BeastFlesh` (cones and eggs melted together, each on a bone) made triangles once by `BeastMesh`;
  `LongNeckBody`, `RaptorBody` (sizes, bones, paint, claws, feathers), `BeastPaint`, `BeastProps` (prints, dung, a bough, the nest).
  `BeastLooks.Shape` makes each once. `BeastBones` is a skeleton at rest and posed.
- **What they do:** `LongNeckActs` and `RaptorActs` turn where one is and the clock into a pose; `LongNecks.Calf` is the calf.
- **A frame:** `DinosaurShow.Frame` gives the rows of bones of every shape in sight; `DinosaurSigns` the prints and what is laid;
  `DinosaurVoices` the sounds between two moments (recipes: `Sound/BeastRecipes`).
- **The hunt:** `PackHunt` runs `PackRush` in even steps and says what to tell (`PackTold`, 34 bytes); `PackWatch` draws it
  0.45 s behind, on the running machine too.
- **Look at them:** `tools/ashore-bench`, `--beasts`; sheets and films in `docs/design/studies/creatures-of-legend/in-play/`.

## Gotchas

- A cloud's own place is made in the shader, so `RocIsland.Clear` knows a deck, a veil or a storm, not one fair-weather
  cloud: drawn, the shadow must be lost in a cloud's shade as any shadow is.
- A track has up to about 1,200 prints, twice `FootprintBook.most`; drawn, the hind hoof's are left out (it steps in the fore's).
- The shadow's way on the sea runs aside of the hilltop by the sun's slant: `Shores` looks along that line, not the hilltop's.
- About one island of dinosaurs in four has no stream on the gentle ground: its herds drink at a wallow
  (`LongNecks.AtAStream` false), which must be drawn as a pool or they put their heads to dry ground.
- Change the pace or the hour's shift in play and make them again: both are read once, at making.
- **Anything new that blends into a pose must fade in from nothing:** a term that starts at a full value makes a head 20 m out on
  a neck jump metres. `BeastBodyTests.NobodyJumpsInAWholeDay` finds it; it needs the raised ground, not the shape's.
- **A head is led to a place by a share of the way, not by a pull that switches on:** `LongNeckActs.ToTheWater` takes the mouth from where the neck
  alone has it to the water by how far it has gone down. Pulled only from part way, it fell the rest in a second, worst where the bank is high.
- **The calf goes by its mother's place, not by its own share of its own line** (`Leg.Beside`): on wide ground the two lines are of different lengths, and it ran 10 m ahead.
- A body's kinds of stuff (`BeastPaint.Skin`, `Coat`, ...) are blended across a triangle: two that meet on one skin must be next numbers.
