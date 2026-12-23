# #1295: a calm as a drifting disc of still air

_The first write-up (2026-12-17): the rule as it is built in the game, behind `-calm-discs`, and its numbers. The later one, how far off a disc shows and whether skirting it pays, is [README.md](README.md). The text is as it was but for its files' new names. The disc's water and its view key, which it lists as left for Unity, were built on 2026-12-22 (README.md, "The discs in the game"); the pictures were not taken._

**The question:** would a calm as a disc of still air 2 to 8 km across, drifting slowly (under 1 m/s), its glassy
water ending at a sharp edge, often left behind by a storm, be seen from a distance in time for a crew to skirt it?
Today a calm settles over a fixed region about 9 km across for 4 to 8 minutes, and its one promised sign ("the clouds
stand still") is never drawn, so a crew only feels the wind ease.

**Where it stands (2026-12-17): the numbers are in, the pictures are not.** The PC was lent for the day, so this
branch holds everything that runs without Unity: the discs themselves, their tests, the numbers program and two
maps. What still needs the Editor: the sea drawing a disc's glassy water as a place (today's calm water,
`Sea/CalmWater.cs`, is drawn only as a time where the eye is, so a disc ahead would not yet show), the view keys, the
pictures from 5, 2 and 0.5 km and from the edge by day and under an overcast, and the sheet at
`unity/Builds/pictures/E1295/for-user.jpg`.

**The answer so far, from the numbers alone:** a disc is a much fairer calm. Today a crossing of 16.6 km across the
open sea round home meets dead air nine times in ten (92%), held about 11 minutes and losing 14 minutes on average,
with no sign it could act on. With the discs (30 to 90 minutes long, the switch's own), one crossing in six meets one
(17%), and the average crossing loses under 4 minutes. A crew that steers round a disc when it sees it at 2 km clears
46% of the calms it would have met, and 59% of those that did not form round the boat (a calm that forms where you
already are can't be steered round). At 5 km it clears 49% (62%); at 0.5 km 32% (41%). So seeing a disc from 2 km
gets most of what seeing it from 5 km would. Whether a crew can actually see the glassy edge from 2 km is the
question the pictures still have to answer.

Short discs (8 to 20 minutes, as often as today's calms) were tried too. They are no better: more of them form round
the boat (56%), so steering clears only 29% to 31%.

## What was built

Behind a switch, the default unchanged (`CalmDiscs.On` false, every path the one it was):

- `unity/Assets/Boat/Scripts/Sky/CalmDiscs.cs`, `-calm-discs` (a row in `CommandLine`'s table, #1295). With it on,
  `Calm.Regional` reads the discs instead of the calms over fixed sites, and a calm gives way only to a storm's
  rain, not to its high cloud (`Calm.Signs`). That way a disc can stand under a dying storm's top.
  - **Discs of their own:** one per site of a lattice 40 km apart (`OwnKm`), one in each four of calmDays' periods
    (`OwnEvery`), fewer toward the ice (`Calm.Keeps`, as today's).
  - **Discs left by storms:** half of the middling and great storms (`Trails`, fewer toward the ice) leave a disc
    where they die. `Storms.Ends` (new; it reads the storm sites as `Storms.Gather` does) gives each storm's end:
    its place (the end of its track, `to`), its way and its time. The disc's dead air starts once the signs' minutes
    have passed after the storm ends, and it drifts on the storm's way.
  - **Shape:** 2 to 8 km across from the seed (a left disc larger behind a larger storm). It drifts 0.2 to
    0.9 m/s, the steering way within 40 degrees for one of its own. Its dead air ends within 150 m either side
    of its edge (`Edge`). In time it eases in and gives way as today's calm does (`Calm.Shape`: three easings,
    dead, the gust back).
  - A pure sum of the seed, the clock and the place (D2). The storms ending in a 20 km cell are kept per thread,
    half an hour at a time.
- `core/Tests.Sky/CalmDiscTests.cs`: off unless asked; 2 to 8 km across and under 1 m/s; dead within two edges of the
  edge; the same answer twice and round the world; a left disc is born where and when a middling or great storm dies.
- `core/Experiments/E1295Rule/`: the numbers and the maps (`dotnet run --project core/Experiments/E1295Rule --
  docs/research/experiments/1295-calm-discs 40`, half a minute). `E1295_ONE=<variant>,<leaves>,<from>,<sight>`
  traces one crossing.

## How it was measured

`first-write-up-numbers.md`, seed 1, 40 days of the pace (13.3 hours of play):

- **Dead air at a place:** 24 open-sea places 10, 20 and 40 km round home, every 10 s. Today: 5.3% of the time, a
  calm every two hours, 6 minutes at the median. Long discs: 1.4%, one every 33 hours at a place, 21 minutes at the
  median, 46 at the longest.
- **Crossings:** 1280 crossings of 16.6 km between places on a ring 10 km round home (passing 5.6 km from home's
  middle), one leaving each place every 10 minutes. She sails at 3 m/s times the wind's share and rows at least
  1 m/s. Seeing a disc means its edge is within the sight once its wind is half gone; she then steers along the
  tangent 300 m clear of its edge, drift and all, and back for her mark once it is clear. "Formed round her" means
  she was inside the disc when it began to ease in.
- 43 long discs came within 40 km of home in the 40 days, 12 of them left by storms. They are 5.4 km across and drift
  0.54 m/s at the median, with 58 minutes of dead air.

The maps (60 km square, teal the dead and easing air, blue the storms' rain; today on the left, the discs on the
right, at the same moment): `map.png` at the longest-held crossing's calm, and `map-left-by-a-storm.png` in the stormy
seas, discs left among the storms that died there.

## What is left, and what the real task would be

- **Unity (waits for the PC):**
  - A disc's water drawn glassy as a place, its edge where the ripples stop (`CalmWater`, from `CalmDiscs.Near`
    around the eye).
  - The view keys (a disc at 5, 2 and 0.5 km and from its edge, by day and under an overcast).
  - The pictures and the sheet.
  - The clouds standing still over a disc (calm's second sign, never drawn, B438).
- **If taken:**
  - The discs replace the calms over sites.
  - The settings (calmLeast, calmMost, calmKm) are re-read as the discs' life and size.
  - The calm's signs are read against the disc as it comes, not the place.
  - The tests of today's calm (`CalmTests`, `WeatherKindTests`'s calm rows) are re-kept to the discs.
