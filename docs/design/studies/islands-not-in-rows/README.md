# The islands stand in rows (brief 339)

**Look at one picture: [`sheet.png`](sheet.png).** The same sea five times, as the crew's own chart draws it: today, three other ways, and a real one.
**Yours to choose: today's sea, A, B or C.** I would take **B, the chains.** It is built, behind `-no-rows`, and off.

A full sea on the chart looks like an orchard, because every island has its own square of 6 km and a big one can only stand in the middle of it.
In B the same islands stand along bent lines, the big ones toward the middle, thinning out to both ends, with open water between.

- **Not yet seen in Unity.** All of this is from the game's own code run without it.
- **It makes every world another.** World 1 with it is not the world 1 that goes out now, so a crew in the middle of a game must not have it turned on.
- **What does not move:** everything within 12 km of home, the five great cities, the near village, the Evening Door and who is in its quiet water.
- **What does not change:** how many islands there are, and each one's shape, size, name and people. Only places.

![One sea five times](sheet.png)

The fullest 80 km of six worlds, today and in chains: [`six-worlds.png`](six-worlds.png).

## How regular it is

Islands of 7 hectares and more in the fullest 80 km of worlds 1 to 6, the mean of the six.

| Sea | Neighbours in line | In step | Uneven |
|---|---|---|---|
| **Today** | 56% | **0.80**, at 6.0 km | 0.44 |
| A: the net bent | 34% | 0.33 | 0.50 |
| **B: chains** | 27% | 0.28 | 0.64 |
| C: thrown freely | 28% | 0.29 | 0.56 |
| Chance alone | 27% | 0.29 | 0.55 |
| The Cyclades | 27% | 0.36 | 0.86 |
| Tonga | 30% | 0.43 | 1.46 |
| The Tuamotus, by atoll | 34% | 0.39 | 1.03 |
| The Hebrides | 26% | 0.18 | 1.08 |

- **Neighbours in line:** how many of each island's four nearest lie within 10 degrees of one cross of lines (north, east, south and west, today).
- **In step:** the strongest wave in the places, from their spectrum. 1 is a perfect orchard. It is higher by chance where there are fewer islands.
- **Uneven:** how much the distance to the nearest neighbour differs. Real seas are clumped: 0.86 and up. B comes nearest, and is still more even than any of the four.

The real seas are measured at their own scale (130, 260, 800 and 240 km across); the numbers do not depend on it. Their shorelines are GSHHG 2.3.7, free under
the LGPL; what is used of them is in `real-places.txt`.

## The three ways side by side

Worlds 1 to 20.

| | Today | A: bent | **B: chains** | C: thrown |
|---|---|---|---|---|
| How it looks | an orchard | an orchard on a bent sheet; short rows still show | strings of islands and open sea | scattered, no shape one could name |
| An island moves (the middle one, the furthest) | | 6, 16 km | 8, 27 km | 11, 29 km |
| Water to the nearest island, the middle one | 2.6 km | 1.7 km | 0.9 km | 1.4 km |
| Sea with no land within 10 km | 23% | 23% | 27% | 21% |
| Trade ships' ways, times the straight line (the worst) | 1.007 (1.142) | 1.007 (1.151) | 1.008 (1.122) | 1.007 (1.093) |
| Ways with less than 400 m of water at the side | none | none | none | none |
| Islands 12 to 24 km from home (the fewest) | 23.4 (2) | 24.2 (2) | 23.9 (1) | 25.0 (3) |
| Islands in a world | 328 | 328 | 328 | 328 |

**Cost:** a world is laid in 10 ms today, 17 bent, 21 in chains, 11 thrown (the slowest of twenty, on a busy cloud machine). It is once a world, in the background, and nothing at all when it is off.
The first time it also works out how far the five cities are grown, which the game does a moment later anyway and keeps.

**What B costs in play.** The next island is nearer within a chain, and the sea between chains is wider. An island may stand up to 26 km further north or south than its
climate was drawn for, so a palm island can lie a little further into the cold. A trade ship's way is as short as before.

## The voyage played with it and without

The program that plays the whole story (`core/Islands/Voyage`, on `docs/three-cities-in-the-voyage`), a pair at an ordinary pace. Hours of play.

| World | Last lamp, today | in chains | The ship floats, today | in chains | Eight dullest sails together, today | in chains | Longest sail with nothing new, today | in chains |
|---|---|---|---|---|---|---|---|---|
| 1 | 24.6 | 23.9 | 12.5 | 11.3 | 245 min | 254 min | 44 min | 44 min |
| 2 | 24.2 | 25.4 | 11.5 | 11.9 | 232 min | 270 min | 38 min | 46 min |
| 3 | 23.0 | 23.3 | 11.4 | 11.3 | 254 min | 208 min | 45 min | 28 min |
| 4 | 26.4 | 22.6 | 12.1 | 10.5 | 263 min | 201 min | 54 min | 28 min |
| 5 | 24.6 | 24.3 | 13.0 | 12.4 | 253 min | 272 min | 43 min | 46 min |
| 6 | 25.1 | 25.4 | 12.6 | 12.6 | 207 min | 213 min | 30 min | 31 min |

**It makes no difference to the story that one could feel.** On average the last lamp is at 24.1 hours in chains and 24.6 today, the ship floats at 11.7 and 12.2, and the eight dullest sails come to 236 minutes and 242.
Each voyage met as many things half way as before.

**One voyage stopped at first, and the fault was the program's.** On world 3 the crew came to a city's quay at 22:52. The singers stop at 23:00, and the program waited only
ten hours of the clock for the next dusk. Told to wait a day, it finished. That line (`HearsTheLine`, 500 s) is on the other branch and is not changed there.
The world 3 row is the run with that wait.

## Who holds a place by the square, and what each needs

Found by reading, and by running the tests with the chains always on.

| What | Holds | Needs |
|---|---|---|
| The islands made in play (`MadeIslands`) | a list by square | **done:** by the square an island stands in (`StandsIn`), so nobody asks for a place twice |
| Who asks what is near (`IslandWorld.NearInWorld`) | a window of squares | **done:** as wide as the widest island, only with the chains |
| Cities, great sites, a city's grown land, whose people live where | distances | **done:** they choose by where the squares had it (`Laid`) |
| Kept islands (`IslandsKept`) | the recipe and the grant, no place | nothing: the same file is good for both |
| Far shapes, birds, fish, the lee, the swell | ask what is near | nothing |
| Trade ships' ways | circles round the islands | nothing: laid from the new places |
| The chart, and places named in asks | an island by its middle, to 10 m | nothing in a new game |
| **Saves** | the world's number, not whether it is in chains | **to do before it is on:** keep it in the save, or an old crew finds its islands gone |
| **Playing together** | the switch | in the list that must be the same; better the host's to say, as the made islands are |
| Whales' roads | a road between every two rows and columns | it holds (bent to the widest water), but the roads are still a net; roads along the open water between chains would be better |
| Whirlpools | the narrows between the *old* plan's islands | nothing new: they were never where the made islands are; they keep off land |
| `-town`, `-cap-town` | one more place to keep clear | the neighbours find other places too; only those switches |
| Tools and tests that asked for an island by its own square | `p.i, p.j` | **done:** `p.StandsIn` |

**Tests that fall with the chains always on.** Each says something of the squares, and wants a new word if B is chosen:

| Test | Why |
|---|---|
| `IslandLayoutTests.TheGreatSitesKeepApartAmongTheClusters` | two great sites may come within 9 km (5.0 km in world 1): they were chosen before the move |
| `IslandSizesTests.BigIslandsKeepTheirSquare...`, `TheWatersRoundHomeKeepTheirIslands` | they name the square; a big island may now stand 12 to 24 km from home, where today only clusters do |
| `IslandSeedsTests.SeedOneMakesTheKeptIslands`, `IslandWorldTests.TwoWorldsSideBySide...` | world 1's kept print |
| `ValleyIsleTests.TheOtherIslandsAreTheSameWithTheIsleAndWithout` | leaves out places the game always keeps clear |
| `KnownIslesTests.AShoreIsToldFromEach...`, worlds 1 and 6 | one fewer than it asks for: a shore told of is nearer, and on a short sail nothing lies half way |
| `PlayedCrewTests.TheHomeLaneToTheCityMeetsNoStorm...` | the two other ways it sails in world 1 are other ways now, and met no storm |
| `StartsQuicklyTests`, two | a kept print of world 1's jungle. Looked into: the same 68 and 234 pieces of rock with the same corners, the ground the same to 4 mm, 68 plants more in 28,900: rounding, for it stands at other numbers |
| `MadeLookTests.TheGroundOnTheMeshsGrid...` | looks for an island at a place written down |

Everything else that ran with them on passed: the chart, the asks, fish, birds and whales, the sea, the sky, the far view, the legends, sailing, saving, and the islands raised with everything new.
Switched off, everything run passes: all of `Tests.World`, `Landplan`, `Chart` and `Crossing`, and of `Islandmaker` and `Integration.Islands` the classes this touches.

**Found on the way, and not from this:** the long test `NoStoneInTheAirTests.EverySeedsIslandStandsAndItsStonesLie` falls on worlds 10, 11, 12 and 13, the same with the chains
and without: a few stones of 1 to 21 cubic metres hang in the air on four islands. It is not among the quick tests.

## How it is built

`IslandChains` (the lines, and which one an island goes to) and `IslandRoom` (the room kept between, and what never moves), after `IslandLayout.All` has laid the squares as ever.
An archipelago's cluster moves as one. Places are whole metres and are chosen in whole numbers, so that every machine chooses the same; that is not yet tried on a Mac beside a PC.
The world is laid whole, once, as it is today, so a place cannot be worked out with no other known; it was not so before either.
`IslandChainsTests` holds worlds 1 to 6.

Draw or measure it again: `dotnet run --project core/Islands -c Release -- no-rows numbers | costs [way] | charts <folder> <way> | sheet <folder> [world]`.

## If you choose B

1. Keep it in the save, and let the host say it.
2. See it in Unity: a chain from the mast, and one end of it from a beach.
3. Give the tests above their new words, and turn it on for new worlds only.
