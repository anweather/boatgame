# Building Beauclair in The Witcher 3: Wild Hunt - Blood and Wine

- **Link:** https://youtu.be/9vEfH9SJ9mY
- **Channel:** GDC Festival of Gaming (555k followers); the speaker is Kacper Niepokólczycki, environment artist at CD
  Projekt Red, one of the team that built the city, at GDC 2017.
- **Numbers:** 157,231 views, 2,754 likes (1.8% of views), 133 comments, 55 min, 2017-05-15.
- **Why picked:** six themes tied lowest at five notes, and `building` is the first of them in the table. Its one tag no
  note had compared was `cities`: the five notes read a tile solver, Manhattan from kits, a Samoan house, a medieval
  town's layout and grown plans, none how a single city is made so that a player finds the way in it and a machine can
  draw it. This is the studio's own account of that. The channel has been read often, this studio never. Passed over:
  Next Level Game Art's film on the same city (61k), which retells this talk; GDC's "Urban Planning in Games" (44k),
  "Interior Design and Environment Art" (241k) and "Fallout 4's Modular Level Design" (197k); PBS on Hawaiian house
  builders (141k), a portrait with little building in it. Kept for a later run: Gesiþas Gewissa's woven, thatched house
  raised by hand (zb2bfBon6zE, 1.7M views), which says how long each stage took, for the new village's homes (#1629);
  and Butser Ancient Farm's two short films on a house pulled down after 14 years (N4Qr0sE8pAQ, ttZIZu6lbVU), what had
  rotted and what the last storm did, for the ruined village (#1626).
- **Tags:** cities, houses-fit-place, village-variety, lanes-and-paths, distance-levels, frame-bench

## What it teaches

- **Finding the way comes first (6:55 to 8:18).** From Novigrad they knew that a player who doesn't know where they are
  has no fun. So the layout began with what is seen from nearly everywhere: the land's tallest mountain, outside the
  walls, and the palace above the town.
- **The slope is the compass (10:15 to 11:01).** Harbour at the bottom, then the poor, then the rich, the palace on top,
  each quarter with its own kind of house. A player learns "very easily and very fast" that higher means richer.
- **Where that failed: raise, add, then bend (11:04 to 15:04).** Walking the grey-box town showed streets where neither
  could be seen. So the town hall in the middle was made bigger and taller, a tall temple was added for the south end,
  and streets were bent until they looked at the palace. By the lake a player sees palace, mountain and temple at once,
  and chooses.
- **Long views broken on purpose (15:10 to 20:27).** Arches across the one long street, a cloth hall built over the mouth
  of the main square (seven furnished houses, a crowd, a wine fair), changes of level, and streets that take "at least
  two turns" to see the end of. Each hides the moment something loads or swaps, and looks like a real old town.
- **Other people's feet find the short cuts (20:36 to 23:23).** The story, quest and sound teams walked the grey boxes.
  Houses were moved apart for a path, a link was cut between two streets, and just before launch a straight way down
  from the top of the town to the harbour went in, risky and "totally worth it". The places never moved, only the ways
  between them.
- **Six hardest places (25:16 to 28:34).** What stands near had half a million triangles and 300 MB of textures. They
  chose the six places likeliest to break that (harbour, lower town, upper town, main square, the temple over its
  catacombs, a terrace looking over the whole land) and had a report on them once or twice a week. If those fit, so
  would the rest.
- **One house against the whole city (28:34 to 34:37).** One furnished house took 208,000 triangles and 60 MB of
  textures. So a house and its rooms load whole only within 20 m, a simpler one to 50 m, a stand-in beyond, with a
  painted trick of a room behind its windows; and what other houses hide is not drawn (only the roof's pieces, when only
  the roof shows). Houses cut into ground floor, middle and roof for that became building blocks, stacked into others.
- **One material for a whole quarter (35:11 to 41:15).** A texture of its own would have cost 72 MB a house. Instead one
  material holds seven (clean plaster, worn plaster, brick...), mixed by weights painted on the house, a tint on any
  layer and dirt over all. The rich quarter's houses all share it and look very different.
- **Things in sets (42:26 to 45:13).** A small team made laid tables, stalls and whole rooms as sets; the speaker dressed
  the market in three minutes with them, then swapped pieces so that no two are the same.

## Against ours

Ours: the great cities' plans (`unity/Assets/Boat/Scripts/IslandMaker/CityLayouts.cs`, `CityThemes.cs`,
`CityNetwork.cs`), how they are drawn (`Scripts/City/`, `Kit/Drawn/KitDrawn.cs`, `Materials/Shaders/KitGround.hlsl`) and
the chalk city read at eye height (`docs/design/studies/chalk-city/README.md`, C121, C124, C129). The cities' look is
paused and starts over from one quarter (`docs/design/studies/city-from-ground/README.md`); the talk is most use at that
study's step 6, the whole small city.

- **Behind (knowing where you are):** the chalk city is the only one we have read from the street. Its great building
  showed from none of 8 spots, then from 3 once it stood at full height; its far windmill shows from 32 to 58% of each
  quarter's street points. It has since got one plain main street and quarters with looks of their own (C123, C125), not
  read again. No rule asks a street to look at a landmark: the great building is placed to see the sea. Our wild islands
  do prove that each sight is seen from its lookout (`IslandViews.Sees`); our cities don't. The bone city, the one in
  play, was never read so, and its plan's lines for paths, edges, quarters, squares and landmarks all say "not yet". On
  screen: off the main street a crew can't tell where the middle of town is. The task for it, C122 (#940, later), keeps
  houses low or moves them out of the view; Beauclair's order is the one to try first: raise the building, add a
  landmark for the part that sees none, then turn the street to face one.
- **Behind (which way is up-town):** ours has a rule a player could learn too (the rich upwind, smoke and stink downwind;
  by height in the terraced cone), but the street hardly shows it, and in the fishing quarter the houses are alike in
  every row. #1319.
- **Behind (each house its own):** in a great city all houses of a kind wear the same clean colours. The drawer lays a
  look's painting (grain, bark, stone) only on woven walls; the wear the villages have (damp and moss at the foot,
  streaks under the eaves) is switched on only at the home village and the test grounds; a household's standing changes
  the tone of its furniture, never of its walls. Beauclair gets a quarter of old houses, each different, from one
  material. #1154.
- **Behind (the dearest places watched):** the sail in to a city is guarded against long frames, but none of the 27 views
  whose frame rate the nightly holds stands in one, and the city's own measure is run by hand at three spots chosen by
  eye (`tools/measure/city/stand.mjs`). #1171.
- **Behind, with little to win now (houses hidden by houses):** nothing keeps us from drawing what other houses hide. On
  the PC the bone city's main street took 3.5 ms a frame when it was last timed there (C61); on the Mac about 30. Worth
  opening only if a weaker machine must hold 60 frames a second.
- **Ahead (short walks by rule):** a cross lane is laid wherever the way round is over 1.6 times the line across, and a
  test holds the middle walk between two doors to 1.45 times the straight line in both kinds of city in the game.
  Beauclair found its short cuts by testers, the best one just before launch.
- **Ahead (nothing to hide):** our houses are whole to 150 m, simpler to 600 m, blocks to 3.2 km and a skyline from
  12 km, each change faded rather than swapped, and the film of an arrival counts no jump in the city. A street of ours
  can keep its long view to the sea.
- **Ahead (rooms):** real furniture seen through any open door within 40 m and nothing drawn behind a shut one, against
  rooms that load at 20 m and a painted one behind the glass.
- **Level (things in sets):** yards, stalls and rooms are laid by rule from each household's trade and standing, so ours
  take nobody's three minutes; theirs are denser.
- **Not for us:** weights painted by hand (ours would be worked out from where a wall stands), texture budgets (a handful
  of small paintings serve every look) and a city shared out among artists by quarter.

## Experiments

None filed: the open pile is large, and what the talk adds belongs to experiments already open. It speaks to:

- #1319 (houses graded by where they stand): Beauclair's grade runs one way, up the slope to its greatest building, so
  it is also a compass. Ours should run toward a landmark, and the test should ask a player which way the heart lies.
- #1154 (one village laid on two islands): our own test found that new colours alone don't hide the first village,
  because its outline stays. Beauclair stacks the same ground floors, middles and roofs into other houses and gives each
  its own tint and wear, so outline and dressing change together.
- #1171 (a full turn at each bench place): choose the places by their cost too. A city's market and harbour come first,
  and none of our kept views stands in either.
