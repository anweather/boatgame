# The yard plan (C148): what each household leaves outside

Part 3 of `../../furniture-brief.md`. Plain C# in `unity/Assets/Boat/Scripts/IslandMaker/City/Things/` (`YardPlan`,
`YardSites`, `YardHousehold`, `YardSizes`, and the draft catalog `ThingKindDraft.cs` that the kit's `ThingKind`
replaces when the parts are merged). Tests: `core/Tests.Islandmaker/YardPlanTests.cs`. Pictures:
`dotnet run --project core/Islands -c Release -- things-yard <folder> [site ...]` (sites: quarter, coastal, field,
fjord, forest, mountain, tundra).

## What it does

For every lived-in house of the valley's fishing quarter and of the six village plans:

- **The household.** Its trade comes from the plan: the building's use and its name (a smithy is a smith's; "the
  sawyer's cottage" a woodman's; "mill row" the mill's hands), else the village's work (cove and fjord: fishers; forest:
  woodmen; mountain: quarrymen, the houses farmers; field: cottagers; tundra: the houses' reindeer herders farmers, the huts' sealers fishers). How many live there (grown, old, children) is fixed
  by the house's number through `Seeded`: about one home in seven of the poor trades is one person alone, never a
  farmhouse, a mill, a smithy or the gentry's. No roll at load.
- **Seats.** One alone: one stool by the door, pushed back. Otherwise a table by the door on the sunny side (else by
  the sunny gable, else behind), a bench pushed back from it, a stool at its end for four or more (tipped where there are
  children), a chair at the gentry's; and a bench against the sunniest wall.
- **The woodpile** against the lee wall (else the back, then a gable), the chopping block before it with the axe in it.
- **The trade's things by the door, as last used.** Fisher: the net heap dropped, floats strayed from it, crab pots
  against a gable, a fish basket (some tipped), an oar leant on a gable. Farmer: spade and hoe leant by the door (some
  dropped), pitchfork, scythe or rake on a gable, the barrow (some tipped), a hen coop at the back. Smith: the anvil block
  with its quench bucket beside, a shovel, a barrel. Miller, baker: sacks (one tipped), a shovel, a barrow. Woodman:
  ladder on a gable, barrow, basket, spade. Quarryman: shovel, spade, the barrow tipped. Cottager: spade, hoe, basket.
  Gentry: a trough.
- **The house's work.** A bucket by the door, a broom leant by it, a water butt under a back corner; where three or more
  live, a washline between two posts out from the sunny or lee gable with the wash tub under it.
- **Toys where children live,** one or two more than half the children, strayed toward the nearest lane (stopped short of
  it) and into the plot's corners: a toy boat at a fisher's, a ball, a hoop or doll, a top, skittles for three or more, a
  kite for two or more. None where there are no children.
- **Into the ground.** Each thing carries its `sink` (legs 3 cm into earth, a barrel or block 4 cm in its worn ring, a
  washline's posts 0.5 m), its `trodden` radius (1.2 m round a bench or table, 1 m round the chopping block) and its
  `grade`; on ground steeper than 1 in 8 it is `chocked`, over 1 in 3 it is not laid, and a small thing (a toy, a float)
  is never laid on a slope it would roll down.
- **Clear of everything.** Every place is slid a ring at a time (0.35 m, nine rings, flat ground first) until it keeps
  off every way (its half width and 0.3 m), the 1.6 m before every door (0.6 m either side), every building, every bound,
  every boat, rack and thing the plan already laid, and the other things; it must lie nearer its own house than any
  other, within 9 m. A thing the plan already laid by the door (the quarter's woodpiles, benches, tables, barrels) counts
  as the household's, so it is not doubled.

## Rounds

1. **First lay.** Every place filled, but a fifth of the things were chocked where flat ground lay a metre away; tables
   and woodpiles were lost where a front strip was narrow (no second place to try); farmhouses and the manor came out as
   one person alone.
2. **Flat first, fallbacks, who lives alone.** A thing tries every ring on flat ground before it accepts a chock; the
   table tries the sunny gable and the back; the woodpile every wall; only the poor trades live alone. Still crab pots,
   tools and benches found no room on a crowded gable.
3. **Wall by wall.** Anything that stands or leans against a wall tries its wall, then each other wall. The tests then
   showed the woodpiles refused by their own house: a thing on a wall was turned a quarter round, its 2 m length
   sticking into the wall. Turned to face out from its wall, the woodpiles went to the lee wall (the quarter 30 of 31);
   toys that found no room by the lane try the other corners.
4. **Used, not arranged.** The table, its bench and the wall bench all stood parallel to the wall like a set; the table
   now turns up to 12 degrees either way and its bench is pushed back and aside, and the washline starts by the house.

## The sheets

Seen from above, north up: homes by trade (blue fisher, olive farmer, dark grey smith, cream miller or baker, brown
woodman, grey-blue quarryman, pale violet gentry, rose cottager), other buildings grey, the ways tan, bounds dark brown,
the plan's own earlier things dark grey discs, each door's clear way white. Things: seats and tables orange, stores and
the woodpile brown, tools blue, a fisher's gear cyan, toys magenta, hen coops and troughs yellow, washlines white
lines; a chocked thing ringed red.

- `quarter-whole.png` (3 px a metre), `quarter-close-a.png` and `quarter-close-b.png` (12 px a metre): the fishing
  quarter's cottages furnished outside.
- `coastal.png`, `field.png`, `fjord.png`, `forest.png`, `mountain.png`, `tundra.png` (6 px a metre) and each `-close.png` (12 px a
  metre, round its busiest homes).

## The count (all six places, 137 homes, 1,821 things)

Bench 172, net float 165, crab pot 136, bucket 131, table 95, fish basket 81, net heap 77, woodpile 75, ball 75, broom
73, washline 70, chopping block 69, axe 69, wash tub 65, stool 64, oar 64, water butt 62, toy boat 54, doll 35, spade 31,
basket 26, barrow 20, hoe 18, sack 18, hoop 17, spinning top 13, shovel 11, skittles 8, ladder 8, hen coop 5, rake 4,
chair 2, trough 2, scythe 2, pitchfork 2, anvil 1, barrel 1. Not used outdoors: the indoor furniture (box bed, cradle,
chest, shelf, dresser, hearth, pot, kettle, loom, spinning wheel), crock, peat stack, swing (the quarter's green has its
own), kite (offered, none laid by the households' numbers).
