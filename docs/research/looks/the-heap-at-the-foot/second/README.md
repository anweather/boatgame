# The heaps on the seventh build, and their blocks close by (712)

On for everybody; `-not real-heaps` leaves them out. 2027-01-01. Branch `look/heaps-on-seven`, from `stack/play-full-speed-7`.
**Drawn by the ashore bench with the game's own shaders. Nobody has opened this in Unity, and no frame rate is measured.**

## Look at these

![](full-valley-near.jpg)
![](full-thorn-near.jpg)
![](full-sea-foot.jpg)

Before (692 joined, nothing else) and now: [the valley](1-valley.jpg), [the cliff city](2-cliff-city.jpg), [the thorn island](3-thorn-island.jpg); the last row of each at a low sun. The cliff city from its heap, [full size](full-city-from-the-heap.jpg).

## In short

- **Near blocks are stone.** Grit, pits, cracks, beds that run through a block the way it came to lie. Old ones carry lichen, fresh ones are bare and pale.
- **A close block costs much less to paint than before:** about half the sums a dot in the valley and at the sea's foot.
- **Strangers chose the new one 48 times of 57** in the second round, 37 of 57 in the first.
- **Nobody is held** in any of the five places asked.
- **The gravel is still a flat picture**, and the blocks still simple boxes: all six strangers said both.

## What was asked

| | asked | now |
|---|---|---|
| 1 | the blocks as loose rock looks close by, beds turned with the block | yes. The beds are plain on the stone at the sea and faint on the valley's pale fresh blocks |
| 2 | no knife edges, fresh breaks sharper | yes near the eye: blocks over 0.95 m have their edges truly taken off, those from 0.4 m have them painted round, less where they broke lately. Smaller ones, and all from farther off, keep straight edges |
| 3 | nests and gaps in the cliff city, great ones that stopped small ones | nests and gaps, yes. A great block gathers stones above it and keeps its lower side bare, but one hardly sees that in the pictures. **Fewer large blocks lie in front of the city's heap than before** |
| 4 | grit at the sea's foot not of one size | three sizes, half rounded, damp to the same line as the stones |
| 5 | on for everybody, off costs nothing | on. Off, neither the blocks nor their paint are compiled in or made |

## The join

- It is the commit "READY join", with the heaps still off there.
- Fourteen files met. The seventh's rules stayed; the heap lies under what chokes a hollow or fills a pocket.
- With both `-real-heaps` and `-cliff-feet` typed, the heaps are laid. As the heaps are on for everybody, **`-cliff-feet` now does nothing unless one also types `-not real-heaps`**.
- The valley's file of rock with heaps is made anew.

## What the strangers said

Agents, not people: three new ones each round, 19 unmarked pairs in mixed order, photographs beside. "Before" is 692 as joined. How often they chose the new one:

| | first round | second round |
|---|---|---|
| the thorn island | 12 of 18 | 18 of 18 |
| the cliff city | 13 of 21 | 17 of 21 |
| the valley | 12 of 18 | 13 of 18 |

- Between the rounds: more stones outside the cliff city, angular gravel where there were ovals, a darker edge only round bits that are there, stones as damp as the ground they lie on.
- **Still lost:** the valley from 60 m at a low sun (all three), and the cliff city from 60 m (two of three), where the old one has more stones.
- **After the second round** I mended two faults of the paint: a flickering patch on some faces in the valley, and a slope taken from the island's middle and not from the eye. No stranger has seen that.

## What it costs

Triangles of the cliffs with their stones, in thousands; sums a dot of rock, counted and not timed. All three on the seventh build. "Without" is the seventh with no heaps.

| | triangles: without, 692, **now** | sums: without, 692, **now** |
|---|---|---|
| valley, 3 m | 234, 235, **252** | 9,959, 8,946, **4,007** |
| valley, 15 m | 234, 234, **252** (+7.7%) | 9,755, 8,703, **5,762** |
| valley, 60 m | 155, 151, **158** | 8,149, 7,168, **6,427** |
| cliff city, from the heap | 315, 343, **339** | 8,153, 7,597, **7,251** |
| cliff city, 15 m | 322, 348, **351** (+9.0%) | 8,633, 8,326, **8,236** |
| cliff city, 60 m | 294, 303, **306** | 7,235, 6,952, **6,797** |
| cliff city, at the sea | 241, 254, **259** | 6,199, 5,362, **3,188** |
| thorn island, 3 m | 124, 119, **124** | 8,367, 7,205, **4,746** |
| thorn island, 15 m | 133, 128, **134** | 8,516, 7,850, **5,026** |
| thorn island, 60 m | 94, 91, **96** | 7,643, 7,025, **6,659** |

- Draws are as in 692: about 20 more in the cliff city than without heaps, level elsewhere.
- The sums were counted before the two late mends, which add about one comparison a dot.
- A corner of rock takes the same 20 bytes as before.
- The wait until a place first stands was not measured.

## Can a player be held?

Asked with 601's program in world 1, with the blocks as they lie now: the cliff city, the valley, the thorn island, a jungle (537984880) and home. **0 places hold in all five.**
In the cliff city 30 m of shore lie over 40 m from a way out of the water, at three spots; without the heaps it is 76 m, at two others.

## What is not right, worst first

1. **Never seen in Unity, no frame rate.**
2. **The gravel is flat.** Close by on the thorn island it is crazy paving, and nothing lies between its chips and blocks of knee height.
3. **The blocks are simple cut boxes.** No stepped or hollow breaks; some small ones look like sawn logs.
4. **Stones lie on the slope more than in it**, in the cliff city above all, and its heap has lost large blocks in front.
5. **Thin pale slivers** stand up among the fallen blocks in the valley. They are the heap's own skin, and were there before.
6. Flat patches of plain turf with cut edges, as in 692.
7. Large smooth faces of the heap's steep banks still show between the blocks.

## What comes next

1. In Unity: world 1's valley and cliff city, with and without `-not real-heaps`: the frame rate and the wait.
2. Real small stones near the eye, 5 to 20 cm, drawn many at once and not as part of each piece of cliff: the triangles have no room left, the sums have.
3. A few shapes of block with a stepped break.
4. Large blocks back at the foot of the cliff city's heap.

## Checks

- Passed: the heaps' own tests (11, four of them new), the cliffs, scars and switches (106 with those), the valley, the masses and the ways into the rock (119), the cliff city (10), and the tests of the world (125), the light (33) and what two players share (13).
- All 88 assemblies compile as Unity would; the cliffs' shader for Windows and the Mac, and by Unity's older compiler. Lint: no errors.
- Not run: the whole test sets, the long ones, and a body walking the ways.

## To do it again

692's three commands (`../README.md`) draw the same places. `--count cliffcalmgrit` (valley), `cliffmassesgrit` (city), `clifflayersgrit` (thorn); without heaps the same names without `grit`.
Held: `HELD_WITH="-city-rock -real-heaps" dotnet run --project core/Experiments/NoPlaceHolds -c Release -- ask 1/valley --cell 0.25`; without heaps `HELD_WITH="-city-rock -not real-heaps"`.
