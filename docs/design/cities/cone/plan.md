# The terraced cone: its plan

Describes: `CityLayout.ContourTerraces` (`Terraces` in `unity/Assets/Boat/Scripts/IslandMaker/CityLayouts.cs`), the road
ranks and zoning rules there and in `CityPlan.cs`, `cone.majors`, `cone.zoning`, `cone.terrace` and `ZoneBy.Height` in
`CityThemes.cs` (with each building type's kit recipe, and C32's filling out: `Ensure`, the works spurs), seed 1's Niras
from the `city 1 2` tool, its towns from the `towns 1 cone` tool, and the text picture in
`docs/design/studies/cities-C30/city-seed1-2-cone.txt`. The nine cities side by side are in
`docs/design/studies/cities-C30/table.md` (the `citytable` tool).

## The layout rule

Every terrace is a contour street: a level street running round the mountain at one height, with one row of houses on its
uphill side, their backs against the next face up (`oneSide` in `CityLayouts`). The terraces step up at the theme's 4.5 m
(`cone.terrace`, or the city's earthwork's own terrace where it has one), up to 24 of them (`MostContours`), spaced by the
slope so the rows are about 22 m apart on the ground (`ContourRows`). One stair street climbs straight up the fall line from
the quay to the top; the market's terrace rings it at the bottom.

## The five (C120)

How a player reads, remembers and finds the way round this city (the five ingredients,
`docs/design/research_notes/town-design-five-ingredients.md`; the compendium's README, "A city's five"). Not named yet:
**this city is not done until each line is filled**, pointing to its task or ruling, its gaps written as gaps.

- **Paths, in order:** not yet.
- **Edges:** not yet.
- **Districts, and what sets each apart:** not yet.
- **Nodes:** not yet.
- **Landmarks:** *the fire temple*, its pillars 15 m over the best ground (C122); the *plume watchtowers*: the fire-keepers' at the
  rim and up to four more where many streets see no landmark (`CityLandmarks`). Seen from Niras's, Kekil's and Kar's
  streets: 86, 88 and 80% see one (70, 46 and 38% before). Gap: Kar's outer rim, behind its own hill.

## Major roads, minor streets and lanes

- **Major roads** (12 m wide, at most 1 in 12, as steps where steeper): the Stair, straight up the fall line from the
  market to the top (`Major(w, plan.market, stairTop, "Stair")`), and the way from the market to the fire temple; the
  main street from the quay to the market; the road out. The theme's major shape is "a stair" (`cone.majors`). Niras:
  2,683 m of major road in 20 pieces, with its three works spurs, steepest 0.08; named Samek Stair (406 m), Woli Road
  (372 m), Viva Street (93 m).
- **Minor streets** (8 m, at most 1 in 8): the contour terraces themselves, level round the mountain. Niras: 3,128 m in
  8 pieces, steepest 0.12.
- **Lanes** (4 m, at most 1 in 5): the short climbs between terraces and the joins at dead ends (within 90 m). Niras:
  3,556 m in 67 pieces, steepest 0.20, with the cross lanes (C35).

Only the main street from the landing is cut into the island's ground; the others are laid at the heights of their graded
line. A terrace may end at a cliff by design (a dead end over 120 m only there).

## Its streets as one network (C35)

Describes: `CityKnits.Rungs`, `Knit`, `CityWords.NameAll`, `CityNetwork`, and the `streets` tool's table in
`docs/design/studies/cities-C30/streets.md`.

Niras's streets are one network; before C35 it was 2 pieces of streets that no street joined to the rest (26 homes on them). The plan joins any piece left apart to the rest by a
lane (along the straight line, or round the plots on the ground's grid), and lays a cross lane wherever the walk by the
streets from one street to the next one beside it would be over 1.6 times the line across, the cross lanes 45 m or more
apart: on open ground before the houses and in each round of filling (38 here), and through the house rows after them,
the house or two in the way laid again along the new lane (20 here); 1 join of a piece left apart. A walk between two doors 30 m or more apart
is now, at the middle, 1.31 times the straight line (1.49 before), and 74% of such walks are within 1.5 (50% before). Its people's walks on their calmest day (K31's `people 1 <folder> cone`, by the talk's street graph, which keeps to the major roads where it can) went from 1.6 to 1.4 times the straight line, and to 1.3 since K32 chose homes near work and walks short hops straight.

Every street, lane and bridge has a name from the world's syllables (C30's names) and its kind's word (Street, Lane,
Stair, Terrace, Gallery, Dike, Rib, Girth, Walk or Gangway, Bridge): 81 by their own names, 14 short joins by the
name of the street they join, so a person gives the way by names.

## Zoning and its reasons

The cone is zoned by height, not by the wind (`ZoneBy.Height`, shared only with the giant): "by height above the vents:
the forges and the smoke low by the black sand, the rich high on the cone" (`cone.zoning`). Smoke and fumes rise and lie
in the hollows, and the mountain's own heat is low, so no house of high standing lies below a smoky works.

- Water uses on the water: the black-sand slip and the fish landing within 8 m of the sea.
- Smoke: the forge and the obsidian works low by the shore (smoky, noisy); the noisy and the smoky 40 m or more from the
  high houses.
- The market where the major roads meet, 30 to 250 m from the quay (since C32; 500 m before; Niras: 100 m); the stores
  within 80 m of the way between the quay and the market (two pumice stores).
- The great building on the best ground in sight of the sea (Niras's fire temple 34 m up, sea on 14 of 16 bearings).
- Rich and poor: the poorest quarter low (Nira Steps), a fifth of the houses high and dry (Vilon Heights). Niras's
  dwellings: 41 high, 111 middle, 49 low.
- Sacred ground: the ash field, 25 m clear of any house, toward the far side from the quay.
- The inn within 160 m of the quay.
- Gardens: Toth Gardens (9.1 ha of free land inside the city in Niras).

Niras's quarters: Wok Terrace (the market), Hali Quay (the harbour), Nira Steps (the poor), Vilon Heights (the high),
Hane Forges (the works), Toth Gardens (the fields). Niras's plots by zone: dwelling 93 %, market 2 %, craft 2 %,
waterfront 1 %, civic 1 %, store 1 %.

## Its people and their houses

Niras has 1,007 people. At a house to five, a quarter of them poor, it wants 201 houses, 50 of them poor, and lays 201:
152 terrace houses and 49 fern huts. With the four open shops and the inn taken on top (a bakery, a fishmonger, a
knapper and a sulphur seller), 206 dwellings and shops; 216 buildings in all, 6 of them open inside.

**What gave to fit the houses:** one house on a narrower plot (6.5 m, from 8 m) since C35's cross lanes; before them,
nothing: the first rows of the terraces held them (`plan.gave`). The cone's houses are
backed against the terrace face, so where a city is short C32's `Infill` does not build its terraces on both sides (the
cone's and the cliff's alone are spared that); here it was not needed.

## Its works, stores and sacred ground

Every works, yard, store and sacred ground of the theme is laid, none absent: the black-sand slip (its yard, laid since
C32), the forge, the bath house, the plume watchtower, the obsidian works, two pumice stores, the ash field and the
fish landing. Three works spurs (major roads from the major roads to works lying off them) join them.

**The recipes.** Every building type names the kit recipe it is raised from (`CityThemes.cs`, the cone kit's):

Every one of its sixteen types is raised from a recipe of its own name (C36), none borrowed and none merged: the yard
(the black-sand slip) first, then the fern hut, the obsidian works, the shops, the pumice store, the ash field (behind
a stair-street gate) and the fish landing. What each is: [architecture.md](architecture.md).

## Its towns

Towns are laid after their city (`TownPlans`, the `towns 1 cone` tool), 220 m across, by the fading rule. On seed 1:
the near town, Wok (share 0.09, on glass dunes), takes Niras's plan, house, roof, colour and mark, and lays 61 houses
for 304 people; the middle town, Mok (share 0.72, in the mangroves), takes the roof, colour and mark, and its plan and
its stilt houses from its own island's best theme, the stilt city; the edge town, Loval (share 0.92, at the edge with
the hulks' Magoth), takes the cone's plan, colour and mark, the hulks' roof, and cap houses of its own. Each is in its
own biome's materials, and none has a yard: the ship is ordered at the terraced cone's.

## This city's twist

Its streets are level and its one great road is a stair. Everywhere else in the world a main street climbs gently; here
the main way up is straight and steep, every other street is flat, and a visitor's height on the mountain is their
standing in the city: the higher the door, the richer the house, and the fire is on the top.

## From above

North up, a column 6 m and a row 12 m. Key: `~` sea, `.` beach, `^` cliff, `,` gardens and fields, `_` pans, `o` caps,
`*` market, `Q` quay, `#` major road, `=` minor street, `-` lane, `:` bridge, `|` the bank; plots by zone: `W` waterfront,
`M` market, `C` craft, `S` store, `G` the great building, `V` civic or sacred, `D` dwelling of high standing, `d`
dwelling, `p` poor dwelling.

```
~~.....--                                                                DD##DDD              -DD
~~    ------ pppp                                                        DD#DDDD              DD-
~^  --    pppppppp pp                                                    DD#DDDD             DDDD DD
^ --       pppppp-pppp                                                   D##DDD                  D  - dd
--            pp ppp-dddd                                               DD#DDDD                    ddd
                 p dddddd                                             DDDD#DDDD                      -
                   ddddd- dddd                                         D ##DDD                      -
                     dddd-ddd                             ==          =D##DDD                      --
                       d     -d- dd                ,,,,DDDDDDDD,,,,,,DDDD##,==,                   --
                             dddd--          ==dddddd,,,,D==DD,,,,,DD,,,##===,,====,,            --ddd
                               d         ,,ddd=d===dd,dd,,GGGGG=d======###,DD,===,,dd,,,,       -dddd                            .
                                      ==dddd,d,,,dd,==,,,,GGGGGdd,,,,,,##DDDDD=,^======dd,,==  -- ddd                          ...
                                   ,,,d=dddddd,,,,d==,,,,,GGGGGG,,dd,d,##=====,,==,,,,======,,-=ddd-d   dd                     ...
                               ==,,,dd,,,,d===,,,,=dd,,,,,,,###,=====d##D,,DD^,==,,=====,,,,,-===- dd  ddddd                   ...
                            dddddddd,,,dddd,==,ddddddddddddd###==,dd,=###,,D,=======,,,,=======,,,==  dd --ddd                 ...
                            ,,,,===dd==dddd===,,,d====dd=d==###,,,d,,###d,,===^==,========,,,,,,===,,=     d- dddd             ...
                          ==,,,dddddd,==,,,==,,,dddddddd=,,,###====,,###,=d=,,==^==--,,,,========,,,==,   dddd-d      ppp       ..
                        d,,=d==dd,ddd,==,,===,,,,,,dd,d,,,,==##,,,==,###==,^======-=======,,,,,,,,===,,===  d dd-- pp ppp###
                        d,,dd,dd==,,,d=d,,,===,dddd,dd,,,===,###=,,=###,,,===,,==-==,,,,,==========,,,===,    d pp -pp#####
                      =d===,ddd,==,ddd==,C,,,d==dd,d,dd===,,=###==,,##dddd==,,==,==,,=====,,,,,,,,,,,===,,###   #p####-----
                     ,,d,,=d,,,==,,,,==,CCCCd,dd,d=====,^,===###===,###===,^,==,===,==,d,====,,dd,====,,,######### pp      --   ^~
                    ,,,ddd==,,,==,ddd==CCCCdd,,ddd,,,,=====,,###===###,,,,,===,===,==,,dd,,,=======dd,,,#####ppp           -ddd^~~
                  ##,ddddd=,,,=dddd,,,,d==dd=,=========,^,====##,==##MMMdd===-==^===^######################CCCCp           --^~~~~
                  p#dddd,==,,,==,,,,,,,d,,,,===,,,,,,=====,,,=###,=###====,=======^#####################,,,,CCCC           -~~~~~~
                pp,##ddd,=dddd,===ddd===,,,,,,========,^,,,,,,###=###==--===,===^######p...,,,,,,,,,,,,,...,,,,,         ^-~~~~~~~
                 ,,##,dddd=,dd,,,,dddd,,======,,,,,,,,========###=###-====,,===#####pp.pp......................,,       ^~~~~~~~~~
                ppp##,,,,dd========,dddd,,,,,dd,,,,====,,,MMM=###,###==,,,===#####,...p.........................,,     ^~~~~~~~~~~
..              ,ppp#dddd,,,,dddd,d===dd===========,,,,,,,,ppp=####pppp====######..................................   ~~~~~~~~~~~~
.....           ,,,p######,ppppdddd,,,,,,ddddMM,,,########ppppp#####====,######,,....................................~~~~~~~~~~~~~
.....          ,,pp,,ppppp##ppppppppp,ppdd,,,,######,,,,,VV##p,####CCppp###pp,,,,..................................~~~~~~~~~~~~~~~
......         ,,,,,pp,ppp,p##ppp#ppppppdd#######,,,,,VVVVV,##******####pCCCpp,,,................................~~~~~~~~~~~~~~~~~
......         ,,,,,,,,,,ppppppppp###pp####,,,,,,,,,,,VVVVV,**********#,pp,C,,,,..............................~~~~~~~~~~~~~~~~~~~~
.....          ,,,,,,,,,,,,pp,ppppp,p,pp,,,,,,,,,,,,,,VV,,,,**********#SSS,,,,,...........~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
....           ,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,**********##SSSS,,,........~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
..             ,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,******#####S##.........~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
.              ,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,############.WW......~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
.               ,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,..,,,,,.,,,pppp###########W......~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~               ,,,,,,,,,,,,,,,,,,,,,,,....................,,,#############WW..~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~.             ,,,....,,,,..................................##SSSSS.####...WW~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~.      ..............................................WWWSS........QQ~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~........................~~~~~~~~~~~~~~~........WWW........~~~QQ~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~~~~~.......~~~~~~~~~~~~~~~~~~~~~~~~~~~......WWW.....~~~~~~Q~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~...~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
```

## By the water (C41)

No street, market or door lies where a wave reaches: the sea runs up this city's shore to 1.20 m (the surf's highest
run-up; the game has no tide), and nothing is laid under that and 0.3 m. A street the plan lays by the water under that
line is raised to the quay's height (1.5 m over the sea), ramped at its own grade: an embankment banked to the sea, or a
quay walled where a boat floats alongside. In Niras (seed 1), 569 m of its 9.6 km of streets lay under the reach before;
now none, with 497 m of embankment and 6 m of quay, 1 moorings; 69 doors raised to the line or over the ground heaped by
them (`CityShore`; the table and pictures: `docs/design/studies/C41/`).

## As the user answered (C37)

The user's answers of 2026-11-26 (the table of the nine: `docs/design/studies/cities-C37/README.md`). In Niras (seed 1):

- **Name signs** on main and side streets only, a lane named in speech with no sign: 162 corner signs before, 52 after.
- **More workplaces:** the quay and 0 quay landings along the waterfront, and 23 workshops among the houses
  (the city's own workshop, `KitWorkshop`): 33 workplaces before, 50 after; at their own door 250 of 908 (28%) before,
  6 of 908 (1%) after; game hours walked a person a day 1.15 (3.00) before, 1.38 (3.00) after (the most in brackets).
- **The middle walk** between two doors 1.313 before, 1.308 after (the cross lanes 35 m apart).
- **The yard:** a new ship is ordered here (one of the seven shipbuilding cities, D34's one price); its yard mends and refits (2 sailcloth, 3 flax and 4 hours a size).

## Squares (C42)

- **Squares promised:** 1: the market's terrace at the foot of the stair, the widest one (README.md: Wok Terrace). The plan lays it as a square (`CityArea` of kind `market`, the market's radius, at the
  market; `CityYard.Squares`), so play paves it as one; before C42 no city's plan laid its market as a square.
