# The terraced cone: its architecture

Describes: `cone.buildings`, `house`, `roof`, `colour`, `silhouette` in `CityThemes.cs`, and the cone's kit recipes in
`City/ConeKit.cs` with their sizes from the `buildings cone` tool.

## How they build and why

The ground is a steep, round mountain of lava that slides and smokes. They cut a level shelf, back each house against the
face above, and build no house free of the slope. A row of houses is its own retaining wall; the street in front is the
roof line of the row below. Heavy lava below, light pumice above, so the weight sits low and the terrace holds.

## Roof, wall, footing and silhouette

- Roof: flat, a walk (`cone.roof`), lava behind a lava parapet, on ohia beams and tree-fern rafters; people dry fern and
  sleep in the heat on them, and a house's roof walk is often level with the street of the terrace above. Some houses
  carry four ohia posts on the roof for an awning (the kit's `extra` variant).
- Wall: a dark storey under a pale one: dressed ropy lava with clinker corners below, pumice above (`cone.house`).
- Meeting the ground: the back wall is the terrace face itself; the front stands on the terrace's level edge.
- Silhouette: the cone and its plume ringed with fine level lines, lit at night like a contour chart climbing the black
  mountain, a fire on the top.

## Its building types

From `cone.buildings` (the plan's types and plots) and the kit (`ConeKit`): every type is raised from a recipe of its own
name (C36), sized to its plot; the kit's sizes are the plan's.

| Recipe | Plot (m) | Stands (m) | What it is |
|---|---|---|---|
| terrace house (a house, to five; 2 floors) | 6 x 10 | 5.4 x 8.3, 5.0 high | a lava floor and a pumice floor backed into the terrace, a flat roof walked on, a red ohia in a lava trough at the door |
| fern hut (the poor) | 4 x 6 | 3.8 x 5.0, 3.2 high | one room of dry clinker walls against the terrace face, a pioneer-fern lean-to on tree-fern rafters rising to the face, a warm-rock bed under it |
| fire temple (the great building, open) | 24 x 24 | 23.6 x 23.6, 15.4 high | three lava courses stepped up to a court open to the plume, a fire kept on it, ten tall pumice pillars round, seen over the terraces (C122) |
| black-sand slip (the yard) | 16 x 40 | 15.6 x 39.6, 9.4 high | a lava slip on tree-fern rollers from the street to the water, the ship on lava keel blocks and ohia shores, a fern shed at the street, ohia, plank and pumice floats stacked beside her, a steam box, sheer legs at the water |
| obsidian market (the market, open; the kit's) | 16 x 12 | 15.0 x 11.0, 2.8 high | the widest terrace: knapping floors and stalls under fern awnings on ohia posts |
| forge (smiths) | 6 x 12 | 6.0 x 11.8, 6.6 high | a lava barrel vault into the terrace face, glowing at night, its clinker chimney up through the face; a yard before it under a fern awning, the anvil and the quench tub |
| bath house (a hot spring) | 14 x 18 | 13.4 x 17.7, 5.3 high | pumice walls and roof over a hot spring's pool, lava benches round it, a steam cooker in its court, a steam vent on top |
| plume watchtower (the fire-keepers; 4 floors) | 5 x 5 | 3.2 x 3.8, 11.8 high | a slim pumice tower at the rim on a lava plinth up three steps, open at the top where the fire-keepers read the plume |
| obsidian works (the knappers' yard) | 12 x 16 | 11.4 x 15.4, 3.5 high | a low lava wall round heaps of obsidian cores, a clinker kiln where the cores are heated, pumice grinding slabs, a fern lean-to along the face where they sit to knap |
| knapper (blade shop, open; sign a blade) | 6 x 10 | 5.6 x 9.6, 2.8 high | a low lava shop open across its front, a fern awning on ohia posts over the street and the knapper's stepped stall under it |
| sulphur seller (sulphur shop, open; sign a flame) | 6 x 10 | 5.4 x 9.6, 4.9 high | a pumice shop raised on a lava vault where the sulphur is kept, up a lava stair from the street, above the fumes that lie low |
| bakery (open; sign a loaf) | 6 x 10 | 5.5 x 9.7, 6.2 high | a lava hall set back behind its great dome oven at the street, the oven's clinker flue standing tall, bread sold under a fern awning beside its mouth |
| fishmonger (fish shop, open; sign a fish) | 6 x 10 | 5.7 x 9.5, 4.7 high | an open hall on ohia posts against a lava back wall, a fern roof falling to the face, tuna hung from its rails, a lava counter across the street front, a steam cooker and a tuna tub within |
| inn (open; sign a tankard; 2 floors) | 10 x 14 | 9.5 x 13.1, 8.0 high | a lava floor and a pumice floor, a lava stair up its side to the roof walk where crews sleep on warm-rock beds under a fern awning in the plume's glow |
| pumice store (the store; 2 floors) | 10 x 16 | 9.8 x 15.9, 7.9 high | a lava storey with a wide door, and on it an open ohia drying loft under a fern roof where the pumice off the rafts dries in stacks |
| ash field (sacred ground) | 24 x 24 | 23.6 x 23.6, 5.7 high | the dead's ground behind a stair-street gate (its door): rows of ash mounds each with its burnt ohia board, a clinker wall round, a lava path to the plume vane on its round platform |
| fish landing (the catch; wades) | 6 x 12 | 5.2 x 11.3, 3.7 high | an ohia staging on tree-fern legs wading out from the beach, a lava stair up to it, a gutting counter under a fern shade, a gallows for the tuna at the water end |
| stair-street gate (a street piece) | 6 x 2 | 5.6 x 1.6, 5.7 high | a lava arch on clinker feet over the stair street, every tenth terrace |
| stair street (a street piece) | 3 x 12 a flight | 2.8 x 12.0, 4.3 high | lava steps between clinker cheeks, climbing a terrace |

The likeliest two types in shape are the forge and the bakery (0.72 by `KitLikeness`, the bound 0.8).

## The many-household house (K35; proposed for the owner, not yet ruled)

Where a cone's ground holds fewer than 120 houses (`CityPlans.LeastHouseholds`; of the 36 cities, Magoth on seed 4: 28
houses), each terrace house holds several households (`CityPlot.households`, one to three people each; the plan's
`storeys`, a storey for every two households, `CityPlans.HouseholdsAStorey`). Magoth's: 4 or 5 households, 3 storeys.

Proposed: **the stacked terrace house.** The cone already builds a row as its own retaining wall, so a house of several
households is the same house cut deeper into the face and built higher up it: a lava storey at the street, pumice
storeys stepped back into the slope above, each storey's door on its own ledge reached by a lava stair at the side,
each household's roof walk the floor of the one above. Seen from the sea it reads as a taller step in the contour lines.
No kit recipe yet (K35 is the plan's half): the terrace house's recipe raised a storey for every two households, its stair
outside.

## The core buildings

**The fire temple** (the great building). On the best ground in sight of the sea: Niras's stands 34 m up and sees the
sea on 14 of 16 bearings. Three lava courses step up to a court open to the sky and the plume; pumice pillars ring it; a
fire is kept on it day and night, and that fire is the light on the top seen from the sea. Proposed: the fire-keepers live
by it; a visitor climbs the courses, stands at the fire and looks up at the plume, and before dawn finds the keepers there
watching the lean. It carries the plume as its mark and no words.

**The obsidian market.** The widest terrace, where the Stair meets the market's ring: knapping floors and stalls under
pioneer-fern awnings on ohia posts, blades laid on lava counters. A visitor walks its ring, hears the knapping, and trades
here (what is traded is the economy's: [goods.md](goods.md)).

**The yard: the black-sand slip.** Where the ship is ordered on the cone. A slip of lava laid on the black sand runs
from the street, through a fern-roofed shed on ohia posts where the shipwright's lava counter and an ohia chest stand,
straight down to the water, tree-fern rollers across it every 2.4 m. She lies on its middle on a row of lava keel blocks,
with four ohia shores a side leaning in to her bilge from outside her beam; her room is 7 m across, 6.1 m up from the
blocks' tops (0.6 m) and 28 m long, from 5 m behind the street (`ShipOn`; at 1.15 and 1.4 times the plot she is centred
across it and drawn further from the street). Beside her lie what they build with: crooked ohia logs and a stack of ohia
plank (long timber is bought), pumice floats stacked to buoy her at the launch, and a lava steam box over a vent with its
clinker flue, where plank is bent in the cone's own steam. At the water end a pair of ohia sheer legs stands across the
slip, its tackle above her rail. Seed 1's Niras has laid its slip since C32.

**The inn.** Two floors, a tankard on its sign, within 160 m of the quay (Tolik's inn in Niras). The roof walk is its best
room, up a lava stair along its side: crews sleep there on warm-rock beds under a fern awning in the plume's glow.

**The shops.** Each open shop carries its picture and its keeper's name: Suho's blade shop (a blade), Kes's sulphur shop
(a flame), Man's bakery (a loaf), Sak's fish shop (a fish), Tolik's inn (a tankard). The forge's lava vault glows in the
terrace face at night; the bath house is a pool under a pumice roof with a steam vent on top. Each shop is its own
shape: the knapper's low and open with its stall out under the awning, the sulphur seller's raised on its vault, the
bakery behind its dome oven, the fishmonger's an open hall.

## Open plots and the play green (C50; proposed, not yet ruled)

Where a city has room for more houses than it needs, up to about one house plot in eight along a street is left unbuilt
(more toward the edge, fewest on the main street, never a whole street front), and each residential quarter of about
sixty homes has one play green of three or four house plots (`CityOpen`, `docs/design/studies/C50/`): its open plots are
terrace gardens, ash heaps downwind, sulphur drying floors at the edge, fern patches and canoes drawn up; its play green
is bare (the guide names no play things: proposed, a pumice heap to climb and a tree-fern swing).
