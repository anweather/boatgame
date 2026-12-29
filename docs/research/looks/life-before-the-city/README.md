# What grows and lives on an island before its city (#1807)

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

Seed 21 has 56 % meadow, 18 % wood, 15 % scrub, 7 % strand, 4 % chalk, 1 % reed, 18 great trees and 3 km of track. It takes 0.3 to 0.5 s of planning here. The other island, 18: ![seed 18](life-map-18.jpg)

See it: `dotnet run --project core/Experiments/E1792 -c Release -- living <folder> 21`, then `python3 core/Experiments/E1792/living.py <folder>/21 map.jpg`; at eye height `node tools/ashore-bench/bench.mjs draw 21 freshlife <folder> --plants --trodden --underfoot --whole --eyes "8:262:1.7>-34:226:4"`.

## Found on the way

- **The green downs' oaks have no form of their own for the middle distance**, on every island of today's game and with this switch off: from some 35 m the bench draws them as a cut stump with the crown floating over it. `Look/PlantAfarKept.cs` has a line for the oak's farthest form only (`own Oak 0 2`), none for the middle one (`own Oak 0 1`). Not touched here, for it is on every island; `node tools/ashore-bench/afar.mjs --only "own Oak"` would make it. Whether the game shows the same is the PC's to see.
- The ashore bench did not compile on `batch/land-first` (a constant that had become a property); mended here.
