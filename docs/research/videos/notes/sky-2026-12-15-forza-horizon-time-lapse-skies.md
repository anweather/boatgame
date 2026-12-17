# Sky: "Shoot for the Sky: The Ambitious HDR Time-Lapse Skies of Forza Horizon 3" (Jamie Wood)

- **Link:** https://youtu.be/kquyK8pE81s
- **Channel:** GDC (555,000 followers), the conference's own upload of the GDC 2017 talk by Playground Games' lead
  lighting artist.
- **Numbers:** 11,668 views, 285 likes, 17 comments; 1:03:12; uploaded 2019-10-04.
- **Why this one:** a studio's own sky talk, from a game whose open world is sold on its time of day and weather, by
  a channel no note has read yet. It asks a different question from the first sky note (Hillaire's sky made from the
  air's physics): what a real sky looks like, and how a game holds its sun, shade, haze and night to it. Searches:
  "night sky rendering stars moon shader", "moon rendering game moonlight night lighting talk", "sky rendering GDC",
  "Bruneton precomputed atmospheric scattering", "night sky rendering game development talk", "procedural stars shader
  tutorial", "why is the sky blue sunset physics lecture", "moon shader phases rendering game". Night-sky and moon
  results were all short engine tutorials (Blender, Unreal, Godot) with nothing a talk teaches. Bruneton's own
  channel (0I7Af2Ev5iQ, Proland, 14k) is a demo with no talk. Seen and left: Naughty Dog's sky flow map, explained by
  Ghislain Girardot (2EnBx8YRaL4, 12.7k, 775 likes, 3:20; for painted skies, which we don't have), and The Science
  Asylum's "How Does Rayleigh Scattering ACTUALLY Work?" (4HBuHX4-VU8, 309k, 16.8k likes; better for a `world` run).
  11.7k for an hour-long GDC talk is good, and 2.4% liked.
- **Tags:** night, shade-and-bounce, cloud-shadows

## What it teaches

- **Why the sky matters (4:45 to 5:55).** In a driving game the sky is a third to two thirds of the frame, and it
  drives the lighting. The old way (Forza Horizon 2, 6:00 to 7:50) was a simulated sky's gradient with painted cloud
  sets laid on top, 128 animated curves per cloud set for fog, ambient and cloud light, all by hand. The clouds kept
  one shape all day, and the hand-set fog and ambient could drift from what the sky showed.
- **Capture the real sky (10:00 to 17:00).** A three-camera fisheye rig shot seven bracketed exposures every 30
  seconds for 24 hours: 20,000 raw photos and 1.2 TB a day. A fixed f/8 with the ISO ramped by hand, and neutral
  density filters by day to keep the sun's disc. Lenses were swapped at dusk rather than taking the filters out.
  Rain wasn't shot; it was laid on later.
- **Stars replaced, not photographed (20:35 to 21:20).** The photographed stars were removed, and a plotted star field
  shows through a cloud mask made from the same frames, so a long lens in photo mode never shows square stars.
- **Resolution bunched at the horizon (21:40 to 22:30).** A lat-long sky with almost twice the rows near the
  horizon. The top half was stored at quarter size, which saved three eighths of the memory. The final skies were
  4096 by 512 plus 2048 by 256, and about 7 GB on disc.
- **Motion vectors between frames (24:50 to 31:00).** One frame every two minutes (one a minute in fast wind),
  with the frames in between made by quarter-size motion vectors from Nuke. Each frame's largest motion goes in a
  small file, so the vectors fit 8 bits. A single wind direction was tried first and failed: the sun, the clouds,
  the stars and the moon each move their own way.
- **A grey ball in every photograph (18:48, 31:40 to 34:20).** A diffuse grey ball sat on the rig, facing the pole.
  Its brightest value over the day shows when the rig was in cloud shadow. The game copies that moment by putting the
  player in cloud shadow, never by dimming the sun ("much like real life ... you just knock that out with the
  shadows"). The game's sun strength was tuned by reading a grey ball in the game against the photo's, "diffuse plus
  key light equals this" (51:30). With that, the balance of sun and shade held at every hour, the low light most of
  all, and there were "barely any meetings ... something a bit weird at the lighting" (47:30).
- **The fog's colour from the sky itself (35:15 to 36:20).** Each frame's sky, blurred, with the sun cloned out and
  folded downward, becomes the fog's cube: far mountains melt into the sky's own colour on their bearing, not into a
  fog colour picked by hand.
- **Sky light, then shut out (36:40 to 37:45).** The sky over a black ground, cosine-blurred offline, is the
  diffuse sky light. Voxel occlusion takes it away in hidden places, and voxel radiance adds the bounce.
- **Cloud shadows from the sky picture (37:45 to 39:00).** The cloud mask, set 2 km up, gives far terrain its cloud
  shadows. Near the car a separate scrolling shadow texture moves with the wind, so clouds come and pass over you.
- **Night at its real darkness (52:40 to 53:45).** The night frames kept their real brightness, scaled only to fit
  the texture. "If you play the game it's really headlights only," as the art director wanted. The star simulation
  adds a little diffuse light, kept to a minimum.
- **What it cost (46:30 to 49:10).** A new department: six months to build the rig, 80 TB of storage, a full-time
  artist cleaning skies, 25 days of Australian sky shot, and 4 shipped.

## Against ours

- **Not for us: photographed skies.** Our world is made from numbers and the seed (D2). A sky must be the same for
  every player, follow the weather's sums and work at any place, latitude and hour (W21). It also has to show the
  weather's warning signs ahead. A filmed sky can't do that, and 7 GB is beyond our scale. The talk's own case for it
  was "nature's in control", and our design puts the seed in control instead.
- **Ahead, for us: the weather follows the sky.** In the talk the rain is a tag on a sky sequence. In ours the same
  weather cells draw the clouds, wet the deck and raise the sea (`WeatherCells`, `WeatherHere`), so a squall seen
  coming is the squall that arrives.
- **Level: the fog's colour from the sky on its bearing.** Their blurred sky cube is our far-haze ring
  (`FarHaze`, F25): the sky's own colour on each of 256 bearings just over the line, which the sea, far islands and
  near land haze toward (`AiredToward`). Theirs also covers looking up or down, and ours holds only the line's colour.
  That gap belongs with the haze-by-distance experiment, #1107.
- **Level: cloud shadows from the clouds' own map.** `CloudShadow.hlsl` draws a top-down picture of the sun let
  through from the weather map the clouds are drawn from, and the sea and the land read it. So the shadow
  always matches a cloud overhead, where theirs uses two systems (a projected mask far off, a scrolling texture near).
- **Level: the sun knocked out by shadow, not dimmed.** In play the scene's sun keeps its strength. Its colour is
  multiplied by the cloud shadow over the view (`Sky.cs`, `shadowHere`, down to 0.12 under thick cloud), as the talk
  does. (The Editor's out-of-play view, `ShowAsPlayed`, also dims it by overcast and stratus factors.)
- **Level: stars behind cloud.** Our stars are plotted from the seed (`NightStars`, `StarField.hlsl`), never a
  picture, and the clouds draw over them.
- **Level: the horizon gets the detail.** The talk's rows bunched at the horizon are the sky-view table's
  non-linear rows, already in experiment #1106.
- **Behind: nothing measures the sun-to-shade balance.** The scene's sun takes its colour from the air at a fixed
  strength. The shade's light is the sky probe in spherical harmonics (`SkyAmbient`), drawn at
  `exposure * adapt`, where `adapt` brightens the sky up to 8 times as the horizon dims. So toward dusk the shade
  rises against the sun. `SkyAmbient.Kept` sets the shade's overall brightness, and C149 judged it by eye. No grey
  ball, no ratio, no reference sky. The talk's lesson is that a measured grey ball ends the guessing. Experiment
  #1136.
- **Behind, perhaps by choice: how dark the night is.** D15 lights the full-moon night at a fiftieth of the sun (the
  real moon is about 1/400,000) and lets the view adjust 8 times, so a moonless night and a moonlit one may play
  alike. The talk shows a game that kept a real night and was richer for it. Our moon's month is fixed by the seed,
  so a dark night would be known ahead (D2's warning sign). Experiment #1137, a play.
- **Not for us: motion vectors between captured frames.** Our clouds are marched from noise moved by the wind, so
  every frame is made fresh.

## Experiments

- #1136: is the light in shade right against the sun through the day? A grey ball on the dock, its lit and shaded
  sides from dawn to dusk, against a real sky's (unclipped HDRIs or measured direct-to-diffuse ratios). (M; S for
  the measure alone)
- #1137: would a darker moonless night make the moon's phase something a crew plans around, and is it still sailable
  by the stars? (S, a play)
