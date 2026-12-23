# The Longitude Problem - Improving Navigation with the Harrison Clocks (Drachinifel)

- **Link:** https://youtu.be/zlRxWJ_kGEA
- **Channel:** Drachinifel (602k followers), a naval historian. Filmed at the Royal Observatory, Greenwich, with its
  museum's help, John Harrison's sea clocks running behind him
- **Numbers:** 722,800 views, 16,760 likes (2.3%), 1,500 comments, 66 min 55 s, uploaded 2023-05-24
- **Why picked:** world, craft and sound had five notes each; world comes first in the table, and next after the last
  run's play. The five read steering by stars and swell, numbers far from home, Zelda's landmarks, the gyres and the
  tide. The first asked which way a crew is heading; none has asked where they are once the land is gone. Searches: the
  longitude, reckoning before satellites, latitude and the Arab star stick, the Vikings' sun compass, the lead line,
  lighthouses, finding a harbour, whirlpools, icebergs. The two best received on the longitude, Map Men (3.0M, 9 min)
  and Be Smart (1.0M, 14 min), tell the clock's story and little of what sailors did without one; this one spends its
  first half hour on that. Read to choose, and named where used: John Huth's Harvard lecture "The Art of Wayfinding"
  (https://youtu.be/X2Y4JdoLPv4, 10k, 70 min) and "How Do Lighthouses Work?" (Ticket To Know,
  https://youtu.be/072wpvM7aS8, 697k, 11 min). This note adds a tag to the wayfinding area, `harbour-lights`: nothing
  named a light that says which place it is
- **Tags:** the-chart, sun-and-day, sun-and-pole-star, land-signs, harbour-lights

## What it teaches

**Heading, speed and time go wrong by themselves (7:33 to 8:36).** Know your heading and your speed and you can draw
your way on a map. Wind, waves and currents push you off it all the while, and nothing tells you. In 1707 a fleet drove
on to the rocks of Scilly and up to 2,000 men drowned (3:04 to 5:32). Part of the cause was a current that some sailors
suspected and nobody confirmed until the next century (5:32 to 5:54).

**North and south is easy (10:11 to 10:56).** The height of the noon sun gives it, "down to just a vertical stick". So
does the pole star. Arab sailors counted it in fingers held out at arm's length, a degree and a half each, then with a
small board on a knotted string (Huth, 54:09 to 55:18).

**So they sailed to the row, then along it (15:20 to 16:48).** Go north or south until you stand on your island's row,
then east or west until you meet it. The Norse did the same (Huth, 25:40 to 26:02). It is the long way round, and once
on the row you may not know which side of the island you are. In 1741 Anson reached the right row, went west for four
days, gave up hours short of the island and turned back. It cost him over two weeks and 80 men (16:48 to 18:41).

**East and west is time (12:00 to 12:41).** Noon comes sooner the further east you are. One clock kept at home's hour
and one set by your own noon: the difference is how far you have come. On land that was easy. At sea no clock kept time.

**The sea's floor is a landmark, if you know which one (14:15 to 15:20).** A lead on a line finds the bed rising toward
land. But it rises in many places: the fleet of 1707 had found it the day before, and placed itself 200 miles off
(2:17 to 3:04).

**A light at a known place tells you yours (23:17 to 24:53).** One scheme would have anchored old ships across the
ocean, each firing a rocket at set times, so that whoever saw it knew "by its color and time" which ship it was.
Lighthouses do it: each has its own flashes and sometimes its own colour (Lighthouses, 3:26 to 4:10).

**The sky's own clocks (25:37 to 28:47).** Jupiter's moons go behind it at the same moment for everyone, but try keeping
a telescope on them from a rolling deck. The moon's place among the stars works too, for four hours of sums (53:41).

**Two answers aboard, and which to believe (19:08 to 19:55, 48:34 to 49:42).** On its first voyage home Harrison's clock
put the ship 60 miles from where her officers had her, and was right, on much the same approach as the fleet of 1707.
Later a captain short of beer reckoned Madeira days away; the watch said less than one, and in the morning there it was.

**One moment given to every ship (62:44 to 65:00).** At one o'clock a ball drops down a mast on the observatory's roof,
and every ship in the river sets her clock by it.

## Against ours

Read in the research worktree: D15, D16, D52, D57, D60; `Chart` and its notes; `Warmth`, `NightStars`, `Sky.NightSky`;
`SeaCurrents`; `IslandShape`; `CitySkyline`, `CityNights`, `FarLights`; the paper prototypes P2, P3 and P7; what is left
of the finding-the-way prototype (#129, #130, #228). What is marked (worked out) comes from a small program over the
core, not kept.

- **Ahead: place and time are one here, exactly.** Since the sun goes by place (W21), an hour of it is 10 km and night
  sweeps round the world. With a 20-minute day the sun comes up 5 seconds sooner for each kilometre east. The pole star
  stands as high as the latitude, 14.6 to 15.4 degrees at home all night (worked out); a degree is 1.24 km north of home
  and 4.28 km south. Every machine reads the one clock, the thing they took a lifetime to build.
- **Ahead: a row here has its own wind.** The wind belts run east and west, so a crew that has reached her island's row
  has a fair wind along it one way, and in the next belt the other.
- **Level: the stream nobody noticed.** Ours would do as Scilly's did: over 40 km a raft that takes no notice of the
  streams is carried 1.7 km in the middle case and 6.8 km in the worst tenth (worked out).
- **Level: a chart measured in days.** The knotted cord along our chart's edge counts days' sail, as Pacific navigators
  counted distance (Huth, 68:05).
- **Behind: she is told where she is, and never finds it.** The chart ends the crew's track in an arrowhead within 400 m
  of her true place, so the sky above is only for looking at, a stream shows itself at once, and the navigator reads
  where Anson had to judge. It does matter on a long passage: steering well by the sun and stars and counting the time,
  a raft raises her island on 97 of 100 passages of 15 km, 90 of 40 km and 74 of 80 km, the ship on 100, 96 and 81
  (worked out: clear air, seeds 1 to 3). Experiment #1670.
- **Behind: at night every town is the same town.** All nine burn the same three oranges, though each guide gives its
  town a night of its own. No harbour has a light: the bone and chalk towers' lamps are not lit, and the lighthouse is a
  line in a list of sites. With the moonless night about to go truly dark (#1632) these are what is left to steer by.
  Experiment #1671.
- **Behind, not filed: the sea's floor says nothing.** The lead line has been in D7's table from the start and is not
  built. It would not warn a crew as it is: coming in, the bed is first under 20 m deep only 160 m off the shore in the
  middle case and 220 m nine times in ten (worked out, 138 islands), a minute and a half on the raft, half a minute on
  the ship. Its use here is to find the ship water to anchor in.
- **Not for us: the moon as a clock.** Ours moves 45 degrees a day among the stars. To place a crew within 2 km an eye
  would have to judge it to a sixth of its own width, and then do the sums.
- **Not for us: weeks lost.** A crew who reckon wrong should lose minutes, and see why.
- **Not for us now: marks that lead a boat in.** "How to use pilotage skills to enter any harbour" (Motor Boat &
  Yachting, https://youtu.be/ez9HwKnu4FE, 74k, 15 min) shows the best of them: one lamp, white down the safe line, green
  if you stray to one side, red to the other (4:43 to 6:28). Our harbours have nothing to be led round. Of the 50 great
  cities of seeds 1 to 10 the ship can run straight for the quay from 132 to 253 degrees of the sea outside, all but one
  (52 degrees: Sus, seed 9) (worked out, against the city's own island). It is the video to read if a harbour is ever
  given a narrow way in.

**A question only the user can answer:** should the chart mark the boat when no charted land is in sight? #228 already
asks whether the chart may ever be wrong. This is a third way: the land always true, her place left for the crew to
find. #1670 is worth doing only if the answer may be no.

**Found on the way,** for the curator, not filed:
- The moon's small moon never passes in front of it or behind, though D15 says it does and `Sky.shader` has the line
  that hides it. Its swing (`Sky.NightSky`: 4.2 of the moon's radii wide, 0.35 as tall as wide) never brings its near
  edge closer than a fifth of a radius from the rim. About 0.2 as tall would take it across the face and behind it,
  each once in 52 minutes: a sight, and the same moment for every crew.
- P7's rule has a star sight move the reckoned place "to the truth". A star gives the row and no more, as P2 has it.

**Left for later world runs:** Huth's lecture again, for the swell an island throws back: small, only its longest waves,
and enough to feel an atoll from 50 miles off (42:28 to 52:05); ours bend round an island but do not come back off it.
And whirlpools: ours are built (B162), no tag names them and no note has set them beside a real one, but no talk by
someone in the field turned up.

## Experiments

- #1670: could a crew find where they are from our sky alone, north or south by the pole star's height, east or west by
  how much sooner the sun comes up than at home, near enough to raise a far island, and is it a pleasure for two? (S for
  the sums, M with a page to play; no Unity.)
- #1671: on a dark night, would a crew know which of the nine towns they have raised by its lights alone, each lit as
  its own guide says? (S; no Unity.) The one to do first: it needs no decision, and the towns are being finished now.
