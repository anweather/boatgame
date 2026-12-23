# Clouds light enough for a Mac (#1647)

Each step is one commit on `look/clouds-light` that can be measured by itself. Nothing here was timed: there is no Mac and no graphics card where it was
made. What is given is the work a ray does, counted by the sky bench (`tools/sky-bench/light.mjs`), and how far each picture moved.

The sheets hold before, after and the difference eight times over, at 1280x720, for ten views: the eight asked for, and sunset with every look off and a
storm with every look on.

## Step 1: each look a compiled variant

A look that is off is no longer skipped by a number; the compiler leaves it out. Nine variants, one keyword at a time: none, the fluff alone, a low sun's
light (gold and rim) alone, the sea of cloud alone, the combed wisps alone, the afterglow alone, the heaps (fluff, gold and rim), any mix over whole fluff,
any other mix. The trace, the haze line and the sky each have the nine, the clouds' shadow six, the pass that lays the clouds over the sea four.

Never used together: the sea of cloud's own cloud shapes and whole fluff (the fluff shapes every cloud then), so the variant for all looks leaves those
shapes out. In a mix, a look not asked for is still skipped by its number, so measure a single look, the heaps, all, or none.

The compiled trace with every look off is 13,911 instructions and 318 texture reads against 25,925 and 480 before; with all on 25,478 and 472.

The picture: the same to the byte in eight of the ten views; at noon and at sunset with every look off 2 pixels of 921,600 differ by 1 of 255, rounding as
the compiler orders the sums anew. Sheet: `step1-variants.jpg`.
