# The feathers, the line and the blue sea (#1518)

Drawn without Unity on `tools/sky-bench` and `tools/sea-bench`, every look on, 1920 by 1080 each. Before on the left, after on the right. The bench draws no sea under the sky's pictures: the pale floor is haze.

## The high thin clouds

- [noon.jpg](noon.jpg), [hill.jpg](hill.jpg): with the heaped clouds, from the deck and from 180 m up at three. [morning.jpg](morning.jpg), [up.jpg](up.jpg): without them, at ten, and straight up at noon.
- [five.jpg](five.jpg), [sunset.jpg](sunset.jpg): a low sun. [fair.jpg](fair.jpg): a fair day, which has none now. [front.jpg](front.jpg): the hours before a front.

The old look put single wisps into every sky, whatever the weather. Over 12 worlds, 3 places and 10 days, an hour apart (8,640 skies):

| the sky | share |
|---|---|
| no high thin cloud | 68.1 per cent |
| strands in loose bands | 8.4 per cent |
| thickening to a veil, a front near | 6.0 per cent |
| there, but behind lower cloud | 17.5 per cent |

They begin about a day of the game before the front and thicken from hour to hour.

## The straight line

[line.jpg](line.jpg): the wind lines (`WindLines`), projected from their own flight code over one drawn sky, at the same moment. They are strokes 3.5 cm wide riding the wind up to 7 m over the sea, and some passed a few metres from the eye: up to 57 degrees long in a wind of 9 m/s, 126 in 14 m/s.
Somewhere round the eye one longer than 10 degrees stood against the sky 43 per cent of the time at 9 m/s. Now a line is drawn only while it is under 9 degrees long and under 5 degrees over the level of the eye, and it wavers. Six to nine at a time are still seen, low over the water.

## The sea under a shut sky

[sea-grey.jpg](sea-grey.jpg); unchanged: [sea-clear.jpg](sea-clear.jpg), [sea-evening.jpg](sea-evening.jpg), [sea-reef.jpg](sea-reef.jpg) (off home; the reef itself is not in view).

Two places did not ask how much light there was: the sky lying on the water was painted blue whatever its colour (`BlueSky`), and the water's own blue was eased so that it hardly fell in dim light (`BlueWater`). The mean of the water's colour, of 255:

| | before | after |
|---|---|---|
| shut sky, noon | 37, 61, 84 | 55, 64, 72 (the sky at the line 97, 102, 111) |
| clear noon, evening, off home | | moved by 0.5, 0.4 and 0.4 |

## The cost

A pixel, by Mesa's compiler for an AMD card (`tools/sky-bench/cost.mjs`), before and after:

| | reads | cycles |
|---|---|---|
| every look off | the same | the same |
| the player's sky, every look, noon | 101, 95 | 21,366, 18,779 |
| the reflection's sky, every look | 256, 250 | 168,284, 165,724 |
| the sea, every look | 157, 157 | 170,995, 171,124 |

The threads' texture is 5.6 MB, where the old drawings were 22 MB before their mips.

## What strangers said, told nothing

Two before the last weakening at noon, one after. "Wispy cirrus", "wispy high cloud", "streaked high cloud", "thin wisps". Nobody said feather, comet, brush or scratch. Of the last pictures none drew the eye to the wisps first.
Still found odd: in a sky full of them the strands fan out from one point, "like motion blur" (two of three); at sunset hundreds of small dark specks low in the sky, which are the small high clouds and were there before.
