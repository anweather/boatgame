# The Unity project

Unity **6000.3.27f1** (6.3 LTS, URP), the version in
`ProjectSettings/ProjectVersion.txt` (D1). Never open it with another Editor
version: it upgrades the project. Our code is all under `Assets/Boat/`.

This file is the map. The detail is in `docs/` beside it: read the topic file
for the part of the game your task touches, not all of them.

## Where things are

| Folder | What lives there | Detail |
|---|---|---|
| `Scripts/Sea/` | the waves, the surface, surf, foam, wake, spray | `docs/sea-and-waves.md` |
| | the game clock | `docs/game-clock.md` |
| | the weather, the storms, the pace, the weather ahead, lightning | `docs/weather-and-storms.md` |
| | the sky, the clouds, the day and the night | `docs/sky-and-light.md` |
| | the islands' plan and building | `docs/islands-and-land.md` |
| `Scripts/Land/` | the village, its dock posts | `docs/islands-and-land.md` |
| | the start, the starting wind, the gust, washing up | `docs/the-start.md` |
| | loose things, flax, the rack, the loom, the woven sail | `docs/flax-and-the-loom.md` |
| `Scripts/Boats/` | boat stats, hulls, sail, oars, rudder, anchor, lashing | `docs/boats-and-sailing.md` |
| `Scripts/Play/` | the player and its hands, the menu, the aim ring | `docs/player-and-hands.md` |
| | saves, settings, playtest notes | `docs/saves-and-settings.md` |
| | the measurers and the frame meter | `docs/tools-and-checks.md` |
| `Scripts/Life/` | birds, fish, the reef's growth | `docs/life.md` |
| `Scripts/Look/` | shapes and textures from numbers, the players' body | `docs/life.md`, `docs/player-and-hands.md` |
| `Scripts/Sound/` | every sound, made from numbers; the sound meter | `docs/sound.md` |
| `Scripts/Net/` | playing together, the voices | `docs/net-and-voice.md` |
| `Shaders/` | each shader is listed in its area's file | |
| `Editor/` | `SailingTestBuilder` (**Boat > Build Sailing Test**) and the tests | `docs/editor-driving.md` |

## Driving the Editor, in short

Everything goes through the `unity` CLI against the open Editor, with
`UNITY_PROJECT_PATH` set to this folder's full path. From the repo's root:

```sh
unity status --until-ready      # wait out imports and domain reloads
node tools/compile.mjs [build]  # compile, print C# errors; build also rebuilds the scene
node tools/tests.mjs            # the EditMode tests, then "all passed"
node tools/lint.mjs             # ends "no errors"
node tools/tour.mjs [quick]     # the scripted run against this machine's kept numbers
node tools/build.mjs; node tools/net.mjs <folder> 30   # the build starts, two players
```

Read an eval's answer with `--result-only`. More: `docs/editor-driving.md`.

## Always

- **Scenes are built by the builder, never edited by hand** (D1). After
  changing the builder or a serialized default: `node tools/compile.mjs build`.
- **Tell the time by `GameClock`, never Unity's `Time`** (D17;
  `docs/game-clock.md`); `lint.mjs` fails a new direct read.
- **No comments in code** but one at the top of a file (root `CLAUDE.md`).
- **One MonoBehaviour a file, named as the file:** a second one is lost from a
  build, and its scene then will not load ("level0 is corrupted").
- **Every Update, LateUpdate, FixedUpdate and OnGUI of ours** opens with
  `using var cost = Cost.Of("Class.Method");`.
- **Frame rate is judged on a build** (`tools/bench.mjs`), never in the Editor.
- **Tools that draw or measure frames take the graphics lock**
  (`docs/tools-and-checks.md`); stop only your own clone's Editor and build.

## Top gotchas

- **Changing branches or rebasing under an open Editor** when files under
  `unity/` differ leaves it stuck ("ready" but answering nothing). Close it
  first (`unity close unity`).
- **Kill a stuck Editor by its pid** from `unity status` in its own folder
  (`taskkill //PID <pid> //F`), never by name; delete
  `unity/Temp/__Backupscenes`, then `unity open unity`.
- **The Editor rewrites `_CirrusCover` in `Sky.mat`** each time it opens:
  never commit that change.
- **PowerShell drops an empty `""` argument:** run such commands from Bash.
- **`unity command test run` never returns** here: use `tools/tests.mjs`.
- **A build starts wrecked on the starting island; the Editor and the tools
  start aboard off the village** (`-aboard` makes a build do the same).

## Topic files (`docs/`): read the one your task touches

- `editor-driving.md`: a `unity` command hangs or misbehaves.
- `tools-and-checks.md`: proving a task (every tool, the scripted run, the
  bench, the graphics lock, the tests, the .NET build).
- `game-clock.md`: anything timed.
- `sea-and-waves.md`: the waves, surf, foam, wake, spray.
- `weather-and-storms.md`: wind, storms, the pace's settings and flags.
- `sky-and-light.md`: clouds, the day, the Editor's view, shaders.
- `islands-and-land.md`: the islands and the village.
- `the-start.md`: the start, the starting wind, the gust, washing up.
- `flax-and-the-loom.md`: carrying things, flax, the woven sail.
- `boats-and-sailing.md`: hulls, sails, rudder, anchor, boat checks.
- `player-and-hands.md`: moving, hands, the body, the screen.
- `saves-and-settings.md`: the save's versions, settings, playtest notes.
- `life.md`: birds, fish, the reef.
- `sound.md`: any sound, and measuring it.
- `net-and-voice.md`: two players, the voices, `net.mjs`.

When a task changes how a thing works or is checked, update its topic file
(add a new one, and a line here, for a new area).

## What's in git

The scene and materials are generated but committed (text YAML). `Library/`,
`Temp/`, `Logs/`, `UserSettings/`, `Builds/` and the IDE files are ignored, as
is the robot figure (`Assets/Starter Assets`, copied in by hand). Line endings
are LF; Windows tools that write CRLF need fixing before a commit.
