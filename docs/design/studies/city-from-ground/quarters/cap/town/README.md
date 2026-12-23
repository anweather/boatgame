# The town in the caps, as a town

The cap quarter (`../README.md`) held to what a town needs: the checklist is `.claude/skills/make-a-place/town.md`, line by
line below. `before/` is the quarter as the user first saw it.

| Picture | What it shows |
|---|---|
| `key-map.png` | the streets in their order, the quarters, the squares, water, greens, works, lamps, the edge |
| `flow.png` | where everyone walks at dawn, noon and dusk, each way as wide as it is walked |
| `walks.png` | how far each home stands from water, the green, the market, its work, the landing |

Made by `dotnet run --project core/Islands -c Release -- cap-town <facts>` and
`node tools/kit-bench/town-maps.mjs <facts> <out> "<title>"`. Who lives in each home, how many children, and where each
grown person works is written by hand in `Villages/CapTown.cs`; the walks are the shortest by the ways on the ground.

## The checklist, before

| Line | | Before |
|---|---|---|
| An order of streets one sees at a glance | met | 6, 4.6, 2 to 3 and 1.7 m; only Stem Street is edged with stones |
| The main street joins places the town needs joined | met | landing, market, hall |
| Main streets meet only at a named place, not under 60 degrees | met | once, square, before the queen's door |
| Small ways come back: loops, not dead ends | **not** | 36% of the ways lie on a loop; seven yards have one way in |
| From the landing the market, from the market the hall, found without asking | met | one street |
| Something tall to steer by | met | the queen cap seen from 83% of the ways |
| No street washed or ending at a cliff | met | |
| Three to five quarters, each known without a sign | met | five, and the queen's own ground |
| The well-off apart, the poor by the works, the works downwind | **half** | the poor are downwind, but no works stand by them; the one works is upwind |
| A line one feels between them | met | the brook, the caps' shade |
| Squares the widest, busiest, best lit, with somewhere to sit | **half** | the market is; there is no seat in it, nor in the square |
| The inn by a square, its evening out of doors | **half** | it stands there; nothing before its door |
| Some plots empty; gardens | **not** | gaps, but no garden |
| A children's green in every quarter | **not** | none, for 46 children |
| Fresh water within 100 m of every home | **not** | one pool; the middle home 207 m, the farthest 303 m; 31 of 41 over 100 m |
| The well where ways cross | **not** | the pool is a dead end past the poorest homes, so the Crawl, 1.7 m wide, is the busiest way in the town at dawn |
| Somewhere to wash clothes | **not** | |
| Big works by the water, downwind, with crews | **not** | one small works, up the hill, two people |
| Under a third work at home, small workshops in the lanes | met | 17 of 68 |
| The goods' way real and wide enough | met | the lantern lane, 3 m, past no yard |
| Those who work at the slips live beside them | **not** | no slip |
| Fields and woods outside with their paths | met | the hill path to the picking ground |
| Lamps: main street 15 m, elsewhere 25 m, one at each crossing | **half** | posts every 11 m at most, but all one kind and dim: at dusk from the landing the main street cannot be told from the lanes |
| The lamp the town's own; seen from the sea | met | moss lamps, garlands |
| The ruled edge: a row of standing stones | **not** | none but the low circle outside the Ring |
| A gate on the land side, its yard, a path out | **not** | a path, no gate |
| Somebody watching the sea; a beacon, a bell | **not** | |
| One or two grown people a home; each entered by a real door | met | 41 homes, 68 grown, 46 children |
