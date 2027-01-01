# What a start keeps in plain memory, without Unity

```sh
dotnet build tools/start-weight -c Release -o tools/start-weight/build
dotnet tools/start-weight/build/startweight.dll 1                       # world 1: each step, what it keeps and what it allots
dotnet tools/start-weight/build/startweight.dll 1 walk -river-to-follow # and who holds it; any of the game's switches
dotnet tools/start-weight/build/startweight.dll 1 deep island 534577152 # one made island by its key, four names deep
dotnet tools/start-weight/build/startweight.dll 1 walk castle -castle-town  # the castle town's island and what it holds, its houses, rooms, people and beasts too
dotnet tools/start-weight/build/startweight.dll 1 valley -river-to-follow -torn-falls -worn-valley -land-first  # the Valley Island
dotnet tools/start-weight/build/startweight.dll 1 island fall -great-fall -torn-falls -river-to-follow  # the island of the great fall
dotnet tools/start-weight/build/startweight.dll 1 walk near             # the near village's island and its village
dotnet tools/start-weight/build/startweight.dll 1 walk stands island 534577152  # what is left of it once Unity has its meshes; with castle, near and home too
dotnet tools/start-weight/build/startweight.dll 1 walk stands city      # every great city of world 1 in turn, laid and peopled, and what is left once it stands; `city 537853872` for one
dotnet tools/start-weight/build/startweight.dll 1 walk stands ship      # the ship the crew lives on; `storm` for the great storm over home
dotnet tools/start-weight/build/startweight.dll 1 voyage                # three hours past twelve islands and home again, weighed each half hour: 6 to 8 minutes
```

- From the repository's root. Half a minute. Everything new is on (`-all-new`), as a player has it.
- **kept**: live after a whole collection. **allotted on the way**: all that was asked for, most of it garbage. **working set**: the program's, .NET's own part in it.
- `walk` books each thing to whoever reaches it first, each step's own state apart (`core/Tests.Integration.Starts/HeapStepped.cs`), and says how large the
  meshes are that the game makes of home's ground, rocks and paths' stones. Unity's meshes, textures and the driver are not in the sums above: those are the
  bench's (`-bench-memory`, `-bench-heap`).
- **What it cannot see:** what the worker threads keep for themselves (`[ThreadStatic]`): the test below weighs that.
- **A city, the castle's houses, the ship and the storm** are laid by `Places.cs` with the game's own sums; `NoUnity.cs` stands in for the few names of Unity those sums mention. A city's
  buildings' tiles, handed to the card and let go as it is laid, are not in it. When Unity's side of one lets go of something more, say it there too.
- The great storm's line is only for a world whose great storm has begun.
- `stands` lets go of what the raising steps let go once Unity has it, and `voyage` stands and lets go every island by the game's own distances
  (`core/Tests.Integration.Starts/VoyageHeld.cs`: when a raising step lets go of something more, say it there too).
- `MountainGround+Built.grid`, 7 MB, is made by the weighing itself: asking a class for what it holds starts it.
- **The check that a voyage leaves nothing behind:** `VoyageHeldTests` (long), twice round three islands.
- **The check that a start stays small:** `dotnet test core/Tests.Integration.Starts --filter FullyQualifiedName~StartHeld`.
- **On the player's own kind of collector** (Mono with Boehm's, `apt-get install mono-runtime-boehm`): compile the same files with the define `MONO` for
  `netstandard2.1` and run them by `mono-boehm`; how it went: `docs/research/speed/memory-at-start/README.md`.
