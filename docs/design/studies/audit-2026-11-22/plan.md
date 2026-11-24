# Plan: the far view from the world, and checks that look at the game

From the audit of 2026-11-22 (`report.md`). Written for the curator to cut into tasks; nothing here is in the
backlog yet.

## The rule this plan builds

**The sea and the horizon are worked out from the world, never from what the camera has already drawn.**

Today the sea reads the screen for three things (`Sea.shader`, 16 lines):

| Read | What it is for | In this plan |
|---|---|---|
| The horizon copy (`Sea.shader:408-437`) | the far sea's colour, copied from a strip the sky paints | **removed** |
| Things reflected in the water, found on the screen (`Sea.shader:310-349`, and the far sea at `:749-756`) | islands, boats, players mirrored in the sea | **removed**, replaced by reflections from the world |
| Seeing through the water (the hull, the seabed, the reef under the surface) | looking down into shallow water | **kept**, near water only, behind one named boundary |

The third is not a reflection and has no world-only answer that is cheap. It stays, fenced: only the near-water
part of the sea may read the screen, and a lint rule holds that.

## Stage 0: see before changing (one batch)

Nothing structural is safe until the built game's picture can be checked. This comes first.

| # | Task | Size | Done when |
|---|---|---|---|
| 0.1 | **The build writes its own pictures.** One switch (`-views <file> <folder>`) goes to each view in a list and saves a picture, as the bench already goes to each view. A view is a place, a height, a look, an hour, a weather, a detail level, and a layer flag (all, far only, near only) | M | the 24 golden views and the horizon set below come out of a build, twice, and the two takes agree within the golden limits |
| 0.2 | **The horizon set.** 8 hours by 5 weathers at deck height; 6 heights (2, 15, 60, 500, 3,000, 8,000 m) level and looking down; 4 below the surface as a swimmer; 4 with a near thing (player, palm, sail, mast) and a rocking camera; the lower detail level for ten of them. About 80 pictures | S | listed in one views file; taken from the build in under 10 minutes |
| 0.3 | **Four horizon rules as guards**, measured on those pictures: never black, never flat, the sea meets the haze (a limit on the step across the line, day and night), the same with and without a near thing | M | each fails today on at least one picture (flying at 250 m and above will fail three of them; the audit's pictures show it), and the failing pictures are kept |
| 0.4 | **You approve a first golden set**, faults and all, each fault noted beside its picture | you, 30 min | `docs/golden/` exists; `golden.mjs compare` can fail |
| 0.5 | **The empty checks can fail.** Two players "agree" compares the two reports' numbers, not that both exist. Frame rate is held against a fixed line per view, set from today, not against last night | S | a tampered report fails; a view 10% under its line fails |

## Stage 1: one owner of the far field

The far field is everything beyond the middle band, in every direction. It lives in `Air`, `AirInPlay` and
`Air.hlsl`, which already own how much haze. Each task below removes a special case; none adds one.

| # | Task | Size | Removes | Done when |
|---|---|---|---|---|
| 1.1 | **`FarHaze(direction)`: the haze colour by bearing, as data.** Once a frame the sky's own haze sums fill a small ring of colours by bearing. One function reads it, in C# and in the shader, held equal by a core test | M | seven separate sources of "the far colour" | the function equals the sky's colour just over the horizon at 16 bearings and 8 hours, in `dotnet test core` |
| 1.2 | **One `HorizonDip()`** and one eye-height floor | S | three copies with different floors | lint finds the sum once |
| 1.3 | **The sky fills under the horizon with `FarHaze`**, not a dark fill | S | the fill that showed as black, then grey, wave shapes; the `_SeaHidesBelow` speed-up | "never black" passes with the sea switched off |
| 1.4 | **The sea is bent by the world's shape**, out to the true horizon for the eye's height. The bend is a parameter: the sea asks the world's shape (`IWorldShape`, which already has a round world and a flat one, and the radius dial `worldRadiusKm`) how far the surface drops at a distance, and never assumes a sphere, so an oddly shaped world later is a new shape and not a new sea. Its far edge is hazed by its own distance with `FarHaze`, like everything else | L, split in two: the mesh, its reach and the bend; the shader's far branch | the flat-sea gap, the 100% copy above the line, the fall-back grey behind near things | the horizon rules pass at radius 600, 2,000 and 6,371 km and flat, from 2 m to 500 m up; the sea's far branch reads no screen picture; lint finds the bend's sum in one place |
| 1.5 | **The far sea out of the near sea's shader**, into its own include: far whitecaps, haze, glitter | M | the 38-commit function that every water task edits | a change to the far include moves no near-only picture, and the reverse |
| 1.6 | **One fog law.** Boats, players, palms and sails take their air from `Air.hlsl` | M | Unity's fog on near things, which agrees with ours only at 1.5 km | a white pole at 100 m, 1 km and 5 km matches the land beside it within the golden limit |
| 1.7 | **Far whitecaps only where a wave is drawn** | S | foam on waves you cannot see (B193's cause) | your eye, once, on the whitecaps view |

Order: 1.1, 1.2, then 1.3, then 1.4, then the rest in any order. After 1.4 reopen the black gaps in the waves
(B192) and the muddy horizon (B239) as "check they are gone", against the Stage 0 guards.

## Stage 2: reflections from the world

| # | Task | Size | Done when |
|---|---|---|---|
| 2.1 | **The sky's reflection from the sky itself.** The sea asks the sky function (or its probe, which is already world-made) for the reflected direction; clouds, sun, moon and stars included. The probe gets the cloud pass it lacks today | M | the glass sea at night mirrors the stars (the golden view), with the screen read gone |
| 2.2 | **The far field's reflection.** Far islands and storms mirrored from the far field's own shapes, in the same sum that draws them | M | an island 3 km off on glass water has its reflection; turning the camera does not change it |
| 2.3 | **Near things mirrored from the world, then smeared by the waves.** A second view of the world, mirrored in the sea's level, drawn small (a quarter size), holding only things in the middle band near water: docks, rafts and ships, players, animals, shore palms and huts. The sea reads it at a spot pushed by each wave's tilt and blurred more the rougher the water and the further off, so on glass it is a mirror, in a breeze a long smear toward the eye, in a fresh wind only a dark streak. Skipped when no water near a thing is in view, and at the lower detail level | M, with one S after for tuning the smear by eye | a dock, a raft, another player and a bird over the water each reflect on glass water and smear at wind level 2; a thing off the screen's edge still reflects (it cannot today); turning the camera does not change a reflection; the bench's sea views lose under 5% |
| 2.4 | **Take out the on-screen reflection search** and fence the one screen read left | S | lint: the screen's colour and depth pictures are named only in the near-water include; the "same with a near thing" guard passes with a player, a palm, a sail and a mast |

2.3 is the costly one and is the decision below. Without it, near things simply do not reflect, which on any sea
but glass nobody will see.

## Stage 3: one plan for detail at a distance

| # | Task | Size | Done when |
|---|---|---|---|
| 3.1 | **The bands table** in the core: near (to 30 m), middle (to 2 km), far (to the horizon), sky (every direction). One function for distance: from the eye, in 3D. A second, named apart, for "where the player is" where the rules of play need it | M | `dotnet test core`; lint fails a new direct read of the camera's place outside the table |
| 3.2 | **Move in what is seen wrong today:** the sea's reach, the island hand-over (with a fade and slack), palms and plants, the camera's far limit, clouds seen from above | M each, four tasks | flying straight up over the home island shows no hard pop in a film; the horizon set's height pictures pass |
| 3.3 | **The underwater look follows the eye**, not the swimmer's state | S | the four below-surface pictures pass "never flat" |
| 3.4 | **A budget per band** in the bench: triangles, draw calls and milliseconds, each with a line | M | the bench prints them; a band over its line fails |
| 3.5 | **Bench views for what is unmeasured:** three players, flying fast and low over the forest, a dive, a storm arriving | S | in the plain run |

Sound, physics sleep, wet sand and footprints stay as they are until diving is built.

## Stage 4: how the work is done

Rules, each a line in `docs/backlog/README.md` and, where it can be, a check:

1. **Seen wrong first.** A playtest fault is reproduced, in a build, before its fix is done. Not reproduced means
   blocked with what was tried, never done.
2. **A look measure fails on the old code first.** The log gives the number before and after.
3. **Each task names its layer** (near, middle, far, sky) in its spec. Each folder and shader carries its layer in
   one small file; a tool lists the layers a branch touches and the checks for them. A "far" task whose diff
   touches "near" stops.
4. **One writer per shader global**, held by lint.
5. **"Not proved" lines become tasks or are struck by you** at the end of each batch.
6. **Sea and sky specs carry a number with a limit and the tool that reads it**, as they did up to 11-18.
7. **A release step:** build, then the guards, the golden views and the horizon set on that build, then tag.
8. **The scripted run's answers move only with the curator's say**, not in the task that moved them.
9. **The two guards that fail by chance** are fixed or dropped before anything else is added to the set (already
   B258 and T51).

## Order and size

| Stage | Tasks | Rough builder time | Can run beside |
|---|---|---|---|
| 0 See first | 4 and your half hour | one batch | nothing in sea or sky |
| 1 Far field | 8 | three to four batches | land, boats, play |
| 2 Reflections | 4 | two batches | land, boats, play |
| 3 Distance | 9 | three batches, after Stage 1 | Stage 2 |
| 4 Process | rules now; the layer tool one S task | with Stage 0 | everything |

No new sea or sky look is taken on until Stage 1 is done. Land, boats and play go on.

## Decided (the user, 2026-11-22)

1. **The sea is bent**, by a parameter from the world's shape and radius, so odd-shaped worlds are possible later
   (task 1.4).
2. **Docks, rafts, players and animals reflect**, from the world, smeared by the waves (task 2.3).
3. **Seeing through the water stays a screen read**, fenced to near water.
4. **Flying looks right to 500 m in the first pass.** Above that, up to 8 km and beyond, the view changes to a
   simpler level of detail made for height; that is a later task on the bands table (Stage 3), not part of Stage 1.

## Still open: how far the horizon is

The radius is already only a matter of the drawing. The boats and waves are flat, and the world you sail is its own
size (it wraps at 240 km), so a further horizon does not make a bigger world. It was set to 600 km so that a low
island is found by sailing and not seen from the start (B181).

| Radius | Horizon from the deck (eye 2 m) | A low island's palm tops (10 m) rise at | A 150 m hill rises at |
|---|---|---|---|
| 600 km (today) | 1.5 km | 5 km | 15 km |
| 1,000 km | 2.0 km | 6.5 km | 19 km |
| 2,000 km (suggested) | 2.8 km | 9 km | 27 km |
| 4,000 km | 4.0 km | 13 km | 39 km |
| 6,371 km (the earth) | 5.0 km | 16 km | 49 km |

Islands stand at least 2.5 km of open sea apart. At 2,000 km the horizon is twice as far as today, the curve is
still plain to see, and a low island is still under the horizon until you are within about 9 km.

**Task 0.6 (S), in Stage 0:** the horizon set's deck and mast views taken at 600, 1,000, 2,000, 4,000 and 6,371 km,
laid side by side for you to choose by eye. Stage 1 is built to work at any of them.
