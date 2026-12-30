# Every island shaped by thousands of years of water (#1770, brief 544)

The ordinary islands' hills are worn by water before anything is laid on them, behind one switch, **`-old-land`, off**.
In each picture today is on the left and the new land on the right: from a raft 600 m off, from the beach looking up, from each land's own highest view. The same light and the game's own shaders, drawn without Unity by the ashore bench.

**Look first at** `moor.jpg`, `rust.jpg`, `jungle.jpg`; then `above.jpg`, all ten from above.

## What a player sees

| Kind | What the water made of it | Against today |
|---|---|---|
| `moor` | a real hill behind the beach; from its top a stream's valley, a saddle and paths | much better |
| `rust` | a flat-topped crag with gullies, a path up beside it | much better |
| `jungle` | a crest one walks along, green valleys either side, rock only in ledges | better from the top, the same from the beach |
| `pines` | a grey crag over the trees | better from the sea; the top is emptier |
| `palms` | a rocky crown on the green hill, a view over both islands | better |
| `organ` | the black wall opened into bays with green slopes | better from the beach; the top is plainer |
| `bamboo` | small hills; its gorge and bridge stay | a little better |
| `downs` | dry valleys, a wooded one with a stream | better from the top, the same from the sea |
| `thorn` | the tableland's edge cut into gullies | a little better |
| `cone` | hardly anything: it is young | the same |

**The three weakest:** the top of `organ` (a plain green slope where today paths cross white rock), the top of `pines` (bare turf), and `downs` from the sea, where nobody would see a difference.
No picture seemed to me worse enough to give a kind its old land back. That is my eye only; no stranger was asked.

## What keeps today's land

- **Home.** It is not one of the maker's islands: it has a ridge, spurs and streams of its own, its relief already near Moorea's. A trial (`home-trial.jpg`, right) left scars wherever its path, fall and streams must be held. Nothing of home changes with the switch.
- The Valley Island, the nine cities' islands and the dinosaurs' island. No castle island is on `develop`.
- **The big islands** (over about 950 m): they have valleys of their own on a coarse grid, and those sums cannot yet be told to the bit.
- Craters: wearing turned the rim into a comb. Spires, cays and shelves, islands under 60 m across the radius or 20 m high, and salt, glass, geode, whale, ice, coral, mangrove, mushroom, bird and giant islands.

## Counted: 160 islands of 20 worlds, the eight nearest home in each that can wear

| | today | worn |
|---|---|---|
| landings | 768 | 768 |
| shore one can land on, degrees | 36,231 | 36,306 |
| farmsteads, hamlets, villages | 64 | 64 |
| homes | 178 | 193 |
| ways, and their km | 1,307, 242 | 1,306, 246 |
| views a way leads to | 279 | 290 |
| finds at the ways' ends | 219 | 238 |
| gorges with a bridge | 5 | 6 |
| streams | 52 | 177 |
| hill lakes | 23 | **2** |
| ground flatter than 1 in 5, hectares | 6,065 | **4,711** |
| a way's steepest 3 m: middle, one in ten, worst | 0.26, 1.00, 5.69 | 0.26, 0.93, 3.27 |
| the footpath to the view, steepest: middle, worst | 0.49, 0.60 | 0.57, 0.60 |
| the view's height, m | 46 | 53 |

- Every island still has its way to a view, and nobody must climb steeper than today (0.60 is the footpath's own limit).
- **On single islands things move:** 10 of the 160 count a landing or two fewer and 11 count more; 19 have one find fewer and 36 have more; one farmstead has one house where it had two. The shore itself is not touched: three landings I followed had only moved with a path that comes down to the sand elsewhere, or were still there.
- Six islands lose a quarter to two fifths of their height (two pines, two thorn, a palm and a jungle isle).
- **The lakes drain:** water cuts through a hollow's lip in so long a time. Pools under the falls of the new streams stand in for them.

## The wait, and the same land for everybody

- On Mono, which the game runs on: **0.24 s more an island** over 40 islands; one, a jungle with a gorge, takes 1.05 s more, just over the bar. In .NET 0.11 s. It is on the worker, and an island kept in the cache is read as before. This is a cloud machine; the PC was not timed.
- Nothing new is asked in a frame, but steep green slopes now carry trees and plants: **the frame was not measured.**
- .NET and Mono give the same ground **to the bit** on 40 islands. The wearing starts from the hills told again in plain sums (`PlainHills`), for a machine's own sine differs in its last place. A Mac was not tried. The gorge's course still comes from the game's ordinary sums; it is rounded to a metre.
- Two friends with different switches are told so when one joins ("the other islands' hills worn by thousands of years of water").
- An old save's islands are other islands with the switch on.

## How it works

`IslandMaker/OldLand/`: `OldLandKind` has a line of numbers a kind (its age, how soft, how steep it stands, flat beds, bowls). `OldLand` runs the long ages on a grid and keeps only what they took or laid, in centimetres; `IslandShape` adds it to its height.
So the shore, beaches, cliffs' line and sea bed are untouched, and all that asks a height follows: ways, homes, plants, cliffs, the far shape.

New in the rule: the land first stood higher than it does today, or low islands only flatten; streams with enough water eat at their sides, so valleys get floors and open into bowls; a tableland's cap is always hard.
`YoungLand` looks at the island as it would have been, so its homes and its gorge are kept. `OldStreams` lays the water. On green kinds trees cling up to a slope of 1.25 and rock shows only above it.

## Proved

- `OldLandTests` (10) pass; `unity-compile` says all 79 assemblies compile; the lint says no errors.
- The core's plain tests with the switch off: two fail, `FilledGroundLookTests` (the bone city's ground) and `CityLandmarksTests` (seed 1's cliff city), and both fail the same way on `develop`. `NoStoneInTheAirTests` and `TwoWorldsLandFirstTests` are so slow here that they were stopped with every finished case green (15, the same as on `develop`, and 7), and so were the ends of the island maker's and the islands' suites; the classes that touch this were then run one by one, whole. Of the tools' tests, those of the ashore bench, the crossing, the work, the checks and the erosion page were run: 212 pass.
- Seen in the real game and walked on 29 December 2026: [in-unity.md](in-unity.md). Mended there: `f0e5265f1` (rust tablelands stay as today, green ground is not worn to sand, no lake spills over a gorge's wall) and `9c702b48b` (the broken cliffs leave the path to the view alone). **Still open: holes in the pine island's hill.**

## What comes next

1. Close the holes in the pine island's hill ([in-unity.md](in-unity.md), "Still broken").
2. The user looks.
3. Then perhaps: the big islands; ponds behind a hard ledge, to give some lakes back; more on the pines' and organ pipes' tops.

## Again

```sh
dotnet run --project core/Experiments/E1770Old -c Release -- sheet <folder> 1:538247296 [soft=90000 ...]   # one island from above, any dial turned
dotnet run --project core/Experiments/E1770Old -c Release -- count 1 10 8 on > worn.tsv                     # and `off`; then counted.py today.tsv -- worn.tsv
dotnet run --project core/Experiments/E1770Old -c Release -- bits 1 5 8                                     # prints of the ground, and the wait
dotnet run --project core/Experiments/E1770Old -c Release -- eyes 1 538247296                               # the four eyes, for:
node tools/ashore-bench/bench.mjs draw 1 538247296 out/ --old-land --plants --cliffs --gorge --size 1600x900 --eyes "<eye>,<eye>"
```
