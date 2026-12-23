# #1652: where and on which nights the sea shines

**The question:** if the sea shone by the real rule (thick in warm still water, most of all in a mangrove bay with a
narrow mouth, put out by a great storm), with the same water stained by day as its sign, would a crew meet it often
enough to learn it and seldom enough to talk about it?

**Verdict: yes for the open sea and the storms; the bright bay has to be built first.** The rule works as plain sums of
the seed and the clock. But today's islands hold almost no bay shut enough to keep the plankton in, and no mangrove
island near home in seeds 1, 6 or 13 has one at all: seed 1's four mangrove islands have a single open bight between them,
180 m of mouth for 79 m of bay. The biome lists "a hidden lagoon at the end of a channel" as a sight; the shape does not
hold it. The seed 1 numbers below put a **stand-in lagoon**, 90 m across with a 16 m mouth, in each mangrove island's middle.

| 40 nights, 21:00 | seed 1 | seed 6 | seed 13 |
|---|---|---|---|
| home's reef: a faint sparkle / sparkling (over 0.25) / bright (over 0.5) | 70 / 30 / 0% | 98 / 3 / 0% | 48 / 53 / 0% |
| the nearest shut bay | 8.2 km (the stand-in): bright 73% | 19.1 km, a smoking cone: bright 100% | 23.9 km, a smoking cone: bright 23% |
| a crew's evening within 16 km of home with some light and no strong moon | 63% | 63% | 63% |
| the same evening, a bright sea and no strong moon | 10%, one in ten | none | none |

- **The open sea** always gives a wake its sparks where it is warm, more after calm days, and never the whole light: the
  most it gives is 0.5. That keeps the bright bay a place to find.
- **A great storm** put seed 1's lagoon out four times in 40 days; it was bright again after 3 days (an hour of play).
- **The sign holds:** every bright night at the lagoon had a stained day before it (29 of 29); at seed 13's bay 7 of 9.
- **The cold north** is dark: nothing under a 19 degree sea, all of it from 25.
- **The map** (`map-seed1.png`): 60 km round home (the cross), a poor, a middling and a fine night, and the same days'
  stain. The dark round blots are where great storms went over in the last days; the dots are bays. 21:00, seed 1. The
  moon was all but full on the poor night, thin on the middling one and down on the fine one.

**How the two join:** the look's strength is this number. `SeaGlow.Shown(switch, thickness)` multiplies them, and the
stain by day is `SeaGlow.Stain` of the same number. Nothing in the game sets `SeaGlow.Thickness` yet, so with the switch
on it is 1 everywhere.

**Cost if taken** (timed once here, by hand): 3.2 ms on one core for a moment of the past, 32 of them for a place never asked (0.1 s, on a worker),
then one each 2.5 minutes of play. The bays are worked out once an island.

**Not judged:** the first numbers read the wind as still up to strength 1.4, and every night came out the same; the
thresholds in `Thickness.cs` were then set against the seeds' own winds (half the time under 0.45), so they are choices,
not findings. The crew's evening is a straight sail out to each island within 16 km, ending in its bay.

Run: `dotnet run -c Release --project core/Experiments/E1652 -- <folder> [nights] [seeds]`. All the numbers: `numbers.md`
(its 64 bays of seed 1 count the four stand-ins).
