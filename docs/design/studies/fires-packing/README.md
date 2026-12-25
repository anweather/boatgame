# The fire's pictures, packed smaller (#1726)

![Today, and packed smaller](side-by-side.png)

The fire is four flipbooks of 64 frames, each with a second sheet that says where every part of the flame moves until the next frame.
By their settings they came to 84 MB on the disk, and two thirds of it was the motion.

**Done: the four motion sheets are taken in at half their size, a setting. 84 MB becomes 42.** The flames themselves are as they were.

`python3 docs/design/studies/fires-packing/compare.py` draws them by the shader's own sums, close up and half way between two frames, where
the motion matters most. How far each is from today's, of 255, over the flame:

| | Torch | Bonfire | Meadow | Ship | All eight, MB |
|---|---|---|---|---|---|
| **Motion at half** | 0.04 | 0.21 | 0.24 | 0.20 | **42** |
| Motion at a quarter | 0.05 | 0.27 | 0.27 | 0.27 | 31.5 |
| The fire at half, motion as it is | 0.09 | 0.38 | 0.78 | 0.59 | 63 |
| No motion at all, to see that the measure sees | 0.75 | 5.82 | 4.85 | 4.70 | 28 |

- **Side by side** I cannot tell the half-size motion from today's in any of the four. A quarter looks the same too, and would save 10 MB more; it was left
  because half already does what was asked. The fire at half goes softer at its thin licks.
- **BC7** is what the motion already has. Giving it to the fire too would add 28 MB.
- **Fewer frames** were not tried: that is a new bake and a change to the shader, not a setting.
- **Not seen:** the game. These are the shader's sums in Python, with no Unity's compression and one flame, not several laid over each other. The sizes are
  worked out from the settings, not weighed, and what it saves of the download is not known.
