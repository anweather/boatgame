# E1175: tell-tales on the sail

**Dropped (2026-12-22): the code is not in the game.** It stays on the branch `chore/E1175-tell-tales`, pushed: the yarns' rule `TellTales.cs` with its tests, their drawing `TellTaleYarns.cs` and the console project E1175. The files named below are that branch's.


Issue: https://github.com/anweather/boatgame/issues/1175. From KQED Quest, "The Physics of Sailing" (6:20 to 7:45).

## The verdict: don't, for now

- **If a hand held the sheet, they would work.** The sheet was held at every 3 degrees. "Both yarns streaming" marks
  out the sheets that keep the boat within 0.5 knots of her best speed. On a close reach (60 degrees off the wind) the
  match is exact. On a beam reach it runs a few degrees too far toward eased. Today the only sign is the luff's
  shiver, and the boat has already lost 2.6 to 4 knots when it starts. Nothing at all shows when the sheet is hauled
  in too hard. The yarns show both.
- **But no player holds a sheet** (D52, B369). The helm trims every sail by itself to `Sail.BestSheet`, 20 degrees of
  attack. So in play the yarns have almost nothing to say:
  - **The canoe:** they stream at every heading from 30 to 135 degrees off the wind, and never flicker.
  - **The raft:** they lift close-hauled, where her square sail is at its stop (38 degrees of boom). There they
    mean "you are steering too close to the wind", and they start 5 to 10 degrees before the luff shivers. That
    is a true steering sign, but her best way to windward (40 degrees off) is made with the windward yarn up 77%
    of the time.
  - **The ship:** her middle sail is at its stop from close-hauled to 120 degrees off the wind. There the yarns
    flicker 26 to 48 times a minute. They tell the player nothing they can act on.
- **So:** leave the switch off and the issue's play test unrun. Take the yarns only if the sheet goes back to a
  player's hand (against D52, which is the user's ruling and needs paper first, `docs/design/PROTOTYPES.md`), or if
  the stalling sail (E1174) is taken and the helm's trim can be wrong. If they are taken, move the windward yarn's
  lift from 12 degrees to about 16 (below).
- **A side finding for the curator, separate from the yarns:** across the wind, the ship's middle sail sits at 5 to
  9 degrees of attack. It is under `Sail.Luffing`'s 4 degrees 19% of the time at 90 off, and 28 to 45% from 30 to
  80 off. Wherever the game reads `Luffing`, she shows a luffing sail for that share of a reach: the cloth's
  shiver, the boom's flutter, the debug panel's "luffing" and the flap's sound. Whether that is seen in play is
  for Unity to tell.

## The question

Would tell-tales let a player find the best trim by eye? Tell-tales are short wool yarns on both faces of the sail
near its luff. Both stream aft when the sail is set right. The lee yarn lifts when the sail is hauled in too hard,
and the windward yarn lifts when it is eased too far. Today the only signs of a wrong trim are the shiver of a luffing
sail (`Sail.Luffing`, an angle of attack under 4 degrees) and the boat's speed.

## What was built

- **`TellTales`** (`unity/Assets/Boat/Scripts/Boats/TellTales.cs`, plain, in the core; `core/Tests.Boats/TellTalesTests.cs`,
  17 tests): three pairs of yarns, one pair a quarter, half and three quarters of the way up the sail, 3 of the cloth's
  24 columns in from the luff, each yarn 0.3 m long in three segments. Each is drawn on `SailShape`'s cloth, so it
  rides the belly. The angle of attack sets how far each yarn lifts:
  - the windward yarn starts at 12 degrees and is wholly up at 4, where `Sail.Luffing` starts;
  - the lee yarn starts at 28 degrees and is wholly up at 36, where the debug panel says "stalled (let out)";
  - in between, both lie along the cloth.

  A lifting yarn bends off its face and turns over toward the luff, up to 160 degrees, and twirls by up to 25 degrees.
  A streaming yarn shakes by 4 degrees. Both motions follow the game clock, with nothing random in them. Under 1 m/s of
  apparent wind the yarns hang straight down, and they stream fully from 3 m/s. `TellTales.Read` sorts a moment into
  four readings: slack, streaming, the windward yarn lifting, the lee yarn lifting.
- **`TellTaleYarns`** (Unity only) draws the six yarns as lines on a boat's first sail in the rope's look. It eases them
  over 0.15 s and lays them each time `BoatRig.ShapeSail` shapes that cloth. It is made only with **`-tell-tales`**,
  a row in `CommandLine.cs`, off by default. Without the switch nothing is made or drawn, and no sum the game runs
  changes. There is no button (D7): the yarns are read, not worked.
- **`core/Experiments/E1175`** sails the core's boats on the core's sea in a fresh wind (level 2, the swell of the
  speeds scene). It uses play's ordinary gusts (0.15) and steers as `QuickRun.SailsAt` does. The sheet is either
  trimmed as the helm and the peg trim it (toward `BestSheet` at 40 degrees a second) or held where a hand puts it.
  It reads the first sail's tell-tales every physics step.
  Run it with `dotnet run --project core/Experiments/E1175 -c Release -- <heading|sheet|luff|draw> <folder>`.
  On 4 cores, `heading` takes about 8 minutes, `sheet` about 15 and `luff` about 3.

![the yarns at three trims, seen from above](trims.png)

## What was measured

### 1. With a hand on the sheet (`sheet.csv`)

The raft and the village canoe each held their sheet at every 3 degrees of boom. They sailed 60, 90 and 135 degrees
off the wind, with 40 s to settle and then 40 s read.

| boat, off the wind | best, knots (sheet) | within 0.5 kn of best | both yarns stream (95% of the time) | windward yarn up half the time from | the luff shivers half the time from | lee yarn up half the time from |
|---|---|---|---|---|---|---|
| canoe 60 | 5.39 (27) | 21 to 33 | 21 to 36 | 45 (-1.8 kn) | 51 (-2.6 kn) | 18 (-0.6 kn) |
| canoe 90 | 7.76 (36) | 30 to 45 | 36 to 57 | 63 (-2.0 kn) | 75 (-4.1 kn) | 30 (-0.2 kn) |
| raft 60 | 6.34 (38, her stop) | 38 to 44 | 38 to 44 | 50 (-1.4 kn) | 59 (-3.4 kn) | (her stop) |
| raft 90 | 8.21 (47) | 47 to 56 | 50 to 59 | 68 (-1.7 kn) | 77 (-3.3 kn) | 44 (-0.9 kn) |

- **On a close reach "both streaming" is the good band.** For the canoe at 60, the sheets where both yarns stream (21
  to 36) are the sheets within 0.5 knots of her best (21 to 33), and one more. For the raft at 60 they are the same
  three sheets.
- **On a beam reach the windward yarn lifts late.** For the canoe at 90 both still stream at 57, where she is 1.6
  knots slow. Before it lifts outright, the windward yarn starts to flicker (in 3 to 5% of the time) from 51, about
  0.6 knots slow. Lifting from 16 degrees of attack instead of 12 would put its first flicker near the edge of the band.
  The lee yarn is a little early: half up at 30, still within 0.2 knots.
- **The luff's shiver comes far too late to trim by.** It shows half the time only when she has lost 2.6 to 4.1 knots,
  a half to two thirds of her speed.
- **Over-hauled, today shows nothing,** and the lee yarn shows it.
- **Broad off the wind (135) they don't help,** as real tell-tales don't. The plate's best there lies at 23 to 36
  degrees of attack, with the lee yarn lifted half the time (the canoe's best, 8.95 knots, has it up 51%). The speeds
  there also swing by a knot from sheet to sheet with the gusts and the swell (`sheet.csv`).

### 2. With the helm trimming, as in play (`heading.csv`)

Each boat held each heading from 30 to 180 degrees off the wind, with a minute to settle and then a minute read.

![what the yarns read at each heading, the helm trimming](heading.png)

| boat | where both stream | where the windward yarn lifts | flickers a minute (upwind) | best to windward |
|---|---|---|---|---|
| raft | 55 to 120 off (100%) | 30 to 45 off (her stop): 94%, 87%, 77%, 17% | 10 to 61 | 0.49 kn at 40 off: windward yarn up 77%, luff shivers 4% |
| canoe | 30 to 135 off (100%) | never | 0 | 2.48 kn at 45 off: both stream |
| ship | only from 135 off (88 to 93%) | 30 to 120 off: 29 to 77% | 26 to 48 | 3.17 kn at 65 off: windward yarn up 71%, luff shivers 36% |

- **The canoe's trim is always right.** Her boom comes in to 12 degrees, so `BestSheet`'s 20 degrees of attack is held
  from 30 to 135 off (10% to 90% of the time within 19.5 to 20.2). There is nothing for her yarns to say.
- **The raft's say "too close to the wind".** At 45 off her square sail is at its stop and her attack falls to 7 to 12
  degrees. At 40 her best way to windward is made with the windward yarn up 77% of the time and the luff shivering 4%.
  At 35 the luff shivers 60% of the time and she makes less. Steered by her yarns ("bear away until they stream") she
  would sail at 45 to 50 off and make no way to windward (-0.04 and -0.39 knots).
- **The ship's are noise.** Her fast way brings the apparent wind forward, so her middle sail sits at its 38 degree
  stop from 30 to 120 off. Its attack swings from 1 to 16 degrees (the 10% and 90% marks) as she rolls and the gusts
  come. Her yarns flick between up and streaming 26 to 48 times a minute.
- **Running, the lee yarn is up at every heading past about 150:** the boom is at its 88 degree stop and the wind
  is square to the cloth. That is true of a real sail, and nothing can be done about it. The ship running at 180 has
  the apparent wind under 1 m/s 31% of the time, so her yarns hang slack then.

### 3. Swung slowly up toward the wind (`luff.csv`)

From 90 off to 15, at half a degree a second, the helm trimming:
- **The raft:** the windward yarn is up half the time from 65 degrees off, and the luff shivers from 54.
- **The ship:** the windward yarn from 92 and the luff from 85.
- **The canoe:** neither until about 21 off.

On the raft and the ship the yarn leads the shiver by 7 to 11 degrees, about 15 to 20 s at that pace. Swung like this,
each boat carries her way up the wind, so the headings are not her steady ones (section 2 has those).

## What waits for Unity and for players

- **Unity:** the look in play with `-tell-tales`. They are drawn in the rope's look; a coloured wool may be wanted.
  Also their width at the helm's distance, and the picture at three trims beside a photo of real tell-tales. Also,
  whether the ship's luffing a third of a reach (the side finding) shows.
- **Players:** the issue's play test, timed to within 0.5 knots by the sheet alone, needs a sheet a player holds. D52
  took that away, so it waits on the curator and the user.

## Files a Unity builder must compile

- `unity/Assets/Boat/Scripts/Boats/TellTales.cs` and `.meta` (new, plain, also in `core/World/World.csproj`)
- `unity/Assets/Boat/Scripts/Boats/TellTaleYarns.cs` and `.meta` (new, Unity only)
- `unity/Assets/Boat/Scripts/Boats/BoatRig.cs` (four lines: the yarns made in `Build` with the switch, laid in
  `ShapeSail` for the first mast, hidden while it is furled)
- `unity/Assets/Boat/Scripts/World/CommandLine.cs` (the `-tell-tales` row)

Compiled here with Roslyn against Unity 2021.3's engine DLLs (the `UnityEngine.Modules` package): `TellTales.cs` and
`TellTaleYarns.cs`, with the world and boat-plan modules, `Sail.cs` and `SailShape.cs`, build with no error; a planted
error in `TellTaleYarns.cs` was caught. The whole game's scripts give the same 693 errors as develop, line for line,
none new. All of them are Unity 6, URP, Netcode, Vivox and Input System APIs that the old DLLs lack. They stop the
compiler before it checks method bodies, so `BoatRig.cs`'s four lines were checked by reading only.
