# W15: sea currents between islands (a study, nothing in play changed)

The user, 2026-11-29 (`docs/work/RULINGS.md`, "Rowing into the wind and the long passages"): **fast sea currents between
islands, running both ways, read by foam and kelp: find the current and you are carried, whatever the wind.** This is
the study before currents are built: where they run, how fast, which way, the signs at their edge, and the passage times
to Rik and the next three cities with them, by raft and ship, with numbers from the core and a chart of seed 1.

**It leans on W14** (`../W14/README.md`): the streams run down W14's wind belts, so the currents and the belts are one
world's pattern, and W14's passage model, cities and ways are used as they are. Its numbers are given both in today's
wind and with W14's belts.

Built on `u1-sailing-test` (9b97c2ad) with .NET alone. Printed by one tool line:

```
dotnet run --project core/Islands -c Release -- currents 1     # about 6 minutes on 4 cores
```

Its whole print is [passages-seed1.md](passages-seed1.md); the chart is [currents-seed1.png](currents-seed1.png) (the
four passages) and [currents-seed1-rik.png](currents-seed1-rik.png) (the start to Rik, closer).

## In short

- **Streams 0.9 m/s down the middle of each wind belt, the two belts' streams side by side running opposite ways; channel
  currents to 1.9 m/s between islands under 4 km apart** (74 of them in the sea round the four passages on seed 1).
- **To Rik the currents help a little:** its way runs north-west across the belts and meets one stream, so the raft is
  carried 2.3 km of 20.7. In today's wind the raft's median falls from 85 to **67** real minutes hurried (49 to 80 by the
  hour it leaves), the ship's from 43 to 42 (37 to 27 leaving at 7:00 of a new world).
- **Along the belts they carry a long way.** To the fourth city (89 km east-north-east) in today's wind the raft rides
  the return belt's stream for 46 km of a 110 km way: **305 → 231** minutes; the ship 173 → 149.
- **With W14's belts and the currents together:** the raft to Rik **39** minutes (36 to 40), the ship **23**; the raft
  to the second, third and fourth cities 108, 133 and 178 (today 185, 180 and 305); the ship 60, 81 and 105 (today 102,
  109 and 173). Against the belts alone the currents take 2 minutes off Rik and 28 and 12 off the third and fourth
  cities' raft passages.
- **The cost:** a crew going for the current sails farther (to the fourth city 100 to 110 km instead of 89), and a
  crew that misjudges the wind gains nothing (the ship to the second city in today's wind, below).

## 1. Where the currents run, how fast and which way

`core/World/SeaCurrents.cs` (a study class, not called by play; tests in `core/Tests/PassageStudyTests.cs`):

- **Streams, the world's lanes.** A stream runs down the middle of each of W14's wind belts, with the belt's wind: west
  in a trade belt, east in a return belt, along the belt's wave. **0.9 m/s** (1.75 knots) within 1.5 km of the belt's
  middle, fading to nothing 1 km beyond. So **two streams side by side run opposite ways**, about a belt's width (17 km
  on seed 1) apart: the user's "running both ways", out in one and home in the other.
- **Channel currents, between near islands.** Where two islands' shores lie under 4 km apart (each island at least
  150 m across; its size taken as its recipe's radius), a current runs through the gap, across the line between them,
  the way the nearer stream runs (so the water's pattern holds together). **1.2 m/s at a 1.5 km gap, faster the
  narrower** (to 1.9 m/s, 3.7 knots, at 940 m and under; 0.7 m/s at 2.5 km and over), as wide as the gap and fading
  past the islands' ends. Seed 1's sea round the four passages holds 74 such channels.
- **Fixed by the seed and the islands' places, steady.** They do not turn with the hour. With a 20-minute game day a
  current that turned with the tide (four times a game day) would turn every 5 world minutes, and on a passage of world
  hours it would carry a boat nowhere; so the proposal keeps them steady (a question below).
- **Round headlands** (a stream bending and quickening round an island's point) are not in these numbers: the model's
  stream runs straight past the islands. A question for the build.

How fast against the boats (inferred): the raft makes 1 to 3 knots through the water in a level-1 to level-2 wind, the
ship 4 to 9. A 1.75-knot stream about doubles the raft's way in light air and adds a quarter to the ship's; a 3.7-knot
channel is faster than the raft sails, and the raft cannot stem it.

## 2. The signs at the edge

Every current is fixed and every edge is visible before the boat is in it (the rule of no chance):

- **A line of foam** along the edge where the moving water meets the still: the white lines on the chart. Seen from the
  deck a kilometre off, as the sea's foam is drawn today (`docs/sea-and-waves.md`).
- **A change of colour**: the stream's water bluer and clearer (it comes from open sea), a channel's greener and murkier
  (shallows stirred).
- **Kelp and drift** gathered along the edge, and the **birds** working it (fish gather where the waters meet); a raft of
  kelp moving past an anchored boat shows the way the water runs.
- **Short, steep ripples** (a tide rip) in a channel where the current runs against the wind.
- **The chart, once learned:** a stream is where it was; the streams lie in the belts' middles, so a crew that knows the
  belts knows where to look.

## 3. The passages with currents

The same departures as W14's (32 for each passage: 0, 6, 12 and 18 world hours after a new world's 7:00, at every
third game hour), C70's hurry, the median and the range of the hurried real minutes. "Carried" is how far the current
took the boat along its way (the median). The belts alone are W14's numbers, for the comparison. (Checked: printed by
the tool; the minutes inferred from the core's speeds.)

| # | boat | wind and sea | way km | hurried real min: best | worst | median | from 7:00 of a new world | plain world h, median | carried km | headwind |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 (Rik) | the raft | today | 20.7 | 51 | 89 | 85 | 87 | 10.6 | 0 | 4% |
| | | currents, today's wind | 20.7 | 49 | 80 | **67** | 76 | 8.0 | 2.3 | 4% |
| | | belts alone (W14) | 21.9 | 39 | 43 | 41 | 42 | 4.6 | 0 | 5% |
| | | belts and currents | 21.9 | 36 | 40 | **39** | 40 | 4.2 | 1.6 | 4% |
| | the ship | today | 20.7 | 35 | 54 | 43 | 37 | 5.0 | 0 | 3% |
| | | currents, today's wind | 20.7 | 27 | 49 | **42** | 27 | 4.9 | 1.5 | 4% |
| | | belts alone (W14) | 20.7 | 19 | 24 | 23 | 21 | 2.5 | 0 | 7% |
| | | belts and currents | 20.7 | 19 | 24 | **23** | 20 | 2.5 | 0.7 | 6% |
| 2 | the raft | today | 50.7 | 160 | 192 | 185 | 188 | 20.5 | 0 | 62% |
| | | currents, today's wind | 62.1 | 137 | 169 | **161** | 168 | 15.7 | 18.3 | 44% |
| | | belts alone (W14) | 52.2 | 101 | 114 | 108 | 114 | 12.2 | 0 | 22% |
| | | belts and currents | 53.8 | 99 | 113 | **108** | 107 | 10.8 | 2.6 | 29% |
| | the ship | today | 50.7 | 95 | 128 | 102 | 104 | 11.3 | 0 | 68% |
| | | currents, today's wind | 54.6 | 97 | 131 | **104** | 122 | 11.1 | 7.8 | 62% |
| | | belts alone (W14) | 51.9 | 52 | 61 | 58 | 59 | 6.3 | 0 | 24% |
| | | belts and currents | 51.6 | 56 | 66 | **60** | 66 | 5.8 | 0.7 | 31% |
| 3 | the raft | today | 81.1 | 167 | 217 | 180 | 203 | 23.0 | 0 | 9% |
| | | currents, today's wind | 93.7 | 165 | 202 | **181** | 181 | 22.3 | 18.5 | 14% |
| | | belts alone (W14) | 90.0 | 150 | 166 | 161 | 164 | 19.6 | 0 | 27% |
| | | belts and currents | 103.4 | 129 | 146 | **133** | 145 | 16.2 | 18.7 | 12% |
| | the ship | today | 81.1 | 81 | 116 | 109 | 115 | 13.9 | 0 | 9% |
| | | currents, today's wind | 92.7 | 97 | 127 | **113** | 115 | 13.8 | 13.8 | 16% |
| | | belts alone (W14) | 97.2 | 82 | 93 | 87 | 87 | 10.3 | 0 | 14% |
| | | belts and currents | 102.8 | 78 | 85 | **81** | 80 | 9.6 | 11.7 | 11% |
| 4 | the raft | today | 88.9 | 286 | 327 | 305 | 320 | 33.6 | 0 | 24% |
| | | currents, today's wind | 110.5 | 212 | 240 | **231** | 235 | 21.4 | 46.5 | 30% |
| | | belts alone (W14) | 91.7 | 185 | 194 | 190 | 191 | 19.3 | 0 | 18% |
| | | belts and currents | 100.3 | 168 | 182 | **178** | 182 | 15.5 | 24.9 | 15% |
| | the ship | today | 88.9 | 149 | 211 | 173 | 205 | 17.7 | 0 | 24% |
| | | currents, today's wind | 100.0 | 136 | 156 | **149** | 148 | 13.3 | 26.6 | 30% |
| | | belts alone (W14) | 101.2 | 117 | 128 | 122 | 125 | 11.1 | 0 | 14% |
| | | belts and currents | 105.0 | 100 | 109 | **105** | 103 | 9.3 | 19.5 | 17% |

The hour of the game day to leave at moves a passage 1 to 5 minutes here too (the tool's print, "best game hour").

What it says (inferred):

- **The currents help most where the way runs along the belts** (the third and fourth cities, east and west): the
  stream is a road, and a crew that finds it is carried 19 to 47 km. Across the belts (Rik, north-west; the second
  city, south-east) a stream is crossed, not ridden, and gives a kilometre or two.
- **With today's wind the currents alone are not enough for Rik** (the raft 67 minutes against the belts' 41): today's
  light air is the trouble, and a 0.9 m/s stream crossed for 2 km does not mend it. Together with the belts the raft
  reaches Rik in 39.
- **A plan can be wrong.** The ship to the second city in today's wind plans for the currents by its mean speed and
  goes 4 km farther for nothing (104 against 102 median, 122 against 104 from 7:00): the streams there run across her
  way and today's wind there is mostly ahead. Which is the user's point: reading the water must pay, and here it
  doesn't. With the belts, the belt and the stream run the same way, so a crew that rides one rides both.
- **The raft cannot stem a channel.** A 1.9 m/s channel against the raft is faster than it sails in a level-1 wind;
  the planner counts a current against it as a cost and so keeps out of them on these passages (not checked one by one), but a crew in play could drift into one. B354's oars making way
  matters here.

## 4. The chart

[currents-seed1.png](currents-seed1.png) (200 m a pixel, north up) and [currents-seed1-rik.png](currents-seed1-rik.png)
(50 m a pixel): the sea's blue brighter and greener the faster its current, the pale-cyan arrows its way and speed
(longer is faster; none under 0.15 m/s), white lines the streams' edges (where a crew sees the foam), land green-brown,
shoals sand; the start a green dot, each city's arrival a pink dot with its number; red: today's shortest way; yellow: the
raft's way planned for the currents in today's wind.

## 5. How it was measured

As W14's section 5 (the same tool, `core/Islands/WindsTool.cs`, and model, `core/World/PassageStudy.cs`), with the
current added to the boat's way along its heading (its speed made good through the water, plus the current's share
along the heading; the share across is taken as steered out, not as set off course). A crew sails the quickest way for
what it knows: in today's wind, the currents and its own mean speed on the shortest way today; with the belts, the belts'
wind and the currents.

## Questions for the user

1. **Streams down the belts' middles, both ways side by side, and channels between near islands: is that the pattern?**
   **Recommended: yes**; it ties the currents to the belts so one chart teaches both.
2. **Steady, or turning with a slower tide?** A current that turned four times a game day would turn every 5 world
   minutes. **Recommended: steady** (fixed by the seed), and if a "when" is wanted, a channel that turns on the world's
   hours (a slow tide, say twice a world day), seen by its foam line moving: to try after steady ones are in play.
3. **How fast?** Streams 0.9 m/s, channels to 1.9 m/s. Faster carries farther but a raft that drifts into a channel
   against it cannot get out under sail. **Recommended: these**, with B354's oars making way so a crew can always pull
   clear, and the speeds behind the pace's settings for the playtest.
4. **Round headlands and through reef gaps**: not in these numbers. **Recommended: in the build's second step**, after
   the streams and channels are tried.

## The check layers

This study changes no game file (as W14's). The currents in play, when built, touch the **shared** layer (a new pure
`SeaCurrents` in the core with the boats' forces: a body in moving water, `CoreBoat`; the core's tests and
`sailing.mjs`), the **near** and **far** layers (the foam line, the colour and the kelp drawn on the sea: `Sea.shader`'s
near and far water, the golden views, the frame rate), the **middle** (kelp and birds along the edge), and play (both
players' boats carried alike: the build and two players; the scripted runs and the guards).
