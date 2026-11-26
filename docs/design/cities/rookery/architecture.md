# The cliff city of the birds: its architecture

Describes: the `cliff` theme's `buildings`, `house`, `roof`, `colour`, `silhouette`, `terrace` and `cutInto` in
`CityThemes.cs`, its kit in `City/RookeryKit.cs`, and the `city 1 5` and `buildings rookery` tools' output. What people
do inside is proposed for the owner.

## How they build and why

The face is steep and the flat ground is taken by the birds, so the people build into the rock rather than on it. A
level ledge is cut along the face; a room is cut 8 m back into the rock behind it (`cutInto` 8 m for every building but
the great one, 24 m, and the sky burial ledge, none); the cut blocks stack into a white front that closes the cave. The
rock keeps the rooms out of the wind, cool by day and warm at night, and out of the birds' way. Scrub is the only wood
and it is short, so what sticks out from the face (galleries, lifts, rails) stands on many small brackets, never a beam.

## Roof, wall, footing and silhouette

- **Roof:** the rock itself, a turf lip over the door (`cliff.roof`). A flat basalt ledge juts over each door to shed the
  drip; a house may have a tussock-thatched porch on two scrub posts.
- **Wall:** a front of guano-white blocks with basalt corners (`cliff.house`: "a front of stone on a ledge with its rooms
  cut back into the rock").
- **Meeting the ground:** the front stands on the gallery's ledge; the floor is burrow earth; behind the front, the cave.
- **Silhouette:** "a white cliff stepped with dark doorways in rows among a million birds, rope lifts hanging down to the
  water". The colour: "white-streaked rock and dark doorways".

## Its building types

Two lists name them. The plan's (`cliff.buildings`, what the `city` tool lays) and the kit's (`RookeryKit.City`, what is
drawn) do not yet agree in name or size (see [open-questions.md](open-questions.md)).

The plan's types (width x depth in metres, floors):

| Type | Role | Size | Open or a front | What it is for |
|---|---|---|---|---|
| gallery house | house | 6 x 4, 2 floors | front | a family's rooms in the rock behind a front on the gallery |
| nest-ledge hut | poor house | 4 x 3.5 | front | the poor's hut among the nests, low and downwind |
| gannet hall | great | 18 x 12, 2 floors | open | the great building, cut 24 m in; where the guano traders meet |
| guano store | works | 8 x 6 | front | the guano in sacks; smoky (it reeks), downwind |
| rope lift house | works | 4 x 4 | front | the lift's frame and windlass at a gallery's end |
| egg cellar | works | 6 x 4 | front | eggs kept cool in the rock |
| net loft | works, 2 floors | 6 x 4 | front | the nets for the fowlers and fishers; noisy |
| egg seller | shop | 6 x 4 | open | the egg shop; sign an egg |
| feather seller | shop | 6 x 4 | open | the feather shop; sign a feather |
| guano trader | shop | 6 x 4 | open | the guano shop; sign a sack |
| fishmonger | shop | 6 x 4 | open | the fish shop; sign a fish |
| inn | shop | 8 x 5, 2 floors | open | the inn; sign a cup |
| rock store | store | 10 x 16, 2 floors | front | the city's store (added by `Finish`) |
| sky burial ledge | sacred | 24 x 24 | open ground | the sacred ground, 25 m clear of any house |
| fish landing | works | 6 x 12 | front | where the catch comes ashore, on the water |

The kit's types (`buildings rookery`; plot, then the drawn footprint and height):

| Type | Role | Plot | Footprint | What it is |
|---|---|---|---|---|
| cliff house | house | 6 x 8 | 5.6 x 7.4, 4.3 high | a front of guano-white blocks with basalt corners closing a cave, a basalt ledge over the door, a tussock-thatched porch |
| eyrie hall | great, open | 20 x 16 | 19.0 x 15.3, 8.5 high | a hall cut deep into the cliff behind a tall white front and a gallery, where the guano traders meet |
| egg market | market, open | 16 x 8 | 15.0 x 7.6, 5.0 high | a long gallery of decking on scrub posts along the cliff, egg stalls under tussock shades |
| feather house | shop, open | 6 x 9 | 5.6 x 8.2, 4.5 high | where down is sorted and quilts sewn: a white front, the cave behind, feathers in baskets |
| guano store | work | 8 x 8 | 7.4 x 7.4, 4.9 high | a cave closed with a basalt wall and a wide door, sacks within |
| nest gallery | street | 12 x 2.4 | 12.0 x 2.3, 4.0 high | a walk of decking on scrub brackets along the cliff among the nests |
| cliff stair | street | 2.4 x 10 | 2.0 x 10.0, 4.8 high | a stair of basalt steps up the cliff face between white cheeks |
| rope lift | street | 4 x 4 | 3.3 x 3.4, 7.0 high | a tall frame of scrub poles over the drop with a windlass and a basket on its rope |

In seed 1's Fan the plan lays 162 gallery houses, 54 nest-ledge huts, the gannet hall, one each of the five shops: 222
buildings in all, 6 open inside. No shipyard.

## The core buildings

**The great building: the gannet hall** (the kit's eyrie hall). Near the top of the face (81 m up in Fan), seeing the sea
on 11 of 16 bearings, it is the deepest room in the city, cut 24 m into the rock behind a tall white front and a gallery
of its own. The guano traders meet there (the kit's words). Its sign is the gannet alone, no words. Proposed: inside, a
long basalt floor, oil bowls in niches down both walls, the traders' benches facing the open front so the sea and the
birds are always in view; a visitor sits at a basalt seat and watches the dusk flight come in through the doorway.

**The market: the egg market.** At the cliff's foot, 49 m from the quay in Fan: a long deck on scrub posts along the face,
egg stalls under tussock shades. Proposed: it is the only place in the city a cart could turn, and it is busiest at dawn
when the egg-takers come down. A visitor walks its length, buys eggs from a basket packed in tussock, and looks up at the
whole city stacked above.

**The yard's stand-in: the rope lifts.** There is no shipyard (`shipyard = false`): a ship cannot be ordered here. What
the city works instead is its lifts: 25 in Fan, one at each gallery's sea end (`plan.furniture`, "rope lift"), each a
frame of scrub poles over the drop with a windlass and a basket. The rope lift house is the works that keeps them.
Proposed: the lift-keepers are the city's most trusted trade.

**The inn.** 8 x 5, two floors, on a low gallery within reach of the quay (the inn lies within 160 m of the quay by the
zoning rule), its sign a cup. Proposed: its back room is deep in the rock and dead quiet, the only room in the city where
the birds cannot be heard; crews sleep there in feather beds.

**The shops.** The egg seller, the feather seller (the kit's feather house: down sorted and quilts sewn, feathers in
baskets, the cave behind), the guano trader and the fishmonger, each a white front open to the gallery with its sign
hung over it. A visitor walks in off the ledge, and two hands take a basket, a quilt or a sack from the counter.
