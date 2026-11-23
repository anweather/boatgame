# B230. Another player's bucket dips

**Size:** S · **Milestone:** M1 · **Needs:** nothing · **Found by B225**

## Goal

Bailing with the bucket, the player's own body dips it, but on another player's screen their bucket never dips (as
before B225). The bucket's dips are drawn on every machine from what it already has, as the strokes are.

## Done when

- `net.mjs`: one player bails, the other sees the dips, the count a second on both within one.
- The check layers the change touches.
