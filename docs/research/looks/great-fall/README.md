# A great fall one can walk behind (634)

Behind `-great-fall`, off by default; it needs `-river-to-follow` and `-torn-falls`. 2026-12-31. Five rounds.
**Nobody has opened this in Unity, and no frame rate is measured.** It is walked on the page `great-fall`: https://claude.ai/artifact/JQSNeyfSqBJtdKaNeauvz4 (private).

## Look at these

By the game's own shaders, off the sea and up the river, then behind the water and out:

![](1-in-the-games-own-shaders.jpg)

On the page: from the rim, by a low sun, the climb, and by night with a lamp:

![](2-on-the-page.jpg)

From behind, by a low sun:

![](3-behind-the-water.jpg)

## What it is

- **One island of a world, the same in every game of it.** Of the 24 worlds tried, 14 have one and 10 have none: the island must be moor or wet pine wood, 14 to 50 km from home, with a river that drops far enough in a gorge that runs straight. World 1's is a moor 47 km off: just under three hours by the ship in a fresh wind, about eight by the raft.
- **The fall:** 15 m wide and 13.5 to 14 m high, over a bent lip: one dense stream, thin veils beside it, a dark gap. The water is brown with peat.
- **Why it is there:** a hard pale bed lies over a soft dark one. The river has eaten the soft rock out 5 m deep behind the water and gone back up its valley, and left a gorge with great broken blocks in it.
- **The path** goes from the shore up the left bank, along a trodden ledge behind the water, out on the other side, up across the right wall and onto the moor.
- **From behind** the light comes through: drops, white streams with daylight in them, the sea torn up between them. By night a lamp lights the drops and the wet rock.
- **The rainbow** stands in the spray only where the sun reaches it, 40 to 42 degrees from the eye's own shadow, and never at night.
- **How one finds it:** mist stands over the trees, seen from the sea; the roar carries 2 km, about twice as loud down a fresh wind and a third up it; the river comes out brown. Nothing marks it.

## What could be behind it (nothing of this is drawn)

1. An **abandoned camp** (the game has one, by the shore): a cold ring of stones on the ledge with dry peat and driftwood stacked against the back wall, the one fire that rain never puts out.
2. A **sleeping mat** by it: one lies down there as at home, and the night passes behind the water.
3. The **journal page** and the **tool left behind** that such a camp holds, dry only because they lie there.

## Walked

By the reader of `NoPlaceHoldsTests` (from `bugfix/no-place-holds-second`, not merged; two of its lines changed to know this rock):

| World | The path, places come to | Places that hold a body within 60 m of the fall |
|---|---|---|
| 1 | 202 of 202 | 0 |
| 2 | 120 of 120 | 0 |
| 8 | 141 of 141 | 0 |
| 9 | 166 of 166 | 0 (one of 0.3 m² 100 m away, on the island's own cliff) |
| 12 | 190 of 190 | 0 |

The islands' own cliffs hold a body in some places far from here, with the fall and without it. The page's body walks from the shore to the moor in 134 seconds.

## What it costs

Counted, not timed: sums and picture reads for each dot the fall covers, all its layers together.

| From | The valley's 5 m fall | The great fall |
|---|---|---|
| 3 m | 750 and 12.2 | 691 and 6.0 |
| 10 m | 686 and 10.1 | **816** and 7.3 |
| 40 m | 682 and 9.6 | 520 and 3.2 |
| behind it | none | 817 and 7.7 |

- **At 10 m the aim is missed by the sums:** 19% more, with 28% fewer reads. There mist, splash and water lie over each other.
- **It covers far more of the picture than the valley's fall:** 77% at 10 m against 8%, and all of it from behind. So the whole picture costs more, about 12 times the valley's sums at 10 m.
- The rock takes 2,400 to 2,700 sums a dot, the valley's 2,500 to 3,700. The pool is as the valley's.
- Without the switch none of it is made or compiled in.

## What is not right, worst first

1. No frame rate, and never seen in Unity. From behind, water covers the whole picture.
2. The rock is a little soft, as if melted, close by and in shade: its cracks are few and round-edged.
3. From below, a thin pale line runs across the foot of the fall: the wet path behind it, too bright and too straight.
4. The steps of the river below the gorge show brown wedges between the threads of water. They are the rivers' own, older than this.
5. From behind, the splash ends in soft upright smears at the left.
6. The ground on the moor near the lip is bare and even; no grass or heather within some 10 m of the edge.
7. The river gathers on the bog for 90 m only in world 1: little land for so much water.
8. On the page the cliffs at the landing are flat stand-ins. The game has its broken cliffs there (first picture).
9. The sound was never listened to by anybody; its loudness is only worked out.

## What comes next

- On the PC: `-river-to-follow -torn-falls -great-fall`, world 1; the frame rate behind the water.
- What lies behind it, when one of the three is chosen.
- Then the rock: sharper cracks near the eye.

## Checks

138 tests of the falls, the rivers and the islands, 13 of them new. All 87 assemblies compile, and the river's shaders for Direct3D 11 and Metal, by the newer compiler and by Unity's older one. All of the page's shaders draw by Windows' own compiler under Wine. Lint: no errors.

## To do it again

    node tools/great-fall-page/make.mjs                    (--page: the page alone)
    node tools/great-fall-page/look.mjs <folder> 0/low,2/day,3/night --led
    dotnet tools/ashore-bench/build/laid/ashorelaid.dll great-said 1 2 3
    node tools/ashore-bench/bench.mjs draw 1 537591904 <folder> --river --plants --underfoot --torn-falls --great-fall --cliffs --layers --eyes "w1.5:-3.7:3.8>-3:14:4.4"     (--count rivergreat: the cost)
