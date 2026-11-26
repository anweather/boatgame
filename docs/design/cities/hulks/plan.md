# The city of lashed hulks: its plan

Describes: `CityLayouts.cs` (`Hulks`, the afloat branches of the market, the waterfront and the furniture; `HulkMarket`
18 m, `HulkRingClear` 12 m, `HullRow` 74 m, `MooringEvery` 20 m, `HulkOuter` 0.5), `CityPlan.cs` (`CityPlans`: `Across`
600 m, `BerthDepth`, `Freeboard`, `DeckAt`), `hulks.plan`, `majors` and `zoning` in `CityThemes.cs`, the `city 1 4`
tool, and the text picture in `docs/design/studies/cities-C30/city-seed1-4-hulks.txt`.

## The layout rule

A packing of hulls round a moored flagship, bows to the prevailing swell (`hulks.plan`). The plan finds deep water off
the island's landing: the market (and the flagship) is set out to sea from the quay, on water at least 4 m deep, and
every plot is on water at least 1.2 m deep (`BerthDepth`); no plot is on land, the only city where that is so. The city
is 600 m across like every city (the code's 3.1 minutes at the walking pace of 3.2 m/s; the owner's ruling is about
eight minutes end to end: an open question for every city). Nothing is cut or levelled; every street is a plank walkway
at the deck height (`Freeboard`, 1.5 m over the sea).

## Major roads, minor streets and lanes

The widths and grades are every city's (`RoadRank`): major roads 12 m wide at 1 in 12, minor streets 8 m at 1 in 8,
lanes 4 m at 1 in 5. Here they are all planks.

- **Majors** (`hulks.majors`): a ring. The gangway from the landing out to the flagship (Nerir Hakirur Gangway, 34 m in
  Magoth), and the ring of plank round her, 12 m clear of her side (Kakil Ring, 198 m). In Magoth the majors are 256 m in
  all, 3 pieces.
- **Minors**: straight plank streets across the wind between the rows of hulls, one every 74 m (`HullRow`) out to the
  city's edge, so the hulls lie in rows bow to the swell; and four more from the ring outward at the diagonals (45, 135,
  225 and 315 degrees). Magoth: 2,982 m in 15 pieces.
- **Lanes**: the joins at dead ends and the short walks to any hull that fronts no street. Magoth: 2,086 m in 10 pieces.
- **Ladders**: one from every hull's street front down into it (184 in Magoth).
- Mooring piles stand every 20 m along the majors.

## Zoning and its reasons

By the wind and the fire (`hulks.zoning`):

- **Fire downwind and outward.** The tar boilers and smokehouses on the outermost hulls downwind, at half the city's
  radius out or more (`HulkOuter`), where a burning hull can be cut loose and drift clear.
- **The market on the flagship's deck**, the middle of everything, within 18 m of her.
- **Rich and poor.** The rich in the high sterns upwind (37 houses of high standing in Magoth); the poor in the
  half-sunk hulls downwind, low in the water (46 in Magoth, a quarter of the houses), in the smoke's way.
- **The water uses** (the fish landing, the breaking yard) at the edge, touching open water; the breaking yard where new
  wrecks can be warped in.
- **The inn** within 160 m of the quay; **the drowned bell**, the sacred place, 25 m clear of any house.
- **Gardens**: none afloat. Magoth's 9.7 ha of free land are the island's own fields behind the landing.

Magoth's plots by zone: waterfront 1%, market 2%, craft 1%, dwelling 96%, civic 1%, store and garden 0%.

## This city's twist

It floats. No other plan is laid on the sea: the quay is its own outer hulls with a pontoon out to the ship's depth (36 m
in Magoth), every berth rides the sea's height (`DeckAt`: the sea's height at the berth plus 1.5 m, or 0.45 m for a
half-sunk hull), so its streets rise and fall with the swell, and the city's edge grows when a wreck is brought in.

## From above

Seed 1's Magoth (`city 1 4`, the study's picture), north up, a column 6 m and a row 12 m. The island is to the west;
the hulks lie off its eastern shore.

Key: `~` sea, `.` beach, `^` cliff, `,` gardens and fields, `_` pans, `o` caps, `*` market, `Q` quay, `#` major road,
`=` minor street, `-` lane, `:` bridge, `|` the bank. Plots by zone: `W` waterfront, `M` market, `C` craft, `S` store,
`G` the great building, `V` civic or sacred, `D` dwelling of high standing, `d` dwelling, `p` poor dwelling.

```
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~==~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
^^^~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~==~~~~~pppppp===pppppdddd~~==~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    ^^~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~pp~~~~==~~~~~~pppp~p=p~~~~~ppp~ddd=dd~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
       ^^~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~p~ppppp==~~~~~ppp~ppp=~ppppppp~ppp=~~dddddd~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
  ---     ^~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~p~ppppp==~~~~~ppp~ppppppp~~dd~pppp=dd~~~~d~ddddddd~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
      ---   ^^~~~~~~~~~~~~~~~~~~~~==~~~~~~ppppp~==~~~~~pp~ppppppp~ppd~ddddd=dd~dddddddddddd~dddd~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
          ---  ^~~~~~~~~~~~~~~~~~===~~~~~ppppp~==~~~~~p~ppppp=pp~ppp~ddddd=d~dddddddddd=d~dddddd~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
              -- ^~~~~~~~~~~~~~~===~~~~~pppp~pp=~~~~~p~ppppp=p~ppppppp~~~==dddddddddd~d=dddddd~ddd~==~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
                   ^^~~~~~~~~~====~~~~~ppp~ppp=~~~~~~ppppp===pppppp~~pppp=dddddddddd~d=ddddd~d~~~dd==~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
                      ^~~~~~~~~====~~~ppp~ppp=~~~~~~ppppp~==ppppppppp~~=ddddd~dddd~dd=dddd~dd~~=====~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
                        ^~~~~~==~====~p~pppp==~~~~~pppp~p=ppppp~ddd~ppp=dddd~ddd~ddd=d~~~~dd~======~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
                        ,,,~~==~~~~===ppppp=pppp~~ppp~pppppppp~pp~dddd=ddd~ddd~dddd=d~ddddd====~==~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
                      ,,,,,,,.~~~~~~~~~~~==ppp~ppppp~ppppppp~ppp~pppp=dd~dddd~ddddd=ddddd====~~===~~~~~d~~~~~~~~~~~~~~~~~~~~~~~~~~
                     ,,,,,,,,.....~~~~~~==pp~ppppp~pppp=pp~ppp~ppppp=dd~ddddddddd==~~~~====~~~===~~~~~~ddddd==~~~~~~~~~~~~~~~~~~~~
                    ,,,,,,,,,,,,,.......~~~~ppp~~ppppp=pp~pppdddddd=d~dddddddddd==~~~====~~~~~==~~~~~dddddd==~~~~~~~~~~~~~~~~~~~~~
                   ,,,,,,,,,,,,,,,,,,,.......~~~CCC~===~ppppddddd~d=dddddddddd~d==~====~~~~~~~~~~~~~DDDDD~d=~~~~~~~~~~~~~~~~~~~~~~
                  ,,,,,,,,,,,,,,,,,,,,,,,,,.....~~C==ppppp~pppp~dddddddddddd~dd======~~~~~~~~~~~~~~dddd~DD=DDDDD~~~~~~~~~~~~~~~~~~
                  ,,,,,,,,,,,,,,,,,,,,,,,,,,,,....~==~~~~ppppp~pp=dd~~~dddd~dd=====~~~~~~~~~~~~~~~DDDD~dd=DDDD~DD~~~~~~~~~~~~~~~~~
                 ,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,...~~~~~ppp~~ppp=~~dddddd~ddd====~~~d~~~~~==dd~~~~dd~DDD=DDD~DD~~~~~~~~~~~~~~~~~~~
                ,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,...==ppp~~~~~===MMM~M~~ddd===ddd~~d~ddddd=d~ddddd~dddd=DDD~DDD~~~~~~~~~~~~~~~~~~~
                ,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,..~===ppppp===~MM~MMM~~=d=dd~~dddddddd===dddddd~dddddDD~DDDD~~~~~~~~~~~~~~~~~~~~
                ,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,..~~====~p==~~MMMMM~=====~dddddddddd===ddddddddd~~=D~DDDDD~~~~~~~~~~~~~~~~~~~~~
               ,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,..~~~~===########M#=====~ddddddddd~d=ddddd~dDD~ddd=~DDDDD~~~~~==~~~~~~~~~~~~~~~
               ,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,.~~~~~~###GGG~~~###~==ddddd~ddd~dddddddd~ddd~DDD=DDDDD~~~~~~~==~~~~~~~~~~~~~~~
               ,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,..~~~~###~GGGG*~~###=ddd~~~ddd~ddddddd~dd~~dddd=DDDDD~D~~~~~==~~~~~~~~~~~~~~~~
               ,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,..~~~###~~*GGGG*~~###~~ddddd~ddddd~~~dddddddd==DDDD~DD~~~~~==~~~~~~~~~~~~~~~~~
               ,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,..~==##QQ#*GGGG~###MMMMMM~ddddd=ddddddDDDD~d=DDD~DDD~~~~~==~~~~~~~~~~~~~~~~~~
               ,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,..QQQQ###~~~GGG###MMMM~~dddddd=ddddd~ddd~DDDDDD~DDD~~~~~==~~~~~~~~~~~~~~~~~~~
               ,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,--,,,,,===QQ~~~##########===~MMMdddd==dddd~ddDD~dddDD~DDDD~~~~~===~~~~~~~~~~~~~~~~~~~
                ,,,,,,,,,,,,,,,,,,,,,,,,,,,--,,====,==,,..~~~~~WW~~==~~====dddd~d=dd~~~ddd~DDDDD~DDDDD~~~~~===~~~~~~~~~~~~~~~~~~~~
                ,,,,,,,,,,,,,,,,,,,,,,,,,--,,,,,,=====,,,..~~~~WW~===~~~~====~~d=d~ddddd~ddddd=~DDDDD~~~~~~==~~~~~~~~~~~~~~~~~~~~~
                ,,,,,,,,,,,,,,,,,,,,,--,,,,,,,,,,,,,==,,,,...~WW~===~~~~~~~======dddddd~ddddd=DDDDD~D~~~~~==~~~~~~~~~~~~~~~~~~~~~~
                 ,,,,,,,,,,,,,,,,,--,,,,,,,,,,,,,,,,,,,,,,,,...~~==~~~~~dd~~~===ddddd~ddddd==DDDDD~D~~~~~==~~~~~~~~~~~~~~~~~~~~~~~
                  ,,,,,,,,,,,,,,--,,,,,,,,,,,,,,,,,,,,,,,,,,,,...~~~~~~~~~dddd=====~d~~~DD~=DDDD~DD~~~~~==~~~~~~~~~~~~~~~~~~~~~~~~
                  ,,,,,,,,,,,,--,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,...~~~~ddddd~==d~~====~DDD~=DDD~DDD~~~~~==~~~~~~~~~~~~~~~~~~~~~~~~~
                   ,,,,,,,,---,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,...~ddddd~d=d~ddddd=DD~~=DDD~DDD~~~~~===~~~~~~~~~~~~~~~~~~~~~~~~~
                    ,,,,--,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,...~~~~dd==ddddd~ddd===DD~DDDD~~~~~===~~~~~~~~~~~~~~~~~~~~~~~~~~
                     --,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,...~~~~=ddddddddd~~~===DDDDD~DD~~===~~~~~~~~~~~~~~~~~~~~~~~~~~~
                  --  ,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,...~~=ddddd~d~~~~~====D==~DDD~~~==~~~~~~~~~~~~~~~~~~~~~~~~~~~~
                --      ,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,..~=dddd~dd~ddddd==DDD=DDD~~~~==~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
               --        ,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,...~~~~~ddddddd==DDD~DDDDD==~==~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
              --           ,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,...~~~~~~dddd~d==~~DDDDDD~DD==~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
             --             ,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,...~~~~DDDD~ddDDD~~~DD~DDD=====~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
            --                ,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,...~~~ddd~DDDDD~DDDD~~DD~===~==~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
           --                    ,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,..~~dd~dddd=D~DDDD~~~~~===~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
         --                        ,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,..~dd~dddd=~DDDDD~~~~~~==~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
       --                             ,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,~~ddddd=D~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
     --                                  ,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,^DDDDDD=D~DDDDD~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
   --                                        ,,,,,,,,,,,,,,,,,,,,,,,,,,,^~~~~~==DDDDD~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
                                                   ,,,,,,,,,,,,,,,,,,,,^~~~~~==~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
                                                                      ^~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
                                                                     ^~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
                                                                    ^~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
                                                                    ^~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
                                                                   ^^~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
                                                                    ^~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
                                                                    ^~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
                                                                     ^~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

```
