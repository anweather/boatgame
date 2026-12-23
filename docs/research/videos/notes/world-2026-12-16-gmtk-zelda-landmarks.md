# How Nintendo Solved Zelda's Open World Problem (Breath of the Wild's landmarks and the triangle rule)

- **Link:** https://youtu.be/CZzcVs8tNfE
- **Channel:** Game Maker's Toolkit (Mark Brown; 1.75M followers). It rebuilds Nintendo's own talk at CEDEC 2017
  (Japan), which was never put online: Mark Brown had the Japanese write-ups translated and found the slides again.
- **Numbers:** 3,162,000 views, 115,100 likes (3.6% of views), 3,600 comments, 9 min 31 s, uploaded 2023-05-09.
- **Why picked:** the third `world` note. The first read real wayfinding (TED-Ed), the second precision far from the
  origin (xen-42); the curator asked for a different channel and question. Five searches (open-world streaming talks,
  Ghost of Tsushima's world design, Breath of the Wild's triangle rule, impostors and far detail, Unity streaming)
  turned up GDC design talks (Ghost of Tsushima's "Letting the Island Guide You", 21.6k; Horizon's procedural
  placement, already read for `life`), Razbuten's "How Small Open-World Games Feel Big" (1.2M) and this. Nothing
  well received on Unity streaming came up. This one is by far the best received (3.2M views, 3.6% likes), from a
  channel no note has read, short, and it carries the makers' own findings (their playtest heat maps) on the question
  closest to play: how a world is laid out so that a player travels it by curiosity and still reaches what matters.
  Ghost of Tsushima's GDC talk and Razbuten's are kept for later `world` runs.
- **Tags:** playtest-paths, island-outlines, vantages, islands-in-sight

## What it teaches

- **Points and lines failed (2:03 to 3:20).** The first plan: about 15 tall, lit towers seen from anywhere (each
  climbed reveals a piece of the map), with events placed along the roads between them. Playtesters felt tied to an
  invisible guide rope; those who left it got lost or found nothing. Nintendo drew every tester's path on the map as a
  heat map: 80% walked tower to tower, 20% wandered at random, neither what they wanted.
- **Many smaller lures, each worth something (3:27 to 4:28).** Instead, a wide variety of places worth going to
  (shrines, stables, enemy camps), each with an obvious gain: shrines raise health, camps hold weapons, stables gained
  beds, a shop and people with rumours. Resources were placed to pull too: no free hearts, so you go to forests for
  mushrooms; rare money, so you go to mountains for ore.
- **Every kind of place shows from far off (4:32 to 4:54).** Small places were made to stand out from a distance or
  from a height: a shrine glows, a campfire sends up a tall column of smoke, an enemy camp is built round a huge
  skull-shaped rock, a stable is a giant wooden horse's head.
- **The triangle rule (5:07 to 5:56).** The land is made mostly of triangles: hills, cones and pyramids. Facing one,
  you choose to climb it or go round. The eye runs to its tip, where a place can be set to draw you. And above all, a
  triangle hides what is behind it, so only a couple of places are on screen at once, never a field of a dozen.
- **The chain of "what's that?" (5:56 to 7:08).** As you go round or over a hill, more is revealed by degrees, so on
  the way to one place two or three new ones show; you are drawn off, then go back, then are drawn off again, and
  arrive at the tower you were meant to reach anyway, along a trail of your own choosing.
- **Lures change with need and the hour (7:45 to 7:59).** Which places pull depends on what you are after (power
  makes shrines and camps the better pull), and at night other places light up and become the ones that pull.
- **The second heat map (8:06 to 8:25).** After the change the 80/20 split was gone: everyone roamed by curiosity,
  and almost all still reached the key places.
- **Scale from a real town (8:47 to 8:57).** To judge the size and density of the map they first ran Link round
  their home town, Kyoto, from Google Maps' data.

## Against ours

Ours is the world's layout (D33, the seascapes, `IslandMaker/IslandLayout.cs`, and the horizon census
`core/Islands/Horizon.cs`), each island's sites and its draw (D28, `IslandMaker/SitePlanner.cs`, `Sites.cs`'s
`lure`), the views (D36, `IslandMaker/Views.cs`, `Sights.cs` with each sight's tell), the far view (`Far/Reach.cs`,
`Far/IslandFar.cs`, `Far/FarShapes.cs`, the forest island's beacon `Sky/ForestBeacon.cs`, a great city's skyline
F46), the island plan's squares (`LandPlan/IslandPlan.cs`) and the open tasks on tells (#97 smoke means a village,
#98 a volcano's plume, #232 the sights' giveaways as data for play).

- **Ahead (the world's own triangle rule):** at sea the curve of the world and the air's haze do what Hyrule's hills
  do, and we chose that on numbers: D33 came from the user's "I don't want a million islands on the horizon", measured
  that the old squares showed a median of 17 islands from the deck everywhere, and cut the sea into open ocean,
  scattered seas and archipelagos (a median of none, 5 and 18 in sight). The density of what is in view was set by
  measure, where Nintendo set it by hand.
- **Ahead (a draw on every island, a gain at every draw):** every island has a draw, its reason to exist, and the site
  planner's rules fail an island whose draw is no reason to go (`SiteRules.Faults`: "its draw ... is no reason to
  go"; `Sites.cs` marks cairns, camps, middens and the like as no lure). Nintendo's "each place gives a clear gain" is
  written as a check here.
- **Level (seen from a height, the view that shows the next thing):** D36 is Nintendo's tower and triangle tip on one
  island: each sight has a vantage found by line of sight, every vantage a trail leads to shows something out of reach,
  an islet's summit shows the next island, and a tell (a sound, a plume, birds, steam, a glow) gives a sight away from
  further than it is seen (`Sights.TellReach`, a plume to 3 km). As data it is level; in play it is not yet drawn (V3,
  V4, #232).
- **Level (the hour changes what pulls):** sights carry when they show (dawn, dusk, night, low water, a wind's quarter;
  `SightShows`), and a great city's lamps and fires show as points at night from 12 km (`FarLights.shader`). Breath of
  the Wild's night places, fixed by the clock as D2 wants.
- **Level (one tall beacon):** the forest island is the one beacon across the crossing (D04), its cloud cap and rain
  drawn from far off (`ForestBeacon`); Hyrule's tower, without the tower's danger of a single guide rope, since it is
  one pull among many.
- **Behind (nothing measured while moving):** the horizon census counts what is in sight from fixed points; nobody has
  measured the chain itself: sailing on, how often a new island comes over the horizon, how long the stretches with
  nothing new last, and whether from every island's beach or summit a next island shows. On screen: a crew leaving an
  island in a scattered sea always has one or two outlines to choose between, and a new one rises before the old one
  sinks. Experiment #1272.
- **Behind (no heat map of where crews go):** Nintendo found its first design wrong only by drawing the testers' paths.
  Nothing in our game writes where a crew sails or walks in a playtest, so we cannot see whether ours follow one line
  (the home lane, the nearest island) or roam. Experiment #1273.
- **Behind (every island looks the same from afar):** past its hand-over an island is its ground with its palms'
  crowns, coloured sand, grass and rock (`IslandFar`); only the forest island (its cap) and a great city (its
  skyline) have a mark of their own. Breath of the Wild gave every kind of place a far silhouette (the horse's head,
  the skull rock). Our made islands' sites are not yet drawn in play at all, near or far (only the cities and the home
  island's hand-made places are), so a site's own far shape comes later; the first question is whether the islands'
  outlines alone can be told apart and remembered. Experiment #1274.
- **Behind, already a task (smoke means people):** the campfire's column of smoke is #97 (B13, smoke seen from afar
  for every village, later) and a volcano's plume #98; not filed again.
- **Not for us:** resources made scarce to push players toward places (no hearts, rare money). Ours are pulled by what
  is there to find and to make (D28's gains, the crafting); scarcity as a push is a design choice for the play theme,
  not the world's layout, and nothing here argues for it.
- **Not for us:** climb it or go round it. At sea the choice is the wind's (which side of an island is the lee, which
  course is a beat); it is already there, from the wind, not from the land's shape.

## Experiments

- #1272: sailing across the sea, how often does a new island come into sight, how long are the stretches with nothing
  new, and does every island's summit show a next island to sail for?
- #1273: drawn over the chart, where do crews sail in a playtest: island to island by what they see, along one line,
  or adrift with nothing in reach?
- #1274: once a crew has seen an island up close, can they pick it out again from 5, 10 and 20 km by its far outline,
  or do our islands all read as the same low green lump?
