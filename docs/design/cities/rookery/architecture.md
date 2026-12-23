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

Two lists name them: the plan's (`cliff.buildings`, what the `city` tool lays) and the kit's (`RookeryKit.City`, what is
drawn). Since C36 every type of the plan is raised from a kit recipe of its own name and size (`Kit(cliff, "rookery",
...)` in `CityThemes.cs`), none borrowed and none merged; the kit keeps three more of its own, the egg market (the
market), the nest gallery and the cliff stair (street things).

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
| cave slip | shipyard | 16 x 40 | front | the yard: the ship is ordered here |
| egg seller | shop | 6 x 4 | open | the egg shop; sign an egg |
| feather seller | shop | 6 x 4 | open | the feather shop; sign a feather |
| guano trader | shop | 6 x 4 | open | the guano shop; sign a sack |
| fishmonger | shop | 6 x 4 | open | the fish shop; sign a fish |
| inn | shop | 8 x 5, 2 floors | open | the inn; sign a cup |
| rock store | store | 10 x 16, 2 floors | front | the city's store (added by `Finish`) |
| sky burial ledge | sacred | 24 x 24 | open ground | the sacred ground, 25 m clear of any house |
| fish landing | works | 6 x 12 | front | where the catch comes ashore, on the water |

The kit's recipes (`buildings rookery`; the plot in metres, then what stands on it: its footprint and height):

| Recipe | Plot | Stands | What it is |
|---|---|---|---|
| gallery house | 6 x 4 | 5.6 x 3.4, 6.9 high | a two-floored front of guano-white blocks with basalt corners on the gallery, closing rooms cut back into the cliff, a basalt ledge at each floor, a nest ledge on its face, a tussock-thatched porch on some |
| nest-ledge hut | 4 x 3.5 | 3.8 x 3.3, 2.9 high | the poor's hut among the nests: a low dry-stone basalt hut under a tussock turf dome, its door to one side and a nest ledge built into its face |
| gannet hall | 18 x 12 | 17.0 x 11.3, 15.3 high | the great building, open: a hall cut deep into the cliff behind a tall white front stepped up twice on basalt ledges (C122) and a gallery on scrub posts, the traders' basalt seats down both walls, a hearth at the back |
| egg market | 16 x 8 | 15.0 x 7.6, 5.0 high | the market, open: a long gallery of decking on scrub posts along the cliff, egg stalls under tussock shades |
| cave slip | 16 x 40 | 16.0 x 39.7, 9.9 high | the yard: a sea cave at the cliff's foot walled white on the street with a door, a basalt-paved slip out of it down to the water, the ship on keel blocks between scrub shores, bought plank and tar beside her, windlasses to haul her up |
| guano store | 8 x 6 | 7.4 x 5.4, 4.9 high | a cave closed with a basalt wall and a wide door behind a drying floor, a heap of guano and its sacks out front |
| rope lift house | 4 x 4 | 4.0 x 3.9, 13.0 high | a tall frame of scrub poles over the drop under a tussock hood (C122) with a basket on its rope, the windlass under a basalt hood against the cliff behind |
| egg cellar | 6 x 4 | 6.0 x 3.7, 4.6 high | eggs kept cool in the rock: a low white front under a tussock turf mound, a cleit either side of its door |
| net loft | 6 x 4 | 5.6 x 3.6, 6.4 high | a white front with the cave behind and, on the rock above, an open loft of scrub poles under a tussock lean-to where the nets hang, a hoist beam over the door |
| egg seller | 6 x 4 | 5.6 x 3.7, 4.4 high | a shop, open: a court under a tussock shade on scrub poles before a white rock face with a dark door into its cave, the egg stall against the rock |
| feather seller | 6 x 4 | 5.6 x 3.4, 5.4 high | a shop, open: a low white front under a flat basalt roof, two scrub frames of feathers drying on the roof, a quilt on the shelf bed within |
| guano trader | 6 x 4 | 5.8 x 3.4, 3.3 high | a shop, open: a narrow low hut of dark basalt with a whitened parapet, beside it a scrub balance with two baskets and a pile of sacks in the open |
| fishmonger | 6 x 4 | 5.6 x 3.4, 5.5 high | a shop, open: a cave mouth between two white piers under a basalt lintel, the cliff sheer behind, gutting slabs and fish baskets either side of the way in |
| inn | 8 x 5 | 7.6 x 4.6, 7.3 high | a shop, open: a tall two-floored white front with a scrub balcony on brackets and a basalt stair up to it; a hearth, a seat, a table and a feather bed in the rock behind |
| rock store | 10 x 16 | 9.4 x 15.4, 8.1 high | the city's store: a deep cave behind a tall white front, a wide door below, a loading door above on a basalt ledge under a scrub hoist beam, a cleit by the door |
| sky burial ledge | 24 x 24 | 23.6 x 23.7, 3.3 high | the sacred ground: a basalt-paved ledge entered between two ledge rails (its marker), rows of laying slabs with a cairn at each head and perching posts, a rail along the drop |
| fish landing | 6 x 12 | 5.4 x 11.7, 2.4 high | a basalt-paved landing down into the water, a windlass at its head to haul the boats up, a gutting slab, fish baskets and a scrub rack of drying lines |
| nest gallery | 12 x 2.4 | 12.0 x 2.3, 4.0 high | a street thing: a walk of decking on scrub brackets along the cliff among the nests |
| cliff stair | 2.4 x 10 | 2.0 x 10.0, 4.8 high | a street thing: a stair of basalt steps up the cliff face between white cheeks |

No two of the kit's types are alike in shape past `KitLikeness.TypeBound` (0.8); the likeliest, the gallery house and the
inn (two-floored white fronts both), are 0.72 alike.

In seed 1's Fan the plan lays 162 gallery houses, 54 nest-ledge huts, the gannet hall, one each of the five shops and every
works, yard, store and sacred ground of the theme ([plan.md](plan.md)).

## The core buildings

**The great building: the gannet hall.** Near the top of the face (81 m up in Fan), seeing the sea
on 11 of 16 bearings, it is the deepest room in the city, cut 24 m into the rock behind a tall white front and a gallery
of its own. The guano traders meet there (the kit's words). Its sign is the gannet alone, no words. Proposed: inside, a
long basalt floor, oil bowls in niches down both walls, the traders' benches facing the open front so the sea and the
birds are always in view; a visitor sits at a basalt seat and watches the dusk flight come in through the doorway.

**The market: the egg market.** At the cliff's foot, 49 m from the quay in Fan: a long deck on scrub posts along the face,
egg stalls under tussock shades. Proposed: it is the only place in the city a cart could turn, and it is busiest at dawn
when the egg-takers come down. A visitor walks its length, buys eggs from a basket packed in tussock, and looks up at the
whole city stacked above.

**The yard: the cave slip.** A sea cave at the cliff's foot, on the water (it is laid within 8 m of the sea), where the
ship is ordered and mended. On the street its mouth is walled with guano-white blocks and basalt corners, a door and two
high windows in it; behind, the cave runs back half the plot or more under 2.4 m of rock, its roof 7.5 m up, and opens
on the sea. A slip paved in basalt runs from the door out of the cave and down to the water, two ways of bought plank
along it. The ship lies on it as she is built or mended: on basalt keel blocks every 2.4 m, scrub shores leaning in to her
bilge from both sides, her bow under the rock and her stern at the water; her room is 7.2 m across, 6.3 m high from the
blocks' tops and 28.4 m long, kept clear of everything (`KitRecipe.ShipOn`, held by
`EveryYardHoldsTheShipByHerLengthAndBeamWithNothingInHerRoom`). In the cave, a windlass either side of the slip's head
hauls her up it by two ropes, and oil bowls light the rock; out in the open part, between low basalt walls, stand the
stores the city buys in, since its scrub makes no plank: a stack of plank on scrub battens, tar barrels and a bundle of
scrub poles for the shores. Proposed: the lift-keepers' windlasses and the slip's are worked by the same people, the city's
most trusted trade. The lifts themselves (25 in Fan, one at each gallery's sea end, `plan.furniture` "rope lift") are kept
by the rope lift house; the plan lays more of them where many streets see no landmark (C122).

**The inn.** 8 x 5, two floors, on a low gallery within reach of the quay (the inn lies within 160 m of the quay by the
zoning rule), its sign a cup. Proposed: its back room is deep in the rock and dead quiet, the only room in the city where
the birds cannot be heard; crews sleep there in feather beds.

**The shops.** Each its own shape: the egg seller a shaded court before a rock face, the feather seller a low front with its
feathers drying in frames on the roof (down sorted and quilts sewn within), the guano trader a narrow dark basalt hut with
its balance and sacks in the open beside it, the fishmonger a cave mouth between white piers with gutting slabs out
front; each hangs its sign by the way in. A visitor walks in off the ledge, and two hands take a basket, a quilt or a
sack from the counter.

## Open plots and the play green (C50; proposed, not yet ruled)

Where a city has room for more houses than it needs, up to about one house plot in eight along a street is left unbuilt
(more toward the edge, fewest on the main street, never a whole street front), and each residential quarter of about
sixty homes has one play green of three or four house plots (`CityOpen`, `docs/design/studies/C50/`): its open plots are
cleit yards where the birds dry, turf patches, egg-sorting grounds and rope coiling grounds; its play green is bare (the
guide names no play things: proposed, a railed ledge with a practice rope to climb, well back from the drop).
