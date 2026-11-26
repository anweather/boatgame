# The cities' streets as one network (C35)

Made by `dotnet run --project core/Islands -c Release -- streets` (the nine cities CityPlanTests studies: seed 1's five
and one each of the themes seed 1 does not draw), before C35 on the integration branch of 2026-11-28 with the same
measure (`CityNetwork`) copied in, and after.

The measure: every street, lane, bridge and the island's own paths that come within 1.5 of the city's radius, a point
every 2 m, two streets joined where they meet (within their half widths and 3 m), every street at the market joined
across it. A **piece not joined** is a part of that network no street joins to the market's part and that holds a city
street or a house's door (the island's paths out to its other sites, which no house fronts, are not the city's). A
**walk between two doors**: 600 pairs of dwelling doors 30 m or more apart, from the door to the nearest point of a
street, by the streets in metres, and to the other door, over the straight line between the doors; the **middle walk**
is the median. **Plan ms**: the city's plan alone laid again on the settled island, the least of two, processor time on
this machine (4 cores, one thread).

## Before and after

| city | pieces not joined | homes on them | the middle walk | walks within 1.5 | unnamed streets a home fronts | houses laid of wanted | poor laid of wanted | plan ms |
|---|---|---|---|---|---|---|---|---|
| Per, the giant's (seed 1) | 3 → 0 | 20 → 0 | 1.19 → 1.22 | 74% → 69% | 23 → 0 | 291 → 291 of 291 | 72 → 73 of 73 | 130 → 260 |
| Niras, the cone (seed 1) | 2 → 0 | 26 → 0 | 1.49 → 1.33 | 50% → 69% | 19 → 0 | 201 → 202 of 201 | 49 → 50 of 50 | 210 → 330 |
| Rik, the chalk city (seed 1) | 5 → 0 | 25 → 0 | 1.39 → 1.29 | 60% → 88% | 90 → 0 | 223 → 224 of 223 | 55 → 56 of 56 | 240 → 480 |
| Magoth, the hulks (seed 1) | 3 → 0 | 40 → 0 | 1.42 → 1.28 | 53% → 95% | 11 → 0 | 183 → 185 of 183 | 46 → 46 of 46 | 120 → 190 |
| Fan, the cliff city (seed 1) | 2 → 0 | 21 → 0 | 1.63 → 1.35 | 42% → 77% | 28 → 0 | 221 → 221 of 221 | 54 → 55 of 55 | 260 → 580 |
| Nineduk, the white grid (seed 9) | 0 → 0 | 0 → 0 | 1.24 → 1.23 | 94% → 96% | 27 → 0 | 166 → 166 of 166 | 41 → 42 of 42 | 120 → 240 |
| Mawas, the bone city (seed 13) | 4 → 0 | 138 → 0 | 1.44 → 1.34 | 54% → 67% | 57 → 0 | 295 → 296 of 295 | 73 → 74 of 74 | 550 → 780 |
| Kes, the stilt city (seed 5) | 0 → 0 | 0 → 0 | 1.19 → 1.18 | 95% → 97% | 22 → 0 | 205 → 205 of 205 | 51 → 51 of 51 | 90 → 250 |
| Vidukin, the caps (seed 4) | 0 → 0 | 0 → 0 | 1.25 → 1.18 | 86% → 96% | 70 → 0 | 166 → 166 of 166 | 41 → 42 of 42 | 150 → 240 |

Before, the pieces lay 9 to 138 m off the rest (Rik's: 60, 21, 9, 10 and 37 m; Per's 47, 15 and 20 m; Mawas's 49, 10,
11 and 17 m, one of them 66 streets of the city's new side streets holding 138 homes).

What was laid for it, after: joins of pieces apart, cross lanes on open ground (before the houses and in each round of
filling) and cross lanes through the house rows (after them):

| city | joins | cross lanes on open ground | through the house rows |
|---|---|---|---|
| Per | 0 | 42 | 23 |
| Niras | 1 | 38 | 20 |
| Rik | 2 | 41 | 28 |
| Magoth | 2 | 37 | 13 |
| Fan | 1 | 12 | 6 |
| Nineduk | 0 | 14 | 0 |
| Mawas | 2 | 52 | 34 |
| Kes | 3 | 48 | 40 |
| Vidukin | 0 | 23 | 12 |

(The cross lanes on open ground are laid before the plan's first knitting, and a cross lane laid where the walk round is
endless joins a piece apart, so few joins are left to lay.)

## The people's walks

K31's own figure (`people 1 <folder> <theme>`): the metres of every walk of a city's people on its calmest day over the
straight lines between their ends. It is the talk's street graph's way (`TalkSettings`: a minor street costs 1.3 and a
lane 1.8 times its length, so people keep to the major roads where they can), not the shortest.

| city | before | after |
|---|---|---|
| Rik, the chalk city | 2.2 (4,157 walks, 87 m apart on average) | 1.5 (4,295 walks, 91 m) |
| Per, the giant's | 1.5 (3,064 walks, 164 m) | 1.6 (3,424 walks, 145 m) |
| Niras, the cone | 1.6 (2,325 walks, 207 m) | 1.4 (2,413 walks, 207 m) |
| Fan, the cliff city | 1.6 (2,336 walks, 156 m) | 1.5 (2,672 walks, 134 m) |
| Magoth, the hulks | 2.1 (1,984 walks, 150 m) | 1.5 (2,175 walks, 140 m) |

Per's figure rose a tenth while its plan's middle walk stayed about the same (1.19 to 1.22): its people's walks are shorter
on average (145 m from 164 m), and in a short walk the way from a door to its street and back weighs more. That is
inferred, not checked.

## After K32 and C36 came in (the integration of 2026-11-29)

The same tool on the branch with K32 (homes near work, short hops walked straight) and C36 (every building type its own
recipe, the yards 16 x 40 so they hold the ship) merged over C35. The yards' bigger plots move a few streets and lanes:

| city | pieces not joined | the middle walk | walks within 1.5 | unnamed streets a home fronts | houses laid of wanted | poor laid of wanted | joins, cross lanes (through the rows) |
|---|---|---|---|---|---|---|---|
| Per, the giant's (seed 1) | 0 | 1.22 | 69% | 0 | 291 of 291 | 73 of 73 | 0, 42 (23) |
| Niras, the cone (seed 1) | 0 | 1.31 | 74% | 0 | 202 of 201 | 50 of 50 | 1, 38 (20) |
| Rik, the chalk city (seed 1) | 0 | 1.29 | 86% | 0 | 224 of 223 | 56 of 56 | 2, 42 (29) |
| Magoth, the hulks (seed 1) | 0 | 1.28 | 95% | 0 | 185 of 183 | 46 of 46 | 2, 37 (13) |
| Fan, the cliff city (seed 1) | 0 | 1.35 | 74% | 0 | 221 of 221 | 55 of 55 | 1, 12 (6) |
| Nineduk, the white grid (seed 9) | 0 | 1.23 | 95% | 0 | 166 of 166 | 42 of 42 | 0, 15 (0) |
| Mawas, the bone city (seed 13) | 0 | 1.40 | 62% | 0 | 296 of 295 | 74 of 74 | 2, 52 (34) |
| Kes, the stilt city (seed 5) | 0 | 1.19 | 96% | 0 | 205 of 205 | 51 of 51 | 3, 48 (40) |
| Vidukin, the caps (seed 4) | 0 | 1.19 | 95% | 0 | 166 of 166 | 42 of 42 | 0, 23 (12) |

The bone city's middle walk rose from 1.34 to 1.40, at the test's bound (`AWalkBetweenTwoDoorsIsAtMostAboutHalfAgainTheStraightLine`:
at most 1.4, and 60% or more within 1.5). The people's walks by the talk's graph, with K32's homes and work: the chalk
city 1.4, the giant's 1.3, the cone 1.3, the cliff city 1.3, the hulks 1.5.

## After C37 (signs on streets only, quay landings and workshops, cross lanes 35 m apart)

The same tool after C37 on the integration of 2026-11-29. The cross lanes are laid 35 m apart or more (`RungApart`, 45
before), so the middle walk falls in every city and the bone city's is under the bound again; the workshops stand on
free frontage, so the houses are as before. The plan's cost on this machine (a Linux cloud box, slower than the PC):

| city | theme | pieces not joined | streets and homes apart | nearest gap m | middle walk's ratio | walks within 1.5 | unnamed streets a home fronts | houses laid of wanted | poor laid of wanted | joins, cross lanes (late) | plan ms |
|---|---|---|---|---|---|---|---|---|---|---|
| Per (seed 1) | giant | 0 | 0 streets, 0 homes | - | 1.20 | 74 % | 0 | 291 of 291 | 73 of 73 | 0, 62 (28) | 430 |
| Niras (seed 1) | cone | 0 | 0 streets, 0 homes | - | 1.31 | 75 % | 0 | 202 of 201 | 50 of 50 | 1, 50 (18) | 420 |
| Rik (seed 1) | chalk | 0 | 0 streets, 0 homes | - | 1.23 | 91 % | 0 | 224 of 223 | 56 of 56 | 2, 51 (38) | 560 |
| Magoth (seed 1) | hulks | 0 | 0 streets, 0 homes | - | 1.27 | 93 % | 0 | 183 of 183 | 46 of 46 | 2, 45 (12) | 200 |
| Fan (seed 1) | cliff | 0 | 0 streets, 0 homes | - | 1.35 | 76 % | 0 | 221 of 221 | 55 of 55 | 1, 15 (8) | 590 |
| Nineduk (seed 9) | grid | 0 | 0 streets, 0 homes | - | 1.22 | 97 % | 0 | 166 of 166 | 42 of 42 | 0, 18 (0) | 300 |
| Mawas (seed 13) | bone | 0 | 0 streets, 0 homes | - | 1.32 | 67 % | 0 | 297 of 295 | 74 of 74 | 2, 64 (36) | 830 |
| Kes (seed 5) | stilt | 0 | 0 streets, 0 homes | - | 1.18 | 96 % | 0 | 205 of 205 | 51 of 51 | 3, 80 (53) | 270 |
| Vidukin (seed 4) | caps | 0 | 0 streets, 0 homes | - | 1.19 | 96 % | 0 | 166 of 166 | 42 of 42 | 0, 31 (13) | 280 |

The bone city's plan costs 830 ms here, the most of the nine (the curator's ruling allowed 780 ms, measured on the PC):
the PC's number is the one to judge it by. The table of signs, workplaces and walks before and after:
`../cities-C37/README.md`.
