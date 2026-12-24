# Shade by lamplight (#1739) and a grain in the dark (#1740)

**Never seen in Unity.** The pictures are the benches', drawn by the game's own shaders; in each the upper half is before, the lower after.

## Round 1

- **The shade** (`World/LampShade`, `World/Shaders/LampShade.hlsl`): a thing is a few plain shapes, a limb or a box, and each lamp's own light is dimmed by the
  share of the lamp they hide. No shadow map. So two lamps throw two shades, and a shade lies right on a slope, a stair and a wall. The shapes are found in the
  meshes themselves (`Kit/ShadeShapes`); a lamp gets the sixteen that hide most (`World/LampShades`). Off it is not compiled in (`LAMP_SHADE`).
  Pictures: `1-a-room`, `1-a-yard`, `1-the-raft`, `1-lower-deck`. Still wrong: the jars by a room's wall get none; the lower deck hardly changes.
- **In the game** behind `-shade-by-lamplight` (off; not on the list `-all-new` turns on until it is judged; nothing at low detail): the raft's and the ship's things, the home
  village's houses and what stands between them, a town's cells, the crew, and the villagers near enough to be whole bodies; from the raft's, the ship's, the villages' and the
  towns' lamps and the rooms' fires. **Not:** the baked people farther off, the near isle and the small places (their lamps, not their things), and the bare ground from a torch
  (`Land.shader` is left alone: a word more doubles it, and it reads no lamp but the fires).
- **The lamps in a fog** (`LampGlow.Through`): the raft's and the ship's glow shines through as the village's fire does. In a fog that hides an island past 550 m
  46% of a lamp's glow was left at 300 m and 4% at 600 m; now all of it, and it ends by growing too small. In a haze nothing changes, as nothing was lost there.
  `1-lamps-in-haze-and-fog` (haze before, after, fog before, after; lamps at 60, 150, 300, 600, 1200 m) lays the glow on by `Flame.shader`'s sums, not by the shader.
- **The grain** (`ToneCurve.shader`, `Grained`): our tone curve is the last pass of ours. What it writes is rounded to the frame's short numbers, and Unity's last pass
  adds the glow and rounds to the screen's 256 steps. The grain is laid at the end of ours. Unity's own switch (`dithering`) would do it one step later but moves
  in every frame; ours comes of the pixel's place alone and stands still. `python3 tools/sky-bench/grain.py` takes a clear moonless night through both roundings:

  | | without | with |
  |---|---|---|
  | 8 by 8 patches that are one flat shade | 46% | 0% |
  | a patch's brightness off the true sky, in steps of the screen | 0.237 | 0.075 |

  Drawn twice the picture is the same to the byte. The glow is not in that sum. `1-the-sky-stretched`: the contrast stretched, without and with.
