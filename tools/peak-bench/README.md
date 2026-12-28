# The peak bench: a mountain above the clouds, drawn without Unity

The sea bench's picture (the game's own sea, sky and weather) with an island of 2,600 m in it, and the game's own clouds before land (`CloudsBefore.shader`, `MountainCloud.cs`) over it. It wants what
`../sky-bench/README.md` sets up. What it is for: `docs/design/studies/a-mountain-above-the-clouds/README.md` and `docs/design/studies/clouds-before-land/README.md`.

```sh
node tools/peak-bench/draw.mjs <folder> [--only sea-8,top.dusk] [--part 0/3] [--size 960x540] [--frames 24] [--today]
node tools/peak-bench/real.mjs <folder> [--only sea-8,market.noon,home.night]   # the mountain the game holds (real.json): from a raft, from its market, from home's beach, on its rarer days (rare.cap, rare.banner, rare.nothing), red at evening and with its lamps by night (two.red-evening, two.lamps-at-night)
node tools/peak-bench/off.mjs <the root of a checkout from before>   # with no mountain every shader is the same, byte for byte
node tools/peak-bench/count.mjs [views]                              # the steps and texture reads of the clouds before land
node tools/peak-bench/steady.mjs [views] [degrees a frame] [frames] [folder] [1600x900]   # do the edges hold as the head turns
node tools/peak-bench/climb.mjs [from] [to] [step] [0/3]             # into the cloud and out of it: how far one sees, how bright
node tools/peak-bench/tops.mjs [x] [z] [overcast]                    # how high the game's clouds stand, by weather, with no lid
dotnet run --project core/Experiments/CloudPeak -c Release -- numbers|place|weather|worn|breaks|form <file>
```

- `node tools/peak-bench/low-haze.mjs <folder> [--only peak-50.noon]`: haze that lies low beside haze that does not (#1746): the great mountain, the table mountain, the Evening Door and home from several distances, and the sea from the city above the clouds. `real.mjs` once before it; `HILL_TOOL` names the sleeping hills' tool.
- `views.json`: a view's eye (`PeakViews.cs`; `climb-<height>` stands on the way at that height), hour, weather and field of view. What the mountain wears is the game's own rule for that weather (`cloud-peak clouds`), in a wind of `blows` m/s (7).
- `--today`: the game with no mountain's keyword on: every cloud on the sky behind the land, and from over the clouds' floor `CloudPass.shader`'s Over (`today.hlsl`).
- `before.mjs` runs the game's Trace and Resolve; its Lay is mixed in by `laid.hlsl`, for the bench has no blend state and one sample a pixel: what the game does sample by sample at an edge (ZTest) is not seen here.
- A view takes 30 to 50 s at 1600x900; three side by side on 4 cores. The first after a change to a shader compiles for a minute more: run one alone first.
- Stand-ins: the ground's shading is the sea bench's `land.hlsl`; plants are E1625's; houses, people, boats, basket and wheel are plain shapes. No reflection of the mountain in the sea, no other islands in the view from the top. The ceilings the march
  stops under are not brought down by the lid here, so the counts are a little high.
