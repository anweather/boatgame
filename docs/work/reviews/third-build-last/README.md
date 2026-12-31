# Three things the third build showed

Brief 640, 31 December 2026, branch `bugfix/third-build-last`, on `stack/play-full-speed-4` with `stack/play-full-speed-3` merged in. **No Unity was here: nobody has seen any of it in the game.** It is tested as rules, compiled as Unity compiles, and the hall was pictured on its web page.

**In short.** All three points are built. The castle town's rooms have their light from the first moment and no wall of the hall is black by day; coals and lamps that were brown lumps glow; whoever comes along sits at the raft's side.

## 1. The hall

![The hall by day on its page, before and now](pictures/hall-by-day-before-after.jpg)

(Left the page's older picture, right today's. People stand with their arms out on the page now; the branch this one began from does the same.)

- **The jump:** the light of the 14 rooms is laid beforehand and shipped, `Resources/CastleLight/rooms.bytes`, 1.1 MB. The game reads it instead of working it out, so the grey minutes and the work on nearly every core should both be gone. How long the reading takes in Unity is not measured.
- **It fits the hall as built:** a test compares the file with the rooms' walls, things, windows and fires, and is red as soon as one is moved. Another lays one room anew and compares. After a change to a room: `dotnet run --project core/Experiments/E1824 -c Release -- light unity/Assets/Resources/CastleLight`, half a minute.
- **The black wall** is the one behind the lord's table, towards the hearth. The fire was a single point, and the hood of the hearth cut it off there with a hard edge; by day nothing else lit that wall. Two things changed:
  - A fire is as wide as it burns, so its shadow fades over metres.
  - The wheels of candles under the roof, which were already drawn with a halo by day, now give a fifth of their light by day. This changes the look by day of every room with such a wheel: hall, library, armoury, lord's chamber, noble house.
- By the numbers, by day: firelight in that corner was about 0.003 where the wall beside it had 0.2. Now the darkest spot of the wall has 0.11 and the middle 0.27, and nowhere does it change by more than 1.7 times in half a metre.

## 2. What should glow and did not

The kit's materials have the word for a glow switched off, so a colour given to it was never seen. These have a glow of their own now, by a number the kit's shader already had a place for:

| Found | Glow | Halo as the raft's lamp |
|---|---|---|
| The coal of the hoop game | yes | yes |
| A hand too hot from it | yes | no, it is skin |
| The pot's coals | yes | yes |
| The lamps with a lid, in hands and in windows | yes | yes, within 25 m; beyond it their point of light, as before |
| The late boat's lamp and the one on the stake | yes | had it since the PC's mend |
| **The castle town's fires, coals and candle flames** (another cause: their glow was multiplied by a number that is nought outside the cave cities) | yes | had it |
| The crew's lamp at the cave city's gate; the oil fire on the mountain | no | yes |

The new halos are smaller than the raft lamp's, except the oil fire's. All but the gate's, which hangs in the dark, are fainter by day. A test refuses the old way of asking.

**Left, for they are drawn into larger shapes:** embers in the ship's stove, the shipyard's hearths, the homes' hearths and several towns' fires (look `Ember`) are painted red and do not shine.

## 3. Whoever comes along

![Where they sit; bow at the top, blue what the rower sees, green what the helm sees](pictures/where-they-sit.png)

- **Why:** with a shelter, a rack, a box and a cask on the raft, the freest place left was in the middle, between the rower and the steering oar.
- **Now** the view aft of whoever rows and the view ahead of whoever steers are kept free. A bare raft seats them by the port side, a full one in a corner of the bow, behind the rower's back. Tried for all eight ways she can be built and four crews.
- Only what she really has counts. When something is built where they sit, they get up and walk to another place, and they walk to the rudder and back too, where they jumped.
- **Kept as it was:** the child with a hand on the rudder sits beside whoever steers, in the rower's view, for the minute that lasts. Asleep against the mast they lie in the middle.

## Right, not right, next

- **Right:** see "Tests" below; the lint has no errors; all 88 assemblies and the kit's shader compile as Unity would.
- **Not right, worst first:**
  1. Nothing was seen in Unity. How bright the hall is by day, how strong each glow is and whether a halo in one's own hand is too large are set by numbers alone.
  2. In the bow corner they are 15 degrees beside the way ahead. Sitting they are lower than a standing helm's eye; when they stand up they are seen there.
  3. On the way from side to bow they step over the oar, rowed or not.
  4. The homes' rooms and the ship's hold still work out their light at the start, as before.
- **Next, for the PC:** the hall at noon in the first minute, and its frames beside the bay's; the coal and the pot by day and at night; the child aboard with everything built, rowing and steering.

## Tests

- **Whole and green:** `Tests.` Castletown, Castleinworld, Castlelived, Dark, Between, Boats, Land, Kit, Materials, Air, Save, Crossing (2 skipped), Sound, Wing, Citykind, World, Editor, and Integration: Save, Voyage, Everything, Holds. Castletown ran after the change to the fires and before points 2 and 3, which do not reach it.
- **Red, and red on the branch this one began from too:**
  - `StartHeldTests`, "home": a start holds 313 MB, its limit is 310.
  - `PlaceListTests.APlaceIsOneLineInOneFile`: `tools/kit-bench/Meshes/Program.cs` names a village by itself.
- **Not finished:** the whole of `Tests.Islandmaker`. In 25 minutes 1267 of its 3,012 tests had passed. All it has on whoever comes along and on the city in the cave, whose files share the packing of light, was run and is green.
- **Not run:** `Tests.Integration.Islands` but for whoever comes along and whose evening it is (green); the long tests; every other project.

