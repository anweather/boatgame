# Two friends in everything new

Brief 571, 30 December 2026, branch `bugfix/two-in-everything-new`, on `stack/play-full-speed` (89cc325ba taken in). Read from the code, and played by two machines in plain C# with 150 ms each way and messages lost or late between them.
**No Unity was here: nobody has seen any of this on two screens.** What only two PCs can answer is in [twenty-minutes.md](twenty-minutes.md).

**In short.** The land is the same for both, to the last bit, whoever comes near which island first. Ten things were wrong and are mended. The worst: a friend who had started the game another way was turned away with no button to start again in the host's world. Four small things are left.

"The host" is the one who keeps the world. "Worked out" means each machine gets it from the world's number and the clock both share, so nothing is sent.

## Thing by thing

| Thing | The same for both? | Both at once, and how late | Coming late, dropping out, the host's save | |
|---|---|---|---|---|
| **Rivers, brooks, worn hills, woods** | Worked out. Two machines met five islands in opposite order: 414,165 heights and 4,319 trees the same | Nothing to grab | Nothing to hear | right |
| **Castle town and castle island: the ground** | Worked out. Both made twice: the same place, the same ground | | | right |
| **Life before the cities, the cities' ground** | Worked out. A city's kept file did not say how its streets were laid, so a friend who started again could read the old one | | | **mended** |
| **Throwing, catching, handing over** | The host decides; each machine draws the flight by itself | One has it. Whoever lost sees it in the hand for some 0.3 s. A catch counts if the catcher saw it in reach, up to 1 s late | Late: all of it in seconds. Gone with it in the hand: it falls there. A save: in nobody's hand | right |
| **The same on an island the host is not at** | The host's machine has no ground there: a coconut fell through the hill to the sea and then lay 15 m from where the friend saw it land; a torch went out, a bucket was full | | | **mended** |
| **The old dog who fetches** | Each machine sent its own dog. With the host away from home, the friend's came back with an empty mouth | Now whoever threw it says so to all | Who joins while he walks sees the thing without the dog, once | **mended** |
| **The hot coal, the long mast** | The host decides | Both ends taken at once are both held | As throwing. The burning beacon and the laid mast are saved | right |
| **Leading marks** | Things like any other; the line on the chart is the crew's, by the host, and counts a friend's eyes too | One has it | Saved where they stand | right |
| **Castle town: drawbridges** | The host decides, told to all | Two at the bars turn faster. Letting a bridge down reached the other up to 5 s late, then it jumped; now some 0.15 s, or 0.3 s for a friend's own hand. After waiting for somebody to step off, it turned about; now it goes on | Late: within 5 s. Gone: it stops within 2 s. Saved | **mended** |
| **Castle town: people** | Worked out from the bridges too: 59,820 looks at somebody on two machines, none half a metre apart | They wait at the same bridge | The same at once | right |
| **Castle town: sheep, dogs, hens** | Worked out; each steps aside for whoever is near | | At once | right |
| **Castle island: lanterns, sounds, the bamboo, the gate** | By the clock. Nothing there is taken or turned. Petals and fish swim for each player | | | right |
| **Sea lion on the oars** | The host decides, told at each change and every 3 s | It goes for the louder one; one oar, one hand | Late: within 3 s. Saved | right |
| **The same when the host sails off** | It froze on the oars for good, and the friend beside it never got them | | It goes on as if the host were there | **mended** |
| **Sea lion and a thrown thing** | It took no notice of anything thrown, alone or together, once throwing was on | | | **mended** |
| **Dressed people of the nine cities** | Places and acts worked out; clothes are only a picture | | | right |
| **Villagers in the rain** | A friend who joined with another weather of their own had the villagers run in from another rain until the next morning | | The day is laid again by the host's weather | **mended** |
| **The three cities' goods, bells, rope, chair** | As in [two friends in the three cities](../../two-friends-in-the-cities.md); read again, their tests run again | The first hand on a loaf has it | Rope and chair saved, goods laid anew each morning | right |
| **First hour's words** | The host says who speaks to whom; who stands at the dock is worked out | Each hears their own | Each said once a game, saved | right |
| **Jobs that send you out, the chart held up** | The host decides, and sees a friend hold it up | | Told again every 8 s, saved | right |
| **The peg in the raft's rail** | The machine that runs the raft decides | One peg, last hand | At once, saved | right |
| **The crew's recording** (shapes the card needs, made ready ahead) | Each PC's own, shares nothing. I took "the crew's recording" to mean this one | | A friend may wait longer at the start; the host waits 90 s for them | unknown: two PCs |
| **Another start file or switch** | Refused in one sentence. With "1 The whole game" as host, the plain game and files 5 to 7 got no way to start again | | Every pair of the seven files and the plain game now gets the button, and lands in the host's world | **mended** |
| **Another build of one evening** | Same version, same network number, other land: let in, and one walks through a hill | | Refused in words, before joining | **mended** |

## What was mended, worst first

1, 3, 4, 5 and 10 have a test that I saw fail without the mend. The others are rules that were not there before, so their tests had nothing to fail against; what is only compiled is said.

1. The button "Start again like your friend's" for every start (`World/SameWorld`).
2. A build carries what it was made from, and another copy is refused (`Net/NetNumber`, `Editor/BuiltFromKept`). *The words are tested; the file is written only by a real build, which nobody has made.*
3. A throw lands on the hill (`Between/Shown/Plain/LandBetween`).
4. The bridge is told at once, and 5. goes on the way it went (`CastleTown/CastleBridges`, `CastleWindlass`).
6. The sea lion goes on without the host (`Play/SeaLionInPlay`). *The rule is tested, its joining to the game only compiled.*
7. It hears what was thrown (`Life/SeaLion/SeaLionLandings`). *The same.*
8. One dog (`City/Game/Animals/VillageBeastsFetch`). *The same.*
9. The villagers' day by the host's weather (`City/Game/DayAsked`). *The same.*
10. A city's kept file says how its streets lie (`IslandMaker/IslandsKept`).

The network's number is 22 now. A friend with yesterday's build is told so.

## What is not right, worst first

1. **None of it has been seen on two screens.** Throwing, bridges and sea lion have not run in Unity even for one.
2. **No sea lion comes to a raft on a far beach while the host is kilometres away.** Nothing is wrong to look at; the friend only misses it.
3. **Between a copy from the Editor and a build nothing is asked about the land.** It concerns only us.
4. A bucket of water puts out a torch for both, but only the host hears the hiss.
5. What was left in the three cities is still left: nobody answers a friend in the city above the clouds while the host has never been there.

## Proved

| | |
|---|---|
| Compiled as Unity does | all 87 assemblies, for the Editor, Windows and the Mac |
| Whole suites, green after the base was taken in | World, Net, Between, Betweenshown, Castletown, Castlelived, Castleinworld, Life, Faces, Save, Citykind, Wing, Integration.Everything |
| Parts of suites | the village's beasts and weather, the kept islands, the goods, the rope, the chair, the life before the city |
| Not run | the other suites, and all that needs Unity |
| New tests | `TwoAtTheBridgeTests`, `FarFromTheKeeperTests`, `TwoMachinesTests`, and one or more in seven older files |

No shader was touched.

## What comes next

1. The PC builds and tries `node tools/make/net.mjs <folder> 60`, then `version` and `world`. In the build's log a line `BUILD made from ...` must stand, and the file `built-from.txt` must lie in the build and not in the tree.
2. The user and a friend: [twenty minutes](twenty-minutes.md).
3. `read me.txt` of the play folder says a friend with another file "would walk through a hill". They are told now; the sentence can go.
