# The light on the land (`Boat.Light`)

How lamps, fires, a low sun and a sky seen through leaves light what stands on the ground (#1788, out of the base), as sums and as the
shader includes that hold the same sums. The sun, the sky and the air are not here; they write what these read.

- **Faces:** `EmberBook` (how far the fires near the eye have burnt down, told by whoever knows, for the kit's coals), `FireLights` (a fire holds a slot), `GroundLampsLit.Hang` (whoever hangs a lamp names it once), `IndoorLight`, `CanopyLight`, `LowSunLight` and `LeafLightShown` (the sky writes them).
- **May reference:** `Boat.World`, nothing else.
- **Shaders:** `Shaders/KitIndoors.hlsl` (the rooms' light, which the material library's `Kit.shader` reaches by a relative include); `Shaders/LampHeld.hlsl` (459: a fire's or a lamp's
  light close by rises only slowly past a strength, so nothing beside one is burnt to white; every shader that adds a lamp asks it); `Shaders/FireLight.hlsl` (X32, `FireLights`: up to `Slots`, 8, fires' light on
  the ground, its grass and the smoke; the ground reads no light of Unity's, so whoever hangs a lamp names it once, `GroundLampsLit.Hang(light)`, and the nearest have the slots no fire near needs, as strong as the paving beside is lit,
  `GroundLamps`; in a city hung with `GroundLamps.FittedTo`, so a lawn is seen no brighter than a dark paving beside it); `Shaders/CanopyLight.hlsl` (a town under great caps); `Shaders/GroundShade.hlsl` (X46: the screen's
  ambient occlusion on the ground's and the grass's sky light); `Shaders/SkyOpen.hlsl` (#1536: how open the ground is to the sky); `Shaders/LowSun.hlsl` (#1644); `Shaders/LeafLight.hlsl` and `LeafShadow.hlsl`.
- **Tests:** `core/Tests.Light/`.
- **Prove a change:** `node tools/check/picked.mjs <base> --run`, the lint, `node tools/make/compile.mjs`.
- **Late in the day:** `EveningLight` (#1644, `-evening-light`) is the sums, `LowSunLight` the one writer of what `LowSun.hlsl` reads.
- **A town under caps:** `CanopyLamps` lays its lamps on a grid, `CanopyLight` hands them and the caps to the shaders.
- **The ground's shade (`GroundShade`, X46):** on by default, the occlusion radius 0.8 m; `-no-ground-shade` leaves it
  off to measure it.
- **The light through a leaf (#1122, on since D65):** `-leaf-light [s]` (`LeafLight.cs`, plain, `core/Tests.Light/LeafLightTests.cs`, which also holds the shader's numbers to these;
  `LeafLightShown` writes `_LeafLight` from `Sky`'s true sun). `Shaders/LeafLight.hlsl` is the one file every shader of a leaf includes (`ForestTree`, `Palm` and `PalmStand` by `PalmLeaf.hlsl`,
  `Grass`, `Land` for the meadow past the blades, `Kit` for the flame tree). What it adds is nothing at all looking away from the sun by day. `Shaders/LeafShadow.hlsl` keeps the shadow URP's
  lighting looked up, so a leaf URP lights never reads the shadow map twice: include it before URP's lighting. Why plants were black at dusk: once the sun is down a face turned down gets a tenth of the
  sky's light a face turned up does, and nothing came through; and `_FootLight`, the shade under a wood by day, cut it again. A leaf now takes the sky behind it and `LeafSkyShare`, from the sun 3 degrees up to 2 under.
- **Woods that darken with the sky (565, `-woods-at-dusk`, off):** `WoodsAtDusk` is the switch, `LeafLight.Dusked` the numbers, `_LeafDusk` what `CutLight.hlsl` reads in place of fixed ones, so no shader has a form more. On, a leaf takes at dusk the share of
  the sky it takes in the shade at noon. A cut leaf's numbers are its own; solid leaves are opened by `_LeafLight.w`. Measure: `node tools/ashore-bench/dusk.mjs <folder> --light`; `docs/research/looks/woods-at-dusk/README.md`.
