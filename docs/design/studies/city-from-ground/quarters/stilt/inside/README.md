# The stilt quarter from inside (2026-12-23)

The user saw the quarter's outside ("looks amazing"), then asked for the rooms: "it seems almost too good to be true". It
was: rooms were empty but for the floor. Now all 37 homes are furnished by who lives in them, the two stores are full on both
floors, and the tide temple has a heart. Everything here was made and pictured without Unity, and **Unity has not compiled it**.

## Look at these first

1. `pictures/10-temple-low-sun.jpg`: the flood post in its well, and the stair winding round it.
2. `pictures/01-door-driver-night.jpg`: a home by its fire and its lamps.
3. `pictures/07-candle-maker-door.jpg`: a home that could be nobody else's.

Then `18-sisters-door`, `12-raft-door`, and `17-three-homes-ground` for the plan of three homes side by side.

## What one finds

- **The stilt driver's.** Your knee nearly meets the fire: a black box of mud on legs, crabs smoking on a rack over it. A mangrove
  pole lies on trestles with one end cut to a point, chips all round and the great maul beside it. Straight ahead the water door stands open on
  the channel. Up the steep stair three sleep under the thatch, heads to the ridge. On its own shelf is the drum the pile gang keeps time by.
- **The candle maker's.** Two rows of candles hang drying along the wall, the dipping pot black under them, a basket of wax and
  cut comb by it. The bed is under the loft and the water jar by the stair. A heron poured in wax stands by the door. It has never been lit.
- **The first raft.** You duck in. One bed of poles takes the whole back of the hut and four lie on it side by side; the fifth
  sleeps in a hammock slung over them. Each jar stands behind a rail and the poles are lashed to the roof, since the floor moves. In the corner is
  a mangrove seedling in a pot, floating with them.
- **The tide temple.** A red cloth leads in under the great dark roof to a ring of candles, and inside the ring is no floor: the water
  is there, moving. A black post stands in it with every great flood cut and named. The oldest marks are lowest, and the worst is over your
  head. Strings of shell hang down the well from the lookout. The first canoe is slung under the thatch.

## How it is made

| File (`IslandMaker/City/`) | What |
|---|---|
| `StiltThings` | what stands, hangs and lies in a room: beds of six sorts, hearth, table, jars, shelves, clothes |
| `StiltTrades` | 24 trades' half-made work and tools, and the one thing in each home that is only theirs, in words too (`Said`) |
| `StiltInside` | where each thing stands: `StiltRoom` puts it nearest to where its household wants it, never in a door's swing, over a window or in the roof, and never where it would cut off the way to another |
| `StiltHeart` | the temple's well, flood post, winding stair, lookout, blinds and seats |

- All furniture goes in the recipe's `inside` list. `KitMesh.AddInside` lays it in the settlement's furniture part, which the game
  draws only within 22 m (`QuarterPieces.InsideTo`). The plain far shapes have none.
- `KitRecipe.lits` hands over each room and loft as a box with its doorways, windows, hearth and lamp, for `IndoorLight.Lit`.
- `dotnet run --project core/Islands -c Release -- stilt-quarter rooms "candle"` lists a home: its beds, its light, and what stands where.

## Counts

| | |
|---|---|
| homes, people, beds | 37, 184, one each or more |
| homes with a loft reached by a stair | 22 of 27 houses (the inn among them) |
| furniture, triangles, all the quarter | 648,000 |
| in one house, the most; in a raft hut, the most | 35,000 (the inn); 12,000 |
| in a store, the most; in the temple | 36,000; 10,500 |
| the quarter without its furniture, whole; plain far off | 1,401,000 (was 1,352,000); 316,000 (was 312,000) |

## Held by tests (`StiltInsideTests`)

A body 1.8 m tall is walked from the door over everything drawn. It comes to every bed, every loft, every water door, the stores'
upper floors and the temple's lookout, and never knocks its head. (In a raft hut it goes bent to 1.5 m, by the hut's own height.)
Every person has a bed. Every fire lies on its stone, with a mud board between it and the thatch. No door swings into a thing, no post stands
through a piece of furniture, no two homes are laid alike, and furniture is drawn only near.

## Rounds

1. **First stand.** Wrong: walls shimmered, flames were white blobs, night was black, the store was black, floors were striped, blankets were slabs.
2. The light's boxes made wider than the walls, a small fire's glow let reach the back of the room, folds in the blankets.
   Wrong: a slit at the raft's eave and under the water doors, the temple's light not from its water, bare lower walls, a door's leaf over a window.
3. Mended, with mats on lower walls. The tests found a loft nobody could climb to (clothes hung at the stair's foot), a post in a doorway and a basket
   in a door's swing.
4. The temple's mat and red cloth, a low sun let in at the doors, the joint of gable and roof covered.
5. The whole set. The outside looked at again: the temple's roof had gone dark (counted as indoors). Mended.
6. The whole set again. A stair's post stood through the driver's table. Mended, a test written for it, and the set retaken: these pictures.

## What is weak

- **The temple's hall is dark at noon**, as the game's rule for rooms makes it. Its seats are thin on so wide a deck, and nobody sits there.
- **The raft does not rock yet.** Everything is stowed for it, and the bench can tip it (`rock` in `views.json`), but nothing moves it in the game.
- **The hearth is one shape** in every house but the smallest. It is the biggest thing in most rooms, and its four posts look alike from home to home.
- Blankets are still folds of board up close. Leaning, sitting and sleeping people are not there.
- The stores' upper floor is dim, and their goods stand only along the walls.
- Out of most windows one sees the propped shutter first, and little of the lane.
- The market shops' open fronts are as they were. Only their rooms behind are new.
- The water in the well is the bench's stand-in.

## What the user may want to decide

1. **Low sun through a door.** The game keeps the sun off all indoor faces, since it leaked through thin kelp walls. Three pictures here
   (`10-temple-low-sun` and both `19-`) let it in, and `22-noon-sun-leaks` found no leak through these walls. Recommended: let it in, for buildings with whole shells.
2. **The temple's well and winding stair are new.** The guide has the marks on the outer posts and a long ladder. Those marks are still there.
3. **Bunks and lofts are new.** The guide has mats on the deck, rolled up by day. Five to seven people do not fit so in these houses.
4. **Six plots changed a little** so that everyone has a bed and a table: the second sister's, the ropemaker's, the shell burner's, the widow's and the
   netter's grew by 0.5 to 1.1 m in depth, and the twins' raft is wider and shorter.

## What a builder with Unity does next

1. Compile. Nothing here has been. `KitIndoors.hlsl` has a new list of windows (`_KitRoomPane`); while `_KitPanes` is 0 every other room is lit as before.
2. Feed `IndoorLight.Lit` and `IndoorLight.Windows` from the nearest 16 `KitRecipe.lits`. Mirror x where the building is
   mirrored, and grow each box by `KitLit.Out` and `OutUp`: a wall's face right on the box's side shimmers. `tools/kit-bench/Meshes/Scene.cs`, `Lit`, does all of it.
   A room's fire is never brighter than its `fireMost`, so that its glow reaches the back wall (`KitGlow`).
3. Colliders from `near`, `within` and `inside`. The stairs' steps are 0.18 to 0.21 m high.
4. Rock the raft huts: about 2 degrees, slow, about the raft's middle.
5. Picture `views.json`'s eyes in the game beside these.

## Taking the pictures again

```sh
node tools/kit-bench/scenes.mjs docs/design/studies/city-from-ground/quarters/stilt/inside/views.json <folder> [--only 01,09]
```

An eye may be named `in` a building: x along its front, up from its floor, z back from its front. `cut` leaves out all that is higher.
