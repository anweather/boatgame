# The fall at the Evening Door (#1707)

A stream comes over the ring's lip at 118 m, leaps to a shelf, and from an edge at 71 m falls 64 m clear into its own pool behind the bay, 3.8 s for the longest drops.
The wall beside it is the ring's basalt, black with wet and green with moss. One walks in on the bay's side, stands behind the water and goes out by the stream.

- `1` to `4`: from the beach in the morning, at noon and in the evening, and from the bay; before above, now below.
- `5`: beside the pool with the bow, before and now. `6` to `8`: right under it, and behind it at noon and in the evening (now only: before, there was no place to stand).

Drawn by the sea bench: the water's shader, its shapes and the rock's paint are the game's own files; the ground's light, its shadows and the plants are stand-ins.

```sh
dotnet build core/Experiments/E1660Door -c Release
node core/Experiments/E1660Door/run.mjs graft <kept> 0.5 <out> unity/Assets/StreamingAssets/EveningDoor   # a try at the shape, a minute; empty <kept> after each change
node core/Experiments/E1660Door/run.mjs make <kept> 1 <out> unity/Assets/StreamingAssets/EveningDoor      # the whole ring for the game, about 35 minutes
node core/Experiments/E1625/pictures.mjs <pictures> --rock <out> --only coming:fallbeach,coming:fallbay,coming:fallunder,coming:fallbehind,coming:fallfoot,coming:fallbehind@17.5
python3 tools/make/fall-sheets.py <pictures before> <pictures now> docs/design/studies/evening-door/fall
```

How it works and how to give it to another fall: `unity/docs/islands-and-land.md`, "Falling water in strands".
