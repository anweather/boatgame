# The measurers

Code in `Assets/Boat/Scripts/Measure/`: what the tools drive in a build or in Play mode and the player never meets: the
measurer (`Probe`), the scripted run (`TourRunner`), the frame meter and the bench (`FrameMeter`, `BenchViews`), the
game's own pictures (`ViewTaker`, `ViewList`; a view alone is the same picture as in the whole set, T65: every boat afloat when the run begins held where she is, for with nobody aboard the crew's own raft blew about under each view's wind and now and then across the last picture; the deck view's raft held where it was laid by `ViewHeld`, its sail squared once the view's weather is set and stowed again after, and a storm view's foam built over the minute before its moment, `FoamRunUp`, 600 steps of a tenth), the island survey (`IslandSurvey`, `SurveyLook`), the ship's check
(`ShipCheck`), a charm cast by the hands aboard (`CastAboard`, T153), the ears' meter (`SoundMeter`), a beach of loose things (`LooseManyTest`), and the great city's
measurers (`CityChecks`, `CityWalk`, `CityVisit`, `CityStay`, `CityPassage`, `PassageHelm`, `CityDoorsTwo`), the boat
workbench's eye and fault counts (`WorkbenchRun`, `WorkbenchEye`, `WorkbenchFaults`, `WorkbenchSeaInside`, C179) and
the start in a module's own small scene (`StartScene`, `-scene <name>`). Each
tool's use is in `../../../../../tools/CLAUDE.md`.

**Which file (a file is one thing; its top comment says what):**

- **The scripted run:** `TourRunner` starts it and writes its lines, `TourLegs` has its legs in their order, `FirstCrossing`,
  `SailsCompared` and `SeamLeg` the three that judge something of their own. **The measurer:** `Probe` is the stretch;
  what it follows is made anew each stretch (`RaftWatched`, `ViewClear`, `SwimmerWatched`), it steers by `ProbeHelm`, and
  each stretch it plays by itself is an `OwnStretch` (`BodyStretch`, `OverboardStretch`, `MooringStretch`, `TyingUpStretch`,
  `NewMastStretch`, `WashedUpStretch`). `TourShots` and `SeaTransect` give its pictures and its SEA lines.
- **The bench:** `BenchRun` measures a view after the other; `BenchViews` is the table (a view a `BenchView`, its weather a
  `ViewWeather`), `BenchPlaces` where a named place stands, `BenchScene` sets a view out, `BenchSail` the way toward an
  island, `BenchCast` a charm, `BenchProfile`, `BenchMemory`, `BenchHeap` who holds the managed heap, `BenchFiles` what is written beside the table;
  `FrameTally`, `FrameHitches` and `RenderCounts` count. `FrameMeter` is the F3 line, starts what the command line asks
  and hosts `FrameFilm`.
- **The shaders' forms recorded:** `FormsRecorded` (`-record-forms`), its views and chapters `FormChapters`; a new place adds its
  view there (`unity/docs/first-met.md`). On the PC it is a tour (`-forms-tour`): `FormsTour` has its words for any scripted player (`place`, `round`,
  `isles`, `river`, `castle-isle`), `FormsRecorded.At` begins a place.
- **A great city:** `CityWalkAsked` says which switch starts what: `CityWalk` (the walker; the tools call the others
  through it), `CityStandMeasured`, `CityAbove`, `CitySailRound`; `CityWalkIn` with `KitWalkedIn` (one house),
  `LockedDoorTried` and `CityDoorHand`; `CityVisit` with `CityPictured`; `CitySailIn` with `QuayStep` and `SailInFilm`;
  `CityPassage` starts `PassageVoyage` (sailed by `PassageSailing`), `PassageRate` or `PassageFilm`; two players' doors
  are `CityDoorsTwo`, `CityDoorsAway` and `CityHomeDoors`.
- **Played by a gamepad:** a try's `pad` words (`PlayedPad`, its hands `PadPilot`, its ways `PadWay`) play the game from the device inwards, by a gamepad made by
  the Input System: `pad stick x y`, `pad glance <yaw> <pitch> [most]` (`aboard`: off the boat's bow), `pad course <heading>|free`, `pad press South|East|LeftStick+RightStick ... [s]`,
  `pad way <file>` (x y z speed a line, in `-ways <folder>`; flown by looking ahead along it, the speed by the triggers), `pad tiller <x> <z> <heading>` (the raft laid there), `pad third on|off`,
  `pad record <name> <seconds>` (the sound to a wav). `node tools/views/flying/film.mjs` films such a play off the screen in real time.
- **At home and over the islands:** `HomeTried` (`-home-try <file>`), the scripted player of the town in the caps (`ScriptedPlayer`) with places by the
  village's plan and more deeds (who is abed, by somebody's face, arms, beds, oars, a bolt, flying, a film, every frame's eyes and head's room).
- **What the card spends, asked on a walk** (`CardTold`, `CardByShader`; a development build): `card <name> <s>` by pass, `shaders <name> <s> [names]` what is saved with each shader left out, by turns,
  `turns <name> <WORD> <s>` what a shader's word costs, by turns (`picture=<size>` or `unsharpened=<size>` for a smaller picture), `picture <size> <4|1|filter>` (`4plain` spreads a smaller picture without sharpening it), `leave|give <shader>`. One half second is no measure: the card's clock wanders by 0.7 ms.
- **On any island:** `IsleTried` (`-home-try <file>.isle.txt`), the same player in one island's own metres: which island, how long till it stands, pictures from
  given eyes with the frame's time, and a walk. `core/Experiments/E1770Old` writes such files (`try`, `walk`): run one with a switch and without it for pairs. `docs/research/speed/faster-islands/README.md` times two builds with it.
- **What world a build makes:** `WorldPrintsSaid` (`-world-prints <seeds>`) says the prints of `../City/Game/WorldPrint.cs`, the core's own
  sum (`RaisedTheSameTests`): `tools/measure/land/world-prints.mjs` sets two builds' beside each other. Unity's Mono player keeps float sums
  as doubles until they are stored (it starts Mono with `-O=-float32`), .NET and IL2CPP round each step, so their worlds differ (#1791).
- **What all of them use:** `SwitchValue` (what stands after a switch), `MeasurerWait`, `MeasuredEnd`, `MeasuredRaft`.

**A step of a coroutine that is a method of its own** is gone through by its caller, `for (var step = Step(); step.MoveNext();)
yield return step.Current;`, so it takes the frames it took written out; `yield return Step()` hands it to Unity as a
coroutine of its own. Two runs must take the same steps (B400), so don't change one into the other in passing.

## As a module (R25)

- **Is:** `Boat.Measure` (R23): it may name every assembly of the game, the city's sealed ones too
  (`tools/work/rules/assemblies.mjs`), and nothing names it but the two-player runs (`../Net/Runs/`) and the Editor.
  Not the network (`../Net/`): it sees other machines' players only through `Crews.Shared`; a measurer that must name
  the network is a two-player run.
- **Faces:** it adds itself: the helm's scene part (`Editor/HelmPart.cs`) puts the frame meter and the measurer on the
  helm, the frame meter starts the bench (`BenchRun`), the scripted run, the views and the ship's check from the command line and
  puts its row on the Debug page (`MenuRows.Advanced`), the ears' meter goes on the listener (`SeaSound.EarFound`), and
  the two-player film (`-net-film`, twenty seconds in) is the frame meter's. **May reference:** every game assembly;
  the Input System, Collections and URP's core.
- **Shaders:** none. **Tests:** its Unity tests in `Tests/`, `Boat.Measure.Tests`: `BenchViewTests`, `ViewSeaTests`; its core tests in
  `core/Tests.Measure/` (`ViewListTests`, `IslandSurveyTests`, `PassageTests`, `PassageHelmTests`, `WalkerReachTests`).
- **Prove a change:** `node tools/work/lint.mjs`, `node tools/make/compile.mjs build`, `node tools/check/tour.mjs quick`
  (its hash), and the tool that drives what changed.
- **Gotchas:** the analyzers check it: real time only through `GameClock` (`RealSeconds`, `RealFrameTime`,
  `FrameTookSeconds`, `WaitReal`), as the frame meter and the measurer read it.

## The measurer and the scripted run

- **`Probe`'s stretches:** `Begin(name, way)` starts one (`way` flat; zero: nowhere in particular); `SteerTo(mark)`
  steers the raft there as a helmsman would until within `ArriveWithin` metres (null lets go of the helm; only while a
  mark is set does it touch the raft's steering); `Hurry(times, forSeconds)` runs the world that many times as fast
  until the raft arrives or the time is up, then back to 1. **Whoever hurried a stretch must ask `Finished` now and
  then:** unasked for 15 s (the script that asked was stopped) the stretch ends and the time scale goes back to 1.
  Probe's own stretches (`BodyTour`, `Overboard`, `Moor`) are asked the same way; a stretch of Probe's own is not
  `Finished` until it is over, whatever the last one was.
- **How `Probe` steers (B01, B22):** the helm and the sheet are moved each physics step, not each frame (hurried, a
  frame holds several, and a helm moved once a frame lagged, yawed the raft about and gybed it); full over at 40
  degrees off the bearing to the mark, eased by how fast it already turns. Under way it steers the way the raft goes
  over the ground (its track, over some seconds, as the waves sway it), not the way its bow points: a raft has no keel
  and slides off downwind, and a helm pointing the bow at the mark was carried past it. The sail is trimmed as a crew
  would (`Play/Helm`): a square sail left braced at 45 degrees on a run crabbed the raft 40 degrees off its way.
- **One's own body in view (B19):** the body has no colliders, so the view-in-a-solid check can't see it; `Probe`
  keeps the nearest any part came to the eyes (less its thickness) and the frames one was in the view: nearer than
  0.12 m, in front, within 50 degrees of the look.
- **Probe's own stretches:** `BodyTour` (the tour's 10, B19: wrecked before the raft is built, a few seconds each of
  looking down and up standing, running, carrying a log, swimming level, down, up and under, hanging on the raft's
  side, aboard at the tiller looking back over each shoulder, a dive; at twice speed; then back on the beach);
  `Overboard` (11 and 12, B04: put in the water 8 m astern in the scripted run, 3 m off the beam unless asked, under
  sail in fair weather, or in the storm with the sail down; the swimmer swims at it, takes hold when the ring is on it and hauls up with both hands; at most a minute,
  a minute and a half in the storm, at twice speed); `Moor` (13, B03: row for the dock's
  head until a post is in the painter's reach, make fast, sail up a minute: how far the bow strays; then cast off,
  sail down, rowed out, as a raft leaves the village, where the wind pins it to the shore under sail: how far off 20 s
  later; at eight times, where the raft sails within 3%). The tour's log has where and how each new worst tip came
  (`TILT`, B35).
- **`TourRunner`'s scenes by number:** 0 the start aboard, 1 the beach walked to the raft's frame, 2 away from the
  wreck island under sail, 3 away from the village by oar, 4 under sail, 5 the open sea before the wind, 6 the storm
  with a hand on the anchor's post, 7 the storm with empty hands, 8 swimming at and under the raft, 9 the first
  crossing, 10 one's own body in view, 11 and 12 over the side under sail and in the storm, 13 tied at the dock, 14 the
  new mast from the village (`NewMast`), 15 washed up (`WashedUp`), 16 the open sea before the wind on the raft's own
  sail and on the woven one. The raft is laid on the water as it is at that moment: laid at the
  sea's level it was put under a crest as often as not and thrown out, the worst tip of the first crossing (20 to 26
  degrees in its first second, B35).
- **The same every time (B400):** the nightly runs the quick run twice on one build (`tour.mjs quick repeat 2`) and fails
  if any line but the slowest frame differs; a run the game did not finish ends "cut short" and exits 1. In a scripted
  run the ears' meter logs each second it measures (`SOUND second ...`: its level and each voice's), so two runs that
  differ in a sound line can be laid side by side, and work done on a worker is shown at a fixed game time, not on the
  frame it finished (the chart sheet's drawing, 10 s after it began).
- **`PolarProbe`:** each boat's crew is one `CrewStub` weighed at the middle of its floor (where a design's mass
  counted it before crew were weighed where they stand, B27); it settles, then measures over the last third, the
  speed made good over the whole measure (the waves' orbits swing a boat about each wave).
- **`FrameMeter`:** F3 opens its panel.
- **`FrameWatch` (`-frame-watch`, B504):** every frame over 0.3 s (`-frame-watch 0.02`: over 20 ms) logs `FRAME SLOW <seconds> {before:..._<phase>:<ms>[<our dearest costs>]}|<engine markers>| world= gc= making= real=` (`FramePhases`); `make/net.mjs`'s `far` and `farswap` pass it and their report lists each machine's.
