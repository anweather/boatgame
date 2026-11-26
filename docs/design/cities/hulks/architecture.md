# The city of lashed hulks: its architecture

Describes: `hulks.buildings`, `house`, `roof`, `silhouette` and each building's `berth` in `CityThemes.cs`;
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

From the plan (`hulks.buildings`, the C30 sizes, a plot's width by depth in metres) and the kit (`HulkKit.City`, the
C31 recipes, the footprint as the `buildings` tool measures it). Each plan type rides on a berth (`b.berth`).

| Type (plan) | What it is for | Plan size | Floors | Berth | Open or a front |
|---|---|---|---|---|---|
| middling hull | a house (and the inn's berth) | 8 x 26 | 2 | middling hull | a front |
| half-sunk hull | a poor house | 7 x 20 | 1 | half-sunk hull | a front |
| flagship | the great building, the market on her deck | 14 x 50 | 3 | flagship | open |
| breaking yard | the yard: wrecks warped in and broken | 16 x 50 | 1 | great hull | a front |
| great hull | the store | 12 x 36 | 2 | great hull | a front |
| tar boiler | works, smoky | 6 x 10 | 1 | deckhouse | a front |
| smokehouse | works, smoky | 6 x 10 | 1 | deckhouse | a front |
| net loft | works, noisy | 6 x 10 | 2 | deckhouse | a front |
| fish landing | works, on the water | 6 x 12 | 1 | small hull | a front |
| drowned bell | sacred | 10 x 10 | 1 | half-sunk hull | a front |
| chandler (chandlery) | shop, sign a sail | 6 x 16 | 1 | small hull | open |
| salvage seller (salvage hull) | shop, sign an anchor | 6 x 16 | 1 | small hull | open |
| rope maker (rope hull) | shop, sign a knot | 6 x 16 | 1 | small hull | open |
| fishmonger (fish hull) | shop, sign a fish | 6 x 16 | 1 | small hull | open |
| inn | shop, sign a lantern | 8 x 26 | 2 | middling hull | open |

The kit's recipes, from real hulls' lines (`KitHullLines`: the ship, 28 x 7 m; the longship, 14 x 3.2 m; the motor
canoe, 5.5 x 1.15 m):

| Kit type | Role | Footprint (m) | What it is |
|---|---|---|---|
| flagship | Great, open | 28.1 x 8.1, 10.7 high | the moored flagship cut down to her deck, her deck the market's stalls under a stump mast of lanterns, her great cabin aft the hall |
| great hull | Market, open | 28.1 x 8.1, 6.1 high | a great hull beside the flagship cut to a flat deck under old sails: the fish market |
| middling hull | House | 14.1 x 4.3, 4.5 high | a longship's hull patched and lashed, a deckhouse of worn planks on her, tarred roof, a gangway from the plank street |
| small hull | House | 5.6 x 2.4, 1.8 high | a canoe's hull turned over on trestles on a mud bank or a hulk's deck, a bed under it |
| half-sunk hull | House | 14.1 x 4.1, 2.9 high | the poor's: a longship sunk to her deck in the shallows, her stern broken, a sail spread over what is left |
| deckhouse | Shop, open | 14.1 x 4.3, 4.9 high | a deckhouse built along a longship's hull, open as the chandler's: nets, rope and lamps, a figurehead for its sign |
| boardwalk | Street | 5.6 x 1.2 | a plank span between two hulls, hinged on one and resting on the other: the street that moves |
| gangway | Street | 1.0 x 3.8 | a cleated plank from the street up a hull's side, hinged at its top |
| mooring pile | Street | 0.4 x 0.4, 3.2 high | a tarred pile driven in the shallows, lashed round with rope; it does not move |
| lantern mast | Street | 2.6 x 0.8, 7.7 high | a stump mast on a hull with a yard of lanterns, lit at night along the streets |

The plan's and the kit's sizes differ (the flagship 14 x 50 against 30 x 8.5, the great hull a store in one and the
fish market in the other): see [open questions](open-questions.md).

## The core buildings

**The great building: the flagship.** The biggest hull, moored at the city's middle on 4 m of water, cut down to her
deck. Her deck is the market; her stump mast carries a yard of lanterns over it; aft, her great cabin is the hall. She
carries the city's mark, the knotted hawser, and her own name carved across her stern. From her rail the sea is in sight
all round. A visitor comes here to trade, and (proposed) to be heard in the great cabin by the ones who speak for the
hulls: a new hull's berth is given there.

**The market** lies on the flagship's deck within 18 m of her middle (`HulkMarket`), 60 m from the quay in Magoth:
twelve hatch-cover stalls on kegs under scraps of sail, a well-head (a cask of caught rain), three troughs. In the kit
the fish market is the great hull beside her, cut to a flat deck under old sails.

**The yard: the breaking yard.** At the edge, on a great hull's berth, where wrecks are warped in and broken for plank,
rope and iron. Here a hull is judged: one that floats joins the pack, one that does not becomes planks. It is the only
city whose yard takes ships apart rather than building them. (Magoth on seed 1 has no room for it: the `city` tool
prints "shipyard: none".)

**The inn** (sign: a lantern), a middling hull of two floors within 160 m of the quay, Kan's inn in Magoth: hammocks in
her hold, a capstan table and thwart benches in her deckhouse.

**The shops**, each a deckhouse along a longship's hull, open to the street, its sign a carved figurehead over a tarred
board: the chandlery (nets, rope and lamps), the salvage hull (anchors, blocks, fittings off wrecks), the rope hull, the
fish hull. In Magoth: Mar's salvage hull, Lori's fish hull, Tak's chandlery, Kek's rope hull, Kan's inn.

**The drowned bell**, the sacred place: a half-sunk hull 25 m clear of any house, riding low (0.45 m). Proposed: a
ship's bell hung under her, below the water, which the swell rings.
