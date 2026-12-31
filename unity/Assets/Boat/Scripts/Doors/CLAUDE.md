# A city's doors between friends (`Boat.Doors`)

What friends tell each other of the doors of a great city or a town, out of the faces since they were full (brief 603).

- **Faces:** `CityDoorsTold` (the network hands in what it hears, `CityDoorsTold.Asked` and `Kept.Shown`; whoever has a city's doors on this machine is `Held`, an `ISharedDoors`:
  `CityIndoorsShown`, `TownHandsInWorld`), `CityDoorsTold.Kept` (`KeptDoors`: the last swing of each doorway of a city that nobody has laid here).
- **Another world:** `CityDoorsTold.Kept.AnotherWorld()` forgets every swing, those kept and those of the city that is laid. The network calls it as a friend joins,
  the menu as a save is opened: a door swung in one world never stands so in the other.
- **May reference:** `Boat.World`, `Boat.Faces`.
- **Shaders:** none.
- **Tests:** `core/Tests.Doors/`.
- **Prove a change:** `node tools/check/picked.mjs <base> --run`, the lint, `node tools/make/compile.mjs`.
