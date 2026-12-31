# The faces (`Boat.Faces`)

Each file lets two modules speak that may not name each other (#1788, out of the base): one fills it or tells it, the other asks. It holds nothing of
its own but what was handed in; the lint (`tools/work/bases.txt`, `handed:`) fails a field that keeps anything else.

- **Answered by the player (who is here, where they walk, sit and look):** `Crews`, `Overhead`, `Sleepers`, `FacesNear`, `SeatsLaid`, `ViewSeats`, `LaddersLaid`, `ClimbLine`, `TownWalk`, `StartPlace`, `HillSwitch`, `WordsUnder`.
- **Answered by the network (who plays together, and what is told to friends):** `Shared`, `SharedRoles`, `Peers`, `HostRules`, `IslandsSent`, `KeptDoors`, `PlacesSeen`.
- **Answered by the save (texts kept by whoever has them, written by whoever saves):** `KeptText` (a row a text: `Aboard`, `Asks`, `Between`, `FarTowns`, `NewHomeDeeds`, `Ruin`, `Shores`, `Song`, `Words`), `NewHomeKept`, `RuinKept`, `KeepSoon`.
- **Answered by the sound (what is asked for by name or handed over to be heard):** `Sounds`, `HeardHere`, `HeardFrom`, `WhaleHeard`, `ScarHeard`, `Hums`, `SungHere`, `Living`, `TownHeard`, `Walkers`.
- **Answered by the sea and the sky (the water under a hull, the wind over the land):** `WaterFaces`, `WindOverLand`; given by who holds the rock and asked by them: `CavesHere` (a cave with its own water), `ShutIn` (nothing outside is seen), `LandOverhead` (rain does not get there).
- **Answered by the island maker and the chart (where the nearest city is, what an island is called):** `LaneFaces`, `PlacesTold`.
- **Answered by life (whether a whale was struck, what sends the birds up):** `GreatBacks`, `Frights`.
- **Answered by the menu and the screen (the Debug page's rows, the share of the screen drawn):** `MenuRows`, `PictureDrawn`.
- **Answered by the drawing of the ground (the chemistry's cells):** `GroundCells`.
- **The ones asked most:** the hull's water contract (`WaterFaces.cs`, R29: `IWaterSurface`, `IBreakingWater`, a gale's `BreakingWater`; the sea answers it, `HullWater` asks it); the home lane's city (`LaneFaces.cs`, R35: `INearestCity`; the made
  islands' `NearestCity` answers it, `HomeLane` asks it); the chemistry's cells on the ground (`GroundCells`, I26b: the one writer of the cells' texture and its place into the drawing; the valley isle's chemistry shows them, the ground and
  the grass read them); the wind over the land (`WindOverLand`, I33: the sea's wind, filled by `SeaFacesFilled`; the valley isle's chemistry asks, its fire running downwind).
- **A new face:** a file here, its row in `tools/work/bases.txt` with who hands what in, and nothing worked out in it: the sum belongs to who answers.
- **May reference:** `Boat.World`, nothing else.
- **Shaders:** `Shaders/ValleyCells.hlsl` (I26b: the valley isle's cells as `Land.shader` and `Grass.shader` draw them, from what `GroundCells` sets; nothing where they are 0 or none are set).
- **Tests:** `core/Tests.Faces/`.
- **Prove a change:** `node tools/check/picked.mjs <base> --run`, the lint, `node tools/make/compile.mjs`.
- **Whales (#1502):** `GreatBacks` (a harpoon asks whether it struck a great creature; life answers), `WhaleHeard` (their sounds' names, loudness and lateness), `Shared.WhaleTurnedTold` and `WhaleStruckTold` (the network tells, life hears).
- **Shores told of (`-somebody-knows`):** `KeptText.Shores` (the crew's book as text, for the save), `ViewSeats` (the seats at the views, for the sailor), `Shared.ShoresTold` and `ShoreDone` (the network tells, the crossing hears).
