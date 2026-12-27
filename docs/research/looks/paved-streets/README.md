# The chalk city's streets, laid in flat flags of its chalk (#1769, brief 488)

Drawn without Unity by the test bench. **Not seen in Unity, and no time on a graphics card was measured.** Off until a build has been seen: `-paved-streets`.

- [streets.jpg](streets.jpg): the market, a side street, a back lane, before beside now.
- [meeting-roof-corner.jpg](meeting-roof-corner.jpg): a lane meeting a street, the market from a roof, a forsaken corner, before beside now.
- [road-far-off.jpg](road-far-off.jpg): one road of 80 m in all three layings, standing and from 4 m up, before beside now.
- [weeds.jpg](weeds.jpg): a forsaken road with every weed drawn, beside only the near ones.
- Larger, now only: [market](market.jpg), [side](side.jpg), [lane](lane.jpg), [meet](meet.jpg), [roof](roof.jpg), [forsaken](forsaken.jpg).

The city is Tonos (world seed 6), a great city laid from its plan, on its own island. **I took "the chalk city" to be this one**, because the brief names its plan and its code. The harbour quarter made by hand
(`chalk-quarter`) has its own streets and is not touched.

## What to judge

- **The streets differ by where they are.** The market, the quay and the main street are whole and worn. Side streets have a stone gone here and there. Back lanes have lost their sides to earth and grass, each lane
  to its own degree. Two corners are forsaken.
- **Where two meet,** the greater runs through and its kerb of long flags runs on across the mouth of the lesser.
- **Round a bend** the rows turn with the street.

## What was made

1. **The line far off.** Stones now fade by their own size on the screen, over a longer way, into a colour and light that match. Across a joint the blur follows the way one looks, so the mean no longer drifts:
   cobbles had grown up to 15% too light before they went. From 4 m up their pattern goes out between 9 and 19 m, where it was 10 to 15. The match holds within about 6% at every age; brand new stones are the
   ones furthest off it.
2. **Weeds near by only.** Each has its own distance where it ends, never past 38 m or under nine dots tall, and shrinks before it goes. Where they crowd they thin sooner.
3. **The streets** (`PavedStreets`, `StreetUpkeep`, `StreetWeeds`, plain C#): every street, square, quay's way and door's path is one piece, all their stones in one map, so the whole city is one material.
   All of it comes from the plan, so friends have the same.
4. **Walls, steps and doors.** No flag's middle lies nearer a building's foot than about 20 cm; a strip of earth is left there. A raised street's wall follows its rounded edge. Wells, stalls and posts stand on the flags.
   The plan has no drains, so none are drawn.

## What it costs

Instructions gone through a dot, lighting and all:

| | before | now |
|---|---|---|
| rounded cobbles, looking down | 2740 | 2866 |
| sunk stones, looking down | 2779 | 2836 |
| flat flags, looking down | 1979 | 2009 |
| the dearest dots of any | 3749 | 3765 |
| the market, a side street, a back lane (flags) | not counted | 1731, 1835, 1639 |

**The streets of today are not counted.** Their shader is the houses'; I tried to count it on the bench and it drew nothing, so that comparison is for the PC.

| Triangles | before | now |
|---|---|---|
| all the city's streets | 87,246 | 224,623 |
| weeds round the eye at the forsaken corner | none | 9,097 |
| weeds round the eye in a back lane | none | 5,816 |
| a forsaken road of flags, 80 m | 34,213 with every weed whole | 12,748 |
| a forsaken road of cobbles, 80 m | 187,140 with every weed whole | 49,253 |

- The brief's 83,000 was counted in the picture with the plants' usual far shapes; mine are all round the eye. A long road of forsaken cobbles is still dear, and no city has one.
- The streets are cut into tiles of 64 m, so only those in view are drawn. Their map is 464 by 1795 stones, 3.3 MB.
- Laying them takes about 4 s more on the worker here, so the city stands that much later. No frame waits for it.

## What the PC has to do

1. Build this branch. No scene has to be built again: the material is in `Resources` (`Paving cut`), so a build has its form.
2. Start with `-city -city-at chalk:6 -paved-streets`, then the same without the last word.
3. Look for: the stones drawn at all; the weeds drawn, and none left standing in the air; the earth by the flags against the ground's own; the line far off, while walking.
4. Walk the market, a side street and a back lane. The feet still stand on the ground, some 5 cm under the flags (8 on a square), as they did.
5. Time the market and the main street with the switch on and off, and read `paved streets` in the log's `CITY sums` line.

## What is not right yet

- **Some of the city's own ground is rough:** the market has a mound at one side, and raised lanes cross others at a slant. The flags follow it. That is the plan's, and it shows more now that there is a pattern on it.
- **At one forsaken corner** a raised street crosses a small square, and its kerb folds there.
- **Weeds a few metres off** show square leaves: the plants' own middle shapes.
- **The guide** calls the main street flint set in chalk, the side streets packed chalk and the lanes a chalk track. The brief asks for flags everywhere, so the plan page says so now.
- The bench draws houses in plain colours, without the game's paintings.

## Checked

All of `Tests.Materials` (74), `Tests.Kit` (195), `Tests.World` (412), `Tests.Citykind` (54), `Tests.Measure` (108), and 60 of the island maker's, the new `PavedStreetsTests` (10) among them. The rest of the island
maker's tests and the other projects were not run. All 68 assemblies compile, and the paving's shader in every form for Windows and Mac. The lint ends "no errors".

Draw it again: `node tools/ashore-bench/bench.mjs draw 6 536543248 <folder> --city paved --plants --eyes market1,side2,lane16,meet9,roof,forsaken1` (`--city today` for before).
