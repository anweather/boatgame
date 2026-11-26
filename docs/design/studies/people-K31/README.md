# People with days (K31)

The owner (2026-11-26): "People in cities should also have jobs and places to go and reasons for doing things." Built in
plain C# in the core, in the talk module (`unity/Assets/Boat/Scripts/Talk/`, its `CLAUDE.md` "Their days" has every
class and number), on D50's people who speak. This folder holds seed 1's chalk city's day,
[day-seed1.md](day-seed1.md), written by `dotnet run --project core/Islands -c Release -- people 1`. Each city's day in
plain words is its compendium folder's `days.md` (`docs/design/cities/<id>/days.md`).

The game's rules kept: almost no chance (a person's day is fixed by the world's seed, the day and that day's sky, so a
player can learn it); every danger has a warning sign (the fishers walking up from the harbour at a storm's first sign,
the stalls folding before the giant's hour); words that fit in the world (each reason a short line in the city's voice,
never interface text); show rather than tell (the reasons are said only when asked, or read from what people do).

## What a person is

A name, an age (a child, grown, old), a household in a home of their city's plan (a shop's keeper in the home nearest
the shop; the working grown of a household share a job, and the jobs, the town's shares kept, go to the households
that live nearest their work by the streets, the job with the fewest places first: the fishers by the quay, the
shepherds by the fields),
their kin (the household), one or two friends from the homes nearest, two or three things they care about from their
city's compendium, a trade of their city's own (the compendium's `days.trades`: the chalk city's framers and
horse-scourers, the white grid's salters and pan-rakers, the bone city's rib-hall keepers, the giant's girth-keepers,
the hulks' pump hands and tar-watch) with a workplace that fits it (a building or place of the plan in a zone the job
fits, the nearest to home; a nearer place its job's zone fits when the trade's own is past 80 m), and whether a
neighbour owes them coins. Made on demand a household at a time, the same
every time in any order.

## A day

The day in quarter hours from the city's customs (`CityDays`): asleep, at home, walking to work by the streets (major
roads first), at work, the household's shopper at the market every other day, a child at the well, the old sitting at
the market, out at dusk (the inn or the great building when it is near, else the fire in the street), the city's own
customs (the cone's climb before dawn, the stilt city's pots at first light, the birds coming home to the cliff, the
cap town's bridge walkers), the night watches (the salting house, the rib hall's count, the hulks' tar-watch), and the
giant's hour, when no one walks. Rain empties the market and calls the children in; a storm's first sign sends the
fishers home at once; a storm keeps everyone in; their creature's sign keeps the children in all day. Needs change it:
the short look for what their work lacks at the market, the owed call at the debtor's door at dusk, the hungry stay in.

They stroll, at two thirds of the player's pace (2.13 m/s, 107 m a game hour), and a day walks at most about three game
hours: a day that would walk more is made again more thriftily, a step at a time, until it fits (no walk home at noon,
they rest at work; then no outing past the fire in their street; then no errands; and last the work done at their own
door: the net mended on the step, the loom set up at home). The night watch is kept by those of its job who live
nearest the post; one too far to walk home and back sleeps at the post by day.

## Asks from people

A need the town cannot meet becomes an ask on the board, given by the person who has it, standing where their day puts
them: short of a good their work uses (the stock under half a week's need: "Bring me ten resin."), hungry (the town's
food under a day's eating, the poor first, from the one town store), owed (fetch a neighbour's debt). At most three a
day.

And every other ask on the board is a person's too (K32, `AskGivers`): the board is where the people's tokens hang. A
fetch is hung by one whose trade uses the good (the cook for food), a gathering by the cook or the weaver short of hands,
a parcel or a passage by one with kin over there, the roost by an elder, a chart, a race or a sounding by a boatwright,
a feast's catch by the cook, the hermit's water by a cook or an elder, a storm ridden out by an elder. The two with no
natural giver have one: **the bell or anchor off a wreck** is asked for by the household whose old one lost that boat
(its grown grandchild, or the old one), and **a beast driven off** by the fishers or gatherers whose ground (the
waterfront, the fields) it troubles. Never a child, nobody twice on a day's board when another fits. The giver offers
it face to face too, and thanks and pays when it is done.

## What Unity's half must draw

- **The people near the player, walking their day:** each frame (or a few times a second), `Folk.Near(the player's
  place, about 120 m, the day, the hour, the sky, the stock)` for the people to draw, each at `PartAt(hour).At(hour)`,
  facing along their walk (the path's next point) or, at a stay, toward the stay's place; the rest are not drawn. The
  day and the hour come from the world's clock (`GameClock.World`, `TalkSettings.Day` and `HourAt`); the sky from the
  weather at the city (`TalkTowns.SignAt` an hour at a time); the stock from the economy's `Settlement`.
- **By the body the game has:** the players' figure (`Scripts/Look/`, the robot body), scaled for a child and stooped a
  little for the old, coloured by the city's palette and their trade's thing in a hand (what a hand holds says what it
  does: a net, a mallet, a basket, a lamp at dusk, a jar from the well). Walking uses the body's own walk slowed to a
  stroll (`PeopleSettings.WalkMetresASecond`, 2.13 m/s, two thirds of the player's 3.2); a stay has its pose by
  `doing`: standing at a stall, sitting at the fire or the inn, bent to work, lying asleep indoors (not drawn), holding
  to a girth post at the giant's hour. Work done at their own door (`PersonDay.thrift` is `DayPlanner.DoorWork`) is
  drawn on the step or in the doorway, the trade's thing in hand.
- **Indoors:** asleep, at home and at work inside a closed building are not drawn; at an open building (the market, the
  great building, a shop with its front open) they are.
- **What they say:** the talk's lines (D50), opened by a wave; and now and then as they pass, `Folk.ReasonOf(person,
  part, day)` as the talker's `reason` (a murmur unless the player passes within 3 m; never the same words to one
  player within ten minutes). Where they live only when talked to.
- **Over the network:** nothing is sent: every machine makes the same days from the seed, the day, the sky and the
  stock (the host's economy, which it already sends).
- **Costs to hold to (measured in the core, seed 1's chalk city, 1,117 people; K32's day):** the town's people and
  street graph about 280 ms once (the jobs matched to the homes by the streets: a way from every workplace, was about
  50 ms); everyone's day about 0.5 s the first time in a day (the cheapest ways to 198 places worked out and kept;
  a day too long is made again thriftier, up to five times), so make them on a worker at the day's turn or a household
  at a time as the player comes near; one person's day 0.025 ms once the ways are known; the whole city's whereabouts
  at a moment about 1 ms, who is near a spot about 0.3 ms.

## The owner's answers (2026-11-26) and what was made of them

1. **How fast people walk:** "A slower stroll", about two thirds of the player's pace: 2.13 m/s. At the player's pace a
   city's people already walked three to five game hours a day (a game hour is 160 m of walking), and at the stroll a
   game hour is 107 m, so homes and work were chosen again and the days kept under about three hours of walking. Seed 1's
   five cities, a fair day (`PeopleCityTests.NobodyWalksMoreThanAboutThreeHoursADay`):

   | City | People | Before: mean, 95th, most, over 3 h (3.2 m/s) | After: mean, 95th, most, over 3 h (2.13 m/s) | Work at their own door |
   |---|---:|---|---|---:|
   | the giant's back | 1,456 | 3.50, 6.04, 9.73, 884 | 1.44, 2.84, 3.00, 0 | 201 of 1,312 (15%) |
   | the cone | 1,007 | 4.90, 8.93, 15.03, 774 | 1.15, 2.77, 3.00, 0 | 250 of 908 (28%) |
   | the chalk city | 1,117 | 4.51, 10.19, 15.03, 703 | 1.26, 2.74, 3.00, 0 | 249 of 1,005 (25%) |
   | the lashed hulks | 917 | 4.58, 12.08, 14.59, 639 | 1.30, 2.85, 3.00, 0 | 173 of 825 (21%) |
   | the cliff | 1,107 | 3.53, 6.96, 10.07, 682 | 1.51, 2.79, 2.98, 0 | 38 of 996 (4%) |

   Home to work by the streets after: 0.85 h at the middle on the giant's back, 1.01 the cone, 0.78 chalk, 0.84 the
   hulks, 0.62 the cliff (a game hour each way at a stroll is 107 m). The after column is the integration of
   2026-11-29, with C35's cross lanes and C36's yards: K32 measured it before them (the giant's 1.54, the cone's 1.04,
   chalk 1.03, the hulks 1.18, the cliff 1.34, and a third of the cone's, the chalk city's and the hulks' workers at
   their own door). A city's plan has only 40 to 60 places of work (the quay is one point), so some still work at home.
2. **Who keeps the night:** each city its own watch, the rest sleep: as built; the hulks' tar-watch is now kept (38 at
   1:00 in seed 1's hulks, where none could reach the tar boiler before).
3. **The giant's hour:** the same hour every day for a world: as built.
4. **Asks from people:** "Every job comes from a person": every ask on the board has a giver (above).
5. **Hunger:** one town store, the poor first: as built.
6. **What a person says of their day:** now and then as they pass (a murmur unless close; how often a setting, 90 s;
   nothing repeated to one player within ten minutes); where they live only when talked to.

## Found on the way

- Seed 1's chalk city's streets wind: a walk by them is 2.3 times the straight line between its ends (the lanes behind
  the houses join the streets only at their ends); the giant's 1.5, the cone's 1.5, the cliff's 1.6, the hulks' 2.0. The
  plan's joins (C32's `JoinEnds`) would shorten them. Mended by C35 with cross lanes: the chalk city's 1.5, the giant's
  1.6, the cone's 1.4, the cliff's 1.5, the hulks' 1.5 (`docs/design/studies/cities-C30/streets.md`); `day-seed1.md` made
  again.
  Since K32, with homes and work chosen near each other and short hops walked straight, a walk is 1.3 to 1.4 times the
  straight line in each of the five (`PeopleCityTests`; 1.28 to 1.43 with C36's yards, the hulks the highest).
- A city's plan gives 40 to 60 places of work and one point for its quay, for 900 to 1,300 working people: at a
  stroll, a third of the cone's, the chalk city's and the hulks' workers can only keep their walking under three hours by
  working at their own door. More places of work in the plans (a long quay with several landings, workshop rows among
  the houses) would bring them out into the streets; that is the plans' to give (`CityPlan`, another job's).
- The hulks' tar-watch was kept by nobody in seed 1's hulks: every elder lived two to eight game hours' stroll from the
  tar boiler, so their days were cut. The watch is now kept by those of the job nearest the post, sleeping there by day
  when home is too far.
- Rain is rarely the weather's sign (`TalkTowns.Sign` says rain only when no storm, fog or rising wind shows): in 60 game
  days of seed 1 none rains through the chalk city's market, so the study shows the same day with rain set over it.
