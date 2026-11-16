# B13. Beacons: an island reached stays found

**Size:** M · **Milestone:** M3 · **Status:** waits on Q2 (do other islands smoke before you have been there?). Written to the recommended answer: **no; you light a beacon where you land**.

## Goal

The first step of finding your way (D16): smoke and fire. An island you have
reached and lit a beacon on can be seen from as far as the village can, by
day and by night, from then on. Lighting beacons is how the sea is first
"charted".

## Now

- The village's fire is seen from afar (`Land/Village.cs`): smoke 250 m
  high, hazed half as much as the land (`Shaders/Smoke.shader`), there from
  the first moment (prewarmed); at night a glow out to `seenFrom` 2.7 km
  (`glow`, drawn at a size that grows with distance); its light on the water
  near it (`Sea.shader`, `_FireAt`, four fires).
- An island is lost in the haze at about 2 km; islands are 6 km apart (D13),
  so a crossing between two beacons has about a kilometre in the middle with
  neither in sight, at `seenFrom` 2.7 km. That middle is wanted (D16).
- The plans of the islands near a place: `IslandPlan.Near`.

## Build

1. **Seen-from-afar as its own thing.** Take the smoke and the glow out of
   `Village` into `Land/Beacon.cs`: a fire at a place with a size, that
   smokes by day, glows by night, lays its light on near water, and is seen
   to `seenFrom`. The village's fire is one. (`_FireAt` holds four: the
   nearest four lit fires to the view.)
2. **A beacon's place on every island but the wreck island:** the highest
   ground within 60 m of the beach that faces the nearest other island (by
   the plan; fixed by the seed: D2). A ring of stones and a heap of wood
   stand there from the start: unlit.
3. **Lighting it:** something burning carried to it. The smallest version
   that needs no new button (D7): a **brand** (a burning stick) is a loose
   thing taken from any lit fire (a hand closed on the fire's edge comes
   away with one; it burns for ten minutes of play, shown by its flame
   shortening; it goes out in the water). Let go at an unlit beacon's heap,
   it lights it. A lit beacon stays lit (D2: by the world, not by chance; it
   does not burn down).
4. **Carrying fire across the sea:** a brand let go on a raft's deck is put
   in a **fire pot** at the mast's foot (a clay pot of embers: it keeps a
   brand alight as long as it is aboard, and gives a brand to a hand). The
   raft has one from the start, cold.
5. **Shared and saved:** which beacons are lit (a set of island keys; the
   host's).
6. **A jump for testing** (as B09's): at the west island's beach, aboard,
   with a lit fire pot.
7. **The tour:** a stretch that lights the west island's beacon, then looks
   back at it from 1, 2, 2.5 and 3 km by day and by night: is the smoke or
   the glow drawn (its alpha at the eye over a threshold)?

## Done when

- The village looks and is seen as before (pictures at 1.5 km by day and by
  night beside the ones in the handoff's scratchpad list; the tour's lines).
- By script: a brand from the village's fire, into the pot, the raft jumped
  to the west island, a brand from the pot to the heap: the beacon is lit,
  on both of two copies, and after a save and a load.
- The tour's new line: seen at 2.5 km, not at 3 km, by day and by night.
- From the middle of the crossing between the village and the west island
  (2.95 km from each) neither is seen; from 2.4 km from either, that one is.
- A brand dropped in the sea is out; one held for eleven minutes is out.
- Frame rate with two beacons in view within 3% of one.

## Not in this task

- Islands that are lived on and smoke already (the other answer to Q2).
- A beacon that needs feeding. Signals between players by fire.
- The steps after smoke (the sky, a mark, a compass: B12, B24).

## Notes

- Fire is new to the game. Keep it to this: no spreading, no burning things
  down, no warmth, no cooking.
