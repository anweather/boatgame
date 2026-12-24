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

## Round 3

After the curator's note: people, the friend on the raft, the true cost, the grain when the sky turns. `3-room`, `3-yard`, `3-galley`, `3-by-the-fire`, `3-raft`, `3-six-seconds-by-the-fire`.

- **People** throw their own shade, three limbs to somebody who stands and five to somebody who sits (`World/BodyShade`), and come before things when a lamp picks its sixteen. A
  shade stirs a little with a flame, hardly with a lamp behind glass (`LampShades.Stirred`). The six pictures were taken before the last mend: a sitter's shade now begins under them.
- **Where a thing meets the floor** it is a little dark on every side.
- **Four lamps, not eight,** each with up to sixteen shapes; a fifth takes over by fading, not by a jump. Low detail: none.
- **A pixel no longer asks every shape.** Round two's way would have cost 1 to 7 ms a frame by the count below. Now which shapes lie in each of 256 ways out of a lamp is worked
  out once a frame, and a pixel works out only those in its own way.

| `tools/kit-bench/lamp-shade-count.py`, a picture 2560 by 1440 filled with built things | shapes a pixel | on a card like an RTX 4070 | on one a sixth as fast |
|---|---|---|---|
| the room | 2.5 | 0.12 ms | 0.71 ms |
| the ship's lower deck | 2.5 | 0.15 ms | 0.86 ms |
| the yard | 2.4 | 0.12 ms | 0.67 ms |

**These are estimates**: operations counted by hand, half the card's speed put to use. On the processor 0.18 ms a frame by .NET with 64 shapes, before anything else; Unity's is slower.
Mesa's cycles (57,336 with, 23,513 without) can't tell the two ways apart, for they guess how often a loop turns. **Time a frame in Unity before it goes to everybody.**

**Strangers** (told nothing, one saw the pictures without and one with; of 10; before a sitter's shade was mended):

| | room | yard | galley | raft | by the fire |
|---|---|---|---|---|---|
| without | 4 | 3 | 5 | 8 | 4 |
| with | 6 | 6 | 6 | 8 | 5 |

Still named: small things (the log stub, the shells on the mat, the orange jar) and the gong's posts have little or none; the mast throws none one can make out.

**The grain when the sky turns:** a program shown the same sky half a degree apart saw no stripe, grain or dirt at full size; measured, the pattern stays in its pixels, one step of
255 at most and half a step as a rule. A program can't judge a moving picture: the user's own eyes in a dark room can.

## Round 4: the cost, after the curator's second note

- **A pixel takes the two lamps that light it most,** of the four nearest that matter, and at most three shapes from each; a lamp has eight shapes, not sixteen; nothing where its light
  is faint, on a face turned from it, or past 12 m from the eye. Two lamps for the whole scene were tried and left: the yard's basket lost its shade.
- **The shade is worked out once a pixel,** before it is lit. Before, the compiler had it in three places.
- `4-sixteen-shapes-beside-eight`: all lamps and sixteen shapes left, this right (the room, the yard, the fire, the raft). The raft's mat is a little lighter; otherwise I see no difference. No stranger was asked.

| a built thing's pixel, `lamp-shade-cost.mjs` | cycles | more |
|---|---|---|
| the shade off, or no lamp near | 23,513 | |
| one lamp, one shape in the way | 26,411 | 12% |
| one lamp, two shapes | 26,669 | 13% |
| two lamps, one shape each (reckoned from the first) | some 29,300 | some 25% |

A place's pixels have 1.4 to 1.9 lamps and 1.1 to 1.3 shapes (`lamp-shade-count.py`): about 0.10 ms over a whole picture of 2560 by 1440 on a card like an RTX 4070, some 0.6 ms on one a
sixth as fast. With its loops left in, the compiler says 50,632, for it guesses each turns many times. **All of it estimates; round 3's two tables are the way before.**

**Not done: the dark seam in the kit's own meshes.** The kit's corners carry no shade of their own (a place, a facing, a painting's place), so a seam that also shows by day needs either a number
more a corner, for every built thing, or darker paintings: a task of its own. By lamplight the floor round a foot is darkened already (round 3).

**The lane's white balls are the bench's alone:** its own bloom (`BenchBloom`), and I set the lamps to 12; the game's glow is Unity's.

## For the builder with Unity

**Where to stand to time it:** the ship's lower deck at night by the table, looking aft; then a room at home by its fire; with and without `-shade-by-lamplight`.

1. `-shade-by-lamplight -aboard`, at night: the raft by her lamp, the ship's lower deck, a room at home, a town's lane. Look for a shade that jumps as one walks, and for a dark rim on a thing's own lit side (a crumpled blanket has one).
2. `node tools/measure/bench.mjs` with and without, in a lit room and on the lower deck.
3. The first time the word `LAMP_SHADE` goes on: a hitch? It doubles the kit's and the test ground's shaders.
4. A clear moonless night and a fog with a lit raft 300 m off (both for everybody, no switch).

**Beside the others:** a lamp with a true shadow is left alone, so brief 345's raft lamp (`-dark-nights`) keeps its own and takes this one only where it has none. Brief 335's laid
lamps (`-dark-places`) are not dimmed by it. **Not done:** torches on bare ground, the baked people farther off, the near isle's and the small places' things.
