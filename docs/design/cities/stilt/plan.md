# The stilt city: its plan

Describes: `CityLayouts.Stilts` and the rules every plan keeps in `CityLayouts.cs` (`RingEvery` 34 m, `SpokeDegrees` 28,
`HalfOf`, `GradeOf`), `CityPlan.cs` (`wet`, `WetLowest` 0.45 m), `stilt.majors` and `stilt.zoning` in `CityThemes.cs`,
the `city 5 stilt` tool's counts and its picture in `docs/design/studies/cities-C30/city-seed5-stilt.txt`.

## The layout rule

Rings and spokes over the swamp. A hub is set 10 m inland of the quay. From it, boardwalk spokes fan inland every 28
degrees, from 80 degrees on one side of straight inland to 80 on the other, each out to 1.6 times the city's radius. Round
the same hub, boardwalk rings are laid every 34 m outward, each an arc of 200 degrees. The main way runs from the market to
the tide temple. Houses stand on stilts along the rings, with the channels between the rings left as water and mud. A plot
may stand on ground as low as 0.45 m above the sea (`WetLowest`), lower than any other city's 0.6 m, so long as no more
than half of it is under the plot line.

## Major roads, minor streets and lanes

Every way here is a boardwalk (`CityStreetKind.Walkway`), laid on the mud at its graded heights, never cut in.

| Rank | Here | Width | Steepest | On Kes, seed 5 |
|---|---|---|---|---|
| major | the spokes (the fan) and the way from the market to the tide temple | 12 m | 1 in 12 | 2,343 m in 10 pieces |
| minor | the rings, every 34 m | 8 m | 1 in 8 | 5,322 m in 13 pieces |
| lane | the joins at dead ends and the paths to plots that front none | 4 m | 1 in 5 | 722 m in 7 pieces |

Kes has no bridge (0 m). Its named ways are Nine Tagol Street (63 m) and Sanek Road (380 m), both major.

## Zoning and its reasons

The theme's zoning: "by the wind and the tide: smokehouses and the bark tannery downwind on the outer ring, the rich upwind
on the inner". With every city's rules:

- **On the water:** the canoe yards and the fish landing within 8 m of the sea.
- **Smoke downwind:** the smokehouse and the bark tannery downwind, on the outer ring, no house of high standing downwind
  of them, and the noisy and the smoky 40 m or more from the high houses.
- **The market** where the major ways meet, 30 to 500 m from the quay (100 m on Kes); the stores between the quay and the
  market.
- **The great building** on the best ground in sight of the sea: on Kes the tide temple stands 33 m up and sees the sea on
  all 16 bearings.
- **Rich and poor:** the rich on the inner rings upwind, nearest the market and the quay; the poor, a quarter of the
  houses, low and downwind on the outer ring, in raft huts. Kes: 41 houses of high standing, 108 middle, 51 low.
- **Sacred ground** (the burial island) 25 m clear of any house.
- **Gardens:** whatever land inside the city is left (9.5 ha on Kes).
- **The inn** within 160 m of the quay.

Quarters are named and carry no sign; people say them. Kes's: Keki Water Market (the market), Poho Quay (the harbour),
Salith Outer Ring (the poor), Mahor Inner Ring (the rich), Per Canoe Yards (the works), Pomuk Gardens (the fields).

## This city's twist

Its streets are all boardwalk and its rings are measured from the water, not the land: the city is laid round its quay
like ripples round a dropped stone, and the ground between the rings is left wet on purpose. Proposed (it needs a tide the
game does not have): at high water the channels between the rings are canoe lanes, at low water mud.

## From above

Kes, seed 5, north up, a column 6 m and a row 12 m.

Key: `~` sea, `.` beach, `^` cliff, `,` gardens and fields, `_` pans, `o` caps, `*` market, `Q` quay, `#` major road,
`=` minor street, `-` lane, `:` bridge, `|` the bank. Plots by zone: `W` waterfront, `M` market, `C` craft, `S` store,
`G` the great building, `V` civic or sacred, `D` dwelling of high standing, `d` dwelling, `p` poor dwelling.

```
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~......~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~.^   ............~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~^^^^           .................~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
                   .....................~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
                       ...............................~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
                           ........-....................   .~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
                               ...--..................         .~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
                                 .--..............===,,,,,,,,,=,,,.~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
                  ppp  p              .........====,,,,,,,=====,,...~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
                ##ppp#pppppp            ###pp===.,,,,,====,,,,,,.....~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
                pppppp###ppppppp      ,,,pp##=ppp,,====,,,,,,,===.....~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
               pp pppp ppp###ppppp ,,,,,p==###ppp===,,,,,,=====.......~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
                       ppp p#####=,ppp,===pp,p###=,pp,,====,,,,,......~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
                             dd####ppp==p,,,p==###ppp===,,,,,,,====....~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
                            ,===dddd###pppp===pppp###ppp,,,,====,,.....~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
                           ,===,,dd==,d#####ppppp==####,,===,,,,,,,.==..~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
                         ,,===,,,,==,dd,=#####p===d,,p###=pp,,,,====.....~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
        --              ,,===,,,,==,,,,==,,ddd##dd,dp==###ppp====,,,.......~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
       --             d,d===,,,,==,,,,==,,,d===###d===pppp###=,,CC,,====.....~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
       -            ###dd==dddd==,,,,==,,,,===,,dd###,,pp==###ppCC==pp,pp==....~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
      -             dddd#####d#=dddd==,,,,===,,,,==##dd===pppp###=ppppp,p=====..~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    --             ,--d===ddd########=dddd==d,,,==,,###=,,,p,==####pp=p=p===....~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
   --             --,,,==,,dd==,,dd########dddd==dd,,###,,,===,ddd###=,p,p===..~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
                 ==,,,,==,,,===,,d==dddd=#d######ddd==##dd===ddddd=##pp,pp,==.~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
                ===,,,==,,,,==,,,,==,,,===d,,==dd##########=dddd==,,S##pWWWWWW~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
            --- ==,,,,==,,,,==,,,===,,,==,,,,==d,dd==dd#####ddd==SSSSS####,...~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
                ==,,,,==,,,===,,,==,,,,==,,,,==,,,==,d,d=####d######==,dd###==.~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
                ==,,,,==,,,==,,,,==,,,,==,,,==,,,,==,,,,==##d==dddd###########..~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
               ,==,,,===,,,==,,,,==,,,===,,,==,,,,==,,,===,###=Mdd,==,d#########QQ~QQQ~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
               ,==,,,===,,,==,,,,=,,,,===,,,==,,,,==dddd==MM##******############QQ~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
               ,==,,,,==,,,==,,,,,,,,,,==,ddd=,,,d==,ddd####**********#########WW...~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
               ,==,,,,==,,,==GGGGGD#########################**********,########===WWWW.~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
               ,==DD,D==DDDD==,,##D#########d##dd,,==,,,,==,**********#dd,dd#dd,,,WW,,,...~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
               dd==D#DD#########D####,DD==d,d===d,,==,,,,==MM,******##,===###dddd,,,,,,,,,...~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
               ######D###DDD==DDDD==,,,,==,,,,==,,,,==,,,,===MM####=SSSSS###==dd===,,,,,,,,,...~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
                D==DDDD==DDD,==,,,,==,,,,==,,,,==,,,,==,d,dd####ddd===,S##ddddddd,,,,,,,........~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
                D,==,,,===,,,===,,,===,,,===,,,===,,,,==,dd###==dddddd=###dddddddddd,,,,,........~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
                ,,==,,,,==,,,,==,,,,==,,,,===,,,,==dddd####dddd==dddddd#dd=d=======d=,,,........~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
                 ,,==,,,,==,,,,==,,,,==,,,,===,,,D==,d##d===d,,,,====##ddd,ddddddd,d,,,.......~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
                  ,===,,,===,,,,==,,,,==,,,,===DDDD###ddddd===,,,,ddd##===ddd,,,,,,,==.......~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
                  ,,==,,,,===,,,===,,,,==,,,DD==D##DD===,,,,,===,ddd##ddd============......~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
                   ,,==,,,,===,,,,==,,,,===DD#####DDDD,===,,,,,,===###dd,,,,,,,,,,,,......~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
                    ,,==,,,,===,,,,==,DD,=####DDD===,,,,,===,,,ddd###======,,,,,,,,=====..~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
                     ,,==,,,,===,,,,===,D###==DD,,,===,,,,,=====dd#dddd,,,==========......~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
                      ,,==,,,,===D,DD####DDDD===,,,,,===,,,,,dd=###=,d,,,,,,,,,,,,,......~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
.                       ,===,,,D==DD##D===D,,,,===,,,,,====,dddd#dd=====================~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
..                       ,===DDDD####,,DD===,,,,,===,,,,,,====##ddd,,,,,,,,,======....~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
...                       DD==D##DD===,,,,,===,,,,,====,,,,DDD##====,,,,,,,,........~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
....                       #####,DDD,===,,,,,===,,,,,,====,,###,dd,==============.~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
......                       DD===,,,,,===,,,,,====,,,,,,D=####,d,,,,,,,,........~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
........                         ===,,,,,===,,,,,,====,,DDD##D======,,,,,......~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
...........                       ====,,,,,===,,,,,,,====,##DD,,,,,,=========.~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
............                         =,,,,,,,,===,,,,,DDD###==,,,,,,,,,,,..~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
...........                              ,,,,,,,,====DDDD#DD,========,,^~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
..........                                   ,,,,,,,===###,,,,,,,,,,===~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
.........                                          ,,,###=====,,,,,,,~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
................                                       #      ===  ^~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~.................                                        ^^^^^^^~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~.................                                .~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~.........                            .~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~~.............                   .~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~~~~................            ..~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~~~~~~......~~~~~~........    ..~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~.....~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

```

[Back to the stilt city](README.md).
