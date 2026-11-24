# Handoff

Dated 2026-11-17, updated through 2026-11-20 (rewritten whole; the history is in git and on the tasks' issues). The main work branch is
`u1-sailing-test`, pushed. **Alpha 0.0.8 is released** (2026-11-21, at b1d34a8: https://github.com/anweather/boatgame/releases/tag/v0.0.8-alpha; 0.0.7 at 8700b70; 0.0.6 at 3c93054, 0.0.5 at f988e4e); the next is 0.0.9, when the user asks. A release: set the version in `WindowsBuild.cs` and the notes in `tools/make/release.mjs`, then build, test and `node tools/make/release.mjs alpha` from a clean, pushed tree (about 40 minutes).

## Read first

1. `CLAUDE.md` (the rules) and `unity/CLAUDE.md` (the map: where things are, the top gotchas; the detail in `unity/docs/`).
2. `docs/backlog/README.md`: who does what, two builders on two machines, how a task is worked.
3. `node tools/work/backlog.mjs next` (the backlog is GitHub's issues, one a task, since T72), and
   `node tools/work/backlog.mjs tree` (the open tasks by theme, epic and feature).
4. `.claude/skills/next-task/SKILL.md`: the curator's loop.
5. L01's issue, https://github.com/anweather/boatgame/issues/521: the plain words agreed with the user.
6. The last closed tasks' issues (their reports are comments), `docs/work/RULINGS.md`, and `docs/ROADMAP.md` for the milestones.

## The baseline, 2026-11-23 (the curator)

Taken after three days of the audit's work. The tip is `u1-sailing-test`; the open backlog is 112 tasks (333 done), grouped by
theme, epic and feature, then in `docs/backlog/tree.json` and mirrored to GitHub issues; since T72 the issues alone (`node tools/work/backlog.mjs tree`).

**Decisions since 0.0.8:** D20 the sea, horizon and reflections are drawn from the world, on a globe of 2,000 km radius (a
setting of each save); D21 the ship; D22 modules; D23 rare chance moments, seen while undecided (amends D2); D24 combat by
the hands and the hull (replaces D5). Waiting to merge from the world-design branch: D25 to D36 (goals, generated islands,
sites, seascapes, anchorages, trails and views).

**Built and merged:**
- The far view: the far sea in its own shader file, the far cloud band from 60 km, no screen reads on far pixels (12 down to
  0), the night's black bank and the pale band from 250 and 500 m gone. Still wrong: the night sea brighter than its sky by 2
  to 15 of 255 (F11, cause found), the sky over the line against the haze (F25), a smooth far sea from height (F23).
- The ship: 28 m, 143 t, three decks, three masts; in the game, walked on every level, moored afloat; 9.4, 8.8 and 7.6 knots
  across, broad and running in a fresh wind, 3.0 knots under one player's oars; she leans under sail and shuts her oar ports.
  Built and in check: no sea inside her, darker planked wood. Open: frame rate from her wheel 21% under the raft's, the
  wheel, oars drawn, rope ladders, her inside.
- Modules: allowed reaches between modules 187 down to 128; the scene built from parts, the island raised in steps, the
  player in parts, the clock, settings, sounds, crew and network behind small faces; module scenes for the sea and sky and
  for an island. Open: two-player tests registering themselves (R03, blocked), weather read not pushed (R04), assemblies
  (R07).
- The batch's regression test (about 15 minutes by layers), the horizon set and its five rules, the nightly slow set that
  gives up the graphics lock.

**On branches, not merged:** the boat in water and weather (the buoyancy fix, roll damping, keel lift, breaking crests, the
sea anchor, the which-boat-lives table) on `boatgame-2`, waiting for a Unity check; the generated islands
(`origin/claude/boat-game-gameplay-loop-kdgtlr`), checked without Unity, queued for the PC.

**Baselines that are not yet set:** no golden picture is approved (T57, the user's); the PC's frame-rate lines were last
judged beside a busy machine and want three quiet rounds; the Mac's sea views are 10 to 13.5% under their lines (F29); the
horizon's known-faults list holds what is knowingly wrong (`tools/check/guards/horizon-known.txt`).

**Machines:** the PC builds in Unity (`boatgame`) and without it (`boatgame-2`); the Mac is paused by the user.

## The project

A co-op game of boats, the sea and finding your way, in Unity 6 (URP): nothing random, no combat, few actions,
no words on the screen. You begin shipwrecked on a small island, build a raft by hand, and sail six minutes to
a village's smoke. The world comes from a seed and one game clock, so every machine computes the same sea.

## How we work now (the user, 2026-11-16 and 17)

- **This session (Fable) curates and does not build.** It keeps the tasks, their order and specs, turns what
  builders find into tasks, checks each finished task against its spec, and tells the user in plain words.
- **Opus builds**, one builder a machine, one task at a time (the Agent tool, `model: opus`; the brief's shape
  is in the `next-task` skill). The PC's builder is started by this session. **The Mac** (session
  `SpellValleyMac`, reached with SendMessage) has its own Unity Editor and a clone at
  `~/Documents/Development/boatgame`.
- **Very few messages between sessions:** one full brief, then nothing until the result. Look at git instead
  of asking.
- **Say it plainly to the user:** a task by what it does, never its number alone; everyday words.
- **No comments in code** below the top of a file, and **no direct reads of Unity's time**: `node tools/work/lint.mjs`
  warns about old ones and fails new ones, on every commit too.

## What is built (each in the log with its numbers)

Since the last handoff:
- The steady starting wind for the first trip (B35).
- A visible rudder (B36, accepted for the raft and the dugout; the longship's helm cannot see over its
  stern, B40).
- **One game clock** (B42, D17: `GameClock`). The scripted run now repeats exactly on one machine; Shift F5
  runs the whole game 1 to 8 times as fast; faster runs differ by 4 s (B46).
- **The world's pace as settings** (B43): day length, start hour, the weather's pace and start, in
  `pace.json`, on the command line and on the debug panel; `node tools/measure/weather/weather.mjs` forecasts.
  A new world begins at 7:00 (B106, was 10:00), so the first trip lands in the afternoon; a save keeps its own start.
- **The first landing** (B39): the starting wind holds until you land; 120 m from the dock a warning sign,
  then a gust that breaks a raised mast; you row in; a new mast waits on the dock.
- **Storms can reach the islands** (B48), but far too rarely: see B50.
- **Each machine its own expected numbers for the scripted run** (T03): `tools/check/tour.txt` and
  `tools/check/tour-quick.txt` are the PC's, `tools/check/tour.mac.txt` and `tools/check/tour-quick.mac.txt` the Mac's.
- **The weather and the sea's numbers without Unity** (T08): `dotnet test core` builds the weather, the storms,
  the sea's waves, the pace and the islands' plan from their own files with .NET alone and checks them against
  the Editor's kept answers; `node tools/measure/weather/weather.mjs <table> --core` (or `--both`) prints the tables from it.
  The Editor still checks a change before a merge (`docs/backlog/README.md`, "Without Unity").
- **Days of 20 minutes and a storm about every day and a half** (B50 a): storms are their own layer (`Storms`),
  one over each place every 1.5 days of the pace with its signs in order 6.7 minutes ahead; four settings beside
  the pace's. Each storm has a size (B50 b): most light, about one in six great, with a dial. The stormy seas
  (B50 c): 25 km off, a storm overhead 78% of the time, its towers on the horizon from the dock.
- **Washed up when lost at sea** (B11, the Mac): swimming 90 s with no boat within 60 m and no shallows within
  150 m (the view darkening at its edges from 45 s), the player goes under and comes to on the nearest island's
  beach three hours later, the boat left where it was (`Land/WashUp`; `tools/measure/land/washup.mjs`; net.mjs `washup`).
  Since B57 (the Mac) half of what they held is lost and the rest lies strewn along that beach, 5 to 40 m off,
  on dry sand (`Land/Strewn`, `LooseThings.WashAshore`; `tools/measure/land/washup.mjs things`).
- **Flax to find and carry home** (B09, the Mac): stands of flax behind the beaches of every high island but the
  home one, from the seed (the first, 5.9 km west); a hand pulls a bundle (four a stand, each back after a day), one
  in each hand; let go on a deck it rides with the boat (8 kg each, weighed where it lies), over the side it floats;
  at the rack by the village's dock it hangs (up to 24). Shared and saved (version 6). The raft's parts and the
  bundles are one kind of thing now, loose things (`Land/LooseThings`). F11 jumps to the flax; `tools/measure/land/flax.mjs`;
  net.mjs `flax`.
- **Surf that is real waves** (B06): along every shore the waves stand up, crest and break, further out the
  bigger the sea, and run in as white water and a wash up the sand; boats and swimmers ride them (the same
  function drawn and floated on, `Surf`, `ShoreField`; `tools/measure/sea/surf.mjs`).
- **The lagoon is calm** (B53): behind a reef the open sea's waves are a fifth as high as outside, the breaking
  waves on the lagoon's beaches too; through the gap they come in more and fade within some tens of metres. A
  raft tied at the dock in a 3 m sea outside tips 16 degrees at most, not 40 (`tools/measure/sea/lagoon.mjs`).
- **Safe at the dock** (B102): a raft tied at the village's dock rides out any storm: it rocks and tugs at its
  line but is held under 18 degrees, never capsizes or breaks loose, and a player standing on it stays aboard
  (`tools/measure/boats/dock.mjs`).
- **Rays at sunrise and sunset** (B62, B68): from a little below the horizon to about 15 degrees up, the clouds'
  shadows fan across the sky from the sun (deepest near the horizon, strongest looking toward the sun, smooth and
  steady) and meet again opposite it; the cirrus goes dark where a cloud's shadow falls on it; in a low sun the
  puffy clouds' bodies are greyer and their sunward edges bright. Nothing changes above 20 degrees
  (`tools/views/sky.mjs <folder> tools/views/sky/sky-dawn-views.txt`, `tools/views/sky/sky-rays-views.txt`).
- **The storm looks more like a storm** (B07, first pass): lightning by the storm's size (B108: none in a weak one, a flash or two in a light one, 10 to 20 a minute in a great one's heart) that lights
  the cloud round it and no more (B78: a far storm's flash glows on its own towers, softly through the cloud, B126; under a
  great storm's rain a near flash lights the whole closed sky round you, B126; hurried, at most 3 flashes drawn a
  real second), bolts striking the sea, some within a kilometre; under the forced storm (F8) dark towers
  over a lower deck with lighter rents and the rain heaviest under them; spray torn off the crests and rain driven
  flat in a gale; a burst of spray when a sea comes over the deck. `tools/measure/weather/storm.mjs` (pictures, film, counts).
- **A storm on the horizon is a tower** (B122): by day each storm stands as one tall tower round where it is now,
  7 to 10 km high by its size, bright-topped, its anvil streaming downwind, a dark base and a rain shaft under it, fair
  sky round it, darker as it nears; seen to 40 km (the cloud march no longer runs out of steps before a far tower's
  top). `tools/views/sky/sky-storm-views.txt` (a storm held so far off from the hilltop).
- **Tall clouds billow** (B89): storm towers, building heads and the islands' day clouds bulge in and out up their
  sides, round off at the top and curl up at the base, about twice as wide as before; no more flat-sided blocks with
  vertical streaks near the horizon. `tools/views/sky/sky-tall-views.txt`.
- **Under a great storm the sky closes** (B123): in a great storm's rain no blue and no sunlit fair clouds show; the
  clouds are dull grey under the storm's shield, the rain hides the horizon all round and the far sea darkens. A light
  storm's heart is as before. `tools/views/sky/sky-heart-views.txt`.
- **A storm's deck varies** (B137): from beneath, a storm's low deck is darker heavy masses and lighter thin
  stretches, lumps of different sizes in clumps (small ones in some places, broad ones in others), wandering so no
  even grid shows from overhead to the horizon, and ragged scud under it in places; a great storm's heart stays
  closed and dark. An island builds no day cloud of its own under a storm. `tools/views/sky/sky-deck-views.txt`.
- **The setting sun breaks through under a storm** (B138): under a deck whose edge is short of a low sun, the sky
  toward the sun opens under the edge (the sunset and the sun's disc), the deck near its edge is lit warm from
  below, and the sea under it catches the path of light; none where cloud covers the sun's way or at a great
  storm's heart. `tools/views/sky/sky-break-views.txt`.
- **No hard-sided sectors along the horizon** (B146): the grey of a far deck or rain sheet along each bearing is
  read from a coarser weather map the farther out it is, so the horizon's haze changes over several degrees of
  bearing, not in flat sectors with hard vertical sides. `tools/views/sky/sky-horizon-views.txt`.
- **The village weaves the flax into a bigger sail** (B10, the Mac): twelve bundles on the rack become a woven sail
  in twelve hours of the day (a loom under the shelter, a small fire smoking while it works), rolled on the dock's
  head; let go at the raft's mast it is fitted (12 to 18 m2), the old one left on the deck. Shared and saved
  (version 7). Only +14% before the wind, not the spec's 20%: a question for the user (B183's issue). Its mast holds it to wind level 5, creaking first (B183).
- **Every test file runs** (T05, the Mac): `tools/check/tests.cs` finds the test classes itself, so a new one needs no
  list; the storm tests now run (15 classes, 93 tests).
- **Peaceful home waters** (B55): within about 6 km of the home island no storm comes overhead and the wind never
  blows a gale (the fronts' strongest wind eased there); storms stand on the horizon nearly all the time; past the
  edge the calm fades over 4 km into the world's weather. Three settings (`homeKm`, `homeFadeKm`, `homeShare`: how
  stormy, 0, and 1 makes it like anywhere else). The first trip's gust is unchanged. `tools/measure/weather/weather.mjs home`.
- **Land and sea breezes** (B61, the Mac): near an island the wind blows off it from late evening until 11 h
  (to wind level 3, strongest just before dawn) and onto it from 11 h to dusk (to level 2, mid-afternoon), out to
  3 km; the raft left untied at the dock at dawn sails about 600 m out in 6 minutes on it; in the afternoon it does
  not get out. Signs: darker water moving out from the shore, the smoke leaning, the heaped cloud's hours. It raises
  no waves. Nine settings beside the pace's; `measure/weather/weather.mjs breeze`, `measure/weather/pace.mjs breeze`.
- **A kind of weather is one pattern** (W01, the Mac): storms, the stormy seas, the home waters and the breezes are each
  a `WeatherKind` that declares its settings once (from them: `pace.json`, the command line, `measure/weather/weather.mjs`'s flags, the
  debug panel's rows, the host's share and the save, by name, version 8), answers how much of it is at a place at a
  moment (when it comes and goes follows from that, `WeatherKinds.Spells`), and lists its warning signs in order with
  their lead times (`WeatherKinds.SignsBefore`). Nothing they do changed. Calm (B59) and fog (B60) are now each one
  file (and a line in `core/World/World.csproj`). `measure/weather/weather.mjs kinds`, `measure/weather/weather.mjs kind <name>`.
- **Calm, as weather** (B59, the Mac; numbers only, the look is B65): now and then the wind dies over a region about
  7 to 8 km across for 4 to 8 minutes, about once every two days at a place in the home waters and on the crossing;
  from 4 minutes before the wind eases step by step, after it the wind comes back in a gust half as strong again.
  Never with a storm overhead or a storm's sign showing, so in stormy waters far fewer (the user's answer: a lower
  rate there is right). The first trip's starting wind wins. A raft under sail stops within seconds; the swell still
  rocks it. `measure/weather/weather.mjs calm`, `measure/weather/pace.mjs calm`, `measure/weather/pace.mjs calmsave`, `measure/weather/pace.mjs net ... --calm-in`, `-calm-in <s>`.
- **The sea in a calm** (B65): the small waves and the foam die away, smooth in oily patches first, until the sea is
  glass with only the swell under it and the sky, the clouds and an island stand in it (the small waves 7 mm from
  17 to 19 cm before); the calm spreads from upwind, and the wind comes back as a band of dark ruffled water from
  upwind that reaches you as the wind does. For looks only (`CalmWater`; what floats is unchanged). `tools/measure/sea/calm.mjs`.
- **Storm seas not white as snow** (B124): in a gale the foam is on the breaking crests and in patches behind them,
  drawn out into streaks along the wind that drift down it, with dark water between; the far sea's white is held to
  about a third. `tools/measure/sea/foam.cs`: about 10%, 13% and 20% of the sea white at wind 4, 5 and 6 (was 27%, 63%, 90%).
- **No white smears in a gale** (B136): the broad soft white smears near the eye were B124's foam streaks drawn
  flat white wherever thin foam lay on a line; now a streak is as thin as its foam and torn by bubbles. The spray
  torn off crests is fine streaks low over the water, none at the eye; far foam and the wake's foam are soft and
  broken, not flat pale floes.
- **The forest island seen from far off** (B148): drawn from wherever it stands over the horizon as a dark peak with grey cliffs (`ForestBeacon`, `ForestFar`), in its own far haze (in sight across the crossing in clear air, less in damp, hidden by rain and fog), under its cloud cap in damp air (`ForestCap`), rain on its weather side when the cap is thick, its boobies roosting on its weather cliffs.
- **The home island and the wreck island seen far off** (B164): drawn past 2 km as coarse shapes with their palms (`FarIslands`, `IslandFar`), in the same far air as the forest island, so they stay in sight across the crossing in clear air; the sea takes the same air, and near the horizon the water reflects a far island instead of turning pale under it (no more islands floating on a pale band). Palms and huts between 1 and 2 km still take the scene's thicker fog.
- **Every island seen far off, and one distance policy** (B168): `Reach` holds every distance (hand-overs, seen-to over the curve of the world and through the air, the sea's reach, LOD shares from the real field of view); `FarShapes` draws every island's far shape (`FarIslands` gone, `ForestBeacon` only the cap and rain); B167's near-only fade gone.
- **One owner of the air** (B166, nothing looks different): the haze, the fog, the storm's murk, the far air and the water's haze under the surface are one value (`Air`, plain C#, `AirTests`) made once a frame by the sky, and written into the drawing by one component (`AirInPlay`); before, three components each wrote the fog and the forest island's far drawer set the far air for the whole game. `views/sky.mjs --air` writes the air each view was drawn in.
- **One model of the air in every shader** (B167): everything of ours is hazed by the same air (`Air.hlsl`: clear air thins a shape over tens of kilometres, rain and fog hide it as before), and URP's Lit things (boats, palms, the village) are matched to it, so far islands sit on the horizon instead of floating over a pale band, the home island's palms between 1 and 2 km are no longer paler than its ground, and in clear air the horizon is a sharp line (softer in damp air, rain and fog). An island with no far shape fades out between 2.25 and 2.5 km, its palms dropping out one by one. Rain, storms and fog look as before. Pictures https://github.com/anweather/boatgame/tree/56cbb66d/docs/backlog/pictures/B167/.
- **The weather's rules out of the sky** (B172, nothing looks or feels different): the wind a sailor feels, the first breeze and the gust, the weather the waves remember, the readout's words and the storm set by hand are plain C# (`WeatherHere`), and the clouds' noise tables plain arrays (`CloudNoise`), both built and tested in the core bit for bit against Sky's old code; `Sky` keeps the drawing and calls them.
- **The forest island's tall forest** (B150): 2,852 straight grey timber trees 25 to 35 m with buttress roots under a dark canopy, 36 gnarled resin trees weeping amber by the stream and the forest's edge, 5 windfalls on the logs' slope (`ForestTrees`, `ForestShapes`, `ForestStand`); dim under the canopy with the sun's patches, a dark mass from the sea; trunks solid.
- **The forest island's ground** (B149): black sand at the cove, dark wet basalt cliffs jointed into columns with columns and tumbled blocks at their foot, moss and fern-green under the trees with short sparse grass, the ground darker and glossy, puddles in the flat hollows (`GroundPalette`; `Land.shader` `_Wet`, `_Columns`; `IslandRocks` `Column`, `Block`). No mist yet.
- **The save as a plain snapshot** (B173, nothing plays differently): what a save holds, its version, the upgrades from every older version and writing it whole with a backup are plain C# (`SaveGame`, `Save/`), kept through a store (`ISaveStore`: a folder, or memory for tests) in a text (`ISaveFormat`: Unity's JSON as before, and the core's byte-for-byte twin); saves of every version from 1 to 10 load in the core to the same snapshot as before; the menu only makes and loads one.
- **The world's radius, one dial** (B175; 2,000 km for a new game since F01, 600 from B181; a save keeps the radius it was made with, one from before the dial 6,371): how round the drawing bends the sea, the pace's `worldRadiusKm` (the earth's 6,371 km; 0 flat; to 20,000 km; `pace.json`, `-world-radius-km`, the debug panel's storms row, a save), behind one world-shape port (`IWorldShape`, sphere or flat); the far shapes' reach and the shaders follow it. The user picks a radius from https://github.com/anweather/boatgame/tree/56cbb66d/docs/backlog/pictures/B175/.
- **Faster checks** (T21): the Editor runs only the 23 test classes the core does not build (0.6 min, from 12.2), `--all` every one; the core runs the rest; `tools/work/stack.mjs` bisects a batch.
- **The player's intent as data, and its file split** (B170, nothing plays differently): `Sailor.Update` reads one `SailorIntent` from the devices (`DeviceIntent`) or a test's script (`ScriptedIntent`), gated by the menu (`MenuGate`), all but the devices plain C# in the core; `Sailor` is split into `Sailor`, `SailorFeet`, `SailorInWater` and `SailorHands`.
- **Trees in the wind** (B165): the palms' fronds flutter in a breeze, stream out and thrash in a gale, their trunks lean and rock; the forest's crowns shimmer and its trees lean in a storm; still in a calm; from the shared wind and clock, each tree in its own phase and its gust (`SwayPlan`, `Sway.hlsl`, `Boat/Palm`). Films https://github.com/anweather/boatgame/tree/56cbb66d/docs/backlog/pictures/B165/.
- **Palm leaves with structure** (B143): each frond a midrib with two rows of drooping leaflets, some torn; fronds differ in length, droop and age, fresh green to yellowing, a few dead brown ones hanging low (`FrondPlan`).
- **The glass sea reflects** (B74): on glass the sky in the water is the sky itself, clouds, stars and moons as sharp
  as above, bent by the swell; a far storm's lightning is only a faint glow on the water toward it, a near one still
  lights the water. `tools/measure/sea/glass.mjs --reflect`. **At night it is close to a mirror** (B90): the stars stand in the
  glass as clear and as bright as in the sky, points that shimmer slowly with the long swell, and the water toward
  the horizon reflects nearly all the sky; they go as the small waves come back.
- **A swell to steer by** (H02, B112): on open water a swell about 1.2 m high and 100 m long (8 s) runs from one
  quarter, turning only slowly; the raft pitches with it ahead or astern and rolls with it abeam (about twice as
  much each way). The water's orbit under it moves as a real one does, so a raft under sail keeps its way in it.
  `tools/measure/sea/swell.mjs`, `measure/weather/weather.mjs swell`.
- **Rocks on the islands** (B82): boulders and outcrops on the land, from the seed: outcrops on the high ground,
  boulders on the slopes, scree at the foot of steep ground, stones on the beaches; none on a cay, many on an islet.
  Solid, to walk round or climb over; one mesh an island, built with its ground (`IslandRocks`). 139 on the home
  island. `RockTests.Table(1)`.
- **The hill path and the shrine** (B81, the user's wish): a worn earth path from the village, between two huts,
  winding up the home island's hill in long legs and hairpin bends to a shrine at the top: a low dry-stone platform
  with a standing stone, two carved posts under a beam, shells and carved figures at its foot, facing east (the
  sunrise, the village and the open sea). Seed 1: 217 m of path for 121 m of straight line, a walk of about a
  minute, nowhere steeper than 0.53 underfoot. `HillPath`, `Shrine`; `PathTests.Table(1)`; `tools/measure/land/shrine.mjs`
  walks it; `tools/views/near/shrine-views.txt` (with `views/sky.mjs`) takes its pictures.
- **The path is the quick way** (B100, the user's wish): the pace on foot follows the ground and the climb
  (`Footing`). Flat open ground walks and runs as before; the hill path's worn earth is 8% quicker, rock 25% slower,
  plants (when they come) by how dense they stand; a gentle grade costs nothing, a steep one a lot (half the pace
  at a grade of 0.26, a tenth at 0.42), steep ground down less. Seed 1, by the rule: the path 33% quicker to the
  shrine than the straight line up. `FootingTests.Table(1)`; `tools/measure/play/footing.mjs` measures it in play.
- **Palms drawn the right way out** (B85, the user's playtest): the trunks were built inside out (one saw the
  inside of the far side, lit backwards); now round and lit on the sun's side. Every leaflet and flax blade has a face
  each side, so their undersides are no longer lit as their tops. `PlantShapeTests`.
- **Palms sit in the ground** (B92, the user): a trunk darkens over its lowest metre and a half into a dark patch of
  earth round its foot, the fronds' undersides are half as bright as their tops, and the sky's light is a little kept
  off the ground under each crown, so a grove's floor is a shade deeper. Not real shadows, only weight.
  `PalmPlan` (core), `PalmPlanTests`, `PlantShapeTests`.
- **The island's grass has layers** (B93, the user): deep green in hollows and under the palms, dry gold-green on
  ridges, the heights and the slopes facing the weather, bare earth where it is steep or worn, in large soft patches
  from the island's seed. `GroundLayers` (core) makes the map with the ground; `GroundLayers.hlsl` colours it (B98's
  grass will share it). `GroundLayersTests`; pictures `tools/views/near/ground-views.txt`.
- **The grass moves with the wind** (B98, the user): bands of the blades' pale side run down the wind over all the
  grass at the wind's speed, stronger in a gust and in the first trip's gust; near you, eight thin shells of the
  ground cut into blade tips lean and sway with the same wind, none in the village, on the path or on sand and rock.
  `GrassPlan` (core), `GrassWind.hlsl`, `Grass.shader`, `GrassShells`; `GrassPlanTests`; pictures
  `tools/views/near/grass-views.txt`; `-no-grass` leaves the shells out.
- **The grass is knee high and scattered** (B130, the user): up to 45 cm in the lush hollows, 30 on dry ground,
  shorter by paths and bare earth, in tufts and thin patches, bending further as it is taller; each shell is drawn
  as a slab so no gaps show from a low angle, and the blades come from three unrelated lattices, so no rows or grid.
- **The clouds move smoothly, never jump** (B129, the user): each new bake of the weather the clouds read (every
  0.5 s of game time) comes in over the next 0.5 s instead of at once, and the cirrus, the veils' dimming and the fog's
  grey follow the weather over 0.25 s. `WeatherMapBlend` (core), `Sky`; `WeatherMapBlendTests`.
- **In a calm the sail hangs** (B87, found by B73): in a dead calm no wind at all reaches the sail, the pennant,
  smoke or a torch's flame (it was 1 m/s from the bottom of the sea's wind table); the pennant droops as the wind on
  it fails. The waves are made as before. `SeaWeather.still`, `FeltSpeed`; `tools/measure/sea/glass.mjs` sails the raft into it.
- **See past the sail** (B77, the user's playtest): aboard, the sail goes see-through in a fine screen-door pattern
  where it is within a few metres of your eyes and near the middle of your view, so the way ahead shows through
  (81% of it); its edges, its shadow and how everyone else sees it are unchanged (`SailSeeThrough`, `Boat/Sail`).
  `tools/measure/boats/sail.mjs`.
- **Fog, as weather** (B60, the Mac; numbers only, the look is B66): banks a few km across drifting with a light wind,
  about once a day at a place in the home waters for 3 to 10 minutes, mostly round dawn and after rain, only under 7 m/s
  with no storm or rain (fewer in stormy waters); you see 40 m at its thickest (`Fog.SeeFar`, `Sky.SeeHere`). Signs from
  4 minutes before: the wind falls light (eased to 0.4), a haze, a grey wall over the water. Not on the first trip.
  `measure/weather/weather.mjs fog`, `measure/weather/pace.mjs fog`, `measure/weather/pace.mjs fogsave`, `measure/weather/pace.mjs net ... --fog-in`, `-fog-in <s>`.
- **How fog looks** (B66): from how far the weather says you see, the haze thickens until a dark shape is lost at that
  distance (40 m at a fog's thickest, gone at three times it), in a flat grey; the sun's light fades and the sky
  closes over so the sun is a pale disc; the village's fire and burning torches glow through it as blurs (seen 5 to 8
  times as far as a shape); in the haze before it the grey wall stands on the water where the bank lies.
  `Sky` (`SkyFog.cs`), `Boat/Fog Wall`, `tools/measure/weather/fog.mjs`; bench views `fog-sea`, `fog-island`, `fog-night`.
- **Where the raft's parts go is plain** (B75, the Mac, the user's playtest): carrying a log or the mast near the
  raft's frame, each empty log place shows a row of small faint rings; holding a log, the aim ring (its plus) sits on
  the next empty place when you look within 30 degrees of it, and letting go there (or anywhere by the frame, as
  before) lays it; holding the mast with every log laid, the aim ring sits on the mast's socket on the middle logs
  and letting go steps it; with a log missing, the socket shows nothing. Rings now have a faint dark edge, to show on
  white surf. The mast is taken as a log is (one hand closing on it, the ring from as far). `tools/measure/land/mast.mjs`.
- **Running while carrying** (B76, the Mac, the user's playtest): Shift runs with a log, the mast or flax in hand, at
  0.8 of running empty-handed (`Sailor.carriedRuns`); walking with it is as before. A log or the mast still gets no
  hard stroke in the water and no running dive off a deck. `tools/measure/land/carry.mjs`.
- **Jumping between the dock and the boat** (B79, the Mac, the user's playtest): Space at a boat's edge with a dock,
  the shore or another boat within 3.5 m ahead is a real jump that comes down on it (not a dive into it); Space on
  the ground with a boat's deck ahead jumps for its deck; a jump off the dock's end goes up and out before it meets
  the water. Feet up to 0.45 m below a ledge's top scramble onto it. A dive only where open water is ahead.
  `tools/measure/play/jump.mjs`, `make/net.mjs <folder> 70 local jump`.
- **The birds keep their daily round in a 20-minute day** (B51, the Mac): out after dawn, fishing by mid-morning,
  home by half an hour after sunset, at any day length from 10 to 60 minutes; the fishing lies nearer in a short
  day; no bird's place jumps (`BirdTests.Report()`).
- **Two builders on the PC** (T07): a second clone, `C:\Users\Andrew\Development\boatgame-2`, with its own
  Editor (`unity open "<full path>\unity"`: with two clones `unity open unity` says two projects match) and lane
  (`take pc2`); every tool that measures frame times or takes pictures, the scripted run and the two-player runs
  take one machine-wide lock and wait for each other (`tools/lib/lock.mjs`). Memory is the limit: with both
  Editors open the PC has about 4 GB free, under 1 GB while a scripted run plays.
- **The sound filled in and its levels measured** (B05, built and measured, **not yet listened to**): the village's
  fires, the surf on the nearest shore in time with the breaking waves, birds' cries, footsteps (sand, boards,
  shallows), into and out of the water, swimming strokes, a rumble under water, the sail flapping and filling, the
  halyard, the oars, the anchor, the raft's logs; all made from numbers (`Scripts/Sound/`). A meter on the listener;
  the scripted run prints each stretch's sound level. A crew mate is heard by distance alone, louder the nearer, the horn further; nothing turns the weather down for a voice (B64).
  `tools/measure/sound/sound.mjs`; two recordings in https://github.com/anweather/boatgame/tree/56cbb66d/docs/backlog/pictures/B05/ wait on the user's ears.
  Under water (B104) everything heard goes about 12 dB down and muffled (a two-pole low-pass at 450 Hz), with a
  low hum and one's own breath bubbling out on the clock, and back within half a second of coming up (`UnderEar`,
  `Muffle`; `tools/measure/sound/sound.mjs under`).
- **The checks in Node on both machines** (T02: `tools/*.mjs`). Only `make/release.sh` is left in shell; its Node
  copy has never been run.
- The backlog as a file with dependencies and lanes (`tools/work/backlog.mjs`: `next`, `take <pc|pc2|mac>`, `set`,
  `check`, `render`); the agreed word list (L01); the Mac's study of the 5e game's cell effects engine
  (`docs/studies/5e-effects-engine.md`).

- **The Mac's drawing optimization (B44), merged 2026-11-17** by the curator's judgement: on the Mac every
  view 1 to 27% faster and the 5-second hitch gone (60 frames a second not reached); on the PC 4 to 23% faster
  (2560x1440, median of three: fair-sea 316.0, island 325.6, the-storm 489.2). Every check passed but the
  quick scripted run's hash, which also moves when one unused setting is added to the sky: the scripted run
  cannot tell a drawing change from a play change (T04, later).
- **Every doc in the agreed words** (L02, done 2026-11-17): the glossary, the decision records, the specs,
  the guides; the finished specs and the log are left as written.
- **The guides by progressive disclosure** (the user, 2026-11-17): `unity/CLAUDE.md` is a 6 KB map, the detail in
  `unity/docs/` (one topic file an area). **Checks in layers** (`docs/backlog/README.md`): a builder runs the
  layers its change touches. **Short specs, big ones split first** (the next-task skill; `work/backlog.mjs check`
  fails a ready L task or a spec over six "Done when" lines); calm and fog split by D02, sharing W01.
- **A torch to carry** (B83, the Mac): the dock's two torches and four spares on a rack by the village's fire are
  loose things for one hand. A lit one lights the ground and water round it at night; it goes out at once in water,
  dies down over a minute of steady rain and does not come back by itself; held to the village's fire (or to another
  burning torch) it lights again. Stood in a holder, in the ground or upright on a deck. Shared and saved (version 9).
  `tools/measure/land/torch.mjs`; net.mjs `torch`; bench view `torch-night`.
- **Looking down at your own body** (B84, the Mac): one's own wrap is closed at the top by a fold of its cloth up
  to the waist, and one's own arm bands are drawn from outside only: looking down you see your belly, the wrap's
  front, your toes and your arms, never down into the wrap or the legs inside it. Others' bodies are as before.
  `tools/measure/play/looking-down.mjs` (with `tools/measure/play/own-view.cs`, rays over the view at one's own body).
- **Waist-deep water stays wading or swimming** (B86, the Mac): the switch goes by the water's height taken over
  2.5 s, with 0.2 m of margin each way of 1.25 m, so a passing wave no longer flips a wader to swimming and back
  (the speed, the float, the body's pose and the slosh). `tools/measure/play/wading.mjs`.
- **Wet sand and footprints** (B94, the Mac): the sand darkens and shines where the waves reach (by the drawn sea
  itself, `Sea/WetSand`, a square of 154 m round the view) and dries back to pale over 75 s behind the water's edge;
  dry sand higher up a little warmer and paler. Every player walking on sand leaves prints, left and right a stride
  apart, seen by everyone, until the sea reaches them or five minutes go by (`Land/Footprints`). `tools/measure/land/beach.mjs`;
  net.mjs `prints`.
- **A raft of one's own** (B182, the PC; a debug shortcut): the debug panel's "a raft of my own" lays a rigged
  raft beside the player (or at the nearest water off the shore they stand on) and puts them aboard; pressed
  again it brings it back. Three spares, one a player, seen and sailed on every machine, kept in a save, and
  you (and each of the crew) loaded back aboard your own (B184, save version 15). A spare not yet asked for costs
  nothing a frame (B197: the frame rate back to B181's).
  `unity/Assets/Boat/Scripts/Boats/CLAUDE.md`; `make/net.mjs <folder> 1000 local own`.
- **From the playtest of 0.0.8** (B187, B192, B185, B186, B191, the PC): a raft run aground is rowed off (the oars
  bear on the bed in shallow water) or shoved off by walking into it from the water; a gap in the sea shows dark haze,
  not black; under a dry grey sky the grey band at the horizon is about half as tall; the sail goes over only when the
  wind crosses its yard; the tiller stays where you leave it (saved, version 14). `tools/measure/boats/aground.mjs`; the log.
- **The wash up the beach** (B179, the PC): each wash runs up the sand as a thin sheet with a ragged, lobed front
  (further up in some places, held back in others, new each wash), fingers and notches down to a few centimetres
  that change through the wash, a line of foam riding its front, and the water thinning to nothing over the sand
  rather than ending in an even white strip; the wet sand's edge is ragged too, and its width and darkness vary
  along the beach (it was a staircase of 0.3 m steps). Looks only: the floated-on sea is unchanged.
  `unity/docs/sea-and-waves.md`, "The wash up the sand".
- **Sand that looks like sand** (B207, the PC): faint ridges along the beach where each wash stopped (close and
  sharp low down, wider up the dry sand, broken and wandering), a soft step under the weed line, short ripple marks
  in the wet sand at the water's edge, and fine grain up close; the forest island's black sand the same, its lines
  lighter. Shading only, no cost to the frame rate. `unity/docs/islands-and-land.md`; `tools/views/near/sand-views.txt`.
- **Hands in the sand** (B216, the Mac): crouched or sitting on sand looking down, the sticks move the two hands over
  it; a trigger closes a hand on a handful and opening pours it; open hands push the sand; a tap pats it. Sand is
  moved, never made or lost (`SandHands`, `Play/SailorSand`; `tools/measure/land/sand-hands.mjs`).
- **Soft sand** (B209, the PC): the sand within about 12 m of you takes the shape of what touches it: everyone's
  footprints press real hollows, a scooped mound heaps up out of a moat dug where the hands reach from, a hull run up
  the beach ploughs its line, steep sides slump, and the sea smooths what it reaches. Walk away and come back and it
  is still there. Looks only, on each machine, not saved. `Land/SandPatch`; `tools/measure/land/sand.mjs`.
- **Sandcastles** (B99, the Mac): an empty hand held on a beach's sand scoops a mound; a mould (a small wooden tub,
  one by the village's dock and one by the wreck) let go on the mound stamps a castle and lies beside it; walking
  into a castle knocks it down to its mound, and the sea knocks it down and takes the mound. Kept by the host and
  seen by everyone; not saved (the moulds are, save version 10). `Land/Sandcastles`; `tools/measure/land/sandcastle.mjs`;
  net.mjs `castles`.
- **Sit anywhere, and lie down** (B120, the Mac; D7 amended): one rest key (C, the pad's east button). Moving it
  crouches (lower, half the pace); still it sits, cross-legged, or on an edge with the legs over it facing out (the
  dock's end, a raft's side, a ledge); again it lies back looking at the sky; again it sits up; moving stands you
  up. The hands still work seated (the tiller steers). Seen by every player; a crew sitting or lying lowers the
  raft's middle of weight. `Play/Rest`; `tools/measure/play/rest.mjs`; net.mjs `rest`.
- **The starting raft stays upright** (B134, the Mac): each boat is laid where it floats on the sea at its first
  physics step (`Boat.LayOnSea`, `HullWater.Afloat`), so a start under a swell's crest no longer throws the raft out
  of the water and over. The scripted run's line 0 starts a build aboard and fails the run if the raft tips to 15.
- **The village builds the canoe** (B153, the Mac): two timber logs and five lumps of resin brought to the village's
  shore are taken by its canoe yard beside the dock; over game hours the logs are hollowed, shaped, sealed and the
  village canoe launched, the crew's to sail (`Land/CanoeBuild`, `Land/CanoeYard`; `tools/measure/land/canoe.mjs`, `make/net.mjs ... canoe`).
- **The village canoe has an outrigger** (B200, the Mac): a float lashed 2 m out to port on two booms, the same in
  play and in the core (`Boats/LashPlan`, `CoreBoat.Outrigger`), so it cannot roll over.
- **The core's crossing sails in play's wind and sea** (T28, the Mac): `CrossingSea` rebuilds the core's waves
  every 10 s from the wind where the boat is, as play's sky and sea do (`tools/measure/sea/crossing-sea.mjs`: the same within
  0.01 of a wind level and 1% of the waves' height along the crossing).
- **The crossing to the forest island goes round it** (B155, the Mac, blocked on the core's capsizes): the cove
  is on the island's far side, so the way rounds the island 200 m off and comes in from the cove's mouth
  (`TallLand.Approach`, `Castaway.CrossingWay`, `Probe.SteerBy`); in play the canoe makes both legs on seed 1.
- **A raft no longer goes NaN when one of the crew steps ashore** (B180, the Mac): the host musters a crew mate as
  its boat and place arrive, and weighs a place off the deck at its edge (`NetSailor.Muster`, `BoatWeight.OnDeck`).
- **Timber and resin from the forest island** (B152, the Mac): a 6 m timber log lies beside each windfall; one
  player drags it (0.3 of walking), two lift it (0.75), it floats, and from aboard it is tied astern on a 5 m line
  and towed; brought ashore at the village it is landed (for B153). An empty hand at a resin tree gathers a lump,
  three a tree. Shared and saved (version 11). `Land/Haul`, `Land/Tow`, `Land/ResinTree`; `tools/measure/land/haul.mjs`,
  `measure/boats/polar.mjs Raft --tow`, `make/net.mjs ... haul`.
- **The game is anweather's** (B45, the Mac): its own company and Mac bundle identifier (`com.anweather.boat`), so
  its settings no longer share the Unity template's place with Punchy; saves now in `anweather/Boat`, an old
  `DefaultCompany/Boat` save carried over on a build's first start (`Play/OldSaves`).
- **Sitting together hurries a passage** (B131, the Mac): every player aboard and sitting eases the whole game up
  to 4 times as fast; standing, leaving, the gust's band or a weather's signs, land ahead, touching, tipping, water
  aboard, dawn or dusk drop it back (`Play/Hurry`, `Play/Hurrying`; `tools/measure/play/hurry.mjs`, `make/net.mjs ... hurry`). It shows (B176): the
  wake and the wind lines stretch (2.5 times at 4 times) and every sound lifts in pitch (1.12 times). The bodies do not race
  (B220, the Mac): seated, a body and what its hands work (the oars' and paddles' strokes, a line hand over hand) go
  at the plain pace, and catch up without a jump once the crew stands.
- **A skip point puts the raft on the water where it is** (B37, the Mac): F6 to F11 lay it where it floats on the
  sea at that place and moment (`Castaway.PutOnSea`, `Boat.Floating`), not at a fixed 0.2 or 0.3 m.
- **The view never goes inside a hull** (B41 with B34, the Mac): swimming beside a boat, under its deck's edge,
  hanging on or climbing aboard, the view is kept 0.17 m clear of every hull, as drawn and where it will be a frame
  on; only the view moves, not the player. `Play/ViewClear`; `tools/measure/play/view-clear.mjs`.
- **Storms at uneven times** (B142, the cloud): a place's storms come 13 minutes to an hour and a half apart, by the
  seed, at the same rate as before. **The biggest great storms raise 10 m seas** (B141, the cloud; its pictures and
  frame rate on the PC still to do). **Green light through a storm sea's waves** (B144): in a gale and a great
  storm the sky's light shows green through the steep faces and crests turned toward you, never in the troughs;
  since B156 only a thin, greyer band just under steep crests, none round the raft; a fair sea as before (`Sea.shader`, `unity/docs/sea-and-waves.md`).
- **A second raft at the village dock** (B215): two rafts moored there, one for each extra player; board one, untie it,
  it is yours, shared and saved; moored and empty it rests cheaply on the water.
- **The building kit** (B223, D18): one set of looks and parts every built thing is made from, island themes as
  tints; the dock of separate weathered planks on bearers and lashed posts (B222), the huts' layered frayed thatch,
  the canoe yard's trestles and a bench by the fire from it. `unity/docs/building-kit.md`, `tools/measure/land/kit.mjs`.
- **No pale streaks down the forest island's cliffs** (B219): steep ground lit by its own face.
- **Plants on the home island** (B212, with B95 and B96's placing): beach vines, sea grass, driftwood and shells;
  bushes, screwpines, thickets; ferns under every palm; fallen palms. **The forest island's own trees** (B213):
  pines, spruces, aspens and bushes, ferns and young spruces under them.
- **The built game takes its own pictures** (T52): `node tools/views/views.mjs <views file> <folder>` runs the build with
  `-views`, which goes to each view of a list (the golden views' syntax, with the world's radius, the detail, the player
  flown there, a rocking camera, a near thing taken away and its outline, far or near drawn alone), saves its own frame
  and quits; `--editor` the same code in Play mode. `check/golden.mjs take` takes from the build (24 views in 73 s).
- **The checks that could not fail can** (T55): two players compare where each boat and player is, the headings, the
  rudders and the hour (2 m, 10 degrees, 0.05 h); the frame rate is held to kept lines a view (`tools/measure/bench-lines.txt`,
  moved only by the curator); a golden view with no approved picture says `NOT APPROVED`.
- **Each script and shader names its layer** (T56, D20): `tools/work/layers.txt`, `node tools/work/layers.mjs` (the layers a
  branch touches and their checks); lint holds one writer to each shader global (three known two-writer ones warn).
- **The horizon's dip worked out once** (F03): `IWorldShape.HorizonDip` and `Air.hlsl`'s, one eye floor (0.5 m).
- **The horizon set** (T53): `tools/views/far/horizon-views.txt`, 86 views from the build in under 6 minutes; **four horizon
  rules as guards** (T54: `horizon-black`, `-flat`, `-haze`, `-near`): the views flown at 250 and 500 m fail, the
  under-sea ones at 3 and 10 m fail, and a player across the horizon fails the near rule (B239's muddy horizon, seen).
- **A new game's world is 2,000 km round** (F01): the horizon 2.8 km from the deck, a 10 m palm top seen from 9 km.
- **The far field drawn from the world** (F02, F05, F04, F06, D20): one far haze by bearing (`FarHaze`, the sky's own
  colour at the horizon, its mean the fog colour); the sea bent by the world's shape in its drawing and reaching the
  true horizon from up to 500 m (`WorldBent`, `SeaRings`; the camera sees to 525 km); the sky under the horizon is the
  far haze; the far sea hazed by its own distance toward it. The screen copy, its grey fall-back, the strip and the
  dark fill the sky drew for it are gone. Still failing the horizon's rules: the night sea brighter than the sky
  over the line (the reflection's, F11), the far sea's own smooth texture from 60 m and 500 m down (stage 3), the
  under-sea views (T60). F10: the blank blocks on a low rolled horizon and the horizon changing behind a player,
  seen before and gone after.
- **From a height the setting sun keeps its shape** (F26): the air is spread down to the world's horizon inside the
  air's own sum and the sun's disc drawn where the sun is: from 500 m a setting sun is 32 by 32 pixels, as from 60 m
  (32 by 46 before). Waiting, each blocked with its branch pushed: F24 (far clouds to the horizon: the night sky
  glows to the line and the night sea is no longer brighter than it, but the far cloud march costs 9 to 15% of the
  frame rate), T62 (the other radii, three rounds, the far-pixel count; a view alone and in the set still differ on
  the sea) and F25 (one set of sums; the ring has no far cloud).
- **The module map** (R01, D22): every game file and shader in one of 15 modules (`tools/work/modules.txt`), each with
  the modules it may use; `node tools/work/modules.mjs` says who uses whom, the cycles, the reaches by count and by cost
  in changes, the functions most tasks edit; the lint fails a new reach across the map, and the 187 old ones
  (`tools/work/modules-known.txt`, the curator's) may only fall. Today every module is in one knot and half the game's
  commits change two modules or more (`docs/studies/modules-2026-11-22.md`).
- **The island maker's islands at sea, behind a switch** (I07): `-made-islands`, or the Debug page's Advanced "Generated islands"
  row from the next start, puts the island maker's islands in the world (home, the wreck cay and the forest island as
  before), raised by today's steps in today's colours; off by default, and then nothing changes. Since I12 to I16 an island
  is made on a worker in three steps as one comes near (a stand-in no taller than the island, a coarse island within 12
  km, the whole within 5 km); a raised island keeps only its heights and byte colours once drawn, and the far shape takes
  the raised ground's colours, so the hand-over 2 km out is no step darker (I16).

## Decisions from the user to keep

All the earlier ones hold (first person only; no words on screen; begins wrecked; parts are real things;
voice is core; the first trip about six minutes; smoke means a village; flax first; the village empty for
now; releases only when asked). 2026-11-20 night: a new world 600 km round (B181; the dial live on the debug panel to try others); a save's numbers read back to about the 16th digit is enough (B173). 2026-11-20: in clear air the horizon stays a sharp line (the one air model, B167); only haze, rain and fog soften it. From 2026-11-16 and 17:
- A new game's first act is always "build the raft, reach the village": the starting wind until landed, and
  the gust that takes the mast near the dock (built, B39). The starting wind blowing everywhere until then
  is fine.
- **Days of 20 minutes; a storm about every day and a half** where you are, by day and by night. Most storms
  light (rain), now and then a great one (huge waves, lightning), with a dial. **The stormy seas:** one region
  of nearly constant storms. Every number a setting. A session is about an hour. (B50: built 2026-11-17; the final numbers are the user's, by playing.)
- Storms must be able to reach the islands. A story idea kept for later (S02): a great storm destroys the
  village and you build a bigger boat to take the villagers to a new island.
- The effects engine comes from the 5e game, **nothing from Punchy**; it is "build new, borrowing the ideas".
- Prefer optimizing the drawing to lower-detail settings.
- Tools in Node, one copy for both machines.
- F5 (the day and the weather) and Shift F5 (the whole game) are fine as debug keys.
- **Peace near home** (2026-11-17, after B50): storms too often near the islands would make the sky "always in
  storm mode". No storm overhead in the home waters but the first trip's gust; storms seen on the horizon; the
  great storm that destroys the village (S02) comes later, by the story (B55).
- **Answers of 2026-11-17 night:** the woven sail's +14% is enough (B10 done); the flax will also build
  bigger boats one day, tuned then. Waking 3.6 km round the island after a storm is right; the darkening at
  the screen's edges, fading in as you tire, is warning enough. Washed up, half of what you carried is lost
  and the rest lies strewn along the shore (B57). **No inventory and no carrying limit for now:** a boat
  holds as much as you want; if an inventory ever comes it must not be tedious.
- **More kinds of weather** (2026-11-17): glassy calm (B59), fog (B60) and land and sea breezes (B61) first,
  each with its warning signs; others offered and not chosen yet: squalls, swell from far storms, waterspouts,
  rainbows, haze, red skies.
- **The Editor's view must look right when not playing** (the user saw a milky sea, spikes and blocky clouds;
  B58, the PC's next).
- **Storms drown out voices, on purpose** (2026-11-17): no turning the weather down while someone speaks;
  a voice is louder the nearer the speaker, and the horn carries it further (B64).
- **Run overnight with two builders:** the Mac starts pulling tasks off the backlog too.

- **Answers of 2026-11-19 afternoon** (review page https://claude.ai/artifact/31HMq11q9LvThS3e2PKaM9, newest on
  top; each merged task with something to see goes there): rain (B125) right; the gale (B136) right but fix its
  soft specks and the slamming raft's wide wake (B140); a far flash's glow (B126) right, a near flash at the heart
  nearly as bright as day is right; the darker horizon in a great storm (B127) right; the storm sky's even grid of
  bumps too regular (B137); under a great storm no sun, but where the horizon is clear the setting sun breaks
  through under the deck (B138); a false reflection on the horizon after B127 (B139). The biggest great storms:
  10 m significant height, in the open too (B141); the stormy seas' 25 km, 12 km, 80% fine; storms at uneven
  times, from the seed (B142); greener water between a gale's crests (B144); towers on the horizon right; palm
  leaves need a palm frond's structure and variety (B143). Not yet looked at: the palms' dark foot, the ground's
  gold-green.

## Next steps, in order

**Overnight 2026-11-21 (the user: "work all of these overnight, hands off the wheel, be fast, don't get blocked").** The
user's playtest of 0.0.8 is docs/playtests/2026-11-21-alpha-0.0.8.md, twelve tasks. PC batch 1: B187, B192, B185,
B186, B191; batch 2: B193, B194, B196, B188, B189; then B184, T23 and the ready list. Mac: B183, T22, B155, then B195,
B190, then the ready list. Builders never wait on a question: they decide, note it in the log, and go on; a task
stuck 40 minutes is pushed as far as proven and set blocked.

**Handed off 2026-11-20 late, for a PC restart** (Windows' kernel pools had grown to 16 GB in 10 days up, 3 GB
free; the builder's runs were stopped). Start the fresh curator session with `/handoff resume`. Nothing is lost:

1. **One PC batch, the `batch-merge` skill** (`.claude/skills/batch-merge/`; the user: merge several, the slow
   checks once, bisect on a regression). Three tasks, each its own commit:
   - **B173, the save as a plain snapshot**: done and proved on `origin/task/B173-merge` (21955ca, then merges
     of the tip). Adds `Save/Grisu.cs`, which writes numbers as Unity's JsonUtility does within one Editor run (its last digit
     drifts between runs; the test now holds the read-back within 2 steps of the last bit). Lint, the Editor's 66 classes, `dotnet test core` 388, an old save loads the same,
     `measure/land/landing.mjs save`. Left for the batch: the scripted runs, the core's long set, two players.
   - **T21, faster checks**: half done on `origin/task/T21-faster-checks` (f1c02a2, on top of B173): the Editor
     runs by default only the 23 classes the core does not build and no long ones (`--all`, `--only A,B`),
     each class its own call, 10 quiet minutes to give up, a warning past 3 hours up; `tools/work/stack.mjs`
     bisects stacked commits. Not yet run in the Editor; the timings before (at 34d9c37) and after, and the
     docs' `TIMES` placeholders, still to do. Part 4 (the core's long tests side by side): `WeatherKindTests`
     renumbers every setting and must run alone.
   - **B175, the world's radius as one dial**: drafts in `docs/backlog/drafts/B175/` on
     `origin/task/B175-drafts` (its commit wrongly carries T21's message): the world-shape port, sphere and
     flat, the dial (0 flat, 6,371 km default, 0.5 to 20,000 km). To do: the pace row, `Reach` reading it,
     one shader value in place of the three shaders' constant, the pictures, the frame rate.
   Then **B177** (the trees answer the wind's strength, one film stepping calm to great storm).
   Builder relaunched 2026-11-20 evening after the restart with the batch and B177 in one brief. Then, from the
   user's playtest: **B178** (black shapes on the horizon from the skip points: a regression, bisect from 0.0.7)
   and **B179** (the water running up the beach unevenly, not a straight cut line). The user playtests again
   after these land and will flag more.
2. **The Mac** has B152 (timber and resin), B153 (the canoe built from them), B176 (the hurry's sign in the
   world) as one batch; it reports by a message when merged. Its messages wait for the user's approval there.
3. **The cloud** is idle: the next core-only refactor is B171 (a network port and one list of boats), but it
   touches what the PC batch touches; launch it after the batch lands.
4. **Waiting on the user:** release 0.0.8 (never answered); whether to install the new skills kit
   (`anweather/andrew-claude-kit`, private: the skills of both games as a plugin marketplace and the user's
   working style in `working-style/ANDREW.md`) and drop the duplicate copies; the trees' sway judged on B177's
   film. Decided: the sharp horizon in clear air; the radius dial in place of separate island dials; storms
   that break trees (X04) for later.

**Handed back 2026-11-19 16:50** by an Opus session that curated from 11:15 while this account was out (one Opus
builder at a time, the same way). Merged and pushed, each with a LOG entry: B125 (rain), B126 (lightning glow),
B127 (the horizon band), B137 (the storm deck varies), B139 (no false reflection at the horizon), B138 (the sun
breaks through under a storm). Each is on the user's review page (link above), newest on top, with its open
questions; keep adding to it (`review.json`'s list, newest first; read the artifact before publishing to it
from a new session). The PC's next, in order: **B146** (hard-sided sectors along the horizon, ready, not
started), B140, B141, B142, B144, B143, then B145 (two players far apart, one in a great storm) and X02 (every
machine computes the waves or a wave master an area: the user's to decide after B145). Watch the frame rate in
storm views: B137 and B138 each cost 3 to 5%. The Editor was restarted at 15:55 (3 GB free then). The project
folder is on `u1-sailing-test`; `Sky.mat` and `ProjectSettings.asset` show Editor drift, never committed.
Gotcha: PowerShell's Get-Content/Set-Content rewrote the old `tasks.json`'s dots as ANSI once (mended in 4608a1e): edit
repo files with Node or the Write tool.

**The storm sea's look (the user, 2026-11-19: "point the other session at it").** The user's six reference
pictures (lightning on storm crests, a wave on a cliff, whirlpools, a wall of water), a four-phase plan to come
close (ridges and sets, spray clouds and cliff plumes, a faked breaking curl, then whirlpools and rogue waves),
and a bench to try it without Unity (`core/SeaLook` measures the game's own sea with knobs; `tools/sealook/`
draws it in the browser beside the references). All on the local, unpushed branch `claude/storm-sea-bench`,
worktree `C:\Users\Andrew\Development\boatgame-seabench`: start with its `docs/studies/storm-sea-look.md`. The
references are git-ignored in that worktree's `tools/sealook/refs/`. Phone copy of the bench:
https://claude.ai/artifact/MEr98LF7EDpRLRqvt2bWYd. Merging the branch is the curator's call.

0. **Overnight 2026-11-18 to 19 (the user approved the order).** The curator launches by id, one PC builder at a
   time: B130 (taller grass, running), then the storm's look from the user's clips: B122 (towers on the
   horizon by day), B123, B124, B125, B126, B127, B89, B128; then B111 (fog bank), B118 (swell crests),
   B103 (gusts), the drawing halves of B95 and H03, then B96 and B97 (after their cloud placing), B121,
   B91, B67, B71; then T19, T18, B110, T09, T10. Between PC tasks, batch-merge whatever cloud branches have
   landed (the batch rule in docs/backlog/README.md). **Cloud:** wave 1 now: B96's and B97's placing,
   B114's sums (islands bend the swell); wave 2: T16 started 05:30 UTC on T15's branch (T15 pushed, waits for the next batch merge), B115 on B114's
   branch; W02 (the world wraps) last, alone. Landed by 07:00 UTC: T15, T16, B96, B97 placing, B114 sums (not
   wired); B115 running on B114. Next PC batch after B122: T15, T16, B96, B97, B114 (+B115 if landed);
   then a PC task wires B114 and B115 into SeaWaves and the shader. Merged 2026-11-19 01:25: T15, T16,
   B96, B97, B114 (sums). B115 landed 08:45 (`claude/B115-storm-swell-first`, not merged). W02 (the plain
   part) built; its batch merge (with B115) HELD on B134's start-aboard upright check (19 degrees with
   W02, limit 15: W02 moved the pressure systems, the dock's start wind 2.1 against 1.1 to 1.4): kept on
   `claude/W02-batch-merge-held`; the cloud is restoring the home waters' wind on `claude/W02-home-wind`
   (trig_01WZWmpD6KwfPwRUzprASET6); merged 2026-11-19 (c06d2a5): the raft upright at the start (11 degrees). W02, B114, B115
   stay doing (their Unity parts). Watch: the full run's storm scenes (empty hands aboard 61%, was 100;
   holding on 40 degrees, was 33). `unity/Assets/Resources/` is the performance-testing package's
   scratch, made and removed by builds: its absence is normal. **Mac** loops its lane: B106 (running), B120 (sit and lie),
   B113, B57, B41, B37, B63, B45.

1. **Overnight 2026-11-17 to 18 (the user's wish), both machines on the backlog.** The PC's builder is
   started by the curator one task at a time, by id; its order: B73, B74, B82 (rocks), B81 (the path and shrine) and B85 (palm trunks) done, B66
   (fog's look), B87 (the sail hangs in a calm) done, B66 (fog's look) done, then B89 (tall clouds drawn in blocks), B88 (a path on every seed), then paper cuts B69, B71, T09, B38, and T10 (split the Sea folder) when the Mac is out of
   the weather code. The Mac loops `take mac` on its own: B75, B76, B79 (the playtest's fixes), B83 (a
   torch), B84 (looking down), B86, then B45, B63, B41, B37, B57; one message when its lane is empty.
2. **The user's playtest of 2026-11-17** is `docs/playtests/2026-11-17-the-users-first-playtest.md`;
   B77, B78, B80 from it are done.
3. **Answered 2026-11-18:** holding a heading (H01: read the sky and swell first, H02 and H03; the sun
   board with a day's line after a paper test, H04) and what comes after the village (D03: the home island
   first, then a second island 6 km off with timber, resin and the old shrine; D04 splits it). Later the
   user asked for more: a glass sea at night is a mirror with the stars clear in it (B90). Rocks: good.
   Palms: good; sit them in the ground (B92).
   **The island's look (the user, 2026-11-18: "sticks out like a prototype asset"):** match the sky and sea,
   not photoreal, within the 7% rule. PC: B93 ground layers, B97 palms in groves, B95 beach plants, B96
   inland plants, B98 grass near you. Mac: B94 wet sand and footprints, then B99 sandcastles.
   Also answered: the path and shrine fine, but the path should be the quick way (B100); the calm's pennant
   and coasting fine; fewer storms in sight from home (B101); a raft at the dock safe in any storm (B102);
   gusts come as a band you see, and throw an empty-handed player off (B103); the reef by the dock stays a
   lesson; the lee surf a third is right; under water much quieter (B104); storms drift with the wind
   (B105); a world begins about 7:00 (B106); great storms get both wind and seas (B107);
   lightning varies by storm (B108). Pictures for the user's phone:
   https://claude.ai/artifact/X58bafJfDFoxeKhyyqiSdK (rocks, path, palms still to answer).
4. **Ask the user**, none blocking:
   - The storms (B50), two left: the stormy seas' 25 km, 12 km and 80%, and 9 m seas there; storms on an
     exact beat when the interval is under a storm's whole life. Pictures: https://github.com/anweather/boatgame/tree/56cbb66d/docs/backlog/pictures/B50/.
   - The woven sail's scripted stretch gives +3% on the PC, +14% on the Mac: the sea differs by machine.
   - Great storms (B107, done): the seas now barely grow with a storm's size, 6.7 to 6.8 m in the open (8 m in the
     stormy seas): should the biggest reach 8 m in the open too?
   - Palms (B92, done): the dark foot and patch: weight or a stain? Frond undersides dark enough?
   - Grass (B98, done): 18 cm tall enough, bands strong enough? A gust shows pale on grass (dark on water): right?
   - Ground layers (B93, done): the dry gold-green too yellow? Weather-facing slopes drier still?
   - Storm foam (B124, done): does the gale read right? Greener water between the crests?
   - Great storm's heart (B123, done): the grey below the deck, rain or fog? Dark and closed in enough?
   - Towers (B89, B122): too wide? Anvil edge torn? Read as a storm you'd watch roll in?
   - The study's eight questions (X01, `docs/studies/5e-effects-engine.md`).
   - To play for twenty minutes (P01): nobody has yet.

## How to work here

- **A core builder (2026-11-18, the user's idea):** an agent with no Unity takes tasks whose code the core
  build covers (`dotnet test core`): weather, storms, the world's numbers. Asked for a cloud machine, it ran
  in a git worktree on this PC instead (`.claude/worktrees/`; light, no Editor, but it shares the CPU with a
  bench run). It pushes a `task/<id>-...` branch and never merges; the PC's builder compiles it, runs the
  EditMode tests, `node tools/measure/weather/weather.mjs kept` in the Editor (commit it), the quick scripted run, and
  merges. Stacked, each on the last, all waiting for one Unity merge: B101 `task/B101-fewer-storms`, B108
  `task/B108-lightning-varies` (lightning by storm size; table `weather.dll lightning village 6 30`),
  B105 `task/B105-storms-drift` (built; storms drift downwind 4 to 6 m/s, turn or die before home; check
  the frame cost of `Storms.Add` in the stormy seas and rewrite the kept tour files). Merge the top branch; update line "lightning about every 7 s".
- **Cloud builders (2026-11-18, the user approved):** a run-once routine in Anthropic's cloud (RemoteTrigger
  create: repo anweather/boatgame, environment Full Access, model Opus, no connectors) for core-only
  tasks; it pushes `claude/<id>-...`, a Unity machine merges. Watch it with RemoteTrigger list_runs and
  get_run_log. First: B88 (path on every seed), https://claude.ai/code/routines/trig_01WbyQh3fR4pFKDPh6SSjzgm;
  H02 (the swell to steer by, core part), https://claude.ai/code/routines/trig_01Nr5kSq5NSxXQ1vmbjZ2Fx6.
  Both worked (.NET installs in seconds; pushing `claude/...` branches works): `claude/B88-path-every-seed`
  (all 50 seeds have a path; seed 1 unchanged) and `claude/H02-swell-to-steer-by` (a swell 0.75 to 1.15 m,
  150 to 200 m long from one quarter, up from a fixed 0.6 m; at the merge check the glass calm, the first
  trip and the raft's roll). Merged on the PC (2026-11-18): the storm stack (B101, B108, B105), B88 and H02's core part (the swell 0.75 to 1.15 m, 150 to 200 m long, from one quarter, in play; H02's look and feel still to build).
  Next cloud jobs (2026-11-18 17:49 UTC): T12 plain rules into the core (`claude/T12-rules-into-the-core`,
  trig_018riUskkHSh3GU37DbBgiQu) and B109 storm ids on the storm stack (`claude/B109-storm-ids`,
  trig_01Uz3uGv5VeTaDrmEtrLM9no). T11 is split (T13 to T16, the raft in the core; the user: boat decoupling first); T13 runs in
  the cloud (`claude/T13-boat-forces-seam`, trig_01XEK9SY5ynjUetzcLdaNJc2), alongside T12; each next one
  starts in the cloud when the last pushes, built on its branch. T14 running (`claude/T14-hull-in-the-core`,
  trig_01D1CzYWmYvSN7GtiYDe6spZ, on T13 + T12). B109, T12, T13 merged as one batch (24 min against about an hour one by one). T17 (fast core tests) in
  the cloud (`claude/T17-fast-core-tests`, trig_012rNDzZh4CWY8vjeTbGC2P5). H02 and B112 done (the cause: the water's sideways
  speed was taken from the sharpened drawn waves, 2.5 to 4 times too fast).
- **Cloud jobs running (2026-11-18 23:40 UTC):** T14 hull in the core, T17 fast core tests, B119 swell dial,
  B95's placing (`claude/B95-beach-plants-plan`), H03's numbers (`claude/H03-sky-to-steer-by-plan`), B107
  great storms (`claude/B107-great-storms`). B95 and H03 stay doing after merge: their drawing is Unity's.
- **The world's edges (the user, 2026-11-18):** wraps east to west, 40 squares around by 20 (W02), an ice
  wall north (W03), a sand coast and sandstorm south (W04).
  Merged: the storm stack, B88, H02's core part (the raft loses way in the new swell: B112).


- The Editor open on `unity/` on each machine; everything through the `unity` command line. After code
  changes `node tools/make/compile.mjs`. The checks: `node tools/check/tests.mjs --quiet`, `node tools/check/tour.mjs`
  (`quick`, `repeat <n>`, `from <s>`; a closing line gives the run's hash), `node tools/make/build.mjs`,
  `node tools/make/net.mjs <folder> 30`, `node tools/work/lint.mjs`, `node --test "tools/**/*.test.mjs"`.
- One branch a task from `u1-sailing-test`, fast-forward merge, push. Commit messages from a file
  (`git commit -F`), a blank line before the trailers.
- **A builder is using the project folder while it works.** For the curator's own commits then, use a spare
  working copy: `git worktree add <scratch folder> origin/u1-sailing-test --detach`, commit,
  `git push origin HEAD:u1-sailing-test`, remove it.
- Gotchas that cost time:
  - The Editor grows over a long day (16 GB once): restart it when free memory is under 6 GB (with two Editors on the PC: under 3 GB, and restart only your own).
  - **Changing branches or rebasing under an open Editor when files under `unity/` differ leaves it stuck on
    a dialog** (it says "ready" but answers nothing; it happened twice on 2026-11-17). Close it first
    (`unity close unity`). Stuck anyway: kill that Editor by its pid from `unity status` run in its own folder (`taskkill //PID <pid> //F`; never by name, the PC can have two Editors, T07), delete `unity/Temp/__Backupscenes`
    (else it opens on "Recovering Scene Backups" and waits), `unity open unity`. The curator merges from its
    own worktree so the project folder never changes under the Editor.
  - In PowerShell an empty `""` argument is dropped (`measure/bench.mjs 2560 1440 ""` then misreads the rest): run
    such commands from Bash.
  - A stopped builder cannot be continued by message: start a fresh one with what the last one found.
  - The Mac and the PC each repeat the scripted run exactly, but not each other's.
  - The storm scenes of the scripted run are chaotic and prove less than the calm ones.
  - Long shell heredocs break, and they mangle C#: write files with the Write tool.

## Loose ends

- 2026-11-22: both machines hold for a whole-project audit (prompt reviewed with the user; scratchpad audit-prompt.md, report to C:UsersAndrewAudit6-11-22). Done before the hold: the PC B250, T45, T49, T48, B256, B257; the Mac B244. Parked unmerged: the Mac T41 (half) and T46 (not reproduced) on task/mac-T41-T46. Guards 14 of 15, body and tied failing at random (B258, T51).
- Bug bash (the user, 2026-11-22, after playing 0.0.10 with three players): features paused; the ten playtest tasks (docs/playtests/2026-11-22-alpha-0.0.10.md) go first, on the Mac (the user moved them while using the PC). The PC is back (the user, 2026-11-22) on guardrails: T44 guards, T43 golden views, T42 the nightly run (only on nights after changes), B247 the ship, B253 the autopilot peg, B254 the gong, storm bowl and calm stone and T47 done; next B250, T45, T49, T48, B256, B257. Open for the user: the ship 22 min to the forest island in a fresh wind, 12 in a strong one (asked 5 to 10); the golden views to approve; the muddy horizon screenshot. The Mac finished B249, B246, B255, B240, B242, B245 (the debug page, the dock bell, jump freely, half the fog, no slowing) then B241, B251, B252 (the body out of the raft, colour bands, free-hand poses); B239 blocked: not reproduced, a screenshot asked of the user; it has B91, B243, B244 (body wrap, own colour) and B252 (free-hand poses); the user reshaped B240, B245 and B249 the same day. Worked: three players, voice, a raft each.
- Alpha 0.0.10 released 2026-11-21 (v0.0.10-alpha, tag on 090ea79, Boat-0.0.10-alpha-windows.zip). The user playtests it on the PC; the PC builder is paused. Its batch (B237, T40, B238, B118, B159, B91, B128, B121, B110, B38) is marked doing by pc; B38, B237 and B91 have work parked on the PC clone branch park/pc-batch-10 (unchecked). The next release is 0.0.11.
- Alpha 0.0.9 released 2026-11-21 (v0.0.9-alpha, tag on 638c57f): the playtest fixes, the outrigger canoe and the crossing, hands on what you hold, soft sand and hands in the sand, whitecaps, rafts moored at the dock, the building kit (D18), the islands plants and rocks. The user playtests it tonight; turn what they find into tasks as before (docs/playtests/). 0.0.10 followed the same night.
  - Open questions for the user from the build-up to 0.0.9: the tiller springing back while held (B191); the shove and two players off dry sand (B187); the woven mast breaking lower (B183); far spray, clouds, fire halo, storm rain slant (B204, B194, B196, B189); the old swell crossing a storm sea; F9 12 km out and the great storms 56 km out (B206, B211); the sand ridges, moat, prints (B207, B209); the canoe lost in a rough paddled sea as a danger read (B155); the moored rafts side of the dock and whether a returned raft frees (B215); roofs pale from afar, more fallen palms or spruces, the forest palette (B223, B212, B213); rocks paler or bigger (B214). Answered: the low sun orange-red (B235), the three pointer stars as they are (H03).
  - In hand: the Mac on T39, T38, B135, B151 (B224, B230 and B231 done: castles on poured heaps, the other player bucket dips, the mould shelf); answered: a poured heap ready in 5 to 8 handfuls (B236); the PC on B237, T40, B118, B159, B91, B128, B121 (B232 to B235, B114, B115, B103, T36, T37 done: the kit on boats and the village, walk-in bigger huts, the orange-red low sun, the bent swell, the storm swell first, the gust that throws you off). Open from them: lower the hut lintel (eyes clear it by 0.13 m); the sun deeper red; a storm swell up to 50 degrees off its storm; single strong gusts at a storm edge. A tied raft now loads tied (B226); the steer-by sky is in (H03).

- The PC's stash "PC Sky.mat drift before B44 check": the Editor rewrites `_CirrusCover` in `Sky.mat` each
  time it opens. Never commit it; the stash can be dropped.
- B50 has grown three times in a day (frequency, the stormy seas, storm sizes).
- The "within 3%" frame-rate rule in specs is tighter than the PC's own noise (4 to 7% between runs of the
  same code): the curator reads it as the median of three runs no more than 7% below the tip's.
- A Mac build's settings share Unity's template app ID with Punchy (B45).
- Two old comments still name deleted shell scripts (`SailingTestBuilder.cs`, `Sky.cs`); they go with the
  comment clean-up (C02: 2,361 old comment lines).
- 2026-11-22: the audit is done (`docs/studies/audit-2026-11-22/`: `report.md`, `plan.md` and the six notes). Decided by the user (D20): the sea and the horizon are drawn from the world, not the screen; the sea bent by the world's shape; a new world of 2,000 km radius; reflections from the world; flying right to 500 m. Cut into T52 to T57 (the build's own pictures, the horizon set and rules, the checks that could not fail, layers) and F01 to F22 (the far field, reflections, detail at a distance). Ten sea and sky look tasks now wait on F06. New rules in `docs/backlog/README.md`, "Rules from the audit". The hold is lifted for the PC with T52, T55, T56 and F03 first.
- 2026-11-22, late: the user on the checks: "Can't have hours per batch." "Swiss cheese. Large changes in batches. Regression test the batch. Bisect to find regressions." A batch now runs a regression test of about 15 minutes chosen by its layers (`docs/backlog/README.md`, "The batch's regression test"; the batch-merge skill); the slow set runs after the merge in the nightly's clone (T64) and a failure there is bisected. Also today: D21, the ship (B260 to B267, T63); the Mac briefed again (the far field on the Mac, T41, T46, B258, T50, B259).
- 2026-11-22, night: D22, every system is a module that moves alone (the user: "why can't we decouple these systems in a way that every system moves as fast as a new project"): R01 (the module map and its lint) to R08, with T10, B171 and F07. The user: keep running all night on the backlog, what can be burned through safely; no review needed where the curator is confident.
