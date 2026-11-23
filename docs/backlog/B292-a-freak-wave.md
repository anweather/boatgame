# B292. A freak wave in a great storm: a deep trough opens ahead and a wall of water breaks over the boat (D23)

**Size:** S · **Milestone:** M4 · **Needs:** B289, B286 · **From the design session, the user's answers of 2026-11-23**

## Goal

A chance moment on the boat (D23). Now and then in a great storm a sea far above the rest comes at a boat. The
sign: a deep trough opens ahead and the horizon vanishes behind a wall of water, seconds before it arrives.
It breaks over the boat as a breaking crest does (B286), at three times the reach.

## Build

1. At most one an hour of great storm per boat; a wave about twice the sea's height, drawn and floated on alike
   (D3), coming from the way the sea runs.
2. The trough and the wall seen at least 5 s before it arrives.
3. It breaks aboard with B286's rule at three times the reach (1.2 m).

## Done when

- Never outside a great storm; never more than one an hour per boat.
- Seen at least 5 s ahead from the deck.
- The ship head to sea lives it with water aboard; beam-on it can capsize her.
- `dotnet test core`; a clip from the deck.

## Not in this task

- Freak waves in lesser weather.
