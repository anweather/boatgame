# The web game's fourth version put together (brief 677)

**The first part stands: the four things left over from the third version are mended.** The three joins (the people 666, the mountain 668, the White Salt City 675) wait for their READY and the curator's yes.
No person and no real phone has tried it: everything below was programs.

## What was mended

| What was seen | What it was | Now |
|---|---|---|
| A friend who falls in stands some 30 m off on the other's page for a third of a second | **The test scene, not the game.** Its helper kept a steering key pressed when the mast broke; with no oar in her hands that key walked her off the raft. She swam where the raft had been, up to 39 m behind, and the other page showed that rightly. Then the scene dropped her in a second time, beside the raft | The key is let go. In 40 and more falls on other courses the friend was never shown in a wrong place. The scene now asks that she is seen within 4 m from the first moment: 1.5 to 1.6 m |
| "The friend rows her" fails now and then | The same key, and a raft that was already near the beach when he began to row | The raft is laid 110 m off the dock once the mast is gone. 6 of 6 played three at a time, and at the first try against the images |
| Behind the third hut one can get stuck in a nook | **Much more than one nook.** Of 1,676 walks from all over the village to the mast, its crutches, the dock and Rar, led straight on as a tapped sign leads, 24% never arrived | A led walk that is held up stops, looks for a way round and takes it. Whoever is wedged is eased back a step or two first. Of 884 such walks, turning as a player turns, 15 (1.7%) do not arrive within a minute |
| The sign for the mast past the picture's edge | It was the one sign that was not kept inside the picture | Looking all round in 48 steps with the mast in hand, it is always shown and always inside |

The way round is `tools/walk-sail/page/wayround.js`, with `wayround.test.mjs`. It holds for a tapped sign ashore, for "to the raft" and for walking up to somebody. It costs nothing while the way is free, and at most some 3 ms a frame while it looks.

The scene for two says more than before: that both are still aboard with the mast gone, that she is seen beside the raft at once, and that the tap brings her **aboard** (before, finding the bottom herself counted too).

## What was run for the first part

| | |
|---|---|
| Tests | walk 144, crossing 47, site, phone and pipeline 55, room and minds 123, crossing over the real room 2: all pass; 206 of the walk's are left out by themselves, as before |
| Lint | no errors |
| The two images | built, healthy, two players meet |
| The pipeline's ten scenes against them | all yes at the first try |

## What is not right

1. **Whoever walks by hand** into a crack between a hut and its things still has to find the way out alone; in a few spots in my walks no step led out at all. Only a led walk is helped.
2. Rar's own legs do not use the way round yet.
