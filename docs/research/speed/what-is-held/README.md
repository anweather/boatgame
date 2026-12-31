# What the game holds in memory (brief 649)

**No Unity was here.** Plain memory was weighed by running the game's own code with start file 1's words, world 1, on four threads. Meshes were counted from the shapes the game makes. Pictures and buffers are the PC's own numbers of 16 December, from an older build. Nobody has seen this branch in the game.

## In short

1. **Both tests are green by holding less.** Home 274 MB where it held 313 (its line is 300 now; it had been raised to 320), the vastest island 173 where it held 240 (its line stays 200).
2. **What an island keeps while you are on it** fell more: home 124 to 75 MB, the castle town 152 to 114, the vastest island 220 to 140, the near village 76 to 53.
3. **Three hours past twelve islands:** the birds had kept every island they were asked about, whole, up to 64 of them. They forget those far behind now. A second voyage leaves 0.3 MB more than the first.
4. **Litter:** home by day throws away 17 KB a second where it was 42. Standing among people cost 44 KB a second more, which the old count did not see; that is all but gone.
5. **On the card nothing changed.** Its largest things are listed below; what would save most there changes a look a little, so it wants the user's yes.

Every island, home and city of the 60 kept fingerprints is the same to the bit.

## Who holds it, largest first

MB of plain memory. **Made**: at its most, before Unity has the meshes. **Stands**: what is left while you are there.

| Place | Made, before | Made, now | Stands, before | Stands, now |
|---|---|---|---|---|
| The vastest worn island | 307 | 253 | 220 | **140** |
| The castle town's island, with the seas round it | 157 | 143 | 152 | **114** |
| Home's island | 349 | 315 | 124 | **75** |
| The near village's island and village | 109 | 87 | 76 | **53** |

What stands, by system (weighed, so sure to a few MB):

| | Vastest | Castle | Home | Near village |
|---|---|---|---|---|
| the broken rock | 24 | 17 | 41 | 0 |
| its worked ground, for the grass and for heights | 25 | 0 | 0 | 0 |
| what the loose things near the eye ask of the ground | 25 | 19 | under 3 | 7 |
| its trees and plants, for feet and for the low ones laid as you walk | 22 | under 3 | 5 | 0 |
| heights, colours, what a hill hides | 27 | 9 | 9 | under 3 |
| the houses' shapes | none | not weighed | 38, let go when drawn | 40 |
| other islands of the sea, far off and near | 23 | 54 | 18 | under 1 |

- **At home also:** the great storm over home 49, only once it has begun.
- **Each worker's thread** takes 10 MB of scratch while an island is made. It is given back now; it used to stay. On a PC of 24 threads that was up to 240 MB.

**On the card:**

| | MB | How sure |
|---|---|---|
| the vastest island's ground, its rocks | 303, 43 | counted, all its shapes at every distance |
| home's rocks, its ground, its path's stones | 209, 66, 12 | counted |
| the castle island's ground, path's stones, rocks | 96, 69, 42 | counted; the town's houses are not in it |
| the 25 islands seen far off from home | 75 | counted |
| pictures, all together | 390 | the PC, 16 December, before the last weeks' pictures |
| buffers of the picture at 2560x1440 | 266 | the same |
| of the pictures, the sand one lands on | 34 | read in the code: six of 1024, not packed |
| the driver, as Unity counts it | 464 | the PC, 16 December |

**Not weighed:** the castle town's houses and people, the sounds, the great cities. Unity also sets heap aside and never gives it back: 702 MB for 125 in use that day. So what is made and thrown away at once counts too.

## What was held too long, and is let go

Nothing drawn is different. Each is a commit with its test.

| What | Saves | Why it was there |
|---|---|---|
| The rock's second look, waiting for its turn | 47 MB of the vastest island, 35 of home, until it has run | it kept all it was found from; it keeps a packed tenth |
| What that look works with | 30 to 44 MB here, 10 a thread | it was given back only when another island was made |
| The near village's shapes | 22 MB while it stands | the lists had room for twice as much, and what they were made from stayed |
| The birds' islands | 19 MB after three hours, and growing | each remembers its whole island |
| Worked ground's looks, once its mesh has them | 11 MB | nobody had let them go |
| The table of where no grass grows | 8 MB while the vastest island stands | whoever asks held the sums as well |
| A planting's grids, kept only where they say something; steepness once, not twice | 9 MB | half of an island's square is sea |

Home's drawn ground also goes a square at a time as it is handed over, some 60 MB sooner. That line is Unity's alone: compiled, never run.

An earlier report (567) says home's rock stays in memory wherever one is. It does not: it goes when home is dropped, 4.6 km off.

## Three hours past twelve islands

162 km from home's shore and back in fast time, 22 islands raised and let go by the game's own distances. MB of plain memory:

| Hour | 0 | ½ | 1 | 1½ | 2 | 2½ | 3 |
|---|---|---|---|---|---|---|---|
| before | 113 | 71 | 119 | 73 | 80 | 175 | 203 |
| now | 107 | 70 | 117 | 64 | 68 | 154 | **179** |
| islands standing | 2 | 1 | 0 | 0 | 0 | 3 | 3 |

- **The end is not lower than the start** because one more island stands beside home then (38 MB). With none standing it is 64 and 68.
- **What does stay from the way,** some 20 MB: each kind of plant met, kept once (10, and there is an end to the kinds), the seas laid out farther (4), the fog's looks (3, at most 5), the crew's chart (1½).
- Twice round three islands: 114.2 MB, then 114.5. That is a test now (`VoyageHeldTests`, long).
- What Unity holds on such a voyage is not in it.

## Litter

| KB a second | Before | Now |
|---|---|---|
| home by day, nobody close | 41.7 | **16.7** |
| two of a crew close to a whole village of people, the talk alone | 44 | **under 1** |
| the open sea | 0.8 | 0.8: nothing there to mend |

Mended: the talk's rounds, the bodies near, the singers. A raft on fire makes a few small things for each flame; the slow check names it, I did not count it.

## For the PC: one command

```
node tools/measure/held.mjs out/held --before <the fourth build's Boat.exe> --after <this branch's Boat.exe>
```

- **Both must be development builds,** or Unity gives no numbers. Up to twenty minutes a build.
- It goes to home, the near village, the castle town, the vastest worn island and home again, and ends with one table: C# in use and set aside, Unity, driver, pictures, buffers, meshes, sounds, what is held twice. The largest of each by name: `try.isle.memory.txt` in the folder.
- The places are typed in from the code and were never flown to. If one says "does NOT stand near", its line in `tools/measure/land/tries/held.isle.txt` wants another spot.
- **Then walk three minutes:** home's ground and grass from the beach to the wood, a lived-in island's yards, the near village in and out of its houses. A thing let go too soon would be missing or have no colour.
- Without Unity: `tools/start-weight/README.md`.

## Proved

- The 60 kept fingerprints: 20 homes, 20 near isles, 20 cities.
- Tests of what was touched: islands raised, big, planted, read from their files, how quickly a start is made; birds and fish (184); fog; people (372); talk, songs, animals, the near village.
- All 88 assemblies compile as Unity does it; the lint has no errors.
- All of the islands' plan (`Tests.Landplan`, 983 of 991; 5 are not run).
- **Red, and red the same way before this branch** (run there too, with the same wrong values): one plant of the jungle island 537591792 inside the rock; and three tests that hold seed 1's islands to a kept print
  (`SeedOneMakesTheKeptIslands` and the two of `TwoWorlds...`): the fourth play build gives another print than the one kept, and nobody has said yet whether that is meant.
- **Not run:** the other long tests, and the made islands' and the cities' projects whole.

## What is not right

1. Never run in Unity. The raising steps' own lines are the ones to watch.
2. The card is as full as it was. For a card with 8 GB the numbers above say nothing is near that, but only the PC can say it of the whole.
3. The castle town's houses and people were not weighed.
4. The vastest island still keeps 25 MB of its ground worked out for whoever asks, and 25 for its worked ground.

## What comes next

1. The PC's command.
2. With the user's yes, for a look changes by a hair: the landing sand packed (34 MB to 8), a rock's corner in a third of the room (about 130 of home's 209 MB on the card).
3. The great storm over home, 49 MB: its shapes let go once drawn, as the village's are.
4. The castle town weighed as the near village was: the same two faults may be there.
