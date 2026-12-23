# Home's hill and woods (#202)

The home island before and after `-home-planted` (off by default), drawn without Unity by `tools/ashore-bench/` from the game's own ground, plants, paths and
shaders. The sea, the village's plain colours and the palms' gloss are stand-ins.

| Picture | What it shows |
|---|---|
| `see-first-1.jpg` | the seat at the top, and the way one came |
| `see-first-2.jpg` | by the stream in the old wood |
| `see-first-3.jpg` | the last bend: the mountain and its falls |
| `before-after.jpg` | ten places, today and planted |
| `places.jpg` | the gardens, the shore, the last leg, 6 km out |
| `hours.jpg` | low sun and dusk |

## What must stay, found first

| What | What was found | Held by |
|---|---|---|
| nuts | no code takes one; the palms by the village and along the shore keep theirs | `HomePlantedTests.TheVillagesPalmsAndTheTernsTreesStay` |
| flax, timber, resin, the raft's logs | none is on home: `Flax.Grows` leaves out an island with a village, timber and resin are the forest island's, the logs the wreck cay's | nothing on home to hold |
| the hill path and its shrine | nothing on it, no trunk within 5.5 m of the shrine | `NothingStandsInTheWay` |
| the village and its spring | nothing laid in its reach or in a made house | `NothingStandsInTheWay` |
| the streams, the pool by the cave's door | nothing in the water, no trunk within 14 m of the pool | `NothingStandsInTheWay` |
| the old camp and the home's other places | kept clear when `homePlaces` is on, as before | by their rounds; no test raises both |
| the terns' and the frigatebirds' roosts | every palm within 45 m stays | `TheVillagesPalmsAndTheTernsTreesStay` |
| the look-out in the red tree | in the village's reach, not touched | `NothingStandsInTheWay` |
| the village's own trees | palms within 46 m of its middle, and its gardens' trees | `TheVillagesPalmsAndTheTernsTreesStay` (the palms) |

## What the people say, made true

- Nel: "Two rows down, forty up." There are forty-two rows. "This bed is lazy. That one is trying." One is; one is. "Taro likes wet feet."
- Kas: "There is a taller tree somewhere." There is not: a test holds it. "The ripe ones are always out on the thin part." They are.
- Vikir waters the path, and it is doing very well: flowers grow along it.
- When the home's places are on, their great old tree is 25 m and would be taller than Kas's (23.4 m).
