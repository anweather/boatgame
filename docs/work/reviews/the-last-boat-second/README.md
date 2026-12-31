# The last boat, second round: boats that are paddled, and what was left open

Brief 584, 30 December 2026, branch `feature/the-last-boat-second`, on `feature/the-last-boat`. All of it stays behind `-last-boat` (the hens' part behind `-first-evening`), off. **It compiles as Unity would, but nobody has seen it in Unity:** what follows is from tests, scripted crews and pictures of the kit bench.

**In short.** A night that waited is now given back in the nights after, and the weather no longer jumps when it ends. A friend alone at home has the evening too. A palm in the way hides a lamp from old Neth. He paddles with a real paddle, and his canoe answers it. World 17 has no straight way in because of coral in the gap; 19 more of two hundred worlds are like it, and a canoe still gets to every one of those villages.

![The stroke: set in, drawn back, carried forward, over the bow to the other side](1-the-stroke-from-the-side.jpg)

## 1. The two days after a night that waited

**The first round had a real jump.** As the night ended, its wait was put into the weather's plans. A thick fog bank could be gone between one frame and the next, the wind could swing round, and making the plans again took about 14 s of computing for one village, so the game would probably have stood still for a moment.

Now only the sky carries the wait. It is given back between about midnight and half past four, while nobody is at the hens or the boat: half as quick again if anybody is up, three times if all lie down.

| After the longest wait the game's short nights allow, 4.4 minutes | Noon after | A day later | Two days later | Even again |
|---|---|---|---|---|
| They lie down each night | 5.3 h behind | 3.3 h | 1.2 h | the noon after that |
| They stay up every night | 5.3 h behind | 4.4 h | 3.5 h | some days later |

- **Sun, stars, moon:** never jump, never turn back. **Tide:** the game has none.
- **Weather:** exactly what it would have been, minute for minute.
- **The village:** lives by the same sun as the sky, and takes shelter from the rain that really falls. Its day is made again at about five in the morning if the night moved it, before anybody is up.
- **Who lies down** wakes at the dawn one sees. In the first round who lay down while the night waited could wake in the dark.
- **A friend who joins and a save** have the same sky (one number; saves are now version 53).
- **Zer** climbed the slope in slow motion while the night waited, and a late friend saw her somewhere else. Both are mended.
- The night now also waits for people who stand and watch him come in by their lamps.

## 2. A friend at home, the host far off

The hens needed the host's own eye near the village. The boat did not begin while the host was aboard with the village's people. Now the host's game decides for whoever is at home, without drawing anything. Tested for the hens' rule; two machines have not tried it.

## 3. Palms hide a lamp

- The trunk and the thick middle of the crown hide it; between the tips of the fronds it is seen. The rule and the page have the same palms: [play.html](../the-last-boat/play.html) is made again, in the same file.
- **The good way stays free:** in the 19 worlds of the first twenty that have one, Zer's lamp is seen all the way in, and at least 22 of 75 places tried for a second lamp are too.
- Three small things had to change with it. With one lamp in sight he lets the stream carry him slowly along the reef, so that he looks past the trees. Behind a tree he holds his course for up to 12 s, but a lamp taken away still sends him back. A light that blinks behind a trunk no longer makes him change his mind.
- Scripted pairs bring him in in all 19, in 2.7 to 8.0 minutes; one alone in 2.9 to 7.8.

## 4. The paddling move

![The same four moments from the beach at night](2-the-stroke-from-the-beach.jpg)

- **The stroke:** seated on the thwart, both hands on the paddle, the blade in the water while it is drawn and flat on its way forward; three strokes on one side, then a beat missed while it goes over the bow. To back out he paddles the other way round.
- **The canoe answers:** she gathers way while the blade is in and loses it after, rolls to that side, and her bow turns from it. The dip is heard as the blade goes in.
- **For every canoe the villagers have:** they share one hull, and the move is made for it, so any grown villager can be put on any thwart (`PaddleStroke`, `PaddlingHands`). Only Neth is afloat today.
- His light stands on its pole in the bow while he paddles and is in his hand while he waits. He turns his canoe along the reef when he goes sideways.
- **He would hardly have been seen:** the game draws nothing in people's hands past 25 m and no people past 150 m, and he waits at 117 to 170 m. He alone is now drawn from as far as he lies.

## 5. World 17, and two hundred worlds

In world 17 the gap itself is only 0.6 m deep, and a good way in asks for a straight line with 1 m of water. **20 of 200 worlds have none:** 17, 36, 40, 41, 54, 80, 87, 95, 103, 105, 111, 122, 126, 134, 139, 142, 149, 180, 181, 199. Nearly always it is a coral lump with less than a metre over it, in the gap or a few boat's lengths from it; on four lines a house or the slope takes a lamp's place.

**No village is cut off.** In all twenty a boat that needs 0.95 m of water comes to within 49 m of the fire if it winds. Each line of each world is in [no-good-way.txt](no-good-way.txt). Nothing was changed.

## What is right, what is not, what comes next

**Right:** 23 new tests; the people's, saves', hens', villages' weather and talk tests I ran pass; the page's five pass; the lint has no errors; all 87 assemblies compile. No shader was touched.

**Not right, worst first:**

1. **Seen in Unity by nobody,** and not tried by two machines.
2. **Until the time is given back, the weather keeps its own clock.** An afternoon shower may come up to about five hours early by the sun for a day or three. The other choice was the jump.
3. A scripted clumsy pair, twice as slow, no longer brings him in before daybreak in world 3, where trees shut about half of the places. At three and four times as slow they do.
4. Only palms hide a lamp, not the broad-leaved trees further up, and a palm felled by the great storm still does.
5. His stroke is short, for his arms are. The paddle leaves no ring on the water.
6. On the far islands of legend the creatures' hours and shadows do not follow a night that waited (the dinosaurs' do).
7. A save of the first round made while he was out there forgets him.

**Found on the way, for everybody and not changed:** after the first day's wait the villages' people look for rain at the wrong time, for they do not ask how far the hour was moved; and who lies down during that first day may wake at the wrong moment. Both are mended only behind these two switches.

**Next:** the PC plays it with `-last-boat -people -talk` and two players, one of them hosting from far out at sea. Look first at the paddle from the beach, then at the morning after a long night.
