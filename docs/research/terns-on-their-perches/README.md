# The terns on their perches at night (#1673), before and after

![The home island's roost at 20:00, before and after](roost-at-20.png)

Seed 1's home island at 20:00, a day of 48 minutes, the birds' own bodies flown from 17:30 on, with no Unity. Before, 50 of
the 51 hang off their perches and 48 are under the ground; after, all 51 sit. The issue counted 18 of 46 terns after three
short looks; flown through the whole dusk it was nearly all of them.

**Why.** Birds coming in to sit pushed each other off (a frigatebird keeps 30 m from its like, so none could land), and
a frigatebird, flying or asleep, pushed every tern within 40 m away and down. Nothing but the sea was a floor.

**Seeds 1 to 5, the home island and those within 6.5 km, 17:30 to 6:00** (`core/Tests.Life/RoostAtNightTests.cs`):

| | Before | After |
|---|---|---|
| birds off their perches at 19:00 | 1,965 of 3,833 | 0 |
| looks at a bird under the ground, two a second | 424,537 of 962,499 | 0, nor in any of 14.4 million, one a frame |
| the deepest | 155 m, inside a hill | |

**The cost** (.NET 8, a cloud machine, medians by the hour added up over a day, a frame's `Flocks.Fly`, both in one run): the
roost of 150 birds on seed 1 2,271 to 1,711, one of 73 birds 976 to 890. By night 42 to 6 and 10 to 5 µs a frame. Near dawn and in the
middle of the day's flights over land up to 14 µs more (30 to 44 at 6:00), the busiest hour 210 to 151.

Not seen in the game: the cost under Unity's own runtime, and the look of a bird climbing a cliff.
