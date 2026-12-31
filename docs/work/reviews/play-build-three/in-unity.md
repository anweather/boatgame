# The third play build in Unity (30 December 2026, the PC)

**The build was refused, for a fault the fourth build's branch has too. It is mended here and not yet built again.** The player Unity made all the same lies in
`unity/Builds/try-full-speed-3`. It runs, and it was walked by script in the evening, with nothing beside it.

## What refused it

Three shaders asked for the same word twice in one pass, once for the vertex stage and once for the fragment stage: `BrokenCliff`, `Spray`, `CutLeaf` (in three
passes). Unity 6 calls that an error, 14 in all, and `build.mjs` takes no build with a shader error. The split came with `perf/first-seen` (bef319e80), counted
without Unity to save forms. The cliffs' shader had 480 forms to compile, the greater part of the build's 46 minutes.

- **Mended:** one declaration a pass, for both stages, as in the second build. `FormsNeverMetTests` asked for the split; it now asks for one.
- **It cannot come back:** a rule in the lint (`tools/work/rules/wordstwice.mjs`) finds it without Unity.
- `stack/play-full-speed-4` and `perf/fewer-forms` have the same lines. **They need this mend before they are built.**

Mended beside it: in `UnderfootStep` the mark that runs a method at the start had slipped onto `Grass`, which takes arguments, so Unity did not run it. No player would have seen it.

## The memory it took

A fresh Editor, the scene laid before, nothing else of ours beside it ([a line a minute](memory-while-building.csv)):

| | |
|---|---|
| Free before | 20.3 GB of 31.1 |
| Least free | **2.7 GB, in the first minute**; then 3.1 to 3.8 GB for 40 minutes |
| Unity itself | 16.2 GB at the most, then 14.3 |
| Its 16 shader compilers | 4.1 GB at the most |
| All that was promised to programs | 29.2 of 48.1 GB |

So the fourth build needs about 18 GB free at its start and nothing beside it: no b## Its ten minutes, walked by script

Nothing ran beside it but Firefox and an idle Blender. In the first two walks two small light bakes ran; no number moved for it.

| | Seen |
|---|---|
| Palms, bushes and flowers at home (start 1) | right: each where it was, its own colour, none heaped |
| The nearest worn island from 1 km, and again from 2 km off | whole, with its brooks; at once the second time. **The first time a bare dark hill stands there for about six seconds**, then its trees come in one go |
| Home's walls, floors, far rocks | solid, no hole, no flicker in the stills |
| The valley twice (start 4) | the same rock both times; ropes of water over dark columns; brown and calm |
| Castle town and castle island (2, 3) | whole, no square missing or coarse |
| Rocks and fisher at sea (8) | as in the second build, no pink |
| The village over the water (1) | Keo comes down to the beach and asks, a raised hand is her yes, she rides on the raft and talks |
| Two evenings, two copies joined on this PC (9) | first evening: the pole goes and the hens are out, the same places and people in both copies. Second: the late boat is out in both, with a lamp nobody can see (fault 2). No exception. |

![Five metres from the fall](pictures/fall-5m.jpg)

**Frames, 2560x1440, by day unless said:**

| | Second build | This one |
|---|---|---|
| Home's village | 82 to 94 | 93 |
| Valley: mouth, meadow, lake | 84-92, 119, 90-97 | 108, 134, 87 |
| Valley: fall from 17 m, **from 5 m**, ledges, cliff | 95-104, -, 122, 114-126 | 141, **154**, 129, 127 |
| Castle town in its first two and a half minutes: bay, quay, market, after dark, hall | 79, 145, 65, 93, 79 | 114, 165, 80, 120, 102 |
| Castle town after that: bay, market, hall | not measured | 137, **128, 145** |
| Castle island: gate, village, red gates, shrine | 98, 214, 135, 136 | 111, 235, 148, 150 |
| Worn, jungle and tall islands | 131 to 140 | 144, 172, 131 |
| Rock at 30 m | 129 | 143 |

**A correction to the second build's list:** the hangs of 0.1 to 0.35 s from the plans of fog and calm come when a script sets the clock back. With the clock left alone 80 s
in the valley had none. They are no fault a player meets.

## The four slow places

| | Before | Now | The card alone |
|---|---|---|---|
| Home's village, first minute | 55 | 74 to 76 | 9.7 to 11.3 ms |
| the same, after two minutes and more | | **93, 94** | 10.6 ms |
| the same without `-dark-places`, first minute | | 86 | 9.8 ms |
| the same with `-no-depth-first`, first minute | | 75 | 10.1 ms |
| Castle town: market, after dark, hall, bay | 78, 103, 66, 113 | **145, 185, 151, 152** | 5.0 to 6.6 ms |

- **The dark places are not guilty:** the card needs the same with and without them. Laying depth first is worth 0.4 ms at the most.
- `JOINED meshes keep no copy in main memory` and `119 MB of faces kept` stand in the log.
- The home try stood in the open sea, 700 m from home. It stands in the village now, and so does the litter's.

## The litter

`LITTER home 37217 KB/s, 58.5 sweeps/min, 97 ms | city 1736 KB/s, 1.5, 20 ms | castle 2715 KB/s, 3.0, 191 ms | sea 1594 KB/s, 3.0, 15 ms`

- The number at home is the first two minutes, while the near village and the castle are made on the side. Later in the same game: **2,830 KB a second**, 6 sweeps a minute, longest frame 14 ms.
- **The piece's promise (42 KB at home, 4 at sea) does not hold in the game.** Something throws away about 7 KB a frame even on the open sea. A player feels little of it.

## Faults, those for the fourth build first

1. **The three shaders above.** Without the mend the build is refused.
2. **The late boat's lamp did not glow, so the second evening showed nothing to find.** The boat is out and old Neth sits in it, but his lamp is a dull brown lump, and from the beach
   the sea is dark. The glass asks for a glow its material has switched off. **Mended here, not yet seen in Unity:** his lamp and the one on the stake have the raft lamp's halo now, with its
   point of light far off (`LastBoatInPlay`, `LampGlow`). The coal of the hoop game (`BetweenDrawn`) and the pot's coals (`PotInPlay`) ask in the same way and most likely do not glow either: look at them.
   ![His lamp, brown](pictures/late-boat-dark-lamp.jpg)
3. **The hall and the rooms of the castle town jump from grey to warm** about 80 s after the town stands, 155 s after the start: their light is worked out so long.
   Until then the hall looks like fog, and all of the town runs a third slower, for the work takes nearly every core. In the lit hall the left wall and its window are pitch black with a ragged edge.
   Best: hand the light in with the build, as the cliff's rock is; or let it in slowly over some seconds.
   ![Before, and one picture later](pictures/hall-grey-then-dark.jpg)
4. **The ropes of the fall end in straight cut edges** on top of the foam, and nothing splashes where they land. Seen from 5 m, not from 17.
5. **A straight-sided lane** about 60 m wide runs from the near village's beach to the reef: other sand, no coral, a dark line along one side. Plain from above, faint from the beach.
   ![The lane](pictures/near-isle-lane.jpg)
6. **Whoever comes along stands a step in front of the rower** and fills the view aft.
   ![Keo aboard](pictures/keo-aboard.jpg)
7. The bare hill of the first six seconds, above.
8. The first two minutes of any start are the roughest: home 75 frames instead of 93, a sweep every second, for all that is made on the side.
9. The river's water still ends in a sawtooth at the sea.
10. The wishing board is laid in one go, once a game: 0.09 to 0.14 s of standing still (`TradeInPlay.Update`), about a minute after the start.

**Not tried:** two machines; catching the hens and lighting the late boat in by hand; both players asleep (only one found a bed free by script); a passenger to the far shore; how it sounds.
