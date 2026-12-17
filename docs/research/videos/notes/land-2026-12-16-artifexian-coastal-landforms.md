# Coastal Landforms for Fantasy Mapping

- **Link:** https://youtu.be/ztemzsxso0U
- **Channel:** Artifexian (274k followers), a worldbuilding channel that teaches real earth science for made-up maps.
- **Numbers:** 218,700 views, 11,200 likes (5.1% of views, high), 326 comments, 14 min (the last minute a sponsor),
  2021-04-07.
- **Why picked:** the curator named land and asked for a different channel and question from the two land notes
  (Josh's mountain shapes, Far Cry 5's cliffs and plants). Neither asked where on an island's shore the sand goes and
  what shapes the sea builds, and this is the best-received video on it that says what a map maker needs, with a
  transcript. Also seen: Practical Engineering's "How Coastal Erosion Works" (1.4M, 3.0%, engineering defences more
  than landforms), the Living Oceans Foundation's "Birth of an Atoll" (1.0M, 4 min, an animation with little to read),
  Ifremer on Darwin's atoll theory (12k).
- **Tags:** island-kinds, cliffs, coasts, spits-and-bars, reefs

## What it teaches

- **Two kinds of coast, alternating (0:20 to 0:45).** Rocky coasts and sandy coastal plains, the coast swapping back
  and forth between them. Rock where the land is high or young (by mountains, active margins, glaciated); sand where
  it is low. About 80 to 20 overall.
- **A rocky coast's parts (0:47 to 2:15).** Cliffs (a bluff when the top weathers round), coves (a small round bay cut
  through a hard band into a soft one behind it), geos (a slot where a vertical weak band is worn out), and the shore
  platform at the foot, seen at low tide, pocked with pools and gullies. A platform is what a retreating cliff leaves:
  a notch, an overhang, a fall, again. A plunging cliff has none.
- **Headlands are worn back (2:20 to 3:15).** A young coast is ragged; the sea takes the points first. A headland
  gets caves, a blowhole, then an arch, a stack, a stump; sand gathers in the stack's wave shadow and can join it to
  the shore.
- **Rising and sinking coasts (3:19 to 4:15).** Raised coasts keep old cliffs and platforms up the hill as terraces;
  drowned folds become a line of long islands along the shore (the Dalmatian coast).
- **Beaches (4:18 to 5:50).** Pebble beaches near cliffs, sand elsewhere. A beach takes the colour of what feeds it:
  white on tropical islands, pink where red coral washes up, black, red or green by volcanoes. Dunes where an onshore
  wind is strong, mostly in the temperate belt.
- **Log-spiral bays (5:50 to 6:05).** Between rocky headlands a beach curves as an exact logarithmic spiral, tight in
  the lee of one headland and opening out down the coast.
- **Longshore drift and what it builds (6:05 to 8:25).** Waves come in at an angle and the backwash runs straight down,
  so sand saws along the coast. Where the coast turns in by more than about 30 degrees the drift runs on into open
  water as a **spit**; recurved and compound spits as the wind changes; **comet-tail spits** in an island's lee where
  drift on both its shores meets, two of them closing a lagoon; cuspate forelands where two drifts meet; **tombolos**
  that tie an island to the mainland, awash ones at high tide; barrier beaches across a bay and, breached by storms, a
  chain of barrier islands.
- **Estuaries and fjords (8:40 to 10:00).** Drowned river valleys branching inland, bar-built ones closed by sand,
  tectonic ones, and fjords as drowned glacial troughs in the high latitudes.
- **Living coasts (10:06 to 12:00).** Tidal flats with channels behind barriers; salt marsh (temperate) and mangrove
  (tropics) on them, often on a spit's landward side. A volcanic island gets a fringing reef, sinks inside a barrier
  reef and lagoon, then leaves an atoll and at last a flat-topped seamount.

## Against ours

Ours: the made islands' shore (`unity/Assets/Boat/Scripts/IslandMaker/IslandShape.cs`: `Ring`, `beachBearings`,
`BeachOnBearing`, `CliffOnBearing`, the reef and lagoon), the recipe (`IslandRecipe.cs`: beaches, `beachArc`, cliffs,
reef), the biomes' beach looks (`Biomes.cs`, `Natures.cs`), the forest island's cliffs (`LandPlan/CliffFace.cs`), the
fjord island (`IslandMaker/FjordIsland.cs`), and `unity/docs/islands-and-land.md`.

- **Ahead (a cliff's life):** the forest island's sea cliffs are cut by a model of exactly the cycle the video draws:
  the sea's notch, collapse along the beds, talus worn at the foot, the wave-cut platform left behind, gullies and
  seeps (`CliffFace`, C184). The video only names it.
- **Level (beach stone and colour by place):** every biome names its beach and its stone (`Biomes.cs`: shingle in the
  cold, ice-grey shingle by the ice; `Natures.cs`: coral rubble, shell banks, grey shingle; the forest island's black
  sand), as the video says a beach takes the colour of what feeds it.
- **Level (the hand-made coasts):** the fjord island already has bays and headlands, a strandflat cut by sounds,
  skerries along the grain, sand only where the shore is sheltered and cliffs where the fells meet the weather; the
  forest island's only beach is in its cove, and the valley isle's inlet has a spit across its mouth.
- **Level (reefs):** the high islands' fringing reef with a lagoon and a gap, and atolls among the island kinds,
  follow the video's last sequence.
- **Behind (where the sand goes):** on a made island, the islands a crew sails past most, the beaches are seeded
  bearings stepped evenly round the shore, a fixed arc wide, and cliffs are seeded noise on the bearing. Neither looks
  at the outline, so a beach can sit on a point and a cliff fill a bay, and no bay has the half-heart curve. From the
  sea a coast should say: rock on the points, sand in the bays. Experiment #1207.
- **Behind (nothing built by the sea):** no made island has a spit, a comet tail in its lee or a bar tying it to a
  near islet; the sand ends at the ring. These are the shapes a sandy island is known by, and they point downwind,
  which our belt winds (`Sky/WindBelts.cs`) could set. Experiment #1208.
- **Not for us:** the 80 to 20 split across a world's coasts and plate margins (our islands are small and each
  biome sets its own cliff share); estuaries, tidal flats, salt marsh and the sea level's rise (an island
  of a few km has no coastal plain for them); dunes (the temperate onshore belt, a later look). A beach's
  colour from a reef's red coral is already a biome's choice.

## Experiments

- #1207: a made island's beaches put in its bays and curved as half-heart bays, its cliffs on the points (M, outside).
- #1208: a sand spit off a made island's lee point and a bar tying two close islands (S to M, outside then Unity).
