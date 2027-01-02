# Where a brook meets cut rock

Brief 694, 31 December 2026, branch `bugfix/brooks-over-cut-rock`, from `bugfix/fifth-build-tests` (671). **No Unity was here:** the pictures are the bench's (the game's own shaders and islands, a stand-in sea). Nobody has seen, heard or timed this in the game.

**In short.** It was far more than two islands. In worlds 1 to 8, half of the islands with a brook had old hillside hanging before their cliffs: 1,744 sheets on 282 of 557 islands, the worst 100 m over the rock. Now three single squares are left. The cliffs stand bare, the brooks run through to the sea, and islands take no longer to make.

![](1-glowmoss-gorge.jpg)
![](2-glowmoss-brook.jpg)
![](3-jungle.jpg)
![](4-palms.jpg)
![](5-palms-lower.jpg)
![](6-pines-lip-of-a-cliff.jpg)

Noon, eyes 1.6 or 1.7 m up. 1 and 2 are world 3's 535756944, 3 is world 2's 537198560 (the two of the brief), 4 and 5 world 2's 537198496, 6 world 4's 537460800, where the 100 m sheet was.

## What it does now

- **A square of ground beside a brook is the hill's or the rock's, never both.** Where the rock still lies within a metre of the old turf and its edges are whole, the ground has the square and the brook its bed, as everywhere. The rock has the rest, and nothing hangs over it.
- **Where the rock kept its turf,** the brook's bed is cut into it. Before, that turf lay over the water in many places and hid it.
- **Where the rock is gone,** the water is led down onto it: small steps, or a fall. It cuts through a low sill and stands before a higher one.
- **Down a face over 6 m** it goes in under stones at the top and comes out at the foot. So it does before a pit with no way out. The 6 m is my choice: some faces are over 60 m, and a brook a metre wide is a thread there.

## Counted

| Worlds 1 to 8, 557 islands with brooks | Before | Now |
|---|--:|--:|
| Sheets over a metre by a brook | 1,744 on 282 islands | 3 on 3, one square of 4 m each |
| The worst | 100.6 m | 9.6 m |
| Sheets elsewhere on these islands | 975 | 651 |
| Metres of brook | 987,089 | 986,094 |
| Brooks (one that goes under counts as two) | 3,566 | 3,653 |

- **Nobody is held** any more on the brief's two islands, nor on two others that had many sheets. World 4's 537460800 held a player in five places, the largest 1,298 m²; one cleft of 0.3 m² is left, and it was there before. Six more islands were asked, all of them as `left.txt` says. The other changed islands were not asked.
- **Other brooks do not move.** 267 islands are the same to the bit. 290 changed: 280 had sheets, and on 10 a brook meets cut rock but nothing hung a metre. The 60 prints of `RaisedTheSameTests` are unchanged.
- **Time:** the ground and rock of four of the worst islands, three times each: 25.1 s together, before 25.6. That is no difference.

## What is not right, worst first

1. **Bare turf by the cliffs.** Grass is left out of every 4 m square whose rock is changed. The old sheet carried grass there; now one sees smooth green (4 and 5, on the left).
2. **The falls look like paper:** a flat white strip with the bed as a dark skirt round it (7, left). 232 falls are over 1.5 m.
3. **Three squares still hang,** 9.6, 3.5 and 1.0 m: worlds 2, 5 and 4, islands 538640512, 536150000, 536543344. I did not find why.
4. **Sheets that belong to no brook:** 651 are left, by farms, towns and rivers. The brief did not ask for them.
5. In places a brook still has nothing under it: 306 m of the 986 km by more than 30 cm, mostly a quarter metre at an edge.
6. From 34 m off the rock is drawn too coarsely for the bed, so turf may cover part of the water there. I did not look at that.

## What the falling water would give

**The brief's numbers do not fit:** 659 is the web game's second town and 676 the foot of a stone. I took the rivers' torn water (612, 620, 629, 631).

![](7-a-small-fall-and-the-torn-water.jpg)

- **For nothing:** its shape. It takes a brook's fall as it is, 3 m high and a metre wide, and is ropes and drops where the strip is flat.
- **Not for nothing:** the game draws it only for rivers. A brook's step would have to draw it too, a draw a fall, and the flat strip under it must go. It is thrown out half a metre, so it wants its pool there.
- To see it: `BENCH_BROOK_FALLS=1` with `--torn-falls`. The game does not do it.

## What comes next

1. **In the game:** world 3's 535756944, up the gorge from the shore. Right: bare rock on both sides and a brook one can follow. Wrong: a slab of earth leaning in the air, a slit at the rock's edge, or water that stops.
2. Grass up to the rock's edge, by the half metre and not by the square.
3. The torn water on brooks' falls over 1.5 m; with it one may let the high faces fall too.
4. The same rule for farms and rivers.

## Checked

Green: `BrookOverRockTests` (12, new), `NoBankHangsTests` (5, new, long), `BrooksTests`, all of `Tests.Landplan` (1,026) and `Tests.Land` (378), `RaisedTheSameTests` (60), and 45 of the islands' tests (rivers, mouths, fine ground, what is let go). All 88 assemblies compile; `lint`: no errors. The other long classes were not run. No shader was touched.

```sh
dotnet run --project core/Experiments/NoPlaceHolds -c Release -- hangs <world> 0 1 [island ...]   # what hangs, and each brook
node tools/ashore-bench/bench.mjs draw 3 535756944 out --plants --underfoot --trodden --cliffs --layers --river --gravel-streams --torn-falls --land-first --old-land --hour 12 --eyes "k0:140:2:1.7>0:155:8:6,k0:190:1.5:1.6>0:197:0:0"
```

The other eyes: 537198560 `k1:60:1:1.7>1:72:0:1`; 537198496 `k0:35:1:1.7>0:50:0:4` and `k0:180:1:1.7>0:195:0:4`; 537460800 `k0:16:3:1.7>0:26:0:0`; the fall, world 1's 537067584 `@-300:4:44>-294.9:2:44.2`.
