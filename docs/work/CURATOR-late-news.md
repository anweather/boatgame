# From the curator, 23:05 (UTC-7), for brief 286; take this file out when it is read

**The Mac found the cause, and it is another one.** An Apple card draws in tiles of 32 by 32 dots, one tile to one core. The clouds' small picture is only some forty tiles, so a few cores march through cloud and the rest wait. The same march as a compute job, the same dots and sums: 27 ms becomes 9.8 at sunset, 8.1 becomes 4.8 at a fair sea. The Mac has written it, with two more: the clouds' shadow map asked 256 parts of the sun's disc in a row on one spot (6.1 ms every second picture; now 256 dots side by side), and the reflection marches the light clouds. It pushes them as **perf/1647-the-march-on-every-core**, on top of stack/1224-next, when they have run in the game.

So for you:
- Do not write the compute march, the shadow map or the reflection. Leave what you have of them.
- What is still worth having, on top of the Mac's branch when it is there (fetch it every half hour): **four steps' reads asked at once** (part 1: in a compute job the waiting on a chain of reads is still there), and **fewer, better placed steps** for the light clouds (part 2), judged on the bench beside the full ones. Until then prepare both in the march's own code (one function that both the old pass and the compute job call), pictures and counts first. A near storm is marched from another body now (look/1518-storms-near, 9ee585655, in stack/1224-next): take that in.
- If your counts say that little is left to gain, say so and stop: that is a good answer.
