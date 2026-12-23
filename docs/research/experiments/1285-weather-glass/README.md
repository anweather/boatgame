# #1285: a weather glass a crew can hold

**The question:** would a weather glass (a barometer) a crew can hold, its level the pressure where they stand, let
them call a front when the sky can't be read: at night, in fog, or under a deck of cloud? The issue asks for a paper
play with people. This answers the half that numbers can: when the glass alone would tell of a front, against when the
crew's own eyes and skin would, and how often the glass falls with no front behind it.

**Verdict: needs a play to tell.** The glass does beat the crew's own signs by minutes that matter, but only for one of
the two fronts, and half its falls have no front close behind them.

- **A warm front: yes.** The needle tells of it 15 minutes ahead. In fog a crew first feels it 2 minutes ahead, so the
  glass is five minutes or more ahead of them in 70% of passages. On a night with no moon it is in 49%.
- **A cold front: no.** This is the one with the squall, and the glass tells of only 29% of them beforehand. The
  pressure hardly moves until the front is there, and then it jumps.
- **A storm: never.** Storms don't touch the pressure, and at any one place they come more often than fronts: one in
  1.6 hours of play, against one in 2.5. The glass had been falling before 31% of the storms, and before 31% of all
  moments.
- **Its falls:** 49% had a front behind them within half an hour, and 62% within the hour. Nearly every fall did mean a
  low going by, but often the low's fronts passed somewhere else.

In play that is not often. At one place, as the hour and the cloud really were, the glass would put a crew five minutes
or more ahead once in 8.5 hours, and fall with no front in the next half hour once in 5.

## Against the bar

1,520 fronts of 246 lows, at 16 places of the open sea in the weather of seeds 1, 2 and 3. The bar was set before the
first run and is at the end of this file.

| | asked for | found | |
|---|---|---|---|
| at night or in fog, the glass five minutes or more ahead of the crew's first other sign, for one kind of front | half the passages | warm fronts: 70% in fog, 49% at night (cold fronts: 19% in either) | met, in fog |
| the same as it really was, both kinds of front | a quarter | 30% | met |
| falls with a front behind them within 30 minutes | half | 49% | just missed |

No "don't" line was crossed. The miss is too small to lean on: each seed alone gives 47 to 51%. But none of the four
other choices tried of "a fall a crew can see" meets all three either. Keener eyes get more warning and more empty
falls, and looking more or less often trades the same way:

| the needle must fall, in 5 minutes | five minutes ahead in fog, warm fronts | as it really was, both kinds | falls with a front behind |
|---|---|---|---|
| 1 hPa (3 degrees) | 86% | 47% | 32% |
| **2 hPa (6 degrees), the bar's** | 70% | 30% | 49% |
| 3 hPa (9 degrees) | 47% | 17% | 61% |

## What to do with it

**Don't build the glass yet.** The paper play is the next step, and two things should be settled before it:

1. **Mend the drowned first sign** (#1284: the storms' own cirrus hides the warm front's). Part of the glass's lead is
   only that flaw. With the storms' cloud kept out of a front's sky, the 30% falls to 23%, under the bar's quarter, and
   by day the crew's eyes are ahead of the glass.
2. **Decide what the glass should say of a storm.** Today it says nothing, so a steady needle under a storm's cirrus
   would teach a crew that no harm is coming. A storm that pulled the pressure down as it came would mend that. It is
   the user's to decide, and nothing here measures it.

### What the paper play would ask

**With the glass in hand, does a crew call a front it can't see coming, without running from every empty fall or
trusting a steady needle under a storm?**

- **Who and how long:** two pairs, about 25 minutes. Both get the same cards; one pair's cards also show the dial.
- **The cards:** eleven strips of cards a minute apart, taken from the seed's weather by a rule and never picked for
  effect:
  - four warm fronts nobody can see coming, two in the dark and two in fog;
  - four falls with no front behind them, as many as really come;
  - one warm front by day, one cold front at night, and one storm under a steady glass.
- **What they say:** at each card, carry on, shorten sail, or run for shelter.
- **Take it if** the pair with the glass calls three of the four hidden fronts five minutes sooner than the other pair,
  runs for shelter at no more than one of the empty falls, and by day still names a cloud first.
- **Don't if** they run from the empty falls as readily as from the fronts, or carry on into the storm because the
  glass is steady.
- **What it can't tell:** whether anyone looks at a glass on a moving deck. Only the game can.

### What the held thing would be

A ship's barometer the size of a hand. It is found, not made, as the compass is (ADR 0016), so the first trips are
read by the sky alone. It needs no new button (D7): one hand holds it, raising it shows the dial, as with the chart,
and lowering it leaves the marker where the needle stood. So each look shows the change since the last. At night it
wants a light, which costs the crew a second hand. It should read the weather only. A real one falls 1 hPa for every
8 m climbed, which on a hill or a mast would swamp the weather.

The dial at its true size on a 1080-line screen, 12 cm across and 45 cm from the eye. In the second one the needle is
the bar's 6 degrees below its marker, 11 pixels at the tip. (Its 18 minutes is the middle one of the 86% of warm fronts
the glass told of; the 15 above counts the ones it missed as well.)

![the dial at four moments](dial.png)

### The real task, only if the play says take it (size M, in Unity)

1. Make `WeatherCells.Pressure` readable, beside `Wind`.
2. The glass as a found thing held in a hand, its place fixed by the seed. The needle is the pressure where the holder
   stands, averaged over a minute, 3 degrees to a hPa.
3. Only the marker is saved and sent to the others. The rest comes from the seed, the clock and the place (D2, D3).
4. A core test that holds the fall ahead of a warm front, and a picture that shows 6 degrees can be read at arm's
   length by day and by a light at night.
5. "Weather glass" and "marker" in the glossary.

## Found on the way, for the curator

**In the dark or in fog, a cold front's squall often comes unannounced.** Of the 550 cold fronts far enough behind the
front before them to judge, half gave the crew under a minute's notice on a night with no moon or in fog. By day it was
7%. The glass helps some: with it in hand, a third still came with under a minute's notice. What a crew does have in the
dark is the warm front, which went by first for 80% of all cold fronts, about 22 minutes earlier. Whether that is sign
enough for D2's rule is a design question.

## What was measured

**The needle round a front.** Ahead of a warm front it falls faster and faster. Ahead of a cold front it only creeps,
and then jumps: a 2 hPa rise in five minutes showed behind 89% of the cold fronts, 3 minutes after the line. The jump is
no proof either, though: 60% of such jumps had no cold front just before them.

![what the needle does as a front goes by](round-a-front.png)

**The warning each gives**, in minutes before the front's line. The crew's rows are the first of what they see and what
they feel. "The middle one" is the passage with as many above it as below; a front nothing told of counts as 0.

![minutes of warning before a front](warnings.png)

| | warm fronts: middle one | the glass ahead by 5 or more | behind by 5 or more | cold fronts: middle one | the glass ahead by 5 or more | behind by 5 or more |
|---|---|---|---|---|---|---|
| **the glass** | 15.4 | | | 0.0 | | |
| by day | 15.3 | 35% | 26% | 11.7 | 13% | 51% |
| by day, the storms' cloud taken away | 23.5 | 20% | 42% | 13.7 | 12% | 55% |
| at night, no moon | 11.0 | 49% | 13% | 0.5 | 19% | 7% |
| in fog | 2.4 | 70% | 0% | 0.4 | 19% | 6% |
| as it really was | 10.8 | 44% | 18% | 9.1 | 14% | 47% |

- **The glass is best near a low.** Within 15 km of the low's middle it tells of a warm front 28 minutes ahead, and
  beats even the day's sky (20 minutes). Past 45 km out along the front it gives 3 minutes, no more than the eyes do.
- **The sky often can't be read.** Of the 41 minutes looked at before a front, 13 were dark with no moon, 9 had fog that
  hid the sky, and 24 had a deck of low cloud overhead.
- **An empty fall isn't quite empty.** In the half hour after one, the wind got up a level or more 45% of the time (30%
  after an ordinary moment), a low's rain fell 18% (4%), and neither those nor a storm came 32% (44%).

Every table is in [numbers.md](numbers.md), and each passage has a row in [passages.csv](passages.csv).

## What was built

`core/Experiments/E1285/` only reads the core, and changes nothing the game runs:

- `FrontRead.cs` reads the pressure and the fronts as #1284's program does, by reflection, so they are the game's own
  sums. Read again here, #1284's nine kept traces agree in all 28,188 numbers.
- `Watch.cs` stands a crew at a place for days, finds each front, fall and storm, and times each sign.
- `FromDeck.cs` is what the crew sees and feels, and `Glass.cs` the needle and its rule.

Run it from the repository's root (about 3 minutes on the Mac):

```sh
dotnet run -c Release --project core/Experiments/E1285 -- docs/research/experiments/1285-weather-glass
```

With `240 1,2,3 <another folder>` after that it also writes out #1284's nine passages, a row every half minute: the
start of the play's cards.

## Rounds

1. **A storm's wind taken for the front's.** The first trial had a cold front "felt" 19 minutes ahead, as a storm came
   over. The bar counts a sign only when the front does it, so a change of wind that comes with a storm, a calm or a
   fog no longer counts.
2. **Too few lows.** The first run (seed 1, 60 days) gave 98 fronts from only 16 lows, and 45% of falls with a front
   behind them. It was widened to three seeds of 240 days, the size fixed before looking.
3. **Two choices tried on seed 1, not kept in the program.** A crew that feels a change of wind half as big moves the
   warm fronts' shares from 56 to 55% at night and 77 to 76% in fog. A glass credited whichever low moves it: 57% and
   78%.

## What this can't say

- **No person has looked at it.** Whether a crew would use a glass, or stop watching the sky, is the play's question.
- **The sky's signs come from the sums, not from pictures.** That a veil shows 20 degrees up, that the stars go out
  behind it, and that the cold front's roll shows 20 km off are read from the shader's numbers and #1293's pictures.
  Nobody has judged them from a deck in the game.
- **The crew stood still.** A boat at 4 m/s, against a front's 16, would meet each front somewhat sooner or later than
  these minutes say, and see its needle fall somewhat faster or slower.
- **In fog, the wind is the seed's.** The game's fogs come only in light wind, so "in fog" is a front with the sky
  hidden, not a fog the game would really lay there. "As it really was" has the real fogs.
- **Open sea only,** with no land or sea breeze, at the default pace.

## The bar, set before the first run

**The glass.** A ship's barometer in the hand, 12 cm across. Its needle turns 3 degrees for each hPa, as a real one's
does (28 to 31 inches of mercury round most of the dial). The pressure is the game's own (`WeatherCells.Pressure`) at
#1284's scale, where a full low is 28 hPa deep. The needle follows the pressure averaged over the last minute, as the
issue proposes.

**A fall a person could see.** The crew sets the marker hand on the needle and looks again five minutes later. The
glass *tells* when the needle stands 2 hPa or more below the marker: 6 degrees, the step between two minutes on a
clock's face. The run is repeated at 1 and 3 hPa, and with looks 3 and 10 minutes apart, to see whether the answer
hangs on this choice.

**A front passes** when its line crosses the place, counted as the game counts it (`WeatherCells.Fronts`: the low at
0.3 of its full depth or more, the place along the front's first 60 km). Warm and cold fronts are kept apart. Each is
looked for from an hour before it, or from eight minutes after the front before it at that place if that is later: the
last front's own wind is felt for three minutes behind it, and a five-minute look must not reach back across it. The
glass is given a front only when that low is what makes the needle fall so far, the rule the sky's signs get below.
Every sign, and every fall, must hold for a minute.

**The sky's first sign, from the deck.** Where there is doubt the sky gets the benefit of it. A sign counts only when
the front adds it: the same sky is worked out with and without that low, and the front must add 0.4 or more (the
game's own level for a sign, `WeatherAhead.SignAt`). So a front's cirrus inside a storm's cirrus is not a new sign,
which is #1284's finding. Low cloud hides what is behind it wherever the game's own words call the sky shut
(`WeatherHere.Summary`: overcast or stratus over 0.4, humidity 0.8 or more, rain over 0.4).

- **By day**, for a warm front: its cirrus overhead (the sky draws cirrus as strong as it is where the crew stands), or
  its high veil (9 km up) or grey veil (4.5 km up) 20 degrees or more above the horizon on the side the front comes
  from. For a cold front: its roll of cloud 20 km off or nearer, where #1293's pictures show it, if the air lets the
  crew see that far.
- **At night**: only the stars going out. The grey veil at 0.4 takes about half of a star's light; the high veil and
  the cirrus take less, so they don't count. For a cold front: its roll, about 3 km high, once it stands 20 degrees up,
  8 km off.
- **In fog**: nothing of the sky.
- **As it really was**: the hour, the moon (up and at least half lit counts as day), the fog and the cloud as the seed
  has them at that place then.

**Felt on deck, in any light:** the wind up by a wind level within five minutes, or turned 45 degrees and blowing at
level 1 or more, or rain; again only when the front is what does it. In every case the crew's first other sign is the
sky's or the felt one, whichever comes first.

**What decides it:**

| | yes, all three | don't, any one |
|---|---|---|
| at night, or in fog, the glass tells five minutes or more before the crew's first other sign | in at least half the passages of one kind of front | in under a quarter of either kind, in both |
| the same as it really was, both kinds together | in at least a quarter | in under a tenth |
| the glass's falls with a front behind them within 30 minutes | at least half | under a third |

Anything between is "needs a play to tell". Five minutes is the last moment #1143 found worth turning at: a slow boat
that turns five minutes before a storm still clears it about half the time.
