# The cliff city of the birds: its plan

Describes: `CityLayout.CliffGalleries` in `CityLayouts.cs` (`Terraces(w, great, CityStreetKind.Gallery)`), the road
ranks (`RoadRank`, `HalfOf`, `GradeOf`), the filling out of C32 (`Infill`, `Ensure`, the works spurs, `plan.gave` and
`plan.absent`), the zoning in `CityPlan.cs` and `CityThemes.cs` (`cliff.zoning`), the kit recipes (`Kit(cliff,
"rookery", ...)`), the `city 1 cliff` tool and the text picture in
`docs/design/studies/cities-C30/city-seed1-5-cliff.txt`, the table of all nine cities in
`docs/design/studies/cities-C30/table.md` (`citytable`), and `towns 1 cliff`.

## The layout rule

Galleries: ledges cut level along the steep face one above another, the houses' fronts on the ledge and their rooms cut
into the rock, a stair and rope lifts between (`cliff.plan`). The code lays the main street from the quay to the market,
then the stair as a zigzag from the market up the face: seven turning points, six legs, each leg swinging out to the
side by up to 40 m (or 0.15 of the rise, if less). From the market a major road goes on to the great building. Then the
galleries: level lines along the face's contours, one every few terrace steps (the theme's step is 6 m, `cliff.terrace`;
the island maker's notes say every 8 m, see [open-questions.md](open-questions.md)), as minor streets, and the lowest
contour along the foot. Houses stand on one side of a gallery only, the rock's side (`oneSide`); the other side is the
drop and its rail. A rope lift stands at an end of every gallery, facing the sea. Every building but the great hall and
the sacred ground is cut 8 m back into the rock (`cutInto`; the great hall 24 m).

## The five (C120)

How a player reads, remembers and finds the way round this city (the five ingredients,
`docs/design/research_notes/town-design-five-ingredients.md`; the compendium's README, "A city's five"). Not named yet:
**this city is not done until each line is filled**, pointing to its task or ruling, its gaps written as gaps.

- **Paths, in order:** not yet.
- **Edges:** not yet.
- **Districts, and what sets each apart:** not yet.
- **Nodes:** not yet.
- **Landmarks:** *the gannet hall*, its white front stepped up to 15 m (C122), and the *rope lift houses*, 13 m, laid again where
  many streets see no landmark. Fan's and Nelor's streets: 88 and 91% see one (50 and 43% before). Gap: Nir, 24% see none
  (74% before), and its quay sees none from its landing.

## Houses for its people

Every city lays a house for every five of its people, a quarter of them poor, the shops and the inn on top (C32). Fan
has 1,107 people, so 221 houses are wanted, 55 of them poor; 221 are laid (167 gallery houses and 54 nest-ledge huts),
226 dwellings and shops with the five shops, 235 buildings in all, 6 of them open inside. By standing: 45 high, 122
middle, 54 low.

**What gave to fit the houses:** nothing; the first rows on the galleries held them. Had they not, the plots would have
narrowed to 6.5 m fronts (`cliff.leastFront`), but not on both sides of a street: a gallery house backs against the face.

## Major roads, minor streets and lanes

| Rank | Width | Steepest grade | Here (seed 1's Fan) |
|---|---|---|---|
| Major | 12 m | 1 in 12 | 1,565 m in 6 pieces: the zigzag stair (Niwan Stair, 498 m), the road to the great building (Hath Road, 756 m), the main street from the quay (Kahok Street, 37 m), and the works spurs |
| Minor | 8 m | 1 in 8 | 7,018 m in 25 pieces: the galleries |
| Lane | 4 m | 1 in 5 | 6,298 m in 30 pieces: the joins at dead ends, footpaths to plots and the cross lanes between galleries where the ground is not cliff (C35) |

Where the ground is steeper than a rank's grade the way climbs as steps (`Way.steps`): the stair is steps for much of
its height. A gallery may end at the cliff by design (no dead end over 120 m but a rib, a girth, a gallery or a
boardwalk ending at the water or the cliff). Every plot fronts a street within 10 m, lies within 260 m of a major road
and 600 m of the market.

## The works, laid and absent

Every works, yard, store and sacred ground of the theme is laid (C32), each joined to the major roads by a works spur (a
major road) where it lies off them. In Fan all eight are laid and none is absent: the guano store, the rope lift house,
the egg cellar, the net loft, the **cave slip** (the yard, added by C32: the ship is ordered here), the rock store, the
sky burial ledge and the fish landing. Three works spurs were laid.

## Its streets as one network (C35)

Describes: `CityKnits.Rungs`, `Knit`, `CityWords.NameAll`, `CityNetwork`, and the `streets` tool's table in
`docs/design/studies/cities-C30/streets.md`.

Fan's streets are one network; before C35 it was 2 pieces of streets that no street joined to the rest (21 homes on them). The plan joins any piece left apart to the rest by a
lane (along the straight line, or round the plots on the ground's grid), and lays a cross lane wherever the walk by the
streets from one street to the next one beside it would be over 1.6 times the line across, the cross lanes 45 m or more
apart: on open ground before the houses and in each round of filling (12 here), and through the house rows after them,
the house or two in the way laid again along the new lane (6 here); 1 join of a piece left apart. A walk between two doors 30 m or more apart
is now, at the middle, 1.35 times the straight line (1.63 before), and 74% of such walks are within 1.5 (42% before). Its people's walks on their calmest day (K31's `people 1 <folder> cliff`, by the talk's street graph, which keeps to the major roads where it can) went from 1.6 to 1.5 times the straight line, and to 1.3 since K32 chose homes near work and walks short hops straight.

Every street, lane and bridge has a name from the world's syllables (C30's names) and its kind's word (Street, Lane,
Stair, Terrace, Gallery, Dike, Rib, Girth, Walk or Gangway, Bridge): 59 by their own names, 2 short joins by the
name of the street they join, so a person gives the way by names.

## Zoning and its reasons

"By the wind: the guano store downwind at the face's end, the rich upwind on the high galleries; major roads: a zigzag:
the cliff stair switching back up the face from the quay" (the `city` tool).

- **On the water:** the fish landing (6 x 12) and the cave slip within 8 m of the sea. The quay on the dredged harbour
  at the cliff's foot.
- **Smoke and stink downwind:** the guano store (smoky: it reeks) at the downwind end of the face; no house of high
  standing downwind of it, the noisy and smoky 40 m or more from the high houses (the net loft is noisy).
- **The market** where the major roads meet, at the foot of the stair: 49 m from the quay in Fan (the rule: 30 to 250
  m).
- **The great building** on the best ground in sight of the sea: the gannet hall at 81 m up, seeing the sea on 11 of 16
  bearings.
- **Rich and poor:** a fifth of the houses high, dry and upwind (the high galleries); the poorest quarter low and
  downwind, the nest-ledge huts (Hano Nest Ledges).
- **Sacred ground:** the sky burial ledge (24 x 24), 25 m clear of any house. Proposed: on the summit's edge, open to
  the birds.
- **Gardens:** the turf on top (Falok Turf): 9.0 ha of gardens and fields inside the city in Fan.
- **The inn** within 160 m of the quay; **the store** within 80 m of the way from the quay to the market (C32; Fan's
  market is only 49 m from its quay).

In Fan the plots are 94 % dwellings, 2 % market, 2 % craft, 1 % waterfront and 1 % civic.

## The kit recipe of each building

Every building type is raised from a kit recipe of its own name and size, all from the cliff city's own kit (`rookery`;
C36: before it most borrowed a near recipe, the cave slip the egg market's). None is borrowed and none merged; each
recipe is described in [architecture.md](architecture.md).

## This city's towns

Its towns are laid after it (`towns 1 cliff`, by the fading rule). Mogoran, the near town (11.7 km off, share 0.27),
takes the cliff city's plan, house, roof, colour and mark: 376 people, 75 houses laid of 75 (1 on a narrower plot, 15 in
a second row on 409 m of new minor streets). Fapali, the middle town (32.5 km, share 0.73), takes the roof, colour and
mark and is laid as a chalk town: 35 houses of 35, 7 on narrower plots. Tak, at the edge (49.4 km, share 0.82), takes
only the colour and the mark, but its own island's best theme is the cliff city's, so it is laid as galleries again: 62
houses of 62. Each is in its own biome's materials, and none has a yard: the ship is ordered at the cliff city.

## This city's twist

The city is vertical: its main street is a stair, its streets are one-sided ledges, its quarters are stacked one above
another rather than side by side, and the way between two neighbours on different galleries is often a rope lift, not a
walk. The rich live high and the poor low, the reverse of a city where the water is wealth. Its yard is the cave slip by
the water, and it is the only city whose street furniture includes lifts (25 in Fan).

## From above

Seed 1's Fan, north up, a column 6 m and a row 12 m. The key, from the tool: `~` sea, `.` beach, `^` cliff, `,` gardens
and fields, `_` pans, `o` caps, `*` market, `Q` quay, `#` major road, `=` minor street, `-` lane, `:` bridge, `|` the
bank; plots: `W` waterfront, `M` market, `C` craft, `S` store, `G` the great building, `V` civic or sacred, `D` dwelling
of high standing, `d` dwelling, `p` poor dwelling; `L` (not in the tool's printed key) is a lake or pond
(`CityTool.cs`), here by the market.

```
                                                                            DD-         ^^^^^^^^                           ^^^^---
                                                                  d         DD-      ^^^^^^                              ^^^^---^^
                                                               ##d d        DD-     ^^^^^                             ^^^^^---^^^^
                                                               dd##ddd        -  ^^^^^^                             ^^^^^--^^^^^
                                                               dddd##DDD        ^^^^^                            ^^^^^^--^^^^^
                                                                   dd##DDD    ^^^^^                            ^^^^^^--^^^^
                                                                    DD##D  D^^^^^                            ^^^^^ --^^^^      ^^~
                                                             ^       DD D#D^^^^                            ^^^^^ --^^^^      ^^~~~
                                                   ,,,,,,,,,^,,,,,,,,,,DD####=,                          ^^^^^ --^^^^      ^~~~~~~
                                             ,,,,,,,,,,,,,,,,,,,,,,,DDDD####=dd,,,,,,                  ^^^^^ --^^^^      ^~~~~~~~~
                                         ,,,,,,,,,,,,,,,,,,,,,,,,,,DDD##D====dd,,,,,,,,,,            ^^^^^ --^^^^      ^~~~~~~~~~~
                                      ,,,,,,,,,,,,,,,,,,,,,,,,,D,DD##DD,D,===,d,,,,,,,,,,,,,       ^^^^^ --^^^^      ^~~~~~~~~~~~~
                                   ,,,,,,,,,,dddd,ddd,,,,ddddddD###DDDD,,,^^,,,,,,,,,,,,,,,,,,,  ^^^^^ --^^^^      ^^~~~~~~~~~~~~~
                              dd dd,,,,,,,,,ddd=dddd=ddd==d==###DDDD,,,,,,^^^,,,,,,,,,,,,,,d,d=====^ --^^^^      ^^~~~~~~~~~~~~~~~
                              ====ddd,,,,,dd==ddddd,,d==ddddd##DDDD,,,,,,,^^^,,,,,,,,,,,,,,dd=======-^^^^      ^^~~~~~~~~~~~~~~~~~
                            ,,,ddd==dd,,,d==dd,,,,,d=dddVVVVVV####=D,,,DD===^,,,,,,,,,,,,ddd======-^^^^       ^~~~~~~~~~~~~~~~~~~~
                           ,,,,,,dd=ddd,,,,dd,,,,,,,,,dVVVVVV#######=DDD=====dd,,,,,,,,,,,,======-^^^,,     ^~~~~~~~~~~~~~~~~~~~~~
                         ,,,,,,,,,,==,,,,,,,,,,,,,d,dd==VVVVVD,DD,####======ddd,,,,,,,,,ddd=====-^^^,,,,, ^~~~~~~~~~~~~~~~~~~~~~~~
                        ,,,,,,,,,,,,,,,,,,,,,,,,,dd=================###===ddd,,,,,,,,,,,,d=====-^^^,,,,,^^~~~~~~~~~~~~~~~~~~~~~~~~
                      ,,ddddd,,,,,GGGG,,,,,,,,ddd===================d####dd,,,,,,,,,,,,,dd=====^^^,,,,,^~~~~~~~~~~~~~~~~~~~~~~~~~~
                   dddd=dd==ddddddGGGG,,dd,,,dd==========,,dddddddddddd####,,,,,,,,,,,,dd=====,^^^,,,,^~~~~~~~~~~~~~~~~~~~~~~~~~~~
                   =d===========ddd,,####ddddd=====dd,,,,,,,,,,,,,,,,####ddd,,,,,,,,,,,,d=====^^^,,,,,^~~~~~~~~~~~~~~~~~~~~~~~~~~~
^^^^^^^^         ^====p=ppppp=====ddddd,###d====dd,,,,,,,,,,,,,,,,,####^^d,,,,,,,,,,,ddd=====^^^,,,,,^~~~~~~~~~~~~~~~~~~~~~~~~~~~~
^^^^^^^^^^    ^^^^^,pppp,,,,,,pp===dddddd=####,dd,,,,,,,,,,,,,^^#####^^^^^,,,,,,,,,,,,======.^^^,,,^^~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
       ^^^^^^^^^  ,^,,,,,,,,,,ppp===========d###,dd,,,,,,,,^^#####,,,,,^^^^,,,,,,,,,=======.^^^,^,,^~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
   pp    ^^^^^   ,,,,,,,,,,,,,,,ppp====dddd,d,,###dddM,,,,^####pp......,^^^,,,dd,=========..,,^,,,,^~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
 - --           ,,,,,,,,,,,,,,,,,,,dddddd,,,,,,,,###MMMM,^####-pp....SSS^^^^,===========...^^,,^,,^~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
##-    p- pp  ppCC,ppp,,,,,,,,,,,,,,,,,,,,,,,,,,,MM###M^^^-^###WWCCCCCSSS=============....^,,^,,,^~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
p##    p pp-ppppCCpppp-,,,,ppppp,dd,,,,,,,,,,,,^----^^####^.CC###CC================.......^,,,^^^~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
 ###       -ppppppp,,,,,p,p,p,d,ddddddddddddd,---^^,,.pp####====###=======####--...........^,,^~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
pp#pp      -   ,,,,,,,,,,,,,,,,,dddddddddddddMM^^^,pp=====####******##############.......W...~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
pp#pp-     -   ,,,,,,,,,,,,,,,,,,,,,,dddddddd,M^^^=========#**********LLLL--...#####WWWWWWW~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
pp#pp -    -   ,,,,,,,,,p,,,,,,,,,,,,,,,,,,,,,^=========####**********---.........##WW..~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
pp#ppp-    -   ,,,,,,===ppp,,,,,,,,,,,,,,dddd=======######LL**********..............~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
pp#### -  -    ,==============,,,d,,,,,dddd=======######L.....******...........~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
 pppp####-    ^===================ddddd========#####..######......##.....~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
     pp####^^^^==#########=================####p#pp.......##W......QQ~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
   ######^^^^#################==========####ppppp...........WW~~~~~~Q~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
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

## By the water (C41)

No street, market or door lies where a wave reaches: the sea runs up this city's shore to 1.20 m (the surf's highest
run-up; the game has no tide), and nothing is laid under that and 0.3 m. A street the plan lays by the water under that
line is raised to the quay's height (1.5 m over the sea), ramped at its own grade: an embankment banked to the sea, or a
quay walled where a boat floats alongside. In Fan (seed 1), 1420 m of its 15.0 km of streets lay under the reach before;
now none, with 2000 m of embankment and 17 m of quay, 2 moorings; 46 doors raised to the line or over the ground heaped
by them (`CityShore`; the table and pictures: `docs/design/studies/C41/`).

## As the user answered (C37)

The user's answers of 2026-11-26 (the table of the nine: `docs/design/studies/cities-C37/README.md`). In Fan (seed 1):

- **Name signs** on main and side streets only, a lane named in speech with no sign: 118 corner signs before, 60 after.
- **More workplaces:** the quay and 2 quay landings along the waterfront, and 24 workshops among the houses
  (the city's own workshop, `KitWorkshop`): 26 workplaces before, 45 after; at their own door 38 of 996 (4%) before,
  4 of 996 (0%) after; game hours walked a person a day 1.51 (2.98) before, 1.31 (3.00) after (the most in brackets).
- **The middle walk** between two doors 1.352 before, 1.349 after (the cross lanes 35 m apart).
- **The yard:** a new ship is ordered here (one of the seven shipbuilding cities, D34's one price); its yard mends and refits (2 sailcloth, 3 flax and 4 hours a size).

## Squares (C42)

- **Squares promised:** 1: the market at the foot of the stair. The plan lays it as a square (`CityArea` of kind `market`, the market's radius, at the
  market; `CityYard.Squares`), so play paves it as one; before C42 no city's plan laid its market as a square.
