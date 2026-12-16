# E1174: a sail that lifts and stalls

Issue: https://github.com/anweather/boatgame/issues/1174. From KQED Quest, "The Physics of Sailing" (7:00 to 7:45):
a sail hauled in too hard loses its flow and stalls, like a wing.

## The question

Our sail (`Sail.Apply`) is a flat plate. It pushes square to the boom with 1.3 sin(min(2.2 alpha, 90)), which is at its
greatest from 41 degrees of attack to 90 and never stalls. Would a real sail's lift and drag instead make the trim
something the player has to find, with the boat slower and heeling more when the sheet is hauled in too far? A real
sail's lift peaks near 20 degrees and falls away past it, while its drag keeps climbing. And with a real sail's
lift over drag, could `Sail.Drives` (4 since B362) come down toward 1 and still keep the speeds the user asked for?

## What was built

`core/Experiments/E1174` is a console project. It only reads the core, and nothing in the game changed.

- `SailTrial.cs` is `Sail.Apply` copied: the same boom on its sheet, the same changes of side, the same place it
  pushes, and the same `Drives` push along her line at her middle. It can push two ways:
  - **Flat**, ours to the line.
  - **Polar** (the stalling sail), lift across the apparent wind and drag along it:
    - lift rises in a straight line to **1.45 at 20 degrees** (the slope 2 pi / (1 + 2 / AR) at an aspect ratio of
      4, or 2 with camber), then falls toward a flat plate's 1.0 sin 2 alpha, closing the gap over about 8 degrees;
    - drag is profile drag 0.06, plus induced drag CL^2 / (pi 3 0.8), plus 1.2 sin^2 alpha phased in over the
      8 degrees past the stall, as `Fin` does for the keel;
    - a square sail (the raft's, the ship's) takes 1.15 / 1.3 of the lift, as our plate does.
- `Trials.cs` lays a boat on the core's sea in a fresh wind (level 2, the swell of the speeds scene) at a heading.
  It steers her as `QuickRun.SailsAt` does and runs each of her sails as a `SailTrial` (the game's own sail is left
  set, with its area 1e-6, so the windage and the rest of her step are as in play). Her sheet is either held where
  it is put, trimmed by `BestSheet` (an angle of attack of 20 degrees), or trimmed to another angle.
- **Check that the copy is the game.** The flat trial gives `QuickRun.SailsAt`'s knots to the hundredth: the raft at
  40, 90 and 180 degrees gives 3.58, 7.82 and 7.98 both ways (`check.csv`). Its speeds also equal B362's kept table
  for the raft, the village canoe and the ship.

Run it with `dotnet run --project core/Experiments/E1174 -c Release -- <sweep|speeds|angle|check|ship|draw> <folder>`.
On 4 cores, about 50 minutes for the sweep and 15 for each of the others.

![the two sails' tables](tables.png)

At 20 degrees the plate gives a lift over drag of 2.4. The stalling sail gives 4.3, with its peak of 5.6 at 10
degrees. That is a real sail's 4 to 6.

## What was measured

### 1. Speed and heel against the sheet held

Each sail was held at every 5 degrees of sheet, from hauled in hard (the raft's square sail stops at 38, the canoe's
at 12) to let go (88). The headings were 40, 60, 90, 135 and 180 degrees off the wind. Each run had a minute to
settle, then the next minute was read. That is 290 runs (`sweep.csv`).

![the village canoe, speed and heel against the sheet](sweep-canoe.png)

![the raft, speed and heel against the sheet](sweep-raft.png)

The best sheet, and what she loses with the sheet hauled 5 and 10 degrees further in than that:

| boat, off the wind | ours: best, knots | 5 in | 10 in | stalling: best, knots | 5 in | 10 in |
|---|---|---|---|---|---|---|
| canoe 40 | 20, 3.9 | -8% | -36% | 12 (hard in), 6.9 | (the stop) | |
| canoe 60 | 25, 6.1 | -7% | -26% | 20, 9.2 | **-31%** | **-37%** |
| canoe 90 | 35, 7.9 | 0% | -16% | 35, 10.2 | -10% | -23% |
| canoe 135 | 65, 8.7 | 0% | -18% | 60, 9.1 | -2% | -5% |
| canoe 180 | 65, 7.3 | -1% | -11% | 75, 7.3 | -1% | -4% |
| raft 60 | 40, 6.0 | (the stop) | | 38, 7.3 | (the stop) | |
| raft 90 | 55, 7.6 | -1% | 0% | 50, 9.3 | -11% | -15% |
| raft 135 | 75, 8.4 | -4% | -4% | 80, 9.2 | -8% | -6% |

- **Slower when hauled in too far: yes, and our plate already does it.** The plate's push turns sideways as the
  boom comes in, so it has a falling side too. On the canoe at 90 degrees it loses 16% 10 degrees in. It does not
  keep rising, as the question supposed.
- **The stalling sail makes the peak higher and the falling side a cliff,** on a close reach most of all. The canoe
  at 60 degrees makes 9.2 knots at its best sheet and 6.4 five degrees further in (-31%). Our plate there loses
  7%. Where she sails within 5% of her best, the stalling sail gives one sheet (canoe 60) or 35 to 45 (canoe 90);
  ours gives 30 to 50 at 90. On a run (180) the two are the same: no flow lies along the sail to stall.
- **Heeling more when hauled in: no, under either sail.** Her heel stays within about a degree whatever the sheet,
  and the swings are the sea's, not the trim's: the canoe 3.1 to 5.3 degrees, the raft 1.3 to 4.8. Since B362, three
  quarters of the forward push is `Drives`' push at her middle, which neither heels nor turns her. Only the cloth's
  own push acts at the mast, and the raft and the canoe on her outrigger are stiff. The stalled sail's sideways push
  is no bigger than the attached one's, because its lift falls as its drag climbs.
- **Close-hauled the raft cannot reach the stall at all.** Her square sail stops at 38 degrees of boom, so at 40
  and 60 off the wind she has only 5 to 14 degrees of attack. Her best sheet is hauled hard in under both sails.
  The ship's square sails are the same (6 to 9 degrees from 40 to 90 off).

### 2. Is BestSheet's 20 degrees still the best trim?

The sheet was trimmed to 8 to 30 degrees of attack (`angle.csv`).

![speed against the trimmed angle](angle.png)

Yes. Under the stalling sail 20 is the best trim at every heading tried, with a sharper fall past it: the canoe at
60 degrees makes 9.70 knots at 20, 8.47 at 24 and 6.46 at 30. Our plate makes 6.19, 5.99 and 5.33. Under our plate
20 is also best, or within 2.5% of it (the canoe at 90: 7.88 at 20, 8.08 at 24). `BestSheet` can stay as it is.

### 3. The speeds table and `Drives`

The sheet was trimmed by `BestSheet` and her speed read over 2 minutes after one, as `sailing.mjs speeds` does
(`speeds.csv`, `ship.csv`). Knots in a fresh wind:

| boat, sail, Drives | 40 | 60 | 90 | 135 | 180 |
|---|---|---|---|---|---|
| raft, ours, 4 (B362's table) | 3.58 | 5.99 | 7.82 | 8.15 | 7.98 |
| raft, stalling, 4 | 4.24 | 7.30 | 9.48 | 9.60 | 7.74 |
| raft, stalling, 3 | 4.26 | 6.72 | 8.59 | 8.69 | 7.56 |
| raft, stalling, 2 | 4.70 | 5.75 | 7.14 | 7.74 | 6.90 |
| raft, stalling, 1 | 4.07 | 4.18 | 5.28 | 6.22 | 6.17 |
| raft, ours, 1 (B362's before) | 3.01 | 3.01 | 3.38 | 4.28 | 4.48 |
| canoe, ours, 4 (B362's table) | 3.83 | 6.04 | 7.84 | 7.67 | 7.08 |
| canoe, stalling, 4 | 7.08 | 9.56 | 10.63 | 8.55 | 6.71 |
| canoe, stalling, 3 | 5.96 | 7.84 | 9.69 | 7.44 | 6.70 |
| canoe, stalling, 2 | 4.35 | 6.21 | 7.67 | 6.82 | 6.42 |
| canoe, stalling, 1 | 2.45 | 4.01 | 5.04 | 4.65 | 5.17 |
| canoe, ours, 1 (B362's before) | 1.02 | 2.17 | 3.15 | 3.74 | 3.81 |
| ship, ours, 4 (B362's table) | 3.61 | 7.56 | 15.00 | 16.58 | 12.54 |
| ship, stalling, 4 | 3.77 | 8.27 | 16.60 | 19.47 | 13.14 |
| ship, stalling, 2 | 3.42 | 7.58 | 14.22 | 17.11 | 9.45 |
| ship, stalling, 1 | 3.12 | 6.36 | 12.54 | 12.04 | 8.03 |

![speed against heading, ours and the stalling sail at each Drives](speeds.png)

- **To windward the stalling sail is far better.** At 40 degrees off the wind with Drives 4, the canoe makes 7.08
  knots and 4.42 knots made good to windward, against 3.83 and 2.19 for ours.
- **`Drives` can come down to about 2, not to 1.** At Drives 2 the stalling sail gives B362's speeds from close-hauled
  to a beam reach: the canoe 4.35, 6.21 and 7.67 against 3.83, 6.04 and 7.84; the ship 3.42, 7.58 and 14.22 against
  3.61, 7.56 and 15.00. The raft falls between 2 and 3. Broad and running she is 10 to 25% slower (the ship running
  9.45 against 12.54), because there the sail drives only by its drag, and the stalling sail's drag is no larger than
  the plate's. At Drives 1 the stalling sail gives about two thirds of B362's speeds, still 1.3 to 2.4 times our plate
  at 1 (B362's "before").
- Heel is unchanged under every Drives: 3 to 5 degrees, the ship 0.7 to 5.

## The verdict: don't

- **What the question hoped for happens only by halves.** The stalling sail does punish a sheet hauled in too far:
  on a close reach the canoe loses a third of her speed for 5 degrees too much. It does not heel her more, though,
  and our plate already slows her when over-hauled, only more gently.
- **No player meets the trim.** Since B369 and D52 the helm trims every sail by itself to `BestSheet`, the autopilot
  peg does the same, and the sheets are no player's place on any boat. Under the stalling sail `BestSheet`'s 20
  degrees is still the best trim. So in play the cliff would never be met. What would change is only how fast the
  boats go and how high they point, and that is a retuning of every kept speed (`sailing.mjs`, the passages, the
  ship's planned knots, `ShipPlanTests`, `WheelOrdersTests`), not a new thing to do.
- **If the curator wants the `Drives` fudge smaller,** the stalling sail is the way: `Drives` about 2 for the same
  speeds on the wind, with running given its own push, since drag alone leaves her 10 to 25% slow there. That is a
  question of the model's honesty, not the player's play, and it needs its own task.
- **If the trim is ever wanted as play** (a hand on the sheet again, reading the telltales or the luff), the sheet
  would first have to go back to a player against D52. That belongs on paper first (`docs/design/PROTOTYPES.md`),
  and only then would this sail table be worth taking. With the heel staying flat, a stall would show only in her
  speed and in the cloth.
