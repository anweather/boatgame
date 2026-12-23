# The sea's pictures without Unity

**The answer: yes, for the sea's colour, its waves' shape, its shine and its foam.** `Sea.shader`'s own
pass, `SmallWaves.compute` and `SeaFoam.compute` compile as they stand and draw on a Linux machine with no graphics card, over the sky bench's sky, from the game's plain code alone. The tool:
`tools/sea-bench/` (its README says how).

## The numbers

The golden views' own sums (`tools/check/golden.py`: CIE76 colour difference a pixel on a picture 320 wide; the golden views
call a region moved past a mean of 3.5 or a 95th percentile of 14), the sea part only, against the PC's kept pictures:

| View | Hour, weather | Mean a pixel | 95th percentile | The sea's colour (L, a, b): kept, ours |
|---|---|---|---|---|
| `horizon-noon` | 12, a light wind | 0.87 | 1.7 | 44.4 -4.6 -11.2, 44.6 -4.6 -11.0 |
| `whitecaps` | 11, a gale's wind | 3.32 | 10.7 | 50.6 -5.8 -5.2, 50.7 -5.6 -5.3 |
| `low-sun` | 17.5, into the sun | 3.46 | 11.9 | 17.8 -1.2 -2.3, 20.6 -1.3 -1.4 |
| `grey-day` | 11, overcast | 1.84 | 2.6 | 20.0 -1.0 -10.7, 21.6 -1.0 -10.9 |
| `horizon-sunset` | 17.9 | 2.37 | 3.4 | 16.9 2.8 1.0, 18.7 2.8 0.2 |
| `storm-edge` | 14, a storm 6 km off | 5.90 | 9.5 | 26.2 -1.3 -11.6, 31.5 -3.0 -10.1 |

Five of the six are inside the golden views' own limits; `storm-edge` is not (its mean).

The island and the person of a kept picture are not drawn; the person's box is left out of the sums, an island's mirror
in the water is not. `horizon-noon.jpg`, `whitecaps.jpg` and the rest here are the kept picture, ours, and where the sea
differs (red is more). `look-noon.jpg`, `look-low.jpg`, `look-overcast.jpg` and `look-gale.jpg` are ours alone: from a deck
1.7 m up, a fair wind at noon, a low sun, a heavy overcast, a gale.

The foam, held against the running game's own count (`tools/measure/sea/foam.cs`, the numbers in
`unity/docs/sea-and-waves.md`: the share of the 512 m square that is thin foam or more after 45 s in a held wind):

| The sea | In the game | Ours |
|---|---|---|
| wind level 2 | 1.4% | 1.2% |
| wind level 3 | 3.2% | 3.2% |
| wind level 4 | 9.4% | 9.4% |
| `storm-edge`'s sea after its minute | 4.7%, thick 0.4% | 4.0%, thick 0.5% |

## What it can judge

- **Colour: yes.** The water's own colour, the sky's light on it and the haze at the line. By day it is the kept picture's to half a
  unit; under cloud and in a low sun ours is 1.6 to 2.8 lightness (of 100) brighter, so judge a dim sea against another of ours.
- **Shape: yes.** The same crests stand in the same places as in the kept pictures, so a change to the waves shows.
- **Shine: yes.** The low sun's glitter has its width, length and broken edge; the sky lies in the water as it does in Unity.
- **Foam: yes.** Whitecaps, the lace behind them and their share of the sea are the running game's.

## What differs, and why

- **How long a kept picture's foam spread.** The golden views lay foam for 90 steps on a sea standing still, then hold for three
  seconds, in which every frame still spreads it a little (`SeaFoam.compute` spreads with no time passing) and the 16-bit
  picture it is kept in rounds a little of it away. How many frames that was depends on the PC and is not written down: 1000 is
  used here for every view, fitted on `whitecaps` (700 is too much foam, 1500 too little; with 1000 the sea's spread of light and its white
  are the kept picture's). With none, `horizon-noon` has a white patch the kept picture has not.
- **`storm-edge`'s kept picture** is from before T65 changed how a storm view's foam is laid (2026-12-22, four hours after it was
  taken), so it is held against the older way.
- **The low sun's path** (`low-sun`): the same glitter in the same places, ours brighter down its middle, the water beside it a
  little. The kept picture has the island between the eye and the sun, its mirror on the water and a roll of cloud over it, none of
  them drawn here; which of them it is, or whether the sun's strength differs, was not told apart.
- **The storm's shadow** (`storm-edge`): the water's light is too strong; with the sun at a fifth of its strength the difference
  falls to 2.6. So the eye likely stood in a cloud's shadow there. In our map of the shadows the storm's edge is 200 to
  400 m from the eye: near enough for a small difference in the clouds to move it over the eye, which one was not found.
- **Dusk** (`horizon-sunset`): the kept picture is darker all over, its sky by as much as its sea. The eye taking the village
  fire's light (`Sky.FireDim`) would do that; it is not worked out here, and that it is the cause is not proved.
- **A held sky** (`grey-day`): its patches of cloud use Perlin's noise in place of Unity's, so its clouds stand elsewhere and
  the sky's light on the sea is a little brighter.
- Edges are one sample a pixel (the game's four): crests against the sky are stepped.

## Left out

The glow round what is past white, spray, rain, the wind's lines, wakes, boats, islands, surf and the wet sand, the bed seen
through shallow water, the first trip's squall, lightning, fires' light on the water, the ice, the view from under the water. At
night the stars and the moon are not set, so night is not to be judged.

## What only a running game knows

| What the shader reads | Used here | How sure |
|---|---|---|
| `_SeaFoamTex`, `_SeaFoamRect` | the foam made by the game's compute, laid from nothing over the seconds before | sure of the sums; the play before that and the frames a second (each step spreads the foam once; ours 0.1 s) are chosen |
| the frames a golden view holds for | 1000 | a guess fitted to one kept picture |
| `Sky.FireDim` (in the light, the sky and the haze) | 1: no fire near | right by day; too bright at dusk near a village's fire |
| `_BenchProbe` (URP's reflection probe of the sky) | the sky's shader six ways, gathered through GGX | sure of the sky; Unity's own gathering is not published, ours is the usual sum |
| `unity_SHAr` to `unity_SHC` (the sky's light) | `SkyAmbient.compute`'s sum over the same six pictures, said again in `lib.mjs` | sure |
| `_MainLightColor`, `_MainLightPosition` | `Sky.cs`'s sums said again | sure for the day |
| the main light's shadow on the water | none | right with nothing near; a boat's or island's shade is missing |
| `_SeaDriftA/B/C`, `_SeaStreakA/B`'s run | not drifted: a session's first moment | a guess; it moves the small ripples' pattern, not its look |
| `_CameraOpaqueTexture`, `_CameraDepthTexture` | the sky alone, nothing solid | sure for deep open water |
| `_SeaBed`, `_SeaShoreWay`, `_SeaBedRect`, `_SeaBedShown`, `_SeaSurf`, `_SeaSurfPhase`, `_SeaSurfWash` | none: deep water, no surf | sure far from land; near an island the surf and its shelter are missing |
| `_CloudShadowTex`, `_CloudShadowRect`, `_CloudShadowHere` | the game's own shadow pass, the value over the eye read from it | sure, but at a shadow's edge (`storm-edge`) |
| `_CloudRegion`, `_CloudRegion2`, `_SeaStorms`, their rects | the seed's weather baked by the game's code | sure; a held sky's patches are near, not the same |
| `_FarHaze`, `unity_FogColor` | the game's own pass for the line, its mean | sure |
| `_Air`, `_FogLook`, `_StormMurk`, `_WorldShape`, `_StormGrade` | `Air`, `Fog`, `WorldShapes` and `Sky`'s sums | sure |
| `_SeaCalm`, `_SeaCalmBy`, `_SeaCalmWay` | `CalmWater`'s sum said again | fairly sure; no kept picture shows a calm |
| `_SeaBreeze4`, `_SeaBreezeWay4` | `Sky.BreezeWater`'s sum said again | sure: without it the noon sea was 1.5 lightness too bright |
| `_SeaPools`, `_SeaPoolsMore`, `_SeaPoolCount` | `WhirlpoolWaters` | sure; none was in view |
| `_SeaRing...` (rogue waves, the meteor's ring), `_SeaSquall`, `_SeaSquallWay` | none | right when there is none |
| `_WakeTex`, `_WakeBurst`, `_WakeRect`, `_WakeTexel` | none | right with no boat |
| `_SeaFlashAt`, `_SeaFarFlash`, `_FireAt`, `_FireColor`, `_IceWall`, `_SeaKeptOut...`, `_SeaUnder`, `_UnderColor`, `_UnderSun`, `_UnderGlow` | none | right with no lightning, fire, ice or hull and the eye over the water |
| `_Night`, `_NightGlow`, `_StarTurn...`, `_PoleStar`, `_StarPointer...` | `_Night` from the sun; the rest none | right by day, wrong at night |

Everything else the pass reads is the waves' own (`SeaPublished`) or the material's, sure.

## Seconds a picture

On 4 cores, 1280 by 720, no graphics card:

| | Seconds |
|---|---|
| a look with 20 s of foam laid | 50 |
| the same at the same place, hour and sky, the sky kept, a number of the sea's changed | 33 |
| for colour, shape and shine alone (`--foam held`), the sky made new | 30 |
| the same, the sky kept | 14 |
| after a shader changes | 5 more, for the compiler |
| the first on a machine | about 45 more, for the two .NET builds |

A foam step costs 0.1 s, so `--foam-seconds` sets most of it.

## What a builder with Unity must still give it

- The number of frames a golden view holds for (a line from `ViewTaker` would do), and `Sky.FireDim` at `horizon-sunset`.
- `storm-edge` taken again: its kept picture is older than its foam.
- A dump of the reflection probe and the sky's nine light numbers at `horizon-noon` and `low-sun`, to hold the two stand-ins
  against (`tools/sky-bench/dumper/` reads the sky's numbers already; it has never been run).
- A picture of open sea with no island at a low sun, and one in a gale and at night, taken by the views: the kept
  pictures have none.

## Decided here

- The foam is drawn as play lays it unless the golden views' way is asked for, and kept in 16 bits as the game keeps it: in 32 it
  never thinned away.
- The numbers a script of Unity's holds (`SeaFoam`, `Sea`, `SmallWaves`, `CalmWater`) are said again in the inputs, and a test holds
  them to the game's.
- The sea's material is read from `Sea.mat`, whose ripple (1.6) is not the shader's own default (1).
- The sky bench's host, inputs and drawing were added to rather than copied; its own pictures still draw.
