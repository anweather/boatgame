# Marks one can plant: a safe way in, found by two

Brief 539, #1782. 29 December 2026. Behind `-leading-marks`, off. **Not seen in Unity yet:** it compiles there, and the rules are tested in the core.

**In short.** A crew can carry a red-topped pole and a white stone, plant them, take them up again, hang a lamp on the pole, and find the
pair on its chart. One old pair stands at home. **The reefs as they are do not ask for it by day:** every gap is about 42 m wide and lies
straight before its beach, and no rolled island lies within two days of home by raft. A raft that comes in from the side without the
marks does touch, about every second time; with them it never did.

![From the raft, 130 m off the stone, on the line: the red top stands over the white stone](in-line.png)

![Nine metres to the side: they stand apart](nine-metres-off.png)

These are drawn by a tool from the island's own heights, with stand-in palms. They are not the game's picture.

## What is built

- **The pole** is 3.6 m with a red basket on top, **the stone** white and 0.8 m high. One hand each. The pole is held upright, so whoever is at
  sea sees its top move. Let go while looking at dry ground, it stands; a hand takes it up again.
- **Save and friends:** both are loose things like a torch, so the save, the friends and late friends get them by the way that is there. That way
  is tested for the chart; for the marks themselves it is read and compiled, not run with two players.
- **The rule for in line** is plain C# (`LandPlan/LeadingLine.cs`): how far apart they stand to an eye, which way to steer, which way to send the one who carries.
- **The chart** gets the pair when somebody of the crew is within 250 m of it, and loses it when somebody is there and it stands no more.
- **A lamp** (a lidded lamp or a torch) hangs on the pole at 1.9 m. Taking the pole up drops it.

![The pair on the crew's chart, with the line out to sea](chart.jpg)

| Seen from, by the game's own air | |
|---|---|
| The red top by day | 1,290 m |
| The white stone by day | 790 m |
| A lidded lamp on the pole, half dusk | 370 m |
| The same, night with a full moon | 1,740 to 1,800 m |
| The same, night with no moon | 2,900 to 3,080 m |

By day the size decides (two minutes of arc), not the air: damp or dry makes no difference at that range. Fog was not worked out. A torch has no light drawn far off, so only the lidded lamp serves from the sea.

## Where: twenty worlds counted

| Within two days of home | Islands in 20 worlds | With a reef |
|---|---|---|
| By raft (4.1 km) | 0 | 0 |
| By canoe (6.2 km) | 19 | 1 |
| By ship (11.5 km) | 87 | 24 |

These are the islands the seed rolls. Two made by hand come besides: home itself, and the near isle at 7.4 km, whose tern and red fish are leading marks already.

- **The gaps:** 27 within 12 km, 38 to 47 m wide for a raft of 3.6 m, the middle one 42 m. Of the 120 m about home's own gap, 20 to 68 m carry a raft.
- **Does a raft that misses touch?** Yes. The core's raft came in 270 times to those 27 beaches, from straight out and from 160 m to each side:

| Helm | Runs | Touched | Aside of the gap's middle, half the runs within | Nine in ten within |
|---|---|---|---|---|
| The two marks kept in line | 135 | 0 | 1.2 m | 7.9 m |
| Steered for the beach alone | 135 | 71 | 35.6 m | 87.2 m |

The second helm is blind to the reef. A crew that sees the pale water steers round it, so people will do better than 71.
Touching costs little: on the reef a canoe or the ship is holed, but the raft's logs hold no water, so she only stops.

**The smallest change that would ask for marks:** one number, `IslandShape.GapWidth`, 28 m now. How many of the same runs would have cleared a narrower one:

| `GapWidth` | With the marks | Without |
|---|---|---|
| 28 m | 132 of 135 | 31 |
| 16 m | 110 | 27 |
| 12 m | 95 | 14 |
| 9 m | 77 | 0 |

I would take **16 m, on some islands only**, as a number of the recipe. This table counts the narrow width as a hard edge all along the reef, so it is
harsher than the runs above. I changed no reef: it moves land in every world, and boats that lay their own way in would have to be looked at.

## What tells two players

The old pair stands behind the gap in home's reef, where every crew comes in, the red top up the slope over the white stone. Seven metres beside the stone
another pole and stone lie on the sand, the same two things, not standing. A hand near them shows the ring it shows for anything one can take.
Whether people understand it, only people can say.

![On home's beach: the old stone, the old pole up the slope, and the pair that lies there to be taken](old-pair.png)

- In 19 of the first 20 worlds there is a place for it. **World 17 has none**, so nothing stands there.
- In 8 worlds looked at closely no mark stands in a house (in world 5 it did, until it was told to keep clear). In 2 of them, 3 and 8, a palm crown hides the
  red top from one of four distances tried. What `-home-planted` plants was not checked.

## What is right

- The new tests pass (13 for the line, 6 for the marks, 4 for the chart), and so do all of the land's, the chart's and the world's, and those of the save, the carried parts and one's own hands that touch this.
- All 79 assemblies compile as Unity does; the lint ends "no errors". No shader was touched. Off, no mark is made and nothing is asked each frame.

## What is not

1. Nobody has seen it in Unity: how the pole looks in the hand, whether 3.6 m upright is in the way, how the red reads against green.
2. Two players over the network, and a save loaded with marks in it, were not run.
3. Coming in through home's gap from a new game, one may look at the village and not at the marks.
4. A planted pole can be walked through, like a planted torch.
5. The base folder was at its 2,500 lines, so the switch's two lines were paid for by taking out two empty ones (`Cost.cs`, `NewSounds.cs`). The next switch will meet the same wall.

## What comes next

1. The PC: start with `-leading-marks`, come in through home's gap, carry the lying pair along the beach, plant it, look at the chart, hang a lamp, save and load.
2. The same with a friend, and a second friend who joins late.
3. If it is liked: a narrower gap on some islands, so that the marks earn their place.
