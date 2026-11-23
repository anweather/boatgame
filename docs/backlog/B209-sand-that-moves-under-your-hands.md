# B209. Sand that moves under your hands and feet, near you

**Size:** M · **Milestone:** M1 · **Needs:** B207 · **The user, 2026-11-21**

## Goal

The user: rather than the sandcastle's mound (B99) rising as a set round heap, the sand should deform where the hands
and feet are: dug, pushed, heaped, without a costly simulation. Near the player (about 15 m) the sand is live; left,
it freezes into the beach's height and stays.

## Build (the curator's plan, 2026-11-21; the user may change it)

1. A live patch of sand height on the GPU, about 32 m square round each local player at 3 cm, that moves with them.
   The beach's ground near them draws from it (shading, and the surface lifted or lowered where it is shown).
2. What touches it stamps it: a hand held on the sand digs where it is and heaps what it moves ahead and beside;
   feet press prints (replacing the footprint decals there); a hull run up the sand ploughs its keel; a mould
   stamps its castle shape.
3. The sand settles: a few cheap passes a frame let any slope steeper than sand stands slump to it, so a scoop's
   walls fall in a little and a heap rounds off. The wash smooths what it reaches back toward the beach's height.
4. Left behind, the patch's changes are written into a coarse, lasting map of each beach (about 10 cm a cell), so a
   dug hole is still there when you walk back; the sea wears it out over the tides.
5. Looks only, as the prints and castles are: every machine stamps from the players' hands and feet it already
   has, nothing extra on the wire, not saved. Fixed rules, no chance (D2). No new button (D7): an empty hand held
   on the sand, as now.

## Done when

- A film digging, heaping, walking through it and coming back to it; the sea coming over it.
- The frame cost of the live patch measured (aim under 0.3 ms), and the four frame-rate views within 7%.
- The check layers the change touches, two players included.
