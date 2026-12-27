# The town in the caps has red-brown caps (483)

**At home every roof made of a cap is now red-brown over the pale buff walls, from the street, from 600 m and from the sea.** No shader and no draw is added.
Seen on the kit bench only; the code compiles as Unity compiles it. **No build has been seen or timed.**

Look first at `street-noon.jpg`, `cap-house.jpg`, `town-600m.jpg` (before beside now, 1280x720 each), then `street-dusk.jpg`, `from-the-sea.jpg`, `cap-house-nine.jpg`;
`all-noon.jpg`, `all-dusk.jpg`, `all-night.jpg` have the six streets and the town from afar.

- **The colour:** the cap's own skin, a look of this town's own. The first try was a terracotta that shouted at noon; this one is browner and darker. At night the roofs are near black, the walls still read.
- **Roof to roof:** three close tones by the roof's age, which the kit had. Only the buildings with recipes have an age (seven stand in this town as laid); its many plain houses share one tone.
- **Left as they were:** the flour seller's puffball dome, the lantern caps, and the flat and lean roofs of shelf fungus and tuff.
- **On another ground, for you to judge:** the plain houses there do not change. By the older rule they are built of that island (dark basalt under brown leaf, on the jungle isle pictured), so only
  the few cap buildings are red.

## What it costs

A second colour would have been one draw more for each square of houses. Roofs and walls now go in one mesh, each corner naming its colour (8 bytes more a corner, on those two only); a test counts the draws.

## Far houses, painted again

Colour off the near house at the line, mean (`levels.mjs`; inn, workshop, cap house):

| | before | now |
|---|---|---|
| 150 m, from the sides | 10.7 % | **5.7 %** |
| 150 m, from above | 9.9 % | **7.6 %** |
| 600 m, from the sides | 5.8 % | **3.8 %** |
| 600 m, from above | 4.3 % | **8.4 %, worse** |

- **Worse from above at 600 m:** the far roof is 7 % too dark there. Dot by dot it is nearer than before (10 of 255, was 15). From above is a flyer's view, not a sailor's.
- **The roof alone, from the sides at 150 m,** is 12.5 % off, was 9.3 %.
- At 150 m a dome was drawn as a four-sided point; red, that showed. A cap now stays round there, for 24 triangles more a dome. No other city's domes change.

## What was proved

The 63 places of the list and the other eight cities' kits lay the same shapes in the same colours to the bit. The tests of the kit and of the cities' kinds, the city's classes named in the commit, the lint,
Unity's compilers. Two long tests of the cities' themes over many seeds did not finish in seven minutes here (`TheCityNearestHomeBuildsShips...`, `TownsTakeAfterTheirCity...`); the other
eight cases did and pass. The rest of the core set was not run. The guide's table of materials says the same as its line on colour.

The bench's ground is plain colours with no people, stalls or trees. `city-<kind>-far` and `-sea` are new on it.
