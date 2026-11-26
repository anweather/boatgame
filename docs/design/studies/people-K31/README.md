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
the shop; the working grown of a household share a job, and it lives as near as it can to its first worker's work),
their kin (the household), one or two friends from the homes nearest, two or three things they care about from their
city's compendium, a trade of their city's own (the compendium's `days.trades`: the chalk city's framers and
horse-scourers, the white grid's salters and pan-rakers, the bone city's rib-hall keepers, the giant's girth-keepers,
the hulks' pump hands and tar-watch) with a workplace that fits it (a building or place of the plan in a zone the job
fits, the nearest to home), and whether a neighbour owes them coins. Made on demand a household at a time, the same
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

## Asks from people

A need the town cannot meet becomes an ask on the board, given by the person who has it, standing where their day puts
them: short of a good their work uses (the stock under half a week's need: "Bring me ten resin."), hungry (the town's
food under a day's eating), owed (fetch a neighbour's debt). At most three a day.

## What Unity's half must draw

- **The people near the player, walking their day:** each frame (or a few times a second), `Folk.Near(the player's
  place, about 120 m, the day, the hour, the sky, the stock)` for the people to draw, each at `PartAt(hour).At(hour)`,
  facing along their walk (the path's next point) or, at a stay, toward the stay's place; the rest are not drawn. The
  day and the hour come from the world's clock (`GameClock.World`, `TalkSettings.Day` and `HourAt`); the sky from the
  weather at the city (`TalkTowns.SignAt` an hour at a time); the stock from the economy's `Settlement`.
- **By the body the game has:** the players' figure (`Scripts/Look/`, the robot body), scaled for a child and stooped a
  little for the old, coloured by the city's palette and their trade's thing in a hand (what a hand holds says what it
  does: a net, a mallet, a basket, a lamp at dusk, a jar from the well). Walking uses the body's own walk at the path's
  pace (3.2 m/s, the player's); a stay has its pose by `doing`: standing at a stall, sitting at the fire or the inn,
  bent to work, lying asleep indoors (not drawn), holding to a girth post at the giant's hour.
- **Indoors:** asleep, at home and at work inside a closed building are not drawn; at an open building (the market, the
  great building, a shop with its front open) they are.
- **What they say:** the talk's lines (D50) and, when asked what they are doing, `Folk.ReasonOf(person, part, day)`.
- **Over the network:** nothing is sent: every machine makes the same days from the seed, the day, the sky and the
  stock (the host's economy, which it already sends).
- **Costs to hold to (measured in the core, seed 1's chalk city, 1,117 people):** the town's people and street graph
  about 50 ms once; everyone's day about 1.1 s the first time in a day (the cheapest ways to 450 places worked out
  and kept), so make them on a worker at the day's turn or a household at a time as the player comes near; one
  person's day 0.015 ms once the ways are known; the whole city's whereabouts at a moment about 1 ms, who is near a
  spot about 0.6 ms.

## Questions for the owner (my pick first)

1. **How fast people walk.** A game day is 20 minutes, so a walk across the city takes a good part of it: at the
   player's own pace (3.2 m/s) seed 1's chalk citizens walk 4.6 game hours a day (730 m), and seven in ten are on the streets
   at dawn. My pick: keep the player's pace (the streets are full at the day's turns, as a town is); or a slower stroll
   (2.5 m/s, more walking), or faster (they look rushed).
2. **Who keeps the night.** My pick: a few of a city keep its own watch (the salting house, the rib hall, the tar
   boilers) and the rest sleep; or every city a lamplighter and a watch.
3. **The giant's hour.** My pick: one fixed hour each game day, set by the world's seed (between 1 and 4 in the
   afternoon), the stalls folding half an hour before; or a different hour each day from the seed.
4. **Asks from people.** My pick: at most three a day from people's needs beside the board's own; or the board's asks
   all given by people with a need (the board's archetypes as needs).
5. **Hunger.** My pick: only when the town's stock of food runs under a day's eating (the poor first); or each
   household keeping its own larder.
6. **What a person says of their day.** My pick: only when asked (a look and an open hand toward them), never called
   out; or a line now and then as they pass.

## Found on the way

- Seed 1's chalk city's streets wind: a walk by them is 2.3 times the straight line between its ends (the lanes behind
  the houses join the streets only at their ends); the giant's 1.5, the cone's 1.5, the cliff's 1.6, the hulks' 2.0. The
  plan's joins (C32's `JoinEnds`) would shorten them. Mended by C35 with cross lanes: the chalk city's 1.5, the giant's
  1.6, the cone's 1.4, the cliff's 1.5, the hulks' 1.5 (`docs/design/studies/cities-C30/streets.md`); `day-seed1.md` made
  again.
- Rain is rarely the weather's sign (`TalkTowns.Sign` says rain only when no storm, fog or rising wind shows): in 60 game
  days of seed 1 none rains through the chalk city's market, so the study shows the same day with rain set over it.
