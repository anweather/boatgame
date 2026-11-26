# The city on the giant's back: its plan

Describes: `CityLayout.Girths` in `CityLayouts.cs` (`Ribs(..., giant: true)`, `GirthEvery` 20 m, `MostGirths` 40), the
theme's `plan`, `majors`, `zoning` and `zoneBy` in `CityThemes.cs`, `CityPlans` in `CityPlan.cs` and the `city 1 1` tool;
the picture is `docs/design/studies/cities-C30/city-seed1-1-giant.txt`.

## The layout rule

"Girths: great ropes across the back from flank to flank, houses lashed in rows along each, a spine walk from the brow to
the tail; nothing cut into the giant." The spine walk runs along the island's long axis; the girths cross it every 20 m
and run out each side until the ground falls under 1.5 m, where the flank goes down into the sea. Houses are lashed in
rows along each girth.

## Major roads, minor streets and lanes

| Rank | Width | Steepest grade | On Per |
|---|---|---|---|
| major | 12 m | 1 in 12 | 985 m in 5 pieces |
| minor | 8 m | 1 in 8 | 5,191 m in 27 pieces |
| lane | 4 m | 1 in 5 | 1,890 m in 8 pieces |

The majors are "a T: the spine walk from brow to tail, and the girth from the floating quay across to it". The minors are
the girths, which is why the giant has more minor street than any other rank. No bridge. Every way is laid on the hide and
follows it (`Way.laid`): none is cut, and where the back is steeper than its rank's grade a way climbs as steps. Named
streets on Per: Fahok Street (major, 45 m), Zetas Walk (major, 332 m, the spine), Sumun Road (major, 358 m), Fadu Girth
(minor, 195 m).

## Zoning and its reasons

"By wet flank and dry spine (the giant turns, so no downwind stays put): racks and pens on the wet flanks, the rich on the
dry spine." The giant zones by height (`ZoneBy.Height`): nothing that smokes or smells stands above a house of high
standing.

- Water uses: none on the water; the pontoon quay is the only meeting with the sea (Waterfront 0% of plots on Per).
- Smoke and smell: the scale-curing racks and goat pens on the wet flanks, below the spine.
- The market: by the blowhole well where the T's arms meet, 100 m from the quay.
- The great building: the brow house on the brow, the best ground in sight of the sea.
- Rich and poor: on Per 58 houses of high standing on the dry spine, 156 middling, 73 low (the flank huts, a quarter)
  down the flanks.
- Sacred ground: the sea-burial stair (proposed: a stair of lashed poles down the flank into the sea, where the riders give
  their dead to the water, never to the hide).
- Gardens: 7.3 ha of free land inside the city on Per, the weed meadow the goats graze.
- Plots by zone on Per: dwelling 98%, market 1%, the rest under 1%.

Quarters on Per: Tosel Well (the market), Ker Pontoon (the harbour), Tamel Flank (the poor), Nir Spine (the high), Kameth
Racks (the works), Halihok Meadow (the fields).

## This city's twist

Nothing is cut and nothing is fixed. The city is a net of ropes laid over a living back; its quay floats; there is no
earthwork (`levels = false`), no shipyard and no dredged harbour. It is the only city whose plan follows a creature.

## From above

Per, seed 1, north up, a column 6 m and a row 12 m. Key: `~` sea, `.` beach (the barnacle shore), `,` gardens and fields
(the weed meadow), `Q` the floating quay, `*` the market, `#` major road, `=` minor street (a girth), `-` lane; plots:
`W` waterfront, `M` market, `C` craft, `G` the great building, `D` dwelling of high standing, `d` dwelling, `p` poor
dwelling. The girths run in rows down the flanks; the `#` line from the quay climbs to the spine walk and the brow house
(`G`).

```
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~............~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~......................~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~.............................~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~.....................................~~~~~...............~~
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~QQ~~~~~~~~~~~.....................,......................................
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~QQ~~~~~~~~.............,,,,,,,,,,,,,,,,,................................
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~QQ~~...............,,,,,,,,,,,,,,,,,,,=,,,............................
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~QQ..............,,,,,,,,,,,,,,,,,,,==pp,==,,,............          ..
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~..##.............,,,,,,,,,,,,,,,,,,==pppp=p,,==,,,,,,,
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~...##..........,,,,,,,,,,,,,,,,,,,==ppp==p,p==ppp=,,,==,
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~.....###.......,,,,,,,,,,,,,,,,,,==pppp=ppp==ppp==ppp==ppp
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~........###.WWWW,,,,,,,,,,,,,,,,,===ddp=dddp=pppp=pppp=p,,p==
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~..............###WWWW,,,,,,,,,,,,,,,,==dddd=dddd=dddp=dppp=pppp==,,
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~...............##******,,,,,,,,,,,,,,,===ddd=dd,d=dddd=dd,d=d,p===,,===
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~..........===.....**********CCC,,,,,,,,==ddd==ddd==ddd==ddd=d=,d===,====,
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~..........===pp..,,**********-CC,,,,,==ppp==dddd=dddd=dddd=dddd==,,===,,===
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~............==ppp,,,,,**********#####,==Mppp==ddd=dddd=ddd==dd,d==,,===,,===,
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~..............==pp,,,,,,,,,******###pp######M#=ddd=dddd=dddd=dddd==,,===,,===,,==
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~..............===ppp,,,,,,,,,,,,,##,###===MM=########d==ddd==DDD===,,===,====,====
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~..............,==ppp,,,,,,,,,,,,,,,###=###M===ddd=d=-########=D====,===,,===,,===,,
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~...............,==ppp,,,,,,,,,,,,,,,,,###,pp##ddd==ddd=dd-==#D#######==,,===,,===,,===
~~~~~~~~~~~~~~~~~~~~~~~~~~~~................==pp,,,,,,,,,,,,,,,,,===##==dd####dd==ddd==D--D==,D##D######,===,,===,
~~~~~~~~~~~~~~~~~~~~~~~~~~~~..............===ppp,,,,,,,,,,,,,,,==ddMM#ddd==d####dddd=D,,D==-,===,D===D#######==,,
~~~~~~~~~~~~~~~~~~~~~~~~~~~..............==ppp.,,,,,,,,,,,,,,==ddd==d###=d,d==###==DDD===,====,====,====D==#D######
~~~~~~~~~~~~~~~~~~~~~~~~~~~.............==ppp,,,,,,,,,,,,,==dddd=dddd=##dd=dddd####===,,===,,===,,===,,===,DD==DDDD######
~~~~~~~~~~~~~~~~~~~~~~~~~~~............==ppp,,,,,,,,,,,,==d,dd=dddd=ddd##=ddd=DDD###DD===,,===,,===,,===,,===,,  DDDDDDD#######
~~~~~~~~~~~~~~~~~~~~~~~~~~~..........===ppp,,,,,,,,,,,==dddd=dddd==ddd=###==DDDD==,###DD,===,,===,-===,,===,,=         DDDD DD#
~~~~~~~~~~~~~~~~~~~~~~~~~~..........==ppp.,,,,,,,,,,==d,dd=dddd=ddd==DDD##DD,===,,===####=D,===,,===,====,====              DD
~~~~~~~~~~~~~~~~~~~~~~~~~...........==pp..,,,,,,,,===dd===dd==ddd==DDD==###===,====,===###===,===,,===,,===-
~~~~~~~~~~~~~~~~~~~~~~~~..................,,,,,==dddd=dddd=dddd=DDDD==DDD##DDD==,,===,,=####===,,===,,===,  --
~~~~~~~~~~~~~~~~~~~~~~~..................,,,,==pddd=dddd=dddd=DDDD=DDD===,##==,,===,,===,,###DD===,,===,,     --
~~~~~~~~~~~~~~~~~~~~~~...................,,==pppp==ddd==ddd=ddDD=DDDD==,,=##DD===,,===,,===,###DD,===,,         --
~~~~~~~~~~~~~~~~~~~~~~..................,==pppp=dddd=ddd==ddd==DDD===,,===,###DD====,====,====####DD,,            ---
~~~~~~~~~~~~~~~~~~~~~.................====,p==ddd=dddd=dddd===DD===,===,,==###,==GGGG,,,===,,===##DD                  --
~~~~~~~~~~~~~~~~~~~~~...............==pppp=pddd==ddd=dddd==,,===,,===,,===,,##GGGGGG,,===,,===,,,###                    --
~~~~~~~~~~~~~~~~~~~~~~.............=p,pp=pppp=dddd=dddd==,,===,,===,,===,,===,,G,,,,===,,===,,,                           -
~~~~~~~~~~~~~~~~~~~~~~.............. p=p,pp=dddd=dddd==,,===,,===,,===,,===,,===,,===,,===,,                               -
~~~~~~~~~~~~~~~~~~~~~~~..............    =ddd===dd===,====,====,====,====,====,====,====,                                   -
~~~~~~~~~~~~~~~~~~~~~~~~..............      =ddd==,,===,,===,,===,,===,,===,,===,,===                                        -
~~~~~~~~~~~~~~~~~~~~~~~~~...............           ==,,===,,===,,===,,===,,===,                                               -
~~~~~~~~~~~~~~~~~~~~~~~~~~...............              =   ==    =   ==                                                        -
~~~~~~~~~~~~~~~~~~~~~~~~~~~...............
~~~~~~~~~~~~~~~~~~~~~~~~~~~~...............
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~...............
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~...............
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~..............
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~...............
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~...............
```
