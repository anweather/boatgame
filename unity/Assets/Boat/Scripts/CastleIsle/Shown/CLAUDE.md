# The castle island in play (`Boat.CastleShown`, #1823)

Unity's half of the island with the Japanese castle, behind `-castle-isle` (off; then nothing here runs). **Never seen in Unity:** it compiles as Unity would.
Where it stands in a world is the island maker's: `IslandMaker/Castle/`, `MadeIslands/CastleStandsIn.cs`; its ground and its hand-over here, `CastleLand`, `CastleIslesHanded`; the sums of all of it `../CLAUDE.md`.

- **Is:** `CastleInWorld` (the one component): once the island is raised and somebody is near, has the island's pieces worked out on a worker, then lays them a few milliseconds a frame, and lets them go when everybody is far.
  Its plain halves, tested in `core/Tests.Castleshown`: `CastleWears` (a stuff's look of the material library), `CastlePieces` (the built shapes parted by look), `CastleFirm` (boxes and wedges for the colliders), `CastleStands`
  (the plants in the leaf shader's own corners, and which is drawn at which level). `CastlePlantsDrawn` draws them by the game's own leaf shader (`Look/Shaders/CutLeaf`, `CUT_STOOD`) from the island's own sheet.
- **Materials:** the library's kept looks (`MaterialFaces`, `Averaging`), `Resources/CutLeaves/Cut leaves` and `Resources/Square water`, all kept as files; none of its own.
- **Not here yet:** the people, the koi, the deer and the herons (`CastleFolk`, `CastleKoi`, `CastleWild` say what they do), lamps at night, sound.
- **Prove a change:** `dotnet test core/Tests.Castleshown`, `node tools/check/unity-compile.mjs`.
