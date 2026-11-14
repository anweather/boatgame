# The Unity project

Unity **6000.3.27f1** (6.3 LTS, URP), the version in
`ProjectSettings/ProjectVersion.txt` (D1). Never open it with another Editor
version: it upgrades the project. Our code is all under `Assets/Boat/`.

| Folder | What |
|---|---|
| `Scripts/Sea/` | The sea as one function (`SeaWaves`, D3), its clock (`SeaClock`), the surface (`Sea`), the test island's bed (`SeaBed`) |
| `Scripts/Boats/` | A boat's design (`BoatDesign`), its hull shape (`HullShape`), the water on it (`Hull`), the water in it (`Bilge`), sail, oars and rudder, and `Boat` that puts them together |
| `Scripts/Play/` | The player aboard with two hands (`Sailor`; what a hand can hold is `Boats/Handle`), the test's helm keys (F1), camera, readout, autopilot and polar probe |
| `Shaders/` | `Sea.shader` and `SeaWaves.hlsl` (the same maths as `SeaWaves.cs`); `HullMask.shader` keeps the sea out of open hulls (a stencil) |
| `Editor/` | `SailingTestBuilder` (menu **Boat > Build Sailing Test**) and the tests |

Scenes are built by builder scripts, never edited by hand (D1). After changing
the builder, run **Boat > Build Sailing Test**.

## Driving the open Editor

Use the `unity` CLI (the `com.unity.pipeline` package is in the manifest),
with `UNITY_PROJECT_PATH` set to this folder's full path.

```sh
unity status --until-ready                          # wait out imports and domain reloads
unity recompile --project-path "$UNITY_PROJECT_PATH"
unity command editor invoke_menu --path "Boat/Build Sailing Test"
unity command script eval -- --code "$(cat ../tools/tests.cs)"   # the EditMode tests
unity command console get --level error --result-only
../tools/polar.sh [Raft Canoe Longship] [--wind 0-4] [--sail 0.5] [--flat] [--seconds 60]
```

- **Tests:** `unity command test run` stalls in this project (it never
  returns), so `tools/tests.cs` runs the NUnit tests through `script eval`.
- **The probe:** `tools/polar.sh` sails each boat on autopilot at fixed angles
  off the wind and prints speed, heel, leeway, speed made good upwind and the
  most water shipped (its crew bails). It
  is the cheap check that a physics change didn't break the boats.
- **Unfocused Editor:** `editor set_auto_tick --enabled true` keeps it ticking;
  `editor.playmode start --run-in-background true` for Play mode. Turn auto
  tick off afterwards.
- **A command times out and the Editor is idle:** look for a modal dialog
  (a new project showed "URP Material upgrade"). Read its text before
  clicking anything; only dismiss harmless info. Never accept a licence or
  legal dialog for the user.
- **Don't poke the scene while Play mode is starting:** a change made then
  lands on the edited scene, not the played one. Wait for
  `Application.isPlaying` first (`polar.sh` does).

## What's in git

The scene and materials are generated but committed (text YAML). `Library/`,
`Temp/`, `Logs/`, `UserSettings/` and the IDE files are ignored. Line endings
are LF; Windows tools that write CRLF need fixing before a commit.
