# The two-player runs

Code in `Assets/Boat/Scripts/Net/Runs/`: the two- and three-player tests `tools/make/net.mjs` starts by a flag
(`Net*Test`, `NetGustTest`), the raft's place at every network tick (`NetRaftLog`, `-net-raft-log`, B386), the quit by the menu (`QuitByMenuTest`) and the city's doors film (`CityDoorsFilm`, whose
two-player door test reads another machine's reach). What each mode does is in `../CLAUDE.md`.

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
