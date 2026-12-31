# What two friends could still meet on their first evening

Brief 592, 30 December 2026, branch `bugfix/two-friends-hunt`, on `bugfix/full-speed-hunt` (03d0a27d3). **No Unity was here and no two machines were joined.** Faults were found by reading, mended as rules with tests where a rule could be cut out, and compiled as Unity compiles. Nobody has seen any of it on a screen.

**In short.** All twelve rows the brief named are mended, and what lay loose on a risen hill. The hunt on found four more, the worst of them new: with the host out sailing, the hens and goats at home stood still for the friend who stayed. **Both friends need this very build:** what the network says has changed (22 to 23), and an older build is refused in plain words.

## Mended

"Half" means the rule has a test that fails without the mend, and its joining to the game is only compiled.

| Row | Commit | What a player saw | Tested |
|---|---|---|---|
| 1 | `a0fdcf9d` | Joined while one's own save still loaded: put where that save stood, alone | half |
| 2 | `91c358cd` | The host gone in the middle of a friend's talk: that villager stood rooted. Also joining in the middle of one's own talk, and the far towns' people (those only compiled) | yes |
| 3 | `9bccc780` | The same host joined again after one's own save: own ship's name and dress, own split mast, other islands | half |
| 4 | `c7f035f8` | A late friend saw the loose goat at her stake, and nobody fetched | yes |
| 5 | `5e098383` | One's own broken ice lay in the host's world | yes |
| 5 | `055d49f4` | A harpooned whale swam on for whoever came later; **struck by the friend, she swam on for the host always** | half |
| 6 | `2a07d32b` | World 5: a trade ship sailed through a place kept by hand | yes, worlds 1 to 6; only 5 failed before |
| 9 | `49106cba` | A city's day, a square of river, a dark place, a city's clothes: missing with no word. Now said once, tried again every ten seconds | river and dark place yes; day and clothes compiled |
| 10 | `fc2f7370` | "Sit down, all of you" lost by saving in between; the shore owed for the first job too | yes |
| 11 | `43964aba` | A save from before the storm: pay and ways measured from the new home | half |
| 13 | `8cf62fb6` | Hens saved as they ran sat down near the pole. The same when the host goes as they run | yes |
| 14 | `d8f712ed` | Shaken coconuts there twice after a load | yes |
| 16, hills | `3727043b` | A save from before the camp's lamp took it away; things lay under a risen hill | the two rules only; new, so nothing failed before |
| new | `95aab1b2` | Host about 300 m or more from the village: no hen or goat could be caught or led by the friend there, and no pole slipped | half |
| new | `4cdc3f40` | After a friend's game or an earlier save: a goat still loose, a line still trailed, the ship's mast still split, a struck whale still gone | the goat yes, the rest compiled |
| new | `793caf22` | The host gone, the villages knew nothing of the crew and said it all again | half |

`7262e278` raises the network's number and belongs to `055d49f4` and `793caf22`. `6671f737` is a test alone; it found everything right.

## What each piece tells a friend

From every message and shared value in `Net/NetWorld.cs`, `Net/NetBoat.cs` and `Faces/Shared.cs`, and who sends it.

- **Late:** does somebody who joins an hour later see it?
- **Host gone:** does it stay for the friend?
- **Given back:** is one's own world clean in the host's, and again after one's own save is opened?
- **Two worlds** marks what a test plays between two worlds in one process. The rest is read.

| Thing | At once | Late | Host gone | Given back |
|---|---|---|---|---|
| **The first evening's** | | | | |
| Hens of the first evening | yes, now with the host away too | yes, every 3 s | yes | yes. Two worlds |
| Goat led or let loose | yes | **mended** | yes | **mended**. Two worlds |
| Old dog: who he knows, what he fetches | yes | knows yes, a fetch under way no | yes | yes |
| Talk with a villager | yes | yes, every 3 s | **mended** | yes |
| What the villages have said | kept by the host | **mended**, every 5 to 20 s | **mended** | yes. Two worlds |
| Board, jobs, coins, gifts, stalls | yes | yes | yes | yes |
| Hot coal, beacon, long mast, nuts | yes | yes | yes | yes, nuts **mended** |
| Thrown, held and lying things, lamps, marks | yes | yes | yes | yes |
| Flax, resin, coconuts and finds taken | yes | yes | yes | yes |
| Sandcastles | yes | yes | yes | yes (not in a save, by design) |
| Raft's building, loom, canoe yard, village mast | yes | yes | yes | yes |
| Sea lion | yes | yes | yes | yes. Two worlds |
| **At sea** | | | | |
| Ship and rafts: sail, ropes, anchor, water, lashings | yes | yes | yes | yes |
| Ship's name, dress, split masts | yes | yes | yes | **mended** |
| Whose own raft is whose | **no** | **no** | **no** | yes |
| Trailed line | yes | yes, every 5 s | yes | **mended** |
| Worn and parted sheets | yes | yes, every few s | yes | yes |
| Wet, burnt and burning things | yes | yes, asked for on joining | yes | yes |
| Shores told, things half way | yes | yes | yes | yes. Two worlds |
| The chart | yes | yes | yes | yes |
| Broken ice | yes | yes | yes | **mended**. Two worlds |
| Struck whale | **mended** for a friend's harpoon | **mended** | yes | **mended**. Two worlds |
| Weather, hour, pace, the first squall | yes | yes | yes | yes |
| **Farther off** | | | | |
| Castle's bridges | yes | yes | yes | yes |
| City doors | yes | yes, every 5 s | yes | **no:** a door swung in one's own world stands so in the host's |
| Town's small goods and bells | yes | yes, asked for on joining | yes | yes |
| Far towns' gifts, chair, rope, baskets, bell, third note | yes | yes | yes | gifts, two worlds; the rest read |
| New home, people carried, song, great storm | yes | yes | yes | new home, two worlds; the rest read |
| Wings | yes | yes | yes | yes. Two worlds |
| Crab, goose egg or goat on another island | yes | what is held yes, an egg taken no | yes | not looked into |

## Not right, worst first

1. **None of it was seen.** The joinings marked "half" and "compiled" want two machines once: rows 1 and 3, the hens with the host away, and leaving a host then opening one's own save.
2. **Whose raft is whose** is not told. The host gone, the friend's machine goes by its own world's list, and the dock's bell could bring a raft that was the host's. Read, not seen.
3. **A city door swung in one's own world** stands so in the host's till its part of the day is over. Small. The module it needs is at its limit of lines.
4. **An egg taken** from another island's goose is still in the nest for a late friend. Small.
5. **A cave's things in an older save:** one with no floor within a metre under it would be put on the hill above.
6. **Row 15** was not in the brief and is as it was: an asks text whose shipyard stands in another city is given up whole.
7. Left to others by the brief: rows 7, 8 and 12.

## Proved

| | |
|---|---|
| Compiled as Unity does | all 87 assemblies, Editor, Windows and Mac |
| Whole suites, green | Net, Faces, Frame, Dark, Ice, Save, Life, Between, Betweenshown, Crossing, Asks, Goals, Castleinworld, Castleshown, Castletown, Far, Integration.Save, Integration.Voyage |
| Parts, green | Integration.Islands: talks, night, animals, hens, rivers, new home, landing, whoever is there, late friend, three cities. Integration.Everything: the clear sea. Islandmaker: talk, words, folk, lanes, sites, stems, cuts, spires. Landplan: the lift and the Evening Door |
| Tests seen to fail with the mend taken out | all but: row 16 and the hills (new rules), the hens with the host away (new rule), the two-world texts (nothing was wrong) |
| Lint | no errors |
| Not run | the rest of Integration.Islands, Integration.Everything, Islandmaker and Landplan; the suites of modules not touched; all that needs Unity |

## What comes next

1. The PC takes the commits in order and joins two machines once, by "for two people" and these four: join while a save at a great city loads; leave, open one's own save, join again; the host sails off at dusk while the friend catches the hens; the host quits in the middle of the friend's talk.
2. Telling whose raft is whose, with room made in the faces' module for it and for the doors.
