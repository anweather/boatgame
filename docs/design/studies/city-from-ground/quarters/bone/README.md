# The bone city's landing quarter, made again

The part of the bone city a sailor meets first, on its own ground (key `bone-landing`): 61 buildings, 56 homes, 146 people.
Drawn by the game's own plain code and pictured with no Unity (`tools/kit-bench/README.md`). Nothing here is in the game yet.

- `plan.md`: how it is laid out and why, the rounds and what was wrong in each, what is weak.
- `kinds.md`: each kind of building against the city's guide, and its cost.
- `town.md`: the town's checklist answered line by line; `town/` has the key map, who walks where at dawn, noon and dusk, and every home's walks.
- `pictures/`: 62 pictures; `views.json` takes them all again. `before/`: the old quarter from three of the same eyes.

**Look first at** `pictures/02-sea-gate-low.jpg`, `pictures/05-lane-dusk.jpg` and `pictures/11-hall-in-dusk.jpg`; then
`pictures/09-stair-low.jpg` and `pictures/i11-skull-low.jpg`.

## Before and after, from the same three eyes

| Eye | Before | Now |
|---|---|---|
| from the sea, low sun | `before/sea.jpg` | `pictures/01-from-the-sea-low.jpg` |
| the landing, low sun | `before/landing.jpg` | `pictures/03-landing-low.jpg` |
| the narrowest lane, low sun | `before/lane.jpg` | `pictures/05-lane-low.jpg` |

## Coming in and walking up

From 300 m out: a ribcage as high as a ten-floor house on the brow, lit from inside at dusk, and beside it a whale's skull with a lamp
in each eye. You sail in under two jawbones 29 m high that cross over your mast. From the quay a street is paved with one
whale's backbone and his ribs stand up on both sides of it. The houses lean in over you on two floors, hides are stretched
across, and behind them the lane is two metres wide: a room with a roof of sails and drying fish. The street bends and opens on the market,
under three pairs of ribs with sails between them. Past the well the same backbone becomes a stair, up inside his ribs and into
his mouth, under the baleen. In his skull there is a fire, and a gallery behind the eyes where you look down the way you came.
Out at the back is the hall: thirteen pairs of ribs, the tallest 30 m, a long fire, red mats, people on the benches. At its far
end, alone, stands the ear bone of the whale. One person at a time sits in it at night and hears her.

## What a builder with Unity does next

1. Merge `feature/home-village-made` first; this branch stands on it. Then compile: no Unity has seen this code.
2. Stand the quarter on its ground (`bone-landing`, ground `bone-bay`) as the stilt and cap quarters are, and walk it with a body.
   The stairs, the skull's floors and gallery and the hall's benches have no colliders of their own yet.
3. Give the game what the bench only pretends: oil lamps that light, smoke (`KitRecipe.smokes`), lit gut windows, falling and lying snow,
   shade under hides (`canopies`). Half of the look is in these.
4. Draw indoors only from near: 540,000 triangles of the 1.86 million are rooms (`within`) and small things (`nearOnly`). From
   far, the plain shape: 232,000 triangles.
5. The people are still figures to judge size by. Put the game's own people at `BoneFolk.All`.
6. The sound: the ghost whale heard from the ear seat, the drums, the bell.

## For the user to decide

What the city's guide says, and what is made here instead. All are recommended.

1. **Streets 12 m, lanes 4 m.** Here 4.6 m and about 2 m: closeness is what the first one lacked.
2. **Low humped houses of one floor.** Here most lean, on two floors with a real stair, turf on their backs; ten are half dug in.
3. **Nothing dug in.** Here the burrows are, against the wind.
4. **The rib hall 17 m high.** Here 13 to 30 m, swelling as a ribcage does.
5. **A backbone up the hill.** Here one whale is the whole way: street, stair and skull. There should be one in the world's bone cities, not one in each.
6. **The jaw gate on the street.** Here it stands in the water and boats sail through it.
7. **The ear seat** is new: one place, one listener, for the ghost whale.
8. **Two gates in the rib wall, at the tail and on the hill,** and seven towers.
