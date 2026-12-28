# Erosion: one rule, two clocks (#1770, brief 486)

An island worn by thousands of years of water, one storm along its longest stream, and a town's bank that is kept or forsaken.
**The page is on the branch `pages/erosion`** (`index.html`). It runs the C# itself, turned to JavaScript. Nothing is joined to the game yet.

| Look at | |
|---|---|
| `island.jpg`, `valleys.jpg` | the jungle island (seed 1, 537591808) before and after 25,000 years |
| `years.jpg` | from above: today, 10,000, 25,000 and 50,000 years |
| `real.jpg` | Moorea, Kauai and ours, lit alike |
| `storm.jpg` | the storm at its height; before beside after, the bank forsaken |
| `bank.jpg` | from the bank after the storm: kept, let go, forsaken |
| `beach.jpg` | the closed beach, the storm through it, just after, six days after |
| `valley.jpg` | the Valley Island |
| `page.jpg` | the page with its dials |

## Does it look like water did it?

My own eye only; no stranger has been asked.

- **From above and from the ridge: yes.** Sharp crests, spurs, and valleys that open downhill. Beside Moorea our valleys are straighter and more alike, and none has eaten back into a broad bowl.
- **From the bank: yes for the forsaken one.** The outer bank stands raw and scalloped, and gravel lies inside the bend.
- **The beach is the weakest.** The storm's way through the sand has too straight an edge, and the bar is one smooth hump.
- **The Valley Island gains least.** Its mountain is cut well, but the rest is a flat table with thin streams on it.

## Measured

| | relief at three sizes, % of the peak | streams that join | peak |
|---|---|---|---|
| Moorea | 4.4 / 3.2 / 2.0 | 74% | |
| Kauai | 4.2 / 3.4 / 2.4 | 57% | |
| the jungle island today | 2.5 / 1.1 / 0.5 | 34% | 269 m |
| after 25,000 years | 4.1 / 2.4 / 1.2 | 56% | 232 m |
| after 50,000 years | 5.1 / 3.0 / 1.6 | 56% | not read |
| the Valley Island today | 3.8 / 1.8 / 0.9 | 56% | 165 m |
| after 25,000 years | 3.7 / 2.0 / 1.1 | 58% | 141 m |

- **Time:** 0.4 to 0.7 s an island in .NET (the bar was 2 s); about 4 s in a browser, a storm included.
- **The shore:** 17 landings on the jungle island against 16 before. In the 12 m next to the sea 12% of the ground moves by more than 10 cm; nothing is worn there but by the streams' own beds. The Valley Island's landings were not counted.
- **A nudge.** Every other cell by a 65th of a millimetre: 999 in 1,000 move under 1 cm, the most 20 cm (falling drops: metres). One cell in a hundred by a whole centimetre: 99 in 100 move under 33 cm, but a few move 5 m, where a stream takes another way.
- **The same everywhere:** .NET and the browser give the same ground to the bit on both islands, storm included (`page.test.mjs`). A Mac was not tried.

## The rule (`LandPlan/Erosion/`)

`WaterCuts`: a cell cuts by the root of the water that drains through it times its slope, more in soil than in rock; what is cut is carried and lies down where it flattens; what is too steep slumps.
Heights are whole numbers, and every sum stays a whole number a `double` holds exactly.

**The long ages** (`LongAges`, `StreamBeds`) are solved from the sea upward (Braun and Willett 2013), in four grids, each half as coarse as the last. I took this way because it is calm. #1543's grown ridges were not needed as a start.
One bed of rock in three is hard, and the rock is softer in patches. After that each stream gets its bed: bends about eleven breadths long, a flat floor, a steep outer bank.
**Not made:** a fan at the mouth in the long ages. Only the storm lays a bar there. The bends are drawn by that known measure; they are not grown by the water.

**A storm** (`StormGround`) works on half-metre cells along the last 340 m, the beach and 48 m of sea, in steps of a minute. 38 minutes of full rain gives 42 steps that cut; the page plays 40.
A bed has settled to its usual floods, so only what is more than that cuts: the outside of a bend, and loose sand. On the jungle island it takes 535 to 707 m3.

| The most storms may ever cut | | Why |
|---|---|---|
| a bed | 1 m (1.2 m in beach sand) | a crew can still ford it, and the drawn bed stays under its water |
| a bank | 1.3 m deep, 0.6 to 1.6 m back; 1.7 to 4.7 m where forsaken | a house 8 m off still stands |
| elsewhere | 10 cm | paths and plants stay |

Ten storms on end keep to it (tested). Rock is not a layer of its own here: this bound stands for it. **Hillsides do not move in a storm yet:** no rill is cut above the banks.
The sea has mostly closed the beach again after six days. A bed fills slowly; a bank never comes back.

**What friends and saves need.** `StormHours` reads each minute's flow from `RunOff`, so from the clock and the weather's past; nothing need be sent. To be sure of it a host sends 4 bits a minute, about 20 bytes a stream a storm. In a save, a stream's whole change packs to 5 to 7 KB at 2 cm.

**Upkeep** (`BankKept`): stones, stakes and willows, a piece a metre, each bearing a different neglect.

| the town's 40 m after one storm | ground lost |
|---|---|
| kept | 0 m2 |
| let go (half) | 3 m2: bites where a piece is gone |
| forsaken | 98 m2 |

## What it would take in the game

**The worst risk first: the long ages move the ground under everything already placed.** Ways, sites, homes, palms and landings are found on today's heights, and the tests hold them by digest. So the ages must run before anything is laid, and every made island is new after it. Old saves would find other land.
The second risk is the start: heights use the machine's own sine. Rounded to a centimetre they agree nearly always, but where they do not a stream may lie metres off. The host should send its ground's digest, and the ground if it differs.

| What follows | the long ages | a storm |
|---|---|---|
| the drawn ground | yes, if worn before `GroundStep` | not today: made once. `FineGround` already lays finer skin in a hole of the grid; a stream needs one it can change |
| the ground one stands on | yes, the same grid | not today: a collider is baked whole. The skin needs its own, in short pieces, baked on a worker |
| plants, palms, rocks | yes, placed after | not today: those on lost bank must be taken away or fall |
| paths and houses | yes, laid after | kept off by the bound; a path at a forsaken bank must be cut or moved |
| the sea's shore (`_SeaBed`, `SurfStep`) | yes, read after | not today: its picture must be made again for the beach and the bar |
| the brown water, the falls | yes: `Gullies` finds better gullies | its water stands on the bed: give it the new one |
| the Valley Island | through its file, made once | its chemistry cells are 1.5 m; leave them |

**Cost.** The ages: none in a frame, half a second more on the worker as an island is made. A storm: about 3 ms a step in .NET, a step a minute, on a worker; what a frame pays is handing over the changed mesh and collider. That was not measured.

**Order.**
1. The ages on made islands behind a switch, before anything is laid; count landings, ways and sites over seeds 1 to 20.
2. The Valley Island's file made anew, its places held still. Here only its lowest shore is held, not its places.
3. The fine skin along one stream, still.
4. The storm on that skin; then the beach and the sea's bed.
5. Upkeep, with the paving's dial (#1769).

## Known on the page

Trees stand over a bank that has gone. A side stream shows as a thin ribbon outside the fine ground. In flood the brown water still meets the sea in a line. The town, trees and light are stand-ins.
All 9 shaders draw by Direct3D 11 with Microsoft's own compiler, under Wine; no Windows machine and no real graphics card was used, so its frame rate is unknown.

## Again

```sh
node tools/erosion-page/make.mjs <folder>                      # the page
node tools/erosion-page/look.mjs <folder> <pictures> a:bank:frame=21,kept=0,bare
node tools/erosion-page/windows.mjs                            # the shaders on Windows
node --test tools/erosion-page/page.test.mjs                   # .NET and the browser agree
python3 core/Experiments/E1116/real.py <real>
dotnet run --project core/Experiments/E1770 -c Release -- measure <folder> <real>     # or: storm <folder> dome
```

Tests: `LongAgesTests` (7), `StormGroundTests` (7). The other tests of the islands were not run, as nothing there reads this yet. Unity compiles it (`unity-compile.mjs`); it was not opened in Unity.
