# The cap landing from inside

Every room of the quarter made beside its outside (`../README.md`): 40 homes, the inn, the lantern works and the queen cap's hall.
Before, each home had one table, two puffballs and a lamp in the same places, and a third had an upper floor with no stair.
`homes.md`: who lives in each home, their work and the one thing that is only theirs. `views.json`: every view, to take again.

**Look first at `hall-in-night.jpg`, `weaver-door-noon.jpg` and `three-homes-noon.jpg`.**

## Three homes, as a visitor finds them

- **The weaver's.** The loom fills the left wall, striped purple half way up, the wool basket at its foot. Behind it stands a second
  loom no higher than a child's chest, with a strip of red begun on it; nobody small lives here. Two cloaks hang by the wide bed, one blue, one red.
- **The rope mender's.** Coils over the window, three strands running along the bench into one rope that goes off the end onto the
  floor. A child's bed by the stove. On one wall hangs a rope ladder, rolled up and tied: it is made, and waits for whoever ordered it.
- **The widow's hut.** One bed, a spinning wheel with the thread still on it, a pot kept warm. On a small shelf two cups,
  her own pale one and a purple one, with a light beside them, and a seat drawn up in front.

## What is there

- **A home** is laid out for its household by hand-written people (`CapHousehold`) and a fixed plan (`CapRoomPlan`): big things first, each tried
  round the wall until it hides no window and leaves a way 0.6 m wide to every place one must stand; then the walls, then small
  things in the corners. A bed for each person, a tuff stove or an ember pot on stone, somewhere to eat, food, water, clothes,
  the work half done, and the own thing.
- **Upstairs** in 15 homes: ten treads of shelf fungus grown out of the wall and a last step onto the floor through a hole in it, a rope along the wall, a rail round the hole. The
  upper walls were raised 0.25 m, and the floor lowered 0.2 m, for a head to clear.
- **The store grown on** beside nine homes is now a pantry, seen through a hatch.
- **The inn:** the great stove with a guest's boots before it, two tables, the counter and its kegs, the keepers' bed behind a curtain; up the stair
  outside, a door that stands open now, and four beds under the cap.
- **The lantern works:** caps growing in two beds from pins to full size, the mash vat, the trimming bench, caps hung to ripen, crates packed.
- **The queen's hall:** her own gills spring from the pillar in one vault 13 m up. The moss is thickest at the floor. What drips from
  the gills falls into a still pool; round it lies the count, about two hundred small stones, one for each ring of caps ever found. Two steps of seats
  go round the wall. Two low seats face one another across the pool for those who have quarrelled, the keeper's between them.

## Rounds

1. **First sight.** Things stood where they should, and it was black: upstairs, the hall, the far side of every room. Coals burnt out to white.
   The ceilings showed gaps at the wall.
2. **Light.** The bench lights each room by the game's own shader, the windows and small lamps added. Bundles hung under the caps. Stray grass came up through the floors.
3. **The hall and the walls.** The hall's vault could be seen at last. Cloths and shelves on the walls. A window left open in every home, for the lane outside.
4. **What came through the walls.** A grey trunk stood in two huts: the next hut's root. A washing-line post stood in the cloth
   seller's bedroom, and the store's own roof hung in nine rooms. All moved or cut, each now held by a test. The stairs got a handrail.
5. **Fires and the whole set again**, at full quality: flames shaped, straw and cloth moved off the coals, the lofts lit, shelves that had been left out of the walls put back.

## The light

The bench (`tools/kit-bench`, `rooms`) draws a room with the game's `KitIndoors.hlsl` and its numbers: the daylight falling off from the doorway, the
hearth and one lamp. **Three things in the pictures the game does not have yet:** light through windows, more than one small
lamp or moss light a room, and the low sun coming in at the door. Without them every upper room and the hall are nearly black.
`KitRecipe.storeys` lists them all, room by room.

## What a builder with Unity does next

1. Compile (nothing here has been), then walk the rope mender's house, the harbour master's and the hall.
2. Give the game the three lights above, from `KitStorey`: its box, `doors`, `fire`, `lamp`, `windows`, `small`.
3. Solid walls and stairs. `KitRecipe.rooms` holds the ground floors only, in boxes; for the rest `KitStorey.outline` is the wall's inner line and `KitStorey.clear` the clear floor of each storey. The
   stairs and upper floors need colliders of their own.
4. Draw the rooms only near or through an open door: they are `within`, and left out of the plain level already.

## What it costs

Triangles inside, all of them drawn only near: a cap house 29,000 to 54,000 (30 of them, 1,241,000), a root hut 16,000 to 27,000 (10, 221,000), the hall 125,000,
the inn 61,000, the lantern works 37,000; the quarter's rooms 1,684,000. A person in one home sees that home's alone. From far off the rooms add nothing.

## What holds it

`core/Tests.Islandmaker/CapInsideTests.cs`: a body 1.8 m tall and 0.44 m broad walks on the drawn triangles from each door to every place named, up
the stair and onto the balcony; a bed for everyone and nothing left out; no two homes with four things in the same places; coals over stone, clear of cloth and straw;
nothing of the outside or of a neighbour inside a room; no slit round a window.

## What is weak

- Not seen in the game. The lamps cast no shadow, here or there, so things look a little as if they float.
- Every room is round and some 4 m across, so the kinds of thing repeat (stove, pod bed, round mat) though never the plan.
- The walls are plain skin with one painted line, and close to they look bare.
- Dye and dark cloth go black at night.
- Nobody is in the rooms.
- The own things are small, and some are easily missed.
- The upper rooms hold the beds and little else.

## For the user to decide

- **The queen's vault is inside her foot**, 13 m up, not her real gills 40 m up: from the floor a shaft that high showed only dark. Keep?
- **Homes with no flue** cook on an ember pot, a closed tuff pot of coals. The guide knows only the stove.
- **Every home has one window open**, in all weathers.
