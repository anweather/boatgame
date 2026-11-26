# The town in the caps: open questions

What is not decided for this city. Each a plain question, the recommended answer first, then why. Mechanics the game does
not have are here as proposals, not in the other files as if they existed. Read with the code it names: `CityThemes.cs`,
`CityLayouts.cs`, `City/CapKit.cs`, `Natures.cs`, `Goods.cs`.

## Do new rings of caps appear, and how?

Recommended: yes, as a few rings a world that are fixed by the seed and the world's clock: each ring has a day it rises
(seeded), and at dawn of that day it stands where it did not the dusk before; the ring keepers (and the town's talk at the
quay) know the day before, so it is foretold, never a surprise. Nothing in the code grows caps over time today: the plan's
caps (`CityLayouts.Caps`, up to 60 on a 52 m grid) are fixed by the seed, and "rings of caps that were not there yesterday"
is the walking cap's tell in `Natures.cs` and the theme's `onlyHere`. Fixed and foretold keeps the rule of almost no chance
(D2, D23).

## Is the walking cap ever seen?

Recommended: only its signs (the new rings, snails herded into a line up a stem, silver tracks that turn all at once), never
the thing itself in the town. It is a myth (`Myth(..., 0.65f)`: only on strange islands), and a sign the player learns to
read is the project's way; a creature walking through the market would make it ordinary.

## Should the plan and the kit use the same building names?

Recommended: yes, the plan's names brought to the kit's where the kit has a recipe (the dye house as "dye works", the
market as "spore market", the spore store as "root cellar"), and recipes added for the plan's types the kit lacks (root hut,
lantern works, lantern seller, eel seller, inn, rot garden, fish landing). Today Unity's half meets the plan's types to the
kit's recipes by name and size, and these do not yet meet. Also the house: the plan's cap house plot is 6 x 6, the kit's
6 x 8.

## The folder is `cap`, the theme `caps`: which is the city's id?

Recommended: one id, `cap`, in both `CityThemes.cs` and `CapKit.cs`, with the `city` tool taking it. Two names for one city
is a trap for every later change; the compendium's guard matches the two by the city's name in words meanwhile.

## How long is the walk across the town?

Recommended: let the town keep its 600 m (3.1 minutes at the code's walking pace of 3.2 m/s) and count the bridges as a second
walk, the slow way round being by the boards; ask the owner whether the ruling of "about eight minutes end to end" means
the walk or the distance. The owner's ruling and the code disagree for every city (the island maker's `CLAUDE.md` says so).

## Can a crew carry a lantern cap as a lamp?

Recommended: yes, as a thing a hand holds, like a torch but with no flame: it lights the hand's surroundings and fades as the
good spoils (180 minutes of play). It needs no new button (a hand takes it and holds it, D7). Not built: the lantern cap is
a good and a furniture recipe, not yet a held light.

## Is the market at dusk?

Recommended: yes, the stalls open at dusk and the town is quiet at midday, so a crew learns to come in at glow-come. The
game's stalls today have no hours; a market's hours would be new, and should be the same kind of fixed timetable for every
city that has one.

## Is fire forbidden in the town?

Recommended: no rule and no wall the game enforces; the people say it (a gatherer at the quay asks you to leave the bright on
your boat), and the town's tinder-dry shelf fungus and cork-light flesh would take a fire as patches (D38) do. If a crew
brings a torch in, the people's talk changes and the patches show the risk. That is showing, not telling.

## Can a crew mend a bridge?

Recommended: later, as a deed of the hands (carry a board, set it, hold it while it is lashed), offered as an ask by the
bridge walkers; not now. The game has no mending of city furniture.

## Where does the town's fish landing go?

Recommended: let the plan place it (every theme is given one in `Finish`), and check why Vidukin laid none (seed 4's plan
lists no fish landing and no spore store); if the shore is all cliff by the city, say so in the plan's output.

## Do the poor live under the bridges by the plan's rule or by chance?

Recommended: by rule, as now: the poorest quarter low and downwind (the Low Roots), a fifth of the houses high and upwind
(the Caps). Write the bridges' height (12 m, `CapHigh`) into the kit's cap tower and rope bridge so that up-cap is always
over stem-side.
