# What the water left and what grows on it, together (#1819 with #1807, brief 520)

**After its first sight in the game (brief 522):** the beaches, the streams, the edges, the mud and the wait: `../dirt-after-the-game/README.md`.

Behind `-dirt-stays` and `-life-first`, both off, with `-land-first`. No Unity was here: everything is from the benches, and nobody has seen it in the game.

| Look at | |
|---|---|
| `map.jpg` | the chalk city's island (seed 21): gravel, mud, boulders, and what grows on them |
| `plans.jpg` | the city with life alone, and with both |
| `1-fan.jpg` | a stream's mouth over its gravel fan |
| `2-mud-shore.jpg` | the mud shore: reeds, a runnel, gravel behind |
| `3-stream-bed.jpg` | in a stream's bed, looking up it |
| `4-oak-square.jpg` | the street to the oak's square |
| `runnels.jpg` | the mud's runnels before and now |
| `sea-chalk-60m.jpg`, `sea-jungle-60m.jpg`, `sea-from-a-deck.jpg` | the sea before and now |

## 1. Life reads the dirt

| Where | What grows |
|---|---|
| mud at a quiet shore, or wet and level | reeds, in patches, with open mud between |
| other mud | meadow, taller and thicker; a wood drowns there |
| gravel | thinner grass, few flowers, less wood |
| beside a gravelly bed | thorns (the game has no willow) |
| a stream's bed, new land in the sea | nothing; the grass blades are gone there too |
| fresh gravel | no great old tree |

The animals drink, graze and lie up at as many places as before.

| chalk, seed 21, as the game lays it | today | life | dirt | both |
|---|---|---|---|---|
| landings, and places a ship can lie | 9 and 9 | 9 and 9 | 9 and 9 | 9 and 9 |
| ships' water from the harbour | 32 m | 32 m | 20 m | 20 m |
| homes | 117 | 118 | 135 | 132 |
| streets | 2346 m | 2304 m | 2106 m | 2431 m |
| square under a tree | no | yes | no | yes |
| promises broken | none | none | none | none |
| a ship gets out of the yard | yes | yes | yes | yes |

No home is lost against life alone or against today; against the dirt alone it is 3 fewer. Islands 18, 23 and 7 have 135, 140 and 140 homes with both, and as many landings as before. The city stands where the dirt alone puts it, one cove west.

**One thing I added: the spared oak.** With both on, no old tree stood within a walk of the market on level ground, so the square was gone. Now, where no old tree will do, the best oak of the wood by the market is spared when the wood is cut, and gets the square. Only where the dirt stays. Island 23 finds none and has no square.

## 2. The runnels

They were the contour lines of a noise, so they closed. Now the mud is climbed from the water up, a metre at a time and always the lowest place next, and what drains through a place says how broad the runnel is there (`LandPlan/MudRunnels.cs`). So each begins thin, joins, widens and ends in the water, or, in a patch of mud inland, at its lowest place. None can close. A side branch that would run close beside another is left out.

They are kept as small squares of ground, only where there is mud: 0.5 MB on this island, 0.2 s on the island's worker; on the muddiest of the four (7) some 2 MB and 0.6 s. The shader reads two pictures instead of working out noise.

## 3. The sea takes its floor's colour

Paler over gravel, browner over mud, gone by 9 m of water, soft at the edges. Within 14 m of the eye the ground itself is seen through the water, as today. **From a boat's deck it is faint:** the sea mirrors the sky there, and it shows mostly as a paler or browner band toward the shore.

- `LandPlan/SeaFloorLies.cs` makes the small picture beside the sea bed's own, two bytes a point; `Sea/Shaders/SeaFloor.hlsl` draws it.
- **It has no word of its own.** A new one would have doubled the sea's 40 compiled forms, which `SeaLooksTests` forbids. It rides on `SEA_MET`, the word for what is met now and then, on only while such an island's bed is the one the sea holds.
- `SEA_MET` itself cost some 190 sums a dot with nothing about. What of the storm's, the stain's and the squall's sums ran for nothing is now stepped over; the deck's picture is the same to the bit.

| the sea, a dot | sums | texture reads |
|---|---|---|
| chalk island, 60 m up | +0.5% | +0.5% |
| jungle island, 60 m up | +0.6% | +1.3% |
| jungle island, from a deck | +1.9% | +1.3% |

Elsewhere nothing: without the word the sea compiles to the same bytes as on `batch/land-first` (compared for the form drawn from above).

The jungle lagoon keeps its turquoise where nothing lies; before the great mouth it is brown.

## Off

Either switch alone, and both off, give the islands and cities they gave: `LifeFirstOffTests`, `DirtStaysTests`, `LivingCityTests` and `LivingLandTests` are green, and the table's first three columns are the two first rounds' own numbers. With `-dirt-stays` alone two looks do change, as asked: the runnels and the sea, and no grass stands in a stream's bed.

## Not right, or not done

- Nothing was opened in Unity, and no frame was measured.
- The reeds are the game's plumed sword grass, as in life's first round.
- The smooth sand-coloured strips beside the streams are the streams' own ground, seen because the bench's water is a stand-in.
- Mud meets gravel along the ground's 4 m triangles, so its edge has corners.
- Under the wind the benches use by themselves, seed 21's city breaks the promise about steep streets with the dirt on, with life or without. The game lays it under its own wind, where all are kept.

## Again

```sh
dotnet run --project core/Experiments/E1792 -c Release -- dirt-life <folder> 21
python3 core/Experiments/E1792/dirtlife.py map <folder>/21/both map.jpg
python3 core/Experiments/E1792/dirtlife.py plans <folder>/21 plans.jpg
BENCH_DIRT_STAYS=1 BENCH_GAME_WIND=1 node tools/ashore-bench/bench.mjs draw 21 fresh <folder> --city lived --houses --land-first --life-first --plants --trodden --underfoot --whole --eyes "-206:-366:1.7>-232:-354:4.5"
dotnet run --project core/Experiments/E1770 -c Release -- dirt-sea <folder> jungle j60=mouth
node tools/sea-bench/bench.mjs draw --land <folder>/j60 --looks all --hour 11 --weather wind=2.5,humidity=0.3 --foam held --set _BeachLook=1 --over-dirt --out now.png
```
