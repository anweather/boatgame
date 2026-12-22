# #1152: the stream parting round its stones

## The question

Would the forest island's stream read as moving water if it parted round the stones in its bed (white heaped on each
stone's upstream face, a V of foam off its sides, dark slack water behind), where now its streaks run straight down
the ribbon past them?

## What was built

A switch, off by default: `-stream-parts`. With it, `Land/Raising/StreamParting.cs` finds each stone the island laid
in the stream (`IslandRocks.InTheStream`, kind `Stone`) as a place on the stream's ribbon (metres along it and across
it, the ribbon's own uv), and bakes a small map over the ribbon, 40 texels across its 3.8 m and one row every 0.1 m
along it, half floats: the streaks' sideways bend of a flow past a round post (the stream function's
`-across * r^2 / d^2`, fading downstream), a white cushion on each upstream face (0.18 m), a V of foam opening at 0.35 m
a metre behind it, and the slack water in its lee (three radii long). `WaterfallStep` makes the map when it raises the
island and hands it to the stream's material; `FallsWater.shader` (kind 2) reads it once a pixel: its streaks are
sampled at the bent place, the cushion and the V are white over them, and the lee darkens the water and holds back
its streaks. No new geometry. A view place `stream:<along>,<up>,<aside>,<back>` (`ViewTaker`) stands the eye beside
the stream to see it; views in `tools/views/near/e1152-stream-views.txt`.

## What was seen

Nine views beside the stream at noon (60, 90, 120, 150, 170, 200, 230 and 280 m down it from its spring, one looking
down on two stones), each without and with the switch on the same build (`unity/Builds/pictures/E1152/r3/`, not kept).

![the calm lower reach, 150 and 170 m down, without (left) and with (right)](calm-reach-without-with.jpg)

![the rapids at 120 m, looking down on two stones, without (left) and with (right)](rapids-without-with.jpg)

- **Where the water is dark and the stones stand in it** (150 m): with the switch the streaks swing round the stones
  and a darker patch trails each one, so the water reads as going somewhere. It is there, and it is small.
- **Most of the stones stand in white water.** From the falls down to about 130 m the stream runs steep, and the
  shader paints it white by its slope (`more.x`). A white cushion and a white V on white water show nothing, and the
  slack patch is lost in it (the rapids picture: no difference).
- **On the beach reach the water parts round stones that can't be seen** (170 to 280 m): stones laid in the stream's
  plan lie under the drawn sand there, so the water shows rings and slack patches round nothing. Here the switch
  makes it look worse.
- My first map used Unity's `Mathf.SmoothStep` as if it were the shader's `smoothstep`; it is not (it blends between
  its first two numbers), and the lee came out as square patches (round 2). Fixed in round 3.

## The cost

The map is made once when the island is raised (40 by about one row a decimetre of stream). The shader reads one more
texel on the stream's pixels. `tools/measure/bench.mjs 2560 1440 -bench-views falls-pool,falls-sea`, two rounds each:

| view | without (fps) | with (fps) |
|---|---|---|
| falls-pool | 178.6, 179.8 | 180.3, 181.2 |
| falls-sea | 240.8, 239.9 | 240.5, 243.9 |

Nothing measurable.

## The verdict

**Don't, not on this stream as it is.** The parting works and costs nothing. But this stream has almost no reach where
it can show: its stones stand in white rapids, and on the beach the stones are buried, so the parting shows round
nothing. The question in the issue is answered "a little, in the one calm stretch".

If the stream is to read as moving water round its stones, the real task is in this order:

1. Lay the stream's stones only where they stand out of the drawn water (their tops above the ribbon), and none
   under the beach's sand.
2. Make the slope's white less on stony reaches, so the white sits on the stones, not over the whole width.
3. Then take this map and shader as they are (the switch dropped, on by default), and judge it on a short film, where the
   parting shows best.
