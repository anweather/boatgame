# B287. A sea anchor for deep water: a cone on the anchor's line holds the bow into a storm (the user's order: fourth)

**Size:** M · **Milestone:** M1 · **Needs:** B286 · **From the design session, the user's answers of 2026-11-23**

## Goal

The stone anchor holds only where its line reaches the bed: in deep water, when a storm comes, nothing holds the
bow to the sea and a boat falls off beam-on. In the design session's sea core oars alone could not hold a
longship's bow up to a gale; with a sea anchor out it held within 25 degrees and lived. Study: `docs/studies/boat-in-water-and-weather.md`, 4.

## Build

1. In the core, beside `Anchor`: a sea anchor on the same line and hands (D7: a line a hand pays out and hauls in).
   The cone hangs 2 m down and pulls 0.5 rho Cd A |v| v against the boat's motion through that water, at the bow;
   Cd 1.3; A 0.5 m2 for the canoe, 7 m2 (a 3 m cone) for the ship.
2. Made from the kit (D18): sailcloth and spars. Where it is kept aboard and how it is made is in the spec's
   answer.
3. In Unity: thrown over the bow, the line standing taut ahead.

## Done when

- The ship in a great storm, sails down: beam-on she ships green water; with the sea anchor out she lies within 30 degrees of head to sea and ships under 1 m3 in three minutes.
- The ship's drift with it out in a gale: about 2 m/s.
- In deep water the stone anchor still holds nothing and the sea anchor holds the bow.
- `dotnet test core`, the boats' long tests, a picture of the line taut ahead in Unity.

## Not in this task

- A drogue astern for running before a storm.
