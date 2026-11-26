# The city on the giant's back: its people's day

Describes: `unity/Assets/Boat/Scripts/Talk/CityDays.cs` (its hours) and the `days` block of [voice.json](voice.json) (what
they care about, each job's trades and where each works, the reasons they give), K31. Everything here is **proposed for
the owner**; it follows the customs in [people.md](people.md). Hours are of the 20-minute game day.

## The day

- **Dawn (5:30):** the spout. The day begins when it is seen.
- **Work:** 6 to noon and 1 to 6. The eye-watchers sit in the brow house.
- **The market** from the spout (6) to half an hour before the giant's hour, and again from half an hour after it until
  dusk (6:30): the stalls fold before the hour, and a player who sees them fold has been told.
- **The giant's hour:** one fixed hour each game day, the same every day of a world, set by the seed between 1 and 4 in
  the afternoon. Nobody walks through it: everyone holds still where they are (to a girth post, in a hammock), and anyone
  who would be walking waits until it is over.
- **Dusk (6:30 to 8:30):** a quarter go to the inn, quietly.
- **Bed (8:30):** nobody runs on the spine after dark.

## Their customs

The giant's hour.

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

Seed 1's the giant's back (1,456 people, a fair day; `PeopleCityTests.NobodyWalksMoreThanAboutThreeHoursADay`): game hours a
person walked a day before (at the player's 3.2 m/s, the old homes and jobs) 3.50, the 95th 6.04, the most 9.73; 884 over three hours; after 1.44, the 95th 2.84, the most 3.00; none over three (with C35's cross lanes and C36's yards, the integration of 2026-11-29).
Home to work 0.85 game hours at the middle; 201 of the 1,312 who work (15%) work at their own door, for want of places of work near
their homes (the plan's quay is one point).
