# The island cut in two, as a page to sail and walk in

Brief 421. One sails a raft past the island and through it, steps onto the beach half way, and climbs to the stone wedged over the water and to the top. The rock, the ground, where a body stands and the answers the wind is held to come from the game's own C# (`core/Experiments/CloudPeak/CutPaged.cs`); the drawing is the page's own.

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
| `paints.js`, `shapes.js` | the shaders; trees, raft, people, cairn |
| `main.js` | loads, draws, listens; an island is `#red` or `#honey`, with a place: `#red-by`, `-mouth`, `-beach`, `-stone`, `-landing` |
| `sound.js` | wind, water, oars and a shout, which come back between the walls later and stronger toward the middle |

The raft's own pace, the light, the haze that lies low and the sea are the page's, not the game's. An island is some 13 to 15 MB to fetch and 1.1 to 1.3 million triangles; how fast that runs on a real computer or phone has not been measured (the page draws fewer dots when it falls behind).
