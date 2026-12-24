# A thousand lamps at the price of ten (brief 369)

The city above the clouds took 7.6 ms a frame by day and 15 to 16 by night over the whole town on the user's PC. The brief took the lamps for the cost.
**They are not.** The page to time is `pages/peak-lamps`, beside `pages/peak`. No frame was timed on a card here.

## 1. Where the night's time goes

**A night costs what a day costs, from the same eye.** What differs is where one looks: over the whole town costs about three times what looking out over the
clouds does. So 7.6 and 15 to 16 are probably two eyes, not two hours: please time both hours from one eye (the numbers below: `whole`, `head`, `out`).

Milliseconds of a processor drawing 640 x 360 with no card, a computer's settings (`tools/walk-page/times.mjs`; the same take twice differs by some 8%):

| | whole, noon | whole, night | head, noon | head, night | out, noon | out, night |
|---|---|---|---|---|---|---|
| before | 924 | 922 | 710 | 753 | 323 | 289 |
| after | 936 | 861 | 712 | 767 | 273 | 267 |

- **The lamps:** the page has laid their light once, walls' shadows and all, since before this brief (`page/light.js`): two reads a pixel, day and night, for 139 lamps or 1,200. Taken out of the rock's shader they save 110 of 6,378.
- **The glow round them:** 11 of 922 ms, the same by day.
- **The great clouds:** no dearer by night (137 and 126 ms). Their veil over the town was ten layers of the whole screen.
- **The rock** was the dearest pixel by far: some 75 noises, each reckoning eight chances, most of them of grain too fine to be seen and then multiplied by nothing.

## 2 and 4. What was done

Laying the lamps anew would have won nothing, so the time was taken where it was:

| | before | after | how |
|---|---|---|---|
| a pixel of bare rock, 6 cm wide | 8,363 | 3,350 | grain too fine to be seen is not reckoned; the page reads its noise (`page/grains.js`) |
| the same, 40 cm wide | 8,363 | 2,882 | |
| a pixel of a house | 2,173 | 1,424 | the flat noise read, not reckoned |
| houses painted, in screens, over the whole town | 0.74 | 0.46 | hidden ones are found by depth alone first; a computer only |
| rock painted | 0.45 | 0.37 | |
| the clouds' veil, ms with no card | 103 | 43 | only where cloud stands, and no layer past the last thing it could veil |

The first four numbers are what Mesa's compiler reckons for an AMD card (`tools/walk-page/cost.mjs`), not milliseconds.

**Half?** Put together (cycles times pixels painted, clouds and veil with them) the whole town by night comes to about half of what it was: some 9,300 to 4,500 a screen pixel. **That is an estimate and may flatter:**
the compiler counts a texture read as cheap, and corners, thin edges and the browser are not in it. The processor's own frames fell by only 7%, for to a processor a texture read is dear. The PC decides.

It costs 5.3 MB more on the card and about 0.2 s more when the place opens.

## 3. The picture

![](six-eyes-by-night.jpg)

Before on the left. Six eyes, 1600 x 900, the clouds begun at the same frame. The same take twice differs by 0.04 of 255 on the mean; before and after by 0.01 to 2.5. What differs is the rock's grain, of the same kind
in another place past 64 corners from the middle, and smoke and nets before the sky, which the veil used to paint over and does no more. Lamps' light was stopped by walls already.

## The game today

- **No pixel asks many lamps there either.** `CityLamps` lights four posts at most, the nearest within 45 m, and each inn its own; Unity's clusters give a pixel only the lights that reach it. The rest of a town's lamps are flames that light nothing. There is no `WayLamps` on this branch.
- So laid light (`World/LaidLight` on `feature/dark-places`) would save the game little; it would make a town **lit by all its lamps, with walls' shadows**, for 16 bytes a corner. That is a look to choose, not time to win.
- **Built here, for it is the same rule:** `BrokenRock.hlsl`, `GorgeRock.hlsl` and `RockColumns.hlsl` leave out grain too fine to be seen, moss where there is none, stones too small. No switch: the picture is the same. It compiles for D3D11 and Metal; **not seen in Unity**.
- **Not built:** the rock's noise read from a picture, as the page does. It halves a rock pixel again by the same compiler, and needs its picture handed over by a component and a look in Unity.

## 5. The other pages

| Page | Would it gain? |
|---|---|
| the crown (`pages/peak-crown`) | yes: its rock 5,363 to 2,738, its ground 5,567 to 2,739, by the flat noise read. Its clouds (`sea`, `pour`) are its dearest and gain nothing |
| the hollow (`pages/hollow`) | no: its light is laid on its corners and its paints reckon no such noise |
| the black river (`pages/black-river`) | hardly: its rock is 2,092 already. Its running water is the dearest, 6,347; it asks four torches, which are carried |

The crown's page is another branch's; nothing of it was changed.
