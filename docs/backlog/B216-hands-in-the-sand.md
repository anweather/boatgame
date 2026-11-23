# B216. Hands in the sand: kneel, move each hand with a stick, close it to take a handful

**Size:** M · **Milestone:** M1 · **Needs:** B208, B209 · **The user, 2026-11-21**

## Goal

The user, on B209's soft sand: "The sand looks good. But I want more ways to manipulate it. Maybe if you crouch
down, you can use either stick to move your hands and use the trigger to close your hand to grab sand?"

It keeps D7: no new button. As the tiller makes the stick steer, being down at the sand makes the sticks move the
hands. The rest key (crouch, sit) and the two hands (the triggers, the mouse buttons) are all it uses.

## Build

1. **Down at the sand:** resting (crouched or sitting, B120) on sand and looking down at it within reach, the player
   kneels to it and the hands go to the sand in front of them. Standing up, or looking up off the sand, gives the
   sticks back to moving and looking.
2. **Each hand its own stick:** the left stick moves the left hand over the sand and the right stick the right hand,
   within arm's reach, the view held steady (it eases toward the busier hand). On keyboard and mouse: WASD the left
   hand, the mouse the right. The hands are seen on the sand (Arms, B208), from one's own eyes and by others.
3. **What a hand does:**
   - **open, moved:** its edge pushes the sand ahead of it (B209's stamp): a furrow behind, a ridge ahead; slow
     strokes smooth.
   - **closed (the trigger squeezed):** takes a handful from under it, leaving a hollow; held closed, carries it.
   - **opened again:** pours the handful where the hand is, a small heap that settles (B209's slump); opened while
     moving, it trickles out in a line.
   - **both hands closed and brought together:** a double handful, as much as two.
   - **a closed hand pressed down without sand in it:** pats the sand firm (a flat print, a smoothed top).
4. A handful is a fixed amount (D2); sand can be moved but never made or lost. The sea takes what is low, as B209
   does. Every player sees it, from the hands each machine already has (no more on the wire, as B209).
5. A mould (B99) works as now, stamping a castle on a heap made this way.
6. D7's ADR amended for "down at the sand", and the glossary's **Rest** and B209's word for the soft sand updated.

## Done when

- A film from one's own eyes: kneel, dig a hollow with handfuls, pour them into a wall, push a channel, pat a top
  firm, stamp a castle on it; and the same seen by a second player.
- A test: the sand's total volume within a patch is unchanged by digging, carrying and pouring.
- The frame-rate views within 7%; the check layers the change touches, two players included.
