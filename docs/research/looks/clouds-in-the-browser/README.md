# The game's own clouds in the browser, seen from above

The sky's shaders as they stand (`Sky/Shaders`), live on a page: `tools/walk-page/page/clouds.js`, the page alone on `pages/clouds`. Left the sky bench, right the page, the same moment:
[sunset over a whole sea of cloud](sunset-bench-and-page.jpg), [a storm out of a broken one](storm-bench-and-page.jpg). The page's own: [a flash inside the storm, and the mountain's shadow with the
ring round one's own head](flash-and-shadow.jpg); [in the walking page, from the sea and inside the cloud](walking-page.jpg).

## How it is made

`node tools/walk-page/clouds.mjs` turns the shaders (dxc to SPIR-V, spirv-cross to WebGL2; 2 s) and writes what they read (about 1.5 min). Text replacement, as `hlsl.mjs` does for the gorge, does not reach
a march of 70 KB. `clouds.test.mjs` fails when a sky shader has changed since.

From above the game's quick march (`CloudsTogether.hlsl`) does not run (it leaves out all that lies under the horizon), so the page uses the light march a step at a time, 56 steps that count at most.

## Opening at once on Windows

On the user's PC (Windows, Edge, NVIDIA 4080) the march's one program took **202.7 s** to be made ready: a browser there turns the page into Direct3D's language and Microsoft's old compiler reads it, in a time that
grows with about the cube of what is written. With three small programs the curator timed there **4.5 s** (the broken sky), **3.6 s** (the whole overcast), 2.0 s (the far storms), the sky itself standing after 1.1 s. The one loop below came
after that and is not timed there yet. [Before and after, ten views](opens-at-once.jpg): no pixel differs by more than 1 of 255.

| program | bench, before | bench, now |
|---|---|---|
| the march, broken sky: above, within, under | 285 s | 8, 8, 10 s |
| the march, whole overcast | the same program | 5, 7, 7 s |
| the march, storm | the same program | 16, 15, 19 s |
| the haze, rain and far storms after it | in the march | 0.3 s, with a storm 2.3 s |
| the sky | 1.5 s | 1.1 s |

The bench (`tools/walk-page/fxc.mjs`) is the browser's own translator and Microsoft's own compiler, under Wine; one shader's times differ by up to a third from run to run. The PC took 0.71 of its seconds for the old program and about half for the new ones.
A frame of the march costs 3 to 15% less than before (five views, a processor drawing).

What did it, for the game's own shaders too (each kept the picture):

- **Numbers that never change written in** (`cloudkinds.mjs`), and what a weather's map does not hold left out: 285 s to about 16 in one step, with the two below. The test holds every such number to `light.json` and to the maps.
- **Loops with a small counted end kept as loops** (the tufts' nine cells, the deck's six places): the compiler had written each out. A quarter to a half of the time.
- **Functions kept as functions** (`-fcgl`): put in line by dxc, each early return becomes a loop of its own. About a third.
- **No `isnan`** (`--relax-nan-checks`): spirv-cross asks it round every `min`, `max` and `clamp`; one `isnan` anywhere makes a browser ask for strict sums. 150 KB of program to 106 and fewer branches to draw; the compile itself took as long.
- **What comes before and after the ray in passes of their own** (`cloudpasses.shader`: the air behind, the ray, the haze and the rain). A fifth to a third.
- **One loop with a state** in place of the light's loop inside the ray's: a fifth for the storm.
- Tried and left: `a ? b : c` as a `mix` (nothing), the clear air's strides in the main loop (nothing), maps read with no branch (nothing). The light kept in a volume was not needed, and would have changed the picture.

A change to `TracedClouds.hlsl` goes into `cloudpasses.shader` too; a test says so.

## What a frame costs

One pixel in sixteen of the kept picture is marched a frame; 1280 x 720. The reads are the bench's count for the finest step; the milliseconds are a processor with four cores drawing with no graphics card.

| step | rays a frame | kept picture | shown | ms, no card |
|---|---|---|---|---|
| fine | 14,400 | 640 x 360 | 1280 x 720 | 546 |
| middle | 5,974 | 410 x 230 | 1024 x 576 | 318 |
| light | 2,304 (since then never under 200 rows: 4,450) | 256 x 144 | 768 x 432 | 143 |

Reads a ray, on the mean: 707 over the whole sea at sunset, 740 looking down on the broken one, 1,098 toward the storm. **No real graphics card has drawn it yet**: `#debug` on the page says its milliseconds,
its step and how long the shaders took to make.

## Found in the game on the way

- **Mended here:** for an eye above the clouds' base the rain's way came out negative and multiplied the light without end: a white patch over a storm toward a low sun. One line in `SkyCommon.hlsl` and `CloudsTogether.hlsl`.
- **Not mended:** 20 to 25 minutes after sunset (18:21) the sea of cloud from above is one flat dark red, in the bench too: neither its shapes nor the last light on its tops. It is what one climbs the peak to see.
- **Not mended:** a broken sea of cloud at noon is dark slate, with few white tops, in the bench too.

## Not the game's own

The flash is laid on the finished clouds by their distance (the game's strokes and its colour, moments of the page's own): a tenth of a second is too short for a picture gathered over sixteen frames. The sea far
below is a plain one, set beside the sea bench by eye. The low sun's rays (`Rays`) are left out. The mountain's shadow and the ring are the page's; the game has neither.
