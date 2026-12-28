# The air (`Boat.Air`)

The air's sums (R15, R19): the air between the eye and what it sees, the far haze's ring, the atmosphere's tables, the
clouds' shadows as the shaders read them, and the one writer of each into the drawing. It is not the sky's look or the
weather: the sky writes the air's inputs, every shader reads the air through `Air.hlsl`.

- **Faces:** none filled by the game; its sums are read by the far view, the sky, the sea and the shapes.
- **May reference:** `Boat.World`.
- **Shaders:** `Shaders/Air.hlsl` (the haze, the horizon's dip, the world's drop; the one place the fog colour is read, the
  lint), `Shaders/AiredLit.hlsl` (F08: the haze on a lit thing, `AiredOrSceneFog`, Unity's fog only where no air is written; the kit, the sail, the palm, the city's doorways and test ground) and `Shaders/CloudShadow.hlsl`, included by most shaders of the sky, the sea, the far view, the look, the land and life
  by relative path (`../../Air/Shaders/Air.hlsl`). **Tests:** `core/Tests.Air/` (`FarHazeTests`, and `AirTests`, the Editor's too until #1548), and
  its Unity tests in `Tests/`, its own test assembly `Boat.Air.Tests` (R26): `FarHazeShaderTests`.
- **Prove a change:** `picked.mjs --run`, the lint (the far rules: fog colour, dip and drop written once), then the pictures:
  the golden views (`node tools/check/golden.mjs take`, `compare`) and the horizon set's guards (`node tools/check/guards.mjs
  horizon-black horizon-flat horizon-haze horizon-near horizon-block`).
- **Gotchas:** a rename or move of `Air.hlsl` breaks every include of it; a shader that will not compile draws magenta and
  says nothing (ask `ShaderUtil.GetShaderMessages`); a number typed in both the haze and the sky's shaders fails
  the lint (F25: the haze is the sky's own sum, never a copy). **A line changed in `Air.hlsl` makes a build compile some
  500 forms again** (1,425 until 2026-12-24, 47 minutes on the Mac): what one shader alone asks goes in that
  shader's own include, and before a new `multi_compile` line `node tools/measure/shader-forms.mjs --words` says what it
  doubles (`docs/research/looks/look-fewer-shader-forms/README.md`).
- **The atmosphere's tables (`Atmosphere`):** heights in km; the transmittance in Bruneton's parametrisation (fine near
  the horizon), multiple scattering as Hillaire's (eq. 5-10: second-order light from every direction, taken as isotropic,
  summed as a geometric series) over a Fibonacci lattice of directions (fixed, no chance).
- **Haze that lies low (`-low-haze`, on for everybody, #1746; `LowHaze.cs`, `LOW_HAZE`, `_AirLow`):** the haze even up to 100 m, thinning above as the sky's own does, met along the whole line from the eye to the place in one step
  (`AirSeenToward`, `AirSeenAt`). **A new shader that hazes a thing asks `AirSeenAt(where it is)`, not `AirSeen(how far)`**, and has `#pragma multi_compile_fragment _ LOW_HAZE`; `core/Tests.Air/LowHazeTests` holds both and the numbers.
  A build leaves the word out unless made with `build.mjs --low-haze`. Pictures: `node tools/peak-bench/low-haze.mjs`. What it did: `docs/design/studies/haze-that-lies-low/README.md`.
- **The haze looking down (#1503):** the far haze's ring is the horizon's colour on each bearing, so a shape seen steeply below the eye is hazed toward the air's mean colour instead (`HazeToward`: the ring from `RingSteepFrom` below level, the mean by `RingSteepTo`); else from a few km up every bearing's horizon cloud ran down the sea to the point under the eye as a stripe. The skybox under the horizon draws the same.
- **The line as a wide eye sees it (`FarHaze.Widen`, `FarHazeWide`):** each way of the ring carries in its fourth number the light's mean over 31 degrees to each side. What is held to "how bright the sky is there" asks this and not the one bearing: the sea by night was held to its own bearing (`BlueByNight`, #1712), and a far storm's column of rain, two degrees wide, laid a dark stripe from the line to one's feet.
- **The clouds' shadows (`CloudShadow.hlsl`):** `Sky.cs` keeps the picture (how much of the sun gets through the clouds
  to each place round the view, traced toward the sun), `_CloudShadowHere` that share over the view. The scene's sun is
  already dimmed by the cloud over the view, so a place is lit by its own share against the view's (1 the same); past
  the picture's edge, as over the view.
- **The cloud on home's peak, on what stands in it (`PeakCloud.hlsl`, `PeakShape.hlsl`):** a shader that says
  `#define PEAK_CLOUD` before `Air.hlsl` puts the cloud between the eye and the thing on the thing's own colour, by 12
  steps through the cloud's shape in the world; the sky hands its place, noise and light to `Air/PeakCloudShown`, their one
  writer. `PeakCap.shader` draws the cloud only over what is beyond its box, so a new thing on the peak that does not
  say `PEAK_CLOUD` is drawn without any cloud before it. Look at both on the sky bench
  (`tools/sky-bench/cap.hlsl`). Its colour is the cloud's own in that direction:
  `Sky/PeakLights` draws the same march (`Sky/Shaders/PeakCapMarch.hlsl`) each frame into a small picture of all directions
  (`PeakWay.hlsl`, `_PeakLights`), so what is lost in the thick of it cannot be told from it. `-bench-peak-bare` leaves it off, to time it.
- **How much the air catches the clouds' shadows (`Air.RaysCaught`, B414):** the low sun's rays are drawn only as deep as
  the air at the eye is hazy (`RaysInClearAir` in dry fair air, full from `RaysFullFrom`); `AirShown` writes it as
  `_RaysFaded` (one less it, so an unwritten 0 draws them full), read by the sky's `RaysShade`.
- **Doc:** `../../../../docs/sky-and-light.md`, "The air".
