# The bone city: its architecture

Describes: the theme's `house`, `roof`, `silhouette` and `buildings` in `CityThemes.cs` (the plan's building types by
name and plot size), `City/BoneKit.cs` (the kit's recipes: their parts, sizes and insides) and the `buildings bone`
tool's sheet. Where the two codes differ, both are given and the difference is an open question.

## How they build and why

The island is a heap of whale bones with kelp wrack on its low ground and a skull of a hill at its high end. There
is no tree on it. So the bone city builds with what the island is made of, and builds the way the bones lie: a rib
already has the curve of a roof, so it is stood on end in pairs; a vertebra already sits flat, so it is a footing; a
baleen plate is already a screen. Nothing is cut deep or raised high because nothing on the island is long or
straight but the ribs themselves. The houses are low and humped, close to the ground and out of the cold wind (the
whalefall's warmth is 0.4), and the kelp laid over them to the ground keeps it out.

## Roof, wall, footing and silhouette

- **The roof is the wall**: "arched to the ground" (`bone.roof`). Dried kelp is laid in courses over two or three rib
  arches all the way down to the earth, so a house has no walls standing apart from its roof.
- **The ends** are baleen screens: dark plates stood edge to edge either side of a narrow door (0.9 m wide, 1.9 m
  high in the kit's rib house), light coming through in strips.
- **The footing**: each arch stands on a vertebra at either side, 0.4 m high; nothing is dug in.
- **The house** (`bone.house`): "a low house of two arches with its roof laid to the ground and screens at the ends";
  in the kit two arches, or three for a taller one (3.6 m against 3 m), and sometimes a small back room under two
  low ribs.
- **The silhouette** (`bone.silhouette`): white arches against the sky, a cloud of gulls, black smoke from the
  try-works, the rib hall lit at night like a lantern.

## Its building types

The plan's types (`CityThemes.cs`; plot in metres, width along the street by depth back from it; an open one has an
inside to walk into, the rest are fronts) and the kit's matching recipe (`BoneKit.cs`):

| Type (plan) | Role | Plot (plan) | Open | Kit recipe and its plot | What it is (the kit's line) |
|---|---|---|---|---|---|
| rib house | house | 5 x 9 | front | rib house, 5 x 9 (4.4 x 6.8 m, 3.3 m high) | rib arches on vertebra feet, kelp thatch laid over them to the ground, baleen ends |
| kelp hut | poor house | 4 x 6 | front | none of its own | (the poor house: no kit recipe yet) |
| rib hall | great building | 20 x 60 | open | rib hall, 20 x 56 (19 x 55 m, 19.1 m high) | paired ribs 18 m high, open sided, a spine of vertebrae along the top, lit from inside at night |
| (the market) | market | | open | rib bay market, 16 x 12 | the widest bay between two rib lanes: ribs across it, kelp awnings over the stalls |
| spine slip | shipyard | 10 x 28 | front | none of its own | the yard's slip (seed 13 lays none) |
| try-works | works, smoky, by the water | 10 x 12 | front | try-works (a shop, open), 10 x 8 | fire pits under a bone frame, the try-pots smoking black |
| baleen screen-house | works | 8 x 12 | front | baleen house (a shop, open), 6 x 10 | walls of standing baleen plates on a vertebra plinth, the light in strips; the bone-carvers' shop |
| oil store | works | 8 x 10 | front | oil store, 6 x 8 | a half-sunk vault of vertebra walls roofed with a jaw bone |
| kelp drying racks | works, by the water | 4 x 20 | front | kelp racks, 4 x 12 | long bone trestles hung with kelp, everywhere |
| bone carver | shop ("bone shop", sign: a carved rib) | 5 x 9 | open | the baleen house | |
| oil seller | shop ("oil shop", sign: a lamp) | 5 x 9 | open | | |
| baleen maker | shop ("baleen shop", sign: a comb) | 5 x 9 | open | | |
| fishmonger | shop ("fish shop", sign: a fish) | 5 x 9 | open | | |
| inn | shop ("inn", sign: a tankard) | 10 x 14 | open | | |
| bone store | store | 10 x 16, two floors | front | | the city's store |
| bone garden | sacred | 24 x 24 | | | the sacred ground |
| fish landing | works, by the water | 6 x 12 | front | | every city's |
| | street | | | vertebra stair, 3 x 10 | steps of single vertebrae up the skull hill |

On seed 13 (`city 13 bone`): rib house 168, kelp hut 73, rib hall 1, baleen maker 1, baleen screen-house 1, bone
carver 1, fishmonger 1, inn 1, oil seller 1, oil store 1; 249 buildings in all, 6 open inside.

## The core buildings

**The rib hall** (the great building; the mark only on it, no words). On the best ground in sight of the sea, at the
skull end: on seed 13 at 21 m up, the island's top, with open sea on 14 of 16 bearings. Pairs of ribs every 5 m
rise 17 m from vertebra footings a metre high, a row of vertebrae rides the ridge like a backbone, a baleen screen
closes the far end, and the front is open nearly its whole width (the kit's door is the hall's width less 4 m, 8 m
high). Inside on a floor of raked shingle: two rows of jawbone benches down its length, a try-pot hearth at the far
end, oil lamps along both sides every 5 m. This is where the city sits at night to listen. A visitor walks in out of
the wind, sits on a bench (it seats three), and waits for dark.

**The market** (the rib bay market). The widest bay between two rib lanes, roofed only by two rows of low rib arches
with kelp awnings laid over them, the stalls in two facing rows beneath, a bone bollard at one end. A shingle floor.
On seed 13 it lies far from the quay (448 m), on the spine where its major roads meet. What a visitor does: walks
the two rows, sells and buys at the kelp stalls.

**The yard** (the spine slip). The theme has a slip, 10 x 28, by the water; seed 13's plan lays none, and the city
has no wood to build a ship from (see the open questions). Its stand-in is the **try-works**: by the water and
downwind at the tail on the wrack, two try-pot hearths under a frame of rib arches, a vertebra chimney 5.5 m tall
smoking black, a stool between the pots and a baleen chest. It hangs a little vertebra pot as its sign.

**The inn**, within 160 m of the quay (the plan's rule), 10 x 14, its sign a tankard. Its inside is not drawn by the
kit yet; proposed: a long low house of four arches with a try-pot hearth in the middle, rye mats, jawbone benches.

**The shops**: the bone carver, the oil seller, the baleen maker and the fishmonger, each 5 x 9 and open, each with
its sign and its owner's name ("Zehovak's bone shop", a carved rib). The kit's baleen house is their shop: vertebra
walls 0.4 m high, baleen plates standing on them 2.4 m, three low arches and a kelp roof, a floor of bone sand, a
shoulder-blade table with a stool before it, a baleen chest and an oil lamp in the corner; its sign a carved bone
whale.
