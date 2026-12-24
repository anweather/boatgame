# D7. Two hands, few actions (2026-11-14)

**Status:** Accepted (in force; built: move, look, jump, rest (B120) and two hands; running (Shift, or the stick pressed) and the jump on the ground are new inputs, not new jobs; the aim ring's grab icon shows what a hand would take, B08. Test in U4). Amended by D50: words that belong to the world are welcome; the screen still tells no one what to press

- **Decision:** a player has **move, look, jump, a left hand and a right
  hand** (the triggers on a pad, the mouse buttons on PC), and perhaps one
  button to point and call. A hand grabs what you're looking at, and **what
  it holds decides what the controls do**:

  | Holding | Controls |
  |---|---|
  | Oar | Hold and pull back to stroke |
  | Tiller | The stick steers |
  | The rope that sets the sail (sheet) | Alternate hands to haul it in, let go to ease it |
  | Bucket | Scoop, then throw over the side |
  | Lead line | Let it run, haul hand over hand, read the mark |
  | Chart | Hold it up to read it |

  Jobs on a boat (helm, trim, row, bail, sound) are just what you're
  holding. No job menu.
- **Why:** friends should be able to pick it up in a minute, and the fun is
  doing things together with your hands: two players on two oars row in
  time, one hauls in the sail's rope while another steers. It's the same feel as the
  physical, context-driven hands in The Big Walk (inspiration for the idea,
  nothing copied).
- **Replaces:** the U1 test's helm keys (row, steer, sail rope, sail set) once
  players have bodies on the deck.
- **Reopen if:** a job needs more than a hand can give, or playtests find
  grabbing fiddly on a moving deck.
- **Amended (2026-11-18, B120): one more key, rest** (C, or the pad's east
  button), the curator's call because the user asked for a way to sit: "I
  should be able to sit anywhere ... sit on the edge of a boat and not just be
  standing the entire time." It is not a new job: moving it crouches, still it
  sits (on an edge, legs over it), again it lies back; moving stands you up.
  The hands keep working sitting. So the actions are move, look, jump, rest
  and two hands.
- **Amended (2026-11-20, B131): sitting together hurries a passage.** Not a
  key either: when every player is aboard and sitting, the whole game eases
  up to 4 times as fast; standing, leaving or anything the crew must act on
  drops it back (`docs/design/GLOSSARY.md`, "Hurrying"). The hands still steer and
  trim while it is fast.
- **Amended (2026-11-20, B176): the hurry is seen and heard, not written.**
  While the game runs faster the wake and the wind lines stretch (2.5 times as
  long at 4 times) and every sound lifts a little in pitch (1.12 times at 4
  times), from the shared multiplier alone, so every machine shows the same;
  the sky and the sea already move with the clock. No words on the screen.
- **Amended (2026-11-21, B216): down at the sand, the sticks move the hands.** Not a key: the user, on the
  soft sand, "Maybe if you crouch down, you can use either stick to move your hands and use the trigger to
  close your hand to grab sand?" Crouched or sitting on sand and looking down at it, the move keys (the left
  stick) move the left hand over the sand and the look (the mouse, the right stick) the right, as the
  tiller makes the stick steer; the triggers (the mouse buttons) close each hand on a handful and open it to
  pour. Standing up gives the sticks back. The actions stay move, look, jump, rest and two hands
  (`docs/design/GLOSSARY.md`, "Down at the sand").
- **Amended (2026-11-25, L16, proposed; the core built, the Unity half not): resting places and passing time.**
  Not a key: the user, after a playtest, "I wanna be able to interact with more stuff in the village, like I'll
  be able to sit on little stones, maybe sleep on a bed in a hut and pass time". An empty hand that meets a
  resting place (a log by the fire, the bench, a hut's bed, the dock's edge, a boat's thwart) settles you on it,
  sitting or lying, facing its way; moving the feet stands you up as any rest does. The alternative, the rest
  key sitting you on the place in front, keeps working beside it. While every player rests the world's time runs
  faster (4 times sitting, up to 30 in bed), back at once when one gets up or something needs them (a storm's
  signs, a hail, dawn or dusk, a boat adrift) (`docs/design/GLOSSARY.md`, "Resting place", "Passing time").
- **Amended (2026-12-24, #1667): sitting down lets time pass, together** (the user, 2026-12-23). Whoever sits down, on a boat or ashore,
  lets the time go; a friend sees it and can sit down too, and it runs on when all do. It stops for what the crew must act on
  (`-sit-together`; `docs/design/GLOSSARY.md`, "Sitting together").
- **Amended (2026-12-24, brief 331, proposed; behind `-a-lamp-with-a-lid`, off): a lamp's lid.** Not a key: with a lidded lamp in one hand, the
  other, empty and closed on nothing else, is on the lid. Looking out it winks the lamp while it is closed; looking at the lamp it leaves the lid as
  it puts it (`docs/design/GLOSSARY.md`, "Lidded lamp"; `docs/design/studies/lamp-with-a-lid/`).
