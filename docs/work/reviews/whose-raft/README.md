# Whose raft is whose, and an evening played between two worlds

Brief 603, 30 December 2026, branch `bugfix/whose-raft`, on `bugfix/two-friends-hunt` (641ce223). **No Unity was here and no two machines were joined.** The rules are tested; what joins them to the game is compiled as Unity compiles, and nobody has seen it on a screen.

**In short.** All seven points of the brief are mended. A friend's evening from five o'clock to half past ten, with the host leaving in between and joining the friend afterwards, was played between two worlds in one process and compared at 22 moments: **one difference is left that is not meant, and it lasts five seconds at most.** Both friends need this very build (the network's number is 24).

## Mended

"Half" means the rule has a test and its joining to the game is only compiled.

| Point | Commit | What a player sees now | Tested |
|---|---|---|---|
| 1, whose raft | `48af3944` | Everybody's machine knows whose raft is whose, a late friend's too, and still when the host is gone. The dock's bell brings the raft of whoever rings it, never another's | half |
| 2, city doors | `b3a798a9` | A door swung in one's own world is not open in the host's, nor the host's in one's own | half |
| 3, an egg | `48af3944` | An egg taken on another island is gone for a late friend, for one who was far away then, and for whoever comes back to that island | half |
| 3, crab and goat | `48af3944` | Looked into, two faults. A goat let go far off stood at home at once for whoever came to the island more than a minute later; now she walks back for all. The host gone, the goat in the friend's own hand counted as the host's | half |
| 4, the dog | `cd8ab5fb` | Whoever joins in the middle of a fetch sees him where everybody sees him; one from one's own world is over | half |
| 5, a cave's things | `c76f5b47` | A thing in a cave stays there however deep the floor lies under it | the rule only; what the rays meet in a real cave is not tried |
| 6, the shipyard | `67198898` | The coins and jobs are read, and this world's yard has what was paid at the other | yes |
| 7, room | `b3a798a9` | Nothing. The city doors are a small module of their own, `Boat.Doors`; the faces went from 1,700 lines, their limit, to 1,615 | yes |

## Three things that now go otherwise

1. **The bell.** Who already had a raft got a second one by ringing. Now their own comes, from wherever it was left. With somebody aboard, or made fast to another boat, it does not come and the bell sounds flat.
2. **Eggs.** A nest was full again as soon as one had been 900 m away. Now what was taken stays taken until a save is opened; no save has it, as before.
3. **A world with no shipyard** passes the yard by. What was paid there is lost at the next save.

## The evening

`EveningOfTwoWorldsTests` in the slow set (6 seconds), with `TwoWorlds.cs`. All it said is in [`the-evening.txt`](the-evening.txt). Each has a world of their own behind them: another raft, other coins, shores, doors, an egg, a loose goat.

| Clock | What they do | Afterwards |
|---|---|---|
| 16:47 | The friend joins and lays a hand on the dog | the same |
| 17:17 | The friend takes a coconut and throws it | the same |
| 18:02 | Both talk, each with somebody else | **what the village has said is up to 5 s late** |
| 18:56 | Each takes a job; the friend is paid for theirs | the same |
| 19:55 | Both ring the bell and cast off | the same |
| 20:00 | The friend swims ashore, their coins on the beach; the host picks some up | the same |
| 20:30 | The friend lands on the near island and takes an egg; both swing a door | the same |
| 21:01 | The hens run; each catches one, the friend puts one on the pole | the same |
| 21:33 | The host leaves with a hen in the arms | that hen sits on the ground for the friend, as meant |
| to 21:59 | Alone, the friend rings the bell, takes a job, an egg, a door | the host's raft is still the host's |
| 21:59 | The host joins the friend in the middle of the dog's fetch | the same |
| the end | Each opens their own save | each has their own, and nothing of the other's |

**The five seconds:** the host tells every five seconds what the villages have said. If the host goes within them, that villager may say one thing twice.

**Compared after each step:** every animal and person and where they are, who talks with whom, who holds what, the hens' evening, the board with its jobs and purses, the shores, the chart, the rafts' owners, the doors, the eggs, the loose things.

**Not in it,** because it lives in Unity alone: building the first raft, sailing and the boats' own places, the ship, weather, torches and lamps, sandcastles, the sails and lines. The swim is only a place and coins on a beach. The island's animals are the list of what was taken, not the animals. **What joins the rules to Unity is written over again in `TwoWorlds.cs`,** so a fault in the real joining would not show here.

**Seen on the way:** in world 1 the old dog hardly ever goes after what is thrown between about two in the afternoon and a quarter to ten (his first day, read every quarter of an hour). He goes only if he would lie there for another minute, and a game's hour is 50 seconds. Two friends who throw him something on their first evening see him stay where he is. Not touched.

## Not right, worst first

1. **None of it was seen,** and rows 1 to 4 want two machines once.
2. **The bell with a raft in sight:** the raft goes from where it lay to the berth in one moment. If a friend stands beside it, they see it vanish.
3. **The host opens an earlier save while the friend is there:** the friend's doors stay as they were swung until that part of the day is over. Read, not mended.
4. **The friend's machine keeps no save of the host's world,** as before. The host's save has both rafts with their owners; the friend, going on alone, has theirs until they stop playing.
5. **A door, an egg or a raft's owner with three or four players** was not played; the rules do not count players.

## Proved

| | |
|---|---|
| Compiled as Unity does | all 88 assemblies, Editor, Windows and Mac |
| Whole suites, green | Asks, Between, Betweenshown, Boats, Castlelived, Chart, Crossing, Doors, Faces, Games, Goals, Ice, Kit, Leaves, Life, Materials, Net, Patches, Paths, Save, Wing, Integration.Sailing, Integration.Save, Integration.Voyage |
| Parts, green | Integration.Islands: the evening, the late friend, hens, village animals, both villages' talks, whoever is there, landings. Islandmaker: the hollow ways, doors. Landplan: the lift |
| One red, not ours | World: `SameWorldTests.WhoeverStartedAnotherFile...` fails on Linux at 641ce223 too |
| The evening fails with a mend taken out | tried with the doors, the rafts, the dog's fetch and the eggs |
| Lint | no errors |
| Not run to the end | Landplan and Sky (stopped for time, nothing red seen), the rest of Integration.Islands and Islandmaker, Integration.Everything, the other slow tests, all that needs Unity |

## What comes next

1. The PC joins two machines once: both ring the bell, the host quits, the friend rings again; the friend joins while the dog runs with something in his mouth; one takes an egg on another island while the other is away, who then goes there; a door swung in one's own city before joining.
2. The curator takes in the new module `Boat.Doors` (`tools/work/modules.txt`, `docs/design/MODULES.md`).
3. If the dog should play in the evening, he needs less than a minute left to lie there, or a longer lie at dusk.
