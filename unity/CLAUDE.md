# The Unity project

Unity **6000.3.27f1** (6.3 LTS, URP), the version in
`ProjectSettings/ProjectVersion.txt` (D1). Never open it with another Editor
version: it upgrades the project. Our code is all under `Assets/Boat/`.

| Folder | What |
|---|---|
| `Scripts/Sea/` | The sea as one function (`SeaWaves`, D3: a fixed wave bank whose heights follow the wind's last minutes, D12; `../tools/sea.cs` is its check), the game clock (`GameClock`, D17: the one clock the whole game tells the time by; `Now` for the waves; `World` for the day, the weather, the clouds and the living things, which the test's F5 hurries on; `Time`, `Step`, `PhysicsStep` for this machine's game time; the multiplier, the whole game faster, physics too, Shift F5; F4 puts both back; its source real, the host's or scripted), the world's pace (`Pace`, B43: `PaceSettings`: the day's length in minutes, 20 by default (B50), the hour the world begins at, the weather's pace against the game clock and the weather's start, how far into the seed's weather the world begins; and the storms' four (B50): `stormDays`, how many days apart a storm comes over a place (1.5), `stormMinutes`, how long one is overhead (4), `signMinutes`, how long its signs come before it (6), `quietDays`, the quiet start (1); `greatShare`, the share of great storms (0.2), and `stormDial`, which scales
every storm's size (1); the stormy seas' `seasKm` (25), `seasWideKm` (12), `seasShare` (0.8, 0 takes it away) and `seasGreat` (0.7); the weather's time is the world's clock times the pace plus the start, `Pace.Weather`, and the sea's memory of the wind stays on the game clock; read at the start from `pace.json` beside the save, not in a scripted run, then the command line, `-day-minutes`, `-start-hour`, `-weather-pace`, `-weather-start`, `-storm-days`, `-storm-minutes`, `-sign-minutes`, `-quiet-days`, `-great-share`, `-storm-dial`, `-seas-km`, `-seas-wide-km`, `-seas-share`, `-seas-great`, `-storm-in <s>`; the host's for everyone, kept in a save (an older save keeps the world's storms), on the debug panel for the host to change in play (a third row for the storms; changing the day or the storms in play moves the storms' times), with a storm in 10 minutes and `keep` to write `pace.json`), the storms (`Storms`, B50, D11's As built: a site every 8 km, each storming once every `stormDays` at a moment fixed by the seed; a place has its nearest site's storm overhead; signs in order, cirrus, high veil, grey veil, towers; each storm's size from the seed, `Storms.Size`, `Kind` light,
middling or great, and what follows it: `Sky.StormWind`, `Local.Dark`, `Local.Rain`, `Storms.Flash`, `Storms.Lead`;
the stormy seas, `Storms.SeasMiddle`, `SeasRadius`, `Seas` (how much of them a place is); `Storms.Strongest`, `SiteAt` for a tool; `Lightning.Seen` counts each storm's flashes seen), asking the weather ahead (`WeatherAhead`: for a place, from a moment, at a pace, the same calls the sky makes: the wind passing each wind level, storms overhead arriving and leaving, the sun, the fires; `NextStorm`, and `StormIn` sets the weather's start so the next storm here comes in so many seconds), the surface (`Sea`: it mixes the bank's energy, and its mesh's place is the origin waves are measured from; `Sea.SampleMany` asks about many places at once on the worker threads, `SeaSampler`, a Burst job: use it for more than a few), the small waves (`SmallWaves`: every wave shorter than 3.5 m, three tiling squares summed by an FFT on the graphics card each frame, for looks only; `../tools/small.cs` is its check), foam that stays where crests have broken (`SeaFoam`: a square round the view that lays foam where the surface folds and lets it fade to lace; `../tools/foam.cs` prints how much of the sea is white), the wake (`Wake`: ripples and foam round the view from hulls, oar blades, the sailor and `Wake.Splash`, and a white track behind a fast hull, for looks only), the wind seen (`WindLines`: pale lines in the air round the view that ride the wind, more and faster the harder it blows), what it sounds like (`SeaSound`: wind, wash, water along the hull, rain, landings, the motor, each a loop of noise made from numbers), water in the air (`Spray`: spray off crests and bows, rain and its sheets round the view), lightning and thunder (`Lightning`, from the storms, fixed by the seed and the clock), the islands (D13: `IslandPlan` is one island as numbers, its kind, place and shape from the seed, 6 km apart; `Islands` builds the ones near the view on other threads, coarser far off, and drops them when the view has gone), the air (`Atmosphere`: Hillaire 2020 transmittance and multiple-scattering tables, the sky marched per pixel, the sun coloured by the air, the view adjusting at dusk), the day and the night (D15, in `Sky`: the hour from the shared clock, as long a day as the pace says, 20 minutes by default; the moon, its small moon and the stars; `9` `0` move the day on or back; a tool that wants one hour calls `Sky.SetHour`), the sky and its clouds (`Sky`, from the seed, drifting with the wind), the weather (`WeatherCells`, D11: lows and highs drifting the steering way, the fronts each low drags, cells that build and shower on cold fronts and in warm sectors (since B50 the storms are `Storms`'); the wind from the pressure is the wind where you are, and the sea follows it, `[` `]` `,` `.` take it over, `\` gives it back; the first breeze in its place while it blows (B35: `Sky.breezeToward`, `breezeStrength`, `breezeUntil`, `Breeze()`, for the wind now and the wind the sea remembers, giving way over `Sky.BreezeFades`, 90 s; `BREEZE` lines in the log, a minute apart while it blows and at 0 to 100 s after it is let go); `../tools/weather.cs` prints the weather at the start over 45 minutes) |
| `Scripts/Boats/` | A boat's design (`BoatDesign`), its hull shape (`HullShape`), the water on it (`Hull`, slamming too), the water in it (`Bilge`), sail, oars and rudder, and `Boat` that puts them together (its painter at the bow makes it fast to a post on the dock, `Boat.MakeFast`, held at the bow as by a short anchor line that never drags, B03; it weighs its crew where they stand, B27: 75 kg each, their middle 0.55 m over the deck as they kneel, `ICrew.Place`, the hull's own weight its design's less one crew member; `CrewStub` is a test's crew member; the rudder seen, B36: on the tiller's pivot, so it turns with `Rudder.angle` about the same stock as the bar, the blade's trailing edge to the side the bow turns toward and the bar the other way (`Boat.BuildRudder`, `RudderBlade`, `RudderEdge`, `RudderBladeAngle`): a steering oar trailing over the stern on the raft and the dugout, a blade hung on a stock at the sternpost on a planked boat, none on the motor canoe (its leg is its rudder); drawn only, no collider, no force; `node ../tools/rudder.mjs [folder] [wind]` checks it on the raft, the canoe and the longship; and shapes the sail's cloth each frame, `Boat.ShapeSail`: it fills with the push on it, hangs slack in a calm, shivers when it luffs; a square sail hangs from a yard across the mast with no boom and a sheet at each lower corner, and the yard is hauled up and let down); the anchor (`Anchor`: a stone on a 36 m line at the bow, worked by a hand on the line; it lies on the bed where the line reaches it, holds best with three depths of line out, and drags past what it holds); the test's motor (`Motor`, on the motor canoe only); boats lashed into one craft with beams (`Beam`, `Boat.Lash`, `LashedAtStart` for the outrigger canoe, D9) |
| `Scripts/Life/` | Living things (D14): what each does comes from its needs and is fixed by the seed, the hour and the clock. `BirdKind` (a kind's numbers: tern, booby, frigatebird), `Colony` (where a bird of an island's colony should be and what it is doing, pure arithmetic), `Birds` (bodies for the birds near the view: flocking, dives, the frigatebird's chase; drawn many at a time); fish the same way: `Shoal` (which schools and packs there are and where each one's middle is, pure arithmetic, with `FishKind`), `Fish` (bodies near the view: schooling, bolting from hunters and swimmers); what grows on the sea bed round an island (`Reef`: coral on rocks, sea fans, sea grass and weed from the island's seed, a patch of bed at a time, each thing stood on the bed as drawn; and the rock roofs of the tunnels under the reef, `IslandPlan.Tunnels`) |
| `Scripts/Land/` | The home village as it looks (`Village`, D6: huts round a clearing, a shelter, a fire, a dock into the lagoon, solid below its boards for a hull to lie against, with four posts a painter is made fast to (`Bollard`, B03); sited by `IslandPlan.Home`, which levels its ground (`village`, `dockFrom`, `dockLength`); the fire and the dock's torches are lit from dusk to dawn by the shared hour; the fire's smoke stands some 100 m over it day and night and leans with the wind, seen from about a kilometre; solid to walk on and into; nobody lives there yet). How a game begins (`Castaway`, D16): wrecked on the wreck island (`IslandPlan.Wreck`), with logs and a mast on the beach to carry to the shallows and lay into a raft; the raft itself waits there put by (`Boat.Stow`) until it is built. The first breeze (B35, GLOSSARY) blows from the moment you are wrecked, 1.6 straight for the village's dock (`IslandPlan.BreezeStrength`, the wreck's `villageWay`), whatever the weather, until you have landed (B39: the raft tied to a dock post, or one of the crew on the home island's ground or the dock, `Castaway.Landed`; `BREEZE let go ... : <how>` in the log) (`Castaway.BreezeUntil`, `Blow()`, the keeper's; shared by `NetWorld`, saved as `Saved.breeze`; none after a jump ahead). **The first trip's gust (B39, GLOSSARY):** the first time the raft comes within `Castaway.GustAt` (120 m) of the dock's head with the starting wind blowing, the warning sign for `Sky.GustWarns` (8 s): a dark ruffled band coming down the wind from astern (`Sea.shader`'s `Squall`, from `_SeaSquall`, set by `Sky.Gust`), the wind's sound rising and the mast creaking (`SeaSound`'s creak, which also creaks at a mast strained past 55%); then the starting wind at `Castaway.GustStrength` (5) for `Sky.GustHolds` (4 s), breaking a mast with its sail up through the mast's own load, and then the starting wind at half (`GustLeaves`). The sea's memory does not take the gust in (`Sky.Breeze(..., felt: false)`). `Castaway.GustSparesLowered` (on; `-gust-spares-lowered 0` off): off, the gust breaks the mast even with the sail down. `GUST` and `MAST` lines in the log. The raft starts with no spare spar (`Boat.Spare`, `HasSpare`); the village's new mast (`Land/VillageMast`, by the dock's landward end, no physics body until it is let go somewhere) is carried and let go looking at the broken mast's step. The skip points skip the gust (`SkipTheGust`: the mast whole, the spare back). Shared (`NetWorld`: the gust's moment and place, the new mast; `NetBoat`: the spare), saved (version 5: the mast broken, the spare, the gust, the new mast). **A played build begins this way; Play mode in the Editor and every tool begin aboard the raft off the village as before** (a build too, with `-aboard`: `tools/net.mjs` passes it). To try the beginning in the Editor: in Play mode, `unity command eval "Castaway.Instance.Begin(); return 1;"`. Four jumps past it (F6, F7, F8, F9, or `SkipToRaft`, `SkipToVillage`, `SkipToStorm`, `SkipToSea`): the raft built, the village, a storm at sea (a forced storm sky and a hurricane's sea by hand, 4 km from land), and the open sea in the weather as it is. **Washing up (B11, GLOSSARY: lost, wash up):** `WashUp` (on the Castaway object) watches this machine's player: swimming, not hanging on, with no boat within `WashUp.BoatWithin` (60 m) and no ground under `ShallowDepth` (1.5 m) of water within `ShallowWithin` (150 m, by the plans, `ShallowsNear`, looked at once a second) for `LostAfter` (90 s) it is lost; from `SignFrom` (45 s) the view darkens at its edges and the strokes slow (`Sailor.Weary`, to half speed); then the screen goes dark over 2 s as the player goes under (`Sailor.Sinking`, so a crew mate sees them go down), and they come to on the nearest point of any island's beach (`WashUp.Shores`, 360 bearings an island, the first ground a metre above the sea, found on a worker thread while the screen darkens; the next nearest if the place is inside something), facing inland, the screen lightening over 2 s. The hour moves on 3 (`Sky.ShiftHour`) only on the keeper's machine (alone, or the host) and only when no other player is aboard a boat; a joiner washing up never moves it. Nothing new is shared or saved: a player's place already is. The boat is left where it was. `WASHUP` lines in the log. `node tools/washup.mjs` (Play mode, the whole game 8 times as fast) checks a swimmer 20 m from the raft for five minutes, hanging on, in the village's shallows and its lagoon (none lost), and one 300 m off (lost at 90 s, where it came to); `node tools/net.mjs <folder> 140 local washup` puts the joiner 900 m off the raft and prints its place going from the sea to the beach on both machines and the host's hour; the scripted run's `15 washed up`. What a player holds is not let go when they wash up (a bundle of flax comes ashore with them). **Loose things (B09, GLOSSARY):** `LooseThings` (on the Castaway object, ticked by `Castaway.Update`) keeps every `Loose`: the raft's logs and mast while it is built (ids 0 to 4, both hands, `Castaway.LayPart`, `AtFrame`; `Castaway.PartPlace` and the rest read them as before) and bundles of flax (ids from 100, one a hand: `Sailor.Laden`, `Down`, `Closed`; a handle looked at more squarely than a bundle wins the hand). A thing is free (the keeper's physics, `Flotsam`), used (laid), held (by a client, in a hand or both), aboard a boat (a child of it, its collider off, weighed where it lies: `Boat.Cargo`, 8 kg a bundle; a free bundle that lands on a deck goes aboard too) or hung on the rack (a slot). Let go: on the rack if looked at within reach, else on the deck looked at or under the hand, else it falls from where the look goes (at most `TossedTo`, 1.2 m). Shared as `NetWorld`'s `LooseShared` list and the pulls list (RPCs `TakeRpc`, `DropRpc`, `LayRpc`, `PutAboardRpc`, `HangRpc`, `PullRpc`); saved (version 6: `Save.loose`, `Save.pulls`; held things as lying where they are). **Flax** (`Flax`): stands from each high island's seed but the home island's (`Flax.Stands`, at most 12, 14 m apart, 0.8 to 4 m up and 6 to 45 m behind the shore; `Islands` raises them as `FlaxStand`s with the ground), four bundles a stand, each pull back after a day of the pace (`Flax.Pulls`, `Left`); the first island it grows on (`Flax.FirstIsland`, seed 1: the high island 5.9 km west) and the water off its handiest stand (`Flax.Landing`); `-no-flax` hides the stands. The rack (`FlaxRack`, built by `Village` by the dock's foot, 24 slots on two bars). The jump F11 (`SkipToFlax`, debug panel "flax F11"): aboard the raft in that water, `FlaxStandAt` the stand. `node tools/flax.mjs [--verbose]` (Play mode, the whole game twice as fast) pulls seven bundles by hand, lays them on the deck, jumps to the open sea and sails 200 m (each where it was?), lets one go over the side (floats, falls astern?), jumps to the village, hangs six on the rack, saves, takes three off and loads (six on the rack?); `node tools/net.mjs <folder> 90 local flax` (NetFlaxTest: the joiner pulls a bundle and lays it on the deck, the host sees it there) |
| `Scripts/Look/` | A bird as a few faces (`BirdShape`); a fish (`FishShape`); the players' body (`RobotBody`: the 5e game's robot, Unity's Starter Assets figure, copied into `Assets/Starter Assets` by hand and **not in git**; without it `Play/Arms` draws plain limbs; it is dressed as an islander until there is a figure of our own (`RobotBody.Dress`: its plates painted out for skin, a dyed wrap and arm bands in each player's own colour, a straw hat on the others); `RobotKit` in the scene holds the figure and its three motions); coral, fans and sea grass (`ReefShape`); a palm grown from numbers (`PalmShape`); textures painted from numbers (`Paint`: planks, grain, bark, sail cloth); the builder saves them to `Textures/` |
| `Scripts/Net/` | Playing together (D1, ported from the 5e game: Netcode for GameObjects, one player hosting): `NetSession` (host or join, by address or by a Relay join code; the debug panel's buttons, and command-line flags for tests), `NetWorld` (the host's clock, hurried time and hand-set wind, for everyone), `NetBoat` (the host runs each boat; the others get a moved copy and its sail, rudder, oars and water), `NetSailor` (each machine runs its own player and tells the others where it is **on its boat's deck**, not in the world; elsewhere it is a body to see and, on the host, one of the boat's crew), `NetVoice` (voices, ported from crew-build: one Vivox channel a session, each voice played from its speaker's head by Unity's own 3D sound; a speaker holding the horn carries several times as far; online sessions only) |
| `Scripts/Play/` | The player, in first person with two hands (`Sailor`; its body seen looking down, `Arms` or the dressed robot, `Look/RobotBody`; what a hand holds is `Boats/Handle`, D7): aboard (it slides off a deck tipped past 20 degrees on a raft, 30 a hull, unless a hand is on something fixed; it steps aside from crew nearer than 0.45 m, `KeepRoom`), ashore (walking, running, a jump), wading, swimming and diving (a breath lasts 30 s), hanging on to a boat's side and hauling aboard, pulled aboard by a crew mate (`NetSailor.PullAboard`), stepping or diving off. The menu (`PauseMenu`, Esc or Start; mouse, keys or pad, B15): play together, save and load (`save.json`, B16: versioned, 4 added the pace, 5 the broken mast and the new mast (B39), a backup kept, written on quitting, the anchor and the crew's places), settings (`Settings`, B14, kept in PlayerPrefs), keys, quit. The ring on what a hand can take, with its mark (`HelmHud.Dot`, `Marks`, B08): the only thing the game draws; the debug panel (F2) and frame times (F3, `FrameMeter`) are shut until asked for. For tests and tools: `Helm` (F1, the test's own helm keys and camera), `Autopilot` and `PolarProbe`, `Probe` (the tour's numbers, its helmsman and its own stretches), `FrameMeter` (`-bench <file>`: sixteen views and a table), `Cost` (each update's main-thread cost) |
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
node ../tools/tests.mjs                             # the EditMode tests (tools/tests.cs): a line a test, then "all passed"
unity command console get --level error --result-only
node ../tools/fast.mjs [wind 0-6] [degrees off the wind] [seconds]   # the motor canoe at full throttle: its speed, and how long it is thrown clear of the water
node ../tools/polar.mjs [Raft Canoe Longship] [--wind 0-4] [--sail 0.5] [--pair 2 | --outrigger] [--flat] [--seconds 60]
node ../tools/shots.mjs <folder>                           # screenshots aboard each boat and from the overview
node ../tools/sky.mjs <folder> [views file] [--stop]       # the sky at fixed clock times and views (tools/sky-views.txt)
python ../tools/sheet.py <folder>                    # a contact sheet of a folder of screenshots (sheet.png)
```

- **Frame times are judged on a build, not in the Editor:** `node ../tools/build.mjs`
  (menu **Boat > Build Windows** into `Builds/Windows` on the PC, **Boat > Build Mac** into `Builds/Mac` on the Mac; not in git), then
  `node ../tools/bench.mjs [width height]` prints the table of seventeen views (B17 added the wreck beach, the village
  and the dock at night, under water over the reef, the storm and the surf; B09 `flax`, 3.5 m from a stand of it, and `-no-flax` the same view without: 251 to 485 fps at 2560x1440 on an
  RTX 4080 Super; about five minutes;
  a window opens). The target is 60 fps on an RTX 4070 at 1440p.
- **Two players:** `node ../tools/net.mjs <folder>` runs two copies of the build on this machine, one
  hosting and one joining (the joiner takes the tiller), and prints whether they agree. In a
  session started by hand: the debug panel's buttons (Esc frees the mouse). `node ../tools/net.mjs <folder> 90 local build` (or `online`) has the two build the raft together by script (`Net/NetBuildTest`: each carries a part to the frame, one is dropped and taken again, both reach for one part at the same moment, the host lays the rest) and prints whether they agreed on every part, how far apart they had a part lying still, how near a carried part was to its carrier, that both made the raft in one place, and who won the race on each machine; the loser of the race saves a picture of the winner carrying (`watching-the-other-carry.png` in its film folder). `node ../tools/net.mjs <folder> 170 local breeze` begins both wrecked, makes the raft with both aboard and then lays it off the dock's head, and prints how far apart the two have the wind while the first breeze blows and after it is let go (each report line has the wind and the breeze, B35). `node ../tools/net.mjs <folder> 50 local save` has the host save with the joiner ashore, jump to the open sea and load, and prints where the joiner is on each machine (B16; the joiner is held still with `-net-test-still`: an unscripted one ran down the beach by itself). `node ../tools/net.mjs <folder> 60 online warp` begins both wrecked on the island, as a played game does, and has the host jump ahead to the village and hurry time on (the joiner should come with it and keep its hour); `node ../tools/net.mjs
  <folder> 45 online` does the same through Relay by a join code and tries the voices (a recording
  played into the host's, the joiner's level heard); the project is linked to Unity Cloud, with
  Relay and Vivox on.
- **After changing code:** `node ../tools/compile.mjs` (the Editor takes the files in and compiles; any
  C# errors are printed, then "compiled"); `node ../tools/compile.mjs build` also rebuilds the scene.
- **The rudder seen (B36):** `node ../tools/rudder.mjs [folder] [wind 0-6] [look down]` (about six minutes, Play mode in
  the Editor): the scene's raft made each of the raft, the canoe and the longship, rowed ahead with the tiller hard
  to port, amidships and hard to starboard for 10 s each: the blade's angle as drawn, the bar's side, the yaw
  gained; then from the helm's eyes looking aft and down whether the blade is in the frustum, what a ray to its
  middle hits (the colliders, and the drawn hull: the colliders are convex, and the eyes are inside one), and how
  many of 49 points on the blade above the sea are seen. With a folder, a picture of each.
- **The first landing (B39):** the scripted run's first crossing is the first trip: it sails at the dock, the gust breaks the mast at about 103 m, it rows the rest (to within 10 m of the dock's head), then `9 tied up at the village after the first trip` (the painter on a post: the starting wind let go then) and `14 the new mast from the village` (fetched from the dock by script, stepped, sailed). `TOUR_ARGS="-tour-lower-sail 3"` lowers the sail 3 s into the warning sign. `node tools/landing.mjs save` (Play mode: a save between the mast breaking and landing, loaded), `node tools/landing.mjs sign <folder>` (pictures of the sign from the raft, looking astern), `node tools/net.mjs <folder> 120 local gust` (two players: the mast breaks on both, the joiner fetches and steps the new mast).
- **Has it got harder to play, or worse:**
 `node ../tools/tour.mjs` (about three minutes on the PC, eleven on the Mac; `quick`, three
  stretches, under two) plays the same stretches every time and writes a line of numbers for each to
  the machine's own kept file, `tools/tour.txt` (`tools/tour-quick.txt`) on the PC and `tools/tour.mac.txt` (`tools/tour-quick.mac.txt`) on the Mac, chosen by `tools/lib/machine.mjs` (a file named on the command line is used as given; the two machines' runs differ, T03), then shows what changed (`tools/tour.mjs quick from 1200`: the world's clock begins there, the first crossing in later weather, B35; its lines go to `Builds/tour-from.txt`; `TILT` lines in `Builds/tour.log` say when and how each new worst tip came): walking the beach, one's own body in one's
  own view, the first crossing, leaving the wreck island, leaving the village by oar and by sail, the open sea,
  tied at the dock, over the side and back aboard in fair weather and in the storm, the storm holding on and not,
  swimming at the raft, lost 300 m from it in the open sea and washed up (B11) (`Play/Probe`: how far the raft got and whether the way meant, aground, tilt, how the sea
  carried it, aboard, the slowest frame, the view inside something solid or one's own body, the crossing's
  minutes). **The game runs it itself in a build** (`Play/TourRunner`, `-tour <file>`): the game clock is
  scripted from the first frame (one physics step a frame, the shared clock from a fixed moment, the islands'
  ground made in the frame it is asked for), so it runs about five times faster than real time in a small window,
  needs no Editor between steps, and **every run on one build gives the same lines** (B42: the file's last line, a
  hash of every line but the slowest frames and the wall time, is the same). `tools/tour.mjs [quick] repeat <n>`
  runs it n times and prints, line by line, whether they agreed and the spread where not (`tools/tour-spread.mjs`;
  the runs in `Builds/repeat/`); `tools/tour.mjs quick times <x>` runs it with the whole game x times as fast a
  frame (`Builds/tour-times.txt`); `TOUR_ARGS` passes more to the game. The build is made first only if code, a
  shader or the scene changed (if that build fails, it stops: build by hand). Run it after a change to the raft,
  the sea, the islands or the player, and commit the file. The old tour driven through the Editor is
  `node ../tools/tour-editor.mjs` (ten minutes).
- **The game clock (D17):** game code tells the time by `GameClock` only (`Time`, `Step`, `PhysicsStep`,
  `Frame`, `Now`, `World`; `Next`/`Reached` for work done every so often on whole steps of game time), and only
  it sets `Time.timeScale` and `Time.captureDeltaTime`. `node ../tools/lint.mjs` (rule `clock`) fails a new
  direct read. The only exceptions (its `clockFree` list): the Editor's own code, the clock itself, the menu
  (`PauseMenu`, `Settings`), the frame meter and the cost lines, the voices (`NetVoice`), the playtest notes' file
  names (`HelmHud`, `DateTime.Now`), a test's own timeout (`Probe`'s `asked`), a test's own wall time and report
  (`TourRunner`'s `began`, `NetSession`'s report a second apart). A frame's real length for a measure is
  `GameClock.FrameTookSeconds`. A tool that wants one moment sets `GameClock.Source` and puts it back. Work done
  every so often: `if (GameClock.Reached(next)) { next = GameClock.Next(1f); ... }`, so it falls on the same
  physics step at any multiplier. **The multiplier's limits (B42):** the way made is the same to a metre at 1 to
  16 times, the time taken not to a second (the first crossing 5 min 50 s or 5 min 54 s): what runs once a frame
  (the player's movement) steps differently. Per-frame springs step at most 0.05 s (`StepAtMost`), so above 4
  times they fall behind game time; at 8 times before that limit the storm threw the view to infinity.
- **The world's pace (B43):** `node ../tools/weather.mjs [place] [--hours 3] [--weather-pace 2] [--reach 3.9]
  [--storm-in 600]` asks the weather ahead at a place (`crossing`, `village`, `wreck`, `lane`, `here` in Play mode,
  or `x,z`) at the game's pace or the flags'; out of Play mode, no Play mode needed. `node ../tools/pace.mjs day`
  (Play mode, the whole game 4 times as fast: a day of 10 minutes and the weather at 2, the sun, the fires, the wind
  at the crossing), `storm [--weather-pace 2]` (the raft taken to `lane` and a storm asked for in 600 s: when it
  comes, and the wind and the waves round it), `save`, and `net <folder>` (two copies of the build, the host at a
  day of 10 minutes and the weather at 2). **A storm about every day and a half (B50):** the fronts' tracks still
  move each time a slot's low is born again (`Pace.TrackSpread`, B48), but a cold front's towers no longer storm
  (`Pace.StormShare` 0); the storms are `Storms`', on their own clock (the weather's time over the weather's pace),
  none overhead in the quiet start (the start's own tower 30 km off still storms). For seed 1 over 180 days of 20
  minutes: 119 storms at each of the six places, 4.3 to 5.5 minutes overhead, half at night.
  `node ../tools/weather.mjs storms [places] [--days 180] [--list] [--storm-days 3 ...]` counts them over days of
  the pace (the places by default the village, the wreck, the crossing and `across20`, `across40`, `across60`, 20
  to 60 km across the steering way): how many, the gaps, the time overhead, how many at night, and their signs (how
  many bare, how many out of order, the least time from the first sign), their sizes (light, great, the gaps
  between great ones) and with `--waves` the highest sea each raised (`WeatherAhead.HighestSea`, the sea's memory
  of the wind worked out as the game does); `--great-share`, `--storm-dial` set those. `weather.mjs village --hours
  1` lists each storm's signs and size with the sun and the fires. `node ../tools/pace.mjs sizes [folder]` brings
  the village's first light, middling and great storm over the tied raft 15 minutes ahead: their towers, the first
  lightning seen, a picture of each coming, and through each the wind, the sea, the rain and the flashes.
  `weather.mjs storms seas seasout` counts at the stormy seas' middle and 10 km past its edge, with the share of the
  time a storm is overhead (`--seas-share` and the rest set them); `pace.mjs seas [folder]` looks from the dock
  toward the stormy seas on a clear day: their towers in sight, and a picture. `node ../tools/pace.mjs village [--lead 600]` ties the raft at the dock
  and brings the village's first storms in play by the weather's start, timing each sign against the forecast;
  `node ../tools/pace.mjs net <folder> 120 --storm-in 60 [--storm-days 0.75]` has two players meet one (the report's
  `storm=`, `stormnow=` and `storms every=`).
- **What a player found wrong:** in a build, F10 saves a picture of the view and a line of where
  it was and what was going on (`HelmHud.Note`, in `%USERPROFILE%/AppData/LocalLow/DefaultCompany/Boat/notes` on the PC, `~/Library/Application Support/DefaultCompany/Boat/notes` on the Mac:
  `notes.txt` and a png each). Read the lines first; open a picture only where a line doesn't say enough.
- **A flicker or a hitch:** `node ../tools/film.mjs <folder> [seconds]` films Play mode (small pictures
  and every frame's numbers) and prints where the picture jumped and came straight back. Stills
  can't show these: two were found this way that had been there for a day (the sea flickering at
  each step of its mesh, the sail changing sides every frame before the wind).
- **The close water's look:** `node ../tools/water.mjs <folder> [wind 0-6] [seconds] [views file]`
  shoots the views in `tools/water-views.txt`, each after the sea has run some
  seconds in it (foam needs the waves to move).
- **What costs the main thread:** every Update, LateUpdate, FixedUpdate and OnGUI of ours opens
  with `using var cost = Cost.Of("Class.Method");` (`Scripts/Play/Cost.cs`); the benchmark writes
  each view's costs beside its table (`<name>.costs.txt`). Give a new component's updates the
  same line.
- **Tests:** `unity command test run` stalls in this project (it never
  returns), so `tools/tests.cs` runs the NUnit tests through `script eval`.
- **The probe:** `tools/polar.mjs` sails each boat on autopilot at fixed angles
  off the wind and prints speed, heel, leeway, speed made good upwind and the
  most water shipped (its crew bails). `--wind` takes the wind by hand (until
  B22 the weather set it back at once, and every run sailed the weather's wind). It
  is the cheap check that a physics change didn't break the boats.
- **The sky's check:** `tools/sky.mjs` is the only way to judge clouds. It
  reimports the sky shaders, starts Play mode, fixes `GameClock.Source` and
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
  `Application.isPlaying` first (`polar.mjs` does).

## The checks are Node scripts

`tools/*.mjs` run the same on the PC and the Mac (T02): `tools/lib/machine.mjs` is what differs (the build's
place and menu, starting and stopping it, the save folder and the build's settings: the registry on the PC, the
`defaults` domain of the project's bundle identifier on the Mac), `tools/lib/editor.mjs` drives the Editor
(always this project's, by `--project-path`, so another open Editor is never sent a command). `net.mjs` copies
the save folder and the settings aside before the two copies run and puts them back after. Their own tests need
no Unity: `node --test "tools/**/*.test.mjs"`. On the Mac the Editor first opens on an untitled scene; a tool
that starts Play mode opens `Scenes/SailingTest.unity` when no scene is open. Still in shell: `release.sh` (its
`release.mjs` is ported but not yet run, and a release is not run to prove it). On the Mac the tour takes about
eleven minutes, not three, and its lines leave out how near one's own body came to the view (the robot figure,
`Starter Assets`, is not in git).

## What's in git

The scene and materials are generated but committed (text YAML). `Library/`,
`Temp/`, `Logs/`, `UserSettings/` and the IDE files are ignored. Line endings
are LF; Windows tools that write CRLF need fixing before a commit.
