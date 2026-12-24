# The places by ear (`-ears`)

Can a player tell with shut eyes where they stand: in a lane, in a hut, under trees, on a hilltop, behind a hill, under
an arch? Eight short walks, each heard three ways (`hear.json` says where one stands and what to listen for):

- **now:** what the game plays today, with no switch;
- **before:** the same places with the sounds from recordings (`-sound-2 -sound-3`), placed as today;
- **new:** `-ears`, for headphones; one walk also as for speakers (`-ears speakers`).

Nobody has heard them: they were made and measured by an agent, which cannot hear. All are at -23 LUFS, so how loud one
file is beside another says nothing; how loud a place is beside the next in the same file does. The places are built of
boxes and smooth hills (`core/SoundRender/PlacesByEar.cs`), not the game's islands and towns; the sums that turn a place
into sound are the game's own.

```
node tools/sound/sound.mjs parts docs/research/sound/places.json     # the banks (recordings in ../sound-refs/raw), then the first line of PlacePieces.cs by hand
dotnet core/SoundRender/bin/Release/net8.0/soundrender.dll places <folder> <banks as WAV> <place banks as WAV> [only=<id>]
python3 tools/sound/places.py docs/design/studies/places-by-ear/stretches.json <folder> docs/design/studies/places-by-ear/numbers.json
```

`numbers.json`: each stretch's loudness, the share of it over 2 kHz, left over right, and how alike the two ears are
(1: the same in both, a sound inside the head).

| Where | before, dB | new, dB | before, alike | new, alike |
|---|---|---|---|---|
| on the quay | -30.1 | -29.9 | 1.0 | 0.63 |
| in the lane | -30.0 | -33.6 | 1.0 | 0.42 |
| in the hall | -29.8 | -44.8 | 0.48 | 0.88 |
| the beach | -30.6 | -29.7 | 1.0 | 0.49 |
| the top | -29.6 | -32.1 | 0.81 | 0.42 |
| behind the hill | -30.9 | -36.1 | 1.0 | 0.67 |
| among the palms | -30.5 | -30.6 | 1.0 | 0.39 |
| in the wood | -30.5 | -28.7 | 0.96 | 0.08 |
| inside, rain | -31.1 | -35.6 | 1.0 | 0.56 |
| outside, rain on a hat | -25.7 | -27.7 | 1.0 | 0.39 |
| standing under it | -29.4 | -32.7 | 0.8 | 0.52 |
