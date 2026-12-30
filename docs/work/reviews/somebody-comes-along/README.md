# Somebody comes along on the raft

Brief 588, 30 December 2026, branch `feature/somebody-comes-along`, on `feature/three-hours`. Behind `-somebody-comes`, off. **Nobody has seen it in Unity and nobody has played it.** The rule is tested, the bodies are pictured
on the game's own raft by the bench, and a program walked three hours with ten crews.

**In short.** A child of the near village asks to come, then an old one of home. They sit on the raft, point at what lies ahead, want the rudder, fall in and laugh, and run up the beach to whoever they came for.
**A crew that says yes whenever they ask** has 465 empty minutes at sea instead of 809, over ten crews; its longest empty stretch falls from 11 to 21 minutes to 4 to 7 in seven crews of ten. **A crew that takes them only when it is going there anyway gains little:** that is one or two passages in ten.

![The longest stretch at sea with nothing new, ten crews](1-before-and-after.png)

## Who

| | Keo, seven | The old net-mender |
|---|---|---|
| Lives | in the near village, not at home as the brief has it | at home |
| Wants to see | the uncle at home, the fisher who sings | the brother in the near village, who turns the rope maker's wheel |
| Asks | on the near village's beach, as soon as the crew lands there | on home's dock, once Keo has been across |
| Talks | begins with "No" and says "Yes" once, at the sight of the island | has told of a whale for forty years. The brother says it was a log |
| Met with | *"You? Over all that? Come here, you have got longer!"* | *"You are late. ...It was a log."* |

They ask, once more after a while, and go back to their day. Nobody is cross, and they ask again another day. **A raised hand towards them is the yes**, or a hand held out. From the next day on they ask to be taken home.

## On the raft

![Keo points at a rock, one of the crew steers](2-she-points.jpg)

- **Their place** is on the port side behind the oar: the sail, both oars, the rudder and the cross beams stay free. If something lies there they take the freest place left.
- **They point only at what is there:** rocks, seals, gulls, masts, trade ships, islands. Never at what one of you has already looked at.
- **They speak seldom.** After a word there is quiet for about three minutes; a sight may break it after two. What comes sooner is pointed at in silence. No line twice in a voyage; 141 lines in all.
- **The rest is the weather's:** they get up when it is calm, hold on when she rolls, are sick after a long swell, cold in rain, quiet or asleep at night.

**How far the raft tilts was measured,** by sailing the game's own raft in the game's own water. My first guess would have made the child sick on an ordinary day.

| Sea | Tilts, middle | Most in 100 s | What they do |
|---|---|---|---|
| 1 to 2 | 3 to 4 degrees | 17 | get up now and then |
| 3 to 4 | 5 to 7 | 24 | mostly sit |
| 5 | 7 | 40 | are sick after a few minutes, hold on now and then |
| 6 | 8 | 46 | hold on, or are sick |

## What two friends do

![The child has the rudder, the friend leans back](3-a-hand-on-the-rudder.jpg)

- **The rudder.** Once Keo has asked, the child sits down across from whoever steers and lays a hand on the bar. **Let go, and the child has it alone,** and steers for what it last pointed at, close past it. Close your hand on it and it is yours again. When the sea gets up the child gives it back.
- **A gust.** Whoever is standing when she is thrown falls in, unless one of you with free hands is beside them.
- **What they say of the other.** Each of you hears something else, and only you can read it. *"The other one was right in the sea. I counted. No, don't say I counted."*

![In a gust somebody sits by the child](4-holds-on.jpg)

**How a voyage can end,** each with a test:

| What happens | What comes of it |
|---|---|
| Falls in | takes hold of the raft as she goes by; hauled in by a hand held out, or climbs up alone after a quarter of a minute |
| The raft capsizes | hangs on her until she is upright |
| The raft is lost, or everybody leaves her | ashore again at the nearer of the two villages |
| Another shore | stays aboard and says so once |
| The crew turns back | goes ashore where they came from |
| A friend joins or leaves | nothing changes |
| A save opened at any second | nobody is in the water or half way up a beach |
| Home's village sails away | whoever was visiting is with their own |

## Before and after

The same ten crews as brief 581, with `-three-hours`. **What lies on the way counts this time,** in all three columns: each rock, shoal, mast or sail once.

| | Before | Taken along when bound that way | Taken along whenever they ask |
|---|---|---|---|
| Longest stretch, middle passage | 6.6 min | with them 4.1, without 6.3 | with them **3.3**, without 3.9 |
| Longest stretch, worst passage | 21.4 | with them 5.4, without 24.9 | with them **7.1**, without 21.4 |
| Empty minutes at sea, ten crews | 809 of 1,156 | 733 of 1,127 | **465 of 1,134** |
| Passages with somebody along | 0 of 97 | 16 of 97 | 73 of 98 |

"Empty" is every stretch of three minutes and more. The worst left, world 2, is a crew that sails after dark, when nobody asks.

- **It counts their lines as new,** and I wrote the lines. That they fill the time is measured; that they are good company is not.
- What each curious crew hears, minute by minute: [world 1](strips/world-1.txt), [2](strips/world-2.txt), [3](strips/world-3.txt), [4](strips/world-4.txt), [5](strips/world-5.txt).

## Right, not right, next

- **Right:** 44 new test cases (the rule, the words, the bodies, the seats against the raft's own measures). The lint has no errors and all 87 assemblies compile as Unity would. The wide run fails one ordinary test, about the ground of a great city's
  island, which fails on `feature/three-hours` too. `Tests.Integration.Everything` and `Tests.Integration.Sailing` pass. `Tests.Integration.Islands` does not fit in 15 GB as one run (it stops part way, out of memory), so it was run a few classes at a time: 1,734 tests pass. Two of the tools' tests name old files that are gone, none of this branch's.
- **The long tests were run only in part:** those in the islands' classes from A to `SlipDaysTests`, which pass, and some after it. One of those fails, the whole voyage by a crew alone in world 2 (somebody aboard is 0.7 m from where they stood as the crossing takes them), and it fails the same way on `feature/three-hours`.
- **Not right, worst first:**
  1. **Never seen in Unity,** nor by two machines. A friend gets where they are and what they say as one short text; that is tested only as text.
  2. **Only the crew's first raft.** Nobody comes along on a friend's own raft, the canoe or the ship.
  3. **A hand raised to Keo may also be answered by a villager standing by,** for the village's talk does not know of it.
  4. **The meeting is plain:** they run up, stop a step away, hop or nod, and the other looks at them. No embrace.
  5. They stand still in the water with their arms out; there is no swimming move for villagers.
  6. The walk knows rain only in a storm, and never lands them on another shore; the tests do.
  7. Nobody asks after twenty past six in the evening, and crews often sail then.
- **Next:** the PC lands at the near village by day with `-somebody-comes -three-hours -first-hour -sea-on-the-way`, two players (the row is in `docs/work/in-play-list.md`; the Debug page can put either of the two on the raft at once). Then a third who asks, for a shore that is neither village: the walk says it is the other passages that are empty.

To do it again: `three-hours sky <folder> <world> 0 28`, `three-hours tilt <folder>`, `three-hours walk <folder> <world> cts|ctp|ctpy` (`b` for the easily bored). Pictures: `node tools/kit-bench/raft.mjs docs/work/reviews/somebody-comes-along/views.json <folder>`.
