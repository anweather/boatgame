# Light: "Global Illumination in Tom Clancy's The Division" (GDC, Ubisoft Massive)

- **Link:** https://youtu.be/04YUZ3bWAyg
- **Channel:** GDC (555,000 followers); the speaker is the technical lead at Ubisoft Massive, who built the Snowdrop
  engine's light in shade for The Division (and earlier for Far Cry).
- **Numbers:** 29,931 views, 608 likes (2.0%), 25 comments; 58:41; 2018-05-31 (the talk is from GDC 2016).
- **Why this one:** the light theme's five notes read the picture's tone, contact shade, night, light under cloud and
  the glow; none reads where the light in shade comes from, the tag `shade-and-bounce` (level 2, "shade is lit by the
  sky only"). This is the makers' own talk on exactly that, for an open world with a day and night, changing weather
  and streets in shade all day: our problem at sea and in our cities. GDC's channel was read before, but no note has
  read Massive or this question. Searches: "global illumination open world game talk", "real time global illumination
  explained games", "aerial perspective landscape painting atmosphere". Also seen and left: "Realtime Global
  Illumination in Enshrouded" (57F1ezwH7Mk, Graphics Programming Conference, read before for fog), Digital Foundry's
  "Tech Focus: Global Illumination" (yEkryaaAsBU, 144k, an overview, not a maker's), SimonDev's radiance cascades
  (3so7xdZHKxw, 413k, a research method, not a shipped game's).
- **Tags:** shade-and-bounce, ambient-occlusion, indoor-light

## What it teaches

- **Why light in shade matters with a moving sun (4:44 to 5:13).** With a day and night the artists "can't really
  cheat" by setting the sun where it looks best, and the streets between tall buildings are in shadow all day: they
  are lit by the light in shade alone, so it decides how they look.
- **Night by its own lights (5:34 to 5:47).** No "Hollywood night" of a strong blue sun; the street lamps light the
  night, and their bounce is worked out live.
- **Weather sets the light (7:19 to 8:10).** Each weather (clear, overcast, snowstorm, blizzard) has its own sun, sky
  colour, cloud type and density, and how much snow lies on each surface, which changes the colour light bounces off.
- **Brute force, kept simple (10:55 to 11:40).** Rather than an elegant compressed form, each probe keeps a plain list
  of the surfaces it sees: position, colour, normal, how much snow can lie there. Each frame those surfaces are lit
  like any pixel and summed into the probes.
- **How much sky a place sees (12:17 to 12:56).** Every direction a probe sees no surface counts as open sky; the open
  share is a "large-scale directional ambient occlusion". Beside the screen's ambient occlusion, which "is a lot more
  local and enhances basically the corners", it picks up the shade of a whole tunnel or of the buildings across a
  street. Probes along walls are darker low down than high up, so a facade gets a gradient and does not look flat
  (16:37 to 17:20).
- **Six directions, one straight up and one straight down (15:30 to 16:30, and 47:59 to 49:10).** The light in each
  probe is kept for six directions. A first try with eight, none straight up or down, left the streets "a bit too dark"
  and no one could say why: no direction could carry the sky from above or the bounce from the street below. Fewer
  directions, but the right ones, fixed it.
- **The bounce worked from the light as it is (26:00 to 28:20).** A wall goes orange for a few minutes a day as the sun
  lights the building opposite; baking for set hours would miss it. Lighting the surfaces with the sun's real shadow
  each frame catches it. Surfaces outside the sun's shadow map keep their last known shadow, since the sun moves
  slowly (28:53 to 30:00).
- **A second bounce for nothing (32:55 to 34:50).** Each surface takes last frame's probe light as its own light in
  shade, so the bounces build up over frames; outdoors it lifts the underside of things, indoors it adds little.
- **Snow whitens the bounce (31:54 to 32:55).** Snow on the ground blends the surfaces' colour to white, and the light
  thrown up onto walls and under things goes white with it.
- **The sky's light includes the clouds (35:09 to 37:10).** The whole sky, clouds and all, is drawn small each frame
  and turned into the six directions, then times each probe's open sky. A clear sky gives blue shade, an overcast one
  grey, clouds lit orange at sunset an orange one.
- **Cheap (37:39 to 39:30).** About 1 ms on an Xbox One, half a millisecond on a 2013 PC card, only the player's
  64 m square and one other relit each frame. Beyond 50 to 100 m a world-wide texture of sky light alone takes over,
  so far buildings are not black (42:29 to 43:25).
- **Leaks (39:35 to 42:25).** Coarse probes let sky light bleed through walls into entrances; separate indoor and
  outdoor light, and each room's reads held to its own box, fix it.
- **A fake shadow under cars (43:31 to 45:41).** The screen's occlusion fails under vehicles; an invisible box with a
  gradient texture writes contact shade under each car, and a car "suddenly" sits on the street.
- **Fog takes the same light (45:45 to 46:40)**, from an averaged volume.
- **What they would do again (53:10 to 54:27).** Short of time, they gave artists knobs instead of fixing bugs; the knobs
  piled up, some did nothing, no one knew which worked. Fix the bug; give a few plain sliders.

## Against ours

- **Behind: nothing knows how much sky a place sees, past a metre.** Our light in shade is one sky light for the whole
  world (`SkyAmbient`, the sky probe's cube as spherical harmonics), cut by the screen's ambient occlusion on the
  ground (`GroundShade`, a crease about a metre wide) and by hand indoors (`KitMesh.Sheltered`). The cliff's own rock
  already darkens its sky light by how open it is (`CliffRock.shader`, `open` from the vertex paint), but the beach at
  its foot, the stream bed of a valley, the sea in a cove and the walls of a narrow city street take the whole sky's
  light, as if they stood in an open field. On screen: a cove under a 40 m face, or a lane between tall houses, lacks
  the depth Massive's tunnel and streets get. Under an overcast sky, where all light is sky light, it is plainest.
  Experiment #1536: a coarse sky-openness map from the island's height map, worked once when it is made.
- **Behind: no bounce from the ground or the sea.** The light from below is the haze under the horizon at 0.15
  (`SkyAmbient.Below`, C149), never the sand's warm colour or the sea's dark; the talk's straight-down direction is
  where that would go, and its snow whitening the bounce is our white sand against dark rock. Already the question of
  #1114; added a comment there naming this video.
- **Level: the shade's colour follows the sky, clouds and all.** Our sky probe is redrawn every 2 s with the clouds
  marched into it (`Sky.cs`, `CloudFeature` for other cameras) and turned into spherical harmonics on the graphics
  card, as their small sky draw is: grey under overcast, gold at dusk. Our C149 fix (the sky above counting more than
  the haze below) is the same lesson as their missing up and down directions, found by the user's eye.
- **Level: contact shade under a boat.** Their gradient box under cars; our ground takes the screen's ambient
  occlusion (X46), which seats a beached boat and a rock.
- **Level, for our scale: indoors.** They split indoor and outdoor light to stop leaks; our rooms are darkened by their
  walls and material (`KitIndoors.hlsl`, `Sheltered`), enough for our few rooms.
- **Not for us: an eight-hour bake.** Their probes and surfaces are baked offline (8 hours, 1 GB for Manhattan); our
  islands and cities are made from the world's seed when sailed to, so nothing can be baked ahead. Whatever we take
  must be worked out cheaply when an island is made, from its height map and its kit (as #1536 asks), not from a scan of
  every surface.
- **Ahead, in a way: night.** They light night by street lamps with no blue sun; ours is moonlit and fire-lit with the
  night's colour a known gap already (#1187). Nothing new to take.
- **Level: the lesson on knobs.** Our numbers are named constants with a measure or a picture behind them, and the
  rule to fix rather than tune is the project's; the talk's warning is worth keeping in mind, not a change.

## Experiments

- #1536: the ground, sand, sea and street walls take less sky light by how much sky they see, from a coarse map worked
  from the height map when an island is made (M).
- Comment on #1114 (bounce from ground and sea): the straight-down direction, the ground's colour in the bounce, and a
  bounce worked from the sun as it is.
