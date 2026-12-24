# Loops inside loops and sums done again, every frame

**Asked for by:** brief 133, after the birds (#1261). **Size of each mend:** S. Nothing is mended here.

Looked for: a loop inside a loop over the same things, or a sum done once a thing that is the same for all of them, in
the code that runs each frame, each physics step or a few times a second. Read: `Scripts/Life`, `Talk`, `Sea` and
`Boats`. There is no `Scripts/People`: the people are `Talk` with `City/Game` and `City/Scene`, read where they call it.
Paths below are under `unity/Assets/Boat/Scripts/`, lines as of 506b28f1e.

**The one to mend first:** a holed or burnt ship, and a rowed one, ask for the sea's height one place at a time. Each
asking packs every wave and sums them all again. The sea already answers many places at once, on the worker threads
(`Sea.SampleMany`), and the ship's oar ports already use it.

## The five dearest, measured

.NET 8, optimised, the game's own plain code, the median of nine rounds, run three times, on a 4-core cloud machine
(Xeon, 2.1 GHz). Unity's own runtime is likely slower and the PC faster: read them as an order, not as the game's milliseconds.

| | Where | What is done again | How many | Measured |
|---|---|---|---|---|
| 1 | `Boats/PatchesShown.cs:399` (`Leak`) and `:513` (`Spurt`) | one sea height a broken or burnt-through hull patch, each packing and summing all 64 waves (`Sea/SeaSampler.cs:130`) | patches broken, 4 times a second for the leak and 10 for the spurts | 9 to 12 µs a height: 9 patches 0.1 ms, 60 patches 0.6 to 0.7 ms, 200 patches 1.9 to 2.3 ms, each asking |
| 2 | `Boats/Oars.cs:157` (`ApplyBlades`) | the same, one height a blade; also on the back stroke, when the blades push nothing | 24 blades a physics step while the ship is rowed | 0.23 to 0.28 ms a step |
| 3 | `Sea/SprayFlecks.cs:49`, `Sea/SeaPublished.cs:38` (`Undrawn`) | the small waves the sea's mesh leaves out, summed at every spot looked at for spray, before the test that drops most of the spots | 154 spots of 64 waves a frame in a gale (8 pass the test), 270 in a storm (107 pass) | 0.055 ms a frame in a gale, 0.12 ms in a storm |
| 4 | `Sea/SeaSampler.cs:178`, `Sea/SeaCurrents.cs:66` (`Stream`) | the wind belts' stream worked out at every spot (four belt edges, a square root), though it changes over kilometres and the spots lie within 150 m | every spot sampled: spray, wind lines, cliffs, hull corners | 0.09 ms for 500 spots |
| 5 | `City/Game/CityWindowsShown.cs:271` calling `Talk/CityDoors.cs:89` and `:114` | every lit building's door asks where each of its people is, a locked look-up a person; the inn asks everyone in the city | 193 to 336 doors twice a second, all in one frame | 0.03 to 0.07 ms, and 0.02 to 0.035 ms more for the inn when it is empty |

For 1 and 2 the height was measured as the plain `SeaWaves.Sample`, the same sums as `SeaSampler.One`, which needs Unity. For 5
every door of a city was asked, close to the number of lit buildings; five of seed 1's cities, 270 to 425 people.

**The mends:**
1. Gather the patches' places, ask `SampleMany` once, and share the answer between the leak and the spurts.
2. Hand the oars `seaHeightsAt`, as `BoatStep.cs:250` does for the ports; skip it on the back stroke once `wet` is not needed.
3. Test the height first with the most the left-out waves could add, and sum them only for spots near passing.
4. Work the stream out once a call, at the first place; keep the channels between islands per spot.
5. Read a share of the doors each frame, or work out once a step who is where and ask that.

## The rest, by a guess at the cost

| Where | What | How many | Guess |
|---|---|---|---|
| `Life/Birds.cs:181` | a bird's plan from the seed; the colony's shared sums are already shared | up to 150 live birds a frame | half of the birds' 0.1 ms here; what is left is each bird's own |
| `Sea/Whirlpools.cs:77`, `:88` | a whirlpool's strength (a cosine) worked out twice at every spot, the same for all | every spot sampled, only within 260 m of one | 0.07 ms for 500 spots (measured), else 3 µs |
| `Sea/SeaSampler.cs:158`, `Sea/Sea.cs:291` | the storm's roughness read from the storm map at each spot, twice for a spray spot | every spot sampled | under 0.03 ms |
| `Life/Fish.cs:192` | each fish against each hunter's body, with a square root each | 194 fish and 4 hunters off home | 3 to 10 µs (measured) |
| `Life/Birds.cs:303` | each tern and booby against each frigatebird and hawk near | about 140 by 10 | under 5 µs |
| `Life/Birds.cs:232` | a hawk coming down looks at every bird near for the closest | 1 or 2 hawks by 150, 9 s in every minute or two | under 2 µs |
| `Life/Birds.cs:337` (`Pick`) | a hungry frigatebird looks at every bird for one with a fish, again each frame until it finds one | up to 9 by 140 | under 5 µs |
| `City/Game/CityPeopleFace.cs:148` | five seeded numbers a person that never change | 120 people a frame | 1 to 2 µs (measured) |
| `City/Game/CityPeopleFace.cs:153` | each sitting person against every bench | 47 by 34 at most | under 2 µs (measured) |
| `Boats/BoatHelm.cs:53`, `Boats/ShipLook.cs:256` | every handle looked at once a mast | 3 masts by the handles, a step and a frame | under 1 µs |
| `Sea/Whirlpools.cs:278` | the nearest pools picked by going through all of them once a pick | 4 by a few | nothing |
| `Sound/WorldSound.cs:252` | the colony's shared sums again for a bird about to cry | one bird at a time, 4 times a second at most | nothing |

`Talk/CityCrowd.cs:1114` (`Seen`) already finds the near people by a grid: 10 to 40 µs a frame, no loop inside a loop.
`PatchesShown.cs:437` (`RowGone`) looks like one but stops at the first whole patch: no cost seen up to 200 broken patches.

**Not this fault, but dearer than number 5:** the ship's 15,708 patches are all walked four times a second whenever she is
out, though nothing burns: a fire step 0.09 to 0.18 ms (`PatchesShown.cs:376`) and the reading for the drawn colours 0.11 ms or
more (`:410`). A list of the patches that changed would do for both.

## Done when, for each mend

- The same places give the same numbers, held by a test (`SampleMany` against one at a time; the spray's specks the same).
- `node tools/measure/bench.mjs` on the PC, before and after, for the part named: a holed ship (`ship-holed`), a rowed
  ship (no view yet), a storm at sea, a great city at night.

## What this cannot say

The game's milliseconds on the PC. What the counts are in play: the spray's and the doors' come from the code's own
numbers, the broken patches (9, 60, 200) are examples. `Hull`'s own water sums run on the worker threads and were not timed.
