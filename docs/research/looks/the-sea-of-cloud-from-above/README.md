# The sea of cloud from above, at every hour (brief 337)

The game's own clouds drawn by the sky bench from 2,250 m (`node tools/sky-bench/above.mjs`). **[Every hour on one sheet](every-hour.jpg).**
Full size: [noon](noon.jpg), [an hour after dawn](hour-after-dawn.jpg), [four o'clock over a broken floor](four-oclock-broken.jpg), [the same toward the sun](four-oclock-toward-the-sun.jpg),
[a storm at sunset](storm-at-sunset.jpg), [its tower lit alone ten minutes after](tower-alone-ten-after.jpg), [the earth's shadow in the east](ten-after-sunset-east.jpg),
[twenty minutes after](twenty-after-sunset.jpg), [thirty](thirty-after-sunset.jpg), [moonlight](moonlight.jpg), [cloud pouring over a saddle at four](pour-and-coast-four-oclock.jpg) and
[ten minutes after sunset](pour-ten-after-sunset.jpg).

## On a page, joined with the clouds that open at once (brief 357)

[Every hour from the page's own programs](every-hour-joined.jpg): the same picture, hour for hour. The page adds the peak's shadow and the ring of light round one's own head; the shadow is lighter
at a low sun, where it had been nearly black, and the sea in the holes is this bench's blue in place of a grey.

**The two dark smudges** at both sides of the storm's tower were neither rain nor ice: they were the flat grey sheet at 4,500 m that every storm brings (`Veils`), painted as the dark underside one sees
from the sea. The drawn storm clears it from above, over the same six radii as it clears the heaps (`ClearOfStormsAloft`, SkyCommon). From the sea nothing changes.

Seconds for Windows' compiler, by `fxc.mjs` (its guess for the user's PC, not timed there): broken 6.0 to 6.9, whole 3.8 to 4.7, a storm 11.0 to 11.7. The four skies round one were asked one by one in the ray's program; in one loop
they cost a quarter less (`Lighter`, cloudkinds.mjs).

## What was wrong, and why

| Seen | Cause | Now |
|---|---|---|
| By day the floor was dark slate | Not the phase function: `FloorLight` never used the sunlight. It mixed three painted slates, the brightest 0.25 to 0.33, with white on a few crowns only | The sun given back as thick cloud gives it, the sky's blue left in the hollows |
| 20 to 25 minutes after sunset, one flat red | Three things at once. The starlight look, which draws a cloud as a shade of the sky behind it, came on while the glow still burned, and that sky was the red line. The last light was cut to nothing at 5 degrees under. The cloud's own colour was nearly black | Lit by the west, the top and the east of the sky as drawn, with the last sun on the crests; the starlight waits till the glow is gone |
| A pale blue band along the horizon | The grey day's cool line, meant for an eye under the overcast, was laid over the white floor | Not from above |
| A grey slab at a storm's foot | Rain under the floor was laid in front of it | Laid behind |
| Specks and soft squares in the towers | Some rays stepped over thin cloud that others met (half the stride took them away, at a cost not worth it), and the kept picture followed that grain | Held longer from above: no more reads |
| Upright walls either side of a storm, a dark hole with a hard rim in its tower, the last specks | One cause: where the overcast gives way round a storm, the weather map's ordinary heaps grew into tall coarse banks beside and before the drawn storm | The drawn storm clears them for six of its radii, under an overcast and from above only |
| Lightning did not show in the floor | The floor's light replaced the flash | The hollows, where it is thin, light up |

## How white, by the sum

A sum made for this, not a measurement: photons followed through a flat cloud of droplets that takes nothing (forward throw 0.85, sea of 6% under it left out), 20,000 for each line. "Looking low" is brightness against a
perfect white sheet lying in the same sun.

| Sun up | Given back, thickness 20 | thickness 40 | Looking low, sun behind one (40) | Looking low, toward the sun (40) |
|---|---|---|---|---|
| 90° | 0.62 | 0.77 | 0.59 | 0.62 |
| 30° | 0.74 | 0.85 | 0.55 | 1.69 |
| 15° | 0.81 | 0.88 | 0.56 | 3.70 |
| 4° | 0.87 | 0.92 | 0.39 | 8.71 |

So the brief's four fifths holds for a thick deck, and with the sun behind one it is still more than half as bright as white paper: never slate. It is also why the view toward a low sun was right already; that light is as it was.
A published value for a real deck was looked for and not found in a form worth quoting.

Twilight's colours were set against three photographs of the WordPress Photo Directory (CC0), looked at and not kept: `2816a77e1e` (from an aeroplane at sunset: the floor mauve-white under a band of peach), `4696b04832`
(from a mountain: shaded cloud violet-grey, far tops rose), `45268a0ba5` (hollows blue, lit crests cream). None says its minute, so the minutes are the game's own sun and not measured. Wikimedia refused the program that asked.

## From the sea, nothing

Six views from the sea (noon, sunset, overcast, dusk, a storm, night) are the same to the byte before and after: `above.mjs same`. All of it is behind "the eye is over the clouds' base", or behind a keyword.

## What it costs

Texture reads a ray, on the mean, 1280 x 720 (`above.mjs take --count`):

| View | before | after |
|---|---|---|
| noon | 778 | 767 |
| four o'clock | 823 | 812 |
| twenty after sunset | 959 | 948 |
| broken floor, noon | 1,081 | 1,073 |
| storm, noon | 1,410 | 1,060 |
| moonlight | 773 | 762 |
| from the sea, noon and sunset | 540, 912 | 540, 912 |

**No milliseconds:** no graphics card was here. Off and not compiled in: `SKY_POUR` (one more read each time the shape is asked, only inside the box over a saddle).

## For the peak's makers

- **On a page:** `tools/walk-page/page/clouds` is made again from these shaders. Merge, and the light is there. The pour is the game's alone; `peak-crown` has a pour of its own on the page.
- **The coast is brief 346's** (`feature/clouds-before-land`): its march stops at what is solid, so the cloud thins where it lies shallow on the rock. A shore of my own was pushed here for an hour and is taken out again (`SKY_COAST`,
  `Sky.mountainStands`: do not use them). The shore in these pictures is the bench's stand-in for theirs.
- **The pour:** `CloudPour.Saddle` (where, which way is the lee, half its width, how long and how far it falls), `CloudPour.Amount` (0 when the wind is too weak to lift the cloud that high: draw nothing), `CloudPour.Laid` for the
  `Boat/Peak Cap` material's block, that material with `SKY_POUR` on, and the mountain's heights in `_PeakCapGround`. `ForestBeacon.Soft` shows the drawing. **Nothing in a scene calls it yet.**
- **For brief 340, which takes the same march apart:** changed here are `GlowFromAbove`, `GlowAllRound` and `GlowSky` (Afterglow), `FloorLight` and `FloorFlash` (OvercastFloor), `HeapsOfMap` (HeapsDensity), `StormBodyAt` (StormBody), `LightOnRay.glow` and the floor's lines in
  `CloudLit` (SkyCommon), the order of rain and cloud (TracedClouds), `StarlitShare` and `Starlit` (Starlight). Their branch is neither merged nor written to from here: the brief says never merge.

## What moves

The floor drifts with the wind and its lumps rise slowly through it; both were in the game already and are as they were. The pour streams by the same clock as the island's cap. No film was made: stills only.

## Strangers

Two fresh agents, not people, shown six pictures and told nothing. Both knew they were high over cloud every time, and the hour nearly every time. **Would they go?** One: yes to the hour after dawn, thirty minutes after sunset and
moonlight, no to ten minutes after sunset ("murky"). The other: no to five ("you can't stand on clouds"), perhaps to the mountain. What they called false, and what came of it:

- The shore's far end in ragged teeth: soft since, by the depth of the cloud on the rock. It does not rise and sink with time.
- The earth's shadow a hard dark band: softened since.
- The sea a blank slate: it is the bench's stand-in, now with a glitter road and the clouds' shadows, both faint and smooth, no ripples and no wind lanes (tried: they made seams). The game's own sea, which has them, is not in these pictures.
- The mountain is plastic: a stand-in too.
- The clouds are soft close by, and their lumps much of a size: true, and not touched.

They were not asked again after the changes.

## Not done

- A flash's light still has steps in it on the floor.
- From the sea a storm may have the same coarse banks beside it: not looked for, since nothing may change there.
- The floor's edge at the horizon is a clean line now, but ruler-flat.
