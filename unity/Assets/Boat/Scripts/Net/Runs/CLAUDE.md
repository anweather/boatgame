# The two-player runs

Code in `Assets/Boat/Scripts/Net/Runs/`: the two- and three-player tests `tools/make/net.mjs` starts by a flag
(`Net*Test`, `NetGustTest`), the raft's place at every network tick (`NetRaftLog`, `-net-raft-log`, B386), the quit by the menu (`QuitByMenuTest`) and the city's doors film (`CityDoorsFilm`, whose
two-player door test reads another machine's reach). What each mode does is in `../CLAUDE.md`.

## Writing a new run

A run is a page: what it tests, and nothing of how two copies meet.

- `NetRun`, the base of every run: the session (`Net`, `InSession`, `HostAlone`: this copy hosts and nobody has joined),
  which copy this is (`Copy`, `Named(host)`: "host" or "joiner"), the raft and the other player (`Raft()`, `Other()`), the
  shared log's moments (`Due(ref next, EachHalfSecond)` and the clock to write beside it, `ToHalfSecond`: both copies log at
  the same moments, so `tools/lib/reports.mjs` can set them side by side), the wind by hand (`SetWind`), both aboard the
  ship (`BoardByTheHelm`), a run on an object of its own (`StartAlone`).
- `NetSteps`, a run told as numbered steps: `Next(seconds, what)` logs `Says` + what, and waits; `stepAt` is when. Never
  declare a field of these names again in a run: the compiler lets it hide the base's, and the log goes wrong.
- `RunBoats`: a boat laid on every copy at once. Each way is its own, as the tests need it: `LayOffDock` (70 m off,
  across the way out), `LayRiding` and `LayLevel` (on the wave under her), `LayFloating`, `LayAwake` (one that may sleep);
  `Steer` (the autopilot).
- `RunPlaces`: the way out to sea, open water a way off the dock, the dock's head, the ground.
- `RunFilm`: the pictures, in `-net-film`'s folder.
- What the run logs is judged by its own function in `tools/lib/reports.mjs`; give it a row in `net.mjs`'s `verdicts`.

## As a module (R25)

- **Is:** `Boat.NetRuns` (R23): the tests that name the network; nothing names them. Not the session (`../`) nor the
  measurers alone (`../../Measure/`).
- **Faces:** each run registers itself by its flag before the first scene (`NetSession.RunWhenAsked("-net-test-...",
  add)` in a `RuntimeInitializeOnLoadMethod`), and the session adds the asked ones to itself as it starts; a run that
  starts alone, on a game object of its own made after the first scene when its flag is given, keeps its own
  `RuntimeInitializeOnLoadMethod` (about a third of them: `NetSkipsTest`, `NetSaveBoatsTest`, `NetSleepTest`, `NetFarTest`, ...). **May reference:**
  every game assembly, `Boat.Net`, `Boat.Measure`; Netcode, the Input System, Collections and URP's core.
- **Shaders:** none. **Tests:** none of its own; it is a test.
- **Prove a change:** `node tools/work/lint.mjs`, `node tools/make/compile.mjs`, `node tools/make/build.mjs`, then the
  run's mode: `node tools/make/net.mjs <folder> <seconds> local <mode>`.
- **Gotchas:** a new run needs no line in `NetSession`: register it by its flag. A flag registered twice keeps the last.
