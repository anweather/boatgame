# A fault hunt over everything switched on together

Brief 587, 30 December 2026, branch `bugfix/full-speed-hunt`, on `stack/play-full-speed-2` (645f8d8c5). **No Unity was here.** Faults were found by reading the pieces side by side, by tests with every switch of start file 1 on, and by the scripted crew of the first hour. Nobody has seen any of it on a screen.

**In short.** Nothing found stops the game or spoils a save file. Eleven faults are mended, each a commit of its own. The worst a player would have met: a hen of the first evening, in the arms when the game was saved, clung to them for good. About twenty more are described below, worst first.

## Mended, worst first

| Commit | What a player saw | Between | Test that failed before |
|---|---|---|---|
| `8c18da38e` | Saved with a hen in the arms: she could never be put down. The host gone: the friend had the host's hen or goat in the arms and could not let go. A friend gone: their goat stood frozen in the village till midnight. A friend who came kept the loose hens of their own world. The pole slipped while one of its hens was being carried | first evening, save, two friends, village animals | six |
| `30d3a849f` | Loaded a save while being washed up: washed off to another beach out of the loaded game, half the purse on the sand, three hours later | save, washing up (older) | none reaches it; compiled |
| `204c17403` | An older save made ashore on a hill that has risen since: one stood under it | save, worn hills | the rule; its joining compiled |
| `bf91c20c6` | Saved while the sea lion ate a fish: after a restart it could eat a torch, a pole or whatever had that number now | sea lion, save | yes |
| `022e561bc` | Went on with one's own save and joined at once: when the host left, one's own told shores, bridges, sea lion or hens were laid over their world | save, two friends | the rule is new; its joining compiled |
| `6912b1fb0` | A cask, a mast or a seal rock "half way" could lie inside a castle's island, the Valley Island or the spires, where nobody finds it | half way, castles, valley | worlds 1 and 6 |
| `e2c9cff5b` | After any load the camp's lamp shone on a hen and she took no notice of it | first lamp, first evening, save | none reaches it; compiled |
| `151a88d8e` | Quitting and starting in the other village counted as landing there again, so its third-landing gift came without sailing; an earlier save opened in one sitting lost a landing | raft's gifts, save | yes |
| `8e86a0dfa` | The host gone just after the first squall: the friend got a second one, and could lose the mast | first crossing, two friends | none reaches it; compiled |
| `6fd9cf986` | Looking about on the castle island made litter for the game to sweep up, by estimate 15 to 20 MB a second | castle island | yes, by counting |
| `9e85e6f09` | An island that could not be made said nothing in the log; one that failed as it was raised wrote there at every frame | rivers, brooks, worn rock | the first half |

`61932cc78` only puts a list in the order its own check asks for. `151a88d8e` wants it first; every other commit can be taken alone, though `e2c9cff5b` comes after `8c18da38e`.

## Not mended, worst first

"Read" means followed through the code from end to end, never seen in play.

| | What happens | How to see it | Where |
|---|---|---|---|
| 1 | **A save still loading when a join goes through goes on loading in the host's world:** the friend may be put where their own save stood, alone, and the host's broken ice is replaced. The path is read, its timing is a guess | "Start again like your friend's" with a save at a great city | `Menu/PauseMenuLoad.cs`, `Loading`; `PauseMenuTogether.cs` has no guard |
| 2 | **The host goes in the middle of a friend's talk: that villager stands rooted** till the friend talks to them again, or midnight. Read | Friend talks, host quits | `City/Game/TalkShown.cs`: a talk ends only by a message |
| 3 | **Rejoining the same host after one's own save:** the ship keeps the friend's own name and dress till the host's changes. If the two worlds have other seeds, the friend stays on other islands. Read; the second needs somebody to have sailed in to a city of another seed | Join, leave, load, join again | `Net/NetBoat.cs` `storyShown`, `splitShown`; `Net/NetWorld.cs` `islandsFollowed` |
| 4 | **A friend who comes late does not learn that a goat was let loose before.** The host sees her in the garden and the old man fetching her, the friend sees her at her stake. (One held in the hand is told again now.) Read | Host frees a goat, then the friend joins | `City/Game/Animals/BeastsDrawn.cs` |
| 5 | **The friend's own broken ice stays in the host's world,** and a harpooned whale is told once only. Read | Break the ice wall alone, then join | `Ice/IceBreaks.cs` `Merge`; `Life/Whales/Whales.cs` |
| 6 | **In world 5 one trade ship's lane crosses a place kept by hand, by up to 607 m.** Lanes keep off the older islands only. One lane in worlds 1 to 6. I did not mend it: asking for the castles there would plan a whole castle on the way to the first island | World 5, follow the lane | `IslandMaker/WorldSites.cs` `LayWays`, called with `HandMade` |
| 7 | **The job and the told shore still point two ways.** World 1, minutes 51 to 157: four trips to one empty jungle shore at 89 degrees for flax, while home tells of 188 all along. The first-hour mend holds only for the first trip | [played](played/world-1-three-hours.txt), minutes 51, 103, 130 | 581 has the three hours |
| 8 | **The castle town sorts all its squares at every frame** while its island stands, also from 4 km. By estimate 1.5 to 4 MB of litter a second | The log's count of squares, a profile | `CastleTown/InWorld/CastleTownInWorld.cs` `Hang`; left to 582 |
| 9 | Some failures are never said, and the thing is then just missing: a great city's day (its people freeze, and it is tried anew nearly every frame), a square of river, a dark place, a city's clothes. No input that fails was found | none known | `City/Game/CityPeopleFace.cs`, `Land/RiverNear.cs`, `Dark/DarkPlaces.cs`, `City/Scene/CityFolkDrawn.cs` |
| 10 | "Sit down, all of you" is not said if the game was saved between taking the job and hearing it | Take the parcel, save, restart | `Talk/HowTimePasses.cs` `bound`, `Talk/TalkRound.cs` `owed` |
| 11 | Loaded back from the new home to before the storm: pay and ways are measured from the new home till a restart. Read, rare | | `Asks/HomeSea.cs` `MovesTo` |
| 12 | A thrown thing asks the sea's height at every frame, wherever it lies, for each loose thing. Small | A profile at home | `Between/Shown/LooseDoes.cs` `Kept` |
| 13 | Saved as the hens run from the pole: each sits down where her stretch ends, near the pole. Small | Save in the first seconds | `HensOut.ways` is not in the save |
| 14 | The coconuts shaken down with the long mast are there twice after a load | Shake, save, load | `Between/BetweenSaid.cs` skips what lies at home |
| 15 | An asks text whose shipyard stands in another city is given up whole: no coins, no jobs. The great cities' layout is the same in 0.0.14, the first build and this one, so it should not happen now | Change the cities' order | `Asks/AsksSaved.cs`, `case "yard"` |
| 16 | A save older than 0.0.14, from before the camp's lamp, takes the lamp away | | `Land/LooseThingsShared.cs` `Load` |

## The pairs

| Thing both want | Pieces | Found |
|---|---|---|
| The first evening | hens, who stands at the dock, the board, going to bed | right: other people do each. In worlds 1 to 6 all came home |
| The last hour of the day | hens, first day that waits, slow sun, sitting | right: all go by one clock |
| Who stands where | hens' owner, fishers at the dock, talk | right |
| What people say | first hour, told shores, asks | wrong: 7 and 10 |
| What a hand holds | hens, village animals, lamps, throwing, sea lion | wrong, mended; 4 is left |
| The raft | sea lion's oars, rail peg, marks, sand | right; the lion's meal mended |
| The save | every piece with a text of its own | wrong in seven places, six mended or in part; 13 and 14 left |
| A friend | the same pieces | wrong, five mended; 1 to 5 left |
| The open sea | half way, on the way, lanes, whales, castles, valley | half way mended; lane 6 left |
| The ground | worn hills, old saves | mended for the player. **What lay loose on such a hill, and a friend put back there, are not lifted** |
| Sounds | castles, hoop, hens, sea lion | read only for a clock that goes back: right |

Also read and found right: drawbridges and windlass, leading marks, the coal and the mast, the chart, jobs that send you out, the first day's wait, sea on the way. No list, mesh or texture was found that grows over three hours.

## Played by script

By `core/Experiments/FirstHour`, two players, with the first hour's mends and the hens. **It knows home, the sea, the talk, the asks and the hens, not the castles, throwing or the sea lion.**

- [World 1, three hours](played/world-1-three-hours.txt): goes through; from the second hour on, 10 to 14 minutes at a time with nothing new.
- Worlds [2](played/world-2.txt), [3](played/world-3.txt), [4](played/world-4.txt), [5](played/world-5.txt), [6](played/world-6.txt), the first hour: first landing, hens and the other village in each. Worlds 2 and 3 also alone.

**Saved and opened again:** in the middle of the hens and of the sea lion's meal, by test; the raft at sea, the towns and the castle town by reading only.

## Older saves

- **The first build (50) and 0.0.14 (46):** they open. Each has a field for all it knew, what is new begins empty, and the old file is kept beside the new one at the first save. I read the differences between the versions; **no real save file of either was at hand,** the oldest real one tested is 0.0.13's.
- The other way round, this build's save (51) is refused by both in plain words.
- The read me's advice stands: begin anew. Things left on a hill that changed may lie under it.

## Proved

| | |
|---|---|
| Compiled as Unity does | all 87 assemblies, for the Editor, Windows and the Mac |
| Whole suites | Asks, Life, Save, Crossing, Castleshown, Integration.Save, Faces: green |
| Whole, before the mends | Integration.Voyage: green, not run again |
| Parts | the hens and the village's animals (97), the made islands let go, the lift of old saves, half way and the rocks on the way |
| Each new test | seen to fail with its mend taken out, but for the one of `022e561bc`, whose rule is new |
| Lint | no errors |
| Not run | the other suites, and all that needs Unity |

## What comes next

1. 577 or the PC takes the commits; four want one look each, for all or half of them is only compiled: load while washed up, the camp's lamp and a hen after a load, the host leaving after the squall, joining right after going on.
2. Then 1 and 2 of the list, which two friends could meet on their first evening.
3. Left to others by their brief: villages (574), people in the rain (578), three hours (581), slow places (582).
