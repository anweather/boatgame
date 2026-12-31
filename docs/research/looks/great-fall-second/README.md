# The great fall close by, and somebody's old fire behind it (646)

Behind `-great-fall`, off by default; it needs `-river-to-follow` and `-torn-falls`. 2026-12-31. Built on 634 (`../great-fall/README.md`).
**Nobody has opened this in Unity, and no frame rate is measured.** It is walked on the page `great-fall`: https://claude.ai/artifact/JQSNeyfSqBJtdKaNeauvz4 (private).

## Look at these

![](1-in-the-games-own-shaders.jpg)

![](2-the-old-fire.jpg)

The rock before, now, and beside the wall in the user's photograph of Sgwd yr Eira:

![](3-the-rock-beside-a-photograph.jpg)

## What was asked, and how it stands

| Asked | Now |
|---|---|
| 1. The rock looks melted | Beds with broken edges, cracks aslant, single blocks missing with dark corners behind them, angular blocks below, moss where spray and light meet. It costs 1,970 to 2,030 sums a dot, 2,450 to 2,640 before |
| 2. The pale ruled line at the foot | The wet path's shine is gone but for a few broken glints of puddle, and its edge is broken |
| 2. The saw-toothed edge at the water | Gone: the pool runs in under the bed, so the edge one sees is the rock's |
| 3. Streams alike | One broad, one middling, the rest threads; the gap lies off the middle |
| 4. Upright smears in the splash | Thrown drops and a thin mist |
| 5. The moor bare for 10 m | Heather, tussock and bilberry to half a metre from the edge, thin and low beside the water, none on the way |
| 6. 816 sums at 10 m | 632 to 682 from seven places at 10 m, under the valley's 686 |
| 7. The old fire | There; see below |

## The old fire

- In a dry nook 1.6 m deep in the back wall, off the path: a ring of stones with ash and charred ends, sticks laid over dry heather, more driftwood against the wall, peat stacked, one page under a stone. Nothing marks it and nobody speaks of it.
- **It is lit by the game's own rule for fires** (`PatchFire`): a lit torch held to it for about 8 seconds. An hour later it has burnt out. Rain never reaches it, for the rock over it is a roof to that rule; the same sticks under the open sky are put out. Both are tested.
- By night, lit, it is seen from outside through the gap in the water.
- On the page a button appears beside it, "Hold a torch to the old wood". The page asks the game's own C#; its flames are the page's stand-in.

## Walked

The reader of `NoPlaceHoldsTests` (from `bugfix/no-place-holds-second`, not merged), within 60 m of the fall, at 0.25 m:

| World | The path within 60 m, places come to | Places that hold a body |
|---|---|---|
| 1 | 151 of 151 | 0 |
| 2 | 120 of 120 | 0 |
| 8 | 129 of 129 | 0 |
| 9 | 141 of 141 | 0 |
| 12 | 154 of 154 | 0 |

I wrote a small program round that reader and told it one thing: under the bed the ground is the cut ground, not the coarse grid. The path farther off was not asked again. The page's body walks from the shore to the moor in 134 seconds, as before.

## What it costs

Counted, not timed: sums and picture reads for each dot the fall covers, before and now from the same eyes.

| From | Before | Now |
|---|---|---|
| 4 m | 610 and 4.3 | 566 and 4.1 |
| 10 to 12 m, the dearest of seven eyes | 806 and 7.1 | 682 and 6.6 |
| 41 m | 510 and 3.1 | 475 and 3.0 |
| behind it | 850 and 7.7 | 771 and 7.4 |

634's own eye at 10 m is not written down, so its 816 could not be asked again; these eyes read 711 to 806 for the old fall. Stones and rock are 415,561 triangles on the page, 479,551 before. But each sharp edge needs corners of its own, and what that does to memory was not measured.

## What is not right, worst first

1. No frame rate, and never seen in Unity. From behind, water still covers most of the picture.
2. **A lit fire is each player's own**: each game works it out from the torches it sees, nothing sends it, and it is not saved.
3. **The page cannot be taken up or read.** The game has no such thing yet, only the words "a journal page" in its list of camps. It is drawn, no more. The tool such a camp also holds is left out.
4. From afar the walls read a little like laid masonry: blocks of nearly one size in rows. The photograph's wall is more broken and more overgrown.
5. Close by, some corners where a crack meets a bed end in thin points.
6. The photograph shows its wall small and dark. Wikimedia Commons and Openverse both turned my searches away (too many requests), so there is no better one of sandstone or slate behind a fall.
7. The driftwood is pale and smooth, as all the game's river wood is.
8. The brown wedges in the river's steps below, and the flat cliffs at the page's landing, are as they were.
9. Nobody has listened to the roar.

One test was loosened: that the rock faces the side one sees asked for 95% of its triangles and now asks for 85% of its area, for blocks have sides.

## What comes next

- On the PC: `-river-to-follow -torn-falls -great-fall`, world 1; the frame rate behind the water, and the fire lit by a torch.
- The fire sent to the others and kept in the save, as the village's is.
- Then the walls: a few great unbroken faces among the blocks, ferns in the cracks.

## Checks

One tools test, `tool-paths`, fails for a line in `docs/research/speed/kept-on-disk/README.md` that this branch did not touch. 177 tests of the falls, the rivers and the fire pass, 9 of them new. All 87 assemblies compile, and both river shaders for Direct3D 11 and Metal, by the newer compiler and by Unity's older one. All of the page's shaders draw by Windows' own compiler under Wine. Lint: no errors.

## To do it again

    node tools/great-fall-page/make.mjs                    (--page: the page alone)
    node tools/great-fall-page/look.mjs <folder> 0/night,7/night --lit --led
    node tools/ashore-bench/bench.mjs draw 1 537591904 <folder> --river --plants --underfoot --torn-falls --great-fall --cliffs --layers --eyes "w16.6:13:3>1:-2:5"     (--count rivergreat or riverhollowed: the cost)
