# #1442: fire that passes from one burning thing to the next

**Verdict: don't, as the issue describes it.** No one set of numbers does both of its jobs. Heat strong enough to light
the ship's tarred side from a burning raft lights a thatched hut from its neighbour with about 4 seconds of smoke. The
raft and the ship nearly work: her side catches after 109 s, with 34 s of smoke. The two cases that must never catch (the
raft to leeward, the soaked hut) never do. In the starting village it would change nothing: the huts that can burn stand
5.8 m apart or more, so one lit hut never takes another.

**There is a narrower thing worth asking the user about:** boats only, with a limit on how much heat one patch takes a
second. A burning raft to windward then always gives about 50 seconds of smoke, and poling her off in that time always
saved the ship. It needs work that doesn't exist yet: **in play a raft can't burn at all**; of the boats, only the ship
has patches. The limit was found after the first run, so it is a lead, not a result that passed the bar.

There is no game half and no switch: nothing the game runs was changed.

| the bar | the issue's step (share 0.02) | with the limit (found afterwards) |
|---|---|---|
| 1. raft to windward: catches by 2 min, about a minute of smoke | 109 s, 34 s of smoke: **no** | 111 s, 54 s of smoke: yes |
| 2. raft to leeward: never | never: yes | never: yes |
| 3. two huts 2 m apart: 1 to 5 min | 40 s, 4 s of smoke: **no** | smokes, never catches: **no** |
| 4. the leeward hut soaked first: never | never: yes | never: yes |
| 5. at least 30 s of smoke wherever it crosses | 1 to 8 s on huts, 21 s at the least on the ship: **no** | 51 s at the least: yes |
| 6. poled off after 20 s of smoke: saved | saved at winds 1 to 5: yes | saved: yes |
| 7. one hut lit takes at most two others | none: yes | none: yes |
| 8. under 0.5 ms a step | 0.75 ms or more with one raft burning: **no** | the same: **no** |

![Seconds of smoke before the catch, by how much heat crosses](smoke-before-the-catch.png)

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

## What was built

`core/Experiments/E1442/`, a console program that reads the core and changes nothing. All its tables are in
[numbers.md](numbers.md). Run it (about 5 minutes on 4 cores; a word such as `four`, `scan`, `village` or `cost` in place
of the folder runs one part):

`dotnet run -c Release --project core/Experiments/E1442 -- docs/research/experiments/1442-fire-crosses`

- `FireCrossTrial`: the step. The heat falls evenly to nothing at `reach`; the wind's 3 and 0.3 come in with its strength
  and are whole at 9 m/s, with no change straight across the wind. A patch that is soaked, burnt or broken takes nothing.
- **The bench:** the game's own raft and ship, floating at their own levels on a flat sea, their sides soaked to the
  waterline, the raft lying along the ship with a lantern broken on its deck. Two of the village's huts, a torch held to
  the far wall of one. A gap between boats is from hull to hull; between huts it is from wall to wall, so 2 m between
  walls is 0.8 m between the eaves. Smoke counts from the first patch that smokes.
- **The village:** seed 1 as play lays it, its five round huts, smokehouse and dock.

## What was measured

**Why one number can't do both.** Burning thatch gives 60 heat a second and thatch catches at 40; the raft's logs give 5.5
and the ship's tarred side catches at 75. At reach 1.5 m a hut 2 m off catches from a share of about 0.0075, and the ship
from about 0.018. The hut's longest smoke, at the weakest share that lights it, is 12 s. Reaches from 1 to 3 m were tried
with eight shares each, and none passes both.

**Why the smoke is short.** A warm patch loses its heat in about half a minute. So weak heat never lights it, and heat a
little stronger lights it soon after it starts to smoke. The minute of smoke the issue asks for exists only on a knife
edge: at share 0.018 the ship has 80 s of smoke, at 0.02 34 s, at 0.03 21 s.

**How far off is safe**, at share 0.02 (the seconds to the catch, and of smoke before it):

| | touching | 0.25 m | 0.5 m | 0.75 m | 1 m | 1.5 m | 2 m | 3 m |
|---|---|---|---|---|---|---|---|---|
| ship, raft to windward, wind 1 | 124 (55) | 158 (80) | smokes | smokes | never | never | never | never |
| ship, raft to windward, wind 2 | 83 (26) | 92 (24) | 109 (34) | smokes | smokes | never | never | never |
| ship, raft to windward, winds 3 to 5 | 79 (25) | 87 (21) | 101 (28) | smokes | smokes | never | never | never |
| ship, raft to leeward, winds 1 to 5 | smokes | never, or smokes | never | never | never | never | never | never |
| hut to leeward, wind 2 | 33 (1) | 33 (1) | 33 (1) | 34 (1) | 34 (1) | 36 (1) | 40 (4) | never |
| hut to windward, wind 2 | 34 (1) | 34 (1) | 35 (1) | 36 (2) | 37 (2) | 43 (7) | smokes | never |

So for the ship, 0.75 m downwind of the raft is safe and any distance upwind is. Keeping upwind doesn't save a hut under
2 m from another. Winds 3, 4 and 5 are the same, since the wind's pull is whole at 9 m/s.

**A fire ship** (a raft already burning when it comes alongside, fresh wind): after 90 s or more of burning, the ship's
side smokes 6 s after it touches and catches at 33 s. With the limit it catches at 59 s, with 51 s of smoke.

**Poled off:** moved 10 m away 25 s after the first smoke, the ship is saved at every wind; at 30 s she is lost at winds
3 to 5. With the limit she is saved even at 50 s.

**The village.** Each building was lit in turn, at winds 1, 3 and 5 from four ways:

| | nearest two | reach 1.5 m | 2 m | 3 m | 4 m |
|---|---|---|---|---|---|
| the starting village, what can burn in play | 5.8 m | none lost | none | none | none |
| the same, if its long houses could burn too | 1.6 m | none | 1 at most | 1 at most | 1 at most |
| the old ring of six huts, no longer in play | 2.8 m | none | none | none | **all 5 others** |

No village burns down at the issue's reach, and the starting one doesn't even at 6 m. In a ring of like huts it is all or
nothing: keep the reach under the gap between the eaves. None of the reaches tried stopped it at a neighbour or two.

**The cost:** 0.75 to 0.95 ms (three runs) of the processor's time a step (four steps a second) with one raft burning against the ship,
and about 3.5 ms with half of everything burning. Every thing's own fire step together is 0.2 to 0.5 ms today. With nothing
burning it is nothing. The trial looks for its pairs afresh each step; keeping them while two things lie still should cut
that, but wasn't tried.

**No chance:** the same fire run twice, and with the pairs taken the other way round, ended the same to the bit.

## The limit, for boats only

The second try lets one patch take from other things no more than 0.035 of its own catch heat a second, however much burns
beside it, at share 0.05. The smoke then has a floor whatever the source. It holds over a tenfold range of the share (0.02
to 0.2: 52 to 54 s), but not of the limit: at 0.04 the smoke is 34 to 37 s, and under about 0.03 no patch
can ever reach its catch heat. Downwind is safe from 1.25 m; upwind from 0.5 m, though a raft touching her to leeward does light her, after about
2 minutes. Huts never catch from each other, as a hut burns out before its neighbour is hot enough.

**The real task, if the user wants fire ships:**
1. give the raft (and the canoe) patches in play: stepped by the host, drawn, shared and saved, as `Boats/PatchesShown`
   does for the ship alone. That is most of the work, as the kit's shader takes one thing's patches;
2. then the crossing with its limit, boats only, in the core with these cases as its tests. The host alone would step it,
   before any thing's own fire step; guests take the patches as they do now;
3. then a play: a lit raft drifts down on the moored ship. Does the guest see it and pole it off?

## Not checked

- Nothing was seen in Unity: whether 50 seconds of smoke on her side reads as a warning from her deck, by day or night.
- One lie only: the raft along her side amidships, on a flat sea. Not end on, drifting, rolling, or a spray-wet side.
- The heat goes through walls: a patch inside the hull within reach takes heat as one outside does. Her outer side caught
  first in every run of the scan; the other runs' first patch was not written down.
- The ship against a burning dock was not run as a case; the dock was only in the cost.
