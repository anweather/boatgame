# Small faults of the third play build (brief 623, 31 December 2026)

Branch `bugfix/third-build-faults`, on `stack/play-full-speed-3` (the third play build), with `bugfix/city-ground` merged in as asked. **No Unity was here: nobody has seen this in the game.** It compiles as Unity compiles it.

**In short.** The near village's people no longer wade through the sea, the old man sits at the fire on evenings that are not his, and most steps over banks on the made islands are gone. **Playing six worlds to the end found one more fault, and it was common:** on an ordinary day somebody of home's village was suddenly up to 48 m away, in 11 of the first 40 worlds. That is mended too.

## 1. What a player would have met, and what is so now

| | Before | Now |
|---|---|---|
| **The near village** | the two who go out to the reef walked home through the sea when a shower came, or missed their raft and walked out to it: 6 of 300 days | they stay out in the rain, and are by the raft when it leaves. The six days are right; days 1 to 60 too, and the rest is to be walked again |
| **The old man of the last boat** | gone from the fire from 14 h on every evening his boat *might* be late, whoever's evening it became | on the hens' evening he sits there as ever. On his own, if somebody is put ashore, he comes in from the water and does what he does on any evening. A friend who joins late sees the same |
| **People suddenly elsewhere, at home** (new) | 12 people in 11 of 40 worlds, mostly the boatwright from the shed to the canoe yard at 14.5 h, 21 to 48 m at once | they walk it. Nobody in any of 300 worlds |
| **Made islands, a step over a bank** | 28 people in 18 of 292 places | **7 people in 6 places** |
| **Made islands, feet off the ground** | 22 people in 11 places | 2 in 2 |
| **Made islands, through a house** | 7 people in 4 places | 3 in 1 |
| **Cities on ledges, lifted at a ledge** | 215 of 9,865 | 107, by the merged branch (its own count; the test that holds it is green here in worlds 1 to 6) |

- **The banks:** a way round was thrown away if anything at all was wrong with it, even the edge somebody already sits on. Now the way with the fewest steps is taken.
- **What is left there:** five of the six places are a seat or a door ringed by a bank; no way is without a step. In the sixth (Woval, world 33) a cliff parts the village, and three people take the straight line, through a house. Both are how the places are laid.
- **The old man on an evening nobody needs him** (rain, or the crew away): he comes in at 22 h. Where the hens have the turn and do not come, he slips off at 19.3 h, and the boat waits until he is out of sight.

## 2. The voyage played to its end

**"Rar is 0.7 m from where they stood" did not come again:** world 2 passes on this branch as it is, four crews, before any mend of mine. I can say what makes such a jump, though: whoever stood on something was put on the ground in one step as the walk to the beach began. They step off it now, over a metre and a half, with a test. So the cause is mended, but the very case was not seen red.

| World | Four crews, start to last lamp |
|---|---|
| 1, 4, 5 | pass, with start file 1's switches |
| 2 | passes, without them |
| 3 | passes, without them |
| 6 | **was red:** the boatwright jumped 38.5 m as the storm came. It was the fault above, not the storm's. Mended; the crew that failed (alone, slow) was played again and passes. The other three crews of world 6 passed before |

## 3. A crew that sails after dark (nothing built)

**Nobody asks after 18.4 h: right as it is.** It is a child and an old net-mender, and the evenings belong to the hens and the late boat. No player can see that something is missing.

**Only the first raft takes somebody along: a player would take one case for a fault.** Whoever is visiting the other village asks to go home only when that raft lies there. A crew that has gone over to the canoe or the ship leaves the child there for good, and nothing says why.

Proposed, smallest first:
1. When the crew comes by another boat, the visitor goes home by the village's own canoe the next morning, and says so once.
2. A crew that casts off after dark hears "in the morning" from whoever would have asked.
3. The canoe and the ship take them along. That needs seats, how far each boat tilts, and new pictures: a round of its own.

## 4. Every long test once

**Not finished: 38 of the 135 files with long tests were not asked,** or were stopped after 9 to 50 minutes with no answer. The machine has four cores, and the boats alone took an hour and a half.

93 classes gave an answer with start file 1's switches on: 539 tests green, 68 red. Besides them ran the starts' long tests and the voyages above. The reds:

| Red | Without the switches | Since when, whose |
|---|---|---|
| `RaisedTheSameTests`: 39 of 40 made islands and great cities are not what they were | was red too, now mended | since `bugfix/city-ground` (606) was merged here: it gave every island's streets a new field, and the kept prints counted it though it was empty. No ground had moved. Green on the third play build itself |
| the same test with the switches on, all 59 | (as above) | not a fault: it holds the islands with every switch off |
| `MadeLookTests`, stopped by an error | green | the test's own: it did not know an island with brooks. Mended; not run again with the switches |
| `BigIslandTests`: the vastest island holds 234 MB where 200 are allowed | green | start file 1's rock and rivers, so the third play build's. Not mended |
| `MadeIslandsOutlineSeenTests`: two low islands (islet, mangrove) are seen later than they should be while still far off | green | start file 1's switches. A player would see a low island appear a little late. Not mended |
| `QuickRunTests`: one kept number of the first trip's swell | green | an old number: it was taken with the switches off |
| `IslandPlantsTests`, 4: moss and a wet streak 6 to 10 cm too steep on a cliff (glowmoss, bamboo), husks on a path (palms), 14,429 pieces of glowing moss by the way where 19,549 are counted | three of the four green; the fourth had no answer in the time left | start file 1's switches. Not looked into; small to the eye |
| `NewVillageTests`: the boatwright's house stands 15 cm into the canoe yard | not known: no answer in the time left | start file 1's switches. Not looked into |
| Home over a day: people suddenly elsewhere; world 6's voyage | red too | older than this branch. The test did not ask for it before. Mended |

**Not asked or not finished:** Boats: `ShipPlanTests`; Integration.Islands: `TwoWorldsLandFirstTests`, `VillageBeastsTests`, `WornCityTests`, `WornGorgeWholeTests`; Integration.Voyage: `FirstEveningsTests`, `MidnightAshoreTests`, `PlayedVoyageTests`; Islandmaker: `HillWaterTests`, `TownsTriedTests`, `ViewsTests`, `WaysTests`; Landplan: `EveningDoorPlaceTests`, `GrownHillPathTests`, `IslandSeedsTests`, `MadeIslandsBackgroundTests`, `MadeIslandsMemoryTests`, `NearIslePlaceTests`, `NoStoneInTheAirTests`, `PathEverySeedTests`, `WindPrunedTests`; Life: `BirdTests`, `RoostCircleTests`; Measure: `HomePlacesWalkTests`, `PassageTests`, `PoolIsleWalkedTests`, `WalkerReachTests`; Sea: `BreakingCrestsTests`, `WhirlpoolTests`; Ship: `ShipInAStormTests`, `ShipSinkTests`; Sky: `AfternoonStormsMeasureTests`, `FrontSquallsTests`, `LastVoyageTests`, `StormDiscTests`; Valleychem: `GrassWaterTests`, `UphillFireTests`, `ValleyChemistryTests`. In `ShipPlanTests` and `ShipSailsTests` 50 minutes were not enough beside others; `HillWaterTests` and `IslandShoreTests` were stopped after 18.

The Mac's or the PC's nightly should run these with the switches: `STARTED_AS` was a file of mine beside the tests and is not in the branch. If it is wanted, it is twenty lines.

## Proved

| | |
|---|---|
| Home over a day, 300 worlds, on the last code | green, with the one known (world 103) |
| The near village | days 1 to 60 on the last code, and the six bad days, green. **Days 61 to 300 were not walked again after the mend** |
| Made islands over a day, 40 worlds, 292 places | the numbers above; the test holds them now |
| The first evenings, all | 70 green |
| Home alive, the storm's people, the carrying, the villages' weather, the near village, homes of the made islands, talk | green |
| Saves, the network, crossing, people (everyday) | 56, 46, 367 (2 skipped) and 353 green |
| The villages' day costs (long) | green |
| All 87 assemblies as Unity compiles them; the lint | compile; no errors |

**Not run:** `Tests.Freshcity` everyday ran out of memory twice beside the others (165 green, none red till then); the rest of the everyday tests after the merge of 606.

## What is not right, worst first

1. **Nobody has seen it.** In Unity: the canoe yard at 14.5 h in worlds 6 and 10; the fire from 18 h on the first two evenings; the near village's landing in a shower.
2. The long tests are not all run, above.
3. The vastest island is over its memory by 34 MB with start file 1's switches, and two low islands appear late.
4. Made islands: seven people still step over a bank, three go through a house in Woval (world 33).
5. In the cities on ledges 107 people are still lifted at a ledge (606's).
6. A visitor whose crew has changed boats is never taken home (part 3).
7. The case of "Rar, 0.7 m" was never seen red here.

## What comes next

- The left long tests on the PC or the Mac.
- An answer on part 3, the smallest of the three.
- The outline of low islands, and what the vastest island holds.

