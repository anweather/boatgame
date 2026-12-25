# #1143: dodging a storm

**The question:** can a crew that sees a storm coming on a steady bearing sail out of its way, as sailors dodge
squalls? Today a storm can't be dodged that way: it comes down over its site's whole ground, about 8 km across, as its
time comes. What storm size and drift speed would let a crew dodge?

**Verdict: take it.** Storms should be moving discs of rain about **6 km across** (4 to 8), drifting at today's 4 to 6
m/s. That would replace today's storm, which comes down over a hidden hexagon.

- **Dodging becomes a real choice.** A raft or canoe in a fresh wind can always get out of the way of a 6 km disc, but
  it costs her a median of 7 to 8 minutes on a 12 km crossing. Under a third of the dodges are nearly free.
- **The warning sign pays.** In a light wind, turning at first sight dodges 92 to 95% of 6 km storms; waiting
  until 5 minutes before it would arrive dodges only 51 to 71%.
- **2 km is too small.** Dodging is almost free (median 1 to 2 minutes), so storms could be ignored.
- **Today's storms** can be dodged 73% of the time at first sight, falling to 28% at 5 minutes, at a median cost of
  18 minutes. But the crew can't see the shape they would have to leave.

The Unity step that follows changes B50's and B105's rules for when and where storms come, so the curator decides it
(below).

## What was built

`core/Experiments/E1143/` (run: `dotnet run -c Release --project core/Experiments/E1143 -- <folder>`, about 20 s). It
only reads the core.

- **Moving discs.** A storm is a disc of rain 2, 4, 6 or 8 km across, drifting at 4, 5 or 6 m/s. The wind blows the
  way it drifts (`Storms.Way` turns the drift at most 25 degrees from the steering wind).
- **The boats.** The raft and the village canoe sail at their measured speeds in a fresh wind (the table from
  `node tools/check/sailing.mjs speeds`, 2026-11-30, in `unity/Assets/Boat/Scripts/Boats/CLAUDE.md`): about 1.8 m/s
  at 40 degrees off the wind, about 4 m/s from a beam reach to a run, and nothing closer than 40 degrees to the wind.
  A slow case uses 0.55 of those speeds, for a light wind before the storm or rowing.
- **The crossing.** Each boat holds a 12 km course. The storm is placed so that it would reach her 15 minutes after
  she first sees it, if both held on: a collision course.
  - The storm drifts every 15 degrees round her course, leaving out the courses she couldn't sail.
  - It misses her middle by 7 different offsets across the disc.
  - That gives 126 to 133 cases for each boat, size and drift.
- **The dodge.** At first sight, or at 10 or 5 minutes before the storm would reach her, the crew does one thing:
  - turns to any heading, every 15 degrees except within 40 degrees of the wind, or stands still;
  - holds that for 4 to 40 minutes;
  - then sails straight for the crossing's end, tacking if she must.
- **What counts.** The best move is the one that never puts her under rain (0.5 or more) and arrives soonest. Its cost
  is how much later she arrives than she would by the straight crossing. A dodge is "cheap" if it costs 3 minutes or
  less.
- **Today's storms.** The real `Storms.Gather` and `Storms.StormAt`, at the default pace, for seeds 1, 2 and 3.
  - The storms are those of the sites within 6 km of points 50 km from home on 8 bearings, over one storm period: 39
    storms. One in the stormy seas is left out, since storms there stand still.
  - Courses run at 0, 60, 90 and 120 degrees either side of the storm's drift, through the site's middle or 2 km to
    either side.
  - First sight is 15 minutes before the rain reaches her course, which is today's signMinutes.
  - The same moves are tried, against the real field sampled every 20 s.
  - At the default pace a site storms every 45 minutes of play (stormDays 2.25 of 20-minute days). So a crossing of
    an hour often meets a second storm. That is counted two ways: "whole crossing" (dry to the end) and "this storm"
    (dry for 30 minutes after the rain would have reached her).

Everything is fixed: the cases are a sweep, and today's storms come from the seed. Nothing is random.

## What was measured (`measure.txt`)

Moving discs, the raft in a fresh wind. Each cell is the share dodged at first sight / 10 min / 5 min before arrival,
then the median and 90th-percentile cost in minutes at first sight. Drift is 5 m/s. 4 and 6 m/s are within a few
points, except that 6 m/s drops more at 5 minutes.

| across | dodged | cheaply (3 min or less) | cost, median / 90% |
|---|---|---|---|
| 2 km | 100 / 100 / 100% | 71 / 65 / 57% | 1.4 / 5.2 |
| 4 km | 100 / 100 / 98% | 41 / 39 / 35% | 5.0 / 12.6 |
| 6 km | 100 / 98 / 98% | 27 / 26 / 21% | 7.9 / 20.0 |
| 8 km | 99 / 98 / 96% | 21 / 20 / 18% | 12.7 / 27.9 |

The same for the slow raft (0.55 of her speeds):

| across | dodged | cheaply | cost, median / 90% |
|---|---|---|---|
| 2 km | 100 / 100 / 93% | 55 / 50 / 44% | 2.5 / 10.3 |
| 4 km | 100 / 93 / 71% | 35 / 29 / 21% | 8.5 / 22.2 |
| 6 km | 93 / 77 / 59% | 21 / 18 / 14% | 12.5 / 33.9 |
| 8 km | 84 / 71 / 53% | 14 / 11 / 9% | 19.3 / 46.3 |

The canoe is within a few points of the raft throughout; their speeds differ little off the wind.

**Where the storm comes from matters.** A storm from ahead or abeam was always dodged in a fresh wind. One coming up
from astern, drifting faster than she sails, is the one that catches her late: an 8 km storm at 5 m/s is dodged 97 /
91 / 86%.

**Standing still almost never wins.** It is the best move in 0 to 8% of dodges. Turning away and coming back is the
dodge.

Today's storms, 819 cases for each boat and decision time:

| boat | dry for | dodged at 15 / 10 / 5 min | cheaply at first sight | cost, median / 90% |
|---|---|---|---|---|
| raft | this storm | 73 / 56 / 28% | 6% | 17.7 / 47.6 |
| canoe | this storm | 70 / 55 / 26% | 6% | 17.0 / 43.6 |
| raft | whole crossing | 43 / 35 / 18% | 5% | 17.6 / 40.4 |
| canoe | whole crossing | 42 / 33 / 16% | 4% | 19.2 / 46.9 |

By the storm's size (raft, this storm), the share dodged at 15 / 10 / 5 min:

| size | dodged |
|---|---|
| light | 67 / 54 / 25% |
| middling | 81 / 59 / 31% |
| great | 79 / 62 / 31% |

## The pictures

**`dodged-shares.png`:** the share dodged for every size, drift and decision time, for both boats in a fresh wind,
with today's storms ("this storm") at the bottom. Every moving disc is green; today's fade to red by 5 minutes.

![dodged shares](dodged-shares.png)

**`tracks-moving-discs.png`:** the raft crossing east, with a storm drifting north-north-west at 5 m/s straight
across her course. Rows are 2, 4 and 8 km. The left column turns at first sight, the right at 5 minutes.

- The pale band is where the rain sweeps over the hour.
- The blue disc is the rain at the moment it would have met her.
- The red dashed line is her held course.
- The green line is the best dodge.
- Marks: white is first sight, yellow is the decision, cyan is where she is when the rain is at the blue disc.

A 2 km storm is stepped round for 2 minutes. An 8 km one costs her a dogleg of 18 to 22 minutes.

![tracks of moving discs](tracks-moving-discs.png)

**`tracks-today.png`:** four of today's storms, at first sight (left) and 5 minutes before (right), in the same
colours.

- The pale hexagons are the sites' grounds, each rained on in turn over the hour.
- The blue is the rain at the moment it would have met her: a whole hexagon at once, around her rather than coming at
  her.
- To dodge, she must leave the hexagon (8 to 15 minutes here). From 5 minutes out she usually can't: the boat is
  already inside the ground the rain will cover.

![tracks of today's storms](tracks-today.png)

## What it means

- **Moving discs make the bearing rule true.** A disc on a collision course shows a steady bearing, and a turn made
  in time gets out of the way. Today's storm has no edge coming at her to take a bearing on. Its rain covers a
  hexagon of ground that nothing in the sky draws, so even the 73% the dodger found is out of a crew's reach: the
  dodger knew the hexagons, and a crew doesn't. In play, today's storms are dodged by luck or not at all. That breaks
  D2's warning-sign rule for the one thing a crew most wants to read.
- **Size sets whether dodging is a choice.** At 2 km a turn of a minute or two clears almost every storm, so storms
  stop mattering. At 6 to 8 km it is always possible in a fresh wind but costs 8 to 13 minutes of a crossing, and 20 to
  31 in the worst tenth. A crew weighs that against 10 to 25 minutes of rain and gale (a 6 km disc at 5 m/s stands
  over one place for 20 minutes; the sailors' videos say 10 to 30). That is the trade the videos describe.
- **The early sign is worth having,** most in a light wind and against a storm from astern. Waiting from first sight
  to 5 minutes out costs 31 to 41 points of storms dodged at 6 to 8 km when slow. So reading the cirrus and the towers
  early pays, and leaving it late often can't be mended.
- **Drift speed hardly matters** between 4 and 6 m/s, except late and from astern. Keep today's `Speed`.

**What this leaves out.**

- The dodger knows the storm's track exactly. A crew reads a bearing over a few minutes, so real dodges come a little
  later and cost a little more. That is the 10-minute column.
- One storm at a time. With a moving disc, a site's next storm and the neighbours' storms cross the same water, and
  the gaps between them are a second choice ("dodge between cells").
- The boats keep their fresh-wind speeds right up to the rain. The gust that runs out ahead of the rain (#1142) would
  slow or stop a dodge in its last kilometre or two.
- How a 6 km disc and its tower look from 15 km, so that the bearing can be read by eye, needs Unity.

## The real task, for the curator

This changes B50's rules (each place has one storm of its own a period, under its site) and B105's (rain moves but
stays on its site's ground), so the curator decides. In `Storms`:

1. Rain a disc about 6 km across (`RainRadius` 3000 m, scaled a little by size) around `site.at`. Drop the share of
   the site's ground and the clip to it in `Moved`.
2. Let a storm stand over its track long enough to cross: overhead for the time its disc takes to cross the water
   (about 20 minutes), in place of `stormMinutes` at one place.
3. Rebalance how often each site storms, so that a place is still under rain about as much of the time as today's
   4 minutes in every 45.
4. Keep the signs (cirrus 15 minutes ahead, the towers) on the storm's own moving place, so that their bearing is the
   warning.
5. Then a Unity look: the tower and the rain's edge read as one disc on a steady bearing from 10 to 15 km, with the
   golden views and `StormTests` re-kept.
