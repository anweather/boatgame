# Which of the islands nobody asked hold a player

31 December 2026, 12:59 to 14:12 on the PC, after brief 679 ([its write-up](../new-rock-holds-nobody/README.md)) had asked 235 of the 1,134 islands with the new rock or chalk of worlds 1 to 6. The code is that branch's (`bugfix/new-rock-holds-nobody`), no Unity.

**896 of 1,134 asked, the small and low ones first: 894 hold nobody, two hold.** One was known, one is new.

| Island | Holds | Why |
|---|---|---|
| **3/535887856**, a volcano 229 m high, new | **7.6 m²**, a shaft with its floor at 31 m and its rim 1.7 to 4.8 m above what one can climb, at (19.6, 290.9) | The rock's own second look sees this very shaft, on every setting of its grid, and lays no stair in it: no stones are wedged there. So it is not found too late, it is given up. One gets in from a ledge at 35.8 m |
| 6/536150050, a volcano 105 m high, known | 0.4 m² of sea water, 5 m down, at (34.1, -48.6) | As 679 says |

**All 412 islands of palms, bamboo, ash, glow moss and thorn are asked, and not one holds.** Both places are on volcanoes, which are also what the first sweep left over. A rule for volcanoes' shafts is worth more than the rest of the asking.

| island | rock | asked here | of |
|---|---|---|---|
| palms | lava | 116 | 116 |
| bamboo | lava | 89 | 89 |
| ashgarden | lava | 82 | 82 |
| glowmoss | lava | 45 | 45 |
| thorn | sandstone | 80 | 80 |
| moor | lava | 31 | 56 |
| organ | dolerite | 36 | 53 |
| pines | granite | 47 | 66 |
| rust | sandstone | 48 | 68 |
| geode | geode rock | 49 | 64 |
| downs | chalk | 74 | 114 |
| jungle | lava | 56 | 85 |
| cone | lava, volcanoes | 59 | 104 |
| birdmount | sandstone | 84 | 112 |

- **238 were not asked here**, the greatest of moor, organ, pines, rust, geode, downs, jungle, volcanoes and bird mountains: [`not-asked.txt`](not-asked.txt), the smallest first. 679 took the greatest first, so many of them are among its 235; it left no list of keys, so how many is not known.
- On 102 of the islands asked, some shore lies more than 40 m from a way out of the water. 1/536674192 has three spots over nothing on the coarse look, as 679 found.
- Every answer: [`said/`](said/), a file a world.

**One thing against it:** the sixth play build mended this check after I had begun (419c2eb1f): under a river that runs over finely drawn ground it asked the water's depth over nothing. I did not go through which islands that touches. Islands with rivers should be asked again on the sixth build's code; dry ones need not be.

## How

`dotnet run --project core/Experiments/NoPlaceHolds -c Release -- ask <world>/<key> ...`, one program a world, all its islands in one go; the new place: `... -- why 3/535887856 19.6:290.9`. Six of the 16 threads at the lowest priority. A small island takes about ten seconds, the 896 took 73 minutes. A program that asks many keeps what it made: up to 5.5 GB each before I set `DOTNET_GCHeapHardLimit=0x90000000`.
