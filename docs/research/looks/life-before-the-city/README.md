# What grows and lives on an island before its city (#1807)

With the dirt that stays (#1819) it reads what lies at a place: `../dirt-and-life/README.md`.

Behind `-life-first` (off), with `-land-first`; the chalk city's island alone. **No Unity was here:** everything below is plain sums and the ashore bench. The pictures are drawn with `--whole` (every plant in its full form; why is under "Found on the way").

## 1. Life: what the land grows, with nobody on it

![the chalk island of the game's own seed, 21, before anybody came](life-map-21.jpg)
![a great tree alone in the meadow, seen from under another](life-1-the-meadow-tree.jpg)
![where the herds drink: reeds along the stream, their tracks over the grass](life-2-the-stream.jpg)

What the land gives, worked out a cell of 4 m at a time from what the water already did:

| | From |
|---|---|
| water | how much of the hill drains through the place, over how steep it is; and the streams |
| soil | level ground and hollows keep it, slopes and ridges lose it, and what the long ages laid down |
| sun | which way the ground faces |
| salt | how near the surf is, and how near the open sea lies up the wind, less in the lee |
| grazing | the walk from the nearest water a herd can drink at, on level ground |

And what comes of it:

| Grows | Where, and why there |
|---|---|
| wood | soil, some water, out of the wind, out of the salt, and too far or too steep for the herds, whose teeth keep it back everywhere else: so along streams, in the lee, on banks |
| scrub | where a wood nearly stands: round its edge, on thinner soil, where few graze |
| meadow | level ground in reach of water: the herds keep it open. Close turf with daisies and anthills where many graze, tall grass and poppies where few do |
| reed | wet level ground at a stream's own height |
| bare chalk | steeper than soil can lie, or steep and thin |
| great old trees | three at the most for each of six reasons, 75 m apart: where two streams meet; by a spring; in the lee on the deepest soil; alone in the meadow; on the bank over the stream; the last of the first wood on ground the water never touched |

| Lives | Where, and why there |
|---|---|
| deer drink | a low bank with open ground beside it |
| graze | level deep grass within a walk of that water |
| lie up | the wood's edge out of the wind, where they see who comes |
| lick salt | a low quiet shore |
| rabbits | a dry bank in the sun, soil deep enough to dig |
| geese | short grass beside the reeds |
| gulls | bare chalk over the sea |

Between them run beaten tracks, the easiest ground for feet; one trodden already is easier the next time, so they join. None climbs steeper than 0.36, goes over a cliff or through the sea, and all of it is held by `LivingLandTests` on four islands.

The yellow sails of the first pictures were the vane, a plant of today's downs drawn as it is meant: one tall leaf edge to the wind (`IslandPlant.Vane`, #202). It is left out of this step. Bracken stands in the wood's shade alone.

Seed 21 has 56 % meadow, 18 % wood, 15 % scrub, 7 % strand, 4 % chalk, 1 % reed, 18 great trees and 3 km of track. It takes 0.3 to 0.5 s of planning here. The other island, 18: ![seed 18](life-map-18.jpg)

See it: `dotnet run --project core/Experiments/E1792 -c Release -- living <folder> 21`, then `python3 core/Experiments/E1792/living.py <folder>/21 map.jpg`; at eye height `node tools/ashore-bench/bench.mjs draw 21 freshlife <folder> --plants --trodden --underfoot --whole --eyes "8:262:1.7>-34:226:4"`.

## 2. The city reads it

World 1's chalk city as the game lays it (seed 21 under the game's own wind): both plans over the map of what grew there before, with the trees kept, the meadow taken and the tracks followed marked.

![the plan over the map, today's beside it](city-asked.jpg)

On this island today's plan happens to miss every great tree; it cannot know of them. On island 23 it runs a street into one, and with life first the street goes by 6 m off:

![island 23: a great tree built over today, kept with life first](city-asked-23.jpg)

The same with what the people changed (part 3) drawn in:

![today's plan and the new one, the wood cut, hedges and orchards](city-plans-game.jpg)
![from the same eyes: the great oak's square from the hill, from in it, and over the roofs](city-pairs.jpg)

| What moved | Why |
|---|---|
| **Oak Street** (96 m) and a square under a great oak at its end, 167 m from the market; houses draw up round it, benches stand in its shade | the oak by the spring is older than the city. The nearest great tree in a walk of the market, on level dry ground, gets a street and a square; only one does |
| nothing here, a street on island 23 | no house, street or lane is laid within 4.6 m of a great trunk |
| Hall Street, 27 m at the most, and Down Road, 19 m | there the herds had trodden a track, and going by it is no steeper and no more than 7 in 100 dearer than the easiest way; if it is either, the easiest way is taken |
| Quay Street, 5 m | round the thorns |
| the landing, the market, the great house, the works, the upper town | where they were: the harbour, the ford and the hill decide them |
| the fields (4 m) and the gardens | already meadow here. Elsewhere they move: the gardens of island 18 go 193 m out of a wood, the fields of 21 under its own wind 260 m |
| nothing in the reeds | reed counts as flooded ground |

Homes 117 to 118. The other islands: ![island 21 under its own wind](city-plans-21.jpg) ![island 18: a wood with a great tree behind the landing, now a square with houses round it](city-plans-18.jpg)

| Island | Homes | Streets, m | Square under a tree |
|---|---|---|---|
| 21 | 140 to 140 | 2,415 to 2,447 | yes, 132 m from the market |
| 18 | 134 to 134 | 2,658 to 2,351 | yes, 146 m |
| 23 | 139 to 135 | 2,487 to 2,473 | yes, 209 m |
| 7 | 140 to 140 | 2,459 to 2,604 | no: none stands near enough on level ground |

## 3. The people change it

![the same places today and with life first: the road to the fields, an orchard, the wood cut back](people-pairs.jpg)

- **The wood is cut back**: none within 24 m of a door, two fifths left at 110 m, whole from 330 m of walk; steep banks keep most of theirs. Stumps where it was cut, thorns coming up between.
- **Hedges** of hawthorn along the plots' edges, with gaps, and open where a track goes through.
- **Three orchards** at the most, on deep sunny soil a short walk from the doors, never in a field.
- **Grass** cropped short near the city: daisies and anthills, no tall meadow. Reeds cut thin near by.
- **The herds' tracks** end where streets and houses begin, and stay beaten beyond.

All of it plants the game had. Two are stand-ins: a small oak for an apple tree, and for a stump the mushroom wood's stump, which has shelves of fungus on it. The reeds are home's plumed sword grass. A stump and an apple tree of their own would be worth making.

## What it costs

| | |
|---|---|
| planning, chalk island | 0.3 to 0.6 s for what grows and lives, 0.20 to 0.25 s for what people changed; under 0.9 s together on every one of the four islands |
| kept in memory after it | `IslandShape.lived` (`GrownLand`): 213 KB on world 1's island, 337 KB on the largest of the four. The planner's own maps are let go |
| **walls** and steps round the dearest eye | **91,140 triangles today, 83,472 with life first**: none added (`LifeFirstInTheWorldTests`). The 230,292 is today's planner's city in world 24, which this does not touch |
| plants | today a great city's island has home's shore plants only. With them a view near the ground draws some 60,000 to 90,000 triangles more, and under the great oak 330,000 more, 215,000 of it oaks far off. **The frame is not measured: no Unity here** |

## Off

`LifeFirstOffTests`: the chalk (two islands), cone, bone and mushroom cities are the ones they were at 38a62aa38, to the bit. With the switch on, the planner's own tests (`FreshCityTests`) run a second time on three islands and are green, and so are the paving, the signs, the people and the reading back of world 1's city.

One of those is near its limit with the switch and without: how much dug ground is left steep on island 18, 318 places of 356 allowed today. It was over by one or two until a way through a wood was made 1.15 times as dear and not 1.3.

## 4. The caps and the whales as cases of this step (not moved, only thought through)

**The caps** are nearly there. `GreatCap.Grown` asks for wet, lee, hollow and ground the water left alone, from the same fields, and picks the best places a distance apart, as `LivingLand.Oldest` picks trees. To move them:
- `LivingLand` gets its worths by the land's kind (a table of kinds of growth, for now the downs' own) and the mushroom wood's row says caps where the downs' says oaks. `read.caps` is then filled from it.
- The caps' own planner (`StemRows`, `StemsAbove`) reads `read.caps` and stays as it is.
- Cost: `GreatCaps.cs` split in two, a table and a set of planting rules for the mushroom wood, and new pictures. **Every cap would stand elsewhere**, so the city, its bridges and its kept choice are laid anew and must be judged again, unless the present sum is kept as that kind's worth, which moves nothing and gains only one place for the code. I would do that first, for it needs no new judging, and add the wood's smaller caps, moss and tracks round it after.

**The whales** are not growth: they lie where the sea put them (`GreatWhale.Stranded`), before the land is read, for the harbour is chosen by them. To move them:
- The step would split in two: what the sea brings, before the harbour; what grows, after. Today `LivingLand` is made after the harbour.
- What they would gain: salt kept off in their lee, gulls and a warren in the ribs, grass greener round old bones, tracks that go between them.
- Cost: the split itself is small and can leave the whales exactly where they lie; the rest is a table of growth and beasts and a set of planting rules for the bone city's land, which has none yet. The bone city would then be judged again, for its streets would read tracks.

Any other kind (cone, cliff, stilt, salt, the giant) needs its table of growth and beasts and a set of planting rules, some 25 of them as the downs have, and its city judged again.

## For the PC

`Boat.exe -city -city-at chalk:1 -land-first -life-first -island-plants -paved-streets -squares-lived-in -chalk-houses -city-houses-whole` (both players the same). The first start looks for the island again, some 6 to 8 s longer, for a city read this way is another choice. The square: from the market up the side street to the left, the oak shows over the roofs. To look at: the frame under the oak and over the fields, whether hedges have gaps enough to walk through, and the oaks at 35 m (below).

## Not right yet

- Of the city's twelve promises island 7 breaks one (an inn's bench stands inside a house) and island 18 one (no room for a warehouse by the quay); without life first neither does under that wind. None is one its people cannot do without. World 1's city keeps all twelve.
- The bench shows some steep spoil under the trees where a pad was cut near a cut wood; it was there before and was hidden by nothing.
- Hedges are drawn by the plots' edges as the game had them, which bend; seen from above a few run into each other at the garden.
- The towns beside the city keep off the trees and the reeds, but do not make squares under them.
- No animal walks these tracks in play yet: `Life/Ashore` places its own.

## Found on the way

- **The green downs' oaks have no form of their own for the middle distance**, on every island of today's game and with this switch off: from some 35 m the bench draws them as a cut stump with the crown floating over it. `Look/PlantAfarKept.cs` has a line for the oak's farthest form only (`own Oak 0 2`), none for the middle one (`own Oak 0 1`). Not touched here, for it is on every island; `node tools/ashore-bench/afar.mjs --only "own Oak"` would make it. The game showed the same; mended on 29 December (`Look/LeafedWood.cs`): the cause was not the missing line but that a tree's bark lies on the leaves' sheet and was taken for a leaf, in every tree with drawn leaves on every island.
- The ashore bench did not compile on `batch/land-first` (a constant that had become a property); mended here.

## Run

`Tests.Freshcity` 241, `Hulkcity` 18, `World` 96, `Crossing` 57, the plants, wind and ages of `Landplan` 69, and of the islands of a whole world 110 (raised the same, plants, signs, floors, starts, this step): all green. Of the island maker's kept prints 97 of 98: the one red, `EveryOtherPlaceIsReadAgain...("cap-landing")`, is red on `develop` too (`docs/work/land-first-in-the-world.md`). `unity-compile`: 79 of 79 assemblies. No Unity was run.

## In the game, on the PC (29 December)

`chalk:1` with the switch and without, a Windows build, 2560x1440, 14 places by day, dusk and night. Pictures in [in-the-game](in-the-game).

- The line of 120 a second holds everywhere: the dearest place is along a hedge, 6.8 ms a frame (147 a second); the square under the oak 5.3 (190), the fields 5.2 (190), an orchard 5.2 to 6.2 (160 to 190), the wood's edge 5.4 (185). The same places on the ground without it: 3.1 to 5.7. So the fields, hedges and orchards cost 1 to 3 ms, the streets nothing.
- One walks through the hedges: the thorns stand 1.2 m apart and only a stem 16 cm across stops one, so there is room between any two, gap or not. (Mended 29 December: `LandPlan/HedgeRuns` joins the thorns into a hedge that stops a walker.)
- The first start is about 6 s longer than without.
- Seen and not mended: where a terrace has no wall, the step of the ground shows a bare grey face (between the market and the fields, and behind the wall above Oak Street).
