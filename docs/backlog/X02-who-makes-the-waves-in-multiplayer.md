# X02. Who makes the waves when players are far apart

**Size:** S · **Status:** decide (the user), after B145

## The question

The user, 2026-11-19: should every player's machine calculate the same waves, or should there be a **wave
master** for an area, with the first player to arrive in an area with none becoming its wave master?

## The two ways

1. **Every machine computes the waves at any place (D3, D12 as written).** The waves are a pure function of the
   seed, the shared clock and the place, because the wind's past at a place is (D11). Today the wave set's
   heights come from the wind at the camera's place only; the change would be to compute them at each boat's
   own place (one set a region, as many as there are far-apart crews), the way `WeatherAhead.HighestSea`
   already works out the sea's memory of the wind for any place. No messages, nothing to hand over, no
   master to lose when a player quits; costs some CPU a region.
2. **A wave master an area.** One machine computes an area's sea and the boats in it and sends them to the
   others; with no master there, the first to arrive becomes one, and a hand-over when it leaves. Less
   computing on the others; but more net traffic, a hand-over that can jump the sea under a boat, and it
   breaks D2/D3 (every machine computes the same world from the same inputs).

## To decide

From B145's numbers: whether far boats ride the wrong waves today, and how much CPU a second region's wave set
costs. The curator's lean: way 1, since the decisions already promise it and it needs no hand-over; a wave
master only if way 1's cost is too high.

## Decided (the user, 2026-11-21)

A wave master a domain, each player the master of their own when apart, one picked when together, a reconcile when they meet: D19, built by B228 and B229.
