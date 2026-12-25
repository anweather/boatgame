# The city of lashed hulks: its goods

Describes: the goods of its island's biome (`Biome.goods`, `fish` and `wrecks` in `Biomes.cs`) and the economy's rules
(`Goods`, `Market.PriceAt`, `Settlement`, `Trader`, `Shipyard` in the Goals module). Which goods the city makes and
needs beyond its island's is proposed for the owner: the code gives a city its island's goods only.

## What it makes

From the code: its island's goods (seed 1's Magoth, on green downs: wool, grain, cheese, flax, cider; fish mackerel and
bass). Proposed, from its trades: salvage (anchors, blocks, fittings off wrecks), rope, nets, tar, smoked fish, worn
plank.

## What it needs

Proposed: timber, flax (for rope and sailcloth), resin, fresh water, grain, stone, and new sailcloth.

## Its ships: what they carry and to whom

The trade ships of the economy (`Trader`) run the sea lanes between the cities and buy the good with the widest gap.
Proposed for the hulks: they carry salvage and rope out to the cities that build (the chalk city's yard, which needs
fittings) and smoked fish to the cities without a fishing ground, and bring back timber, flax and resin. Magoth on
seed 1 is 51.5 km from home and has 203 islands looking to it, the widest region of the five: much of its trade is
with its own villages.

## Prices

The price is the economy's rule for every place (`Market.PriceAt`): worth times (a week's need over the stock) to the
power 1.5, between a quarter and four times the worth. So, in direction only (proposed goods): cheap here, salvage, rope,
nets, tar and smoked fish; dear here, timber, flax, resin, fresh water and grain.

## Only here

Proposed: a wreck's salvage, sold whole (an anchor, a ship's bell, a figurehead) in the salvage hull, and the service of
the breaking yard: a crew's own broken boat bought for its planks, or a wreck the crew found warped in.
