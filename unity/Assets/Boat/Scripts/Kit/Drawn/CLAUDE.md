# The building kit's drawer (`Boat.KitDrawn`)

Unity's half of the building kit (C164): a `KitMesh` drawn as GameObjects (`KitDrawn`: its skins in their looks'
materials through `MaterialFaces`, its far mesh paletted, its posts), its levels by distance (`KitLevels`) and built parts
drawn under a transform (`PartsDrawn`, R41: the boats', the wreck's and the carried things'). The map
of the whole kit, its faces, tests and how to prove a change is `../CLAUDE.md`.

- **The paintings are files (#1708):** `PaintingKept` reads a painting (`PaintingFile`, plain, `../PaintingFile.cs`) from the build's `StreamingAssets/Paintings` when the first wall that wears it is
  drawn: its mean at once, the picture read off the main thread and one a frame handed to the graphics card. With no file (the Editor, a build without `tools/make/island-files.mjs`) it is painted there
  and then and kept under `IslandCache/paintings/<the kit's code>` (the Editor: `Builds/island-cache/`). **Never paint one as the game wakes:** all of them took 34 s of every start. A grain is one
  painting a stuff (`KitGrain.TonesOf`), its look's colour the material's, so a new look of an old stuff costs no picture.
- **Shade and depth together (`ShadeTogether`, brief 691):** a mesh of several looks draws each look in a copy of its material asked for its colour alone, and one part more over the same corners for everything but colour. `../ShadeRuns` says which parts may share it: neighbours in the mesh drawn from the same sides, in the kit's own shader. A look's material must be finished before it is first drawn so: what is set on it later does not reach the copy.
- **May reference:** `Boat.World`, `Boat.Frame`, `Boat.Leaves`, `Boat.Light`, `Boat.Materials`, `Boat.Kit`. Referenced by the city's assemblies (`Boat.CityLook`,
  `Boat.CityScene`, `Boat.City`), the land and the boats (R41); the settlements' drawer will stand on it (C165).
- **Tests:** none of its own; the city's and the test grounds' pictures draw through it.
