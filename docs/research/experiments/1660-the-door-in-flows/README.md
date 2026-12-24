# #1660: the Evening Door built of lava flows

Its upper rock read as mud or draped cloth. Now the mountain is a dozen lava flows laid one on the other, the same steps in its walls, its stacks and through its arch. In every
sheet **before is left, now right**, from the same eye at the same minute. Drawn by the sea bench: the rock's paint is the game's own shader; trees, bushes, ground and the light on
the land are stand-ins. Nothing here was seen in Unity.

1. [600 m, and the landing side at 330 m](1-from-the-boat.jpg), [the arch, and the bay's inner wall](2-the-arch-and-the-bays-wall.jpg), [under the arch, and on the way up](3-under-and-on-the-way-up.jpg).
2. [3 km and 1 km](4-from-far.jpg), [morning from the landing, and the evening of the story from the new home](5-morning-and-evening.jpg), [a grey day](6-grey-day.jpg).
3. [The great shape in grey, no paint](7-the-shape-alone.jpg).

## Real ones, for the sizes

- **The Faroes:** great sheet flows [each several tens of metres thick, thin compound ones between; the upright step is a hamar, the grass slope between two a rók, made of weathered
  tuff, and rubble collects at each hamar's foot](https://en.wikipedia.org/wiki/Geology_of_the_Faroe_Islands). Cape Enniberg stands 754 m.
- **The north of Skye:** [at least 24 flows in some 250 m, from about a metre to over 30 m each, red soil between many of them](https://geoguide.scottishgeologytrust.org/page/6743), dipping gently west (as a search gave it).
- **Antrim:** at the Amphitheatre [two or three tiers of columns stand over each other, one a flow](https://www2.habitas.org.uk/escr/summary.php?item=61); the tallest columns there about 12 m,
  [a flow 28 m thick in places](https://en.wikipedia.org/wiki/Giant%27s_Causeway) (both as a search gave them).
- **Eastern Iceland:** Hengifoss falls [128 m past basalt with thin red clay between the layers](https://en.wikipedia.org/wiki/Hengifoss).
- **Not found:** the dip of the Faroes' flows in degrees, how thick the red layers are, how plants and birds share the ledges by height. Those here are by eye.

## How

- **`LavaFlows`** (`LandPlan/`): fourteen flows, 15 to 41 m thick but the lowest, one dip of 2.7 degrees to the south, a slow swell. Each has its red soil, its share of columns, its mass and
  its rubble. `RockColumns.hlsl` counts by the same table; `LavaFlowsTests` holds the two together.
- **The great shape** (`DoorBig.InFlows`): from the bottom up, a flow stands where the study's mountain reached up into it, set back from the one below by a ledge of its own width; the
  same gullies set back flow after flow. A grass bank leans on the foot of each step, so half the red soil is hidden, as it is in life. Near a way, a camp or the fall nothing changes.
- **In a flow** (`DoorBody`): the soil eaten back 1.4 to 2.4 m; columns as they were in the lowest flow, upright in the others; over them ribs that turn every way, their small columns 27 cm
  across in paint; a rubbly top worn round. The vault's own ring of columns is gone: the roof is now the thickest flow above the water's, spanning.
- **Paint:** each flow its own shade, the soil red-brown, dark runs of water from each soil down the flow below, white under the birds' ledges, a black splash zone, three threads of water
  (`FlowThreads`), grass greenest where it seeps. Bushes and ferns on the steps (`LedgePlants.On(DoorRock)`).

## Costs

Sums a dot in the compiled shader, every branch counted, as `../1661-the-middle-size/` counted them; no texture is read. **Milliseconds on a card: not measured.**

| a pixel is | before | now | now, low detail |
|---|---|---|---|
| 0.4 cm | 6,793 | 6,877 | 4,877 |
| 3 cm | 5,912 | 5,996 | 3,996 |
| 10 cm | 6,027 | 5,844 | 4,374 |
| 20 cm | 5,195 | 5,012 | 4,255 |
| 35 cm | 4,767 | 4,671 | 3,914 |
| 70 cm | 3,645 | 3,464 | 3,464 |
| 2 m | 3,192 | 2,120 | 2,120 |

Faces of rock and loose stones together, curtains left out: 3 km 18,009 to 16,580; 1 km 21,095 to 20,335; 330 m 69,974 to 77,019 (a tenth more); the arch at 150 m 109,308 to 109,234; under
it 199,408 to 181,321; the bay 117,627 to 106,592; its wall 133,267 to 120,055; the way up 144,212 to 151,761 (a twentieth more). `rock.bin` 6.10 MB to 5.94.

## Strangers

Three agents told nothing. The first two, before the threads, the splash zone and the browns were changed, both said columnar basalt, a stack of lava flows with baked red soil between; one, "the rock says Faroes, Iceland,
Staffa or Giant's Causeway". **How high, and how do you know?** "About 100 m", both, by the clump of trees on top, taken as 10 m high; it is 285 m. The third, of the last pictures but one, said the
same height by the same trees. None used the steps as a measure, and nothing small (a bird, a boat) stands near enough to tell.

## Not right yet, worst first

- **It looks a third of its height.** The trees on the crest are the only measure. Birds against the face, or smaller trees, would tell more than any more rock.
- **The foot** meets the sea in nearly a straight line: no platform, few fallen blocks, little surf.
- **The lowest flow's columns** lean wide and even beside the arch, "like combed wood"; they were kept, being liked.
- **The bay's lowest wall** is "warped planks with shards stuck on" from 100 m; the green chips the third stranger saw on it have been painted out since.
- **Where the way up meets the rock** a bare grey slab with torn edges stands behind the bushes; the study's cut turf edge is there too.
- **Under the arch** the sides over the columns are shards from close by; the fresh scars on the bay's wall read as pale lumps stuck on.
- **The threads** are paint on the rock: no spray, and nothing where they meet the sea.
- **The green slope** at the great gully's foot is a smooth hill, as it was.
- Birds are seated on ledges by the game's own rule where a colony roosts; whether one roosts at the Door was not asked. Only their white is new.
- Not begun: home's blocks from 600 m, and the bird cliffs' ledges.

## Again

```sh
dotnet build core/Experiments/E1660Door -c Release
node core/Experiments/E1660Door/run.mjs shape <kept folder> <out> one,off,wall,south        # the great shape alone, half a minute
node core/Experiments/E1660Door/run.mjs draft <kept folder> 1 <out> --upto -3 --near 1      # the western third, about ten minutes
node core/Experiments/E1660Door/run.mjs make <kept folder> 1 <out> unity/Assets/StreamingAssets/EveningDoor   # 40 to 65 minutes on 4 cores; delete its skin-*.bin after a change to the shape
node core/Experiments/E1660Door/run.mjs fallen <out>    # what would have no hold as drawn; holes <out>: where the inside shows
node core/Experiments/E1625/pictures.mjs <pictures> --rock <out> --only coming:six,coming:off,coming:arch
```
