# The white grid: its plan

Describes: `CityLayouts.Grid` and the plot placing for `CityLayout.DikesAndPans` in `CityLayouts.cs` (`GridEvery` 30 m,
`MajorHalf` 6, `MinorHalf` 4, `LaneHalf` 2, `InnFromQuay` 160 m, `MarketFromQuay` 100 m, `MostGridLines` 40),
`CityPlan.cs` (`CityPlans.Across` 600 m), `salt.plan` in `CityThemes.cs`, the `city 9 grid` tool and its picture in
`docs/design/studies/cities-C30/city-seed9-grid.txt`.

## The layout rule

`salt.plan`: "a square grid of dikes set square to the shore at the quay, houses along the dikes on the higher
cells, pans in the low ones, every street straight". In plain words: from the market, which stands about 100 m in
from the quay, the city lays dikes every 30 m in two directions, one straight in from the sea and one along the
shore. Each 30 m square between dikes is a cell. A cell more than 160 m from the quay whose ground is more than 0.6 m
lower than the market's becomes a salt pan (pink brine in a white square); the higher cells hold houses, one square
house on each, fronting its dike. The city is 600 m across.

## Major roads, minor streets and lanes

The theme's major shape is a square (`zoning` line in the `city` tool: "the quay dike to the market and the ring of
great dikes round the market's block"):

- **Major roads**, 12 m wide, at no more than 1 in 12: the quay dike from the quay to the market, then on to the
  salt store; and the ring of four great dikes, two cells (60 m) out from the market on every side, a square 120 m
  across round the market's block. In Nineduk 826 m in 8 pieces, the steepest 0.08. Its named ones: Magowath Street
  (47 m), Loval Dike (120 m, the ring's first side), Mova Road (358 m, the road out).
- **Minor streets**, 8 m wide, at no more than 1 in 8: the dikes every 30 m, straight across the whole city both
  ways, outside the ring, and inside the ring from the ring outward. In Nineduk 9,180 m in 39 pieces: far more minor
  street than any other kind, because every pan and every house has its dike.
- **Lanes**, 4 m wide, at no more than 1 in 5: the joins at dead ends and the footpaths to any plot that fronts
  none. In Nineduk 1,570 m in 9 pieces.
- **Bridges**: none. The road out is laid on the ground, not cut (the city's ways other than the main street are
  `laid` at the heights of their graded line).

On ground so flat, the grades never bind: every dike is level or nearly.

## Zoning and its reasons

From the `city` tool for Nineduk: "by pan and dike, and the wind: the boilers and kilns downwind among the pans, the
courts upwind". The general rules of `CityLayouts.cs`, as they fall here:

- **Water uses on the water:** the salting house, the mending slip and the fish landing within 8 m of the sea.
  (Nineduk's island laid none of them: an [open question](open-questions.md).) The quay is on the dredged harbour.
- **Smoke downwind:** the brine boiler and the glass kiln are smoky; they stand downwind on the weather's side among
  the pans, and no house of high standing lies downwind of them; the smoky and the noisy are 40 m or more from the
  high houses.
- **The market** where the major roads meet: inside the ring, 100 m from the quay in Nineduk (the rule: 30 to 500 m).
- **The stores** (the salt barn) between the quay and the market.
- **The great building**, the salt store, on the best ground in sight of the sea: Nineduk's at 9 m up, seeing the
  sea on 15 of 16 bearings.
- **The inn** within 160 m of the quay.
- **Rich and poor:** the poorest quarter of the houses low and downwind (the pan-worker's row houses at the pans'
  edge, Niril Pans in Nineduk), a fifth high, dry and upwind (Saruwa Courts). Nineduk: 19 dwellings of high standing,
  41 middle, 32 low; plots 92% dwelling, 4% market, 2% craft, 1% waterfront, 1% civic.
- **Sacred ground** (the burial ground) 25 m clear of any house.
- **Gardens:** the pans stand in for fields (Raseth Pans, "fields"); free land inside Nineduk 3.5 ha.

Nineduk's quarters, named but with no sign (people say them): Tor Crossing (the market), Kamu Quay (the harbour),
Niril Pans (the poor), Saruwa Courts (the high), Pelo Boilers (the works), Raseth Pans (the fields). The theme's
quarter words: Crossing, Quay, Pans, Courts, Boilers, Pans.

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
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~.........~Q~~~~~~~~~~~~~~~~~..........~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~.....==.....QQ~~~~~~~~~~~~~...==...==........~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~~~~......~~~~~~~~~~~~~~~~~~.==.,,==,,,==.###~~~~~~~~~.....==,,,==...==.............~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~........==...~~~~~~~~~~~~..===========#######..~~~.....,,,##=====================....~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~.....==___==___==...~~~~~.....=ppppp=,-,##,,,###.......,,,,,##,,,=ppppp=___==___==___....~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~.....==============.........=====ppppp====##WWWWW##...,,,,,,,,##====ppppp================...~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~...._===ppppp======___==...=ppppp=========##,,,,,#******,,,,,,##=========================....~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~....,___=ppppp=,,,==___==,,,=ppppp=,,-==,,,##,,,,**********,,,,##,,,==,,,==,,,==,,,==___==.....~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~... ,,,,==,CCC=CC,==,,,==,,,==,,,==--,==,,,##,,,,**********,,,,##,,,==,,,==,,,==,,,==,,,==,.....~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~... ppppp=CCC==C,,==,,,==,,,==,,,==,,,==,,,##,,,,**********,,,,##,,,==,,,==,,,=pppppppppp=___==....~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~.... ppppp==================================##,,,,,#******,,,,,,##==============pppppppppp===========....~~~~~~~~~~~~~~~
~~~~~~~~~~.... ==========pppppppppp===================##,,,,###,,,,,,,,,,,##====ppppppppppppppp================___....~~~~~~~~~~~~
~~~~~~~~~~....  ,,,==,,,=pppppppppp=,,,==,-,==,,,==,,,##,,,###,,,,,,,,,,,,##,,,=ppppppppppppppp=,,,==___==___==___....~~~~~~~~~~~~
~~~~~~~~~~...  =======================================######################=======================================...~~~~~~~~~~~~
~~~~~~~~.....   ,,,=pppppppppppppppppppp=,,,==,,,=ppppp=####=,,,####,==,,,=pppppppppppppppppppp=,,,=ppppp=,,,==___....~~~~~~~~~~~~
~~~~~~......     ===pppppppppppppppppppp==========ppppp###=======####======pppppppppppppppppppp=====ppppp========_...~~~~~~~~~~~~~
~~~~......       ===pppppppppp==========pppppppppp====###====ppp==###=======ppp=MMMMMddddd=====dddddddddd========...~~~~~~~~~~~~~~
~~~.....          ,=pppppppppp=,,,==-,,=pppppppppp=,,###,,,==ppp,,GGGGGG,,==ppp=MMMMMddddd=,,,=dddddddddd=,,,==, ...~~~~~~~~~~~~~~
~~.....            =================================###==========,GGGGGG,====================================== ...~~~~~~~~~~~~~~~
~.....             =ppppp=,,,==,,,=pppppppppp=ppp=####==MMM==MMM,,GGGGGGG,==MMM==ddd=ddddddddddddddd=,,,==,,,==...~~~~~~~~~~~~~~~~
.....               ppppp==========pppppppppp=ppp####===MMM==MMM===GGGG=====MMM==ddd=ddddddddddddddd========, ....~~~~~~~~~~~~~~~~
....                  ========dddddddddd=ddd====###ddd==ddd==ddd==ddd==ddd==ddd==ddd==ddd=dddddddddd========  ....~~~~~~~~~~~~~~~~
..                      ==-,,=dddddddddd=ddd==,###=ddd==ddd==ddd,,ddd==ddd==ddd==ddd==ddd=dddddddddd=,,,==    ....~~~~~~~~~~~~~~~~
                        ======================###=========================================================    ....~~~~~~~~~~~~~~~~
                        -dddddddddd=ddd==,,,=###,==ddd==ddd==ddd,,ddd==ddd==ddd==ddd==ddd==DDD=ddddd=,,       ....~~~~~~~~~~~~~~~~
                       - dddddddddd=ddd====####====ddd==ddd==ddd==ddd==ddd==ddd==ddd==ddd==DDD=ddddd=,     .......~~~~~~~~~~~~~~~~
                      -      ==ddd==ddd===###=ddd=======ddd==ddd==ddd==ddd==DDD==DDD==DDD==DDD==DDD==     ........~~~~~~~~~~~~~~~~
                     -         ddd==ddd==###==ddd==,,,==ddd==ddd,,ddd==ddd==DDD==DDD==DDD==DDD==DDD       ........~~~~~~~~~~~~~~~~
                    -             ======###=====================================================           ........~~~~~~~~~~~~~~~
                   -                  ,###,,==ddd==ddd==DDD==DDD,,DDD==DDD==DDD==DDD==DDD==,               ........~~~~~~~~~~~~~~~
                  -                   ###,,===ddd==ddd==DDD==DDD==DDD==DDD==DDD==DDD==DDD                   ........~~~~~~~~~~~~~~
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
