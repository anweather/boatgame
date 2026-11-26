# The terraced cone: its goods

Describes: the smoking cone's and the ash garden's `goods` in `unity/Assets/Boat/Scripts/IslandMaker/Biomes.cs`, the
Goals module's `Goods`, `Market` and `Trader` (`unity/Assets/Boat/Scripts/Goals/CLAUDE.md`). Which goods its ships carry
to whom, and the one service, are proposed for the owner.

## What it makes

The smoking cone's goods are obsidian, sulphur and pumice; its fish is tuna. On the ash garden (seed 1's Niras): spring
salts, red dye (from the fire lily) and ash pottery, and the warm-water ray. Obsidian, sulphur and pumice are not listed
in `Goods` yet, so each is worth the default (`Goods.Default`, 4 bronze); a tuna is worth 12 and weighs 20 kg, and spoils
after 90 minutes of play unless salted.

Proposed from the kit: obsidian blades (the knappers'), ironwork (the forge), bread (the bakery, from bought grain).

## What it needs

Cloth and sailcloth, flax, grain, long timber, salt to keep its tuna (on the cone; the ash garden has spring salts).

## Its ships: what they carry and to whom

Proposed: obsidian and blades to every city; sulphur to the white grid and the hulks (for tar and for curing); pumice to
the chalk city (for polishing) and the hulks (for floats). Back come flax and cloth from the chalk city, salt from the
white grid, timber from the forests. A trade ship (`Trader`) buys the good with the widest gap between two ports, so the
cone's ships will carry what is plentiful here and wanted there without being told.

## Prices

A market's price is a good's worth times (a week's need over its stock) to the power 1.5, between a quarter and four
times its worth (`Market.PriceAt`). So, by the city's own stock:

- Cheap here: obsidian, sulphur, pumice, tuna (and on the ash garden red dye, spring salts, ash pottery).
- Dear here: cloth, sailcloth, flax, grain, long timber.

## Only here

The plume's reading: a crew that climbs with the fire-keepers at dawn sees which way the plume leans and so knows the
next day's wind. No coin buys it; it is seen. How the game makes the plume show its own weather ahead is not built
([open-questions.md](open-questions.md)).
