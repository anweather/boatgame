# The chalk city: its plan

Describes: `CityLayouts.Chalk` (the `StreetAndPlots` layout) and the rules every plan keeps in `CityLayouts.cs`
(`MajorHalf`, `PlotFront`, `PlotDeep`, `CrossEvery` and the zoning numbers), `CityPlan.cs`, the `city 1 3` tool's run for
Rik, and the picture in `docs/design/studies/cities-C30/city-seed1-3-chalk.txt`.

## The layout rule

One street and its plots (`chalk.plan`): "narrow plots square to the main street and the cross street, back lanes
behind, a bank round it with gates". The main street climbs from the quay to the market and on to the wool hall. At the
market the cross street runs both ways along the hill, turned (within 36 degrees either side of square to the main
street) to whichever way gives the longest run over land. Off both, every 90 m (`CrossEvery`), side streets run square
out to the city's edge. Every plot is 9 m wide and 26 m deep (`PlotFront`, `PlotDeep`), its short side on the street; a
back lane runs behind each row of plots. Round the whole, the bank, with gates where the roads go out.

## Major roads, minor streets and lanes

| Rank | Here | Width | Steepest (the rule) | Rik, seed 1 |
|---|---|---|---|---|
| major | a cross: the main street from the quay through the market up to the wool hall, and the cross street | 12 m | 1 in 12 | 1,334 m in 5 pieces, steepest 0.08 |
| minor | side streets every 90 m off the majors | 8 m | 1 in 8 | 2,148 m in 12 pieces, steepest 0.12 |
| lane | the back lanes behind the plots, joins at dead ends | 4 m | 1 in 5 | 5,265 m in 32 pieces, steepest 0.20 |

Where the ground is steeper than a rank allows the way climbs as steps. Only the main street from the landing is cut
into the ground; the rest are laid at the heights of their graded line. Every plot fronts a street within 10 m, lies
within 260 m of a major road and 600 m of the market; no dead end is over 120 m. Rik's named streets: Pomu Riwak Street
(62 m), Vir Street (101 m), Wogo Street (293 m), Monol Road (407 m), all majors.

## Zoning and its reasons

The chalk city zones by the wind (`ZoneBy.Wind`; the plan's `wind` is the weather's side). The `city` tool for Rik:
"the tannery and tar sheds downwind along the shore, the rich upwind on the hill".

- **On the water** (within 8 m of the sea): the shipyard slip, which may stand into the shallows to 2 m, and the fish
  landing. A ship is launched straight off the slip and the catch is landed where it is sold.
- **Downwind:** the tannery and the tar sheds (smoky), so their stink blows out to sea and off the houses. No house of
  high standing lies downwind of them, and the noisy and smoky are 40 m or more from the high houses.
- **The market** where the major roads meet, 100 m from the quay at Rik (30 to 500 m by the rule); the stores (the
  warehouses) between the quay and the market, so goods go up the street a short way.
- **The great building** on the best ground in sight of the sea: Rik's wool hall at 48 m up, the sea on 6 of 16
  bearings.
- **The inn** within 160 m of the quay. **The smith** by water; **the miller** on the summit, where the wind is; **the
  weaver** facing north, for the loom hall's even light.
- **Rich and poor:** a fifth of the houses high, dry and upwind; the poorest quarter low and downwind. Rik's dwellings:
  26 high, 57 middle, 42 low.
- **Sacred ground:** the burial ground, 25 m clear of any house.
- **Gardens and fields:** inside the bank, 14.0 ha at Rik; the tithe barn and the windmills beyond the houses.

Rik's quarters, named and never signed: Tavar Market (the market), Poriduth Quay (the harbour), Salirik Rows (the poor),
Lomunos Hill (the high), Sudur Yards (the works), Towan Fields (the fields). The theme's words for its quarters are
Market, Quay, Rows, Hill, Yards and Fields.

## This city's twist

It is the one plan that is a street before it is anything else: every other city follows a ground (a contour, a dike, a
rib, a girth, a cliff, a cap, a tide, a raft). Here the plots are what is laid, square and even, with a back lane
behind every row. The bank and its gates are its own too: of the nine layouts only the chalk city's lays a bank
(`plan.bank`, in `CityLayouts.Chalk`), so it is the one city with a wall round it and its name over its gates.

## From above

Seed 1's Rik, from the study (the city 600 m across, the sea to the east and south):

```
from above, north up, a column 6 m and a row 12 m: ~ sea, . beach, ^ cliff, , gardens and fields, _ pans, o caps, * market, Q quay, # major road, = minor street, - lane, : bridge, | the bank;
plots by zone: W waterfront, M market, C craft, S store, G the great building, V civic or sacred, D dwelling of high standing, d dwelling, p poor dwelling
                                                                                                                                 .






-                                                       d |||||||||==||
-                                                 ===|ddd,d,,,,,,,==d,,,,==dddd
-                                            ,||,,,,==d,dd,dd,,,,==d,dddd,=dddd,,||,,
-                                        ,,|,,,,,,,,,,===dd,ddd,==d,dddd,,d=,,,,,,,,,||,,
-                                     ,,|,,,,,,,,,,,,,,,==ddd,,===,ddddddd==dddddd,,,,,,||==
--                                 ,,||,,,,,,,,,,,,,,,,ddd===dd==,,,,,,,dddd=,DD,,,,,,DDDDD==,,  D
 --                              ,,|,,,,,,,,,,,,,,,,,,,dd,,,===ddd,,,,,,,,,==,,,,,,,,,DDDDDD=DDDD
  --                          ,,,|,,,,,,,,,,,,,,,,,,,,,,,dddd====,dd,,,,,,,,==,,,,,,,,,D,DDDD==||,,,
   -                       ==,,|,,,,,,,,,,,,,,,,,,,,,,,,,,,===,,===,,ddd,,,,=DDDD,,,,,,,,,,,,,==,|DDD,
   -                    pppp==|,,,,,,,,,,,,,,,,,,,,,,,,,,,==ddd,,,==dd,,,DDDD=DDDD,,,,,,,,,,,,,=DD,|,,,
  -  ---------           pppp==,,,,,p,,,,,,,,,,,,,,,ddd,,==ddd,dd,,,d==,,,DD,==,,,,,,,,,,,,,,,,,==DDDDDDD
 --                     ,,pppp==pppppp,,,,,,,,,,,,,ddd,dd=ddd,dd,,ddd,==DD,DD==,,,,,,,,,,^,,,,,,,=D,,DD,DDD          ####
-                     ,,,|,,pppppppppp,,,,,,,,,,,,ddd,dd==,,,,,,,dd,,DDD==D,,==,,,,,,,,,,,,,,,,,,,==,,,DD-,,     #######
                     ,,,|,,pp,,,=p,,,,,,,,,,,,,,,,,,,dd=d,,,,,,,,,,DDD,,,,===,=DDDDDD,,,,,,,,,,DDDD==,,-----, ########
                    ,,,|,,,,,,,,,==,,,,,,,,,,,,,,,,,,,=d,dddd,,,,,,,,,,,,DDD====,,,,DD,,,,,,,,,,DDDD==--,,|#########
                   ,,,|,,,,,,,,,,,==dddd,,,,,,,,,,,,,==,dddd,,,,,,,,,,,DDDDD,,===,,,DDD,,,,,,DDD,---,==,,,########          ^^
                  ,,,|,,,,,,,,,,ddddddddd,,,,,,,d,,,==,,,,,,,,,,,,,,,,,,,,,DD,,====DDDD,,,,,,,,D-,,,,,==#######,         ^^^
                  ,,|,,,,,,,,,,ddddddddddG,,,,,,,dddddd,,,,dd,,,,,D,,,,,,,,,DDD==,===---,,,,,--,,^,,,######,,|,,     ^^^^
                 ,,|,,,,,,,,,,,,,VVVV=d,GGGGG,,,,,==--d,,,dd,,,,,,DDD,,,---,,,DD==^^===,-----^,^,^,####,==,,,,|,-^^^^          ^^~
                ,,,|,,,,,,,,,,,,VVVVVV==,,GGGGGG,==dd,,--dd,,CCCCCC,DD-,,,,,,^^^####^^===,-,,,,^,####^,,^==^---|^,         ^^^~~~~
                ,,|,,,,,,,,,,,,,VVVVVV,==,,,,GGG##dd,,,dd,,--CCCCCCD,,,,,^^^##########--===-,^#####,,,,,--==,,,|,,     ^^^~~~~~~~~
                ,,|,,,,,,,,,,,,,,,,,,,,,=dddd,,==#####dd,,MM,,-----DDD^^######ppp==,###,,,=#####^,,,,,--,,,==,,,|, ^^~~~~~~~~~~~~~
               ,,|,,,,,,,,,,,,,,,,,,,,CCCC=,,,==,,,,####MMMMM,,,----,^####,ppp,,-==,,########==,,,,,--,,,,,,==,^|~~~~~~~~~~~~~~~~~
               ,,|,,,,,,,,,,,,,,,,,,CCCCddd=,==-,,,,,,ddd####,******^###,,pppppp-==,,,#####,^,===---,,,,,,,,^==~~~~~~~~~~~~~~~~~~~
               ,|,,,,,,,,,,,,,,,,,,,CC,d,,,==dd,---,,dd,MM,#**********#,--p,---,,,=pp,,--,,,,,-d===,,,,,,.~~~~~~~~~~~~~~~~~~~~~~~~
               ,|,,,,,,,,,,,,,,,,,,,,,,,,,,===,dddd,---,M,MM**********,,,p------WWWWpppp-,,---,ddd==,.~~~~~~~~~~~~~~~~~~~~~~~~~~~~
               ,|,,,,,,,,,,dd,,,,,,,,,,,,,==,==,,dddd,MM-MM#**********#,pp,SSS,,,WWWWWW---,...^.~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
              ===,,,,,,,,,,dd,,,,,,,d,dddd=,,,=ddddd,ddMMMM###******,######,SSS,,,,,WWW~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
            ppp,==ppp,,,,,,dd,,,,,,,,dddd=,,,dddddd,dddddd###,,,^-,,SSS,pp#####,,.~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
           p    |==,pp,,--------,,,,,,,==,,,d,,,==,,,dddd###,,,^-,--SSSpp,WW-#QQQ~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
               pppp==p--,p,,,,,,,,,,,,==d,,,,,,,,==ddd,####,,,^-^,,,pppp,WW-,.~~~~QQ~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
              pppppp==ppp,,,,,,,,###,==,,dd,,,ddddd=,d###^,^,^-,,,,pp,ppppp,.~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
               pp|--,==,,##############################^,,,,--,,,,pp,ppppWWWW~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
                 -|,,,#####,,,p,,,,===,##pp########,==,,,,^--,,,,,,,,,ppp,,~W~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
                  |,######,ppp-pppp=ppp,,pp,,dd,,,,,,==,---,^,,,,,,,,,,,,,.~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
                   #####,pp,,----===--ppp,,,,dd,,,,---==,,^ppp,,,,,,,,,,,~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
                  ##ppppp,===,pp==pppp,pp,p,,,,,,,,,^,,=ppp,^,,,,,^,,,^^~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
                  ## |pppp,==pp==pppp,ppp,p,,,,,,,,,,,,,==^^,,,,,,,^,^~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
                  ##ppp,,ppp,===p,,,,p,pp,,,,,,,,^,,^,,,^==,ddddd,,^^~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
                ####   |pppppp==,pp,,,,,,,,,,,,,,,,,,,^^,,=ddddddd^~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
              ####      ||ppp====ppp,,,,,,,,,,,^,,,,^,,^dddddd,^~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
          ######          |===,,===,,,,,,,,,,,,,,,^,,,,,,,,,==~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
        #####              ==,,,,,==,,,p,,,,,^,^,,,,,,,,,,^^~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
                              ||,,,p=ppp,,^,^^,,,,,,,,,,^^~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
                                ppp,===,^^^dd,,,,,,,,,^~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
                                   ,||==ddd,,,,,,,,^^~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
                                      ,==,,,,,,^^~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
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
