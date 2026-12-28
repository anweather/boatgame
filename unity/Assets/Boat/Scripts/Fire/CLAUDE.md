# The fire (`Boat.Fire`)

What every fire in the game is made of (#1788, out of the base), so that the land, the boats, the valley isle and the towns burn alike.
The light a fire throws is `../Light/`; what burns and how it spreads is the patches' and the valley's chemistry.

- **Faces:** `FireLooks` (the flame's and the smoke's shaders, which the village hands in and any fire asks for).
- **May reference:** `Boat.World`, nothing else.
- **Shaders:** none; the flame's own are the land's.
- **Tests:** `core/Tests.Fire/`.
- **Prove a change:** `node tools/check/picked.mjs <base> --run`, the lint, `node tools/make/compile.mjs`.
- **How it begins and is laid:** `FirstFire` (#1742: smoke, glow, flame and light by the seconds since somebody bent to it), `HearthFlames` (#1709, `-soft-flames`: a hearth as one sum of the
  moment), `SmokeOrder` (where near smoke hands over to far).
- **The fire's shared sums:** `FireHeat` (X36, X41: a heat 0..1 as a colour and a brightness; `Light` the linear light a
  glow is judged on), `FlameLife` (X34: a flame born whole and only shrinking as it rises), `FireOption` (the
  game's one fire, X40's B, the baked flipbook; the others and `-fire` went with R39), `FireLights` (X32: the slots of `FireLight.hlsl`), `FireLooks`.
