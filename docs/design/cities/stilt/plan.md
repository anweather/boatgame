# The stilt city: its plan

Describes: `CityPatterns.Stilts` and the rules every plan keeps in `CityLayouts.cs` (`RingEvery` 34 m, `SpokeDegrees` 28,
`HalfOf`, `GradeOf`), `CityPlan.cs` (`wet`, `WetLowest` 0.45 m), `stilt.majors`, `stilt.zoning`, `stilt.leastFront`
and the kit recipes in `CityThemes.cs`, `TownPlans.cs`, the `city 5 stilt` and `towns 5 stilt` tools' counts and the
picture in `docs/design/studies/cities-C30/city-seed5-stilt.txt`, as task C32 filled the plans out. All nine cities side
by side: `docs/design/studies/cities-C30/table.md`.

## The layout rule

Rings and spokes over the swamp. A hub is set 10 m inland of the quay. From it, boardwalk spokes fan inland every 28
degrees, from 80 degrees on one side of straight inland to 80 on the other, each out to 1.6 times the city's radius. Round
the same hub, boardwalk rings are laid every 34 m outward, each an arc of 200 degrees. The main way runs from the market to
the tide temple. Houses stand on stilts along the rings, with the channels between the rings left as water and mud. A plot
may stand on ground as low as 0.45 m above the sea (`WetLowest`), lower than any other city's 0.6 m, so long as no more
than half of it is under the plot line.

## The five (C120)

How a player reads, remembers and finds the way round this city (the five ingredients,
`docs/design/research_notes/town-design-five-ingredients.md`; the compendium's README, "A city's five"). Not named yet:
**this city is not done until each line is filled**, pointing to its task or ruling, its gaps written as gaps.

- **Paths, in order:** not yet.
- **Edges:** not yet.
- **Districts, and what sets each apart:** not yet.
- **Nodes:** not yet.
- **Landmarks:** *the tide temple*, 15 m on the tallest stilts, and a *spoke bell* where many streets see no landmark (C122): 89, 93
  and 97% of Kes's, Sagok's and Taho's streets see one (89, 68 and 80% before).

## Its people and its houses

Kes has 1,027 people on seed 5: a house to five makes 205 houses wanted, 51 of them poor. It lays 154 stilt houses and
51 raft huts, and the four shops and the inn on top of them: 210 dwellings and shops, 219 buildings in all, 6 of them
open inside. Buildings by type: stilt house 154, raft hut 51, tide temple 1, canoe yards 1, smokehouse 1, bark tannery
1, honey store 1, stilt store 2, burial island 1, fish landing 1, and one each of the crab seller, the tanner, the honey
seller, the fishmonger and the inn.

## What gave to fit the houses

Nothing: the rings' first rows held them (`what gave to fit the houses: nothing`). The houses are a little more than
before C32 only because the shops and the inn are now taken from houses on top of the need. Were they short, the plan
would first narrow the plots to 5.5 m fronts (`stilt.leastFront`), as two of its towns do (below).

## Major roads, minor streets and lanes

Every way here is a boardwalk (`CityStreetKind.Walkway`), laid on the mud at its graded heights, never cut in.

| Rank | Here | Width | Steepest | On Kes, seed 5 |
|---|---|---|---|---|
| major | the spokes (the fan), the way from the market to the tide temple and a works spur | 12 m | 1 in 12 | 2,378 m in 12 pieces |
| minor | the rings, every 34 m | 8 m | 1 in 8 | 5,303 m in 13 pieces |
| lane | the joins at dead ends and the paths to plots that front none | 4 m | 1 in 5 | 3,422 m in 98 pieces, with the cross lanes (C35) |

Kes has no bridge (0 m). Its named ways are Nine Tagol Street (63 m) and Sanek Road (380 m), both major. It has the
least lane of the nine cities in the table.

## Its streets as one network (C35)

Describes: `CityKnits.Rungs`, `Knit`, `CityWords.NameAll`, `CityNetwork`, and the `streets` tool's table in
`docs/design/studies/cities-C30/streets.md`.

Kes's streets are one network; before C35 it was already one piece. The plan joins any piece left apart to the rest by a
lane (along the straight line, or round the plots on the ground's grid), and lays a cross lane wherever the walk by the
streets from one street to the next one beside it would be over 1.6 times the line across, the cross lanes 45 m or more
apart: on open ground before the houses and in each round of filling (48 here), and through the house rows after them,
the house or two in the way laid again along the new lane (40 here); 3 joins of a piece left apart. A walk between two doors 30 m or more apart
is now, at the middle, 1.19 times the straight line (1.19 before), and 96% of such walks are within 1.5 (95% before).

Every street, lane and bridge has a name from the world's syllables (C30's names) and its kind's word (Street, Lane,
Stair, Terrace, Gallery, Dike, Rib, Girth, Walk or Gangway, Bridge): 121 by their own names, 2 short joins by the
name of the street they join, so a person gives the way by names.

## Zoning and its reasons

The theme's zoning: "by the wind and the tide: smokehouses and the bark tannery downwind on the outer ring, the rich upwind
on the inner". With every city's rules:

- **On the water:** the canoe yards and the fish landing within 8 m of the sea.
- **Smoke downwind:** the smokehouse and the bark tannery downwind, on the outer ring, no house of high standing downwind
  of them, and the noisy and the smoky 40 m or more from the high houses.
- **The market** where the major ways meet, 30 to 250 m from the quay (100 m on Kes); the stores within 80 m of the way
  between the quay and the market.
- **The great building** on the best ground in sight of the sea: on Kes the tide temple stands 33 m up and sees the sea on
  all 16 bearings.
- **Rich and poor:** the rich on the inner rings upwind, nearest the market and the quay; the poor, a quarter of the
  houses, low and downwind on the outer ring, in raft huts. Kes: 42 houses of high standing, 112 middle, 51 low.
- **Sacred ground** (the burial island) 25 m clear of any house; laid on Kes, raised as a mooring post.
- **Gardens:** whatever land inside the city is left (9.4 ha on Kes).
- **The inn** within 160 m of the quay.
- Plots by zone on Kes: dwelling 94%, market 2%, waterfront 1%, craft 1%, civic 1%, store 1%.

Quarters are named and carry no sign; people say them. Kes's: Keki Water Market (the market), Poho Quay (the harbour),
Salith Outer Ring (the poor), Mahor Inner Ring (the rich), Per Canoe Yards (the works), Pomuk Gardens (the fields).

## The works, laid and absent

Every works, yard, store and sacred ground the theme names is laid on Kes (`works absent: none`): the canoe yards (the
yard, where the ship is ordered), the smokehouse, the bark tannery, the honey store, the fish landing, two stilt stores
and the burial island. One lies off the major ways and is joined to them by a **works spur** (1 on Kes).

## The recipes each building is raised from

Every building type names the kit recipe in `City/StiltKit.cs` it is raised from (`BuildingType.kit`, C32), and since C36
every one is a recipe of its own name and its own shape, none borrowed and none merged: the stilt house, the raft hut, the
tide temple, the canoe yards (where the ship is built), the smokehouse, the bark tannery, the honey store, the crab seller,
the tanner, the honey seller, the fishmonger, the inn, the stilt store, the burial island (its mooring post the gate) and
the fish landing. The kit also has the water market and the walkway. See [architecture.md](architecture.md).

## Its towns

Laid after Kes by the fading rule (`towns 5 stilt`). The near town **Pepaner** (share 0.34, a risen reef) takes the stilt
city's plan, house, roof, colour and mark; its ground holds fewer houses than its people need, so it has as many as it
holds: 240 people, 48 houses, 10 of them on narrower plots (5.5 m fronts, from 7 m). The middle town **Niduk** (share
0.41, a palm isle, whose own best theme is the stilt city's too) keeps the stilt house, roof, colour and mark on rings
and spokes of its own: 313 people, 62 houses, 11 on narrower plots. The edge town **Zerar** (share 0.79, at the edge with
Kar, a risen reef) keeps the rings and spokes, the colour and the heron, under the cone's flat roofs and with the salt
city's courtyard houses: 190 people, 38 houses, as many as its ground holds. None has a yard: the ship is ordered at the
stilt city's.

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
                               ...--..................      C  .~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
                                 .--..............===,,,,CC,CC=,,,.~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
                  ppp  p              .........====,,,,,,,C====,,...~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
                ##ppp#pppppp            ###pp===.,,,,,====,,,,,,.....~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
                pppppp###ppppppp      ,,,pp##=ppp,,====,,,,,,,===.....~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
               pp pppp ppp###ppppp ,,,,,p==###ppp===,,,,,,=====.......~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
                       ppp p#####=,ppp,===pp,p###pp,p,,====,,,,,......~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
                             dd####ppp==p,,,p==###pp,===,,,,,,,====....~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
                            ,===dddd###pppp===pppp###=,,,,,,====,,.....~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
                           ,===,,dd==,d#####ppppp==####,,===,,,,,,,.==..~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
                         ,,===,,,,==,dd,=#####p===p,,p###=pp,,,,====.....~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
        --              ,,===,,,,==,,,,==,,ddd##pp,dp==###ppp====,,,.......~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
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
                  ,===,,,===,,,,==,,,,==,,,,===DDDD###ddddd===,,,,ddd##===dddddddddd==.......~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
                  ,,==,,,,===,,,===,,,,==,,,DD==D##DD===,,,,,===,ddd##ddd============......~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
                   ,,==,,,,===,,,,==,,,,===DD#####DDDD,===,,,,,,===###dd,,,,,,,,,,,,......~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
                    ,,==,,,,===,,,,==,DD,=####DDD===,,,,,===,,,ddd###======,,,,,,,,=====..~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
                     ,,==,,,,===,,,,===,D###==DD,,,===,,,,,=====dd#dddd,,,==========......~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
                      ,,==,,,,===D,DD####DDDD===,,,,,===,,,,,dd=###=,d,,,,,,,,,,,,,......~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
.                   VVVV##==,,,D==DD##D===D,,,,===,,,,,====,dddd#dd=====================~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
..                 VVVVV####=DDDD####,,DD===,,,,,===,,,,,,====##ddd,,,,,,,,,======....~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
...                    DDDD##=D##DD===,,,,,===,,,,,====,,,,ddd##====,,,,,,,,........~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
....                    DDDD####,DDD,===,,,,,===,,,,,,====,,###,dd,==============.~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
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

## By the water (C41)

No street, market or door lies where a wave reaches: the sea runs up this city's shore to 1.20 m (the surf's highest
run-up; the game has no tide), and nothing is laid under that and 0.3 m. A street the plan lays by the water under that
line is raised to the quay's height (1.5 m over the sea), ramped at its own grade: an embankment banked to the sea, or a
quay walled where a boat floats alongside. Its mud stays open to the tide: its low walkways stand on posts as
boardwalks, not on heaped earth. In Kes (seed 5), 386 m of its 12.3 km of streets lay under the reach before; now none,
with 680 m of boardwalk on posts at the quay's height; 6 doors raised to the line (`CityShore`; the table and pictures:
`docs/design/studies/C41/`).

## As the user answered (C37)

The user's answers of 2026-11-26 (the table of the nine: `docs/design/studies/cities-C37/README.md`). In Kes (seed 5):

- **Name signs** on main and side streets only, a lane named in speech with no sign: 242 corner signs before, 48 after.
- **More workplaces:** the quay and 2 quay landings along the waterfront, and 25 workshops among the houses
  (the city's own workshop, `KitWorkshop`): 33 workplaces before, 46 after; at their own door 30 of 924 (3%) before,
  2 of 924 (0%) after; game hours walked a person a day 1.60 (2.99) before, 1.52 (2.99) after (the most in brackets).
- **The middle walk** between two doors 1.185 before, 1.181 after (the cross lanes 35 m apart).
- **The yard:** a new ship is ordered here (one of the seven shipbuilding cities, D34's one price); its yard mends and refits (2 sailcloth, 3 flax and 4 hours a size).

## Squares (C42)

- **Squares promised:** 1: the market, where the major ways meet (the water market's square, architecture.md). The plan lays it as a square (`CityArea` of kind `market`, the market's radius, at the
  market; `CityYard.Squares`), so play paves it as one; before C42 no city's plan laid its market as a square.
