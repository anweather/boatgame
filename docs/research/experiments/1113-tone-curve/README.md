# Experiment #1113: which tone curve ends the frame

## The question

Which curve at the end of the frame keeps a low sun orange, a bright sky and the sea their own hue, and lets a fire's
core roll to a cream white with orange rims instead of clipping to flat yellow? Before it, each colour channel was cut
at 1.0 on its own (with the glow's post-processing, X36, through URP's template profile's Neutral curve by mistake,
B420, #1133).

## What was built

A switch, `-tonemap none|neutral|aces|ours` (`Sky/ToneCurve`; `ToneCurve.Choose` in the Editor;
`tools/measure/boats/boat-fire-look.mjs --tonemap`):

- **none:** each channel cut at white, as the game was after B420.
- **neutral, aces:** URP's own curves, put on the glow's volume (`GlowShown.Curve`).
- **ours:** a hue-keeping shoulder after Ghost of Tsushima's talk (Patry, SIGGRAPH 2021, 48:27 to 50:58). It is a
  screen pass before the post-processing (`ToneCurveFeature`, `Sky/Shaders/ToneCurve.shader`). Below
  `Knee` (0.75) nothing changes. Above it, the brightest channel is held under white by an exponential shoulder, and
  the other two are scaled with it, so the hue and the saturation are kept and nothing clips. Past white the colour
  eases toward a cream white of the same height (`1 - exp(-(max - 1) / WhiteSpread)`, `WhiteSpread` 0.6). A fire's
  core at 2.7 times white is then 94% of the way to white, and a sun's rim at 1.2 is 28%. The glow is drawn after the
  curve, so its threshold moves to `GlowFrom` 0.96, where the curve puts the old 1.2.

The first try put our curve after the glow, on a picture the pipeline kept past white (HDR grading). That frame came
out dark and over-saturated, even with the pass doing nothing, so the curve went before the glow instead.

## What was pictured and measured

Built with B420's fix and X40's fire options (A today's tongues, B the baked flipbook) merged in. Seed 1, 1280x720
from the build (`tools/views/sky/e1113-tone-views.txt`), the ship from the Editor at 1920x1080. The sheet:
`unity/Builds/pictures/T1113/for-user.jpg`, with a column for each curve. Each tile carries:

- **clipped:** the share of pixels with a channel at 254 or more;
- **sky sat:** the mean saturation of the frame's top 40%, and its change against none;
- **fire's hottest tenth:** the fire deep-dive's measure (its study of fire, on the video research branch): among pixels brighter
  than 140 with red over blue, the mean saturation of the hottest tenth (Ghost of Tsushima 0.21, ours before 0.57 to
  0.64), and the green-to-red ratio of the hottest tenth and of the dimmest quarter. A higher G/R in the hottest tenth
  is yellower. By day the torch is measured in a box round it, on pixels with saturation over 0.35 or a channel over
  0.97, so the sunlit sand isn't counted.

The measures and the sheet: `sheet.py` beside this file; its numbers in `measures.json`, the scores in `scores.json` and a half-size copy of the sheet in `sheet.jpg`, all beside it.

| view | none | neutral | aces | ours |
|---|---|---|---|---|
| sunset, sky's saturation | 0.22 | 0.19 (-12%) | 0.25 (+18%) | 0.22 (0%) |
| noon sea, sky's saturation | 0.21 | 0.18 (-13%) | 0.25 (+21%) | 0.21 (0%) |
| ice wall in sun, sky's saturation | 0.31 | 0.26 (-17%) | 0.33 (+7%) | 0.31 (0%) |
| the sun's disc at 17:51, pixels clipped | 10.7% | 0 | 0 | 0 |
| bonfire 3 m, fire A, hottest tenth's saturation | 0.63 | 0.34 | 0.24 | 0.43 |
| bonfire 3 m, fire A, hottest tenth's G/R | 0.77 | 0.94 | 0.96 | 0.86 |
| bonfire 3 m, fire B, hottest tenth's saturation | 0.67 | 0.66 | 0.56 | 0.76 |
| ship by night, fire A, hottest tenth's saturation | 0.48 | 0.46 | 0.35 | 0.41 |
| ship by night, fire B, hottest tenth's saturation | 0.50 | 0.47 | 0.45 | 0.51 |

The fire's numbers move by about 0.1 between two takes of the same curve, because the flames are alive. Read them as
a direction, not to the second place.

**By eye:**

- **none:** the sun's disc is a flat yellow-white blot (11% of the frame clipped round it), and a bonfire's core is
  flat yellow.
- **neutral:** greys everything bright. The sky and the sea lose 12 to 17% of their saturation, and the sunset's orange
  goes beige. Its fire is a paler yellow, not cream.
- **aces:** gives the lowest saturation in a fire's core (0.24 on the bonfire, A), but turns it yellow. Its G/R is
  0.96, the deep-dive's warning: ACES bends reds toward yellow. It also darkens the whole night, so the village round
  the bonfire goes black, and it pushes the sky's saturation up by 7 to 35%. Every light and colour in the game would
  have to be tuned again under it.
- **ours:** leaves everything under 0.75 exactly as it was (sky and sea 0% change), ends the clipping, and keeps the
  sunset's sky orange round a cream disc with an orange rim. On fire A it takes the bonfire's core from 0.63 to 0.43,
  toward cream. It doesn't reach Ghost's 0.21, because most of our flame is orange below white, and a curve only moves
  what is past white.

**Scores** (1 to 10, my eye; the sheet has them per tile): none 5.6, neutral 5.0, aces 5.4, ours 6.2.

**Cost** (build, Editor shut, 2560x1440, median of 3):

| curve | fair sea | sunset | village by night | ship on fire |
|---|---|---|---|---|
| none | 258 / 3.21 | 206 / 4.62 | 211 / 4.52 | 236 / 3.33 |
| neutral | 260 / 3.24 | 206 / 4.63 | 212 / 4.49 | 236 / 3.32 |
| aces | 260 / 3.28 | 202 / 4.71 | 211 / 4.51 | 234 / 3.41 |
| ours | 261 / 3.21 | 205 / 4.66 | 211 / 4.52 | 235 / 3.31 |

(fps / GPU ms.) No curve costs anything measurable: every difference is within the runs' own spread. ACES is
dearest by a hair (0.1 ms of GPU on the ship). Ours is one full-screen pass of a few instructions. The runs are in
`unity/Builds/pictures/T1113/bench/`.

## The verdict

**Take it: ours.** It is the only curve that keeps the sky and the sea their own hue, under the issue's 10% limit
(0%), keeps the sunset orange with a disc that reads cream-orange instead of a clipped blot, and gives a fire's core a
path to cream without turning it yellow (ACES) or grey (Neutral). It is now the game's default (`ToneCurve.Default`).
`-tonemap none` gives the old frame back, and neutral and aces stay for comparison.

**What it can't do:** make fire B cream. B's flipbook is saturated orange-yellow below white (0.67 to 0.76 in its
hottest tenth under every curve), so the cream core has to come from the fire's own colour: a core emitted past white
(X36's ramp does it for A), which X41 is recolouring. Every fire judgement should be made under this curve from now on.

**Next, if wanted:** take the ice wall's own shoulder (`IceShoulder`) and the sun's 6x hand-brightening (`SunLowBright`)
out of the shaders, now that the frame has a curve. Then try Ghost's tweaked ACEScg primaries as a fifth curve, if
sunsets ever read too pale.
