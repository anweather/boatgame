# T02. The checks run on the Mac and the PC from the same scripts, in Node

**Size:** L · **Group:** how we work · **Needs:** nothing (the last step needs B42)

## Goal

The Mac becomes a second builder. Today the scripts that prove a task (the
build, the tests, the scripted run, the two-player check) are shell scripts
with Windows-only parts, so anything built on the Mac lands unproved. Port
them to Node (the user, 2026-11-16: "Node is good"), one copy that runs the
same on both machines.

## Now

- `tools/*.sh`: `bench`, `build`, `compile`, `fast`, `film`, `net`, `polar`,
  `release`, `rudder`, `shots`, `sky`, `tour`, `tour-editor`, `water`, and
  `lint-install.sh`, `telemetry/install.sh`. They drive the open Unity Editor
  through the `unity` command line, or start the built game and read what it
  writes.
- Windows-only in them: the game's path (`unity/Builds/Windows/Boat.exe`),
  `cygpath`, `tasklist`, the registry key for the build's settings, the save
  folder under `AppData/LocalLow`.
- Already in Node: `tools/backlog.mjs`, `tools/lint.mjs`, `tools/telemetry/`.
- `tools/tests.cs`, `tools/sea.cs` and the other `.cs` files are C# run
  inside the Editor; they are not shell and stay.
- The Mac has Unity 6000.3.27f1 and a clone at
  `~/Documents/Development/boatgame`. The players' figure (Unity's Starter
  Assets robot, `unity/Assets/Starter Assets`) is **not in git**: without it
  the game draws plain limbs, and some numbers may differ.

## Build

1. **Open the project on the Mac** in 6000.3.27f1 and get it to compile and
   the tests (`tools/tests.cs`) to pass. Write down everything that was
   needed (packages, the robot, Unity Cloud sign-in for Relay and voices).
2. **`tools/lib/` in Node**: one small module for what differs by machine
   (where the built game is and how to start it, the build target, the save
   and settings places and how to set them aside and put them back, finding
   and stopping a process) and one for driving the Editor (`unity` calls
   with waiting and a clear error, no sleep-and-hope loops).
3. **Port each script to `tools/<name>.mjs`**, same arguments, same output
   lines (other docs quote them). Keep each thin: where a check can live in
   the game (as the scripted run does), leave it there. Delete the `.sh`
   once its `.mjs` is proved on both machines; update every doc that names
   it (`unity/CLAUDE.md`, `docs/backlog/README.md`, `docs/HANDOFF.md`,
   `.claude/skills/next-task/SKILL.md`).
4. **A Mac build** (`tools/build.mjs` picks the target by machine).
5. **Leave `tools/tour.sh` and `tools/tour-editor.sh` for last**: the game
   clock task (B42) is changing them on the PC. Port them from the main
   work branch after B42 has merged.
6. **Tests for the Node code** that need no Unity (`node --test`): the
   machine module's paths on each platform, the parsing of the game's
   report lines.

## Done when

- On the Mac, from the Node scripts: the project compiles, the tests print
  "all passed", the build succeeds and starts, the two-player check prints
  two players and the rudder at 35 degrees.
- On the PC, the same four from the same scripts (ask the curator to have
  them run there; do not assume).
- After B42: the scripted run on the Mac, twice, and its lines beside the
  PC's. Say which lines differ between the machines and by how much. Do not
  tune anything to make them agree.
- No `.sh` left in `tools/` but those the port could not prove, each named
  with the reason.
- `node --test tools` passes on both machines.
- `node tools/lint.mjs` ends "no errors" for any C# touched.

## Not in this task

- Changing what a check measures or its pass marks.
- Game features. Releases (`release.sh` is ported but not run).
- A second builder's rules (branches, who merges): the curator's.

## Notes

- Work on the branch `task/T02-tools-in-node`; push it; the PC merges.
- If the Editor on the Mac needs a licence or legal dialog accepted, stop
  and say so; never accept one for the user.
