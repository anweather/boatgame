# The white grid: its plan

Describes: `CityPatterns.Grid` and the plot placing for `CityLayout.DikesAndPans` in `CityLayouts.cs` (`GridEvery` 30 m,
`MajorHalf` 6, `MinorHalf` 4, `LaneHalf` 2, `InnFromQuay` 160 m, `MarketFromQuay` 100 m, `MostGridLines` 40),
`CityPlan.cs` (`CityPlans.Across` 600 m), `salt.plan` and the theme's building types with their kit recipes in
`CityThemes.cs`, C32's filling out (`GridHouses`, `Ensure`, the works spurs), the `city 9 grid` tool and its picture
in `docs/design/studies/cities-C30/city-seed9-grid.txt`, and the `towns 9 grid` tool. The nine cities side by side are
in `docs/design/studies/cities-C30/table.md` (the `citytable` tool).

## The layout rule

`salt.plan`: "a square grid of dikes set square to the shore at the quay, houses along the dikes on the higher
cells, pans in the low ones, every street straight". In plain words: from the market, which stands about 100 m in
from the quay, the city lays dikes every 30 m in two directions, one straight in from the sea and one along the
shore. Each 30 m square between dikes is a cell. A cell more than 160 m from the quay whose ground is more than 0.6 m
lower than the market's becomes a salt pan (pink brine in a white square); the higher cells hold houses. A whole cell
held one square house fronting its dike; since C32 a whole cell holds two courtyard houses back to back, each 19 by
9 m and fronting its own dike, and a half cell beside the major dikes and the works holds one, so the city houses its
people (below). The pans keep to the lowest cells the houses leave. The city is 600 m across.

## The five (C120)

How a player reads, remembers and finds the way round this city (the five ingredients,
`docs/design/research_notes/town-design-five-ingredients.md`; the compendium's README, "A city's five"). Not named yet:
**this city is not done until each line is filled**, pointing to its task or ruling, its gaps written as gaps.

- **Paths, in order:** not yet.
- **Edges:** not yet.
- **Districts, and what sets each apart:** not yet.
- **Nodes:** not yet.
- **Landmarks:** *the salt store*, 15 m, and a *cistern tower*, 18 m, where many streets see no landmark (C122): 91, 99 and 92% of
  Niri's, Magoth's and Nineduk's streets see one (60, 99 and 68% before).

## Major roads, minor streets and lanes

The theme's major shape is a square (`zoning` line in the `city` tool: "the quay dike to the market and the ring of
great dikes round the market's block"):

- **Major roads**, 12 m wide, at no more than 1 in 12: the quay dike from the quay to the market, then on to the salt
  store; and the ring of four great dikes, two cells (60 m) out from the market on every side, a square 120 m across
  round the market's block. In Nineduk 874 m in 10 pieces, with its works spur, the steepest 0.08. Its named ones:
  Magowath Street (47 m), Loval Dike (120 m, the ring's first side), Sanen Road (358 m, the road out).
- **Minor streets**, 8 m wide, at no more than 1 in 8: the dikes every 30 m, straight across the whole city both
  ways, outside the ring, and inside the ring from the ring outward. In Nineduk 9,112 m in 39 pieces: far more minor
  street than any other kind, because every pan and every house has its dike.
- **Lanes**, 4 m wide, at no more than 1 in 5: the joins at dead ends and the footpaths to any plot that fronts
  none. In Nineduk 1,896 m in 24 pieces, with the cross lanes (C35).
- **Bridges**: none. The road out is laid on the ground, not cut (the city's ways other than the main street are
  `laid` at the heights of their graded line).

On ground so flat, the grades never bind: every dike is level or nearly.

## Its streets as one network (C35)

Describes: `CityKnits.Rungs`, `Knit`, `CityWords.NameAll`, `CityNetwork`, and the `streets` tool's table in
`docs/design/studies/cities-C30/streets.md`.

Nineduk's streets are one network; before C35 it was already one piece. The plan joins any piece left apart to the rest by a
lane (along the straight line, or round the plots on the ground's grid), and lays a cross lane wherever the walk by the
streets from one street to the next one beside it would be over 1.6 times the line across, the cross lanes 45 m or more
apart: on open ground before the houses and in each round of filling (15 here), and through the house rows after them,
the house or two in the way laid again along the new lane (0 here). A walk between two doors 30 m or more apart
is now, at the middle, 1.23 times the straight line (1.24 before), and 95% of such walks are within 1.5 (94% before).

Every street, lane and bridge has a name from the world's syllables (C30's names) and its kind's word (Street, Lane,
Stair, Terrace, Gallery, Dike, Rib, Girth, Walk or Gangway, Bridge): 63 by their own names, 10 short joins by the
name of the street they join, so a person gives the way by names.

## Zoning and its reasons

From the `city` tool for Nineduk: "by pan and dike, and the wind: the boilers and kilns downwind among the pans, the
courts upwind". The general rules of `CityLayouts.cs`, as they fall here:

- **Water uses on the water:** the salting house, the mending slip and the fish landing within 8 m of the sea (the
  fish landing may stand wholly on the beach). Before C32 Nineduk's island laid none of them; now all three are laid.
  The quay is on the dredged harbour.
- **Smoke downwind:** the brine boiler and the glass kiln are smoky; they stand downwind on the weather's side among
  the pans, and no house of high standing lies downwind of them; the smoky and the noisy are 40 m or more from the
  high houses.
- **The market** where the major roads meet: inside the ring, 100 m from the quay in Nineduk (the rule: 30 to 250 m,
  since C32; 500 m before).
- **The stores** (the salt barn) within 80 m of the way between the quay and the market.
- **The great building**, the salt store, on the best ground in sight of the sea: Nineduk's at 9 m up, seeing the
  sea on 15 of 16 bearings.
- **The inn** within 160 m of the quay.
- **Rich and poor:** the poorest quarter of the houses low and downwind (the pan-worker's row houses at the pans'
  edge, Niril Pans in Nineduk), a fifth high, dry and upwind (Saruwa Courts). Nineduk: 34 dwellings of high standing,
  91 middle, 41 low; plots 93% dwelling, 2% waterfront, 2% market, 1% craft, 1% civic, 1% store.
- **Sacred ground** (the burial ground) 25 m clear of any house.
- **Gardens:** the pans stand in for fields (Raseth Pans, "fields"); free land inside Nineduk 3.6 ha.

Nineduk's quarters, named but with no sign (people say them): Tor Crossing (the market), Kamu Quay (the harbour),
Niril Pans (the poor), Saruwa Courts (the high), Pelo Boilers (the works), Raseth Pans (the fields). The theme's
quarter words: Crossing, Quay, Pans, Courts, Boilers, Pans.

## Its people and their houses

Nineduk has 833 people. At a house to five, a quarter of them poor, it wants 166 houses, 42 of them poor, and lays 166:
125 courtyard houses and 41 pan-worker's row houses. With the four open shops and the inn taken on top (a salter, a
dyer, a glassblower and a date seller), 171 dwellings and shops; 179 buildings in all, 6 of them open inside.

**What gave to fit the houses** (`plan.gave`): the grid does not narrow its plots or add back lanes as the other cities
do; it splits its cells. 81 of the grid's 90 whole cells hold two houses back to back, each fronting its own dike (19
by 9 m, from 19 m square), so each courtyard is narrower; 13 houses stand on half cells beside the major dikes and the
works, where a whole cell does not fit. The pans were not cut back. Before C32 the plan laid 97 of the 166.

## Its works, stores and sacred ground

Every works, yard, store and sacred ground of the theme is laid, none absent: the salting house, the brine boiler, the
glass kiln, the mending slip (the city's yard since C32), the salt barn, the burial ground and the fish landing. One
works spur (a major road from the major roads to a works lying off them) joins them.

**The recipes.** Every building type is raised from a kit recipe of its own name (`CityThemes.cs`, the salt kit's;
C36), none borrowed and none merged: the mending slip is the yard that holds the ship, and the burial ground is its own
ground with the dike gatehouse's arch as its gate. See [architecture](architecture.md) for each.

## Its towns

Towns are laid after their city (`TownPlans`, the `towns 9 grid` tool), 220 m across, by the fading rule. On seed 9:
the near town, Peru (share 0.18, on salt pans), takes Nineduk's plan, house, roof, colour and mark; its ground holds 5
of the 6 houses its people need, so it has 30 people. The middle town, Niduk (share 0.64, on a palm isle), takes the
roof, colour and mark, and its plan and its stilt houses from its own island's best theme, the stilt city. The edge
town, Nin (share 1.00, in a cloud jungle), takes only the colour and the mark; its plan, house and roof are the caps'.
Each is in its own biome's materials, and none has a yard; the white grid's yard mends and refits but builds no ship (C37), so its towns' ship is ordered at a shipbuilding city.

## This city's twist

It is the only city laid on a grid, and the only one where the low ground is not empty but worked: the pans are its
fields, and the dikes that hold the brine are its streets. Every street is straight and runs on to the edge, so from
any crossing you can see the sea at both ends (proposed: a thing to check in the drawn city). A direction is a count
of dikes.

## From above

Seed 9's Nineduk, from `city 9 grid` (as in `docs/design/studies/cities-C30/city-seed9-grid.txt`). North up, a
column 6 m and a row 12 m. Key: `~` sea, `.` beach, `^` cliff, `,` gardens and fields, `_` pans, `o` caps, `*`
market, `Q` quay, `#` major road, `=` minor street, `-` lane, `:` bridge, `|` the bank; plots by zone: `W`
waterfront, `M` market, `C` craft, `S` store, `G` the great building, `V` civic or sacred, `D` dwelling of high
standing, `d` dwelling, `p` poor dwelling.

```text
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
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~Q~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~...~~~~Q~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~.........~Q~~~~~~~~~~~~~~~~~..WW......~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~.....==.....QQ~~~~~~~~~~~~~...==WW.==........~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~~~~......~~~~~~~~~~~~~~~~~~.WWWWW==WWW==.###~~~~~~~~~.....==WW,==...==.............~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~........==...~~~~~~~~~~~~.....,,,=====#######WWWW###########=====================....~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~.....==___==___==...~~~~~.....=ppppp=,-,##,,,###......VVVVVV##,pppppppp=___==___==___....~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~...====================.....=====ppppp====##SSSSS##...,,VVVVVV##=pppppppp================...~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~...=====ppppp===========...=pppppppp==ppp=##,,,,,#******VVVVVV##=ppp=ppp=================....~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~....,___=ppppp=,,,==___==,,,=pppppppp-=ppp,##,,,,**********,,,,##,ppp=ppp==,,,==,,,==___==.....~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~... ,,,,==,CCC=CC,==,,,==,,,==,,,==--,==,,,##,,,,**********,,,,##,,,==,,,==,,,==,,,==,,,==,.....~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~... ,,ppp=CCC==C,,==,,,==,,,==,,,==,pppppp,##,,,,**********,,,,##,,,==ppp==,,,=pppppppppp=___==....~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~.... ==ppp===========================pppppp=##,,,,,#******,,,,,,##=====ppp======pppppppppp===========....~~~~~~~~~~~~~~~
~~~~~~~~~~.... ==========pppppppppp===================##,,,,###,,,,,,,,,,,##=ppppppppdddppddd==================___....~~~~~~~~~~~~
~~~~~~~~~~....  ,,,==,,,=pppppppppp=,,,==,-,==,,,==,,,##,,,###,,,,,,,,,,,,##,ppppppppdddppddd,==,,,==___==___==___....~~~~~~~~~~~~
~~~~~~~~~~...  =======================================######################=======================================...~~~~~~~~~~~~
~~~~~~~~.....   ,,,==,pppppppppppppppppp=,,,==,,,=ppppp=####=ppp####,==MMM=MMMMMddddddddddddddd=,,,=ddddd=,,,==___....~~~~~~~~~~~~
~~~~~~......     =====pppppppppppppppppp==========ppppp###===ppp=####==MMM=MMMMMddddddddddddddd=====ddddd========_...~~~~~~~~~~~~~
~~~~......       =====pppppppp==========pppppddddd====###====MMM==###===MMM=ddd=dddddddddd=====dddddddddd========...~~~~~~~~~~~~~~
~~~.....          ,==,pppppppp=,,,==-,,=pppppddddd=,,###,,,==MMM,,GGGGGGMMM=ddd=dddddddddd=,,,=dddddddddd=,,,==, ...~~~~~~~~~~~~~~
~~.....            =================================###==========,GGGGGG,====================================== ...~~~~~~~~~~~~~~~
~.....             ==,ppp=,,,==,,,=dddddddddd=ddd=####==ddd==ddd,,GGGGGGG,==ddd==ddd=ddddddddddddddd=,,,==,,,==...~~~~~~~~~~~~~~~~
.....                ,ppp==========dddddddddd=ddd####===ddd==ddd===GGGG=====ddd==ddd=ddddddddddddddd========, ....~~~~~~~~~~~~~~~~
....                  ========dddddddddd=ddd====###ddd==ddd==ddd==ddd============ddd==ddd=dddddddddd========  ....~~~~~~~~~~~~~~~~
..                      ==-,,=dddddddddd=ddd==,###=ddd==ddd==ddd,,ddd==,,,==,,,==ddd==ddd=dddddddddd=,,,==    ....~~~~~~~~~~~~~~~~
                        ======================###=========================================================    ....~~~~~~~~~~~~~~~~
                        -dddddddddd=ddd==,,,=###,==ddd==ddd==ddd,,ddd==ddd==,,,==ddd==ddd==DDD=DDDDD=,,       ....~~~~~~~~~~~~~~~~
                       - dddddddddd=ddd====####====ddd==ddd==ddd==ddd==ddd=======ddd==DDD==DDD=DDDDD=,     .......~~~~~~~~~~~~~~~~
                      -      ==ddd==ddd===###=ddd=======ddd==ddd==ddd==ddd==DDD=======DDD==DDD==DDD==     ........~~~~~~~~~~~~~~~~
                     -         ddd==ddd==###==ddd==,,,==ddd==ddd,,ddd==ddd==DDD==,,,==DDD==DDD==DDD       ........~~~~~~~~~~~~~~~~
                    -             ======###=====================================================           ........~~~~~~~~~~~~~~~
                   -                  ,###,,==ddd==DDD==DDD==DDD,,DDD==DDD==DDD==,,,==,,,==,               ........~~~~~~~~~~~~~~~
                  -                   ###,,===DDD==DDD==DDD==DDD==DDD==DDD==DDD========,,                   ........~~~~~~~~~~~~~~
                 -                  ####   ========DDD==DDD==DDD==DDD==DDD==DDD========                      ........~~~~~~~~~~~~~
                -                  ###           ==DDD==DDD==DDD,,DDD==DDD==DDD==                             .-......~~~~~~~~~~~~
                -                 ###                      ==                                               -- ........~~~~~~~~~~~
               ---               ###                                                                    --      ........~~~~~~~~~~
              --   --           ###                                                                 --           ........~~~~~~~~~
             --       ---      ###                                                               --              ........~~~~~~~~~
            --            ---                                                                  --                 ........~~~~~~~~
           --                 ---                                                          ---                     .......~~~~~~~~
          --                      ---                                                    --                        ........~~~~~~~
         --                           ---                                              --                           .......~~~~~~~
```

See also [architecture](architecture.md), [region](region.md), [the compendium](../README.md).

## By the water (C41)

No street, market or door lies where a wave reaches: the sea runs up this city's shore to 1.20 m (the surf's highest
run-up; the game has no tide), and nothing is laid under that and 0.3 m. A street the plan lays by the water under that
line is raised to the quay's height (1.5 m over the sea), ramped at its own grade: an embankment banked to the sea, or a
quay walled where a boat floats alongside. In Nineduk (seed 9), 605 m of its 11.9 km of streets lay under the reach
before; now none, with 876 m of embankment and 0 m of quay, 0 moorings; 94 doors raised to the line or over the ground
heaped by them (`CityShore`; the table and pictures: `docs/design/studies/C41/`).

## As the user answered (C37)

The user's answers of 2026-11-26 (the table of the nine: `docs/design/studies/cities-C37/README.md`). In Nineduk (seed 9):

- **Name signs** on main and side streets only, a lane named in speech with no sign: 126 corner signs before, 90 after.
- **More workplaces:** the quay and 1 quay landings along the waterfront, and 20 workshops among the houses
  (the city's own workshop, `KitWorkshop`): 23 workplaces before, 33 after; at their own door 73 of 751 (10%) before,
  0 of 751 (0%) after; game hours walked a person a day 1.56 (2.99) before, 1.59 (3.00) after (the most in brackets).
- **The middle walk** between two doors 1.230 before, 1.223 after (the cross lanes 35 m apart).
- **The yard:** its mending slip mends and refits but builds no ship: "this yard builds no ships".

## Squares (C42)

- **Squares promised:** 1: the market, the square where the great dikes cross (README.md). The plan lays it as a square (`CityArea` of kind `market`, the market's radius, at the
  market; `CityYard.Squares`), so play paves it as one; before C42 no city's plan laid its market as a square.
