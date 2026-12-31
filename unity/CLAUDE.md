# The Unity project

Unity **6000.3.27f1** (6.3 LTS, URP), the version in
`ProjectSettings/ProjectVersion.txt` (D1). Never open it with another Editor
version: it upgrades the project. Our code is all under `Assets/Boat/`.

This file is the map. The detail sits with the code: each code folder has
its own `CLAUDE.md`, loaded when you work in that folder, and the tools
have `../tools/CLAUDE.md`. Each cut module (an assembly of its own) is a folder
holding its code, its shaders (`Shaders/`), its scene parts (`Editor/`) and a
`CLAUDE.md` saying what it is, its faces, what it may reference, its tests
(`core/Tests.<Module>/`) and how to prove a change (R25; the lint holds it).
`Scripts/Sea/`, `Sky/`, `Far/` and `Air/` keep their longer detail in `docs/`
beside this file.

**Some rules run on the walking page too** (`Murmur`, `TownHearing`, `WordsLaid`, `WordsRoom`, `SolidFolk`, `FolkManners`, `WalkedLine`): after changing
one, `node tools/walk-code/make.mjs`; how to write a rule for both, and turn its numbers by hand: `../docs/work/one-set-of-rules.md`.

## Where things are

| Folder | What lives there | Detail |
|---|---|---|
| `Scripts/Sea/` | the waves, the surface, surf, foam, wake, spray, whirlpools; an assembly of its own, `Boat.Sea` (R19), reaching the game only through its faces (`SeaFaces`) | `Assets/Boat/Scripts/Sea/CLAUDE.md`, `docs/sea-and-waves.md` |
| `Scripts/Sky/` | the weather, the storms, the pace, lightning, the sky, the clouds, the day and the night: `Boat.Sky` (R19), its face `SkyFaces` | `Assets/Boat/Scripts/Sky/CLAUDE.md`, `docs/weather-and-storms.md`, `docs/sky-and-light.md` |
| `Scripts/Far/` | the far view: the world's shape, the far islands' shapes: `Boat.Far` (R19), its faces `FarFaces` | `Assets/Boat/Scripts/Far/CLAUDE.md`, `docs/sky-and-light.md` |
| `Scripts/Ice/` | the ice wall in the north, its mist, the drifting ice, the calvings, the brash and the ice broken (W03 to W07): `Boat.Ice` (R38), above the sea, its faces `IceFaces` | `Assets/Boat/Scripts/Ice/CLAUDE.md`, `docs/sky-and-light.md` |
| `Scripts/Air/` | the air's sums: `Boat.Air` (R19) | `Assets/Boat/Scripts/Air/CLAUDE.md`, `docs/sky-and-light.md` "The air" |
| `Scripts/Play/SeaFacesFilled.cs` | the one file where the game fills the sea's, the sky's, the far view's and the ice's faces | |
| `Scripts/Boats/LandFacesFilled.cs` | the one file where the game fills the land's face (`LandFaces`: the boats, the dock's bell) | `Assets/Boat/Scripts/Land/CLAUDE.md` |
| `Scripts/BoatPlan/` | the boats' plain plans: the design, the hull's shape and sums, the ship's plan, the lashings, the own rafts' places, the grips, the sail's cloth; an assembly of its own, `Boat.BoatPlan` (R20), below the land | `Assets/Boat/Scripts/BoatPlan/CLAUDE.md`, `Assets/Boat/Scripts/Boats/CLAUDE.md` |
| `Scripts/Kit/` | the building kit (C164): a building's recipe of parts in looks and its mesh data (`Boat.Kit`, plain, in the core), drawn by distance in Unity (`Kit/Drawn/`, `Boat.KitDrawn`); below the island maker, the cities and the settlements; its workbench `Scenes/Modules/KitWorkbench.unity` | `Scripts/Kit/CLAUDE.md`, `docs/building-kit.md` |
| `Scripts/Paths/` | the path kit: every worn path (the hill path, a made island's footpaths, trodden areas) made from its line, width, wear, ground and seed: the near map, the verge, the earth by ground, the stones, the far look; an assembly of its own, `Boat.Paths` (C172) | `Assets/Boat/Scripts/Paths/CLAUDE.md` |
| `Scripts/LandPlan/` | the islands' plan as plain sums of the seed: where the islands, paths, rocks, trees and plants are, the ground's layers, the palms, sand or grass, the weather's drift, the home lane; an assembly of its own, `Boat.LandPlan` (R18) | `Assets/Boat/Scripts/LandPlan/CLAUDE.md`, `docs/islands-and-land.md` |
| `Scripts/ValleyChem/` | the valley isle as a chemistry world: its cells as the chemistry core's ground by their looks, waking near the players (4 chunks, kept to 6) and where fire burns on (24 more at most, I26c), stepped once a tick; in play stepped six times a second by the host or a lone player only, a tick a part at a time (the plan, a chunk woken, a slice) within 3 ms a frame or 15% of a slow one (I26c, I32), its look a chunk at a time in what is left, its burning, wet and scorched cells drawn on the ground and its grass, flames, smoke and a light (I26b); an assembly of its own, `Boat.ValleyChem` (I26a), the first that names the chemistry's | `Assets/Boat/Scripts/ValleyChem/CLAUDE.md` |
| `Scripts/Land/` | the village, its dock posts; the islands raised and built (`Islands.cs`, out of `Sea/` in R19); an assembly of its own, `Boat.Land` (R20), reaching the boats only through its face (`LandFaces`) | `Assets/Boat/Scripts/Land/CLAUDE.md`, `docs/islands-and-land.md` |
| | the start, the starting wind, the gust, washing up | `Assets/Boat/Scripts/Land/CLAUDE.md` |
| | loose things, flax, the rack, the loom, the woven sail, timber and resin, the village's canoe | `Assets/Boat/Scripts/Land/CLAUDE.md` |
| | the building kit: the looks and parts every built thing is made from (B223, D18) | `docs/building-kit.md` |
| `Scripts/Boats/` | boat stats, hulls, sail, oars, rudder, anchor, lashing, the ship; an assembly of its own, `Boat.Boats` (R21) | `Assets/Boat/Scripts/Boats/CLAUDE.md` |
| `Scripts/Play/` | the player and its hands, the aim ring: `Boat.Player` (R22), the network reached through `Peers` and `IMate` | `Assets/Boat/Scripts/Play/CLAUDE.md` |
| `Scripts/Menu/` | the menu, the Debug page, the debug panel, the marks: `Boat.Menu` (R22) | `Assets/Boat/Scripts/Menu/CLAUDE.md` |
| `Scripts/Measure/` | the measurers: the probe, the scripted run, the views, the bench's views, the frame and sound meters, the city's measurers: `Boat.Measure` (R23), naming everything, named by nothing but the runs and the Editor | `Assets/Boat/Scripts/Measure/CLAUDE.md`, `../tools/CLAUDE.md` |
| | saves, settings, playtest notes | `Assets/Boat/Scripts/Play/CLAUDE.md` |
| `Scripts/Save/` | the save as a plain snapshot, its stores and its text, the loose things' and the flax's records in it; an assembly of its own, `Boat.Save` (R17) | `Assets/Boat/Scripts/Save/CLAUDE.md` |
| | the measurers and the frame meter | `../tools/CLAUDE.md` |
| `Scripts/Goals/` | the gameplay loop's rules: deeds, asks, the board, coins and their hoards, stalls, hirelings (D25); an assembly of its own, `Boat.Goals` (R17) | `Assets/Boat/Scripts/Goals/CLAUDE.md` |
| `Scripts/Materials/` | the material library: every substance (wood, stone, cloth, rope, straw ...) defined once as a swatch, its kinds (oak, pine, palm; flint, chalk, sarsen), wood's forms and the variants as layers over it, the building kit's looks (`KitPalette`) and the paintings (`Paint`); its Unity half (M02): the kit's materials made once (`MaterialLibrary`), handed out through its face (`MaterialFaces`), and the kit's shader (`Kit.shader`, `KitPatches.hlsl`); an assembly of its own, `Boat.Materials` (M01), below every module that draws a substance | `Assets/Boat/Scripts/Materials/CLAUDE.md`, `docs/building-kit.md` |
| `Scripts/Patches/` | patches: wet, heat and fire on a thing's surface in small squares, no rolls (D38); an assembly of its own, `Boat.Patches` (R17) | `Assets/Boat/Scripts/Patches/CLAUDE.md` |
| `Scripts/Chart/` | the crew's chart: what is found and how well, its span redrawn smaller as the known world grows, drawn on bark cloth (H10); an assembly of its own, `Boat.Chart` (R18) | `Assets/Boat/Scripts/Chart/CLAUDE.md` |
| `Scripts/Asks/` | home's asks in play, their plain half (#1554): the day's board, the crew's journal and purses, what a token shows, their text; an assembly of its own, `Boat.Asks` | `Assets/Boat/Scripts/Asks/CLAUDE.md` |
| `Scripts/City/` | a great city in play: its own scene, its streets and quay from its plan (C38); its look an assembly of its own, `Boat.CityLook` (`City/Look/`, T111), drawn on the city's workbench; its faces `Boat.CityFaces` (`City/Faces/`), its scene `Boat.CityScene` (`City/Scene/`) and its game side `Boat.City` (`City/Game/`, R21) | `Assets/Boat/Scripts/City/CLAUDE.md`, and one in each of `Look/`, `Faces/`, `Scene/`, `Game/` |
| `Scripts/CityKinds/` | the catalog of the great cities' kinds: a record a kind naming its plan, kit, ground, hinterland, people, night and voice by id, joined to where each lives (C102); `Boat.CityKinds`, its record and words below every part in `Faces/` (`Boat.CityKindFaces`) | `Assets/Boat/Scripts/CityKinds/CLAUDE.md` |
| `Scripts/World/` | the world's size and wrap, the one seeded hash, the clock and the cost lines, work that may wait, the player's settings and the game's folders, the command line and its lists, and nothing else (fenced: `../tools/work/bases.txt`, #1788): an assembly of its own, `Boat.World` (T111, R17), which every other stands on | `Assets/Boat/Scripts/World/CLAUDE.md` |
| `Scripts/Faces/` | the faces between modules: each lets two modules speak that may not name each other, and keeps only what is handed in; an assembly of its own, `Boat.Faces` (#1788), just above the base | `Assets/Boat/Scripts/Faces/CLAUDE.md` |
| `Scripts/Frame/` | what one frame may do and draws: the drawing distances, the dropped shades, the count of draws, work cut in steps; an assembly of its own, `Boat.Frame` (#1788), just above the base | `Assets/Boat/Scripts/Frame/CLAUDE.md` |
| `Scripts/Chances/` | the chance moments (D23, #1788): the one book, the bag, the held glow, the freak wave; an assembly of its own, `Boat.Chances` (#1788), just above the base | `Assets/Boat/Scripts/Chances/CLAUDE.md` |
| `Scripts/Leaves/` | leaves with a drawn edge and the drifts plants stand in; an assembly of its own, `Boat.Leaves` (#1788), just above the base | `Assets/Boat/Scripts/Leaves/CLAUDE.md` |
| `Scripts/Light/` | the light on the land: the fires' and lamps' slots on the ground, rooms, the light under great caps, through leaves and from a low sun, the ground's shade; an assembly of its own, `Boat.Light` (#1788), just above the base | `Assets/Boat/Scripts/Light/CLAUDE.md` |
| `Scripts/Fire/` | a fire: its colour, its flames, its looks handed in, how it is lit, where its smoke hands over; an assembly of its own, `Boat.Fire` (#1788), just above the base | `Assets/Boat/Scripts/Fire/CLAUDE.md` |
| `Scripts/Wing/` | the wing of sailcloth one flies from the city above the clouds: its rule, its air, the way down, whose lies where; an assembly of its own, `Boat.Wing`, just above the base | `Assets/Boat/Scripts/Wing/CLAUDE.md` |
| `Scripts/Doors/` | a city's and a town's doors as friends tell each other of them, and forgotten in another world; an assembly of its own, `Boat.Doors`, just above the faces | `Assets/Boat/Scripts/Doors/CLAUDE.md` |
| `Scripts/Between/` | a thing two players may both hold, hand over and throw to each other (`-between-two`, off): its rule, who keeps it, what is asked and told; an assembly of its own, `Boat.Between`, just above the base; what goes by it, every loose thing, the hot coal and the long mast, in `Shown/` (`Boat.BetweenShown`) | `Assets/Boat/Scripts/Between/CLAUDE.md`, `Assets/Boat/Scripts/Between/Shown/CLAUDE.md` |
| `Scripts/Dark/` | the dark places: the light laid once into a cave, a hold or a shut room, the eye that opens to it, the sun's beam (`-dark-places`); an assembly of its own, `Boat.Dark` | `Assets/Boat/Scripts/Dark/CLAUDE.md`, `docs/dark-places.md` |
| `Scripts/Climate/` | the air's and the sea's warmth, the slow sun, the wind belts, the great storm's shape, ice and how it melts, is stowed and kept, as plain sums; an assembly of its own, `Boat.Climate` (#1788), just above the base | `Assets/Boat/Scripts/Climate/CLAUDE.md` |
| `Scripts/CastleIsle/` | the island with the Japanese castle as plain sums, land first (#1823), walked on `tools/castle-page/`; in the game only with `-castle-isle` (`Shown/`, never seen in Unity yet); assemblies `Boat.CastleIsle`, `Boat.CastleShown` | `Assets/Boat/Scripts/CastleIsle/CLAUDE.md` |
| `Scripts/DamIsle/` | the island with an old stone dam and the lake behind it as plain sums (701): its ground, wall, drowned street, the lake's store and the sluice, walked on `tools/dam-page/`; in the game only with `-dam-isle` (`Shown/`, never seen in Unity yet); assemblies `Boat.DamIsle`, `Boat.DamShown` | `Assets/Boat/Scripts/DamIsle/CLAUDE.md` |
| `Scripts/IslandMaker/` | islands from recipes and biomes, each with a landing (D26); an assembly of its own, `Boat.IslandMaker` (T111), its game-facing files in `Scripts/MadeIslands/` (`Boat.MadeIslands`) | `Assets/Boat/Scripts/IslandMaker/CLAUDE.md`, `Assets/Boat/Scripts/MadeIslands/CLAUDE.md` |
| `Scripts/Games/` | the games played with friends: the game post's round, the race, hide and seek, the sandcastle contest, tug of war, echo, the throw, the shy; an assembly of its own, `Boat.Games` (R17) | `Assets/Boat/Scripts/Games/CLAUDE.md` |
| `Scripts/Talk/` | people who speak: who they are, how talk starts and ends with no button, their lines in their city's voice, asks said aloud, the way (D50); their households, trades and days hour by hour with reasons, and the asks their needs make (K31); an assembly of its own, `Boat.Talk` (R17) | `Assets/Boat/Scripts/Talk/CLAUDE.md` |
| `Scripts/Life/` | birds, fish, the reef's growth; `Boat.Life` (R20) | `Assets/Boat/Scripts/Life/CLAUDE.md` |
| `Scripts/Crossing/` | somebody always knows a shore not walked, and something lies half way (`-somebody-knows`): the crew's book, each shore's sign drawn far off, the six things, the seat at a view; `Boat.Crossing` | `Assets/Boat/Scripts/Crossing/CLAUDE.md` |
| `Scripts/Legend/` | the three creatures of legend that are met (K43 to K45): the giant bird's shadow, the one island's dinosaurs, the unicorn's tracks, as plain sums; an assembly of its own, `Boat.Legend`; the dinosaurs drawn, heard and hunting in play by `Drawn/` (`Boat.LegendDrawn`, `-dinosaurs`), the shadow and the tracks by `Shown/` (`Boat.LegendShown`, `-legends`) | `Assets/Boat/Scripts/Legend/CLAUDE.md` |
| `Scripts/Look/` | shapes and textures from numbers, the birds' and fish's kinds; `Boat.Look` (R20; the players' body is in `Play/`) | `Assets/Boat/Scripts/Look/CLAUDE.md` |
| `Scripts/Sound/` | every sound, made from numbers: `Boat.Sound` (R22; its meter is `Measure/SoundMeter`) | `Assets/Boat/Scripts/Sound/CLAUDE.md` |
| `Scripts/Net/` | playing together, the voices: `Boat.Net` (R23), sealed, the game reaching it only through its faces (`Peers`, `IMate`, `Shared`, `ISharedBoat`); the two-player runs in `Runs/` (`Boat.NetRuns`), each registered by its flag | `Assets/Boat/Scripts/Net/CLAUDE.md`, `Assets/Boat/Scripts/Net/Runs/CLAUDE.md` |
| `Analyzers/` | the game's own Roslyn analyzers (R17): `Boat.Checks.dll`, built from `../tools/analyzers/`, checking the `Boat.*` assemblies, each of which references `Boat.Analyzers` | `Assets/Boat/Analyzers/CLAUDE.md`, `../tools/CLAUDE.md`, "The analyzers" |
| `Scripts/Meteor/` | a meteor cast in play: its aim, fall, splash, steam, ring wave and blow (D41), over `Scripts/Strike/`; the rogue wave (X23) and the lightning bolt (X24); the charms and the charm shelves, boards with pegs (X22) | `Assets/Boat/Scripts/Meteor/CLAUDE.md` |
| `Scripts/People/` | what makes a person's body alive as plain sums (#149): the mouth, blinks, breath, eyes, looks, moves, what a body says by itself, people from numbers; `Boat.People`, its files in `Assets/Boat/People/` | `Assets/Boat/Scripts/People/CLAUDE.md` |
| `Scripts/Strike/` | a cast's strike as plain sums: where a meteor lands, its ring wave, a bolt, a rogue wave (D41); `Boat.Strike` (R23), a leaf that names nothing of the game | `Assets/Boat/Scripts/Strike/CLAUDE.md` |
| `Scripts/<Module>/Shaders/` | every module's shaders in its own folder (R25; the chart in the hand's `Scripts/Play/Shaders/ChartSheet.shader`) | the module's file |
| `Editor/` | the Editor's own code, `Boat.Editor` (R24): `SailingTestBuilder` (**Boat > Build Sailing Test**), which lays the scene parts each module keeps in its own `Editor` folder (R02; a cut module's join `Boat.Parts`, `Editor/Parts/`, by an `.asmref`, R25), the build, the sound's checks; its tests `Boat.Tests` (`Editor/Tests/`). Nothing of ours is left in `Assembly-CSharp` | `docs/editor-driving.md`, `Assets/Boat/Editor/CLAUDE.md`, `Assets/Boat/Editor/Parts/CLAUDE.md` |

## Driving the Editor, in short

Everything goes through the `unity` CLI against the open Editor, with
`UNITY_PROJECT_PATH` set to this folder's full path. From the repo's root:

```sh
unity status --until-ready      # wait out imports and domain reloads
node tools/make/compile.mjs [build]  # compile, print C# errors; build also rebuilds the scene
node tools/check/tests.mjs            # the EditMode tests, then "all passed"
node tools/work/lint.mjs             # ends "no errors"
node tools/check/tour.mjs [quick]     # the scripted run against this machine's kept numbers
node tools/make/build.mjs; node tools/make/net.mjs <folder> 60   # the build starts, two players
```

With no Unity on the machine, or none open: `node tools/check/unity-compile.mjs` compiles all of it as Unity does (the
Editor, a Windows and a Mac player), and `--shaders` every shader too; run it before a push that touches `unity/`.

Read an eval's answer with `--result-only`. More: `docs/editor-driving.md`.

## Always

- **Scenes are built by the builder, never edited by hand** (D1). After
  changing the builder or a serialized default: `node tools/make/compile.mjs build`.
- **Tell the time by `GameClock`, never Unity's `Time`** (D17;
  `docs/game-clock.md`); `work/lint.mjs` fails a new direct read.
- **No comments in code** but one at the top of a file (root `CLAUDE.md`).
- **One MonoBehaviour a file, named as the file:** a second one is lost from a
  build, and its scene then will not load ("level0 is corrupted").
- **Every Update, LateUpdate, FixedUpdate and OnGUI of ours** opens with
  `using var cost = Cost.Of("Class.Method");` (it counts the main thread only: on a worker it counts nothing, B469).
- **A new behaviour is seen on the page before the Editor is opened** (the user, 2026-12-23):
  `node tools/make/new-rule.mjs <Name> --in <Module>` lays out the rule in plain C#, its test, the thin component and every
  row they need, and opens a page where it moves; save the file or turn a slider and the page has it. Open Unity for what
  the page cannot show, and say what that was. A rule or a shape uses only what `core/UnityMath/` gives; the component hands
  it what it sees and lays what comes back (`HullPlan` and `HullShape`, `Colony` and `Birds`). By hand instead: the file in
  `core/World/World.csproj`, its tests in its module's `core/Tests.<Module>/` with a row in `core/Tests.props`, then
  `node tools/check/test-projects.mjs --write` and `node tools/crossing/crossing.mjs --add <file>`. The lint warns of a component that decides.
- **A number from the seed comes from `Seeded`** (`Scripts/World/Seeded.cs`,
  B169), never a new private hash; a new variant goes there, with its old
  copy beside it in `core/Tests.World/SeededTests.cs` if it replaces one.
- **Frame rate is judged on a build** (`tools/measure/bench.mjs`), never in the Editor.
- **Tools that draw or measure frames take the graphics lock**
  (`../tools/CLAUDE.md`); stop only your own clone's Editor and build.

## Top gotchas

- **Changing branches or rebasing under an open Editor** when files under
  `unity/` differ leaves it stuck ("ready" but answering nothing). Close it
  first (`unity close unity`).
- **Kill a stuck Editor by its pid** from `unity status` in its own folder
  (`taskkill //PID <pid> //F`), never by name; then `node tools/make/reopen.mjs open`
  (it sets a stale `unity/Temp/__Backupscenes` aside, which else hangs the next
  Editor on "Recovering Scene Backups"). `make/reopen.mjs restart` does both.
- **A build or an Editor opening leaves the tree clean** (T27): a changed file after
  either is a fault. A new `WindowsBuild.Version` goes in with `bundleVersion` in
  `ProjectSettings.asset` (`tools/make/build-version.test.mjs`).
- **A shader is done only when Unity's older compiler has taken it**, with Windows' words and with the Mac's: it refuses
  (X8000, X3524) what the newer one lets by. `node tools/check/unity-compile.mjs --shaders <name> --older-only`, on Linux
  too; why, and what it stumbles over: `docs/sky-and-light.md`, "What the older compiler refuses".
- **PowerShell drops an empty `""` argument:** run such commands from Bash.
- **`unity command test run` never returns** here: use `tools/check/tests.mjs`.
- **A build starts wrecked on the starting island; the Editor and the tools
  start aboard off the village** (`-aboard` makes a build do the same).

## Where the detail is: read the one your task touches

- `../tools/CLAUDE.md`: proving a task (every tool, the scripted run, the
  bench, the graphics lock, the tests, the .NET build).
- `docs/editor-driving.md`: a `unity` command hangs or misbehaves.
- `docs/game-clock.md`: anything timed.
- `docs/charms.md`: a spell's charm in the hand: taking it, the gather and the cast, dropping and throwing it.
- `docs/sea-and-waves.md`: the waves, surf, foam, wake, spray, whirlpools.
- `docs/weather-and-storms.md`: wind, storms, the pace's settings and flags.
- `docs/sky-and-light.md`: clouds, the day, the Editor's view, shaders.
- `docs/shader-compilers.md`: when a build waits for shaders, before writing a new one, or when one will not compile.
- `docs/first-met.md`: a stop when a thing is first drawn: the shaders recorded and made ready ahead, the `STOP` lines; `docs/first-visits.md`: what one player feels on a first visit, measured.
- `docs/dark-places.md`: a cave, a hold or a shut room, laid lamps, a torch's shadow, a sunbeam (`-dark-places`).
- `docs/hollow.md`: the city in the cave raised by the game (`-hollow`): opening it, ten eyes, what is a stand-in.
- `docs/sleeping-hill.md`: the wide limestone islands with caves in them (`-sleeping-hill`): raising them, where they stand, what can go wrong.
- `docs/islands-and-land.md`: the islands and the village.
- `Assets/Boat/Scripts/Land/CLAUDE.md`: the start, the starting wind, the
  gust, washing up; carrying things, flax, the woven sail.
- `Assets/Boat/Scripts/Boats/CLAUDE.md`: hulls, sails, rudder, anchor.
- `Assets/Boat/Scripts/Play/CLAUDE.md`: moving, hands, the body, the
  screen; saves, settings, playtest notes.
- `Assets/Boat/Scripts/Save/CLAUDE.md`: what a save holds, its versions, its stores.
- `Assets/Boat/Scripts/Life/CLAUDE.md`: birds, fish, the reef.
- `Assets/Boat/Scripts/Sound/CLAUDE.md`: any sound, and measuring it.
- `Assets/Boat/Scripts/Net/CLAUDE.md`: two players, the voices.

When a task changes how a thing works or is checked, update the `CLAUDE.md`
of the folder it lives in (a new folder gets its own, and a line here).

## What's in git

The scene and materials are generated but committed (text YAML). `Library/`,
`Temp/`, `Logs/`, `UserSettings/`, `Builds/` and the IDE files are ignored, as
is the robot figure (`Assets/Starter Assets`, copied in by hand). Line endings
are LF; Windows tools that write CRLF need fixing before a commit.
