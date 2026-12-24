# The city of lashed hulks: its plan

Describes: `CityLayouts.cs` (`Hulks`, the afloat branches of the market, the waterfront and the furniture; `HulkMarket`
18 m, `HulkRingClear` 12 m, `HullRow` 74 m, `MooringEvery` 20 m, `HulkOuter` 0.5), `CityPlan.cs` (`CityPlans`: `Across`
600 m, `BerthDepth`, `Freeboard`, `DeckAt`), the filling out of C32 (`Infill`, `Ensure`, the works spurs, `plan.gave`
and `plan.absent`), `hulks.plan`, `majors`, `zoning`, `leastFront` and each type's `berth` (its kit recipe) in
`CityThemes.cs`, the `city 1 hulks` tool and the text picture in
`docs/design/studies/cities-C30/city-seed1-4-hulks.txt`, the table of all nine cities in
`docs/design/studies/cities-C30/table.md` (`citytable`), and `towns 1 hulks`.

## The layout rule

A packing of hulls round a moored flagship, bows to the prevailing swell (`hulks.plan`). The plan finds deep water off
the island's landing: the market (and the flagship) is set out to sea from the quay, on water at least 4 m deep, and
every plot is on water at least 1.2 m deep (`BerthDepth`); no plot is on land, the only city where that is so. The city
is 600 m across like every city (the code's 3.1 minutes at the walking pace of 3.2 m/s; the owner's ruling is about
eight minutes end to end: an open question for every city). Nothing is cut or levelled; every street is a plank walkway
at the deck height (`Freeboard`, 1.5 m over the sea).

## The five (C120)

How a player reads, remembers and finds the way round this city (the five ingredients,
`docs/design/research_notes/town-design-five-ingredients.md`; the compendium's README, "A city's five"). Not named yet:
**this city is not done until each line is filled**, pointing to its task or ruling, its gaps written as gaps.

- **Paths, in order:** not yet.
- **Edges:** not yet.
- **Districts, and what sets each apart:** not yet.
- **Nodes:** not yet.
- **Landmarks:** *the flagship*, seen from 67 to 79% of the ways of Magoth, Motar and Topath; the *breaking yard*, the *drowned
  bell* and the *tar boiler*: 85 to 90% see one (measured, C122; nothing changed).

## Houses for its people

Every city lays a house for every five of its people, a quarter of them poor, the shops and the inn on top (C32). Magoth
has 917 people, so 183 houses are wanted, 46 of them poor; 183 are laid (137 middling hulls and 46 half-sunk hulls), 188
dwellings and shops with the five shops, 196 buildings in all, 6 of them open inside. By standing: 38 high, 99 middle,
46 low.

**What gave to fit the houses:** nothing; the first rows of hulls held them. Had they not, the plots would have narrowed
to 8.5 m (`hulks.leastFront`).

## Major roads, minor streets and lanes

The widths and grades are every city's (`RoadRank`): major roads 12 m wide at 1 in 12, minor streets 8 m at 1 in 8,
lanes 4 m at 1 in 5. Here they are all planks.

- **Majors** (`hulks.majors`): a ring. The gangway from the landing out to the flagship (Nerir Hakirur Gangway, 34 m in
  Magoth), and the ring of plank round her, 12 m clear of her side (Kakil Ring, 198 m), and the works spur. In Magoth
  the majors are 372 m in all, 4 pieces.
- **Minors**: straight plank streets across the wind between the rows of hulls, one every 74 m (`HullRow`) out to the
  city's edge, so the hulls lie in rows bow to the swell; and four more from the ring outward at the diagonals (45, 135,
  225 and 315 degrees). Magoth: 2,982 m in 15 pieces (Nime Street, 70 m, named).
- **Lanes**: the joins at dead ends and the short walks to any hull that fronts no street. Magoth: 4,914 m in 62 pieces, with the cross walks (C35).
- **Ladders**: one from every hull's street front down into it, the flagship's alone without one (195 in Magoth).
- Mooring piles stand every 20 m along the majors (12 in Magoth).

## The works, laid and absent

Every works, yard, store and sacred ground of the theme is laid (C32), each joined to the major roads by a works spur (a
major road) where it lies off them. In Magoth all seven are laid and none is absent: the breaking yard (the yard), the
great hull (the store), the tar boiler, the smokehouse, the net loft, the drowned bell (the sacred place) and the fish
landing. One works spur was laid.

## Its streets as one network (C35)

Describes: `CityKnits.Rungs`, `Knit`, `CityWords.NameAll`, `CityNetwork`, and the `streets` tool's table in
`docs/design/studies/cities-C30/streets.md`.

Magoth's streets are one network; before C35 it was 3 pieces of streets that no street joined to the rest (40 homes on them). The plan joins any piece left apart to the rest by a
lane (along the straight line, or round the plots on the ground's grid), and lays a cross lane wherever the walk by the
streets from one street to the next one beside it would be over 1.6 times the line across, the cross lanes 45 m or more
apart: on open ground before the houses and in each round of filling (37 here), and through the house rows after them,
the house or two in the way laid again along the new lane (13 here); 2 joins of a piece left apart. A walk between two doors 30 m or more apart
is now, at the middle, 1.28 times the straight line (1.42 before), and 95% of such walks are within 1.5 (53% before). Its people's walks on their calmest day (K31's `people 1 <folder> hulks`, by the talk's street graph, which keeps to the major roads where it can) went from 2.1 to 1.5 times the straight line, and to 1.5 since K32 chose homes near work and walks short hops straight.

Every street, lane and bridge has a name from the world's syllables (C30's names) and its kind's word (Street, Lane,
Stair, Terrace, Gallery, Dike, Rib, Girth, Walk or Gangway, Bridge): 74 by their own names, 7 short joins by the
name of the street they join, so a person gives the way by names.

## Zoning and its reasons

By the wind and the fire (`hulks.zoning`):

- **Fire downwind and outward.** The tar boilers and smokehouses on the outermost hulls downwind, at half the city's
  radius out or more (`HulkOuter`), where a burning hull can be cut loose and drift clear.
- **The market on the flagship's deck**, the middle of everything, within 18 m of her: 60 m from the quay in Magoth
  (every city's rule: 30 to 250 m).
- **The great building**, the flagship, 2 m up, seeing the sea on 16 of 16 bearings.
- **Rich and poor.** The rich in the high sterns upwind (38 houses of high standing in Magoth); the poor in the
  half-sunk hulls downwind, low in the water (46 in Magoth, a quarter of the houses), in the smoke's way.
- **The water uses** (the fish landing, the breaking yard) at the edge, touching open water; the breaking yard where new
  wrecks can be warped in.
- **The inn** within 160 m of the quay; **the drowned bell**, the sacred place, 25 m clear of any house.
- **Gardens**: none afloat. Magoth's 9.7 ha of free land are the island's own fields behind the landing.

Magoth's plots by zone: dwelling 93%, waterfront 2%, market 2%, craft 2%, civic 1%, store 1%, garden 0%.

## The kit recipe of each building

Every building type is raised from a kit recipe of its own name in the hulks' own kit (`hulks`, C36): each a hull of
the boats' own lines dressed for what is done there, none borrowed and none merged. Its `berth` names the boat whose
lines its hull is: the ship's for the flagship, the great hull and the breaking yard; the motor canoe's for the net loft
and the fish landing; the longship's for the rest. What each recipe is: [architecture](architecture.md).

## This city's towns

Its towns are laid after it (`towns 1 hulks`, by the fading rule), and none of them floats: each is laid by its own
island's plan and kit, with the hulks' roof (a sailcloth awning over a deck), colour and mark where it takes them. Samu,
the near town (9.2 km off, share 0.25), takes the hulks' plan, house, roof, colour and mark by the rule, yet is laid as
a terraced cone town with the cone's recipes: 70 houses of 70. Vipal, the middle town (23.8 km, share 0.53), takes the
house, roof, colour and mark and is laid as a town in the caps: 69 houses of 69, its rot garden absent (no ground in it
fits). Mogol, at the edge (30.7 km, share 0.77), takes only the colour and the mark and is laid as a chalk town: its
ground holds 49 houses, so its people are 245, as many as it holds. None has a yard; the hulks' breaking yard mends,
buys old boats and sells their parts but builds no ship (C37).

## This city's twist

It floats. No other plan is laid on the sea: the quay is its own outer hulls with a pontoon out to the ship's depth (36
m in Magoth), every berth rides the sea's height (`DeckAt`: the sea's height at the berth plus 1.5 m, or 0.45 m for a
half-sunk hull), so its streets rise and fall with the swell, and the city's edge grows when a wreck is brought in.

## From above

Seed 1's Magoth (`city 1 hulks`, the study's picture), north up, a column 6 m and a row 12 m. The island is to the west;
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
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~p~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~ppppp==~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
^^^~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~==~~~~~pppppp===pppppdddd~~==~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    ^^~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~==pp~~~~pppp~p=p~~~~~ppp~ddd=dd~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
       ^^~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~pppppp==pp~pppppp~ppp=~ppppppp~ppp=~~dddddd~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
  ---     ^~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~ppppp~p=p~ppppppp~ppppppp~~dd~pppp=dd~~~~d~ddddddd~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
      ---   ^^~~~~~~~~~~~~~~~~~~~~==~~~~~~ppp~pp==ppppppp~ppppppp~ppd~ddddd=dd~dddddddddddd~dddd~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
          ---  ^~~~~~~~~~~~~~~~~~===~~~~~ppp~pp==pppppp~ppppp=pp~ppp~ddddd=d~dddddddddd=d~dddddd~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
              -- ^~~~~~~~~~~~~~~===~~~~~pp~ppppppppp~p~ppppp=p~ppppddd~~~==dddddddddd~d=dddddd~ddd~==~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
                   ^^~~~~~~~~CC===~~~~~~~pppppppp~~~pppppp===ppppppp~dddd=dddddddddd~d=ddddd~d~~~dd==~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
                      ^~~~~~CCC====~~~~~ppppp=p~ppppppppp~==ppppp~~~ppppddddd~dddd~dd=dddd~dd~~====dddd~~~~~~~~~~~~~~~~~~~~~~~~~~~
                        ^~~~~~==~====~~~~~~===ppppppppp~p=ppppp~ppppp~==dddd~ddd~ddd=d~~~~dd~=====dddd~dd~~~~~~~~~~~~~~~~~~~~~~~~~
                        ,,,~~==~~CCC==~~~~==pppp~~ppp~pppppppp~ddddd~p=ddd~ddd~dddd=d~ddddd====~==dd~ddd~~~~~~~~~~~~~~~~~~~~~~~~~~
                      ,,,,,,,.~~~~~~~~~~~===~~~ppppp~ppppppp~pdddd~dd=dd~dddd~ddddd=ddddd====~~==d~ddddddd~~~~~~~~~~~~~~~~~~~~~~~~
                     ,,,,,,,,.....~~~~~~===~~~~~pp~pppp=pp~pppdd~ddd=dd~ddddddddd==~~~~====~~~==d~dddddd~dddd=~~~~~~~~~~~~~~~~~~~~
                    ,,,,,,,,,,,,,.......~~~~~~~~~ppppp=pp~pppdd~ddd=d~dddddddddd==~~~====~~~~~==dddddd~dddddDDDDD~~~~~~~~~~~~~~~~~
                   ,,,,,,,,,,,,,,,,,,,.......~~~CCC~===~ppppp~ddddd=dddddddddd~d==~====~~~~~WWW~~~~~d~ddddd=DDD~DD~~~~~~~~~~~~~~~~
                  ,,,,,,,,,,,,,,,,,,,,,,,,,.....~~C==pp~~~~~ppppp=dddddddddd~dd======~~~WWWWWWWW~~~~ddddd==DDD~DD~~~~~~~~~~~~~~~~~
                  ,,,,,,,,,,,,,,,,,,,,,,,,,,,,....~==~~ppppppppp==dd~~~dddd~dd=====~~~WWWWWW~~~~~~~~~~~~===~~DDDD~~~~~~~~~~~~~~~~~
                 ,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,...~~~~~~ddddd~p=~~dddddd~ddd====~~####WW~==~~~~~~~~~~~===~~~~~~~~~~~~~~~~~~~~~~~~
                ,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,...===~WWWW~dd==MMM~M~~ddd====~#####~~~~==d~~~~~d~~~~~=DDD~~~~~~~~~~~~~~~~~~~~~~~
                ,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,..~====~~~WW==~MM~MMM~~=d==####d~dd~~~===dddddd~dddddDD~DDDD~~~~~~~~~~~~~~~~~~~~
                ,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,..~~====~~==~~MMMMM~===####dd~dd~dd~===ddddddddd~~=D~DDDDD~~~~~~~~~~~~~~~~~~~~~
               ,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,..~~~~===########M#=####dd~~ddddddd~=ddddd~dDD~ddd=~DDDDD~~~~~==~~~~~~~~~~~~~~~
               ,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,.~~WWW~###GGG~~~#####==~dd~~~dd~~~=ddddd~ddd~DDD=DDDDD~~~~~~~==~~~~~~~~~~~~~~~
               ,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,..~~~W###~GGGG*~~###=ddd~ddddd~~~=dddd~dd~~dddd=DDDDD~D~~~~~==~~~~~~~~~~~~~~~~
               ,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,..~~~###~~*GGGG*~~###~~ddddd~ddddd~~~dddddddd==DDDD~DD~~~~~==~~~~~~~~~~~~~~~~~
               ,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,..~==##QQ#*GGGG~###MMMMMM~ddddd=dddddddddd~d=DDD~DDD~~~~~==~~~~~~~~~~~~~~~~~~
               ,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,..QQQQ###~~~GGG###MMMM~~dddddd=ddddd~ddd~dddDDD~DDD~~~~~==~~~~~~~~~~~~~~~~~~~
               ,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,--,,,,,===QQ~~~##########===~MMMdddd==dddd~ddDD~dddDD~DDDD~~~~~===~~~~~~~~~~~~~~~~~~~
                ,,,,,,,,,,,,,,,,,,,,,,,,,,,--,,====,==,,..~~~~VVV~~==~~SS==dddd~d=dd~~~ddd~DDDDD~DDDDD~~~~~===~~~~~~~~~~~~~~~~~~~~
                ,,,,,,,,,,,,,,,,,,,,,,,,,--,,,,,,=====,,,..~~~VV~~===SSSSS===~~d=d~ddddd~ddddd=~DDDDD~~~~~~==~~~~~~~~~~~~~~~~~~~~~
                ,,,,,,,,,,,,,,,,,,,,,--,,,,,,,,,,,,,==,,,,...~~~~==SSSSS~~~======dddddd~ddddd=DDDDD~D~~~~~==~~~~~~~~~~~~~~~~~~~~~~
                 ,,,,,,,,,,,,,,,,,--,,,,,,,,,,,,,,,,,,,,,,,,...~~==SSS~~dd~~~===ddddd~ddddd==DDDDD~DD~~~~==~~~~~~~~~~~~~~~~~~~~~~~
                  ,,,,,,,,,,,,,,--,,,,,,,,,,,,,,,,,,,,,,,,,,,,...~~~~~~~~~dddd=====~d~~~DD~=DDDD~DD~DDDDD=~~~~~~~~~~~~~~~~~~~~~~~~
                  ,,,,,,,,,,,,--,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,...~~~~ddddd~==d~~====~DDD~=DDD~DDD~DDDDD=~~~~~~~~~~~~~~~~~~~~~~~~~
                   ,,,,,,,,---,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,...~ddddd~d=d~ddddd=DD~~=DDD~DDDDDDDD===~~~~~~~~~~~~~~~~~~~~~~~~~
                    ,,,,--,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,...~~~~dd==ddddd~ddd===DD~DDDDDDDD~===~~~~~~~~~~~~~~~~~~~~~~~~~~
                     --,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,...~~~~=ddddddddd~~~===DDDDD~DD~~D==~~~~~~~~~~~~~~~~~~~~~~~~~~~
                  --  ,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,...~~=ddddd~d~~~~~====D==~DDD~~~==~~~~~~~~~~~~~~~~~~~~~~~~~~~~
                --      ,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,..~=dddd~dd~ddddd==DDD=DDD~~~~==~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
               --        ,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,...~~~~~ddddddd==DDD~DDDDD==~==~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
              --           ,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,...~~~~~~dddd~d==~~DDDDDD~DD==~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
             --             ,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,...~~~~dddd~ddDDD~~~DD~DDD=====~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
            --                ,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,...~~~ddd~dddDD~DDDDD~DD~===~==~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
           --                    ,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,..~~dd~dddd=D~DDDD~DDDDD==~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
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

## By the water (C41)

The city floats: its decks ride the sea at its freeboard, so the sea's reach on a shore does not apply to it and nothing
is raised (`CityShore`; the study `docs/design/studies/C41/`).

## As the user answered (C37)

The user's answers of 2026-11-26 (the table of the nine: `docs/design/studies/cities-C37/README.md`). In Magoth (seed 1):

- **Name signs** on main and side streets only, a lane named in speech with no sign: 148 corner signs before, 36 after.
- **More workplaces:** the quay and 8 quay landings along the waterfront, and 9 workshops among the houses
  (the city's own workshop, `KitWorkshop`): 28 workplaces before, 42 after; at their own door 173 of 825 (21%) before,
  2 of 825 (0%) after; game hours walked a person a day 1.30 (3.00) before, 1.46 (3.00) after (the most in brackets).
- **The middle walk** between two doors 1.279 before, 1.266 after (the cross lanes 35 m apart).
- **The yard:** its breaking yard mends, buys the crew's old boat to break (a quarter of her building coins, less a tenth of that a harm, never under an eighth: the ship sound 1 gold 5 silver) and sells the parts salvaged from her and from the wrecks warped into the pack at half their worth ("Hulks break ships for parts"); it builds and refits no ship.

## Squares (C42)

- **Squares promised:** 1: the market on the flagship's deck (a deck at the quay's height over the sea, not ground). The plan lays it as a square (`CityArea` of kind `market`, the market's radius, at the
  market; `CityYard.Squares`), so play paves it as one; before C42 no city's plan laid its market as a square.
