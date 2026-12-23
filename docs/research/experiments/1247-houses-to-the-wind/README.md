# 1247: the starting village's houses set to the steady wind

Issue #1247, from the note on "Tales of Taonga - The history of the Samoan fale" (TheCoconetTV).

## The question

Today every home in the starting village turns its door to the fire. If the houses were set as island builders set them,
could a crew read the steady wind from the village alone? That means the long side across the wind, and the door, the
woodpile and the canoe shed in the lee.

## What was built

`core/Experiments/E1247/`, a console program on the core. It changes no game type.

- **`HomeVillageTrial.cs`** and **`HomeHouseholdsTrial.cs`** are copies of `HomeVillage` and `HomeHouseholds`. With no wind
  they lay the game's village, hut for hut and thing for thing, on all 30 seeds (checked on every run).
- **Given the wind** of the belt the village lies in (`WindBelts.Wind`):
  - each long house's ridge lies across the wind and its door faces the lee, with the game's own 18 degrees of swing
    either way;
  - a round hut's door faces the lee only where the fire lies to windward (within 90 degrees). The walk-in hut keeps its
    place, as play needs;
  - each woodpile goes in the lee of that wind, where the game puts it away from the sea;
  - the canoe shed stands in the lee of the boatwright's house, on the first ground that holds it within 60 degrees. It
    still faces the water, or no canoe could leave it.
- **`VillageEye.cs`** is a plain drawer at the game's own pixel scale (a 60 degree view on a 1080 line screen). It counts
  the pixels each door shows. It has flat light, and the island's own palms.
- The village has no cookhouse, so that part of the issue was not tried.

Run it with `dotnet run --project core/Experiments/E1247 -c Release -- <folder>` (about 40 s, the same every time).

## What it shows

The arrow is the steady wind, the red strokes are the doors, the brown dots the woodpiles, the orange dot the fire. Today is on
the left, set to the wind on the right. The top row is seed 1 (a return belt, wind from 250). The bottom row is seed 5
(a trade belt, wind from 70).

![The plans](plans.png)

From a raft 150 m off the shore. From the top: seed 1 today, seed 1 set to the wind, seed 5 today, seed 5 set to the wind.

![From the water](from-the-water.png)

| 30 seeds | today | set to the wind |
|---|---|---|
| long houses' ridges within 30 degrees of across the wind | 27 of 90 (30%) | 90 of 90 (100%) |
| homes with their door within 45 degrees of the fire | 240 of 240 (100%) | 115 of 240 (48%) |
| homes with their door within 45 degrees of dead leeward | 26% | 79% |
| round huts' woodpiles in the wind's lee | 19 of 150 | 143 of 148 |
| round huts' woodpiles on the windward side | 91 of 150 | 0 |
| household things that found no room | 93 | 139 |
| wind's side told by the doors that show from the raft, return belt | 25 of 26 | 26 of 26 |
| wind's side told by the doors that show from the raft, trade belt | 0 of 4 | 0 of 4 |

The last two rows are a simple reader who takes the doors in sight for the lee side. It is a sum, not a person.

- **The ridges cannot tell the two winds apart.** The belts blow from 70 and from 250, along one line. A ridge set across
  one lies across the other, so the measure the issue asks for is met in full and says nothing about which way it blows.
- **Only the doors tell the side.** On seed 1 the raft sees all eight homes' doors, and on seed 5 only one. That one is
  the walk-in hut's, which play holds in place, and it points the wrong way. The sign in a trade belt world is a blank
  wall, which a crew who has not been told the rule will not read.
- **Today's 25 of 26 is luck.** The sea lies between north and east of the village on these seeds and the walk-in hut's
  door faces it, so today's village says "west" in every world. 26 of the 30 worlds happen to have a west wind at home.
- **A door is 28 to 54 pixels in all** at 150 m, about 4 by 9. The ship's higher deck changes nothing.
- **The village stops gathering round its fire.** Half the doors turn away from it. On seed 1 the three long houses turn
  their doors to the sea.
- **The wind at the village is often not the steady one.** 150 m off, over 20 days on 8 seeds, it blows within 45 degrees
  of the belt's for 41 to 48% of the hours, and against it for 12 to 34%. The land and sea breeze does this: without it,
  the figure is 77 to 82%. So the sign would be true of the open sea, and look wrong from where it is read.

## The verdict: **don't**

The issue's test is whether a player can say the wind. The ridges say the same in both belts. In a trade belt the only door in
sight is wrong. The wind felt while looking agrees with the sign less than half the time. The price is the village's
gathering round its fire, which reads well today.

**One part is worth taking alone: the woodpile.** The game says it lies "against the wall away from the sea wind", but on 26 of
30 worlds the steady wind comes mostly off the land, so 61% of the round huts' piles stand on the windward side. Taking the lee
from the belt's wind puts that right without turning a house. It is one line in `HomeHouseholds.Outside`, with the wind
handed in through `HomeVillageSite`. The village's kept plans and pictures would have to be taken again. Size S.

## What a builder with Unity must still do

Nothing for the turned houses. For the woodpile: hand the wind in where the site is filled (`HomeVillageLaid`), lay the
village, and look at each hut's pile once.

If the curator still wants a wind sign at the village, one that moves with today's wind (smoke, washing, a streamer on
the dock) would be true at every hour. That was not tried here.

## Not done, or unsure

- **No player was asked.** The reader is a sum over door ways.
- **The drawings are plain shapes in flat light,** with no undergrowth.
- **The 30 seeds hold only four trade belt villages.** The rule there is the same in each, but the count is small.
- **Seeds other than 1 already have faults today** in the game's own plan (130 over the 30 seeds, 171 when turned).
  Seed 1 has none today and two when turned: a sleeping mat each in two long houses.
