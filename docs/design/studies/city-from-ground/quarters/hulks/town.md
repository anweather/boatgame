# How the hulk landing works as a town

Held to the checklist of `make-a-place/town.md` (the user's rulings), 2026-12-23. The sums are `City/HulkTown.cs`, the shared things
`City/HulkLandingGreens.cs`; the maps, the table and the numbers are printed again by
`dotnet run --project core/Islands -c Release -- hulk-landing town <folder>`; `HulkLandingTests.ItWorksAsATown` keeps them.

- **`town/key-map.png`:** the quay sand, Hawser Street cream, the Ring pink, rows and lanes grey, the Squeeze orange, Pump Lane green-grey, the
  children's rafts bright green, the High Planks yellow. Hulls by quarter: the landing yellow, the middle ranks brown, the high sterns
  purple, the half-sunk green, the lofts blue, the smoky hulls black, the flagship red. Small yellow dots are lamps, blue is rainwater, orange the
  inn's tables, black the watch bell; white rings are the four places where ways meet; yellow diamonds are the landmarks.
- **`town/flow-dawn.png`, `flow-noon.png`, `flow-dusk.png`:** where people walk, each way as thick as it is used.

## Against the checklist

| Asked | Here |
|---|---|
| an order seen at a glance | quay 6.8 m, Hawser Street 4.7 m and the only street with red posts, rows 3 to 4.4 m, lanes 2 m, the Squeeze 1.8 m |
| a main street joins two places the town needs | the landing and the market; at noon it carries the most of any street from the quay |
| main ways meet at a named place | the quay's head, the Crossing, the Forefoot, the market deck |
| loops, not dead ends | **added:** the Upwind Walk joins the west ends of the quay and all three rows. What still ends, ends at something: the finger, the wreck, the fire float, the island, a children's raft |
| something tall to steer by | the mark sail is seen from 83% of the ways, one of three landmarks from 95% |
| three to five quarters, a line felt between them | five, and the flagship: open water, a step down, one plank |
| the inn's evening out of doors | **added:** three tables, benches and strings of lanterns on the quay beside it |
| not every plot built on; a children's green in every quarter | **added:** three rafts kept for children, inside a net fence, with benches: a swing and a boat to climb (west), a pool for toy boats and a see-saw (the poor), casks to step along and a see-saw (north) |
| fresh water a short carry | **added:** six rain sails, each a funnel over a butt with a washing tub, and the flagship's own cask |
| the well where ways cross | one by the Crossing, one at the quay's head, one on each raft, one on Sternlight Row |
| big works by the water, downwind | the tar boiler and smokehouse outermost; the lofts at the edges |
| the goods' own way | barrels and fish go by boat from the fire float to the quay; the plank to it is too narrow for them on purpose, so it can be cut |
| fewer than a third work at home | 8 of 33 homes |
| lamps to be seen from lamp to lamp | 75; the quay and Hawser Street never over 7.7 m from one, 99% of all ways within 12.5 m. The fire plank has none, on purpose |
| walls | none: the hulks are open, as ruled |
| an open town still watches | the lookout on the maintop, and **added** the watch bell at the quay's head |
| one or two people a home | 58 people in 33 homes, one to three |

## The walks (metres, by the streets)

| To | The middle home | The worst |
|---|---|---|
| fresh water | 27 | 65 (the knot judge) |
| a children's raft | 55 | 85 (the berth reeve, who has no children) |
| the market | 101 | 150 (the oakum pickers) |
| work, for those who go out | 91 | 189 (the crab man, to the finger) |
| the landing | 91 | 189 (the crab man) |

## What the maps say is weak

- The three high sterns in the north-west carry water farthest and nobody passes their doors but themselves. Quiet, as the rich want it.
- The Squeeze is as busy as Hawser Street at dusk, as the short way from the rows to the inn. True to a town, but it is 1.8 m wide.
- The crab man lives at the north end and his boat lies at the south. A mooring at the north raft would mend it.
- The sums count walks in the streets only, not the High Planks between neighbours, whose decks are reached by the stairs inside.
- Who works where is my own, written by hand; the guide does not say.

## Every home

People, where they work, and metres to each.

| Home | People | Works at | Water | Children's raft | Market | Work | Landing |
|---|---|---|---|---|---|---|---|
| inn | 2 | home | 28 | 82 | 147 | 0 | 37 |
| berth reeve's stern | 1 | the quay | 8 | 85 | 148 | 13 | 37 |
| lamp trimmer's hull | 2 | the streets | 23 | 74 | 114 | 28 | 42 |
| oar maker's hull | 2 | home | 39 | 53 | 130 | 0 | 57 |
| sail patcher's hull | 1 | the sail loft | 38 | 52 | 129 | 114 | 58 |
| wreck finder's stern | 2 | the wreck | 26 | 30 | 131 | 28 | 87 |
| chandler's hull | 1 | home | 20 | 71 | 111 | 0 | 45 |
| ferrywoman's stern | 1 | the finger | 13 | 52 | 95 | 74 | 74 |
| figure carver's stern | 1 | home | 20 | 44 | 102 | 0 | 82 |
| pump mender's hull | 2 | the wreck | 39 | 43 | 112 | 109 | 76 |
| lasher's hull | 3 | the streets | 24 | 65 | 71 | 21 | 85 |
| net mother's stern | 3 | the net loft | 26 | 57 | 73 | 91 | 114 |
| cooper's hull | 2 | the smokehouse | 27 | 58 | 97 | 118 | 90 |
| bell ringer's hull | 1 | the quay | 26 | 56 | 96 | 74 | 91 |
| pilot's stern | 2 | the finger | 5 | 34 | 97 | 120 | 120 |
| salvage seller's hull | 1 | home | 23 | 66 | 71 | 0 | 85 |
| block maker's stern | 2 | the rope walk | 37 | 40 | 49 | 94 | 115 |
| head pumper's hull | 3 | the streets | 8 | 11 | 78 | 49 | 112 |
| rope seller's hull | 1 | home | 42 | 73 | 87 | 0 | 128 |
| knot judge's stern | 1 | the flagship | 65 | 77 | 115 | 115 | 157 |
| wreck broker's stern | 2 | the flagship | 57 | 70 | 123 | 123 | 164 |
| old captain's stern | 1 | the flagship | 49 | 62 | 131 | 131 | 163 |
| fish hull | 2 | home | 59 | 62 | 117 | 0 | 159 |
| lantern maker's hull | 2 | the flagship | 35 | 55 | 35 | 35 | 128 |
| hatch keeper's hull | 3 | the rope walk | 27 | 30 | 63 | 44 | 156 |
| ferry boys' half hull | 3 | the finger | 32 | 64 | 133 | 61 | 61 |
| widow's half hull | 1 | home | 45 | 50 | 119 | 0 | 74 |
| eel woman's half hull | 1 | the net loft | 28 | 32 | 101 | 93 | 97 |
| twins' half hull | 2 | the tar boiler | 14 | 18 | 87 | 45 | 106 |
| rag sorter's half hull | 2 | the sail loft | 25 | 29 | 65 | 109 | 132 |
| old pumper's half hull | 1 | the net loft | 44 | 47 | 76 | 33 | 151 |
| oakum pickers' half hull | 2 | the tar boiler | 43 | 81 | 150 | 108 | 72 |
| crab man's half hull | 2 | the finger | 14 | 17 | 96 | 189 | 189 |
