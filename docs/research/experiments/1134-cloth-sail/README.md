# 1134: a luffing or let-go sail as a Verlet cloth

## The question

When the sail luffs (it lines up with the wind and shakes) or its sheet is let go, would it read more like a real one if
it were drawn as a small cloth of points? The cloth would be stepped by Verlet's rule, and a few passes of Jakobsen's
relaxation would hold its seams to length. It would be pinned at the mast and the yard, pushed by the apparent wind and
swung by the boat's roll. The game draws it now as sums of sines over a fixed shape (`SailShape.Shape`). (Issue #1134,
from the DepthBuffer cloth-and-ropes note.)

**Verdict: don't take the cloth.** It doesn't give the two things the question was about:

- **Folds travelling aft from the luff.** The cloth's flogging stays in the last fifth of the sail, by the leech (the
  back edge). Its middle moves no more than the sums' (0.9 cm rms for both while luffing).
- **A swing with the roll.** Over the whole sail, the swing is the same as the sums' (2.6 against 2.7 cm).

Its costs are also real:

- At 4 to 8 passes it stretches like rubber: 2.5 to 6% on average, with seams 14 to 53% long at the worst.
- It blows up on a frame of 0.25 s, unless a long frame is split into small steps.
- It costs 2 to 4 times the sums.
- It holds a state that two players' screens would have to share.

It does show three things the sums lack, and they could be put into the sums cheaply. See "What could be taken instead"
below. Nobody watched this against reference film of a real sail here: this session can't play video. The three clips
are in this folder for a person to do that.

## What was built

`core/Experiments/E1134/` is a console program. It reads the core and changes nothing.

- **`Rig.cs`: the canoe's sail as `BoatRig` hangs it.** It takes its numbers from `BoatDesign.Canoe`: 1.13 m wide,
  1.77 m tall, its foot 0.4 m above the deck and its luff 0.12 m behind the mast.
  - The mast rolls 10° each way over 4 s, about a point 0.25 m below the deck.
  - The apparent wind is 6 m/s from 45° off the bow. From 16 s it gusts: four gusts, their times, lengths (1.2 to
    2.2 s), strengths (+25 to +60%) and veers (up to ±8°) taken from `Seeded`.
  - There are three cases:
    - **drawing:** the yard at 30°, so the wind meets the sail at 15°;
    - **luffing:** the yard at 43°, the wind at 2°, so `Sail.Luffing` is true;
    - **let go:** the yard left at the drawing 30° and the clew (the sail's free lower corner) let go. The sums can't
      draw that set. In the game, the boom with its sheet let go swings to the wind, so the sums are drawn luffing
      at 43°, as the game would draw them.
- **`Sails.cs`: the two sails.**
  - **The sums.** `SailShape.Shape`, called as `BoatRig.ShapeSail` calls it. Its fill and shiver are eased toward the
    game's own flat-plate push (`Sail`'s numbers: 1.3 × sin(2.2α), and 0.05 along the wind), with the roll's motion in
    the apparent wind.
  - **The cloth.** The same 25 × 19 points, and 0.3 kg/m² of cloth.
    - The luff and the yard are pinned to the rolling rig.
    - Each point is stepped by plain Verlet, the video's form, at 60 steps a second.
    - Jakobsen's passes hold the seams: across and up, both diagonals, and weak bending ties two points apart (0.1 of
      a pass).
    - Every triangle is pushed as a little plate by the same `Sail` numbers, at its own angle to the wind it feels,
      after its own motion is taken off.
    - The clew is held by a sheet of fixed length to a cleat on the quarter, which the relaxation treats as a rope.
      It is free when the sheet is let go.
- **`Run.cs`.** Steps both sails together for 28 s: 4 s to settle, 12 s of steady wind, then 12 s of gusts. It keeps
  every frame and measures them in the rig's own frame, with the roll taken off. The measures are:
  - the belly;
  - the flogging at the leech, at mid height. This is the motion faster than one second, as rms and as its main pace
    (Hz).
  - how fast folds travel aft along the sail, by cross-correlating points a quarter and three quarters of the way back.
    The match is the peak correlation; near 1 means one clean travelling wave.
  - how much of the motion is at the roll's own 0.25 Hz.
- **`Pictures.cs`.** Draws shaded frames and fold-against-time maps, and moving clips as animated PNGs. The clips play
  in a browser.

Run it again with `dotnet run -c Release --project core/Experiments/E1134 -- docs/research/experiments/1134-cloth-sail`.
It takes about a minute and prints every table below.

## What it found

### Side by side

| case | sail | wind | belly (cm) | flog at the leech, rms (cm) | its pace (Hz) | folds travel aft (m/s, match) | swing with the roll, whole sail (cm, lag) | swing at the leech (cm) |
|---|---|---|---|---|---|---|---|---|
| drawing | sums | steady | 6.4 | 0.4 | 3.3 | 4.8 (0.84) | 0.8 (108°) | 0.0 |
| drawing | sums | gusting | 6.8 | 0.5 | 3.3 | 4.8 (0.60) | 0.7 (105°) | 0.0 |
| drawing | cloth | steady | 14.0 | 4.0 | 7.0 | 11.3 (0.53) | 2.5 (82°) | 5.5 |
| drawing | cloth | gusting | 15.3 | 5.0 | 7.4 | none | 2.6 (60°) | 5.7 |
| luffing | sums | steady | 1.5 | 0.2 | 3.3 | 1.8 (0.93) | 2.7 (108°) | 0.0 |
| luffing | sums | gusting | 2.5 | 0.3 | 3.3 | 1.8 (0.89) | 2.3 (93°) | 0.0 |
| luffing | cloth | steady | 1.7 | 4.2 | 6.9 | 2.6 (0.44) | 2.7 (87°) | 6.0 |
| luffing | cloth | gusting | 2.8 | 5.3 | 6.9 | 3.8 (0.29) | 2.6 (62°) | 5.6 |
| let go | sums (luffing, as the game draws it) | steady | 1.5 | 0.2 | 3.3 | 1.8 (0.93) | 2.7 (108°) | 0.0 |
| let go | cloth | steady | 14.3 | 4.2 | 6.5 | 3.8 (0.29) | 2.6 (80°) | 5.6 |
| let go | cloth | gusting | 15.5 | 5.2 | 6.2 | 4.2 (0.39) | 2.7 (58°) | 5.7 |

Flogging over the whole sail, as the rms of every other point (steady | gusting):

| case | sums (cm) | cloth (cm) |
|---|---|---|
| drawing | 0.2 \| 0.2 | 0.5 \| 1.1 |
| luffing | 0.9 \| 0.9 | 0.9 \| 1.4 |
| let go | 0.9 \| 0.9 | 1.1 \| 1.6 |

What these say:

- **The sums' leech never moves.** Their shape is held at zero along the leech
  (`hold = sin(π u^0.8)` is 0 at u = 1). A real flogging sail moves most there. The cloth's leech flogs 4 to 5 cm.
- **The sums already send their folds aft.** `sin(11u − 17t)` is a wave travelling aft at 1.8 m/s, and it shows as
  one clean wave (match 0.93). Its pace stays at 1.8 m/s and 3.3 Hz whatever the wind. The cloth's folds travel at
  2 to 4 m/s, a third to two thirds of the wind, but only as a weak wave (match 0.3 to 0.6). They stay by the leech
  and don't start at the luff. The map `folds-over-time.png` shows it: the sums' stripes slant across the whole width,
  and the cloth's stay in the last few columns.
- **The roll moves both sails by about the same.** The sums swing 2.7 cm over the whole sail, through their eased
  fill as the roll changes the apparent wind. The cloth swings 2.6 cm. The cloth's swing lags the roll by about 90°, so
  the air drives it through the roll's speed, not the cloth's own weight. Only at the leech is it plain: 6 cm against
  0. Taking the roll away (below) leaves the cloth's flogging unchanged, so the wind makes the flogging, not the
  roll.
- **The let-go set is the cloth's real gain.** With the clew free, the cloth blows out to 14 cm of belly and droops
  11 cm at the foot. It wrinkles in diagonal folds from the clew (`frames-let-go.png`). The sums can only draw a let-go
  sail as one more luffing sail.

### By wind, weight and cut (steady)

Luffing at 3, 6 and 10 m/s:

| wind | sums: flog rms, pace, folds aft | cloth: flog rms, pace, folds aft |
|---|---|---|
| 3 m/s | 0.1 cm, 2.7 Hz, 1.8 m/s | 3.9 cm, 2.9 Hz, 1.9 m/s |
| 6 m/s | 0.2 cm, 3.3 Hz, 1.8 m/s | 4.2 cm, 6.9 Hz, 2.6 m/s |
| 10 m/s | 0.5 cm, 3.3 Hz, 1.8 m/s | 7.9 cm, 9.3 Hz, 2.6 m/s |

The cloth's pace rises with the wind, about 3 times from 3 to 10 m/s, as a real flag's or sail's does. The sums'
amplitude grows with the wind, but their pace and speed stay where they are.

Without the roll (mast still, steady wind), the cloth flogs 4.1 cm at 6.4 to 6.9 Hz in all three cases, the same as
with the roll.

The cloth's weight, luffing at 6 m/s:

| kg/m² | flog | pace | swing at the leech |
|---|---|---|---|
| 0.15 | 4.2 cm | 10.0 Hz | 6.2 cm |
| 0.3 | 4.2 cm | 6.9 Hz | 6.0 cm |
| 0.6 | 4.9 cm | 4.7 Hz | 5.7 cm |
| 1.2 | 7.1 cm | 3.0 Hz | 5.7 cm |

The pace depends on the weight about as 1/√mass, so it is a knob that needs a right answer. The canoe's sail is a
woven mat, heavier and stiffer than canvas, and nobody here knows its right value.

The bending ties (0, 0.1 and 0.3 of a pass) change the flogging by less than a centimetre and the pace not at all.

A cloth cut full, with 3 to 10% spare cloth along its chord as a real sail has, raises the whole-sail flogging only
from 0.9 to 1.4 cm while luffing. The folds still don't travel from the luff.

### Seams, cost and a hitched frame

| passes | cost a step (µs of processor time, one thread) | drawing: mean / worst stretch | luffing: mean / worst stretch |
|---|---|---|---|
| sums (`SailShape.Shape` alone) | about 80 to 100 | | |
| sums, turned to the world | about 100 to 120 | | |
| 2 | 105 to 153 | 11.8% / 59% | 11.4% / 55% |
| 4 | 163 to 212 | 6.4% / 53% | 5.3% / 27% |
| 8 | 263 to 318 | 3.9% / 45% | 2.5% / 14% |
| 16 | 503 to 567 | 2.6% / 36% | 1.2% / 7% |
| 32 | about 960 to 1270 | 1.7% / 26% | 0.6% / 4% |

The costs vary by about 20% over three runs on this cloud machine. They are read as the process's processor time over 6,000 steps: the lint allows no Stopwatch outside its listed tools.

- **The cloth costs more than the sums.** At 4 passes it is about twice the sums, and at 8 about 3 times. It holds
  seams to canvas's under 1% only at 32 passes, which costs 12 times the sums.
- **The worst stretch is at the clew while drawing,** where the sheet takes the whole push of the wind. Moving the
  sheet first in each pass brought it down from 240% to 73%, which is still bad.

**A hitched frame.** One long frame was put in at 10 s.

| frame | plain Verlet, 4 or 8 passes | the same frame split into steps of 1/60 s or less |
|---|---|---|
| 0.1 s | held, but jerked: seams 100 to 200% long and points at 8 to 20 m/s for a frame or two, settling within a second | held, with no jerk |
| 0.25 s | broke into NaN in every case, at 4 or 8 passes (`hitch-let-go.png`) | held, with no jerk |
| 0.5 s | broke into NaN in every case, at 4 or 8 passes | held, with no jerk |

This is the trouble the video named. Splitting the frame cures it, at the cost of up to 30 steps in the frame after a
long stall.

### The same run twice

Run twice, the cloth gives the same fingerprint (C18DBE95AD7415F1) on one machine. Its state builds up over time,
though: a player who joins late would see a different flog unless the state were sent or the cloth reset. The sums
are a pure function of the clock.

## The pictures

- **`frames-luffing.png`, `frames-let-go.png`, `frames-drawing.png`.** Six moments over one roll (from 8 s, every
  0.67 s). The sums are on the upper row and the cloth on the lower one.
  - Each cell is shaded from the leeward quarter, with the mast, the yard, the hull's line and (for the cloth) the
    sheet drawn in.
  - Under it are three rows of the sail seen from above, as the mast sees them with the roll taken off: near the foot
    (orange), the middle (blue) and near the head (green).
- **`folds-over-time.png`.** The sail's middle row across, with time running down 4 s. Orange is to leeward and blue to
  windward, ±8 cm.
  - For each case: a bar of the roll (red to starboard, blue to port), then the sums and the cloth in steady wind, then
    the sums and the cloth in gusts.
  - Folds travelling aft slant down to the right. The sums slant across the whole sail; the cloth's fine stripes sit
    at the leech.
- **`clip-luffing.png`, `clip-let-go.png`, `clip-drawing.png`.** 4 s clips at 12 frames a second, the sums on the left
  and the cloth on the right. They are animated PNGs: open them in a browser.
- **`hitch-let-go.png`.** The let-go cloth over the 0.25 s hitch, every 0.1 s: plain Verlet tearing apart. It is NaN by
  the last cell.

## What could be taken instead

This is not part of the verdict, but a smaller task for the curator to weigh. Three things the cloth showed could be
put into the sums for almost no cost, with no state and nothing to share between players:

- the shiver's pace and its travel speed rising with the apparent wind (about 3 times from 3 to 10 m/s), not fixed at
  17 and 29 rad/s;
- the leech free to flutter, its amplitude largest at the leech and not held at zero;
- a let-go set unlike luffing: the clew blown out to leeward and drooping, with folds running in from the clew.

Each can be judged in a picture outside Unity first, the same way as here.
