# The building kit's drawer (`Boat.KitDrawn`)

Unity's half of the building kit (C164): a `KitMesh` drawn as GameObjects (`KitDrawn`: its skins in their looks'
materials through `MaterialFaces`, its far mesh paletted, its posts) and its levels by distance (`KitLevels`). The map
of the whole kit, its faces, tests and how to prove a change is `../CLAUDE.md`.

- **May reference:** `Boat.World`, `Boat.Materials`, `Boat.Kit`. Referenced by the city's assemblies (`Boat.CityLook`,
  `Boat.CityScene`, `Boat.City`); the settlements' drawer will stand on it (C165).
- **Tests:** none of its own; the city's and the test grounds' pictures draw through it.
