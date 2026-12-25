# The city of lashed hulks: its people's day

Describes: `unity/Assets/Boat/Scripts/Talk/CityDays.cs` (its hours) and the `days` block of [voice.json](voice.json) (what
they care about, each job's trades and where each works, the reasons they give), K31. Everything here is **proposed for
the owner**; it follows the customs in [people.md](people.md). Hours are of the 20-minute game day.

## The day

- **First light (5):** up. The market on the flagship's deck opens at 5:30 and packs into the hatches by dusk (5:30).
- **Work:** 6 to noon and 1 to 5:30, the heavy work when the sea is low.
- **The night:** six old hands in ten keep the tar-watch by the boilers from 7 in the evening to 6 in the morning, an axe
  by the lashings, and sleep from 7 to 2.
- **Dusk (5:30 to 7:30):** a third go to the inn; the rest sit at a brazier on the deck.
- **Bed (8):** when the lanterns are lit on the masts.

## Their customs

The tar-watch.

## When the weather turns

- **Rain** empties the market: the shoppers and the old who sit there go home, the children are called in from the
  street and the well, and the fire in the street is let go. The stallholders stay under their boards.
- **A storm's first sign** (the wind rising, or the storm in sight) sends the fishers who work the waterfront home at
  once, in the hour the sign shows: a player who sees the harbour's people walking up from the water with their nets
  has been told. In the storm itself nobody goes to market, plays out or calls on a neighbour.
- **Their city's creature's sign** keeps the children in all day and the grown from the fire at dusk.

## What they need, and what they ask

- **Hungry**, when the town's food in its stock runs under a day's eating: the poor households first, everyone under
  half of it. The shopper still goes to market and comes back with little; nobody goes out at dusk.
- **Short**, when a good their work uses (the fishers' and cooks' salt, the weavers' flax, the shipwrights' resin and
  timber) is under half a week's need in the town's stock: they go to the market at its opening to look for it, then to
  work. The first of them a day gives the board an ask for it ("Bring me ten resin").
- **Owed**, when a neighbour owes them coins (fixed by the world's seed, about one person in fifty and one keeper in three,
  until the crew fetches it): they call at the debtor's door at dusk, when it is near enough, and the board asks for
  the debt.
- At most three asks a day come from the people; each is given by the person who has the need, standing where their
  day puts them.

## How the day is kept

Every person's day is fixed by the world's seed, the day and that day's sky; nothing is rolled. They walk at the
player's own pace by the town's streets, the major roads first, so a walk across the city takes a fair share of a
20-minute day, and a workplace is the nearest to home that fits the trade. Households live near the first worker's work.
A stay too short to reach, or one from which they could not be home by bedtime, is not gone to. The numbers are
`unity/Assets/Boat/Scripts/Talk/CityDays.cs`; the words they say are this folder's `voice.json`, its `days` block.

## How far they walk (K32)

The owner's answer of 2026-11-26: "a slower stroll". People here walk at two thirds of the player's pace, 2.13 m/s, 107 m
a game hour, and their homes and work are chosen so that nobody walks more than about three game hours a day: the jobs
(the town's shares kept) go to the households living nearest their work, and a day that would walk more drops, a step
at a time, the walk home at noon, the outings past the fire in their street, the errands, and last works at their own
door (`unity/Assets/Boat/Scripts/Talk/DayPlanner.cs`). A person says why they are about now and then as they pass (a
murmur unless close); where they live, only when talked to.

Seed 1's the lashed hulks (917 people, a fair day; `PeopleCityTests.NobodyWalksMoreThanAboutThreeHoursADay`): game hours a
person walked a day before (at the player's 3.2 m/s, the old homes and jobs) 4.58, the 95th 12.08, the most 14.59; 639 over three hours; after 1.30, the 95th 2.85, the most 3.00; none over three (with C35's cross lanes and C36's yards, the integration of 2026-11-29).
Home to work 0.84 game hours at the middle; 173 of 825 (21%) work at their own door, for want of places of work near
their homes (the plan's quay is one point).

The tar-watch is kept by the elders who live nearest the tar boiler (seed 1's hulks: 38 at 1:00); one too far to walk
home and back sleeps by the boiler by day.
