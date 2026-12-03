# The city kind's words (`Boat.CityKindFaces`, C102)

The shared words of a great city's kind, above the world and below every part, so the parts can share them without
knowing each other (the study `docs/design/studies/city-kind/README.md`, "Which way the arrows point"). Today one record:
`CityKind` (its id, name in words and home ground, and the ids of its seven parts: plan, kit, ground, hinterland, people,
night, voice) and `CityKindPart`; `CityKind.Shareable` says which parts two kinds may share (the plan and the ground, the
user's ruling). Since C103 also what a kit publishes, its face: `IKit` (`IKit.cs`: its id, `Needs` (each building it
makes, by name, role, frontage and depth), the roles a plan `Must` lay for it, `StreetPiece` (its furniture for each kind of
thing the plan places), `PlaceThings` (what it stands at a city's places by its own rule: `KitPlace`), `Footing`,
`Ground` (each street surface's look and whether it is cobbled), `Play`, `WallOfPieces`, `SolidIndoors`, `DoorLamp`,
`People` (skin, cloth, dark, pale looks), `Glow` (how high its walls glow at night)), in plain numbers and names, never a
mesh; and `BuildingRole`, moved here from the plan's `CityThemes`. It holds no code that does anything.

- **May reference:** `Boat.World` (its `.asmdef`, `tools/work/modules.txt`'s `citykindfaces` row). Referenced by the
  catalog, `Boat.CityKinds` (`../`), its tests, and since C103 the island maker (each kit's `KitCity` is an `IKit`; the
  bone kit fills it in `IslandMaker/City/BoneFace.cs`), the city's look, scene and game side, the measurers and the
  two-player runs (they name `BuildingRole`).
- **Shaders, tests, scene part:** none of its own; the record is proved by the catalog's tests (`../Tests/`).
- **Prove a change:** `dotnet test core/Tests.Citykind`, the lint, `node tools/make/compile.mjs`.
- **Gotchas:** the study's later words (`CityZone`, `PlaceUse`, `PlanRules`, `GroundRules`, `NightLook`) come here as
  their rounds move them; a word here names no part's data, only its id or its shape. The kit's `Needs` carry no zone or
  floors yet: those are the theme's until C104 lists a city's buildings once, by its kit.
- **Doc:** `../CLAUDE.md`.
