# The measurers

Code in `Assets/Boat/Scripts/Measure/`: what the tools drive in a build or in Play mode and the player never meets: the
measurer (`Probe`), the scripted run (`TourRunner`), the frame meter and the bench (`FrameMeter`, `BenchViews`), the
game's own pictures (`ViewTaker`, `ViewList`), the island survey (`IslandSurvey`, `SurveyLook`), the ship's check
(`ShipCheck`), the ears' meter (`SoundMeter`), a beach of loose things (`LooseManyTest`), and the great city's
measurers (`CityChecks`, `CityWalk`, `CityVisit`, `CityStay`, `CityPassage`, `PassageHelm`, `CityDoorsTwo`). Each
tool's use is in `../../../../../tools/CLAUDE.md`.

## As a module (R25)

- **Is:** `Boat.Measure` (R23): it may name every assembly of the game, the city's sealed ones too
  (`tools/work/rules/assemblies.mjs`), and nothing names it but the two-player runs (`../Net/Runs/`) and the Editor.
  Not the network (`../Net/`): it sees other machines' players only through `Crews.Shared`; a measurer that must name
  the network is a two-player run.
- **Faces:** it adds itself: the helm's scene part (`Editor/HelmPart.cs`) puts the frame meter and the measurer on the
  helm, the frame meter starts the bench, the scripted run, the views and the ship's check from the command line and
  puts its row on the Debug page (`MenuRows.Advanced`), the ears' meter goes on the listener (`SeaSound.EarFound`), and
  the two-player film (`-net-film`, twenty seconds in) is the frame meter's. **May reference:** every game assembly;
  the Input System, Collections and URP's core.
- **Shaders:** none. **Tests:** its Unity tests in `Tests/`, `Boat.Measure.Tests`: `BenchViewTests`; its core tests in
  `core/Tests.Measure/` (`ViewListTests`, `IslandSurveyTests`, `PassageTests`, `PassageHelmTests`).
- **Prove a change:** `node tools/work/lint.mjs`, `node tools/make/compile.mjs build`, `node tools/check/tour.mjs quick`
  (its hash), and the tool that drives what changed.
- **Gotchas:** the analyzers check it: real time only through `GameClock` (`RealSeconds`, `RealFrameTime`,
  `FrameTookSeconds`, `WaitReal`), as the frame meter and the measurer read it.
