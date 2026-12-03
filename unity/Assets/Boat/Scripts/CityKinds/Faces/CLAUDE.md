# The city kind's words (`Boat.CityKindFaces`, C102)

The shared words of a great city's kind, above the world and below every part, so the parts can share them without
knowing each other (the study `docs/design/studies/city-kind/README.md`, "Which way the arrows point"). Today one record:
`CityKind` (its id, name in words and home ground, and the ids of its seven parts: plan, kit, ground, hinterland, people,
night, voice) and `CityKindPart`; `CityKind.Shareable` says which parts two kinds may share (the plan and the ground, the
user's ruling). It holds no code that does anything.

- **May reference:** `Boat.World` (its `.asmdef`, `tools/work/modules.txt`'s `citykindfaces` row). Referenced by the
  catalog, `Boat.CityKinds` (`../`), and by its tests.
- **Shaders, tests, scene part:** none of its own; the record is proved by the catalog's tests (`../Tests/`).
- **Prove a change:** `dotnet test core/Tests.Citykind`, the lint, `node tools/make/compile.mjs`.
- **Gotchas:** the study's later words (`BuildingRole`, `CityZone`, `KitNeeds`, `PlaceUse`, `IKit`, `PlanRules`,
  `GroundRules`, `NightLook`) come here as their rounds move them (C103 on); a word here names no part's data, only its id
  or its shape.
- **Doc:** `../CLAUDE.md`.
