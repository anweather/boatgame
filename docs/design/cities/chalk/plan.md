# The chalk city: its plan

Describes: `CityPatterns.Chalk` (the `StreetAndPlots` layout) and the rules every plan keeps in `CityLayouts.cs`
(`MajorHalf`, `PlotFront`, `PlotDeep`, `CrossEvery`, the zoning numbers, and C32's filling out: `Infill`,
`SideStreets`, `Ensure`, the works spurs), `CityPlan.cs`, the chalk theme in `CityThemes.cs` (its building types, each
with its kit recipe, and `chalk.leastFront`), the `city 1 3` tool's run for Rik, the `towns 1 chalk` tool, and the
picture in `docs/design/studies/cities-C30/city-seed1-3-chalk.txt`. The nine cities side by side are in
`docs/design/studies/cities-C30/table.md` (the `citytable` tool).

## The layout rule

One street and its plots (`chalk.plan`): "narrow plots square to the main street and the cross street, back lanes
behind, a bank round it with gates". The main street climbs from the quay to the market and on to the wool hall. At the
market the cross street runs both ways along the hill, turned (within 36 degrees either side of square to the main
street) to whichever way gives the longest run over land. Off both, every 90 m (`CrossEvery`), side streets run square
out to the city's edge. Every plot is 9 m wide and 26 m deep (`PlotFront`, `PlotDeep`), its short side on the street; a
back lane runs behind each row of plots. Round the whole, the bank, with gates where the roads go out. Where the city is
short of houses, its plots narrow to 8 m (`chalk.leastFront`) and a second row stands on the back lanes (below).

## The five (C120)

How a player reads, remembers and finds the way round the chalk city: the five ingredients
(`docs/design/research_notes/town-design-five-ingredients.md`; the user, 2026-12-05, `docs/work/RULINGS.md`, "Towns by
the five ingredients"). Filled from what the city holds today, each line pointing to its task or ruling; what is
missing is written as a gap. **A city missing one is not done:** chalk is not done until its gaps below are closed or
ruled away, and every line is read on eye-height stills (C121).

- **Paths, in order:**
  1. *The main street*, from the landing up through the harbour square and the market to the wool hall: a major road,
     10 m since C123 (wider than any other street), at most 1 in 12, flint set in chalk, its gaps filled with workshops
     and its homes traded for workshops so shops and works front it (the street order, `CityPlanRules`, C123); it ends
     on each square's edge and never crosses one (C115). The walk from the quay to the wool hall stays about 600 m (C106,
     "Decisions made").
  2. *The cross street* along the hill at the market, and the major roads' spurs to a works and out through the gates:
     8 m, each joining two places the city needs joined (C97).
  3. *Side streets*, minor, 6 m, at most 1 in 8, every 90 m off the majors and laid to fit the houses (C32, C94); each
     named on a corner sign (C35, C37).
  4. *Lanes*: back lanes behind every row and cross lanes between the streets, 2.4 m, at most 1 in 5, narrow
     corridors between the squares (C112, C114), named in speech, never signed (C37). In the town core, parallel lanes
     about 35 m apart, row, yard, yard, row, laid before the houses (C118; ruled, not built).
  5. *Stairs*: where a way is steeper than its rank allows, and up the 10 m terraces' banks (C100, C107); a square's
     other terrace reaches it by a street with steps where it is steeper than 1 in 4 (brief 491, in place of C119's stair).
  - What sets the ranks apart: width, grade, signs and, since C123, the floor (the main street flint set in chalk,
    the other streets packed chalk, the lanes a chalk track; with `-paved-streets` (#1769, off until seen in a build) all of them flat flags of chalk, told apart by how well they are kept) and what fronts it (shops and works on the main street);
    every home's front within 2 m of its street's edge (C114), and in the core houses wall to wall along the lane (C118).
- **Edges:**
  - *The bank and ditch* round the land side, with a gate where each road leaves (C52), every gate on a major road
    since C128 (a lane's crossing led round outside the bank to the nearest major road's gate), each road leaving by one
    gate since C138 (a road that went out by one gate and back in by another taken inside the bank), carried down to the water and
    ending in a coastal tower (C55) or, at an inner end, a turret (C58). Laid in the plan; its kit pieces (a turf bank
    with a hawthorn hedge, flint gate piers, the tower and turret) are designed and not built (C106, "Decisions made").
  - *The shore*: the quay, the waterfront's works on the water and the streets raised clear of the waves (C41).
  - *The terraces' banks*: Tonos stands on 10 m terraces, their banks cliffs the plan crosses by stairs (C107); a
    square on one stands on a shelf, a retaining wall below it and a cut in the chalk above (brief 491).
  - *Between the quarters* (C126): where two quarters meet, among the houses, a line of the higher quarter's edge
    piece: the Quay's and the Yards' **flint yard wall** (1.6 m), the Market's **chalk step** (0.4 m, the market's
    terrace kept a step up), the Rows' and the Hill's **quickset hedge** (hawthorn, 1.5 m); a chalk step wherever the
    ground steps a metre or more across the line, and nothing where a terrace's bank already stands on it. Where a
    street crosses the line and the line itself is built over, a stub of the edge stands at the street's mouth. Tonos:
    about 700 m of edge, 33 of its 34 street crossings with an edge beside them. Its pieces are named for chalk's kit
    and drawn magenta until chalk's round draws them (C139a).
- **Districts, and what sets each apart:** the theme's quarters, named and never signed, people say them (Rik's names:
  Tavar Market, Poriduth Quay, Salirik Rows, Lomunos Hill, Sudur Yards, Towan Fields; "Zoning and its reasons"
  below). Zoned by the wind: the Hill high, dry and upwind, its flint houses two floors (C114); the Rows low and
  downwind, lean-to cottages of one floor; the Yards downwind on the shore (tannery, tar sheds, the slip); the Market a
  ring of workshops and shops round its square (C114); the Quay the fish landing, warehouses and inn; the Fields
  gardens and orchards inside the bank. The core in terraced rows, detached houses only on the outskirts (C118, not
  built).
- **Nodes:**
  - *The market square*, where the main street and the cross street meet: the greatest square (its radius 30 m), a
    sarsen at its middle, its sarsen well-head 12 m off, the hurdle fold on market days, every plot on its edge a workshop or shop
    (C42, C112, C114, C117).
  - *The sarsen squares*, where three or more streets meet, each named for its stone ("Towa Stone"), its radius at most
    24 m, on one terrace, ringed by workshops (C112, C114); overlapping ones merge into one (C119, not built).
  - *The harbour square* the quay opens straight into (C119, not built; Fapath Stone at Tonos's landing, C115).
  - *The gates' yards* and *the wool hall's yard*, where main roads meet at the bank and the great building (C97).
- **Landmarks:**
  - *The wool hall*, the great building: 18 to 21 m high by its thatch's age (Tonos's 18.8 m, drawn from its recipe
    since C124; its roof shows from 3 of C121's 8 spots) on the best ground in sight of the sea, the white horse over its
    door; from it a visitor looks down the whole street to the harbour (`architecture.md`).
  - *The shipyard's sheer legs*, 15 m, the tallest thing on the shore (`architecture.md`).
  - *The windmills*, post mills 13.4 to 14 m high (the guide's silhouette: "windmills on the skyline"; C129): one on the
    summit, where the wind is, over the gate (Tonos's 14.8 m on ground at 65 m); the second, the far side's landmark, on
    the highest free ground within the town's radius across its middle from the first and 150 m or more from the great building (Tonos's
    on the hill over Halil Rows, 151 m from the wool hall, its top 66.5 m up: in sight from 37 % of the poor quarter's
    street points and 45 % of the market's). `docs/design/studies/chalk-city/`, "A second landmark".
  - *The coastal towers* at the bank's ends (C55; proposed, no recipe yet).
  - *The white horse* cut in the turf, about 100 m long, on the hill facing the sea (C106, "Decisions made"; not
    built).
  - *The sarsen stones* at each square's middle, small landmarks a player meets street by street (C112; drawn magenta
    until chalk's round draws them, C109).
- **Gaps:**
  - *Paths:* the main street is wider, paved and shop-fronted (C123), but fronted on only about a third of its sides:
    the terraces' banks it climbs leave no room for a row. Unproved on stills (C123's, the PC's).
  - *Edges:* between the quarters laid since C126 (the working shore's edge is the Quay's yard wall), unproved on
    stills (C126's, the PC's); their pieces and the bank, gates, towers and turrets are not drawn yet.
  - *Districts:* the quarters are named but nothing says each must differ in house size, density, street shape or
    sound; the Market, Quay and Fields are set apart by what stands there, the Hill and the Rows only by the house's
    floors and kind. Districts need room (I28, later). Unproved on stills (C121).
  - *Nodes:* the stills showed weak squares (C118, C119 in hand); nothing makes a node the best lit spot near it (the
    cresset lamp posts run along the major roads only, C106, not built).
  - *Landmarks:* measured (C122, `docs/design/studies/C122/`): the wool hall shows from 53, 47 and 40 % of Wolo's,
    Sagorith's and Tonos's streets and from every quay and market; 17, 27 and 20 % see no landmark at all, nor do Tonos's gate
    and two of Sagorith's four. Nothing changed: a third mill or a higher hall is the user's to rule. The far side's landmark is the second windmill (C129), but the C121 spots in the poor quarter, in
    its hollow, do not see it; the white horse and the towers are not built.

## Major roads, minor streets and lanes

| Rank | Here | Width | Steepest (the rule) | Tonos, seed 6 (C107) | Rik, seed 1, at 12, 8 and 4 m (before C67) |
|---|---|---|---|---|---|
| major | a cross: the main street from the quay through the market up to the wool hall, and the cross street; a spur to a works | 8 m (12 m before C94) | 1 in 12 | 1,791 m in 8 pieces, steepest 0.08 | 1,505 m in 6 pieces, steepest 0.08 |
| minor | side streets every 90 m off the majors, and the new side streets laid to fit the houses | 6 m (8 m before C94) | 1 in 8 | 3,389 m in 43 pieces, steepest 0.12 | 2,654 m in 21 pieces, steepest 0.12 |
| lane | the back lanes behind the plots, the cross lanes between them and the streets, joins at dead ends | 2.4 m (3 m before C112, 4 m before C94) | 1 in 5 | 10,252 m in 298 pieces, steepest 0.20 | 12,216 m in 198 pieces, steepest 0.20 |
Where the ground is steeper than a rank allows the way climbs as steps. Only the main street from the landing is cut
into the ground; the rest are laid at the heights of their graded line. Every plot fronts a street within 10 m, lies
within 260 m of a major road and 600 m of the market; no dead end is over 120 m. Every street is named (C35): its majors Pomu Riwak Street (62 m), Vir
Street (101 m), Wogo Street (293 m), Peduth Street (471 m), Monol Road (407 m) and Ninokir Street (171 m); 172 streets
and lanes by their own names in all (Math Street, 416 m, the longest minor), 48 short joins by the name of the street
they join.

## Tonos at 8, 6 and 3 m (C107)

Since C67 the chalk city's worked example is seed 6's Tonos (`city 6 chalk`); the Rik numbers in this page are the
chalk Rik before C67, at the old widths. Chalk's long tests are back on (C107, `CityPlanTests.ThemesInPlay` holds
`bone` and `chalk`), and Tonos is in the slip, stairs, road-join and places checks.

**Tonos stands on 10 m terraces** (the user, 2026-12-04: taller terraces). Its island is steep (peak 87 m on a 643 m
island); cut in terraces a twentieth of the peak (4.35 m) a 26 m plot ran across a bank and it housed 190 homes of 239.
Chalk's plan rules now cut its ground in 10 m terraces (`CityPlanRules`' `terrace`), their banks cliffs the plan crosses
by stairs, and Tonos houses **239 homes of 239** (179 flint houses, 60 lean-to cottages), with all its works.

What else changed for it: its cross street leaves the market well off the road to the wool hall, so the two no longer
fork; a lone workshop takes the next house's plot for its row mate; a lane whose end climbs is no longer cut back with a
stair that goes down; and a plot whose street the road joins cut back gets a footpath, or moves. Still broken
(`docs/design/studies/chalk-city/README.md`, "Round 1"): the burial ground fronts no street, one point of ground stands
2 mm over Nerarin Lane, and Malok (seed 10) has no land gate's way out.

## Its people and their houses

Rik has 1,117 people. At a house to five, a quarter of them poor, it wants 223 houses, 56 of them poor; it lays 224
(168 flint houses, 56 lean-to cottages), and with the five open shops and the inn taken on top, 230 dwellings and shops;
240 buildings in all, 7 of them open inside. Its dwellings by standing: 46 high, 122 middle, 56 low. (Before C35 the
inn could be taken from a poor cottage near the quay, and the city laid 55 of its 56.)

**What gave to fit the houses** (the `city` tool's `plan.gave`): the first rows did not hold them, so 26 houses stand on
narrower plots (8 m fronts, from 9 m) on both sides of every street and lane; then, in the first round of filling, 51
houses in a second row on 4,235 m of back lanes and on 522 m of new minor side streets (50 pieces with their joins and
cross lanes). (C32 had 24 on narrower plots and 56 in the second row.)
The long yards behind the houses stay 26 m deep, or 16 m where the new streets left less room (C32's report). Before
C32 the plan laid 131 of the 223.

## Its works, stores and sacred ground

Every works, yard, store and sacred ground of the theme is laid, none absent: the shipyard slip, the tithe barn, the
loom hall, the windmill, the tannery, the tar shed, two warehouses, the burial ground and the fish landing. One works
spur (a major road from the major roads to a works lying off them) joins them.

**The recipes.** Every building type names the kit recipe it is raised from (`CityThemes.cs`, the chalk kit's):

- **Its own, every one** (C36): each of the eighteen types is raised from a recipe of its own name and shape (the
  shipyard slip first, the yard that holds the ship), none borrowed and none merged; the market house stays the
  market's recipe and stands, small, as the burial ground's lych-gate. See [architecture.md](architecture.md).

## Its streets as one network (C35)

Describes: `CityKnits.Rungs`, `Knit`, `CityWords.NameAll`, `CityNetwork`, and the `streets` tool's table in
`docs/design/studies/cities-C30/streets.md`.

Rik's streets are one network; before C35 it was 5 pieces of streets that no street joined to the rest (25 homes on them). The plan joins any piece left apart to the rest by a
lane (along the straight line, or round the plots on the ground's grid), and lays a cross lane wherever the walk by the
streets from one street to the next one beside it would be over 1.6 times the line across, the cross lanes 45 m or more
apart: on open ground before the houses and in each round of filling (42 here), and through the house rows after them,
the house or two in the way laid again along the new lane (29 here); 2 joins of a piece left apart. A walk between two doors 30 m or more apart
is now, at the middle, 1.29 times the straight line (1.39 before), and 86% of such walks are within 1.5 (60% before). Its people's walks on their calmest day (K31's `people 1 <folder> chalk`, by the talk's street graph, which keeps to the major roads where it can) went from 2.2 to 1.5 times the straight line, and to 1.4 since K32 chose homes near work and walks short hops straight.

Every street, lane and bridge has a name from the world's syllables (C30's names) and its kind's word (Street, Lane,
Stair, Terrace, Gallery, Dike, Rib, Girth, Walk or Gangway, Bridge): 172 by their own names, 53 short joins by the
name of the street they join, so a person gives the way by names.

## Zoning and its reasons

The chalk city zones by the wind (`ZoneBy.Wind`; the plan's `wind` is the weather's side). The `city` tool for Rik:
"the tannery and tar sheds downwind along the shore, the rich upwind on the hill".

- **On the water** (within 8 m of the sea): the shipyard slip, which may stand into the shallows to 2 m, and the fish
  landing (which may stand wholly on the beach). A ship is launched straight off the slip and the catch is landed where
  it is sold.
- **Downwind:** the tannery and the tar sheds (smoky), so their stink blows out to sea and off the houses. No house of
  high standing lies downwind of them, and the noisy and smoky are 40 m or more from the high houses.
- **The market** where the major roads meet, 100 m from the quay at Rik (30 to 250 m by the rule, since C32; 500 m
  before); the stores (the warehouses) within 80 m of the way between the quay and the market, so goods go up the
  street a short way.
- **The great building** on the best ground in sight of the sea: Rik's wool hall at 48 m up, the sea on 6 of 16
  bearings.
- **The inn** within 160 m of the quay. **The smith** by water; **the miller** on the summit, where the wind is; **the
  weaver** facing north, for the loom hall's even light.
- **Rich and poor:** a fifth of the houses high, dry and upwind; the poorest quarter low and downwind. Rik's dwellings:
  46 high, 122 middle, 55 low.
- **Sacred ground:** the burial ground, 25 m clear of any house.
- **Gardens and fields:** inside the bank, 10.2 ha at Rik (14.0 ha before C32); the tithe barn and
  the windmill beyond the houses.

Rik's plots by zone: dwelling 93 %, market 2 %, craft 2 %, waterfront 1 %, civic 1 %, store 1 %. Its quarters, named and
never signed: Tavar Market (the market), Poriduth Quay (the harbour), Salirik Rows (the poor), Lomunos Hill (the high),
Sudur Yards (the works), Towan Fields (the fields). The theme's words for its quarters are Market, Quay, Rows, Hill,
Yards and Fields.

## Its towns

Towns are laid after their city (`TownPlans`, the `towns 1 chalk` tool), 220 m across, by the fading rule. On seed 1:
the near town, Tonos (share 0.30), an islet that holds 7 houses and so 35 people, takes Rik's plan, house, roof, colour
and mark; the middle town, Tas (share 0.59), takes Rik's roof, colour and mark and lays its 76 houses on the chalk
layout of its own (its island's best theme is the chalk city's too); the edge town, Tath (share 0.93, at the edge with
the cliff city Fan), takes Rik's plan, colour and mark, the cliff city's roof, and houses of its own (cap houses, from
its island's best theme, the caps). Each is in its own biome's materials, and none has a yard: the ship is ordered at
the chalk city's.

## This city's twist

It is the one plan that is a street before it is anything else: every other city follows a ground (a contour, a dike, a
rib, a girth, a cliff, a cap, a tide, a raft). Here the plots are what is laid, square and even, with a back lane
behind every row, and when the city is full it builds on the back lanes too. The bank and its gates are its own too:
since C52 it and the bone city are the two cities with an edge laid round their land side (`plan.wall`), the chalk
city's a bank and ditch with its name over each major road's gate (below).

## Its bank and ditch (C52)

The bank (`CityWallStyles.Chalk`, proposed in `architecture.md`) runs round the city's built ground on its land side only,
from shore to shore: 4 m clear of every plot, 10 m or more off the water, never along the quay, the yard or a beach,
moved out to a ridge's crest or a cliff within 20 m. A gate where a road leaves. At Rik (seed 1): 2,346 m in one run
from the south-west shore round to the east, 4 gates (its major road's 12.3 m, and three island paths), 0 m within
10 m of the water, no plot crossed. Of twelve chalk cities, ten have one (892 to 2,346 m); Ran and Zer, whose built
ground meets the water all round or nearly, have none. `docs/design/studies/C52/`.

Since C55 (the owner: "run to the water and end in a coastal tower") each end of the bank toward the sea is carried on
down the ground to the high-water line and ends in a **coastal tower** at the water (proposed: a round flint tower,
`architecture.md`); never along the waterfront, the quay or the yard. At Rik: carried 50 m down a 7 m chalk cliff onto
the rock at its foot in the south-west, a tower there; its east end stands on a 28 m sea cliff and has none. Of the ten
chalk cities with a bank, every one has one to six towers (22 in all), each 0.3 to 0.5 m from the water.
`docs/design/studies/C55/`.

Since C58 (the owner: "small turrets") an inner end of a bank in several runs ends at the water in a **turret** (a
plain flint drum, proposed, `architecture.md`): Sagorith's two inner ends. An end stopped by outlying houses is carried
on beside them to the water; of the chalk cities none gains a tower by it (Rik's east end, beyond its outlying houses,
meets a sea cliff about 30 m high). `docs/design/studies/C58/`.

## From above

Seed 1's Rik, from the study (the city 600 m across, the sea to the east and south):

```
from above, north up, a column 6 m and a row 12 m: ~ sea, . beach, ^ cliff, , gardens and fields, _ pans, o caps, * market, Q quay, # major road, = minor street, - lane, : bridge, | the bank;
plots by zone: W waterfront, M market, C craft, S store, G the great building, V civic or sacred, D dwelling of high standing, d dwelling, p poor dwelling
                                                                                                                                 .






-                                                       d |||||||||==||
-ppppp                                            ===|ddd,d--,,,,,==dddddd=dddd
-                                            ,||,==,==d,dd,dd--,,==d,dddd-=dddd,--|,,
-                                        ,,|,,,,==,,,,===dd,ddd-==d,dddd-,d=,,,,,-,,,||,,
-  ppp                              ==,,|,,,,,,==,,,,,,,==ddd,,===-ddddddd==DDDDDD-,,,,,||==
-pp   p                            ,,|====,,,,===--,,,,ddd===dd=dd,----,dddd=,DD,,----DDDDD==,,  D
p-pppp p                         ,,|,,,,,,======,,dd-,,dd,,,===dddddd--,,ddd=,,,,,-,,DDDDDDD=DDDD
  -pppp                       ,,===,,,,,,,,,===,,ddddd-,,dddd====,dd-,,--,,,==,,,,-DD,-D,DDDD==||,,,
   -  pp pp                ==,,|,,-====,,,,===,,,,,d,,,--,,==dd,===-,ddd,DDDDDDDD,,-DDDD-,,,,,==,|DDD,
   - pp ppp             dddd==|,dddd-,dd=====,,,,ddddddd,d==dddddd==dddd,DDDD=DDDD,-,,,,--,,,,,=DD,|,,--
  -  --pp-----           dddd==,,ddddd,dd,,d===,,,,-ddddd==ddd,dd,ddd==,,,DD,==,,,DD-,,DDD-,,,,,==DDDDDDD
 -ppppppp              --,dddd=dddddddd,,,dd,dd===-ddd,dd=ddd,ddddddd,==DD,DD==--,DD-,,,,^--,,,,,=D,,DD,DDD          ####
- pppp pp             ,,--,,ddddddddddd-ddd,ddddddddd,dd==,,dd,--dd,,DDD==D,,==,,----,,,,,,--,,,,,==,,,DD---     #######
                     ,,,|--dd,,,=d,,dd,d-,dd,dddd-,,,dd=d,ddd,dD,--DDD,,-,===,=DDDDDD,,,,,,,--,DDDD==,,-----, ########
                    ,,,|,,--,,,,,==,,dd,-ddddddd-ddd,,=d,ddddd-,DD,--,,,-DDD====,,,,DD-,DD,,,-,,DDDD==--D,|#########
pp                 ===|,,,,--,,,,,==dddd,--dd,--,,,,,==,dddd==DDD,,,,--DDDDD,,===,,,DDD--,,,,DDD,---D=DD,,########          ^^
                  ,,,===,,,,--,,ddddddddd,--,d-,d,,,=D,,,,,--===,DDD,,,-,,,DD,,====DDDD,,--,,,,D-,DD,,==#######,         ^^^
                  CCCC,==,,,,--ddddddddddG,--dd,,dddDDDD,,,DD,-=DDD,DD,,DD-,DDD==,===---,,,----,--,,,######,,|--     ^^^^
                 ###ddddd-,dd,--,VVVV=d,GGGGG,,,,,==--D,,,DD,,dd,,DDDDD------,DD==^^===--------^,^,####,==,,,,|--^^^^          ^^~
                ,p###,,,ddd---,,VVVVVV==,,GGGGGG,==DD,,--DD,,CCCCCC,DD-,,,-,,--^####^^===,--,,,--####^,,^==^------         ^^^~~~~
             pppp,p##,,,C,-dddddVVVVVV,==--,,GGG##DD,,,DD,,--CCCCCCD,,,,,^^^##########--===--^#####--,,,--==,,,|,--    ^^^~~~~~~~~
              pppp|##CCCCC,-,dddd,-,,,,,=dddd,,==#####DD,,DD,,-----DDD^^######ppp==,###--,=#####^,,------,,==,,,|, ^^~~~~~~~~~~~~~
               ,,|,,d##,,,dd--dddd--,,CCCC=dddd=--,,####DDDMM,,-----,^####,ppp,,-==--########==,,,dd---,,,,,==,^|~~~~~~~~~~~~~~~~~
               ddddd,##dddddd-dd,dd,CCCCddd=,==-,--,--MMM####,******^###,,pppppp-==,,-#####,^,===----,--,,,,^==~~~~~~~~~~~~~~~~~~~
               --,,,,###,,d,,-dddd,,CC,d,,dd=dd------MM,MM,#**********#,--p,---,,,=dd,,--,,,,,-d===,dddd-.~~~~~~~~~~~~~~~~~~~~~~~~
               ,-,,,,dd##,,,,,d,,,,,---,dd,===,dddd----,M,MM**********,C,,------WWWWdddd-------ddd==,.~~~~~~~~~~~~~~~~~~~~~~~~~~~~
               ,--ddd,,###,dd,--d,dd-,,ddd==,==,,dddd-MM-MM#**********CCC,,SSS,,WWWWWWW------.^.~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
              ===--,,,-###,dd,,--dd-d,dddd=,,,=ddddd-ddMMMM###******,######,SSSWW,,,WWW~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
            ppp,==ppp,,-###dd,,,---,,dddd=,,,dddddd-dddddd###,,,^--,SSS,pp####WW,.~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
           p    |==,pp,--###------,,,d,==---d---==-,,dddd###,,,^----SSSpp,pp-#QQQ~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
               pppp==p--,,###,,,--ddd,==d,--,,dddd=ddd,####,,,^--,,,pppp,pp-,.~~~~QQ~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
              pppppp==ppp,###,,,,###,==,,dd---ddddd=,d###--^,^--,,,pp,ppppp,.~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
               pp|--,==,,##############################^,,-----,,,pp,ppppWWWW~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
                 -|,,,#####,,-p,,,,===,##dd########,==,,,,^--,,,,,,,,pppp,-~W~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
                  |,######,ppp-pppp=ddd,,dd,,dd-,,,,,==,------,,,,,pp,pp===~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
                   #####,pp-,----===--ddd,,,,dd--,,---==-,^ddd-,,,,=p====~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
                  ##ppppp,===-pp==dddd,dd,d--------,^,,=ddd,^,--====,,^^~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
                  ## |pppp-==pp==pppp,ddd,d,,,,,,--,pppp==^^,,,--,,^,^~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
                  ##ppp,-ppp,===p,,,,p-dd,,,,,,,,===^,,,^==,ddddd-,^^~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
                ####   -pppppp==,pp,,--p,,,,,,====,--,^^,,=ddddddd-~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
              ####      ||ppp====ppp-,,pppp====^,,,,--,^dddddd,^~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
          ######          |==pp,===-,pp,---=pp,,,,^,,--,,,,,==~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
        #####              ==,,,,,==,,,p,,pp,^,^,,===--ddd^^~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
                              ||,-,p=ppp,,^--^====,,,dd,^^~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
                                ppp,===,^^^dd==,,,-,dd^~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
                                   ,||==ddd,dd=======~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
                                      ,==ddd,,,^^~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
                                        ==^^|~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
                                   ^^^^^~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
                  ^^^^^^~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
        ^^^^^~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
^~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
```

The key: `~` sea, `.` beach, `^` cliff, `,` gardens and fields, `*` market, `Q` quay, `#` major road, `=` minor street,
`-` lane, `|` the bank; plots by zone: `W` waterfront, `M` market, `C` craft, `S` store, `G` the great building, `V`
civic or sacred, `D` dwelling of high standing, `d` dwelling, `p` poor dwelling. A column is 6 m and a row 12 m, north up.

## By the water (C41)

No street, market or door lies where a wave reaches: the sea runs up this city's shore to 1.20 m (the surf's highest
run-up; the game has no tide), and nothing is laid under that and 0.3 m. A street the plan lays by the water under that
line is raised to the quay's height (1.5 m over the sea), ramped at its own grade: an embankment banked to the sea, or a
quay walled where a boat floats alongside. In Rik (seed 1), 190 m of its 17.2 km of streets lay under the reach before;
now none, with 208 m of embankment and 10 m of quay, 3 moorings; 48 doors raised to the line or over the ground heaped
by them (`CityShore`; the table and pictures: `docs/design/studies/C41/`).

## As the user answered (C37)

The user's answers of 2026-11-26 (the table of the nine: `docs/design/studies/cities-C37/README.md`). In Rik (seed 1):

- **Name signs** on main and side streets only, a lane named in speech with no sign: 344 corner signs before, 54 after.
- **More workplaces:** the quay and 6 quay landings along the waterfront, and 27 workshops among the houses
  (the city's own workshop, `KitWorkshop`): 45 workplaces before, 71 after; at their own door 249 of 1005 (25%) before,
  5 of 1005 (0%) after; game hours walked a person a day 1.26 (3.00) before, 1.43 (3.00) after (the most in brackets).
- **The middle walk** between two doors 1.287 before, 1.232 after (the cross lanes 35 m apart).
- **The yard:** a new ship is ordered here (one of the seven shipbuilding cities, D34's one price); its yard mends and refits (2 sailcloth, 3 flax and 4 hours a size).

## Squares (C42)

- **Sarsen squares (C112, the user, 2026-12-04):** where three or more of the city's streets meet (its major roads and
  minor streets; `CityPlanRules`' `squareArms` 3, `squareRank` Minor) a square opens, as on European city maps: its
  radius 3 m an arm (`squareArm`), at least as wide as its roads ask and at most 24 m (0.8 of the market's 30), so the
  market stays the greatest. Its streets end on its edge and never cross it, nor the market. A tall rough standing
  sarsen stands at its middle, and at the market's middle (the market's well-head then 12 m off it); magenta until
  chalk's round draws it (C109). The plots round its edge are its workshops first: a house there trades its plot with the
  nearest workshop farther off. Its name is the place's and "Stone" (Towa Stone). Chalk's lanes run narrow between the
  squares, 2.4 m, and a flint house whose plot holds it whole stands three floors (`tallFloors`).
- **Squares that read as squares, lanes as corridors (C114, the user, 2026-12-04):** every plot left on a square's edge
  is a workshop (`edgeTrades`), the homes lost made up by two households to a home (`mostHouseholds` 2, the three-floor
  houses first), so Tonos still houses its 239 households. A flint house stands three floors only on a plot at least
  16 m deep (`tallDepth`) and of middle standing (`tallMiddleOnly`): two on a shallow plot and in the high quarter; the
  poor's lean-to cottage one. Every home's front stands within 2 m of its street's or square's edge (`buildingLine`) and
  its floor within 0.5 m of the street at its door (`doorStep`): its ground set down to the street, or its floor raised
  to it on its plinth. A square is no wider than keeps its ground within 2 m (`squareRise`, down to what its roads ask),
  and is levelled whole at its top, the hill banked at its edge (brief 489, #1769; stepped where it stood farther off before).
- **The main street from the landing ends at the squares' edges (C115):** as every other street; where its switchbacks
  cross another street outside a square, a square opens there (Fapath Stone at Tonos's landing).
- **Squares promised:** 1: the market square where the main street and the cross street meet (the hurdle fold stands in it on market days, furniture.md). The plan lays it as a square (`CityArea` of kind `market`, the market's radius, at the
  market; `CityYard.Squares`), so play paves it as one; before C42 no city's plan laid its market as a square.
