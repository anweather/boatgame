# #1442: fire that passes from one burning thing to the next

**Verdict: not yet run.** The bar below was written before the first run.

## The question

Issue #1442, after "A Practical Guide to Arson at Sea" (Lesser of Two Weevils): would heat that passes from one
burning thing's patches to another's within a couple of metres, more strongly downwind, make a fire a danger a crew
reads and keeps upwind of? Today each thing's fire stays inside it.

## The bar, written before the first run

Every patch step, each burning patch of one thing gives each patch of another within `reach` a share of its `heatOut`
that falls with distance, times `downwind` when the taker lies within 30 degrees downwind, times `upwind` when it lies
upwind, and nothing to a soaked patch. No draw anywhere. The issue gives three of the numbers: reach 1.5 m, downwind 3,
upwind 0.3. It leaves out the fourth, the share a patch right beside the burning one gets, so that one is looked for
over a wide range. **One set of numbers has to pass all four cases**:

1. the raft lit, 0.5 m to windward of the moored ship in a fresh breeze: her side catches within 2 minutes (up to 2.5
   passes), and her side smokes for a minute (45 s passes) before it catches;
2. the same raft to leeward: her side never catches;
3. two huts with 2 m between their walls, the windward one lit: the other catches, between 1 and 5 minutes;
4. the same, the downwind one rained on first: it never catches.

And, since it is a danger that must be fair:

5. in every layout where the fire crosses, at winds 1 to 5 and gaps 0 to 3 m, at least 30 s of smoke comes before the
   catch: time to pole a raft off;
6. a raft poled off once the smoke has been seen for 20 s leaves the ship unlit;
7. in the starting village as it is laid, one hut lit at winds 1, 3 and 5 takes at most two others with it. If a whole
   village goes, the answer is no as built;
8. the step costs under 0.5 ms with the ship, two rafts, the dock and the huts in reach.

All eight: take it. The four cases but not the fairness: don't, as built, and say what would have to change.
