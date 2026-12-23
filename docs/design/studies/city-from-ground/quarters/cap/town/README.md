# The town in the caps, as a town

The cap quarter (`../README.md`) held to what a town needs: the checklist is `.claude/skills/make-a-place/town.md`, line by
line below. `before/` is the quarter as the user first saw it; the pictures one folder up are of that time too.

**Look first at `flow.png` beside `before/flow.png`,** then `green-low.jpg`, `main-street-night-dusk.jpg`, `works-inland-low.jpg`.

| Map | What it shows |
|---|---|
| `key-map.png` | the streets in their order, the quarters, the squares, water, greens, works, lamps, the edge |
| `flow.png` | where everyone walks at dawn, noon and dusk, each way as wide as it is walked |
| `walks.png` | how far each home stands from water, the green, the market, its work, the landing, before and now |

The pictures, 34 of them, are at eye height: `<what>-<light>.jpg`, the lights noon, morning, dawn, low (a low sun) and dusk.
`kinds/` has the sheets of the three new kinds of building. The eyes and lights are kept in
`views.json` here.

## How it is made

- **Maps:** `dotnet run --project core/Islands -c Release -- cap-town <facts>`, then
  `node tools/kit-bench/town-maps.mjs <facts> <out> "<title>" [--before <facts>]`.
- **The whole set of pictures:** `node tools/kit-bench/scenes.mjs docs/design/studies/city-from-ground/quarters/cap/town/views.json <folder> [--only green,market-dusk] [--fine 1]`.
- **Code** (`unity/Assets/Boat/Scripts/IslandMaker/City/`): the plan `Villages/CapLanding.cs`; who lives and works where, the
  walks and the flow `Villages/CapTown.cs`; what is new out of doors `CapLandingTown.cs`; the new kinds `CapLandingTrades.cs`.
- Who lives in each home, their children, and where each grown person works is written by hand; the walks are the shortest by
  the ways on the ground. Counts of walks are this study's own reckoning (two trips to water at dawn, one at noon, home and
  back at noon, everyone to the market and back at dusk, 14 loads a works a day), not measured from the game's people.
- The people in the pictures are the bench's stand-ins (`tools/kit-bench/Meshes/Person.cs`), put where that day has them.

## The checklist, before and now

| Line | Before | | Now | |
|---|---|---|---|---|
| An order of streets one sees at a glance | met | 6, 4.6, 2 to 3 and 1.7 m; only Stem Street is edged with stones | met | the same, and one side street to the market 3.8 m; amber lanterns on the main street only |
| The main street joins places the town needs joined | met | landing, market, hall | met | the same |
| Main streets meet only at a named place, not under 60 degrees | met | once, square, before the queen's door | met | the same |
| Small ways come back: loops, not dead ends | **not** | 36% of the ways lie on a loop; seven yards have one way in | met | 82% on a loop; the largest of the rest are the way to the pool and the hill path beyond the gate |
| From the landing the market, from the market the hall, found without asking | met | one street | met | the same |
| Something tall to steer by | met | the queen cap seen from 83% of the ways | met | 83% |
| No street washed or ending at a cliff | met |  | met | the same |
| Three to five quarters, each known without a sign | met | five, and the queen's own ground | met | five; the works have joined the Low Roots |
| The well-off apart, the poor by the works, the works downwind | **half** | the poor are downwind, but no works stand by them; the one works is upwind | met | slip, dye house and smokehouse downwind on the west shore, the poor beside them |
| A line one feels between them | met | the brook, the caps' shade | met | the brook now runs purple below the dye house |
| Squares the widest, busiest, best lit, with somewhere to sit | **half** | the market is; there is no seat in it, nor in the square | met | benches round both |
| The inn by a square, its evening out of doors | **half** | it stands there; nothing before its door | met | four tables out of doors under the lamps, people at them |
| Some plots empty; gardens | **not** | gaps, but no garden | met | five gardens of spawn beds |
| A children's green in every quarter | **not** | none, for 46 children | met | five, 150 to 230 m2, each with its own play things and seats; the middle home 61 m, the farthest 125 m, for 66 children |
| Fresh water within 100 m of every home | **not** | one pool; the middle home 207 m, the farthest 303 m; 31 of 41 over 100 m | met | eight places; the middle home 36 m, the farthest 95 m |
| The well where ways cross | **not** | the pool is a dead end past the poorest homes, so the Crawl, 1.7 m wide, is the busiest way in the town at dawn | met | each by a crossing, a green or a square; the Crawl at dawn carries a fifth of what it did |
| Somewhere to wash clothes | **not** |  | met | washing stones at the brook |
| Big works by the water, downwind, with crews | **not** | one small works, up the hill, two people | met | the boat slip (9 people), the dye house (8), the eel landing and smokehouse (3) |
| Under a third work at home, small workshops in the lanes | met | 17 of 68 | met | 12 of 92 |
| The goods' way real and wide enough | met | the lantern lane, 3 m, past no yard | met | the works way, 3.2 m, along the shore to the quay, past no family yard |
| Those who work at the slips live beside them | **not** | no slip | met | four houses round the slip cap, 26 to 44 m off |
| Fields and woods outside with their paths | met | the hill path to the picking ground | met | the hill path goes out by the gate |
| Lamps: main street 15 m, elsewhere 25 m, one at each crossing | **half** | posts every 11 m at most, but all one kind and dim: at dusk from the landing the main street cannot be told from the lanes | met | 8 m at most between lamps on the main street; every lane within 12.5 m of a light; a lamp near each crossing |
| The lamp the town's own; seen from the sea | met | moss lamps, garlands | met | a stalk bent over the street with a lantern cap hung from it |
| The ruled edge: a row of standing stones | **not** | none but the low circle outside the Ring | met | 103 stones, shore to shore, on the land side |
| A gate on the land side, its yard, a path out | **not** | a path, no gate | met | the hill gate, two great stones under a shelf, a yard with seats inside |
| Somebody watching the sea; a beacon, a bell | **not** |  | met | a lookout on the east gate cap: a watcher, a snail-shell horn, a beacon |
| One or two grown people a home; each entered by a real door | met | 41 homes, 68 grown, 46 children | met | 53 homes, 92 grown, 66 children |

Lines that do not fit this place: a wall with towers (the ruling gives the caps a row of stones), a trough for beasts (none are
kept in this quarter), a city's 120 households (this is one quarter of one).

## How the water works

The spring rises among boulders inside the hill gate. A pipe of split stems on stalks carries it down 147 m, over people's heads
where it crosses a way, to the family well and on to the market well. The other five are **drip wells**: a rope of moss hangs from
a giant cap's gills into a tuff bowl, and what the cap gathers runs down it. The brook is for washing and dyeing.

## What is new

- **Homes** (12): four round the slip cap, three round the back cap by the hill gate, three along the east shore, two by the
  lantern works. **Working buildings** (3): the dye house, the eel smokehouse, the spore mill (`kinds/`), beside the lantern works.
- **The boat slip:** a great cap turned gills up and carved into a hull under sheer legs of two stems, the next cap waiting beside
  it, a scaffold, boards of shelf fungus, a steam stove. **The dye yard:** six vats, long cloths on stalks, a fire boxed in tuff.
- **Play things:** a swing from a root, a stump with a slide, caps to step up, a hollow stem, puffballs, a rocking plank, an old
  snail's shell.
- **The guide's kinds** kept: the dye house's tuff shed, fire and flue, its vats open and its cloth high; the mill's low flesh house,
  flat shelf roof, hopper tower with a hoist, gills drying down its side; the fish landing's jetty, traps and gutting bench. **Changed:** the slip
  is open to the sky, not under a cap dome; the smokehouse is ours.

## The rounds (the whole set each time)

1. Rough and whole. Standing stones read as tree stumps; dusk too dark, no light on the main street; tables and greens nearly
   empty of people, by a fault in how they were placed; two views looked into a stem.
2. Stones cut as slabs, dusk raised, larger light from the lanterns, people everywhere, drip ropes that read as moss. Then: hulls
   seen against the sun, robes with legs through them, benches with a loose back.
3. Barrows by each works; the lookout's stalk out of its own view; the slip seen from the head of its ways.
4. No lamp in the gateway; the lookout's cap closed; the mill seen past its barrow.
5. The set here.

## What is weak

- **The west side of the market is squeezed at dusk:** 102 walks on the lane round the market cap, 2.6 m wide, against 127 on the main
  street. The houses round that stem leave no more room; moving the sieve maker's house would.
- **Heavier plain:** 5.30 million triangles whole (the quarter was 4.65), 1.31 million plain (0.85). Lamps, stones and the wells' ropes
  have no plain shape yet. The bar for a settlement is 150,000 (D53).
- The ground close to the feet is still the plainest thing in every picture, and the people are stand-ins with no faces.
- The stone keeper's children have 125 m to a green, and 218 m to the market: the back yard is far out.
- Nothing here has been compiled by Unity. The slide, steps, pipe and lookout have no colliders of their own.
- The rooms of the three new kinds have the quarter's plain table and seats; the insides are another worker's task.

## What the checklist should change

- **Say what "lit" means.** Before, posts stood every 11 m and the main street was still lost at dusk. Ask that the main street's lamp
  differ in colour or shape from the lanes', and judge it by a picture from the landing.
- **Hold the flow to a rule:** no lane busier than the main street at noon or dusk, and the narrowest never the busiest. The flow map found the
  fault that no picture showed.
- **A green within 150 m of every home with children,** as well as one in every quarter.
- **Loops: 75% of the ways' length,** a stem's own ring not counted, since a ring at the end of one lane is still a dead end.

## For the user to decide

- Are giant snails the town's? Their old shells are a play house and a horn here.
- Carved cap boats of 10 m: may the town build them, beside the ship the guide gives its root slip?
- The rope-of-moss wells: keep as this town's own water?
