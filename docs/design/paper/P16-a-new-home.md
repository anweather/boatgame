# P16: a new home

**Question:** with one ship, a village of 24 and a storm that shows itself days ahead, does a crew argue over what it
does, or only ferry? (#1624, D8: "A new home for everyone", the user, 2026-12-22)

**Players:** 2 to 4, all on one side; one alone can speak for everybody. Nobody has to keep secrets: what is hidden
lies under a paper strip or face down. About 15 minutes to cut out, 5 to learn, 20 to 25 a play. Play it twice, once
each way round.

**You need:** `print/P16-a-new-home.html`, opened in a browser and printed at 100% on A4 or US Letter (check the 100
mm line on sheet 2). Six sheets: the rules, the pieces, the table, a filled example with blank storms, what is read at
the first fire, and the score sheet. Also scissors, a pencil and a coin to mark the day.

**Or in a call, with nothing printed:** the same kit lies on a table in the browser (`tools/paper-table/`, its page on the
branch `pages/a-paper-table`). One player shares the screen and moves the pieces. It has 80 more storms laid out by the
signs' rule, each under a number, for a third play.

No dice, no shuffled cards (D2): the storm's day, the cards and the landings are printed before play and only hidden.
Nobody dies (D24). "The rules" and "Setting up" below are sheet 1 of the print, word for word.

## The rules

**The village** has eight households, 24 people. Share the households out: each player speaks for theirs. **One ship**
can carry them to a new home. A great storm is coming. Decide who goes, what goes with them, and where they land.

**The ship** has two decks of 12 squares. Each person takes a square; each thing takes the squares it is drawn with. A
household stays together on one deck. One canoe may be towed astern instead, and takes no room.

**Each day**, slide the strip to uncover the day and read its sign aloud. Then the ship loads, sails or waits:

- **Load, at home.** Six jobs. A job is one household walking aboard or one thing carried aboard, whatever its size.
  Take turns: the player whose job it is chooses, and the others may only talk.
- **Sail.** One step along the chart. All must agree to go; if you can't, whoever did the last job decides. Nothing
  aboard changes place at sea.

Coming in takes no extra day: on the day you arrive, everything goes ashore. Next day you load or sail again.

**The storm's signs** always come in this order. The first four last one to three days each; the still lasts one.

| Sign | The storm strikes |
|---|---|
| **1. The swell:** long waves from one side, and no wind | 5 to 13 days after you first see it |
| **2. High cloud**, thicker each day | 4 to 10 days after |
| **3. The birds** go out and don't come home | 3 to 7 days after |
| **4. Towers** of cloud by day, flashes by night | 2 to 4 days after |
| **5. The still:** no wind, a yellow sky | the next day |

**The storm** lasts two days. It ruins the village, and the sea is **foul** everywhere.

- **At home**, every thing not on the ship is lost. The people are safe on the hill, but **worn**. Nobody can load on
  either day.
- **On the ship**, wherever she is, the lower deck is dry. Things on the open deck and a towed canoe are lost; people
  on the open deck are worn.
- She can sail through it. After it every day is fair, and the people on the hill can still be fetched.

**Landing.** Read the three landings on the table and choose one: all later crossings go there. Then turn its card
over.

**A household may stay.** At the last loading its speaker may say "We're staying". The others get one try to change
their mind; the speaker decides. Leave that household out of the sums.

**The end** is the day everyone who is going has landed. Read the first fire (sheet 5) aloud. Then two numbers, which
don't add up to one score:

- **Dear things** brought over, of 8 (marked with a heart, each dear to one household).
- **The last roof's day:** the day of your last landing, plus 30, plus 2 for each worn household, plus what your
  landing adds, less the days printed on the things you brought.

## Setting up

1. Cut out the pieces (sheet 2). The nine cards go face down, unread, their numbers and letters pencilled on their
   backs. Sheet 4's example is for everyone. Sheet 5, the first fire, lies face down until the end.
2. Lay out the table (sheet 3). All the households and things lie beside it, at home. The ship is at home, the coin on
   day 1. **Before you look at the storm you're playing, cover it** with the strip.
3. Share out the households by turns, one at a time. Each player reads aloud what theirs say (the foot of sheet 2).

**Play one: the island is known.** Use the first storm and the straight chart. It is three days' sail to the White
Beach or the Ledge, four to Stream Bay.

**Play two: the storm comes first.** The signs are nearly over, and nobody has found the island: you have only the
song's last verse. Use the second storm and the forked chart. Each line is a day's sail. When the ship comes to a
numbered place, turn its card over. The same three landings wait at the right island. Remember or note the way: it's
the same going back.

**A third play:** somebody who won't mind knowing fills in a blank storm (sheet 4) by the signs' rule, covers it, and
play one is new again.

## The pieces

| Household | People | Dear to them (squares, days it saves) |
|---|---|---|
| The grower's family | 5: two grown, a grandmother, two children | The seed nuts (2, 3 days) |
| The fisher's family | 5: two grown, three children | The great net (2, 3 days) |
| The reef fishers | 4: two grown, two children | The basket of toy boats (1, 0 days) |
| The boatwright's family | 3: two grown, a child | The tools (2, 4 days) |
| The weaver and her mother | 2 | The loom and its cloth (3, 3 days) |
| The young fishers | 2 | Their canoe (4, 3 days) |
| The old couple | 2 | The carved door post (3, 0 days) |
| The net-mender | 1, old | The old canoe (4, 1 day) |

Everybody's: the food (3 squares, 4 days), the roof poles and mats (4, 5 days), the village's chest (2, 1 day), the
old fire in a pot (1, 1 day). In all 31 squares of things and 24 of people, for a ship of 24. The households are the
game's own (`HomeVillageData`); the things and all the numbers are this kit's.

## Played through

Played by one Claude session on the numbers, by the rules as written, a small script checking every loading against
them. No people round a table yet, and nothing cut out of real paper. **What happens is given away here: play first.**

**Play one, carefully.** Day 1, the swell: six households aboard (the fishers, the growers and the weavers below; the
reef fishers, the boatwrights and the young fishers above). They pass by the White Beach for its drift logs and land
in Stream Bay on day 5. Home on day 9, under the towers. Day 10, the still: the net-mender, the old couple, the tools,
the seed nuts, the net and the loom, all below, 12 squares. The storm comes on day 11 with the ship a day out; the
open deck is empty. Landed on day 14. **4 dear things, nobody worn, the last roof on day 14 + 30 - 13 = 31.** The toy
boats, the post, both canoes, the food, the poles, the chest and the old fire were lost.

**Play one again, for the heart.** Day 1: the growers, the fishers and the weavers, with the post, the loom, and the
young fishers' canoe towed. White Beach on day 4, home on day 7. Day 8: the tools, the seed nuts, the net, the old
canoe, the toy boats and the old fire, 12 squares, below. Day 9: the other five households on the open deck. The storm
catches her on day 11. Landed on day 12. Ashore the sea came up the beach, and three households saved the three things
there. **All 8 dear things, five households worn, the last roof on day 12 + 30 - 18 + 10 + 6 = 40.** The food, the
poles and the chest were lost.

**Play two.** Day 1, the towers: the tools, the seed nuts, the net, the loom and the food below, 12 squares. The storm
on days 3 and 4; everyone is worn. Day 5: the growers, the fishers and the weavers on the open deck. A wrong turn to
the east costs a day. Stream Bay on day 10, home on day 14, the last five households loaded on day 15 and landed on
day 19. **4 dear things, everyone worn, the last roof on day 19 + 30 - 17 + 16 = 48.** Five households waited in the
ruins for ten days after the storm.

Two more, for the edges. Everyone aboard at once and nothing else, to the Ledge: landed on day 5, nobody worn, no dear
things, day 35. The careful play again under the earliest storm the signs allow (day 6): nothing but people saved, two
households worn, day 48.

**What broke, and was mended:**

- With the storm on day 9, Stream Bay could never be reached twice: the White Beach always won. The first storm now
  comes on day 11.
- With fewer days of work for each household landed early, a plain split over two crossings beat everything. That rule
  is gone.
- With things safe on any beach, sending the things first and the people last was free. The White Beach now needs
  hands ashore.
- The Ledge added days as well as refusing big things, and nobody would choose it. It only refuses big things now.
- Play two began with three empty days before its storm. It has two now.

## Take it, or don't

- **Take it** (the carrying is the story's great moment, and #1625 to #1631 take their numbers from the score sheet):
  the speakers argue over at least two loadings, somebody names a thing left behind without being asked, and somebody
  wants to try again to save it.
- **Shorter:** they argue on the first crossing and only count squares on the second. Then the game's carrying is one
  crossing, and the ship must hold everyone with a little room.
- **Don't** (it is a ferry run): the loadings are settled by the printed days alone, and nobody minds what was lost.

## Where it is thin

- **Play two has less in it.** Once the storm is past nothing presses: the choices are to look first or take people
  along, and what to put on 12 dry squares. That may be the answer (the island first, then the signs), or the kit may
  be unfair to the storm first. If it drags, say so on the score sheet.
- **One crossing with everyone is the safe choice, rarely the good one.** By the numbers two crossings beat it unless
  the storm comes early.
- **The two numbers can be worked out.** A search over the likely plans of play one, the storm's day known, found 2
  dear things for day 28, 4 for day 31, 5 for day 32 and all 8 for day 40: no one best plan, but a player who likes
  sums gets close in a few plays. The heart has to come from the speakers and from what is read at the fire; if it
  doesn't, the numbers won't save it.
- **The landings are a surprise once.** In play two the crew knows what each one hides.
- **A day here isn't the game's clock.** A crossing of three days is an hour of play at the game's 20 minutes a day,
  and the first storm's ten days of signs would be over three hours. What carries over is signs against crossings: ten
  days of signs is one crossing out, one back, and two or three days to load.
- It can't tell how the storm looks, how the ship sails with 24 people aboard, or whether real hands carrying a loom
  to the beach is a moment or a chore.
