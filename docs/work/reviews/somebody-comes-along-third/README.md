# Somebody comes along, the third round: ashore anywhere, your own hands, and what they do when the words are out

Brief 615, 31 December 2026, branch `feature/somebody-comes-along-third`, on `feature/somebody-comes-along-second`. Behind `-somebody-comes`, off (the dog behind his own switches). **Nobody has seen it in Unity and nobody has played it.** The rules and
the bodies are tested, the new moves are pictured by the bench, every shore of six worlds was tried by a program, and ten crews were walked again.

**In short.** Whoever comes along now gets ashore as you would, or says in one line why not. All seven points of the brief are built. Company: **64 passages of 93, before 53 of 95**; empty minutes at sea 462 of 1,073, before 506 of 1,106.

## 1. Where they step ashore

They walk, wade, swim, jump a gap or climb a step, by a way searched for in the real ground. Tried on every kind of island within 60 km of home in worlds 1 to 6, from 18 sides each and at every landing (1,971 places):

| | Before | Now |
|---|---|---|
| Well | 1,370 | **1,882** |
| On a slope nobody can stand on | 487 | 0 |
| In a rock or a trunk | 6 | 0 |
| Stays aboard and says why | 0 | **89** |
| Stays aboard and says nothing | 108 | 0 |

- Every proper landing of those islands works. They stay aboard under cliffs (81 places) and where no land lies that way (8): *"That is not a shore, that is a side. I wait for one with a door in it."*
- The other machines are told the way and follow it, so both of you see the same steps.

## 2 and 3. Your own hands, and the two faults

![Two hands go down to the water](1-hands-reach-down.jpg)

- Hold out both hands and your knees and arms go down to the water by themselves as the other's come up. Whoever is hauled [comes up](2-up-over-the-log.jpg) and [slides over the log](3-slides-over-the-log.jpg), belly on the wood.
- **The knot of hair and the wedge under the chin** were one fault: the braid was tied to the body upside down, so its end hung from the chest. Mended in all 46 files that have such a part, the players' own among them.

## 4 and 5. What is brought home, and who asked for it

![From hand to hand](5-from-hand-to-hand.jpg)

- Their mother [has stood up](4-the-mother-stands-up.jpg); the thing goes from hand to hand, and from the next day lies by the loom. There are [things for every such want](6-what-they-bring.jpg). A wall of the crew's own is asked first, by an interface; the shelf's branch is not merged.
- **Whoever asked the board** wants to choose it. The weaver, for flax: *"You go for my flax. The last lot was very kindly picked, and I could use none of it. Take me?"* And a fourth, home's boatwright, for resin: *"There is a boat with a cough up on my beach. I want to choose her medicine."*

## 6. The old dog of an evening

From half past one he gets up only for what falls within 14 metres, late and at a walk, and then rests three quarters of a minute; till then his tail says he saw it. From two in the afternoon to a quarter to ten, thrown to at 39 moments while he lay, he went **30 times**. Before, he went at 2 of 31 quarter hours.
While he begs at the fire, a quarter past six to half past seven, he lets it lie.

## 7. When the words are out

![A hand in the water](7-a-hand-in-the-water.jpg)
![Asleep against the mast](8-asleep-against-the-mast.jpg)

After three things said comes something done, then one more word, and so on. They [look where you look](9-looks-where-you-look.jpg), trail a hand, [sing the village's line of the old song and hum it once more](10-sings-two-lines.jpg), or sleep against the mast. A longer silence follows.
At first they did this only once every line was used up, and in thirty hours of walking nobody ever got that far; hence the three.

## The ten crews again

| | Second round | Now, when bound that way | Now, whenever they ask |
|---|---|---|---|
| Passages with somebody along | 53 of 95 | **64 of 93** | 76 of 96 |
| Longest empty stretch, middle passage | with 3.3, without 5.3 min | with **3.3**, without 4.1 | with 3.3, without 6.1 |
| Longest empty stretch, worst passage | with 4.8, without 13.5 | with **5.4**, without 21.4 | with 5.7, without 21.4 |
| Empty minutes at sea | 506 of 1,106 | **462 of 1,073** | 438 of 1,089 |

By crew, when bound that way: curious 9 of 10, 3 of 8, 7 of 9, 7 of 9, 5 of 10; easily bored 8 of 10, 3 of 8, 5 of 9, 8 of 10, 9 of 10.

- "Empty" is three minutes and more with nothing new. A thing said counts as new, and so does a thing done the first time by each of them. I wrote both; that they fill the time is measured, that they are good company is not.
- **They passed the time seven times in these ten crews' thirty hours.** The boatwright came along once: crews seldom promise resin.
- **Taken along, the longest stretch did not get shorter** (3.3 minutes as before, at worst 5.4 against 4.8): the gain is in more passages with company.
- **The 21 minutes** are world 2: they sail for an island in the evening, the weaver has just said "in the morning", and both ways are empty.
- What each curious crew hears and sees: [world 1](strips/world-1.txt), [2](strips/world-2.txt), [3](strips/world-3.txt), [4](strips/world-4.txt), [5](strips/world-5.txt).

## Right, not right, next

- **Right:** all tests of what was touched pass (the 90 of whoever comes along and the shores, 138 of the villages, their people and the dog, and the whole of `Tests.People`, `Tests.Player`, `Tests.Net`, `Tests.Save`, `Tests.Land`, `Tests.Between`, `Tests.Crossing` and `Tests.Integration.Save`; two bird tests there are skipped, not by this branch), the lint has no errors, and all 87 assemblies compile as Unity would.
  **Not finished in the time given:** the whole of `Tests.Landplan`, `Tests.Integration.Voyage` and `Tests.Integration.Islands`; of these only the parts that touch this were run. **Not run:** the long tests, and every other project.
- **Not right, worst first:**
  1. **Never seen in Unity,** nor by two machines. Your own bend to the water is proved as sums and pictured on a villager, not through your own eyes.
  2. **When the player whose machine decides is far away,** no ground is raised there, and whoever is with the friend stays aboard.
  3. **Flax from the near village:** a crew that fetches it there and not on a wild shore leaves the weaver standing on the dock. In the ten crews somebody asked for what the board was promised 17 times and chose it on the shore 7 times; most of the rest is this.
  4. **Home's bay:** from beaches 330 to 420 m off, the way home crosses the water, swimming, where one might walk round.
  5. **The child's hand** only just reaches the water when she lies still. As the mother rises, for a blink her head is close to what is held out.
  6. **The hair was mended in the finished files.** The programs that make those heads are corrected too, but could not be run here.
- **Mended by the way:** two workers could write one table of an island's ground at once, and the making of the island then stopped (`LandPlan/FineGround`). Not this branch's fault, and worth taking on its own.
- **Next:** the PC plays the new row (615) in `docs/work/in-play-list.md`, two players, a cliff and the haul first.

To do it again: `three-hours sky <folder> <world> 0 28`, `three-hours tilt <folder>`, `three-hours walk <folder> <world> ctp|btp|ctpy|btpy`; the shores `three-hours ashore /tmp <world> 6`. Pictures: `node tools/kit-bench/raft.mjs docs/work/reviews/somebody-comes-along-third/views.json <folder>`.
