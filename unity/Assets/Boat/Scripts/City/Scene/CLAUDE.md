# The city's own scene (`Boat.CityScene`)

The great city's scene (T114, C38): its ground, houses, lamps, people, its start and its weighed sums, laid from its plan;
and the test grounds drawn (C143: `TestGroundDrawn`, `TestGroundGrass`, `TestGroundScattered`, `TestGroundTrees`, `TestGroundSky`).
`CityScene` starts it, `CityLaying` queues what is laid, `CityJobs` makes it a few milliseconds a frame, `CitySmoke` and `CityHitches` stand beside it; a test ground's
shapes are laid by `TestGroundStones`, `TestGroundTufts`, `TestGroundTrees` and `TestGroundCrowns`, all into a `TestGroundShape`; `StrawPicture` colours every thatch.
Sealed: only `Scripts/City/` and the Editor may name it (the lint).

- **Fewer draws (brief 691):** `PackedDrawn` draws a mesh's looks with one shade and depth for all (`ShadeTogether`). `GatheredSets` says which small tiles, four of furniture or the walls of 64 m, are joined from far off, and where that pays; `GatheredAfar` joins them once the city stands and shows either the tiles or the joined, by `enabled` (`forceRenderingOff` is `CitiesInWorld`'s). `GatheredSetsTests`; count with `ashorelaid.dll city-draws`.
- **What of a house stops a body (#1834):** one with rooms its shell (`KitShell`; what stands beside it and is no room is told with `KitRecipe.StandsBeside`), every other as it is drawn, ashore and over the water, in its tile's one collider: an open shop whole (`walkedInto`), a closed house in its plain shapes (`walkedUpTo`, `CityBlocks.Closed`). No box over the whole plot any more. `islands houses-asked all` asks every kind; `HouseWallsTests`.
- **Faces:** it reads the city's (`../Faces/`).
- **May reference:** `Boat.World`, `Boat.Faces`, `Boat.Frame`, `Boat.People`, `Boat.Light`, `Boat.IslandMaker`, `Boat.CityLook`, `Boat.CityFaces`, `Boat.CityKindFaces`, the building kit (`Boat.Kit`, `Boat.KitDrawn`), `Boat.Materials` (M03: people's skin and bone, `Swatches`; M04: people's hair and darker skin, the kit's paints and the city's walls and roofs through `MaterialFaces`).
- **Shaders:** none of its own (the city's, the test ground's too, are in `../Game/Shaders/`, R21). **Tests:** the island maker's
  project (`core/Tests.Islandmaker/`), the look's `CityBlocksTests` and `CityPavingTests` there too (#1548). **Scene part:** the city's,
  `../Editor/CityPart.cs` and `CitiesPart.cs`, and the test ground's, `../Editor/TestGroundPart.cs`, in `Boat.Parts` by `../Editor/Boat.Parts.asmref`.
- **Prove a change:** `picked.mjs --run`, the lint, `compile.mjs build`, the city's walk and pictures
  (`tools/measure/city/city.mjs <folder> --walk`).
- **Doc:** `../CLAUDE.md`.

## The town in the caps in play (-cap-town)

- **The way it goes:** `../Game/CapTownInWorld` hands the isle (`MadeIslands/CapTownIsle`, `IslandPlan.CapsIsle`: one more fixed island,
  at -3500, -3500) to the islands' plan before the scene loads and reads the town from `CapTown/town.bin` beside the game
  (`CapTownKept`, about a second; with no file it is made there and then, most of a minute); when the isle is raised,
  `CapTownLaid` lays it, a few milliseconds a frame. Everything is in the test ground's own metres from `CapTownIsle.Corner`.
- **`town.bin` is not in git and goes stale:** after any change to the town's plan, kits, people or lamps run
  `node tools/make/cap-town.mjs file` (15 s), or the build shows the old town. A changed layout of the file: raise `CapTownKept.Format`.
- **By night:** `CapNights` says when each of the dusk crowd goes home and who stays up; somebody comes or goes only while unseen; whoever is home lies in their own bed (`CapSleepersShown`, drawn within 16 m). `OtherVillagesNightTests`.
- **Draws:** `CapTownLot` merges a cell's looks by sheen (matt, shell, wet) and by indoor shade, coloured from one palette; a
  look with a picture of its own (`Plait`) stays apart, and what glows (`_KitGlow`). 2,600 draws became about 320.
- **Solids:** the drawn triangles but moss and the small growth under a great cap (`KitMesh.Skin.soft`: a recipe with a canopy, `GrownShown.Whole`), up to 14.5 m.
- **Ground:** `CapTownGround` in tiles of 32 m, half a metre fine near; below 0.4 m it dives under the isle's own ground, which draws the shore.
- **Feet:** `TownWalk.Here` says where one walks as in a town; `Play/TownStride` holds the rules, `Play/SailorTown` Unity's character
  controller. The stair up a great cap's stem and its well in the landing: `IslandMaker/City/CapStemStair`.
- **Light:** `CapTownHours` by the hour; `-cap-town-start` opens the game on the quay on a fair evening held (`StartPlace`).
- **Prove a change:** `CapTownPlayedTests`, `TownStrideTests`; `node tools/measure/city/cap-town-try.mjs <try file> <folder>` walks a script in
  the build (go, keys, jump, wander, shot, fps) and says where the player stuck; `node tools/make/cap-town.mjs play <folder>` makes the folder to double-click.

## Any town of the list in play (-town <place>)

- **A kept town** is a place of the list (`PlaceList`) written whole in one file by the core's `town-keep <place> <file>` (`core/Islands/TownKeepTool.cs`;
  `town-keep all <folder> [place ...]` prints the table of what each costs and what cannot be walked, `beside-whole` which faults are the packing's).
  `node tools/make/town.mjs file <place>` puts it beside the build (`Towns/<place>.town`), `play <place> <folder>` makes a folder to double-click.
  The files are never committed; a changed layout: raise `TownKept.Format`.
- **Its parts:** `TownLand` (the ground, half a metre near the town, coarse over the isle; it is the town's `ITestGround` in play), `TownLamps`, `TownMade` (the
  cells of shapes and what feet meet), `TownFolkMade` over `PersonBody`, `TownKept` over `TownPacked` (the file), `TownLaid` (Unity's half), `Game/TownInWorld`
  (the switch, the isle, the hours, the quay). Where its isle lies: `LandPlan/TownSpots.cs`.
- **What a place says for itself** is in its line of the list (`MadePlace`): `glows`, `doorLamps`, `meets` (which looks stop a body), `wholeUnderfoot` (its plain
  shapes have no decks), `tall`, `quay` (near where the raft should lie), `body` (who draws its people), `folk`.
- **What hands can do** (`-town-hands`, off): the ladders, door leaves, seats, bells and small goods come from the recipes a town is drawn from
  (`KitRecipe.Ladder`, `Rest`, `Handled`, `TownHandsMade`), are tried by the core (`town-hands <folder> <place ...>`, `together`, `map`) and kept in the
  town's file (`TownHandsKept`). In play `TownLeaves` lifts each leaf and good out of the drawn cells as the file is read; the rules are plain:
  `TownDoorsHeld`, `TownStruck`, `TownGoodsTaken` (`../Game/`), `People/LadderWalk`; Unity's half is `../Game/TownHandsInWorld` and `Play/SailorTownLadder`.
  Tests: `TownHandsTests`, `TownHandsHeldTests`, `LadderWalkTests`. The count and what fails: `docs/design/studies/town-hands/README.md`.
- **A new place** needs its line in `PlaceList` and one in `TownSpots`; `TownSpotsTests` and `TownKeptTests` then hold it.
- **Prove a change:** those two (the long set makes and walks every place), then in a build `-town <place> -town-start -town-try <folder>`: eight eyes, frame times, pictures.
- **A place with rock of its own** (`-town peak-hanging`, 2,225 m up): `MadeIslands/PlaceRocks` hands its rock to the raising as an `IBrokenRock` (`RockHanded`) and what a foot meets of it to the town's file; its line in the
  list says the isle under it (`isle`), where one begins (`begins`), the height nobody comes back from (`lostUnder`, `People/OverTheEdge`), its lift (`lift`, `../Game/TownLift`) and the eyes it is tried from (`eyes`). The page for
  whoever opens it: `docs/design/studies/city-from-ground/quarters/peak/in-the-game/README.md`.
- **Shared with the city in the cave** (`../Game/Hollow/`, `unity/docs/hollow.md`): `TownFile` (the file's container), `TownDrawn` (a cell's meshes and materials; with laid light, a second vertex stream), `LaidKept` (that light packed).
- **A town upon a town** (the crown over the hanging side): a row in `TownSpots.Upon` (on, key, off), a file of its own beside the first, `../Game/TownUpon` to lay it, light it and catch who falls. A place whose
  page and play differ says so by `MadePlace.inPlay` (`CrownInPlay`: without its rock, which `CrownSolid` gives to `PeakRock`); `lost` says where one falls for good, `chair` (`PlaceChair`, `../Game/TownChair`) what
  one rides over a gap. `-town-stand <place>` begins there. The page: `docs/design/studies/city-from-ground/quarters/peak-crown/in-the-game/README.md`.
