# The chalk city: its goods

Describes: the downs' `goods` in `Biomes.cs` (wool, grain, cheese, flax, cider), the Goals module's `Goods`, `Market`
and `Shipyard` (`unity/Assets/Boat/Scripts/Goals/CLAUDE.md`). Which way prices lean, and what the ships carry where, is
**proposed**, following the code's rule that a price is its worth times (a week's need over the stock) to the power 1.5,
between a quarter and four times the worth.

## What it makes

Wool, grain, cheese, flax and cider (the biome's goods). In the Goals module grain and cheese are food that keeps (5 and
2 kg a unit), flax is worth 3 bronze a unit at 8 kg, and wool and cider have no entry of their own (worth the default 4).
Woven cloth from the loom hall. Mackerel and bass from the fish landing. Ships: the ship and a second one after her are
ordered at the nearest great city's yard (6 gold, 10 timber, 6 resin, 3 woven sails, standing 5 there), launched a game
day after.

## What it needs

Resin and sailcloth for the yard (the Goals module: the city has timber, but its sailcloth and resin run out within a few
game days); iron for the smithy; salt for the cheese and the fish (proposed); fresh fish in a bad week.

## Its ships: what they carry and to whom

Each trade ship on a sea lane buys the good with the widest gap between its two ports (`Trader`). Proposed for the chalk
city: wool, cheese and grain out to the cities that grow none (the white grid, the cliff city of the birds, the city of
lashed hulks); resin back from pine and jungle islands; salt from the white grid; iron where a world's stone gives it.

## Prices

- **Cheap here:** wool, grain, cheese, cider, flax; the yard's work (mending, a canoe) where its timber is to hand.
- **Dear here:** resin, sailcloth, salt, anything from the sea but mackerel and bass.

## Only here

The ship: ordered at the yard and her frames seen rising on the slip over the day she takes (the theme's `onlyHere`).
The Goals module orders the ship at the nearest great city to home, whatever its theme; the chalk city is that city in
seeds 1, 2, 4, 5, 6, 8, 9 and 10 of the first ten (the `themes 1 10` tool), not in 3 or 7. Which wins is a question in
[open-questions.md](open-questions.md).
