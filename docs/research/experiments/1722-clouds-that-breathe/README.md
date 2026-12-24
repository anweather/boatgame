# Clouds that breathe: the wind round a shower (#1722)

**The question:** if a shower drew the wind in before its rain and blew it out with it, would a crew choose a side to pass it on?

**Verdict: not worth having as it stands.** The rule can be made big enough, but a crew could not learn it: **the game's own wind turns
twice as far by itself, in the same ten minutes, as a shower turns it.** Two strangers shown the pictures chose a side by where it was
bright, and saw nothing of the wind. It stays behind `-clouds-breathe`, off.

| | the raft | the ship |
|---|---|---|
| the showers as the sky has them now: one side against the other | about half a minute | under a minute |
| the showers made longer and rarer (what is built), the wind held steady: which side of its track one is on | **5.1 min** (3 or more in 36 of 50) | **5.1 min** (34 of 50) |
| the same, but turning aside only when it is first seen | **1.8 min** (3 or more in 10) | **2.4 min** (19) |
| in the game's whole weather: which side one is on | 4.2 min (27 of 50) | 4.4 min (27) |
| the same, turning aside when it is first seen | 1.1 min (10) | 1.6 min (18) |
| in the whole weather the side the wind blows to is the better | 30 of 50 | 31 of 50 |

Medians. "Which side one is on" is luck, or a course planned long before; "turning aside" is what a crew can still do. That is under the brief's three minutes.

**Why nobody could learn it** (900 m outside the rain, four sides of 50 showers): in the ten minutes before, the wind turns of itself by
57 degrees (middle; a tenth of the times by 160), and the shower turns it by 30. What a crew feels change points out of the rain 77% of
the time; the issue asked for nine in ten. A day is 20 minutes, so belts, breezes and fronts all pass in the time of one shower. And the
clouds go some 70 degrees off the way the wind blows.

**What would change the answer:** a wind that holds for the ten minutes a shower takes. That is a larger question than this one. Or the light storms
in place of the showers: they are wider, slower, and seen for 15 minutes; the brief said to leave their wind alone.

## The rule (`Sky/ShowerWind.cs`, `Sky/CloudsBreathe.cs`; `core/Tests.Sky/ShowerWindTests.cs`)

![from above](above.png)

- **While it grows** the wind is drawn toward it, most from ahead (2.6 m/s). **With the rain** cold wind runs out from under it behind a hard edge, up to 2.6 km ahead, weaker the farther, for 8 minutes after the rain; before the edge the wind drops by half; behind it is light air.
- It is a push laid on the weather's own wind, so the side the wind blows to gains and the other loses. Stronger for a wider shower.
- **To be seen in time a shower must live longer.** With the switch it grows for 10 minutes (not 2) and rains 6 to 15 (not 2 to 5), and showers stand 7 km apart, not 3.5. So the switch changes the showers too, not only the wind: a quarter as many, each raining three times as long.
- **It harms nobody.** No gust of it takes the wind past 11 m/s: under full sail, nobody touching a sail, no mast broke in 36 runs of the raft and 12 of the ship (heeled 35 and 23 degrees at most). A stronger wind is not raised, a storm's own wind is left alone.
- Read off the same showers the sky is drawn from; the host's setting is everybody's. Off, no shower and no wind differs.

## What one sees

![afternoon](afternoon.jpg)
![morning light](morning.jpg)

One of seed 1's own showers, by the sea bench: the game's shaders, no Unity. Showers come only in the afternoon, so the morning is the same moment lit by hand.

| Sign | |
|---|---|
| the shelf | the storms' own body and shelf, for a small one. **It reads as a dark slab and not as a shelf** |
| the rain | was lost: a shower is narrower than the strands the rain is drawn in. It is one strand now |
| the dark line | the storms' own (`-storm-on-the-sea`), told the very edge the wind has. From a deck only a hairline, and only from some 100 m |
| spray along it | white caps behind the line, as a storm's; no spray of its own |
| birds | those near the eye come down to 5 m over the water in the light place and the gust. Not pictured |
| the sail | goes slack, for the wind does |
| "It's holding its breath" | **not in the game:** nobody speaks aboard at sea; the village's talk is ashore |

**Two strangers** (fresh agents, not people; told nothing, the five afternoon pictures in order): both would pass **left**, "mildly", decided at the first picture, because it is brighter
there. "I saw nothing telling me which way the squall moves or which side has the better wind." Against the look: the dark cloud "a blurry cut-out" with hard edges and loose blobs,
the rain fades before the sea, a pale speckled band along the whole horizon hides which rain matters, the light place and the gust arriving "almost identical".

## How it was measured

`dotnet run -c Release --project core/Experiments/E1722 -- pass` (the wind held as it was at the first drop), `pass weather` (the whole weather), `harm`, `along`, `above`; about a minute each.
Fifty showers of 13 worlds. The boats go by the core's kept speeds (`docs/design/studies/W14/speeds-seed1.txt`), 60 or 90 degrees off the wind, timed so that held straight on they meet the shower's middle.
They are not steered by the evenings' crews of `second-evenings`, whose sums give a passage one speed and know no wind on the way. Becalmed a minute or more, the wind held: the raft in 16 of 50, the ship in 12; never without the rule.
The top row of the table is from the tuning, before the showers were made longer, and is not printed by the tool any more.
**Pushed off her way** was not counted.

**Not seen in Unity:** the frame's time with showers drawn as storms are, birds, sound (the wind's own, which follows the wind felt).

**Checks:** all 649 quick sky tests and the world's 253; of the 32 long sky tests, 30 seen to pass (of the other two, `StormPassTests` had not ended after six minutes on this machine and `AfternoonStormsMeasureTests` was not waited for).
The birds' tests that ask `Flocks` pass (34); the whole of `Tests.Life` did not end within 9 minutes here: 78 passed and none failed, and the ones left (the reef, fish, sharks, whales) read nothing changed here.
It compiles as Unity compiles, with the clouds' and the sky's shaders; the sea's shaders are not changed.
