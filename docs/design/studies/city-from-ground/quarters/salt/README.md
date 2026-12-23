# The salt quarter (the white salt city's landing quarter, laid fresh)

Made beside the old city's code, which is untouched. `plan.md`: the quarter in plain words, its five, its rounds and what is
weak. `kinds.md`: the kinds of building against the guide, who lives where, the triangles. `key.png` is its key map, `flow.png`
where people walk at dawn, noon and dusk, `table.md` every home's walks. The pictures are in `pictures/`.

## Look at these first

1. `pictures/07-sky-walk-low-sun.jpg`: the way over the pink brine to the great store.
2. `pictures/04-white-way-dusk.jpg`: the main street as the lamps are lit.
3. `pictures/28-the-store-hall-low-sun.jpg`: the hall of salt, the sun in at the door.
4. `pictures/21-the-great-room-dusk.jpg`: where a family lives.
5. `pictures/12-from-the-store-top-low-sun.jpg`: all of it, leaning out over the parapet of the highest place one can walk to.

## Where it is

- **Code** (`unity/Assets/Boat/Scripts/IslandMaker/City/`): the plan `Villages/SaltQuarter.cs`, the ground
  `Grounds/SaltGround.cs`, the kinds `SaltQuarterKit.cs` and `SaltStore.cs`, their rooms `SaltRooms.cs` over `SaltThings.cs`, the
  parts `SaltParts.cs`, what stands between the buildings `SaltQuarterWorks.cs`, its people `SaltFolk.cs`. Ground key `salt-quarter`.
- **Tests:** `core/Tests.Islandmaker/SaltQuarterTests.cs`. A body 0.3 m wide and 1.7 m tall walks what is drawn, from the quay. The walk every
  town shares goes over it too (`TownsWalkedTests`): nothing wrong but 11 back windows that look on a neighbour's wall 60 cm off.
- **The maps and the table:** `dotnet run --project core/Islands -c Release -- salt-quarter <folder>`.
- **The pictures:** `node tools/kit-bench/scenes.mjs docs/design/studies/city-from-ground/quarters/salt/views.json out/`
  (76 pictures, about 25 minutes; `--only <name>,<name>` for some, `--fine 1 --size 800x450` for a quick look).

## What a builder with Unity does next

1. **Compile it.** Nothing here has been compiled by Unity, only by .NET 8.
2. **The light.** The bench softens the shade with 48 shadows from all over the sky (`tools/kit-bench/skylight.hlsl`), which the game
   cannot afford. Bake it, or find what the game has that comes near it: this is a city of white walls, and shade is most of what
   tells one wall from another. Try this before anything else below.
3. **The brine as a mirror.** The pans lie level with the sea, so one mirror serves both. The game's sea shader wants a still, pink
   kind (`salt.brine*`), and sweet water a still blue one (`salt.sweetwater`).
4. **Walk it** with the game's own body: steps, ladders, the store's stair round the open shaft, the salt slide.
5. **The lamps** (`KitRecipe.glows`): a box as wide as it is deep is a lantern, a flat one a window.
6. **Its people:** `SaltFolk` gives places and poses only (`PlacePerson`); the game's own people take them over.
7. **Weight:** join the street things that repeat (kerbs, lamp posts, dike), then count against D53.

## For the user to decide (the guide is not changed)

- **The store is 44 m square and 42 m high**, with an open shaft of light down its middle. The guide's is 30 m and 15 m high, which
  the wind towers would hide.
- **A salt hill 27 m high** stands at the end of the main street, with ladders and shoots on it. The guide has no hill.
- **The pans lie level with the sea** and the tide fills them through gates in the dike.
- **Low walks over the brine** (the Sky Walk and three more), a hand above the water. The guide has only high dikes.
- **Blue means sweet water and nothing else:** a blue jug tile by a door is that home's share. The guide has no such rule.
- **A blue-domed cistern in the market** where the guide has a well sweep.
- **Rakers live under salt vaults**, not flat roofs, and every opening is an arch: salt block bears weight but cannot span.
- **No burial ground and no mending slip here.** They would be another quarter's.
