# The sea on the way

Brief 569, 30 December 2026, branch `feature/the-sea-on-the-way`, on `feature/the-first-hour`. **No Unity was here.** The passages were sailed by the first hour's own program, the pictures are the sea bench's; nobody has
sailed it in the game.

**In short.** The game has things for the sea, but its one rule for laying them puts down one small thing half way to a shore somebody told of, once. After that the same way is bare for good, and home's crews sail the same few ways again and
again. With `-sea-on-the-way`, off, rocks, seals, gulls over a shoal and now and then a mast stand along the ways a raft takes, fixed by the world's seed. A seated crew then never has more than 2 minutes with nothing near
(4.1 before). **A crew on its feet still has up to 8 minutes, nearly all of it at night.**

- Look: [what a crew sees](1-seen.jpg), [where it lies round home](2-map.png).
- Every passage, before and after, minute by minute: [world 1](strips/world-1.txt), [2](strips/world-2.txt), [3](strips/world-3.txt).

## 1. What a passage holds now

59 passages of 5 to 8 km, by two and by one alone, first three hours, worlds 1 to 3, with `-first-hour`'s mends. All but a few go from home to one of three to five shores and back.

| What there is | How often | What one can do about it |
|---|---|---|
| The wind turns or changes | 8 a passage | trim; nothing to talk over |
| A whale blows within 1.5 km | 2 a passage | follow her |
| Dawn and dusk | nearly 4 a passage | nothing |
| Weather coming | 1 to 2 a passage | through it, round it, back |
| A shore's sign, an island's back | 6 a passage | steer by it |
| An island close by, or land ahead | 1 to 2 a passage | which side, stop there |
| A trade ship | one passage in four | hail her |
| The one thing half way | the first time out only | go to it |

So sights are not rare. What is rare is something **near** that one could steer round or stop at.

## 2. Why the rest did not lie there

- **The rule for half way** (`HalfWay`) gives each of six things once in a game, on a first way out, never on a way home.
- **Fish and their birds** gather by the currents and round islands, not by where boats go.
- **Whales and trade ships** have roads of their own. The whales' cross most ways and already do their share.
- **A stream's edge** can be read only with `-find-the-way`, off. I counted none.
- **Sand banks and rocks with one tree** I did not find as things that can be laid at sea: a bank or an island is ground, and changes the islands. Not made.

## 3. The new order

| | |
|---|---|
| Which ways | home to every shore in one raft's hop (8 km), and each shore to its three nearest |
| How close | a place about every 1,200 m on home's ways, 1,700 m on the rest; the middle stays free for the thing half way |
| What stands there | **seals** on a rock; a **gate**, two rocks to go between or round; a **row** of three that shuts one side; **gulls** over a shoal; a **mast** |
| The way home is another way | one leaves in the morning and comes home at dusk, so what can be heard, seals or a mast, stands at home's end. A row lies to the lee and slants down the wind: open for a crew that runs, a hook for one that beats. Gulls work to windward |

No new thing, button or marker, and nothing is rolled. Nothing on the way can be taken: a mast's hatch is empty already. So nothing is sent or saved. One change to a thing's look: a bare rock is 1.5 to 2.6 times the seals' rock,
which hardly breaks the water. A hurried crew slows before a rock as before land; on the straight way it touches none.

## 4. Before and after

Minutes with nothing near to steer by or choose about, the longest stretch of each passage. "Near" is a thing in sight ahead, land close by, or weather coming.

| 59 passages | middle one | worst | over three minutes |
|---|---|---|---|
| Seated, before | 2.1 | 4.1 | 8 |
| Seated, **after** | **0.9** | **2.0** | **0** |
| On one's feet, before | 7.8 | 20.5 | 55 |
| On one's feet, **after** | **4.3** | **8.0** | **43** |
| On one's feet, by day only, before | | | 43 |
| On one's feet, by day only, **after** | | 6.8 | **19** |

- Things to choose about: 5.6 a passage before, 10.7 after. What counts as a choice is my list, not a player's word.
- **Hardly changed:** the longest stretch with nothing *new* (seated 2.1 minutes before, 2.0 after). The wind's turns fill that count already.
- **I counted too kindly at first.** I took a rock to be seen from 1,200 m. The pictures showed one or two dots there, so it is 750 m now, and 1,100 m for the gulls, before and after alike.
- **The passage the brief names is not mended.** World 2, two, the way home in strong wind: a storm's signs hold the crew at plain time for most of its 21.6 minutes. It gets four things more, and its last 8 minutes are still
  night, storm and nothing else. My count calls that "near", for weather is something to decide about; a player may call it dull.

## 5. What it costs

| | |
|---|---|
| Laying a whole world | about 20 ms, once, on a worker; 1,500 to 1,900 things |
| Near a boat round home, within the 1,500 m they are drawn from | 5 to 6 as a rule, 15 at worst |
| A bare rock | 3 draws, 1,054 triangles, and one more draw where birds keep over it |
| Seals on their rock | 3 draws, and up to 20 more within 600 m |
| Making a shape | 0.6 ms a rock, 0.2 a seal, 3.4 a mast, on a worker, once for each of four shapes; one thing a frame is put up |
| Keeping clear of the whales' roads | asked only of what is near, on a worker; the first time takes about 2 s, so a thing may come up late after a start |

**Not measured: a frame in a build.** Off, none of it is made or drawn.

## 6. Right, not right, next

- **Right:** 22 new test cases for the order and 2 for the hurry; the test projects of the crossing, the goals and the player pass as it stands, the world's and the sea's passed before the last change (rocks larger, gates tighter), which touches neither. All 87 assemblies compile as Unity would;
  the lint has no errors. The crew's book is the same text as before.
- **Not right, worst first:**
  1. **The night.** On one's feet it lasts about 10 minutes, and only what is within 220 m is heard; that distance is mine, not measured. The stars are there to steer by and I did not count them.
  2. **Rocks.** Most of what is laid is rock, in four shapes. After an evening one may have seen them all.
  3. The gulls also work by night, as those half way always did.
  4. Things known already come again on the same way. That is meant, as marks one learns, but nobody has said it is fun.
- **Also seen:** in world 2 the crew of two sailed twice in three hours and stayed ashore for the rest. I did not look into why.
- **Next:** the PC sails home from the other village once with `-sea-on-the-way` and says whether a gate is worth a word, and measures a frame beside the fullest place. Then the night: a light to steer by from things the game has.

To count again: `core/Experiments/SeaOnTheWay` (`sail`, `whales`, `strips`, `shown`, `cost`); the pictures: `tools/sea-bench/crossing.mjs` with the views `shown` writes.
