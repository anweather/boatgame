# HISTORY OF ARCHITECTURE IN SKETCHES: Medieval Town

- **Link:** https://youtu.be/5jvJUPrmS18
- **Channel:** Grim Dream (12k followers), an illustrator's channel drawing the history of architecture in ink and
  watercolour, one building type or one place a film, narrated over the drawing as it grows.
- **Numbers:** 136,700 views, 8,439 likes (6.2% of views, very high), 233 comments, 9 min, 2025-05-05.
- **Why picked:** the fourth `building` note. The curator asked for a channel and a question the first three
  (Townscaper's tile solver; Insomniac's Manhattan from kits; the Samoan fale) did not touch, naming first how a real
  harbour town or fishing village is laid out and why. Searches on fishing villages' layout, harbour towns' growth,
  quays and docks, medieval town planning, Manor Lords' burgage plots, Tiny Glade and procedural villages on terrain
  turned up travel walks through Robin Hood's Bay (297k), Staithes and Polperro (thin narration: parking and pubs), Hull
  History Nerd's "The Town Docks" (32k, 3% likes; read in full, but it is the 18th and 19th century's enclosed docks,
  not a fishing village), a Manor Lords player's "historically authentic burgage plots" (92k), the Tiny Glade rendering
  talk (read for another theme's question) and devlogs with a few hundred views. This one has by far the best likes of
  any, from a channel no note has read, and its question (where in a town each kind of house and work goes, and why
  the streets run as they do) is the question our fishing quarter answers next. It is short and a sketch, not a study:
  a typical town of about 5,000 drawn from the narrator's reading, so its claims are the common account, not one
  place's history.
- **Tags:** ground-works, lanes-and-paths, houses-fit-place

## What it teaches

- **Water first (0:15 to 0:28).** Towns were founded on rivers and other water, for carrying goods, for fishing and to
  turn mills. The water is the reason for the place, and the town is laid from it.
- **The dirty work outside the gate (0:29 to 0:52).** Before the walls, by the gate into the town, a smelly suburb:
  slaughtering and skinning, rendering fat, the smiths. A fish market where smelly goods were sold was put near one of
  the gates (5:17 to 5:27). The work that stinks or burns is pushed to the edge and the way in.
- **Quarters by class and trade (1:05 to 1:30).** The town is split into parts by who lives there and what they make.
  By the walls the poor, carpenters and wheelwrights, in small houses built haphazardly of cheap wood; the town's far
  corners hold the orphanages and shelters.
- **Main ways and the rest (2:04 to 2:24).** The main roads wide and kept, paved with stones or logs, with gutters; most
  streets narrow and muddy, the slops sent down wooden gutters or out of the window.
- **Streets are trodden paths (2:25 to 2:50).** The street grid grew from the paths worn by people, animals and carts,
  the buildings put up along them, which is why medieval streets wind. Towns laid out new on a plan, with regular
  grids, were the rare exception.
- **The rich at the middle (2:52 to 3:20).** The wealthiest lived near the main square; their houses were the tallest
  and most ornate. Poorer merchants and artisans sold from stalls outside the public buildings; the town hall the
  grandest, the merchants' buildings next.
- **What the square holds (3:42 to 5:15).** A pillory by the town hall; more important, the square's water, a well or
  a pump, often big and decorated; and a church with a bell tower at a corner of the market square, a lookout whose
  bells told the town of events and danger.
- **How a town house is built (5:28 to 6:40).** A timber frame, posts every 1 to 1.5 m, heavy beams at the foot and
  the top, rails under and over the windows, braces at the corners, filled with brick or wattle and daub and plastered
  so both look alike; roofs steep, 45 degrees or more, in tiles, slate or shingles, with dormers; chimneys grouped.
- **Jetties (7:06 to 7:22).** Squeezed inside the walls, the streets narrow, so the upper floors jut out over the street
  for more room, carried on close-laid joists.
- **Trade on the ground floor, signs by picture (7:22 to 7:45).** Ground floors were shops and workrooms; with most
  people unable to read, hung signs showing the trade told where a business was and what it sold.
- **Windows (7:46 to 8:30).** Mostly unglazed, closed by wooden shutters, sometimes oiled bladder or parchment; glass
  late and only for the rich; windows small and high for privacy and safety, varying by region, weather and wealth.

## Against ours

Ours: the poor fishing quarter on the valley test ground, the first quarter of the cities' restart
(`unity/Assets/Boat/Scripts/IslandMaker/City/Villages/FishingQuarter.cs`, drawn by `Grounds/FishingQuarterDrawn.cs`),
its study and brief (`docs/design/studies/city-from-ground/README.md`, `village-brief.md`), the building kit
(`unity/docs/building-kit.md`, `Scripts/Kit/`), the path kit (`Scripts/Paths/`) and the city kits' trade buildings
(`IslandMaker/City/*Kit.cs`).

- **Ahead (the ground decides):** the video's towns follow trodden paths on ground it never draws; ours is laid from the
  ground first. The quarter's road follows the river's curve a set height above its dry edge, levelled on its own pads;
  its hill rows stand on earthwork terraces, each pad cut and filled to its floor, with a scar above and a retaining
  wall below, and flights of steps where the ways climb the walls (`FishingQuarter.Lay`, `Houses`, `Climbs`). The
  video's "water first" is our study's first line.
- **Level (the dirty work at the edge, quarters by who lives there):** the study already puts the poor by the works
  ("the poor near the works (fishing, mining), where they work") and the quarter's boats, net racks and landing are
  between the road and the water. The video adds where the smelly work goes (by the way in, outside); a fish-gutting
  and smoking place at the quarter's end would be the same rule, worth keeping for the second quarter and the edge
  between them (the study's step 5), not an experiment now.
- **Level (signs by picture):** the city kits already hang a thing of the trade from a bracket over a board (`CapKit`,
  `ChalkKit`, `SaltKit` and the rest), the video's picture signs. The fishing quarter has no trade buildings to hang
  one on yet.
- **Level (the roof's pitch):** the quarter's cottages rise 2.1 to 2.7 m over a 4.6 to 6.4 m depth (`QuarterHouse`,
  `GabledThatch.Pitch`), about 33 to 50 degrees, most near 41: a little shallow for thatch against the video's 45 or
  more, but within what the eye takes.
- **Behind (every house the same wherever it stands):** in the video a house's place tells its standing: the tallest
  and most ornate by the square, small cheap wooden ones at the edges. In our quarter every house draws its walls
  (boards 30% of the time), chimney (70%), eaves, rise and size from the same hashes whatever its row or how near the
  landing it stands, every household is `Standing.Low`, and none has a trade on its ground floor (`FishingQuarter.Houses`,
  `Settlement`). The brief's own bar asks that "better houses stand apart on good ground". A quarter whose houses grade
  by place would show a player the main street and the heart from the water. Experiment #1319.
- **Behind (lanes not laid where feet go):** in the video the streets are the paths people wore, and the houses came
  after along them. Our quarter's lanes are set every 30 to 40 m along the road (`laneAt`) and run straight up the hill
  with a 0.8 m sine wobble; each hill-row house gets a 1.4 to 2.2 m stub from its door that need not reach any lane or
  the road. The path kit can already draw a way's wear and width (`WornPath.Along`); what it is not given is where the
  wear would be. Experiment #1320 (a rule for the village maker, #1120, which asks only that each pad be reached).
- **Not for us now (the square's well and bell tower):** a well at the square and a bell tower at its corner as the
  town's lookout and warning are the study's "square with its points of interest", for when main roads meet in the
  whole small city (step 6); a tower seen from the sea is a landmark worth trying then, with the storm warning
  (#1153). The starting village's heart has its own experiment (#1248).
- **Not for us now (jetties, timber framing's spacing, shutters):** jetties and close-studded frames are a city look's
  choice (the city-kind work, one building at a time); our plain look has no second floor in the quarter yet. If
  #1319 gives the front row a second floor, a jetty over the road is the obvious next try.

## Experiments

- #1319: would the fishing quarter's houses graded by where they stand (two storeys, stone, chimneys and a hung trade
  sign on the road by the landing; low board houses up the hill lanes) let a player read the main street and the
  quarter's heart, where now every house draws from the same chances whatever its row?
- #1320: would the fishing quarter's lanes laid as the ways feet wear (from each door by the easiest grade down to the
  road, joining where they run close, wider where more doors use them) read as a place that grew, where now lanes are
  set every 30 to 40 m straight up the hill and a hill-row door has only a short stub?
