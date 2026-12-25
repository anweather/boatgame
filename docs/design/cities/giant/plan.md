# The city on the giant's back: its plan

Describes: `CityLayout.Girths` in `CityLayouts.cs` (`Ribs(..., giant: true)`, `GirthEvery` 20 m, `MostGirths` 40), the
theme's `plan`, `majors`, `zoning`, `zoneBy`, `yardInstead`, `byDesign`, `leastFront` and kit recipes in
`CityThemes.cs`, `CityPlans` in `CityPlan.cs`, `TownPlans.cs`, and the `city 1 giant` and `towns 1 giant` tools, as
task C32 filled the plans out; the picture is `docs/design/studies/cities-C30/city-seed1-1-giant.txt`. All nine cities
side by side: `docs/design/studies/cities-C30/table.md`.

## The layout rule

"Girths: great ropes across the back from flank to flank, houses lashed in rows along each, a spine walk from the brow to
the tail; nothing cut into the giant." The spine walk runs along the island's long axis; the girths cross it every 20 m
and run out each side until the ground falls under 1.5 m, where the flank goes down into the sea. Houses are lashed in
rows along each girth.

## The five (C120)

How a player reads, remembers and finds the way round this city (the five ingredients,
`docs/design/research_notes/town-design-five-ingredients.md`; the compendium's README, "A city's five"). Not named yet:
**this city is not done until each line is filled**, pointing to its task or ruling, its gaps written as gaps.

- **Paths, in order:** not yet.
- **Edges:** not yet.
- **Districts, and what sets each apart:** not yet.
- **Nodes:** not yet.
- **Landmarks:** *the brow house* with its watch mast, 15 m (C122): 79 to 86% of the streets of Per, Lori and Marith see it (59
  to 77% before). Gap: Marith's far flank, 19% of its streets, sees none.

## Its people and its houses

Per has 1,456 people on seed 1: a house to five makes 291 houses wanted, 73 of them poor. It lays 219 girth houses and
72 flank huts, and the four shops and the inn on top of them: 296 dwellings and shops, 302 buildings in all, 6 of them
open inside. Buildings by type: girth house 219, flank hut 72, brow house 1, blowhole well-house 1, scale-curing racks
1, goat pen 1, pontoon store 1, sea-burial stair 1, and one each of the scale seller, the pearl seller, the rope maker,
the fishmonger and the inn.

## What gave to fit the houses

Nothing: the girths' first rows held them (`what gave to fit the houses: nothing`). The houses are a little more than
before C32 only because the shops and the inn are now taken from houses on top of the need. Were they short, the plan
would first narrow the plots to 4.5 m fronts (`giant.leastFront`).

## Major roads, minor streets and lanes

| Rank | Width | Steepest grade | On Per |
|---|---|---|---|
| major | 12 m | 1 in 12 | 985 m in 5 pieces |
| minor | 8 m | 1 in 8 | 5,191 m in 27 pieces |
| lane | 4 m | 1 in 5 | 2,992 m in 73 pieces, with the cross lanes (C35) |

The majors are "a T: the spine walk from brow to tail, and the girth from the floating quay across to it", with no works
spur (0 on Per). The minors are the girths, which is why the giant has more minor street than any other rank. No bridge.
Every way is laid on the hide and follows it (`Way.laid`): none is cut, and where the back is steeper than its rank's
grade a way climbs as steps. Named streets on Per: Fahok Street (major, 45 m), Zetas Walk (major, 332 m, the spine),
Sumun Road (major, 358 m), Fadu Girth (minor, 195 m).

## Its streets as one network (C35)

Describes: `CityKnits.Rungs`, `Knit`, `CityWords.NameAll`, `CityNetwork`, and the `streets` tool's table in
`docs/design/studies/cities-C30/streets.md`.

Per's streets are one network; before C35 it was 3 pieces of streets that no street joined to the rest (20 homes on them). The plan joins any piece left apart to the rest by a
lane (along the straight line, or round the plots on the ground's grid), and lays a cross lane wherever the walk by the
streets from one street to the next one beside it would be over 1.6 times the line across, the cross lanes 45 m or more
apart: on open ground before the houses and in each round of filling (42 here), and through the house rows after them,
the house or two in the way laid again along the new lane (23 here). A walk between two doors 30 m or more apart
is now, at the middle, 1.22 times the straight line (1.19 before), and 69% of such walks are within 1.5 (74% before). Its people's walks on their calmest day (K31's `people 1 <folder> giant`, by the talk's street graph, which keeps to the major roads where it can) went from 1.5 to 1.6 times the straight line, and to 1.3 since K32 chose homes near work and walks short hops straight.

Every street, lane and bridge has a name from the world's syllables (C30's names) and its kind's word (Street, Lane,
Stair, Terrace, Gallery, Dike, Rib, Girth, Walk or Gangway, Bridge): 43 by their own names, 62 short joins by the
name of the street they join, so a person gives the way by names.

## Zoning and its reasons

"By wet flank and dry spine (the giant turns, so no downwind stays put): racks and pens on the wet flanks, the rich on the
dry spine." The giant zones by height (`ZoneBy.Height`): nothing that smokes or smells stands above a house of high
standing.

- Water uses: none on the water; the pontoon quay is the only meeting with the sea (Waterfront 0% of plots on Per).
- Smoke and smell: the scale-curing racks and goat pens on the wet flanks, below the spine.
- The market: by the blowhole well where the T's arms meet, 100 m from the quay.
- The great building: the brow house on the brow, the best ground in sight of the sea (21 m up, seeing the sea on 12 of
  16 bearings).
- Rich and poor: on Per 59 houses of high standing on the dry spine, 160 middling, 72 low (the flank huts, a quarter)
  down the flanks.
- Sacred ground: the sea-burial stair, laid on Per: a stair of lashed poles down the flank to a giving-off platform,
  where the riders give their dead to the water, never to the hide, its head marked by girth posts.
- Gardens: 7.1 ha of free land inside the city on Per, the weed meadow the goats graze.
- Plots by zone on Per: dwelling 96%, market 1%, craft 1%, civic 1%, waterfront and store under 1%.

Quarters on Per: Tosel Well (the market), Ker Pontoon (the harbour), Tamel Flank (the poor), Nir Spine (the high), Kameth
Racks (the works), Halihok Meadow (the fields).

## The works, laid and absent

Laid on Per: the blowhole well-house, the scale-curing racks, the goat pen, the pontoon store and the sea-burial stair.
Absent by design, and said so by the plan:

- **The yard is the floating pontoon** (C37, the user's answer: the giant is one of the seven shipbuilding cities):
  nothing is built or cut on the giant, so the plan lays the floating pontoon (`CityThemes.Pontoon`, 16 x 40) on its
  floating quay, its head 2 m out from the landing; the ship is ordered, built and mended alongside it.
- **No fish landing** (`giant.byDesign`): "the catch is landed on the floating pontoon, since nothing is built on the
  giant's wet flanks".

## The recipes each building is raised from

Every building type is raised from the kit recipe of its own name in `City/GiantKit.cs` (`BuildingType.kit`, C36): none
borrowed, none merged ([architecture.md](architecture.md) has the table). The floating pontoon is a type of the
plan since C37, raised from the kit's recipe of its name.

## Its towns

Laid after Per by the fading rule (`towns 1 giant`). No town can be laid by girths or lashed to a giant
(`TownPlans`: a girth plan or house is never taken), so each town's plan and house fall back to its own island's best
theme, and what of the giant reaches them is its roof, its colour and its mark. The near town **Zek** (share 0.11, on
a sleeping giant of its own) is laid by the chalk city's cross with chalk houses under the giant's curved shell-shingle:
389 people, 77 houses. The middle town **Women** (share 0.64, lodestone red) is the cone's terraces under the same roof:
279 people, 55 houses. The edge town **Zesegor** (share 0.75, green downs) keeps only the colour and the lashing knot on
a chalk town: 371 people, 74 houses. None has a yard: the ship is ordered at the giant's.

## This city's twist

Nothing is cut and nothing is fixed. The city is a net of ropes laid over a living back; its quay floats; there is no
earthwork (`levels = false`), no shipyard, no fish landing and no dredged harbour. It is the only city whose plan follows
a creature.

## From above

Per, seed 1, north up, a column 6 m and a row 12 m (the rows of open sea above and below left out). Key: `~` sea, `.`
beach (the barnacle shore), `,` gardens and fields (the weed meadow), `Q` the floating quay, `*` the market, `#` major
road, `=` minor street (a girth), `-` lane; plots: `W` waterfront, `M` market, `C` craft, `S` store, `G` the great
building, `V` civic or sacred, `D` dwelling of high standing, `d` dwelling, `p` poor dwelling. The girths run in rows
down the flanks; the `#` line from the quay climbs to the spine walk and the brow house (`G`).

```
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
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~........###.SSSS,,,,,,,,,,,,,,,,,===ddp=dddp=pppp=pppp=p,,p==               
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~..............###SSSS,,,,,,,,,,,,,,,,==dddd=dddd=dddp=dppp=pppp==,,               
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~...............##******,,,,,,,,,,,,,,,===ddd=dd,d=dddd=dd,d=d,p===,,===              
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~..........===.....**********CCC,,,,,,,,==ddd==ddd==ddd==ddd=d=,d===,====,               
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~..........===WW..,,**********-CCCCCCC==ppp==dddd=dddd=dddd=dddd==,,===,,===              
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~............==ppp,,,,,**********###C#,==Mppp==ddd=dddd=ddd==dd,d==,,===,,===,               
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~..............==pp,,,,,,,,,******###pp######M#=ddd=dddd=dddd=dddd==,,===,,===,,==              
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~..............===ppp,,,,,,,,,VVVV##,###===MM=########d==ddd==DDd===,,===,====,====               
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~..............,==ppp,,,,,,,,,,VVVVVV##=###M===ddd=d=-########=D====,===,,===,,===,,                
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~...............,==ppp,,,,,,,,,,,VVVVVV###,pp##ddd==ddd=dd-==#D#######==,,===,,===,,===               
~~~~~~~~~~~~~~~~~~~~~~~~~~~~................==pp,,,,,,,,,,,,,,,,,===##==dd####dd==ddd==D--D==,D##D######,===,,===,                
~~~~~~~~~~~~~~~~~~~~~~~~~~~~..............===ppp,,,,,,,,,,,,,,,==ddMM#ddd==d####dddd=D,,D==-,===,D===D#######==,,                 
~~~~~~~~~~~~~~~~~~~~~~~~~~~..............==ppp.,,,,,,,,,,,,,,==ddd==d###=d,d==###==DDD===,====,====,====D==#D######               
~~~~~~~~~~~~~~~~~~~~~~~~~~~.............==ppp,,,,,,,,,,,,,==dddd=dddd=##dd=dddd####===,,===,,===,,===,,===,DD==DDDD######         
~~~~~~~~~~~~~~~~~~~~~~~~~~~............==ppp,,,,,,,,,,,,==d,dd=dddd=ddd##=ddd=DDD###DD===,,===,,===,,===,,===,,  DDDDDDD#######   
~~~~~~~~~~~~~~~~~~~~~~~~~~~..........===ppp,,,,,,,,,,,==dddd=dddd==ddd=###==DDDD==,###DD,===,,===,-===,,===,,=         DDDD DD#   
~~~~~~~~~~~~~~~~~~~~~~~~~~..........==ppp.,,,,,,,,,,==d,dd=dddd=ddd==Ddd##DD,===,,===####=D,===,,===,====,====              DD    
~~~~~~~~~~~~~~~~~~~~~~~~~...........==pp..,,,,,,,,===dd===dd==ddd==DDD==###===,====,===###===,===,,===,,===-                      
~~~~~~~~~~~~~~~~~~~~~~~~..................,,,,,==dddd=dddd=dddd=DDDD==DDD##DDD==,,===,,=####===,,===,,===,  --                    
~~~~~~~~~~~~~~~~~~~~~~~..................,,,,==pddd=dddd=dddd=DDDD=DDD===,##==,,===,,===,,###DD===,,===,,     --                  
~~~~~~~~~~~~~~~~~~~~~~...................,,==pppp==ddd==ddd=ddDD=DDDD==,,=##DD===,,===,,===,###DD,===,,         --                
~~~~~~~~~~~~~~~~~~~~~~..................,==pppp=dddd=ddd==ddd==DDD===,,===,###DD====,====,====####DD,,            ---             
~~~~~~~~~~~~~~~~~~~~~.................====,p==ddd=dddd=dddd=DDDD===,===,,==###,==GGGG,,,===,,===##DD                  --          
~~~~~~~~~~~~~~~~~~~~~...............==pppp=pddd==ddd=dddd=DDDD==,,===,,===,,##GGGGGG,,===,,===,,,###                    --        
~~~~~~~~~~~~~~~~~~~~~~.............=p,pp=pppp=dddd=dddd=dddd==,,===,,===,,===,,G,,,,===,,===,,,                           -       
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

## By the water (C41)

No street, market or door lies where a wave reaches: the sea runs up this city's shore to 1.20 m (the surf's highest
run-up; the game has no tide), and nothing is laid under that and 0.3 m. A street the plan lays by the water under that
line is raised to the quay's height (1.5 m over the sea), ramped at its own grade: an embankment banked to the sea, or a
quay walled where a boat floats alongside. Nothing is heaped on the giant's back, so its low streets stand on boardwalks
on padded baskets, and its market on a deck. In Per (seed 1), 296 m of its 9.5 km of streets lay under the reach before;
now none, with 490 m of boardwalk on posts at the quay's height; 10 doors raised to the line (`CityShore`; the table and
pictures: `docs/design/studies/C41/`).

## As the user answered (C37)

The user's answers of 2026-11-26 (the table of the nine: `docs/design/studies/cities-C37/README.md`). In Per (seed 1):

- **Name signs** on main and side streets only, a lane named in speech with no sign: 86 corner signs before, 62 after.
- **More workplaces:** the quay and 0 quay landings along the waterfront, and 36 workshops among the houses
  (the city's own workshop, `KitWorkshop`): 23 workplaces before, 47 after; at their own door 201 of 1312 (15%) before,
  60 of 1312 (5%) after; game hours walked a person a day 1.44 (3.00) before, 1.49 (3.00) after (the most in brackets).
- **The middle walk** between two doors 1.219 before, 1.204 after (the cross lanes 35 m apart).
- **The yard:** a new ship is ordered here (one of the seven shipbuilding cities, D34's one price), at the floating pontoon; its yard mends and refits (2 sailcloth, 3 flax and 4 hours a size).

## Squares (C42)

- **Squares promised:** 1: the market by the blowhole well where the T's arms meet. The plan lays it as a square (`CityArea` of kind `market`, the market's radius, at the
  market; `CityYard.Squares`), so play paves it as one; before C42 no city's plan laid its market as a square.
