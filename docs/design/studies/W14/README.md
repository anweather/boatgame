# W14: winds you can plan around (a study, nothing in play changed)

The user, 2026-11-29 (`docs/work/RULINGS.md`, "Rowing into the wind and the long passages"): "this no rowing into wind
plus the huge distances might be not fun", and the choice of **seeded wind belts and daily sea and land breezes, a
headwind a matter of when to go, not a wall**. This is the study the task asks for before the weather in play is
changed: what the wind does on the passages today, a proposal, and the passage times before and after, with numbers
from the core and a chart of seed 1. W15 (`../W15/README.md`) adds sea currents on top of it.

Built on `u1-sailing-test` (9b97c2ad) with .NET alone. Everything here is printed by one tool line:

```
dotnet run --project core/Islands -c Release -- winds 1        # about 8 minutes on 4 cores
```

Its whole print is [passages-seed1.md](passages-seed1.md) (the run took 514 s); the chart is [belts-seed1.png](belts-seed1.png) (the four
passages) and [belts-seed1-rik.png](belts-seed1-rik.png) (the start to Rik, closer).

## In short

- **To Rik the trouble is light air, not a headwind.** On the way to Rik (21 km north-west) the wind is within 45
  degrees of the bow only **8%** of the time; but its mean is **wind level 0.7**, so the raft makes about half a metre a
  second and takes 10.6 world hours. Measured over 14 world days, the share hardly moves with the hour (3% to 11%) or
  the day (6% to 12%).
- **The headwind is a wall on other passages.** To the second city (51 km south-east) the wind is ahead **57%** of the
  time; to the fourth (89 km east-north-east) 22%; to the third (81 km west-south-west) 8%.
- **The daily breeze cannot make a long passage "a matter of when".** A game day is 20 world minutes, so the raft's
  passage to Rik lasts about 31 game days. The breeze is a matter of when only for leaving and arriving: the best and
  the worst hour of the day to leave differ by 1 to 5 real minutes on every passage, today and with the proposal.
  What changes a passage today is the weather systems drifting over (the raft to Rik takes 51 to 89 real minutes
  hurried by the world hour it leaves at).
- **The proposal: steady east-west wind belts** (trade belts from the east-north-east, return belts from the
  west-south-west, about 17 km wide on seed 1, a slack of light air at each edge), taking 65% of the weather's own
  wind's place outside storms, and the breezes reaching 6 km out instead of 3. **A headwind becomes a matter of where:
  ride the belt that runs your way.**
- **With it, hurried real minutes (median of 32 departures): the raft to Rik 85 → 41, the ship 43 → 23;** the raft to
  the second city 185 → 108, the ship 102 → 58; the fourth city's raft 305 → 190. The third city gains least (raft
  180 → 161), because its shortest way runs into the return belt's wind and the planned way swings 9 km aside.
- **And steadier:** the raft to Rik takes 39 to 43 minutes whatever hour it leaves, against 51 to 89 today.

## 1. The wind on the passages today

The model (section 5) asks the game's own wind (`WeatherAhead.At`, the weather's systems and each made island's land
and sea breeze, `MadeIslands.Use()`) at a point every kilometre along the shortest way by sea from the starting island
to off each city's shore, at a moment every 617 s of world time over 14 world days (1,960 moments, so every game hour is
met). **Headwind** is the wind from within 45 degrees of the way's heading: the rafts' sails make nothing closer than 40
degrees (`QuickRun.SailsAt`), so there the boat must tack.

The cities, nearest first, from seed 1's made world (the city branch names the first **Rik**; the others are unnamed on
this branch):

| # | city's island | straight km, bearing | shortest way km | belt it lies in (proposal) |
|---|---|---|---|---|
| 1 (Rik) | green downs, Large | 21.6, 326 | 20.7 | trade |
| 2 | green downs, Large | 51.4, 127 | 50.7 | return |
| 3 | ash garden, Large | 81.4, 243 | 81.1 | return |
| 4 | organ pipes, Large | 88.3, 71 | 88.9 | return |

Headwind share on the shortest way, by the hour of the game day the moment falls in (three hours a column), and the
least and most of the 14 world days (checked: printed by the tool):

| # | all | 07-10 h | 10-13 | 13-16 | 16-19 | 19-22 | 22-01 | 01-04 | 04-07 | least day | most day | mean wind level |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 (Rik) | **8%** | 10% | 6% | 7% | 8% | 3% | 11% | 10% | 11% | 6% | 12% | 0.7 |
| 2 | **57%** | 54% | 61% | 55% | 59% | 67% | 52% | 53% | 54% | 51% | 61% | 0.9 |
| 3 | **8%** | 8% | 9% | 8% | 9% | 6% | 9% | 8% | 10% | 5% | 12% | 0.9 |
| 4 | **22%** | 22% | 22% | 25% | 20% | 17% | 24% | 27% | 23% | 17% | 28% | 1.0 |

What it says (inferred):

- **There are no seasons in the game**, so the world's day (24 world hours) stands in for them; the share moves 6 to 11
  points from one world day to another, from the weather's lows and highs (they drift at 8 m/s the steering way, so a
  system takes a few world hours to pass).
- **The hour of the day moves it little.** The breezes reach 3 km from a shore; most of each way is farther out than
  that, and in the open sea the wind is the systems' alone.
- **The wind is light.** A mean level under 1 everywhere: the raft's speed at level 1 is 1.3 to 2.5 knots off the wind,
  and in a calm (`Calm`) it makes nothing. In C67's run the raft "made no way" for 86 minutes of its 10.3 world hours
  to Rik; light air, not the angle, is most of the long passage.
- **The wind's way is a matter of the seed's systems.** Seed 1's steering way and the lows' tracks give the second
  city's passage, south-east, mostly the wind on the nose: 57% of the time is a wall, and the ship takes 95 to 128 real
  minutes for 51 km.

## 2. The proposal

**Wind belts** (`core/World/WindBelts.cs`, a study class, not called by play):

- Bands of steady wind lying east to west across the world, in turn a **trade belt** from 70 degrees (east-north-east)
  at wind level 2.2 and a **return belt** from 250 degrees (west-south-west) at 1.8.
- Each world's belts are a seeded width, 16 to 22 km (seed 1: 17.4 km, so about seven across the world's 120 km north to
  south), with a seeded wave in their edges (3 km each way, two or three times round the world, so it meets itself at
  the world's seam).
- A **slack** of 1.5 km each side of an edge: the belt's wind falls to level 0.6 and the weather's own wind has the
  rest. A crew crossing from one belt to the next passes a band of light, wandering air: a short wait, never a wall.
- **The belt takes 65% of the weather's own wind's place**; the weather keeps the rest, so the lows and highs still
  turn and strengthen it, and in a storm the storm has it all (the share falls with `LandAndSeaBreeze.Stilled`, as the
  breezes do).
- **The land and sea breezes reach 6 km out instead of 3** (`breezeKm`; their strength and hours unchanged), so leaving
  at dawn on the land breeze carries a boat farther clear of home before the belt takes over.

**Signs a crew reads** (the rule of no chance: fixed by the seed, learned by looking):

- **The belt's clouds**: trade-wind cumulus in lines along the wind ("cloud streets"); a crew sees which way the belt
  runs from the deck, before its wind is felt. The **slack** at the edge has a still bank of heaped cloud and glassy,
  wandering cat's-paws on the water.
- **The breezes**, as today: heaped cloud building over an island before the sea breeze, the smoke's lean, the band of
  darker, ruffled water moving out from the shore. With a 6 km reach the smoke and the dark water reach farther.
- **The chart**: once a crew has crossed a belt, its edges are where they were. A belt is learned once and holds for the
  world; a map of them is worth having (a thing to sell, to ask for, to draw).

**Why east to west** (inferred): the cities lie every way from home. A way across the belts (north or south, as to
Rik) is a reach in either belt, the boats' best point of sail. A way along them (east or west) runs before the wind in
one belt and into it in the next, so the crew picks the belt that runs their way: **out in one, home in the other**.
That is the "matter of where" this proposal makes of a headwind.

**When to go** (inferred): the game day is 20 world minutes, so on any passage longer than a few kilometres the hour of
the day decides only the first and last few kilometres: leave at dawn on the land breeze, arrive in the afternoon on the
sea breeze. The few real minutes this moves (section 3) are the whole of the daily breeze's "when". For the wind to be
a matter of when on a long passage it has to change on the passage's own scale (world hours): a question below.

## 3. The passages before and after

Each boat leaves the starting island's shore 32 times (at 0, 6, 12 and 18 world hours after a new world's 7:00, and at
every third game hour of that game day) for off each city's shore. Hurried by C70's rules (8 times on open sea, 4 near
land, stopped by land ahead, 6 s a stop); "plain" is the world's time. With the belts the crew sails the quickest way for
the belts' own wind (it knows them), then meets the real wind on it. (Checked: printed by the tool. The minutes are
inferred from the core's speeds, `QuickRun.SailsAt`, kept in [speeds-seed1.txt](speeds-seed1.txt).)

| # | boat | wind | way km | hurried real min: best | worst | median | from 7:00 of a new world | plain world h, median | headwind, median | best hour to leave (mean min) | worst hour (mean min) |
|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 (Rik) | the raft | today | 20.7 | 51 | 89 | **85** | 87 | 10.6 | 4% | 04:00 (74) | 07:00 (76) |
| | | belts | 21.9 | 39 | 43 | **41** | 42 | 4.6 | 5% | 01:00 (40) | 10:00 (42) |
| | the ship | today | 20.7 | 35 | 54 | **43** | 37 | 5.0 | 3% | 07:00 (42) | 04:00 (45) |
| | | belts | 20.7 | 19 | 24 | **23** | 21 | 2.5 | 7% | 01:00 (22) | 13:00 (23) |
| 2 | the raft | today | 50.7 | 160 | 192 | **185** | 188 | 20.5 | 62% | 07:00 (178) | 01:00 (180) |
| | | belts | 52.2 | 101 | 114 | **108** | 114 | 12.2 | 22% | 22:00 (106) | 07:00 (109) |
| | the ship | today | 50.7 | 95 | 128 | **102** | 104 | 11.3 | 68% | 07:00 (102) | 13:00 (108) |
| | | belts | 51.9 | 52 | 61 | **58** | 59 | 6.3 | 24% | 04:00 (56) | 07:00 (59) |
| 3 | the raft | today | 81.1 | 167 | 217 | **180** | 203 | 23.0 | 9% | 19:00 (181) | 04:00 (185) |
| | | belts | 90.0 | 150 | 166 | **161** | 164 | 19.6 | 27% | 16:00 (157) | 04:00 (159) |
| | the ship | today | 81.1 | 81 | 116 | **109** | 115 | 13.9 | 9% | 04:00 (103) | 10:00 (105) |
| | | belts | 97.2 | 82 | 93 | **87** | 87 | 10.3 | 14% | 19:00 (86) | 07:00 (89) |
| 4 | the raft | today | 88.9 | 286 | 327 | **305** | 320 | 33.6 | 24% | 07:00 (299) | 19:00 (311) |
| | | belts | 91.7 | 185 | 194 | **190** | 191 | 19.3 | 18% | 04:00 (189) | 10:00 (191) |
| | the ship | today | 88.9 | 149 | 211 | **173** | 205 | 17.7 | 24% | 16:00 (170) | 01:00 (177) |
| | | belts | 101.2 | 117 | 128 | **122** | 125 | 11.1 | 14% | 22:00 (121) | 07:00 (124) |

The headwind share on the belts' planned ways, measured over the 14 days on the **shortest** way, is 6%, 31%, 46% and
33%: the shortest way to the third city runs into the return belt's wind, which is why the planned way leaves it.

What it says (inferred):

- **The belts halve the passages to Rik and to the second and fourth cities**, mostly by giving a steady level-2 wind
  where today the wind is under level 1, and on the second city's way by turning a 57% headwind into a reach.
- **The third city gains least** (raft 180 → 161 min): the shortest way west-south-west runs up the return belt, so the
  planned way drops into the trade belt and back, 9 km farther. A crew that knows the belts finds a way; one that does
  not meets a wall more often than today (46% on the shortest way). That is the cost of belts: some ways get worse, and
  the sign must be readable.
- **The breeze's hour moves 1 to 5 minutes.** Leaving at the best hour of the day rather than the worst gains about 2 of
  41 minutes on the raft's passage to Rik with the belts (2 of 76 today).
- **Still long for a raft beyond Rik.** Even with belts the raft takes 1.8 to 3.2 real hours to the farther cities; the
  ship 1 to 2. W15's currents, B354's oars making way and B355's rowing in time add to it; the user's aim for Rik
  ("about an hour", C70) is met by the belts alone (39 to 43 minutes).

## 4. The chart

[belts-seed1.png](belts-seed1.png) (200 m a pixel, north up; the four passages) and
[belts-seed1-rik.png](belts-seed1-rik.png) (50 m a pixel; the start and Rik):

- the trade belts deep blue, the return belts blue-green, the slack at each edge pale; the white arrows are the belt's
  wind (where it blows to);
- land green-brown, shoal water sand; the sea within 6 km of land warmed orange (the proposed breezes' reach), with an
  orange line at 3 km (today's) and at 6 km;
- the start a green dot, each city's arrival a pink dot with its number;
- red: today's shortest way; yellow: the raft's way planned for the belts.

## 5. How it was measured

`core/World/PassageStudy.cs` (a study class, not called by play; tests in `core/Tests/PassageStudyTests.cs`), driven by
`core/Islands/WindsTool.cs`:

- **The world:** seed 1's made islands (`IslandLayout.All`, `WorldSites.Make`; each shaped by `IslandMaker.Fitted`) with
  home, the starting island and the forest island, on a 100 m grid; the five cities by `WorldSites`, the four nearest
  the starting island taken.
- **The way:** from off the starting island's shore to the sea cell nearest the city island's middle (not its quay's
  end, which this branch does not have: the city plans are on the city branch); kept 120 m off any ground shoaler than
  3 m (C67's rule); the shortest by A*, or the quickest for a crew that knows a steady wind (and in W15 the currents),
  then straightened where a straight line costs no more.
- **The sailing:** C67's: the wind read every 60 s of world time, 10 s steps, the boat's best way made good toward the
  next turn at its speed off the wind (tacking when it must), from `QuickRun.SailsAt`'s speeds at wind levels 1 to 3
  (C70's kept table, [speeds-seed1.txt](speeds-seed1.txt), not measured again on this branch: they cost about 40 minutes
  on 4 cores).
- **The hurry:** C70's top (8 times beyond 2,000 m and 600 s at the speed from land, 4 within 1,000 m and 300 s, between
  in a line) from a distance-to-land grid, and land ahead within `Hurry.Ahead` stopping it. Storm signs and traders were
  not counted (C70 found none on these passages; the hurry's rules are on the city branch and not in play here).
- **Against C70** (checked: this tool's print against C70's committed print, not run again here): today's raft to Rik from 7:00 of a new world, 87 real minutes
  here against C70's 91 (the brief's 93); the ship 37 against C70's 41 (the brief's 52); over the departures 51 to 89 against C70's 57 to 109. The model differs by the goal (the shore
  nearest the island's middle, 20.7 km, the same length as C67's way to the quay), the wind (the game's wind at the
  place, without the felt gusts `WeatherHere.Felt` adds, and the made islands' breezes, where C67's `CrossingSea` had
  the old plan's islands), and the stops it leaves out.

## Questions for the user

1. **Belts that make a headwind a matter of where, not when: is that what you meant?** With a 20-minute game day the
   daily breeze moves a long passage by a few minutes; belts make the wind steady and the way a choice ("out in one
   belt, home in the next"). **Recommended: yes, belts as proposed**, with the breezes reaching 6 km.
2. **Should the belts also swing on a slower clock, so leaving later can bring the right belt over your way?** (A belt's
   edges moving north and south a few kilometres over, say, a world day: a "when" a crew could plan, read by the cloud
   lines moving.) **Recommended: not now.** Steady belts are easier to learn and to chart; try them in play first.
3. **How strong and how wide?** Trade 2.2, return 1.8, 16 to 22 km wide, the belt taking 65% of the wind. Stronger
   belts shorten passages further but take the weather's variety. **Recommended: these numbers, behind the pace's
   settings** (a new kind of weather in `WeatherKind`, its settings on the debug panel) so the playtest can turn them.
4. **The home waters**: the belts change the wind at the dock and on the first crossing (the starting wind still wins
   until the crew lands). **Recommended: let the belt blow at home too**, and move the first crossing's kept numbers in
   the task that builds it (the curator's commit), since a home free of belts would hide the thing a crew must learn.

## The check layers

This study changes no game file: a new tool line (`core/Islands`), study classes in `core/World` (in no game path),
their test, the glossary. Layers run: lint, the core's picked tests, the spec's own Done-when (`node tools/work/layers.mjs`:
no drawing layer touched).

The change in play, when built, touches: the **shared** layer (`WeatherAhead`, `LandAndSeaBreeze`, a new weather kind:
the core's tests with the long weather set and the Editor's kept answers, `weather.mjs kept`), the **sky** (the belts'
cloud lines: golden views), and play (the starting wind and home's wind: `sailing.mjs`, the quick and full scripted
runs, the guards that sail).
