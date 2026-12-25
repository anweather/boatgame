# The round after the evening, pictured (25 December 2026)

Two places, each before (`batch/evening-2026-12-25`) and after (`stack/after-the-evening`), and as `-true-size` makes them, which is off. Without Unity; the rock, the sea, the sky and home's plants by the game's own shaders. What was joined: [`docs/work/after-the-evening.md`](../../../work/after-the-evening.md).

| | before | after | with `-true-size` |
|---|---|---|---|
| The Evening Door from a raft, about 400 m off | [1](door-400-m-1-before.jpg) | [2](door-400-m-2-after.jpg) | [3](door-400-m-3-true-size.jpg) |
| Home's cape from the water | [1](cape-1-before.jpg) | [2](cape-2-after.jpg) | [3](cape-3-true-size.jpg) |

**The crest, four times as large:** [door-crest-four-times.jpg](door-crest-four-times.jpg), the same three from the top.

- **The crowns without a trunk were the pictures' fault, not the game's.** From 135 m on (a small tree) to 750 m (a tall one) the by-hand bench drew every tree as a crown alone, and saplings as broad dark domes. The game's far tree has a trunk, and its saplings are not drawn past 110 m. So most of what floated is not there at all in the game.
  The second piece brought `--as-game`, which draws the tall trees by the game's own shape; now it draws every wild kind so, and the plain stand-in stands on a trunk too.
- **A fault of the joining, found here and mended:** with `-true-size` the crest's trees were flat dark plates, shortened by the evening's rule of height and by the wind both. Now by the wind alone.
- **Home's cape** is the same before and after, to one step of 255. With the switch the trees at the cape's edge lean to the right, away from the wind. The small yellow-green diamonds are the bamboo's far crown, as before.
- Nothing is see-through or without paint in the six. The rock's lowest thirty metres are pale by the haze the evening gave them.

```
node core/Experiments/E1625/pictures.mjs <folder> --only coming:raft --as-game [--truly] --rock unity/Assets/StreamingAssets/EveningDoor
node tools/ashore-bench/bench.mjs draw 1 home <folder> --plants [--truly] --fov 42 --size 1600x900 --eyes "-770:-430:3>-715:-140:28"
```
