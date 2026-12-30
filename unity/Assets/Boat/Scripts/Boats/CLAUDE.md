# Boats and sailing

Code in `Assets/Boat/Scripts/Boats/`. Boats are boat stats sailed by one
model (D4, `docs/design/adr/0004-boats-are-designs-sailed-by-one-model.md`) and made
of parts (D9, `docs/design/adr/0009-boats-are-made-of-parts.md`).

The boats' plain plans (`BoatDesign`, `HullPlan`, `HullShape`, `HullWater`, `Fin`, `BoatWeight`, `ShipPlan`, `LashPlan`,
`OwnRaftPlan`, `Grip`, `Grips`, `SailCloth`, `ISharedBoat`) are in `Scripts/BoatPlan/`, an assembly of their own below the land
(`Boat.BoatPlan`, R20). `Boat` wears the land's face (`ILandBoat`, `Scripts/Land/LandFaces.cs`).

## As a module (R25)

- **Is:** `Boat.Boats` (R21): the boats in play and the ship's own files: `Boat`, the hull, sail, oars, rudder, anchor, the
  bilge, the lashing, the own rafts, the ship's parts, walk, climb, oars and look. Not their plain plans (`../BoatPlan/`), the
  land (`../Land/`, which meets every boat through `LandFaces`) or the player (the boats ask the crew's face, below).
- **Asked from outside (#1789):** `OwnRafts.TheShip`, `ShipAfloat`, `TheStory`, `LaidNow` (null when there is none), `BoatAfloat.LayAt` (any boat laid on the sea at a place), `RaftSaved` (what a save keeps of the raft).
- **Faces:** it wears the land's (`ILandBoat`); its own for the crew are `ICrew`, `ICrewMember`, `IBoards`, and `Crews` in
  `Boat.World`. It names nothing of the game's assembly (0 upward crossings, R20). **May reference:** `Boat.World`, `Boat.Faces`, `Boat.People`, `Boat.Frame`, `Boat.Chances`, `Boat.Light`, `Boat.Fire`, `Boat.Climate`,
  `Materials`, `LandPlan`, `Save`, `Sky`, `Air`, `Far`, `Sea`, `Ice`, `Look`, `Land`, `Patches`, `BoatPlan`, `Kit` and `KitDrawn` (the parts every boat is drawn from: `BuiltParts`, `PartsMesh`, `PartsDrawn`, R41); no package (its `.asmdef`, held to
  `tools/work/modules.txt` by the lint).
- **Shaders:** `Shaders/`: `Sail.shader` with `SailSeeThrough.hlsl` and `SailCloth.hlsl` (the cloth's panels, C180; it includes the material library's `KitPatches.hlsl`),
  `HullMask.shader`. **Tests:** `core/Tests.Boats/` (the small rules a player would notice broken, quick: `LinesAndAnchorsTests`, `BlowsTests`, `CrewAtWorkTests`, `AfloatAndLadenTests`, `AboardAndInHarmTests`, `KeelAndHullTests`) and the ship's `core/Tests.Ship/`; `GripsTests`, `SeaAndHullTests` and `SplitMastsTests` among them (the Editor's until #1548); its Unity tests in `Tests/`, its own test assembly `Boat.Boats.Tests` (R26): `BoatRideTests`, `HullHoleMarkTests`, `HullsAheadTests`, `LoomTests`, `MadeSeaTests` (R27: in an empty
  scene the raft handed a flat sea at 12 m with a fresh wind floats on it and sails 86 m in 30 s; `Boat.theSea`, `Hull.theSea`). **Scene part:** `Editor/`: `BoatsPart`, `BoatPhysicsPart`, `OwnRaftsPart`, `BoatWorkbenchPart`, in `Boat.Parts` by
  `Editor/Boat.Parts.asmref` (the network's boats' part, `NetBoatsPart`, stays with the network: it names `NetBoat`).
- **Prove a change:** `node tools/check/picked.mjs <base> --run`, `node tools/work/lint.mjs`, `node tools/make/compile.mjs
  build`; `node tools/check/sailing.mjs`; the quick scripted run's hash; two players with the ship.
- **Gotchas:** the boats set the physics step by `GameClock.PhysicsStep` (the analyzers refuse Unity's `Time` here); code
  above that casts an `ILandBoat` back to `Boat` (`PauseMenu`, `NetSaveBoatsTest`) is fine, the boats never cast up.

## Somebody seated in a dugout (`Seated/`, brief 583)

- `FisherBody` lays one of the game's people (`SeaFolk`, from `Resources/Sea fisher.bytes`) on a dugout's thwart with a line over the side and a staff with a lamp, by the villages' acts, as corners in the boat's metres; `SeatedNow` is what they do at a moment. Plain sums, laid on a worker.
  `../Crossing/` says when and draws it (the fisher at anchor, `-sea-on-the-way`). It is here and not there because this module already uses the people. Tests: `SeaRocksTests` (`core/Tests.Crossing`).

## The crew's face (R10, D22)

The boats and the land never name the player's classes (`Sailor`, `NetSailor`, `Hurry`, `Rest`, `ThirdPerson`,
`Helm`); they ask faces the player and the network's sailor are:

- `ICrew` (each physics step's hands) and `ICrewMember` (`Seated`), in `ICrew.cs`: a boat's `Crew` list; a boat
  hurries its hands' work only when every member is seated (`BoatRowing.CrewSeated`).
- `Crews` (`Scripts/Faces/Crews.cs`, the faces' module, so the land may ask it too): `Crews.Here`, the player on
  this machine (`IHere`: where its body is, aboard, hanging on, diving, swimming, in the air, the hand closed, the
  hands empty, its reach, what it points at as `LooseAt`), set with `Sailor.Mine`; `Crews.Shared`, every player's
  networked sailor in the session (`IShared`: spawned, owned, the host's, its feet, its key for its own raft, asking
  the host for a raft, sharing a footprint), kept beside `NetSailor.All`. `Crews.Alive` is Unity's null for a face.
- `IBoards` (`Board(Boat)`): what `OwnRafts` puts aboard a raft it gives.
- `Handle.HeldBy` is an `ICrew`.
- The plain sums a boat shares with the player are `CrewSums` (in the core): the kneeling height, the deck's floor
  for a design (`Boat.Floor`), the hands falling behind a hurried world, a line's cut through a sail's grid; `Rest`,
  `Hurry`, `ThirdPerson` and `Sailor.Floor` give the same numbers from it.
- `Castaway`, `LooseThings`, `Sandcastles`, `VillageMast` and `WashUp` reach the player through the land's own face,
  `LandCrew` (R20): what they ask is wider, the weariness, the sinking, a carried thing in each hand.

## The parts

- `BoatDesign`: a boat's stats. `HullPlan`: its hull's shell as numbers (in the core); `HullShape`: the meshes made from it.
- `Hull`: the water on the hull, slamming too; its sums are `HullWater`'s (plain, in the core).
  `Bilge`: the water in it (plain, in the core). The water's velocity it and the rudder push
  against is the waves' real orbit, not the drawn surface's sharpened one (B112,
  `../../../../docs/sea-and-waves.md`).
- The sail, the oars and the rudder.
- `Boat` puts them together. **Since R28 it is a thin component** (`Boat.cs`, about 330 lines; 2,222 before, its public
  members 158 by reflection before and 55 after): its design, materials and helm fields (all its serialized fields, as
  they were), its step and the step's parts (`Sail`, `SailOf`, `Oars`, `Rudder`, `Bilge`, `Anchor`, `Motor`,
  `SeaAnchor`), its body, hull, root and craft, crew, cargo and handles, stowing, news, and the Unity messages, each
  handing its work to the parts in the order it always ran. Callers name the part they use (`boat.Afloat.TiedTo`,
  `boat.Rig.MastBroken`); the land still meets every boat through `ILandBoat`, which `Boat` wears by handing on to them.
  Each part is a plain class made once by the boat (`Boat.Afloat` and the rest), reading the boat's own `theSea` and
  `theSky`:

  | Part | File | What it holds |
  |---|---|---|
  | `Afloat` | `BoatAfloat.cs` | the hull afloat: the body set up and weighed, laid on the sea, resting and riding the swell (`Settle`, `Stir`, `Ride`), waiting for a river that is not laid (`Waits`), shoves, the mooring (`TiedTo`, `MakeFast`, `ShowTie`, `HeldBy`, `Alongside`), the flight and slam, the ground's touch and strikes |
  | `Lashing` | `BoatLashing.cs` | `BoatLashing.Lash`, the beams and their load, a lashed boat's held body and keel |
  | `Rig` | `BoatRig.cs` | the mast broken and stepped, the cloth fitted, each sail drawn (its sums `SailShape`, plain, in the core), the other masts' rigs, the sheets drawn, the pennant and its wind, the sail's cut of a line, the mast in the way; each sail's shape and measures in `BoatSails.cs`, a mast as drawn in `MastDrawn.cs`, the sheets and halyards in `BoatSheets.cs`, the pennant in `BoatPennant.cs` |
  | `Rowing` | `BoatRowing.cs` | the oars laid and drawn sweeping, the rowing place (`Place`, `OarOn`), the hands' work shown falling behind a hurried world (`ShownStroke`, `BailDip`) |
  | `Helm` | `BoatHelm.cs` | the crew's orders: the helm's sail wanted and the oar place's stroke heard (`WheelOrders`), the cast-off, the course held, a hand's trim, the peg |
  | `Sharing` | `BoatSharing.cs` | the network's face (`Shared`), a jump sent, the peg asked, and what a copy is shown: the mast, the cone, the peg, the order, the lashing |
  | `Look` | `BoatLook.cs` | the hull or the raft's logs and cross beams (their sums `RaftCrossBeams`, plain, in the core), the lid, the deck, the water in her drawn, the rudder drawn |
  | `Gear` | `BoatGear.cs` | the handles laid with their looks, where a hand holds each (`GripLine`; a raft's oar along the drawn loom, `RaftParts.OarHeld`), the spare spar, the anchor, the cone and the painter drawn on their lines; the handles are laid by `BoatHandlesLaid.cs`, a method a handle, and the anchor's, the cone's and the painter's lines drawn by `BoatLines.cs` |
- `Motor`: the test's motor, on the motor canoe only.
- `Beam`, `BoatLashing.Lash`: boats lashed into one craft with beams;
  `LashedAtStart` for the outrigger canoe (D9). Where a lashed hull and its beams sit is `LashPlan` (plain, in the
  core): the core's canoe carries the same outrigger (`CoreBoat.Lash`, `Outrigger()`: a second `HullWater` pushing
  the one body at the float's place through `LashedBody`, its weight and the booms' in `BoatWeight`, the booms'
  load as `BoatLashing.Strain` has it). **The village canoe has an outrigger** (B200): `BoatDesign.Float` 2 m out to port
  on two booms (`LashPlan.OutriggerAt`, `OutriggerBooms`), lashed at the start before the canoe stows
  (`LashedAtStart` runs first); a lashed hull is stowed with its craft (`Boat.Stowed`), and stowing a boat stills every hull under it (C40: before, the stowed canoe's outrigger float went on stepping its water forces, about 1 ms a frame). In still water it comes
  back from 60 degrees of heel either way, where the bare dugout goes over at 70 (`OutriggerTests`, core). The float is
  `awash` like the raft but has no sail, so it is never `IsTheRaft` (tools find the raft by `IsTheRaft`, never by
  `design.awash`). A jump (`LayOnSeaAgain`, `Castaway`'s placing: `BoatAfloat.Jumped`) and a body held kinematic put no
  load on the beams (they settle again); a snapped beam logs a `BEAM` line.
- **The canoe's roll, core beside play (B202):** `node tools/measure/boats/canoe-roll.mjs` (Play mode) holds the village canoe,
  seated, its sail down, at each heading to the swell for 40 s, the wind's waves stilled and at level 2.5;
  `node tools/check/sailing.mjs roll` prints the core's lines for the same (and the bare dugout's). With the outrigger the
  two agree within a degree typical (rms) and a few at worst. Since breaking crests come aboard (B286, in play B309) she ships water at level 2.5 with nobody bailing, and carried from heading to heading it put her over at one heading (the core abeam, play on the bow): the core empties her at each heading (`QuickRun.Feels`, `emptied`; B316) and says the water she took (`SaidWet`), and so does `canoe-roll.mjs` (its lines end with the water in her before she was emptied, the most while held, and when she went over). On 2026-11-25, two runs in play beside the core: stilled within 0.15 degree rms at every heading; at 2.5 the second run 0.8 to 1.3 apart at each (play 6.67, 5.80, 3.73, 5.68, 5.49 ahead to astern; the core 5.40, 4.91, 4.75, 4.92, 6.38), the first the same but on the quarter, where play filled (0.80 m3) and went over. `canoe-roll.mjs --astern 6`: held stern to the sea from a fresh start at 2.5, over within 40 s in 1 of 6 (the core 3 of 6). Since B323 less pours in at that wind: `node tools/check/sailing.mjs crests` (`QuickRun.HeldInACrossing`) holds the dugout and the village canoe at each heading for 3 minutes from six fresh starts, at 2.5 with nobody bailing and at 3 with one bailing. In play on 2026-11-25 after B323 (`canoe-roll.mjs`): at 2.5 the village canoe rolled 4.4 to 6.2 degrees rms over 40 s at the five headings (the stilled sea 3.3 to 3.6), the most water while held 0.064 m3; held stern to the sea, over in 0 of 6 (1 of 6 before); held 3 minutes at each heading with nobody bailing (`--seconds 180`), never over, 0.084 m3 at most (a tenth of her 0.8 m3 hold).
- **The ship's harpoon gun (B297):** `HarpoonGun` (BoatPlan, plain, in the core) flies a 5 kg harpoon at 40 m/s from
  the muzzle by `Throwing`'s fixed step (gravity only, so it lands where `Throwing.Lands` says; held by its 60 m line
  past that), holds in what a step's segment strikes (a body: `Held`; fast ground: a still point), and pulls with its
  line as the anchor's does, a damped spring past 60 m scaled by the two bodies' shared mass (`SharedMass`), at the bow
  on the ship and the struck point on the other; `Cut` ends the pull, `Wind` loads it again in 10 s. `BoatHarpoon`
  (Boats, `boat.Harpoon`, ship only: `BoatHandlesLaid` under `Design.wheel`) is the swivel on her fore deck
  (`Swivel`), turned by its holder's look within 110 degrees each side, 25 down and 40 up; `Step` runs after her
  step in `Boat.FixedUpdate` on the host with `boat.forces`, its strikes a ray along each flight step that skips her
  own craft and anyone's body, rousing a resting boat struck; `Show` in `LateUpdate` draws the gun, the harpoon and
  the line. The hands: `Grip.HarpoonGun` held aims it and winds it while empty; the other hand closing (opened first
  after the take, `triggerHeld`) fires it, or cuts a line out. A joiner's aim, trigger and winding go to the host
  (`ISharedBoat.AskHarpoon`, `HarpoonAsk`); NetBoat shares the harpoon's place and state and the aim. Play:
  `node tools/measure/boats/harpoon.mjs [--film <folder>]`; two players (the joiner fires it, the host flies it, both
  copies wound back to loaded by the joiner's hold): `node tools/make/net.mjs <folder> 110 local harpoon`
  (`Net/Runs/NetHarpoonTest`); core: `HarpoonGunTests`.
- `Anchor`: a stone on a 36 m line at the bow, worked by a hand on the line.
  It lies on the bed where the line reaches it, holds best with three depths
  of line out (a third of its grip on a line straight down), and drags past what it holds, along the bed toward the
  boat; dragged into water deeper than its line it hangs. The line runs out freely but comes in only as slack is there
  to take (the crew hauls the boat up to its anchor; hauling never lifts her pull), and the stone breaks out once the
  line is up and down (within 0.6 m of the depth). Lengths in metres, the pull and `Holds` in newtons.
- **A stone that drags says so (#1697):** `AnchorSign` (plain, `core/Tests.Boats/AnchorDragsTests`; `boat.Gear.StoneSays`, stepped
  each frame on every machine) reads nothing but where the stone lies, so a friend's copy needs nothing sent: `Scrape` (how hard it
  slides on the bed just now) is heard at the bow as the stone's grumble and the post's groan (`DeedRecipes.StoneDrags`, to 60 m)
  and seen as a shiver of the line; `Adrift` (over 1 m gone lately) stops a hurry (`Hurry.Why.Adrift`) and passing time
  (`PassingTime.Why.Adrift`), so whoever sleeps wakes to it. A stone that lies still gives none of it.
- **Left ashore (#1694):** run up on the sand an empty raft has only her bow aground, and on a beach steeper than 1 in 6 the wash
  takes about half of them, most within minutes; with her stone let go at her bow first (a hand on the line, half a second) none
  in 240 went (`docs/research/experiments/1694-is-she-still-there/README.md`). **`-left-safe` (off):** `RaftAshore` (plain,
  `RaftAshoreTests`): the crew's raft afloat, empty, held by nothing and 500 m from everyone for a minute with the whole crew
  ashore is found high on the sand of the island they are on, on the side she went (`OwnRafts.LostRaft`, the host's).
- **On the sand (#1705, `-pulled-up`, off, on `-all-new`'s list):** `PulledUp` (plain, `core/Tests.Boats/PulledUpTests`) is the
  whole rule: the tugs of a heave, when it is enough (her lower end `Clear` over the sea's level, or `DrySand` of beach below
  her, or as high as a flat cay goes), the knock and slip of one half in the water (`WarnsFor`, `WarnsWaves`), and when one alone
  sets off round the island. `RaftRound` lays the way: outside the breakers to sand that can be walked to, at most 8 minutes.
  `BoatOnSand` (`boat.OnSand`) runs both on her runner: heaved, pulled up or going round, her body is kinematic and her hull's
  water off (`Afloat.Resting` is true; `Afloat.Settled` is the berth's rest alone); else its push is added to the physics. Hands reach
  her by `Take`, a friend's from `NetSailor.heaves`. Friends and a new runner read it from `BoatKeepings` (`sand` and three counts,
  each a sound); saved as `raftSand` and each own raft's `sand` (version 37). Never taken on the waking cay (`OnTheWakingCay`). A
  stone on sand no deeper than `DugIn` does not drag; while hands heave her it comes along. Anything that lays her somewhere else must
  call `Afloat.Jumped`, which forgets it. Measured: `docs/research/experiments/1705-pulled-up/README.md`.
- `Bilge` (m3): water comes in over each stretch of gunwale under the sea as over a sharp-crested weir
  (Q = Cd (2/3) sqrt(2g) b h^1.5, Cd 0.62) and through the seams, and goes out a bucket at a time on a steady stroke
  (D2), never a puddle; capsized, it pours out. For 3 s after a boat is put in the water (or put back) nothing counts as
  shipped: it bobs down before it floats. The water's middle runs to the hull's low point (the section near an ellipse,
  so it climbs the low side as a weight hung from the gunwale would swing: a little water makes a boat tippier), at its
  own sloshing rate, against gravity less the boat's acceleration. `holed` is litres a second, added by `Boat.Strike`.
- The rudder (or a steering oar) turns a boat only with water flowing past it: a boat needs way on to steer, and at a
  standstill you row. A sail nobody holds the sheet of (`Sail.Spilled`) stays set but luffs and drives nothing; with nobody aboard it flaps down the wind with a tenth of its area (`Sail.Flaps`) and the wind finds her hull whole, so a boat left with her sail up goes sooner than with it down (#1698); a
  lowered square sail's yard stays across the boat, never fore and aft. `Sail`'s angles are degrees, + to starboard
  (`sheet` from the centreline, `AngleOfAttack` 0 luffing), `set` 1 full to 0 furled, `ApparentWind` local m/s, `Force`
  world newtons; `Motor.throttle` and `Oars` -1 astern to 1 ahead, the rudder's angle + turning the bow to starboard. A crew's `ICrew.Place` is where its weight
  acts (B27). A new lashing (`Beam.Age`) settles a moment before it takes load, as the two hulls come together.
- What a hand holds on a boat is a `Handle` (D7, `../Play/CLAUDE.md`). A carved boat's oars are paddles (`Handle.paddle`, B155):
  the same push, named so in the debug panel.
- **The raft's look from kit parts (C175, the user: "the steering post and rowing oars on the raft are floating"):**
  `RaftParts` (plain, `core/Tests.Boats/RaftPartsTests.cs`) lays her in building-kit parts (`BuiltParts`, the kit's) that
  `ShipMesh.Build` gathers and `PartsDrawn` draws (both the kit's since R41: `PartsMesh`, `Kit/Drawn/PartsDrawn`): six hewn logs (`Shape.Hewn`: a little bowed and lumpy, of a few thicknesses and lengths, the middle
  ones longest, both ends axe-cut to a blunt point with the pale cut wood showing); each cross beam a log lashed to every
  log it lies on in rope (`Shape.Torus`, a turn of rope with its twist): four turns round the beam, three round the log
  each side, and two frapping turns crossing over the beam; lashings round a timber in strands (`RaftParts.Lashed`);
  the oars, steering oar, tiller and pins in the logs' own wood, each oar a grip, a tapered loom and a shaped blade
  (`Shape.Blade`); the anchor stone in a rope sling;
  each oar on a chock across her two outer logs between two thole pins with a grommet over them, its shaft's line
  through its pivot and its blade upright; the steering oar's loom between two pins on a chock across her stern with
  the tiller lashed on; the mast through a lashed partner; the seat a plank on two runners; the anchor's post, coil and
  stone, the painter's coil, the horn and the spare spar laid on the logs' surface (`Raft.Top`, `RestAt`). Only her
  look moved: her hull sums, handles' places (but the gear laid on her, a few centimetres down) and the cross beams'
  sums for the feet are as they were. The ship keeps hers (C177).
- **The raft made a home (#1656, `-raft-made`, off):** `RaftSteps` (her eight steps and the keepsakes as data: earned, use, room, what
  each leaves free), `RaftKeeps` (what must stay free, read from the raft's own sums), `RaftSea` (weed, barnacles, fish, the mat, what a
  sea takes: only what is loose, after it has slid), `RaftMade` (her drawn, through `RaftSkins`, a file a thing: `RaftMadeSides`, `RaftMadeShelter`, `RaftMadeStores`, `RaftMadeLamp`, `RaftMadeGifts`, `RaftMadeGrowth`, `RaftSailMark`; `Over` is what is laid on the game's raft)
  are plain, in `core/Tests.Boats/RaftMadeTests.cs`; `RaftMadeShown` draws it in play in place of the
  raft's own logs, every step at once or as many as a script asks (`Redraw`); `RaftLamp` lights the deck from dusk to dawn and gives the glass its glow; with `-dark-nights` it hangs apart and swings (`LampSwing`), one cone with one shadow (`LampLight`), its light in the sea (`Sea/SeaLamp`) and a point from afar (`Sea/OverTheSeas`): `docs/design/studies/a-night-at-sea/`;
  `RaftMark` draws the crew's mark once into a picture the size of the sail, which `SailCloth.hlsl` soaks into the cloth (`_SailMark`). Nothing taller
  than 0.42 m can stand at her bow: the sail's foot sweeps it. Pictures in play: `tools/measure/boats/raft-made.mjs`. Study: `docs/design/studies/raft-made/README.md`.
- **The carved boats' fittings from kit parts (C176, the user: "some of the wood planks on edges of boat are jagged and
  not cut clean"):** `SmallBoatParts` (plain, `core/Tests.Boats/SmallBoatPartsTests.cs`) caps each gunwale of the village
  canoe and the dugout (her hull in the kit's hewn log wood, grain along her; the inside of her hollow in adzed wood, `KitLook.Adzed`, its own part of her hull's mesh, `BoatLook.WetBelow`) with a pale worn rail along her sheer from end to end and a carved cap over each end; two thwarts lashed
  across her; each paddle between two thole pins lashed to her rail with a grommet over them, and the steering oar
  (`RaftParts`' oar, as the raft's) between pins over her stern with the tiller lashed on; the outrigger's float a hewn
  log; the booms logs lashed in rope turns at the gunwale and the float (`BoatLashing.AddBeam`); the mast and yard in
  pole; the gear laid on her hollow (`SmallBoatParts.RestIn`), the anchor stone dark and wet in its sling (the raft's too), her
  bailer a lashed clay jar (`SmallBoatParts.Jar`). Her hull and sums unchanged.
  The motor canoe has the rails and thwarts and keeps its motor. Views: `tools/views/near/c176-canoe-views.txt` (the
  place `canoe:<x>,<y>,<z>`, the village canoe launched off her yard, in her frame).
- **The ship, round two (C178, the curator on C177's sheet: "her planking reads as red brick"):** her hull's planks, keel,
  stem and sternpost are the kit's tarred look, now a weathered dark oak (`Swatches`' tarred `(0.22, 0.16, 0.105)`, the cities'
  tarred kept as it was by `CityLooks`' ratio), painted by `Paint.HullPlankAt` (1024 square: grain along each strake,
  pitch-caulked seams and butts, trenails every `HullTrenailsEvery` of a plank's length, salt and bleaching, a few strakes
  of their own shade); the hull's faces shaded smooth across her plank pieces (`PartsMesh.Smooth`, the kit's, faces meeting within
  `SmoothWithin` degrees share a normal: the 1 m pieces each lit flat read as bricks); her wales prouder (`WaleProud` 0.1);
  a twisted plank's faces 2 by 2 (`TwistSteps`). The sea's cut-out is the planks' middle (half `StrakeThick` inside her
  skin), 256 along her and filtered, so her bow at the waterline is clean (it stepped in a grey zigzag).
  `StoresAboard` (plain, `core/Tests.Boats/StoresAboardTests.cs`) furnishes her: sea chests, a table with stools in her
  cabin, a table and benches in her stern room, casks, sacks, a mess table, rope coils, chests and rolled hammocks on her
  lower deck, water casks and coils on her main deck; the beds' blankets folded in woven cloth with a turned-down sheet;
  on her rigging, deadeyes and lanyards at each ladder's foot, a block under each yardarm and lashings where a yard
  crosses its mast. Drawn only (no wall or floor). Views: `tools/views/near/c178-ship-views.txt`.
- **The ship, round three (C178, the curator: "the hull's inside walls still read as red brick"):** inside her stern room,
  cabin and lower deck her planking is lined with a ceiling of oak boards (`Kind.Ceiling`, the kit's fresh plank,
  `CeilingThick` inside each strake, wale and castle plank, clipped at the deck above: `KitShipHull.Lined`, `LinedTo`), with
  dark frames standing on it (`Kind.Frame`, tarred, `RibWide` by `RibProud`, between the oar ports below and between the
  portholes above: `Ribs`, `InsideFace`). Her chests are three boards with iron straps over the lid, iron corners and
  hasps (`Kind.Strap`, the kit's dark), the lid weathered; her casks' hoops iron; her tables three worn boards on trestle
  ends with cleats, her benches on dark feet with a stretcher. Her anchor stone, post and line are dressed as the small
  boats' (wet stone in a rope sling; they stand in her cabin, `AnchorPostForward`). The triangle budget is 68,000
  (60,000 before; about 66,600 now). Views: `tools/views/near/c178-r3-views.txt`.
- **The castaway's wreck from kit parts (C176):** `WreckParts` (plain, the kit's since R41: `Scripts/Kit/`,
  `core/Tests.Kit/WreckPartsTests.cs`), drawn by the land itself (`Castaway`, through `PartsDrawn`; before R41 it asked the
  boats through `ILandBoats`): the beach's
  logs and the frame's logs and cross beams hewn with pale axe-cut ends (the primitives kept for their colliders and the
  loose things' sums, their own renderer taken away), the frame's beams lashed to its two outer logs in rope turns, the
  wreck's planks cut square at one end and broken into splinters at the other, the mast's sail rolled and lashed round its
  spar. Views: `tools/views/near/c176-wreck-views.txt` (the place `castaway:<x>,<y>,<z>,<lookx>,<lookz>` starts the castaway's
  beginning in the Editor and sets the eye in the frame site's turn).
- **The carried things from kit parts (B237):** `CarriedParts` (plain, the kit's since R41: `Scripts/Kit/`,
  `core/Tests.Kit/CarriedPartsTests.cs`), drawn by the land itself (`LooseThings`, `Castaway`, through `PartsDrawn`; a timber
  log is `WreckParts.Log`): a bundle of flax as
  nine leaves of a few lengths tied twice, a lump of resin as two lumps run together, a rolled sail (old or woven) tied three
  times, the wreck's strip of sailcloth as cloth on its spar. Their colliders, masses and holds are as before (`LooseThings`: the
  root keeps its box or capsule, the look a child; since R41 drawn whether or not the land's faces are filled).
  `node tools/measure/land/kit.mjs` now fails on any drawn bare shape in the boats and carried things (168 hidden ones, a plain
  hull or a kept collider, are counted apart); `kit-shots.mjs <folder> carried` pictures them on the dock's head.
- **The rowing place (B318, the user: "it's hard to grab them both"):** every boat with oars (the raft, the canoes, the
  ship) has one more handle, `Grip.Rowing`, laid by `BoatHandlesLaid` between its two oars' grips at the oars' place
  (`BoatRowing.Place`; on a raft a small seat beside it, `BoatRowing.SeatAft`). One hand closing on it takes both oars at once,
  the port oar in the left hand and the starboard in the right (`Sailor.TakeTheOars`, only with both hands empty and
  both oars free), and the hands row as before; the oars stay held while that one hand stays closed
  (`Sailor.OarsTakenBy`, `AtTheOars`), and opening it lets both go. One oar alone is still taken by looking at it.
  Before, every boat (the ship too: her two grips at the rail amidships; the three rowing places on her lower deck are
  room in her plan, with nothing there to take) was rowed by taking each oar or paddle with its own hand, looking at each.
  `node tools/measure/boats/rowing-place.mjs [--times 10] [--old] [--film <folder>]`; the scripted run's
  `-tour-row-hands` rows the first crossing by the rowing place after the mast breaks, in place of the helm's oars.
- **The raft's sail tucked up (`-sail-tucked`, on by D66; compiled, not seen in Unity):** the middle of its foot is hauled up
  1.7 m by a line from the yard (`SailShape.Hang.tuck`), the clews staying at their sheets, so that whoever steers sees ahead under
  it: the sail hid the smoke one sails for. Its drive is not lessened. The walking page's raft has it always.
- **Where to row, by a gamepad's left stick (`-oars-where-to`, on by D66; compiled, not tried in Unity):** the stick says where
  to, as the player sees it, and the hands do the rest (`Play/OarsInHand`, `core/Tests.Player/OarsInHandTests`); what one looks at
  stays while she turns. The keys row as before, and the ship's rowing station too. The walking page's thumb asks the same file.
- **The raft's mast forward of her rowing place (B322, the user: rowing "moves you into the mast"):** the raft's mast is
  stepped 1.4 m forward of her middle on her fore cross beam (`BoatDesign.Raft`'s `mastForward`, 0.3 before), her
  anchor's post at her bow's end (`BoatDesign.AnchorPostForward`: 0.45 of an awash boat's length, 0.38 of every other
  boat's as before), and her oars, their rowing place and its seat in her middle (the oars at 0 on every boat; before, a
  raft's sat `RowedAftOfMast`, 0.8 m, aft of the mast, 0.5 m aft of her middle). Rowing seated, the eyes swung 0.8 m
  through a stroke then, to 1.03 m forward of her middle: with the mast at 1.1 m they met it (0.4 m since 24 December:
  `Grips.Sway`, half the loom's way, the arms doing the rest). The sail's push now acts
  further forward, turning her bow off the wind more (held amidships before a light wind with no swell she ends 28
  degrees off it, 21 before), so her steering oar is 0.4 m2 (0.25 before); the core's first crossing takes 6 min 00 s
  (5 min 54 s before). The frame's mast socket, the spare rafts and the wreck's raft follow the design
  (`Castaway.mastForward`, the scene's own rafts: build it again). `node tools/measure/boats/rower-mast.mjs
  [--seconds 12] [--film <folder>]`: both oars taken, kneeling and seated, rowed stroke after stroke; every bone of one's
  own body and the eyes against the mast, the least gap.
- **The forces through a seam (T13):** the sail, the oars, the rudder, the motor
  and the anchor push an `IBody` (a point's velocity, the mass, the boat's
  forward, local to world and back, a force at a point), never the Rigidbody.
  In the game it is `UnityBody`, made once in `Boat.Awake` around the boat's
  Rigidbody and Transform, forwarding each call. In the core (`dotnet test core`)
  those five files and `BoatDesign` build with `IBody`, and
  `core/Tests.Boats/BoatForceTests.cs` pushes a plain body (`PlainBody`) in set cases.
  When a lashed boat's body changes (`BoatLashing.Take`, `CutLoose`) its `UnityBody` is
  made again around the new one.
- **Lashing a shared boat (B340):** every boat the network shares carries Netcode's network body, which needs its
  Rigidbody, so `BoatLashing.Take` cannot delete it (before B340 the delete silently failed, the joining raft kept a free body
  of its own, fell away from the craft and the beams snapped: `node tools/measure/boats/lash.mjs`, 1.7e15 m apart).
  Now a boat with `BoatSharing.Shared` keeps its body held still (kinematic, no interpolation, its colliders ignoring the
  craft's own: `BoatLashing.HoldOwnBody`) and rides parented under the root, whose one body carries every hull's push as
  before; a boat with none (the outrigger's float) still gives its body up. `CutLoose` frees the held body again. The
  boats' network objects do not sync their parent (`NetBoatsPart`: `AutoObjectParentSync` off: Netcode would undo a
  parenting made while no session is listening); each machine parents its own copy, the host sending the root and
  the beams (`NetBoat`'s `lashedTo`, `lashedBeams`, shown by `BoatLashing.ShowLashed`). A guest's lash is asked of the host
  (`ISharedBoat.AskLash`, `NetBoat.LashRpc`, a `NET LASH` line), as the spar's step is. A beam's strength is the
  canoe pair's `beamStrength` (800 N m) times the load it carries over a canoe pair's (`LashPlan.Strength`: the
  lashed hull's mass times its span, never less than 1): two log rafts 3.4 m apart take about 8.9 times, so their
  beams hold in a gale (1,719 N m fresh, 3,347 in a gale, unbreakable beams measured), where at 800 they snapped 3 s
  after lashing in a fresh wind. `node tools/measure/boats/lash.mjs` (two rafts lashed in play, a minute fresh, a
  minute in a gale); `make/net.mjs <folder> 230 local lash` (a guest lashes, saved and loaded).
- **A raft lashed to the ship rides on ropes (B522, the user's ruling on #1448):** a hull lashed to a keeper 20 times her
  weight or more (`LashPlan.Roped`) is not beamed: stiff beams across a ship rolling 5 to 9 degrees snapped in seconds. Her
  own body stays, and `BoatRope` (on her) pulls her back to `LashPlan.Placed`'s place alongside past the slack (a damped
  spring, `LashPlan.RopePull`), turned to the ship's heading, free to rise, fall and roll. Each machine pulls the end it
  runs, as the tow does; `NetDomains` runs her with her keeper; `NetBoat` shares it (`ropedTo`, `ropedAt`). The ropes part
  past `LashPlan.RopePartsAt` (half her weight in pull, a heavy sea's; core `RopedAlongsideTests`). A hand on the two again
  casts off; a save keeps her roped (a lashing of one beam, put back by `BoatLashing.Restore`).
- **A lashed pair grounds by both hulls (B341):** a held body is kinematic, and a kinematic body meets no ground, so
  since B340 the lashed hull went through rock and sand while the main hull grounded the pair. Now `BoatLashing.Take` lays a
  copy of the lashed hull's collider under the root (`Lashed hull's keel`, `BoatLashing.KeelUnder`, scaled by `KeelInset`,
  0.99, so a ray from outside meets the lashed boat's own collider first and finds that boat), part of the root's one
  body, ignoring the lashed boat's own colliders; its touches are the lashed boat's (`BoatAfloat.Touch`: aground, struck and
  holed as a single boat is), and `CutLoose` takes it away (`DropKeel`). Only the body on the machine that runs her (B228) meets the ground; every
  other machine's copy follows it. `node tools/measure/boats/lash-ground.mjs [beach reef]`: the raft alone and the lashed
  pair run in with the lashed hull leading, how deep each hull goes into the ground.
- **The hull in the water through the seam (T14):** `HullWater` has every sum
  of the hull in the water (cutting each triangle at the sea, buoyancy, skin
  friction, pressure drag and suction, slamming, the wave-making drag, the
  water's velocity under it) and pushes an `IBody` whose transform is the hull's
  own; it asks only the hull's water contract (R29, `Scripts/Faces/WaterFaces.cs`): `IWaterSurface`
  (the height and the water's velocity at its corners) and, where the water knows them, `IBreakingWater` (`Sea` in
  the game, `OpenSea`, the sum of `SeaWaves` on a level, in the core, or a made water in a test); `Boat.BoatPlan` names no
  sea. Its tuning is one value, `HullWaterParameters` (`Default`, `Fault`, `Validated`: a number out of its range throws,
  naming it). `Hull` keeps the mesh, the
  Inspector's settings (handed over each step as one `Tuning`), its Rigidbody (`Attach`) and the
  gizmos. `Bilge` steps on the boat's `IBody` and the `HullWater`.
  `core/Tests.Boats/HullWaterTests.cs`: each design floats at rest where its weight is
  the water it puts aside, drag against speed, a swamped hull, water over the
  gunwale, bailing, the water's orbit under a hull in a swell.

- **The boat's step in plain C# (T15):** `BoatStep` has what `Boat.FixedUpdate`
  did each physics step: the crew's hands (the tiller, the oars, the buckets, the
  anchor's line), then the bilge, the oars, the rudder, the anchor, the mooring
  line, the motor and the sail pushing the body in that order, the flight and
  the slam, the mast's strain (it says when the mast breaks; `BoatRig.BreakMast`
  shows it). `BoatWeight` has `BoatAfloat.Weigh`'s sums (each hull and the water in
  it, the crew, the loose things, the beams: the mass, its middle, the inertia).
  `Boat` keeps the Rigidbody, the transforms (it weighs each part where it is in
  the root's frame and hands it over), finding the sea and the islands (the sea's
  height, the bed and the wind as delegates made once in `Awake`), the beams'
  strain and snapping, the ground's touch and the look; `Boat.Sail`, `Oars`,
  `Rudder`, `Motor`, `Anchor`, `Bilge` and the flight and strain numbers are the
  step's. The mast's limit is the step's `MastStrength`: the design's, or under the woven sail
  `BoatDesign.MastStrengthUnder(SailCloth.Woven)` (B183; `BoatRig.Fit`, `CoreBoat.Fit`); the mast feels `Sail.MastFeels` (1.5) of the sail's `Drives` (4) shares of drive along the hull (`Sail.Carried`, B398). In the core `core/World/CoreBody.cs` is a plain rigid body (Unity's
  mass, centre of mass and principal inertia, gravity, PhysX's damping, stepped
  by semi-implicit Euler at the project's 0.0125 s, no collisions; the dry
  inertia from the collider's shell, `HullPlan.Shell(d, 8, 3)`, about the
  design's centre of mass) and `CoreBoat.cs` runs a design on it as the game
  does; `core/Tests.Boats/RaftTests.cs`: the raft settles at its waterline, sails
  before wind levels 1 and 2 as the scripted run's helm sails it, and turns with
  the tiller held over.

- **Sailing without Unity (T16):** `node tools/check/sailing.mjs` sails the core's raft (`CoreBoat`) on the
  core's sea: the first crossing as the scripted run steers it (`Probe`'s helm; the sheet by
  `Sail.BestSheet`, which `Helm.BestSheet` now calls), a calm's coasting, the swell's roll and pitch by
  heading and the raft's way in it, each beside the Unity run's (`../../../../../tools/CLAUDE.md`,
  "Without Unity"). Run it after a change here, before the Editor's checks.

## What `Boat` does

- **Tied up (B03):** its mooring rope at the bow ties it to a dock post
  (`BoatAfloat.MakeFast`), held at the bow as by a short anchor line that never
  drags.
- **Safe at the dock (B102):** while tied, `Berth.Upright` holds it upright: it
  rocks freely to 8 degrees, is pushed back harder past that, and never tips
  past 18 (its spin further over is taken away), so it never capsizes and a
  player standing on it stays aboard (a raft's deck slides you off past about
  20). Only the machine that runs it (B228) feels the water; copies follow. Untied it is as before.
  `node tools/measure/boats/dock.mjs [minutes] [--untied]` forces the storm skip point's
  storm over the village with the raft tied (or laid untied) at the dock:
  its greatest tilt and roll, the bow's distance from the post, whether it
  capsized or the line let go, and whether the player stayed aboard.
- **Its passengers' weight (#1627):** `Boat.Passengers`, a weight and a place each, weighed as the crew's are but never counted as crew
  (nobody's hands; a moored ship goes on resting): the village's people and their things (`../City/Game/AboardInPlay.cs`).
- **Its crew's weight (B27):** 75 kg each, weighed where they stand, their
  middle 0.55 m over the deck as they kneel, 0.36 sitting and 0.14 lying (`ICrew.Place`, `ICrew.High`,
  B120), a place off the deck taken as on its nearest edge (`BoatWeight.OnDeck`, B180); the hull's own
  weight is its stats' less one crew member. `CrewStub` is a test's crew
  member. Loose things aboard are weighed where they lie (`Boat.Cargo`,
  `../Land/CLAUDE.md`).
- **The sail's cloth (`BoatSails.Shape`), each frame:** it fills with the push
  on it, hangs slack in a calm, shivers when it flaps (not pulling). A square sail hangs from
  a yard across the mast with no boom and a sheet (the rope that sets the
  sail's angle) at each lower corner, and the yard is hauled up and let down.
  Another sail is fitted with `BoatRig.Fit` (`../Land/CLAUDE.md`).
- **A yard and its sail brace together (C181):** the drawn cloth swings on its pivot to `SailShape.Braced`: a square sail
  never drawn nearer fore and aft than `SquareHeldOff` (37 degrees off square; the ship's masts their own
  `ShipPlan.Mast.bracedShort`, 37, 37 and the mizzen 28, short of their rope ladders, which lead 2.2, 2.0 and 1.3 m abaft
  the mast; the mizzen's cannot go further aft for the wheel deck's stairs). A look only: `Sail.Boom`, its forces and play
  are as before. The ship's kit yards, their lashings and blocks and the furled sails turn about each mast with it
  (`ShipLook` "Yards n", `SailShape.YardTurn`); the boat's own yard is hidden on her. The cloth hangs forward of the mast by
  its radius, the yard and `ClothGap` (`SailShape.Hang`: a row's height, width and offset), its head on the yard's face; an
  aback square sail lies flat on it (`back`), a fore-and-aft sail's luff `Luff` behind its mast. The ship's one cloth a mast
  hangs from her topsail yard to `DrawnFoot` (3.6 m) over her deck (higher over a castle's rail it swings over,
  `ShipFoot`), as wide as her course and tapering to her topsail yard, its foot drawn up in the middle over the eye at her wheel (`FootArch`, #1711); its
  canvas sized by `ClothLooks`. The belly fills by the square root of the push (`Wanted`, `Belly` 0.22 of the width).
- **The sail goes over only when the wind crosses its yard (B186):** `Sail` changes side when the wind has come round
  past the line of the yard or boom (`180 - |Boom|` from dead astern; within `Sail.TackBy`, 12 degrees, of dead ahead
  it stays), not 12 degrees off dead astern as before, so running before the wind the sail no longer flips side to side
  as the raft yaws. `core/Tests.Boats/SailSideTests.cs` (long): steered at 90 to 180 degrees off the wind it never crosses.
- **Sails shaped only when seen (T86):** a sail's cloth is reshaped in `Boat.LateUpdate` only while its renderer is seen,
  every frame within `BoatRig.SailsNear` (300 m) of the view and every `FarSailsEvery` (4th) frame beyond, with the time
  owed since (`sailOwed`, so its fill eases the same); the other masts' cloths with it (`FollowRigs`, `ShapeOther`),
  their rig and pennant every frame. `BoatRig.SailsShaped`, `SailsSkipped` count them.
- **Stand-ins by distance (F48, D53, `docs/design/lod-standins.md` S3):** every boat not lashed under another gets
  `BoatStandIns` when a scene loads (so the other players' boats too): one `LODGroup`, whole to 150 m, plain to 600 m,
  block to 2.5 km (`BoatLevels`' lines, metres turned into shares for the view's field of view and the LoD bias), each
  handed over by a 0.5 s dither cross-fade; past that the far field draws the same block in the same shader
  (`FarShapes.Thing`) to the horizon or the haze. The plain is one mesh in the kit's stone with a palette of the boat's
  own looks (one draw); the block one mesh in the far islands' shader (bent and hazed as the far field). Both come from
  the boat's own parts: the hull from `HullPlan.Shell` (the ship's raised to `ShipParts.SideTop`, her decks set inside),
  the ship's masts, yards, furled sails, bowsprit, nest, flags and walls from `ShipParts.All` as boxes, each sail from
  its mast's sail as set and swung (`BoatLevels.SailHigh` times `set`; the cloth is not shaped while unseen, T86), and a
  box for every other drawn part 0.5 m or more. Made again when a sail is set, furled or swings 4 degrees, or a part
  comes or goes. Seen (Editor, 2026-12-01): the ship whole 51,132 triangles in 86 draws, plain 814 in 1, block 140 in 1;
  the village canoe whole 4,166 in 30, plain 756 in 1, block 152 in 1 (`BoatLevelsTests` hold the ship's plain under
  3,000 and her block under 200). `node tools/measure/boats/standins.mjs <folder>` pictures the ship and the canoe from
  100 m to 15 km before (`BoatStandIns.Off`, `-no-boat-standins`) and after, with a contact sheet, and weighs them;
  `--film` sends the ship from her pier to 5 km (`Measure/BoatAway`) and counts the pops (`measure/land/survey.py`).
  `make/net.mjs <folder> 120 local standins` (`Net/Runs/NetStandInsTest`): the host's ship seen by both from 400 m, 1.5 and
  4 km. The sail's shader takes the dither (`Sail.shader`, one line); the crew's figures have no stand-in (B368).
- **The pennant (B87):** at the masthead it streams with the apparent wind,
  and droops toward hanging (80 degrees below level) as that falls from 2 m/s
  to 0.2 m/s (`BoatPennant.Hangs`, `LimpBelow`, `StreamsFrom`):
  in a calm with the raft still, it hangs. The wind it feels (B91) is the
  wind where the boat is less the boat's own way over the sea, measured from
  how its body moves (`BoatPennant.WindOnBoard`, smoothed over `Smooth`), not
  the sail's apparent wind: so a copy of a boat another machine runs feels
  the same as the boat itself, and every player sees the same pennant
  (`make/net.mjs` prints the pennants on both machines, `reports.pennant`); the
  rocking of the masthead no longer flicks it in a calm. A boat more than
  250 m from this machine's view feels the weather where it is, looked up
  once a second (`BoatPennant.WindAt`, `OwnWindPast`, B275): the sea's own
  wind is the one round the view, and a joiner 900 m off saw the host's
  pennant 105 degrees off.
  A boat resting on the host (`BoatAfloat.Settle`: alongside, tied up) turns her
  pennant too (`BoatPennant.Show`, and the ship's other masts', `FollowPennants`),
  where before it stood still on the host while every copy turned it: the
  ship alongside heeled read 90.7 degrees apart on the joiner, 9.5 after
  (`net.mjs ship`). The two-player check leaves stowed boats out (the NET report's
  " stowed"): a hidden boat's pennant is never drawn, and a raft unbuilt by a
  load read 41.8 degrees apart that no one could see.
- **The ship (B247; since B260 its hull, weight and masts are the plan's, below, and the numbers here are B247's):** `BoatDesign.Ship`, a planked hull 20 m long, 5.5 m wide and 1.25 m deep with little sheer
  (0.2 m: with more, its ends rose over the eye and the sea showed inside the hull past the lid's mask), 14 t with its
  ballast low (its centre of mass 0.05 m over the bottom), a 1.3 m keel, a deck 0.45 m under the gunwale that the crew
  stand on and the handles sit on (`BoatDesign.deckBelow`, `Sailor.Floor`; drawn as the hull's lid brought down and in,
  `BoatLook.DeckUp`; 0 on every other boat), three masts (`BoatDesign.masts`, `mastSpread` 6 m apart) and 300 m2 of
  square sail. Each mast has its own `Sail`, a third of the area at its own mast (`BoatStep.Sails`, `MastOffset`; `Sail`
  is the middle one's, `Boat.SailOf(m)`, `SetSails`), its own sheet and halyard (the handles' `side` is the mast: 0 the
  middle, 1 the fore, 2 the aft; the fore's sheet to starboard, the aft's to port, each 1.6 m aft of its mast) and its own
  drawn cloth, yard and sheet line (`BoatRig.BuildOthers`, `FollowRigs`; only the pennant follows the middle one's). The mast's
  strain is the most any one sail pushes. Shared per mast (`NetBoat.rig`, `rig2`, `rig3`; `TrimRpc` names the mast); the
  autopilot, the peg and the debug helm trim every sail. B256, `measure/boats/polar.mjs Ship --wind 2 --masts n` (fresh wind, knots
  from 40 to 180 degrees off it): one sail 2.8 to 5.7; two (the middle and the fore) 5.4 to 7.4, and it pulls off its
  course upwind (the fore sail pushes the bow away); all three 6.6 to 10.4 (before B256 8.1 to 9.3). In the scene stowed (`OwnRafts.ship`, made by the
  builder, shared as any boat by `NetBoat`); the menu's Debug page lays it alongside its own pier (B306, below)
  and boards you (`OwnRafts.ShipForMe`, `LayShip`, `OwnRaftPlan.ShipPier`, host or alone). The dock's bell
  brings rafts only: the berth is made for one and too small for the ship. Saved (B257, save version 17: `OwnRafts.SaveShip`, `LoadShip`;
  `measure/land/landing.mjs ship`). `measure/boats/polar.mjs Ship`: in a fresh wind (level 2) 7 to 9.3 knots
  (9.3 across the wind, 8.1 to 8.3 running; the raft 4 to 4.7, the canoe 1.8 to 4); in a strong wind (level 3) 12 to
  17 knots (17 across and broad off it, 14 running; measured before the deck). The forest island's 6 km: about 22
  minutes across a fresh wind and 25 running, about 12 across a strong one and 14 running. `make/net.mjs <folder> 400 local ship` (`Net/Runs/NetShipTest`): both players aboard, the host sailing it
  100 degrees off the wind.
- **The ship's plan (B260, D21):** `ShipPlan` (plain, in the core) is the pirate-ship hull `BoatDesign.Ship` takes its
  hull, weight and masts from (`ShipPlan.Lined`): 28 m by 7 m, 4.6 m from gunwale to bottom with a 0.5 m keel and a flat
  stern (`BoatDesign.transom`, `HullPlan.HalfWidthAt`, `TopAt`, `BottomAt`), 143 t from a table of parts with the
  ballast the rest (`ShipPlan.Weights`), three masts 6 m apart with the middle tallest and two yards each (424 m2). In
  the hull's frame: the lower deck's floor -2.8 m (2.0 m headroom, 24 oar ports, three rowing places), the main deck
  -0.6 m (`deckBelow`), the stern room and the cabin under the wheel deck (+2.2 m) and the fore deck (+1.6 m), the
  waterline -2.9 m. Its rooms, stairs, doors, rails, masts, crow's nest, rope ladders, pole over the bow, wheel,
  windows, portholes and beds are plain shapes for B261 to draw and walk. Its rules: `core/Tests.Boats/ShipPlanTests.cs`
  (headroom, every place reached by a walker 0.9 m wide, stairs, the sight from the wheel, the oar ports over the
  water, floating level, coming back from 40 degrees; its speeds against B247's ship, long). A body heavier than
  B247's ship is damped as that ship is, not by its weight (`BoatDesign.LinearDamping`: PhysX's 0.01 a second on
  143 t was a 4 kN brake), and its wave-making drag is capped at B247's force (`planingDrag`). `check/sailing.mjs ship`
  sails both in the core; `python tools/measure/boats/ship-plan.py` draws the plan (https://github.com/anweather/boatgame/tree/56cbb66d/docs/backlog/pictures/B260/ship-plan.png).
- **The ship keeps her line by her shape (B269):** each of a many-masted boat's sails pushes only along her line
  (`Sail.drivesAlong`, B259), so what holds her heading with the helm centred is her underwater shape. `HullWater`'s
  faces give the water's push as the square of its slant (falloff 2), so a few degrees of slide or turn meet almost
  nothing, and `slips` 0.1 cut that to a tenth across her as well as along: the long hull wandered 2 to 20 degrees a
  minute in a fresh sea and lay still in a swell turning 9 to 20 a minute. Now `BoatDesign.fins` (`Fin`, plain, in the
  core) are her **lateral plane** as strips, each a low wing pushing against the slant in proportion to it
  (Helmbold's slope for the plane's aspect ratio, a plate's drag square across): `ShipPlan.LateralPlane` makes 12
  strips from her body under the waterline and her keel; and `BoatDesign.slipsAcross` (the ship's 1,
  `ShipPlan.SlipsAcross`; below 0 on every other boat: as `slips`, bit for bit) lets her faces feel the water across
  her line in full while `slips` stays her ease ahead. Every other boat has no fins and is as it was.
- **Balanced by a held wheel, turning in five lengths (B270):** across the wind the sea turns her steadily one way, so
  she is sailed with the wheel held where it balances her (B262: it holds where it is left), within 3 degrees across,
  broad and running. B269's skeg is gone (it made her turn 384 m across) and her rudder is 2.4 m2
  (`ShipPlan.RudderArea`): hard over at 6 knots she comes round in 115 m. `QuickRun.ShipBalanced` finds the wheel by a
  plain search (the steered average, then the secant on the drift); `ShipSailed(..., held: true)` measures her speeds
  so; `ShipTurns`; `ShipInSwell`. The rudder's grip and her lateral plane's, from their own sums:
  `ShipSailsTests.Grip`. `node tools/check/sailing.mjs course` and `ship`; the kept tables in https://github.com/anweather/boatgame/tree/56cbb66d/docs/backlog/pictures/B269/
  and `B270/`.
- **The ship's oars (B273):** a design with `oarBlades` (the ship's: one at each of her 24 ports, `ShipPlan.OarBlades`,
  an oar's outboard 3.8 m from its port, its blade's middle 0.25 m under still water) is rowed by its blades, not by
  the crew's push: `Oars.ApplyBlades` sweeps every wet blade aft in the drive (half of each 2.2 s stroke) as fast as the
  players' power allows (`placePower` 8 kW a player at a rowing place, the sweep found by bisection so the blades'
  drag times their sweep is that power), each blade's drag a plate's (1.2, 0.2 m2, as much of it as is under the sea)
  at its own place, so one side backing turns her. Every hand rowing is a player at a rowing place working every oar
  (`Oars.pullers`; since B349 the station commands every oar, below); the helm's steer no longer rows a bladed boat unless she is rowed. `Oars.Catches` and `Dips` count
  the blades in the water at mid-stroke. Every boat without blades is as it was. `node tools/check/sailing.mjs oars`
  (`QuickRun.ShipRowedInACalm`, `ShipTurnedByOars`, `ShipStoppedByOars`, `ShipRowedIntoTheWind`, `ShipRowedUnderSail`,
  `ShipRowedInASwell`); `core/Tests.Boats/ShipOarsTests.cs`; the kept table in https://github.com/anweather/boatgame/tree/56cbb66d/docs/backlog/pictures/B273/.
- **The wheel steers the oars (B343, the user's game rule; its core brought onto the playable branch with B349):** while
  any oar is rowed and she makes under `Oars.RudderGrips` through the water along her heading, `BoatStep` hands
  `Rudder.angle` to `Oars.SteerBy`: the side the bow turns toward is eased by twice the wheel's share of hard over times
  the stronger side's effort (half over holds that side, hard over backs it), fading as `1 - (speed / RudderGrips)^2`
  (`Oars.WheelShare`), as the rudder's grip grows with the square of her speed. An oar nobody works is never worked by
  the wheel. The station's strength goes into the oars it works (`Oars.Strength`): a side held puts it all into the other.
  `RudderGrips` is where her rudder hard over turns her as hard as the station's oars pulling one side and backing the
  other (`ShipOarsTests.HerRudderHardOverGripsAsHardAsTheStationsOarsAtTheGripSpeed`): 1.15 m/s, 2.24 knots, from B349
  (B343's 0.8 m/s matched one rower's 8 kW), 2 m/s since B362 (below). `node tools/check/sailing.mjs wheel` (`QuickRun.ShipHeldIntoTheWind`,
  `ShipTurnedByOarsAndWheel`).
- **Her rowing station commands all her oars (B349, the user: "the boat has people manning the oars, if they're there or
  not, and so the rowing station effectively commands the rowers' oars"):** on a bladed boat `Oars.manned` (a bool; B273's
  `pullers`, a count of players, before) is set by `BoatStep` when any hand works an oar or a helm rows, and every oar
  then pulls with the station's whole power, `placePower` (the ship's `ShipPlan.PlacePower`, 24 kW: B273's 8 kW a place
  at her three places), whoever and however many are there; the hands' efforts are averaged as before, so a second
  player at the oars adds nothing and is free for her other jobs. The raft and the canoes are unchanged (their oars are
  the crew's push, `Oars.Apply`). One player at the station, before (B343 on this branch's ship) and after: in a calm
  3.0 and 4.3 knots (two players 3.8 before, 4.3 after); straight into a fresh wind 0.8 and 2.3 knots (two 1.8, 2.3);
  40 degrees off it 0.5 and 1.9; her turn by oars alone 270 s and 179 s within 29 m; stopped from 3 knots 46 s and 25 s;
  her turn by the wheel within 38 m and 39 m. The stiffer ship's -0.4 knots into the wind (B338, B339, B343 on
  the integration line (now `develop`)) went with B349 there too: merged into that branch, `ShipOarsTests` pass, the long
  ones with them (9 of 9, `SheTurnsAndStopsByOarsAndMakesWayIntoTheWind` among them; B353). `ShipOarsTests`; `QuickRun.RowedInACalm` holds the raft's
  and the dugout's rowing in a calm (2.703 and 4.416 knots) as they were.
- **Oars always make way (B354, the user's rule, 2026-11-29, `docs/work/RULINGS.md` "Rowing into the wind"):** a boat
  rowed ahead makes at least her floor (`BoatDesign.oarsFloor`, knots) through the water whatever the wind, from fresh to
  a gale. `Oars.HoldFloor` (from `BoatStep`, after her windage; with the ship's ports shut too, B358) reads her way through the
  water along her heading averaged over `WayTime` (1 s, so a wave's surge does not count) and, while she is short of the
  floor, the crew dig in: a pull forward at her oars (the raft's and the canoe's two sides at the waterline, the ship's
  each side's blades' middle), shared between the sides as each pulls (a side backed or held gets none, so the hands'
  steering holds and turning on the spot gets nothing), as hard as how far short she is plus how long she has been
  short (`DigTime` 2 s), never more than `FloorMost` (1 m/s2) of her mass, and nothing once she is at it. The floor's
  target is the harder-pulled side's effort times the floor. It is whole from a fresh wind (8 m/s) to a strong one (13),
  rises from nothing at a light wind (4) and fades to nothing at a gale (20) (`Oars.FloorStrength`; to a storm, 28,
  before B357), so in a calm and a light wind every boat rows exactly as before, and from a gale up as before B354.
  **No way into a gale (B357, the user: a gale stops the oars' headway, so the crew sits it out, runs before it or
  anchors):** straight into a gale the raft makes -3.58 knots, the canoe -0.17, the ship -1.36 (1.28, 2.32 and 2.02 with
  B354's floor); she still turns and makes way across and before it (`QuickRun.RowedOffTheWind`: turned from head to
  wind by her own steering until within `TurnedWithin` (20 degrees) of the heading, then held there): across a gale the
  raft 1.18 knots (turned in 4.1 s, 17 degrees a second; she cannot hold right across, ending 68 off), the canoe 4.04
  (5.9 s), the ship 0.39 (46.5 s, 1.5 degrees a second); before it 4.69 (8.2 s), 5.55 (13.9 s) and 7.44 (the ship never
  within 20 degrees in 300 s, but held 6 off after the 240 s of settling). With B354's floor in a gale (the turn to
  within 10 degrees): across 1.20, -2.68 (the canoe knocked round) and 1.84; before 4.69, 5.77, 8.15 (the ship turned in
  128 s). A bow-wind fade (the floor fading with the wind against her bow only) was tried and dropped: knocked off her
  head she found her floor again and made 0.75 (canoe) and 0.36 (ship) knots into a gale. Into a strong wind the ship
  made 1.56 knots after B357, under her floor of 2 (2.23 in B354's table): **B358** found her oar ports shut 11 per cent
  of that run (the sea at a port shuts them, `PortsOpenAfter` 6 s clear opens them) and the floor skipped while they
  were, so each spell she fell off and dug back up only to the floor. The floor now holds whether they are shut or not
  (the oars' own push already did, `Oars.Apply`): into a strong wind 2.15 knots (Way through the water 2.06), the other
  levels as before (4.68, 4.10, 2.51; a gale -1.36, a storm -2.13); the raft and the canoe have no ports and are unchanged.
  `OarsMakeWayTests` now holds every boat to her floor into a strong wind as into a fresh one.
  `OarsMakeWayTests.InAGaleSheStillTurnsAndMakesWayAcrossAndBeforeIt` (long). The floors (each twice this since B362, `HullWater.Swiftness`), about half to two thirds of each boat's way in a calm, a
  pace that gets somewhere without rivalling a sail: the raft 1.5 knots (a calm 2.9), the canoe 2.5 (4.1), the ship 2
  (4.7; she is the sailing boat). **The canoe's paddles are manned by her crew (`BoatDesign.crewedOars`, the canoe
  and the ship):** the hands' efforts are averaged as on the ship (B349), so one player paddles her with her whole
  crew and a second takes a crew member's place, adding nothing (two at half effort paddle her at half; summed before,
  so the two made full); the raft's one or two players still each add their hands (summed, clamped to full). Knots
  made good straight into each wind level, the sail down, one player, before and after (`QuickRun.RowedStraightIntoTheWind`;
  the raft steered by the oars as a player can, turning on the spot past 30 degrees off; the canoe by her helm; the
  ship by the helm on her wheel):

  | level | raft | canoe | ship |
  |---|---|---|---|
  | 0 calm | 2.86, 2.86 | 4.07, 4.07 | 4.71, 4.71 |
  | 1 light | 2.51, 2.51 | 3.74, 3.74 | 4.08, 4.08 |
  | 2 fresh | 1.44, 1.71 | 3.17, 3.18 | 2.33, 2.30 |
  | 3 strong | 0.29, 1.45 | 2.38, 2.52 | 0.06, 2.23 |
  | 4 gale | -3.58, 1.28 | -0.17, 2.32 | -0.88, 1.99 |
  | 5 storm | -5.10, -5.10 | -5.40, -5.40 | -2.20, -2.20 |

  Held by the helm alone (the tiller and the oars eased to 0.4 at most) the raft cannot keep her head to a strong
  wind and its sea: the waves knock her off, she drifts astern, her steering oar aft leads and she swings round stern
  to the wind (before: 1.93, -1.91, -3.56 knots at levels 2 to 4); only turning her on the spot holds her. The kept
  lines that moved (`node tools/check/sailing.mjs trip calm swell way reach oars wheel --raw`, before and after): only
  the ship rowed in a fresh wind, where she was under her floor: 40 degrees off it 1.9 to 2.2 knots, straight into it
  held by the helm or a second player at the wheel 2.3 to 2.4 (her heading 4.7 to 4.3 degrees rms), steered by the oars
  alone 2.4 to 2.7, the wheel left amidships 0.0 to 0.7 (she lies across the wind and is pulled along her heading);
  the first crossing, the calm, the swell, the way before the wind and every boat's reach are unmoved. `cross` (the
  village canoe paddled to the forest island) was not run: her paddled legs may gain where a headwind held her under
  2.5 knots. `OarsMakeWayTests`
  (the table, long; the pull, the canoe's crew); in play once the scene is built again (every boat in it carries its
  design: `node tools/make/compile.mjs build`).
- **Her oars seen (B349, the user: only the oars are seen for now, a place left for a figure):** `ShipOars` (plain, in the
  core) poses each of her 24 oars from its port (`ShipPlan.OarPorts`, `OarBlades`): at the drive's middle the blade at
  the plan's place, `Sweep` (22 degrees, times the effort, at least `Easy` 0.4) forward at the catch and aft at the finish
  through the water, back over the sea in the recovery lifted `Lift` (0.45 m); backed the other way; a side held keeps
  its blades still in the water; nobody rowing, every blade lifted clear. Every oar of a side moves together, by the
  boat's shown stroke (`BoatRowing.ShownStroke`). `ShipLook` draws them (`ShipOars.Parts`, a loom and a blade in the kit's
  fresh plank) and poses them each frame, with an empty `Place at oar n` on her lower deck beside each
  (`ShipOars.FigureAt`) for whoever is chosen to be seen there; the two plain oars `BoatHandlesLaid` lays at her rail
  are hidden (their handles stay). A copy of a boat (`Boat.remote`) keeps its stroke from the host's efforts
  (`Oars.Keep`), so a second player sees the oars move (before, a copy's stroke stood still). `ShipOarsSeenTests` (core);
  `make/net.mjs <folder> 130 local shiprow` (`Net/Runs/NetShipRowTest`): the host rows her off her pier ahead and backs her,
  the joiner flies beside her and films her; both machines' speed and oars.
  **Shipped when nobody rows (T116, B366):** with nobody at her rowing station (a crew member
  `AtTheOars`, both hands on her oars: `Sailor`'s own, a `NetSailor` copy's from its hands' line) and nobody rowing, her
  oars are drawn in (`ShipOars.Shipped`, once `ShipAfter` 4 s have passed since a blade last pulled, so a pause between
  strokes leaves them out) and laid fore and aft in a rack on each side of her lower deck, 12 one above
  another from `RackLow` 0.3 m in `RackStep` 0.12 m, blades to alternate ends, clear of her wall (`ShippedAt`,
  `ShippedPose`), moored or under sail; the station taken or her crew rowing (a calm or a foul wind, B354), they are out
  at once (no drawing-in shown yet). Before T116, unrowed alongside, her port oars passed under her pier's deck; before
  B366 only alongside, so under full sail her 24 oars hung out of her ports into the sea (`unity/Builds/pictures/B366/`). The rack's places are worked out once (`ShipOars.RackPlace`, read back by `ShippedAt`; T132): since B366 they
  were worked out every frame for all 24 oars, also while she lay stowed, and `ShipLook.LateUpdate` cost 0.83 ms a frame in
  every view (0.01 before), the looking-down view 316 fps against its 350 line. `ShipOarsSeenTests`; `unity/Builds/t116/pier/`.
- **The ship's mooring (B282):** the Debug page's ship (`OwnRafts.LayShip`) is laid at a mooring off the dock's head:
  a pile (`The ship's mooring`, a kit post with a `Bollard` on it, made the first time she is laid) where the water is
  deeper than her draft by `ShipUnderKeel` (0.5 m) at the lowest sea (`LowestSea`, 0.5 m under the sea's level: half
  a 1 m swell's height; the game has no tide) everywhere she can swing on a `ShipRope` (4 m) from it, her length and
  half her beam round (`OwnRaftPlan.ShipMooring`, `DeepAround`, `SwingReach`; the swing clear of the dock); she lies
  her rope and half her length off the pile, bow to it. A save names the pile as `OwnRafts.TiedToHerMooring` (-2), so
  no post's number moves; loaded tied with no one aboard she rests where she was saved (`BoatAfloat.Settle`) until boarded or cast off, as a raft at the berth does. One reaches her from the dock by swimming out from its head and climbing her side.
  **Since B306 she lies alongside her own pier, reached by a gangway** (the pile and its swing above are B282's, kept in `OwnRaftPlan.ShipMooring` and its test but no longer laid): `OwnRaftPlan.ShipPier` runs a pier (`PierWidth` 2.4 m, its deck rising from the dock's 1 m to `PierHigh` 2 m over its first `PierRamp` 8 m) straight out from the dock head's sea edge, as long as it takes for her berth alongside it, her port side to it with a `Fender`'s 0.6 m of room, her stern `BerthClearOfHead` clear of the head and her bow to the sea, to have `ShipDeep` (her draft, 0.5 m under the keel and 0.5 m for the lowest sea) under every point of her (`DeepAlongside`); `OwnRafts.BuildPier` makes it of the kit's decking and posts with box colliders the first time she is laid, a post with her `Bollard` (it is her mooring for the save, `TiedToHerMooring`) and the `Gangway`; **on every machine (B329)**: a copy builds the same pier from the seed the first time it sees her laid (`OwnRafts.ShipPost`, from `OwnRafts.Update` and when her line names it), holds her by its post, and the session names that post `TiedToHerMooring` too (`OwnRafts.PostNumber`, `PostNumbered`: `NetBoat`'s line and `BoatAfloat.MakeFast`'s ask), never by its place in `Bollard.All`, so two machines whose post lists differ still tie her to her own post. Before B329 the joiner saw her beside the dock's head with no pier, no gangway and no line. Tied to that post she is held alongside (`BoatAfloat.HeldBy`, `Alongside`): she rests on the sea (`BoatAfloat.Settle`, riding the swell up and down and tilting with it) even with crew aboard, until she is cast off. The `Gangway` (`Boats/Gangway.cs`) is a plank from its foot on the pier to the gangway's port, a 0.9 m gap in her main deck's rail on each side 2.5 m forward of her middle (`ShipPlan.GangwayPort`, `ShipParts`' rail runs and walls cut there), laid again each fixed step and each frame from where she lies, so it gives as she moves, and gone while she is not alongside. Walked as any ground; walking up it to within `BoardsWithin` of its head boards her (`Sailor` on its feet, `Gangway.TakesAboard`), and walking out through the port on her deck puts you on its head (`OffAt`). `node tools/measure/boats/gangway.mjs [--times 10]` walks from the dock's head to her wheel and back in a calm and in a 1 m swell; `tools/views/near/gangway-views.txt` pictures it.
  Before, laid off the dock's head and tied to its post with the 6 m painter, she lay aground (her keel in 1.1 to
  3.3 m of water). `node tools/measure/land/landing.mjs ship --times 10 --aboard`: the water under her keel along her when laid,
  after each of ten loads (each within 0.5 m of where she was saved) and a minute later (0.5 m at least), then the
  swim out and the climb aboard. `OwnRaftTests.TheShipIsMooredWhereEverySwingOfHerRopeIsDeepEnoughUnderHerKeel`.
  Any boat made fast to her pier's post is saved by its name too (B432): the raft's and each own raft's `tiedTo` is
  `OwnRafts.PostNumber` (-2 for her post), read back by `PostNumbered`; a boat tied to her post is tied again after
  `LoadShip`, when her pier stands. `node tools/measure/land/landing.mjs shippost`: an own raft and the raft tied to
  her post, saved, loaded in a fresh game, still tied to it a minute later.
- **The ship drawn and walked (B261):** `ShipLook` (on the ship, laid by `OwnRaftsPart`) draws her from her parts
  list: `ShipMesh` (plain, in the core) hands her keys and waterline to the kit's `PartsMesh` (R41), which makes every part's triangles (a box, an eight-sided spar or rope, a six-sided
  turned post swelling at its middle, a sixteen-sided ring, a flag as a thin box), gathered a building-kit look at a
  time, each in the kit's material for that look (`BuildingKit.Of`): eight meshes, about 46,000 triangles. The plain
  hull and deck the boat draws are hidden (their shape, the sea's mask inside her and the sails' cloth stay); each
  mast's furled sails show while its sail is down (`ShipLook.FurledBelow`). She is walked on her levels
  (`BoatDesign.levels`, `ShipWalk`, plain, in the core): the feet stand on the highest deck, stair or floor under them
  within a step up (`StepUp`, 0.35 m) or a short drop (`Drop`, 0.45 m) of where they were (`ShipParts.Floors`,
  `ShipPlan.Stairs` as ramps), and a step is taken only where a surface carries on and no wall, bulkhead, rail or mast
  stands across it from the knees to the head (`ShipParts.Walls`, `ShipPlan.Masts`); a step against one slides along
  it. Another player's body on her is not held to one deck (`NetSailor`). `ShipWalkTests` walk from the rowers' place
  up the hatch, aft to the wheel, forward to the fore deck and into the cabin; `ShipMeshTests`. The game's own pictures
  of her: `tools/views/near/ship-views.txt` (the place `ship:<x>,<y>,<z>`, in her frame, lays her at her mooring and holds her
  resting).
- **The rope ladders climbed (B264, D7):** each ladder's foot is on her rail and its head is made fast at its mast just under the lower yard (`ShipPlan.MastHead`, `LadderOnMast` 0.04 m off the mast), or for the main mast under the crow's nest's rim (`NestHead`, `LadderUnderTop` 0.12 m under its floor); before, the fore and mizzen ladders ended 0.85 m off their masts. `ShipClimb` (plain, in the core) is the climb in her frame: the ladder's line, the climber on its outboard face (`FeetOut`, `EyesOut`, so never in the mast or the main course), each hand on its own rung going hand over hand (the left on the even rungs, the right on the odd, `RungOf`, `HandAt`), which ladder an empty hand closing takes from where one stands and looks (`Taken`, within `Reach` 2 m and `LooksWithin` 40 degrees), and where one steps off: into the crow's nest at the main mast's ladders' head (`StepOffAtHead`), onto the main deck at a foot (`StepOffAtFoot`, the plan's stand). `Sailor` climbs by it (`Play/SailorClimbing.cs`): with both hands closed the move ahead climbs (`OwnRungs`, `BodyNumbers.ropeLadderPace`, 0.7 m/s) and back climbs down; one hand holds; both let go and you drop onto the deck under you. `ShipClimbTests` (the gaps, the body's room, the hands' reach, taking it from the deck and the nest, the eye in the nest and how far it sees); `node tools/measure/boats/climb.mjs [--film <folder>]` climbs the main mast's port ladder under way in a 1 m swell and reads the wrists against their rungs. **B312:** every mast's ladders lie aft of it (the mizzen's `shrouds` -1.3 m since C181, -0.9 at first; before, +0.9 put them forward of it, through its set course, the climber 0.36 m into it), so the climber and the ladder are clear of each mast's course hung forward of its yard (`ShipClimbTests.TheClimberIsNeverInAMastOrItsCourse`: the mizzen's climber 0.57 m aft of its course, the ladder 0.67); aft of the mizzen the stairs to the wheel deck run along her sides, so they stand 1.85 m out from her middle (`ShipPlan.WheelStairOut`, 2.35 before; the fore deck's stairs' place) clear of the ladder's rungs, and the mizzen ladder's stand is `StandOffTheStair` (0.5 m) forward of the stairs' foot; another player's body is posed on a ladder from its shared ladder and height (`NetSailor`'s `climb`, its hands on the rungs by `ShipClimb.HandWithin`; `make/net.mjs <folder> 400 local ship` has the joiner take a ladder and the host read its wrists against their rungs); and taking a ladder, stepping off it into the nest or onto the deck, and stepping onto and off the gangway ease the view over `Sailor.EaseFor` (0.3 s, `Play/SailorEase.cs`) instead of snapping it.
- **No sea inside the ship (B301):** `ShipLook` hands the sea her hull's shape (`ShipMesh.HullHalves`: her half-width
  by length and height, a 128 by 64 table, 3 cm inside her planking) and where she lies each frame
  (`Sea/SeaKeptOut`, the sea's own globals); `Sea.shader` discards its surface, foam and wake inside her
  (`InsideAHull`), at any heel, seen from inside or out. `tools/measure/boats/ship-dry.mjs` and the `dry` guard; the views' `nosea=1`
  (the same held moment with the sea hidden), `again=1` (a frame drawn again; the guard no longer uses it, B399: what shimmered on the Mac between frames with the clock held was URP's blue-noise ambient occlusion, moved each frame; `PC_Renderer`'s `AOMethod` is interleaved gradient since, still between frames, so the guard compares only with and without the sea) and `ship:<x>,<y>,<z>,<heel>` (she rests at that heel, `BoatAfloat.RestHeel`).
  Water she takes in is the bilge's (`Bilge`); since B305 it lies on her lower deck's floor (below, B305).
- **Water she takes in is seen in her lower deck (B305):** a design with `levels` (the ship) keeps its bilge on the lower deck's floor (`Bilge.Floored`: the hold under it is her ballast), a box of the floor's length (`LowerAft` to `LowerFore`, 16.9 m) and its mean width there (`FloorWidth`): 5 m3 wets it about 5 cm deep, 20 m3 about 0.2 m (the ankles). It runs to her low side and end as she heels and pitches (`Bilge.OnTheFloor`: a level surface over the floor, or a wedge along the low side when there is too little to cover it, `Pool`), lagging her by the shallow water's own sloshing, and its weight sits there, so she floats lower for it as before. Its weight follows `Bilge.Sloshes` (0.8 since B339, 1 on B338, 0.3 before; the parameter for how soon water puts her rail under) of that run: the frames, the ballast's shingle and the stores baffle the rest; at 1 (the whole free surface felt) 5 m3 lists her 7 degrees and 20 m3 24 degrees, the main deck's edge 0.6 m over the sea; at 0.3, 1.3 and 0.7 degrees; at 1 with her ballast 0.6 m lower (B338), 2.8 and 10.2 degrees, the edge 1.5 m over the sea with 20 m3, 25 degrees with 60 m3, and 100 m3 puts her over in still water; at 0.8 (B339, the least the storm table was tried at that also passes the flood test) 2.0, 6.9 and 7.9 degrees with 5, 20 and 60 m3 and 0.6 with 100, afloat (at 0.85 20 m3 lists her 7.7 and 60 m3 18; at 0.9, 8.6 and 21, and 100 m3 puts her rail under); and in still water 100 m3 still leaves 1.6 m (`ShipFloodTests`' table: 0.05 m lower with 5 m3, 0.16 with 20, 0.45 with 60, 0.73 with 100, as before within a tenth). Drawn as one level sheet at its surface over the whole floor (`BoatLook.ShowWaterOnTheFloor`: where the floor stands higher the floor hides it), also while she rests (`Bilge.Still`), and on another player's copy of her (B330: only the water aboard is sent, so the copy stills its own bilge from it and her heel and trim each time it draws the sheet; before it the copy's sheet hung at her middle, 0.6 m over her main deck; `ShipBilgeCopyTests`, and the two-player `ship` test's `sheet=` and pictures). Since B311 it is drawn dark (`Boat.belowDeckWaterMaterial`, the scene's "Bilge water below a deck": nearly black, smoothness 0.45, the sky's reflections off), not as a mirror of the sky under her deck; every other boat's bilge keeps "Bilge water". `ShipFloodTests` (core, long) set 0, 5, 20 and 60 m3 against before; `tools/views/near/ship-water-views.txt` pictures her lower deck with 0, 5 and 20 m3, level and heeled 15 degrees (the views' `aboard=<m3>`). What the others do is unchanged: the raft and the outrigger's float hold no water (`awash`), the motor canoe sheds it (`shedsWater`), and the dugout canoe keeps the bilge's box in its bottom, drawn as a sheet over it as before.
- **Decked, swamped and sunk (B372):** the sea over a decked boat's gunwale (`levels`: the ship) lands on her main deck
  and mostly runs off; `Bilge.DeckedShare` (a quarter; `DownTheHatch`) of it goes below (`OverTheSide`), or
  `BattenedShare` (3%) with her hatch battened down (B415, the user's ruling: `Bilge.Battened`; the hatch cover is a
  handle, `Grip.Hatch`, by the hatch: taken, it battens the hatch or opens it, `BoatGear.Batten`, its cover drawn over the
  hatch or lying beside it, shared as the peg is, `NetBoat.battened`; saved, B417: `SaveGame.shipBattened`, version 28; battened, it stops a body
  climbing the stair where its head meets the main deck, `ShipWalk`'s `hatchShut`; `make/net.mjs <folder> 90 local hatchlate`).
  Battened and on her sea anchor bow to the sea she rides a great storm's freak wave over with green water on her deck;
  open, the same wave founders her (`tools/measure/play/freak.mjs --cone [--battened]`). A crest
  breaking aboard (`Broke`) comes in whole, as before, so left beam-on in a great storm with nobody pumping she is still
  lost in most starts (`ShipInAStormTests`: 16 of 24 at a quarter; 8 at 2%, her hatch's own area over her floor's, which
  failed it, and 0 with breaking crests shared too). Knocked down to 85 degrees in still water she rights herself in 1.8
  s and takes under a tenth of her hold; on the rogue wave's 120 m wall (`tools/measure/meteor/rogue.mjs`) she heels to
  about 89 degrees, takes up to about 70 m3 and stays afloat with a list. The water's weight on her floor rises no higher
  than her gunwale (`Lay`: before, its wedge against her low side climbed without end as she lay over, `Bilge.Pool`'s
  slope near 10, and its weight, 450 t over her 140, flung her to NaN within 5 s of filling). `ShipSinkTests` (core,
  long): 300 m3, 400 m3 and her whole hold poured in; she fills, lies over and goes down, her place a number throughout,
  at most 37 m from where she filled and 5.5 m/s.
- **The ship in heavy weather (B277, measured only):** `node tools/check/sailing.mjs weather` (`QuickRun.ShipRides`,
  `ShipSailsInto`, `ShipUnderEachSet`, `ShipRollsInStillWater`, `ShipFeels`, `RaftFeels`); the tables and the user's
  page in https://github.com/anweather/boatgame/tree/56cbb66d/docs/backlog/pictures/B277/.
- **The ship's speed has a limit (B278):** `BoatDesign.speedWall` (the ship's 0.2, `ShipPlan.SpeedWall`; 0 on every
  other boat) adds to `HullWater`'s wave-making drag, past the planing cap, that share of her weight times the Froude
  number over 0.4 to the 24th power (`HullWater.WallSteepness`): nothing at her cruising speeds, a wall at her hull
  speed. Her waterline is the plan's (`BoatDesign.waterline`, `ShipPlan.WaterlineOf`, 25.7 m: hull speed 12.3
  knots; every other boat's `WaterlineLength` is its length's as before). `node tools/check/sailing.mjs limit`;
  `core/Tests.Boats/ShipSpeedTests.cs`; the tables in https://github.com/anweather/boatgame/tree/56cbb66d/docs/backlog/pictures/B278/.
- **The ship's four numbers and the ports' setting (B280, the user's B279 answers; each to be tuned later):** in
  `ShipPlan`: `BallastLower` (0.6 m since B338, 0 before: how far her weight's centre is lowered), `SailLean` (0.55, B281:
  `BoatDesign.sailLean`, the share of each sail's push across her that leans her, at the sail's height and her
  middle so it heels her and does not turn her; 0 is B259's sails along her line only), `PortLeak` (1:
  `BoatDesign.portLeak`, the share of an open port's flow, 0.6 x its opening x the square root of 2 g times the sea
  over its sill, that comes in), `MastHolds` (1: the share of her sized mast strength, the wind that carries a sail
  away), and `PortsShutThemselves` (on: `BoatDesign.portsShutThemselves`; the lids shut when the sea reaches a sill
  and open after 6 s with every sill 0.1 m clear: `BoatStep.PortsNear`, `PortsClear`, `PortsOpenAfter`; off, they
  stay as `BoatStep.PortsShut` is left). With the lids shut no water comes in and the oars cannot be worked.
  `QuickRun.AsToday` sets the ship as B278 left her (no lean, no port water, the lids never shutting):
  `node tools/check/sailing.mjs weather today` is B278's table to the line. `node tools/check/sailing.mjs lean`.
- **Rowed in a fresh sea, warned by a strong wind (B281):** the oar ports sit 1.4 m over the lower deck's floor
  (`ShipPlan.PortRise`, 0.8 before; their sills 1.36 m over still water, 0.75 before; the lower deck and its 2.0 m of
  headroom as they were; the blades shorter in reach with the steeper oars), so rowed in the fresh sea the lids stay
  open and the oars work the whole minute; in a gale they shut. `SailLean` 0.55: across a fresh wind under all sail
  she leans about 7 degrees, across a strong one 15 with her rail 0.24 m over the sea at the least and never under,
  and only a gale puts it under, 20 s after she first rolls past 20 to leeward. `node tools/check/sailing.mjs warns`
  (`QuickRun.ShipWarns`: sails set over 30 s after lying 30).
- **Her speeds are judged against the plan (B283):** `ShipPlan.PlannedKnots` (13.5, 13.9, 14.2 across, broad and running
  in a fresh wind since B362; B260's 9.4, 8.8, 7.6 before) within `ShipPlan.PlannedWithin` (a twentieth), measured by `QuickRun.ShipAtThePlansSpeed`:
  the wheel held, 900 s measured after 600 s under way, the mean of three starts (`PlanStarts`). The older 5 minutes
  after 5 from a standstill catch her still gathering way and the held wheel set from a helm still working: 8.0
  across where she settles at 9.1. `ShipPlanTests.SheSailsAtThePlansSpeedsBesideB247sShip`.
- **Her frame rate (B303):** a design with `summedInWater` (the ship's) has her hull in the water and her step push a
  `SummedBody`: the Rigidbody read once a physics step (place, turn, speed, spin, middle of weight), a point's speed
  worked out in C# and every push added up into one force and one twist handed over at the step's end, instead of
  three calls into the engine a face; and her 24 oar ports' sea is asked in one batch (`BoatStep.seaHeightsAt`, the
  sea's `SampleMany`, Burst on the workers) instead of 24 single samples on the main thread (0.36 ms a frame), and so
  is her 24 blades' (#1674), only in the drive: on the back stroke they push nothing and nothing is asked. The
  core is as it was (it gives no batch and runs on `CoreBody`), so her tables there are unchanged; in play only the
  last bits of her sums move. Every other boat is as it was.
- **The ship's parts (B268, D18):** `ShipParts` (plain, in the core) lists every piece B261 draws (its measures and her outer lines there;
  each part of her laid by its own file into one `KitShipLaid`: `KitShipHull`, `KitShipDecks`, `KitShipRails`, `KitShipRooms`, `KitShipRig`), worked out from
  `ShipPlan` as building-kit parts (`ShipParts.All`: kind, `KitLook`, shape, middle, size, turn and the thing it
  belongs to): the keel, a curved stem and the sternpost; 16 strakes a side that follow her lines from the keel to
  the **sheer** (`ShipParts.Sheer`), which sweeps up from 0.45 m over the main deck midships to the wheel deck aft and
  the fore deck forward, two of them wales, and the castles' sides above it to `CastleTop`; the flat stern's planks
  round its four windows and their frames; each deck's boards 0.2 m apart with a 1 cm gap, a waterway along each side
  and a collar round each mast, beams under them; the stairs' treads, stringers and hand rails; the hatch's coaming;
  turned posts every 0.3 m and rails along every open edge; the bulkheads of the stern room, the cabin and the lower
  deck with their doors; portholes and oar ports with frames; the masts (lower and top), yards and furled sails, the
  crow's nest, the rope ladders' ropes and rungs, the pole over the bow, the wheel on its stand and a flag at each
  mast's top. Beside them, what a walker meets: `Floors` (each deck and the nest, with the hatch as a hole), `Walls`
  (walls, bulkheads and rails as segments with a bottom and a top) and `Openings` (doors, the hatch, windows,
  portholes, oar ports). About 2,800 parts and 48,500 triangles (`TrianglesAll`, estimated a shape at a time:
  a box 12, a round 28, a turned post 44, a ring 128; `BudgetTriangles` 68,000 since C178, 60,000 before). Its rules: `core/Tests.Boats/ShipPartsTests.cs`;
  `python tools/measure/boats/ship-plan.py parts` draws her from the parts (https://github.com/anweather/boatgame/tree/56cbb66d/docs/backlog/pictures/B268/ship-parts.png).
- **Buoyancy where the water pushes (B274):** `HullWater` puts each wet piece's hydrostatic push at its centre of
  pressure (the depth-weighted middle of its corners), not its middle: at its middle a hull at rest in still water
  was turned by its own buoyancy (the ship 1.5 to 1.8 kN m; the raft, canoes and float a few N m, enough to turn
  them 16 to 86 degrees in 30 s). Now under 5 N m for every boat (`core/Tests.Boats/FalseTurnTests.cs`). The kept sailing
  lines before and after: https://github.com/anweather/boatgame/tree/549c35ee/docs/backlog/pictures/B274/.
- **The water damps the roll (B284):** `HullWater` pushes against the part of each wet piece's motion square to its face
  that comes from the hull turning alone, rho A `eddy` |v_r| v_r (`eddy` 0.5, `Hull`'s setting too); it adds nothing going
  ahead. The body's own turn damping is `BoatDesign.TurnDamping`, 0.005 a second (0.05 before, as PhysX's), in the core
  and in `Boat`. `node tools/check/sailing.mjs seas` (`QuickRun.RollsInStillWater`, `Lies`; `seas old`: the water as before):
  every boat heeled 15 degrees in still water and let go, and lying three minutes in each sea; `RollDampingTests`.
- **Never thrown to NaN (B332):** each wet piece's drag and eddies together never push past what stops its share of her
  mass (its wetted area's share) against the water in one step, and the wave-making drag never past what stops her along
  in one step (`HullWater.Capped` counts the pieces held back); every boat's Rigidbody spins no faster than
  `BoatDesign.MostSpin`, 7 rad/s, as the core's bodies always did (Unity's own is 50). Before it a fast roll or a yank
  pushed a face back past still, faster each step: the canoe flung at 20 m/s went to NaN in four steps, and spun at 20
  rad/s threw herself; in play a ship left free by her pier was thrown 12,000 km once. The sea anchor's line is not
  the cause (flung with and without it the same). `HullThrownTests`; `BoatSane.Why` (a number, inside the `World`, no
  faster than 60 m/s) is what the `sane` guard holds every boat to; the kept lines of `sailing.mjs` unchanged.
- **The keel is a foil (B285):** `Fin` is the one foil for every boat: Helmbold's slope for its aspect ratio (the hull
  above it a mirror) to an 18 degree stall (`Fin.StallAt`), a flat plate's sin 2 alpha after it scaled to meet, induced
  drag CL^2 / (pi AR 0.8) and 1.2 sin^2 alpha stalled, counted only as far as it is under the sea (`Fin.WetShare`; the
  skin's friction stays `HullWater`'s). Every boat's lateral plane is strips of its hull and keel below its waterline
  (`Fin.LateralPlane`; `BoatDesign.Finned` finds the waterline from the shell and the weight, one strip each 2 m, 3 to
  14; the ship's from her plan's waterline as before, `ShipPlan.LateralPlane`). The rudder lifts by the same slope for
  a blade `BoatDesign.RudderAspect` (2) times as deep as long, with induced drag and 0.01 of profile drag. A scene
  built before B285 holds its boats' designs without strips: build it again. `node tools/check/sailing.mjs reach`
  (`QuickRun.SailsAt`): each boat 40 to 180 degrees off a fresh wind, its speed, its slide and its way to windward;
  `KeelLiftTests`.
- **Breaking crests come aboard (B286):** `Breakers` (`Scripts/Sea/`, plain) has the number the foam is laid from
  (`SeaFoam`'s fold for the wind's strength, its table now `Breakers.BreaksUnder`): a crest breaks where the drawn
  surface's Jacobian J is under the fold, (fold - J) / fold hard. A sea that knows its crests (`IBreakingWater`, the hull's contract: the
  core's `OpenSea` when given the wind's `strength`; in play `Sea`, since B309, by its drawn waves at the weather's wind strength, the storm's roughness under a far storm left out; a hull asks for all its gunwale's points at once, `IBreakingWater.BreakingMany`, which the game's sea works out by Burst on the workers, `Sea/BreakersForJobs.cs`: one at a time on the main thread it doubled `Hull.FixedUpdate`, 0.27 to 0.58 ms a frame, and put the looking-down view 14% under its frame-rate line) says it at a place and how
  fast its crests run. `HullWater.Surge`: the water under each station surges with the crest, 0.6 of its speed times
  the breaking at that side's gunwale, fading as exp(-depth / 0.4 m). `Bilge`: a gunwale within 0.4 m over a breaking
  crest on the side the sea comes from takes 0.3 m3/s a metre times the breaking times how square it faces the sea
  (`Bilge.Broke`), times `Breakers.Gentler`: in a crossing's wind (`CrossingStrength` 2.5 and under) `CrossingInflow`, 0.15, of it,
  rising to all of it at a gale, a gale and a great storm as before (B323: held at 2.5 with nobody bailing the village
  canoe filled and went over in 3 minutes at four headings of five; now she ships 12% of her hold at most); an open oar port likewise (`BoatStep.Ports`). `sailing.mjs seas` prints each sea's breaking share;
  `BreakingCrestsTests`.
- **The wind on the hull and the sea anchor (B287):** `BoatDesign.windage` (m2, a drag coefficient of 1: the raft 1.5,
  the canoe 0.8, the longship 10, the ship 120, `ShipPlan.Windage`) is the wind on her hull and rigging from abeam (B307), pushed at her
  gunwale's middle each step (`BoatStep.WindageForce`); before it a boat with her sails down was not driven downwind at
  all. `SeaAnchor` (plain): a cone bent on the anchor's line in the stone's place (`BoatStep.ConeOnLine`), paid out and
  hauled in by the same hand (`ICrew.Anchoring`); streamed it hangs 2 m down where its line puts it and pulls the bow
  toward it, 0.5 rho 1.3 A u^2 as she drags it (`BoatDesign.seaAnchorArea`: the canoe 0.5 m2, the longship 1.5, the ship
  14 since B338, 7 before). Its line is the design's (`BoatDesign.seaAnchorLine`, B415): 36 m on the small boats, 70 m on the ship
  (`ShipPlan.SeaAnchorLine`, two and a half of her lengths; a longer line holds her bow less well, its pull turning less
  as she sheers: on 50, 70, 90 and 120 m she lies 20, 31, 39 and 45 degrees off the sea on average in a great storm). **Its line (B314):** it pulls at her stem near the water (`SeaAnchor.stem`, `StemOf`: her waterline's fore end, `StemOver` 0.25 m over her half depth and never over her gunwale; the ship's 0.85 m over her waterline, where the post the hand works is 2.6), not at the post (`cleat`, where the hand works it and the line is drawn from); the cone pulls only once it is in the water (hanging off the stem in the air it pulls nothing, `Wet`); while the hand pays out the line runs and pulls nothing; and the line is nylon, stretching `Stretches` (5%) of its length at the cone's drag at 2 m/s, the stretch pulling the cone after her as fast as its drag matches. Before it the line pulled from the post 2.6 m over the sea, rigid, the cone 2 m under the sea with half a metre of line out: streamed while she lay beam-on in a great storm she went over in seconds (900 kN in the core, 150 to 225 kN in play). `QuickRun.StreamsByHand`; `SeaAnchorTests`. **In the hand (B309):** the hand on the anchor's line bends the cone on in the stone's place when it starts to pay
  out over water deeper than the line is long (`BoatStep.BendsOnTheCone`: a boat with a sea anchor, both lines in, the
  bed further under her bow than `Anchor.line`); over shallower water it lets the stone go as before. Drawn
  (`BoatLines.ShowCone`): a cloth cone stowed by the anchor's post, and streamed at its place on its line, its mouth to the
  boat, the line drawn from the post down to her stem (`SeaAnchor.stem`, where it pulls, B314) and out from there to
  the cone, straight when taut (stretched) and sagging when slack; shared with the others (`NetBoat`'s `cone`).
  `sailing.mjs cone`
  (`QuickRun.Streams`); `SeaAnchorTests`. **Moved, both lines come in first (B328):** `BoatGear.TakeInAnchors`
  (`BoatStep.TakeInAnchors`: the stone and the cone stowed, the cone off the line) is called wherever a boat is put
  somewhere at once: `BoatAfloat.LayAt` (laid, "A ship by the dock", a load), `Castaway.Put` (the Debug page's places),
  `Castaway.Unbuild` and the raft's load in `PauseMenu`; before it the cone stayed where it was and the line yanked
  her the whole move (1,666 kN on the ship cast off after "A ship by the dock" from 200 m off). The `anchor` guard
  (`measure/boats/anchor-moved.mjs`) streams every boat's cone, then each such move, and fails on any pull on a moved
  boat's line in the 10 s after.
- **Which boat lives in which sea (B288):** `sailing.mjs table` (`QuickRun.InTheSea`, `Table`): every boat in every sea
  three minutes, held beam-on and head to sea (by its sea anchor where it has one); the kept table in
  https://github.com/anweather/boatgame/tree/549c35ee/docs/backlog/pictures/B288/table.md, held cell by cell by `WhichSeaTests` (long).
- **Beam-on in a great storm, play beside the core (B326, measured 2026-11-25):** the two give the ship the same fate. Play's
  sea is the core's sums to the fourth decimal (`SeaSampler` against `SeaWaves.Sample`, height and water speed at 144 points),
  and the core's ship started from play's ship's exact state (place, turn, speed, spin) on play's own waves (its seed, energy
  and clock) stays within 3 m and a few degrees of play's for 39 s, crest after crest, her yaw drifting alike. What differs is
  where and when she is laid: laid upright and still, heading free, nobody pumping, the core put her over in 12 of 24 starts
  (2.5 s to 2.6 minutes; 8 of 8 lived 12 minutes at one place, 6 of 8 lost at each of two others), and play's tool lays her at
  the same place and moment each take (the storm skip point, about 28 s on the clock), where the core loses her too. The
  core's kept 11.8 minutes (`QuickRun.StormWays`) is one place with her heading held beam-on. One play-only difference is
  left: at the same crest play ships about 2.6 times the core's water (5.4 against 2.1 m3), over the side in under half a
  second (B338 looked: the shared code adds the crest's water once a physics step, `q * dt`, at 80 steps a second in both;
  replayed from play's captures the core's water stops as she rolls her weather gunwale out of `Reach` about a quarter
  second sooner, so the hard edge at `Reach` turns a degree or two of roll into metres of water; what in play holds her
  in it longer is to be measured in Unity).
- **The ship in a great storm over many starts (B338):** `QuickRun.ShipOverStarts` lays her at `StormStarts` (24) places
  and moments fixed by the seed (`StormStart`: within 2 km of the middle, 0 to 10 minutes past the scripted run's clock),
  on the great storm's sea with a storm's gusts (`StormGusts`, 1, capped at 1.4 times the wind by `WindGusts`), along the
  sea's surface and moving with its water (`LayAlong`; laid upright and still on a 10 m sea she had gone over in seconds at
  some places), and leaves her 12 minutes four ways (`StormStartWays`): lying beam-on (held there, as the table holds her:
  left free she fell off stern to the sea in a minute or three and lived, 6 of 8, measured on the way to the tuning) with nobody pumping, the same with two at the
  pumps, held head to sea, and her sea anchor paid out by a hand from beam-on. `StormLine` says the share lost and the
  first, middle and last time; `WarningLine` what her `RollWatch` (`BoatStep.Watch`: her roll's rms and largest over the
  last minute and the minute before, the share of the minute water came aboard, the water in her) said 5, 2 and 1 minutes
  before she went. Tuned (B338): a great storm's crests reach `Breakers.StormReach` (8.5) times a gale's height over a
  gunwale, pour `StormBreaks` (8) times as fast, push with `StormSurge` (0.25) of a gale's surge, and come aboard as the
  `StormSquare` (3) power of how square her side faces them (all four 6.4, 6.4, 1 and 1 before, a gale's and below
  unchanged); her ballast 0.6 m lower (`ShipPlan.BallastLower`), her water's weight following all its run
  (`Bilge.Sloshes` 1; 0.8 since B339), her sea anchor 14 m2 (`ShipPlan.SeaAnchorArea`, 7 before). Dry she no longer goes over in the
  first gust (before: 5 of 24 lost in the first 1.2 minutes, from a sustained 1.4 gust and a 12 m crest together); she
  takes in about 5 m3 a minute lying beam-on and goes over at 40 to 60 m3. What the stiffer ship costs (B339): at `Bilge.Sloshes` 0.8 the flood test passes and, left beam-on with nobody pumping, she
  is lost in 19 of 24 (the first at 6.8 minutes, the middle start 10.1, the last 11.7), all 24 living handled; her sails
  cut to `ShipPlan.SailCut` (0.96) of her yards' box bring her three speeds within a twentieth (9.6, 9.1 and 7.6 knots);
  and one player still cannot row her into a fresh wind (-0.3 knots, `ShipOarsTests` fails, the owner's to rule; since B343 the wheel steers the oars and two rowers make 1.9 knots, one still falls off): her roll
  period fell from 5.1 s to 3.8 s, by the fresh sea's 4.1 s waves, and she pitches less, and the sea turns her off the wind
  (beam-on within two minutes) whatever the oars, ports, blades, trim or rudder are; three rowers hold her head (2.5 knots). `node tools/check/sailing.mjs storm`;
  `ShipInAStormTests` (long).
- **The wind on the hull, as far as the sails are down (B307, the user, 2026-11-24):** `BoatStep.Windage` pushes every
  boat's hull and rigging by 0.5 rho |w| (1 - set) (`windage` times the wind's part across her, `WindageAhead` times
  its part along her), flat, at her gunwale's middle, set the most any sail is set: counted always, she hardly worked
  to windward (0.2 knots made good at 40 to 50 degrees), so a set sail's push keeps the plan's speeds with it in, as
  B287 had it. `BoatDesign.windageAhead` is what the wind finds of her from ahead or astern; 0 (every boat but the
  ship) means the same as from abeam; the ship's is her beam over her length of her 120 m2, 30 m2
  (`ShipPlan.WindageAhead`): it is what lets one player row her into a fresh wind. Her rudder is B288's 2.4 m2
  (`ShipPlan.RudderArea`; B307's first build had 4, which turned her in 127 m but put her over under one sail in a storm
  wind across and broad); her turn hard over at about 6 knots is measured at a 0.342 set (`QuickRun.TurnSet`; 0.339 before B339's cut sails and lowered ballast, which there made 5.1 knots), 6.1 knots and 138 m:
  thin, since with the wind on her at a part set her speed and her circle jump with the set (0.335: 6.0 knots, 142 m;
  0.34: 6.5 knots, 134 m; 0.32: 3.7 knots). A great storm's breaking crests are
  `Breakers.StormReach` (8.5) and `StormBreaks` (8) times a gale's (6.4 both before B338), in how high their water reaches over a gunwale and how fast it comes
  aboard (`Breakers.ReachAt`, `InflowAt`, by the sea's wind strength, a gale's and below as B286 left them; the sea
  says them through `IBreakingWater.Reach` and `Inflow`; a gale's, `BreakingWater.Reach` and `Inflow`, are the hull's own). A bucket lifts 0.008 m3 a stroke (`Bilge.Bucket`) on every
  boat; the ship's hand pump 0.12 (`ShipPlan.PumpStroke`, `BoatDesign.pumpStroke`, `Bilge.pumpers`; the core's
  `CoreBoat.pumping`, and `QuickRun.Hands` puts the ship's crew at her pumps in the seas; the pump in a hand is B310).
  The ship's rows of the table lie 12 minutes (`QuickRun.ShipLieSeconds`). `node tools/check/sailing.mjs hull`;
  `HullWindTests`.
- **A raft of one's own (B182):** `OwnRafts` (the scene's "Own rafts", made by the builder) holds five spare
  rafts ("Own raft 1" to "5", `Boat.ownRaft`, stowed at the start). `OwnRafts.Ask` (once the debug panel's
  "a raft of my own", now the two-player tests': B255, below) gives the player who asks the one that is theirs (`OwnRaftBook`, by their sign-in id
  or "client <n>"; asked again, the same one), laid by `OwnRaftPlan.Where` 5 m to their right on water 1.2 m
  deep with 3 m of room round it, or at the nearest such water off the shore they stand on (out to 400 m), facing
  away from them, and puts them aboard; on a joiner the ask goes to the host (`NetSailor.AskOwnRaft`), who lays
  it and has the joiner board. A spare is a raft as any other (floated by the host, sailed by whoever is
  aboard); `Boat.IsTheRaft` (an awash design that is not a spare) is how the game, the tools and the tests find
  *the* raft. `OwnRaftTests` (core); `make/net.mjs <folder> 1000 local own` (`../Net/CLAUDE.md`).
- **The berth and the bell at the village dock (B255, replacing B215's two moored rafts and the debug panel's
  "a raft of my own"):** a bell hangs on a post at the dock head's end (`DockBell`, built by `Village.Bell` from the
  kit's parts). Struck with an empty hand (look at it, close a hand: the ring shows on it) while the berth beside the
  head is empty (`OwnRafts.AtBerth`: no boat within `OwnRaftPlan.BerthTaken`, 3 m, of it), the raft of whoever struck it, from wherever
  it was left with nobody aboard, or for one who has none the first spare no one owns (`OwnRaftBook.BroughtTo`, never another's) comes alongside, tied to the head's corner post and resting (`OwnRafts.Strike`, the berth is
  `OwnRaftPlan.Moorings(...)[OwnRaftPlan.Berth]`, "OWN RAFT n brought to the berth"); while one lies there the bell
  sounds flat and nothing comes. A crew member's stroke goes to the host (`NetWorld.StrikeRpc`); every machine hears
  it (`NetWorld.BellRungRpc`, "BELL rung" or "BELL flat"). Untied with someone aboard by a player who owns none, it
  becomes theirs (`OwnRafts.Update`, "OWN RAFT n cast off from the berth"), and the berth is free for another. Whose
  each is the host tells everybody (`NetWorld.raftOwners`, `OwnRaftBook.Text`), so a friend's machine has it when the host is gone. The
  scene has five spares (`OwnRaftsPart.OwnRaftsInScene`). Every laid spare is saved, owned or not (an unowned one with owner ""). `OwnRafts.Ask` still gives
  a player their own (the `own` and `dock` tests). `tools/measure/boats/bell.mjs [--film <folder>]`.
  **In fog (B67, the user, 2026-11-25: home is found in fog by the bell):** while fog lies over the bell
  (`Sky.FogAt`, 0.5 or more) and a crew member is aboard or swimming over `DockBell.AtSea` (150 m) from it, it rings
  by itself, a stroke each `FogRingsEvery` (6 s) of the game clock, on every machine alike from the weather and the
  crews (no message); in fog every stroke, struck or by itself, is full to 300 m and heard to 1,200 m
  (`FogNear`, `FogFar`; out of fog 3 m and 150 m). `node tools/measure/weather/fog.mjs bell`.
  **Resting (B197's rule kept):** a moored raft rests
  (`BoatAfloat.Settle`): its hull off, its body kinematic, set each physics step on the sea's height there and laid to its
  slope (`BoatAfloat.Ride`, five heights a step; over 300 m from the camera every fourth step, T85, and then set there, not moved, so the four steps' rise is not one step's speed; B345: the first ride after she is laid, and any ride whose sea rose faster than `BoatAfloat.SeaRisesAtMost`, 4 m/s, in a step, sets her there too: before it the Debug page's storm, which brings its sea at once, moved the ship resting at her pier 3 m in a step, 127 to 300 m/s, and the `sane` guard failed; a free boat beside her would have been struck at that speed), the sail not shaped; it stirs (`BoatAfloat.Stir`) when someone is aboard,
  something lies on it, it is untied, shoved, or struck by a moving body, and an own raft rests again after 15 s
  tied, empty and still. Only the machine that runs a boat rests her (B228; a copy is moved by that machine). An own raft tied to a post is saved tied, and loads tied to the same post on the same line (B226, save version 16; `measure/land/landing.mjs tied`). `measure/land/landing.mjs moored`;
  `make/net.mjs <folder> 1000 local moored` (`../Net/CLAUDE.md`).
  **Woken, she stays where she lay (B416):** a moored boat stirred with nothing aboard to rouse her (a leak, X16's
  burnt hull; a test's `Stir`) is kept where she rested by her lines: each physics step while tied `Berth.Kept` pulls
  her back across the sea to her resting place and `Berth.KeptTurn` to her heading (9 per second squared a metre, damped
  at 6 a second, `KeptStiffness`, `KeptDamping`), until crew, cargo or a shove rouses her or she is cast off
  (`BoatAfloat.KeepWhereSheRested`). And the gangway's plank ignores her colliders (`Gangway.ClearOfHer`): laid each step
  to her port inside her hull's convex collider, it shoved her 4.6 m/s off her pier the moment she was a body again and
  rolled her over (up -0.46, 16 m in 1.5 s). Before, woken alone the ship drifted 14.7 m in 30 s and each raft 4.6 to
  5 m on her painter; after, under 0.2 m. `node tools/measure/boats/moored-stir.mjs [--runs 3] [--seconds 30]`: the ship
  at her pier, each own raft and the village canoe at the berth, each woken and nothing else, how far she moved and her
  most heel. Awake the village canoe lists about 4 degrees on her outrigger (resting she rides level), so her heel is
  judged beyond that list.
- **Spares and stowing:** `BoatGear.Spare`, `HasSpare` (the raft starts with no
  spare spar, `../Land/CLAUDE.md`); `Boat.Stow` keeps the raft hidden until built.
- **Laid on the sea at the start (B134):** at its first physics step a lone boat
  that is not stowed is set where it floats on the sea there (`BoatAfloat.LayOnSea`:
  the sea's height under it plus `HullWater.Afloat`, the height over still water
  at which its weight is the water it puts aside), still. The scene puts boats
  at a fixed height, and under a swell's crest the starting raft was put wholly
  under the water, thrown 1.5 m out of it and turned over by the wind on its
  sail. `CoreBoat.LayOnSea` is the same in the core (`RaftTests`).
- **Aground and off again (B187):** the hull slides on the ground as wet wood on wet sand (`BoatAfloat.GroundGrip`, 0.3,
  its own physics material combined by the least, so the islands' 0.6 is not used). Where the bed is within
  `Oars.PoleReach` (1.6 m) under an oar it bears on the bed as a pole: `Oars.PoleBy` (3) times its push, falling to
  nothing at `Oars.PoleSpeed` (1.2 m/s), never less than rowing; so rowing astern shoves a raft off the sand in a few
  seconds. A player on foot (wading or ashore, hands empty) who walks into a hull leans on it and shoves it
  (`Sailor.ShoveBoat`: `Sailor.ShovePush`, 700 N, the way they walk, while within 0.3 m; `BoatAfloat.Shove`, taken each
  physics step), a joiner's shove sent to the host (`NetSailor`'s `shoving`). `node tools/measure/boats/aground.mjs` runs the raft
  in at the home beach, the wreck beach and the home reef (or lays it high, `--high`), rows astern, then shoves.
- **A chafed line parts (B291, D23; in play since B512, below, held by `ChanceMomentsInPlayTests`):** `LineChafe` (plain, in the core) is
  a sheet that wears where it rubs: loaded over `ChafesFrom` (0.3) of its strength it chafes, the harder the faster,
  frayed (the sign) after `FraysAfter` (600 s) at full load, and no faster loaded beyond it (`WearRate`, `FraysIn`; the
  user, 2026-11-24: hauled hard, about 10 minutes at the least however hard the wind; a gale frayed it in under 3); frayed and loaded over half its strength it waits as a
  chance moment (`ChanceBook`, `ChanceRule.ChafedLine`: 1 in 4 a minute at three quarters), eased under half it
  never parts. Parted, its sail lets fly (`Sail.SheetParted`, spilled as an unmanned sail is: no push); `Knot` makes
  it whole a little shorter (`KnotTakes`, 0.25 m) and unfrayed, `Renew` is a new line at the village. Its strength
  (`StrengthOf`) is the wind's push on its sail's whole area in a fresh breeze, 0.5 rho 9^2 A (the user, 2026-11-24: a
  worn line is a danger "from a fresh breeze up"; it was the push that breaks the mast, which only a gale nears): the
  raft's 595 N, its sheet hauled hard in 9 m/s loaded about three quarters. A sound line never parts. `LineChafeTests`.
  **In play (B512):** `ChafedLines` (plain, in the core, `ChafedLinesTests`) is one `LineChafe` for each sail's sheet of
  each crewed boat, by her name and mast (`PlaceOf`), its strength its sail's share of her area (`StrengthOf(design,
  masts)`: the ship's three a third each); stepped with each sheet's pull it tells what changed (`News`: frayed, straining,
  parted, held), eases a waiting line whose boat is no longer stepped or that is renewed, so its moment passes, knots
  (`Knot`) and renews tied up within `RenewWithin` (90 m) of the village's hearth (`RenewsAt`); kept and shared as
  `ChafeSaved` records (World). `Play/ChafedSheets` steps it on the keeper with each sail's pull (`Sail.Haul`: its
  `Force`, or on a boat another machine runs what her runner tells of it twice a second, `HaulsTold`, #1579), writes
  `Sail.SheetParted` on every machine, draws a frayed sheet's strands (`RubsAt` along it from its cleat; one springing
  while its moment waits) and a parted sheet's end flogging from the clew, and knots it for an empty hand looking at
  where it is made fast (`BoatRig.SheetMadeFast`; the cleat, or a ship mast's block) and closing. `CHAFE` lines.
  A load tells the crew the sheets it made whole too (`Load` hands back what to tell), and one who joins a keeper's game
  leaves the sheets they wore playing alone behind (`Keeps`, #1576).
- **Rammed, holed, never sunk by the fight alone (B295, D24; its core half):** `Ramming` (plain, in the core) is the
  hull strike both ways: the closing speed along the blow is shared out by the two masses (a push of `(1 + Bounce)`
  times their shared mass times it, `Bounce` 0.3), each hull loses its share of speed and is holed by it as on a
  reef (`Bilge.HoledBy`: nothing to 1.2 m/s, then half the square of the rest in litres a second, at most 12), the
  hull whose stem took it (`AtTheStem`, its fore 15%) half as much. A fight's holes go to `Bilge.fought`, held under
  `Bilge.FoughtMost`: three quarters of what her full crew bails (`FullCrewBails`, the design's rowers at a bucket
  each) less her own leak, so a crew bailing as hard as it can keeps her afloat; a reef's holes (`holed`) and the
  sea over the side are not capped. `Ramming.Strike` pushes both bodies apart at the point, one push both ways.
  `RamTests`. In play nothing calls it yet: two boats meeting are PhysX's, and `BoatAfloat.Touch` leaves another boat's
  touch alone.
- **Netcode** holds a body kinematic until spawned: anything measured from a
  boat's body at startup must allow for it (`BoatAfloat.SetUpBody`).

## Every boat about twice as fast (B362, the user: "About 2x faster")

Her hull in the water is as it was (her buoyancy, her drag and slide, her roll's damping: every boat lies, rolls and
rides a sea as before); what moves her ahead is stronger. Her sails drive her four times as hard along her line
(`Sail.Drives`, 4: the cloth's own push at the sail as before, `Sail.Force`, which a sheet carries, and three times its
part along her line more at her middle, `IBody.AddForce`, so it neither heels her, turns her nor pitches her bow down);
her oars sweep twice as fast (`strokeSpeed` times `HullWater.Swiftness`, 2), the crew's push is `Oars.Pulls` (2.8) times
the design's and the ship's station's power `Oars.Powers` (5.6) times, all three fading back to the design's from a strong
wind to a gale (`Oars.Swift`, `SwiftIn`), so into a gale the oars still make no way (B357); every oars' floor is twice the
knots; the wave-making drag and the ship's speed wall read her Froude number at half her speed (`HullWater.Swiftness`), so
her hull speed is twice as high (the ship's wall about 24.6 knots); `Oars.RudderGrips` is 2 m/s (3.9 knots; 1.15 before),
where her rudder hard over turns her as hard as her station's oars pulling harder. A first try halved the water's drag
along her line on every wet face instead: the dugout lying beam-on in a fresh sea went over (it had lived), and the
canoe made no way across a gale. `node tools/check/sailing.mjs speeds`, knots in a fresh wind, before and after
(2026-11-30):

| boat | 40 | 60 | 90 | 135 | 180 | rowed, calm | rowed, fresh |
|---|---|---|---|---|---|---|---|
| the raft | 3.01, 3.58 | 3.01, 5.99 | 3.38, 7.82 | 4.28, 8.15 | 4.48, 7.98 | 2.86, 5.68 | 1.71, 4.29 |
| the village canoe | 1.02, 3.83 | 2.17, 6.04 | 3.15, 7.84 | 3.74, 7.67 | 3.81, 7.08 | 4.07, 8.46 | 3.18, 7.42 |
| the ship | 2.36, 3.61 | 4.31, 7.56 | 9.42, 15.00 | 8.98, 16.60 | 8.03, 12.54 | 4.68, 9.80 | 2.48, 6.23 |

Heel unchanged (the raft 3.4 to 4.2 degrees on average, the ship 3.3 to 4.7). Running she gains least: she outruns her wind.
The passages to the first four cities (`dotnet run --project core/Islands -c Release -- winds 1 <folder> --speeds <file>`,
the speeds from `passage 1 --speeds <file>`), hurried real minutes, the median of 32 departures, before and after: Rik by
raft 58, 34 and by ship 40, 21; the second city 139, 73 and 80, 47; the third 203, 116 and 116, 75; the fourth 247, 139 and
151, 87. The fair-weather paces the asks and the chart read (`BoatPace`) are as they were (the user's question).

## Seeing past the sail (B77)

Aboard, the sail is drawn see-through in this player's own view where it is in
the way: a fixed screen-door pattern (a 4x4 dither, nothing random) leaves out
up to 80% of its pixels where it is nearer the eye than 3.5 m (none from 7 m)
and within 0.2 of the view's height of the view's middle (none past 0.55). Its
edges and the far parts still read as a sail; its shadow is the whole sail.

- `Boat/Sail` (`Shaders/Sail.shader`, the library's `Kit sail`): URP's Lit with its
  colour and depth passes clipped by `Shaders/SailSeeThrough.hlsl`; the shadow
  pass is Lit's own. The boats' sails and pennants use it, and the
  city kits' pieces in the sail look (`CityLooks.SailLook`: chalk's windmill, the hulks); the other cloth (the clothes, a rolled sail, the loom) is the kit's `Kit cloth`.
- `SailSeeThrough` (a static class, no MonoBehaviour): before each camera
  draws, it sets the shader's global on only for `Camera.main` in Play mode
  with `Sailor.Mine` aboard; every other camera (the Scene view, reflection
  probes, a tool's own camera) and every other player's machine see the sail
  whole. `SailSeeThrough.On = false` turns it off (the tools' "before").
- Check: `node tools/measure/boats/sail.mjs [folder]` (Play mode, about a minute): the raft
  turned so its sail stands between the eye and the home island; how much of
  the way ahead shows through the sail, the middle's contrast whole, seen
  through and with no sail, and the pixels the see-through changes from 10 m
  off and from another camera at the eye (none beyond drawing it twice).

## The tiller stays where you leave it (B191)

A hand on the tiller moves it while A or D is held (`Rudder.Turn`, `Rudder.TillerRate` 40 degrees a second, to
`Rudder.Most` 35 either way), and it stays where it is when the keys or the tiller are let go (`Rudder.set`); no new
button (D7). A helm's or a test's `Boat.steer` is laid on top of it as before. The host's rudder is every machine's
(`NetBoat`'s rig), and the raft's is saved (`SaveGame.rudder`, version 14). `core/Tests.Boats/TillerTests.cs`: set 10 degrees
and let go, the crew at the mast, it holds within 1 degree for a minute and the raft turns by it.

## The ship's wheel (B262)

The ship (`BoatDesign.wheel`) has no tiller bar: her `Grip.Tiller` handle is on her wheel on the wheel deck, the hand
on its rim at `ShipPlan.WheelHeldAt` (30 degrees up from her starboard side: `ShipPlan.WheelGrip`), the rim turning
through it (a hand following a spoke jumped 45 degrees at each change of spoke, 0.21 m from its grip). A or D turns it at `Rudder.WheelRate` (14 degrees of rudder
a second: hard over to hard over in 5 s, the tiller's 1.75), and it holds where it is left as the tiller does
(`Rudder.set`). The wheel drawn turns `ShipPlan.WheelTurnsOver` (a turn and a quarter) from amidships to hard over,
its top to the side the bow goes (`ShipPlan.WheelTurn`, `ShipLook`'s "Wheel", by `Rudder.angle`, so a second player
sees the host's). The rudder is hung at her stern as before; her turning circle is the rudder's (B270, 116 m at 6
knots), not the wheel's. Rowed slower than her rudder grips, the wheel steers the oars too (B343, the ship's oars above). The autopilot peg stands beside the wheel (`ShipPlan.Peg`). `core/Tests.Boats/WheelTests.cs`. Since B359 the wheel also sails her (below).

## The ship sailed from her wheel (B359, D51)

The user (2026-11-29): "I just wanna be able to move the damn ship". One hand on her wheel sails her (`WheelOrders`, plain,
in the core, run by `BoatStep` on a design with `wheel`): A and D steer as before; W and S give her crew an order
(`SailOrder`: furled, half sail, full sail), the hand's forward and back reaching the host as the wheel holder's
`ICrew.Throttle` (`Sailor.Work`, `NetSailor`'s work line), moving how much sail is wanted (B371, below),
the first move from how her sails are set (`WheelOrders.MostSet`). Each physics step `WheelOrders.Work` hauls each sail toward
the order's set at `HaulRate` (0.35 a second, the halyard's own) and trims its sheet to `Sail.BestSheet` at `TrimRate`
(40 degrees a second), skipping a sail whose sheet or halyard a hand holds or a guest trimmed within
`BoatHelm.HandTrimHolds` (1 s; `BoatStep.SailHeld`, `BoatHelm.TrimmedByHand`). The wheel never rows her: her oar place does
(B371, below). Sail ordered while she is tied casts her painter off (`WheelOrders.CastOffAsked`, `BoatHelm.WorkTheWheel`, a
`WHEEL ... cast off` line), so the gangway lifts and she sails off her pier. Letting go of the wheel with an order given
and her untied holds her heading (`BoatHelm.HoldCourse`: the peg's helm, its lashing shown, but it does not let go near land;
the lashed peg still does). The order is shared (`NetBoat`'s `orders`, `BoatHelm.SailOrdered`, `ShowOrder`) and said in the
debug panel's news (`WheelOrders.Said`). Hearing the wheel runs before a resting boat's early return, so the order is
heard alongside. Since B369 (below) the sheets, halyards and rowing station are no longer a player's places. **Her crew are seen at her lines (B363):** a hand for each mast (`ShipLineHands`, plain, in the core; drawn by
`ShipLook` as one of the city's people, `PeopleShapes`, standing, walking and at work: B368) stands by its mast, and while that mast's sail is raised or lowered
(and `Lingers`, 1.2 s, after) walks to its halyard at `WalkSpeed` (1.4 m/s) and hauls hand over hand; a sheet trimmed
faster than `MovesSheet` sends it to the sheet; then it walks back. It reads only the sail's set and sheet, which every
machine is sent, so every player sees the same hand at the same line; a player holding that mast's halyard or sheet
takes its place and it is not drawn. `ShipLineHandsTests`.

- **Measured (core):** from the wheel at full sail in a fresh wind she makes 9.39, 9.13 and 7.23 knots across, broad and
  running against `ShipPlan.PlannedKnots`, then 9.4, 8.8 and 7.6 (`QuickRun.ShipFromTheWheel`, 300 s after 600 s; within a
  tenth, `WheelOrdersTests.FromTheWheelSheMakesHerPlansSpeedsWithinATenth`, long); head to a fresh wind with full sail
  ordered and nobody at her oar place she is not rowed (`TheHelmNeverRowsHerHerOarPlaceDoes`); tacking through the wind
  takes a hand at her oar place (B371's "In irons", below).
- **In play:** `node tools/measure/boats/wheel-sail.mjs [--film <folder>] [--leg 60]`: from her pier in a fresh wind, the
  wheel taken and nothing else, forward twice, a reach, a tack, a run, the wheel let go, furled and a calm rowed, each
  leg's speed, set, trim and oars, the things touched (1), and a film from behind the player. Once her sails are made she
  is laid in open water (B365: the first place 3 to 12 km from her pier with no island within 3 km), so her legs at
  about 15 knots never reach land.

## One helm sails every boat; the crew have roles, not stations (B369, D52)

The user (2026-11-30): "I could never get the sails up". `docs/design/adr/0052-crew-have-roles-not-stations.md`.

- **The helm sails each boat alone** (since B371 the helm is her sail place and the oars are her oar place's, below):
  every design with a sail and no motor (`WheelOrders.SailsFrom`: the ship, the
  canoe, the raft, the longship) runs `WheelOrders` from its helm, the wheel or the tiller (`BoatHelm.WorkTheWheel`,
  `BoatStep.Step`, `CoreBoat.Tick`): A and D steer, W and S order furled, half or full sail (`Sailor.Work` sends the
  tiller's forward and back as `Throttle`), her sails are hauled and trimmed by themselves, ordering sail casts her
  painter off, and letting go of the helm holds her course (the peg). The helm never rows her: her oar place does
  (B371, below). The canoe's paddlers steer by her helm while they paddle, at any speed
  (`Oars.SteerBy`'s `atAnySpeed`; her rudder alone could not turn her through the wind), and once sail is ordered her crew
  bail when water lies in her (`BoatStep.CrewBail`, over `CrewBailsPast`, a hundredth of her hold): sailed alone at full
  sail in a fresh wind she shipped water with nobody to bail.
- **No stations for a player:** `WheelOrders.PlayersTake(design, grip)` is false for the sheets and halyards of a boat
  sailed from her helm and for the single oars of a crewed boat (her rowing place is a player's, B371); `Sailor.FindLookingAt` skips them, so no aim
  ring shows there. The raft's oars and rowing place stay a player's (she has no crew). The handles are still built and
  still carry the lines drawn and the crew's work, and a test's `TestGrab` still takes one (the hands' guards measure
  a hand on a line).
- **What a player can take aboard the ship:** before, the wheel, the oars (port, starboard), the rowing place, three
  sheets, three halyards, the bucket, the anchor line, the peg, the painter, the horn and the spare spar; now the wheel,
  the bucket, the anchor line, the peg, the painter, the horn, the spare spar and the chart at her chart table; since then
  also her oar place (B371), her hatch (B415) and her harpoon gun (B297)
  (`tools/measure/boats/helm-sail.mjs` prints both lists for each boat).
- **The held mark shows the helm's four ways:** at a helm that orders sail (or a motor's tiller) the held mark low in
  the view has arrows up, down, left and right (`Marks.Keys(mark, design)`, 3); before, it showed only left and right,
  and nothing told a player that forward set the sail.
- **The navigator's place:** `ShipPlan.Navigator`, on the wheel deck by the chart table (`ShipPlan.ChartTable`, where
  `ChartSheet` stands the ship's lectern), one of the wheel deck's places. The chart drawn ends the track of the boat its holder is on with an
  arrowhead the way she goes (`ChartDrawing.WayGoing`), so the navigator reads where she is and which way. A role a
  second player takes by standing there; what more it knows is P7's to find on paper.
- **Checks:** `WheelOrdersTests` (core): `OnlyTheHelmSailsHerTheLinesAreNoPlayersPlaceAndEveryBoatHasAnOarPlace`,
  `TheRaftAndTheCanoeSailFromTheirTillerAlone` (`QuickRun.FromTheTiller`), `AtHerOarPlaceTheCanoesCrewPaddleHerAndTheRaftsPlayerRowsHerAlone`.
  In play: `node tools/measure/boats/helm-sail.mjs --boat ship|canoe|raft [--film <folder>] [--leg 60]`: from her
  start, the helm taken and nothing else, full sail, out of harbour away from the land, then in open water a reach, a
  tack, a run, the helm let go, and laid where she left harbour to come in: steered at where she lay and furled near it.

## Two places drive every boat: the sail and the oars (B371, D52 amended)

The user (2026-11-30): a raft built from the wreck has no crew, so a rowing crew can't always be there, but one control
scheme serves every boat; the stick's left and right steer and its forward and back set the power. No mode button: you
walk to the other place.

- **The sail place** (her helm: the wheel, the tiller): A and D steer as before; W and S move how much sail is wanted
  (`WheelOrders.Wanted`, 0 to 1) at `SetRate` (0.5 a second at full deflection, so 2 s from furled to full; a stick
  past `Dead` 0.15 moves it in proportion), and it stays where it is let go. Her sails are hauled to it and trimmed
  by themselves (`WheelOrders.Work`). `Order` (furled, half, full) is only its band (`HalfFrom` 0.25, `FullFrom` 0.75),
  for the news. The helm no longer rows her: before, with sail ordered in a calm or a foul wind her crew took her sails
  in and rowed (`RowsIn`, `FoulWithin`, `FairPast`, gone). Shared as a percent (`NetBoat`'s `orders`,
  `BoatHelm.SailOrdered`; -1 none), and `BoatHelm.SailWanted`.
- **The oar place** (her rowing place, `Grip.Rowing`, now a player's on every boat: `WheelOrders.PlayersTake`; a crewed
  boat's single oars still are not): W and S set the stroke (ahead to backing water) and A and D pull one side harder
  (`Sailor.Work`: the hands' `OarPort` and `OarStarboard` are the stroke plus and minus the turn). On the raft one hand
  on it takes both oars and the player rows as before (B318). On a boat with a rowing crew (`BoatDesign.crewedOars`: the
  ship, the canoe) the hand holds the place itself and its stroke goes to the crew: `BoatStep` reads the hands' efforts
  on her oars as the crew's stroke (`CrewStroke`, the mean of the two sides; the difference turns her), and her oars
  are rowed at her crew's strength (the ship's station's whole power, the canoe's paddlers), B354's floor and B343's
  wheel on the oars holding as they did for the helm's crew; with nobody at her helm, left and right there also move her
  rudder as a tiller would (it stays where it is left): the canoe's paddles alone turned her 1 to 7 degrees in 6 s. `BoatHelm.CrewRowing` is now that stroke.
- **The held mark** at the oar place (or both oars taken there) shows all four arrows (`Marks.Keys`, `Mark.Rowing`), and
  each place's hint names its four ways (`Handle.Use`).
- **The sail stays the helm's (the user, 2026-12-01):** taking the oar place never furls her; with her sail still set
  (`Handle.SailStillSet`, a sail over `StillSetFrom` 0.05) the oar place's hint, and the raft's oars', ends "her sail is
  still set: furl it at her helm (hold S there)".
- **Why a rowed raft turns in a calm (B347):** her sail left set. Rowed from still with the tiller amidships for a minute
  (the core, a hand at her tiller), furled or her mast gone she goes dead straight at all four headings (0.0 degrees, 174 m);
  on the swell alone she wanders 3 to 10 degrees a minute, by heading; with her sail set the wind of her own way fills it
  and turns her 76 to 101 degrees a minute toward the side it is sheeted to (84 to 124 m made). A thing the player sees,
  and the oar place's hint names it, so it is left. `RowedInACalmTests`.
- **In irons:** head to wind with nobody at her oar place the ship's sails go aback and she drifts astern; from the
  wheel alone she does not tack through a fresh wind (`QuickRun.ShipTacks(oarPlace: false)`: not round in 300 s). With
  a hand at her oar place setting a hard stroke while the wind is within 50 degrees of her bow she is round within 20
  degrees of the other reach in 41 s, at 3.34 knots at the least (`SheTacksThroughTheWindHerCrewRowingOnTheOarPlacesStroke`).
- **Speeds (core, a fresh wind 90 degrees off, `WheelOrdersTests.SailingAReachIsFasterThanRowing`):** the raft 7.60
  knots at full sail against 5.65 rowed by her player alone; the canoe 4.33 against 3.04 paddled by her crew; the ship
  15.62 against 7.01 rowed by her crew. In a calm the canoe paddled makes 1.36 knots into a 0.5 wind and the raft rowed
  alone 5.42.
- **Checks:** `WheelOrdersTests` (core); in play `node tools/measure/boats/helm-sail.mjs --boat ship|canoe|raft [--film
  <folder>]` (forward held to full sail, out, a reach, a tack through the wind with the oar place when she stalls (the
  canoe's helm put hard a-lee from her reach with all her way on; she still stalls 42 to 47 degrees off the wind in most
  runs and is paddled round: in the core the bare canoe comes about from her tiller in 24 s, but with her outrigger's
  float lashed on she does not come up from the reach at all, even with three times her rudder, which points at the
  float (not found out; not mended)), a run, the helm let go, the oar place taken with her sail set (its hint, and her sail still set 3 s on), then
  furled at the helm and rowed in from her oar place against the wind; the raft with the wind across her way home, as
  one player alone rows her into a fresh wind at about 1.3 knots, which the user keeps hard); two players:
  `make/net.mjs <folder> 200 local shipwheel` (a guest at her wheel, the host at her oar place).

## Two pairs of eyes in a strange bay (#1711)

- **The crow's nest stands over the main topsail's yard** (`ShipPlan.NestHigh` 18.3 m over the main deck, 11 before), on the topmast, over all her cloth; the main mast's ladders run on to it
  from the same feet. `Mast.RoundAt(y)` says what stands at a height: the lower mast to its `Cap`, over it the thinner topmast abaft it. `ShipPlan.MadeFastAt` keeps stays, backstays and lifts under
  its floor. The eye there is 22 m over the sea (`ShipPlan.NestEye`).
- **The courses are cut to be steered under:** each foot's middle is drawn up to `SailShape.OverTheHelmsEye` over the helm's eye, its corners left for the sheets. A look only: the sums still push by the plan's own box
  (`ShipPlan.SailArea`), so her speeds are as they were. `SailSeeThrough` is for the small boats now: from the wheel and the nest nothing of the ship's cloth is near enough and in the view's middle to be thinned.
- **Two oar orders at the helm of a boat with a rowing crew** (`WheelOrders.OrdersTheOars`: the ship, the canoe): her sail all in and S held on for `BackAfter` (0.6 s), her crew back water for as long as
  it is held (`OarsBack`); A or D with it pulls one side against the other (`Backed`). Tied up, or with a hand rowing at her oar place, it does nothing. From 8 knots, sails in, in the core: she stops in 35 m; she turns
  with her stem going on 38 m, 75 by the rudder alone. `core/Tests.Boats/OarsFromTheWheelTests.cs`.
- **Measured** by `core/Experiments/E1711` (`seen`, `bays`): `docs/research/experiments/1711-eyes-aloft/README.md`.

## The ship made as a home (`-ship-made`)

`ShipMade` (plain, in the core) draws the same ship as a place a crew lives in, beside `ShipParts` and off by default; the study with its
pictures, its weak places and what is left for Unity is `docs/design/studies/ship-made/`. A `ShipDress` says her age (new, lived in, the last night), how
far she is built on the slip, her name, her berths, her keepsakes (`CityKind.keepsake` says which city gives which) and how her sails
are; `ShipMade.Pieces` hands out a building kit recipe for each thing that moves by itself (the hull, the rooms, the wheel, each mast,
its yards, its sails), in the hull's frame, which `ShipMadeShown` puts on the pivots the old look has. `ShipWright` lays planks and
timbers with their painted grain (`GrownSkin.uvs`). Every place is asked of `ShipPlan` and `ShipParts`; `core/Tests.Boats/ShipMadeTests.cs`
holds her plan's sum, her triangles (60,000 outside, 40,000 inside, whatever she wears), her walkways and her yards' swing clear. Pictures without Unity: `node tools/kit-bench/scenes.mjs docs/design/studies/ship-made/views.json <folder> [--only parts of names]`.

**In play** (compiled against Unity's own assemblies, not yet seen in Unity; `core/Tests.Boats/ShipInPlayTests.cs`):

- **Her story** (`ShipStory`, `ShipLook.Story`): her name, the keepsakes of the cities she has called at, the last
  night. What is paid for of her is not here: `CrewBook` (`Asks/`) counts it. New until her first call, lived in after it. One line of text, saved (`SaveGame.shipStory`, version 36) and shared
  (`NetBoat`'s `story`, through `BoatSharing`); any change draws her again. The Debug page has rows for the next keepsake,
  the last night and new; `-ship-made lived-in` or `-ship-made last-night` starts her there, for the tools.
- **Laid and drawn:** `ShipLaid` (a worker) parts her pieces by what they move with and her insides by room; `ShipMadeShown` makes the meshes 8
  skins a frame and swaps them in at once. Past 40 m her lighter shape (`ShipLight`, the kit's `KitCollapse`) is drawn, past 150 m the stand-ins in
  her own colours. A room is drawn from inside it or before its door, hatch or port (`ShipRooms`); else the dark stands in its ways and under
  the deck's seams. Hidden means `forceRenderingOff`, never `enabled`, which the stowing and the stand-ins count.
- **Sails:** the game's own cloth with a picture soaked in (`ShipSailPaint`, `SailCloth.hlsl`'s `_SailMark`): `_SailMarked` is the share of the
  picture the cloth shows from its head, below zero when the yard has gone over; `_SailStained` lets the sun through it take its colour.
- **`played`** on a dress leaves out what the game puts aboard itself: the peg, the chart's lectern, the charm board, her anchor.
- **Ground tackle on the fore deck** (`ShipGround`): the hand, the coil, the cone, the painter and the stone at the port cathead. Only the look and
  the handles moved: `Anchor.cleat`, `SeaAnchor.stem` and `PainterCleat`, where they pull at her, are as they were.
- **Lamps:** `ShipLampLights` picks the six nearest that can be seen, `ShipLampsShown` lights them and hangs a glow on every one.
- **At a city:** `City/Game/ShipAtCities` gives the keepsake when she lies still by the quay (`ShipCalls`) and stands her paid pieces (`CrewBook.Here.PiecesPaid`) on the yard's slip.
- **As the game draws her, without Unity:** a bench scene's key with the word `played` (`ship-played-port-way`).

## The ship on the slip (`-ship-on-the-slip`, off; it needs `-ship-made`)

The whole yard, her five stages by days' work, and her launch (#1655); the study with its pictures and film: `docs/design/studies/ship-on-the-slip/`.
Without the switch the older slip (`ShipMadeSlip`) stands as before. All plain, in `core/Tests.Boats/SlipTests.cs`; Unity's half is `City/Game/SlipInPlay`.

- **`ShipDress.onSlip`** makes `ShipMade.Pieces` hand to `SlipShip`: her own parts (`ShipMadeHull` and the rest), `done` eighths of the way
  to the next stage, `more` planks beyond that, `only` one plank by itself, `greyed`, `unlaid` (the yard with nothing of her). What is on her when: `SlipGrowth`.
- **`SlipLie`** is a city's slope; `World` puts a place of hers over the sea. In her own frame the ground is flat at `SlipYard.G` (-6.7, lower
  than `ShipMadeSlip.Ground`, so that one can walk under her). Everything of the yard lies within 8 m of her middle line and `headEnds` of her bow.
- **`SlipLaid`** merges it all, a mesh a look: at most 51,953 triangles in 50 draws outside, 23,608 within. `SlipWalk` is every floor and wall as boxes.
- **`SlipLaunch(lie)`** is the launch as poses by seconds since the call: no odds, worked out in about 0.1 s. `Ring` is the wave it opens.
- **`SlipSeen.Look`** is why she never grows while somebody looks: only a plank (or a frame) each `WatchedEvery`; all the rest waits `UnseenFor` unseen.
- **`ShipStory`** keeps the launch, where she rests and the wedge, at its line's end once she is launched; what is paid, and when, is the crew's book's (`CrewBook`, `Goals/SlipDays`).
- **`BoatAfloat.Carried`** holds a boat to a way of its own (the launch) in place of the sea; given nothing back it lets her go. A save meanwhile keeps where she will rest.
- **Gotchas:** her keel is deepest amidships, so blocks as high as her ends would stand in her way: they are split down once the cradle has her (`BlockTop`).
  The staging abaft `StruckForTheLaunch` is gone by the launch, for her middle is broader than her stern.

## The ship sized to the player (B360)

The user: the wheel's middle and the rails were at his eyes. The ship was the right size: aboard her the player knelt,
as on the raft (`Sailor.eyeHeight`, 1.0 m over the deck). Now on a walked ship (`ShipWalk.Walks`) the player stands
(`Sailor.EyesAboard`: `standHeight`, 1.6 m, the plan's `ShipPlan.Eye` 1.62; another player's body the same in `NetSailor`),
so her rails (`ShipPlan.Rail`, 1 m) are at the waist; her wheel is smaller and its hub higher (`ShipPlan.WheelAxle` 1.1 m,
0.95 before; `WheelDiameter` 0.9 m, 1.2 before), its top 1.55 m, under the eye. Her decks, doors (headroom 1.95 m) and
stairs are as they were. Her sailing is unchanged (the crew's weight is still taken kneeling, `ICrew.High`).
`node tools/measure/boats/ship-sized.mjs <folder> [--eyes 1.0]`: the eyes at her wheel and her rail, and a picture of each.

## The ship's faults (B361)

- **No plain deck over her hatch, no yard through her:** `ShipLook` hides the boat's own plain hull, deck, masts and rail
  oars, and keeps them hidden once she is unstowed (`Boat.KeepHidden`: before, unstowing showed every renderer it had hidden
  at the start, the plain deck at -0.4 m over her hatch's stair and her own masts beside the kit's); a mast's own cloth,
  yard and lines show only while its sail is set (`ShipLook.ShowSetSails`, `FurledBelow`), the kit's furled sail on its
  square yard while it is down; her sails start with their yards square (`Sail.Show(maxBoom)`), not fore and aft through
  her masts and castles.
- **Her sheets run from blocks on her rail:** each sheet is drawn from its sail's lower corner down to a block on her main
  deck's rail on that side (`ShipPlan.SheetBlock`, `BoatSheets.OverHerSide`), not across her deck from a cleat amidships, and not
  at all while the sail is furled.
- **A jump on her deck is a jump:** a jump goes over only out past her side or her ends (`ShipWalk.OverHerSide`) where
  no deck is within a step; anywhere else aboard her it is a hop on the spot (`CrewSums.Hop`, 2.4 m/s up, `Sailor.Hops`).
  Before, any place with no deck within a step 0.7 m ahead (her hatch, a raised deck's edge) was her edge, and the jump
  dived through her into the sea. `node tools/measure/boats/ship-jumps.mjs`: ten places on her decks and one at her rail;
  3 of 10 left her before, 0 after. `tools/views/near/ship-faults-views.txt` pictures each fault.

## The rail and its peg (`-find-the-way`, off; #129)

A low rail round the raft with a cut every 5 cm and one peg in a loop by the helm (`Grip.RailPeg`, a handle carried as the bucket is). Taken
in a hand, the cut under what one looks at wears the ring (`Sailor.CutAt`); let go, and the peg stands in it (`RailPegPlan.UnderTheLook`: by the
sea's own level, within 3 degrees from the helm). Take it out again the same way. No button (D7). With `-raft-made` the rail is raised to
0.92 m over a side that carries the rack or the shelter (`RaftMadeShown.Carries`). A head moved 10 cm sees a peg ahead 3.5 degrees off and one
abeam up to 12, so it is set and read from one seat. `RailPegPlan` and `RailPegHeld` (`../BoatPlan/`) are the rule, `RailParts` the rail,
`BoatRailPeg` (`boat.Gear.RailPeg`) lays them. Her runner keeps the cut, others ask (`NetBoat.AskRailPeg`) and are told a byte, a late friend too;
saved as `railPegs`. Tests: `core/Tests.Boats/RailPegTests.cs`. A sheet may cross the rail at some trims: a rope over a pole.
On the port rail a shell hangs on a cord (`RailPegPlan.CordHook`, swung by `SwellCord`): it hangs plumb while the deck tips under it, so the swell's long slow swing is seen on board.

## The autopilot peg (B253)

A peg on the stern by the tiller on every boat with a sail (`Grip.Peg`, a handle: look at it and close a hand, D7).
Taken, it lashes the tiller (a rope from the peg to the tiller shows, the same on every machine) and the boat holds the
compass heading it had then (`BoatHelm.Peg`, `PegHeading`): each physics step `BoatHelm.HoldPeg` puts the tiller over by
`PegPlan.Steer` (a plain helm with a little damping, as `Autopilot`'s) and trims every sail of the craft to
`Helm.BestSheet`. It lets go (a wooden knock, and `PegLetGo` says why) when the peg is taken again, when a hand takes
the tiller, or when land is within 100 m (`PegPlan.LandNear`, sixteen bearings at 25, 50, 75 and 100 m, once a second):
it never steers onto a shore. Only the machine that runs the boat steers (B228); another's taking goes to it (`NetBoat.AskPeg`) and the
lashing is shared (`NetBoat`'s `pegged`). `PegTests` (core); `node tools/measure/boats/peg.mjs [--minutes 5] [--film <folder>]`: the
raft in the open sea in a fresh wind, the peg taken, the player walking the deck while the heading is read every 2 s,
then the tiller taken, the peg worked twice, and the raft laid 60 m off the dock head (it lets go).
With `-a-ship-that-stops` (#1693, off) hands turning her from the oars take the course from her crew
(`PegPlan.SteeredFromTheOars`, `BoatHelm.HoldPeg`); without it a wheel let go is held against them, and one person who
leaves it to row back for a mate rows against their own rudder. The rescue sailed whole: `core/World/MateRescue.cs`,
`MateRescueTests`; what she does and how two do it: `docs/research/experiments/1693-a-ship-that-stops/`.

## The rudder seen (B36)

On the tiller's pivot, so it turns with `Rudder.angle` about the same stock
as the bar: the blade's trailing edge to the side the bow turns toward and the
bar the other way (`BoatLook.BuildRudder`, `RudderBlade`, `RudderEdge`,
`RudderBladeAngle`). Drawn only: no collider, no force.

- the raft and the dugout: a steering oar trailing over the stern;
- a planked boat: a blade hung on a stock at the sternpost;
- the motor canoe: none (its leg is its rudder).

## Checks

- `node tools/measure/boats/polar.mjs [Raft Canoe Longship] [--wind 0-4] [--sail 0.5] [--pair 2 | --outrigger] [--flat] [--seconds 60] [--woven]`
  (the sailing measurer, `PolarProbe`): sails each boat on autopilot at fixed
  angles off the wind and prints its boat speed table: speed, tilt, sideways
  drift, speed made good upwind and the most water shipped (its crew bails).
  `--wind` takes the wind by hand (until B22 the weather set it back at once,
  and every run sailed the weather's wind). The cheap check that a physics
  change didn't break the boats.
- `node tools/measure/boats/fast.mjs [wind 0-6, default 2] [degrees off the wind, default 0: into the waves] [seconds, default 60]`:
  the motor canoe at full throttle on autopilot in open water, 4 km from land:
  each ten seconds its speed, how long it has been clear of the water, its
  longest flight, its hardest landing and the water in it.
- `node tools/measure/boats/rudder.mjs [folder] [wind 0-6] [look down]` (about six minutes,
  Play mode): the scene's raft made each of the raft, the canoe and the
  longship, rowed ahead with the tiller hard to port, amidships and hard to
  starboard for 10 s each: the blade's angle as drawn, the bar's side, the yaw
  gained; then, from the helm's eyes looking aft and down, whether the blade is
  in the frustum, what a ray to its middle hits (the colliders, and the drawn
  hull: the colliders are convex, and the eyes are inside one), and how many
  of 49 points on the blade above the sea are seen. With a folder, a picture
  of each.
- Does a boat float on the drawn water: `tools/measure/sea/float.cs` (`sea-and-waves.md`).
- The boats' sounds (the sail flapping, the rope that raises the sail, the
  oars, the anchor): `../Sound/CLAUDE.md`.

## Lightning on the mast (B290; in play since B511, held by `ChanceMomentsInPlayTests`)

`MastLightning` (core): in a storm with lightning (`FlashNear`: Storms' sites and the fronts' storm cells, their flash,
the nearer the heart the more) a boat's tallest whole mast takes a charge (`Charge`: 1 at the ship's 21 m main mast where
a storm flashes half its most, up to 2; the raft's 4.3 m mast 0.41 at a great storm's heart, the canoe's too low to
glow). Over 0.25, St Elmo's fire glows in the 20 s spells of the clock the seed lights (about 0.6 of them), and the glow
is a chance moment (`ChanceBook`, `Glow` its brightness, about 1 in 6 a minute of glow at a charge of 1); the glow gone,
it passes. Taking sail in lowers the odds (the user, 2026-11-24): the sign, and so the odds and the glow's brightness, is
the charge times `TakenIn` of the struck mast's sail set, `FurledOdds` (0.5) furled up to 1 set: 1 in 6 a minute set,
1 in 12 furled. Struck, the mast splits (`Sail.SplitMast`: its sail's area 0 and drawn slack, `BoatSails.Shape`), the boat sails
on the others, until a spar is stepped (a spare or the village's new mast: `BoatStep.StepMast` mends every split sail
and leaves the other masts' sails as they were set, a burnt sail still burnt, #1363, #1637; `BoatStep.NeedsAMast`, `BoatRig.NeedsAMast` say a split sail wants one, and the hands, the village's mast, the
network's shared broken mast, the save and the debug helm ask it), and anyone on it higher than 2 m over the deck is thrown down (`ThrowsDown`, B296's `KnockedDown`). Given
the boat's patches' fire (`Step(..., fire)`, X14's `PatchFire`), the bolt heats them at the struck mast's head
(`MastLightning.Head`: the ship's truck, another boat's mast top over `mastForward`; `AStrikeHeatsThePatchesAtTheStruckMastsHead`). The
glow, the hum, the flash and crack at the mast, the fall of the sail and the sailor are the Unity half.

**Rare and sure (experiment #1343, off by default, `-glow-held`, `HeldGlow`):** the glow is one sign a storm, held while
the charge lasts and not followed by another until the storm has passed (`MastLightning`'s `spent`), at `HeldGlow.Rate`
(0.244) of lightning's odds (`ChanceRule.LightningHeld`), the struck mast's sail furled leaving `HeldGlow.Furled` (0.2):
on the ship in a usual storm 69% of glows strike with the crew idle and 20% furled, 4 to 28 minutes after the glow.
`HeldGlowTests`; the answer: `docs/research/experiments/1343-rare-sure-glow/README.md`.

**In play (B511):** `MastLightnings` (core) keeps a `MastLightning` for each crewed boat by her name, placed as the
freak wave's (`FreakWaves.PlaceOf`), steps them on the game's one book and says which boat was struck at which mast
(`Step`); a moment waiting for a boat no longer crewed passes; `Glowing` finds the glowing boat from the shared moment's
place on any peer, `Bright` its sign (never under `Faint` while it waits). `MastLightningsTests`. The Unity side is the
meteor's `MastLightningInPlay` (`../Meteor/CLAUDE.md`, "The lightning").

## A boat hook and an oar held (B294)

`HeldPole` (core): a pole gripped at its end, its tip `length` beyond the hand (`BoatHook` 2.4 m, 2 kg; `Oar` 2.6 m,
3.5 kg). `Fend` presses the tip on another body as a stiff arm (3,000 N a metre pressed in, never more than 300 N), the
push on that body at the tip and the same back on the holder's at the hand, so a boat fended off slows and is pushed away
by its own physics. `Strike` gives the struck body the blow's impulse and returns the blow (half a third of the pole's
mass times the tip's closing speed squared); `Knocks` says a blow of 40 J or more knocks a sailor down (B296's
`KnockedDown.Knock`): from 11 m/s at a boat hook's tip, 8.3 m/s at an oar's. Held, swung and heard, and which hand holds
it, are the Unity half: `PolesHeld` (made after the scene loads) works each pole in my hands each physics step. It
casts along the pole from the grip; a body it meets is fended (`HeldPole.Fend`, a resting boat stirred and fended the
same step; a remote boat never), the pole sliding back in the hand as far as the tip is pressed in. The tip's speed
over the boat I stand in is its swing, never more than an arm gives it (`PolesHeld.FastestTip`, 15 m/s); from
`SwingFrom` (3 m/s) what the tip's sweep meets, or else what the pole meets at that point's own speed, is struck
(`HeldPole.Strike`, once each `StrikeEvery`, 0.4 s), with "Pole: strike" and "Pole: fend" heard. Striking a sailor pushes
them, and knocks them down only where the host lets it (B299, `../Play/CLAUDE.md`). `node tools/measure/play/fend.mjs <folder>` fends a canoe blown onto the village's dock and chops
onto her gunwale slowly and in a flick (a touch of a few joules; about 75 J, past the knock).

## Fire harms the boat after its warning (X16, D24, D38)

`BoatFire` (core) owns a boat's patches (`BoatPatches`) beside her step: one a boat, on the host, made with her design,
her patches, her step's `Bilge` and `Sails`. `Step(rain, sun, wind, heel, seaAt, spray)` is one patches step (0.25 s,
`set.StepSeconds`): her heel to the cooking fire (`PatchFire.Roll`), then `BoatSoak.Soak`, which `PatchesShown` calls in
play too (B465): the sea soaking what it can reach under it and its spray damping the band over it (`PatchWeather.SoakUnder`;
`spray` -1 is the file's band, 0 a calm), on the ship only her hull's own patches and what lies at or over her main deck,
never the floors and walls inside her hull (`BoatSoak.SeaReaches`), and the bilge soaking her lower deck (`SoakUnderLevel`
at `BilgeLevel`); then the fire and the weather (`PatchFire.Step`), then the harm (`Harm`).
Charring and smoke come first (`FirstSmoke`, `SmokedAt`); a patch burnt through harms her only `harmAfter` (patches.json,
60 s) after it first smoked (`Harms`), so there is time to fight it:

- **The hull:** each hull patch (`BoatPatches.RoleOf`: her sides, not the outrigger's float) burnt through is a hole
  (`Holes`); while the sea is over its lower edge it leaks (`Leaks`), the share of it under the sea times what a blow of
  `HoleIsABlowOf` (4 m/s) holes (`Bilge.HoledBy`: 3.9 L/s a patch wholly under), added to `Bilge.holed` with a reef's
  holes (one way of leaking; what it gave the step before is taken back first, so a hole up out of the sea lets in
  nothing). Above the sea it leaks only while a crest or her heel puts it under. Full, she floats awash
  (`Bilge.Swamped`), never removed.
- **In play (B373):** nothing in play steps `BoatFire`, so the same sums (`BoatFire.Leak`, `BoatFire.Give`) run on
  her own: the ship's `PatchesShown`, on the keeper, every `LeaksEvery` (0.25 s) sums her broken hull patches
  (`Patches.Broken`: an iceberg's strike, a bolt, a meteor) against the sea's height over each along the world's up
  (`Holes`, `Leaks`, `LeakLitres`) into `Bilge.holed`, so the water aboard is the keeper's and a guest's copy shows it.
  The sea is asked once for all the holes (#1674, `SeaOverHoles`, by `Sea.SampleMany`), and the spurts (`Spurt`), ten times a
  second, take that answer when both fall in one frame (`core/Tests.Boats/SeaOverHolesTests.cs`).
  A patch under her waterline leaks 3.9 L/s, one over it nothing upright and its share once heeled or a crest puts it
  under (`HullLeakTests`). The berg's strike no longer adds a capped fight's leak (`Bilge.Fought`) to a boat with
  patches; one with none (the canoe) keeps it. Burnt-through hull patches count too (X16): `FireHarm` (below) tracks
  each patch's first smoke on the ship's own set in play, so one harms `harmAfter` after it; a leak wakes a resting
  ship (`BoatAfloat.Stir`), since a resting ship skips her step and her bilge with it. Woken at her pier she stays where
  she lay (B416, "Resting" above).
- **Drawn (B375; `PatchCellsShown` the texture's cells and what each says, `SpurtsShown` the water, `HullSplinters` the slivers, `DeckFireShown` the fire, `PatchParticles` their particles; `PatchesShown` steps, shares and holds them):** a broken hull patch is written with alpha `ThereAndBroken` (240) and the hull patches within
  `NearAlong` columns and `NearAcross` rows of it with `NearABreak` (248), unless fire has marked them (`MarkOf`: a
  burnt neighbour keeps its char; `HullHoleMarkTests`). `KitPatches.hlsl` draws that zone torn: the hole follows the
  planks' grain (`KitPlankCourse`) with staggered torn ends, a rim of bare splintered wood, and the hold's dark wet
  shadow with frames (`KitFrameEvery`) **painted** on her outer face, never cut through (so never the sea or sky);
  `PatchesShown.Pieces` stands a few small splinters round it. **Holes are not drawn from inside her hold**, and the
  sea coming in (`Spurt`, a white stream at the leak's rate while the sea is over the patch) is drawn only outside
  her. Burnt-through patches keep the charred square. Pictures: `tools/measure/boats/hull-holes.mjs`; frame cost:
  the bench's `ship-side` and `ship-holed` views (alongside at 5 m, holes off and on).
- **A sail:** its burnt patches' share of all its cloth (the ship's course and topsail together) is taken from its
  area (`Sail.Burn`, `Sail.Burnt`), the area the boat step pushes by (`SailLost`).
- **A mast:** burnt through all round (every column of one row of its skin) at any height, it fails as the lightning's
  split mast does (`Sail.SplitMast`, `MastDown`).

- **A deck plank burnt through (X20):** a floor's patch (`IsFloor`: a flat skin of the hull's frame, a deck, the crow's
  nest, the raft's logs) burnt through opens onto what is under it, `Beneath(i)`: the deck below (the main deck onto
  the lower deck, the wheel and fore decks onto the main deck's rooms) or, under the lower deck, her hold's bottom (the
  hull's own patches, with the bilge's water in it); never the sea (`ABurntThroughDeckOpensOntoTheDeckBelowOrHerHoldNeverTheSea`
  holds it for every floor patch of the ship). `Drops(at, size)`: a thing that wide lying there falls through when
  every floor patch under it is burnt through and past `harmAfter` (a 0.3 m thing through a burnt disc of a dozen
  patches, a 1.5 m one not). A deck hole leaks nothing by itself: the water X16 lets in comes by the hull's holes.

**In play (X16's Unity half):** the harm is `FireHarm` (core), pulled out of `BoatFire` (which keeps its members and runs
one), run on the ship's own patches by `PatchesShown.HarmOf()`, no second fire step: on the keeper every `LeaksEvery`
`Watch` then `Harm` (the hull's holes into the bilge, a sail's burnt share off its area, a mast burnt through all round
split, `Sail.SplitMast`); on a guest the same water when its machine runs her (`FireHarm.Seen`, #1575, #1362), `Watch`
and `Rig` alone when it does not (the set's clock comes with the keeper's shares), so the mast falls on every machine. A
strike on a boat a guest runs is told to the host as a deed (`PatchesShown.DeedHole`), which breaks the patches there. `ShipLook` stands each mast, its tops, crow's nest, rope ladders, yards and furled sail on
a pivot of its own (`Mast i`, at the mast's foot); once `MastDown`, it falls to the low side to `MastLies` (80 degrees)
under `MastFallPull` (about 2.5 s), its foot rising to the deck as it goes, the cloth rig's sail on it hidden, and the
boat says so. The burning patches' flames and char stay where the mast stood (patches are drawn in the ship's frame).
`tools/measure/boats/mast-fire.mjs` lights the deck at the main mast's foot with the ship laid in open water and
writes the table (`--fight 60`: two hands douse from the second minute):

| left alone | sail gone | hull holed | first leak | mast down | water at the fall |
|---|---|---|---|---|---|
| alone | 2.5 to 3 min | 5 min | 6.5 min | 8.8 min | 1.3 to 2.5 m3 |
| two buckets from minute 2 | 2.5 to 3 min | 5.5 min | 8 min | 9.5 min | 2.1 m3 |

Two buckets halve the flames but do not save her (the fire's own pace, X20's ten minutes).

`StillSea(level, heel)` is a flat sea in her frame for the core; in play it is the sea's height at each patch in the
hull's frame. **Unity's half** is `PatchesShown` and `FireHarm` (above): no `BoatFire` is made in play. It draws the
holes and the water coming in, the burnt part of a sail gone, the mast down; `BoatRig.Fit` sets a
sail's area again and so would undo a burn until mending is built (`BoatStep.StepMast` keeps the burn, #1637). **A burnt-through deck plank in Unity (X15, X16;
the Mac saw the seabed through one):** the hole is drawn through that deck's own surface only, with charred edges, and
what is seen through it is what `Beneath` names, drawn as it is: the lower deck, or the hold's bottom and the bilge's
water (`Bilge`), lit as below decks; the sea is never drawn inside her hull (B301), so a hole must not cut her
inside or show the sea's floor. Not built: a loose thing or a player on it dropping to the deck below when `Drops` says so (a player
is 0.6 m across: a hole of about three patches each way), nor water thrown or come aboard onto a hole falling on through to
the deck below (a bucket's `Bucket` soaks only what lies within its reach). `BoatFireTests` (the tables long), `ShipFireTests`
(X20, long).

**A raft burns too, what is dry on her (#1592; the user, 2026-12-23):** until then only the ship was given patches in play
(`OwnRafts` adds `PatchesShown` to her alone), so a torch held to a raft had nothing to light. Now `RaftFires` (one
component, laid after the scene loads) keeps for every raft a `RaftFire`: her sail, halyard, sheets and laid mat (drawn with `-raft-made`) as
patches of the ship's own materials, and her logs and mast as patches the sea keeps **soaked**, which by the patches' own rule
never catch and only blacken. `BoatPatches.Raft` is another thing, a bare boat of dry timber the patches' tests burn.

- **Loose things** lying on a raft (`DryCargo`: flax, a rolled sail, the mat, poles, the roof's roll) carry patches of their own, so one
  burns in the hand that throws it overboard; a torch, fish, a nut, resin, a mould and a guest's bundle do not burn.
- **Between parts that move** (`FireAcross`): heat passes by where things stand now, not by the cut's links, the sail's patches following
  its hoist and boom. Between two boats it reaches 1.6 m and no patch is warmed faster than by a torch, so there is always smoke first.
  A raft can be lit by the ship or by a burning building; neither is lit by a raft (#1442's question is still the user's).
- **What puts it out:** the bailer she now carries (`Grip.Bucket`, worked with W or S, a throw each 3 s at the nearest fire in reach),
  an empty hand closed while looking at the fire, rain, the sail let down (`Trim`: under 0.15 of its hoist it is in the sea), a thing
  dropped in the water. Wet cloth is wet through: 2 min of full rain, or spray from a 6 m/s wind up, and it does not catch until dry.
- **What is left:** cloth burnt through is cut from the sail's mesh (`BoatRig.CutCloth`) and from its pull at once, with no `harmAfter`; a
  halyard burnt through lets the sail down until she is tied up at the village; a burnt sheet parts as a chafed one does and is knotted the
  same way; the logs' black (`RaftFireMarks`) wears off in 20 to 60 minutes. A new sail of either cloth makes her whole.
- **Asleep** unless a flame is near: a look every 0.5 s, no step. The host steps, every machine shows the shared patches (`PatchThings`: "the fire
  on <boat>", "loose thing <id>"); a guest's wet hands go by `Shared.Send.ThingDeed`. The save keeps them with the ship's.
- **Tests:** `core/Tests.Boats/RaftFireTests.cs` (two hundred careless evenings, two copies the same). The Debug page lights her sail, puts it
  out and makes her whole.


## The boat workbench (C179)

A scene of just the boats, to tweak and film them without the whole game: `Scenes/Modules/BoatWorkbench.unity`, laid by
`ModuleScenes` ("BoatWorkbench": the sky, the sea, the clouds, the material library, the building kit, `BoatWorkbenchPart`,
`WorkbenchEyePart`); not in the build yet. Lay it again with `SailingTestBuilder.Lay` on `ModuleScenes.Named("BoatWorkbench")`
(or Boat > Build Module Scenes, which lays them all).

- **The plan** (`BoatPlan/BoatWorkbenchPlan.cs`, `core/Tests.Boats/BoatWorkbenchPlanTests.cs`): the vessels in a row on
  their berths (the start raft, a raft of one's own, the village canoe with its float, the motor canoe, the ship, the
  wreck), a mooring's soft pull to place and heading, the eye's places, the part groups by name, the faults.
- **In the scene:** each boat made by `BoatsPart.Make` with a `Mooring` (no line drawn); the ship with `ShipLook`; the wreck
  laid still (`WreckStill`, from `WreckParts`); the game camera with `WorkbenchEye` (Measure) and a `FrameMeter`.
- **The window** (Boat > Boat Workbench, `Editor/BoatWorkbenchWindow.cs`): pick a vessel, turntable / orbit / aboard (Play
  mode; the Scene view out of it), show or hide its hull, rigging, gear and inside, and its numbers (parts by group,
  triangles, draws) and faults (parts floating clear of every other, bare shapes) counted each second
  (`Measure/WorkbenchFaults.cs`). The boats build their parts in Play mode, so press Play.
- **Clips:** `node tools/measure/boats/workbench.mjs <vessel|all> [turntable|orbit|aboard|storm] [--seconds 12]` films each
  vessel into `unity/Builds/pictures/boat-workbench/` (an MP4 and its middle frame each, a contact sheet for `all`, the numbers and
  faults in `faults-<mode>.txt`). In the open Editor, not a build yet. Takes the graphics lock.
- **Round two:** a plank dock on piles across the small boats' bows (`WorkbenchDock`, the building kit's decking, posts,
  bearers and lashings; `BoatWorkbenchPlan.Dock`). Runs (`Measure/WorkbenchRun.cs`, the window's Moored / Sailing / Rowing):
  a vessel let off her mooring, laid 30 m off the row and sailed on a reach across the wind with the tiller pegged
  (`ReachHeading`), or rowed with her sails down (the motor canoe runs on her motor); `Moored` puts her back. The parts are
  grouped by role: a group named on the part's path (the ship's parts drawn by role under `Ship's parts/Hull`, `Rigging`,
  `Gear`, `Inside` when `ShipLook.byRole` is set, which only the workbench sets; `PartRoles` says each of `ShipParts.All`'s
  role), else the part's assembly under `Look` (`Rig`, `Sheet`, `Anchor` ...), else its name. The close sweep
  (`WorkbenchFaults.Close`, the window's "Sweep close"): faces of the same facing laid within 3 mm of each other and
  overlapping (`BoatWorkbenchPlan.Fighting`, z-fighting, each pair with a place in the boat's frame), saw-toothed open
  edges (`Teeth`: an open edge turning back on itself), and the sea inside a hull (`Measure/WorkbenchSeaInside.cs`: the eye
  above her, the clock held, the screen with the sea and without, the pixels inside her lid that differ; a raft has no
  lid, it is awash). Masked parts (the lid, `Boat/Hull Mask`) are left out of the sweep.
- **Faces fighting, zero on the small boats (C182):** the sweep reads every part in the boat's own frame (in the world's,
  10 km out, float noise moved a face across the 3 mm line from one pose to the next), and counts a pair of meshes once,
  so one line can hide thousands of face pairs (the ship's 61 hid 7,172; 156 since). How the kit keeps faces apart:
  parts that meet face to face are set a few mm in or proud (`RaftParts.PinSunk`, `EndProud`, `SmallBoatParts.CapIn`,
  `KitShipRooms.JambSunk`, `BedPostOut`, the canoe's starboard oar `BoatRowing.OarAbove` over the port one, the shipped
  oars `ShipOars.RackStagger`); a run of like pieces (frames, keel, stem, rails, caps, waterways, nest rim, transom rows)
  alternates its pieces 8 mm thinner (`KitShipLaid.Inset`) so their shared ends never lie in one plane; a plank's end that
  butts on the next plank's is not drawn (`Part.backButted`, `foreButted`, found by `ShipParts.ButtEnds` from matching
  corners; `ShipMesh` skips it). Eased blocks are closed at their corners (`BoatFittings.Block`), stones at their poles,
  rope tubes capped and carried along the line without a twist (`SailTrim.Tube`), one roband a head point. Left on the
  ship, all hidden inside her or under another part: plank ends against the transom and stem, the ceiling against the
  wale, a rail corner on the wheel deck, the nest's floor on its rim; 14 teeth where a strake and a lining plank are cut
  to a point at the stern. The sweeps before and after and the ship's pairs by part: `unity/Builds/pictures/C182/`.
- **Clips:** `sail` and `row` film from alongside (the eye swings from her bow quarter to her stern quarter); `sweep`
  writes `sweep.txt` and films nothing.
- **The cloth sweep (C181):** `workbench.mjs <vessel|all> cloth` (`ClothSwept`, into `cloth.txt`; exits 1 on a
  crossing): every sail of the vessel posed (`BoatRig.Posed`: set, swung to each boom angle from its `minBoom` to its
  `maxBoom` both sides every 2 degrees, full one way, the other and slack; the ship's yards braced with it,
  `ShipLook.BraceYards`) at heels of -20, 0 and 20 degrees, its cloth's triangles tested against every other drawn part
  in the boat's frame (`BoatWorkbenchPlan.TriangleGrid`, `TrianglesCross`): crossings of a mast, yard, shroud, stay or
  another sail (and their rope), and apart the hull and gear. A cloth's own bolt rope, its head row on a yard and its foot
  row on its boom are not counted. 0 and 0 on every vessel (C181). `quarter` films each sailing from her quarter near
  the deck (`Eye.Quarter`); a workbench sail puts a hand (a `CrewStub`) aboard so her sheets are held and she draws.
- **Not yet:** the scene in a build with its frame-rate line and golden views of its own.

## Cloth sails and worked fittings (C180)

- **The sail's cloth** is painted over its whole face by `Shaders/SailCloth.hlsl` (hooked into `KitPatches.hlsl` by
  `KIT_SURFACE_HOOK`, which only `Sail.shader` defines). The sail mesh's uv is 0..1 across and up. Each sail renderer
  (other masts' copies too) carries `_SailMetres` in a property block (`BoatSails.Look`): its width and height, its
  kind (0 canvas for a square sail, 1 a woven mat for a fore-and-aft one) and its panel width (`CanvasBolt` 0.6 m,
  `MatStrip` 0.35 m). A canvas shows bolts with double-stitched seams, tabling, two reef bands with eyelets and clew
  patches; a mat shows plaited strips. Both are weathered: the foot dirtier, the head bleached, stains, mildew. Thin
  lines fade with distance (`sailBlur`), so they do not shimmer. Without `_SailMetres` the material keeps its texture.
- **The belly:** `SailShape.Shape`'s last argument, `panel`, lets each panel belly a little between its seams
  (`PanelBulge`). The grid is `Across` 24 by `Up` 18. Only the drawing changes: the sail's force and sums do not.
- **The trim** is a "Bolt rope" child of each sail, rebuilt in `ShapeSail` from the cloth's points (`SailTrim`, plain).
  It holds a rope round the edges, robands round the yard every 0.4 m and, on square sails, two rows of reef points.
  `BoatStandIns` skips it with the cloth.
- **Fittings:** `BoatLook.Round` and `Part` (and the anchor stone) keep their primitives' scale but draw a shaped mesh
  (`FittingMeshes`, made once from `BoatFittings`, plain). The mesh goes by the part's name: Coil and Painter coil are
  a coil, Pail a pail, Peg and Mouthpiece a peg, Horn a horn, Cleat a cleat, Line a hank, Cloth a pennant. Other
  rounds are a tapered worked pole, other parts a bevelled block. Each fitting is a closed shape facing outward
  (`BoatFittingsTests`).

## Ice aboard (W24, D57)

`IceAboard` (plain, in the core; no boat in play has one yet) is a boat's ice, an `IceStack` a bay of her `Stowage`: `Step(weather, seconds, bilge)`
melts it, pouring what drains inboard into her bilge weight for weight (`ToTheBilge`; `OffTheDeck` ran off), `Weigh(weight)` loads each stack on her
`BoatWeight` where it lies, `Save` and `Load` keep it by her name. To put it in play: `BoatAfloat`'s weighing calls `Weigh`, whoever runs
her steps it, and a resting ship must be stirred while her ice melts, as her step and bilge are skipped. `core/Tests.Boats/IceAboardTests.cs`.
- **What she is painted with (#1709):** the raft's looks go through `RaftSkins.Drawn` to painted ones (`Kit/AboardPaint.cs`), and the ship's ropes, decks and masts through `ShipWright`; the paintings are made on the worker that lays her out (`KitPaintings.Ahead`), and a city's warming leaves them alone (`OnlyAboard`).
- **Soft things and the roof (#1709, the second time):** a sack, a bundle and a coil of rope are `SoftShapes`, for the raft and the ship alike. The raft's roof is courses of `RoofThatch` over `RoofUnder`; its fringe is a look of its own, `RoofHem`, so that `RaftHemSway` can lay its corners again each frame by the plain sums in `RaftHem` (a corner's freedom is its painting's v: 0 held, 1 free), only while it is in sight. `RaftSkins.Bound` is half a rope, for one that lies against something; `Turn` is a whole one.
