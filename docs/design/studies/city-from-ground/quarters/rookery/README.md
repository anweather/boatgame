# The rookery landing (the cliff city of the birds, one quarter from the ground)

Made fresh beside the old city code, which is untouched. `plan.md`: the quarter in plain words, its five, its rounds and what is
weak. `town.md`: how it works as a place to live, with its key map, its flow and every home's walks. `kinds.md`: the six kinds of
building against the guide. The pictures stand here, the kinds' sheets in `kinds/`.

- **Code** (all in `unity/Assets/Boat/Scripts/IslandMaker/City/`): the one shape of the cliff `Grounds/RookeryCliff.cs`, the height map
  worked from it `Grounds/RookeryShelf.cs`, its test ground `Grounds/RookeryLandingGround.cs` and `RookeryLandingDrawn.cs`; the plan
  `Villages/RookeryLanding.cs` and its walks `Villages/RookeryWalks.cs`; the drawn face, stacks and birds' ledges `RookeryFace.cs`, the
  birds `RookeryBirds.cs`; the kinds `RookeryLandingKit.cs` from `RookeryParts.cs`, their insides `RookeryRooms.cs`; what stands between
  them `RookeryLandingWorks.cs`. Ground key `rookery-landing`.
- **The plan sheet:** `dotnet run --project core/Islands -c Release -- rookery-landing <plan.png>`; the maps and walks: `... rookery-landing
  town <folder>`; every picture's eye, aim and field of view as the bench wants them: `... rookery-landing views`.
- **The pictures:** `node tools/kit-bench/scenes.mjs docs/design/studies/city-from-ground/quarters/rookery/views.json <folder>` (`--only`, `--fine 1`), its eyes and lights in that file.

## What a builder with Unity does next

1. Compile (nothing here has been compiled by Unity), then picture ground key `rookery-landing` with `tools/measure/city/ground.mjs`.
2. **The face needs a collider.** What one walks on along a gallery is the drawn face's floor (`RookeryFace`), not the height map: the map is cut
   down to the floor of each room below, so it is a pit under the walk above. The stairs, decks, flags and rails need theirs too.
3. Walk it: every door, the stair to each upper room, the two stairs up the face, the hall, the lookout.
4. The lamps are the bench's (`KitRecipe.glows`); the game has yet to light them. The rows of lights are half of what this city is at night.
5. The birds are still. They want to be instanced and to move: the dusk flight home is the city's own hour.
6. Distance levels: the plain form is 0.6 million triangles, against D53's 150,000; the face, the yards and the gallery edges first.
7. The rope lift stands and hangs its basket; riding it is a thing to build (`open-questions.md` in the guide).

## For the user to decide (the guide is not changed)

- **Rock scraped bare where people live, white where the birds have it.** The guide says the whole cliff is white. Here the guano is dug off round the
  galleries and the stair, so white fronts and the white zigzag stand out from the sea. Keep?
- **One rare colour, the yolk's yellow** (the gannet's head, a few doors, the lifts' wheels, a quilt's squares). The guide names none.
- **The hall is bigger:** 23 m wide and about 14 m high, the guide's 18 and 8.5; at 8.5 it cannot be seen from the sea. A great white gannet over its doors.
- **The hall stands at 46 m,** not 81: the quarter shows the climb to it in five flights, and the prow goes on to 107 m above.
- **Two stairs, not one.** With only the zigzag, the western homes had a walk of 260 m to a children's green; the Nest Stair closes the loop.
- **Galleries 9 to 10 m apart,** the open question's 8 m and a little more, for two floors under a walk.
- **Streets are 5 m, not 12:** nothing on a cliff's foot shelf needs 12.
- **The five** in the guide's `plan.md` say "not yet": this quarter's could be its first.
