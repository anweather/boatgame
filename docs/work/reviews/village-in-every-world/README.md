# Home's village stands well in every world (brief 574, 30 December 2026)

Branch `bugfix/village-in-every-world`, from `stack/clean-modules` (`5395afddb`). **No Unity was here: nobody has seen this in the game.** It compiles as Unity compiles it.

**In short.** Worlds 115, 168 and 200 are right, and so are most that nobody had looked at: something was wrong in **235 of 300 worlds, now in 29**, and none is newly wrong.
Nobody stands in a wall, sits in the air or lacks a bed in any of the 300. The nine cities were sound already.

![Two villages from above, before and now](two-villages-before-and-now.jpg)

## 1. The cause the three share

Since `53d4b24dd` (the brief has its last letter wrong) a house on bad ground is moved. What people and animals do round the houses was not asked: their places are pinned to where world 1's houses stand.

- **200:** the fishers' long house had moved onto Net Lane, where they hang fish and mats. Four people stood in it, not two.
- **115 and 168:** the old couple's house had moved with its stone terrace. The cat's and the hens' ways are found on squares of 25 cm, and a straight line between two squares may clip a terrace's corner.

So a house now moves onto nobody's place, and an animal's way that goes through a step is looked for again round it.

## 2. 300 worlds, every half hour of a day

People, seats, beds, what they hold, every way walked by people and animals. Worlds with the fault, and how often:

| what is wrong | before | now | the mend |
|---|---|---|---|
| walks straight over a terrace's stone face, 0.7 m or more, where no steps are | 160 (291) | **23** (30) | led round by the steps or the wall's end |
| the old couple's bench in the air or over an edge | 87 (132) | 0 | on level ground by their house, and they and the goat with it |
| sits or stands off the ground (the same bench) | 74 (109) | 0 | the same |
| a late walk home goes through a neighbour's wall, or jumps to the door | 71 (78) | 0 | a way found round the houses, to the foot of one's own stairs |
| the ground stands up through a house's floor, up to 1.8 m (world 37) | 45 (45) | **5** (5) | the ground under the walk-in hut is cut level |
| no bed, or a bed under the ground | 41 (52) | 0 | a mat is laid wherever on the floor it fits |
| stands in a wall | 10 (17) | 0 | no house on anybody's place |
| holds a thing into a wall | 6 (11) | 0 | the same |
| the dog brushes through the dock's landward step | 5 (5) | **3** (3) | |
| an animal through a terrace's corner | 4 (5) | 0 | |
| wades beside the dock | 1 (3) | **1** (3) | world 89, known since #1784 |
| **worlds with anything wrong** | **235** | **29** | |

**The old test looked away** from anybody within a step of a terrace, and took a neighbour's floor for one's own. That is why it named three worlds.

**Did the right worlds stay the same?** Of 65, 62 are the same to the last figure. In 14, 62 and 221 only the cat's way down to a roof is new: it cut a terrace's corner in the air. Houses moved in 14 worlds, each of which had something wrong.

**World 1:** houses, ways, plants and beds are the same to the bit. **One thing is new:** on some evenings the old fisher Sano walked home into the net-mender's wall and then jumped 3 m to his own door. Now he walks to his stairs.

## 3. The made islands and the nine cities

| | looked at | in a wall | in the water | off the ground |
|---|---|---|---|---|
| nine cities, one of each kind, every half hour | 2,655 people | 0 | 1: a woman sitting at 17.5 h beside the walkway of the hulks (Magoth, world 1) | not asked: they are drawn on the ground |
| made islands' places, one island of each kind, worlds 1 to 6 | 48 places | 0 | 0 | see below |

- **Mended:** whoever mended nets on a made island sat half a metre down in the earth (28 people in 13 places). They sit on the ground now, as home's fisher does, twisting cord.
- **Left:** a bench 0.5 to 0.7 m over the ground in 2 places (Ripas, world 3; Samu, world 4). 85 walks in 17 places are 0.5 to 1.2 m off the ground for a step, where a yard ends in a bank. Home's rule for it (`HomeTerraces`) knows only home's terraces.
- No animal of theirs is wrong anywhere.

## 4. The red tests

| test | at fault | now |
|---|---|---|
| `FewStreetsSeeNoLandmark...(1, "cliff")` | **the world.** The planner stopped one landmark short: a fourth takes the blind looks from 18 to 14 in 100, but was refused for helping 10 looks where its rule asks 10.2 | green. One rope lift house more in world 1's cliff city; a landmark that reaches the aim is laid, however little it adds |
| `TonosMarketTerraces...` | **the measure.** 29 m of Wovak Lane run along the terrace's own edge, where the ground falls from 12 to 8 m. No house can stand there | green: 82 in 100 where 80 are asked, those metres left out like the stalls' |
| tools: every page's rules can be turned today | the test: the page of challenges for two brings its own rules' files | green |
| tools: the page's cloud shaders; five page files without shaders | | mended by `bugfix/five-red-tools-tests`, not merged here |

`#1794` says today's planner gets no more mending. The cliff city's mend is one line in `CityLandmarks`; if that ruling holds, take the line out and give this case 0.2.

**Round 31's cloud shaders:** `chore/round-31-cloud-shaders`, one commit on `batch/mac-round-31`, its 14 tests green. `clouds.mjs` must be run once more with `shaders` after a run that changes the light: the shaders carry numbers of the light, which the first run writes after them.

## Proved

| | |
|---|---|
| `VillageOverADayTests`, 300 worlds | the table above |
| Nobody in the sea or a wall, 200 worlds (the brief's test) | green. World 126, known wrong before, is right and off its list |
| `Tests.Integration.Starts`, everyday | 6 green |
| `Tests.Integration.Islands`: all of home, its animals, nights, storms, talk, guests, the near and the new village, everybody aboard, the made islands' homes | green, over 900 |
| All 81 assemblies as Unity compiles them; the lint | compile; no errors |
| The home village whole, and the rest of a start laid, 200 worlds each | 2 long tests, green |

**Not run:** the rest of the core's everyday set, the other long tests of the city planner, and what a frame or a start costs. An animal's way is looked at once more after it is found, and a village's terraces get a grid the first time somebody would walk over one. Both happen on the worker that lays the day.

## What is not right, worst first

1. 23 worlds where one or two people still go up or down a terrace's face for one step: 9 37 57 61 85 86 103 123 142 146 147 156 168 181 199 208 214 236 242 249 284 296 298.
2. The ground still stands in the walk-in hut in worlds 40, 123 (0.7 m) and 280: a neighbour's terrace reaches into it and that house found no better place. In 85 and 89 it is 5 cm, in the net-mender's.
3. World 89's three who wade; the dog in 128, 173 and 180.
4. In a storm whoever would be late by the steps still takes the wall.

## What comes next

- In Unity, world 200 at Net Lane by day, world 2 at the old couple's bench, world 37 in the walk-in hut.
- The made islands' banks: home's rule given their terraces.
