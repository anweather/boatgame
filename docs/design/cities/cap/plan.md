# The town in the caps: its plan

Describes: `CityPatterns.Caps` and the house placing for `CityLayout.CapsAndBridges` in `CityLayouts.cs` (its numbers:
`CapEvery` 52 m, `CapRing` 11 m, `CapLane` 6 m, `CapHigh` 12 m, `MostCaps` 60), the ranks' widths and grades (`HalfOf`,
`GradeOf`), the filling out of C32 (`Infill`, `Ensure`, the works spurs, `plan.gave` and `plan.absent`), `caps.majors`,
`caps.zoning`, `caps.leastFront` and the kit recipes (`Kit(caps, "cap", ...)`) in `CityThemes.cs`, the `city 4 caps`
output and its picture in `docs/design/studies/cities-C30/city-seed4-caps.txt`, the table of all nine cities in
`docs/design/studies/cities-C30/table.md` (`citytable`), and `towns 4 caps`. The reasons for the zoning are the code's
rules; the twist's meaning is proposed.

## The layout rule

The market comes first, near the quay. A ring road is drawn round it, 40 m outside the market. Then the caps: on a grid
52 m apart, each shaken a little from the grid by the seed, kept only where there is land and clear of the ring, up to
60 of them. Each cap is a stem with a ring of houses: a 4 m lane loops round it 6 m out, and the houses stand outside
that lane, facing out. From each cap a straight minor street runs in to the ring. Between near caps a rope bridge is
hung 12 m up. The great building, the queen cap hall, stands on the best ground in sight of the sea and a major road
runs to it from the market. (`caps.majors` words it "a ring: a road round the queen cap that every cap's lane joins";
the code draws the ring round the market.)

## The five (C120)

How a player reads, remembers and finds the way round this city (the five ingredients,
`docs/design/research_notes/town-design-five-ingredients.md`; the compendium's README, "A city's five"). Not named yet:
**this city is not done until each line is filled**, pointing to its task or ruling, its gaps written as gaps.

- **Paths, in order:** not yet.
- **Edges:** not yet.
- **Districts, and what sets each apart:** not yet.
- **Nodes:** not yet.
- **Landmarks:** *the queen cap*, 15 m up on its stem (C122), seen from 78 to 93% of the streets of Kath, Vidukin and Lolo; a *cap
  tower* where many streets see no landmark (Lolo's). The giant caps' own stems are not counted in that sight.

## Houses for its people

Every city lays a house for every five of its people, a quarter of them poor, the shops and the inn on top (C32).
Vidukin has 830 people, so 166 houses are wanted, 42 of them poor; 166 are laid (125 cap houses and 41 root huts), 171
dwellings and shops with the five shops, 179 buildings in all, 6 of them open inside. By standing: 34 high, 91 middle,
41 low.

**What gave to fit the houses:** the caps' rings did not hold them all, so 9 houses stand on narrower plots, 6.5 m
fronts from 8 m (`caps.leastFront`), on both sides of every street and lane. No second row and no new side streets were
needed.

## Major roads, minor streets and lanes

| Rank | Width | Steepest grade | Here | At Vidukin |
|---|---|---|---|---|
| Major | 12 m | 1 in 12 | the main street from the quay to the market and on to the queen cap; the Ring round the market; the works spurs | 1,147 m in 13 pieces (Tawa Street 212 m, Rigo Ring 67 m, Zeli Road 296 m named) |
| Minor | 8 m | 1 in 8 | a straight street from each cap in to the Ring | 4,217 m in 39 pieces |
| Lane | 4 m | 1 in 5 | the loop round each stem, the joins at dead ends | 2,720 m in 82 pieces, with the cross lanes (C35) |
| Bridge | | | rope bridges cap to cap, 12 m up, never touching the ground | 2,001 m |

Where the ground is steeper than a rank allows, the way climbs as steps. Only the main street from the landing is cut
into the island; the rest is laid on the ground at its graded line.

## The works, laid and absent

Every works, yard, store and sacred ground of the theme is laid (C32), each joined to the major roads by a works spur (a
major road) where it lies off them. At Vidukin all seven are laid and none is absent: the spore mill, the dye house, the
lantern works, the **root slip** (the yard, added by C32: the ship is ordered here), the spore store, the rot garden and
the fish landing. Two works spurs were laid.

## Its streets as one network (C35)

Describes: `CityKnits.Rungs`, `Knit`, `CityWords.NameAll`, `CityNetwork`, and the `streets` tool's table in
`docs/design/studies/cities-C30/streets.md`.

Vidukin's streets are one network; before C35 it was already one piece. The plan joins any piece left apart to the rest by a
lane (along the straight line, or round the plots on the ground's grid), and lays a cross lane wherever the walk by the
streets from one street to the next one beside it would be over 1.6 times the line across, the cross lanes 45 m or more
apart: on open ground before the houses and in each round of filling (23 here), and through the house rows after them,
the house or two in the way laid again along the new lane (12 here). A walk between two doors 30 m or more apart
is now, at the middle, 1.19 times the straight line (1.25 before), and 95% of such walks are within 1.5 (86% before).

Every street, lane and bridge has a name from the world's syllables (C30's names) and its kind's word (Street, Lane,
Stair, Terrace, Gallery, Dike, Rib, Girth, Walk or Gangway, Bridge): 153 by their own names, 21 short joins by the
name of the street they join, so a person gives the way by names.

## Zoning and its reasons

- **By the wind** (`caps.zoning`): the dye house downwind in the low roots (it is smoky); the rich upwind in the high
  caps. No house of high standing lies downwind of anything smoky, and the noisy (the spore mill) and the smoky stand 40
  m or more from the high houses.
- **The water's uses on the water:** the fish landing and the root slip within 8 m of the sea.
- **The market** where the major roads meet, 30 to 250 m from the quay (122 m at Vidukin); the store within 80 m of the
  way from the quay to the market.
- **The great building** on the best ground in sight of the sea: at Vidukin 29 m up, open sea on 16 of 16 bearings.
- **Sacred ground** 25 m clear of any house: the rot garden.
- **The inn** within 160 m of the quay.
- **Rich and poor:** a quarter of the houses poor, low and downwind (the root huts in the Low Roots), a fifth high, dry
  and upwind (the Caps).
- **Quarters** (`caps.quarterWords`; at Vidukin): Nekis Spore Market, Lolo Quay, Sume Low Roots (the poor), Takir Caps
  (the high), Fahorik Dye Works (the works), Kewath Gardens (the fields).

At Vidukin the plots are 93 % dwellings, 2 % waterfront, 2 % market, 2 % craft, 1 % civic and 1 % store; 6.2 ha of
gardens and fields are free inside the city.

## The kit recipe of each building

Every building type names the kit recipe it is raised from (C32, `BuildingType.kit`), all from the caps' own kit
(`cap`), and since C36 each is a recipe of its own name and shape: the cap house, root hut, queen cap hall, root slip,
spore mill, dye house, lantern works, lantern seller, dyer, flour seller, eel seller, inn, spore store, rot garden and
fish landing (`architecture.md` has each one). None is merged into another and none borrows.

## This city's towns

Its towns are laid after it (`towns 4 caps`, by the fading rule). Sukine, the near town (6.8 km off, share 0.15), takes
the caps' plan, house, roof, colour and mark: 347 people, 69 houses laid of 69 (11 on narrower plots and 7 in a second
row). Popas, the middle town (17.7 km, share 0.40), takes the house, roof, colour and mark, and lays the caps' plan as
its own island's best theme: 62 houses of 62. Tata, at the edge (39.7 km, share 0.84), takes only the colour and the
mark and is laid as a chalk town: 54 houses of 54. Each is in its own biome's materials, and none has a yard: the ship
is ordered at the town in the caps.

## This city's twist

It is the only plan with a second street network in the air: 2 km of bridges at Vidukin over 7 km of streets on the
ground. High and low are literal (proposed): the rich cross the town by the bridges without coming down, the poor walk
the lanes under them. And it is the only plan built round many centres, one at each stem, rather than one street or one
shape.

## From above

Vidukin, seed 4, from the study (north up, a column 6 m and a row 12 m). The key: `~` sea, `.` beach, `^` cliff, `,`
gardens and fields, `_` pans, `o` caps, `*` market, `Q` quay, `#` major road, `=` minor street, `-` lane, `:` bridge,
`|` the bank; plots by zone: `W` waterfront, `M` market, `C` craft, `S` store, `G` the great building, `V` civic or
sacred, `D` dwelling of high standing, `d` dwelling, `p` poor dwelling. The quay is at the bottom, the market's `*` in
the middle with the Ring's `#` round it, the queen cap hall's `G` above, the rot garden's `V` near the top, the poor `p`
low on the west (downwind), the high `D` to the east; the `:` runs are the bridges seen from above. (The sea rows below
the quay are cut.)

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
~~~~~~~~~~~~~~~~~~~~~~~~~~~ddd-==dddd##,==ddd=====,,====-====,,DD=DDD,======,==,==dd,,,,,,,...^^~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~~~~~~~~~~~~^,,dd,===###,,,===,======,=========ddd=ddd======,==,=Dddd,,,,,,,,,,^,^~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~~~~~~~~~~~~~^,:,,,dd####,,,,==,,====DDD=======ddd=ddd=====,=====,Ddd,,,,,,,,,^^,^~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~:,,,,,,dd####,,,===,=====,=======CCC==,===========,,,dd,,,,,dd,,^,,,~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~~~~~~~~~~~~~o-dd,dd,,,,-###=,,,===,====,======ddd==-=========::::==-::ddddddd^,,,^~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~~~~~~~~~~~~~pppp=d=ppppp=##====-===============,==,,========,,DD==,,dddd==-d,^,,,^~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~~~~~~~~~~~~^ppppp,pp=pp:,###==================GGGGGG======DDD===,,,,===ddd,dd,,,,^~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~~~~~~~~~~~~~,,,,,pp,pp====###,================GGGGGG###==DDD==,,,====dddd:,,,,,,,^~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~~~~~~~~~~~~~^,,,,,,,pp-==,=##============####==,,,,######===,,====,,ddddddd,,,,,,^~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~~~~~~~~~~~~~---pp:ppp,pp,==###=========####=,,,DDD###,=####======--::dd===-,,,,,^~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~~~~~~~~~~~~~--=p====p===,,,,###======####,,M,,,,,D#MMM,,,####==,====dd=,dd:,,,,,^~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~~~~~~~~~~~~~^,pppppp,p,======##############MM#******,,,,,,###====d,dddd,,,:,,,,^~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~~~~~~~~~~~~~^,:pppp,,,p-===p======######MMMM**********,,,,,###,,:,,dddddddd:,,^~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~~~~~~~~~~~~~^pppppp=pp===========######,MMMM**********,,,,,========dddddddd--^~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~^--=p,CCpppppp,,,,:,###########**********,,,ddd##,,:ddddddd====-~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~.,,p:CCp,:,,,CC,,::=#####ddd,,,,******,,,,,,###,,dddddddd:..,~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~,,,,p,:,,,,=======,######,,,,,,,,,,,,,,,,####=d=d=ddd,,...~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~.,pp-=====,,pp-=p,#######,,pp,,,,,,,,###ddddddddddd,....~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~..-.,.,,,,,,pppp,###,###pp#,,=,######,,,,,,,dd,,,,...~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~,.....,,,,,,pp################pp##pp,,,,,,,,,,....~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~.......,,p,p###,,,######,==pppp#SSS,,,,,,......~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~......p,,W#,WWW#####---p,WWWWSSSS,......~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~....WW.....####....pWWWW..........~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~........QQQ....WWWW.......~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~Q~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~Q~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
```

## By the water (C41)

No street, market or door lies where a wave reaches: the sea runs up this city's shore to 1.20 m (the surf's highest
run-up; the game has no tide), and nothing is laid under that and 0.3 m. A street the plan lays by the water under that
line is raised to the quay's height (1.5 m over the sea), ramped at its own grade: an embankment banked to the sea, or a
quay walled where a boat floats alongside. In Vidukin (seed 4), 107 m of its 8.2 km of streets lay under the reach
before; now none, with 144 m of embankment and 13 m of quay, 2 moorings; 80 doors raised to the line or over the ground
heaped by them (`CityShore`; the table and pictures: `docs/design/studies/C41/`).

## As the user answered (C37)

The user's answers of 2026-11-26 (the table of the nine: `docs/design/studies/cities-C37/README.md`). In Vidukin (seed 4):

- **Name signs** on main and side streets only, a lane named in speech with no sign: 306 corner signs before, 98 after.
- **More workplaces:** the quay and 5 quay landings along the waterfront, and 14 workshops among the houses
  (the city's own workshop, `KitWorkshop`): 25 workplaces before, 39 after; at their own door 62 of 748 (8%) before,
  0 of 748 (0%) after; game hours walked a person a day 1.35 (3.00) before, 1.25 (2.98) after (the most in brackets).
- **The middle walk** between two doors 1.192 before, 1.188 after (the cross lanes 35 m apart).
- **The yard:** a new ship is ordered here (one of the seven shipbuilding cities, D34's one price); its yard mends and refits (2 sailcloth, 3 flax and 4 hours a size).

## Squares (C42)

- **Squares promised:** 1: the market near the quay, inside the ring road drawn 40 m round it. The plan lays it as a square (`CityArea` of kind `market`, the market's radius, at the
  market; `CityYard.Squares`), so play paves it as one; before C42 no city's plan laid its market as a square.
