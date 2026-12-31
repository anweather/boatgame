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

![Five metres from the fall](pictures/fall-5m.jpg)

**Frames, 2560x1440, by day unless said:**

| | Second build | This one |
|---|---|---|
| Home's village | 82 to 94 | 93 |
| Valley: mouth, meadow, lake | 84-92, 119, 90-97 | 108, 134, 87 |
| Valley: fall from 17 m, **from 5 m**, ledges, cliff | 95-104, -, 122, 114-126 | 141, **154**, 129, 127 |
| Castle town: bay, quay, market, market after dark, hall | 79, 145, 65, 93, 79 | 114, 165, 80, 120, 102 |
| Castle island: gate, village, red gates, shrine | 98, 214, 135, 136 | 111, 235, 148, 150 |
| Worn, jungle and tall islands | 131 to 140 | 144, 172, 131 |
| Rock at 30 m | 129 | 143 |

**A correction to the second build's list:** the hangs of 0.1 to 0.35 s from the plans of fog and calm come when a script sets the clock back. With the clock left alone 80 s
in the valley had none. They are no fault a player meets.

## Faults, those for the fourth build first

1. **The three shaders above.** Without the mend the build is refused. Nothing else seen here must hold it up.
2. **The ropes of the fall end in straight cut edges** on top of the foam, and nothing splashes where they land. Seen from 5 m, not from 17.
3. **A straight-sided lane** about 60 m wide runs from the near village's beach to the reef: other sand, no coral, a dark line along one side. Plain from above, faint from the beach.
   ![The lane](pictures/near-isle-lane.jpg)
4. The bare hill of the first six seconds, above.
5. The river's water still ends in a sawtooth at the sea.
6. The wishing board is laid in one go, once a game: 0.09 to 0.14 s of standing still (`TradeInPlay.Update`), about a minute after the start.
