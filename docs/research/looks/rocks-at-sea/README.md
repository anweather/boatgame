# Rocks at sea worth steering for, and a light by night

Brief 575, 30 December 2026, branch `feature/rocks-at-sea`, on `feature/the-sea-on-the-way`. Everything is behind `-sea-on-the-way`, off. **No Unity was here.** The pictures are the sea bench's, with the game's own shaders;
nobody has seen a rock in the game, and no frame is measured.

**In short.** The dark lids are gone. A rock is now one of twelve forms in broken stone, and all the rocks of one sea are of one stone. White water rises and falls round each foot, and its surf is heard from about 560 m. By night a
fisher lies at anchor with a lamp and answers a raised hand. A crew on its feet now has **4.5 minutes at worst** with nothing near, where it had 8.0.

- Beside the last round: [noon](1-rocks-noon.jpg), [dusk](2-rocks-dusk.jpg), [night](3-rocks-night.jpg); seals, mast and fisher at [dusk](4-seals-mast-fisher-dusk.jpg) and by [night](5-seals-mast-fisher-night.jpg).
- [The arch](6-the-arch.jpg), [all twelve outlines](7-twelve-outlines.jpg), [six seconds of swell at the foot](8-the-swell-at-the-foot.jpg), [the rounds](9-rounds.jpg).
- Every passage, minute by minute: [world 1](strips/world-1.txt), [2](strips/world-2.txt), [3](strips/world-3.txt).

## 1. The rocks

| | |
|---|---|
| Forms | leaning stack, broken tooth, shelf, arch, slab with a bush, needles, anvil, stair, split loaf, fin, saddle, pile; and a lower, smoother one for seals |
| Height | about 1 m (the shelf) to 12 m (the stack). The four tall forms are rare |
| Stone | chalk, red sandstone, basalt or granite, one for waters some 15 km across, fixed by the seed |
| How it is broken | in beds and cracks by the cliffs' own skin code (`RockSkin`), not `BrokenCliffs` itself, which needs an island's height map and can make no arch |
| At the water | a black line, pale barnacles, mussels, hanging weed; wet up to where the last swell stood, with white threads running off |
| White water | a sheet carried by the same waves the sea is drawn with; it stands up where a swell strikes and covers the shelf as the swell runs over |
| The arch | 8.4 m wide and 6.6 m high as laid out; a test holds a clear way 5.2 m wide and 5.6 m high through it |

Every rock has its own seed, so no two are the same, and the same one stands on the same way each time.

**Names.** The tall ones have one: the Old Woman, the Two Sisters, the Stone Sail, the Door with No House. Whoever tells a crew the way to a shore adds one sentence: "Keep the Two Sisters on your left hand." Of the nine shores nearest
home, 2, 5 and 4 have such a rock on the way in worlds 1 to 3. Nothing is written on the screen.

## 2. By night

| | Heard or seen from | |
|---|---|---|
| Surf on a rock | about 560 m by day, 650 m by night | worked out against the game's own sea sounds, not listened to |
| A bird on its rock | about 480 m | one rock in each group |
| The surf's blue glow | clear at 110 m | the sea's own light |
| A fisher's lamp | to 2,600 m, full from 1,900 m | out from dusk to dawn. A raised hand within 170 m gets a call and the lamp lifted twice |

**The fire on a shore** I did not make: the game has it. With `-dark-nights`, home's great lamp is seen from 5.8 km. It is counted apart below.

Minutes with nothing near, the longest stretch of each of the same 59 passages:

| On one's feet | middle one | worst | over three minutes | over five |
|---|---|---|---|---|
| Before any order | 7.8 | 20.5 | 55 | |
| Last round | 4.3 | 8.0 | 43 | |
| Now, by what is heard alone | 3.5 | 7.8 | 36 | 13 |
| **Now, with the fishers' lamps** | **1.8** | **4.5** | **16** | **0** |
| And with home's great lamp | 1.5 | 4.5 | 14 | 0 |

- Seated, the worst is 1.3 minutes (2.0 last round).
- **Part of this is a change in what I count.** A rock counts by night from 560 m, because its surf is now heard; last round only seals and masts did, from 220 m. A tall rock counts by day from 1,300 m, others from 750 m as before. A lamp counts from 1,900 m.
- The longest stretches left are by day, in the first kilometre out from a shore.

## 3. Seals and masts at dusk

They take the light of the sky behind them along their edge, and seals lie on a rock high enough that their heads stand over the horizon. At 110 m two seals can be told; at 400 m only that something lies there. The mast's part over the
horizon is as it was, for it was dark on light already.

## 4. Cost

The fullest place of the order, within 1,500 m. This is counted from the shapes, without shadows, birds or the sea. I had no build to set it beside the fullest place of the whole game.

| World | Things | Draws before | after | Triangles before | after |
|---|---|---|---|---|---|
| 1 | 14 | 56 | 21 | 14,448 | 10,864 |
| 2 | 15 | 36 | 17 | 12,648 | 11,870 |
| 3 | 18 | 39 | 22 | 13,702 | 18,818 |

- A rock is 2 draws: 1,400 to 5,800 triangles close by, 80 to 560 far off, and 730 to 2,500 for its white water, drawn to 900 m.
- Making one takes about 0.1 s on a worker, and it is kept only while near. Off, nothing is made or drawn.
- The white water's shader works out the sea's waves at each of its corners. **That is the first thing to measure.**

## 5. Right, not right, next

**Right:** the rocks' 79 test cases, the lint, all 87 assemblies and both shaders, by Unity's older compiler too.

**Not right, worst first:**

1. Nobody has seen it in Unity. The white water may sink under the sea's mesh or stand off it where the bench does not show it.
2. **The shelf has no outline.** At 190 m it is a thread of white, at 400 m nothing. It is a danger one hears first.
3. The fisher is a plain figure of the building kit, not one of the game's people. From a boat's length off it will look poor.
4. A hail is a raised hand; a voice does nothing.
5. Close by, some thin slabs lie on a rock's top like lids, and the stone is soft to look at under 30 m.
6. The sounds are judged by numbers only.
7. The first time a way is told, the rock's name may be missing, for it is still being looked up.

**Next:** the PC sails past an arch and a shelf with `-sea-on-the-way -dark-nights`, looks at the white water from the deck and measures a frame there. Then one of the game's people for the fisher.

To draw again: `tools/sea-bench/crossing.mjs`; to count: `core/Experiments/SeaOnTheWay` (`strips`, `cost`).
