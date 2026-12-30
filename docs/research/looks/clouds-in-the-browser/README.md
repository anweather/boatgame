# The game's own clouds in the browser, seen from above

The sky's shaders as they stand (`Sky/Shaders`), live on a page: `tools/walk-page/page/clouds.js`, the page alone on `pages/clouds`. Left the sky bench, right the page, the same moment:
[sunset over a whole sea of cloud](sunset-bench-and-page.jpg), [a storm out of a broken one](storm-bench-and-page.jpg). The page's own: [a flash inside the storm, and the mountain's shadow with the
ring round one's own head](flash-and-shadow.jpg); [in the walking page, from the sea and inside the cloud](walking-page.jpg).

## How it is made

`node tools/walk-page/clouds.mjs` turns the shaders (dxc to SPIR-V, spirv-cross to WebGL2; 2 s) and writes what they read (about 1.5 min). Text replacement, as `hlsl.mjs` does for the gorge, does not reach
a march of 70 KB. `clouds.test.mjs` fails when a sky shader has changed since. 3.8 MB, 29 files.

The page uses the light march, 56 steps that count at most. The game's march is one long function (the one cut in halves was taken out again: Unity's compiler gave up on it), so `cloudkinds.mjs` cuts it for the page:
one half gathers along the ray, the other ends from what was gathered, both from the same text. A cut whose place is gone stops the tool and names the line.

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
