# The city of lashed hulks: its architecture

Describes: `hulks.buildings`, `house`, `roof`, `silhouette`, each building's `berth` and `kit` in `CityThemes.cs`;
`CityPlans.DeckAt`, `Freeboard`, `BerthDepth` and `FlagshipDepth` in `CityPlan.cs`; the kit's types in
`City/HulkKit.cs` (`buildings hulks`). What a visitor does inside is proposed for the owner.

## How they build and why

They do not build; they keep. Every building was a boat. The water under the city is its ground, so nothing is dug,
levelled or founded (`hulks.levels` is false: no earthwork). A hull floats, and a floating house rises and falls with
the sea; so they lash every hull to its neighbours and lay their streets as hinged planks, each resting free at one end
so it can ride. Bows point into the prevailing swell because a hull meets the sea best bow on. Fire is the one thing a
city of tarred wood cannot live with, so what burns or smokes lies on the outer hulls, downwind, where it can be cut loose.

## Roof, wall, footing and silhouette

- **The house** (`hulks.house`): a hull, its stern cabin above and its hold below, lashed to its neighbours.
- **The roof** (`hulks.roof`): a sailcloth awning over a deck; a tarred plank roof on the middling hulls' deckhouses.
- **The wall**: the hull's own planking, patched with fresh plank, tarred.
- **The footing**: rope. A hull meets the water at its waterline and the city at its lashings. Each berth's deck lies
  at the sea's own height plus its freeboard (`CityPlans.DeckAt`): 1.5 m for most (`Freeboard`), 0.45 m for the
  half-sunk hulls and the drowned bell (three tenths of it). Water under a berth is at least 1.2 m deep
  (`BerthDepth`), under the flagship 4 m (`FlagshipDepth`). So neighbours rise and fall against each other on the sea's
  timetable, never by surprise.
- **The silhouette** (`hulks.silhouette`): a thicket of masts with no ship under way, lanterns swinging in rows at
  night, the sound of hulls grinding and rigging.

## Its building types

From the plan (`hulks.buildings`, the C30 sizes, a plot's width by depth in metres). Each type is raised from the kit
recipe of its own name (C36), its hull lying along its plot, stern at the street and bow to the water; its `berth` names
the boat whose lines that hull is.

| Type (plan) | What it is for | Plan size | Floors | Berth | Open or a front |
|---|---|---|---|---|---|
| middling hull | a house | 8 x 26 | 2 | longship | a front |
| half-sunk hull | a poor house | 7 x 20 | 1 | longship | a front |
| flagship | the great building, the market on her deck | 14 x 50 | 3 | ship | open |
| breaking yard | the yard: the ship lies in it, wrecks are warped in and broken | 16 x 50 | 1 | ship | a front |
| great hull | the store | 12 x 36 | 2 | ship | a front |
| tar boiler | works, smoky | 6 x 10 | 1 | longship | a front |
| smokehouse | works, smoky | 6 x 10 | 1 | longship | a front |
| net loft | works, noisy | 6 x 10 | 2 | motor canoe | a front |
| fish landing | works, on the water | 6 x 12 | 1 | motor canoe | a front |
| drowned bell | sacred | 10 x 10 | 1 | longship | a front |
| chandler (chandlery) | shop, sign a sail | 6 x 16 | 1 | longship | open |
| salvage seller (salvage hull) | shop, sign an anchor | 6 x 16 | 1 | longship | open |
| rope maker (rope hull) | shop, sign a knot | 6 x 16 | 1 | longship | open |
| fishmonger (fish hull) | shop, sign a fish | 6 x 16 | 1 | longship | open |
| inn | shop, sign a lantern | 8 x 26 | 2 | longship | open |

The kit's recipes (`HulkKit.City`, `buildings hulks`), from real hulls' lines (`KitHullLines`: the ship, 28 x 7 m; the
longship, 14 x 3.2 m; the motor canoe, 5.5 x 1.15 m). Each kit type's size is its plan type's plot. Stands: how it meets
the water (rides at its waterline as one body, is hinged, or stands fixed) and its footprint as the tool measures it.

| Recipe | Plot | Stands | What it is |
|---|---|---|---|
| flagship | 14 x 50 | rides; 9.0 x 39.4, 12.7 high | the moored ship cut down to her deck: her great cabin aft the hall (a capstan table, a thwart bench, sea chests, the galley stove) under a railed poop with two stern lanterns; six hatch stalls in her waist between a main and a fore stump mast, each with a yard of lanterns; a bowsprit; two hawsers from her bow to tarred piles ahead |
| breaking yard | 16 x 50 | rides; 15.6 x 39.2, 8.1 high | the ship's room afloat: four longship hulks moored two and two either side of it as a floating dock, its sunk plank floor with a row of keel blocks, shores from the hulks' decks and bilge shores from the floor; a head deck at the street with stacks of salvaged plank, spars, coils and a heap of iron under sheer legs; a boom of baulks across the water end |
| great hull | 12 x 36 | rides; 8.4 x 29.2, 10.9 high | the store: the ship cut low and housed over her waist by a long tarred shed with cargo doors at its street end and hatches in its sides, a cargo hatch and casks forward under a derrick, a lighter (a canoe) moored alongside |
| middling hull | 8 x 26 | rides; 3.2 x 15.2, 4.5 high | the house: a longship lashed on two piles, a deckhouse of worn planks along her waist under a tarred roof, a plank from the street to her stern; some with a sail lean-to at the bow |
| half-sunk hull | 7 x 20 | fixed (sunk); 3.2 x 15.1, 2.9 high | the poor house: a longship sunk to her deck in the shallows, her stern broken, a sail spread over a ridge rope on what is left, a plank up from the shallows |
| small hull | 7 x 4 | fixed (beached); 5.6 x 2.4, 1.8 high | a canoe turned over on trestles, a bed under it (the kit's; no plan type) |
| inn | 8 x 26 | rides; 4.9 x 15.2, 8.1 high | a longship with a sterncastle of two storeys, its upper oversailing her sides on knees, a lantern mast amidships with a string of lanterns to the bow, a sail over the capstan table and thwart bench on her foredeck |
| chandler | 6 x 16 | rides; 5.5 x 15.2, 5.4 high | a longship under a tent of old sail from mast to mast, wider than her sides and guyed to her rails, lanterns hung along its ridge, a net rack and sea chests beneath |
| salvage seller | 6 x 16 | rides; 4.5 x 15.9, 6.5 high | a longship with a low tarred counter house aft, anchors and a heap of iron on her deck, sheer legs over her bow with an anchor in the tackle, a wrecked canoe sunk alongside |
| rope maker | 6 x 16 | rides; 3.2 x 15.8, 4.0 high | a longship as a rope walk: spreader posts along her deck carrying three strands overhead to the twisting wheel at her bow and on to a tarred pile ahead, coils flaked on deck |
| fishmonger | 6 x 16 | rides; 5.6 x 15.2, 3.6 high | a longship with a counter under an awning at her stern, drying racks along her sides and poles run out over the water either side hung with split fish, a water cask at the bow |
| tar boiler | 6 x 10 | rides; 4.0 x 8.0, 5.3 high | the fore half of a broken longship, bulkheaded at the cut (the street end): a tar copper on a firebox of stones with a tall stack, a swape to ladle it, barrels of tar, a raft of casks lashed alongside |
| smokehouse | 6 x 10 | rides; 3.2 x 8.0, 5.7 high | the fore half of a broken longship under a tall tarred smoke tower with a slatted head, its fire's stones at its foot, firewood aft and a rack of fish forward |
| net loft | 6 x 10 | rides; 4.4 x 8.0, 5.5 high | a raft decked across two canoes, four posts carrying a loft floor and over it the fore half of a longship turned over as the roof, nets hung to dry along the loft's sides |
| fish landing | 6 x 12 | fixed (beached); 5.6 x 11.9, 2.3 high | a low stage on piles at the street with a gutting table, baskets and a net rack, a ramp of planks down to the shore and two canoes drawn up on it |
| drowned bell | 10 x 10 | fixed (sunk); 7.3 x 9.7, 3.6 high | the sacred water: a gate of two tarred piles at the street with the ship's bell hung under its yard (the way in passes under it), a plank walk to a kneeling board at a ring of seven piles roped together round a sunk longship's bow, her broken mast leaning |
| fish market | 12 x 16 | rides; 8.0 x 15.2, 4.0 high | the kit's market (no plan type: the plan's market is on the flagship's deck): two longships lashed side by side and decked across as one stage, hatch stalls along its edges under sails on posts |
| boardwalk | 6 x 1.6 | hinged; 5.6 x 1.2 | a plank span between two hulls, hinged on one and resting on the other: the street that moves |
| gangway | 1.2 x 4 | hinged; 1.0 x 3.8 | a cleated plank from the street up a hull's side, hinged at its top |
| mooring pile | 1 x 1 | fixed; 0.4 x 0.4, 3.2 high | a tarred pile driven in the shallows, lashed round with rope; it does not move |
| lantern mast | 3 x 1 | rides; 2.6 x 0.8, 7.7 high | a stump mast on a hull with a yard of lanterns, lit at night along the streets |

No two types are alike in shape (`KitLikeness`: the likeliest two, the inn and the chandlery, at 0.71 against the bound
0.8).

## The many-household house (K35; proposed for the owner, not yet ruled)

Where the hulks' water holds fewer than 120 houses (`CityPlans.LeastHouseholds`; of the 36 cities, Mahogo on seed 6: 13
hulls), each house hull holds several households (`CityPlot.households`, one to three people each; the plan's
`storeys`, a storey for every two households, `CityPlans.HouseholdsAStorey`). Mahogo's: 9 or 10 households, 5 storeys.

Proposed: **the tiered hull.** They keep, not build, so a hull of many households is a big hull kept longer: the middling
hull's deck built up in tiers of salvaged deckhouses and cabins lashed one on another, a ladder and a gangway to each
tier, the families sharing the hull's one keel and its pumps, washing hung between the tiers. The tiers stand amidships
so the hull still floats level; the tallest is the city's landmark after the flagship. No kit recipe yet (K35 is the
plan's half).

## The core buildings

**The great building: the flagship.** The biggest hull, moored at the city's middle on 4 m of water, cut down to her
deck. Her deck is the market; her stump mast carries a yard of lanterns over it; aft, her great cabin is the hall. She
carries the city's mark, the knotted hawser, and her own name carved across her stern. From her rail the sea is in sight
all round. A visitor comes here to trade, and (proposed) to be heard in the great cabin by the ones who speak for the
hulls: a new hull's berth is given there.

**The market** lies on the flagship's deck within 18 m of her middle (`HulkMarket`), 60 m from the quay in Magoth:
twelve hatch-cover stalls on kegs under scraps of sail, a well-head (a cask of caught rain), three troughs. The kit's own
market recipe is the fish market, two longships lashed and decked across as one stage.

**The yard: the breaking yard.** At the edge, where wrecks are warped in and broken for plank, rope and iron, and where
the ship lies: afloat, in a room of water 7 m wide, 30 m long and 6.1 m high between four longship
hulks moored two and two either side as a floating dock. Under her is the dock's sunk plank floor with a row of keel
blocks every 2 m, her keel's foot 0.9 m up; shores stand from the hulks' decks to her sides at 3.2 m and bilge shores from
the floor, all outside her beam. At the street a head deck holds the salvaged stores: stacked plank, spars, coils of rope
and a heap of iron, under sheer legs that lift a wreck's timbers in; at the water end a boom of tarred baulks closes the
room. Here a hull is judged: one that floats joins the pack, one that does not becomes planks. (Magoth on seed 1 has no
room for it: the `city` tool prints "shipyard: none".)

**The inn** (sign: a lantern), a longship within 160 m of the quay, Kan's inn in Magoth: a sterncastle of two storeys,
its upper wider than her sides, a lantern mast amidships, and a capstan table and thwart bench under a sail on her
foredeck.

**The shops**, each a longship's hull dressed for its trade, open to the street at her stern, its sign a carved
bracket with the trade's picture over a tarred board: the chandlery under a tent of sail (nets, rope and lamps), the
salvage hull under sheer legs hung with an anchor (anchors, blocks, fittings off wrecks), the rope hull's rope walk, the
fish hull's racks of split fish run out over the water. In Magoth: Mar's salvage hull, Lori's fish hull, Tak's chandlery,
Kek's rope hull, Kan's inn.

**The drowned bell**, the sacred place, 25 m clear of any house: its gate at the street is two tarred piles with the
ship's bell hung under their yard, so the way in passes under the bell; a plank walk leads to a kneeling board at a ring
of piles roped together round a sunk longship's bow, only her rail above the water, her broken mast leaning. Proposed:
the swell rings the bell.

## Open plots and the play green (C50; proposed, not yet ruled)

Where a city has room for more houses than it needs, up to about one house plot in eight along a street is left unbuilt
(more toward the edge, fewest on the main street, never a whole street front), and each residential quarter of about
sixty homes has one play green of three or four house plots (`CityOpen`, `docs/design/studies/C50/`): its open plots are
open water in the pack: berths for small boats, salvage rafts, net-drying floats, crab-pot rafts and stripped hulls kept
for their timbers; its play green is bare water (the guide names no play things: proposed, a lashed raft deck with a
rope swing from a yard).
