# The bone city: its architecture

Describes: the theme's `house`, `roof`, `silhouette` and `buildings` in `CityThemes.cs` (the plan's building types by
name and plot size), `City/BoneKit.cs` (the kit's recipes: their parts, sizes and insides) and the `buildings bone`
tool's sheet. Every type of the plan is raised from a kit recipe of its own name (C36).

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

The plan's types (`CityThemes.cs`) and the kit's recipes (`BoneKit.cs`) are one list: each type is raised from the
recipe of its own name, sized to the type's plot (width along the street by depth back from it, in metres), and no two
are a sign swap of one shape (`CityBuildingsTests.NoTwoBuildingTypesOfACityAreAlikeInShape`: the likeliest two, the
baleen screen-house and the baleen maker, are 0.70 alike, the bound 0.80). An open one has an inside to walk into, the
rest are fronts. The footprint and height are the kit's at the plan's plot, on seed 1.

| Recipe | Plot | Stands | What it is |
|---|---|---|---|
| rib house | 5 x 9, house | front; 4.4 x 6.8, 3.3 m high | two or three rib arches on vertebra feet, kelp laid over them to the ground, baleen ends, sometimes a back room under two low ribs |
| kelp hut | 4 x 6, poor house | front; 3.2 x 5.2, 2.7 m high | a round hut: six short ribs leaning together on a ring of vertebrae, kelp heaped over them to a point, a low porch of two little rib arches under a kelp mat before its door |
| rib hall | 20 x 60, the great building | open; 19 x 59, 19.1 m high | paired ribs 17 m high every 5 m, open sided, a spine of vertebrae along the top, a baleen screen at the far end, benches, the hearth and lamps inside |
| rib bay market | 16 x 12, the market | open; 15 x 11, 3.3 m high | the widest bay between two rib lanes: two rows of low rib arches with kelp awnings over the stalls, a bone bollard |
| spine slip | 16 x 40, the yard | front; 15.3 x 38.5, 11.7 m high | where the ship is built: a way of vertebrae from the street to the water, keel blocks and rib shores under her, tall rib frames over her, rib sheer legs at its head, the materials stacked beside her (below) |
| try-works | 10 x 12, works by the water | open; 9 x 11, 5.6 m high | two try-pot hearths under three rib arches roofed in kelp, a vertebra chimney 5.5 m tall smoking black, a stool between the pots, a baleen chest and a harpoon rack |
| baleen screen-house | 8 x 12, works | open; 7.4 x 11.4, 4.7 m high | walls of standing baleen plates on a vertebra plinth, the light in strips, low rib arches under a curved kelp roof; inside, the splitting table and plates stood in racks to be made into screens |
| oil store | 8 x 10, works | front; 7.4 x 9.4, 3 m high | a half-sunk vault of vertebra walls 1.2 m high roofed with a jaw bone and kelp |
| kelp drying racks | 4 x 20, works by the water | front; 3.2 x 19.4, 2.3 m high | long trestles of rib arches every 2.8 m with a rib ridge, hung with kelp |
| bone carver | 5 x 9, shop (a carved rib) | open; 4.4 x 8.6, 3.9 m high | a yard under a flat kelp awning on four rib posts, a vertebra kerb either side of its way in, the carver's shoulder-blade bench and stool in the open; behind it a low humped workroom of three ribs under kelp to the ground, a baleen back, ribs leaning ready, a chest |
| oil seller | 5 x 9, shop (a lamp) | open; 4.5 x 8.7, 3.1 m high | a cool narrow vault of coursed vertebrae 2.6 m high under a flat roof of shoulder blades with a vertebra parapet; at its side a kelp lean-to on two rib posts over a row of vertebra oil pots; inside a counter, a stool, pots, a chest and a lamp |
| baleen maker | 5 x 9, shop (a comb) | open; 4.4 x 8.6, 6.1 m high | the tallest shop: coursed vertebra walls 2.6 m high with slit windows down its sides, three rib arches across it under a steep kelp roof whose ridge runs along the street, baleen gables at its ends; a table, a stool, plates in a rack, a chest and a lamp inside |
| fishmonger | 5 x 9, shop (a fish) | open; 4.8 x 8.8, 2.6 m high | no walls: a flat kelp awning on six rib posts over a shingle floor, a bone counter on vertebrae across most of its front, a frame of ribs behind to dry the catch on, brine pots and a baleen screen at the back |
| inn | 10 x 14, shop (a tankard) | open; 9.7 x 13.8, 6.9 m high | a long low house of four arches over baleen walls on a vertebra plinth, a curved kelp roof with a vertebra smoke stack over the try-pot hearth in the middle, two jawbone benches by it, a table, two rye beds in rib cradles at the back, a rib porch under a kelp mat at its door |
| bone store | 10 x 16, store, two floors | front; 9.8 x 15.6, 8.5 m high | two floors of coursed vertebra walls 5.2 m high, a rib beam at the loft, a wide door with a loading door above it, slits for air, four rib arches under a kelp roof with baleen gables, a rib hoist out over the street with its rope |
| bone garden | 24 x 24, sacred | front; 23.8 x 23.8, 3.3 m high | the keepers' ground behind the jaw gate (below) |
| fish landing | 6 x 12, works, may wade | front; 3.2 x 11.4, 3.3 m high | a deck of rib slats 0.9 m up on paired vertebra piers walked out over the beach, vertebra steps up to it from the street, a gutting table, four bone bollards, a drying frame of a rib arch at its end and a brine pot |
| vertebra stair | 3 x 10, street | 2.4 x 9.9, 5.4 m high | steps of single vertebrae up the skull hill |

On seed 13 (`city 13 bone`): rib house 222, kelp hut 73, rib hall 1, spine slip 1, try-works 1, baleen screen-house 1,
oil store 1, kelp drying racks 1, bone store 2, bone garden 1, fish landing 1, and one each of the five shops.

## The core buildings

**The rib hall** (the great building; the mark only on it, no words). On the best ground in sight of the sea, at the
skull end: on seed 13 at 21 m up, the island's top, with open sea on 14 of 16 bearings. Pairs of ribs every 5 m
rise 17 m from vertebra footings a metre high, a row of vertebrae rides the ridge like a backbone, a baleen screen
closes the far end, and the front is open nearly its whole width (the kit's door is the hall's width less 4 m, 8 m
high). Inside on a floor of raked shingle: two rows of jawbone benches down its length, a try-pot hearth at the far
end, oil lamps along both sides every 5 m. This is where the city sits at night to listen. A visitor walks in out of
the wind, sits on a bench (it seats two astride), and waits for dark.

**The market** (the rib bay market). The widest bay between two rib lanes, roofed only by two rows of low rib arches
with kelp awnings laid over them, the stalls in two facing rows beneath, a bone bollard at one end. A shingle floor.
What a visitor does: walks the two rows, sells and buys at the kelp stalls.

**The yard** (the spine slip, where the ship is ordered). The city has no tree, so its ship is built the way it builds
everything: on bone, with the planks bought. From the street a way of flat vertebrae runs the slip's whole length
down to the water; on it, under her keel, a row of vertebra keel blocks 0.7 m high, and either side of her rib shores
standing outside her beam on vertebra pads, every 4 m. Over her, every 5 m from the street end, a frame of two great
ribs on vertebra feet 0.8 m high meets 11.7 m up, a rib ridge along their crowns: the yard is seen from the sea as a
row of white arches. At the slip's head, before her bow, two long ribs lean together as sheer legs 9 m high, lashed
at the top, a rope hanging. Beside her: on one side two layers of ribs laid on vertebra chocks (her frames to be),
on the other a stack of bought planks between rib sticks on vertebra pads, and at the street end two standing rows of
baleen plates and a heap of vertebrae. Her room on the theme's plot (16 x 40) is 7.1 m across her beam, 6.15 m from
her keel's foot to her rail and 28.1 m along her length (from 11.1 m to 39.2 m back from the street), centred across
the plot; nothing of the yard stands in it, and on a larger plot it grows with the plot 
(`EveryYardHoldsTheShipByHerLengthAndBeamWithNothingInHerRoom`).

**The inn**, within 160 m of the quay (the plan's rule), 10 x 14, its sign a tankard: a long low house of four arches
over baleen walls on a vertebra plinth, the try-pot hearth in the middle under a vertebra smoke stack, jawbone benches
either side of it, a table and stool, two rye beds in rib cradles at the back, a rib porch at the door.

**The shops**, each 5 x 9 and open, each with its sign and its owner's name ("Zehovak's bone shop", a carved rib), and
each its own shape from what is done in it: the bone carver works in the open under an awning before a low humped
workroom; the oil seller keeps the oil cool in a vault of thick vertebrae with a flat roof, the pots at its side; the
baleen maker's house stands tallest, its steep roof's ridge along the street; the fishmonger has no walls, only a flat
awning over a counter and a frame where the catch dries.

**The bone garden** (the sacred ground, 25 m clear of any house). Proposed for the owner, following from a people who
keep the dead: the keepers' ground. Its gate is the jaw gate at the street side, its way in; a low ring of vertebrae
edges the square; a raked shingle path runs from the gate to a whale's skull at its heart, two ribs stood beside it;
either side of the path, rows of graves, each a little pair of ribs stood as an arch over a cairn of shingle.

## Open plots and the play green (C50; proposed, not yet ruled)

Proposed for the owner, following from the owner's answer ("we shouldn't try to fill every single plot of land ...
open space like a park or something for the kids to play in, the bone people's kids"):

- **Open plots.** About one house plot in eight along a street is left unbuilt by the seed, more toward the city's edge,
  fewer on the major roads and fewest on the spine and the main street, never a whole street front (`CityOpen`). Each is used: a
  **yard** behind a rib house, a **kelp drying ground** by the water, a **boat hauled up** on the shore side, a **bone
  midden** downwind where the old bones are heaped for the hagfish and the crows, a **garden patch** of beach rye. A
  place where the rib house would stand side-on only because no deeper form fits stays open too, so side-on is about
  a quarter of the rib houses, not a third (25% on the four cities, 29% before).
- **The play green.** In each residential quarter (about sixty homes round the market) the children have one play green
  the size of three or four house plots, of beaten bone sand, its play things of the city's own bone and nothing
  bought (`BonePlay`):
  - **the sand ring**, a round of bone sand 3.2 m across edged by twelve vertebrae, for wrestling, racing round and
    digging;
  - **the rib swing**, one rib arch 2.6 m high on vertebra feet, a flat vertebra hung on two cords from its crown for the
    seat;
  - **the vertebra stepping stones**, seven vertebrae set in the sand in a bow, rising to the middle, crossed without
    touching the sand;
  - **the jaw-bone climbing arch**, two low jaw arches side by side, 1.5 m high, with five rib rungs across them, climbed
    hand over hand and sat astride at the top.
- On seed 13 Mawas has 6 play greens (22 to 35 m along their street, 7 to 12 m deep), every one holding all four, and
  92 open plots: 37 garden patches, 32 yards and 23 bone middens (47 of them where only side-on would have fitted).

## The rib wall and its gates (C52; proposed, not yet ruled)

Proposed for the owner, following from the owner's ask ("walls that can go around the land part of the city ... we
don't want walls at the waterfront") and from how the bone people build: the plan is the animal, so the city is
walled the way the whale is, by its ribs.

- **The rib wall** round the city's landward side only, from shore to shore (`CityPlan.wall`; the recipe
  `City/BoneWall.cs`): three courses of vertebrae 1.2 m high and 1 m thick; a rib stood in them every 2 m, rising to
  3.2 m and bowed outward 0.45 m like a ribcage round the city; baleen plates stood between the ribs to 2.4 m, so the
  cold wind that keeps the houses low breaks on it and the light comes through in strips. Nothing is dug in.
- **The great jaw gate** where a road leaves: whale jaws stood tip to tip as arches 5.6 m high over the road, a bay to
  every 6 m of road (one over a lane, two over an 8 or 12 m road, a vertebra pier 1 m wide between them), between two
  vertebra piers 1.6 m wide and 3.6 m high, each capped with a vertebra. A hand touches the jaw for the whalers' luck
  going out, as at the old jaw gate, which leaves the market's way in for the city's gates (the censer stays at the
  market). The jaws are drawn in the kit's rib look: the kit has no jaw look of its own.
- Nothing stands within 4 m of the wall inside or out; the play greens and open plots stay inside.
