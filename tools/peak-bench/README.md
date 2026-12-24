# The peak bench: a mountain above the clouds, drawn without Unity

The sea bench's picture (the game's own sea, sky and weather) with an island of 2,600 m in it and the clouds in front of it. It wants what
`../sky-bench/README.md` sets up. What it is for and what came of it: `docs/design/studies/a-mountain-above-the-clouds/README.md`.

```sh
node tools/peak-bench/draw.mjs <folder> [--only sea-8,top.dusk] [--part 0/3] [--size 960x540] [--frames 24] [--plain]
node tools/peak-bench/tops.mjs [x] [z] [overcast]     # how high the game's clouds stand, by weather
dotnet run --project core/Experiments/CloudPeak -c Release -- numbers|place|weather|breaks
```

- `views.json`: a view's eye (`PeakViews.cs`), hour, weather, field of view, and `clouds`: the belt, the banner, the lid (0 to 1) and how thick the mist hangs (a metre's
  share). `--plain` leaves belt, banner, lid and mist out: today's sky, still cut by the land.
- `patched.mjs` puts the mountain into a **copy** of the sky's shaders (`peak.hlsl` and a list of small replacements; a test fails when one no longer fits). The game's are never written.
- `over.hlsl` runs the sky's own march once more for each pixel of land or sea, stopped where that stands.
- A view takes 45 to 110 s at 960x540; three `--part`s side by side on 4 cores. The first of all compiles the shaders alone (30 s more).
- Stand-ins: the ground's shading is the sea bench's `land.hlsl`; plants are E1625's; houses, people, boats, basket and wheel are plain shapes. No rain, no reflection of the
  mountain in the sea, no shadow of it on the cloud, no other islands in the view from the top.
