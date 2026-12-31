# Worn land, joined with its rivers (#1770, brief 580, third round)

Every island worn by thousands of years of water now has that water in it. It is behind the same switch, **`-old-land`, off**, and the water comes with **`-river-to-follow`**: give both.
In each picture today is on the left and the new land on the right, drawn by the game's own shaders without Unity. **Nobody has seen this round in Unity yet.**

**Look first at** `water-moor.jpg`, `walk-pines.jpg`, `floors.jpg`; then `walk-rust.jpg`, `palms.jpg` and `above.jpg`.

## What was asked, and what became of it

**0. `organ` keeps today's land**, wall of columns, great stones and all. I did not try to change its outline from the sea: coves would have opened the wall. `../organ.jpg` shows what is no longer so.

**1. Rivers.** A stream runs in **506 of 578** worn valleys of worlds 1 and 2 (before this round 177 of about 250 in world 1), and in 103 of 148 on the great islands of world 1.
Counted are the kinds and islands wet enough for streams; dry islands (thorn, rust, most cones, dry downs) keep dry valleys. No painted stripe was seen on worn land in these pictures; I did not search every island for one.
- **Lakes:** of 164, water comes into **101** and leaves over the lip of **136**. The rest are mostly small ones under a summit with too little ground above them to feed a brook. Where nothing leaves over the lip, the stream often comes out lower down the slope.
- A stream now goes round a small ruin or farm in its way, joins the water it meets, and where it would drop over a cliff it is two. Worn islands may have 9 km of running water where others have 5.
- Pictures from the air, a river's bank, a brook, and where one enters a lake: `water-moor.jpg`, `water-jungle.jpg`, `water-pines.jpg`, `water-downs.jpg`.

**2. The rice terraces are gone** (`floors.jpg`, `above.jpg`, `great-above.jpg`). It was not rounding: the last round drew a step 2.6 m high along every stream on purpose, and left another wherever two streams' floors met. A floor now bends up into the hills with no edge. The square lakes have round shores, and the dams bow.
*Left:* one deep valley on the great cone has a broken line at the foot of its wall.

**3. The grey sheets.** The cause, for all kinds: beside a cliff the hill's own turf was painted as rock from 45 degrees on, while the ground next to it stays green up to 54; and every patch of turf under 40 m2 there was made rock as well.
Over ten islands there were **4,484** sheets larger than 2 m2; there are **153**. Today's land has them too (`walk-pines.jpg`, left, at 300 m) and keeps them, for nothing changes without the switch.

**4. The way.** No stone lies on a footpath on the 22 islands with cliffs I measured (19 stones did, on 7 islands). The "log across the view" was sometimes a step and sometimes the log bench; neither stands before the view now.
The last metres up a rock face came from the path's line being rounded off the ledge it was found on: over those islands 38 m of path were steeper than 45 degrees, now 1.5 m, the worst single metre 61 degrees (jungle `537984880`).

**5. The cost of rock.**

| | today | new | more | asked: at most half more |
|---|---|---|---|---|
| jungle, seconds of the processor | 11.4 | 15.7 | 38% | yes |
| jungle, thousand triangles from its highest place | 208 | 302 | 45% | yes |
| rust, seconds | 2.0 | 3.1 | 55% | just over |
| rust, thousand triangles | 64 | 221 | three and a half times | **no** |

Today's rust has hardly any rock near its top; the crags one stands among are what is new. Fewer triangles there would mean fewer crags. The rock's skin is a little coarser than last round; side by side I could not tell the two apart.

## The two mends for the holes, and which was kept

The PC filled the rock up to the ground along its whole edge; the last round opened the ground as far as the rock is cut. **Opening shuts more:** rust 29 open looks against 299 (up to 30 m high), pines 16 against 28, a second pine island 6 against 13, the moor 8 and 8.
But at the *foot* of a cliff opening dug a trench up to 4 m deep in flat lawn, and there the PC's mend is the right one. So: opened at the top, filled at the foot. The PC's rule that cliffs keep 26 m from a gorge is kept as it was.
Every worn island of worlds 1 to 3 was looked at again and none is open. The PC's test measured its own mend, so I changed it to ask the question itself: can one look in under the turf?

## A fault found on the way

**An island could now and then fail while it was raised**, with `-river-to-follow`: a list of colours was filled from several threads at once (`FineGround.AskedOnce`). It happened once here. It is mended, and the play build has it still: take that mend over whatever becomes of the rest.

## Nothing else was lost

The same 160 islands of 20 worlds as before:

| | today | last round | now |
|---|---|---|---|
| landings | 768 | 897 | 899 |
| farmsteads, hamlets, villages | 64 | 63 | 63 |
| homes | 178 | 187 | 187 |
| views a way leads to | 279 | 275 | 274 |
| lakes | 23 | 63 | 63 |
| ground flatter than 1 in 5, hectares | 6,065 | 6,350 | 6,350 |
| a road's steepest 3 m, worst | 5.69 | 2.12 | 1.52 |

## The walks

- `pines`: new by far. `rust`: new by far, up log steps between red crags to a view over the whole island.
- `great` (the great jungle island): much the same; under the trees one sees little of the shape, and the view at its end is tree tops and sea. Today's end, a glade with a path on, is the prettier spot.

## What is not right, worst first

1. Not opened in Unity, not walked by a body, no frame measured. Jungle, rust and the river islands are the ones to doubt.
2. Rust's rock (above).
3. A third of the lakes have no stream coming in, and one valley in eight no water, mostly short ones on islands that have several.
4. The great jungle island's view; `downs`, `bamboo` and `cone` still look much as today from the sea.
5. The great cone's one valley; a dark speck a hand wide here and there where rock meets sand; log steps on steep turf still hang a little over it, as today's do.
6. The wait with rivers and worn land together was not timed, nor were a Mac or Mono tried this round. The new sums are plain ones, as before.

All pictures are of the final land. After `pines`, `downs`, `jungle`, `bamboo`, `palms`, `rust`, `thorn`, `great` and the walks were drawn, the bench at the view was moved aside.

## Proved

`OldLandTests` (24, three of them new), `WornGorgeWholeTests` (two new, and its long ones: worlds 1 to 3), `RockByGorgeTests`, `BrooksTests`, `IslandRiversTests`, `RiverNearTests`, `RiverToFollowTests`, the growth's, planting's, rocks' and broken cliffs' tests pass.
`RaisedTheSameTests`, all 60: with the switches off every island, home and city is what it was, to the bit. `unity-compile`: all 87 assemblies. The lint: no errors. The whole core was not run.

## Again

```sh
E="dotnet run --project core/Experiments/E1770Old -c Release --"
$E watered 1 2                    # which valleys and lakes have water; `great` after it for the great islands
$E bank 1 537854048               # the eyes by an island's water, for the ashore bench
SHEETS=1 $E drawn 1 on 537460770  # grey sheets; TROD=1 the footpath under one's feet; BANKS=1 open banks and pits
node tools/ashore-bench/bench.mjs draw 1 537854048 out/ --old-land --river --gravel-streams --gorge --plants --cliffs --trodden --size 1280x720 --eyes "<eyes>"
```
