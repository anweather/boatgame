# The made islands' yards, the last wrong villages and the giant's landing (brief 589, 30 December 2026)

Branch `bugfix/yards-and-banks`, from `bugfix/village-in-every-world`, with `feature/1794-giant-third` merged in. **No Unity was here: nobody has seen this in the game.** It compiles as Unity compiles it.

**In short.** Home's village was wrong in 29 of 300 worlds and is in **1**. No bench on a made island hangs in the air. Nobody in any city of worlds 1 to 6 is in the water. The giant's landing is solid. A village's day costs less to lay than before.
**Not finished:** on made islands somebody still goes over a bank for one step in 18 of 292 places, and in the cities built on ledges people are still lifted at a ledge. **One long test is red:** in 2 of 160 days somebody of the near village walks through the sea.

![Before and now: a made island, home in world 40, Magoth at 17.5 h, the giant's landing](before-and-now.jpg)

## 1. Made islands, worlds 1 to 40, every kind of island: 292 places

| what is wrong | now | places |
|---|---|---|
| a bench or a seat in the air | 0 | 0 |
| in the sea, or standing in a wall | 0 | 0 |
| an animal anywhere wrong | 0 | 0 |
| goes over a bank's face, 0.5 m or more | 28 people | 18 |
| walks off the ground, 0.5 m or more (mostly the same steps) | 22 people | 11 |
| walks through a house's corner | 7 people | 4 |

Before, only worlds 1 to 6 had been looked at: 85 walks in 17 of 48 places, and two benches. **Worlds 7 to 40 have no count from before**, so I can't say by how much they are better.

A walk now looks for its bank and goes round it, within 10 m and then 25 m. The places left are mostly one or two people. World 20's Hamel is the worst: eight people over the same half metre. I tried searching the whole walk where 25 m finds nothing: it mended no more, so it is not in.

## 2. Home, 300 worlds

| | before | now |
|---|---|---|
| worlds with anything wrong | 29 | **1** |
| worlds that were right and changed | | **0** |

285 worlds are the same to the bit. The 15 that changed were all wrong before.

- **Left, world 103:** Pel climbs a steep cut of earth, 0.9 m, to a garden. It is no stone face.
- **The dog in 128, 173 and 180 was never wrong.** It passes a seat at 5 h where people sit from 20 h; the test did not ask when.

## 3. The near village and the new village

Both stand on one island that is the same in every world, so 300 worlds means other days, skies and crews.

- **Near village, 160 days looked at, not 300:** two gleaners waded 13 m along the shore, in every world. That is mended, but **in 2 of the 160 days somebody's way still goes through the sea** (3 ways). Found in the last minutes and not mended: its long test is red.
- **New village, 300 crews:** in **5** (52, 96, 100, 231, 279) a sailmaker at home holds the work into the house's wall. Not mended; the test holds it as known. Nothing else is wrong.

## 4. The great cities, worlds 1 to 6: 30 cities, 9,865 people, every half hour

Eight of the nine kinds. **The salt city does not occur in these worlds and was not looked at.**

| people | before | now |
|---|---|---|
| in the water | 25 | **0** |
| half over an edge | 624 | 20 |
| in a building | 26 | 16 |
| in the city's wall | 1 | 1 |
| lifted or dropped as they walk, 0.8 m or more | 313 | **215** |

- **The woman at Magoth** was drawn 15 m down in a hull, on the sea bed: the game asked for the ground and not for the planks over it. A child sat in the same place at 7 h, and 101 people there stood over an edge. All of Magoth is right now but four, who are lifted at a step.
- **The 215** are nearly all in the cities on ledges: cliff 110, cone 69, chalk 26 (chalk had 23 before). Their door or their work is on another ledge than their street, and no stair goes there. That is the city's plan, which #1794 says gets no mending.
- Whoever crosses a gap between two decks is drawn at the height of the deck.

## 5. The giant's landing

- **Solid:** the weighing beam, stalls, boards, boat, heaps, posts, scales and baskets. Mats and coils of rope are flat, and walked on.
- **Crouching on bare earth:** nobody at the landing any more; 9 to 10 did. They take a free place with work before it, or go. 37 of 40 working places are taken, where 30 were.
- Nobody walks through the new solid things.

## 6. What a village's day costs

| mean of 14 worlds | before brief 574 | after brief 574 | now |
|---|---|---|---|
| time to lay home's day | 1.0 to 1.2 s | 2.6 s | **0.9 s** |
| the processor's time | 2.6 to 2.9 s | not measured | 1.7 to 1.9 s |

Brief 574 had more than doubled it. A made island's day, six villages together, went from 8.9 to 9.3 s of processor time (5 in 100). **One is dearer than the tenth allowed:** Polo in world 21, 1.1 to 1.7 s.

## Proved

| | |
|---|---|
| Home over a day, 300 worlds; made islands, 40 worlds; cities, 6 worlds | the tables above |
| The new village, 300 crews | green with its five known |
| The near village, 160 days | **red**: 2 days |
| `Tests.Integration.Starts`, everyday | 6 green |
| `Tests.Islandmaker`: home's village, the new village, the islands' homes | 119 green |
| `Tests.Integration.Islands`: sleepers, homes, animals, the near village, the ship city | 149 green, before the last change to the made islands' walks |
| Saves, net, crossing, people | 53, 44, 78 (2 skipped) and 186 green, before that same change |
| All 84 assemblies as Unity compiles them; the lint | compile; no errors |

**Not run to its end:** the whole everyday set of `Tests.Integration.Islands`. It ran 36 minutes on the last code of the game and I stopped it when my time was up; it had given no result. `Tests.Freshcity` was cut off too. Run both before merging. The made islands' and the cities' long tests were counted by hand against the numbers they now hold as known; of these only the cities' world 1 was run again.

## What came with the giant's branch

Merging it needed four choices, made as `stack/play-full-speed-2` made them: saves are version 49, the net speaks 19, one limit in `tools/work/bases.txt` and two rows in `tools/work/clock-back.txt`. If that stack is merged first, these should fall together; look at them once.

## What is not right, worst first

1. The 18 places on made islands with a step over a bank, and the four with a walk through a house's corner: world 18 Riwath, 23 Nimerin, 29 Nisen, 33 Woval.
2. The 215 lifted at a ledge, and the 17 who clip a building or the wall.
3. The near village's two days with a way through the sea; the new village's five sailmakers.
4. World 103's bank at home, and Polo's cost.
5. The long tests for the made islands and the cities hold these numbers as known: they turn red when it gets worse, not because it is wrong now.

## What comes next

- The near village's way through the sea, which keeps a test red.
- In Unity: Magoth at 17.5 h, the giant's landing at 11 h, world 40's walk-in hut, Nimer in world 3.
- Stairs between the ledges where doors and work are, in the next city planner.
- On made islands, a free way kept beside each house when the houses are laid. In worlds 33 and 38 the ground round a yard ends as a step 16 m out: soften it.
