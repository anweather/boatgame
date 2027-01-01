# The world (`Boat.World`)

The floor every other module stands on (T111, R17), and only what everything may use (#1788): the world's size and wrap, the one seeded
hash (`Seeded`), the clock (`GameClock`, `GameDay`, the shaders' `EffectClock`) and the cost lines (`Cost`), work that may wait and the one budget a
frame (`LowWork`, `FrameShare`), the player's settings and the game's folders, the command line and its lists. It is not the weather, the sea or
anything drawn, and no feature's home.

- **The fence:** its files are those of `tools/work/bases.txt`, each with its reason, under a limit of lines; a new file, a line over, or a type
  only one or two modules use fails the lint (`tools/work/rules/bases.mjs`). What two modules need and neither may name the other for is a face
  (`../Faces/`); what has an owner goes to the lowest module of its own; a family of several gets a small module, as `../Climate/`, `../Fire/`,
  `../Light/`, `../Leaves/`, `../Chances/` and `../Frame/` did. Who had what: `docs/work/reviews/base-2026-12-27.md`.
- **May reference:** nothing but `Boat.Analyzers`. Everything references it, so a change to its public face recompiles every
  assembly.
- **Shaders:** `Shaders/EffectClock.hlsl` (X49: the effects' clock, wrapped before it becomes a float).
- **Tests:** `core/Tests.World/` (`SeededTests`, `UnityMathTests`, `CostTests`, `HomePlaceTests`, `SameWorldTests`, `CommandLineTests`, the save folder, `LowWorkTests`, `FrameShareTests`); its Unity
  tests in `Tests/`, its own test assembly `Boat.World.Tests` (R26): `ClockAsksTests`, `SettingsTests`.
- **Prove a change:** `node tools/check/picked.mjs <base> --run` (a world change picks most projects), the lint, `node
  tools/make/compile.mjs`; the quick scripted run (`node tools/check/tour.mjs quick`) when the clock, the hash or the wrap moves.
- **Everything new is the game (`AllNew`, D66):** a player's build starts as if `-all-new` were typed (`AllNew.Started`, `TheNormalGame`); `-not <part>` leaves one out, `-nothing-new` gives the game of before. The Editor and the core have the game of before unless `-all-new` is typed. A new part: its line in `AllNew.Parts`, its switch in `CommandLine.Switches` ("on (D66); -not ...") and its place in `SameWorld`.
- **Two friends in one world (`SameWorld`):** the one list that sorts every switch: `Same` (the world, its people, what things do or where they stand:
  compared when a friend joins), `TheHosts` (the host's, given to whoever joins: the made islands, the pace), `Picture`, `MyOwn`, `Shorthand`, and the tools' by
  their owner (`measure`, `net`). **A new switch goes into one of them** (without its dash); `SameWorldTests.EverySwitchIsSortedInOnePlace` fails until it does.
  It also says in plain words what differs and makes the command line of a game started again as the host's was.
- **A clock that goes back (`IRemembersTime`, `WentBack`, in `GameDay.cs`):** a part that remembers a moment of `GameClock.World` is told when an earlier save moves it back; the lint fails one that is not: `docs/game-clock.md`, "When it goes back".
- **The command line (`CommandLine`, R43):** the one place the game reads it (`CommandLine.Given`, `CommandLine.Has`, a switch's number by `CommandLine.Strength`, a look's by `AllLooks.Strength`, on with no switch since D65), and the
  table of every command-line switch with its owner (a module of the map), its default and its experiment's issue. A new
  switch is a row there; the lint's `switch` rule (`tools/work/rules/switches.mjs`) fails a switch read and not listed, a
  listed one nothing reads, and a read of the command line anywhere else. The weather's settings are one row: each kind of
  weather declares its own (`WeatherSetting`).
- **The cost lines (`Cost`) count the main thread only** (B469): `Cost.Of` on another thread (a great city's fronts are laid on
  a worker) is a scope that counts nothing and adds no name, so a worker's time is never blamed on a frame and the tables
  are written from one thread; the main thread is the one `CountThisThread` names (Unity's start and the Editor's load).
- **Gotchas:** a number from the seed comes from `Seeded`, never a new hash, and a replaced variant keeps its old copy in
  `SeededTests`; tell the time by `GameClock`, never Unity's `Time` (the lint); nothing here may name a type above it.
- **The settings (`Settings`):** `Sound` and `Voices` 0..1 (the voices on top of the world's sound), `Mouse` and `Pad`
  0.25..3 times `Sailor`'s turning, `Width` and `Height` 0 by 0 for the screen's own size, `Detail` 0 low (drawn at three
  quarters and scaled up), 1 normal, 2 high (the clouds traced whole every frame), `Fov` the view's height in degrees.
  A size given on the command line (`SizeGiven`, the tools') and `-detail` (the benchmark's) are not kept;
  `-settings-window <w> <h>` is kept as the menu would keep it (a test). `Settings.Keys` names every key it keeps, for a
  test that must leave PlayerPrefs as it found them.
- **Work that may wait (`LowWork`, T83):** the island maker's work (`MadeIslands`' maker and its preparing, `Islands.Make`
  and its steps made ahead, the colliders baked, a cliff's rocks, the ground's areas, the home made ahead, the far shapes, the
  reef's looks) runs on `LowWork.Run`, its own threads (the machine's cores less two, at least three; once one plays only as many of them as leave four cores to the picture, `Frame/CoresLeft`, `-low-threads` to measure), in play below the
  game's priority (`LowWork.Below`, set as play begins by `Islands`; out of play, the core's tests and the Editor's, the usual
  priority: below it, the long tests run side by side starved the island maker past their limits), and its loops on `LowWork.For` (the calling thread and whichever of those threads are free take its pieces in
  turn, and it waits only for pieces already begun, so a loop on the main thread is never held behind queued work; .NET's own
  `Parallel.For` sends its pieces to the shared pool whatever thread calls it, and given another scheduler waits for every
  piece it queued: a build hung so). On the shared pool it took every core at the game's own priority while an
  island was made, and the main thread's physics step and the engine's workers waited for a time slice: single physics steps
  of 15 to 99 ms with our hulls' sums 1 to 3 ms of them, 20 to 28 a round sailing in to the city and the gorge island (T83),
  and the waits on the screen T81 counted (the render thread waiting the same way). A task waited for before it starts runs on
  the waiting thread. What a task of `LowWork.First` asks for in turn (its own tasks, its loops' helpers) is First too (brief 561), so an island at hand is not held
  up by one far off. New work of the same kind goes there too, and its loops on `LowWork.For`; `Task.Run` and `Parallel.For` take every core at the game's own priority and are for work the game waits on at once (brief 696 moved some 70 such places).
  **As a build quits** `Islands` ends it (`LowWork.End`, half a second at most; a `QUIT the low work` line says how many threads went): a
  thread left asleep was once waited for without end by Mono's own end. What is asked after is done at once by who asks, and what was
  queued is not worked off, so whoever must have a queued thing as the game is left does it himself (`LowWork.DoneHere`, as
  `KeptWriting.Finish` does the save). Work that looks again now and then asks to be run again (`Task.Delay`, then `LowWork.OutOfSight`, as the island maker's does) or rests by
  `LowWork.Threads.Rest`, never `Thread.Sleep`, and stops when they have `Ended`: one that rests keeps one of a few threads from everybody. In the Editor the threads are never ended, so Play can be left and entered again.
- **`Cost.Report`:** each name's milliseconds a frame since the last report, dearest first; it starts the count again.
- **Doc:** `../../../../docs/game-clock.md`; the assemblies: `../../../../../docs/design/MODULES.md`.
