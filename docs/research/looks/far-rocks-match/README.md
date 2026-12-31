# The far islands' lone rocks and treetops (657)

**In short.** A rock tower is now as broad from afar as it is near by, far crowns have the outline of their own trees, and no treetop hangs see-through in the sky for half a kilometre any more.
Still one draw; triangles within 1 in 100 of 643's, on some islands slightly more. The worker is quicker on islands with much rock and 13 to 17 thousandths of a second slower on two with little. **No Unity was here: the PC has to look at it.**

The tower beside the jungle island, sailing in; before (643) on the left, now on the right:

![Ten stills of the tower](pictures/tower-ten-stills.jpg)

The films, before above and now below, from 2.7 to 1.1 km: [the tower](pictures/tower-change-over.mp4), [the jungle](pictures/jungle-change-over.mp4), [the downs](pictures/downs-change-over.mp4).
Before, now and the island itself, at 1 and 2.2 km, noon and low sun: [jungle](pictures/jungle.jpg), [pines](pictures/pines.jpg), [thorn](pictures/thorn.jpg), [downs](pictures/downs.jpg), [palms](pictures/palms.jpg), [mangrove](pictures/mangrove.jpg).

## 1. The towers

**Why they turned to spikes.** The far shape has a point every 5 to 10 m, so a tower gets two or three across. They lay where the net happened to fall and not at the rock's rim: every tower lost about 3 m of its width, and one point in a cleft made two spikes of one head.
And the far shape did not know which rock the finished island leaves whole under its footpath and landings; there it showed gaps up to 50 m deep.

**Now** both points beside a steep fall move to the rim, a point takes the higher rock close round it, and the far shape is told of the footpath as soon as it is known.

Lone rocks alone, 2.2 km, from eight sides, on 29 islands of 22 kinds. Eight of the islands have no lone rock; the mean of the other 21:

| | Before | Now | The island itself |
|---|---|---|---|
| Outline, dots off | 0.94 | **0.63** | |
| Outline, 95 in 100 within | 3.1 | 2.2 | |
| Wide, three quarters up | 27.9 m | **30.9 m** | 31.2 m |
| Top too low by | 0.85 m | 0.30 m | |

The worst is the cone, 1.91 before and 1.72 now: its ridges are knife blades thinner than the net. All others are under 1.2. Arches were not measured: this far shape is a net of heights and cannot hold a hole. The special islands (spires, stem, pools, the door) bring far shapes of their own and were not asked.

## 2. The crowns

Each corner of a far crown now stands where it gives the outline of that very tree's drawn leaves, seen from twelve sides. The outlines of 32 trees were off by 0.50 on average, now by 0.16. Alders are still worst (0.37 to 0.53).
Palms were flat umbrellas; now their fronds rise and hang unevenly, in a darker green. The triangles of a tree are the same.

## 3 and 4. The change-over, and the see-through treetops

**Both shapes stand there for a while.** At 2.5 km the island itself appears, all in one moment, under its far shape; that fades out over it until 2 km, about two minutes at a boat's pace. Until now all of it faded together, so whatever stood out past the island hung there like grey glass the whole way: those were the treetops.

**What the player sees now:** at 2.5 km a few trees and edges come at once. By 2.35 km the far ground is gone; the tower's edge is see-through for that short piece only. Then the far trees go one by one, each within 30 m of sailing, until 2 km.
The ground has to go first: it hides the island's own trees, and with the trees first the slope went bald.

## 5. At 5 km

The near shape without trees is never seen: the game draws the island itself only within 2.5 km.

## Colours and outline as 643 measured (2.2 km, two sides; at most 4 and 1.5)

| | Noon before | now | Low sun before | now | Outline before | now |
|---|---|---|---|---|---|---|
| Jungle | 3.8, 2.7 | 3.2, 2.9 | 3.8, 2.5 | 3.3, 2.8 | 1.4, 2.1 | 1.2, **1.9** |
| Pines | 2.5, 2.7 | 2.1, 2.8 | 3.4, 2.3 | 2.6, 2.4 | 0.7, 0.8 | 0.5, 0.7 |
| Thorn | 4.5, 3.4 | **4.4**, 3.5 | 7.0, 3.3 | **6.8**, 3.1 | 0.4, 0.4 | 0.3, 0.3 |
| Downs | 2.5, 2.3 | 2.5, 2.5 | 4.9, 4.1 | **4.9**, 3.8 | 0.4, 0.4 | 0.3, 0.4 |
| Palms | 3.0, 2.3 | 3.3, 1.9 | 3.6, 1.4 | **4.3**, 1.5 | 1.0, 0.9 | 0.7, 0.7 |
| Mangrove | 3.6, 3.9 | 3.7, **4.1** | 6.6, 3.6 | **6.6**, 3.2 | 0.2, 0.2 | 0.2, 0.2 |

Bold is past the limit. The palms and mangrove islands are not 643's: it did not write down which it took. "Before" is drawn anew for all six.

## What it costs

| | Triangles before | now | Worker, the rock looked at: before | now, with the footpath |
|---|---|---|---|---|
| Jungle | 8,908 | 8,894 | 130 ms | 109 ms |
| Pines | 35,776 | **36,054** | 258 ms | 206 ms |
| Thorn | 24,456 | **24,547** | 147 ms | **160 ms** |
| Cone | 5,664 | **5,673** | 475 ms | 277 ms |
| Organ | 8,882 | **8,930** | 249 ms | 238 ms |
| A small downs | 20,028 | 19,991 | 40 ms | **57 ms** |

The four threads used to wait for each other at the same piece of rock; that is what pays for the rest. The shader has a few more sums at each corner and none at a dot.

## The three strangers

Each saw ten stills of each film, unmarked, in another order. How strongly something catches the eye, 0 to 10:

| | Before | Now | Kept |
|---|---|---|---|
| Tower | 7 to 8 | 5 | now, all three |
| Jungle | 6 | 3 to 4 | now, all three |
| Downs | 1 to 2 | 2 | before, all three by a hair: its cliff turns to rock sooner and quicker |

What they still see: the grey edge on the tower at 2.42 km, and one or two ghost crowns at 2.24 and 2.06 km.

## What is not right, worst first

1. **Not seen in Unity,** and frames not measured. It all compiles as Unity does, the shader too.
2. The tower's edge is see-through for about 100 m of sailing, for the far rock keeps thin blades that the island's own coarse net drops.
3. "No more triangles" is missed by up to 1 in 100 on some islands with much rock; the pines have 15 more trees, which belong there.
4. The worker is 13 and 17 ms slower on thorn and a small downs.
5. By a low sun thorn and mangrove are still near 7 from one side, as before.
6. The very first far shape, for under a second near 5 km, does not know the footpath yet: 0.72 dots.

## What comes next

- The PC: sail to the jungle island from 3 km to 1.8 km, by noon and by a low sun, with its frames.
- If the grey edge is still noticed: ask the far rock at 4 m, as the island's coarse net does, so that the blades go from both.

## Checks

Green: `Tests.Far` 60, `Tests.Landplan` 200 of the cliffs and rocks (4 skipped), `Tests.Integration.Islands` 75 on far shapes, home from afar, plants and broken cliffs, the leafed plants 11 and the made islands 3. New tests hold the towers' width and that a tree goes whole and after the ground.
**One is red, and red with the same number on 643's own code:** `WhatGrowsAndLiesOnBrokenGroundIsOnItsTop("537591792")`. The compile without Unity: all 88 assemblies, `FarIsland.shader` for Windows and Mac. The lint: no errors.

To see it again: `ashorelaid.dll far-rocks`, `far-near.mjs --as-played` and the eyes `mid<metres>~play` (`tools/ashore-bench/README.md`).
