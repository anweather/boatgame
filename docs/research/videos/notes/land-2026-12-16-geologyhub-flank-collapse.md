# The Cataclysm Which Split Oahu in Half (with: a giant landslide at Pololu Valley)

Two short videos on one question, how an old high island gets its shape from the sea: a giant landslide that takes half
of it away, and rain that cuts the wet side.

- **The Cataclysm Which Split Oahu in Half; The Nu'uanu Slide:** https://youtu.be/krirTmRYbd8
  - **Channel:** GeologyHub (403k followers), a geology channel run by a geologist, short explainers on volcanoes and
    landslides.
  - **Numbers:** 195,800 views, 5,270 likes (2.7% of views), 4 min, 2023-01-23.
- **Huge Landslide On Hawaiian Volcano: Pololu Valley on the Big Island:** https://youtu.be/75NHduPF3ls
  - **Channel:** Shawn Willsey: Geology Explained (212k followers); the speaker is a geology professor, on the spot.
  - **Numbers:** 15,800 views, 1,650 likes (10.4% of views, very high), 77 comments, 9 min, 2025-03-06.
- **Why picked:** the curator named land and asked for a channel and question the three land notes haven't had (Josh's
  mountain shapes, Far Cry 5's cliffs and plants, Artifexian's coast). None asked how a high island's whole outline
  comes about, which experiment #1274 (can a crew tell islands apart by their far outline) needs. Both channels are
  new to the notes, both speakers are geologists, and the second shows on the ground what the first draws on a map.
  Also looked at: Atlas Pro's "The Amazing Biogeography of Hawaii" (1.46M views, 2.4%; read, but it is almost all
  birds and their extinction, with a minute on wet summit bogs and the alpine zone, so it was set aside), Dr Kim
  Huppert's AGU talk on rainfall and erosion on volcanic islands (exactly the question, but 514 views), GeologyHub's
  Kohala volcano (42k, 4 min; its 2:45 to 3:10 is used below).
- **Tags:** island-kinds, island-sides

## What it teaches

- **One side gentle, one side a wall (Nu'uanu, 0:00 to 0:50).** Oahu's eastern volcano, Ko'olau, is lopsided: its
  southern half keeps the gentle, even slope of a shield volcano (cut by streams), its northern side is one continuous
  cliff, more than 750 m high in places, the famous Pali. The wall is not a sea cliff worn back; it is the head scarp
  of a landslide.
- **How a flank goes (2:40 to 3:50).** The caldera sat off-centre, so one flank was overloaded with lava. Over hundreds
  of thousands of years that flank crept seaward a few centimetres a year; then, about 1.25 million years ago, it went
  as one slide, starting below the sea and taking almost half the volcano. Blocks the size of Manhattan lie on the sea
  floor up to 240 km away. The old caldera's place is now in Kane'ohe Bay, off the new shore (3:53). Before and after
  (1:45): the round shield becomes a half shield with a long straight wall on its open side.
- **The same at Kohala (GeologyHub's Kohala, 2:45 to 3:10).** The overloaded north-east slope slid 275,000 years ago,
  leaving "a U-shaped hole in the island", and the valleys cut into it are more than 900 m from top to floor.
- **What the slide's edge looks like from the shore (Pololu, 1:14 to 1:40, 4:30 to 4:55).** Coming down off the
  volcano the slope runs smooth and gentle, then there is "an abrupt change of slope": steep sea cliffs drop to the
  water along the whole stretch that went, from Pololu to Waipi'o, with valleys between them. Looking along the coast
  you see the escarpment's line of cliffs, each valley's mouth with a black sand beach of eroded basalt.
- **Old land against young land (Pololu, 2:09 to 3:00, 7:50 to 8:25).** The oldest part of the island has had time for
  streams to cut into it; it is "one of the only parts of the Big Island where you'll find streams running across the
  landscape". On the young basalt elsewhere there are no surface streams at all: the rain sinks straight into porous
  rock. The old ground has thick red soils and a green cover; the young is bare rocky lava. Five overlapping volcanoes
  of different ages give the one island parts that look wholly different.
- **The weather side is the cut side (Pololu, 4:55 to 5:20).** This is the trade-wind side: more rain, heavier surf, so
  more erosion and weathering. The beach is a bench of rounded, shingled basalt boulders with a little sand, a
  high-energy shore (6:15).

## Against ours

Ours: the made islands' ground (`unity/Assets/Boat/Scripts/IslandMaker/IslandShape.cs`: `Ring`, `Inland`, `Raised`;
`Biome.cs`'s `Landform`; `Biomes.cs`), the grown home (`unity/Assets/Boat/Scripts/LandPlan/GrownHome.cs`), the forest
island, and `unity/docs/islands-and-land.md`.

- **Level (island kinds):** the biomes already stand for the kinds of island a geologist would name: a young volcano
  ("Smoking cone": a caldera or dome, black sand, ash, fern slopes), a raised reef ("Risen reef": mesa, crescent or
  caldera with a reef share of 0.9 and blowholes), basalt columns ("Organ pipes"), the low reef and mangrove islands.
  The video's "young basalt is bare and dark, old ground is red and green" is close to what the cone's palette does.
- **Level (the grown home's sides):** the home island's ridge has a weather side (`weatherSign`), gullies on both flanks
  and its longer stream on the weather side, so the one island we shaped by hand already has a side the rain works.
- **Behind (every made island is even all round):** `Ring` bends the outline by noise on the bearing and `Raised`
  lifts a landform (dome, ridge, caldera, mesa...) that is the same on every side, with the same `Fbm` bumps on top.
  No made island has a lopsided outline: a smooth shield on one side and a straight wall hundreds of metres high on the
  other, the bite of a slide. That is the shape that tells a real high island from far off, and from 10 or 20 km a
  dome and a ridge both read as a low even hump. Experiment #1300.
- **Behind (no age, no weather side):** a made island's high ground is shaped the same whether it is the young cone
  or an old jungle ridge, and the rain side and the dry side get the same ground. Real high islands are cut deep on the
  wet, windward side (valleys to the sea, streams, red soil, cliffs between valley mouths) and stay a smooth shield
  slope on the dry lee, more so the older they are. Our biomes pick a wetness, and `Growth` already shortens the trees near
  the weather shore, but the shape doesn't follow. Experiment #1301. (#1117's branching ridges is the shape of the cut
  valleys; this one asks which side gets them and how deep, so the two would meet.)
- **Not for us:** the sea-floor debris and the tsunami (no one sails over the 240 km of blocks, and D2 rules out a
  landslide in play: the slide is in the island's past, fixed by its seed); the hotspot and the chain's ages as a
  world map (a later world question, not the island maker's).

## Experiments

- #1300: a high made island with one flank gone (a straight wall on one side, the shield's gentle slope on the other),
  and whether it is picked out from 10 to 20 km (M, outside then Unity).
- #1301: an island's age and its weather side shaping its ground (the wet side cut into valleys, the dry side a smooth
  shield, more so the older) (M, outside).
