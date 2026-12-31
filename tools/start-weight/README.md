# What a start keeps in plain memory, without Unity

```sh
dotnet build tools/start-weight -c Release -o tools/start-weight/build
dotnet tools/start-weight/build/startweight.dll 1                       # world 1: each step, what it keeps and what it allots
dotnet tools/start-weight/build/startweight.dll 1 walk -river-to-follow # and who holds it; any of the game's switches
dotnet tools/start-weight/build/startweight.dll 1 deep island 534577152 # one made island by its key, four names deep
dotnet tools/start-weight/build/startweight.dll 1 walk castle -castle-town  # the castle town's island and what it holds
```

- From the repository's root. Half a minute. Everything new is on (`-all-new`), as a player has it.
- **kept**: live after a whole collection. **allotted on the way**: all that was asked for, most of it garbage. **working set**: the program's, .NET's own part in it.
- `walk` books each thing to whoever reaches it first, each step's own state apart (`core/Tests.Integration.Starts/HeapWalk.cs`), and says how large the
  meshes are that the game makes of home's ground, rocks and paths' stones. Unity's meshes, textures and the driver are not in the sums above: those are the
  bench's (`-bench-memory`, `-bench-heap`).
- **What it cannot see:** what the worker threads keep for themselves (`[ThreadStatic]`): the test below weighs that.
- The great storm's line is only for a world whose great storm has begun.
- **The check that a start stays small:** `dotnet test core/Tests.Integration.Starts --filter FullyQualifiedName~StartHeld`.
- **On the player's own kind of collector** (Mono with Boehm's, `apt-get install mono-runtime-boehm`): compile the same files with the define `MONO` for
  `netstandard2.1` and run them by `mono-boehm`; how it went: `docs/research/speed/memory-at-start/README.md`.
