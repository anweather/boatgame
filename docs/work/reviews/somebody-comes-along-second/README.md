# Somebody comes along, the second round: a third who asks, and hands in the water

Brief 599, 30 December 2026, branch `feature/somebody-comes-along-second`, on `feature/somebody-comes-along`. Behind `-somebody-comes`, off. **Nobody has seen it in Unity and nobody has played it.** The rule and the bodies are tested,
the new moves are pictured by the bench, and a program walked three hours with ten crews.

**In short.** Home's weaver asks to come to a shore the crew was told of, does there what they came for, and sails home again. A crew that takes somebody only when it is going there anyway now has company in **53 passages of 95, before 16 of 97**,
and every one of the ten crews in at least one of three. Its empty minutes at sea fall from 809 to 506.

## The weaver

Nek, who weaves at home, the old lore keeper's child, long grown. Names every colour exactly and believes nobody else's. They ask on home's dock for one of the shores home has told of and the crew has not walked:

| They want to | They say, for example | There |
|---|---|---|
| fetch something | *"There are thorns on the red one as long as a finger. Those are needles, if one asks nicely."* | *"Ouch. ...Yes. That is a needle."* |
| see whether it is true | *"They say there are trees over there, standing in the sea. I would like to see that."* | *"They do stand in it. Up to the knee, all of them, as if they had forgotten why they came."* |
| stand where their father landed | *"My father first came ashore under palms, and it was not here. Will you let me look?"* | *"Palms. It could be any beach. I should have asked him what was behind it."* |

- 32 such wants, each with a third line told at home to their mother. In about one of three they come back with nothing: *"Nothing? Then you know where it is not. Sit down."*
- **They go ashore when the crew does,** by daylight, and then sit by the boat until one of you is back aboard. If you land on the other shore you were told of instead, they want something of that one.
- **Sail off without them** and they call after you. Two and a half minutes later home's fishers have fetched them, and they mention it the next time.

![The weaver pulls a stalk](5-a-stalk-of-grass.jpg)

## What else is new

![Two hands have hold of two arms](2-two-hands-two-arms.jpg)

- **In the water** they swim to the raft, take hold of her side, and a hand held out has them by both arms and up over the edge in two seconds. ([swimming](1-swims.jpg), [holding on](8-holds-her-side.jpg))
- **The meeting.** The uncle lifts the child and swings it round once and a half. The two old ones take each other by the arms and say nothing for five seconds; then: *"You are late. ...It was a log."*

![The child is swung round](3-swung-round.jpg)
![The two old ones](4-held-by-the-arms.jpg)

- **A friend's own raft and the ship** take them too: whichever lies there with one of you nearest. On the ship they come by the gangway, or swim and climb her side, and sit on the main deck. Nobody falls off her, and no child has the wheel. Not the canoe.
- **A raised hand is theirs alone** until it is let down; no villager beside them answers it.
- **In the evening** whoever asks says *"In the morning."* and stands on the dock at first light with a [bundle](6-first-light-with-a-bundle.jpg). A hand raised in the evening is enough: then they come aboard by themselves when you do.
- **One stands aside for the next.** With no hand after a quarter of a minute the next one comes down. If you carry something for the other village, whoever wants to go there asks first.

## Before and after

The same ten crews as before, with `-three-hours`. The first column comes out exactly as it did in the first round.

| | Before | Taken along when bound that way: first round | now | Whenever they ask, now |
|---|---|---|---|---|
| Passages with somebody along | 0 of 97 | 16 of 97 | **53 of 95** | 73 of 96 |
| In the ten crews | none | one or two in ten | **at least 3 of 8** | |
| Longest empty stretch, middle passage | 6.5 min | with 4.1, without 6.3 | with **3.3**, without 5.3 | with 3.3, without 2.5 |
| Longest empty stretch, worst passage | 21.4 | with 5.4, without 24.9 | with **4.8**, without 13.5 | with 6.7, without 13.5 |
| Empty minutes at sea | 809 of 1,156 | 733 of 1,127 | **506 of 1,106** | 391 of 1,102 |

By crew, now: curious 9 of 10, 3 of 8, 5 of 9, 7 of 10, 5 of 10; easily bored 5 of 10, 3 of 8, 5 of 10, 4 of 10, 7 of 10.

- **"Empty" is three minutes and more with nothing new, and their lines count as new.** I wrote the lines. That they fill the time is measured; that they are good company is not.
- **What stays empty:** the way back from the near village when nobody is visiting, and the board's trips for flax and resin to a shore nobody told of.
- **The walk waits up to 80 seconds on the dock** for somebody bound the same way. A crew that casts off at once gets less.
- What each curious crew hears: [world 1](strips/world-1.txt), [2](strips/world-2.txt), [3](strips/world-3.txt), [4](strips/world-4.txt), [5](strips/world-5.txt).

## Right, not right, next

- **Right:** 27 new test cases for this round, all pass, and the first round's with them (three of those changed on purpose: the haul takes two seconds, somebody now promises at dusk, more is said). The lint has no errors and all 87 assemblies compile as Unity would.
  Of the wide run (some 9,500 tests) two failed, neither in anything this branch touches: the ground of a great city's island, as in the first round, and a text about which looks the sea's shader has compiled in. **Not finished:** of `Tests.Integration.Islands` 881 passed, those about villages and people among them, the rest did not end in ten minutes. Of the tools' tests two name old files that are gone, none of this branch's; the browser crossing's own tests did not end in time (the lint's check of these files did, and is clean). **Not run:** the long tests.
- **Not right, worst first:**
  1. **Never seen in Unity,** nor by two machines.
  2. **Where they step ashore is tested on one even beach only.** On cliffs or mangroves they may stand in an odd place, or find none and stay aboard.
  3. **The ship is tested as sums, not pictured:** the gangway, her side and her deck.
  4. **Your own hands in the haul.** In the picture somebody kneels and pulls. A player stands and holds a hand out; the child's arms go to that hand, but nothing bends the player down.
  5. **Hauled in, they hang a little free of the log** where they ought to slide over it.
  6. **The weaver's return home is plain:** they walk up and talk; no embrace. So is the child's own homecoming.
  7. After a long way the weaver runs out of lines, for nothing is said twice there and back (world 2, passages of 25 minutes).
- **Next:** the PC plays the new row in `docs/work/in-play-list.md`. Then somebody for the board's trips: whoever asked for the flax could come and choose it.

To do it again: `three-hours sky <folder> <world> 0 28`, `three-hours tilt <folder>`, `three-hours walk <folder> <world> cts|ctp|ctpy` (`b` for the easily bored). Pictures: `node tools/kit-bench/raft.mjs docs/work/reviews/somebody-comes-along-second/views.json <folder>`.
