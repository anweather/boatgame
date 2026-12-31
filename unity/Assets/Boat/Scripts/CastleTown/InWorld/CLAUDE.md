# The castle town in the played world (`Boat.CastleInWorld`, #1824)

Pinehold (`../`) put into the game, only with `-castle-town` (off: `CastleInPlay` returns at once, nothing is read, planned, made or asked). It is not the town: what stands where is `../`'s.

| File | Gives |
|---|---|
| `CastlePlace` | the free square of sea nearest to where the seed asks for it, 18 to 40 km from home, clear of the other new kinds |
| `CastleHanded`, `CastleIsleLand` | the island in the islands' plan (`ISpiresStood`): its ground is `CastleGround`'s own on the same 2 m grid, its biome the pines |
| `CastleShore` | the ocean cliff as the island's broken rock (`RockHanded`); no rock from the moats' sides |
| `CastleWoods` | the game's own pine wood kept off town, fields and roads; the town's avenue, orchard and bushes added |
| `CastlePaving` | setts, flags, earth, fields and the inland water as faces over the island's ground, cut every metre at their edges; `Bare`: where no grass, plant or loose stone may lie |
| `CastleLooks` | each `CastleStuff` as a look of the kit whose painting the material library keeps, four tones a look; 256 colours for the rest |
| `CastlePieces` | squares of 40 m, five finenesses (`Shown` says which at a distance), and what is solid. Plain arrays |
| `CastleRoomLight`, `CastleRoomsShown` | the light laid into a room by the dark places' sums (also the page's); what stands in the rooms hung and shown only where one may look in, with `-dark-places` lit by it |
| `CastleLightKept` | that light as it is shipped, for it is the same in every game: `Resources/CastleLight/rooms.bytes`, 1.1 MB for 14 rooms. **After any change to a room, its fires or `CastleRoomLight`:** `dotnet run --project core/Experiments/E1824 -c Release -- light unity/Assets/Resources/CastleLight` (half a minute); a test is red until then. In the game a file that does not fit is not used, and minutes of laying come back |
| `CastleAtRest` | how far the eye may go before any square's fineness, solid or room could change: until then the squares are not looked at (`CastleAtRestTests`: the same answers as looking every time) |
| `CastleFar` | one coarse shape for the far view, and the cliff's |
| `CastleInPlay`, `CastleTownInWorld`, `CastleDrawn` | the hand-in, the component, meshes and materials |

- **Its frame:** the island's own: x east, z north, metres, the middle at the plan's centre.
- **May reference:** what its `.asmdef` lists. **Its face:** `ICastleStands` (the isle, the root, what moves, whether it is ready), for `../Lived/`; it fills `RockHanded.AlsoBeside`, `IslandWorld.StandBeside`, `Islands.UnlaidIsle` and `FarShapes.Beside`.
- **Shaders:** none of its own: every material is the library's or a copy of one with another colour.
- **Prove a change:** `core/Tests.Castleinworld`, `node tools/check/unity-compile.mjs`; the look only in Unity.
- **Gotchas:** the town is made on a worker (some 10 s); `Unlaid` keeps the start waiting until it stands. What moves (sails, wheel, bridge leaves, chains, windlasses, arrows) is cut out of the squares and hung by itself (`CastlePieces.moving`, posed by `CastlePosed`). Horses, cows, pigs and cats are still shapes that stand; sheep, dogs and hens are `../Lived/`'s.
- **What it keeps (brief 582):** `CastleFacesKept`, each face once and small; a square is cut from it when it is to be hung. A near square throws its shade as one shape, laid as depth first too (`../../Land/DepthFirst`). The log: `CASTLE laid ... MB of faces kept`.
- **Doc:** `docs/research/looks/the-castle-town/README.md`.
