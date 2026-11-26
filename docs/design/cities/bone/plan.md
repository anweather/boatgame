# The bone city: its plan

Describes: `CityLayouts.Ribs` (the spine-and-ribs layout, `CityLayout.SpineAndRibs`) and its numbers in
`CityLayouts.cs` (`RibEvery` 24 m, `RibCurve` 260, `MostRibs` 40, the road ranks), the theme's `plan`, `majors` and
`zoning` in `CityThemes.cs`, `CityPlan.cs`, and the `city 13 bone` tool's output and picture (kept in
`docs/design/studies/cities-C30/city-seed13-bone.txt`).

## The layout rule

"A spine and its ribs: a spine street along the island's long axis, rib lanes bending back toward the tail, houses
between each pair" (`bone.plan`). The spine runs the island's long axis through the market; its higher end is the
**skull** (the head), its lower end the **tail**. Every 24 m along the spine a rib leaves it on both sides, and each
rib bends back toward the tail as it goes out (its line falls back by the square of its distance out over 260: 10 m
back at 50 m out, 35 m back at 95 m out), so from above the city is the skeleton it stands on. Houses stand along one
side of each rib, so between two ribs there is one row of houses, their backs to the next rib. Near the market (its
radius and half a rib more) no rib is laid: the market is the widest bay.

## Major roads, minor streets and lanes

- **Major roads** (12 m wide, never steeper than 1 in 12): the spine, from the tail through the market to the skull
  (`bone.majors`: "a spine: one street along the island's long axis from the quay end to the skull"); a cross street
  through the market from shore to shore; the main street from the quay to the market; a road on to the great
  building if it stands over 40 m from the skull end; the road out. On seed 13: 5,671 m in 16 pieces, steepest 0.08.
- **Minor streets** (8 m, 1 in 8): the ribs. On seed 13: 5,308 m in 23 pieces, steepest 0.12. A rib may end at the
  water or a cliff and be a dead end longer than 120 m: that is by design.
- **Lanes** (4 m, 1 in 5): the joins between dead ends within 90 m, and footpaths to any plot that fronts no street.
  On seed 13: 2,110 m in 13 pieces, steepest 0.20. Where the ground is steeper a way climbs as steps (the kit's
  vertebra stair up the skull hill).
- No bridges. Terraces 3 m high where the ground is levelled (`bone.terrace`). Every plot fronts a street within
  10 m, lies within 260 m of a major road and 600 m of the market.

## Zoning and its reasons

`bone.zoning`: "by the wind: the try-works downwind at the tail on the wrack, the skull end upwind for the rich".

- **On the water** (within 8 m of the sea): the spine slip, the try-works, the kelp drying racks and the fish
  landing (`BuildingType.water`). The try-works needs the water to wash and the shore to haul up to.
- **Smoke downwind**: the try-works and the oil store smoke and stink (`smoky`), so they go downwind, at the tail
  on the kelp wrack, and no house of high standing lies downwind of them; the noisy and the smoky stand 40 m or more
  from the high houses.
- **The market** where the major roads meet, 30 to 500 m from the quay (seed 13: 448 m, near the far limit).
- **The great building** on the best ground in sight of the sea: the skull, the island's top (seed 13: the rib
  hall at 21 m, sea on 14 of 16 bearings).
- **Rich and poor**: the rich at the skull end, high, dry and upwind (the quarter "Skull"); the poor low and
  downwind at the tail (the quarter "Tail") in kelp huts. Seed 13: 49 houses of high standing, 119 middle, 73 low.
- **Sacred ground**: the bone garden, 25 m clear of any house (seed 13's plan lays none).
- **Gardens and fields**: the free land inside the city (7.1 ha on seed 13), on the kelp wrack (the quarter
  "Wrack").
- **The inn** within 160 m of the quay; the stores between the quay and the market.

Seed 13's quarters: Tava Bay (market), Suhol Quay (harbour), Newa Tail (poor), Perith Skull (high), Salok Try-works
(works), Fane Wrack (fields). Its named streets: Pel Street (major, 48 m), Kevak Spine (major, 284 m), Samuta Road
(major, 514 m).

## This city's twist

The plan is the animal: one long spine and ribs that all bend the same way, toward the tail, as a whale's ribs do.
A visitor can tell which way is up the city without seeing the skull: walk a rib toward the spine and the rib's bend
points you to the tail. No other city has every minor street curved, and curved the same way. Its zoning runs the
same line: high, clean and rich at the head; low, smoking and poor at the tail.

## From above

Seed 13's Mawas, from `docs/design/studies/cities-C30/city-seed13-bone.txt`. North is up, a column is 6 m and a row
12 m. The key: `~` sea, `.` beach, `^` cliff, `,` gardens and fields, `_` pans, `o` caps, `*` market, `Q` quay, `#`
major road, `=` minor street, `-` lane, `:` bridge, `|` the bank; plots by zone: `W` waterfront, `M` market, `C`
craft, `S` store, `G` the great building, `V` civic or sacred, `D` dwelling of high standing, `d` dwelling, `p` poor
dwelling. (Today's tool draws the same city a little differently in its lower rows since the plan was tuned; the
counts above are today's.)

```
~~~~~~~~~~~~~~~~~~...........~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~....... ....~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~.......   .....~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~......ppp p ---.~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~......ppppppp.....~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~.....pppp-pppp....~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~.....pppppppp   ....~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~....ppppppp     .....~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~....ppppppp      .....~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~....pppppp        .....~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~....pppppp         .....~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~.....-pppp          .....~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
.....                .....~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
....                  ....~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
Q.. W                 .....~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
-##Wppp               .....~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
#####pp               ......~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
-######                .....~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
..#######  pp           .....~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
.pp#######ppppp       ,,......~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
.pppp#######pp pp    ,,,,......~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~.
  pp p########pddd  ,,,,,,......~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~...
   p p##########dd ,,,,,,,,,......~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~......
    ppp############,,,,,,,CCdd=....~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~......
     ppp#############,,,,CCCC====....~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~.......
      ppp##############,CCCC======.....~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~.......
       pdd###############,,====,====.....~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~........
        ddd################======,=====.....~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~........
        dddd################=======,==.==......~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~........
          ddd#################==,==,==,==.==......~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~..........,,,,
          dddd##################=========,==.==..=.....~~~~~~~******~~~~~~~~~~~~~~~~~~~~~~~~~~~...........,,,,,,,,,
           dddd###################,==,==,,=dddddd==.===.....**********~~~~~~~~~~~~~~~~~..............,,,,,,,,,,,,,,
            dddd####################=,==dd=ddd=ddd=,,d=.....**********####.,,,...................,,,,,,,,,,,,,,,,,,
             dddd#####################==dddddd=ddd=d,d==,M,,**********......,...........,,,,,,,,,,,,,,,,,,,,,,,,,,,
              dddd######################=dd=ddd=ddd=,dd==#####******,,,,,,,..,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,
               dd,########################,=ddddddd===d####MMM##MMM,,,,,,,....,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,
                ddd#########################=ddd==,####ddd==,,###MMdd,,,,......,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,
                ,ddd##########################d,####ddd=dd,d==,###dddd,,...,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,
                ,,ddd############################dd==,,,==ddd=d=####,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,
                 ,,ddd########################dd=,,,===,,,===dddd###==,,,,,DDD,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,
                  ,,d,#####################d=d,,==########,,,===##ddd=====DDD,,,,,,DDDDDDD,,,,,,,DDDDDD,,,,,DD,,
                  ,,,,=##################=d,,===,#####,###########======,,,=========DD=DDD=======DDDDDD=========
                   ,ddd=##############,dd===,,,=###,,=====,,,======,,,,===================,====================
                    ,dd,d##########,,dd=dddd===,,#####dd,======,,,,=============,,,,,==========================
                     ,ddd=######ddd=d,dd==ddddd===,#####===,,,,===========,,,,===============================
                      dddd###dd==d,,d===,dd==ddddd#####,,,===========,,,,==================================D=
                      ####dd=ddddd=ddddd=d=ddd===#####==========,,,======================================DDD
                         ,dddd=ddddd===dddd===d####=###,,,,,,,,==========================================DD
                           ,d,ddd=ddd,d==d=dd###=====##GGGGGGGGGGGG====================================
                            ,,,dddd==d=,dd####====,,,,,GGGGGGGGGGGG===================================
                              ,,,d,ddd==####=,,,,===============GG================================DD
                                 ,ddd,d###ddd=dd=====================================DDDDDDDDDDD,DDD
                                  ddd##dddddd,d,dddDDDDD,DDDDDDDDDDDDDDD,DDDDDDDDD,DDDDDDDD,D,,
                       d    dddd#######,dd,,,,,,,,,,,DDD,DDDDDDDDDDDDDDDDDDDD,,,,,,,,,,,,,,,
                       d    #d###dddddd  ,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,
                  ddd########d#   d          ,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,                  --
                  ddd##      dd                    ,,,,,,,,,,,,,,,,,,,,,,,,,,,,                       -
                  dddd####                                                                        ---
                                                                                           DD ---
                                                                                          DD-D
                                                                                      DD --
......                                                                               DD -
..........                                                                          DDDD
~~~~...........                                                                    DDD-
~~~~~~~~.............                                                             DDDD

```
