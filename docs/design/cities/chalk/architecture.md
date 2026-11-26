# The chalk city: its architecture

Describes: `chalk.buildings`, `house`, `roof`, `colour`, `silhouette` in `CityThemes.cs` (the plan's building types, by
name and plot size), `City/ChalkKit.cs` (the building kit recipes: what each looks like) and the `buildings chalk` tool's
table. The two lists are not yet one: see [open-questions.md](open-questions.md).

## How they build and why

Flint is everywhere in the fields and takes no quarrying, but it is a stone of lumps: it makes a strong wall only with
something square at the corners and something dry at the foot. So every chalk-city wall is flint between chalk-block
corners, on a sarsen plinth half a metre high. The downs are windy and wet from the west, so roofs are steep straw
thatch that sheds rain fast. Land along the one street is dear, so plots are narrow (9 m) and deep (26 m), and the
house turns its gable to the street to fit: two floors, a door, and a long yard behind for the pig, the garden and the
privy (the yard is proposed). The rich build the same house a floor taller and further up the hill.

## Roof, wall, footing and silhouette

- **Roof:** steep thatch (`chalk.roof`), its rise three quarters of the house's width and more as the house ages (the
  kit's `0.75 + 0.08 x age`), a chalk chimney standing through it.
- **Wall:** flint with chalk corners and bands (the wool hall has a chalk band every 1.6 m up), 0.6 m thick on the great
  building.
- **Footing:** a sarsen plinth (0.5 m); the market house stands on sarsen pads, the windmill on sarsen piers.
- **Silhouette:** "a dark-flecked white town on a green shoulder, its thatch a gold band, windmills on the skyline and
  the yard's sheer legs over the harbour".

## Its building types

The plan's types (`chalk.buildings` and `Finish`; size in metres, a plot's frontage by depth):

| Type | Role | For | Size | Floors | Open or a front |
|---|---|---|---|---|---|
| flint house | house | a household of up to five | 7 x 12 | 2 | a front |
| lean-to cottage | poor house | the poorest quarter | 5 x 7 | 1 | a front |
| wool hall | great | the great building, the market's covered half | 14 x 40 | 1 | open |
| shipyard slip | shipyard | the ship's slip and its shed | 12 x 36 | 1 | a front (noisy, on the water) |
| tithe barn | works | the grain store | 10 x 30 | 1 | a front |
| loom hall | works (weaver) | weaving | 10 x 28 | 1 | a front |
| windmill | works (miller, noisy) | grinding grain | 7 x 7 | 3 | a front |
| tannery | works (tanner, smoky) | hides | 10 x 14 | 1 | a front |
| tar shed | works (shipwright, smoky, noisy) | boiling tar | 8 x 12 | 1 | a front |
| bakery | shop: a loaf | bread | 8 x 12 | 2 | open |
| chandlery | shop: a sail | a ship's stores | 8 x 14 | 2 | open |
| smithy | shop: a hammer (noisy) | iron work | 9 x 12 | 1 | open |
| fishmonger | shop: a fish, "fish shop" | fish | 7 x 10 | 1 | open |
| inn | shop: a tankard | rooms and drink, by the quay | 12 x 18 | 2 | open |
| cider house | shop: an apple | cider and cheese | 8 x 12 | 1 | open |
| warehouse | store | between the quay and the market | 10 x 16 | 2 | a front |
| burial ground | sacred | 25 m clear of any house | 24 x 24 | | ground |
| fish landing | works (water) | landing the catch | 6 x 12 | 1 | a front |

Seed 1's Rik lays 139 buildings: 83 flint houses, 42 lean-to cottages, one each of the rest but 2 warehouses; 7 have
insides.

The kit's recipes (`ChalkKit.City`, the plot in metres):

| Recipe | Plot | Stands | What it is |
|---|---|---|---|
| house | 7 x 12 | 6.9 x 11.6, 9.1 high | two floors of flint on a sarsen plinth, chalk corners, steep straw thatch with its gable to the street |
| wool hall | 14 x 40 | 13.9 x 39.8, 15.6 high | a long flint hall with chalk bands and a louvre on its thatch, the market's covered half |
| market house | 12 x 8 | 11.9 x 7.9, 7.2 high | an open oak frame on sarsen pads under a hipped thatch, stalls beneath |
| loom hall | 8 x 20 | 7.9 x 19.8, 7.7 high | a long low flint house with tall windows on its north side for the weavers' even light |
| cider and cheese house | 7 x 12 | 6.9 x 10.5, 8.6 high | a house with its whole front open as a shop: a press, cheese on shelves, a counter |
| tithe barn | 10 x 30 | 9.9 x 29.8, 8.9 high | oak aisles under a thatch that comes down nearly to the ground |
| windmill | 8 x 8 | 5.6 x 6.0, 9.3 high | a post mill: an oak body on a trestle and sarsen piers, four cloth sails |
| shipyard shed | 12 x 36 | 11.6 x 35.4, 10.0 high | an open oak frame over the slip, a thatched roof and ash sheer legs |

## The core buildings

**The wool hall** (the great building). A long flint hall, 14 by 40 m, on the best ground in sight of the sea (Rik's at
48 m up, seeing the sea on 6 of 16 bearings), with a slatted oak louvre on its ridge to let the smoke and the smell of
wool out. A 3.2 m door in the middle of its end and tall windows down both sides. Inside: chalk inner walls, the wool
weighed and graded, bales stacked; it is the market's covered half, where fleeces are sold when it rains. The city's
mark (the white horse) hangs over its door, and nothing else: no words. A visitor comes here to see the wool sold, to
find who in the city gives the big jobs (proposed), and to look down the whole street to the harbour.

**The market** where the main street and the cross street meet, about 100 m up from the quay (seed 1; the code allows
30 to 500 m). Its well-head (a sarsen ring with an oak windlass), its wool stalls (trestles under wool awnings), troughs,
and the market house: an open oak frame on sarsen pads under a hipped thatch, stalls beneath. A visitor buys and sells
here (the Goals module's market prices), drinks at the well and reads the shop signs round it.

**The yard** (the shipyard slip and its shed). An open oak frame 12 by 36 m over the slip, thatched, with ash sheer legs
standing over the harbour: the tallest thing on the shore. It is noisy and on the water. Here the ship is ordered, and
over the game day she takes her keel, frames and planks rise under the legs (`onlyHere`). The tar sheds stand downwind of
it. A visitor orders a ship here, brings her goods (timber, resin, woven sails), and comes back to see her launched.

**The inn**, under a tankard, within 160 m of the quay: two floors, 12 by 18 m, open inside. Settles by the flint hearth,
trestle tables, box beds upstairs (proposed: a crew sleeps here to pass the night; sitting and sleeping to pass time is
the owner's L16 for the village, not yet built).

**The shops** face the market: the bakery (a loaf), the chandlery (a sail: a ship's stores), the smithy (a hammer), the
fish shop (a fish) and the cider house (an apple). Each is open: the cider and cheese house has its whole front open as a
shop, its press and its cheese shelves in view. Seed 1's: Fal's smithy, Kalinol's chandlery, Neme's cider house, Ker's
inn, Fak's fish shop, Tagol's bakery.
