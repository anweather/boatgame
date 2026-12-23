# #1287: a broken mast that hangs over the side by its lines

**The question:** would a broken mast that goes over the side and hangs there, dragging her head round and knocking the
hull, give the crew a first job: haul it aboard, or let it go? Today it is drawn leaning to lee and weighs and drags
nothing.

**Verdict: needs Unity to tell, and worth it on the raft.** Whether it feels like a crisis with something to do is a
question for two players. The half that could be measured here says they will certainly notice:

- **The raft** (her wreck: 4.3 m of spar and 12 m² of sail, 27 kg). Nobody at the helm: her head swings 70° to 140° in the
  first 10 s, where now it swings 0° to 47°. Helm held: she keeps her course but loses 42% to 86% of her speed. Rowed with the wreck
  alongside: she loses 44% to 95%, and is pulled 25° to over 100° off her course. So it can't be ignored, and the way
  out is a hand on the line.
- **The ship** (her main mast: 21 m, 181 m² of sail, 4 tonnes). She slows from 4.4 to 7.6 m/s to about 1 or less with the helm held, and
  turns 43° to 96° in a minute with it let go. But nobody hauls 4 tonnes aboard, and the line snatches at 210 to
  460 kN, likely more than any rope of hers would hold. On the ship the only job is to let it go, or it tears away by itself. **Leave
  the ship out of the first trial.**

## What was measured

The issue's measure was how far she turns and how much she slows. "Limp" is a wreck whose sail trails (2% of its area drags),
"dragging" one whose sail holds some water (10%). The real thing is somewhere between. Each is the mean of two starts,
over the minute from the break; speeds are from 20 s to 60 s.

**The raft**

| wind, way, crew | turned after 10 s: now / limp / dragging | speed, m/s: now / limp / dragging | knocks a minute: limp / dragging |
|---|---|---|---|
| fresh, across, helm let go | 38° / 106° / 136° | 1.12 / 0.32 / 0.11 | 3.5 / 1 |
| fresh, before it, helm let go | 0° / 75° / 103° | 1.25 / 0.26 / 0.10 | 0 / 0 |
| strong, before it, helm let go | 7° / 70° / 109° | 2.11 / 0.38 / 0.15 | 0.5 / 1 |
| fresh, across, helm held | 9° / 7° / 9° | 0.53 / 0.25 / 0.13 | 20 / 20 |
| fresh, before it, helm held | 2° / 6° / 11° | 1.20 / 0.42 / 0.17 | 11 / 10 |
| strong, before it, helm held | 3° / 11° / 10° | 2.07 / 0.73 / 0.29 | 7.5 / 12.5 |
| fresh, before it, rowed | 1° / 25° / 79° | 3.68 / 1.56 / 0.68 | 1 / 4.5 |
| strong, before it, rowed | 3° / 27° / 74° | 3.72 / 1.59 / 1.17 | 1.5 / 2.5 |

![the raft's minute after the break, in a strong wind, helm let go: now, limp, dragging](tracks-raft.png)

**The ship**

| wind, way, crew | turned after 60 s: now / limp / dragging | speed, m/s: now / limp / dragging | most pull on the line, kN |
|---|---|---|---|
| fresh, across, helm let go | 14° / 43° / 60° | 4.72 / 1.14 / 0.36 | 276 / 302 |
| strong, across, helm let go | 27° / 50° / 80° | 5.91 / 0.81 / 0.48 | 345 / 456 |
| fresh, before it, helm held | 1° / 16° / 60° | 4.50 / 1.16 / 0.23 | 220 / 274 |
| strong, across, helm held | 5° / 13° / 39° | 4.68 / 0.58 / 0.39 | 372 / 452 |

All rows, and the dugout's, are in `numbers-raft.txt`, `numbers-ship.txt` and `numbers-canoe.txt`.

Three things to know before building it:

1. **The pull reads better than the knock.** With the helm let go she swings away from the wreck and lies off it, so
   it hardly touches her (0 to 3.5 knocks a minute on the raft). It knocks when someone steers: 7 to 20 a minute, the hardest
   0.5 to 0.7 m/s before the wind. Across it the hardest is 2 m/s, the spar's own fall in the first half second. The knock comes when someone tries to carry on, which is a good time for it.
2. **On the raft a hand can haul it.** The line pulls 40 to 230 N on average unless she is being rowed, and the wreck
   weighs 27 kg with a dry sail. It jerks to 1 to 3 kN when a wave snatches it, so haul between waves.
3. **It also holds her.** Lying to it she drifts at 0.1 to 0.5 m/s, not 1.1 to 2.5, and heels no more than a few degrees further.
   Off a lee shore a crew might choose to keep it. That makes letting go a real choice, not just a chore.

The dugout, the issue's boat, turns and slows less than the raft (fresh wind, helm let go, before it: 12° to 23° in 10 s, 1.40 to
0.74 or 0.30 m/s). Across a strong wind with no outrigger she goes over with or without the wreck, and in one of the two starts across a fresh
wind with the dragging wreck and the helm held she went over too. **Try it on the raft first.**

## What was built

`core/Experiments/E1287/`; nothing in the game changed.

- `WreckTrial.cs`: the wreck as one stiff rod afloat on the game's waves, held by its broken foot to the lee rail by the
  mast's step on one line. The water drags the spar and a share of the sail, the line pulls both it and her when it is
  tight, and her side pushes it away where they meet. Its sizes are the game's own (`BoatRig`'s spar, `ShipPlan`'s main
  mast).
- `Program.cs`: the game's boats in the core (`CoreBoat`), sailed at a fresh and a strong wind (8 and 13 m/s), across it and before it, the
  mast broken with `BreakMast`, then a minute with nobody steering, with the helm held, or rowed.
- Checked in still water: at rest it pulls 0 N; towed at 1 m/s it settles at 742 N on the raft, 729 N by hand.

```sh
dotnet run -c Release --project core/Experiments/E1287 -- <out> raft      # 4 minutes on 4 cores; ship 8; canoe 0 0,1 for the dugout
```

## How far to trust it

- How much water the sail holds is a guess, so there are two. The verdict for the raft is the same with either.
- The rod floats on the surface, doesn't slide under the hull, and has no wind on it. The line's stretch is the trial's
  own, and the snatches (not the means) depend on it.
- The ship here loses all her sails, as `BreakMast` does now, but only her main mast hangs over the side.

## What it would cost

M, as the issue says. The sums are written and are small: nine places on the sea a step, only while a wreck hangs. The
work is in the hand on the line, the look, the sound, and one wreck shared by every player's machine.

## What a builder with Unity must still do

1. On the raft, behind a switch (say `-mast-overboard`): at `BoatRig.BreakMast` the rig is drawn afloat where the wreck's sums put
   it. `BoatStep` steps them beside the sea anchor's, on the host, and the copies are shown its place.
2. The line is a handle at the lee rail, worked as the anchor's is (D7, no new button). Hauled in, the wreck comes over the rail as
   a carried stump. Let go, it drifts off and is lost.
3. A knock heard and felt, louder with the closing speed, from about 0.3 m/s.
4. The play the issue asks for: two players, a fresh wind, the mast broken for them, against the same break as now. What do they do
   in the first minute, do they say what is pulling her round, and did it feel like a crisis with something to do?
5. If yes, #1286 (a jury rig from the stump) is what makes hauling it aboard worth more than letting it go. Without it
   the stump has no use, so judge the two together.
