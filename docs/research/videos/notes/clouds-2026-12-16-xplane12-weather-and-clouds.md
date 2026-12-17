# Clouds: "X-Plane 12 Dev Deep Dive - Ep 2: The Sky - Clouds & Weather" (FSElite, with Austin Meyer of Laminar Research)

- **Link:** https://youtu.be/HjnxXvyO_to
- **Channel:** FSElite (27.2k followers), a flight-simulation news site, interviewing X-Plane's maker about the
  weather and clouds he built for X-Plane 12. No note had read either.
- **Numbers:** 16,387 views, 477 likes (2.9%), 146 comments; 37:29; 2022-06-01.
- **Why this one:** the two clouds notes read how clouds are lit (SimonDev on Nubis and Frostbite) and what the
  weather makes them (the National Weather Service); the curator asked for a different channel and question. This
  asks a third: what clouds made from the weather are *for*, in a simulator where the player must plan around them,
  from the person who built one. Four searches ("Nubis clouds Horizon Zero Dawn talk Schneider", "reading clouds
  sailing weather forecast sailors", "Microsoft Flight Simulator clouds rendering", "Red Dead Redemption 2 clouds
  rendering"). A studio's own account, well liked for its kind. Left for later: ZoneA's "How To Predict The Weather
  By Looking At The Clouds" (I00vcHLJXCc, 1.7M, 2.5% likes; much the ground of the NWS note), the RYA's 71-second
  clouds tip from the British Sailing Team's meteorologist Simon Rowell (4pQvepCMEG8, 5k), and a re-upload of
  SIGGRAPH 2019's "Advances in real-time rendering" part 2 with Red Dead Redemption 2's clouds (9-HTvoBi0Iw, 29k,
  2 h 50). It is an interview, light on rendering; most of its first 4 minutes and its last 10 are off the theme
  (engines, Apple, the F-4).
- **Tags:** cloud-drawing, cloud-kinds, wind, rain

## What it teaches

- **Three steps to volume (4:33 to 5:30).** X-Plane's clouds went from flat textured planes, to many little
  sprites facing the camera (which cross through each other as you fly near and "look terrible"), to fully
  volumetric clouds you fly into. The rendering is "the last 20 or 25%": the first part is a weather that acts
  like the real one, and the clouds draw it.
- **The weather first, from real data (6:08 to 8:25).** A 3D grid wrapped round the planet (NOAA's GRIB files:
  wind, pressure, temperature, rain, turbulence, about 45 MB a snapshot) pinned by thousands of airport reports
  (METARs), each a column of cloud layers at one point, blended where you are between the nearest few.
- **Weather that varies over space (8:25 to 9:31).** Built from the real one and then made for players who don't
  want real weather: dense heaps here, wide gaps or solid decks 50 miles off, because "the same everywhere" is a
  1980s game, and the gaps are what a pilot flying by sight plans around.
- **And over time, keyed every 60 seconds (9:45 to 10:45).** He expected hourly weather would do; it took a key
  every minute for the clouds to move properly, "clouds change too quickly" for longer.
- **The wind felt per part of the aircraft (11:28 to 13:00).** Temperature and icing are one for the whole plane;
  the wind is worked out per wing section and propeller blade, so it rolls and pitches the plane.
- **A cloud's edge is sharp in the air, fuzzy on screen (13:29 to 14:20).** Dipping one wing into a lone storm
  cloud's edge: "instant", a razor-sharp line between rough air in the cloud and smooth air outside. Their clouds'
  bases, tops and edges are still fuzzier than that, for resolution (27:24 to 27:49).
- **The weather left on the ground (21:02 to 21:47).** Runways go wet in rain, freeze below zero, melt and dry as
  the cells pass, all from the same weather; snow and seasons on the land with it.
- **Clouds for planning, not for pictures (25:00 to 26:12).** The first time he flew a light plane among the
  volumetric towers: he couldn't climb over them, had to go round; would the alley between them close and paint
  him into a corner? "Does this represent the weather in a way that is appropriate for the strategic planning ...
  when do you decide you've got to go around something rather than go through it."

## Against ours

- **Ahead: the weather the clouds read changes faster and more smoothly.** Ours is baked every 0.5 s of game time
  round the eye and blended into the next over 0.5 s (`WeatherMapBlend`, `sky-and-light.md`), against X-Plane's
  60-second keys; and it is the seed's, so every player has the same sky with nothing sent.
- **Ahead, for us: no real data.** X-Plane's weather comes from the real atmosphere; ours is made from numbers
  (fronts, cells, afternoon towers, a cap over the forest island), which is the only way for our invented world
  and what D2 asks. Their "made for players" weather is the part that matches ours.
- **Level: varied over space, readable for planning.** Our weather has heaps over islands, rain sheets, storm
  decks and clear water between, and a storm's towers seen far off before it comes (`weather-and-storms.md`); the
  video's alleys between towers are the question experiment #1143 already asks for storms (can a crew dodge one).
- **Level: volumetric, with soft edges.** Our clouds are marched volumes too (`CloudFeature`, `SkyCommon.hlsl`),
  with a finer 150 m detail near; ours are fuzzy at the edges as theirs are.
- **Level: weather on the ground.** Our rain's wet on decks and roofs is built; wetting the islands is #1110.
- **Behind: the clouds say nothing about the wind under them.** Our gusts (`WindGusts`: five seeded waves 52 to
  310 m long, drifting the clouds' steering way) are felt by the sails and drawn on the water as dark ruffled
  patches, but take no notice of the clouds above: a big heap coming up from windward brings no more wind than
  clear sky. At sea the wind under a fair-weather cloud and its shower is stronger and often turned, and lighter in
  the gaps (`maritime_weather.md`, line 48: "each shower gives a short gust"), and small-boat sailors read the next
  gust by the cloud. The video's pilot finds the air changes sharply at the cloud's edge. On screen: a gust could be
  seen coming a minute or more off by the cloud, not only a hundred metres off on the water. Experiment #1181.
- **Not for us: wind per part of the boat.** X-Plane works out the wind per wing section; ours is felt at the boat
  (`Sea.WindAt`), and a 52 m gust patch is already larger than our boats, so the difference across a hull is small.

## Experiments

- #1181: would gusts placed by the heaped clouds overhead (more wind under and just ahead of each cloud, less in
  the clear gaps) let a crew read the next gust by the cloud coming up from windward? (M)
