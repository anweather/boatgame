# The video research: its themes, areas and tags

The loop of T162 (the user, 2026-12-15) reads good videos on how others draw and play
what our game holds, and turns what it learns into experiments. This file is its
ontology: the themes it searches, what in our game each one touches, and the words a
note and an experiment use. A run takes the theme least covered so far (`notes/`), so
every theme is visited in turn.

## How mature each part is

The game is cut into **areas** (the themes below, and the parts the research has no
theme for yet: finding the way, creatures and combat, people and trade, sound, two
players, saves and menus, the sailor's body, charms), and each area into **tags**, the
distinct things in it (`waves`, `foam-and-spray`, `halos`...). They are data in
`docs/research/ontology.json`: each tag its id, plain name, what it is and where it
lives, and its **level**:

| Level | Word | Meaning |
|---|---|---|
| 0 | none | Not in the game. |
| 1 | rough | There, but plainly behind on basics, or faulty. |
| 2 | works | Does its job; behind the good references in known ways. |
| 3 | good | Level with the good references read. |
| 4 | ahead | Better than the references read, or does what they don't. |

Each tag also has a line of **why** in plain words, its **evidence** (note files,
experiment issues as `#1102`, a doc's path or a task), and **checked**: `read` when a
note compared it with a reference, `built` when only our own docs say, `unknown` when
neither. When unsure, judge lower and say `unknown`. An area's level is not stored: it is
read from its tags. Every note has a `- **Tags:**` line (the last of its title block) and
every board entry a `tags` list of one to three; `node --test tools/work/ontology.test.mjs`
fails on a missing or unknown tag or evidence that is not there. The board's page opens
on these levels (`tools/work/experiments-board.mjs`).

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
| `sound` | every sound made from numbers: the sea, wind, rain, thunder, feet, oars, birds; how game audio is designed, mixed and made to vary | `Scripts/Sound/`, `Scripts/Sound/CLAUDE.md` | procedural audio, game sound design, synthesising water and wind, audio mixing talk |

A run may add a theme when a video shows one missing; it writes it here, in the same
row form, and says so in its note. It may add a tag the same way, in `ontology.json`'s
area, when its video talks of a thing no tag names.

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
