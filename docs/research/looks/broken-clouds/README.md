# The broken clouds of 24 December 2026 (#1647)

The user played 0.0.14 on the PC that evening and recorded four faults in the clouds. This page says what each was, what
mended it and what it costs. The shipped picture is on the left or on top, the mended one on the right or under it.

**First, what nobody knew:** the game had gone over to the *light* clouds, made for weak graphics cards, by itself and for
good, on an RTX 4080 SUPER. Its log says so while the user was flying, before the three recordings: `CLOUDS light from now on:
with the full clouds the graphics card stayed over 16 ms a picture for 20 s`. The screen was 3840x2160, the picture whole,
4 samples a pixel. Two of the four faults are the light clouds' own, and a third grows only in them. It stayed so
in that save's settings (`cloudsLight=1`). Since the ruling of 25 December a slow card gives up the picture's size first and
the clouds last, for that session alone, and the old `cloudsLight`, which only the game itself ever wrote as 1, is no longer read:
such a save starts with the full clouds.

## 1. Black boxes that grow, white and blue flares

![](1-black-boxes.jpg)

- **Cause:** with the eye over the clouds' base and a look a little over level, the way down to the base lies *behind* the
  eye. The rain's march took it as it came: up to 2,000 km backwards. A step of less than nothing makes thinning into
  growing, so the light grew past every bound: first white and blue flares, then a number that is no number. That is why it
  began on the line where clouds meet the sky.
- **Why it grew:** the light clouds carry nine tenths of the kept picture on as it is. In 240 frames 3 bad dots became
  69,173. The full clouds hold it to its neighbours: 11, then none.
- **Mend:** the rain is marched only where a look is under the clouds' base; and no such number gets into the trace or the
  kept picture (`Sound`).
- The sea flashed every two seconds with it: its mirror of the sky took the flares in.

## 2. Snow

![](2-snow.jpg)

- **Cause:** the one storm that stands far off in a new world's first 36 minutes is another kind of cloud to the game than
  its other storms, and was never put on the list of those drawn as solid shapes. The weather map's old tower drew it, torn
  and see-through, by the full clouds as well as the light. An evening's storm over home was left out the same way.
- **The small ruled clouds beside the hill** were no part of the grey sheet: two great storms 58 and 61 km off, the fifth and
  sixth largest in sight, where only four are drawn as shapes. The old tower drew them, by the light clouds' longest steps. It
  thins out from 38 to 50 km now.
- And in the light clouds a regular screen of dots: each dot is traced once in 16 frames, and the start of its look crept
  by a ninth of a step a visit in place of scattering.
- **Mend:** both kinds of storm are on the list; the start is scattered a visit at a time. **So that storm looks like all
  the others now, and no longer as it did in 0.0.14.** A storm is drawn on its dark base, with its rain under it, out to 26 km
  now (17 before; past it the far shape has no foot), for this one stands 22 km off.
- Behind the old torn storm stood dark level slabs, the far grey sheet read past the end of the weather's map. They came to
  light with the mend, so the sheet now thins out before the map ends (40 to 60 km). With a fair sky overhead it is gone by 30 km, streaks and all.

## 3. Level stripes

![](3-stripes.jpg)

On top as shipped, in the middle mended, under it the full clouds. A faint trace is left in the middle one.

- **Cause:** a light cloud's ray might look at the cloud 56 times, and near that limit its steps grew to thirteen times
  their length. The last few looks stood in the thin upper half of a heap as level bands.
- **Not the cause:** the cheaper marches of 24 December. The shaders from before them give the same picture in the same
  motion.
- **Mend:** 72 looks, and the steps grow half as fast (96 are a little better still, and cost 0.4 ms). Against the full clouds, the worst hundredth of the picture:

| of 255 | a storm | heaps, flying | heaps, a storm by | a low sun |
|---|---|---|---|---|
| shipped | 24 | 21 | 11 | 17 |
| mended | 11 | 9 | 7 | 10 |

## 4. Clouds that pop in and out

- **Cause:** the sky drew the four storms that look largest (six now, so that no large one is missed). Flying fast, the fourth and the fifth change places all the
  time, and each went from whole to nothing in one frame: 334 times in 12 minutes of flight.
- **Not the cause:** the kept picture, or the weather's map. The shipped game flown at 360 and 1,080 m/s with the clock held
  has no cloud stepping by more than 8 of 255.
- **Mend:** a storm fades as another comes to look as large, so it is gone before it loses its place. The greatest step a
  frame is 0.04 of a storm, was a whole one.
- **Left:** a bank round about the eye still smears a little in the light clouds at any pace, for each dot is seen anew
  only every sixteenth frame. That is what they are.

## What it costs

`tools/measure/bench.mjs` on the RTX 4080 SUPER, 2560x1440, whole picture, 4 samples, everything new on, the shipped build and
the last one here in turn, three rounds each; the graphics card's own milliseconds a picture:

| | fair sea | sunset | storm near | storm far |
|---|---|---|---|---|
| light clouds, shipped | 4.88 | 4.94 | 4.35 | 3.85 |
| light clouds, mended | 4.92 | 4.98 | 4.62 | 4.09 |
| more | 0.04 | 0.04 | 0.27 | 0.24 |
| full clouds, shipped | 9.50 | 7.86 | 9.62 | 5.76 |
| full clouds, mended | 8.83 | 7.93 | 9.77 | 6.04 |
| more | -0.67 | 0.07 | 0.15 | 0.28 |

One build's own rounds differ by up to 1.4 ms on the fair sea and 0.8 elsewhere: read the fair sea as no change.

At 3840x2160, the user's screen, with the **full** clouds, two rounds:

| | fair sea | sunset | storm near |
|---|---|---|---|
| whole, 4 samples | 13.8 | 13.4 | 16.4 |
| two thirds of each side, the edge filter (the ladder's last rung) | 8.3 | 7.9 | 9.3 |

So a storm near by takes this card just over the 16 ms at which the game used to give up the full clouds, and the smaller picture
alone brings it well under.

## In the real game

![](4-real-game.jpg)

The shipped build of 0.0.14 on the left, a build of this branch by Windows' older compiler on the right, 2560x1440, light
clouds, the same place and moment. From the top: the storm a new world begins with (the first half hour stretched to an hour, to
fall on the tool's clock); the same from the sea, a far storm to the right of the island; 3,000 m up with a storm behind, the
flare and the sea lit by it; flying toward a low sun, the user's black box growing at the left edge. 

### The sea from above

![](5-the-sea-from-above.jpg)

Is the grey sea the mend's fault? No. By the full clouds, 0.0.14 on the left, this branch on the right: from 1,200 m; from
3,000 m in dry air with no cloud about; and from 3,000 m with a storm behind. The sea's mean colour at the lower left, of 255:

| | 600 m | 1,200 m | 1,700 m | 3,000 m | 1,200 m, dry | 3,000 m, dry | 3,000 m, a storm behind |
|---|---|---|---|---|---|---|---|
| shipped | 49 68 88 | 64 81 97 | 74 89 103 | 79 91 105 | 60 77 94 | 88 100 113 | **129 178 226** |
| mended | 49 68 88 | 64 81 97 | 74 89 103 | 79 91 105 | 60 77 94 | 88 100 113 | 85 95 109 |

With no flare the two builds draw the same sea to the last step, and it is that grey: the higher the eye, the more air lies
before the water. The blue was the flare in the mirror and nothing else, so nothing true was taken out, and it is left as it is.

Not seen in the real game: the popping storms, for the tool's flights have not met a change of places; that one stands on
the test and on the user's own recording. A copy of the user's settings with the old mark in it does start with the full
clouds. The step down to a smaller picture was not seen happen: the tool's heaviest views at 3840x2160 (16.3 and 16.4 ms) never held
over 16 for 15 s on end, so its order stands on the tests, and what the last rung looks like and costs on a start that begins there. Nobody has flown it by hand yet, nor heard from the Mac.

## How to see it again

`tools/sky-bench/README.md`, "On Windows, and what one still picture hides". `node --test tools/sky-bench/flight.test.mjs`
flies four ways and fails on a dot that is no number; `core/Tests.Sky/StormsAfarTests.cs` holds the two storms and the fading.
