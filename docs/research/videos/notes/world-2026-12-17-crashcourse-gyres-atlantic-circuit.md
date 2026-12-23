# How Do Oceans Circulate? Crash Course Geography #9 (with Saga47swan Sailing's "How to master the Atlantic Circuit")

- **Link:** https://youtu.be/xa6SdvFA3w0
- **Channel:** CrashCourse (17.3M followers); the episode is presented by Alizé Carrère, a geographer.
- **Numbers:** 470,500 views, 6,500 likes (1.4% of views), 109 comments, 11 min 3 s, uploaded 2021-03-01.
- **Read with it (short, same question, the sailor's side):** "How to master the Atlantic Circuit: Best Routes & Timings
  for Your Sailing Adventure", Saga47swan Sailing (https://youtu.be/M-ZTSIS2qgw; 83,000 views, 2,650 likes, 3.2%,
  9 min 27 s, 2024-12-14). A cruising crew's plan for the round voyage across the Atlantic and back: out with the
  trades, home round the top of the Azores high.
- **Why picked:** the fourth `world` note. The others read Polynesian wayfinding (TED-Ed), precision far from the origin
  (xen-42) and Breath of the Wild's landmarks (Game Maker's Toolkit); the curator asked for a different channel and
  question and named real currents, trade winds and gyres, and how sailors used them to plan a crossing. Four searches
  (ocean gyres, the volta do mar, how sailing ships used wind and currents, global wind belts) turned up TED-Ed's
  currents lesson (3.8M, a channel already read), NASA Goddard's current animation (1.4M, no words to read), short
  school explainers, and history videos on the volta do mar with a few hundred views. CrashCourse's is the best received
  science lecture from a channel no note has read, and it follows the gyre round leg by leg; Saga47swan's is the best
  received sailor's plan of a crossing, and says what the science means at the helm. Lewis Dartnell's "How Trade Winds
  Made the Modern World" (2k views, 55 min) is kept for a later run.
- **Tags:** calms, fishing-grounds, belts-and-currents, currents-round-islands, the-slack

## What it teaches

- **Currents are rivers of energy, driven by the wind and by the water's height (1:19 to 3:20).** Warm water stands a
  little higher than cold, salt water sinks; water runs from the high to the low. On top of that the steady winds drag
  the surface along. There are about 30 named surface currents, each a "highway" that runs the same way year on year.
- **The wind blows over land; the water cannot (3:22 to 3:40).** Currents follow the winds but are not their mirror:
  land turns them, so they take odd shapes where there is much land.
- **The gyre, leg by leg (4:57 to 6:26).** The trade winds drive the water west along the equator; it piles up against
  Asia and turns north along the coast as a warm, fast current (the Kuroshio); at the westerlies' latitude it wobbles,
  leaves the coast and runs east; it meets America and turns back south as a cold current. A bottle can ride the loop
  for years.
- **Where floating things gather (0:00 to 0:30, 6:30 to 6:40).** Each of the five great gyres has its garbage patch in
  its still middle, under the high, mostly a soup of small bits, always moving.
- **With no land in the way, the current runs round the world (6:52 to 7:11).** South of 40 degrees there is almost no
  land, so the Antarctic Circumpolar Current circles the globe unbroken, eastward with the westerlies.
- **Warm currents warm the east coasts, cold ones dry the west (6:44 to 6:52).**
- **Upwelling feeds the sea (8:09 to 8:50).** Deep water rising brings nutrients up; the places it does cover about 1%
  of the ocean and give up to half the world's catch.

From Saga47swan:

- **The high is the map (0:38 to 1:35).** The Azores high sits in the middle of the North Atlantic; the wind goes round
  it clockwise, westerlies to its north, the north-east trades to its south. To cross and come back you sail round it.
- **Out is easy, home is hard (1:08 to 2:20, 5:20 to 6:50).** East to west you go south until the trade wind is fully
  set in, then turn west: three weeks downwind. West to east the straight line runs through the high's calms, so a
  sailing boat goes north past Bermuda, across the horse latitudes (calm, shifting wind, the odd storm), then east on
  top of the high in the westerlies.
- **Don't cut the corner (7:50 to 8:05).** Turn east too early after Bermuda and you are caught in the high's calms.
- **Be in the right place at the right time (0:02 to 0:20, 6:00 to 6:40).** The out crossing has a wide window
  (November to May); the way home a narrow one, between the winter's gales and the hurricane season.

## Against ours

Ours is the wind belts and the great winds at the edges (W14's study, W16, W26, `WindBelts`, the glossary's "wind belt"
and "trade wind"; `unity/docs/weather-and-storms.md`), the currents as studied and not yet in play (W15's study,
`docs/design/studies/W15/README.md`, `core/World/SeaCurrents.cs`; the ready tasks W18 #783 and W19 #784), the calm in the
slack (`Calm.Slack`), the open sea's fish (`Life/FishingGrounds.cs`, `PlanWater`), and the world without seasons (W21,
`unity/docs/sky-and-light.md`).

- **Ahead (the round voyage is the world's shape):** the Atlantic circuit takes a sailor months to sail out in one wind
  and home in the other. Ours lays the same loop 17 to 19 km across: a trade belt from the east-north-east beside a
  return belt from the west-south-west, with a slack of light air between, and W15's streams running down each belt's
  middle with its wind, so a crew goes out in one and home in the next. W15's passages show the planned way pays along
  the belts (the raft to the fourth city 305 to 178 minutes with belts and streams) and doesn't across them.
- **Level (straight streams, for a world with no continents):** our streams run east and west the length of the world,
  never turning into a loop. With no continent to turn them in a world that wraps east to west, that is what the real
  ocean does where it has no land: the Antarctic Circumpolar Current.
- **Level (the horse latitudes):** our slack is the horse latitudes small: light, wandering air where two belts meet, a
  calm that lasts longer there, and a still bank of heaped cloud over it to read from far (W17). Saga's "go south until
  the trade is fully set in, then turn west" is a crew finding a belt's middle by its lines of cloud.
- **Behind, already a task (land turns the water):** W15's streams run straight past the islands ("round headlands" is
  its open question): no current turned along a big island's shore, quickening off its points, with an eddy in its lee.
  It belongs to W18's build; the video's point is added to #783 as a comment, not filed again.
- **Behind (the open sea is as good to fish anywhere):** past 400 m from an island every 50 m square may hold an
  open-sea shoal, chosen by the bed's depth alone (`PlanWater.Fish`, `FishingGrounds.In`). The real ocean's fish
  gather where waters meet and well up; ours give W19's birds over a foam line no reason to be there. Experiment #1323.
- **Behind (nothing on the water marks the slack):** the real gyre's still middle gathers weed and drift (the Sargasso,
  the garbage patches). Our slack shows in the sky only; on the sea a crew learns it by the sails going slack.
  Experiment #1324. The point that litter should drift with a current, not only downwind, is added to #1127.
- **Not for us (warm and cold currents):** the real gyre's legs carry warmth north and cold south because land turns
  them. Our streams run east and west and carry no warmth across the world; the warmth comes from the place (D57). It
  would come back only if the streams were turned by land.
- **Not for us, now (the crossing's season):** Saga's first rule is the window: the out crossing between November and
  May, home between April and June. Our world does not go round its sun, so there are no seasons (W21); the nearest
  thing is the hour of the day (the ice wind strongest at dawn, W26; W15's passages move 1 to 5 minutes by the hour
  they leave). When seasons come back, a season for the long crossings is worth a look.

## Experiments

- #1323: would open-sea fish gathered along the streams' edges and off islands' down-current points, thin elsewhere,
  make a current's foam line and its birds a place to fish, where now every open-sea square is as good? (Outside, S.)
- #1324: would floating weed and drift lying thick in the slack between two wind belts show a crew from the deck that
  they are sailing into the calm band before the wind dies? (Unity, the pictures, S.)
- Comments added to #783 (W18: a stream turned and quickened by a large island, with an eddy behind it) and #1127 (an
  island's litter drifting with the current once W18 is in).
