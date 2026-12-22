# The Many Types of River Deltas..., with How Estuaries are Formed

Two short videos on one question: what shapes the place where a stream meets the sea.

- **Main:** "The Many Types of River Deltas...", https://youtu.be/Jndp0u3RVCw
  - **Channel:** GeoBrad (26,900 followers), a geology and geography channel that reads landforms off satellite views.
  - **Numbers:** 112,000 views, 7,530 likes (6.7%, very high), 365 comments, 13 min, 2025-11-25.
- **Second:** "How Estuaries are formed | Coastal Estuary (sandbar) | Geography terms", https://youtu.be/XOJsezGwcmQ
  - **Channel:** Amit Sengupta (2.15M followers), short geography explainers.
  - **Numbers:** 355,000 views, 9,510 likes (2.7%), 242 comments, 4.5 min, 2021-06-26.
- **Why picked:** the theme is hydrology, its third run. The first two read rivers made from numbers (Sapiens,
  Davismk3) and how a river looks once it is there (GTA VI's), so this one takes the question neither asked: how a
  stream meets the sea, which on our islands is where a player first sees it, from a boat. Searches on river mouths,
  deltas and estuaries, waterfall shaders, rivers meeting the ocean and island lagoons gave MinuteEarth's "Why Do
  Rivers Have Deltas?" (2.6M, 1.7%, 2.5 min, too short to teach shapes), CrashCourse Geography's "How Rivers Shape the
  Landscape" (373k, 1.4%), waterfall shader tutorials under 75k, and these two, both from channels no note has read.
  GeoBrad's like share is the highest of the lot; the estuary video adds the sandbar mouth GeoBrad only touches.
- **Tags:** reefs, river-mouths

## What it teaches

- **Three forces, one triangle (GeoBrad 0:30 to 1:35).** Galloway's 1975 chart: a delta's shape is set by which
  carries the most energy where the river comes out, the river, the waves or the tides. Most real deltas are a mix.
- **River-dominated (1:35 to 4:10).** Into calm water with small tides (the Gulf of Mexico) the river carries its
  sand far out: long fingers (the Mississippi's bird's foot), each channel walled by natural levees built when it
  floods, branches breaking off at about 90 degrees where a levee fails.
- **Wave-dominated (4:10 to 5:30).** Waves push the sand back along the shore by longshore drift, into beach ridges,
  barrier islands and sand spits; the mouth is pointed (cuspate) and has only one or two channels; it often does not
  look like a delta at all (the Sao Francisco in Brazil).
- **Tide-dominated (5:35 to 7:10).** Where tides are strongest, channels widen toward the sea, wider than the islands
  between them, the islands cut by small channels at sea level (the Fly in Papua New Guinea). A channel widening as it
  nears the sea is the sign of the tide.
- **The mixes (7:30 to 12:40).** The Ebro: one long channel out to sea (river) with a spit either side (waves), a
  tooth shape; the Copper: braided and widening, barrier islands to the south; the Nile's arc; the Red River with all
  three signs at once.
- **The sandbar mouth (Sengupta 0:44 to 2:05).** On a low coast, the waves build a sand ridge across a river's mouth
  and part a pool of water from the sea: a lagoon, fed by the river and joined to the sea by a small channel, its
  water brackish.

## Against ours

Ours: the grown home island's three streams and their deltas (`Scripts/LandPlan/GrownHome.cs`, `Deltas`, `LayStreams`;
`unity/docs/islands-and-land.md`, "The streams"), its reef and its breaks (`Grown`, `breaks`), the forest island's
stream to its cove (B151, `TallLand`), a made island's river (`Scripts/IslandMaker/Gorge.cs`, `Gorge.River`).

- **Level:** the home island's streams each end in a lobe-shaped fan of low ground (`Deltas`: `DeltaReach` 90 m,
  spreading from 0.35 to 0.9 of it, its top falling from 0.6 m), and its reef rings the whole island, so every mouth
  opens into the calm lagoon: by the video's chart that is the river-dominated corner, and a fan is the right shape
  there. The forest island's stream comes out at the head of a sheltered lee cove, also calm.
- **Ahead:** none of these videos says how it is made from numbers; ours is, from the seed and the shape, cut as the
  island is made.
- **Behind:** a made island's river has no mouth at all: `Gorge.cs` cuts its bed until its cells reach the sea and
  stops, on a weather coast or a lee one alike, so on an open surf-beaten shore it runs straight out through the beach,
  where the video's wave-dominated mouth would be pushed along the shore behind a spit or shut by a bar into a pond.
  `GrownStream.weatherSide` is stored and read nowhere. On screen: from a boat a made island's river mouth is a notch in
  the sand, not the bar, the pond and the spit that say "a stream comes out here, and the surf comes from there". (#1235)
- **Behind (not from the videos, found reading ours):** the home island's two shallow reef breaks lie on seeded
  bearings (`140 + i * 110 + seed * 60` degrees round its middle), with no regard to the stream mouths; on real high
  islands inside a reef the passes stand off the river mouths, where fresh silty water keeps the coral off, and that
  is a sign a sailor reads from far out. (#1234)
- **Not for us:** tide-dominated deltas (the world's sea has no tides that shape the land) and the great deltas'
  scale (bird's feet, levees, braided plains); our islands' streams are a few metres wide and a few hundred long.

## Experiments

- #1234: a break in the reef opposite each stream's mouth, so a valley on the shore marks a way in.
- #1235: a made island's river mouth shaped by its coast: a spit, a bar and a pond on a surf coast, a fan in calm water.
