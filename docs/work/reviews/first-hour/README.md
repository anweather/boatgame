# The first hour, minute by minute

Brief 563, 30 December 2026, branch `feature/the-first-hour`, on life-and-gravel with the next play build (`stack/play-full-speed`, cb6e06d3) taken in. **No Unity was here: a program walked the hour by the
game's own rules, and nobody has seen or played any of it.**

**In short.** The first eight minutes are good: something new every minute. The village is the next good five. Then the first job sends a crew 7.4 km over the sea, and it falls apart: **42 to 44 minutes of
water with one new sight in it, at night,** because nobody anywhere says that the sea goes by in 8 minutes for a crew that sits down. A user who plays 45 minutes this week ends on that water. Five things are mended behind
`-first-hour`, off. With them the other village is reached at minute 25 to 31 and not at 57 to 60, or never.

## How it was walked

`core/Experiments/FirstHour` (`first-hour <world> 2 1 2m 1m 2s 1s`): two, one alone, `m` with the mends, `s` a crew that finds out about sitting by itself. The beach's places, the sun with its first day's wait, the squall, the
raft's measured speeds, the wind, where each villager is and every word they say, the board, the stall and the coins are the game's. How fast one reads (25 s) or finds a coconut is mine, and the crew does
at once what it is shown: **a person is slower, wanders, and may find C alone.** Every minute of every crew: [world 1](minutes/world-1.txt), [2](minutes/world-2.txt), [3](minutes/world-3.txt).

## The hour as it is

The first eight minutes are the same in all three worlds to a few seconds; the worlds part only in who says what, and in which shore is told of.

| Minute (two; alone about one later) | What one sees, does, is told, is given |
|---|---|
| 0 to 5 | The palm, the crab, the smoke, the wreck. Four logs and the mast into the frame. The old camp and its lamp |
| 5 to 8 | Sailing for the smoke, huts coming up, a small gust, the squall, the mast gone, rowing in |
| 8 | The dock at half past five in the evening. **Nobody within 20 m**, 6 of 24 about |
| 9 to 13 | The board, coconuts, the first coins, a mat for the raft. Somebody speaks: logs and resin for a canoe. Torches for three people |
| 13 to 14 | Dark. All but five are abed by nine. The new mast is found by walking past it |
| 14 to 16 | A parcel and flax from the board, off at about midnight |
| **15 to 58** | **The sea. The other island comes up after 17 minutes, then 25 more** |
| 58 | The other village |

A crew that waits for the morning has the same hole later (16 to 26 minutes), with fishing before it.

## Findings, worst first

| | What | When, where | Where in the code |
|---|---|---|---|
| **1** | **Nobody says that time goes by for who sits.** 7.4 km is 42 to 44 minutes on one's feet and 8 or 9 sitting. The menu says only "Rest C"; the words at the foot come only to a crew one of whom sits already | from minute 15, all worlds, two and alone | `Menu/MenuWords.cs:69`, `Play/SittingAsks.cs:6` |
| **2** | **The parcel goes one way and they tell you another.** It is for the village at 334 degrees; at the same moment home tells of a shore at 188 (world 1), 173 (world 2), 272 (world 3). Neither the token nor the one who sends it says where it goes | minute 14 to 16, all worlds | the nearest shore is told (`Talk/Tales.cs`, `Nearest`), at the first pay (`Asks/Drawn/TradeInPlay.cs:377`); the token has no way on it (`Asks/AskToken.cs`) |
| **3** | **The first words anybody says send one for logs and resin for a canoe,** some 6 km off, with no mast. The user shelved the canoe on 1 December (`docs/work/RULINGS.md:418`) | minute 9 to 12, all worlds | `City/Game/VillageTalk.cs`, `Lacks` |
| **4** | **Nobody speaks of the new mast** before one has gone out and come back without one. Until it is found the raft only rows | minute 8 to 16, all worlds | `Land/VillageMast.cs`; the lines `+nosail` in `Talk/PeopleLines.cs` |
| **5** | **One lands at the emptiest moment of the evening.** At 17:30 between 6 and 9 of 24 are to be seen, at 18:00 it is 23; the two who sit at the dock's head come at 20:00. The first day waits so well that every crew lands at 17:29 to 17:38 | minute 8, all worlds | `City/Game/HomeVillageAlive.cs:122` (at home is indoors), `City/Game/HomeEvenings.cs:7` |
| **6** | **The night waits on the clock alone,** some 7 minutes, and nobody says that lying down brings the morning | minute 13 to 20 | `Play/PassingTime.cs` |
| 7 | A fish takes 6 minutes on average (a twitch in two minutes, one in three a fish), so the board's second job is 10 minutes for a pair and 14 alone. The float bobs meanwhile | from minute 14 by day | `Life/FishingLine.cs:11` |
| 8 | Nothing in the hour needs two. Two are quicker at logs and nuts; each could do all of it alone. The nearest to a thing done together is the oar and the sheet | the whole hour | not mended: #1782 is at it |
| 9 | Torches: three of the first things asked from a hand are the same torch for four bronze | minute 9 to 13 | `Talk/Errands.cs` |
| 10 | The second day's flax has a shore of its own that nobody names either: world 1 asks at 89 degrees while home tells of 188 | from minute 48 | as 2; **not mended** |
| 11 | At 20:45, in the dark, somebody says "Too hot. Later." | world 1 to 3 | `docs/design/cities/home/voice.json:120` |

"Two bundles within one days" was said too; it says "within a day" now, with or without the switch.

## Mended, behind `-first-hour`, off

No new button, no marker, no word on the screen, no chance: only who stands where and what they say. Both players must have it (the game says so if they do not).

| | Mend | What it is made of |
|---|---|---|
| 1 | Whoever has told you of a shore, or stands near as you take a job over the water, says it once: *"Slowly is fine, but sit down, all of you. Then the sea goes by like a nap."* | a line each for home's 16 grown ones |
| 2 | Home tells first of the village over the water, until you have been there. So the parcel, the way and what lies half way (gulls, seals, a mast in the sea) are on **one** line, and the middle of the sea is no longer empty | the rule that chooses the shore |
| 3, 4 | The first to speak says: *"Mast gone, mast gone! But there is a new one in the sand, there, where the dock begins."* The canoe is spoken of only to a crew that has brought logs | a line each |
| 5 | Two who work at the dock every morning stand there on the first evening too, hands free, till the fire is lit. They raise the first hand | their own morning places |
| 6 | After dark somebody says once: *"It will still be there. Lie down by the fire, and it is morning."* | a line each |

## Before and after

Minutes of play, of the first sixty. "Longest" is the longest stretch with nothing seen, done, told or given for the first time.

| | Mast stepped | Off with the parcel | At the other village | Longest |
|---|---|---|---|---|
| World 1, two | 14, now **10** | 15 at midnight, now 14 **at dawn** | 60, now **26** | 26, now **9** |
| World 1, alone | 15, **11** | 16, 17 at dawn | not in the hour, **29** | 26, **7** |
| World 2, two | 13, **10** | 14, 14 at dawn | 59, **25** | 27, **13** |
| World 2, alone | 16, **11** | 16, 16 at dawn | not in the hour, **27** | 25, **14** |
| World 3, two | 15, **10** | 16, 15 at dawn | 57, **28** | 25, **8** |
| World 3, alone | 16, **11** | 17, 18 at dawn | not in the hour, **31** | 26, **6** |

**What the mends do and do not do.** Nearly all of the gain is the sitting: a crew that finds it out by itself, with nothing mended, is at the other village at minute 24 to 32 too. The rest gives the
mast four minutes sooner, a face on the dock, one way and not two. There are still 31 to 40 minutes of the sixty in stretches of three minutes and more with nothing new (41 to 45 before): the way home from the other village
is the worst now (world 2: 13 minutes, strong wind, seated).

## For the user's test

In the order in which the hour comes. Please do not read the findings above first.

1. On the beach: was there a moment when you did not know what to do next?
2. As the mast broke: did you think it was your fault?
3. On the dock: did anybody notice you, and what did you believe you were meant to do?
4. When it got dark in the village: what did you do, and was it fun?
5. On the way to the other island: how long did it feel, and did you know where you were going?
6. When you stopped: what would you have done next, and would you have wanted a friend there?

## What is right, what is not, what comes next

- **Right:** 14 new tests and the talk's, the asks', the village's nights' and trade's, the switches' and the first evenings' quick one pass; the lint has no errors; all 87 assemblies compile as Unity would. Off, nobody's day, words or shore change (a test holds the day and the shore).
- **Not proved:** seen in Unity, by nobody. Whether 48 new lines sound like their people; whether two at the dock's head stand in the raft's way as she comes in. The long tests were not run. Pictures: none, for want of Unity.
- **Not mended:** 7 to 11, and a friend: the hour is no better for two than for one.
- **Next:** the PC lands once with `-first-hour` and looks at the dock at 17:30. Then the user says whether it goes on for everybody. For question 5 it is worth playing **without** it first: that is the finding to check.
  After that, one thing for two on the first evening, from #1782's keepers, at minute 13 to 14 where the village goes to bed.
