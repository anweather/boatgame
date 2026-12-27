# The city kind's words (`Boat.CityKindFaces`, C102)

The shared words of a great city's kind, above the world and below every part, so the parts can share them without
knowing each other (the study `docs/design/studies/city-kind/README.md`, "Which way the arrows point"). Today one record:
`CityKind` (its id, name in words and home ground, and the ids of its seven parts: plan, kit, ground, hinterland, people,
night, voice) and `CityKindPart`; `CityKind.Shareable` says which parts two kinds may share (the plan and the ground, the
user's ruling). Since C103 also what a kit publishes, its face: `IKit` (`IKit.cs`: its id, `Needs` (each building it
makes, by name, role, frontage and depth; since C104 also its zone, floors, a shop's sign and word, its trade, whether it smokes, is noisy, needs or wades into the water or floats, a hulk's berth, and whether the plan lays it: the one list of a city's buildings, which the plan's `CityThemes` reads), the roles a plan `Must` lay for it, `StreetPiece` (its furniture for each kind of
thing the plan places), `PlaceThings` (what it stands at a city's places by its own rule: `KitPlace`), `Footing`,
`Ground` (each street surface's look and whether it is cobbled), `Play`, `WallOfPieces`, `SolidIndoors`, `DoorLamp`,
`People` (skin, cloth, dark, pale looks), `Glow` (how high its walls glow at night)), in plain numbers and names, never a
mesh; and `BuildingRole` (C103) and `CityZone` with `CityZones.ByRole` (C104), moved here from the plan's `CityThemes`. It holds no code that does anything.

- **May reference:** `Boat.World` (its `.asmdef`, `tools/work/modules.txt`'s `citykindfaces` row), . Referenced by the
  catalog, `Boat.CityKinds` (`../`), its tests, the building kit (`Boat.Kit`, C164), and since C103 the island maker (each kit's `KitCity` is an `IKit`; the
  bone kit fills it in `IslandMaker/City/BoneFace.cs`), the city's look, scene and game side, the measurers and the
  two-player runs (they name `BuildingRole`).
- **Shaders, tests, scene part:** none of its own; the record is proved by the catalog's tests (`../Tests/`).
- **Prove a change:** `dotnet test core/Tests.Citykind`, the lint, `node tools/make/compile.mjs`.
- **Since C111** also `NightLook` (`NightLook.cs`: a night's id and its colours: windows, flames, lamps' light, the skyline's
  lamps and fires, a lit wisp), its data in the island maker's `CityNights`; and `KitPeople.clothes` (`KitCloth`: a look and a shade
  each), the people's clothes as the kit's data.
- **Gotchas:** the study's later words (`PlaceUse`, `GroundRules`) come here as their rounds move them; a word
  here names no part's data, only its id or its shape. The plan's rules (C104) are the plan's own data, `CityPlanRules` in
  the island maker, not a word here.
- **Doc:** `../CLAUDE.md`.
