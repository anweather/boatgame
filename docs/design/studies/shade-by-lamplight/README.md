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

## Round 2

Night views of their own (`views.json`; `BENCH_LAMP_SHADE=1 node tools/kit-bench/scenes.mjs docs/design/studies/shade-by-lamplight/views.json <folder>`): `2-room`, `2-yard`,
`2-galley`, `2-deck`, `2-lane`, `2-by-the-fire`. No light creeps in under a round thing's foot any more; walls no longer take a jar's place among a lamp's sixteen.

**Two ways side by side** (`2-none-shapes-patches`: none, the shapes, soft patches laid on the ground from the same shapes). A patch lies only on what is level at the thing's
own foot: none on a wall, a stair or a fallen log, and none behind a log bench. It is not much cheaper, so the shapes were taken. `node tools/kit-bench/lamp-shade-cost.mjs`,
Mesa's compiler for AMD's cards, no frame timed; its cycles are an estimate that guesses how often a loop turns:

| a pixel of | instructions | cycles |
|---|---|---|
| a built thing, the shade off (the same to the byte as before) | 6,430 | 23,513 |
| a built thing, the shade on | 8,094 | 60,434 |
| a built thing, soft patches | 7,952 | 48,117 |
| the tone curve before the grain, with it | 195, 223 | 1,029, 1,218 |

**The shade on is not cheap by that estimate**, on built things and people near a lit lamp alone; a frame must be timed in Unity before it goes to everybody.

**Strangers** (four programs told nothing, two rounds; how firmly things stand, of 10): the yard 3 without and 6 with, the galley 5 and 7, the room 4 and 5, the raft 8 and 8.
What they still miss: dark where a jar, a log seat or a chest meets the floor.

**The dock** has no lamp near enough: nothing changes there, by the bench. The bench's town lights its lane by its own sum of lamps, the one the game's towns took over.
