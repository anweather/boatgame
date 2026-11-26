# The town in the caps: its goods

Describes: the `fungus` biome's goods in `Biomes.cs` (lantern cap, dye, spore flour), their worth, weight and spoiling in
`Goods.cs`, the prices' rule in the Goals module (`Market`: worth times a week's need over stock, to the power 1.5, between
a quarter and four times the worth; a stall's local goods at plenty), and the sea lanes and trade ships (`WorldSites`,
`Trader`). Who carries what to whom is proposed.

## What it makes

| Good | Worth (bronze) | Weight | Spoils | Note |
|---|---|---|---|---|
| lantern cap | 9 | 1 kg | after 180 minutes of play (9 game days) | a light that is alive; only this biome has it |
| dye | 4 (unlisted, the default) | 1 kg | no | the purple of the covers |
| spore flour | 4 (the default) | 2 kg | no | food: the town's bread |

Proposed, as goods the game does not list yet: puffball down (for beds), shelf-fungus boards, dyed cloth.

## What it needs

Metal (hooks, blades, quern spindles), rope, timber, salt or salted fish, and grain beyond spore flour (proposed, from what
its ground lacks).

## Its ships: what they carry and to whom

The trade ships on its sea lanes buy the good with the widest gap between the two ports and carry up to a cargo a day each way
(`Trader`). Proposed directions: lantern caps and dye out to the cities that lack a light of their own and a purple (the white
grid's nights, the bone city's rib hall), spore flour to the giant's back; salt from the white grid, metal and rope from the
chalk city or the cone, timber from wherever it grows. Lantern caps must go fast: past 180 minutes of play they are spoiled.

## Prices

- **Cheap here:** lantern caps, dye, spore flour (the stall holds its own goods at plenty).
- **Dear here:** metal, rope, timber, salt, salted fish, anything that burns well.
- **Dear far off:** lantern caps, the farther the dearer, until the distance passes what a boat can sail before they fade.

## Only here

**The lantern cap.** No other biome lists it as a good (`Biomes.cs`); no other city sells it. Proposed service only here:
a bridge walker will take a crew across the town by the bridges at dusk.
