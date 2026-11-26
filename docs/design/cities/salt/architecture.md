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
| salting house | Works (on the water) | 10 x 30 | the catch packed in salt | (the kit makes it open: see below) |
| brine boiler | Works (smoky) | 8 x 10 | brine boiled to salt over a fire | a front |
| glass kiln | Works (smoky) | 8 x 8 | glass from glasswort ash and white sand | (open in the kit) |
| mending slip | Works (on the water) | 10 x 24 | boats mended, not built | a front |
| salter (salt shop) | Shop | 10 x 10 | salt sold by weight | open |
| dyer (dye shop) | Shop | 10 x 10 | pink pigment and pink cloth | open |
| glassblower (glass shop) | Shop | 8 x 8 | glass | open |
| date seller (date shop) | Shop | 8 x 8 | dates | open |
| inn | Shop (on the waterfront) | 12 x 12 | a bed and a meal for a crew | open |
| salt barn | Store | 10 x 16, two floors | the stores between the quay and the market | a front |
| burial ground | Sacred | 24 x 24 | the dead | ground |
| fish landing | Works (on the water) | 6 x 12 | where fish come ashore | a front |

From the kit (`City/SaltKit.cs`; plot, then the drawn footprint and height):

| Recipe | Role | Plot (m) | Footprint and height (m) | What it is |
|---|---|---|---|---|
| courtyard house | House | 12 x 12 | 11.4 x 11.4, 7.5 high | one floor of salt block round a court, a flat roof, a slatted windcatcher turned to the wind, gypsum windows |
| salt store | Great, open | 30 x 30 | 29.4 x 29.4, 15.0 high | a white mass stepped like a ziggurat for loading, the city's landmark, its hall of salt inside |
| dike market | Market, open | 16 x 16 | 15.3 x 15.3, 3.2 high | the square where the great dikes cross: saltbush shade mats on palm posts over the stalls |
| salting house | Shop, open | 8 x 16 | 7.4 x 15.6, 4.2 high | a long shed where the catch is packed in salt: barrels, tables, a counter at the door |
| glass kiln | Shop, open | 8 x 8 | 7.4 x 7.7, 7.0 high | a dome of salt block burning glasswort, the glassblower's bench before it |
| brine boiler | Work | 8 x 6 | 7.2 x 5.2, 3.8 high | a fire under a shallow pan on salt-block walls, smoking under a palm frame |
| dike gatehouse | Street | 6 x 4 | 5.6 x 3.4, 5.6 high | a low arch over a great dike's crossing, a flat roof with a parapet |
| windcatcher | Street | 3 x 3 | 2.8 x 2.8, 10.3 high | a tall square tower slatted at the top, catching the wind down into a cistern |

The plan and the kit disagree on two sizes (the salting house 10 x 30 in the plan, 8 x 16 in the kit; the brine
boiler 8 x 10 against 8 x 6) and the plan has no "dike market", "dike gatehouse" or "windcatcher" type: see
[open questions](open-questions.md).

Seed 9's Nineduk lays 100 buildings: 60 courtyard houses, 32 pan-worker's row houses, the salt store, one each of the
brine boiler, glass kiln, salter, dyer, glassblower, date seller and inn; 6 open inside. Its island was too small for
the salting house, the mending slip, the salt barn and the burial ground (see [open questions](open-questions.md)).

## The core buildings

**The salt store** (the great building). A white mass stepped like a ziggurat, 30 m square and 15 m high, on the best
ground in sight of the sea (Nineduk's at 9 m up, seeing the sea on 15 of 16 bearings). It carries the mark only, no
words. Its steps are for loading: salt goes up and down them in baskets (proposed). Inside is a hall of salt: the
city's salt in white heaps by grade, and the weighing beam where every load is weighed and written down (proposed).
A visitor walks in, sees what the city holds, and climbs the steps for the one view over the grid.

**The market** (the dike market). The square where the great dikes cross, 16 m square under saltbush shade mats on
palm posts: pink stalls with salt in white heaps, a well sweep, troughs. In the plan it is the block inside the ring of
great dikes, 100 m from the quay in Nineduk. Here a crew buys salt, dates and glass and sells what it carries.

**The yard's stand-in: the salting house.** The white grid builds no ships (`salt.shipyard` false). Its yard is the
salting house on the water: a long shed of barrels and tables with a counter at the door, where fresh fish goes in
and salted fish comes out. A crew brings its catch to the counter. The mending slip mends boats.

**The inn.** On the waterfront within 160 m of the quay, 12 m square, its sign a tankard (Sumu's inn in Nineduk): a
courtyard house turned out to the street, with string beds round the court and a meal at a low palm table (proposed).

**The shops.** The salter (a barrel: salt by weight), the dyer (a pink cloth), the glassblower (a glass; the glass
kiln's dome stands among the pans downwind), the date seller (a palm). Each sign carries its picture and the
shop-keeper's name ("Tok's salt shop", "Vihok's dye shop", "Lolo's glass shop", "Pemek's date shop" in Nineduk).

See also [furniture](furniture.md), [plan](plan.md), [the compendium](../README.md).
