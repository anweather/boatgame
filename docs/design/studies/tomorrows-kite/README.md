# Tomorrow's kite (brief 381)

What the city above the clouds is **for**: a kite that flies in the wind there will be a day later. A try on a page of its own, `pages/tomorrows-kite`; the rule is
plain C# (`Sky/TomorrowsKite.cs`, held by `core/Tests.Sky/TomorrowsKiteTests.cs`). It is not in the game and has never been seen in Unity.

![](1-first-sight.jpg)
A little after noon and not a breath of wind. Two kites are tied to one beam. One hangs like a rag. The blue one pulls east.

## The answer

1. **Yes, it is the peak's thing to do.** Four strangers of four said what the two kites are, two of them told nothing at all, not even its name; each came to it by watching time go by, and each would take the blue one to sea.
2. **The deed is hanging out the washing.** Up there it takes a day to dry. Hung where the wind *will* blow out over the edge it streams free; hung where it will blow in, it tears loose and is gone. The neighbour's child
   hangs by the pale kite, loses a sheet, and calls "It blew the other way yesterday!" That teaches more than anything one does oneself.
3. **It belongs on the quay, not at the stern.** At anchor or ashore it is right every time. On a raft that sails on, the wind it showed is the wind she meets a day later in only 36 to 41 of 100 cases; today's own
   wind is as good a guess in 26 to 38. Section 3.

## 1. What one does

| | |
|---|---|
| ![](2-the-basket.jpg) a wet sheet from the basket | ![](3-hung.jpg) four bars, one at each edge of the rock |
| ![](4-next-day.jpg) the next day the wind is there | ![](5-the-other-way.jpg) every kite in the sky one way, the blue one the other |
| ![](6-gone.jpg) the wind blows in on the child's sheet, and it goes | ![](7-in-the-hand.jpg) the string in one's own hand |

- **Two kites, never explained.** The kite maker says only: "Never mind the blue one. She's always early." What the *washing* wants is said plainly ("Blown out over the edge, it dries. Blown in over the rock, it goes."), what the kites are is not.
- **Hands:** a wet sheet from the basket, on to a bar, off again when it is dry. The small ring is the game's own; no mark, no count.
- **Sitting lets time run** by the game's own pace, twice as fast here: a day in some 45 seconds, the night with one's eyes shut.
- **Nobody says "well done".** The child asks "How did you know?" After the second sheet that streams, the maker unties the blue kite and holds out the string. One can walk down into the town with it.
- **With a friend** each sees what the other hangs, and time is the same for both (`tools/kite-page/two.mjs`, two pages of one browser with a stand-in for the room, a seventh of the words lost). No two people have tried it.

**The day it begins on** is day 27 of world 1, chosen, not made: a dead calm all afternoon, east the next day at the same hour, west the day after. Nothing is bent for the page but one thing: a storm that stands over the peak itself
is drawn at 1.9 times its own width away, or one would stand inside it.

## 2. By the game's own rules

The page runs the game's weather, turned from its C# (`tools/walk-code`), and holds .NET's numbers to the bit: 150 moments in each of worlds 1 to 3, none differing
(30 of them in the test). Two did at first, in how gusty it was, and that was a fault in the turner itself: `return table[key] = value` gave nothing back. **Every page made with it before 24 December 2026 has that fault;** the walking
page's `rules.js` is made again here. The clouds round the rock are given
that world's own storms where they stand. To get there the turner learnt what the weather is written with: tables by one's own key, plans made once, an indexer written to, and the wide hash by heart, which made it twice as fast.

Sixty days in each of three worlds, by daylight, at the peak's own place:

| World | The two kites differ | On so many days at some hour | For half the day or more | One flies, one hangs | They point opposite ways |
|---|---|---|---|---|---|
| 1 | 58% of the time | 58 of 60 | 41 | 17% | 26% |
| 2 | 53% | 57 of 60 | 36 | 30% | 6% |
| 3 | 58% | 59 of 60 | 33 | 39% | 12% |

*Differ* means to the eye: over 40 degrees apart, or 18 degrees higher or lower on the string. **The next day the pale kite stood as the blue one had, every time:** they are the same sum, asked twice.

## 3. On the raft (paper only)

180 moments a world (8, 12 and 16 o'clock on 60 days), 9 to 39 km from home, on a course fixed by the seed.

| | World 1 | World 2 | World 3 |
|---|---|---|---|
| **At anchor or ashore:** what the blue one showed came true | 100% | 100% | 100% |
| **On a raft, 3 m/s:** it came true where she then was | 37% | 36% | 41% |
| today's wind as a guess | 29% | 26% | 38% |
| **On a ship, 6 m/s** | 33% | 26% | 34% |
| today's wind as a guess | 26% | 27% | 34% |
| **Before leaving:** today is bad for the course and tomorrow good | 18% | 24% | 17% |
| today is good and tomorrow bad | 15% | 14% | 6% |

- **Why:** in a day a raft is 3.6 km on, in other belts and other islands' breezes. The kite says what will blow *here*, and she is no longer here.
- **What it is good for:** on 23 to 38 mornings of 100 it says something today's wind does not: wait a day, or go now. It also says on which side of an island to lie tonight.
- **Gales were too few to judge** (17 m/s and more: 0 to 1 in each row), so whether it warns of a storm at sea is not known. At anchor it must.
- **So:** let it be flown from the quay, the beach and the anchored boat. At the stern under way it should be allowed, and be wrong; a crew that learns why has learnt something true about weather.

## 4. Four strangers

Agents that saw one picture at a time (`tools/kite-page/play.mjs`) and could read nothing else. The first two were told the page's title and first words, which say the answer; the last two were told only the keys. Each round was mended before the next.

| Round | What are the two kites? | When did they know? | Would they carry one? | Mended after it |
|---|---|---|---|---|
| 1, with the title | "The white one flies in the wind there is now. The blue one flies in a wind that hasn't come yet." Some hours ahead, they thought | when the wind came and the white one joined the blue one, the same afternoon | "Yes, the blue one, without hesitation" | another day to begin on, calm till night, so that it is a *day*; the child loses a sheet in sight; a dead kite hangs straight down; the basket stands where one comes in |
| 2, with the title | "The wind this spot will have at the same time tomorrow" | the second day: every white kite one way, only the blue one the other | yes: "whether to leave tomorrow and which way, or which side of an island to anchor on" | what the washing wants is said; the maker says "Dry. And still here." |
| 3, told nothing | "Cream = now, blue = coming", about a day | "She's always early" was heard as a warning against her; at sunset the blue one swung round while all else was still, and in the morning the pale one flew | yes: "the one they tell you to ignore is the one a sailor wants" | *out* and *in* said by edge and rock; the night not black; "Still wet, that." |
| 4, told nothing | "The white kite flies in the wind that is blowing now. The blue kite flies in a wind that hasn't come yet"; how far ahead stayed open | the first morning: "The kite that had hung dead was suddenly up, doing what the blue one had done all the day before". Until then they had it backwards | "The blue one, without hesitation. The white one tells me nothing that a flag, smoke or my own sail doesn't" | the maker asks one to sit; a bar takes a sheet from close by; a lighter night. **Not seen by anybody since** |

**What a friend would be told:** "You stand on a rock above the clouds with two kites on one line, and slowly find out that one of them is flying in tomorrow's wind." (4) "You hang out washing on a rock above the clouds, and slowly find out that the kite everyone tells you to ignore already knows tomorrow's wind." (3)

**What none of them could say** is which bar is right for which wind. The washing works as a story about the child who goes by today; as a puzzle of one's own it is mostly luck the first time.

**The best moments:** the child's sheet tumbling away over the clouds (2); all the kites one way and the blue one the other (2); the blue one turning at sunset while everything else is still (3); the pale one joining the blue one (1).

## 5. Weak still

- **How it runs on a real card is not known.** It was made without one. What it adds to `pages/peak` is small: some 0.2 ms of sums for each sheet on this machine, a handful of draws. The clouds are the cost, as they are there.
- **It opens in about 8 s** at 10 Mbit/s here, on a machine that was busy. The first five days' weather is told beforehand; from 25 s on a worker works out the days after them, eight in half a minute.
- **Nobody has listened to it.** The wind one hears follows the day's wind now; nothing was made for the sheets.
- **The wait:** a day is some 45 seconds of sitting, and the middle of the first day is dull (2 and 3).
- **By night** land and sea breezes turn both kites, and one who watches closely can take "early" for hours.
- Shadows have steps, and the washing in its basket looks like paper.

## 6. What a builder with Unity does

1. `TomorrowsKite.Tomorrow(seed, place, world, pace, systems)` is all the kite needs: a way, a speed and the gusts; `Rise` says how it stands. It costs what one look at the weather costs (3 ms at worst in the count, planning new days with it), so ask a few times a second and ease between.
   Give it `Systems` of its own.
2. The sheet: `Dry`, `Lost` and `Free` by the days it has hung and the way its bar faces. The cloth itself is the game's to choose.
3. A kite in a hand is a held thing (D7): no button. Its string is the ropes'.
4. The two kites on the net's frame at the kite maker's rock, four bars, a basket; the page's places are at the top of `tools/kite-page/page/kite.js`.

## 7. For the user to decide

1. **Is the kite the peak's gift?** *Yes: four strangers of four would carry the blue one.*
2. **May it be wrong under way?** *Yes: it says what will blow here. Say so once, by the maker, or let a crew find out.*
3. **Is it given, or sold?** *Given, for two sheets saved. The study of the three cities had it sold.*
4. **The page's title gives the answer away.** *Keep it for finding the page; in the game nobody should call it anything but "the blue one".* The two who were not told a name called it "Always Early" and "Tomorrow's Wind".

## Where it is

- The page: `node tools/kite-page/make.mjs <new folder>` (a minute; `--push pages/tomorrows-kite "what changed"`). It takes the made town from `pages/peak`; when that page changes, `swaps.json` may need a word changed, and says which.
- To play it on a machine without a card: `play.mjs`; the film: `film.mjs`; the tests: `node --test tools/kite-page/kite.test.mjs`.
- The counts: `dotnet run --project core/Experiments/TomorrowsKite -c Release -- count`, and `sea`.
- [The film](film.mp4), played by a script.
