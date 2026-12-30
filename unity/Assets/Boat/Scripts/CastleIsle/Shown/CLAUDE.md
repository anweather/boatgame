# The castle island in play (`Boat.CastleShown`, `Boat.CastleIsleLived`, #1823)

Unity's half of the island with the Japanese castle, behind `-castle-isle` (off; then nothing here runs; `-castle-start` begins a voyage before its sea gate). Seen in the game on 29 December 2026: `docs/research/looks/the-castle-island/in-unity.md` has the pictures, frame rates and what is still worse than on the page.
Where it stands in a world is the island maker's: `IslandMaker/Castle/`, `MadeIslands/CastleStandsIn.cs`; its ground and its hand-over here, `CastleIsleGround`, `CastleIslesHanded`; the sums of all of it `../CLAUDE.md`.

- **Is:** `CastleInWorld` (the one component): once the island is raised and somebody is near, has the island's pieces worked out on a worker, then lays them a few milliseconds a frame, and lets them go when everybody is far.
  Its plain halves, tested in `core/Tests.Castleshown`: `CastleIslePieces` (the built shapes and waters, their stuff and colour in the corners), `CastleTreads` (ways, courts, moss and pebbles laid 45 mm over the game's ground), `CastleFirm` (boxes and wedges for the colliders),
  `CastleStands` (the plants in the leaf shader's own corners, and which is drawn at which level), `CastleSpared` (where the game's grass, bushes, loose rock and broken cliffs must not come, and which of its low plants may), `CastleFarWoods` (the trees of the far shape).
  `CastlePlantsDrawn` draws the plants by the game's own leaf shader (`Look/Shaders/CutLeaf`, `CUT_STOOD`) from the island's own sheet (`Kit/IslandSprayCastle`).
- **Looks:** `Shaders/`, the page's own (`tools/castle-page/page/shaders.js`) in the game's light and air: `CastleBuilt` (every built stuff, windows and lanterns lit by `_CastleNight`), `CastleGround`, `CastleWater` (mirrors what the screen shows), `CastleLively`. Their materials are kept in `Resources/Castle *.mat`, or a build leaves the shaders out.
- **People and animals:** `CastleLively` draws the 32 people, deer, herons, koi and loose petals from `Resources/Castle isle lived.bytes`, which `core/Experiments/E1823`'s `lived` writes: run it again after a change to `CastleIsleFolk`, `CastleWild` or `CastleKoi`. `../Lived/CastleIsleLit` lights the lamps and windows at dusk.
- **Watch for:** a leaf-sheet corner that is plain (`CastlePlant.Plain`, canes, stones) reads the middle of the bark picture, which must be filled or the thing is not drawn at all; the game's sheet has two rows and this one four, so `_CutAloneFrom` counts by halves.
- **Not here yet:** sound; the people do not talk or step aside.
- **Prove a change:** `dotnet test core/Tests.Castleshown`, `node tools/check/unity-compile.mjs --shaders Castle`.
