# B229. Wave masters meet and part without a jump

**Size:** M · **Milestone:** M1 · **Needs:** B228 · **The user, 2026-11-21 (D19)**

## Goal

D19: "There will be some drift when the two wave masters come together and need to reconcile." When two domains
meet, they merge under the picked master and the other side's sea and boats ease onto the master's over a few
seconds; when a player leaves, they become a new domain's master from the sea as it was, with nothing jumping.

## Done when

- `net.mjs`: two players sail apart past the domain distance, an hour of the clock passes, they sail back together:
  the drift at the meeting (boats' places and the sea's height under them) before the blend, the largest move a
  frame during it, nobody thrown off a deck; then one sails away again and its sea does not jump.
- The check layers the change touches.
