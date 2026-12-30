# Rubble that lies piled, and falling water by itself (612)

Two switches now, both off: `-torn-falls` (with `-river-to-follow`) and `-cliff-feet` (with `-broken-cliffs`). 2026-12-30.
Drawn by the ashore bench with the game's own shapes and shaders. **Nobody has opened this in Unity or walked it, no frame rate is measured, and the water was judged from stills, not moving.**

**The falls are 620's from here on (`look/falling-water`), begun from this branch; this report is about the ground, and says how the falls were handed over.** The ground now beats today's in most pictures, not in all: see "What strangers said".

## Look at these

Left is today, in the middle the last round (597), right is now, from the same eye.

![](1-three-falls.jpg)
![](2-falls-from-afar.jpg)
![](3-the-dry-island.jpg)
![](4-the-valley-isle.jpg)
![](5-in-the-surf.jpg)

At full size: `dry-full-size.jpg`, `valley-full-size.jpg`.

## The rubble

- **Today's heap is kept**, piled and touching. 597's soft slope with stones set apart on it is taken out.
- **One colour a stone**, by its own rock and never by its tilt. The lowest stones are the pockets between: sand where it is dry, soil where it is wet. Moss only in wet land, on some tops.
- **It thins out.** Toward the edge whole stones are left out and the rest lie lower. Past it stones lie on, half sunk, for about 5 m. The grass between is the island's own lawn.
- **The bare wet triangles** and the dark chips in the grass are lawn again.
- **Great blocks** out on the lawn are few. In the surf they are as today's.
- **Sizes:** 0.08 to 2.7 m (half their width) on a made-up headland, so more than ten to one; four in five are under 0.3 m.
- **Spacing:** how far each stone lies from its next, where 1 is by chance and more is too even: today 1.19, now 1.03.
- No upright column is drawn anywhere new, and the wall above is not touched.

**The orange four-sided shapes** are the dry island's red stones, a plant rule of its own (`RedStones`). From a few metres off the game drew each as a little pyramid. They now keep a stone's shape at every distance, **for everybody, without a switch**. They are still very orange.

What it costs, triangles of the heap and its stones, in thousands (today's from 597's count, mine counted just before the last few stones were taken off):

| Place | 5 m | 20 m | 80 m |
|---|---|---|---|
| The Valley Isle | 74 → 94 | 67 → 86 | 45 → 46 |
| The dry island | 51 → 64 | 53 → 66 | 34 → 36 |
| The jungle island, from the sea | 137 → 142 | 113 → 112 | 78 → 74 |

A dot of rock costs 7 to 14% more sums on the dry island. The Valley Isle's rock takes 0.3 to 0.6 s longer until it stands; the machine was busy, so that is rough.

## The falls, as handed to 620

- One sheet that knows how much water hangs at each place, in place of three layers over each other; ropes of unlike width; no flat tab at the lip (it was a piece of the river's own sheet hanging over the drop); drops past the sides; a mist.
- The slit in the pool stays mended for everybody with `-river-to-follow`, with either switch or none.
- A whole fall costs 1.4 (tall), 1.5 (wide) and 1.8 (small) times today's at 5 m, 1.6 from the side, 1.4 at 20 m, and less than today's at 40 and 60 m. Counted, each dot as often as it is drawn over; not timed.
- **I went on with them after they had been given away.** The curator's word came at 21:08 UTC and I read it only at my last push, for I had not pushed since 20:42. The three files are put back as 620 took them, so the branches merge.
  What I had tried is in commit `e14c260d`: more water in the gaps and strands that end ragged in the pool, at 1.4 to 1.8 times. Strangers put that over today's 10 times of 10 and over 597's 4 of 10.

## What strangers said

Four agents who knew nothing, in two rounds of two. Each saw 14 files: three versions of one view stacked in a shuffled order, named A, B and C. They ranked them by which looks most like rock that truly fell, or a real waterfall.

| | Round one | Round two, after mending |
|---|---|---|
| Ground: now over today's | 10 wins, 7 losses, 1 tie | 13 wins, 5 losses |
| Ground: now over 597's | 18 of 18 | 18 of 18 |
| Falls, about as handed over: over today's, over 597's | 10 of 10, 3 of 10 | not these |

- Between the rounds a hard-edged brown patch in the dry island's grass was mended.
- **Where today's still won in round two:** the dry island at 5 and at 20 m (one of two judges each), the valley at 80 m (one), the shore at 20 m and at 80 m (one each).
- After round two I changed one thing no stranger has seen: the shore rocks have more of their dark wet band.

## What is not right, worst first

1. No frame rate, and never seen in Unity or moving.
2. The falls (620's now) do not land: no splash and no boil of foam where they strike. All four said so.
3. The heap still reads in places as one folded surface and not as single stones. That is so in today's too.
4. On the dry island at 5 m the lawn beside the stones is plain green with no blades standing on it, where today has a sand bank. One judge found it wrong for a dry place.
5. The tall fall is thin in its middle, and the pebbly slab behind it shows (620's).
6. The largest blocks are still boxes, and the stones on the lawn look flat from 20 m.
7. The falls that are not a river's (home's, the forest island's, the brooks') are not touched.
8. **No photograph.** Wikimedia Commons' robots file closes its search to programs. I asked it twice before I had read that file; both were turned away, and I stopped. Openverse closes its pictures, the USGS blocked the request, and Geograph wants a key. So the spacing is set beside chance and today's heap, not beside a real slope. Looked for: "talus slope boulders", "scree".

## What comes next

- Take the falls from 620, not from here.
- For the ground, somebody to walk it: the dry island at 5 m decides. On the PC, the frame rate under the cliff at 292:-116 (metres from the isle's middle).
- Draw the heap under the valley's new wall (604); the two have not been drawn together.

## Checks

Unity's older compiler takes both shaders. The falls' one is done in seconds. The cliffs' forms at a foot need up to 75 s each, no longer than its other forms do (597: 175 s); the limit is 60, which the forms of today break too.

All 87 assemblies compile, and both shaders. Lint: no errors. Passed: the torn falls 8, the stones at the foot 9, broken cliffs, cliff pieces and the cliffs' stream 34, rivers, stone in layers and fresh scars 137, no stone in the air 14 (one more skipped itself), the switches 38, the plants' shapes 29, the bench's own 10.
The last number in the rock's shader was changed after the tests, which do not read shaders. Not run: the long tests over many seeds.

## To draw it again

As in `../README.md`, with `--torn-falls` for the falls and `--cliff-feet` for the ground. The eyes: `fall0:5:1.7`, `fall1:5:1.7`, `fall2:5:1.7`, and 597's own for the ground, given to all three versions as `at<x:y:z>><x:y:z>`.
The bench drew lawn inside the rock's squares without its near detail, where the game gives it; that is mended, and all three versions here are drawn so.
A round on a fall's shape takes seconds: `ashorelaid.dll falls-again <kept folder> --worn -torn-falls`.
