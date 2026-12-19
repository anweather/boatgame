# The video research: its themes

The loop of T162 (the user, 2026-12-15) reads good videos on how others draw and play
what our game holds, and turns what it learns into experiments. This file is its
ontology: the themes it searches, what in our game each one touches, and the words a
note and an experiment use. A run takes the theme least covered so far (`notes/`), so
every theme is visited in turn.

## The themes

| Theme | What it covers | Ours: where it lives | Search words to start from |
|---|---|---|---|
| `water` | the open sea: waves, swell, foam, spray, wakes, shore surf, underwater | `Scripts/Sea/`, `unity/docs/sea-and-waves.md` | ocean rendering FFT, Gerstner waves, ocean foam, boat wake shader, shoreline waves |
| `boats` | boats on water: buoyancy, sailing, rowing, sails' cloth, hull drag, ships | `Scripts/Boats/`, `Scripts/BoatPlan/` | boat buoyancy game, sailing simulation, sail cloth physics, ship physics game dev |
| `sky` | the sky's colour, the sun and moon, stars, the day and night, scattering | `Scripts/Sky/`, `unity/docs/sky-and-light.md` | atmospheric scattering real time, procedural sky, day night cycle |
| `clouds` | clouds and their light, volumetric or painted, storms' towers | `Scripts/Sky/`, `unity/docs/sky-and-light.md` | volumetric clouds real time, cloud rendering Horizon, raymarched clouds |
| `weather` | wind, rain, fog, storms, lightning, the seasons; their simulation and their look | `Scripts/Sky/`, `unity/docs/weather-and-storms.md` | weather system game, rain rendering, fog rendering, dynamic weather |
| `light` | the sun's position, shadows, global illumination, tonemapping, bloom, the air's haze | `Scripts/Sky/`, `Scripts/Air/`, URP settings | real time shadows, tonemapping games, bloom, aerial perspective |
| `fire` | flames, smoke, embers, burning and spreading, burnt ground | `Scripts/Land/Shaders/Flame.shader`, `Scripts/ValleyChem/`, `docs/design/studies/fire-rendering.md` | fire VFX, flipbook fire, smoke simulation, fire spread game |
| `land` | islands made from numbers: terrain, erosion, cliffs, beaches, rocks, plants, biomes | `Scripts/IslandMaker/`, `Scripts/LandPlan/`, `unity/docs/islands-and-land.md` | procedural terrain, erosion simulation, procedural island, terrain shading |
| `hydrology` | rivers, lakes, rain running off, the water table, wet ground, waterfalls | `Scripts/LandPlan/`, `Scripts/ValleyChem/` | procedural rivers, hydraulic erosion, river generation, water flow simulation |
| `building` | villages and cities from parts, procedural architecture, paths | `Scripts/Kit/`, `Scripts/City/`, `Scripts/Paths/`, `unity/docs/building-kit.md` | procedural buildings, procedural city, wave function collapse, modular kit |
| `life` | birds, fish, reefs, plants and trees, their motion and growth | `Scripts/Life/`, `Scripts/Look/` | boids, procedural trees, fish schooling, vegetation rendering |
| `play` | game loops, co-op, exploration, crafting, sailing games' design, discovery | `docs/design/`, `Scripts/Goals/` | game design exploration, co-op design, survival crafting loop, sailing game design |
| `world` | real-world science behind the game: oceanography, meteorology, navigation, Polynesian wayfinding, geology | `docs/design/` | how waves form, how storms form, wayfinding, island formation |
| `craft` | how games are made fast: performance, profiling, procedural generation in general, tools | `tools/`, `unity/docs/` | GPU profiling, procedural generation talk, game optimisation |

A run may add a theme when a video shows one missing; it writes it here, in the same
row form, and says so in its note.

## A video is worth reading when

- It is a talk (GDC, SIGGRAPH, Digital Dragons, a studio's own), a breakdown by the
  people who made the thing, a well-made tutorial with a result on screen, or a
  science lecture from someone who knows the field.
- It is well received: many views for its kind (a GDC talk with 50k is high; a
  tutorial with 500k), many likes for its views, from a channel that knows its field.
  The note says the numbers.
- It has a transcript (YouTube's captions, its own or made by YouTube).
- It is not read already (`notes/`), and not a re-upload of one that is.

## The words a note uses

- **Ahead:** we do it better than the video's way, or the video's way doesn't fit
  us; say why.
- **Level:** we do much the same.
- **Behind:** the video does something we don't, or does it better; say what it would
  change on screen or in play.
- **Not for us:** good, but against our rules (the D-decisions: no chance, few
  actions, made from numbers) or our scale.
- **Experiment:** a small test that would tell us whether to take an idea. It has a
  question, what to build, how to see the answer (a picture against a photo, a
  measure, a play), and a guess at its cost (S or M). It is filed as an idea issue
  labelled `experiment` and the theme's name; an idea is never built from until the
  curator grooms it into a task.
