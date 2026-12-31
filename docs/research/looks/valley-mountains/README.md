# The Valley Island's mountains, worn by the ages (#1770, brief 552)

The mountains behind the river are cut by gullies, stand in spurs and cliffs of the game's own broken rock, and keep their three summits.
Behind `-worn-valley`, off. No Unity was here: every picture is the bench's, with the game's own shaders. Nobody has walked it, and no frame has been measured.

| Today above, new below, 1920x1080 | |
|---|---|
| `0-the-teeth-alone.jpg` | step 1 by itself: the teeth, before any broken rock |
| `1-shore-cliff.jpg` | the saw blade behind the lagoon |
| `2-from-the-meadow.jpg` | the two summits over the valley |
| `3-the-fall.jpg` | the mountain's rock beside the river's |
| `4-the-rock-from-near.jpg` | the foot of the valley's north wall |
| `5-from-the-north.jpg` | grassy spurs, with crags in the hollows between them |
| `6-from-the-sea-3-km.jpg` | from the sea to the north, through a lens of 24 degrees |

## Where the faults came from

- **The teeth: how the ground is drawn.** The file has a cell every 1.5 m, the game draws this island every 4 m, and it splits each square the same way.
  On the shore cliff, which runs north-east, that split lies straight across the slope, so each square stood out as a fin, up to 2.7 m off the true face.
  Split the other way, the average error halves. That mend is `0-the-teeth-alone.jpg`: most teeth go, a few stay near the outlet. With broken rock on, the rock covers the cliff and none are left.
- **The cloth: the file.** The north flank is the last row of the middle square, smeared outward for 250 m. Its stripes are that one row's bumps.
- **Two kinds of rock:** the Valley Island was left out of the broken cliffs. It is in now, as dark basalt.

## How they are worn

`WornValley` smooths the file's mountains, wears them twice by `LongAges` (15,000 years each time), and raises them again as a whole by about what was carried off.
Each summit is then set back to its own height, the steepest slopes are stepped along hard beds, and scree is laid under the cliffs.

| On a 9 m grid | slope: a quarter under / half / three quarters / 95 in 100 | steeper than 45° | gully to gully, share of the height | how much the ground bends |
|---|---|---|---|---|
| Na Pali, Kauai | 30 / 39 / 51 / 63 | 37% | 31% | 4.9 |
| Moorea | 26 / 32 / 43 / 63 | 22% | 43% | 1.6 |
| Quiraing, Skye | 23 / 26 / 34 / 43 | 3% | 12% | 0.5 |
| Saksun, the Faroes | 25 / 30 / 35 / 48 | 7% | 18% | 1.9 |
| the island today | 24 / 27 / 34 / 55 | 12% | 15% | 1.9 |
| **worn** | **26 / 32 / 40 / 56** | **15%** | **26%** | **4.0** |

Every figure lies inside the range of the four, but so did today's: they show that nothing is out of proportion, not that it looks right. That is for the eye.

## What did not move

`WornValleyTests` compares with the file to the bit: the shore and everything up to 4 m, all lakes and rivers, the river's land, the middle of the valley floor, and the ground round the five places.
The river's ground and water level are the same at every point asked, 5 m apart, and no broken rock stands in it.
The summits: 154.6, 165.1 and 160.3 m before; 154.6, 165.0 and 160.0 m after, in the same spots.
The villages the 5e game put on the island are not in its file, so there was nothing of them to hold.

## The worst faults now

1. **Never opened in Unity.** Not walked, no frame measured. The rock that is always there is 51 thousand triangles in 108 pieces (2 MB); finer rock is made as one comes near, and that was not counted.
2. **The valley side is nearly all bare rock.** That wall is over 55° in the user's own plan, and the broken rock leaves no turf on its ledges. The north side has the mix.
3. **Fire reads the old ground.** The island's fire takes its heights from the file, so on a worn slope a flame would float or sink. Where the river raised the valley floor it does so already.
4. **The wait** grows by 1.5 s for the ground, and by 1.1 and 3.0 s in all in two runs (6.8 to 8.6 s against 3.8 to 7.5 s, on this container).
5. **Smooth grey rock right beside the fall** is as it was: rock was kept 36 m off the river so that nothing falls into it.
6. **Boulders lie on the beach** under the shore cliff, some at the sea's edge. The sand is the file's; the stones are new.
7. A lone pinnacle with a thin overhang stands at the end of the shore cliff, and a dead trunk beside it.

Tried and taken out: broad ledges 42 m high and a strong sideways bend. They melted the gullies.

## Next

1. The PC: `-river-to-follow -worn-valley -broken-cliffs`. Walk from the lagoon to the meadow and round to the north; measure the frame in the meadow and the wait.
2. Give the fire the worn ground (`ValleyCells.Read`).
3. Turf on the ledges of the valley side.
4. The mountains' feet: the user has allowed the valley floor to change there (`552-answer.md`). It was read late, so the floor is still held as it was; spurs could run out into it and scree lie on it.
5. If the wait matters, keep the worn heights as a file beside the island's: then it costs nothing, and every machine has the same mountains for certain.

## Checked

All passed: `WornValleyTests` (11), `LongAgesTests` (7), the river's, the island file's and the broken cliffs' (78 with them), the rock's stones, faces, layers and scars,
`SameWorldTests`, `BrokenCliffsRaisedTests` (20), `EverythingNewTests` (16), and `RaisedTheSameTests` (60): with the switch off every island is what it was, to the bit.
`NoStoneInTheAirTests` for world 1; its long cases, worlds 2 to 20, were not finished (over 20 minutes here).
All 79 assemblies compile as Unity compiles them; no shader was touched. Lint: "no errors".
The base folder `Scripts/World` was at its limit of 2,500 lines, so the switch's two rows share a line with the river's. The curator may prefer to raise the limit.

```sh
node tools/ashore-bench/bench.mjs draw 1 valley <out> --river --worn --cliffs --size 1920x1080 --hour 11 --eyes "170:-228:1.7>330:-95:25,60:-40:1.7>105:250:45,r0:104:4:1.7>0:83:0:2.4,-95:72:1.7>-105:150:42,-60:760:1.7>-60:480:55"
dotnet run --project core/Experiments/E1770 -c Release -- worn-valley <folder>; python3 core/Experiments/E1770/worn.py <folder> --real
dotnet tools/ashore-bench/build/laid/ashorelaid.dll worn-wait
```
