# The bone city: its plan

Describes: `CityPatterns.Ribs` (the spine-and-ribs layout, `CityLayout.SpineAndRibs`) and its numbers in
`CityLayouts.cs` (`RibEvery` 24 m, `RibCurve` 260, `MostRibs` 40, the road ranks), the theme's `plan`, `majors`,
`zoning`, `leastFront` and kit recipes in `CityThemes.cs`, `CityPlan.cs`, `TownPlans.cs`, and the `city 13 bone` and
`towns 13 bone` tools' output and picture (kept in `docs/design/studies/cities-C30/city-seed13-bone.txt`), as task C32
filled the plans out. All nine cities side by side: `docs/design/studies/cities-C30/table.md`.

## The layout rule

"A spine and its ribs: a spine street along the island's long axis, rib lanes bending back toward the tail, houses
between each pair" (`bone.plan`). The spine runs the island's long axis through the market; its higher end is the
**skull** (the head), its lower end the **tail**. Every 24 m along the spine a rib leaves it on both sides, and each
rib bends back toward the tail as it goes out (its line falls back by the square of its distance out over 260: 10 m
back at 50 m out, 35 m back at 95 m out), so from above the city is the skeleton it stands on. Houses stand along one
side of each rib, so between two ribs there is one row of houses, their backs to the next rib. Near the market (its
radius and half a rib more) no rib is laid: the market is the widest bay.

## The five (C120)

How a player reads, remembers and finds the way round this city (the five ingredients,
`docs/design/research_notes/town-design-five-ingredients.md`; the compendium's README, "A city's five"). Not named yet:
**this city is not done until each line is filled**, pointing to its task or ruling, its gaps written as gaps.

- **Paths, in order:** not yet.
- **Edges:** not yet.
- **Districts, and what sets each apart:** not yet.
- **Nodes:** not yet.
- **Landmarks:** *the rib hall*, 19 m, seen from 71 to 92% of the streets of Rik, Perinen and Mawas, and the *spine slip* and
  *try-works* by the water: 88, 89 and 97% see one (measured, C122; nothing changed). Gap: one gate of three in Rik and
  in Mawas sees none.

## Its people and its houses

On seed 13 Mawas has 1,478 people: a house to five makes 295 houses wanted, 74 of them poor. It lays 222 rib houses
and 73 kelp huts, and the four shops and the inn on top of them: 300 dwellings and shops, 310 buildings in all, 6 of
them open inside. Buildings by type: rib house 222, kelp hut 73, rib hall 1, spine slip 1, try-works 1, baleen
screen-house 1, oil store 1, kelp drying racks 1, bone store 2, bone garden 1, fish landing 1, and one each of the bone
carver, the oil seller, the baleen maker, the fishmonger and the inn.

## What gave to fit the houses

The ribs alone did not hold 295 houses (246 before C32). What gave, in the order the plan tries it (`plan.gave`):

- **Narrower plots:** 20 houses on plots of 5.5 m fronts, from 7 m (`bone.leastFront`), on both sides of every street
  and lane.
- **A second row** (round 1): 131 houses on 1,251 m of back lanes behind the streets and on 3,182 m of new minor side
  streets (92 pieces with their joins and cross lanes), most of them in the open land east of the ribs.

With them the bone city has 6,617 m of lane, more than any city in the table but the chalk. (C32 had 13 on narrower
plots and 116 in the second row.)

## Plots by form (C47)

Every rib house's plot is laid for one of the house's four forms and a hand, as wide as the form: low end-on and loft
5 m, double 7.6 m, side-on 9 m (and 5 m deep; the others 9), mixed along each street by the seed, no two of one form and
hand side by side and no form over a third of a street's houses (`HouseForms`). On seed 13: 143 plots 5 m wide, 65 at
7.6 and 88 at 9; low end-on 75, loft 70, side-on 89, double 66, either hand about half. The major roads no longer lie
inside one another but where they meet (`CityMajors.Apart`): the fan of works spurs from the quay keeps its rays apart;
1,903 m of major road in 16 pieces (`docs/design/studies/C47/`).

## Open plots and play greens (C50)

Not every plot is built (`CityOpen`): on seed 13 the plan lays 407 house plots and builds 296 homes on them, the rest
left open: 92 **open plots** (37 garden patches, 32 yards and 23 bone middens; 47 of them where a rib house would have
stood side-on only because no deeper form fitted) and 6 **play greens** of 3 or 4 plots, one in each quarter of about
60 homes round the market, each with a sand ring, a rib swing, vertebra stepping stones and a jaw-bone climbing arch
(proposed in `architecture.md`, not yet ruled). Side-on is 41 of the 222 rib houses (61 before); the middle walk between
two doors 1.27 times the straight line (1.34 before). `docs/design/studies/C50/`.

## The rib wall (C52)

A rib wall (`CityWallStyles.Bone`, the recipe `City/BoneWall.cs`; proposed in `architecture.md`) runs round the city's built
ground on its land side only, from shore to shore: 4 m clear of every plot, 10 m or more off the water, never along the
quay, the yard or a beach, moved out to a ridge's crest or a cliff within 20 m; a great jaw gate where a road leaves,
and the old jaw gate at the market's way in goes to them. In Mawas (seed 13): 1,823 m in one run from the western spit
round the inland side to the eastern beach, 2 gates on the paths south-east, 0 m within 10 m of the water, no plot
crossed. Of twelve bone cities, ten have one (497 to 1,823 m); Woval and Zenowal, whose built ground meets the water
all round or nearly, have none. `docs/design/studies/C52/`.

Since C55 (the owner: "run to the water and end in a coastal tower") each end of the wall toward the sea is carried on
down the ground to the high-water line, the shortest way that crosses no house, street, waterfront, quay, yard or
stream, its last metres square onto the water, and ends in a **coastal tower** standing at the water (the drum of great
vertebrae, `architecture.md`). Never along the waterfront: the wall keeps 15 m off the waterfront, the quay and the
yard. An end at a cliff whose foot is land, a sea cliff over 8 m or a stream has no tower. In Mawas (seed 13): carried
30 m down to the western spit's shore and 33 m to the eastern beach, a tower at each, 1,886 m in all. Of the ten
walled bone cities, every one has one to four towers (24 in all), each 0.3 to 0.5 m from the water.
`docs/design/studies/C55/`.

Since C58 (the owner: "carry it to the water", "small turrets") an end stopped by outlying houses is carried on beside
them to the water and its tower, crossing their road at a gate: Mawas (seed 13) has a tower at both flanks again, its
western wall carried 76 m from the root of the spit's shore road across it to the water, the two houses at the road's
root taken back in and the 42 homes along the spit left outside. An inner end at the water of a wall in several runs
ends in a **turret** (the short drum of great vertebrae, `architecture.md`): Zel's two inner ends meet the water
together at one turret. `docs/design/studies/C58/`.

## Major roads, minor streets and lanes

- **Major roads** (12 m wide, never steeper than 1 in 12): the spine, from the tail through the market to the skull
  (`bone.majors`: "a spine: one street along the island's long axis from the quay end to the skull"); a cross street
  through the market from shore to shore; the main street from the quay to the market; a road on to the great
  building if it stands over 40 m from the skull end; the road out; and 4 works spurs (below). On seed 13: 2,675 m in
  22 pieces, steepest 0.08.
- **Minor streets** (8 m, 1 in 8): the ribs, and the new side streets. On seed 13: 3,632 m in 38 pieces, steepest
  0.12. A rib may end at the water or a cliff and be a dead end longer than 120 m: that is by design.
- **Lanes** (4 m, 1 in 5): the joins between dead ends within 90 m, the back lanes of the second row, and footpaths to
  any plot that fronts no street. On seed 13: 6,605 m in 145 pieces, with the cross lanes (C35), steepest 0.20. Where the ground is steeper a way
  climbs as steps (the kit's vertebra stair up the skull hill).
- No bridges. Terraces 3 m high where the ground is levelled (`bone.terrace`). Every plot fronts a street within
  10 m, lies within 260 m of a major road and 600 m of the market.

## Where the streets meet (C84)

Describes: `CityJoins` and `CityStreetSurface`, the `above` tool's output and pictures in `docs/design/studies/C84/`.

The user, from above Mawas: "the roads just all kind of overlap and clip and they're too wide". Every street now meets
another as one surface: a lane or back lane laid inside a rib or beside it is taken off there, a street that crosses
another is cut in two on its edges, every end is laid again square onto the street it meets (or mitred with one it
meets end to end), and where none of that fits a small square of the streets' own surface is laid over the meeting
(two major roads crossing always get one). On seed 13: 3,337 m2 of street on street before, 0 after; 70 slivers (a
meeting under 60 degrees) before, 0; 66 gaps (an end up to 10 m short of the street it meets) before, 0; 59 small
squares. The widths are the guide's: major roads 12 m, minor streets 8 m, lanes 4 m (a major road the plan demotes to a
minor street now takes the minor's 8 m).

## Its streets as one network (C35)

Describes: `CityKnits.Rungs`, `Knit`, `CityWords.NameAll`, `CityNetwork`, and the `streets` tool's table in
`docs/design/studies/cities-C30/streets.md`.

Mawas's streets are one network; before C35 it was 4 pieces of streets that no street joined to the rest (138 homes on them). The plan joins any piece left apart to the rest by a
lane (along the straight line, or round the plots on the ground's grid), and lays a cross lane wherever the walk by the
streets from one street to the next one beside it would be over 1.6 times the line across, the cross lanes 45 m or more
apart: on open ground before the houses and in each round of filling (52 here), and through the house rows after them,
the house or two in the way laid again along the new lane (34 here); 2 joins of a piece left apart. A walk between two doors 30 m or more apart
is now, at the middle, 1.40 times the straight line (1.44 before), and 62% of such walks are within 1.5 (54% before).

Every street, lane and bridge has a name from the world's syllables (C30's names) and its kind's word (Street, Lane,
Stair, Terrace, Gallery, Dike, Rib, Girth, Walk or Gangway, Bridge): 173 by their own names, 32 short joins by the
name of the street they join, so a person gives the way by names.

## Zoning and its reasons

`bone.zoning`: "by the wind: the try-works downwind at the tail on the wrack, the skull end upwind for the rich".

- **On the water** (within 8 m of the sea): the spine slip, the try-works, the kelp drying racks and the fish
  landing (`BuildingType.water`). The try-works needs the water to wash and the shore to haul up to.
- **Smoke downwind**: the try-works and the oil store smoke and stink (`smoky`), so they go downwind, at the tail
  on the kelp wrack, and no house of high standing lies downwind of them; the noisy and the smoky stand 40 m or more
  from the high houses.
- **The market** where the major roads meet, 30 to 250 m from the quay (seed 13: 178 m; it was 448 m before C32, and is
  now drawn back along the way toward the quay, `MarketFromQuayMost`).
- **The great building** on the best ground in sight of the sea: the skull, the island's top (seed 13: the rib
  hall at 21 m, sea on 14 of 16 bearings).
- **Rich and poor**: the rich at the skull end, high, dry and upwind (the quarter "Skull"); the poor low and
  downwind at the tail (the quarter "Tail") in kelp huts. Seed 13: 60 houses of high standing, 162 middle, 73 low.
- **Sacred ground**: the bone garden, 25 m clear of any house (seed 13 lays one, raised as its jaw gate).
- **Gardens and fields**: the free land inside the city (8.8 ha on seed 13), on the kelp wrack (the quarter
  "Wrack").
- **The inn** within 160 m of the quay; the stores within 80 m of the way between the quay and the market.
- Plots by zone on seed 13: dwelling 95%, waterfront 2%, market 1%, craft 1%, civic 1%, store 1%.

Seed 13's quarters: Tava Bay (market), Samuta Quay (harbour), Newa Tail (poor), Perith Skull (high), Salok Try-works
(works), Fane Wrack (fields). Its named streets: Pel Street (major, 48 m), Kevak Spine (major, 96 m), Nemu Cross (major,
66 m), Hata Road (major, 484 m).

## The works, laid and absent

Every works, yard, store and sacred ground the theme names is laid on seed 13 (`works absent: none`): the spine slip
(the yard, where the ship is ordered), the try-works, the baleen screen-house, the oil store, the kelp drying racks, the
fish landing, two bone stores and the bone garden. Where one lies off the major roads a **works spur** joins it to them:
4 on seed 13, the most of any city in the table.

## The recipes each building is raised from

Every building type names the kit recipe in `City/BoneKit.cs` it is raised from (`BuildingType.kit`, C32), and since
C36 each is a recipe of its own name and shape, none borrowed and none merged (`architecture.md` has the table).

## Its island and its hinterland (C95)

The user, 2026-11-30: "City should be like 10% of the island area in most cases. The rest of the island exists to
support the city." The bone city lives by the whale, not by trade alone, so its island is grown until the city is
about a tenth of it (`CityIslands`), **outward round the city, as one island** (the user, 2026-11-30): the island keeps
its own ground and its city as laid, and **grown land**, a broad rolling island of its biome, rings the city's landward
side, its harbour still opening on the sea. Mawas's whalefall crescent from 72 to 195 ha (the city 22.7 ha, a share of
0.32 to 0.12), its bay kept; Rik's downs from 177 to 195 ha (0.14 to 0.13). Its hinterland (`Hinterland.Plan`, accepted by the user) is what the whale city's own ground can give:
gardens of beach rye and sea kale nearest the city (12%), fields where its island is farmed (22%: Rik's downs; on a
whalefall, ice or organ-pipe island they are gardens too), pasture (15%), woods where trees grow (10%: else pasture),
the **kelp wrack** along the shore within 60 m of the sea (10%), and a bone quarry in the highest hills (3%), the rest
wild. Mawas's 169 ha of hinterland: gardens 57, pasture 42, wrack 17, quarry 5, wild 47 ha; two villages, seven
farmsteads, three fishing hamlets, 6.6 km of road and path from its gates. Timber and grain are still bought
(`goods.md`). Pictures before and after: `docs/design/studies/C95/`.

## Its towns

Laid after Mawas by the fading rule (`towns 13 bone`): the near town **Nirath** (share 0.21, an ice-bound skerry)
takes the bone city's plan, house, roof, colour and mark: 393 people, 78 houses, no bone garden (no ground fits it).
The middle town **Ketapak** (share 0.49, lantern moss) keeps the bone house, roof, colour and mark on its own caps plan:
341 people, 68 houses. The edge town **Zeser** (share 0.99, at the edge with Tagol, singing bamboo) keeps the spine and
ribs, the colour and the mark, under caps roofs and cap houses: 381 people, 76 houses. None has a yard: the ship is
ordered at the bone city's.

## This city's twist

The plan is the animal: one long spine and ribs that all bend the same way, toward the tail, as a whale's ribs do.
A visitor can tell which way is up the city without seeing the skull: walk a rib toward the spine and the rib's bend
points you to the tail. No other city has every rib curved, and curved the same way. Its zoning runs the same line:
high, clean and rich at the head; low, smoking and poor at the tail.

## From above

Seed 13's Mawas, from `docs/design/studies/cities-C30/city-seed13-bone.txt` (made again for C32). North is up, a column
is 6 m and a row 12 m. The key: `~` sea, `.` beach, `^` cliff, `,` gardens and fields, `_` pans, `o` caps, `*` market,
`Q` quay, `#` major road, `=` minor street, `-` lane, `:` bridge, `|` the bank; plots by zone: `W` waterfront, `M`
market, `C` craft, `S` store, `G` the great building, `V` civic or sacred, `D` dwelling of high standing, `d` dwelling,
`p` poor dwelling.

```
~~~~~~~~~~~~~~~~~~...........~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~~~~....... ....~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~~~....... pp.....~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~~~......ppp ppp--.~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~~......ppppppp.....~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~~~..WW.pppp-pppp....~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~~.....WW ppppp   ....~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~~....ppppppp     .....~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~~....ppppppp      .....~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~~....pppppp        .....~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~~WWW.pppppp         .....~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
~...W.-pppp          .....~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
.W...                .....~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
WWWWWW                ....~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
Q..WWWW               .....~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
-###W##   SSS         .....~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
######pppp SSS        ......~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
#########ppS##         .....~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
##########p##p  SSS ###p.....~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
##############pp SSSp##*****..~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
################pp###*********.~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~.
##################ppp**********.~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~...
##########dddd#######*********##..~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~......
#########  ddd########*******MM#####~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~......  
#####      ddd####dd###MMM#--,M..######~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~.......    
#          ddd###dd==ddMMMCM-----....####~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~.......       
             ###d--====CCCC---,dddd-...####~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~........         
             ###===-ddd==dddddd----,--...#####~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~........            
            #####,d==dddddd=dddddddddd---...####~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~........                
            #####d,CCCd==d,,,====ddddddddd-...######~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~....======,,,,               
          dddd###,,CCCddd=======,,,==============.######~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~........===,,,======               
           ddd####ddd--d,,,,ddddd============,---.....######...~~~~~~~~~~~~~~~~~~~~~~~~..............===,,,,,==,,,==              
             ######ddd-,,--d-ddddd,,dd,d,dddVVVVVdddddd=..################.,,,...................,=====,,,,,,==,,,==              
             ###,##dddddddddd,-,---d---dddddVVVVVdddddd--,,,DDDDD...........,...........,,,,,,,,===,===,,,,,,==,,,,               
           d d##,##ddd-,,,,ddd=ddddddd,d,,,,VVVVVddddd==,DDDDDDDD-DD-----=======,,,,,,,,,,,,,,===,,,==,,,,,,===,,,,               
           ddd######dd,-,dddd==dd,,,,,,,,,,,,,,,,ddddddddDDDDDDDD,,DD,,,,,....,,===========,===,,,,,==,,,,====,,,,,               
              d######ddd--,,===dd,,,,ddddd,,,,,,,,,ddddddddDDDDDDDDDD,,DDD.....==,,,,,,,,,===,,,,,,==,,,,,====,,,,                
             d d######ddddd-=d=======dd=ddddd,ddd,,dddd============DD==DDD=,,,,==,,,,,,,,,,,,,,,,,,===========,,,,                
              d ###,dd##dd,,==,dd,,,ddddddd===ddd,,,,,=DDDDDDD,,==,,,==,,,,,,,,==,,,,,,,,,,,,,,,,,,==,,,,==,=======               
              dddd##dddd###ddd-ddddd,dddddddDDDD,,,,,,========,,==,,,==,,,,,,,========,,,,,,,,,,,,==,,,,,====,,,,                 
               dd ###ddddd##dddddddddd,,,,,,,,D,,,,,DDD=,,=================,,,==,,,,================,,,,,==,,,,,                  
                 dd###-d--=####dd,d-,,,,,,,,DDDDD,,,DDD=,,,,,,,,==,,,==,,,,,,,==,,,,==,,,==,,,,,,,,,,,,,==,,,,,,                  
                 ddd##ddd-==ddd##dDD--=====================================,,===,,,,==,,,==,,,,,,,,,,,,,=======                   
                 ddd##ddd---dddD###DDDD---DDDD,,,==,,,=DDDD==,,,==,,,==,,,,,,==,,,,,==,,,==,,,,,,,,,,,,,==,,,,                    
                 ddd##dddddd--DDD###DDDDDDD,,,,,,==,,,,,,,,==,,,==,,,==,,,,,,==,,,,,==,,,=======,,,,,,,==,,,,                     
                 ddd#dddddddd,--DDDDD###DDD,,,,,,==,,,,,,,,==,,,==,,,==,,,,,,,,,,,,==,,,==,,,,==============                      
                  d##ddd-ddd,,,DD-DD,D,D#GGGG,,,,==,,,,,,,,==,,,==,,,==,,,,,,,,,,,,==,,,==,,,,,,,,,==,,,,,                        
               d d###dd  ,,,,,,,==DDD-D,,GGGG,,,,=====================================,,==,,,,,,,,,==,,,,                         
              dd###d d     ,,,,==,DDDDD,,GGGGG,,,,==,,,,,,,==,,,,,,,,,,,,,,,,,,,,,,===========,,,,,==,,                           
              dd##dd        ,======,,,D,,,GGGGG,,,==,==================,,,,,,,,,,,,==,,====,,===,,==,,                            
             ddd##ddd         ,,,,,====,,,,GGGG,,,=======,===,,,==,,,,===,,,,,,,,,,,=====,,,,,===,==                              
             ddd### dd  d        ,,==,====,GGGGG,,==,,,,,,===,,,==,,===,===,,,,,,====,,,,,,,,,,,==                                
               ddd#####dddddd     ==,,,,,====,,,,,===,,,,,==,,,,=====,,,,,==,,====,,,,,,,,,,,,,                                   
               d     #d###dd          ,,,,,,====---,==,,,,,,,,====,,,,,,,,,====,,,,,,,,,,,,,                                      
                     ddd d##             ,,,,,,,,,,,,===,,,,===,========,,,,,==,,,,,,,,,,                                         
                        dd                   ,,,,,,,,,======,,,,==,,=================                  --                         
                                                   ,,,,,==,,,,,,==,,,,,,,,,,,,, =                     -                           
                                                         =      ==                                ---                             
                                                                                              ---                                 
                                                                                            --                                    
                                                                                         --                                       
......                                                                                  -                                         
..........                                                                             -                                          
~~~~...........                                                                       -                                           
~~~~~~~~.............                                                                -                                            
```

## By the water (C41)

No street, market or door lies where a wave reaches: the sea runs up this city's shore to 1.20 m (the surf's highest
run-up; the game has no tide), and nothing is laid under that and 0.3 m. A street the plan lays by the water under that
line is raised to the quay's height (1.5 m over the sea), ramped at its own grade: an embankment banked to the sea, or a
quay walled where a boat floats alongside. In Mawas (seed 13), 1788 m of its 13.6 km of streets lay under the reach
before; now none, with 2062 m of embankment and 26 m of quay, 3 moorings; 74 doors raised to the line or over the ground
heaped by them (`CityShore`; the table and pictures: `docs/design/studies/C41/`).

## As the user answered (C37)

The user's answers of 2026-11-26 (the table of the nine: `docs/design/studies/cities-C37/README.md`). In Mawas (seed 13):

- **Name signs** on main and side streets only, a lane named in speech with no sign: 346 corner signs before, 122 after.
- **More workplaces:** the quay and 3 quay landings along the waterfront, and 17 workshops among the houses
  (the city's own workshop, `KitWorkshop`): 28 workplaces before, 43 after; at their own door 370 of 1331 (28%) before,
  15 of 1331 (1%) after; game hours walked a person a day 1.25 (3.07) before, 1.54 (3.00) after (the most in brackets).
- **The middle walk** between two doors 1.404 before, 1.323 after (the cross lanes 35 m apart).
- **The yard:** a new ship is ordered here (one of the seven shipbuilding cities, D34's one price); its yard mends and refits (2 sailcloth, 3 flax and 4 hours a size).

## Where the main roads meet (C97)

Describes: `CityPlaces` and the `meets` tool's output and pictures in `docs/design/studies/C97/`.

Every meeting of main roads is a place (the rule: `../README.md`, "How a city's main roads meet"), and no main road is
laid to another's nearest point only because it is nearest: a works road, a join between pieces of main road, the road
to the rib hall and the road out each run to a place (the market, or a well, square, shrine or yard already there), on
from the dead end of another works road, or meet a main road near square away from its ends and from the other places;
so no main roads fork under about 60 degrees and no place is laid over 30 m round.

**The bone city's places** (the user, 2026-11-30):

- **The market**, where the spine, the cross, the main street from the quay and the roads to the rib hall meet.
- **A well and a trough** where main roads meet among the houses (a well-head and a stone trough beside it).
- **Kelp stalls** where main roads meet within 60 m of the quay ("where the catch comes in"), and at the market's mouth
  where two of its roads leave it so close that their edges part past its edge (a square of kelp stalls).
- **Jawbone benches** in a yard where main roads meet within 45 m of the rib hall.
- **A shrine with the ambergris censer**: of a city's wells, when it has two or more, the one nearest the bone garden
  (its sacred ground; the rib hall where there is none), the censer burning in the widest gap between its roads and a
  jawbone bench either side of it. One shrine a city.
- **A gate's yard** inside each gate of the rib wall where a road leaves the city, when 8 m or more round it is free
  of every plot and place (up to 12 m): a trough for the beasts coming in and a jawbone bench.

In Mawas (seed 13): 6 meetings of main roads (7 before), at 61 to 102 degrees (18 to 93 before; the road left in their
sharp wedges 724 m2 before, none now): the market; Har Shrine (18 m, its censer) where the road to the rib hall leaves
the main street from the quay; Nili Square (kelp stalls, 12 m) by the quay; Virith, Ninen and Petak Wells (12 to 14 m) among the houses
west of the market; and Tanes Gate (12 m), a gate's yard inside the rib wall. In Rik (seed 1): 3 meetings (2 before):
the market (its spine and main street 42 degrees apart, parting inside it), Samur Shrine (12 m) on the spine and Kamerar
Well (22 m) on the road out; no gate's yard (its three gates are lanes', with no room) and no square of stalls (no main
road meets within 60 m of its quay).

## Squares (C42)

- **Squares promised:** 1: the market, the widest bay between the rib lanes (no rib is laid within its radius and half a rib more: "the market is the widest bay", above). The plan lays it as a square (`CityArea` of kind `market`, the market's radius, at the
  market; `CityYard.Squares`), so play paves it as one; before C42 no city's plan laid its market as a square.
