# Home's waterfall, its palms and the thin plants (#1709)

`-home-fall` (the fall) is new and in `-all-new`; the plants are in `-cut-leaves`, which was there already. Four strangers told nothing chose the new picture in 42 of 44 pairs. The two against, both narrowly: the old lilies, and the old fall seen from the sea in the morning. Two more, asked over all of home what still looks made by a machine, both named the same three: bare smooth ground of one colour, the water's edges and surface, rocks like lumps set on the ground. The water's edge and the rocks were then worked on here; the ground is `look/1709-the-ground-underfoot`'s.

| Look at (left before, right now) | |
|---|---|
| `fallnear.jpg`, `swim.jpg` | the fall from below and its pool: morning, noon, dusk, rain clouds |
| `sea300.jpg`, `palms.jpg` | home's first picture and the village's palms, the same four lights |
| `plants-and-stream.jpg` | looking up at a palm, lilies, morning glory, the stream, the palms from 300 m and 1 km, the fall from 3 km, after the great storm, the near isle |
| `stepping-stones.jpg` | the stones over the stream |

**The "white stick" was partly the bench's.** It drew the old fall as flat white paint. The game's own old fall has ropes and spray, but a smooth white line from the sea, a pool hanging in the air and a gap before the stream. "Before" here is the game's.

## The fall

- It drops 67 m over **two ledges**, a thin strand parting at each, down a wall of wet dark rock with moss and ferns that dies out in loose stones. Boulders hold **the pool** on the slope: clear at its edge, dark in the middle, rings from the fall, a stone to jump from.
- **From far:** never thinner than a pixel, moving, and now seen from 3 km, where the island's far shape used to hide it.
- **Thinner in dry air, full in rain;** the wind takes it and its spray aside; a rainbow in the morning, from in front.
- **The stream** runs on through the wood and over the beach to the sea, at the shore south of the village. It bends in a bed of its own, with gravel banks, pebbles and wet sand, drawn within 170 m. **No path crosses it.** The wood's way stops 7 m short, so six stepping stones lie there.
- One water with the gorge: `GorgeFalls.shader` and `GorgeWater.shader` from `feature/walk-the-gorge`, home's part behind the word `_HOME_FALL`; the rock is `FallRock.shader`. The shape: `LandPlan/HomeFallShape.cs`.

## The plants

- **A fourth sheet** (`Kit/SprayPaintPalms.cs`, 2.8 MB on the card): palm feathers green, gold and dead, lily, orchid, morning glory, sea grass, storm-stripped twigs, stranded weed.
- **Palms** (`Look/PalmCut.cs`): 15 to 18 fronds, the oldest brown against the trunk, nuts, uneven rings, the same lean. Each frond moves in its own time round the crown.
- The great breadfruit in the village was "a tree of flat green diamonds" from the sea. Mended.
- **Low detail** keeps the old plants and the old fall.

## What it costs, by count at noon (`pixels.py`, 1920 x 1080; not a timing)

| | Plants' triangles | Plants' pixels worked out |
|---|---|---|
| sea, 300 m | 618,000, now 499,000 | 0.87 M, now 0.86 M |
| the palms, 34 m | 670,000, now 538,000 | 3.54 M, now **4.08 M** |
| under a palm | 388,000, now 341,000 | 1.65 M, now **2.04 M** |
| lilies | 331,000, now 213,000 | 1.84 M, now **2.45 M** |
| stream in the wood | 416,000, now 328,000 | 4.95 M, now 4.81 M |

- **The fall from below:** water and spray 6.7 M clear pixels, now 3.6 M; the rock adds 1.5 M. **Over its pool:** 7.0 M, now 8.5 M, and the rock 2.4 M. Clear pixels are counted whether hidden or not.
- **The stream in the wood:** its water 0.28 M, now 0.41 M, and its bed 0.73 M that was not there.
- **New triangles:** the rock 17,000, the bed 24,000, the stream 12,000 (was 1,900), the falling water 2,300 (was 900).
- So it is dearer in a palm grove, among the lilies, by the stream and at the pool. In triangles it is cheaper wherever palms are in the picture, and dearer at the fall itself (about 67,000, now 108,000 from below).

**For the Mac and the PC to time,** with and without: the palms at 34 m, the pool, and 300 m off the dock.

## Not done, or not known

- **Nothing here has run in Unity.** It compiles for the Editor, Windows and the Mac. The fronds and the far thread were seen to change between two moments 0.6 s apart, not in motion.
- **The rock, the boulders and the stepping stones are not solid,** and one cannot swim in the pool: a player walks on the hill beneath.
- After the last two strangers looked, the ferns on the slope, the bank's stones, the boulders' shape, the water spilling from the pool and the rainbow changed; no stranger has seen those.
- Still weak: the hill round the fall is bare and smooth (every stranger's first complaint; `look/1709-the-ground-underfoot` has the ground); moss is soft close by; the water spilling from the pool has a torn corner; a brown streaked patch is on the front of the mossy dome; grass shows through the stream in places.
- All islands with coconut palms get the new ones; only the near isle was pictured, and few palms are in it.
- `HomeCave`'s door (tests only, not in play) was found beside the old pool, not this one.
- **To merge:** `feature/walk-the-gorge` adds the same two shaders; this branch's hold all of that branch's and more. `look/1709-the-ground-underfoot` changes how the sheets are held.

Draw them again: `node tools/ashore-bench/bench.mjs draw 1 home <folder> --plants --leaf 1 --hour 12 --cut-leaves --home-fall --eyes sea300,fallnear,swim,palms,steps [--flow 0.6] [--laid <kept>]`, then `python3 pixels.py <kept>`.
