# The Unity project

Unity **6000.3.27f1** (6.3 LTS, URP), the version in
`ProjectSettings/ProjectVersion.txt` (D1). Never open it with another Editor
version: it upgrades the project. Our code is all under `Assets/Boat/`.

| Folder | What |
|---|---|
| `Scripts/Sea/` | The sea as one function (`SeaWaves`, D3: a fixed wave bank whose heights follow the wind's last minutes, D12; `../tools/sea.cs` is its check), its clock (`SeaClock`: `Now` for the waves; `World` for the day, the weather, the clouds and the living things, which the test's F5 hurries on and F4 puts back), the surface (`Sea`: it mixes the bank's energy, and its mesh's place is the origin waves are measured from; `Sea.SampleMany` asks about many places at once on the worker threads, `SeaSampler`, a Burst job: use it for more than a few), the small waves (`SmallWaves`: every wave shorter than 3.5 m, three tiling squares summed by an FFT on the graphics card each frame, for looks only; `../tools/small.cs` is its check), foam that stays where crests have broken (`SeaFoam`: a square round the view that lays foam where the surface folds and lets it fade to lace; `../tools/foam.cs` prints how much of the sea is white), the wake (`Wake`: ripples and foam round the view from hulls, oar blades, the sailor and `Wake.Splash`, and a white track behind a fast hull, for looks only), the wind seen (`WindLines`: pale lines in the air round the view that ride the wind, more and faster the harder it blows), what it sounds like (`SeaSound`: wind, wash, water along the hull, rain, landings, the motor, each a loop of noise made from numbers), water in the air (`Spray`: spray off crests and bows, rain and its sheets round the view), lightning and thunder (`Lightning`, from the storms, fixed by the seed and the clock), the islands (D13: `IslandPlan` is one island as numbers, its kind, place and shape from the seed, 6 km apart; `Islands` builds the ones near the view on other threads, coarser far off, and drops them when the view has gone), the air (`Atmosphere`: Hillaire 2020 transmittance and multiple-scattering tables, the sky marched per pixel, the sun coloured by the air, the view adjusting at dusk), the day and the night (D15, in `Sky`: the hour from the shared clock, 48 minutes a day; the moon, its small moon and the stars; `9` `0` move the day on or back; a tool that wants one hour calls `Sky.SetHour`), the sky and its clouds (`Sky`, from the seed, drifting with the wind), the weather (`WeatherCells`, D11: lows and highs drifting the steering way, the fronts each low drags, cells that build into storms or fade on cold fronts and in warm sectors; the wind from the pressure is the wind where you are, and the sea follows it, `[` `]` `,` `.` take it over, `\` gives it back; `../tools/weather.cs` prints the weather at the start over 45 minutes) |
| `Scripts/Boats/` | A boat's design (`BoatDesign`), its hull shape (`HullShape`), the water on it (`Hull`, slamming too), the water in it (`Bilge`), sail, oars and rudder, and `Boat` that puts them together (it weighs its crew where they stand, B27: 75 kg each, their middle 0.55 m over the deck as they kneel, `ICrew.Place`, the hull's own weight its design's less one crew member; `CrewStub` is a test's crew member; and shapes the sail's cloth each frame, `Boat.ShapeSail`: it fills with the push on it, hangs slack in a calm, shivers when it luffs; a square sail hangs from a yard across the mast with no boom and a sheet at each lower corner, and the yard is hauled up and let down); the anchor (`Anchor`: a stone on a 36 m line at the bow, worked by a hand on the line; it lies on the bed where the line reaches it, holds best with three depths of line out, and drags past what it holds); the test's motor (`Motor`, on the motor canoe only); boats lashed into one craft with beams (`Beam`, `Boat.Lash`, `LashedAtStart` for the outrigger canoe, D9) |
| `Scripts/Life/` | Living things (D14): what each does comes from its needs and is fixed by the seed, the hour and the clock. `BirdKind` (a kind's numbers: tern, booby, frigatebird), `Colony` (where a bird of an island's colony should be and what it is doing, pure arithmetic), `Birds` (bodies for the birds near the view: flocking, dives, the frigatebird's chase; drawn many at a time); fish the same way: `Shoal` (which schools and packs there are and where each one's middle is, pure arithmetic, with `FishKind`), `Fish` (bodies near the view: schooling, bolting from hunters and swimmers); what grows on the sea bed round an island (`Reef`: coral on rocks, sea fans, sea grass and weed from the island's seed, a patch of bed at a time, each thing stood on the bed as drawn; and the rock roofs of the tunnels under the reef, `IslandPlan.Tunnels`) |
| `Scripts/Land/` | The home village as it looks (`Village`, D6: huts round a clearing, a shelter, a fire, a dock into the lagoon; sited by `IslandPlan.Home`, which levels its ground (`village`, `dockFrom`, `dockLength`); the fire and the dock's torches are lit from dusk to dawn by the shared hour; the fire's smoke stands some 100 m over it day and night and leans with the wind, seen from about a kilometre; solid to walk on and into; nobody lives there yet) |
| `Scripts/Land/` (more) | How a game begins (`Castaway`, D16): wrecked on the wreck island (`IslandPlan.Wreck`), with logs and a mast on the beach to carry to the shallows and lay into a raft; the raft itself waits there put by (`Boat.Stow`) until it is built. **A played build begins this way; Play mode in the Editor and every tool begin aboard the raft off the village as before** (a build too, with `-aboard`: `tools/net.sh` passes it). To try the beginning in the Editor: in Play mode, `unity command eval "Castaway.Instance.Begin(); return 1;"`. Three jumps past it (F6, F7, F8, or `SkipToRaft`, `SkipToVillage`, `SkipToStorm`): the raft built, the village, and a storm at sea (a forced storm sky and a hurricane's sea by hand, 4 km from land) |
| `Scripts/Look/` | A bird as a few faces (`BirdShape`); a fish (`FishShape`); the players' body (`RobotBody`: the 5e game's robot, Unity's Starter Assets figure, copied into `Assets/Starter Assets` by hand and **not in git**; without it `Play/Arms` draws plain limbs; it is dressed as an islander until there is a figure of our own (`RobotBody.Dress`: its plates painted out for skin, a dyed wrap and arm bands in each player's own colour, a straw hat on the others); `RobotKit` in the scene holds the figure and its three motions); coral, fans and sea grass (`ReefShape`); a palm grown from numbers (`PalmShape`); textures painted from numbers (`Paint`: planks, grain, bark, sail cloth); the builder saves them to `Textures/` |
| `Scripts/Net/` | Playing together (D1, ported from the 5e game: Netcode for GameObjects, one player hosting): `NetSession` (host or join, by address or by a Relay join code; the debug panel's buttons, and command-line flags for tests), `NetWorld` (the host's clock, hurried time and hand-set wind, for everyone), `NetBoat` (the host runs each boat; the others get a moved copy and its sail, rudder, oars and water), `NetSailor` (each machine runs its own player and tells the others where it is **on its boat's deck**, not in the world; elsewhere it is a body to see and, on the host, one of the boat's crew), `NetVoice` (voices, ported from crew-build: one Vivox channel a session, each voice played from its speaker's head by Unity's own 3D sound; a speaker holding the horn carries several times as far; online sessions only) |
| `Scripts/Play/` | The player, always in first person, with two hands (`Sailor`, its `Arms`; aboard, it steps aside from another of the crew nearer than 0.45 m, `Sailor.KeepRoom`, unless a hand is on something fixed; what a hand can hold is `Boats/Handle`): aboard a boat, or on its own feet (walking the ground, wading, swimming with its head above the water, or under it on a dive (look down and swim; a breath lasts 30 s; `Sea.shader` draws the sea's underside and the water takes the haze's place); its body is seen looking down (`Arms`: trunk, legs and arms on two-bone IK, a breaststroke when swimming); aboard with no hand on anything fixed, a deck tipped past about 20 degrees (a raft; 30 a hull with sides) slides you down it and over the side, and a hand on the tiller, an oar, a line or the anchor's post holds you on (`Sailor.surefooted` turns it off for a test); Space at a boat's edge steps over the side, or going forward dives off it head first; from the water, taking hold of a boat looked at is hanging on to its side, and both hands with a push forward haul you aboard in some seconds (longer on a boat with sides, longer in wind); a crew mate aboard who looks at you and takes hold has you on deck in a moment, `NetSailor.PullAboard`; from the ground or wading, taking hold still climbs aboard at once), the menu (`PauseMenu`: Esc or Start; by pad or keys as well as the mouse (B15): up and down repeat while held, east goes back, every control is an item, a small ring beside the chosen one when a pad is in use and the cursor when the mouse is; its input calls `Toggle`, `Move`, `Take`, `Back`, `Side`, which a test can call too; play together, save and load to one file `save.json` in the game's data folder (B16: version 2, a newer one refused; written to a new file and put in place, the last good one kept as `save.bak` and loaded when the save will not read; the anchor and, in a session, each of the crew's places kept, the host telling each where to be on a load, `NetSailor.PutBack`; Quit saves, and so does leaving any way once a save has been made or loaded; Load asks for a second press within three seconds), settings (`Settings`, a static class kept in PlayerPrefs, B14: sound, voices, mouse, pad, invert, full screen, size, detail, view; one row each, a word and a slider or a toggle; left and right change the chosen row; detail 0 draws at three quarters, 2 traces the clouds whole every frame, `CloudFeature.FullDetail`; a build started with `-detail N` uses that without keeping it, and `-settings-window W H` keeps a window of a size), leave; alone the world stands still while it is open); running (Shift, or the left stick pressed) and a jump on the ground (Space or X); the test's helm keys (F1), camera, the readout (`HelmHud`: one debug panel in a corner, shut until F2 opens it, as the frame times are until F3; a build opens on the whole screen unless a size is asked for on its command line; the game itself puts no words on the screen, only a soft ring on a thing a hand can take hold of now (a handle, a boat's side, a crew mate in the water), which fills while you haul yourself aboard or pull someone up, with a mark inside it for the kind of thing (`Marks`, B08: a lever for the tiller, an oar, arrows for the halyard and the sheet, an anchor, a pail, a cone for the horn, a level bar for a spar, an up arrow over a line for a boat's side, an open hand for a crew mate, a plus at the raft's frame; `Marks.For(Sailor)` decides it); once a thing is in hand its mark shows low in the middle with arrows for the ways the move keys work it, for two seconds and again after five standing still; nothing is drawn when there is nothing to take), autopilot and polar probe, and frame times (`FrameMeter`: F3 shows them; a build started with `-bench <file>` runs ten fixed views and writes a table) |
| `Shaders/` | `Sea.shader` and `SeaWaves.hlsl` (the same maths as `SeaWaves.cs`); `SmallWaves.compute` (the small waves' FFT); `SeaFoam.compute` (foam laid and fading); `Wake.shader` (the ripples' step, and bodies and splashes drawn from above); `Spray.shader` (spray and rain specks); `WindLine.shader` (a line of wind); `Bolt.shader` (a lightning bolt); `Flame.shader` (a fire's specks) and `Smoke.shader` (its smoke, lit by the sky as it is); `Sea.shader` shows the village's fires on the water (`_FireAt`, set by `Village`); `Bird.shader` (a bird with its own wing beat, many drawn at once); `Fish.shader` (a fish swimming); `Reef.shader` (what grows on the reef, swaying); `Underwater.shader` and `Underwater.hlsl` (the water seen from under it: its colour by the way you look and how deep, and the sun's shafts; `Scripts/Sea/Underwater` runs it, with bubbles and specks); `Land.shader` (the ground coloured by height and slope: sand, grass, rock, reef); `HullMask.shader` keeps the sea out of open hulls (a stencil); `Sky.shader` is the skybox (the air, cirrus, and the clouds composited), `SkyCommon.hlsl` the shared air and cloud code, `CloudShadow.hlsl` (the clouds' shadows on the sea and the land: `Sky` keeps a picture from above of how much sun gets through, traced by `CloudPass.shader`'s third pass, and dims the scene's sun by the cloud over the view), `CloudPass.shader` the clouds traced at half resolution and kept over frames by `Scripts/Sea/CloudFeature` (a URP Render Graph feature the builder adds to the renderers; its scale and blend are on the renderer asset; `quarter` traces one pixel in four of that picture a frame and keeps the rest). Cloud detail and step size scale with distance |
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
../tools/fast.sh [wind 0-6] [degrees off the wind] [seconds]   # the motor canoe at full throttle: its speed, and how long it is thrown clear of the water
../tools/polar.sh [Raft Canoe Longship] [--wind 0-4] [--sail 0.5] [--pair 2 | --outrigger] [--flat] [--seconds 60]
../tools/shots.sh <folder>                           # screenshots aboard each boat and from the overview
../tools/sky.sh <folder> [views file] [--stop]       # the sky at fixed clock times and views (tools/sky-views.txt)
python ../tools/sheet.py <folder>                    # a contact sheet of a folder of screenshots (sheet.png)
```

- **Frame times are judged on a build, not in the Editor:** `../tools/build.sh`
  (menu **Boat > Build Windows**, into `Builds/Windows`, not in git), then
  `../tools/bench.sh [width height]` prints the table of sixteen views (B17 added the wreck beach, the village
  and the dock at night, under water over the reef, the storm and the surf: 251 to 485 fps at 2560x1440 on an
  RTX 4080 Super; about five minutes;
  a window opens). The target is 60 fps on an RTX 4070 at 1440p.
- **Two players:** `../tools/net.sh <folder>` runs two copies of the build on this machine, one
  hosting and one joining (the joiner takes the tiller), and prints whether they agree. In a
  session started by hand: the debug panel's buttons (Esc frees the mouse). `../tools/net.sh <folder> 90 local build` (or `online`) has the two build the raft together by script (`Net/NetBuildTest`: each carries a part to the frame, one is dropped and taken again, both reach for one part at the same moment, the host lays the rest) and prints whether they agreed on every part, how far apart they had a part lying still, how near a carried part was to its carrier, that both made the raft in one place, and who won the race on each machine; the loser of the race saves a picture of the winner carrying (`watching-the-other-carry.png` in its film folder). `../tools/net.sh <folder> 50 local save` has the host save with the joiner ashore, jump to the open sea and load, and prints where the joiner is on each machine (B16; the joiner is held still with `-net-test-still`: an unscripted one ran down the beach by itself). `../tools/net.sh <folder> 60 online warp` begins both wrecked on the island, as a played game does, and has the host jump ahead to the village and hurry time on (the joiner should come with it and keep its hour); `../tools/net.sh
  <folder> 45 online` does the same through Relay by a join code and tries the voices (a recording
  played into the host's, the joiner's level heard); the project is linked to Unity Cloud, with
  Relay and Vivox on.
- **After changing code:** `../tools/compile.sh` (the Editor takes the files in and compiles; any
  C# errors are printed, then "compiled"); `../tools/compile.sh build` also rebuilds the scene.
- **Has it got harder to play, or worse:** `../tools/tour.sh` plays the same twelve stretches by
  script (walking the beach, one's own body in one's own view, leaving the wreck island, leaving the village by oar and by sail, the
  open sea, over the side and back aboard in fair weather and in the storm, the storm holding on and not,
  swimming at the raft, and the whole first crossing) and
  writes a line of numbers for each to `tools/tour.txt` (`Play/Probe`: how far the raft got and
  whether the way meant, seconds aground, tilt, how the sea carried it, whether you stayed aboard,
  the slowest frame, how often the view was inside something solid), then shows what changed since
  the last run. No pictures. Run it after a change to the raft, the sea, the islands or the player,
  and commit the file. Every line also says how near one's own body (`RobotBody.ViewParts`: shoulders,
  upper arms, chest, neck) came to the eyes and in what share of frames it was in the view (nearer than
  0.12 m, within 50 degrees of the look); stretch 10 (`Probe.BodyTour`, one call) tries the poses where it
  could be: looking down and up ashore, running, carrying, swimming, under water, hanging on, at the tiller
  looking round, a dive. The tour waits for the Editor to answer first (after a compile it may not yet).
  The legs after the first two (2 to 8) and the overboard ones run at twice speed (`Probe.Hurry`; 8 times sails
  within 3%), so the whole tour stays under ten minutes; the overboard stretches (`Probe.Overboard`) end as
  soon as the swimmer is aboard. The crossing (stretch 9) begins Play mode again, so it sails the world's opening weather, and is
  steered by a helmsman for tests (`Probe.SteerTo`, each physics step: it steers the raft's way over the
  ground, not its bow, and trims the sail as `Helm.BestSheet` does) for the village's dock head
  with the whole world run eight times as fast (`Probe.Hurry`: the raft sails within 3% of its speed
  at 1; 12 times was 5% slow, 16 times 10%); it says "arrived in M min S s" or how near it got in
  40 minutes. A hurried stretch must be asked `Probe.Finished` at least every 15 s, or it ends
  itself and puts the time scale back (a stopped script leaves no hurried world behind).
- **What a player found wrong:** in a build, F10 saves a picture of the view and a line of where
  it was and what was going on (`HelmHud.Note`, in `%USERPROFILE%/AppData/LocalLow/DefaultCompany/Boat/notes`:
  `notes.txt` and a png each). Read the lines first; open a picture only where a line doesn't say enough.
- **A flicker or a hitch:** `../tools/film.sh <folder> [seconds]` films Play mode (small pictures
  and every frame's numbers) and prints where the picture jumped and came straight back. Stills
  can't show these: two were found this way that had been there for a day (the sea flickering at
  each step of its mesh, the sail changing sides every frame before the wind).
- **The close water's look:** `../tools/water.sh <folder> [wind 0-6] [seconds] [views file]`
  shoots the views in `tools/water-views.txt`, each after the sea has run some
  seconds in it (foam needs the waves to move).
- **What costs the main thread:** every Update, LateUpdate, FixedUpdate and OnGUI of ours opens
  with `using var cost = Cost.Of("Class.Method");` (`Scripts/Play/Cost.cs`); the benchmark writes
  each view's costs beside its table (`<name>.costs.txt`). Give a new component's updates the
  same line.
- **Tests:** `unity command test run` stalls in this project (it never
  returns), so `tools/tests.cs` runs the NUnit tests through `script eval`.
- **The probe:** `tools/polar.sh` sails each boat on autopilot at fixed angles
  off the wind and prints speed, heel, leeway, speed made good upwind and the
  most water shipped (its crew bails). `--wind` takes the wind by hand (until
  B22 the weather set it back at once, and every run sailed the weather's wind). It
  is the cheap check that a physics change didn't break the boats.
- **The sky's check:** `tools/sky.sh` is the only way to judge clouds. It
  reimports the sky shaders, starts Play mode, fixes `SeaClock.Source` and
  `Sky.hour` for each view, waits 90 frames for the kept clouds to settle and
  captures the Game view. Compare its sheet before and after a change.
- **Does a boat float on the drawn water:** in Play mode, `unity command eval
  --timeout 300 -- "$(cat ../tools/float.cs)"`.
- **The sea's check:** in Play mode, `unity command eval --timeout 300 --
  "$(cat ../tools/sea.cs)"` prints the waves, the costs and the biggest jolt
  in the water over ten minutes of weather.
- **One MonoBehaviour a file, named as the file is:** a second one in the same file works in the
  Editor and is lost from a build ("script is missing"), and the build's scene then fails to load
  at all ("level0 is corrupted"). `RobotKit` was lost this way.
- **A shader array keeps its first size:** Unity fixes a global array's
  length the first time it's set, until the Editor restarts (a warning in
  the console, "exceeds previous array size"). After growing one, rename it.
- **Read an eval's answer with `--result-only`:** the plain output's
  "success" column is `true` whatever the code returned.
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
