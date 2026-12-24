# Every look in the built game (2026-12-23, on the Mac)

**On for everybody since 2026-12-23 (D65),** all but the combed high clouds, which are being made again (#1491). What that did to the
game's 24 fixed views is on one sheet, each pair as it was and as it is, taken with the light clouds a Mac draws:
[golden-before-after.jpg](golden-before-after.jpg). Still wrong on it, and in hand: the sea is too blue under a closed sky (grey day, fog
bank); it lost its white water under a storm (storm edge); its foam lies in dashed lines in a fresh wind (whitecaps); the small clouds
on home's peak are flat brown shapes against a low sun and dark ones on a grey day (#1704). The canoe in the old beach picture was the picture
run's own raft, which lies elsewhere since the 22nd; the three stones by the dock are to sit on (#638).

The bench's pictures in [`../`](../) say what was meant; these are the game's own, from the build at 1280x720: nothing on, `-all-looks`, and `-all-looks -clouds-light 1`.

| | |
|---|---|
| [sea-and-sky.jpg](sea-and-sky.jpg) | a breeze of 8 m/s at noon, a low sun, dusk, the moon, a storm 12 km off, the island from 60 m |
| [land-and-raft.jpg](land-and-raft.jpg) | the village and the beach at 17:30, the island from the sea, the raft and a palm in a low sun |
| [above-the-clouds.jpg](above-the-clouds.jpg) | the sea of cloud at noon, low sun and dusk, straight up, a night with no moon |
| [near-clouds-speckle.jpg](near-clouds-speckle.jpg) | the worst of the faults, mended since, at one and a half times its size |

**With nothing on** the game is as it was: the quick run the same to the number, 24 golden views as approved, the five horizon guards, body and hands pass. The clouds' edges move by a hair (the cheaper march) and a dither of one level lies over the picture.

**Cost**, milliseconds a frame in the Editor, by the clock (#1647 has the whole table): nothing on 28 at sunset and 29 at noon, where it was 54 and 52; every look 80 and 70; every look with the light clouds 30 and 34.

**In motion** (films at 60 frames a second, still and turning 5 degrees a second at dusk, and the foam at noon): the sky does not flicker (0.02 to 0.07 levels of 255 from frame to frame), nothing smears as the head turns, the foam stays on the water and runs down the faces.

**Mended since** ([five-faults](../../five-faults/README.md), seen in the game the same day; the moon's row here is from before): the speckle seen from
above the clouds, the storm's missing white water, the moon's missing path, the black clouds of a night with no moon, the pale puffs along the shore.

**Taken again:** the two noons of the first sheet showed a hurricane's sea until 2026-12-23: a view's `wind` is a level from 0 to 6, and `wind=8`, meant as
metres a second, was read as 6. A view that asks for more than 6 is refused now. The film `as-it-was-and-now.mp4` on the branch `films/2026-12-22` has a true
breeze, a gale of 20 m/s and the great storm of 37, each beside the sea as it was.
