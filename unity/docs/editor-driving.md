# Driving the open Editor

Everything is driven through the `unity` CLI against the open Editor (the
`com.unity.pipeline` package is in the manifest); there is no headless path.
Set `UNITY_PROJECT_PATH` to the `unity/` folder's full path. The tools in
`tools/` do most of this for you (`../../tools/CLAUDE.md`).

## The commands

```sh
unity status --until-ready                          # wait out imports and domain reloads
unity recompile --project-path "$UNITY_PROJECT_PATH"
unity command editor invoke_menu --path "Boat/Build Sailing Test"
unity command console get --level error --result-only
unity command eval --timeout 300 -- "$(cat ../tools/measure/sea/sea.cs)"      # C# in the running Editor
unity command script eval --result-only -- --code 'return BirdTests.Report();'
```

- **Read an eval's answer with `--result-only`:** the plain output's
  "success" column is `true` whatever the code returned. A failed eval prints
  `}`; check it before trusting a silent `>/dev/null`.
- In an eval, decimals need an `f` (`1.5f`).
- `unity command test run` stalls here: run the tests with
  `node tools/check/tests.mjs`.

## The scene

Scenes are built by builder scripts, never edited by hand (D1).
`Editor/SailingTestBuilder` is menu **Boat > Build Sailing Test**; run it
after changing a scene part (`node tools/make/compile.mjs build`). A serialized
field's new default does nothing until the scene is rebuilt. A conflict in
`Scenes/SailingTest.unity` is resolved by rebuilding it.

**The scene is built from parts (R02, D22).** The builder names no module's things: it makes an empty scene and lays
every **scene part** (`Editor/Parts/ScenePart.cs`: an `Order` and a `Lay`), found by itself (`TypeCache`, every class
derived from `ScenePart`), in the order of `Order` and then by name. Each module keeps its parts in its own
`Editor` folder (`Scripts/Sky/Editor/SkyPart.cs`, `Scripts/Boats/Editor/BoatsPart.cs`, ...; a cut module's `Editor` folder joins the Editor-only `Boat.Parts` by a `Boat.Parts.asmref`, R25); a part hands what a
later one needs through `SceneBuild` (`Put` and `Get` by name: "sea", "materials", "kit", "boats", "helm", "camera",
"overview", "bilge", "bilge below", "mask"; `Networked`, the boats that play together, in the order laid), and makes its
materials and textures with `Editor/Parts/SceneKit.cs`. The order today: the physics step 100, the sky 200, the sea 300,
the sea's own sound 305, the great storm's rogue waves 306, the ice wall's calvings 307, its sounds 310, under the sea and the wind's lines 320, life 400, the sand 500, the islands 600, the material
library 680, the building kit 690, the village 700, the boats at the start 800, the network 900, one's own rafts and the ship 910, each boat's
network parts 920, the robot figure 1000, the helm and its panel 1100, the camera 1200, the player 1300, the
start 1310, the clouds' render pass and the great cities 1400. A part whose `Wanted` is false (the city's, the test
ground's, the workbenches', a module scene's standing camera) is left out of the sailing test and laid only by a module
scene's own list (`Editor/ModuleScenes.cs`). A new thing in the scene is a new part with an `Order` between, never an
edit of the builder; a part whose objects must stand between two of another module's keeps that order (the
sounds between the sea's two parts keep the sea object's components in the order they were). The material's
numbers a part sets on a material (`_WaterBright` on the sea's) are set there, not left to the shader's defaults,
as a material keeps the numbers it was first given. `ScenePartTests` (the parts in their order, and a marker
part laid into a scene of its own, `[Category("Long")]`: `check/tests.mjs --only ScenePartTests`).

**A rebuild writes the same file (T19).** Unity gives a new scene's objects random ids, so each rebuild
renumbered every object (about 2,000 lines) and changed the order they load in, and with it the order physics
takes them (the scripted run's storm scenes moved). After saving, the builder rewrites the ids
(`Editor/SceneIds.cs`, `SceneIds.Stable`): a game object's id comes from its path of names in the scene (a
second of the same name under one parent is `#1`, `#2` in the order built), its components take the next ids in
the order it lists them, and the file is written sorted by id as Unity writes it; then it opens the scene
again. Two rebuilds with no change give the same file; a change to one object changes only its own lines.
Renaming or moving an object gives it a new id. `SceneIdsTests` (core) holds it on the committed scene.
The order objects load in still moves the frame rate a little and nobody knows why: the scene committed
before T19 drew `island-ashore` 311 fps against 301 to 302 for any rebuild (ids by path or by the order built),
all of it the GPU's (2.00 ms against 2.08; the main thread the same); `flax` the same in all.

## Gotchas

- **Changing branches or rebasing under an open Editor when files under
  `unity/` differ leaves it stuck on a dialog** (it says "ready" but answers
  nothing). Close it first (`unity close unity`). Never stash, check out or
  rebase while it is in Play mode or mid-import.
- **Stuck anyway:** kill that Editor by its pid from `unity status` run in its
  own folder (`taskkill //PID <pid> //F`), **never by name**: the PC can have
  two Editors (T07). Then open it with `node tools/make/reopen.mjs open`: an
  Editor that did not quit cleanly leaves `unity/Temp/__Backupscenes`, and the
  next one waits on "Recovering Scene Backups" with nothing in its log; the
  tool sets that backup aside (in the system's temp folder, never deleted),
  starts the project's Unity version detached and waits until it answers (T26).
- **Restarting:** `node tools/make/reopen.mjs restart` quits this clone's Editor by
  its pid (`unity close`, then SIGTERM, then SIGKILL, each waited on), and opens
  it again on the same `-logFile`. `close` and `open` do each half.
- **The Editor grows over a long day** (16 GB once): restart it when free
  memory is under 6 GB (with two Editors on the PC: under 3 GB, and restart
  only your own).
- **`Sky.mat` no longer drifts** (T27): the sky sets `_CirrusCover` on it every frame, and a scene rebuild saved
  that (0.3 in place of 0.85); `Editor/SkyMaterialKept.cs` puts the file's own value back before it is saved.
- **PowerShell drops an empty `""` argument** (`measure/bench.mjs 2560 1440 ""` then
  misreads the rest): run such commands from Bash.
- **Long shell heredocs mangle C#** (`\n` in strings, apostrophes): write the
  file with the Write tool, then run it.
- **One MonoBehaviour a file, named as the file is:** a second one in the same
  file works in the Editor and is lost from a build ("script is missing"), and
  the build's scene then fails to load at all ("level0 is corrupted").
  `RobotKit` was lost this way.
- **Unfocused Editor:** `editor set_auto_tick --enabled true` keeps it
  ticking; `editor.playmode start --run-in-background true` for Play mode.
  Turn auto tick off afterwards.
- **A command times out and the Editor is idle:** look for a modal dialog (a
  new project showed "URP Material upgrade"). Read its text before clicking
  anything; only dismiss harmless info. Never accept a licence or legal dialog
  for the user.
- **Don't poke the scene while Play mode is starting:** a change made then
  lands on the edited scene, not the played one. Wait for
  `Application.isPlaying` first (`measure/boats/polar.mjs` does).
- **A gamepad left plugged in drifts** and moves the player in the Editor
  (`Sailor.TestLook`, `../Assets/Boat/Scripts/Play/CLAUDE.md`).
- **A picture gone wholly black in play** (the sky, the boats, everything; the ambient light 0, `Sky.SunThroughHere` 0.000 where its floor with every look
  on is 0.2, and 140 frames a second) is this Editor's graphics broken down, not the game: it happened with a built game filming beside it. Close
  the Editor and open it again. The view taker's pictures can still have come out right just before.
- **On the Mac** the Editor first opens on an untitled scene; a tool that
  starts Play mode opens `Scenes/SailingTest.unity` when no scene is open.
- Shader gotchas (an array keeps its first size, magenta when it will not
  compile): `sky-and-light.md`.
