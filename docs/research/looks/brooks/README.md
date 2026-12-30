# Small brooks that lie in the ground (#1819, #1756, brief 553)

The ordinary islands' streams are brooks now, behind `-gravel-streams`, off. Each picture is a pair at full size (1920x1080): today above, new below; the six in `close/` are the new brook alone.

**No Unity was here.** The pictures are the bench's: the game's own shaders and islands, a stand-in sea. Nobody has seen or heard this in the game, and no frame was timed. Unity's compiler takes all of it.

## Would a stranger say "a brook"?

| Pair | |
|---|---|
| `03-pines-by-a-path`, `05-big-jungle`, `06-palms`, `07-moor`, `09-tree-ferns`, `13-on-worn-land` | **yes** |
| `02-downs-to-the-sea`, `04-big-downs`, `10-cold-grass`, `12-rust` | **yes**, barer: a brook through a meadow. On 10 and 12 only long grass grows by it |
| `08-bamboo` | **yes**, what one sees of it: it comes out from under stones above the path and goes under a plank. The path is whole again |
| `01-steep-jungle` | **no brook in this view, on purpose.** The old line ran down from the island's peak. One of 27 m is left near the shore |
| `11-gorge` | **taken out.** This gorge's floor lies at sea level, so no water would run down it: it is dry and green, and its foot looks smeared. Higher up it has a brook |

`13` is this branch joined to `feature/1770-old-land` in a copy that was thrown away. The old thirteenth picture's place was not written down, so this is another place on such land; both halves are on it.

`close/`: pines below the gorge, pines between stones, jungle under ferns, jungle falls, moor, and one over a beach. The eye is 1.2 to 1.6 m up and 1 to 2 m from the middle of the water; over the beach it is 5 m off and 3 m up.

## What it does

1. **Where:** rain is run over the ground's own four metre points, and the brook takes the lowest line within 15 m of the old one. It never climbs. Where it would be cut deeper than 0.95 m, where the land beside it is lower, or where people live, that stretch is left out: it goes under a heap of stones and comes out below.
2. **Size:** by the ground that drains into it: 0.5 m to about 2 m, pools at their widest a little over (2.4 m at most in the tests). The notch is a hand to a knee deep. Three metres from the water the ground is as it was, to the bit.
3. **Water:** small falls of 5 to 50 cm, now and then more, each a tongue between stones with a pool under it. It is the river's own water shader; the bed is a fine strip of its own.
4. **At its edge:** ferns, long grass, moss, great leaves on warm islands, foxgloves and bluebells in the north. Nothing grows in the bed.
5. **A path** crosses by a plank where the brook is under 0.9 m wide, else by stepping stones.
6. **The beach:** it runs in bare sand to the sea. The old wide bed is turf or sand again.
7. **Sound:** each fall and quick stretch is told to the ear as the river's riffles are. Nobody has listened.

The islands made land first keep the gravel streams that were judged yes.

## What is not right, worst first

1. **Not seen in the game, not timed, not heard.** An island with 4 km of brook has 2 million triangles of bed and stones near by (drawn within 50 m only) and 0.25 million in the plainer form (to 270 m).
2. **The wait on big islands:** 1.5 s more for 2 km of brook, 2.5 s for 4 km (each island timed twice; two islands near home in world 2 have 6.3 and 11.6 km and were not timed). A small island: under 0.1 s. Most of it is the finer ground.
3. **Past 270 m a brook is not drawn at all,** and the far shape of an island still shows the old blue line. That is 551's point 4.
4. **Brooks in pieces:** on jungle islands a stream is often five to fifteen brooks with stones between, more than looks natural from above.
5. On steep ground the falls follow each other like stairs. In `close/4` a pool still ends in a straight edge here and there.
6. On the bamboo island the brook makes a small hook on its spit of sand before it meets the sea.
7. On the strange islands other than the cold and the rusty one nothing grows by it.
8. A sailor does not get wet feet in a brook: wading asks the river only.

## For whoever joins it (551)

- **This branch holds `feature/1756-a-river-to-follow`** as it stood at `185f1eb8`: the brook uses its water, stones and noise. With it came `-dirt-stays`, which is off and untouched. The clashes with 546 are settled here.
- With both switches on, `IslandBrooks` leaves every line a river runs along (within 14 m) and takes the rest. That was written for and **not tried**.
- Two small changes to the river's own files: its sparkle on the bed fades in from 6 to 34 cm of depth (was 2 to 12), and `_RiverClock` is set in one place (`RiverClock`).
- `FineGround` looks up its floors by place now, not one by one. The result is the same.

## What comes next

1. The PC: `-gravel-streams`, the pines island of world 1 (537460770). Walk down from below the gorge, listen, take the frame time with and without. Then the big jungle of world 2 (537198560).
2. Join 551, try both switches, and draw a brook as a thin line from afar.

## Checked

`BrooksTests` (12), `StreamsOnOrdinaryIslandsTests`, `GravelStreamsTests`, `RiverToFollowTests`, `FineGroundTests`, `IslandRiversTests`, `HomeFineGroundTests`; `RaisedTheSameTests` (60): with the switch off every island is what it was. `unity-compile.mjs`: 79 assemblies, `RiverThings` and `RiverWater`. The lint ends "no errors".

## Again

```sh
node tools/ashore-bench/bench.mjs draw 1 537460770 <folder> --plants --trodden --underfoot --whole --size 1920x1080 --gravel-streams --eyes "k0:151:-1:1.3>0:158:0:0"
dotnet tools/ashore-bench/build/laid/ashorelaid.dll brooks 1 near60 -gravel-streams        # every brook of the islands nearest home
dotnet tools/ashore-bench/build/laid/ashorelaid.dll brooks-wait 2 537460688                # what they add to the wait
```

The thirteen eyes are those of `../dirt-in-the-game/README.md`; 13 is `run2:45%:4:1.7:14` on world 1's 537460770. Close by: 537460770 `k0:151:-1:1.3>0:158:0:0`, `k0:200:2:1.6>0:206:0:0`; world 2: 537198560 `k0:60:1:1.2>0:67:0:-0.2`, `k4:80:1:1.2>4:74:0:0.2`; 536805488 `k2:120:1:1.2>2:127:0:0.1`; 537067472 `run0:92%:5:3:12`.
