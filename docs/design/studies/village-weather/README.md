# The village in all weathers (`-village-weather`, off)

The home village's square in one place and six weathers, with its own people living them (`VillageDay`), and three more places. Drawn on
the kit bench by the game's own shapes, people, wetness and ground; no Unity has drawn any of it. Look first at **`4-after.jpg`**,
**`3-rain.jpg`** and **`7-dock-in-fog.jpg`**.

| Picture | What it shows |
|---|---|
| `1-dry.jpg` | The square at half past two, dry. Two children by the fire; the rest are at their work or resting |
| `2-first-drops.jpg` | The first drops, twelve seconds before it rains in earnest |
| `9-faces-up.jpg` | The same moment nearer the fire: a face turned up; behind the flames somebody squats to cover the fire |
| `3-rain.jpg` | Rain: the lid on the fire, the mats in, five under the great roof, one child who never went in |
| `8-under-the-roof.jpg` | The same shower from under that roof |
| `4-after.jpg` | Three quarters of a minute after it, a low sun: puddles where people walk, the fire open, the children out |
| `5-fog.jpg` | Fog by day, the lamps lit |
| `7-dock-in-fog.jpg` | The dock's end in that fog: whoever has the watch, with a lamp, by the bell |
| `6-signal.jpg` | 560 s before a storm's first gust: the great sail over the flame tree, from the landing |

Again: `BENCH_PEOPLE=$PWD/unity/Assets/Boat/People/Whole node tools/kit-bench/scenes.mjs docs/design/studies/village-weather/views.json <folder> --fine 1`
(about two minutes for four pictures).

## What each round changed

1. The square in all six. The fire's lid was a heap of stones; no puddle anywhere; the sail stood behind the tree's crown.
2. A lid of fired clay with the embers seen under it. The bench's ground did not hear of the rain: it reads `VillageWet.Ground` now, as the
   game does. Even so a shower as long as home really gets (some 140 s) filled no hollow on the ways, in the game too: trodden earth holds
   1.45 times as much now.
3. The sail from the landing, where a boat's crew would see it. From the square itself the crown hides most of it.
4. Faces up. The watcher at the dock put the lamp away to listen: it stays in the hand now.

## What the bench does not show

The fire's smoke and its oily flame in fog, the hiss, the drips' sound, the wet mirror (`WetMirror`, a renderer feature Unity has to add),
and the flames themselves, which the game draws as particles and the bench as a stand-in shape. In `5-fog.jpg` the bench at the left looks
paler than it should beside the log.
