# The town in the caps: its plan

Describes: `CityLayouts.Caps` and the house placing for `CityLayout.CapsAndBridges` in `CityLayouts.cs` (its numbers:
`CapEvery` 52 m, `CapRing` 11 m, `CapLane` 6 m, `CapHigh` 12 m, `MostCaps` 60), the ranks' widths and grades
(`HalfOf`, `GradeOf`), `caps.majors` and `caps.zoning` in `CityThemes.cs`, and the `city 4 caps` output and its picture
in `docs/design/studies/cities-C30/city-seed4-caps.txt`. The reasons for the zoning are the code's rules; the twist's
meaning is proposed.

## The layout rule

The market comes first, near the quay. A ring road is drawn round it, 40 m outside the market. Then the caps: on a grid
52 m apart, each shaken a little from the grid by the seed, kept only where there is land and clear of the ring, up to 60
of them. Each cap is a stem with a ring of houses: a 4 m lane loops round it 6 m out, and up to six houses stand outside
that lane, facing out. From each cap a straight minor street runs in to the ring. Between near caps a rope bridge is
hung 12 m up. The great building, the queen cap hall, stands on the best ground in sight of the sea and a major road runs
to it from the market.

## Major roads, minor streets and lanes

| Rank | Width | Steepest grade | Here | At Vidukin |
|---|---|---|---|---|
| Major | 12 m | 1 in 12 | the main street from the quay to the market and on to the queen cap; the Ring round the market | 1,062 m in 11 pieces |
| Minor | 8 m | 1 in 8 | a straight street from each cap in to the Ring | 4,217 m in 39 pieces |
| Lane | 4 m | 1 in 5 | the loop round each stem, the joins at dead ends | 1,928 m in 47 pieces |
| Bridge | | | rope bridges cap to cap, 12 m up, never touching the ground | 2,001 m |

Where the ground is steeper than a rank allows, the way climbs as steps. Only the main street from the landing is cut
into the island; the rest is laid on the ground at its graded line.

## Zoning and its reasons

- **By the wind** (`caps.zoning`): the dye house downwind in the low roots (it is smoky); the rich upwind in the high caps.
  No house of high standing lies downwind of anything smoky, and the noisy (the spore mill) and the smoky stand 40 m or
  more from the high houses.
- **The water's uses on the water:** the fish landing within 8 m of the sea.
- **The market** where the major roads meet, 30 to 500 m from the quay (122 m at Vidukin), the stores between quay and market.
- **The great building** on the best ground in sight of the sea: at Vidukin 29 m up, open sea on 16 of 16 bearings.
- **Sacred ground** 25 m clear of any house: the rot garden.
- **The inn** within 160 m of the quay.
- **Rich and poor:** a quarter of the houses poor, low and downwind (the root huts in the Low Roots), a fifth high, dry and
  upwind (the Caps). At Vidukin 33 high, 84 middle, 41 low.
- **Quarters** (`caps.quarterWords`; at Vidukin): Nekis Spore Market, Lolo Quay, Sume Low Roots (the poor), Takir Caps (the
  high), Fahorik Dye Works (the works), Kewath Gardens (the fields).

## This city's twist

It is the only plan with a second street network in the air: 2 km of bridges at Vidukin over 7 km of streets on the ground.
High and low are literal (proposed): the rich cross the town by the bridges without coming down, the poor walk the lanes
under them. And it is the only plan built round many centres, one at each stem, rather than one street or one shape.

## From above

Vidukin, seed 4, from the study (north up, a column 6 m and a row 12 m). The key: `~` sea, `.` beach, `^` cliff, `,` gardens
and fields, `_` pans, `o` caps, `*` market, `Q` quay, `#` major road, `=` minor street, `-` lane, `:` bridge, `|` the bank;
plots by zone: `W` waterfront, `M` market, `C` craft, `S` store, `G` the great building, `V` civic or sacred, `D` dwelling of
high standing, `d` dwelling, `p` poor dwelling. The quay is at the bottom, the market's `*` in the middle with the Ring's `#`
round it, the queen cap hall's `G` above, the rot garden's `V` near the top, the poor `p` low on the west (downwind), the high
`D` to the east; the `:` runs are the bridges seen from above. (The sea rows below the quay are cut.)

```
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~.
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~   ..
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~.........       .....
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~..................
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~.............
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~....
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~^^^^^^~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~^^                         ^^~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~^     ,,,,,dd,,,,,,,DD,,,,,,,,,^~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~^ dd,d,,d,,ddddd,,VVVV,DDDDD,,,,DD,,^~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~^,,,,,-=ddd::ddd--VVVVVVV--d:::,,,DDDD,,--~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~^,,,,,,,,,=d,dd,,,dd=,VVVVV,==,d,,DDD=-,D,,==-^^~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~^,,,,,,,,,,ddddd,,,dd=dd,,,,,==,,,,DDD=,,,DDDDDD,,,.~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~^,dddd,,d,,,ddd==,,,,,,=ddd,,DD==,,,,,,=DDD,==DDD,,,...~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~^,,dd-=ddd::::--==d,,,dd===,,,,,==,,,,,==DD,==DD,,,d,....~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~^,,,,,dd=ddddddd====,:---,==,,,,-==-:::,==---=DD-:ddd,,....~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~^,ddd,,,:,==ddd,,dd===DDD=,==,,,,,==,,,,==,====,===ddd,,,...~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~~~~~~~~~~~~~#####ddd,dddd,===,,,:,====,D====DDDDD==,,,,======,===:,,,,,,.....~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~~~~~~~~~~~~^,,###dd####-=dd:==,---,====DD=,=DDDDD=DDD,==========--ddd,,,,,....^~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~~~~~~~~~~~~ppp-==dddd##,==ddd=====,,====-====,,DD=DDD,======,==,==dd,,,,,,,...^^~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~~~~~~~~~~~~^,,dd,===###,,,===,======,=========ddd=ddd======,==,=Dddd,,,,,,,,,,^,^~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~~~~~~~~~~~~~^,:,,,dd####,,,,==,,====DDD=======ddd=ddd=====,=====,Ddd,,,,,,,,,^^,^~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~:,,,,,,pp####,,,===,=====,=======CCC==,===========,,,dd,,,,,dd,,^,,,~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~~~~~~~~~~~~~o-dd,dd,,,,-###=,,,===,====,======ddd==-=========::::==-::ddddddd^,,,^~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~~~~~~~~~~~~~pppp=d=ppppp=##====-===============,==,,========,,DD==,,dddd==-d,^,,,^~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~~~~~~~~~~~~^ppppp,pp=pp:,###==================GGGGGG======DDD===,,,,===ddd,dd,,,,^~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~~~~~~~~~~~~~,,,,,pp,pp====###,================GGGGGG###==DDD==,,,====dddd:,,,,,,,^~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~~~~~~~~~~~~~^,,,,,,,pp-==,=##============####==,,,,######===,,====,,ddddddd,,,,,,^~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~~~~~~~~~~~~~---pp:ppp,pp,==###=========####=,,,D,,###,=####======--::dd===-,,,,,^~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~~~~~~~~~~~~~--=p====p===,,,,###======####,,M,,,,,D#MMM,,,####==,====dd=,dd:,,,,,^~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~~~~~~~~~~~~~^,pppppp,p,======##############MM#******,,,,,,###====d,,,dd,,,:,,,,^~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~~~~~~~~~~~~~^,:pppp,,,p-==========######MMMM**********,,,,,###,,:,,dddddddd:,,^~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~~~~~~~~~~~~~^pppppp=pp===========######,MMMM**********,,,,,========dddddddd--^~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~^--=p,pppppppp,,,,:,###########**********,,,,,###,,:ddddddd====-~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~.,,p:ppp,:,,pCC,,::=######dd,,,,******,,,,,,###,,dddddddd:..,~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~,,,,:,ppppp=======,######,,,,,,,,,,,,,,,,####===d=ddd,,...~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~.,,--=====,,pp-=p,#######,,,,,,,,,,,,###ddd,dddpddd,....~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~..-.,.,,,,,,pppp,###,######,,=,######,,,,,,,pp,,,,...~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~,.....,,,,,,,,,,,#############pppp,,,,,,,,,,,,....~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~.......,,,,,,,,,,,######,==pppp,,,,,,,,,,......~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~.......,,,,,WWW#####---p,,,,,,,,,,......~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~...........####...................~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~........QQQ...............~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~Q~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~Q~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
```
