# The cliff city of the birds: its plan

Describes: `CityLayout.CliffGalleries` in `CityLayouts.cs` (`Terraces(w, great, CityStreetKind.Gallery)`), the road ranks
(`RoadRank`, `HalfOf`, `GradeOf`), the zoning in `CityPlan.cs` and `CityThemes.cs` (`cliff.zoning`), the `city 1 5`
tool, and the text picture in `docs/design/studies/cities-C30/city-seed1-5-cliff.txt`.

## The layout rule

Galleries: ledges cut level along the steep face one above another, the houses' fronts on the ledge and their rooms cut
into the rock, a stair and rope lifts between (`cliff.plan`). The code lays the main street from the quay to the market,
then the stair as a zigzag from the market up the face: seven turning points, six legs, each leg swinging out to the side
by up to 40 m (or 0.15 of the rise, if less). From the market a major road goes on to the great building. Then the
galleries: level lines along the face's contours, one every few terrace steps (the theme's step is 6 m, `cliff.terrace`;
the island maker's notes say every 8 m, see [open-questions.md](open-questions.md)), as minor streets, and the lowest
contour along the foot. Houses stand on one side of a gallery only, the rock's side (`oneSide`); the other side is the
drop and its rail. A rope lift stands at each gallery's sea end.

## Major roads, minor streets and lanes

| Rank | Width | Steepest grade | Here (seed 1's Fan) |
|---|---|---|---|
| Major | 12 m | 1 in 12 | 1,475 m in 4 pieces: the zigzag stair (Niwan Stair, 498 m), the road to the great building (Hath Road, 756 m), the main street from the quay (Kahok Street, 37 m) |
| Minor | 8 m | 1 in 8 | 7,018 m in 25 pieces: the galleries |
| Lane | 4 m | 1 in 5 | 5,390 m in 11 pieces: the joins at dead ends and footpaths to plots |

Where the ground is steeper than a rank's grade the way climbs as steps (`Way.steps`): the stair is steps for much of its
height. A gallery may end at the cliff by design (no dead end over 120 m but a rib, a girth, a gallery or a boardwalk
ending at the water or the cliff). Every plot fronts a street within 10 m, lies within 260 m of a major road and 600 m of
the market.

## Zoning and its reasons

"By the wind: the guano store downwind at the face's end, the rich upwind on the high galleries; major roads: a zigzag:
the cliff stair switching back up the face from the quay" (the `city` tool).

- **On the water:** the fish landing (6 x 12) within 8 m of the sea. The quay on the dredged harbour at the cliff's foot.
- **Smoke and stink downwind:** the guano store (smoky: it reeks) at the downwind end of the face; no house of high
  standing downwind of it, the noisy and smoky 40 m or more from the high houses (the net loft is noisy).
- **The market** where the major roads meet, at the foot of the stair: 49 m from the quay in Fan (the rule: 30 to 500 m).
- **The great building** on the best ground in sight of the sea: the gannet hall at 81 m up, seeing the sea on 11 of 16
  bearings.
- **Rich and poor:** a fifth of the houses high, dry and upwind (the high galleries); the poorest quarter low and downwind,
  the nest-ledge huts (Hano Nest Ledges). In Fan: 44 high, 118 middle, 54 low.
- **Sacred ground:** the sky burial ledge (24 x 24), 25 m clear of any house. Proposed: on the summit's edge, open to the
  birds.
- **Gardens:** the turf on top (Falok Turf): 9.0 ha of gardens and fields inside the city in Fan.
- **The inn** within 160 m of the quay; **stores** between the quay and the market.

In Fan the plots are 97 % dwellings, 2 % market; the plan lays 221 dwellings and shops.

## This city's twist

The city is vertical: its main street is a stair, its streets are one-sided ledges, its quarters are stacked one above
another rather than side by side, and the way between two neighbours on different galleries is often a rope lift, not a
walk. The rich live high and the poor low, the reverse of a city where the water is wealth. It is the only city with no
shipyard and the only one whose street furniture includes lifts (25 in Fan).

## From above

Seed 1's Fan, north up, a column 6 m and a row 12 m. The key, from the tool: `~` sea, `.` beach, `^` cliff, `,` gardens
and fields, `_` pans, `o` caps, `*` market, `Q` quay, `#` major road, `=` minor street, `-` lane, `:` bridge, `|` the bank;
plots: `W` waterfront, `M` market, `C` craft, `S` store, `G` the great building, `V` civic or sacred, `D` dwelling of high
standing, `d` dwelling, `p` poor dwelling; `L` (not in the tool's printed key) is a lake or pond (`CityTool.cs`), here by the market.

```
                                                                              -         ^^^^^^^^                           ^^^^---
                                                                  D           -      ^^^^^^                              ^^^^---^^
                                                               ##D D          -     ^^^^^                             ^^^^^---^^^^
                                                               DD##DDD        -  ^^^^^^                             ^^^^^--^^^^^
                                                               DDDD##DDD        ^^^^^                            ^^^^^^--^^^^^
                                                                   DD##DDD    ^^^^^                            ^^^^^^--^^^^
                                                                    DD##D  D^^^^^                            ^^^^^ --^^^^      ^^~
                                                             ^       DD D#D^^^^                            ^^^^^ --^^^^      ^^~~~
                                                   ,,,,,,,,,^,,,,,,,,,,DD####=,                          ^^^^^ --^^^^      ^~~~~~~
                                             ,,,,,,,,,,,,,,,,,,,,,,,DDDD####=dd,,,,,,                  ^^^^^ --^^^^      ^~~~~~~~~
                                         ,,,,,,,,,,,,,,,,,,,,,,,,,,DDD##D====dd,,,,,,,,,,            ^^^^^ --^^^^      ^~~~~~~~~~~
                                      ,,,,,,,,,,,,,,,,,,,,,,,,,D,DD##DD,D,===,d,,,,,,,,,,,,,       ^^^^^ --^^^^      ^~~~~~~~~~~~~
                                   ,,,,,,,,,,dddd,ddd,,,,DDDDDDD###DDDD,,,^^,,,,,,,,,,,,,,,,,,,  ^^^^^ --^^^^      ^^~~~~~~~~~~~~~
                              dd dd,,,,,,,,,ddd=dddd=DDD==D==###DDDD,,,,,,^^^,,,,,,,,,,,,,,d,d=====^ --^^^^      ^^~~~~~~~~~~~~~~~
                              ====ddd,,,,,dd==ddddd,,D==DDDDD##DDDD,,,,,,,^^^,,,,,,,,,,,,,,dd=======-^^^^      ^^~~~~~~~~~~~~~~~~~
                            ,,,ddd==dd,,,d==dd,,,,,d=DDD,,,,,=####=D,,,DD===^,,,,,,,,,,,,ddd======-^^^^       ^~~~~~~~~~~~~~~~~~~~
                           ,,,,,,dd=ddd,,,,dd,,,,,,,,,D,,,,,,,,DD###=DDD=====dd,,,,,,,,,,,,======-^^^,,     ^~~~~~~~~~~~~~~~~~~~~~
                         ,,,,,,,,,,==,,,,,,,,,,,,,D,DD=====,,D,DD,####======ddd,,,,,,,,,ddd=====-^^^,,,,, ^~~~~~~~~~~~~~~~~~~~~~~~
                        ,,,,,,,,,,,,,,,,,,,,,,,,,dd=================###===ddd,,,,,,,,,,,,d=====-^^^,,,,,^^~~~~~~~~~~~~~~~~~~~~~~~~
                      ,,ddddd,,,,,GGGG,,,,,,,,ddd===================d####dd,,,,,,,,,,,,,dd=====^^^,,,,,^~~~~~~~~~~~~~~~~~~~~~~~~~~
                   dddd=dd==ddddddGGGG,,dd,,,dd==========,,dddddddddddd####,,,,,,,,,,,,dd=====,^^^,,,,^~~~~~~~~~~~~~~~~~~~~~~~~~~~
                   =d===========ddd,,####ddddd=====dd,,,,,,,,,,,,,,,,####ddd,,,,,,,,,,,,d=====^^^,,,,,^~~~~~~~~~~~~~~~~~~~~~~~~~~~
^^^^^^^^         ^====p=ppppp=====ddddd,###d====dd,,,,,,,,,,,,,,,,,####^^d,,,,,,,,,,,ddd=====^^^,,,,,^~~~~~~~~~~~~~~~~~~~~~~~~~~~~
^^^^^^^^^^    ^^^^^,pppp,,,,,,pp===dddddd=####,dd,,,,,,,,,,,,,^^#####^^^^^,,,,,,,,,,,,======.^^^,,,^^~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
       ^^^^^^^^^  ,^,,,,,,,,,,ppp==========d####,dd,,,,,,,,^^#####,,,,,^^^^,,,,,,,,,=======.^^^,^,,^~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
         ^^^^^   ,,,,,,,,,,,,,,,ddd====dddd,dddd##dddM,,,,^####pp......,^^^,,,dd,=========..,,^,,,,^~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
 - --   p       ,,,,,,,,,,,,,,,,,,,dddddd,,,,,d,dd##MMMM,^####ppp.......^^^^,===========...^^,,^,,^~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
##-pppppp pp  pppppppd,,,,,,,,,,,,,,,,,,,,,,,,,,,MM###M^^^-^###pppppp.pp==============....^,,^,,,^~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
p##    p pp-ppppppppdd-,,,,ddddd,dd,,,,,,,,,,,,^----^^####ppWWW###p================.......^,,,^^^~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
 ###       -ppppppp,,,,,d,d,d,d,ddddddddddddd,---^^,,.pp###p====###===========--...........^,,^~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
pp#pp      -   ,,,,,,,,,,,,,,,,,dddddddddddddMM^^^,pp=====####******#===LLLL--...............~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
pp#pp-     -   ,,,,,,,,,,,,,,,,,,,,,,dddddddd,M^^^=========#**********LLLL--...............~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
pp#pp -    -   ,,,,,,,,,d,,,,,,,,,,,,,,,,,,,,,^=========####**********---...............~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
pp#ppp-    -   ,,,,,,===ddd,,,,,,,,,,,,,,dddd=======######LL**********..............~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
pp#### -  -    ,==============,,,d,,,,,dddd=======####LLL.....******...........~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
 pppp####-    ^===================ddddd========#####..............##.....~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
     pp####^^^^==#########=================####p#pp................QQ~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
   ######^^^^#################==========####ppppp.............~~~~~~Q~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
#####^^^^#######^^^^^^^^^^^^##############.ppp............~~~~~~~~~~~Q~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
^^^########^^^^^^^,,,,,,^^^^^^^^######^^^,,,,^........~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
######^^^^^^^     ,,,,,,,,,,,^,^^^^,^^,,,,,,,^....~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
^^^^^^^^          ,,,,,,,,,,,,^,,,^,,,^,,,,,,^.~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
^^                ^^^^,,,,,,,,^,,,^,,,,,,,,^.~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
 -         ^^^~~~~~~~~~~~^^^^,,,,,^,,,,^^^~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
       ^^~~~~~~~~~~~~~~~~~~~~~~^^^^^^~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
 ^^^^~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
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
