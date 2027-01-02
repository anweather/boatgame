# Play: player and hands; saves and settings

## As a module (R25)

- **Is:** `Boat.Player` (R22): the sailor (`Sailor` and its ways of being), the hands, the feet, the view, the helm,
  the hurry and passing time, the rest, the robot's body, the chart in the hand. Not the menu (`../Menu/`, `Boat.Menu`),
  the measurers (`../Measure/`: `Probe`, `TourRunner`, `ViewTaker`, `FrameMeter`, `BenchViews` ...) or the network.
- **Faces:** another machine's player is an `IMate` (`IMate.cs`: on a boat, its save id, pulled aboard, put back),
  which the network's sailor wears and keeps in `Crews.Shared`; the session is `Peers.Net` (`Faces/Peers.cs`: together,
  hosting, how many); the menu being open is `MenuRows.Open`. `PlanFacesFilled.cs` (R40, its own module `planfaces` in this
  assembly) hands the islands' plan to the far view's, the sky's and the sea's faces (`IslandsSeen`, `SkyFaces.Plan`). It names nothing of the game's assembly (0 upward
  crossings). **May reference:** `Boat.World`, `Boat.Faces`, `Boat.Save`, `Boat.Frame`, `Boat.Chances`, `Boat.Fire`, `Boat.Climate`, `Materials`, `LandPlan`, `Save`, `Sky`, `Air`, `Far`, `Sea`, `Ice`, `Look`, `Land`, `Life`,
  `Boats`, `Patches`, `Chart`, `BoatPlan`; the Input System, and the render pipelines' core (`DeviceIntent` turns its
  debug keys off).
- **Shaders:** `Shaders/ChartSheet.shader` (the building kit carries it so a build has it). **Tests:** `core/Tests.Player/` (`FlightTests`, `FootingTests`, `FreeHandsTests`, `HurryTests`, `RestTests`,
  `SailorIntentTests`, `ThirdPersonTests`, `ViewClearTests` among them, the Editor's too until #1548); its Unity tests in `Tests/`, `Boat.Player.Tests` (R26): `BoardingTests`,
  `FacesLifecycleTests` (R31: the faces filled before first use, through a scene reload, two test worlds sharing nothing), `GustThrowTests`, `HeldByAMateTests`, `PartsTests`.
  **Scene parts:** `Editor/`: `CameraPart`, `RobotKitPart`, `SailorPart`, in `Boat.Parts` by `Editor/Boat.Parts.asmref`;
  the helm's part is the Editor's (`Assets/Boat/Editor/HelmPart.cs`: it adds the measurers too).
- **Prove a change:** `node tools/check/picked.mjs <base> --run`, `node tools/work/lint.mjs`, `node tools/make/compile.mjs
  build`, the Editor's tests, the quick scripted run's hash; two players plain and with hands.
- **Gotchas:** the analyzers refuse Unity's `Time` and a `Stopwatch` here: `FramePhases` reads `GameClock.Ticks`.

## The player, the hands, the menu and the body

Code in `Assets/Boat/Scripts/Play/` and `Scripts/Menu/`. Two hands and few
actions: D7, `docs/design/adr/0007-two-hands-few-actions.md`.

### The player (`Sailor`)

In first person with two hands. What a hand holds is a `Boats/Handle` (D7).

- **Its files** (B170, R08): `Sailor.cs` keeps the state, reads the frame's intent (`Update`), boarding, and the
  order of the camera's steps (`LateUpdate`). Each **way of being** is a part in its own file that the player hands
  the frame to (`SailorWays.cs`: a `WayOfBeing` says by its `Order` and `Takes` whether this frame is its, and by
  `Places` whether it places the eyes and the body; the ways are found by reflection, so a new one is a new file):
  `SailorFlying.cs` (0), `SailorDiving.cs` the dive (10), `SailorHanging.cs` hanging on to a boat's side and hauling
  aboard (20), `SailorTown.cs` in a town (`TownWalk`, the rules plain in `TownStride`: `City/Scene/CLAUDE.md`) and `SailorTownLadder.cs` on its ladders (`People/LadderWalk`, `-town-hands`), `SailorFeet.cs` on its own feet (30: the ground and the water under it, then `SailorWalking.cs` walking,
  wading and jumping or `SailorSwimming.cs` swimming, by the water's depth, each with its pose of the arms and legs),
  `SailorAboard.cs` aboard and at a hold (40). `SailorResting.cs` crouching, sitting and lying, which a way settles
  into; `SailorView.cs` the view apart from moving: kept out of the hulls, the head's lean, first and third person;
  `SailorHands.cs` keeping room, what the held things do, taking hold and letting go; `SailorClimbing.cs` the ship's
  rope ladders (B264), `SailorEase.cs` the view eased over a step that would snap it (B312), `SailorKnocked.cs` and
  `SailorSand.cs` (below); `SailorHeldFast.cs` whoever is held fast set free by `People/SetFree`, everywhere on foot and on decks (`-nobody-set-back` turns it off; a new way
  of holding somebody on purpose goes in its `Busy` lists). One class (`partial`). What
  reaches another module (the network's crew mates, the settings, the menu) stays in `Sailor.cs`.
- **One's own body is plain rules** (`docs/work/one-set-of-rules.md`): each way it goes is a file with no Unity in it, `OwnWalk`, `TownStride`,
  `OwnRungs` (and `People/LadderWalk`), `OwnSwim`, `OwnDive`, `OwnFall`, `OwnRest`, `OwnDeck`, `OwnHang`, over one `BodyState` (`Sailor`'s `own`; its
  `at`, `rise`, `yaw` and the rest are doors on to it) by the numbers of `BodyNumbers`; `-one-body` (off) plays `BodyFelt`'s in their place. A part of
  the Sailor reads the ground, the walls, the water and moves the transform; a new sum goes in the rule, a new number at nothing in `BodyNumbers`.
  `OwnBodyAsItWasTests` holds each to the sums it came from, to the bit.
- **What the player means, as data** (B170): each frame `Sailor.Update` reads one `SailorIntent` (move, look, each
  hand, jump, rest, running held or toggled, and from a test a thing to take and a place to look at). The keyboard,
  mouse and gamepad give it (`DeviceIntent`, an `IIntentSource`, with the settings and invert-Y); a test's or the
  scripted run's hooks (`TestTake`, `TestLook`, `TestLookAndHold`, `TestClose`, `TestHands`, `TestMove`, `TestRun`,
  `TestHaul`, `TestHang`, `TestJump`, `TestRest`) set a `ScriptedIntent` laid over it in two steps, as before (the
  thing to take, which Sailor takes, then the hands and the look, which need to know if the left hand holds); then
  `MenuGate` stills hands and feet while the menu is open. `TestDepth(m)` (T60, the game's own pictures under the sea)
  holds a swimmer's eyes that far under the surface over it, within play's own limits (25 m, and 0.7 m over the
  seabed), breath kept full; `null` lets go. `SailorIntent`, `ScriptedIntent`, `MenuGate` and `Grip`
  are plain C# in the core (`SailorIntentTests`).
- **The player's sums in the core** (R47): the MonoBehaviours and the `Sailor`'s parts read the world and set the
  scene; the sums they ask are plain C# the core builds and tests (`core/Tests.Player/`: `PlayerBodyTests`,
  `PlayerMovesTests`, `PlayerWatchTests`). `ArmsAndLegs` (from `Arms`): the two-bone reach, the shoulders, the neck,
  the hips and the bones drawn. `BodyPose` (from `RobotBody`): the pace shown, standing, laid out, the swim stroke and
  kick, the lean over, the seat's and the edge's feet, the tube's mesh. `SailorSums` (from `Sailor` and its parts): a
  touch, a jump, a fall, the swim and the breath, the walk, the oars, the sheet and the halyard, sliding off a deck, a
  gust's throw, a bed, a ladder's drop. `SailorDeeds` (from `SailorKnocked`, `SailorFlying`, `SailorSand`,
  `SailorView`, `SailorHanging`, `SailorClimbing`, `SailorFeet`, `SailorSwimming`, `Sailor`): a blow's stagger and
  its lines, flight, the hands at the sand, a hull's side climbed, the ladder, the steps on foot, the dive.
  `AboardSums` (from `SailorAboard`, `SailorHands`, `SailorResting`): the harpoon gun's trigger, a mate pulled
  aboard, the eyes' jolt and spring, the view widening, a carried thing, the hips and feet, the hull's edge.
  `FramePhases` is the core's half (the frame's phases timed from ticks given it); `FramePhasesHooked.cs` hooks it
  into the player loop and reads `GameClock.Ticks`. `HurryWatch` (from `Hurrying`): the weather's signs ahead, a
  break told once, the wind's direction, the HURRY and PASSING lines. `CrewChartFeed` (from `CrewChart`): how far
  the eyes see, the slowest boat, ashore, a landing, the village visited, whose way the arrow shows, the boat an old save's track was of. `ChartSheetPlan` (from `ChartSheet`): the
  picture's rows turned, the daylight on the sheet, the village's lectern, a sheet looked at. `ChafedSheetsShown`
  (from `ChafedSheets`): a frayed sheet's strands and a parted one flogging. `TrailedLinePlan` (from
  `TrailedLines`): a line's place by its name, its coil, its float bobbing, the BITE lines. `HelmKeys` (from `Helm`)
  and `HelmSums` (from `Autopilot` and `BoatCamera`): the sail, the oars, the motor, the rudder, the wind keys, the
  autopilot's helm and the camera that follows the boat. `StormArrivalLog` (from `StormArrival`): a storm's signs,
  its slow frames and the report.
- **Aboard:** it slides off a deck tilted past 20 degrees on a raft, 30 on a
  hull, unless a hand is on something fixed; it steps aside from crew nearer
  than 0.45 m (`KeepRoom`). It kneels aboard (`eyeHeight`, 1.0 m) but on the ship, where it stands (`EyesAboard`:
  `standHeight`, B360). On the ship a jump goes over only past her side or ends (`ShipWalk.OverHerSide`); elsewhere on
  her decks it is a hop on the spot (`Hops`, B361). At any boat's helm (the ship's wheel, a tiller: her sail place) forward and back set how much
  sail, and at her rowing place (her oar place) the stroke, left and right steering at both (B359, B369, B371,
  `../Boats/CLAUDE.md`); the sheets, halyards and a crewed boat's single oars are not a player's to take.
- **Ashore:** walking, running, a jump. Running with a loose thing in hand (a log,
  the mast, flax: `CarriesLoose`) is `carriedRuns` (0.8) of running empty-handed
  (`RunsBy`, ashore and on a deck; B76); a log or the mast gets no hard stroke in
  the water and no running dive off a deck. `node tools/measure/land/carry.mjs` measures it.
- **Walls on foot (C64):** the feet find the ground by a ray from 3 m over them, so a wall stops them where its top
  rises under the next step; a thin thing (a door leaf, 3.5 cm) was stepped over in one frame. Since C64 the eye-height
  sphere check the dive used (`SailorFeet.Walled`, static colliders, near-upright faces; `DivedRound` 0.2 m) runs on
  foot too (`AfootRound` 0.08 m: a doorway's way through a shell is 0.5 m), at the eyes' height less the crouch, so the
  eyes keep off a wall and never step through a leaf (on foot a wall met at a graze, its face within `Grazes` of the
  step's way, is left to the ground ray, so a 0.5 m doorway is not caught by its jambs); and a
  wall the sphere already touches (`Deeper`: `ClosestPoint`, not a non-convex mesh or a terrain) stops a step into it
  (more than `IntoAWall` against its face) and lets one out along or away from it (before, anything touched was
  ignored).
- **The pace on foot** (B100, B245, `Footing`, pure C# built in the core): ashore the walking or running pace is
  multiplied by `Sailor.Going`, from what is underfoot and the climb. Since B245 (the user: "you don't slow down in
  grass... maybe very slightly going up a hill") no ground slows you: grass, plants, sand, rock, the path and a dock
  are all 1 (`Footing.Worn`, `Rock`, `Thicket` are 1; the plants' density is still read through `Footing.PlantsAt`).
  The climb is the ground's rise over the next 0.6 m the way you move: no cost to a grade of 0.06, then at most
  `UphillMost` (5%) slower, reached at a grade of 0.6 (`Steep`, the path's steepest) on a smooth step; down and across
  cost nothing; a rise or drop steeper than 1.5 (a dock's end, a rock's face) is an edge, not a slope. Not in the
  water (swimming) or in the air. Only one's own player moves by it. `FootingTests` (also in the core) and `node
  tools/measure/play/footing.mjs` (in play: flat speeds, and the climbs to the shrine by the path and straight up, walking and
  running, empty-handed and with a torch; the slowest footing either way at least 0.95).
- **Jumping** (B79): Space at a boat's edge looks `jumpReach` (3.5 m) ahead; with a
  dock, the shore or another boat there it is a real jump (`Sailor.JumpOff`: up at
  `jumpSpeed`, out at the speed that brings the feet down 0.5 m onto it, at most 1.6
  times `jumpOut`, with the boat's own motion). Open water ahead (B240, the user): a jump always goes over;
  where the water is `DiveDeep` (1.5 m) deep or more from 1 to 3 m out it is a dive (`DeepEnoughToDive`), else an
  ordinary hop down onto the bottom 1.4 m out, on your feet (`Bottom`). Walking never takes you over: the deck's
  edge holds you (B240: the old walk-off after 0.3 s pushing at the edge is gone), and a deck tipping in a swell
  slides you to the edge, not over, unless it tips past `TippedOffFrom` (0.8, about 53 degrees); only a jump or a
  gust with empty hands (B103) takes you over. `node tools/measure/play/hop.mjs [--film <folder>]`: a dive in deep water, a hop
  onto the dock, into the shallows and onto the beach, and 20 s walking hard at the edge in a swell. Space
  on the ground with a boat's deck ahead (the way you move, or face) jumps for its
  deck; a jump that comes down on any boat's deck is aboard it (`Board`). In the air
  the way and speed are kept from the take-off (no steering), feet up to `scramble`
  (0.45 m) below a ledge's top scramble onto it, and over deep water the fall goes on
  until the head is at the surface (a splash, a little under), not straight to
  swimming. `node tools/measure/play/jump.mjs` checks it in play: raft to dock and back, carrying,
  on waves, off the dock's end, the dive in open water; `net.mjs <folder> 70 local
  jump` with two players.
- **Wading or swimming** (B86): by the water's height at the feet taken over
  `waterSettles` (2.5 s, so a passing wave hardly moves it) less the ground's,
  with a margin (`swimMargin`, 0.2 m) each way of `swimDepth` (1.25 m): a
  wader swims past 1.45 m, a swimmer finds its feet under 1.05 m, and water
  0.2 m over the eyes (`standHeight + swimMargin`) swims at once. The ground is not smoothed,
  so a ledge or a drop changes it at once. `node tools/measure/play/wading.mjs [--old]`
  counts the switches standing and walking 0.8 to 1.2 m deep in a calm and
  in waves, and the depths walking out and back (`--old`: no margin, as before).
- **Resting** (B120, `Rest`, pure C# built in the core; D7's amendment): the rest key (C, the pad's east button)
  while moving crouches (eyes 1.1 m ashore, 0.9 aboard; half the pace); still it sits (eyes 0.78 m), on an edge
  if one is ahead within 0.8 m (`Rest.EdgeAt`: ground or water 0.4 m or more below, the ground flat to it; aboard
  only a raft's side or end), the seat moved to 0.12 m in from it and the legs over it, facing out (the view turns
  only 120 degrees from it); again it lies back (the eyes 0.4 m up and 0.36 m back, over one's own chest so the view never looks
  into one's own neck; the view turned up to the sky; not where the ground or the deck does not reach the head,
  0.7 m back); again it sits up. Moving the feet (not steering or
  rowing: the hands still work seated), running, a jump (seated it only stands you up), wading over 0.3 m,
  swimming or the air stand you up; both hands carrying sits no one. A raft's deck tipping past 30 degrees tips you up;
  seated in a hull with sides (a canoe) you hold on to 50 degrees (B201, `Rest.HoldsOn`), past which you are tipped
  up and go over the side. Seated aboard the head is steadied a little (B195, `Rest.Steady`, `Rest.TiltShare`): the eyes
  follow the deck's rise and fall 0.15 s behind in real time, never over 0.06 m from it, and the view takes the hull's
  tilt divided by the game's multiplier (hurried, it no longer races with the waves); kneeling is as before. The crew's middle over the deck (`ICrew.High`) is 0.55 m kneeling, 0.36 sitting, 0.14
  lying. Shared (`NetSailor`'s `rest`: the pose, the edge and the body's way). `RestTests` (also in the core)
  and `node tools/measure/play/rest.mjs [--pictures <folder>]` (in play: the raft's roll and middle of weight kneeling,
  sitting and lying; its edge at sea; the tiller sitting; the ground; the water; the dock's end; one's own view
  looking down in each); `make/net.mjs <folder> 90 local rest` with two players.
- **A hand and an animal** (#246, `-animals-ashore`): `AnimalsAtHand` puts the aim ring on a crab, the roped goat or a goose's nest (`LooseAt`), as
  `TrailedLines` does on its coil, and tells the crew when the hand closes and opens; the rules are life's (`AshoreHeld`).
- **One handle, one hand across machines** (B439): a handle a crew mate on another machine holds (its index in their
  `NetSailor` `hands`, read through `IMate.HandleIn`) is not free here: `Sailor.Free` (no `HeldBy` here and no
  `MateHolding`) gates `FindLookingAt`, the deck's take and `TakeTheOars`. If two take the same handle in one moment,
  each machine sees the other holding it and the higher player number lets go (`YieldToMates`, each deck frame; the
  host is 0), logging `NET HANDS let go of the ...`. `HeldByAMateTests`; two players:
  `node tools/make/net.mjs <folder> 90 local hold` (`Net/Runs/NetHoldTest`: the host holds the tiller hard over and the
  joiner's hand on it takes nothing; then both grab the speaking horn at once and the joiner lets go).
- **Players hurting players** (B299, D24; the user, 2026-11-23: off unless the host turns it on): `HostRules.PlayersHurtPlayers`
  (World) is the host's own `Settings.PlayersHurtPlayers` (kept in the settings, off by default; the Play together
  page's "Players can hurt players" row, a label on a joiner's) or, on a joiner's machine, the host's word
  (`NetWorld`'s `playersHurt`, `HostRules.Heard`). A held pole's swing that meets another player's body as this machine
  shows it (`PlayerBlows.Meets`: a rod from the feet to above the eyes, `BodyRound` 0.28 m; players have no colliders)
  is a strike on that player (`PolesHeld.StrikesAPlayer`, before the bodies the swing meets): the blow and a push
  (`PlayerBlows.Stagger`, the tip's rebound shared with an 80 kg body) go to the struck player's machine
  (`IShared.Struck`, `NetSailor.StruckRpc`), where `Sailor.TakeBlow` pushes the body always (`Stagger`, eased over
  `StaggerFor`, walking ashore or on deck) and knocks it down only when the host lets players hurt players and the
  blow is `HeldPole.KnocksFrom` or more. The one rule is `PlayerHarm.Hurts(by, struck, setting)` (World,
  `core/Tests.Boats/PlayerHarmTests`, B492): another player's harm only with the setting on, one's own always, the
  world's always; the hand blow (its sender's client id, `StruckRpc`'s `RpcParams`) and the lightning charm ask it. Boats harm no player either way. `PlayerBlowsTests`; two players:
  `node tools/make/net.mjs <folder> 70 local strike` (`Net/Runs/NetStrikeTest`, the host chopping an oar through the
  joiner's body off and then on, through `PolesHeld.TestSwing`).
- **Knocked down** (B296, D24; `KnockedDown` and `HelpUp`, pure C# in the core; in play by `SailorKnocked.cs`): a blow that
  changes a sailor's speed by `KnocksAt` (4 m/s) or more puts them down (`Blow`, true when the hands must let go):
  lying (`Pose`, Rest's lying pose), the hands holding and taking nothing, no walking and no jump, the eyes still
  free (`Gate` on the frame's `SailorIntent`); the rest's pose goes through it (`KnockedDown.Next`, from `Settle`: #1357,
  wading the rest stood a knocked body up and it stood frozen (30 s, then), which a friend could not help up). A crewmate's hand held on them `HelpTakes` (2 s) helps them up, the
  help starting again if the hand lets go; alone they come to after `ComesToAfter` (8 s; it was 30, which the user took for a broken game), seen: `EyesShut` darkens the
  view (`WashUp.Draw`), open, shut once more and clear, and `Arms` lifts a hand before the eyes for the last 3 s; down in the water they
  wash up (`KnockEnd.WashedUp`, for the washed-up start) when alone; with a boat near (`Step`'s `boatNear`, `WashUp`'s
  `BoatWithin`) they float limp, a hand in the water pulling aboard (`PullAboard`) rather than helping up, and come to
  swimming. `Knock(seconds)` is a longer knock (the lightning's `Shocked.DownFor`, the iceberg's throw); a knock while
  down lengthens it (`ComesTo`). `GateWith` gates the intent with the lightning's `Shocked` too. **The helping hand**
  (`HelpUp`, plain): the helper's free, empty hand closed (`HandFree`) while the reach along the look meets the lying
  body (`Body`: `BodyLong` 1.6 m from the head along the body's way; `Reaches`, `Grasp` 0.35 m of slack) is a hand on
  them, the nearest along the look of several (`Pick`); the helper's machine sends it while held and the downed one's
  counts it on while it keeps arriving (`HelpHeard`, `HeardFor` 0.3 s). No number on the screen: the fall is the sign.
  `KnockedDownTests`, `HelpUpTests`. **In play** (`SailorKnocked.cs`): the sailor holds one (`Knocked`); a lightning
  charm's or an iceberg's knock (`Shock.Down`) knocks it down, and `KnockDown(seconds)` for any other blow: the hands
  let go, the body lies along its facing (the rest's lying pose, so the network shows it as it shows resting). The
  helper's frame aboard or on its feet ashore (`HelpUp.HelperStands`: not swimming, in the air or digging; #1356, before which only the deck's frame helped) finds a lying crew mate along its look (`HelpDowned`, `Helping`) and sends `IMate.HelpUp`
  every 0.1 s while a free hand is closed; the network's sailor (`NetSailor.HelpedUpRpc`) tells its owner
  (`HeardHelp`). Up, it stands (`LastUp`: helped, came to) or washes up (`WashUp.Lose`). The fall and the getting up are
  the lying pose taken and left, not yet a tumble of their own. Two players: `make/net.mjs <folder> 110 local knock`
  (`Net/Runs/NetKnockTest.cs`: helped up in about 2 s, alone up after 8 s, the hands empty while down, a film); ashore:
  `make/net.mjs <folder> 110 local knockashore` (#1356).
- **Ducking** (`OwnDuck`, pure; `HomeHeadRoomTests`): the eyes (1.6 m up, the head's top 1.72) go down by themselves under what `Faces/Overhead` says hangs low where one goes (at home the eaves, awnings and lamps, `City/Game/HomeHeadRoom`), no faster than the way there needs, and up again slowly a moment behind it, so a row of low things is one stoop.
- **Asleep in a bed** (`SleepingEyes`, pure; `SleepingEyesTests`): the lids close in about 3 s, the sound goes soft and dull (`HelmHud.Hush`) and the light through the lids follows the hour (`WashUp.Draw`); getting up opens them, or the passing time stopping. A bed one of a place's people is in is not taken (`Faces/Sleepers`).
- **Passing time while resting** (L16, `PassingTime`, pure C# built in the core, `PassingTimeTests`; in play by
  `Hurrying` on the host, when no passage is hurried: it counts the players resting, those lying on a bed
  (`Sailor.InBed`, by where each lies against the village's beds, so nothing new is sent) and those aboard a boat not
  tied (`BoatAfloat.TiedTo`); a crew mate's pose comes from `IShared.RestCode`; it looks for a storm's first signs at the
  village every `LooksEvery` of the world's time and stops on the next dawn or dusk (`NextLight`); the host moves the
  world's time ahead by `GameClock.MoveAhead`, which every crew machine follows through `NetWorld`'s `worldAhead`;
  `PASSING` lines in the log): every player in the game resting (`Rest.Seated`, ashore or aboard a boat made fast; one aboard a
  boat under way leaves it to hurrying) eases the world's time (`GameClock.World` only: the day, the weather, the
  village's work, the living things; never the physics or the waves) up over `Rises` (3 s) to `Sitting` (4) times,
  or to the fastest pace (`Fastest`, 30 unless set, 4 to 60) when every player lies on a bed (`RestingPlaces`,
  `../Land/CLAUDE.md`). Back to the common pace the moment one is not resting; at once and held, until someone
  gets up and everyone rests again, for a storm's first signs coming (`StormSigns`, looked for every `LooksEvery`
  10 s of the world's time), a hail, a boat coming adrift, or dawn and dusk (`NextLight`: the world stops on the
  very moment). The host runs it for everyone. A night slept through, dusk to dawn at 30 times, takes 21.5 s of
  real time against 600 s watched, runs the same 600 world steps and ends with the same hash (the test's table).
  In play (Mac Editor, L16): alone in a bed at 20:00 the world ran 488 s in 17.0 s of play and stopped at 6.00 h, a
  raft tied at the berth and the canoe still where they lay; by the fire from 18:06 (sitting, 4 times) to dawn in 163 s.
  `node tools/measure/play/resting.mjs [--pictures <folder>] [--film <folder>]`; `make/net.mjs <folder> 100 local sleep`.
- **Taking a resting place** (L16, `SailorResting.TakesRestingPlace`): afoot with both hands empty and not already
  resting, a spot of the village's resting places (`Sailor.VillagePlaces`, `RestingPlaces.Of` for the seed, made on a worker
  for a new seed, none until it is ready, B424) within the
  hand's reach and 35 degrees of the look shows the aim ring; an empty hand closing on it puts you there in its pose,
  facing its way (on an edge the legs over it; on a bed lying, the head toward the wall). Moving the feet stands you
  up as any rest does. A `REST took the <kind>` line in the log.
- **Shoving a boat (B187):** on foot, wading or ashore with nothing carried, walking into a boat's hull leans on it and
  shoves it the way you walk (`Sailor.ShoveBoat`, `Shoving`; `../Boats/CLAUDE.md`, "Aground and off again").
- **Feeling a current (453, `Sea/CurrentFelt`, plain; `CurrentFeltTests`):** `Sailor.CarriedBy` is how fast the water takes a swimmer, a wave's to and fro eased
  away. By it the specks under water and foam on it run past the way the current goes (`Underwater`), the view tips up to 6 degrees that way (`PlaceAfoot`) and water is
  heard at the ear it comes from (`SeaSound`). From 0.12 m/s, whole at 0.7. Nobody is moved by it. Seen: `islands current <out.png>`.
- **In the water:** wading, swimming and diving (a breath lasts 30 s),
  hanging on to a boat's side and hauling aboard, pulled aboard by a crew mate
  (`NetSailor.PullAboard`), stepping or diving off.
- **Third person** (B244, the user; `ThirdPerson`, plain C# built in the core, `ThirdPersonTests`; `ThirdPersonView`):
  the menu's "Third person" row (and the Debug page's "Third person" / "First person") sets `Settings.ThirdPerson`,
  kept in the settings. `Sailor` still puts the camera at the eyes every frame, so everything worked out from it
  (what is looked at, taken hold of, the aim, the tools' and tests' reads of `Camera.main`) is the eyes', as in first
  person; `Sailor.PlaceDrawnView` then works out `DrawnFrom`: `ThirdPerson.Over` (0.45 m) over the eyes and
  `ThirdPerson.Back` (3 m) back along the look, pulled in `Room` (0.25 m) short of any collider (a sphere cast of
  0.12 m: walls, the ground, a hull, a mast; one the sphere already touches at its start, as with one's back to a
  wall, by a ray along the way, P02), a sail's cloth (`BoatRig.SailCut`, every mast's) and, with the eyes in a hut,
  the hut's wall and wall top (`ThirdPerson.InRoom`); pulled in at once, eased back out over `EasesOut` (0.35 s), but
  turned on it begins where it belongs, not eased out from the eyes (`ThirdPerson.Begun`, P04); at a helm (a hand on the
  tiller or the wheel) `HelmOver` (1.2 m) over and `HelmBack` (4.5 m) back (on a walked ship's deck `Back`, 3 m, so the
  camera stays inboard of her stern rail), so one's own head and hat sit under the
  look and the boat ahead is seen over them (P04: `measure/boats/helm-sail.mjs --film` says how much of each filmed frame
  and still the head and hat take); and
  never under `AboveSea` (0.35 m) over the sea. `ThirdPersonView` moves the camera there just before it draws
  (`RenderPipelineManager.beginCameraRendering`) and back to the eyes after; the aim ring and the raft frame's empty
  places are put where the drawn camera sees them (`ThirdPersonView.Seen`); under water is never drawn in third person.
  One's own head, its hat and chest band are drawn (`RobotBody.ShowsHead`). Another player's body (not one's own)
  cross-fades to a plain figure at 150 m and out at 600 m (F51: `SmallLevels.BodyWholeTo`, `BodyPlainTo`, one
  `LODGroup` by `SmallStandIns`; the city's people's far shape, its body and legs in the player's own dye (as the belt and bands, kept to `RobotBody.Dye`) and its head in the body's skin material, `RobotBody.Plain`). `node tools/measure/play/third-person.mjs [--film
  <folder>] [--only village,rowing,sailing,swimming,hut]` checks it in play and films each scene; it puts the setting
  back as it found it. `node tools/measure/play/house-view.mjs [--film <folder>]` (P02) does the same at a house in the
  city's scene: walked into its door, the back to it, turned round at its corner and along its long wall, every sample
  of the drawn camera tested against every building as drawn (walls and roof) and the feet against its walls.
- **The view kept out of the hulls** (B41, B34; `ViewClear`, pure C# built in the core): off a deck (swimming,
  under a deck's edge, hanging on, climbing aboard, wading or ashore beside a boat) the eyes are moved out to
  `ViewClear.Clear` (0.17 m) from every boat's hull (`Sailor.ClearOfHulls`), measured against the hull as drawn
  (interpolated), as the physics has it, and where it will be a frame on (its point's speed, at most 0.25 s
  ahead); eyes already inside go out through the nearest side of its box. The three are taken again, every hull, until
  none moves the eyes (`ViewClear.Settled`, at most `Rounds` 4; B174): moving out of one log, or out of where a heaving
  raft will be, could move them into another or into where it is drawn now. Only the view and the body drawn under
  it move: where the player is, and what it can reach, are as before. `ViewClearTests` (also in the core) and
  `node tools/measure/play/view-clear.mjs [--pictures <folder>]` (in play, fair and storm: swimming at each side and end,
  under the deck's edge, hanging on each side, climbing aboard, over the side 3 m off the beam, the scripted
  run's scenes 7 and 8: the scripted run's "view in something", the eyes against a hull as drawn and the near
  plane inside a hull, each 0%).
- **Climbing aboard** (`Sailor.Board`, both overloads; B56): the player is
  put on the deck in the same frame (`OnDeck`), so the camera never draws a
  frame from where the player was in the boat's old frame (kilometres off,
  far from the world's middle, which made the islands build and drop: a
  0.47 s frame). `BoardingTests` checks it at the middle and 3.7 and 9 km
  out.
- Carrying loose things (`Sailor.Laden`, `Down`, `Closed`):
  `../Land/CLAUDE.md`. Tiring and going under when lost (`Sailor.Weary`,
  `Sinking`): `../Land/CLAUDE.md`.
- Tests that need stillness use `Sailor.TestLook` (it zeroes other input): a
  gamepad left plugged in drifts and moves the player in the Editor.

- **Hurrying a passage** (B131, `Hurry`, pure C# built in the core, `HurryTests`; `Hurrying` on the Helm object, on
  the host or alone): every player in the session aboard the host's boat and sitting (`Rest.Seated`) eases the
  game's multiplier (`GameClock.SetMultiplier`, which every crew machine follows through `NetWorld`'s host clock) up
  to the frame's top over `Hurry.Rises` (4 s of real time); it drops back over `Hurry.Falls` (1 s) when anyone
  stands or leaves, or for a real danger (C70's rules, played since C72; the owner's "Only real dangers" and "8x on open
  sea"): `Sky.GustComing` (the gust's band, `Why.Warning`), a storm's first signs within their lead (`Why.Storm`;
  `WeatherKinds.Next`, looked at every 10 s of game time), `BoatAfloat.Aground` or a strike, a tilt over 20 degrees on a raft and 30 in a hull with sides (`Hurry.TipsAtHull`, C72: where a deck begins to slide one off, `SailorHands.slipRaft`, `slipHull`; the ship rolled past 20 fourteen times in five minutes of a light sea), the bilge
  up on its least since sitting by `Hurry.WaterTroubles(hold)` (B351: a fiftieth of what the hull holds before she floats awash, at least
  `WaterAt` 0.02 m3: the raft, which holds none, and the canoe, 0.80 m3, 0.02 m3; the ship, 457 m3, 9.1 m3, about 1,140 buckets; before, 0.02 m3
  for every hull, `HurryWaterTests`), the mast breaking, a sheet parting or a lashing snapping (`Why.Breaking`: the
  craft's broken masts and parted sheets up or its beams down since the last frame), land or a reef (`IslandPlan.Height`
  over -2 m) within `Hurry.Ahead(speed)` (150 m plus 60 s at the boat's speed) along its way, and in the same look
  ahead (`Hurry.DangerAhead` over `HurryDangers`, B496) a solid piece of drifting ice with 10 m round it (`Why.Ice`), the
  ice wall's face (`Why.Wall`) or a whirlpool's pull, `Whirlpool.Reach` 260 m (`Why.Whirlpool`), and the sea's dangers that come and go (`SeaDangers`, R46:
  a cast iceberg, half its length and 10 m round it, `Why.Ice`; a rogue wave, as far as it rises beyond its focus and a
  wave's length more, `Why.Rogue`; `core/Tests.Player/HurryCastDangersTests`, on the strike rules), the ice and the
  whirlpools gathered every `LandEvery` of game time, or at once when the boat turns past `TurnedOver` (10 degrees), the
  ice only that within `Corridor` (60 m) of the line ahead, a tenth of it near the wall (`core/Tests.Player/HurryDangersTests`), another boat under way
  (not tied, not stowed, not of this craft, over `Hurrying.UnderWay` 0.3 m/s) within `Hurry.BoatStops` (200 m). A
  reason holds it until the crew stands and sits again. **The top** (`Hurrying.TopFor`, `Hurry.TopFor`, the land looked
  for every `LandEvery` 1 s of game time by `Hurry.LandNear`: 16 rays every 50 m out to `OpenFrom`): `Hurry.OpenSea` (8)
  with no land within `OpenFrom(speed)` (2,000 m and 600 s at the speed) nor a boat under way within `BoatSlows`
  (1,000 m), `Hurry.Top` (4) within `NearFrom(speed)` (1,000 m and 300 s) or with that boat, in a straight line
  between. **What passes is told** (`Hurry.Tell`, `Hurrying.Tell`, on every machine seated aboard while the game runs
  faster, each from its own look at the same world, so nothing is sent): an ordinary weather's first signs (a calm's or
  a fog's: `Why.Sign`, `Hurry: sign`, two low knocks), dawn and dusk (`Why.Light`, `Hurry: light`, a soft chime) and a
  change of wind (a level or 45 degrees since the last told, the sea's wind looked at each whole `WindEvery` 60 s of
  the shared world clock, `Hurry.NextLook`, so every machine looks at the same moments (C83: before, each looked 60 s on
  from its own first look, and a joiner told a veer its host never saw): `Why.Wind`, `Hurry: wind`, a rising breath), each once as it begins and never from where it stood as the hurry
  began, by a `HURRY told: <why>` line and its sound at the boat; the hurry goes on. **No words on the screen (B501, the user, 2026-12-16: "it looked goofy"):** what the hurry tells is carried by its sound at the boat and by the thing itself coming into view (land, a storm's sky, ice, a whirlpool). The crew mate's line C83 showed low on the screen for 4 s (`HurryLines`, plain, in the core: a sign, dawn, dusk, the wind backing, veering, freshening or easing, two or three lines each, picked by the world's seed, the kind and the world's minute) is now only logged (`HURRY said by a crew mate`); nothing in play writes words on the screen outside the menu.
  **Measured in a build (C72, `measure/play/passage.mjs --rate --frames <n>`, PC, 1920x1080, open sea 9 km out):** at 60
  frames a second 8.00 world seconds a real second (56 frames a second drawn, a frame's step 0.142 s on the mean): the
  physics' catch-up cap (Maximum Allowed Timestep, 0.1 s, T85) caps the real frame, not the hurried one, so it does not
  clip 8 times as C70 inferred; at 30 frames a second B195 eases it to 7.5 (a frame carrying 0.25 s), at 20 to 4.8; a slower machine
  eases further (below). `measure/play/passage.mjs` also sails the whole passage to the nearest great city hurried
  (`Measure/CityPassage`; its helm kept off the land by `Measure/PassageHelm`, B365: on a beat it goes about when its tack runs
  at land within 2.5 times the hurry's own look ahead and the other is clear, holding the new tack 600 s, else it bears
  off to the nearest clear heading it can sail) and films two minutes of it through a told sign (`--film`). A machine that cannot keep up eases the top down (B195): frames
  each carrying over `Hurry.FrameCarries` (0.25 s) of the world for `SlowFor` (0.5 s of real time) lower `Hurry.Most`
  by half a step, to `Hurry.Least` (2) at the least (`HURRY eased to` in the log); since C72 `Hurry.ComesBackAfter` (5 s of real time) of frames that would carry no more than 0.25 s at half a step more bring it back up that half step, so a burst of long frames (an island raised on the way) no longer holds a passage down to the end, and a machine that cannot keep up stays where it can (30 frames a second: 7.5, never back to 8 to ease again); before it,
  the Mac's Editor at 4 times fell to 3.6 frames a second, each frame jumping the waves 1.3 s. It leaves the multiplier alone when nobody sits, so Shift F5 and
  the tools' own multipliers work as before. `HURRY at the top` and `HURRY stopped: <why> at (x, z)` lines in the
  log. How it shows (B176), on every machine from `GameClock.Multiplier` alone (so Shift F5 shows it too): the
  wake's foam lives `Hurry.Stretch` times as long (`Wake`) and the wind lines' trails are as many times longer
  (`WindLines`): 1 + 0.5 a step over once, 2.5 at 4 times; every sound's pitch is `Hurry.Lift` times its own
  (1 + 0.04 a step, 1.12 at 4 times, at most 1.25), set by `Hurrying.LateUpdate` through `Voices.Lifted` (a
  loop's own pitch kept as its owner last set it) and on every one-shot in `Voices.Play`. The sky and the sea
  already move faster with the clock. The bodies do not race (B220): a seated body moves at the plain pace however
  fast the world runs. Its motions (`RobotBody`: the idle, the walk, the run) play at `Hurry.BodyPace` (1 over the
  multiplier) while seated; on a boat whose whole crew is seated with the multiplier over 1 (`BoatRowing.CrewSeated`), what
  the hands work is shown behind the live world by all but that share (`Hurry.Behind`, kept in `BoatRowing.KeepPace`): an
  oar's or a paddle's sweep (`BoatRowing.ShownStroke`, from `Oars.Strokes`, so slow frames do not alias it) and a line's
  hand over hand (the sheet, the halyard, the anchor's line), so the hands stay on their grips at the plain pace; the
  oars' dip and pull sounds come from the shown stroke and the bucket's dip from `BoatRowing.ShownBailClock` (B225); the bucket's dip as drawn is `BoatRowing.BailDip`, on one's own body and on another player's as every machine sees it (`NetSailor`, B230; `make/net.mjs <folder> 160 local hands` counts its dips a second on both; since #1369 it fails a hand over 0.08 m from its grip a second after taking hold, on either copy, as the one-player `hands` guard does, a hold of `reports.handsRun`'s not held a second on both copies, and a joiner that never logged "lets go: done"). The
  tiller and the sheet's length follow the boat as the hold needs. Once anyone stands the shown strokes catch up with
  the live ones over `CrewSums.CatchesUp` (0.5 s of real time), with no jump; another player's body steadies its eyes as
  one's own (`NetSailor`, `Rest.Steady`). The handles are laid in `Boat.Update`, before the hands are put on them.
  `node tools/measure/play/hurried-deeds.mjs [--times 4] [--as-before]` counts the dip sounds to each stroke drawn and the bucket's
  dips a second (B225).
  `node tools/measure/play/hands.mjs --times 4 [--as-before] [--film <folder>]` measures it seated at 4 times (each hand's speed in
  the boat in real time: the oars about 1 m/s hurried and at once, 3 as before); `make/net.mjs <folder> 160 local hands`
  logs how fast the joiner's hands go (not yet seated at 4 times: see B220's log). `node tools/measure/play/hurry.mjs` (Play mode), `node tools/measure/play/seated.mjs [--film <folder>]` (the view's motion kneeling, sitting and sitting hurried, against the deck's) and `node tools/make/net.mjs <folder> 90 local hurry`.

- **A mate waiting ashore (#1662, `HurryAshore`, `-hurry-ashore`, off; plain rules only, `Hurrying` does not read it yet):** a mate
  who sits on a beach counts as one who sits aboard, and the passage keeps the open sea's top until land is 1 km off
  (`core/Tests.Player/HurryAshoreTests`).

- **Sitting together (#1667, `-sit-together`, off, on `-all-new`'s list):** everybody sits, wherever each is, and time runs. The rules
  are plain and run on the walking page too: `SittingAsks` (who only sits and looks: 5 s with the look still, or lying back; looking
  about in the first 3 s takes it back and doubles the wait), `SitTogether` (which clock runs, how fast, the landfall), `SitAsked` (the
  one line at the foot, once a sitting, a minute apart, waiting while the hands are full in a blow), `SitWords` (the words, and the
  bits beside `Rest.Code` in `NetSailor`'s `rest`: asks, was asked, roused). In play: `SittingTogether` (one's own machine: asks, draws the
  line, takes C as the answer), `CrewSeated` (the host: counts everybody, looks after each boat under way by a `HurryBoat`, a storm
  where each one sits), `Hurrying` sets the pace it gives. `HurryBoat` is what `Hurrying` looked at round its one boat, moved out.
  `Faces/SeatsLaid` holds the seats of the villages standing now. `core/Tests.Player/SitTogetherTests`,
  `docs/research/experiments/1667-sit-together/README.md`.

- **Down at the sand** (B216, `SailorSand`, a part of `Sailor`): crouched or sitting looking down at sand, the
  sticks move the hands over it instead of the feet and the eyes, and the hands dig, carry, pour, push and pat it:
  `../Land/CLAUDE.md`, "Hands in the sand". A scripted run moves the right hand with `TestAim` (the look's degrees).

### The body (`RobotBody`)

- `RobotBody`: the players' body, the 5e game's robot (Unity's Starter Assets
  figure), copied into `Assets/Starter Assets` by hand and **not in git**.
  Without it `Play/Arms` draws plain limbs, and the scripted run's lines leave
  out how near one's own body came to the view.
- It is dressed as an islander until there is a figure of our own
  (`RobotBody.Dress`: its plates painted out for skin; since B251 a belt, a band round the chest and a band on
  each upper arm in the player's own colour, `RobotBody.Dye`, and a straw hat on the others; the cloth wrap round
  the legs is gone). One's own body is made before the game knows who you are (dye 0); `NetSailor` dyes it to the
  client id's colour when you join, the one the others see you in.
- **The people in the robot's place (#149, `-people`, on since D66):** a player is one of the grown people of
  `Assets/Boat/People/people.txt`, picked by the world's seed and the player's number (`PlayerFigures`, `PeoplePicked`;
  `-people Ice-cutter` makes the first player that one), on the same Humanoid bones and motions. `RobotKit.people` are the sixteen
  models; a person is the nearest model with its face moved and its 32 by 32 picture painted in their own colours (`RobotKit.ColoursOf`;
  every face is one flat colour, so its UVs point at a texel and URP's own lit shader draws it in the game's light). Their making is in
  `docs/design/studies/149-figures/people/making/` (`unity.py <folder> [names]`, then `unity_check.py`); the import's settings are
  in their `.meta` (Humanoid, its own normals, no tangents). `RobotBodyPerson.cs` is what is theirs: the pieces' materials
  (`PersonPart`, `PeopleLooks` in the material library: the player's dye on what is named Dye), the hat off, the eyes shut
  lying down, the shorts laid on a raised thigh (the shape `Seated`), the far shape from 35 m (`PlayerFigures.NearTo`).
  One's own head, hair and neck are not drawn; `Shade` casts their shadow.
- **Their life (`RobotBodyLife.cs`, over `../People/`; written with no Unity, never run in it):** last of all in `LateUpdate`, once the hands
  are closed, it tells `PersonLaying` what the game knows (`Know`) and puts every bone and the face's shapes back on the model. What it can see
  for itself: a great wave, the deck's tilt, a pull on a rope or an oar, cold and wet, out of breath, a mate in the water, who speaks, who
  points, low sun, both arms up, asleep. Land in sight, a fish on, a close scrape, a thing given, pride, a fire and a late hour wait for a call
  to `RobotBody.Tell`. A friend's mouth is `VoiceMeter.Quick`, measured each block of sound (`Level` is once a second, too slow for a mouth).
- **Down to a low grip (`LowGrip`, plain, `LowGripTests`; `RobotBodyLife.GetDown`):** a person at a grip under 0.55 m over the deck kneels on
  one knee, the hips on the heel, the back nearly straight; a rower on a raft sits on both heels. The eyes come down only as far as the arm
  needs (`LowGrip.Lower`, at most 0.2 m, where the robot's `Grips.Lean` takes 0.45).
- **Their hands close on what they hold:** whoever poses the body says what each hand has first (`RobotBody.GraspsHandle`,
  `GraspsLoose`, `GraspsRung`: a `Grasp`, the way the bar lies and how thick it is). `FingerSums` (core, `FingerSumsTests`,
  the two sailors' own hands) turns the hand so its knuckles lie along the bar and closes each joint until it touches;
  the wrist is put so that the palm, not the wrist, is on the place asked for. `RobotBody.GripAt` is where the palm holds.
  `tools/measure/play/people.mjs <folder>` takes the pictures, `hands.mjs` the palms' distance (0.016 m at most).
- `RobotKit` in the scene holds the figure and its three motions. (It was once
  lost from a build by sharing a file: one MonoBehaviour a file.)
- Its body seen looking down: `Arms` or the dressed robot: your belly, your own colour's belt (a little wider on
  one's own body, `OwnBeltRound`, so it shows round the belly) and your toes. `node tools/measure/play/looking-down.mjs
  [--pictures <folder>]` checks it in play: standing, walking, running, wading, swimming, carrying a log, the mast,
  a torch and flax, aboard and steering, each looking straight down; `tools/measure/play/own-view.cs` casts rays over the view at
  one's own body and says the share that meets an inside face.
- **Hands on what they hold (B208, `BoatPlan/Grips`, plain C# built in the core):** each grip is a bar (the tiller,
  an oar's loom, a paddle's shaft), a line (the sheet, the halyard, the anchor's line) or a carried thing
  (`Grips.Of`; a new `Grip` with no place for the hand fails `GripsTests`). `BoatGear.GripLine` gives the bar or the
  line where it is now; `Handle.HandAt` puts the hand at its nearest point to the shoulder, and on a line slides
  it hand over hand as the thing is worked (`Grips.Hauled`: a 0.45 m stroke by the sail's set, the sheet, the
  anchor's line out), never past the arm's reach. Holding a fixed thing, the feet step toward it until the
  shoulder is within the arm's reach (`StepToGrips`, at walking pace, along the deck), the body leans down to a
  grip low under the shoulder (`Grips.Lean`, at most 0.45 m: `lowered` takes it, the view too) and swings fore
  and aft with an oar's stroke (`Handle.Sway`). A carried thing (the bucket, the horn, the spar, the painter)
  is held in front within reach of the shoulder, the hand on its top. The robot's shoulders are where they were
  last laid, from the eyes (`RobotBody.Shoulder`: read before the figure is laid each frame, its bones are in
  its motion's pose, half a metre higher than crouched aboard). Another player's body does the same from its
  shared hold (`NetSailor`), and carries a carried thing in its hands; drawn a tenth of a second late, it steps after a grip that
  has gone out of its reach on the watcher's machine alone (`Grips.Followed`, #1741: a boom that swings over). `node tools/measure/play/hands.mjs [--film <folder>]`
  measures each hand's wrist against its grip (within 0.08 m, a hand's length) on the raft and seated in the
  canoe, and films each hold from one's own eyes and from beside; `make/net.mjs <folder> 160 local hands` with two
  players (the host watches the joiner work each hold and pictures it), once in the game of before and once as players
  have it: `make/net.mjs <folder> 160 local hands --game -all-new`, which stays past its seconds until the last hold
  is let go (about 220 s: the holds begin later there), 180 s more at most; the first line and every `hands` line say which game was played, and the night runs both. Not yet: the hands ashore on the loom,
  the canoe yard, a raft frame's log places and the mast's lashings (B208's spec lists them).
- **Laying the body each frame:** whoever owns a `RobotBody` calls `Pose` from its own `LateUpdate`, after the
  figure's motion has been worked out; the crouch, the hands and the swimming stroke are laid over that motion. One's own
  head is shrunk away in first person (its shadow with it) and one's own hat rides on the chest's bone as a shadow only.
  `ViewParts` fills two arrays six long (both shoulders, both upper arms at their middles, the chest, the neck, with how
  thick each is) and says how many it filled. The figure's foot events do nothing yet. `Arms` (the plain limbs) are laid
  in the world, not under the boat.
- **Never inside the boat (B241, the user: "you end up in the middle of the mast"):** the feet keep `MastRoom` (0.5 m)
  from the mast, walking or holding (`BoatRig.AwayFromMast`), and holding a fixed thing they keep `CrossBeamRoom`
  (0.3 m; seated `CrossBeamRoomSeated`, 0.5 m) from a raft's cross beams, on the grips' side (`BoatLook.AwayFromCrossBeams`), and the body's sway with the oars' handles through a stroke (`SailorHands.Swayed`) stops at that same room, so seated at the oars the hips never lean back into the cross beam behind, and seated aboard the drawn body never sinks below the deck while the eyes are steadied (`RobotBody.KeepOnDeck`, B258); the raft's oars and its rowing place sit in her middle with her mast stepped `BoatDesign.Raft`'s `mastForward` (1.4 m) forward of them (B322; before, the mast stood 0.3 m forward of the middle and the oars `RowedAftOfMast`, 0.8 m, aft of it), so the rower is clear of it (the oars' push is amidships, `Oars.forward`). The figure's hips
  come down no lower than `RobotBody.CrouchedHipsLowest` (0.32 m over the feet) crouched and `SeatedHipsLowest`
  (0.2 m) seated; the rest of a lowering is a lean forward from the spine (`LeanOver`, at most 75 degrees, less where
  the head, chest or a shoulder would meet the mast or a cross beam); one's own view moves forward with the lean
  (`RobotBody.HeadLeanedBy`), so the torso never comes round the eyes. Its feet are slid off a cross beam to
  the side behind it (`BoatLook.OffCrossBeams`; seated, set on top of it), and an elbow that would go into one is bent outward instead (`RobotBody.Deck`, the boat it
  stands on, set by `Sailor` and `NetSailor`). The `body` guard (`tools/check/guards/body.mjs`) measures how deep any bone
  goes into the logs, beams, mast or yard at each hold, kneeling and seated (0.03 m).

- **Free hands (B252, the user; `FreeHands`, plain C# built in the core):** with both hands empty (nothing held,
  carried or dug, not hanging on, pulling or swimming) and nothing aimed at (`Sailor.AimsAtSomething`: no aim ring),
  each arm answers only its own side's buttons (B319, the user: "L1 and L2 should be with the left arm, and R1 and R2
  should move the right arm"): a hand's trigger (the left or right mouse button) holds its arm out ahead, its bumper
  (`SailorIntent.upLeft`, `upRight`: the mouse's back side button for the left, the middle or forward side button, or E, for
  the right) holds it above the head, and both together out to the side; let go and it falls back. Each arm's pose is
  its own (`ArmPoses`). Each hand goes to arm's length from its shoulder (`FreeHands.Hand`); held out ahead it lies
  along the look, in yaw and pitch, not the body's turn, so a crewmate's arm points where they look (B444, experiment
  #1161: the old arm pointed 7 degrees aside and 3 up; `PointingArmTests` in the core holds its nine cases, and
  `make/net.mjs <folder> 120 local point`, `Net/Runs/NetPointTest`, measures the drawn arm against a fin 300 m and a
  reef 1 km off on both machines, within 1.5 degrees, and pictures what the helm sees). The look's pitch rides with
  every player already (`NetSailor`'s look). The others see it: both
  arms' poses ride in `NetSailor`'s hands bits (`FreeHands.Bits`, four bits). `Sailor.TestFree(pose)` sets both arms
  from a test, `TestFree(ArmPoses)` each. The `arms` guard (`measure/play/arms.mjs`) holds each of the four buttons and
  reads both wrists. Holding, rowing, climbing and steering were already a hand to each trigger; the bumpers do nothing there. The bumpers
  still trim the sail at the helm (`Helm`), where the hands are full.

- **A person's hand on a line (`Grips.HandOf`, `BodyPose.GripReach`, `RobotBody.HandOn`, `RobotBody.ShoulderGives`; `HoldsOfTheRaftTests`):** a person closes the
  palm on the grip, a hand's length past the wrist, so an arm reaches further than the robot's, whose wrist is on it. Measured to the wrist, a sheet at the
  deck and the anchor's line were out of reach whenever the sea tipped the raft: one's own hand stopped up to 0.16 m short, holding air. A
  hand now goes to the line itself, and for the last of it the shoulder gives, `BodyPose.ShoulderGives` at most, on every machine alike. The robot's hands are as they were.
- **Another rower's hands on the oars (`BodyPose.Behind`, `SlidToReach`; `RobotBody.SlideToTheOars`; `PlayerBodyTests`):** where a rower sits is measured off
  their own body, 0.26 m behind the eyes; every other machine drew that body 0.1 m behind them, so its shoulders were 0.16 m too far forward for that seat. With
  the smaller swing (`Grips.Sway`) the arm then fell short at the end of each pull, up to 0.14 m off the grip. At the oars another's body now sits as far back as their own, and its hips
  slide at most 0.12 m, the feet staying, where the sea has moved the grip out of reach. The robot, another's body in the game of before, does so at every grip
  it steps to (`BodyPose.StandsBackTo`): at the sheet its hand came 0.13 m off in one run of three. One's own body does neither: it moves the raft's weight, and the scripted run's number.
- **One's own hands in one's own picture (453, `OwnHands`, plain; `RobotBodyGestures`; `OwnHandsTests`):** the body stands 0.26 m behind the eyes, so an
  arm held out from it ended under the picture. In first person alone the shoulder is brought forward (at most about 0.6 m, out of the picture): the pointing arm lies along the
  look beside and under the middle, a raised hand at the side, one held out aside at the edge; `FreeHands.Hand` is still what others see. For all eyes the pointing
  hand has its finger out and the raised one is open (`OwnHands.Turned`, `Out`). An arm brought forward goes to a thing and back in 0.18 s. A hand on one of a boat's handles (the tiller, an oar, a line) is there at once: where a sailor stands to hold it is measured off the arms as they lie, so easing them moved the sailor's weight on the raft, and the scripted run. Pictures and shares: `islands hands <folder>`,
  `docs/research/looks/hands-one-can-see/`.
- **Hands at the sand (453, `SandHandLaid`, plain):** open, the palm lies flat over the place worked; shut, it curls and comes up 7.5 cm. The digging (`SandHands`) is as it was.
- **A hand to what it pushes (C66, `Sailor.Touch`, on `IHere`):** a thing pushed by a hand (the city's door leaves) asks
  for the hand that closed to go to the point it touched, on its transform, for a time: the hand eases out from the
  body over `TouchIn`, follows that point (at most the arm's reach from the shoulder) and eases back over `TouchOut`;
  since C69 the others see it too: the point, the hand and how long are sent with each touch (`NetSailor`'s `touch` and
  `touchKey`) and another machine's figure reaches its hand there the same way (`Sailor.Reach`).

### What the screen shows

- The aim ring on what a hand can take, with its grab icon (`AimRing`,
  `Marks`, B08): the only thing the game draws, but for the held mark low in the view
  (`Marks.Keys`), a held charm's icon (X28) and the small faint rings on the raft frame's empty log places while a log or the mast is carried
  near it (`AimRing.DrawEmptyPlaces`, B75; `../Land/CLAUDE.md`).
- The debug panel (F2) and frame times (F3, `FrameMeter`) are shut until
  asked for. No words on the screen outside the menu and the debug panel.
- The menu (`PauseMenu`, Esc or Start; mouse, keys or pad, B15): play
  together, save and load, settings, keys, debug, quit (`CLAUDE.md`).
- **The menu's Debug page** (B249, `DebugMenu`, drawn by `PauseMenu.DrawDebug`; the user: simple, not every dial): a
  few plain actions, one press each: go to the village, the forest island or the open sea (when the start can skip),
  the time of day (dawn, noon, dusk, night: the day runs on from there), a storm in 10 minutes and "Send the storm on" (the world's own switches' deeds, `WorldDeeds`, B254, a joiner's going to the host), a ship by the dock (B247, host or alone; B315: the start leaves her on, stowed, and laying her turns her on, so she is seen from a wrecked start and after every place: the `ship` guard); and **Advanced**, a
  second page with every job of the debug panel (the panel and frame times, "Generated islands" on or off from the
  next start (I07, `Settings.MadeIslandsKept`), the jumps, time faster, the hour, the
  wind by hand, every pace setting: left and right change a value, `-` and `+` for the mouse). Up and down choose
  (eleven rows shown round the chosen one), the south button takes, east goes back a page. A row that moves you
  shuts the menu first. F2 still opens the panel. A raft of one's own is the dock's bell now (B255). New debug jobs
  (flying, the view) are rows in `DebugMenu.Rows`. `node tools/measure/play/debug-menu.mjs [--film <folder>]` works it with a
  gamepad made by the Input System (`InputSystem.AddDevice<Gamepad>`, no real pad needed) and checks each press.
- **The menu open keeps the game's keys off (B448, B449):** while `MenuRows.Open` the test helm (`Helm.Update`) reads no
  keyboard or pad (Backspace sent the raft back to its start, 9 and 0 moved the hour, `.` and `,` took the wind from the
  weather, all keys a join code or an address is typed with), and M does not mute the voice (`NetVoice.Update`; one join
  code in four holds an M). `node tools/measure/play/join-keys.mjs` types them on the join code's page and the Play
  together page with a keyboard made by the Input System and checks nothing moved, then that each works with the menu shut.
- **Aboard, the test helm's keys are off (#1394):** Tab, the pad's Y, Backspace and the weather keys (`[ ] , . \ 9 0`)
  work only at the test helm (F1, `Helm.Aboard(false)`); aboard only F5 and F4 remain (`Helm.Hours`). In play Y threw
  the player onto the stowed canoe and Backspace undid a sinking or a split mast. Tab passes over a stowed boat.
- **Flying** (B243, B317; the Debug page's "Fly", then "Stop flying", or both sticks clicked together, `SailorIntent.flyToggled`; let go over land not raised yet, one is held in the air until it stands, `Alighting`, `HeldAshore.NoLandYet`,
  which never also toggles the run; `Sailor.Fly`, `Flight`): a debug way of getting about, never in the game proper. It starts
  where you stand (`at` taken from the body when not aboard; B317 measured 0 m moved on the dock, the wrecked island, the
  forest island's beach, aboard the canoe and aboard the ship, and found no way it put you at the village: the user's case
  is not reproduced). Off the boat, the move goes where you look (pitch too), jump held rises, rest held sinks
  (`SailorIntent.jumpHeld`, `restHeld`), the run (Shift, or the stick pressed) goes `Flight.Fast` (60 m/s) instead of
  `Flight.Speed` (12). From 25 m above the sea or the ground, whichever is under one, the longer the move is held the faster (`Flight.Wanted`: up to `Flight.Top`, 360 m/s,
  over `Builds`, 6 s), never so fast that ground in the flight's own way (`Flight.LandAhead`: within `ClearOf`, 12 m, under it, from `IslandPlan.Near`, looked at
  every 0.25 s) is nearer than `ClearAhead` (2.5 s), and only the plain pace within `LowOver` (3 m) of it, rising to
  the top by `HighOver` (25 m); slowing eases over `Eases` (0.5 s). The hands' triggers (#1530, for fun, in flight only): the right
  boosts by how far it is pulled (`SailorIntent.boost`: the right trigger, E, or the right mouse button with the cursor
  held), up to `BoostBy` (3) times the pace you would have had, eased in and out over `Eases`, low over the sea and near
  land too (`LandAhead` ignored while boosting), the view widening by up to `Widens` (8 degrees); the left brakes
  (`brake`: the left trigger, Q, or the left mouse button) by how far it is pulled, easing over `BrakeEases` (0.08 s) to a
  hover in about half a second even from the top, and held fully it holds you still against jump and rest held too
  (`Flight.Pace`). The view banks into a turn, `BankPer` (0.05) degrees for each degree a second of turn, at most
  `BankMost` (6), eased over `BankEases` (0.35 s), level while the menu is open (`Flight.Bank`, `SailorFeet.PlaceAfoot`). Flying is quiet but for a soft wind rising with the
  speed (`SeaSound`, `FlyingFloor`, `FlyingTop`: before, the wind in the ears took the eye's own speed, 60 m/s, at its
  top and pitch, the likeliest cause of the loud wind the user heard; not heard by the builder). The body lies out in the air, arms swept back
  (`RobotBody.Pose`'s `flying`, along `Sailor.FlightLaid`), and the others see it so (`NetSailor`'s state 4).
  Laid along the way it goes, it would lie across one's own eyes flying sideways or backward, so in flight one's own
  body casts its shadow but is not drawn (`Sailor.ShowOwnBody`, `ThirdPerson.BodyShown`, P03) in first person, nor in
  third person with the drawn camera within `ThirdPerson.BodyRoom` (0.35 m) of the line from its feet to its eyes.
  `node tools/measure/play/fly-look-back.mjs [--first] [--film <folder>]` flies ahead, with the look turned back, up
  and down, sideways, backward and low, and fails a sample with the body drawn and the camera in it.
  Nothing is in the way, not the sea nor the land. Stopping drops you where you are: onto the land on your feet, into the sea to swim. Boarding a boat
  (a skip point) stops it. The others see you where you are (`NetSailor`'s place). `node tools/measure/play/fly.mjs [--film
  <folder>]` flies the village to the forest island with a gamepad and back with a keyboard, both made by the Input
  System, then from the swim the boost (2.5 to 3.3 times) and the brake (a hover within 0.7 s, held still against a rise); `make/net.mjs <folder> 100 local fly` has the joiner fly, seen by the host, and drop into the sea.
- F10 saves a playtest note (`CLAUDE.md`).
- **The menu's keys:** a held up or down moves once at the press, again after 0.4 s, then every 0.12 s, in real time
  (alone, the world's time stands still while the menu is open). With a pad in hand the chosen item has a small ring
  beside it and no cursor. The join code's wheel (`CodeLetters`, `CodeLength`): the stick points at a letter, straight
  up the first and round with the clock; a keyboard types; the mouse points at a letter or the middle; with the code
  whole and nothing pointed at, a press joins by it.
- **The marks' textures** (`Marks`) are 64 by 64 and kept readable (`Apply(false, false)`): `MarksTests` counts what
  is drawn. Each mark's strokes are laid in a square from -1 to 1 (the ring's inside is about 0.74 out).

### For tests and tools

- `Helm` (F1): the test's own helm keys and camera.
  Its keys: the wind keys take the wind from the weather, backslash gives it back; 9 and 0 the hour half an hour
  earlier or later. A boat on autopilot (a probe's or a test's) is left to it.
- `Sailor`'s test calls (no keys to press): over the starboard side stepping or diving, hold of the nearest boat's
  side from the water with one hand or both and hauling, the eyes and a hand on a place. The ground under a place is
  looked for from over the head (so a step up is found), and from the eyes under water (so under a roof of rock it
  is the floor, not the roof).
- `Autopilot` and `PolarProbe` (`../Boats/CLAUDE.md`).
- `Probe`: the scripted run's measurer, its helmsman and its own test scenes
  (`../../../../../tools/CLAUDE.md`). `TourRunner` runs the scripted run in a build.
- `ViewTaker` (`-views <file> <folder>`, or `ViewTaker.Run` in Play mode) and `ViewList` (plain C#, in the core): the game's
  own pictures of a list of views, `tools/views/views.mjs` (T52; `../../../../../tools/CLAUDE.md`, "The game's own pictures").
- **When the collector begins (`CollectorPace`, 2027-01-02, Windows builds):** once one plays, the game begins it itself when 512 MB
  more are in use than when it was last through (256 on a machine under 24 GB; `-gc-every <MB>`, 0 for as Unity does it). Left to itself
  it began 110 to 190 times in each of the first two minutes ashore, and each time the game's own thread stood still for 30 to 130 ms
  (the `STOP` lines: 16 to 31 ms worked of 100 and more), whatever it was just asking memory for. Measured at 3840x2160, minutes 1 and 2:
  pictures over 33 ms at home 37 and 18 before, 23 and 0 after; in the valley 40 and 47 before, 27 and 16 after; the heap set aside 0.3 to
  0.5 GB larger. While the black covers the start it is Unity's as before, for there it let the heap grow to 5 GB. A Mac is as before.
- **The garbage collector (T92, `Collector`):** incremental, its slice in a frame set to 1 ms at the start (Unity's own
  is 3); `-gc-slice <ms>` sets another to measure against, and a `COLLECTOR` line in the log says which. Measured on
  2026-11-26, aboard the raft and under the forest, 60 s, three rounds a setting at 2560x1440, with the garbage then
  about 300 bytes a frame: a 1 ms slice had no frame over 16.6 ms in six rounds (the slowest 8.9 to 15.9 ms); 3 ms had
  six and not incremental 29, every one of them a frame that waited on the screen (outside our code), none with the
  collector in it; the 99th percentile 5.8 to 6.0 ms aboard at 1 ms against 6.0 to 6.2 at 3. Before T92 a frame made
  about 900 bytes aboard (the profiler's count), 400 to 500 elsewhere: the boxed lists of boats and hulls, the
  settling's delegates made every frame, a closure in `Sailor.Update` and the grass's and islands' task closures made
  each call, and the sky's maps copied by `SetPixelData`.
- **Quitting by the menu in a build (T95, `QuitByMenuTest`):** `-quit-by-menu <seconds>` quits that many seconds after the
  start as the pause menu's Quit does (`PauseMenu.QuitNow`), alone, as a host or as a guest, with a `QUIT BY MENU` line.
- **The shaders made ready ahead (`-warm-ahead`; the Mac's `WarmAhead`, the PC's `WarmByName` with `WarmOrder` and `FormList`; `WarmPace`, `ShaderForm`)** and each stop told (`StopsSaid`):
  `unity/docs/first-met.md`.
- **The graphics API (T115, T116, the user):** the Windows build starts under Direct3D 11, with Direct3D 12 as the
  fallback (`ProjectSettings.asset`, `WindowsStandaloneSupport`: `0200000012000000`, not automatic); the Editor follows
  the list's first and runs under 11 too. T115 measured 11 6.4% faster in the bench's middle view, its slowest frames
  lower in every view and one wait on the screen against eight. `-force-d3d12` runs a build under 12; the pipeline
  library below is 12's only, so it is idle under 11.
- **Direct3D 12's pipeline library (T95, `PsoLibrary` plain in the core, `PsoLibraryKept`):** Unity keeps every pipeline
  state the game has drawn with in `dx12_pso_cache_lib.bin` in the game's temporary folder (`%TEMP%/anweather/Boat`),
  loads it at the start and saves it as the game quits, so it only grows. Grown over a week of builds to 35 MB (a whole
  bench round of one build makes 2.7 MB), its save at quit crashed in D3D12Core (`CLibrary::Serialize`, from
  `GfxDeviceD3D12`'s destructor; exit 3221225477): about one bench round in three, 15 quits in 16 under a debugger,
  none with a fresh library. A library born under another build (the marker `dx12_pso_cache_lib.build` beside it
  names the build it was born under) or past 16 MB is stale: the game says so in a `PSO LIBRARY` line and, as it
  quits, has a hidden PowerShell delete it once this process has gone, so the next start makes a fresh one; the tools
  delete a stale one before they start a build (`tools/lib/machine.mjs`, `clearStalePsoLibrary`). Since T99 the game does
  it itself for a player: a stale library found at the start (`BeforeSceneLoad`, before anything is drawn) is set aside
  as `dx12_pso_cache_lib.stale` and the game starts itself again with its own arguments and `-pso-started-again`, and
  ends that first run at once (`Process.Kill`, so Unity never saves the old library at its quit); the second run finds
  no library, makes a fresh one, and deletes the aside one. A `PSO LIBRARY stale (N MB), set aside: the game starts
  again without it` line ends the first run's log. Where the move or the start fails it falls back to the delete after
  the quit, as before. Not yet: the shaders warmed behind the loading screen, so the fresh library's first frames do
  not compile them (T99's second half). Unity's own switch for one file in place of the
  library (`-force-d3d12-single-pso-disk-cache`) is read only from the command line, not from `boot.config`.
- `FrameMeter` (`-bench <file>`: the views of `BenchViews.All`, 56 today, each in the weather it names; `glass` and `glass-night` hold the water glass, `CalmWater.held`) and `Cost` (each update's main-thread cost):
  `../../../../../tools/CLAUDE.md`, "Frame rate".

## Saves, settings and playtest notes

Code in `Assets/Boat/Scripts/Menu/` (`PauseMenu`, `HelmHud`) and `Scripts/World/Settings.cs`.
The save itself is `SaveGame`, in the core (`../Save/CLAUDE.md`); `PauseMenu` makes it and loads it.

### Saves (B16)

- `save.json`, from the menu's save and load; written on quitting; a backup
  kept. It holds the anchor and the crew's places among the rest.
- **Continue on launch (B445, the user's ruling of 2026-12-16):** a build started alone with a save loads it by itself
  once the ground where one was is solid, or at sea at once (`PauseMenu.Continuing`, `SavedStart`, Land/CLAUDE.md; a `SAVE continued on launch` line), so quitting saves the game the
  player had. **New game** (the menu, alone) is the only thing that starts a fresh world over a save: it asks once
  ("press again") and starts the game again with `-started-new`, whose world the next save or quit writes. The menu's
  Quit saves when the run has a save to keep (made, loaded or continued, `keeping`) or when there is no save yet; a game
  started with `-new-game` (every tool's start, `tools/lib/machine.mjs` `startGame`; `-continue` asks for the continue)
  and quit leaves the save as it was. The Editor never continues by itself.
- **The game keeps itself (#1730, `-keeps-itself`; `Menu/PauseMenuKeeping.cs`, `../Save/CLAUDE.md`):** every few minutes, beside
  `save.json`, only alone or as the host. The start goes on from the newest of them all; the menu's Load is one row
  while there is one save ("Load: as it was 4 minutes ago") and a page of them otherwise. Off in the Editor and in
  every tool's run (`-nothing-new`). A host who starts again finds each friend's place as they join, if it is within
  400 m of them. The log: `KEPT gathered in ...`, `KEPT written ...`, `RUN the one before did not end: ...`.
- **No save while a load is under way (B446):** `SaveNow` refuses ("Not saved: your game is still loading."), so the
  menu's Save and Quit and leaving the game write nothing until the load is done.
- **No save from a test scene (B447):** a scene with no wreck start (`Castaway`, so the city of bone's own scene from the
  Debug page) offers no Save, Load or New game and writes nothing ("Not saved: this test scene keeps no save.").
- `node tools/measure/play/save-guards.mjs` checks the four in a build and the load in the Editor.
- Leaving the game, however it is left, writes a save only once one has been made or loaded this run
  (`PauseMenu.keeping`; alone or the host): a first-time player who quits in the first minute gets no save they never
  asked for. Load asks once: a second press within three seconds loads. A game saved from the wrecked beginning, loaded
  into one that began aboard, is put wrecked first. The crew are told where to be after their machines have followed
  the raft's jump; one not in the save stays where the jump put them.
- **A friend's world is never saved over your own (B333):** once this machine has been crew in a session
  (`PauseMenu.FriendsWorld`), the menu's Save, its Quit and leaving the game write nothing, even after the host has
  gone; Save says "Not saved: this world is your friend's. Your own save is kept as it was." Loading your own save
  makes the world yours again. `make/net.mjs <folder> 70 local leave` checks it.
- Where (B45): the game is anweather's (`companyName`, and `com.anweather.boat` as the Mac's bundle identifier,
  in place of the Unity template's, which Punchy shares): the saves, the pace and the notes in
  `~/Library/Application Support/anweather/Boat` on the Mac and `%USERPROFILE%/AppData/LocalLow/anweather/Boat` on
  the PC; the settings in `~/Library/Preferences/com.anweather.boat.plist` and `HKCU\Software\anweather\Boat`.
  A build's first start (`OldSaves`, before the first scene) copies a save, the pace and the notes from the old
  `DefaultCompany/Boat` folder when the new one has no save (a `SAVES carried over` line in the log); the settings
  start afresh. `tools/lib/machine.mjs` reads the company and the identifier from `ProjectSettings.asset`.
- Versioned. What each version added:
  - 4: the pace (`weather-and-storms.md`);
  - 5: the broken mast, the spare, the gust and the new mast (B39,
    `../Land/CLAUDE.md`);
  - 6: loose things and pulled flax (`SaveGame.loose`, `SaveGame.pulls`; held things as
    lying where they are; `../Land/CLAUDE.md`);
  - 7: the woven sail (`raftCloth`, `loomSince`, `loomWoven`, a rolled sail's
    `moved`; an older save's rack begins weaving when loaded);
  - 9: the torches (`../Land/CLAUDE.md`);
  - 10: the sandcastle moulds (an older save leaves them where they lie; the
    heaps themselves are not saved, and a load clears them);
  - 13: each player's own raft (B182, `SaveGame.ownRafts`: its owner, which spare, where);
  - 14: the raft's rudder where its tiller was left (B191, `SaveGame.rudder`);
  - 15: which own raft you are aboard (B184, `SaveGame.aboardOwn`, and each of the crew's
    `CrewPlace.ownRaft`; -1 none): a load puts you back aboard it where you stood on its deck, as on the
    main raft (`node tools/measure/land/landing.mjs own`).
  - 16: the dock post each own raft is tied to and its line's length (B226, `SaveGame.OwnRaft.tiedTo`, -1
    none, and `tieLength`): a raft tied up when saved loads tied (`node tools/measure/land/landing.mjs tied`).
  - 17: the ship (B257): whether it is laid (`shipLaid`), where (`shipAt`, `shipTurn`), each mast's sail and sheet
    (`shipSets`, `shipSheets`, middle, fore, aft), its tie (`shipTiedTo`, `shipTieLength`), whether you are aboard it
    (`aboardShip`) and each of the crew (`CrewPlace.onShip`); an older save loads with the ship stowed
    (`OwnRafts.SaveShip`, `LoadShip`; `node tools/measure/land/landing.mjs ship`).
  - 18: the water aboard (B331): the raft's (`raftWater`), each own raft's (`OwnRaft.water`) and the ship's
    (`shipWater`), and the ship's sea anchor streamed (`shipConeOut`, its line out, 0 for none, and `shipCone`, the
    cone's place); a load puts each back after laying her (`BoatAfloat.Flood`, `BoatGear.StreamCone`); an older save reads as
    none. A ship tied to her mooring more than `OwnRaftPlan.BerthMovedPast` (3 m) from her pier's berth (0.0.11's saves
    had her at the old pile off the dock's head, 55 m from it) is laid again at the berth with her line to the post,
    as `LayShip` lays her (`OwnRaftPlan.LaidAgainAtBerth`); before B331 the gangway stretched to her, 44 m.
    `core/Tests/save-0.0.11-ship-at-pile.json` is such a save, made by `node tools/measure/boats/ship-save.mjs old
    <file>` (the Editor's own save folder, never the player's); `ship-save.mjs load-old <file>` loads it and prints
    her metres from her berth and the gangway's length, `ship-save.mjs water` saves and loads 20 m3 and the cone.
  - 19: every boat (B335): the canoe laid, where and turned (`canoeLaid`, `canoeAt`, `canoeTurn`, laid again by
    `CanoeYard.LaunchNow` and `BoatAfloat.LayAt`), each own raft's cloth, mast, sail, sheet, rudder and anchor (`OwnRaft.cloth`
    to `anchorOnBed`; an older save leaves them as the session had them), the ship's anchor (`shipAnchorOut`,
    `shipAnchorStone`, `shipAnchorOnBed`), which boats are lashed to which and by how many beams (`lashings`, lashed again
    by `BoatLashing.Lash`), and which boat you (`aboardBoat`), each of the crew (`CrewPlace.boat`) and each loose thing
    (`LooseSaved.boat`, "" the raft as before) is aboard, a boat named by her object's name (`PauseMenu.BoatKey`,
    `BoatOf`). A crew member the load finds in no save is put beside the host; one on a local network is known by a
    lasting number of its own (`Settings.PlayerNumber`, kept with the settings, shared as `NetSailor.LastingNumber`;
    "player N" in the save), where before it was "client N", which a new session numbers again. Online too since B440
    (`BoatPlan/CrewKeys`): a crew member's place and an own raft's owner are "player N" for the host and the joiner alike,
    the sign-in id (new every launch online) and the client number only for a player with no number; the host alone
    and hosting are one owner. A save written before is still read: a crew place under a sign-in id is found by it,
    the host's old raft key ("client 0") is the host's, and an owner who can never return owns nothing, so the bell
    brings that raft again (`OWN RAFT ... now no one's`). Two players across a restart: `node tools/make/net.mjs
    <folder> 80 online crewsave`, then `... 80 online crewload` (`Net/Runs/NetCrewTest`, each copy keeping its folder).
  - 20: the game's version that wrote it (B337, `game`, `Application.version`), for the line a refused newer save shows at the start ("Your save is from Boat 0.0.13, newer than this one (0.0.12)"); a save that will not read is set aside as `save.newer.json` or `save.unread.json`, never deleted (`../Save/CLAUDE.md`). At the start, once the island is ready, the menu opens with that line (`PauseMenu.Notice`); `-notice-picture <file>` pictures it 4 s later.
  - 21: the chance moment waiting and the budget's quiet (B289, `chance`: `ChanceShared`); an older save loads
    with none waiting. In play a trailed line's bite is one (B293, `Chances/ChancesInPlay`, `../Life/CLAUDE.md`).
  - 22: each boat's and building's patches (X17, `SaveGame.patches`: a thing's name, `PatchPack.SaveText` of its
    patches and its dials, `Patches.DialsRecord`); an older save, or a thing with none, loads all dry and unburnt
    (`PatchPack.Load` with no text; `../Patches/CLAUDE.md`).
  - 23: the crew's chart (H12, `SaveGame.chart`: `ChartSaved`'s text, `../Chart/CLAUDE.md`); an older save's is empty,
    a new chart. The menu fills it from `CrewChart.SaveText` and loads it with `CrewChart.Load` (H11).
  - 24: the islands' seed (`islandsSeed`, `Islands.seed`) and whether a great city was laid where it was saved
    (`cityLaid`, `CitiesInWorld.LaidHere`; C75). A load puts the islands and the sky on that seed
    (`CitiesInWorld.PutOnSeed`, as the sail-in does) and, when a city was laid, holds the player at where they stood
    until the city is laid round them again with its quay posts (`PauseMenu.AtTheCity`, up to `CityWaitedFor`, 120 s
    real; `SAVE at a city` in the log, since C79 with when its island rose and how long the city then took; while it waits
    `CitiesInWorld.Waited` lets the city be laid at 50 ms a frame, `CityScene.LoadingBudgetMs`, not 4), so the boats are
    put back alongside a laid quay and tied to its posts by number; an older save leaves the seed alone and loads as before. With the generated islands off at the load the
    seed is still put on, but no city is laid.
    **Arriving dark (C82, the user: "Dark screen, city's name"):** while it waits the screen is black with the city's name
    in the middle (`PauseMenu.Arriving`, the nearest great city to where the player stood, `CitiesInWorld.CityNear`, from
    the world's sites alone, so it shows from the load's first frame) and the world's sound at `ArrivingQuiet` (0.3) of
    the setting, so only the sea is heard, quietly; it lifts over `ArrivingLifts` (1.5 s of real time) once the city
    stands. **The city's island made ahead (C82):** of the wait (27.9 s by raft, 28.4 by ship before), 18.4 to 18.9 s is
    the island maker settling the city's island (its sites and the city's plan, `IslandMaker.Settle`, on its one worker;
    4.0 s in .NET, in Mono's build about 4.6 times as long), and it begins only once the load puts the world on the
    city's seed. So at the game's start, when the save on disk was made at a city (`PauseMenu.MakeTheSavedCityAhead`), the
    city's island is made on a worker of its own (`CitiesInWorld.Prepare`, `MadeIslands.Prepare`; held from being let go
    while far, `MadeIslands.held`, and not asked of the island maker's worker while it is made); a load after it is made
    waits only for the island's raising and the city (7.8 s). `SAVE at a city` now also says when the island was asked,
    shaped and made with its parts' seconds (`MadeIslands.TookSaid`), the island maker's worker's jobs meanwhile
    (`JobsSaid`, by world seed) and its ground's making (`RaisedIsland.makingFrom`).
  - **A save made ashore on an island farther off:** its land is raised 10 to 60 s after the start, so the picture is dark with *Your island is being made* and the
    player held where they stood until the land is solid there (`PauseMenu.OnceTheLandStands`, `HeldAshore` in Land, `CrewToCome.WaitsForTheLand`, five minutes at most; a
    friend put beside the host the same, a minute). Before, they fell into the sea, and from a hill they lost the place they had saved at.
  - 25: whether the home island was the grown one (C160, `homeGrown`, true in every save made now;
    every older save was made on the smaller one). A save from before C174 has
    each place it holds of a body in the world (the raft, the player, the crew ashore, the loose things not aboard, the
    raft's parts, the new mast, the own rafts, the ship, the canoe and their anchors and cone; `SaveGame.Lifted`) lifted
    by `HomeLift` (`../LandPlan/`) to `Clear` (0.5 m) above the ground it loads on, where that ground rose more than
    `Rose` above the ground it was made on and the place is under it; a place on the kept ground never moves, and a
    lifted loose thing is dropped (moved), not held still in the air (`PauseMenu.LiftOntoTheHome`, after `AtTheCity`;
    `SAVE made on ... places lifted` in the log). On the shape it was made on, nothing moves.
  - 26: the ice the players broke (W07, `ice`, `IceBreaks.Text`: each meteor's bite out of the ice wall and each piece of
    drifting ice it shattered, read back by `IceBreaks.Read` as the game loads; an older save's is none). The calvings'
    own bites are the seed's and the clock's and are not saved.
    `core/Tests.Integration.Save/OldSavesOnTheGrownHomeTests.cs`.
  - 27: the freak waves met (B292, `freakWaves`), so a reload brings no second one inside the hour; an older save
    loads with none.
  - 28: the ship's hatch battened (B417, `shipBattened`); an older save loads with it open (`../Save/CLAUDE.md`).
  - 29, 30 and 33: the ship's reef hole, the village canoe kept whole, the freak wave seen coming (`../Save/CLAUDE.md`).
  - 31: the bites that came to nothing since the last that took (#1341, `chance.bitesHarmless`, the bite's bag,
    `-chance-bag`); an older save's is 0 (`../Save/CLAUDE.md`).
  - 32: each boat's chafed sheets (B512, `chafedLines`, `ChafeSaved`: her name, the mast, the wear, parted, the knots), loaded
    by `ChafedSheets.Load` and sent to the crew; an older save's sheets are all whole.
  - 33: when a chance moment waiting settles and each boat's time in a great storm (B490; `../Save/CLAUDE.md`).
  - 34: the ice each boat carries and the drifting pieces cut (W24, `iceAboard`, `iceTaken`); an older save has none. Not yet filled or
    loaded by the menu.
  - 35: the freak wave coming (#1582): the sign it was foretold by (`freakWaves[].sign`) and the rogue waves running in the
    water (`rogues`), raised again after the load; an older save has none.
- **A loaded raft is laid on the sea as it is now** (B227, `PauseMenu.OnTheSeaNow`): a load puts the world's
  clock back but not the shared clock the waves run on, so the raft's saved height and tilt meet another
  wave. Over open water (the ground more than `OpenWaterUnder`, 1 m, below the sea) the raft is set afloat
  and level on the sea where it was saved, as an own raft is (`BoatAfloat.LayAt`); over the shallows it keeps
  its saved place. Before, a raft saved on a crest could be dropped a metre onto a trough, and the
  host was in the water a second later (`make/net.mjs <folder> 700 local moored`).
- The starting wind is saved as `SaveGame.Beginning.breeze`.
- `pace.json` beside the save holds the host's pace (`keep` on the debug
  panel).
- **A folder of its own (T73, `GameFolder`, `SaveFolder` plain in the core):** a run given `-save-folder <dir>` (or
  `BOAT_SAVE_FOLDER`) keeps its save, `pace.json`, notes and settings there (the settings as `settings.txt`, not in
  PlayerPrefs), and never carries old saves over; every tool gives one (`../../../../../tools/CLAUDE.md`, "On the PC
  and the Mac"). The Editor keeps its own in `unity/Builds/editor-saves`, never the player's folder; its settings
  stay in the Editor's PlayerPrefs. A player's build, given nothing, uses the folder and settings above.

### Settings (B14)

`Settings`, kept in PlayerPrefs. The sound level is 0.7 by default (the sound
meter mixes at it, `../Sound/CLAUDE.md`).

**Low in the module map (R14, D22):** `Settings` (`Settings.cs`) is the world's module: the plain values and
what loads, saves and resets them, with nothing of the drawing, so every module reads a setting without reaching
the menu. Pushing them to where they act (the listener's volume, the screen, the picture's scale and the clouds'
detail) is the menu's `SettingsApplied.Apply` (`SettingsApplied.cs`), called by `PauseMenu` after a change and by
the views (`ViewTaker`).

**The ladder for a slow graphics card (#1647):** two rows of the menu are "by itself" until the player sets them, "Edge smoothing"
(by itself, on, off: `EdgeSmoothing`) and "Picture size" (by itself, 100, 85, 75, 67% of each side: `PictureSizes`); what is set
stands for good, each by itself. By themselves both follow one ladder (`PictureRungs`, plain, `core/Tests.Sky/PictureRungsTests.cs`): four samples a pixel; one
sample and URP's edge filter (FXAA); then that at 85, 75 and 67%. A weak card (`CloudsChoice.LightOn`, every Apple one) begins on the second
rung, low detail at 75%, high detail and a detail given on the command line on the first. `PictureWatched` (Menu) asks
`PictureStepped` each frame: a rung down after 15 s on end over 22 ms of the card's own time (16 while the clouds are the full ones, which give way only after the last rung), a rung up after two minutes under
12 ms (under 6.5 for the samples, which nearly double an Apple card's frame), never in a session in which it came down. The rung a machine first grew to is kept with the card's name
(`Settings.PictureRung`, `PictureKeptFor`), one gone to since is for the session (`RungThisSession`), so the next start tries anew; another card begins anew, and so does a change of the detail. It watches only
in a player's own game (`GameFolder.PlayersOwn`): a tool's run has a folder of its own, so no measurement changes midway. A play build's start
files give a folder too, so they ask for it with `-picture-follows`.
**Before the first rung, one small step of the size alone** (`PictureAim`, Sky, plain; `PictureAimed.Now`, for the session): the card held to the
screen's own rate up to 120 a second. Three seconds on end in which it took longer bring the picture to 85% of each side with the
samples as they are; a whole minute in which the whole one would have fitted with room brings it back
(told from the card's own time made 1.15 times longer, the most the whole one was measured to cost more; a minute, so that a cheap side of a dear place does not). At 3840x2160 96, 92 and 88% save nothing that can be
measured (spreading the picture costs what the fewer dots save), and 85% some 0.4 ms of 8. Drawn only while the view turns
fast, so who stands and looks sees no step; a size left again within a minute is not tried for two, then four. Only after the smallest
does the ladder go on.
The log says each rung (`PICTURE drawn at`) and what is drawn (`EDGES smoothed`); the menu says "by itself: lighter" and why. Under 100 URP spreads the picture plainly
(`Auto`): its FSR filter sharpened it until 2027-01-01, which put grit and hard dark lines on the sea at 3840x2160 and saved nothing. OnGUI (the menu, the ring, the marks) is drawn after, at the screen's size.
A strong card (`CloudsChoice.BeginsWhole`: its own memory, 11 GB of it or more) begins with the whole picture and its samples at every start. On any other
machine that has never chosen, `PictureGrows` comes first: it begins at 67% and grows within seconds to what the card carries, each step drawn
as the view turns or after 6 s; `-picture-grows` lets a tool's run, with a folder of its own, do so too.

**The next step for middle detail, measured and not taken yet (2026-12-24, the build of 0a916079a, RTX 4080 SUPER, 2560x1440, the card's milliseconds a picture at a fair sea):** four
samples and the full clouds 7.7; the edge filter and the light clouds at the same whole size 3.1; at 67% 2.5; 0.0.13 took 2.9. So on a strong card it is the samples and the full
clouds that cost, and the picture's size hardly. The edge filter and the light clouds for every card at middle, whole size, and the samples and the full clouds for high, would bring middle
to what 0.0.13 cost with nothing smaller; what one sees of it is to be judged beside each other at full size first. At frames this short the card's number holds some waiting for the
processor's draws; compare only runs of the same views, and none beside a page that draws in a browser (it took 15 to 28% of the card for hours).

**Low detail (#1647)** draws the light clouds, 75% of each side, four layers of grass out to 16 m, half the far sea's waves, no soft shade in
corners and two rings of the sun's shadow for four, at seven tenths of their reach and half their picture's side (`ShadeByDetail`, Menu). Middle detail goes without the first two alone (`ShadeChoice`), and `-shade-light` does so at high.
Whatever has a plainer form takes it at 0.55 of the distance (`StandIns.To`, `Settings.LowDetail`: plants, trees, small things, boats,
houses and their shade); two of a village's people are whole bodies for ten, and those past 14 m throw no shade (`CrowdCost`). A build holds no shader without the soft shade (URP strips
them: every renderer has it), so switching URP's feature off alone would lose the materials; the shaders are handed a white picture.

**What counts pixels:** `_ScreenParams` and a camera's `pixelHeight` are the screen's; the picture's own are `_ScaledScreenParams`
or `_ScreenSize` in a shader and `PictureDrawn.Rows(camera)` in C#. A thing that must be so many pixels wide not to
twinkle asks the picture's; `WorldToScreenPoint` with OnGUI wants the screen's.

### Playtest notes

In a build, F10 saves a picture of the view and a line of where it was and
what was going on (`PlaytestNote`): `notes.txt` and a png each, in
`%USERPROFILE%/AppData/LocalLow/anweather/Boat/notes` on the PC and
`~/Library/Application Support/anweather/Boat/notes` on the Mac. Read the
lines first; open a picture only where a line doesn't say enough.

### Checks

- `node tools/make/net.mjs <folder> 50 local save`: the host saves with the joiner
  ashore, skips to the open sea and loads, and prints where the joiner is on
  each machine (B16; the joiner is held still with `-net-test-still`: an
  unscripted one ran down the beach by itself).
- `node tools/measure/land/landing.mjs save`, `tools/measure/land/flax.mjs`, `tools/measure/land/loom.mjs` and
  `tools/measure/weather/pace.mjs save` each save and load what they made.

## The hand with the purse (#1563)

`Sailor.PurseHand` (-1 none) and `PurseReach` are the trade's to set: that hand is laid by `People/OpenPalm` (`RobotBody.OpensPalm`), is no arm held up (`FreeHands.Without`)
and takes hold of no handle. `Hips` and `Palm` say where a body's hip and palm are, for this player (`IHere`) and a friend (`IShared`).

## Under a wing of sailcloth (brief 412)

`SailorWing.cs`, a way of being (5): `Wing/WingHeld.Mine` is the flight; the move keys are the bar and the lean, the look leans a little, one hand closed is off the bar. The eyes are the flight's (`WingFlight.Eyes`: they lean with
it, and wholly within a cloud), one's own body hangs `WingSeen.BodyAhead` before them so that the arms reach the bar. `SailorStates.UnderAWing` (5) tells friends. With a wing carried (`WingHeld.Carries`) both hands are full.
