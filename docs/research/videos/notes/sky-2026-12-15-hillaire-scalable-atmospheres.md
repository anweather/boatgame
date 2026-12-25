# Sky: "Physically Based and Scalable Atmospheres in Unreal Engine" (Sébastien Hillaire)

- **Link:** https://youtu.be/SW30QX1wxTY
- **Channel:** SIGGRAPH Physically Based Shading Course (845 followers), the course's own upload of its 2020 talks.
- **Numbers:** 13,034 views (likes and comments hidden); 18:56; 2020-08-31.
- **Why this one:** the author's own talk on the sky our `Atmosphere.cs` is ported from (Hillaire 2020, EGSR), given
  at the SIGGRAPH course, so it is the source, not a retelling. Three searches ("atmospheric scattering real time",
  "procedural sky shader day night", "physically based sky rendering talk", then "Hillaire sky atmosphere
  rendering"). SimonDev's "Atmospheric Scattering (and also just faking it)" (JMUtQcJE2Pw, 31k, 3% likes) is a good
  explainer of what we already have; Ghost of Tsushima's lighting, atmosphere and tonemapping talk (GOee6lcEbWg, 17k)
  fits the `light` theme better. Both left for later runs.
- **Tags:** sky-colour, low-sun, cloud-drawing, haze

## What it teaches

- **Why multiple scattering matters (1:00 to 1:45).** Light bounces many times in the air before it reaches the eye;
  without it a sunset goes a dull yellow and the air in a mountain's shadow goes black instead of filling with light.
  Clouds have an albedo near 1, so without it they read as dark smoke.
- **The sky is low in detail, except at the line (4:05 to 5:00).** The far sky and the glow round the sun are soft
  blobs; the haze over things is smooth on screen and in depth. The only sharp things are the fast change of colour
  near the horizon and the edges of cloud shadows in the air. So small tables are enough, if they keep the horizon's
  band, and their size, not the screen's, sets the cost: the same method runs on phones and high-end PCs.
- **Four tables (5:40 to 7:40).** A transmittance table (how much sun gets through to a height at a sun angle); a
  sky-view table, the distant sky marched once into a latitude-longitude picture whose rows are bunched toward the
  horizon (non-linear), the sun's disc laid on after; an aerial-perspective table, a small 3D volume over the camera's
  view holding the light the air adds and what it lets through at each distance, read by opaque and see-through
  things alike; and a 2D multiple-scattering table that stands for every order of bouncing at once, without the
  iterations Bruneton's tables need.
- **Close to the ground truth (7:50 to 8:30).** Against Bruneton and a path tracer it matches on Earth and Mars, and
  is the only real-time model that keeps up in thick alien air.
- **Clouds: several octaves of single scattering (10:50 to 11:15).** Wrenninge's trick: add the single-scatter light
  again at lower extinction and a flatter phase, a few times; light reaches deeper and clouds go white.
- **Dark edges by lowering albedo at the edges (11:30 to 12:25).** Not physics, but it works; don't overdo it or the
  clouds go dirty cotton.
- **The phase function of droplets (12:30 to 14:00).** Real cloud droplets give fog-bows, glories and dark edges; a
  Mie table used on the single-scatter path only gets the fog-bow and glory back cheaply.
- **Lighting a march step (14:00 to 14:55).** An analytic integral over each step that keeps Beer's law, better than
  summing points.
- **Beer shadow maps (15:00 to 16:40).** Exponential shadow maps make clouds' shadows darken with distance (worst at low
  sun); storing a depth, a mean extinction and a cap on optical depth per texel stays right. Or keep the shadow in the
  sky-view and aerial tables at low cost.
- **Extras (16:45 to 17:45).** A second trace down to the ground for light bounced off it onto the cloud base; the
  air's transmittance worked out at each cloud step, so a cloud at sunset is gold on top and grey below.

## Against ours

- **Level: the air itself.** `Scripts/Air/Atmosphere.cs` is this paper's air: the same Rayleigh, Mie and ozone
  numbers, the 256 by 64 transmittance table and the 32 by 32 multiple-scattering table (`AtmosphereTables.cs`), made
  once from the seed's fixed air. The same sums run on the CPU for the sun's colour, the horizon and the clouds' sky
  light.
- **Level: the sun's colour at a cloud's height.** `SunAt(p.y, sun)` in `SkyCommon.hlsl` reads the transmittance table
  at each cloud step's own height (17:20 in the talk), so a high tower keeps its gold after the sea has lost it.
- **Level: clouds' multiple scattering.** Our cloud light (`SkyCommon.hlsl`, the march) takes the larger of the
  sun's light through the cloud and a slower fall-off (`0.65 * exp(-0.22 * od)`), plus a seep term: a two-octave
  scheme in all but name, with a two-lobe Henyey-Greenstein phase. Not his exact form, but the same idea.
- **Ahead, for us: the low sun and the rays.** Our sinking sun (`SinkingSun`, squashed, redder below, cut by the
  sea's line) and the sun-and-cloud rays at dusk (B62 to B414, measured and tuned against the user's photographs)
  go past what the talk shows; Unreal leaves these to artists.
- **Ahead, for us: one colour on each bearing.** The far haze, the sky over the line and the sea's far edge are one sum
  read by bearing (F25, `SkyOver.hlsl`, `FarHaze`), checked to 6 of 255 at the seam; the talk does not face a sea's
  horizon line.
- **Behind: the sky-view table.** The skybox marches the air 24 steps for every sky pixel (`AirSky`, two table reads a
  step), its cost growing with the screen; at sea the sky is half of it. The talk draws it from a 192 by 108 table
  with the same horizon band. Planned in `docs/design/reports/Realistic sky and weather.md` (row 1), never built.
  Experiment #1106.
- **Behind: the aerial-perspective table.** Our haze (`Air.hlsl`'s `AirSeen`, `AiredToward`) fades a shape toward
  the horizon's colour on its bearing by one grey `exp(-d / reach)`: the colour does not change with distance (no
  blue first, no reddening through the air at low sun, no faster brightening toward the sun). The game's haze is
  deliberately thicker than clean air, by the weather, so whether the difference shows at island distances is an open
  question. Experiment #1107.
- **Behind, small: the cloud's edges and the ground's bounce.** Lowering the albedo at cloud edges and the light the
  sea throws back onto the base are named in the plan's row 4 and not in the code. They belong to the `clouds` theme;
  left for its run.
- **Not for us: views from space, the planet's shadow on moons, Mars and Titan.** The game is at sea level and up to a
  few kilometres of flying; the world is one Earth-like air.
- **Not for us now: the droplets' Mie phase (fog-bow, glory).** Pretty, but a glory is seen only with the sun behind
  you over cloud or fog; worth a thought if flying above the deck becomes common.
- **Not for us: Beer shadow maps.** Our clouds' shadows are a picture from above of the sun let through
  (`CloudShadow.hlsl`), read on the sea and the land; the darkening with distance they fix comes from exponential
  shadow maps, which we don't use.

## Experiments

- #1106: would a small table of the sky's colour (the sky-view table) look the same as our per-pixel march of the
  air and cost much less? (M)
- #1107: does the air's real light over distance differ visibly from our one-colour haze for islands 1 to 30 km
  off? (S, M with pictures)
