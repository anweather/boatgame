# The island of dinosaurs in play (`Boat.LegendDrawn`, K44, #1634)

Unity's half of the island of dinosaurs, behind `-dinosaurs` (off; it wants `-made-islands` and `-island-plants`, and
everybody in a crew the same). What is where, when, and in what pose are the plain half's sums: `../CLAUDE.md`,
"The dinosaurs in play". Study: `docs/design/studies/creatures-of-legend/in-play/README.md`.

## As a module (R25)

- **Is:** `Dinosaurs` (the one component): it hands the island maker's wild wood its owner (`WildWoods.Settles`) before a
  scene loads; when the island stands within 2.6 km makes the shapes and signs on a worker; then a worker writes each
  frame's bones (`DinosaurShow.Frame`) and the main thread uploads them and draws one instanced draw a shape and distance;
  asks for the sounds (`DinosaurVoices`); moves the view with the shake; runs or follows the pack's hunt (`PackHunt`, `PackWatch`).
- **Is not:** what a knock does to a sailor, or who holds a torch: the player's `Play/PackAtHand.cs`, through
  `Dinosaurs.Knocked`, `Tells`, `HoldsATorch`, `TorchHere`. The message is `ISharedWorld.Pack`.
- **May reference:** `Boat.World`, `Boat.Faces`, `Boat.Frame`, `LandPlan`, `Sky`, `Air` (its shader's includes), `IslandMaker`, `MadeIslands`, `Legend`, `Land`.
- **Shaders:** `Shaders/Beast.shader` with `BeastHide.hlsl`. **Scene part:** `Editor/DinosaurPart.cs` (the material `Beast`).
- **Tests:** none in Unity; the plain half's in `core/Tests.Legend/`.
- **Prove a change:** `dotnet test core/Tests.Legend`, `node tools/check/unity-compile.mjs --shaders Beast` (where the branch has
  it), and a film: `tools/ashore-bench/README.md`, `--beasts`.

## Gotchas

- `_Bones` holds, for each animal, one row of its own (its tint, and in w its scales a metre, or for a sign the shake) and
  then its bones; `_BonesEach` is the rows of that shape (`BeastLooks.Rows`), set a draw.
- A corner's own place is its place on the animal at rest: the hide is drawn from it, so nothing swims.
- The hunt's master is the lowest number of those within 260 m of the island, reckoned by each machine for itself.
