# The city of lashed hulks: its materials

Describes: `CityMaterials.For` (the `afloat` branch) in `CityThemes.cs`, the kit's shared looks in `City/CityLooks.cs`
(`WornPlank`, `HullTar`, `FreshPlank`, `Rope`, `OldSail`, `Cloth`, `Stone`) and `City/HulkKit.cs`. Seed 1's line from
the `city` tool: walls of grain barge, frames of worn plank, roofs of sailcloth, panels of tarred plank, footings of rope.

## Its materials

The only city with no city looks of its own: it builds from the kit's shared looks and the wrecks of its coast.

| Material | Where it comes from | Its colour | What it is used for |
|---|---|---|---|
| the hull of a wreck | its biome's `wrecks` (seed 1: grain barge) | tarred black | every house, shop and market: the wall |
| worn plank | the kit's `WornPlank` | grey, salvaged | frames, deckhouses, the boardwalk spans |
| tarred plank | the kit's `HullTar` (the lashed town's black; `Tarred` is a red-brown) | black | panels, roofs of the middling hulls, sign boards |
| fresh plank | the kit's `FreshPlank` | pale new wood | patches on old hulls, lantern hooks |
| rope | the kit's `Rope` | hemp brown | the footings: every hull is lashed to its neighbours; mooring piles are wrapped in it |
| sailcloth | the kit's `OldSail` | patched dun and grey | roofs: an awning over a deck; the market's sails; lantern panes (oiled) |
| cloth | the kit's `Cloth` | as woven | the berths' mattresses, bedding |
| stone | the kit's `Stone` | grey | the galley stove's hearth only |

The colour of the whole (`hulks.colour`): tarred black hulls, grey salvaged plank, patched sailcloth.

## How it is worked

- A hull is warped in, cut down to a deck where it is too high, its holes patched with fresh plank, and tarred.
- Planks are taken from hulls too broken to float, so a dead hull becomes a street.
- Tar is boiled on the outermost hulls, downwind, where a fire can be cut loose.
- Rope is laid in the rope hull and wears out fastest of all: a lashing is the city's footing.
- Sailcloth comes off the wrecks' own yards; a city sail is patched until it is more patch than sail.

## What it lacks

Nearly everything that grows: timber whole enough for a new frame, flax for new rope and sailcloth, fresh water (it
catches rain off the sails into casks), food from the ground, stone, and fuel. It buys these from its own island and
the towns round it; on seed 1, the downs' wool, grain, cheese, flax and cider are a short pull away. Proposed for the
owner: the city's hunger for flax and resin is its trade's other half (see [goods](goods.md)).
