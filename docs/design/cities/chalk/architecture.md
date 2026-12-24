# The chalk city: its architecture

Describes: `chalk.buildings`, `house`, `roof`, `colour`, `silhouette` in `CityThemes.cs` (the plan's building types, by
name and plot size), `City/ChalkKit.cs` (the building kit recipes: what each looks like) and the `buildings chalk` tool's
table. Every type of the plan is raised from a recipe of its own name (C36).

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
| shipyard slip | shipyard | the yard that holds the ship | 16 x 40 | 1 | a front (noisy, on the water) |
| tithe barn | works | the grain store | 10 x 30 | 1 | a front |
| loom hall | works (weaver) | weaving | 10 x 28 | 1 | a front |
| windmill | works (miller, noisy) | grinding grain | 12 x 12 | 3 | a front |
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
| flint house | 7 x 12 | 6.9 x 11.6, 9.1 high | two floors of flint on a sarsen plinth, chalk corners, steep straw thatch with its gable to the street |
| lean-to cottage | 5 x 7 | 5.0 x 6.8, 4.7 high | one low room of flint with its thatch's eaves to the street and no chimney, a hurdle lean-to at its back for the fuel and the pig |
| wool hall | 14 x 40 | 13.9 x 39.8, 18.2 to 21.4 high by its thatch's age | a long flint hall with chalk bands all round and a louvre on its thatch, the white horse over its door, the market's covered half |
| market house | 12 x 8 | 11.9 x 7.9, 7.2 high | an open oak frame on sarsen pads under a hipped thatch, stalls beneath (the market's; no type of the plan) |
| shipyard slip | 16 x 40 | 15.6 x 39.7, 15.1 high | the yard that holds the ship: a chalk slip with oak ground ways, keel blocks and bilge shores, an open thatched oak frame over her, baulks and plank by the street, ash sheer legs over the harbour |
| tithe barn | 10 x 30 | 9.9 x 29.8, 8.9 high | oak aisles under a thatch that comes down nearly to the ground; the grain store |
| loom hall | 10 x 28 | 9.8 x 27.9, 6.0 high | a long low flint hall roofed as a row of thatched cross gables, tall windows down its north side |
| windmill | 12 x 12 | 9.9 to 11.2 x 8.9, 13.4 to 14.0 high by its sails' turn | a post mill: an oak body on a trestle and sarsen piers, four cloth sails (two furled on some) on the side away from its ladder; two in a town, on the summit and across the town from it (C129) |
| tannery | 10 x 14 | 9.6 x 13.6, 4.8 high | a yard in a low flint wall: chalk-lined tan pits either side of the path, an open thatched shed at the back where hides and fleeces hang from ash rails |
| tar shed | 8 x 12 | 7.7 x 11.3, 6.7 high | a round flint kiln capped in chalk in the yard, tarred barrels, oak billets, and a flint shed open at the front, roofed in oak boards, its copper under a tall chalk stack |
| bakery | 8 x 12 | 7.8 x 11.7, 8.4 high | a flint house of a floor and a half with its eaves to the street, a low bakehouse wing behind ending in the domed chalk oven under its stack, ash faggots beside it |
| chandlery | 8 x 14 | 7.9 x 13.8, 10.9 high | a tall flint store of three floors behind a forecourt of rope coils, tarred barrels and oars, loft doors over the door and an oak hoist beam out of its gable |
| smithy | 9 x 12 | 9.0 x 12.0, 8.0 high | open to the street on oak posts, its back half walled in flint, a chalk forge and hood under a tall stack, the anvil on an oak stump |
| fishmonger | 7 x 10 | 6.8 x 9.7, 5.3 high | one low flint room set back behind a stall under a thatched pentice, the fish laid on a cold chalk slab on sarsen legs |
| inn | 12 x 18 | 11.8 x 17.9, 10.4 high | a two-floored flint range along the street with its eaves to it, a one-floored wing back along the yard with the beds, the well in the yard |
| cider house | 8 x 12 | 7.9 x 11.0, 9.3 high | a house with its whole front open as a shop (a press, cheese on shelves, a counter), the casks on oak racks in the yard behind |
| warehouse | 10 x 16 | 9.9 x 15.8, 10.3 high | an oak-boarded store of two floors raised on sarsen staddle stones, sarsen steps to its double door, a loft door over it |
| burial ground | 24 x 24 | 23.2 x 23.3, 4.2 high | a square in a low flint wall entered under a lych-gate (the market house's frame, small), graves in rows with chalk headstones, a chalk cross on sarsen steps, the old ones' barrow at the back (proposed) |
| fish landing | 6 x 12 | 5.3 x 11.8, 2.2 high | an oak stage on posts from the street over the beach to the water, its gutting table and straw baskets, a capstan and a net rack on the shingle beside it |

No two of them are alike in shape past 0.71 (`KitLikeness`; the likeliest, the bakery and the inn).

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

**The yard** (the shipyard slip, 16 by 40 m, from the street down to the water). The slip is a chalk hard with two oak
ground ways running its length into the water; on them stand oak keel blocks 0.9 m high, and the ship lies on them along
the slip, her bow to the street and her stern a couple of metres short of the water, with oak bilge shores standing
outside her beam on both sides. Over her stands an open oak frame on sarsen pads, its tie beams clear above her rail,
thatched; by the street door, either side of the way in, oak baulks stacked on sarsen bearers and a stack of plank sticked
with ash. At the water's end, beyond the frame, the ash sheer legs, 15 m high, lashed at the head with their tackle and
guy: the tallest thing on the shore. Her room is kept clear: 7.4 m across, 6.3 m up from her keel's foot and 28.4 m long
(the ship needs 7 x 6.1 x 28: `ShipBerth.Needs`), at the plot and at 1.15 and 1.4 times it. It is noisy and on the
water. Here the ship is ordered, and over the game day she takes her keel, frames and planks rise under the legs
(`onlyHere`). The tar sheds stand downwind of it. A visitor orders a ship here, brings her goods (timber, resin, woven
sails), and comes back to see her launched.

**The inn**, under a tankard, within 160 m of the quay: two floors, 12 by 18 m, open inside. Settles by the flint hearth,
trestle tables, box beds upstairs (proposed: a crew sleeps here to pass the night; sitting and sleeping to pass time is
the owner's L16 for the village, not yet built).

**The shops** face the market: the bakery (a loaf), the chandlery (a sail: a ship's stores), the smithy (a hammer), the
fish shop (a fish) and the cider house (an apple). Each is open and each its own shape: the bakery's oven wing, the chandlery's forecourt and hoist, the smithy open on
its posts, the fish stall under its pentice, and the cider house with its whole front open as a shop, its press and its
cheese shelves in view. Seed 1's: Fal's smithy, Kalinol's chandlery, Neme's cider house, Ker's
inn, Fak's fish shop, Tagol's bakery.

## Open plots and the play green (C50; proposed, not yet ruled)

Where a city has room for more houses than it needs, up to about one house plot in eight along a street is left unbuilt
(more toward the edge, fewest on the main street, never a whole street front), and each residential quarter of about
sixty homes has one play green of three or four house plots (`CityOpen`, `docs/design/studies/C50/`): its open plots are
kitchen gardens, apple garths, hurdle folds at the edge and drying greens; its play green is bare (the guide names no
play things: proposed, an oak see-saw on a flint block and a hurdle maze).

## The bank and its gates (C52; proposed, not yet ruled)

The plan's "a bank round it with gates" (`chalk.plan`), laid since C52 round the city's landward side only, from shore
to shore (`CityPlan.wall`, `CityWallStyles.Chalk`), proposed for the owner: a turf bank 4 m across at its foot and 1.4 m
high, a quickset hawthorn hedge along its top to 2.4 m (the hawthorn is the downs' hedges' and the bank's quickset,
`materials.md`), a ditch 3 m wide and 1.2 m deep outside it; where a road goes out, a gap with a flint pier with chalk
corners 1.2 m wide either side and an oak field gate on each, stood open (gates that shut are not in the game). It keeps
the downs' sheep out of the kitchen gardens and apple garths, and the city's name and white horse hang over the gate of
every major road. Nothing stands within 4 m of the bank's foot inside. No kit recipe yet: the bank is drawn by the
ground (an earthwork, not a building).

**The coastal tower** (C55, the owner: "run to the water and end in a coastal tower"; proposed, no recipe yet): where
the bank meets the sea at the city's flanks it is carried down to the high-water line (down a chalk cliff of up to 8 m
onto the rock at its foot) and ends in a tower at the water. A round tower of knapped flint 4.5 m across and 7.5 m
high, as the guide builds every wall: flint coursed in lime with a chalk band every 1.6 m up (the wool hall's), on a
sarsen plinth 0.5 m high that keeps the wet off its foot, round because flint makes no corners and the chalk blocks are
kept for the bands; its top a look-out's gallery under a steep thatched cap on four oak posts, the downs' straw roof,
and in the gallery a chalk cresset (the city's lamp, `furniture.md`), not lit (no beacon yet); an open doorway framed in chalk at its foot
on the landward side where the bank comes to it, the ditch ending at its plinth. The plan lays its place, facing,
height (7.5 m), breadth (4.5 m) and foot (`CityWallStyles.Chalk`); the recipe (`ChalkKit`) waits on the owner's word.
`docs/design/studies/C55/`.

**The turret** (C58, the owner: "small turrets"; proposed, no recipe yet): where an inner end of a bank in several runs
meets the sea (between the city's two coastal towers) it ends in a turret at the water, not a bare pier. A plainer,
smaller kin of the coastal tower: a round drum of knapped flint coursed in lime 4.2 m across (the bank is 4 m) and 3.8 m high (about half
the tower's), one chalk band at half height, on the same sarsen plinth; no gallery, no cap on posts and no cresset: its
top a flat lid of lime and flint with a low parapet of chalk blocks, the ditch ending at its plinth. The plan lays its
place, facing, height (3.8 m), breadth (4.2 m) and foot (`CityWallStyles.Chalk`: `turret`, `turretHigh`, `turretWide`); the
recipe waits on the owner's word. `docs/design/studies/C58/`.
