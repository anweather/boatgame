# The towns in the rain (#1110)

Rain that wets a town before your eyes: each stuff in its own way, dry under the caps, puddles where the ground is low, the lamps
doubled in them. Found on the kit bench with the game's own shader; in the game's includes behind **`-towns-in-the-rain`, off**.
No Unity has compiled or drawn any of it.

**The film, 15 s: first drops to a full shower in the market at dusk, `market-shower-comes.mp4`.** The drops fall at their own pace,
the wetting 16 times as fast. The people do not move.

| Weather | In the caps | The same eye, a dry noon |
|---|---|---|
| Rain at dusk, the market | `market-shower.jpg` | `market-dry-noon.jpg` |
| Just after, a low sun, Stem Street | `street-after.jpg` | `street-dry-noon.jpg` |
| Sea fog, the quay | `quay-fog.jpg` | `quay-dry-noon.jpg` |
| A downpour at night, the Crawl | `lane-downpour.jpg` | `lane-dry-noon.jpg` |

The best two elsewhere: the stilts `stilt-market-shower.jpg`, `stilt-quay-after.jpg`; the home village `home-fire-shower.jpg`, `home-dock-after.jpg`.
All again: `node tools/kit-bench/scenes.mjs docs/design/studies/towns-in-the-rain/views.json <folder>`; the film:
`node tools/kit-bench/shower.mjs <the same views.json> <folder> --part 1/12` to `12/12`, then `--join`.

## Told by the stuff

`WetStuff` holds the numbers, `KitWetLooks` says which stuff each look is (every look has one, tested). They ride in URP's two clear coat
slots of the material, which the kit does not use, so a material gains no property and batching should not change.

| Stuff | Porous | Smooth when wet | | Stuff | Porous | Smooth when wet |
|---|---|---|---|---|---|---|
| thatch | 0.75 | 0.36 | | rope | 0.85 | 0.3 |
| reed, matting | 0.62 | 0.44 | | leaf | 0.1 | 0.78 |
| raw wood | 0.8 | 0.66 | | mushroom skin | 0.14 | 0.88 |
| tarred, oiled wood | 0.12 | 0.82 | | mushroom flesh | 0.5 | 0.6 |
| stone | 0.38 | 0.84 | | earth | 0.95 | 0.62 |
| tile | 0.24 | 0.88 | | sand | 0.9 | 0.48 |
| plaster | 0.6 | 0.5 | | shell, glass | 0.04 | 0.92 |
| cloth | 0.9 | 0.26 | | skin | 0.08 | 0.72 |

- **Only under the open sky:** the town's depth seen once from the rain's own side (its slant with the wind). Five reads give a soft, ragged
  edge, darker along the drip line. A slanted rain reaches metres in under a cap 30 m up, which is why the market gets wet at all.
- **Puddles and runnels** (`WetGround`): the ground's heights with small worn dips, each hollow filled to its lip, the spill followed
  downhill. The caps lie on a slope: 9% in the market, 16% on Stem Street. A smooth slope that steep holds no water, so the dips grow with the slope
  up to 13% and are gone by 20%. They are not in the ground's mesh: they say where water would gather, no more.
- **The mirror** (`WetMirror.shader`), one step over the picture: a wet pixel follows its ray up through the depth picture and takes the colour it
  meets. Past the picture's edge it takes the sky, or a cap's dark underside, and the lamps by their places.

| Way to mirror | Holds at eye height? | Kept |
|---|---|---|
| The lamps by their places, no picture read | yes, also for lamps above the picture's edge; never a cap or a person | yes, on all that is wet |
| The picture and its depth (the sea already asks URP for both) | caps, people, windows, sharp; loses what is off the screen | yes, puddles, wet ways, level boards |
| A second drawing upside down (the bench's own water) | the truest, but the town drawn twice, and one height only: this town slopes | no |

## How it comes and goes

`WetWeather`: in whole steps of 10 s of the game's clock from the weather's own rain, begun dry five hours back (the longest a puddle lasts is 4.5), so one who joins late works
out the same numbers as one who was there (tested). In full rain: spots join in about 40 s, all is soaked in 3 minutes, puddles full in 4. After it: the film
runs off in 3 to 7 minutes, the stuffs dry in 15 (full sun and a fresh wind) to 100 minutes (a calm night), the smooth and high first, the puddles last. Steam is soak times sun.

## The rounds

1. The lamp's streak worked at once; its noise showed as bricks, no puddle anywhere, rain smeared in arcs in mid picture.
2. Hollows that hold on a slope; puddles mirror the street. Beside photographs: too brown, too pale, too even.
3. Darker earth, less lit air, the glow moss no longer a floodlight. Close up: fine stripes from the mirror's own dither.
4. A small blur in place of the dither; children, steam, the stilts and the home village.
5. A lane truly open to the rain, fog that thins upward, boards that mirror; then rings that no longer scribble black, lamps shining through the mirror.

Held against (looked at, not kept): [a wet close in Edinburgh](https://www.pakutaso.com/en/20160825229post-8689.html),
[a rainy pavement at night](https://www.pakutaso.com/en/20240708193post-51698.html), [Tsumago's lamps in a puddle](https://www.pakutaso.com/en/20250214050post-53862.html).

## What still looks wrong

- **The queen cap is not in the fog picture:** from every place tried on the quay the nearer caps hide her. They are the shadows above.
- Wet ways are still paler and browner than the photographs' near black.
- What the picture does not show, the mirror cannot: a cap's reflection fades toward the picture's edges, and may swim as the eye turns. Only a still eye was tried.
- The wet edge under a cap reads as a line from some eyes. Steam is faint. Feet leave no prints and carry no water in under the caps.
- In the film the child is in the puddle before there is one.
- The falling drops, the drips off the rims, the people and the lamps' light on walls are the bench's stand-ins.

## What it costs

- **Instructions, as compiled, all branches counted:** the kit's pixel 5,028 before, 7,070 now, and 12 more texture reads written; the mirror step 2,451 and 66 reads
  written, looped up to 30 times where there is water. Switched off, the kit pays one test a pixel.
- **Textures:** the rain's roof 4096 x 4096 depth (64 MB at 32 bits; 2048 at 16 bits, 8 MB, is the first thing to try) and the wet ground 640 x 640 (6.6 MB in floats, 3.3 in halves), each once a town.
- **A picture's time** at 1600 x 900 on this machine's processor (lavapipe, no graphics card): 1.4 to 1.5 s dry, 1.6 s wet. Runs differ by 0.1 to 0.2 s, so all that can be
  said is about a tenth more, no more than that spread. **Not a graphics card's cost.**
- **A small machine leaves out,** in this order: the mirror on wet ways and boards, the lit air, the puddles' picture (the lamps by their places stay), rings and splashes. Last the darkening: it is what says "wet".

## What a builder with Unity does next

1. Compile; `Kit.shader` and `Hidden/Boat/Wet Mirror` first. Look at a town with the switch off: nothing may differ.
2. Hand a town in while `RainyTowns.On`: `WetGround.Of` its heights and `TownRain.Picture`; a depth camera from the rain's side, once; `TownRain.Lay`, `Lamps`, and `Now` each frame,
   with `WetWeather.At` (1,800 steps once, then one each 10 s: `Stepped`) fed by the weather at the town (`WeatherHere.Past` for times gone). `TownRain.cs` is written, called by nobody but `KitDrawn` for the stuffs.
3. Add the mirror's renderer feature, as `ToneCurveFeature` is, after what is solid, only while a town is wet.
4. The game's ground is another shader: call `KitWetAt` in `TestGroundSurface.hlsl` too (the bench draws the ground with the kit's).
5. Give the town its lamps and the shade under the caps (`../city-from-ground/quarters/cap/README.md`); send people under cover (#149's rain does).
6. Measure on the PC and the Mac; walk with the eye turning.
7. **For the curator:** the switch is registered without its experiment's number, as `-ship-made` is, for the lint then asks for a tidy-up issue and none is open for this.
