# #1510: the stream in a lagoon's gap that turns with the tide

**The question:** would a lagoon filling and emptying through its reef's gap make a stream in the gap that turns with
the tide (in on the flood, out on the ebb, still at slack, short steep waves where the ebb runs out against the swell),
so a crew learns to take the gap at slack, where today a gap's water is the same at every hour? It stands on #1509's
tide.

**Verdict: needs Unity to tell.** The numbers clear half of the bar. On the home island as it is played, at #1509's
0.6 m spring range, the gap's stream reaches 1.35 m/s in on a spring flood and 1.28 m/s out on a spring ebb, above the
raft's 1.1 m/s: about 20 minutes a month it beats her sailing and 54 minutes her oars, in spells of up to 4 minutes,
and the ebb would stand short wind waves up at the gap's mouth (4 s waves 4.3 times as steep, 3 s waves stopped and
breaking). That is a real reason to wait. But:

- **Neaps are not mild:** 0.93 m/s in and 0.78 out, still above the raft's oars (0.77).
- **Slack is short:** the stream is under 0.3 m/s for 1.3 minutes on average (0.1 to 3.1) at each turn, because the
  tide turns every 5.7 minutes (#1509). Waiting for slack is waiting a minute or two, not a choice of the hour.
- **The gap is not the only stream.** The home reef's crest is 4.8 km long and mostly 0.3 to 0.6 m under, so most of
  the lagoon's water goes over it, not through the 23 m gap: the crest streams at up to 1.0 m/s in and 0.85 out all
  round the reef. Had every drop gone through the gap (the issue's sum, the lagoon's area times the rate over the gap's
  section) it would run at 55 m/s; the reef shares it out.

Whether a minute's slack in a five-minute turn, and a stream all round the reef that is strongest in the gap, reads to
a crew as "take the gap at slack" is what the film the issue asks for must show. The outside numbers say it is worth
filming.

## What was built

`core/Experiments/E1510/` (its own console project, only reading `World.csproj`; it compiles #1509's `TideTrial`,
`RingScan` and `Islands` from `../E1509/`; nothing in the game changed):

- `LagoonTrial.cs` is the trial lagoon. Its level is stepped every 2 s from the sea's tide through every opening in its
  reef as `RingScan` reads them: the main gap ray by ray, and the rest of the crest (the breaks and the crest itself,
  wherever it is under water) gathered by its depth into 1 cm bins. Through each, the water's speed is
  `sqrt(head / (1/2g + n^2 L / depth^(4/3)))`: the head between sea and lagoon, against the loss of the water's speed
  leaving the opening and the reef's roughness over its width (n = 0.035, rough coral; L the reef's width, 16 m at
  home). The lagoon's area at each level is the scan's. Each step finds the lagoon's level that its inflow fills, by
  halving.
- `Program.cs` runs a month (160 minutes) after a 20-minute start at the grown home (0.6 m and 1.0 m), today's home
  shape and the three atolls nearest home among the seed's plan islands, each twice: as its reef is built, and with its
  crest raised to a reef flat at 0.15 m under (its median crest moved there, the gap left as it is), as real atolls'
  flats lie near low water. It reports the gap's mean stream (its flow over its section), the stream at its deepest,
  over the crest, the lagoon's own tide, slack and strong spells, and the waves running in against the strongest ebb
  (deep water, wave action kept, the current opposing them). Run it with
  `dotnet run -c Release --project core/Experiments/E1510` (50 s). Every number is in [numbers.txt](numbers.txt).

The boats: the raft about 1.1 m/s under sail (the issue's figure; she makes 2 to 2.4 in a fresh wind), her oars at
least 1.5 knots (0.77 m/s, `BoatDesign.oarsFloor`); the ship rows at least 2 knots (1.03 m/s) and sails about 4.2 m/s
in a fresh wind. The sea's currents already carry a boat (`SeaCurrents`, the raft carried 51 m a minute in a 0.9 m/s
stream, `SeaCurrentDriftTests`), so a stream in the gap would move both.

## What was measured

| island, range, reef | lagoon | gap | spring flood, ebb | neap flood, ebb | over the crest (in, out) | beats the raft's sail, oars (min a month) | slack, mean (range) |
|---|---|---|---|---|---|---|---|
| home grown, 0.6 m, as built | 79 ha | 23 m, 2.2 m deep | 1.35, 1.28 m/s | 0.93, 0.78 | 1.01, 0.85 | 20, 54 | 1.3 min (0.1 to 3.1) |
| home grown, 0.6 m, reef flat | | | 1.79, 2.13 | 1.57, 1.52 | 1.17, 1.05 | 83, 121 | 0.3 min (0.1 to 0.7) |
| home grown, 1.0 m, as built | | | 1.97, 2.07 | 1.49, 1.26 | 1.49, 1.22 | 65, 91 | 0.8 min |
| home grown, 1.0 m, reef flat | | | 2.22, 3.00 | 1.98, 2.10 | 1.56, 1.38 | 112, 132 | 0.2 min |
| home today's shape, 0.6 m, as built | 5.8 ha | 28 m, 2.2 m | 0.51, 0.49 | 0.25, 0.25 | 0.35, 0.32 | 0, 0 | 7.9 min (1.0 to 41.7) |
| home today's shape, 0.6 m, reef flat | | | 1.23, 1.15 | 0.69, 0.66 | 0.68, 0.63 | 8, 36 | 2.0 min |
| atoll 6.9 km off, 0.50 m, as built | 11.5 ha | 25 m, 3.1 m | 0.96, 0.92 | 0.55, 0.57 | 0.64, 0.56 | 0, 22 | 2.4 min |
| atoll 12.9 km off, 0.73 m, as built | 14.8 ha | 26 m, 3.0 m | 1.56, 1.51 | 0.98, 0.97 | 1.02, 0.83 | 39, 74 | 1.0 min |
| atoll 16.7 km off, 0.57 m, as built | 20.5 ha | 20 m, 3.0 m | 1.52, 1.46 | 1.23, 0.93 | 1.03, 0.87 | 40, 79 | 0.8 min |

No stream ever beats the ship under sail. The lagoon keeps up with the sea: at home as built its range is 0.56 m of
0.59 and its high water 20 s late (the head across the reef 10 cm at most); with a reef flat 0.41 m and 62 s late.
At a low water the crest's shallow parts dry and the gap takes the turn alone, so the flood starts in the gap with a
jump (the blue line's steep rises in the chart below).

The waves against the strongest ebb at the home gap's mouth (1.28 m/s, as built): 3 s waves stopped and breaking, 4 s
waves 2.2 times as high and 4.3 times as steep, 6 s 1.5 and 2.1, the swell's 8 s 1.3 and 1.7, 12 s 1.2 and 1.4. The
ebb against the wind sea stands a line of short breaking waves across the mouth; the flood would lengthen and flatten
them. That is the warning the issue hoped for, and it comes for free from the stream.

![The sea and the lagoon at home, and the stream in the gap, over a month](home-gap-stream.png)

## What it would cost

M on top of #1509's tide. `LagoonTrial` is plain C# a lagoon at a time, stepped on the clock, the same on every
machine; a lagoon's openings and area would be read once from its plan, as `RingScan` does. It would feed the sea's
current (`SeaCurrents`, read by the boats through `SeaCurrentWaters`) in the gap and over the crest, and the gap's
steep ebb waves and foam line to the sea's drawing. The whirlpools could take their strength from the stream (#1509
notes their 30-minute cycle against the tide's 11.4).

## What a builder with Unity must still do

- Film the home gap at a spring ebb, at slack and at a neap for the curator, the raft rowing and sailing through each:
  does a minute of slack read as the time to go, and does the stream over the whole reef read as the gap's stream or
  as noise.
- Choose the reef: as built (the stream shared all round, slack a minute or so) or a reef flat near low water (the gap
  stronger, 2 m/s, and slack shorter); or ask for a slower tide: one high water a moon's day instead of two would
  roughly halve the streams and double slack (not measured here).
- Draw the ebb's warning: the steepened short waves and a foam line across the gap's mouth, none on the flood.
