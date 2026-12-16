# #1173: the sun's glitter rougher along the wind than across it

**The question:** would the sun's glitter on a windy sea read more like a photograph if the water's unseen slopes were
rougher along the wind than across it? Cox and Munk measured the variance up and down the wind at about 1.2 to 1.5 times
the variance across it. The glints' path would then stretch along the wind and change its shape as the boat turns
against the sun.

**Verdict: don't.** Split by Cox and Munk's fit and drawn with an anisotropic GGX, the glitter changes by about a tenth
in its width (narrower looking down the wind, wider looking across it). The change is only at the path's edges, a
few levels of 255, and the eye cannot pick it out side by side. Our glitter already changes its shape with the wind's
way, and by more: the drawn waves run across the wind. With the new split off, looking across the wind already makes
the path 13 per cent wider than looking down it. The split adds 10 per cent to that. The Atlas talk's version (the
slopes' moments kept per pixel and mipped, LEADR) would matter where the drawn waves fade into the distance. Ours
already takes those slopes off the unseen roughness there (`FarWaves`), so it is not wanted either.

## What was built

All of it is behind `-sea-glitter-along`. With the switch off, the shader takes the old path.

- `unity/Assets/Boat/Scripts/Sea/SeaGlitter.cs` sets the global `_SeaGlitterAlong` before the first scene.
- In `Sea.shader`, the sun's glitter splits the unseen slopes' variance (`mss`) by Cox and Munk's shares at the wind's
  speed there:
  - up and down the wind, 0.00316 W of the total 0.003 + 0.00512 W;
  - across, the rest.
  - So the along share is 0.5 in a calm, 0.55 at 5 m/s and 0.59 at 10 m/s.
- It draws them with an anisotropic GGX in the wind's frame on the water's normal. Each axis's alpha squared is twice
  its slope variance, so an even split is the old isotropic GGX exactly. It uses the matching Smith-like visibility,
  each direction's alpha taken along its way.
- The sky's reflection and the fires' glitter are left as they were.
- The views take a new key, `windto=<degrees>`: the held sea's wind blows toward that bearing (`ViewList`,
  `ViewTaker.SeaOfWind`). It is a tool's key and changes no play.

## What was pictured

The views are in `views.txt`: the open sea 2.5 km west of the home island, 3 m up, looking at the sun.
- Wind levels 3 and 5, held.
- The sun 20 and 45 degrees up (16:37 and 14:52).
- The wind blowing toward the sun (down: you look down the wind), across the look, or from the sun (up).
- Each taken with the switch off and on, from one build.
- `glints.py <off take> <on take>` counts the glints (pixels of 200 of 255 or more under the line) and their spread
  across and down the picture (the standard deviation, in pixels of 1280 by 720). It also gives the mean change
  between the two takes.

![Every view, off and on](all-views.jpg)

| view | glints off: count, across, down | glints on: count, across, down | mean change (of 255) |
|---|---|---|---|
| wind 3, sun 20, down | 21203, 118, 120 | 18990, 108, 122 | 3.0 |
| wind 3, sun 20, across | 20784, 133, 116 | 24210, 147, 113 | 3.3 |
| wind 3, sun 20, up | 22751, 118, 124 | 20339, 108, 126 | 3.1 |
| wind 3, sun 45, down | 4379, 140, 88 | 5022, 127, 71 | 2.8 |
| wind 3, sun 45, across | 3589, 176, 60 | 3095, 191, 66 | 2.5 |
| wind 5, sun 20, down | 17432, 134, 107 | 15275, 126, 110 | 3.9 |
| wind 5, sun 20, across | 36879, 254, 132 | 38174, 253, 125 | 4.0 |

- **The takes' own noise:** the same build with the switch off, taken twice, differs by 0.04 at wind 3. So the wind 3
  changes are the split's.
- At wind 5 the takes differ by 2.2 on their own (the storm's spray and foam). The wind 5 numbers are partly noise.
- **The size of the effect:** at wind 3 and the sun 20 up, looking down or up the wind, the path is 8 per cent narrower.
  Looking across the wind it is 10 per cent wider. Its length down the picture barely moves.
- **Against the drawn waves:** with the switch off, the path is already 13 per cent wider looking across the wind than
  looking down it, and at wind 5 the across view's glints are twice as many.

![Wind 3, the sun 20 up, down and across the wind, off, on and the difference times 8](wind3-sun20.jpg)

The difference (times 8) is at the path's flanks. Its middle is white either way.

## Not done

- No frame time measured: the verdict needs none. The split is a branch on one global and about 25 more operations a
  sea pixel when on.
- The views key `windto` stays on this branch, should a later look at the sea by the wind's way want it.

## Also on this branch

`tools/views/far/horizon-views.txt` gains `hz-1812-east`, from #1177's answer. It looks away from the set sun with the
sun 3 degrees down: the Earth's shadow on the line and the pink belt over it. It passes the horizon set's five rules
(block 0.013).
