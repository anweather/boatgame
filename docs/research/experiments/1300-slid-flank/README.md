# #1300: a high island with one flank slid into the sea

**Verdict: needs Unity to tell.** A slid flank is cheap and keeps the landings, and up close it is a plain new kind of
coast: a wall 65 to 186 m high along a third of the shore, with V-shaped valleys and pocket beaches at its foot. But
**the outline alone does not make the islands easier to tell apart from 5 to 20 km**. A slid island's outline is about
a fifth further from any other island's, but it also changes more from one bearing to the next. So an island first seen
from one side is matched from another side no more often than before (58% before, 55 to 57% after; chance is 13%). From
far off the wall would mark the island by its light, not by its outline: a sunlit or shaded face 100 m high against the
gentle side. Only Unity's lighting and haze can show that.

## The question

Would a high made island with one flank gone be picked out from 10 to 20 km by its outline? On one side the smooth slope
of a shield; on the other a long wall hundreds of metres high where the land slid into the sea, valleys cut into its foot
with a small beach at each mouth. Today every made island is the same shape on every side.

## What was built

`core/Experiments/E1300/` reads the core only (with #1116's `Relief.cs`):

- `Slide.cs`, on top of the game's own ground (`IslandShape.Natural`):
  - The seed gives the slide's bearing, its cut (8 to 32% of the way out from the middle on that side), a U bend
    (so the scar is a bay open to the sea) and two to four valleys. The slide lies in the island's past, fixed by its
    seed (D2).
  - Beyond the cut the ground is sea, 2 m deep and more seaward.
  - Behind the cut, in order: a 5 m strand, a 16 m talus apron at 33 degrees, then a wall at 70 degrees up to the old
    slope's height there (the lower of the two wins). So the summit ridge runs along the wall's top.
  - Each valley is a notch 9 to 16 m across and 25 to 60 m into the wall, with steep sides, its floor rising gently
    from the sea, and a beach at its mouth.
  - The game's beaches on the slid side are gone.
- `Land2.cs`, shared with this batch's other experiments:
  - the islands;
  - the ground's grounds for `IslandCheck.Landings`;
  - the **outline from the sea**: the highest angle above the horizon along each of 160 bearings across the island,
    from an eye 2 m up, with the earth's curve and normal refraction;
  - a view from an eye;
  - cross-sections.
- `real.py`: real heights from the public terrain tiles, about 36 m a pixel: Oahu, Kohala, Mauna Loa, Kauai, Tahiti.
- **The far test**, for 8 high Dome and Ridge islands of the cone, jungle, palms and pines (peaks 85 to 189 m):
  - Each island's outline from 8 bearings at 5, 10 and 20 km, before and after.
  - Each outline is drawn as 32 heights across its width, scaled to its top, plus its height to its width.
  - A view from one bearing is **matched** when, among all eight islands seen from a second bearing, its own island's
    outline is the nearest (mirrored or not).
  - Also measured: how far each outline lies from the nearest outline of another island seen from any bearing.

Run: `python3 core/Experiments/E1300/real.py <real>` then
`dotnet run --project core/Experiments/E1300 -c Release -- <folder> <real>`. The output is in `run.txt`.

## What was measured

| island | slide bearing | cut, m from the middle | valleys | wall: highest m, steepest degrees, share of its top half at 60 to 75 degrees | peak to wall top, m | landings before / after (after, on the gentle side) | land lost |
|---|---|---|---|---|---|---|---|
| cone Dome r 351 m peak 188 m | 236 | 34 of 320 | 3 | 186, 82, 43% | 3 | 3 / 4 (2) | 24% |
| jungle Ridge r 177 m peak 98 m | 110 | 34 of 214 | 4 | 90, 83, 71% | 3 | 5 / 4 (2) | 29% |
| pines Ridge r 153 m peak 97 m | 122 | 56 of 180 | 2 | 95, 84, 37% | 6 | 2 / 4 (1) | 31% |
| jungle Dome r 139 m peak 85 m | 280 | 40 of 128 | 4 | 82, 79, 24% | 9 | 3 / 3 (2) | 23% |
| jungle Dome r 574 m peak 189 m | 52 | 149 of 606 | 2 | 184, 82, 90% | 85 | 4 / 4 (3) | 23% |
| cone Dome r 96 m peak 105 m | 88 | 22 of 134 | 4 | 96, 81, 32% | 3 | 5 / 6 (3) | 37% |
| jungle Ridge r 173 m peak 133 m | 179 | 33 of 166 | 4 | 117, 83, 29% | 3 | 5 / 4 (2) | 27% |
| jungle Ridge r 133 m peak 89 m | 120 | 11 of 130 | 3 | 65, 83, 34% | 3 | 5 / 6 (2) | 35% |

- **The wall** stands 65 to 186 m high, 70 to 90% of the island's peak. The summit is at its top: the peak is within
  3 to 9 m of the wall's top on seven islands, and 85 m back on the widest, whose cut falls further out. The wall's
  steepest cells (79 to 84 degrees) are where it meets the game's own cliffs.
- **Landings:** every island keeps at least one on the gentle side (one to three). The valleys' pocket beaches add one
  or two (3 to 6 in all).
- **Land lost:** 23 to 37%, in the third to half the issue asked for.
- **Cost:** 3.3 microseconds a point with the game's own ground in it. Nothing to weigh.

From the sea, all eight islands:

| distance | matched from another bearing, before / after | nearest other island's outline, before / after | outline's change from bearing to bearing, before / after |
|---|---|---|---|
| 5 km | 58% / 56% | 0.092 / 0.112 | 0.110 / 0.130 |
| 10 km | 58% / 55% | 0.094 / 0.112 | 0.112 / 0.131 |
| 20 km | 56% / 57% | 0.097 / 0.117 | 0.142 / 0.140 |

A slid island stands about 20% further from every other island's outline: it is more its own. But it also looks more
different from side to side (up to 18%). So matching a view against a view from another bearing does no better: from
the gentle side it is the same even hump as before. The wall changes the outline only from the two ends of the scar,
where it is seen edge on as a step. At 20 km the tallest island stands 29 arc minutes (about the moon's width), so its
outline holds little detail anyway.

## The pictures

- `plan-1.png`, `plan-2.png`: the eight islands as today (top row) and slid (bottom row). The scar is a bay with the
  wall along it, the valleys notched into its foot.
- `real.png`: Oahu (the Ko'olau's windward wall, east) and Kohala (its north-east shore and the Pololu to Waipi'o
  valleys) from the terrain tiles, for comparison.
- `far-10km.png`: four islands from 10 km. Each row has four bearings (90 degrees off the slide either way, on it and
  behind it), each as a pair: today (green) and slid (brown). Only the two views across the slide show a step.
- `side-2km.png`: three islands from 2 km off the slid side, today (left) and slid (right). The wall faces the eye
  across the whole island, with its valleys as notches. This is the picture that tells the island, more than any
  outline.
- `valleys.png`: three walls from 260 m off, the valleys' V notches with a beach at each foot. They are crude here:
  straight-sided V's, not the amphitheatre-headed valleys of Pololu.
- `real-side.png`: Oahu's Ko'olau from off Kaneohe, and the Kohala cliffs from off Pololu. The real walls are 500 to
  900 m high, five to ten times ours, and fluted by many valleys.

## What a Unity builder must still do

Before a real task, a Unity look:
- Make one slid island behind a debug flag, `Slide.cs` laid on `IslandShape.Natural` as here.
- See it at 5, 10 and 20 km in clear noon air and at a low sun, with the far view's haze.
- Ask whether the wall's face, lit or in shade, makes it known among others from any side. That is the half the
  outline cannot answer.
- Look at 2 km against the Pali or Pololu photos, the wall drawn as cliff by `MadeGround.CliffDrawnFrom`.
- Check what the far view's shape (`IslandFar`, 160 points a side) keeps of a 70 degree wall.

If it reads, the task would be:
- a recipe flag for Dome and Ridge islands of the high biomes;
- `Slide` inside `IslandShape` after `Raised`, with its beach and cliff on the scar;
- `IslandSeedsTests` kept with the flag off.

The valleys would want #1117's ridge network or real headwalls, not V notches.

## The game half

Built on 2026-12-22 behind the switch `-slid-flank` (off by default), with made islands (`-made-islands`).

**The files:**
- `unity/Assets/Boat/Scripts/IslandMaker/SlidFlank.cs`: the slide as the trial had it, every number from the island's
  seed, and the rule for which islands: a dome or a ridge of the cone, jungle, palms or pines, its peak 60 m or more.
  That is 30 of seed 1's 547 islands.
- `unity/Assets/Boat/Scripts/IslandMaker/IslandTrials.cs`: marks those islands' recipes as slid, never a city's, and
  keeps the slide only where the island still passes its checks, keeps a landing off the scar, and keeps its reef's gap.
- `IslandShape.Natural` cuts its ground by it; `BeachAt`, `CliffAt` and `ReefAt` follow the scar (its valleys' mouths are
  beach, its foot is rock, and the reef in front of it is gone with the flank).
- `core/Tests.Islandmaker/SlidFlankTests.cs`.

**Numbers**, 8 islands from each of seeds 1 to 20, 160 in all:
- 139 are slid; 21 are left as they were by the rule above.
- Landings 636 before and 794 after, 371 of them off the scar, at least one on every slid island. Landings on the slid
  side do go, as the trial's did, and the valleys' beaches come instead.
- On the first eight of seed 1 the wall is 56 to 200 m high and 22 to 40% of the land is gone. Behind the wall the ground
  is the island's own to the bit.
- 40 of the 160 settled whole, those not slid left out: every one passes its checks, none loses its ways, no way is
  over its grade; 262 ways before, 256 after.
- **Time:** reading an island's ground costs nothing that can be measured. Fitting and settling takes about 17% longer
  (856 ms to 1,002 ms in the tests' slow build), nearly all of it the second making and checking.

**20 km cannot be answered by this.** The game makes a made island's ground only within 12 km (`MadeIslands.MakeWithin`).
Farther off it draws a stand-in from the island's radius and peak alone, slid or not. So the views stop at 10 km. If
the wall reads there, the real task must also give the stand-in its slide. Between 5 and 12 km the ground is read at 160
points a side, 5 to 14 m apart on islands this size, so a wall is a few points wide.

**How to see it:** `tools/views/far/e1300-slid-flank-views.txt`, eight views of three islands of seed 1, its two commands
at its top. `e1300-jungle-deck2km` should show it best: a wall 173 m high facing the noon sun.
`e1300-jungle-wheel5km` and `e1300-jungle-wheel10km` ask the question left.

**Owed before the switch may go on by default:** the user's word on the pictures; the island made and checked once and
not twice; the slide in the stand-in drawn past 12 km; better valleys than straight V notches.
`tools/work/prototypes.txt` names the experiments' own task (#1101) for it as a stand-in, since no tidy-up issue is filed
yet.

**Verdict: pending the Mac's pictures.**
