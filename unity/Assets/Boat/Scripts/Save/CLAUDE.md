# Save: the save as a plain snapshot (B16, B173)

The save is `SaveGame`, plain C# built in the core (`core/World/World.csproj`) and tested there
(`core/Tests/SaveGameTests.cs`). The menu (`Play/PauseMenu`) only makes one from the world and
puts the world back from it.

- **`SaveGame`**: what is saved (the fields, in the order they are written), its version
  (`SaveGame.Version`, 10), the raft's building (`SaveGame.Beginning`, the fields of
  `Castaway.Saved`), the crew's places (`SaveGame.CrewPlace`). `Parse` reads a text: a newer
  version is refused (`Newer`), one that will not read is refused (`WillNotRead`), an older one
  is brought up to today's (missing fields at their defaults; before 7 the loom begins at the
  save's world; before 8 the pace's kinds are read by name from inside `pace`). `TorchesSaved`
  (9) and `MouldsSaved` (10) say whether the loose things hold the torches and the moulds.
  `Write` puts a save whole (to `<name>.tmp`, then in place, the old one kept as `<name>`
  without its extension plus `.bak` if it read); `Read` takes the backup when the save will not
  read (`Broken`), never past a newer one; `Saved` is whether there is one to load.
- **`ISaveStore`** (the port): texts by name. `FileSaveStore` (a folder; the game's is
  `Application.persistentDataPath`, `PauseMenu.Store`) and `MemorySaveStore` (tests).
- **`ISaveFormat`** (the port for the text): `UnitySaveJson` (Unity's `JsonUtility`, set out on
  lines: what the game writes, as every save before) and `SaveJson` (the core's twin: the same
  text from the fields in order, and reading by name). `SaveTests.TheCoresTextIsUnitysText` in
  the Editor holds the two to each other.
- **`SavedBeginnings`** (Unity only): copies `Castaway.Saved` to and from `SaveGame.Beginning`
  until `Castaway` keeps `SaveGame.Beginning` itself.
- `LooseSaved` (`Land/LooseSaved.cs`) and `FlaxPull` (`Land/FlaxPull.cs`) are in the core too.

A new field: add it to `SaveGame` (or its parts) at the end, raise `Version`, bring older saves
up in `Upgraded`, add the version to `SaveGameTests.OldSave` and `Expected`, and a line to
`../Play/CLAUDE.md`'s list of versions.

Checks: `dotnet test core --filter SaveGameTests` (each version 1 to 10 loads to the same
snapshot as the old code loaded it; the memory and file stores; the file written byte for byte
as the old menu wrote it); in the Editor `SaveTests` and the tools in `../Play/CLAUDE.md`.
