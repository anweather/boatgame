# The sky shows where the winds meet: is it true? (#1723)

**No. Stopped after step 1, as the brief asks: nothing is built.** A line of cloud over the edge where two wind belts
blow together, and a clear lane where they blow apart, would be wrong more than one time in ten however it is drawn.

Ten worlds, 95 places on the edges, 82 moments over a year of 48 days: 7,790 looks across an edge, at the wind a crew
feels up to 4 km either side. A look is wrong if the winds do not blow together (apart, for the lane), or, asked
apart, if the wind turns by less than 90 degrees from one side to the other.

| | the line: do not meet / turn under 90 | the clear lane: do not part / turn under 90 |
|---|---|---|
| always drawn | 30% / 46% | 35% / 39% |
| drawn only with no storm or front there (half the hours) | 21% / 26% | 27% / 17% |
| the same, by the belts alone, with no island's breeze | 0.4% / 0.7% | 0.1% / 0.9% |

## What makes it wrong

1. **The islands' breezes.** The belts themselves are true. But a breeze reaches 6 km from an island's shore, and 97% of the
   places on the edges have one within reach. By day it blows in and by night out, harder than a belt.
2. **Storms and fronts.** One or the other lies on the edge half the hours, and the belts then give way. Such a line could be
   taken away, but the crew has seen it by then: 15 km is 52 minutes for the ship and 2 hours 27 for the raft. Seen
   with nothing over it, an hour later the winds do not meet 30% of the time and turn by less than 90 48% of the time;
   with no breezes at all it is still 19% and 38%.

## The rest of what was asked

- **How wide:** with no storm or front there, the wind is under half its strength over about 1 km (the middle look; none
  at all in one of ten, 2.25 km in another). With no breezes, 1 to 1.25 km.
- **How light:** about a third of the sides' wind at its least; with no breezes a seventh.
- **How steady:** a calm or a fog also lies on the edge in 36% of looks (380 asked). The tables leave them out.
- **World by world** it is uneven: the line fails to meet in 2 to 42% of looks, the lane to part in 15 to 49%, with no storm
  or front there. World 1, home's, is one of the better: 8% and 23%. Few places each, so read these loosely.

## What would make it true

- Stronger belts do not: were they to take all of the weather's wind, 16% (line) and 18% (lane) are still wrong.
- Shorter breezes do, while no storm or front is there: reaching 2 km and not 6, the line is 4% wrong and turns under 90 8% of the time, the lane 6% and
  5%. At 3 km it is 12% and 11%. This is a change to every island's wind, and does not mend the hour's sail to it.

So a line can say "the belts meet here, now", never "you will find the wind turned when you get there". That is a choice for
the user, not a look to tune. The rows of cloud along a belt's wind (#782) were not asked about here.

## Not done

Steps 2 to 5: the clouds, the switch `-where-winds-meet`, the crews with and without the sign, the pictures, the old
one's line. No game code is touched, so it costs nothing, and there is nothing for the builder with Unity to look at.

## Where it is

`core/Experiments/E1723`, half a minute on four cores: `dotnet run -c Release --project core/Experiments/E1723 -- <folder>`.
The tables: [truth.md](truth.md), [truth-no-breezes.md](truth-no-breezes.md), [more.md](more.md) (worlds, the sail to it,
stronger belts and shorter breezes). "More" asks at fewer moments, so its numbers differ by a point or two.
