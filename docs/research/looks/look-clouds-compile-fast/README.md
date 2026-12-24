# The clouds' shader compiles in under a minute, not thirteen (2026-12-23)

**Joined into the one game:** a player's build keeps the mixed looks too (`SKY_MIXED`), for `-not` and the slow sun by itself ask for them, so the "mixed" lines below are
compiled for every build and the slowest of a build is the skybox marching by itself, 64 s, not the trace.

Every build after a change to the sky's shaders waited for them; on the Mac one variant of the clouds' trace took fourteen minutes. Here is why, what was changed, and what it did.
No Unity, Mac or PC was used: the times are of Microsoft's older shader compiler (`d3dcompiler_47.dll`, version 10, the one Unity uses for Windows, and by way of it for the Mac), run under Wine on a 4-core
cloud machine with three compiles at a time, on the text Unity would give it. Its 759 s for the worst variant is near the Mac's fourteen minutes; the PC is some two and a half times faster (its 1.9 s for the clouds' shade is 4.7 s here).

## Why

The compiler, sampled as it ran with Microsoft's public symbols, spent the big variants in two steps, each of which reads the whole program over again for every condition or every sum in it. So its time grows
with about the cube of what is written, and the trace wrote the clouds' density out five times: on the ray, toward the light, toward the lightning, and twice for a low sun's rays.
Loops with a counted end were not the trouble here (hiding their ends changed neither the time nor the code), nor how deep they stand in each other.

## What was changed

- One call of the density in the march: the place on the ray, the places toward the light and toward the lightning are asked in one loop.
- The low sun's rays are a pass of their own (`LowSunRays.hlsl`), drawn after the trace while they can show, into the red of its second target alone. That halves the trace's variants too.
- Sums worked out twice or more are worked out once: the overcast along the ray, the sun's way through it, the sunlight at a sample, the thin high sheet.

Tried and left: the rays as steps of the march itself. It compiled as fast (55 s with every part in), but kept two sets of numbers at once: 912 numbers a pixel went to slow memory in place of 61.

## The slowest, before and after

| variant | before | after |
|---|---|---|
| trace, mixed looks, rays and lightning | 759 s | 43 s, and the rays' pass 25 s |
| trace, every look, rays and lightning | 614 s | 38 s, and the rays' pass 25 s |
| trace, mixed looks, rays | 584 s | under 50 s, and the rays' pass 25 s |
| trace, every look, rays | 494 s | under 44 s, and the rays' pass 25 s |
| trace, heaps in a low sun's light, rays and lightning | 409 s | under 29 s, and the rays' pass |
| trace, fluffy heaps, rays and lightning | 385 s | not timed |
| trace, heaps in a low sun's light, rays | 250 s | under 29 s, and the rays' pass |
| trace, every look, lightning | 228 s | 38 s |
| trace, mixed looks, lightning | 212 s | 43 s |
| haze line, mixed looks, lightning | 147 s | 61 s |
| skybox marching by itself, mixed looks | 102 s | 64 s |
| skybox marching by itself, every look | 93 s | 57 s |

Of the variants timed; those of a single look other than the heaps were not, before. After, the ten slowest are the skybox (mixed 64, every look 57), the haze line (mixed 61, every look 50), the trace (mixed 43, every look 38),
the skybox and the trace of the heaps (42 and 29, timed on a busy machine), the land in full (27, busy) and the rays (25). "Under" is a time taken on a busy machine.

## The variants a build compiles

Counted from the keyword lines and the pipeline's settings, a graphics interface, the pixel's half; what Unity itself strips besides, the build's log says.

| | before | a player's build | with `--single-looks` |
|---|---|---|---|
| the clouds' passes | 70 | 20 | 61 |
| the skybox, the peak's cap and the sky's small ones | 37 | 13 | 37 |
| the sea and its small ones | 34 | 18 | 34 |
| the land and its cliffs | 80 | 54 | 54 |
| together | 221 | 105 | 186 |

Keyword by keyword, who can meet it: `SKY_ALL`, `SEA_ALL` and none, every player; `SKY_FLUFF`, `SKY_LOW_SUN`, `SKY_SEA`, `SKY_COMBED`, `SKY_GLOW`, `SKY_HEAPS`, `SKY_MIXED`, `SEA_BLUE`, `SEA_TORN`, `SEA_GLOW`, `SEA_SILVER`, only
somebody who turns single looks on and off; `SKY_RAYS`, `SKY_FLASH`, `SKY_KEPT`, `SKY_KEPT_RAYS`, every player, by the sun and the weather; `SEA_KEPT_OUT`, every player aboard a hull; `_SAND_PATCH`, every player on a
beach; `_SAND_OVERLAY`, only with `_SAND_PATCH`, never in a shadow or a fading far copy; the shadows', the lights' and the fade's keywords, every player by the settings. The light clouds are a number, not a keyword.

## The same pictures, and what they cost to draw

- 68 pictures by the sky bench at 480x270, eight frames each (sixteen skies with no look, every look and mixed looks; the single looks in two to four): 67 the same to the byte. In the other one pixel differs by 1 of 255; with
  the test driver told to keep the sums in their written order it is the same to the byte too, so it is that driver's rounding.
- The bench now reads the shaders by the language's older rules, as Unity does: both sides of `a ? b : f()` are worked out. By the newer rules it had left out the light's samples where the floor of cloud is whole.
- What is compiled, trace with every look: 13,974 sums to 9,030, 336 texture reads to 175. With the rays in: 23,612 to 9,030 and 5,764 in their own pass, which needs 96 registers where the whole needed 256 (with no look, 72 for 128).
- Drawn on a processor in place of a graphics card, which does run the very sums, a view of 16 frames at 640x360: noon 2.5 to 2.1 s, sunset 4.3 to 3.6, storm 3.2 to 2.9; with every look 4.5 to 4.2, 7.7 to 6.0, 6.4 to 6.3.
- Mesa's compiler for an AMD card guesses more cycles for the trace (none 61,514 to 72,527; every look 87,490 to 113,785), for it counts whatever stands in a loop as run many times and the density on the ray now stands
  in one; and with no look 72 of the numbers that steer the branches are put away in place of 37. In ten views (`light.mjs`) a ray takes the same steps and the same looks at the cloud as before, and as many texture reads or up to 4% fewer.
  The rays' own reads are not in that count: they are in their own pass now.

## What only a Mac or a PC can say

How long Unity's build now takes; the frame's time on the Mac's own card; that the rays show at a sunset, being a pass Unity has not yet drawn; that no frame hitches as the sun comes under 22 degrees (the pass is drawn once
into one pixel in the first frame, as the others are); that Unity's log says "Compiling shader" in the words `tools/lib/building.mjs` looks for.
On a PC, every variant by the older compiler: `node tools/check/unity-compile.mjs --shaders CloudPass,Sky.shader`.
