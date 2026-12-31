# The cliff cities' stairs have room of their own (brief 630, 31 December 2026)

Branch `bugfix/city-ground-second`, from `bugfix/city-ground`. **No Unity was here: nobody has seen this in the game.** It compiles as Unity compiles it, and the bench drew it.

**In short.** In the bird cliff cities a stair now steps level off its gallery, climbs beside it in a cut of its own with posts and a rope, and comes level to the next. No stair crosses a gallery, and the row of teeth along the galleries' edges is gone. **Not finished:** the black cone keeps 119 steps, the worst 3.6 m; and looking straight up a gallery's edge one still sees some points of the ground's grid.

| 40 cities, worlds 1 to 8, walked at a player's feet | before | now |
|---|---|---|
| steps over 25 cm, all | 229 | **184** |
| of them in the four cliff cities | 57, worst 9.0 m | **16**, worst 1.0 m |
| steps over 1 m, all | 33 | **12** |
| gaps | 43 | **25** |
| humps | 46 | **35** |
| people lifted or dropped as they walk, worlds 1 to 6 | 93 | **49** of 9,890 |
| people walking through a house | 17 | **12** |
| people standing half over an edge | 12 | **15** |
| houses in the four cliff cities (doors counted) | 769 | **770** |

## The five things asked

1. **Stairs in the cliff cities: done.** The planner thinks of every stair that could join two galleries: straight, along the bend, or turned on a landing. It takes the cheapest that no other way touches. The galleries are joined to the city first, while there is room, and houses are laid last. One gallery, 24 m long, in world 1 finds no stair and is left out before it gets houses; I did not check whether the old plan had it.
2. **The teeth along the edges: done for every gallery, but for the view straight up.** A straight wall was drawn along each cut, and the ground's 1 m grid poked through its top. The walls are gone; the rock has an uneven lip and foot. Squares keep their walls.
3. **The black cone: both done.** The stair over Gannet Terrace in world 4 is gone. At the market people were lifted just outside its broad steps, where the ground still jumped a whole level; it slopes there now. In the cone 33 people were lifted, now 17.
4. **The giant's landing: done.** The same people, but where many stand the next keeps an arm's length. Its test was red and is green. This holds in every city.
5. **Forge Road's bridge: changed, not looked at again.** The lower of two crossing decks now rises to the other. **The ships' gangways: not touched.** They are 27 to 30 cm, an ordinary tread, and a player walks up 36.

**Found on the way:** some people walked in a straight line through houses for up to 300 m, because their way began at the workplace on the list and not where they stood. Mended for all cities.

## Pictures

The cliff city of world 1 from the sea side, before and after:

| | |
|---|---|
| ![](00-face-before.jpg) | ![](00-face-after.jpg) |
| ![](11-stair-with-a-rope.jpg) | ![](12-stair-and-wall.jpg) |

**The ten highest steps of before, found by the reader**, each from the same spot at eye height. Places closer than 20 m count as one.

| | before | after |
|---|---|---|
| 1. Cliff, world 4, 9.0 m: Ledge Gallery | ![](01-before.jpg) | ![](01-after.jpg) |
| 2. Cliff, world 1, 4.2 m: Fowler Gallery, the one I was sent for | ![](02-before.jpg) | ![](02-after.jpg) |
| 3. Cliff, world 1, 4.1 m: a stair stood here, now a house | ![](03-before.jpg) | ![](03-after.jpg) |
| 4. Cliff, world 8, 3.8 m: Kittiwake Gallery | ![](04-before.jpg) | ![](04-after.jpg) |
| 5. Cone, world 6, 3.6 m: **not mended**, no picture | | |
| 6. Cone, world 4, 3.5 m: Gannet Terrace, from above | ![](06-before.jpg) | ![](06-after.jpg) |
| 7. Cliff, world 8, 2.0 m: Fulmar Gallery | ![](07-before.jpg) | ![](07-after.jpg) |
| 8. Cone, world 1, 1.9 m: **not mended** | ![](08-before.jpg) | ![](08-after.jpg) |
| 9. Cliff, world 1, 1.9 m | ![](09-before.jpg) | ![](09-after.jpg) |
| 10. Cliff, world 1, 1.8 m | ![](10-before.jpg) | ![](10-after.jpg) |

Numbers 5 and 6 have no picture at eye height: the bench lays those two cities on another island than the walk does, and I did not find out why.

## What is not right, worst first

1. **The black cone: 119 steps in seven cities**, 12 of them over 1 m. Short streets meet the great stair where it is already climbing. Laying them as stepped lanes saved one step and lifted 13 more people, so I took that back.
2. From straight below, a gallery's edge still shows points of the ground's grid, uneven now. A finer grid there would cost triangles; not tried.
3. In the cliff cities 16 steps are left, 0.25 to 1.0 m, most where a stair meets one of the old main stairs.
4. Three more people than before stand half over an edge: five in the chalk cities where there were two.
5. World 2's cone has one step of 1.5 m where the worst was 1.2.

## Proved

| | |
|---|---|
| `Tests.Freshcity`, all | 358 green |
| Cities' ground, ways walked, floors, people over a day, crowds, sights, the giant (`Tests.Integration.Islands`) | 111 green |
| Crowds, folk, talk, ledges, the cliff's own kit, on the last state (`Tests.Islandmaker`) | 288 green |
| Street beds, squares, terraces, city walls (`Tests.Islandmaker`) | 312 green, **before** the last changes to stairs and people |
| All 87 assemblies as Unity compiles them; the lint | compile; no errors |

New tests: `StairRoomsTests` (five), two in `LedgeWalksTests`. Known numbers made stricter: the cliff's steps 22 to 6 and its highest 6 m to 0.8, people lifted in a world 24 to 15, in a house 6 to 3.

**Not run:** the rest of `Tests.Islandmaker` and `Tests.Integration.Islands`, and the long tests. The time the planner takes and the cost of a frame were not measured.

## For whoever merges

- The cliff's recipe has new numbers (a stair every 60 m, not 40), so `chosen.txt` has two new lines. Kept cliff and cone cities are made anew once.
- The cone city that is held to the bit has a new sum.
- The rules of how people walk changed for **every** town that says its heights, and the arm's length for every crowd.
- See a city's ways from above: `E1794 map <kind> <folder> <world>`, then `core/Experiments/E1794/map.py`.

## What comes next

1. In Unity: one cliff city on foot, world 1 first.
2. The cone's great stair laid with resting places where the terraces meet it.
3. The planner's time in a cliff city, measured.
