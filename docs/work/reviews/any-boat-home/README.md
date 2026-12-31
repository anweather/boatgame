# Whoever waits at the near village goes home with any boat

Brief 641, 31 December 2026, branch `feature/any-boat-home`: the small faults of the third play build (623) with somebody comes along, the third round (615), merged in. Behind `-somebody-comes`, off. **Nobody has seen it in Unity and nobody has played it.** The rules and the bodies are tested, the new moves are pictured by the bench, and ten crews were walked again by raft and by ship.

**In short.** All four points are built. The ship takes them along as the raft does; a crew that comes with the canoe is told once that they go home by the village's own, and next morning they do. By ship **76 of 115** passages have company, by raft **63 of 94**.

**Much of the ship was there already:** 615 had them sit on her, and 623 did not know it. What was missing would have stopped you all the same: **from the near village the ship could take nobody.** She draws too much to lie nearer than 100 metres, and nobody swims that far. Of the places tried in world 1, none worked for coming aboard and one for going ashore.

## 1. The ship

![The canoe comes out to her](5-the-canoe-comes-out.jpg)
![Up her side](6-up-her-side.jpg)

- **Where she lies too far off, the village's own canoe brings them out** and fetches them in. One of the salters walks to it, pushes it down the sand and paddles; they climb her side. It takes two to three and a half minutes. If you sail off first, it turns round and nobody is left on the water. At home she has a pier and a gangway, and they walk.
- **On other islands they get ashore by themselves** at 171 of 176 landings (worlds 1 to 3), and say why at the other five.
- **[Their places](1-they-sit-on-her-deck.jpg)** are clear of ropes, rope ladders, hatch, gangway and all that lies on deck, and far below the eyes of whoever has [the wheel](2-from-the-wheel.jpg). Before, two of the five were in the way of a rope ladder, one was inside something, and they walked through the main mast to get there.
- **When it is calm they get up, walk to [her rail](3-at-the-rail.jpg) and look out;** in a sea they [hold on to it](4-holds-the-rail.jpg).
- **How far she leans** was measured. In a fresh wind across her she leans about 8 degrees for hours and hardly moves; by the raft's rule they would have clung on all the way. On her they go by how much she rolls: up to a fresh wind (sea 3) they sit, or stand at the rail; from a strong one (sea 4: she leans 13 to 20 degrees, and rolls) they hold on all the time.

## 2. With a boat that cannot take them

You come with the canoe while the child is at home: the child runs down, looks at it, and says once *"No, she's full with you two in it. The fishers take me home in the morning, in ours."* The old one at the near village: *"Two in a canoe I have tried. Three I will not. The salters take me home in the morning."*

From about six next morning somebody of that village pushes the canoe down the beach and paddles them out of sight. They are home a day later. If you are back with the raft or the ship by then, they ask you instead. In a storm they wait.

## 3. Who casts off after dark

Whoever would have asked runs down, or calls from the way if you are already going: *"In the morning!"* It can be read from 110 metres, and a raised hand is answered. Who is in bed calls nobody. By day nobody calls. If you turn back, they stand there at first light.

## 4. The rest that was asked

| | |
|---|---|
| **A friend's machine** | reads what is told and has the canoe and all in it within 12 cm of yours, every second of the way |
| **A save made on the way** | opened at 70 moments of both journeys: nobody is lost. Who was in the canoe is at home |
| **Left on an island in between** | they sit in the raft while you look round. If you leave her there, they are home after four minutes, and tell you the next time: *"No, I wasn't lost. The fishers found me, and I told them the way."* |

## The ten crews again

| | By raft | By ship |
|---|---|---|
| **Passages with company, when they take someone only where they are bound anyway** | 63 of 94 | 76 of 115 |
| The same, when they say yes to whoever asks | 76 of 96 | 88 of 114 |
| Longest stretch with nothing new, with company (average, worst) | 3.3 min, 5.4 | 2.9 min, 4.0 |
| The same without company | 4.2 min, 21.4 | 4.0 min, 11.4 |

The rows on stretches are for the first kind of crew. 615 had 64 of 93 by raft: nothing was lost. What the curious crew hears and sees by ship is in [strips](strips/world-1-ship.txt).

- The crew by ship has her from the first minute, which no player has. It says how the ship works, not how three hours will feel.
- "With company" and "empty" are counted as in 615: a thing said, or done for the first time, is new.
- World 2 is still the poorest by raft: 6 of 16.

## Right, not right, next

- **Right:** all that was asked, in tests: the visitors' own (on every boat, by canoe, saved, told, on a friend's machine), boats, people, save, net, player, between, land, the crossing to the browser: none fails. All 87 assemblies compile as Unity would; lint says no errors.
- **Not right, worst first:**
  1. **Never seen in Unity,** nor by two machines.
  2. **Two to three and a half minutes is long** to wait for the canoe. It is what the walk, the sand and the water take.
  3. **They arrive home unseen:** the canoe is drawn as far as 900 metres out and never on the other side. Who stands there sees them walk up from the water.
  4. **Whoever paddles is away from the village for two days,** and so is that canoe.
  5. **When the player whose machine decides is far away,** nobody is fetched, as in 615.
  6. **At the rail the child's hands do not quite grip it** (up to 14 cm beside it).
  7. **The canoe's way out to the ship was tried on the real ground of world 1 only;** the way home by canoe in worlds 1 to 6.
- **Mended by the way:** four people who came in with 623 had the loose knot of hair that 615 had mended in the others.
- **Next:** the PC plays the new row (641) in `docs/work/in-play-list.md`: the near village by ship first, then the canoe at home.

To do it again: `three-hours tilt-ship <folder>`, `three-hours walk <folder> <world> ctpg|btpg`; the ship at the villages `three-hours ashore /tmp <world> ship`, at the islands `ship-isles`. Pictures: `node tools/kit-bench/scenes.mjs docs/work/reviews/any-boat-home/views.json <folder>`.
