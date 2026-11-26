# The city of lashed hulks: its region

Describes: the theme's `biomes`, `forms` and `reefs` in `CityThemes.cs`, `CityThemes.Assign`, `Biome.wrecks` in
`Biomes.cs`, `Natures.cs`, `CityRegions.cs` and the `regions 1` and `themes` tools.

## The ground it fits

It needs sheltered water, not good ground: the code weighs a city island's biome, its landform and its reef. Its biomes
(`hulks.biomes`): mangrove maze 0.9, palm isle 0.8, risen reef (`dryreef`) 0.7, thorn scrub 0.5, jungle, singing bamboo
and salt pans 0.4, green downs and whalefall 0.3, every other biome 0.2 (none for the sleeping giant, whose city is
always the giant's). Its landforms: a crescent bay 1.3, a shelf 1.1, any other 0.8. Its reefs: a barrier reef 1.3 (a
lagoon behind it), a fringing reef 1.1, none 0.9. The fit is the three multiplied.

How it is given (`CityThemes.Assign`): after the giant's city, the hulks go to the city whose ground fits them best at
0.5 or more (`HulksFitLeast`), say a mangrove lagoon or a barrier reef's lagoon. When no city fits that well, the hulks
may still be given in the general pass, by greatest fit after the others have taken theirs, nearer home first. That is
what happened on seed 1: Magoth lies on green downs (0.3 x 0.8 x 0.9 = 0.22) because the chalk city took the downs
nearer home and the hulks were the best of what was left. Of seeds 1 to 10 (the `themes` tool), the hulks are in six
worlds: on green downs (seeds 1, 6, 8), a geode caldera (2), a mangrove crescent (5) and a palm isle ridge (7).

Why that ground: lashed hulls need water that is deep enough to float them (at least 1.2 m under each berth,
`CityPlans.BerthDepth`; 4 m for the flagship), and shelter from the open swell, which a crescent bay or a lagoon gives.
And they need wrecks: a coast that wrecks ships is a coast that builds this city.

## What its island gives

Its hulls are its own biome's wrecks (`Biome.wrecks`, the first one). On seed 1's green downs that is the grain barge;
on a mangrove maze the smuggler's skiff, a palm isle the old canoe, a risen reef the pearling lugger, a geode the
prospector's sloop (each biome lists one). Everything else is the kit's own: worn plank, tarred plank, rope and sailcloth.

What the island itself gives the city is what it gives anyone (the field guide's entries, `Natures.cs`). For seed 1's
Magoth, the green downs: oak, ash (poles for oars), hawthorn (the hedges), gorse, wildflowers (honey), downland grass,
bracken, sea kale on the beach; shingle, chalk, flint nodules, sarsen stones; skylark, buzzard, rabbit, hare, red deer,
sheep (wool), the fox (its sign: a sharp musky smell and a scream at night), mackerel in shoals. No creature of myth on
the downs. The downs' goods: wool, grain, cheese, flax, cider; its fish mackerel and bass.

On its best ground, a mangrove maze, it would have red and black mangrove, nipa palm, swamp fern and oyster beds; grey
mud, shell banks, oyster-crusted roots that cut a hand or a hull; heron, kingfisher, fiddler crab, mudskipper, the
long-nosed monkey, the mangrove snake and the saltwater crocodile (its sign: a slide mark down the mud and rings on
still water), barramundi on the tide.

## Its region and the fading rule

Every island looks to one city (`CityRegions`): the nearest across the sea, or the nearer end of a sea lane within 8 km.
Its distance share is the distance to the city over how far, on that bearing, the next city's region begins. As the
share grows a town keeps less of its city (`CityRegions.Traits`): under 0.35 it takes the plan, under 0.55 the house,
under 0.75 the roof, and at any share the colour and the mark. A town at the edge between two regions (the other city's
region within 1.2 times its distance) keeps its own city's plan and takes the other's roof. Near the
hulks this means: the first villages are hull villages themselves (a few hulls lashed in a cove, a sailcloth awning
over a deck), further out a house of the town's own ground under a sailcloth roof, tarred black, the knotted hawser
over its door; past three quarters only the tar and the knot. A settlement's materials are always its own island's.

## An example: seed 1's Magoth

Magoth, city 4 of seed 1, on a Large Rolling island of green downs at square (7,-5), 51.5 km from home. 203 islands
look to it, the most of seed 1's five cities. Its nearest settlements, from the regions table:

| Settlement | Biome, kind | Distance | Share | Takes |
|---|---|---|---|---|
| Mos | downs, farmstead | 2.3 km | 0.06 | plan, house, roof, colour, mark |
| Ken | mangrove, hermit | 6.9 km | 0.10 | plan, house, roof, colour, mark |
| Ras | mangrove, village | 8.1 km | 0.11 | plan, house, roof, colour, mark |
| Samu | ash garden, hermit | 9.2 km | 0.25 | plan, house, roof, colour, mark |
| Topasen | ash garden, village | 10.3 km | 0.22 | plan, house, roof, colour, mark |
| Kar | ash garden, village | 11.0 km | 0.27 | plan, house, roof, colour, mark |
| Takin | thorn, farmstead | 18.5 km | 0.44 | house, roof, colour, mark |
| Mame | palms, farmstead | 18.7 km | 0.48 | house, roof, colour, mark |
| Neril | bamboo, farmstead | 19.2 km | 0.53 | house, roof, colour, mark |

At the edge with Rik (the chalk city), Woner, Pogo and Pono take the chalk city's plan, colour and mark but the
hulks' roof.
