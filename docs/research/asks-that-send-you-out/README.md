# Asks that send you out to sea

**The question** (#1568, #1569): why sail to that island and not another?

**The answer.** Home's board asks for an island's shore, drawn. You go **out by one island and home by another**, and somebody has **a question that only going there answers**: "Those trees have their feet in the sea. What are they looking for?"

**Second round (brief 543):** it is wired into the game behind `-asks-that-send`, off. The board no longer sends you to the same kind of land twice while another kind lies about as near, and forty more questions are written.
**Nobody has seen any of it in Unity.** It compiles as Unity compiles it, and the rules are tested, with two players, a late friend and a save.

![The tokens as large as a screen shows them from a metre, doubled; a world a row](tokens.png)

From three metres: [tokens-3m.png](tokens-3m.png). The red marks on the chart: [world 2](chart-world-2.png), [world 4](chart-world-4.png). What each board on the sheet says: [boards.md](boards.md). Every question: [questions.md](questions.md).

## Another kind of land

Of two islands nobody was sent to, a kind of land you have not stood on comes first if it lies at most 1.5 km farther. The shore people tell you of keeps to the same rule. When there is no other kind so near, there is a question for the second one: "More trees in the water. Do they know about the others?"

Two friends played by a program, 2.6 hours on each of ten worlds. The hour is the one after their first voyage.

| | Worlds 1 to 5: before | after | Worlds 6 to 10: before | after |
|---|---|---|---|---|
| islands landed on, first voyage aside, that were a kind stood on before (whole evening) | **6 of 11** | **1 of 11** | **4 of 10** | **1 of 11** |
| how far off a voyage went, km | 6.1 | 6.0 | 7.0 | 7.0 |
| minutes under sail in the hour | 36 | 31 | 40 | 40 |
| of them over water they knew | 12 | 13 | 14 | 14 |
| longest with nothing new, minutes | 12 | 14 | 16 | 16 |
| new sights | 5.4 | 4.8 | 4.0 | 4.4 |
| bronze | 427 | 441 | 419 | 419 |

**Voyages did not get longer.** On worlds 1 to 5 the hour lost a little elsewhere: two minutes more with nothing new, and fewer sights. "Before" is the first round's rules, played again; they gave the first round's numbers.

My first try sent worlds 6 and 8 out 10 and 12 km, because an island with another way home won at any distance. Now it wins only within the same 1.5 km.

## In the game: ten things for the PC's builder to look at

Start with `-asks-that-send` in a normal build (or with `-all-new` in the Editor). Do one job at home first; the asks hang from the next day's board on.

1. The log says "TRADE the sea the board sends crews out over is read". It took 12 to 19 seconds on a worker here. Does the board still stand as early as without it?
2. The board: do the island's shore, the cloud or smoke over it and the bird read from 3 m in the game's own light?
3. Take a shore's token. Somebody within 12 m asks its question. Is it one person, once, and soon enough?
4. Take up the chart in the village: is the red mark there within a few seconds, and on a friend's chart too?
5. Sail round the island. Do the token's notches fill, a quarter each?
6. Hold the chart up before the board (3 m). The dish has the coins, and somebody says the answer.
7. Put the chart away while looking at a token: it must not give the token back. Then close a hand on it to be paid.
8. A friend who joins with a token in hand: the same tokens, mark and ribbon?
9. Save half way round, load: the shore already drawn still counts, and it can be paid.
10. The frame: the lines `SeaSentOver.Look`, `TradeInPlay.Update` and `ChartSheet.Update`, with and without the switch.

## The questions

Forty new ones, 49 in all, each with its answer. At most two sentences, in the villagers' way of talking; a test holds that, and keeps out what home never says and every word about where the story goes.

- Most are about the kinds of land a raft reaches from home: green downs, palms, red thorn, pines, jungle, mangroves, bird mountains, smoking cones.
- Each is about something the island maker gives every island of that kind: the sand's colour, what grows, what the rock is like. I checked them against its tables, not by looking at the islands.
- An island keeps its question until it is answered. If the rest of its shore is asked for later, there is another. (The played log had somebody ask the same thing twice.)
- I shortened six of the first round's lines to two sentences.

## One far town asks for another

The rules carry it, without a board: nobody up there has coins or tokens, but they talk to a crew that comes again. The city in the cave wonders about the one above the clouds, to a crew that has never been up there:
"They live over the rain, up on the roof. So what do they wash in? We argue it." After you have been: "In the cloud? By hand? Then that's why their blue runs. We'd guessed at tears."

Only with the switch. **Not the other way round:** the city above the clouds asking for the cave would tell where the river through the mountain ends. Under the sea nobody speaks.

## What is not right

- **Nobody has seen it in Unity**, and no two people have played it.
- **The second voyage is nearly always to the forest island.** It lies 6 km off in every world and is the only pine wood near: 8 of 10 worlds go there second. One crew sees it once, but two crews would tell the same evening.
- **You cannot look at the chart on the raft.** It lies in the village and by the ship's wheel only, so the red mark is seen before and after a raft's voyage, not on the way, as #1569's film wants.
- **Whoever stands nearest speaks**, so a man may say "I should have asked a mother", and the grower may talk of nets.
- **The far town's question has nothing to give for the answer**, no mark and no gift.
- The program's friends pick what pays most and take every token on their way.
- When the ship comes was not measured, as in the first round.

## What comes next

1. The PC's builder: the ten things above, then #1569's film.
2. A chart one can hold on the raft.
3. Something small in the cave city for whoever brings the answer.
4. The hour of the ship's launch with it on.

**For the user:** should a crew be able to look at its chart on the raft? Without that the red mark is only seen on land.

## Proved

- `SentOutTests`: two machines from the texts the game sends; either friend takes, shows and is paid; a late friend; a save; a save opened with the switch off; the sea read late.
- `SendsOutTests`, `WhyThereTests`, `KnownIslesTests`, `TalkRoundTests`, `CityVisitsTests`, `FirstEveningsTests` (a pair sent out). All of `Tests.Asks` (287) and `Tests.Goals` (261) pass.
- A look at the chart and the asks takes 0.003 ms, the board's tokens 0.05 ms; the board drawn anew 3.0 ms, 2.2 without the asks that send. In the core, not in Unity.
- Two players whose switches differ are told so, as for the trade (`SameWorld`).
- `node tools/check/unity-compile.mjs`: all 79 assemblies. The lint: no errors.

Again: `dotnet run --project core/Experiments/AsksThatSendYouOut -c Release -- evenings <folder> 2.6 [plain]` (five minutes for ten worlds), `sheets <folder>`, `questions <file>`, or `lands <worlds>`.

---

# The first round (brief 530)

Judged yes: out by one island and home by another, and a question only going there answers. Its evenings were told before the rule about kinds of land, so the "again" in them is what the second round mends.

## What was no longer so, and what I changed

| The issue says | Today | So |
|---|---|---|
| needs the board (#1554) and the chart's deeds (#228) | both built and in `develop` | used |
| the valley isle, 12.25 km off, is why the raft's reach is 13 km | it is not in the sea that is played | 13 km kept: each of the five worlds has islands between 8 and 13 km, and the raft with her shelter goes 14 |
| a find is an island not yet on the chart | the first crossing already shows nearly all within 13 km | looked for out to 20 km |
| a find ends with landing at home | seen from home's own hill, you would have to push off and land again to be paid | it ends as a chart's does: hold the chart up at the board |
| a find pays twice the way to the island | it comes up over the sea long before: one crew got 240 bronze for 3 km | it pays the way to where it comes up |
| carry is off, no second village | there is one, with parcels | left on, as it is |
| the board picks an island by the day's draw | since then all that is asked in a day lies on one shore (`NextShore`) | the shore to draw is that one |
| the island under the thing's picture | the token has no room below, for the coins | beside it |

## The hour, without the asks and with them

Two friends on worlds 1 to 5, the hour from when they are home from their first voyage. Before that they build, cross and carry the first parcel whatever the board says.

| | The game as it is | #1568 as written | Both mends |
|---|---|---|---|
| minutes under sail, of them over water they know | 33, **15** | 34, 15 | 36, **12** |
| longest with nothing new, minutes | **16** | 15 | **12** |
| new sights | 4.6 | 4.8 | 5.4 |
| new shores stood on | 1.6 | 1.2 | 1.6 |
| bronze | 387 | 525 | 427 |

**No more new shores than before**, and a tenth more pay. The gain is in the way home and in having a reason. Five hours are few: read the small differences with care.

## Five evenings

Told from the program's logs. The crew's feelings are mine; what happened is the log's.

### World 1

1. Home with a parcel, we bought a sail, a rack and a roof for the raft.
2. Three new tokens hung there: an island, another under a cloud, and a bird flying away.
3. Somebody had a bet that the first was a green mountain with its top wet.
4. We went before dawn, and met gulls over a shoal half way.
5. It was a mountain, and it was wet. We walked up to where you see everything.
6. From up there we saw the bird's island too. Nobody had told us to look from the top.
7. We did not go back the way we came: we went past the one with the cloud. It is a hill.
8. Home at dusk, chart up at the board, paid for all three. "And here was I, being polite to it for years."
9. By the fire they told us of another, and we met a mast standing out of the sea on the way.
10. *Dull:* that one is a jungle again, the board had no question left for it, and we would come home over the same water.

### World 2

1. Home, paid for flax and a parcel, and the raft got her three things.
2. The board had two islands and a bird.
3. "Trees standing in the sea," somebody's brother had said, and nobody believed him.
4. Eleven minutes out, a mast on the way.
5. Trees, standing in the sea.
6. We walked up, looked for the bird's island and did not see it. We kept that token.
7. Home past the island with the cloud, close under it, a little to one side of the way we came.
8. "Then he was right, and we all owe him a supper."
9. Next, a bigger one, farther off, with no neighbour to come home by.
10. *Dull:* seventeen minutes out to that one, and it was mangroves again.

### World 3

1. Home at night with flax and a parcel; rack and roof bought.
2. "There is smoke over that one of a morning, and nobody here knows whose."
3. The wind was against us: twenty-one minutes. *Dull*, but for a cask with somebody's mark on it.
4. The smoke was a farm's. Somebody lives there, and told us of a shore.
5. We walked to the view.
6. Home the long way, past the island all the birds go to.
7. Five minutes there, and fifteen more home, nearly all of it water we had not seen.
8. We held up the chart after midnight. "So somebody has the kettle on. Good."
9. "Young ones. Of course. I should have asked a mother."
10. One voyage was the whole hour, and it went round in a ring.

### World 4

1. Home, and the raft got everything at once.
2. One island on the board, with smoke over it. No second one lies by the way home.
3. A mast on the way out.
4. A farm, and somebody to talk to.
5. The view, then straight home. *Dull:* eleven minutes over water we had just crossed.
6. "One sleeps better with neighbours."
7. By the fire, another farm's smoke was told of.
8. The board had two this time: round green hills, and the cloud.
9. Seals on a rock half way.
10. The hour ended ashore on the green hills, with the cloud still to pass on the way home.

### World 5

1. Home, and the raft got everything.
2. "The wind brings brown dust off that one, on to my washing."
3. A bird on the board too, flying a long way off.
4. A whale breathed beside us.
5. The island was red, all of it.
6. We looked for the bird's island from the top. Too far. We kept the token.
7. *Dull:* home over the same nine minutes of water.
8. "Then it is that whole island I have been sweeping up."
9. By the fire they told us of dust again, elsewhere.
10. *Dull:* seventeen minutes against the wind, a mast, and red ground a second time.

## The dullest thing, mended twice

1. **The way home was the way out.** Now, where a second undrawn island lies so that the ring is at most 1.7 times the way there and back, half its shore is asked for as well. You have that by sailing past.
   Its way is paid only for what it is longer. A shore with such a neighbour comes first. An island nobody has drawn is asked for its shore and nothing else; what grows there comes later.
2. **It was the same job every time, for nobody's sake.** Each shore now comes with a question about the sign it really shows (cloud, smoke, birds, dust, or what its land is like), drawn over it on the token, and an
   answer when the chart is held up. None is used twice in a world; when none is left, none is made up. The bird's island can be seen from the top of the one you were sent to, so that climb has something to look for.
