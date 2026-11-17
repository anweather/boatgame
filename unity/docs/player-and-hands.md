# The player, the hands, the menu and the body

Code in `Assets/Boat/Scripts/Play/` and `Scripts/Look/`. Two hands and few
actions: D7, `docs/adr/0007-two-hands-few-actions.md`.

## The player (`Sailor`)

In first person with two hands. What a hand holds is a `Boats/Handle` (D7).

- **Aboard:** it slides off a deck tilted past 20 degrees on a raft, 30 on a
  hull, unless a hand is on something fixed; it steps aside from crew nearer
  than 0.45 m (`KeepRoom`).
- **Ashore:** walking, running, a jump.
- **In the water:** wading, swimming and diving (a breath lasts 30 s),
  hanging on to a boat's side and hauling aboard, pulled aboard by a crew mate
  (`NetSailor.PullAboard`), stepping or diving off.
- Carrying loose things (`Sailor.Laden`, `Down`, `Closed`):
  `flax-and-the-loom.md`. Tiring and going under when lost (`Sailor.Weary`,
  `Sinking`): `the-start.md`.
- Tests that need stillness use `Sailor.TestLook` (it zeroes other input): a
  gamepad left plugged in drifts and moves the player in the Editor.

## The body (`Look/`)

- `RobotBody`: the players' body, the 5e game's robot (Unity's Starter Assets
  figure), copied into `Assets/Starter Assets` by hand and **not in git**.
  Without it `Play/Arms` draws plain limbs, and the scripted run's lines leave
  out how near one's own body came to the view.
- It is dressed as an islander until there is a figure of our own
  (`RobotBody.Dress`: its plates painted out for skin, a dyed wrap and arm
  bands in each player's own colour, a straw hat on the others).
- `RobotKit` in the scene holds the figure and its three motions. (It was once
  lost from a build by sharing a file: one MonoBehaviour a file.)
- Its body seen looking down: `Arms` or the dressed robot.

## What the screen shows

- The aim ring on what a hand can take, with its grab icon (`HelmHud.Dot`,
  `Marks`, B08): the only thing the game draws.
- The debug panel (F2) and frame times (F3, `FrameMeter`) are shut until
  asked for. No words on the screen outside the menu and the debug panel.
- The menu (`PauseMenu`, Esc or Start; mouse, keys or pad, B15): play
  together, save and load, settings, keys, quit (`saves-and-settings.md`).
- F10 saves a playtest note (`saves-and-settings.md`).

## For tests and tools

- `Helm` (F1): the test's own helm keys and camera.
- `Autopilot` and `PolarProbe` (`boats-and-sailing.md`).
- `Probe`: the scripted run's measurer, its helmsman and its own test scenes
  (`tools-and-checks.md`). `TourRunner` runs the scripted run in a build.
- `FrameMeter` (`-bench <file>`) and `Cost` (each update's main-thread cost):
  `tools-and-checks.md`, "Frame rate".
