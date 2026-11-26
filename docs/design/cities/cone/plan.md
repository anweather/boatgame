# The terraced cone: its plan

Describes: `CityLayout.ContourTerraces` (`Terraces` in `unity/Assets/Boat/Scripts/IslandMaker/CityLayouts.cs`), the road
ranks and zoning rules there and in `CityPlan.cs`, `cone.majors`, `cone.zoning`, `cone.terrace` and `ZoneBy.Height` in
`CityThemes.cs`, seed 1's Niras from the `city 1 2` tool, and the text picture in
`docs/design/studies/cities-C30/city-seed1-2-cone.txt`.

## The layout rule

Every terrace is a contour street: a level street running round the mountain at one height, with one row of houses on its
uphill side, their backs against the next face up (`oneSide` in `CityLayouts`). The terraces step up at the theme's 4.5 m
(`cone.terrace`, or the city's earthwork's own terrace where it has one), up to 24 of them (`MostContours`), spaced by the
slope so the rows are about 22 m apart on the ground (`ContourRows`). One stair street climbs straight up the fall line from
the quay to the top; the market's terrace rings it at the bottom.

## Major roads, minor streets and lanes

- **Major roads** (12 m wide, at most 1 in 12, as steps where steeper): the Stair, straight up the fall line from the
  market to the top (`Major(w, plan.market, stairTop, "Stair")`), and the way from the market to the fire temple; the
  main street from the quay to the market; the road out. The theme's major shape is "a stair" (`cone.majors`). Niras:
  2,440 m of major road in 17 pieces, steepest 0.08; named Samek Stair (406 m), Woli Road (372 m), Viva Street (93 m).
- **Minor streets** (8 m, at most 1 in 8): the contour terraces themselves, level round the mountain. Niras: 3,128 m in
  8 pieces, steepest 0.12.
- **Lanes** (4 m, at most 1 in 5): the short climbs between terraces and the joins at dead ends (within 90 m). Niras:
  1,890 m in 8 pieces, steepest 0.20.

Only the main street from the landing is cut into the island's ground; the others are laid at the heights of their graded
line. A terrace may end at a cliff by design (a dead end over 120 m only there).

## Zoning and its reasons

The cone is zoned by height, not by the wind (`ZoneBy.Height`, shared only with the giant): "by height above the vents:
the forges and the smoke low by the black sand, the rich high on the cone" (`cone.zoning`). Smoke and fumes rise and lie
in the hollows, and the mountain's own heat is low, so no house of high standing lies below a smoky works.

- Water uses on the water: the black-sand slip and the fish landing within 8 m of the sea.
- Smoke: the forge and the obsidian works low by the shore (smoky, noisy); the noisy and the smoky 40 m or more from the
  high houses.
- The market where the major roads meet, 30 to 500 m from the quay (Niras: 100 m); the stores between the quay and the
  market (a pumice store).
- The great building on the best ground in sight of the sea (Niras's fire temple 34 m up, sea on 14 of 16 bearings).
- Rich and poor: the poorest quarter low (Nira Steps), a fifth of the houses high and dry (Vilon Heights). Niras's
  dwellings: 40 high, 107 middle, 49 low.
- Sacred ground: the ash field, 25 m clear of any house, toward the far side from the quay.
- The inn within 160 m of the quay.
- Gardens: Toth Gardens (9.1 ha of free land inside the city in Niras).

Niras's quarters: Wok Terrace (the market), Hali Quay (the harbour), Nira Steps (the poor), Vilon Heights (the high),
Hane Forges (the works), Toth Gardens (the fields). Niras's plots by zone: dwelling 96 %, market 2 %, civic 1 %; its
buildings: 147 terrace houses, 49 fern huts, the fire temple, one each of bakery, fishmonger, inn, knapper, sulphur
seller, pumice store and the ash field (204 in all, 6 open inside; 1,007 people).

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
~~.....--                                                                DD##DDD              -
~~    ------ pppp                                                        DD#DDDD               --
~^  --    pppppppp pp                                                    DD#DDDD               DD DD
^ --       pppppp-pddd                                                   D##DDD                  D  -
--            pp ddd-dddd                                               DD#DDDD                    dd-
                 d dddddd                                             DDDD#DDDD                      -
                   ddddd- dddd                                         D ##DDD                      -
                     dddd-ddd                             ==          =D##DDD                      --
                       d     -d- dd                ,,,,DDDDDDDD,,,,,,DDDD##,==,                   --
                             dddd--          ==DDDDDD,,,,D==DD,,,,,DD,,,##===,,====,,            --ddd
                               d         ,,DDD=D===DD,dd,,GGGGG=D======###,DD,===,,DD,,,,       -dddd                            .
                                      ==dddd,d,,,DD,==,,,,GGGGGDD,,,,,,##DDDDD=,^======DD,,==  -- ddd                          ...
                                   ,,,d=dddddd,,,,D==,,,,,GGGGGG,,dd,d,##=====,,==,,,,======,,-=ddd-d   dd                     ...
                               ==,,,dd,,,,d===,,,,=DD,,,,,,,###,=====d##D,,DD^,==,,=====,,,,,-===- dd  ddddd                   ...
                            dddddddd,,,dddd,==,ddddddDddDDdd###==,dd,=###,,D,=======,,,,=======,,,==  dd --ddd                 ...
                            ,,,,===dd==dddd===,,,d====dd=D==###,,,d,,###d,,===^==,========,,,,,,===,,=     d- dddd             ...
                          ==,,,dddddd,==,,,==,,,dddddddd=,,,###====,,###,=d=,,==^==--,,,,========,,,==,   dddd-d      ppp       ..
                        d,,=d==dd,ddd,==,,===,,,,,,dd,d,,,,==##,,,==,###==,^======-=======,,,,,,,,===,,===  d dd-- pp ppp###
                        d,,dd,dd==,,,d=d,,,===,dddd,dd,,,===,###=,,=###,,,===,,==-==,,,,,==========,,,===,    d pp -pp#####
                      =d===,ddd,==,ddd=ddd,,,d==dd,d,dd===,,=###==,,##dddd==,,==,==,,=====,,,,,,,,,,,===,,###   #p####-----
                     ,,d,,=d,,,==,,,,=ddddddd,dd,d=====,^,===###===,###===,^,==,===,==,d,====,,dd,====,,,######### pp      --   ^~
                    ,,,ddd==,,,==,ddd====dddd,,ddd,,,,=====,,###===###,,,,,===,===,==,,dd,,,=======dd,,,#####p pp          -ddd^~~
                  ##,ddddd=,,,=dddd,,,,d==dd=,=========,^,====##,==##MMMdd===-==^===^######################ppppp           --^~~~~
                  d#dddd,==,,,==,,,,,,,d,,,,===,,,,,,=====,,,=###,=###====,=======^#####################,,,ppp,,           -~~~~~~
                dd,##ddd,=dddd,===ddd===,,,,,,========,^,,,,,,###=###==--===,===^######p...,,,,,,,,,,,,,...,,,,,         ^-~~~~~~~
                 ,,##,dddd=,dd,,,,dddd,,======,,,,,,,,========###=###-====,,===#####pp.pp......................,,       ^~~~~~~~~~
                ppp##,,,,dd========,dddd,,,,,dd,,,,====,,,MMM=###,###==,,,===#####,...p.........................,,     ^~~~~~~~~~~
..              ,ppp#dddd,,,,dddd,d===dd===========,,,,,,,,ppp=####pppp====######..................................   ~~~~~~~~~~~~
.....           ,,,p######,ppppdddd,,,,,,ddddMM,,,########ppppp#####====,######,,....................................~~~~~~~~~~~~~
.....          ,,pp,,ppppp##ppppppppp,ppdd,,,,######,,,,,VV##p,####ppppp####pp,,,..................................~~~~~~~~~~~~~~~
......         ,,,,,pp,ppp,p##ppp#ppppppdd#######,,,,,VVVVV,##******pp####,,,p,,,................................~~~~~~~~~~~~~~~~~
......         ,,,,,,,,,,ppppppppp###pp####,,,,,,,,,,,VVVVV,**********ppp,,,,,,,..............................~~~~~~~~~~~~~~~~~~~~
.....          ,,,,,,,,,,,,pp,ppppp,p,pp,,,,,,,,,,,,,,VV,,,,**********##p,,,,,,...........~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
....           ,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,**********##,,,,,,,........~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
..             ,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,******#####,,,.........~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
.              ,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,############.WW......~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
.               ,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,..,,,,,.,,,pppp###########W......~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~               ,,,,,,,,,,,,,,,,,,,,,,,....................,,,,,,##########....~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~.             ,,,....,,,,....................................SSSSS.####....~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~.      .................................................SS........QQ~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~........................~~~~~~~~~~~~~~~...................~~~QQ~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~~~~~.......~~~~~~~~~~~~~~~~~~~~~~~~~~~..............~~~~~~Q~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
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
