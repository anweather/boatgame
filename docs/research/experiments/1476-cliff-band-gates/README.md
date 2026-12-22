# #1476: a cliff band round the high ground, with one or two breaks

**Verdict: needs Unity to tell, after the band is rebuilt from the rock.** As a gate the band works on paper:
- On eight islands the top is still reached from every landing, but only through a break, and the walk to it is 1.3 to
  2.5 times as long.
- Of the walks that go straight uphill from below the band, 60 to 100% end at its foot. The way round from where the
  straight way meets the band to the nearest break is 85 to 652 m along its foot, half a minute to three and a half at
  the walking pace.

But a band laid on one contour is a ring of even height that follows the hill exactly. From the beach it reads as a
fence round the summit, not as rock (`from-the-beach.png`), which is the very thing the issue says to check. Before
anyone plays it, the band wants its height, its line and its top broken by the beds. The play question (do two players
read a wall as "try round the side" or as "no way"?) is Unity's.

## The question

Would a made island's high ground ringed by a cliff band with one or two breaks (a gully, a scree ramp, a ledge to
scramble) make reaching its top a way you find by walking round its foot, as A Short Hike's cliffs are its gates?
Today any slope under a grade of 1.5 is walked straight up.

## What was built

`core/Experiments/E1476/` reads the core (with #1116's `Relief.cs` and #1300's `Land2.cs`):

- `Band.cs`, on the game's own ground (`IslandShape.Natural`):
  - **The band:** at a height from the seed (50 to 65% of the peak), the ground steps up 6 m at once, so the band is
    a cliff on any grid.
  - **The breaks:** one or two, on bearings from the seed at least 100 degrees from every landing (50 degrees on a
    second pass). On an island with landings all round, the bearing farthest from them (one island of eight). In a
    break the same 6 m is spread over a scree ramp 14 m across the band, as steep as a stair.
  - No new button, no gate with an item (D7). Nothing marks a break yet: a worn line, a cairn or birds (D36) are for
    the real task.
- **The walk:** a flood over a 1 m grid from every landing (`IslandCheck.Landings`), each step no steeper than
  `Footing.Ledge` (1.5) or a 0.45 m scramble (the sailor's `scramble`). Measured: the share of the land reached,
  whether the top is, and the shortest walk to it.
  - This is the walk #1475 asks for, run here on these eight islands only. #1475 itself has not run.
- **Uphill walks:** from up to 400 seeded points below the band, step to the steepest neighbour until the next step
  can't be walked (a wall) or none is higher (a top).
- **The way round:** from where the straight line from the first landing inward meets the band, the arc along the
  band to the nearest break.

Run: `dotnet run --project core/Experiments/E1476 -c Release -- <folder>`. The output is in `run.txt`.

## What was measured

| island | band at m, breaks (bearing) | landings (bearing) | today: land reached, top, walk to the top m | with the band | uphill walks from below the band: ending at its foot / at the top | the way round to a break, m |
|---|---|---|---|---|---|---|
| pines Dome r 296 m peak 133 m | 76, one (216) | 15, 114, 345 | 100%, yes, 264 | 100%, yes, 651 | 43 / 4 of 60 | 652 |
| jungle Ridge r 316 m peak 129 m | 77, two (273, 103) | 21, 192 | 100%, yes, 307 | 100%, yes, 473 | 51 / 0 of 78 | 176 |
| pines Ridge r 255 m peak 105 m | 68, one (190) | 78, 279, 315 | 100%, yes, 254 | 100%, yes, 466 | 44 / 0 of 73 | 133 |
| cone Dome r 303 m peak 180 m | 107, two (92, 192) | 270 | 100%, yes, 341 | 100%, yes, 502 | 69 / 4 of 110 | 220 |
| cone Dome r 232 m peak 117 m | 67, two (154, 291) | 102, 225, 0 | 100%, yes, 235 | 100%, yes, 313 | 45 / 0 of 45 | 170 |
| glowmoss Dome r 244 m peak 50 m | 32, two (319, 97) | 171, 261, 39 | 100%, yes, 188 | 100%, yes, 293 | 39 / 1 of 54 | 98 |
| jungle Ridge r 215 m peak 121 m | 71, two (324, 64) | 126, 156, 207 | 100%, yes, 227 | 100%, yes, 327 | 100 / 0 of 143 | 85 |
| jungle Ridge r 180 m peak 76 m | 47, one (225, farthest from nine landings) | nine, all round | 100%, yes, 177 | 100%, yes, 230 | 72 / 2 of 85 | 177 |

- **Today these eight islands gate nothing.** Every landing reaches all the land and the top, the walk 177 to 341 m.
  This is a first, partial answer to #1475 for high Dome and Ridge islands.
- **With the band** the top is still reached from every landing, through a break. The walk to the top is 53 to 387 m
  longer (1.3 to 2.5 times). Straight uphill from below the band ends at its foot 60 to 100% of the time; the rest end
  on a lower knoll or the top by a break.
- **The way round** is 85 to 652 m along the band's foot from where the straight way up meets it.
- **On islands with many landings** (the last, nine landings all round), "no break on the landing's side" can't be
  kept: every side is a landing's side.

## The pictures

- `plan.png`: six islands with the band. The landings are blue, the breaks yellow. Nothing is tinted as unreached:
  all the land is reached by a break.
- `from-the-beach.png`: three islands from 6 m up the beach of their first landing, looking at where the straight way
  up meets the band, today (left) and with the band (right). The band is a grey ribbon of even height along the hill:
  a wall round the top, not a rock face. Real bands (basalt flows, a sandstone cap, a chalk scarp) vary in height
  along their length, dip, step back where a softer bed is under them, and fall in blocks at their foot.

## What a Unity builder must still do

1. **First, outside:** run #1475's reach measure over seeds 1 to 50 to say how open the made islands are today.
2. **Then rebuild the band from the rock:** its level from a hard bed of `CliffBeds` with its dip, not one contour.
   Its height should vary (3 to 10 m), its top be broken, blocks lie at its foot (`CliffRelief`), and it should be
   drawn in the cliff look (`MadeGround.CliffDrawnFrom`). Each break gets a tell seen from below (a worn line, a
   cairn, birds).
3. **Then play it on two or three seeds:**
   - Land two players on each with the band and on the same seeds without.
   - Time how long they take to find the way to the top, note where they look first, and ask whether the wall read as
     "try round the side" or as "no way".
   - Take a picture from the beach to check the band reads as one rock.

Only if that play says yes is it a task: a recipe flag, the band laid in `IslandShape` after `Raised`, its breaks kept
clear of the sites, and the trail (`IslandGrowth.trail`) led through a break.
