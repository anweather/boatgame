# The white grid: its architecture

Describes: `salt.buildings`, `salt.house`, `salt.roof`, `salt.colour`, `salt.mark`, `salt.silhouette` and
`Finish(salt, "salt barn", "burial ground")` in `CityThemes.cs` (the plan's building types); `City/SaltKit.cs` (the
kit's recipes, through the `buildings salt` tool); `city 9 grid` for what seed 9's Nineduk lays. What people do
inside is proposed for the owner.

## How they build and why

The island is low (the salt pans' peak 3 to 18 m), flat, dry, hot (warmth 0.8, wetness 0.1) and made of salt. Three
things follow:

- **Everything is square.** A pan is a square of low ground held by four dikes, so the dikes run straight and cross
  square; a house fits the square of high ground between dikes, so it is square too.
- **Everything turns inward and catches the wind.** In a dry heat a house has blank white walls to the street and
  opens onto its own court; the windcatcher, a tall slatted tower, takes the wind down into a cistern and cools the
  rooms.
- **Everything is white.** Salt crust and salt pillars build the walls; white throws the sun back.

## Roof, wall, footing and silhouette

- **Roof:** flat (`salt.roof`: "flat, with a windcatcher"): date palm joists under a layer of packed salt sand and
  saltbush mats. Rain is rare; the roof is a place to sleep on hot nights (proposed).
- **Wall:** cut salt-crust blocks, half a metre thick (the kit's `Thick` 0.5 m), with salt-pillar corners; windows
  paned with gypsum blades, small, high, few to the street.
- **Footing:** salt pillars. A house stands on the high square of the grid, never on the pan; the dike under the
  street is the house's dry edge.
- **Silhouette** (`salt.silhouette`): "on a low white island a forest of square towers and one stepped white mass,
  pink light under the clouds". The mark the towns take: the square windcatcher. The colour: white on white.

## Its building types

From the plan (`CityThemes.cs`; sizes are the plot's, width by depth, in metres):

| Type | Role | Plot (m) | What it is for | Open inside or a front |
|---|---|---|---|---|
| courtyard house | House | 12 x 12 | one floor round its own court, a windcatcher on it | a front |
| pan-worker's row house | Poor house | 6 x 8 | the pan-workers' small houses in rows at the pans' edge | a front |
| salt store | Great | 30 x 30 | the great building: salt stored, weighed and loaded | open |
| salting house | Works (on the water) | 10 x 30 | the catch packed in salt | open |
| brine boiler | Works (smoky) | 8 x 10 | brine boiled to salt over a fire | a front |
| glass kiln | Works (smoky) | 8 x 8 | glass from glasswort ash and white sand | open |
| mending slip | Shipyard (on the water) | 16 x 40 | the yard that holds the ship | a yard |
| salter (salt shop) | Shop | 10 x 10 | salt sold by weight | open |
| dyer (dye shop) | Shop | 10 x 10 | pink pigment and pink cloth | open |
| glassblower (glass shop) | Shop | 8 x 8 | glass | open |
| date seller (date shop) | Shop | 8 x 8 | dates | open |
| inn | Shop (on the waterfront) | 12 x 12 | a bed and a meal for a crew | open |
| salt barn | Store | 10 x 16, two floors | the stores between the quay and the market | a front |
| burial ground | Sacred | 24 x 24 | the dead | ground |
| fish landing | Works (on the water) | 6 x 12 | where fish come ashore | a front |

From the kit (`City/SaltKit.cs`): every plan type is raised from a recipe of its own name (C36), each sized by
default to its plan's plot; the kit adds three of its own (the dike market, the dike gatehouse and the windcatcher).

| Recipe | Plot (m) | Stands | What it is |
|---|---|---|---|
| courtyard house | 12 x 12 | 11.4 x 11.4, 7.5 high | one floor of salt block round a court, a flat roof, a slatted windcatcher turned to the wind, gypsum windows |
| pan-worker's row house | 6 x 8 | 5.8 x 7.7, 3.2 high | one low room of plain salt block in a row at the pans' edge, no court and no tower, a saltbush mat on palm poles shading the step where the family sits (a bench and a water crock under it, a string bed on the roof) |
| salt store | 30 x 30 | 29.4 x 29.4, 15.0 high | the great building: a white mass stepped like a ziggurat for loading, its hall of salt inside |
| dike market | 16 x 16 | 15.3 x 15.3, 3.2 high | the square where the great dikes cross: saltbush shade mats on palm posts over the stalls |
| mending slip | 16 x 40 | 15.4 x 39.7, 7.5 high | the yard that holds the ship (below) |
| salting house | 10 x 30 | 9.4 x 29.6, 4.2 high | a long shed on the water where the catch is packed in salt: barrels, tables, a counter at the door |
| glass kiln | 8 x 8 | 7.4 x 7.4, 7.0 high | a dome of salt block burning glasswort, the glassblower's bench before it |
| brine boiler | 8 x 10 | 7.2 x 9.2, 3.8 high | a fire under a shallow pan on salt-block walls, smoking under a palm frame |
| salter | 10 x 10 | 9.6 x 9.7, 5.2 high | the salt shop under a barrel vault of salt block (a vault wants no timber) behind a square front: a counter window, salt in heaps by grade on a ledge, a palm weighing beam with its two pans, barrels along the wall |
| dyer | 10 x 10 | 9.4 x 9.6, 6.2 high | a shop room at the street and behind it a walled yard open to the sun: dye vats of the pink, and pink cloth hung high over the walls between tall palm poles to dry in the wind |
| glassblower | 8 x 8 | 7.4 x 7.7, 5.8 high | a small shop set back under a pink awning, its front a window of gypsum panes, shelves of glass inside, the lamp oven at the back under a tall round flue of salt clay |
| date seller | 8 x 8 | 7.9 x 7.9, 4.9 high | a booth of low salt-block walls under a hipped roof of palm fronds on four palm posts, baskets of dates on mats, a bunch hung from the ridge |
| inn | 12 x 12 | 11.4 x 11.7, 6.8 high | a courtyard house turned out to the street: a gate in a blank front, rooms of string beds round the open court, a meal at low tables by the well sweep, a stair up to the upper rooms over the back range and the roof |
| salt barn | 10 x 16 | 9.4 x 15.4, 7.1 high | two floors of salt block buttressed with salt pillars, a cart door below and a loading door above it under a palm hoist beam, vents high up |
| burial ground | 24 x 24 | 23.4 x 23.4, 6.1 high | the dead laid in salt: a low white wall round straight rows of salt-crust cists each with its pillar, the washing platform with its brine trough in the middle, four date palms for shade; the dike gatehouse's arch is its gate on the street |
| fish landing | 6 x 12 | 5.2 x 11.8, 3.0 high | palm staging on posts from the beach into the shallows: a gutting board and a brine trough on its planks, mullet hung on a rack, a saltbush shade, mooring posts at the water end |
| dike gatehouse | 6 x 4 | 5.6 x 3.4, 5.6 high | a low arch over a great dike's crossing, a flat roof with a parapet |
| windcatcher | 3 x 3 | 2.8 x 2.8, 10.3 high | a tall square tower slatted at the top, catching the wind down into a cistern |
| cistern tower | 6 x 8 | 5.2 x 6.4, 17.9 high | a quarter's own great windcatcher (C122, proposed): a salt-block tower slatted at its head, two bands of the brine's pink round it, over a cistern the pan-workers draw from; laid where many streets see no landmark |

No two of the kit's types are alike in shape past 0.72 (`KitLikeness`; the likeliest, the dyer and the glassblower).

Seed 9's Nineduk lays 100 buildings: 60 courtyard houses, 32 pan-worker's row houses, the salt store, one each of the
brine boiler, glass kiln, salter, dyer, glassblower, date seller and inn; 6 open inside. Its island was too small for
the salting house, the mending slip, the salt barn and the burial ground (see [open questions](open-questions.md)).

## The many-household house (K35; proposed for the owner, not yet ruled)

Where the white grid's high squares hold fewer than 120 houses (`CityPlans.LeastHouseholds`; of the 36 cities, Niri on
seed 3, Magoth on seed 8 and Topath on seed 10: 61, 29 and 52 houses), each courtyard house holds several households
(`CityPlot.households`, one to three people each; the plan's `storeys`, a storey for every two households,
`CityPlans.HouseholdsAStorey`). Niri's: 2 a house, one storey; Magoth's: 4 or 5, 3 storeys; Topath's 2 or 3, 2 storeys.

Proposed: **the court of many doors.** The grid's house already turns in on its court, so a house of several households
is the same square, its rooms round the court each a household's with its own door onto the court, and where there are
more than two, a second storey of rooms round a gallery over the court, reached by a white stair in one corner; the one
windcatcher cools them all and the one cistern under the court serves them all. From the street it is still a blank
white square with one gate, a little taller. No kit recipe yet (K35 is the plan's half).

## The core buildings

**The salt store** (the great building). A white mass stepped like a ziggurat, 30 m square and 15 m high, on the best
ground in sight of the sea (Nineduk's at 9 m up, seeing the sea on 15 of 16 bearings). It carries the mark only, no
words. Its steps are for loading: salt goes up and down them in baskets (proposed). Inside is a hall of salt: the
city's salt in white heaps by grade, and the weighing beam where every load is weighed and written down (proposed).
A visitor walks in, sees what the city holds, and climbs the steps for the one view over the grid.

**The market** (the dike market). The square where the great dikes cross, 16 m square under saltbush shade mats on
palm posts: pink stalls with salt in white heaps, a well sweep, troughs. In the plan it is the block inside the ring of
great dikes, 100 m from the quay in Nineduk. Here a crew buys salt, dates and glass and sells what it carries.

**The yard: the mending slip.** Wood is dear here (date palm alone, and what the wrecks give), so the white grid
builds no ships of its own timber, but its yard holds the ship to be mended and fitted, and the ship is ordered there.
A slip of packed salt sand runs from the street (its door, 4 m wide) down to the water, with two worn-plank ground ways
under her; she sits on salt-block keel blocks, 0.6 m high every 3 m, propped by palm shores footed on salt blocks
outside her beam. Over her stands the city's answer to the glare: a saltbush shade on palm posts and beams, the whole
length of her. Beside the slip lie the yard's stores: palm logs stacked on one side, and on the other the worn and tarred
plank and the frames salvaged from wrecks; at the street end a small salt-block tool store and a palm capstan whose rope
hauls her up the slip. Her room (`KitRecipe.ShipOn`) is 7.4 m across, 6.2 m high from her keel's foot and 28.4 m long at
the 16 x 40 m plot (39.2 m long at 1.4 times it), centred across the plot; nothing of the yard stands in it.

**The salting house.** On the water: a long shed of barrels and tables with a counter at the door, where fresh fish goes
in and salted fish comes out. A crew brings its catch to the counter.

**The inn.** On the waterfront within 160 m of the quay, 12 m square, its sign a tankard (Sumu's inn in Nineduk): a
courtyard house turned out to the street, with string beds round the court and a meal at a low palm table (proposed).

**The shops.** The salter (a barrel: salt by weight), the dyer (a pink cloth), the glassblower (a glass; the glass
kiln's dome stands among the pans downwind), the date seller (a palm). Each sign carries its picture and the
shop-keeper's name ("Tok's salt shop", "Vihok's dye shop", "Lolo's glass shop", "Pemek's date shop" in Nineduk).

See also [furniture](furniture.md), [plan](plan.md), [the compendium](../README.md).

## Open plots and the play green (C50; proposed, not yet ruled)

Where a city has room for more houses than it needs, up to about one house plot in eight along a street is left unbuilt
(more toward the edge, fewest on the main street, never a whole street front), and each residential quarter of about
sixty homes has one play green of three or four house plots (`CityOpen`, `docs/design/studies/C50/`): its open plots are
date-palm courts, salt heaps, shaded mat courts and goat yards; its play green is bare, one cell of the grid where its
houses stand back to back (the guide names no play things: proposed, a shaded sand court with a salt-block hopscotch).
