# The menu

Code in `Assets/Boat/Scripts/Menu/`: the menu (Esc, `PauseMenu`: play together, save, load, settings, keys, the Debug
page, quit), the Debug page's rows (`DebugMenu`), what is on the screen in play (`HelmHud`: the ring `AimRing` with its
`Marks`, the debug panel `DebugPanel` with its words `DebugReadout`, the note `PlaytestNote`, the dark while the islands
are made `IslandsBeingMade`, what the dark says while a save is put back `ArrivingSaid`; drawn with `ScreenMarks`) and the settings put into the engine (`SettingsApplied`), the picture
made lighter for a slow card, its samples first and then its size (`PictureWatched`), low detail's shade (`ShadeByDetail`). A setting
of the pace is one `PaceRow` and a place to skip to one `SkipRow`, which the panel (F2) and the Debug page both read. How each works is in `../Play/CLAUDE.md` ("What the screen
shows", "Saves, settings and playtest notes"), where the player's and the menu's detail have always been.

`PauseMenu` is one class in files by job (R45): `PauseMenu.cs` (open and shut, moving through the pages, the main
and Keys pages), `PauseMenuTogether.cs` (the Play together page), `PauseMenuSettings.cs` (the Settings rows), `PauseMenuSettingsPage.cs` (those drawn), `PauseMenuStart.cs` (the start, continuing on launch, a new game, quitting),
`PauseMenuCode.cs` (the join code's wheel), `PauseMenuDebug.cs` (the Debug and Advanced pages), `PauseMenuSave.cs` (the save written),
`PauseMenuKeeping.cs` (the game keeping itself every few minutes, the mark of a run, the crew put back as they join again; #1730, `../Save/CLAUDE.md`), `PauseMenuLoad.cs` (the save put back) and `PauseMenuArriving.cs` (a save at a great city: made ahead, the dark screen with its name).
`MicShell` (plain) and `MicShown` are the shell in the corner while the microphone is in play; `PicturePaced` the most pictures a second (`../World/PicturePace`).
`PauseMenu.cs` names only the save of the other modules; a change goes in the file of its job.

**The mouse in the ring** (`HandsLearnt`, plain; `Marks.Button`): the ring on a thing a hand can take shows a mouse with the left button down (a gamepad's trigger, by the last device used,
`PauseMenu.ByPad`) until a thing has been held while the player went 3 m; the other hand's the first time one is full; then never again in that save (`SaveGame.handsLearnt`). A held rope or tiller teaches as a carried log
does, by the way the boat goes.

## As a module (R25)

- **Is:** `Boat.Menu` (R22): the menu, the Debug page, the debug panel, the marks and the settings applied. Not the
  network (`../Net/`), the measurers (`../Measure/`) or the player (`../Play/`).
- **Faces:** it reaches the network only through the session's face, `Peers` (`Faces/Peers.cs`: `Peers.Net`, whether
  this machine plays together, hosts and with how many; `Peers.Session`, the status, the voice's line and host, join and
  leave, null with no session in the scene), filled by `Net/NetPeers` and `NetSession`; another machine's player through
  `IMate` (`Play/IMate.cs`, kept in `Crews.Shared`), a boat's network side through `BoatSharing.Shared` (`ISharedBoat`). It sets
  `MenuRows.Open` (World), which the player reads to keep its hands off the game while the menu is open; a module adds
  a row to the Debug page through `MenuRows.Debug` and to its Advanced page through `MenuRows.Advanced` (the frame meter,
  `Measure/FrameMeter`), never named here. **May reference:** `Boat.World`, `Boat.Faces`, `Boat.Chances`, `LandPlan`, `Save`, `Sky`, `Air`, `Far`,
  `Sea`, `Ice`, `Look`, `Land`, `Life`, `Boats`, `Player`, `Sound`, `Patches`, `Chart`, `IslandMaker`, `City`, `CityScene`,
  `BoatPlan`; the Input System and URP (`SettingsApplied`); never `Boat.Net` (the map turned at the network in R23: the
  network uses the menu).
- **Shaders:** none. **Tests:** its Unity tests in `Tests/`, `Boat.Menu.Tests` (R26): `MarksTests`, `MenuHoldTests`, `SmoothingTests`; its core tests in `core/Tests.Menu/` (`MenuWordsTests`: the words that change with what the player does, `MenuWords`; `HandsLearntTests`).
  **Scene part:** none of its own: the helm's part (`Editor/HelmPart.cs`, the Editor's) puts the menu, the panel and
  the measurers on the helm.
- **Prove a change:** `node tools/work/lint.mjs`, `node tools/make/compile.mjs build`, `node tools/check/tests.mjs
  --only MarksTests`, `node tools/measure/play/debug-menu.mjs`; two players (`make/net.mjs <folder> 60`) for anything
  in the Play together page or the save.
- **Gotchas:** the analyzers refuse Unity's `Time` here: the menu reads real time by `GameClock.RealFrameTime`,
  `FrameTookSeconds`, `WaitReal` and `WallNow`. `Peers.Session` is an interface: test it against null, never Unity's
  null. `PauseMenu.Open` is `MenuRows.Open`.
