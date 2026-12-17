# How Wells & Aquifers Actually Work, with how to find drinking water on an island

Two videos on one question: where does fresh water come out of an island, and how would a thirsty crew know.

- **Main:** "How Wells & Aquifers Actually Work", https://youtu.be/bG19b06NG_w
  - **Channel:** Practical Engineering (4.86M followers), Grady Hillhouse, a civil engineer, who shows groundwater in
    a sand tank he built.
  - **Numbers:** 5,149,000 views, 108,800 likes (2.1%), 2,300 comments, 14 min, 2022-05-03.
- **Second:** "Solo survival tips (NO FOOD - NO WATER) how to find DRINKING WATER on an island", https://youtu.be/Fdb0VcKImyw
  - **Channel:** Field Days (2.01M followers), an Australian who walks wild coasts with nothing and films it.
  - **Numbers:** 2,621,000 views, 47,000 likes (1.8%), 2,100 comments, 23 min, 2020-07-05.
- **Why picked:** the theme is hydrology (the curator's pick), its fourth run. The first three read rivers made from
  numbers (Sapiens, Davismk3), how a river looks (GTA VI) and how a stream meets the sea (GeoBrad); none asked how an
  island holds fresh water at all or where it comes out outside a stream. Searches on the freshwater lens, island
  springs, submarine groundwater discharge and Hawaii's groundwater found only small science clips (under 5k views:
  the BGR freshwater-lens film, Deltares, a USGS talk at 210 views), so the two picked are the best-received on the
  question: Practical Engineering for why water comes out where it does (from a qualified engineer, with a model you can
  watch), Field Days for what that looks like on a real island coast to someone who needs to drink. Practical
  Engineering was named but not read in the GTA VI note; neither channel has a note.
- **Tags:** springs-and-seeps, wetness

## What it teaches

- **The rock decides (Practical Engineering 1:10 to 2:50).** Nearly all groundwater sits in sand, gravel or rock
  soaked like a sponge, not in caves or underground rivers. It moves slowly, by how open the stuff is (hydraulic
  conductivity), and the layers of rock matter more than any other thing to where groundwater is and where it goes.
- **Where groundwater becomes surface water (3:40 to 4:35).** In the tank, a high water table seeps into a river's
  bed from both sides. In life you see it as "small springs, wet areas of the ground, and in winter even icicles along
  slopes where the groundwater is becoming surface water before your eyes". With a low water table the river loses
  water to the ground instead: a stream can grow or shrink down its length by what the rock under it does.
- **A layer that carries water (7:50 to 8:15).** A porous layer tilted to the surface takes in rain where it comes up
  and carries it under a tight layer (an aquitard) that holds it down, under pressure; cut it, and the water comes
  out (an artesian well). The same layering makes a spring line: water comes out where a porous bed sits on a tight
  one and the ground cuts through them.
- **Not for here (5:15 to 12:00):** how wells are drilled and pumped, the cone round a pumped well, spills carried
  through an aquifer, storing water underground.
- **Water out of the cliff (Field Days 1:50 to 3:00).** Walking a coast where palms and beach give way to rock and
  black sand, he finds fresh water dripping all along a cliff, "pushed out of these cracks", with "no water above":
  the drip line Practical Engineering's layers predict. He wedges a hollow bamboo under one drip and comes back
  hours later to cups of water in it (5:10, 21:20).
- **How he knows it lasts (21:50 to 22:10).** Green moss and mould on the rock: "it's never dry". A place like that
  is where you camp. Streams crossing the beach are the other source, but murky and to be boiled (16:30 to 18:00).

## Against ours

Ours: the forest island's cliffs and their seeps (`Scripts/LandPlan/CliffFace.cs`, `ForestCliffs.cs`, `ForestRock.cs`,
`Land/Shaders/CliffRock.shader`; `unity/docs/islands-and-land.md`, the forest island's cliffs), its stream from a spring
(`TallLand` in `IslandPlan.cs`, `SpringShare`, `SpringBelow`), the grown home island's wetness (`GrownHome.Wetness`),
a made island's river (`IslandMaker/Gorge.cs`) and its "a fresh spring" site and sight (`IslandMaker/Sites.cs`,
`Sights.cs`, placed by `SitePlanner`).

- **Ahead:** the forest island's cliffs already work as the video's tank does: `CliffFace` lays the rock in beds, each
  with its permeability (`CliffBeds`), puts a seep where a permeable bed lies on a tight one, its strength by the
  ground draining over the lip within 30 m (`ForestCliffs`), wears the rock faster there, and paints wet streaks with
  moss under it (`ForestRock.Paint`, `CliffRock.shader`): Field Days's green, never-dry rock, from the geology rather
  than placed by hand. Neither video says how to make any of it from numbers.
- **Level:** wetness on the grown home island by the weather side, the rain shadow, the streams and the hollows
  (`GrownHome.Wetness`), so its green follows its water as a crew would read it.
- **Behind:** the seeps are paint only: no water runs, glints or drips out of them, nothing wets the foot of the
  cliff, there is no sound, and the good `fresh water` (`Goals/Goods.cs`) has no place on the island to come from but
  the stream. On screen: from the boat a dark mossy band on the cliff that tells a crew nothing they can use. (#1315)
- **Behind:** our springs don't come from the rock. The forest island's stream rises at a fixed 0.78 of the way up
  its valley, 12 m under the ground there (`SpringShare`, `SpringBelow`), not where the valley cuts the seep bed its
  own cliffs use; a made island's "a fresh spring" site goes to any inland cell scored by distance from the shore
  (`SiteNeed.Inland`), so it can sit on a dry ridge, though `Gorge`'s priority flood already knows where water gathers.
  On screen: nothing yet, but no sign of water we add can be learned while springs sit where the land doesn't say.
  (#1316)
- **Not for us:** wells, pumps and the cone round a pumped well (a crew draws from springs and streams); a low coral
  island's freshwater lens as a thing to model under the ground (it would only show as a dug well or a seep at the
  beach's low water, worth a later look if low islands get one); Field Days's filter of charcoal and sand (a new job,
  D7's few actions; a held jar does it).

## Experiments

- #1315: seeps that run: a glinting drip line, trickles down the mossy streaks and a wet foot on the forest island's
  cliffs, one a place to fill a jar.
- #1316: springs where the rock says: the forest island's spring at the height its valley cuts the seep bed, and a
  made island's spring placed by where its water gathers, checked in the core against the seep band.
