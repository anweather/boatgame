# Every look in the built game (2026-12-23, on the Mac)

The bench's pictures in [`../`](../) say what was meant; these are the game's own, from the build at 1280x720: nothing on, `-all-looks`, and `-all-looks -clouds-light 1`.

| | |
|---|---|
| [sea-and-sky.jpg](sea-and-sky.jpg) | wind at noon, a low sun, dusk, the moon, a storm, the island from 60 m |
| [land-and-raft.jpg](land-and-raft.jpg) | the village and the beach at 17:30, the island from the sea, the raft and a palm in a low sun |
| [above-the-clouds.jpg](above-the-clouds.jpg) | the sea of cloud at noon, low sun and dusk, straight up, a night with no moon |
| [near-clouds-speckle.jpg](near-clouds-speckle.jpg) | the one real fault, at one and a half times its size |

**With nothing on** the game is as it was: the quick run the same to the number, 24 golden views as approved, the five horizon guards, body and hands pass. The clouds' edges move by a hair (the cheaper march) and a dither of one level lies over the picture.

**Cost**, milliseconds a frame in the Editor, by the clock (#1647 has the whole table): nothing on 28 at sunset and 29 at noon, where it was 54 and 52; every look 80 and 70; every look with the light clouds 30 and 34.

**In motion** (films at 60 frames a second, still and turning 5 degrees a second at dusk, and the foam at noon): the sky does not flicker (0.02 to 0.07 levels of 255 from frame to frame), nothing smears as the head turns, the foam stays on the water and runs down the faces.

**Not right yet**
- **Seen from above, the nearest clouds are raw speckle**, in blocks of eight with the light clouds (`near-clouds-speckle.jpg`). From the sea and the land it never shows.
- In a storm the sea has almost no white water.
- The moon leaves hardly any path on the water.
- On a night with no moon the peak's cloud is a hard-edged black shape against the stars.
- At night pale round puffs stand along the shore; they are there with nothing on too.
