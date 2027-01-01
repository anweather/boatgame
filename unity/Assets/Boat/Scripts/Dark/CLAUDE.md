# The dark places (`Boat.Dark`)

A cave, a hold, a shut room as dark as it is (`-dark-places`, `-hollow`, `-hollow-ways`): the light laid into it once, the box it is kept in, the eye that opens to it,
the lamps in hands and the sun's beam through a hole. Out of the base as `docs/work/reviews/base-2026-12-27.md` asks; how it works and is judged: `unity/docs/dark-places.md`.

- **Faces:** `DarkPlaces.Give` and `Take` (whoever makes a dark place gives its box of light), `DarkPlaces.InHand` (a torch in a hand), `DarkPlaces.Now` (what the eye is in; the sky writes the light outside into it).
- **May reference:** `Boat.World` and, by its shaders, the air's (`../Air/Shaders/Air.hlsl`).
- **Shaders:** `Shaders/DarkPlaces.hlsl` (the box read at a pixel, under `DARK_PLACES`; the kit's, the cliffs', the crowd's and the caves' shaders include it), `DarkBeam.shader`, `StillWater.shader`.
- **Tests:** `core/Tests.Dark/`.
- **Prove a change:** `node tools/check/picked.mjs <base> --run`, the lint, `node tools/check/unity-compile.mjs --shaders Dark`.
- **What is what:** `LaidLight` lays the light (`RayTree` what a line meets, `LaidSum` a corner's lamps, `LaidSoft` evens it, `LaidCorner` its sixteen bytes), `DarkBox` keeps it for what moves, `DarkAsk` is what a box is laid from, `DarkBoxKept` a box in a file with the mark a test holds it by (who keeps them: `LandPlan/LightKept`, `Boats/ShipMadeDark`), `DarkRoom` is a room from its house's numbers,
  `EyeOpens`, `HandLamps`, `SunBeam`; `DarkPlacesShown` hands the nearest place to the shaders and alone writes the word `DARK_PLACES`.
