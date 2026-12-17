# Weather: "Blowing from the West: Simulating Wind in 'Ghost of Tsushima'" (GDC, Sucker Punch)

- **Link:** https://youtu.be/d61_o4CGQd8
- **Channel:** GDC Festival of Gaming (555k followers); the speaker is Bill Rockenbeck, engine programmer at Sucker
  Punch. GDC was read once before (Far Cry 6's weather), but by a different studio on a different question; Ghost of
  Tsushima's tonemapping talk (SIGGRAPH) is the light theme's, not this.
- **Numbers:** 41,434 views, 1,140 likes (2.8%), 21 comments; 29:29; 2022-12-01.
- **Why this one:** the curator named the theme and suggested a game's weather-system talk. The two weather notes
  so far read rain and wetness (Far Cry 6) and squalls (the sailors); neither read the wind itself, the weather a
  sailing crew reads every second. Searches: "rain rendering games wet surfaces", "lightning thunder distance
  delay", "fog at sea sailing navigation", "Sea of Thieves storm weather GDC", "Ghost of Tsushima wind GDC". This is
  the makers' own talk on a game whose wind is its compass, and the best liked of the game talks found. Left for
  later: "Local Weather Effects for Sailors: Sea Breezes, Fog & Wind Bends" (City Sailing, Kge9FElYDbo, 2k views,
  the sailors' side of the wind round land), "Interactive Wind and Vegetation in 'God of War'" (MKX45_riWQA, 106k),
  Greg Clements' "Distance to Storm from Thunder Time Delay" (DEhHioZLLaw, 2k), the fog-at-sea sailors' videos
  ("Sailing Alone in Fog Without Losing Your Cool", Ja3VffE3nLE).
- **Tags:** wind, wind-and-land, seeing-the-wind

## What it teaches

- **The wind is a direction, not a thing drawn (0:35 to 1:20).** The guiding wind replaces a compass and waypoints:
  the wind blows toward the goal, and the player reads it off the world. Wind itself is never drawn; it is motion
  built into particles, foliage, grass and cloth, and it can change at any moment, so nothing is baked.
- **One vector, gusts by noise (2:40 to 3:20).** No fluid dynamics: one wind vector (toward the goal, or authored and
  longer in storms), its strength varied by place with time-varying Perlin noise, which reads as gusts running
  through fields of grass; particles add higher-frequency curl noise to swirl.
- **Particles over the land (5:00 to 6:40).** About 10,000 live leaves near the camera, kicked up and settling as
  discs. Because the wind takes no notice of the hills, wind-borne stuff flew into mountainsides and vanished; the
  fix is the cheapest bit of flow there is: sample the height map a few times ahead of each particle and give it an
  upward speed in advance, so it climbs over the ground.
- **"Vorticles", small spheres of wind (6:39 to 8:30).** Invisible particles that only push others: a vortex, a
  straight gust or an outward blast, summed brute force (hundreds work). Uses: leaves rising over a campfire, a sword
  stroke snuffing candle flames, an arrow scaring crabs into the sand.
- **Animated particles (8:30 to 10:40).** Armies, crabs, birds, frogs as GPU particles with baked animation textures:
  not wind, but cheap life.
- **Trees and grass (10:46 to 15:00).** Trees bent in the vertex shader on a three-level skeleton (trunk, branch,
  sub-branch) stored per vertex, rotated away from the wind plus a sway whose phase is hashed from position so
  neighbours differ; grass bends away from the wind with high and low noise, away from its clump's middle and
  downhill, and a displacement buffer round the camera parts it as the hero passes.
- **Cloth (15:06 to 29:00).** Hundreds of spring-mass cloths on the GPU, one thread group each; springs relaxed toward
  rest instead of integrated (stable, but frame-rate dependent); "fishing lines" to the nearest anchor stop the cloth
  stretching like rubber; collision with capsules and a plane only.

## Against ours

- **Ahead: the wind itself.** Theirs is one vector, pointed by the quest, with noise on its strength. Ours is the
  world's: from the pressure of the seed's lows and highs and fronts, the belts and the great winds at the edges,
  land and sea breezes by the hour, calms with their signs (`WeatherCells.Wind`, `WindBelts`, `LandAndSeaBreeze`,
  `Calm`; `weather-and-storms.md`), and it drives the sails and the sea (`Sea.WindAt`). Theirs need not be true; a
  sailing crew's must be.
- **Level: the wind read with no arrow.** Their guiding wind and our wind's lines (`Sea/WindLines.cs`: thin pale
  lines riding the wind at each place, more and faster as it rises, an occasional loop "as a leaf does") answer the
  same wish, a world read without a compass on screen. Ours also shows in the grass, trees, fronds, smoke, torches,
  sails, pennant and the sea's ruffle.
- **Level: gusts seen moving through grass.** Their Perlin gusts in the fields; our grass lays over in bands that run
  down the wind and with the sea's own seeded gusts (`Look/Shaders/GrassWind.hlsl`: `GrassBand`, `GrassGust`,
  `_SeaGust`), so a gust crosses the grass and the water alike. Trees and fronds: ours lean and stream on their lee
  side in a gale, phases per frond (`islands-and-land.md`, B143, B165).
- **Behind: the wind's lines go under the land.** `WindLines.Launch` sets each line 0.6 to 6.6 m over the sea and
  `Step` keeps it there from the sea's height (`sea.SampleMany`), which over an island is still the water's. On a hill
  a player sees none; on a slope they run into the ground. Exactly the fault the talk fixes by a few height samples
  ahead (6:07 to 6:40). Experiment #1182.
- **Behind: the wind takes no notice of the islands.** `Sea.WindAt` is `weather.Wind * Gust(at)`; `WindGusts` knows
  nothing of land, and the breezes take no notice of an island's height or its lee. So the sails, the water's ruffle
  and the lines are the same behind a high island as in open water, though the swell already has a lee (B114) and the
  islands' wet and dry sides follow the weather side (F61). The talk's game chose a wind that ignores the hills and
  only lifted its particles; for a sailing game the lee is play: the first thing a sailor learns about land. Experiment
  #1183.
- **Not judged: small local winds.** Their "vorticles" (a fire drawing leaves up, a stroke snuffing a flame) have no
  match here: our smoke and flames lean in `Sea.WindAt` alone (`Torch.cs`, `Village.cs`, `PatchesShown.cs`). Worth a
  look by a fire run (a fire's updraft), not filed here.
- **Not for us: the quest-pointed wind.** Against D11: our wind is the weather's, never turned toward a goal. Also
  not for us here: GPU animated-particle crowds (a life run's question), and their cloth (the boats theme has open
  experiments on sail and line cloth, #1134 and #1135; the anchor "fishing line" trick is worth naming to them).

## Experiments

- #1182: would the wind's lines rise over the land ahead of them, so the wind shows on an island's slopes and
  hilltops, where now they ride a set height over sea level and pass under the hillsides? (S)
- #1183: would a tall island cast a wind shadow (the wind falling off downwind of its high ground, gusty at the edges,
  the water there smooth), so a crew reads the lee on the water, shelters in it and is caught by it? (M)
