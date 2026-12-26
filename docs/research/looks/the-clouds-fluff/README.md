# The clouds' fluff for less, with the same look (471)

**In short:** near a storm two thirds of what the fluffy clouds add is gone, off home's island a little over a third, and no picture shows it. Counted on the sky bench, never timed: a card has to say what it gives in frames.

**What the "fluff" is.** `-not cloud-fluff` takes out the whole look (the gathered heaps, the torn overcast, the storms' bodies, the cloud on the peak), not only the fine detail in the edges. That the 192 and 170 frames were measured
so is taken from the counts, not known: without the look the march falls from 4,561 to 2,490 sums a dot near a storm and from 6,069 to 2,148 off home; without the fine detail alone the sums stay within 2 %, and its reads fall by 11 % and 5 %.

The two views: a storm 14 km off at 15:30 (the game bench's `storm-near`), and the sea 1.7 km from home's peak at noon in a new player's own weather, looking at it; which place the user stood in is a guess. If the storm meant is the one overhead (`the-storm`), the look costs next to nothing there.

**Where today's sums went**

| | near a storm | off home |
|---|---|---|
| looks of the eye that asked for the billows and gave no cloud | 65 % | 68 % |
| deep in a heap, where the billows count for nothing | 23 % | 18 % |
| past 15 km | 15 % | 3 % |
| in a ray nine tenths full | 16 % | 7 % |
| steps toward the sun (one for each eye's look), of them deep in a heap | 2.6, 45 % | 0.7, 61 % |
| looks a ray; of them that met cloud | 42; 7 | 82; 8 |

The dearest thing was none of these: under the overcast every heap was worked out and then cleared away, and beside a storm or an island a fair heap was worked out the long way, then again the short way.

**What was taken out** (sums; texture reads of the march, for one dot of the screen; each step on top of the one before, as first measured)

| | near a storm | off home | most a dot moved off home, of 255 |
|---|---|---|---|
| before | 4,561; 74 | 6,069; 88 | |
| a heap's place read once, not twice | 4,504; 69 | 6,041; 80 | |
| storms not gone through where none is within reach | 4,508; 69 | 5,625; 80 | 1, with the one above |
| no storm, tower or rain asked for where the map has none | 4,522; 69 | 5,443; 74 | 0 alone |
| billows read only while they can change the outcome | 4,453; 66 | 5,288; 68 | 1 alone |
| islands' clouds and the overcast's rags, the same way | 4,443; 65 | 5,213; 66 | the rags 0 alone |
| toward the sun the short way where only heaps stand; no heap where the overcast clears it; an empty place known sooner | 3,014; 43 | 4,611; 58 | 7, the thin high clouds' shade |
| **as it is now**, those last made stricter | **3,197; 46** | **4,515; 57** | **1** |
| of the look's own cost gone, the cloud on the peak with it off home | **66 %**; 82 % | **36 %**; 50 % | |

Not touched: the light's steps in a heap already full (more than a third of them near a storm), for stopping there once moved dots by 21; coarser detail with distance, not tried, for few looks are far.

**The pictures** at 2560x1440, `<view>-before.jpg` and `<view>-now.jpg`: most a dot moved 2 (`storm`), 1 (`off-an-island`, `noon`, `sunset`), 3 (`among-the-clouds`); mean 0.03 or less.
**Moving**, one second each: [flying](flying-before.mp4), [now](flying-now.mp4); [sailing by a storm](sailing-by-a-storm-before.mp4), [now](sailing-by-a-storm-now.mp4); [off an island](sailing-off-an-island-before.mp4),
[now](sailing-off-an-island-now.mp4). Swimming (a dot off the mean of the frames beside it): 0.246, 0.154 and 0.205 of 255, before and now.

**Sixteen other skies** (night, dusk, lightning, a storm at 5 km, over the clouds, light clouds, no looks, rain, other worlds): 1 at most in fifteen. A storm at sunset is over the line asked for: 37 dots of 230,400 moved by up to 18 at 12 frames, 11 by up to 12 at 48, in far torn
overcast where the ray's steps now fall elsewhere. Today's picture of it differs from itself four frames later by 709 such dots, up to 77.

**Dearer than before:** under a storm overhead 2,107 for 2,055 sums (+2.5 %), and in fair weather off home +0.5 %.

**The compilers.** The newer one takes all 300 variants, D3D11 and Metal, 2 s at most. The older one (Windows' own `d3dcompiler_47.dll`, under Wine) takes the 17 a build ships of `CloudPass.shader`, but **needs 12 to 19 % longer for the march**: 265 to 314 s and 302 to 337 s, four at a time on
this slow machine. The PC is several times faster; whether the march stays under the 60 s line there is not known, nor whether it did before. `SKY_FLUFF` alone, which a build leaves out, fails there now and before (error X8000).

**The test:** `tools/sky-bench/fluff-cost.test.mjs`, under a minute (the bench's others pass too; `flight.test.mjs`, made for a graphics card, was flown at 640x360: its eight flights, no bad number): the counts in both views (the old shader fails), and the picture against the same shader with every skip taken out.

**To do on the PC:** `node tools/check/unity-compile.mjs --shaders CloudPass,Sky.shader`, then the frame rate in the two places again.
