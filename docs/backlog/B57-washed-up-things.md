# B57. Washed up, you keep half of what you carried, strewn along the shore

**Size:** S · **Milestone:** M2 · **Needs:** B11 (washed up), B09 (flax)

## Goal

The user, 2026-11-17, on washing up (B11): "let's say half of your stuff
gets lost, and the stuff that comes ashore spread across the shore."

Today anything a player holds when they are lost at sea (a log, the mast,
a bundle of flax) comes ashore in their hands. Instead, half of it is lost
to the sea and the rest lies along the beach near where they come to, to
be picked up again.

## Build

1. When a player is lost at sea (`Land/WashUp`), the things they hold are
   counted. Half of them (rounded down, and at least one when they held
   two or more) are lost: gone from the world, and from the village's
   count of parts or bundles if one keeps it. Which ones is fixed by the
   world's seed and the moment (D2: nothing random); the same on every
   machine.
2. The rest are laid as loose things (`Loose`, `LooseThings`) on that
   beach, above the water, 5 to 40 m from where the player comes to and
   apart from each other. Their places are fixed by the same seed and
   moment. The player comes to with empty hands.
3. A single thing held is kept, and lies on the beach like the rest.
4. In a session: the host decides for everyone; each player's things are
   their own.
5. No limit on what a boat or a player carries comes with this (the user:
   "you can hold as much as you want a boat").

## Done when

- By script (`tools/washup.mjs`, grown): holding nothing, one thing, and
  two things, and with a bundle of flax on a raft's load: what is lost,
  what lies on the beach, where (each place's distance from the player and
  its height above the sea), and that each lies on sand, not inside rock
  or under water. The same run twice gives the same places.
- Two players (`net.mjs washup`): the joiner sees the same things in the
  same places, and the host's count of bundles agrees with the joiner's.
- A picture of the beach with the strewn things for the user in
  `docs/backlog/pictures/B57/`.
- The scripted run: no number worse that this task did not mean to change;
  the always-checks; both lint rules clean.

## Not in this task

- An inventory or a limit on carrying (the user: not for now, and never a
  tedious one).
- Things on the boat itself: the boat stays where it sank, with its load.
