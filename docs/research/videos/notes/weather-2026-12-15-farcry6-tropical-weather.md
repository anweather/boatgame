# Weather: "Simulating Tropical Weather in 'Far Cry 6'" (GDC, Ubisoft)

- **Link:** https://youtu.be/mGHCOOnI5aE
- **Channel:** GDC Festival of Gaming (555k followers); the speakers are the game's own technical artist (Emily Jo,
  Ubisoft Montreal) and 3D programmer (Colin Wike, Ubisoft Toronto). No note had read GDC yet.
- **Numbers:** 23,642 views, 516 likes (2.2%), 24 comments; 59:26; 2022-08-23.
- **Why this one:** the curator named the theme. Searches: "rain rendering game", "dynamic weather system game GDC",
  "real time rain wet surfaces rendering", "volumetric fog rendering games". This is the makers' own talk on a whole
  weather system for a tropical island open world, co-op, sea included: the nearest match to our game of anything
  found. Left for later runs: Digital Foundry's "Tech Focus: Volumetric Lighting" (G0sYTrX3VHI, 141k), "Volumetric Fog
  in Enshrouded" (OR8HbFnQdlk, Graphics Programming Conference), Ghislain Girardot's "Volumetric Clouds & Systemic
  Weather in UE" (d6xu2BQK3Kg, 3.5 h), Sebastien Lagarde's "Dynamic rain and its effects" (S8IRlpnLszM).
- **Tags:** rain-on-sea, weather-systems, storms, rain, plant-sway

## What it teaches

- **A weather manager and presets (3:59 to 8:00).** Eight presets (few clouds, broken clouds, mist, heavy fog,
  light, moderate and heavy rain, thunderstorm) made of the manager's knobs (cover, fog, rain, lightning). They tried
  real hourly weather records for Miami, then chose hand-timed text forecasts: up to five day-long cycles a region.
  Three regions (dry west, wetland middle, jungle east) and small zones (indoors, caves) clamp the knobs with min/max
  curves, blended round the player; missions override; replicated for co-op. Out come a wetness, a rain and a
  lightning figure that drive look, sound and play.
- **Wetness by porosity (8:20 to 15:15).** Every asset needs a wet state at no extra art cost. Static things are wet
  in one deferred pass, masked by a top-down "wetness shadow" (under a balcony stays dry). Photos showed two changes:
  darker colour, higher gloss, and one input decides the mix, porosity: dirt, cloth, raw wood darken and stay matte;
  plastic, marble, metal keep their colour and turn shiny. With no porosity map, it is derived from smoothness by two
  numbers per material preset. Water's reflectance replaces the surface's.
- **Things that move get wet by raycasts (14:30 to 17:00).** Characters, weapons, vehicles cast up every few frames,
  wet slowly in rain and dry slowly after; a per-vertex "local wetness" wets what stood in water. Close-up streaks
  run down upright faces and beads sit on flat ones, from packed textures.
- **Vegetation and terrain (18:40 to 21:10).** Leaves under a shared wet shadow went metallic grey; switched to beads
  on leaves. Terrain wets by a splatter simulated on the GPU (spots that grow and join), not a fade.
- **Puddles (21:10 to 23:30).** Decals that only raise porosity, filling from the middle by a gradient; inside them
  colour goes muddy and gloss to 1, with one animated normal texture: two flipbook layers of rain rings faded in by
  the rain, and wind ripples scrolled down the wind, which stay after the rain.
- **Sky, clouds, fog in weather (24:50 to 41:00).** Baked light probes fade their sky light as cloud cover rises;
  four sky tables (humidity, turbidity) blended; volumetric clouds from a scrolled weather map, one cumulus profile,
  half-resolution checkerboard with history; projected cloud shadows that also make light shafts in froxel fog.
- **Overcast looked flat (41:00 to 42:20).** Their fixes: less grey sky so blue comes through, fog faded as cloud
  cover rises, clouds kept short of full: cumulus cover capped at 0.8 even in a storm.
- **Rain on the GPU (42:20 to 46:30).** Streaks as transparent photo-like textures, recycled in a cylinder round the
  camera, slanted by the wind; a top-down **rain shadow map** of the static scene along the rain's slant stops
  streaks and splashes under cover; splashes spawned on near surfaces, not on walls (slope).
- **Lightning (46:30 to 47:30).** Ribbon bolts, a point light in the scene, and the clouds lit round the bolt.
- **The sea by Beaufort level (47:30 to 51:40).** The wind's force sets the waves' height, choppiness, shore waves and
  foam; an FFT far, a world-space fBm near, Gerstner shore waves. Trees bend more with noise in storms.
- **Their own future work (52:50):** procedural weather patterns instead of hand-timed forecasts.

## Against ours

- **Ahead: the weather itself.** Theirs is a hand-timed timetable of presets clamped by region. Ours is a world's
  weather from the seed (`WeatherCells`: lows, highs, fronts, cells; storms, calms and fog with their own plans,
  `Storms`, `Calm`, `Fog`), wind from the pressure, by heat at the edges (W23, W26), land and sea breezes, afternoon
  storms over hot islands (W25), and a warning sign before each (`unity/docs/weather-and-storms.md`). Their stated
  future work is where we already are.
- **Ahead: the sea follows the weather.** Our waves come from the wind where you are, not from a Beaufort lookup.
- **Level: clouds in weather, cloud shadows, light shafts, lightning.** Ours draws clouds from a weather map with a
  type (`Sky.Region`), casts their shadows on sea and land (`CloudShadow.hlsl`), puts rays through them
  (`_CloudRaysTex`), and lights the clouds and rain curtains round a flash (`Lightning`, `FlashGlow`).
- **Level: the flat overcast fix.** Our storm's closed sky, haze kept off dry grey decks (`DryDeckHaze`) and the murk
  under a great storm handle the same problem (`sky-and-light.md`).
- **Level: trees and grass in the wind** (`ForestTree.shader`, `Grass.shader`, `GrassWind.hlsl`).
- **Behind: rain does not wet the land.** `Land.shader`'s `_Wet` comes from the ground's palette
  (`GroundLookStep`) and never follows the rain; its puddles are fixed. The ship's patches do wet and dry with the
  rain and shelter (`PatchWeather`), but all stuffs alike (`KitPatches.hlsl`: colour times 0.36, gloss to 0.78).
  On screen: an island in a downpour looks as it did in sun; wet canvas, planks and iron look the same. Experiment
  #1110.
- **Behind: the drawn rain falls through cover.** `Spray.cs` spawns drops in a box over the eye with no test of what
  is above; they fall through the cabin roof and sails, though the wet already knows what is sheltered
  (`PatchWeather.OpenToRain`). Experiment #1111.
- **Behind: no rain on the water up close.** Rain only roughens our sea (`Sea.shader`, `1 + 0.8 * rain`): no rings,
  no pocks, no splashes near the boat, so a shower crossing a calm doesn't show its edge on the water. Experiment
  #1112.
- **Not for us: hand-timed forecasts, region min/max curves, mission overrides.** Against D2 and D11: our weather is
  the seed's and the world's, never authored per region. Also not for us: GPU particle sorting (we spawn at most
  400 drops a frame), windshield wipers, wet character skin and hair (our crew are not yet drawn that close).

## Experiments

- #1110: should rain wet the islands and their buildings before your eyes, each stuff by how porous it is, and dry
  after? (M; S for porosity on the ship's patches alone)
- #1111: should the drawn rain stop under a roof, a cabin top or a sail, as the wet already does? (S)
- #1112: would rain rings on the water near the boat and splashes on the deck make a shower read from the deck? (S)
