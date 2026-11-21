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
unity command eval --timeout 300 -- "$(cat ../tools/sea.cs)"      # C# in the running Editor
unity command script eval --result-only -- --code 'return BirdTests.Report();'
```

- **Read an eval's answer with `--result-only`:** the plain output's
  "success" column is `true` whatever the code returned. A failed eval prints
  `}`; check it before trusting a silent `>/dev/null`.
- In an eval, decimals need an `f` (`1.5f`).
- `unity command test run` stalls here: run the tests with
  `node tools/tests.mjs`.

## The scene

Scenes are built by builder scripts, never edited by hand (D1).
`Editor/SailingTestBuilder` is menu **Boat > Build Sailing Test**; run it
after changing the builder (`node tools/compile.mjs build`). A serialized
field's new default does nothing until the scene is rebuilt. A conflict in
`Scenes/SailingTest.unity` is resolved by rebuilding it.

## Gotchas

- **Changing branches or rebasing under an open Editor when files under
  `unity/` differ leaves it stuck on a dialog** (it says "ready" but answers
  nothing). Close it first (`unity close unity`). Never stash, check out or
  rebase while it is in Play mode or mid-import.
- **Stuck anyway:** kill that Editor by its pid from `unity status` run in its
  own folder (`taskkill //PID <pid> //F`), **never by name**: the PC can have
  two Editors (T07). Then open it with `node tools/reopen.mjs open`: an
  Editor that did not quit cleanly leaves `unity/Temp/__Backupscenes`, and the
  next one waits on "Recovering Scene Backups" with nothing in its log; the
  tool sets that backup aside (in the system's temp folder, never deleted),
  starts the project's Unity version detached and waits until it answers (T26).
- **Restarting:** `node tools/reopen.mjs restart` quits this clone's Editor by
  its pid (`unity close`, then SIGTERM, then SIGKILL, each waited on), and opens
  it again on the same `-logFile`. `close` and `open` do each half.
- **The Editor grows over a long day** (16 GB once): restart it when free
  memory is under 6 GB (with two Editors on the PC: under 3 GB, and restart
  only your own).
- **`Sky.mat` no longer drifts** (T27): the sky sets `_CirrusCover` on it every frame, and a scene rebuild saved
  that (0.3 in place of 0.85); `Editor/SkyMaterialKept.cs` puts the file's own value back before it is saved.
- **PowerShell drops an empty `""` argument** (`bench.mjs 2560 1440 ""` then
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
  `Application.isPlaying` first (`polar.mjs` does).
- **A gamepad left plugged in drifts** and moves the player in the Editor
  (`Sailor.TestLook`, `../Assets/Boat/Scripts/Play/CLAUDE.md`).
- **On the Mac** the Editor first opens on an untitled scene; a tool that
  starts Play mode opens `Scenes/SailingTest.unity` when no scene is open.
- Shader gotchas (an array keeps its first size, magenta when it will not
  compile): `sky-and-light.md`.
