# The sea from below, in the browser (brief 318)

The water under the surface as `-under-clear` draws it (#1493), laid into the walking page: `tools/walk-page/page/under.js`. The first place is the reef off home's beach, `pages/under`.

| | what to see |
|---|---|
| [beside.jpg](beside.jpg) | the sea bench's picture (left of each pair) and the browser's (right), the same eye, way and field of view |
| [life.jpg](life.jpg) | a school over the kelp, the moon from 2 m, the shallows from the beach, half above and half below, stirred water at night, something large beyond the edge |
| [swim.mp4](swim.mp4) | going under, through a school, over the lip, and by night, by the page's own keys |

- **The same sums.** `UnderClear.hlsl`, `UnderSurface.hlsl`, the drops of `UnderLine.hlsl` and the three stages of `SmallWaves.compute` are turned, not written again; swimming, breath, the waterline, the surge, the schools and the
  reef's shapes come from the C#. `under.test.mjs` fails when either parts from the game.
- **Not the same in the pictures.** The bottom is not laid out alike: the bench's home island was made on another branch, so its patches of coral stand elsewhere and its lip lies nearer; the four views at the lip were moved out to this one's.
  The bench has no fish. The page's sun and sky are its own; its sand is yellower.
- **The page's own, not the game's:** the turtle (the game has none), the large one's path, the sea's colour seen from above, the sparks of stirred water (the game lights the surface, not the water below), swimming faster with Shift (1.9 m/s for 1.2),
  eight shoals set by hand near the beach (the island's own seed has two there), coming to again at the last air.
- **What a stranger said** of four pictures: a tropical reef from the waterline; would follow the fish over the edge. Worst: the coral is blunt and smooth, its shapes few. It has grain near the eye since (not on a phone); the shapes are the game's.
- **Weak:** past 9 m down the game grows nothing, so the slope to 25 m is bare sand. The view does not waver through the surface from above. Land is not seen in the window from below.

## What it costs

Counted, not timed on a real card: this machine has none. The page says its own milliseconds under `#debug`, the card's too where the browser tells them.

| at 1280 x 720 / 390 x 844 | a computer | a phone |
|---|---|---|
| most triangles in six views (`under-cost.mjs`) | 414,000 in 170 draws, at the line; 326,000 and less under it | 142,000 in 41 |
| the page's own sums a frame | 1.1 ms | 2.9 ms, slowed four times |
| small waves | 54 passes of 256 x 256 | 18, one square a frame |
| places in the ground's program that read a picture | 9, 11 with the water | the same |
