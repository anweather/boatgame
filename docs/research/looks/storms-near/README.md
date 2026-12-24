# A storm as one sails up to it (#1518, brief 279)

All pictures are the sea bench's (the game's own shaders and weather, no Unity); nothing here has been seen in Unity.

![Before beside after, 26 to 3 km at noon](before-after.jpg)
![Before beside after: five, sunset, dusk, an ordinary, a young and a dying one, night](before-after-more.jpg)

**What the box was.** The rain's own shape in the march (`RainWithin`, `SkyCommon.hlsl`): one thickness over the whole disc, so great that every look through it was shut, straight down, unlit. The
game draws by the same lines, so by the code it shows there too, from 22 km in; the pictures taken in Unity were from 30 and 43 km, where the march does not draw a storm. The pale plate under it was the bench's haze
below the horizon, where the game has its sea. The cut front and square shoulders were the weather map's: a texel of it is 940 m.

**What was done.** The rain is thick in the storm's middle and thin at its sides, in uneven strands, and hangs forward from where it lands. A near storm is marched from the very body it is
drawn as far off, so the hand-over (22 to 17 km) changes no outline; it has a torn base, scraps, and a shelf on the side it is going to. A young one is lower, with no ice and no shelf.

**The signs.** Its place, its size, its way and when it comes are the weather's, untouched. The drawn rain lands within some 1.1 km of the map's edge (0.35 km before). The shelf shows which way it goes.

**Costs** (texture reads of a ray's trace, the mean over the picture, full clouds; a count of work, not a time):

| A great storm at noon | Before | After |
|---|---|---|
| none in sight | 514 | 514 |
| 30 km | 1471 | 1424 |
| 20 km | 1693 | 1755 |
| 14 km | 1538 | 984 |
| 8 km | 1114 | 681 |
| 3 km | 1122 | 711 |
| 8 km, looking away | 1544 | 1384 |
| an ordinary one, 14 km | 1559 | 1509 |

The trace's compiled code is about 3% longer (Mesa's cycles for AMD, 123065 to 127274), stepped over with no storm.

**Strangers** (seven fresh agents, not people, told nothing): "a storm over there, raining", "a distant thunderstorm over open sea: a towering cumulonimbus", "a towering thunderhead". Two called the rain
"a straight-sided block"; it was made again, and the last two spoke only of "rain shafts falling to the horizon". Against it: "the sea ignores the storm" (nearly all), "a nuclear mushroom cloud" (one, sunset),
"a muffin" (one, five o'clock), blobs like cut-outs, burnt-out white patches beside it toward the sun, and "a translucent disc" behind an ordinary storm's top.

**Not right yet:** the sea before it stays a fair day's blue: it is dark under the rain, but from a boat that is a sliver on the line. That disc is the high veil the storm's signs spread, a round one in the
bench where the storm stands still; it was there before. One puff floats before the great one's tower. At dusk the rain is paler than its cloud. There is no green light under a great one.
Inside a great storm all is dark, as before. The night's bite is eased only for storms past 15 km, and was not caught in a picture. The ruining storm is still drawn the old way, under the new rain.
