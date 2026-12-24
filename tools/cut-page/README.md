# The island cut in two, as a page to sail and walk in

Brief 421. One voyage of some nine minutes (Shift hurries): from a kilometre off, where the island is whole, along it until daylight opens through it, in with the wind come round behind, gusts seen on the water before they are felt, under the wedged stone and out into the evening. One may step ashore half way and climb to the stone and to the top. Whoever has been through once may choose places, the other island, the wind and the hour. The rock, the ground, where a body stands and the answers the wind is held to come from the game's own C# (`core/Experiments/CloudPeak/CutPaged.cs`); the drawing is the page's own.

```sh
node tools/cut-page/make.mjs            # both islands and the page into out/ (needs .NET 8), a minute and a half; --page: the page alone
node --test tools/cut-page/cut.test.mjs # its wind is the game's, a raft gets through, is put out again, rows; a body walks from the beach to the stone and the top
node tools/cut-page/see.mjs <folder> red-mouth:sail=190,red-stone:t=0.8 [--phone]
node tools/walk-page/windows.mjs red,honey --out tools/cut-page/out   # with the windows.mjs of feature/walk-page-third: Microsoft's compiler asked about every shader
node tools/cut-page/publish.mjs "what changed"                       # out/ on to pages/island-cut-in-two, that branch only
```

| `page/` | What it does |
|---|---|
| `sums.js` | the rules: the wind (`CutWind`, line for line), the raft, the feet; no drawing |
| `voyage.js` | where the voyage begins and turns in, its wind, its hours, the gusts that run up the cut (the page's own: the game's gusts are not in it) |
| `paints.js`, `shapes.js` | the shaders; trees, raft, people, cairn |
| `main.js` | loads, draws, listens; an island is `#red` or `#honey`, with a place: `#red-voyage`, `#red-by`, `-mouth`, `-beach`, `-stone`, `-landing` |
| `sound.js` | wind, water, oars and a shout, which come back between the walls later and stronger toward the middle |

The raft's own pace, the light, the haze that lies low and the sea are the page's, not the game's. An island is some 13 to 15 MB to fetch and 1.1 to 1.3 million triangles; how fast that runs on a real computer or phone has not been measured (the page draws fewer dots when it falls behind).
