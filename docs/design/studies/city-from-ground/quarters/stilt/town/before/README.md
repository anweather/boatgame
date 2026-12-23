# The stilt quarter as a town, before it was mended (2026-12-23)

The quarter as `feature/quarter-stilt` left it, held to `town.md` line by line. Look at the three sheets in this order.

![The key map](key-map.png)
![The flow](flow.png)
![The walks](walks.png)

## What the sheets say

1. **There is nowhere for a child to play and no shared fresh water,** in a town of 184 people. Six rings in the legend are empty.
2. **The Kettle Ring does not reach the quay.** Both its ends stop half a metre short of the quay's edge (0.54 and 0.51 m), with water
   between. It looks joined. So its last 25 m on each side are walked by nobody, and everyone from the west walks round by the Long Walk.
   The test let it pass because it allowed 0.6 m.
3. **The narrowest lane is the busiest lane.** Needle Lane, 1.6 m wide, carries 18 to 22 people; Honey Lane, 2.7 m wide, 2 at dawn and dusk.
4. **The Lamp Ring's west end stops in the air.** The west side's only way to the quay is through Needle Lane.
5. **What the town makes is not said.** Dyer, smoker, canoe builder and shell burner have homes and no place to work.
6. **What was right:** the main street (quay, market, temple) is the widest, the busiest and lit; the market is the busiest place at noon
   (110 pass its head); no home is over 140 m from it.

## The checklist

| `town.md` says | Before | |
|---|---|---|
| **Streets and flow** | | |
| An order seen at a glance | met | quay 8.4 m, main walk 6 to 4.4, rings 4 and 3.4, lanes 2.7 to 1.6, rafts 1.5 |
| The main street joins two places that need it | met | landing, market, temple |
| Main streets meet only at a named place, none under 60 degrees | part | the head of the market steps and the start of the Tide Walk have no name and nothing at them |
| Small ways come back: loops, no dead end without a reason | not met | the Lamp Ring's west end ends in the air; the Kettle Ring stops short of the quay twice |
| A stranger finds the market, then the temple | met | straight ahead from the gate |
| Something tall to steer by from most corners | met | from 91% of all the ways |
| No way washed by the sea, none ends at a cliff | met | Raft Lane, 0.55 m over high water, lies behind the quay |
| **Quarters** | | |
| Three to five, each known without a sign | met | landing, market, sisters' lane, ring houses, rafts; the temple alone |
| The well-off apart, the poor by the works, the works downwind | part | the poor are downwind; there are no works |
| A line between them that one feels | met | water and a step |
| **Markets and squares** | | |
| The widest, busiest, best-lit spots | part | the busiest; its middle is thin, its steps lit for 63% of their length |
| Somewhere to sit | not met | root stools under two awnings; no bench |
| The inn by one, its evening out of doors | part | it stands on the quay, with nothing outside it |
| **Open ground, children** | | |
| Some plots empty; gardens | part | open water, no garden |
| A children's green in every quarter | **not met** | none |
| Seats for whoever minds them | **not met** | none |
| **Water** | | |
| Fresh water within 100 m of every home | **not met** | rain jars under about half the eaves |
| A place to wash clothes | **not met** | none |
| The well where ways cross, a meeting place | **not met** | none |
| **Work** | | |
| The big works by the water, downwind | **not met** | the fish landing and two stores only |
| Fewer than a third work at home | met | 28% (and of those who go out, some have no named place) |
| The way of the goods is a real way | not met | not said |
| Fields and woods outside, with their paths | **not met** | no way out of the town by foot |
| **Light** | | |
| Lamps on the main street (15 m), elsewhere (25 m), at every crossing | met but one | main street 94%; Raft Lane is dark for 34 m |
| Its own kind of lamp; seen from the sea | met | wax in a shell under a nipa hat |
| **Edge** | | |
| Open, by the ruling | met | mangrove and shell banks |
| It still watches: a lookout over the landing, a beacon, a bell | part | the temple's lookout has the two stores between it and the landing; bells on mooring posts; no beacon |
| **Homes and people** | | |
| One or two a home, up to five in a village's household | not met | 12 of 37 homes have six or seven |
| A real door to every building | met | held by a test |

## How it is measured

`StiltTown` walks the boardwalks as one network (a point every half metre; two ways join where their boards meet at one level) and sends
everybody by the shortest way: at dawn to work and for the first water, at noon to the market, a shop and the green, at dusk home, to the
inn, the temple and the green, with 24 people off the boats and porters at dawn and dusk; wide ways are liked a little better than narrow. Half of each home are grown, a third are children. Who works where goes by
their trade. It is a sum, not a person's day: it shows which way is used, not how many stand on it at once.

```sh
dotnet run --project core/Islands -c Release -- stilt-town <folder>
python3 tools/measure/city/town_sheets.py <folder> "The stilt town" [<an earlier folder>]
```
