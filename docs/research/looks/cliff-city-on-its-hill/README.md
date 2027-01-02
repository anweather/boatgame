# The cliff city stands on its hill (707)

Behind `-city-on-its-hill`, **off** by default. 2026-12-31. Branch `look/cliff-city-on-its-hill`, from `stack/play-full-speed-6`.
**Drawn by the ashore bench with the game's own shaders. Nobody has opened this in Unity, and no frame was timed.** It compiles as Unity compiles it.

![The quay, before and now](1-quay.jpg)
![The terraces and the stair from the quay, at the picture's own size](6-terraces.jpg)
![The great stair from its foot](4-great-stair.jpg)
![The shore and the yard's long wall](5-shore-and-long-wall.jpg)

[The bay](2-bay.jpg), [a gallery](3-gallery.jpg), [the quay now at full size](full-quay-now.jpg).

## In short

- **The great road is a stair in the hill:** walls either side, a pier every 7 m, worn pale in the middle, a long tread to rest on now and then. **It still runs in the same straight line: it has no new bends.**
- **The rows stand on terraces:** walls under their ledges, built-up space or yard walls between houses, sheds and racks behind.
- **No draws were added:** 404 at the quay where there were 412, 181 from 300 m where there were 183.
- **Nobody new is held and every door that was reached still is**, in the two cities where both were asked.
- **There are no photographs beside it**, which you asked for: Wikimedia Commons and Openverse answered "too many requests" each time.

## What was asked

| | Asked | Now |
|---|---|---|
| 1 | the road cut into the hill: wall, kerb, bends, landings, steps, pale middle | all but **bends** |
| 2 | terraces, stairs and yards that tie the houses to the rock | terrace walls and yards, yes. The small stairs between rows are as they were: 699's kit was not merged, it does not do ground steeper than 80 in 100, and these stairs are hewn already |
| 3 | the great blank walls | the yard, store, works and three shops have buttresses, shutters, nest ledges, washing and an outside stair. **The tall pale wall left of the stair's foot is untouched** |
| 4 | the lawn by the quay | trodden earth, boats drawn up, nets, boulders, huts, tufts. Grass is left farther along |
| 5 | roof lines from the bay | upper rooms, stepped fronts, frames, cleits and flues |
| | from the quay, the bay and a gallery, before and now | yes. The gallery changes least |
| | beside two or three photographs | **no** |
| | no more draws, 120 frames | draws, yes. **Frames: not measured** |

## What it costs

World 1's cliff city, counted by `city-draws` with the city's own rock on.

| | before | now |
|---|---|---|
| draws at the quay, shadows with them | 412 | **404** |
| triangles at the quay, in the picture | 367,936 | 420,513 |
| triangles at the quay, in the shadows | 162,426 | **258,858** |
| draws from 300 m | 183 | **181** |
| triangles from 300 m | 137,384 | 190,262 |
| meshes held, whole city | 48.9 MB | 58.6 MB |

The draws were 579 at first. They came down because each new piece joins a tile that has houses already, and because this city's houses now wear fewer stuffs. **That changes the houses too:** doors and cord are the same scrub wood, all turf is the old turf, and the huts' black courses are basalt blocks.

## Can a player be held?

| City | held before | held now | doors come to, before and now |
|---|---|---|---|
| world 1 | 1 | 1 | 203 and 203 of 213 |
| world 8 | 0 | 0 | 175 and 175 of 183 |
| worlds 2 and 4 | 0 | 0 | not asked |

- The one in world 1 is the slot of 1.8 m² by the quay (597.7, 238.6) that the sixth build's report names. I did not fill it.
- My first walls made three new traps, one in world 1 and two in world 8. Both causes are mended.
- The 10 and 8 doors not come to are the same number without the switch; I did not look into them.

## What is not right, worst first

1. Never seen in Unity, no frame rate. The shadows' triangles are up by 59%, the likeliest thing to cost.
2. The road is straight.
3. No photographs, and no strangers were asked: the judgement of the pictures is mine alone.
4. The tall pale wall left of the stair's foot still ends in the air.
5. Past 40 m the stair loses its dark edge stones in one step.
6. The stair's treads are painted in large soft blotches close to the eye.
7. On the green, the trodden ground ends about 50 m either side of the quay.

## What comes next

1. In Unity: start 11 with `-city-on-its-hill`, the frame rate at the quay and in the bay, with and without.
2. Bends: they need the planner (`MainWays`) to lay the way anew, which moves plots and people's homes.
3. The tall wall by the stair, and fallen stone in the slot.
4. Two or three photographs: I would have looked for Fira's steps on Santorini, Manarola and Positano.

## Checks

- Passed: `CityOnItsHillTests` (5), `CityOnItsHillHoldsTests` (2, four minutes, long); the cliff city's rock, ways, ground and people (with the five, 22 in all); 169 of the island maker's; all 123 of `Tests.World`.
- Lint: "no errors". All 88 assemblies compile as Unity would. No shader was touched.
- Not run: the rest of the core set, the Freshcity set, the other places of the long held tests.

## To do it again

    node tools/ashore-bench/bench.mjs draw 1 538771536 <folder> --city lived --houses --plants --trodden --underfoot --land-first --life-first --cliffs --layers --city-rock --no-columns --on-its-hill --size 1920x1080 --hour 11 --eyes "686:251:3.3>612:196:17,745:300:3>560:230:34,530:251:1.65>529:225:2.5,607:248.3:1.65>575:259:3,680:225:2>660:180:4"

Leave out `--on-its-hill` for before. Draws: `ashorelaid.dll city-draws 1 cliff -land-first -paved-streets -squares-lived-in -chalk-houses -city-houses-whole -life-first -city-rock -broken-cliffs -cliffs-in-layers -city-on-its-hill`.
Held: `HELD_WITH="-city-rock -city-on-its-hill" dotnet run --project core/Experiments/NoPlaceHolds -c Release -- ask 1/cliff --cell 0.25`. Ask `1/cliff`, not the island's number: that asks the bare island without its city.
