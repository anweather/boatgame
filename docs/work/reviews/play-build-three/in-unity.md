# The third play build in Unity (30 December 2026, the PC)

**The build was refused, for a fault the fourth build's branch has too. It is mended here and not yet built again.** The player Unity made all the same lies in
`unity/Builds/try-full-speed-3`. It runs, and only the valley was walked with it.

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

So the fourth build needs about 18 GB free at its start and nothing beside it: no bake, no game, no big test.

## The valley, walked by script

![The fall](pictures/valley-fall.jpg) ![The meadow and the walls](pictures/valley-ledges.jpg)

- The rock is drawn, brown and calm, with no pink and no hole. The fall comes in ropes over dark upright columns.
- The river's water still ends in a sawtooth at the sea.
- Frames, 2560x1440, **not to be trusted**: tests and the lint ran beside most of it. Mouth 104, meadow 118, lake 86, fall 101, ledges 82, cliff 83.

Not looked at: everything else of the ten minutes, two copies joined, the four slow places, the litter.
