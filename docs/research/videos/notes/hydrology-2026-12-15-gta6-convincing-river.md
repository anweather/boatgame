# The Art of Making a Convincing River | GTA VI Analysis

https://youtu.be/cSTEISuwY-Q

- **Channel:** Game World Art (33k followers), David, an environment artist on GTA VI and before it on RDR2, who
  reviews the rivers of many games.
- **Numbers:** 95,300 views, 1,450 likes (1.5%), 204 comments, 10 min, 2026-11-30.
- **Why picked:** the theme is hydrology, its second run; the first read two devlogs on making a river network from
  numbers (Sapiens, Davismk3), so this one takes the other half of the question: how a river looks right once it is
  there. Searches on river flow maps, rivers and waterfalls in games, rain becoming runoff and estuaries gave short
  flow-map tutorials (under 15k views), Practical Engineering's "Why Rivers Move" (3.3M, 2.7%, meanders and sediment:
  a good later `world` run) and this one, a breakdown by an artist who made rivers for a shipped game, from a channel
  no note has read. Its likes are modest for its views; it was picked for who speaks and for being about what we
  draw.
- **Tags:** stream-beds, waterfalls

## What it teaches

- **A drop and a flat bit (1:50 to 2:50).** The common fault of rivers in games is "a ribbon strung down an incline",
  often at an angle no river has; even 10 degrees is very steep for a river. A real river is nearly level on its
  runs and loses its height in sudden drops, little cascades. On a drop it speeds up and runs rapid; on a flat it
  slows, widens and calms. "Step it down, flatten it out", and the steps then decide the depth and the speed.
- **The surface's detail (3:00 to 4:50).** GTA VI's water surface is a fine mesh shaped over the bed, with spray
  particles over the turbulent stretches and a wave round a wader's legs; best seen still (photo mode), since in
  motion much of the detail is lost.
- **Water that knows its rocks (5:00 to 6:20).** The current splits round a boulder and goes on down the channel,
  slowing as it gets flatter and widening. What RDR2 did better: the water bunches and humps up over a rock before
  splitting off either side. Crimson Desert's flow is the most aware of its bed and banks, but too slow, "treacle".
- **Speed fits the slope (6:20 to 6:45).** In a cascade with a lot of water the flow should be faster; where it
  widens out the slow flow is "spot on".
- **A bend needs a reason (6:50 to 7:10).** A river turns round something: here a rock outcrop on the outside of
  the bend; "rivers don't turn unless they've got a good reason to".
- **The goal (8:30 to 9:00).** A river nobody notices, nothing in it odd or wrong.

## Against ours

Ours: the home island's three streams (`GrownHome`, `Scripts/LandPlan/GrownHome.cs`, `unity/docs/islands-and-land.md`
"The streams"), the forest island's stream, falls and pool (B151: `TallLand`, `FallsShape`,
`Scripts/Land/Shaders/FallsWater.shader`), the stones in its bed (`IslandRocks.InTheStream`).

- **Ahead:** the video barely shows a waterfall; ours is a sheet thrown on a falling arc, broken into ropes, a churned
  pool with lace carried out, mist in three groups, a rainbow at the right angle to the sun and a roar placed at the
  pool. And our home streams' valleys widen into a floodplain with meanders and a delta, the shape the video's river
  sits in, made from numbers rather than placed by an artist.
- **Level:** water white where it runs steep (`GrownWhite`, the ribbon's foam by the local slope), like the video's
  rapids on the drops; stones in the forest stream's bed (one every 1.5 m or so, up to 0.6 m aside).
- **Behind:** our beds are the video's "ribbon down an incline": the home streams' bed is smoothed (`BedSmoothing`,
  12 passes) to an even grade from head to sea, apart from its one hanging falls, and the forest stream lies 0.3 m
  over a bed cut into a smooth valley floor, so there are no runs and drops. The water is one width everywhere
  (`StreamWide`, 1.9 m each side) and runs at one speed (`uv.y - clock * 1.6` in `FallsWater.shader`), fast or slow,
  steep or flat. It knows nothing of its stones: the streaks run straight past them, no heaping on a stone's face, no
  eddy behind. On screen: a stream reads as a lit strip laid down a slope, not water working its way down. (#1151,
  #1152.)
- **Behind, not filed:** our meanders are a sine on a seeded phase (`MeanderEvery` 75 m), not bends round a rock or a
  spur; worth a later look once the bed steps, as a bend at a drop is where a rock would sit.
- **Not for us:** GTA VI's fine water mesh deformed round a wader, and spray particles over every cascade, at its
  scale; our streams are small, seen mostly from a boat, a path or a bank, and the shader can carry most of it.

## Experiments

- #1151: stepped stream beds: flat runs that slow and widen, short drops that speed up and run white.
- #1152: the forest stream parting round the stones in its bed.
