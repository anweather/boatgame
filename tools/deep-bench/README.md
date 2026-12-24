# The deep bench: the city under the sea by the game's shaders, without Unity

What the game would hand the card at each of the ten eyes (`DeepEyes`, `DeepPicked`, `DeepFolk`, by `core/Islands deep-bench`), drawn by `City/Game/Shaders/Deep*` as they
stand, in the sky's own light, on the sky bench's software driver (`../sky-bench/README.md` says what to install).

```
dotnet build core/Islands -c Release
dotnet core/Islands/bin/Release/net8.0/islands.dll deep-keep <the-deep.town>     # half a minute
node tools/deep-page/make.mjs && node tools/deep-page/folk.mjs <the-deep.folk>   # the people, beside it and of the same name
node tools/deep-bench/bench.mjs <the-deep.town> <folder> --eyes 3,9              # --hour 22.5, --size 1280x720, --fine 2 for smooth edges
python3 tools/deep-bench/beside.py <folder> docs/design/studies/city-from-ground/quarters/deep <out.jpg>
dotnet core/Islands/bin/Release/net8.0/islands.dll deep-cost <the-deep.town>     # triangles and draws at the dearest eyes
```

Build the core again after changing C#; a shader is compiled anew by itself. Without the people's file nobody is there.

**Not as in Unity:** one shadow picture 50 m wide in place of the cascades, no bloom, no smoothing over time, and the sea's face as the veil draws it, for no sea is drawn. `waves.gz` is the sea's
small waves at one moment, from the sea bench.
