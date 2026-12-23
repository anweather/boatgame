# #1525: a sprint at the oars, then a spent crew

**The question:** would a sprint at the oars (the stroke quickening from the ship's 27 a minute toward 40, more speed
for about a minute and a half, then the crew spent and rowing slower until rested) give a crew a real choice when
they row to ram or row away from a rammer, and would another crew see the stroke quicken in time to read it as the
sign of a ram coming? Today every boat's stroke keeps one pace for ever.

**Verdict: needs Unity to tell, and the core says it is worth taking there.** In the core the sprint makes a real
choice of *when*: begun at the right distance it holes a moored canoe half as hard again from the ship (6.6 litres a
second against 4.4) and more than twice as hard from the raft (2.6 against 1.1); begun too early the crew arrive
spent and hit softer than if they had never sprinted (the ship from 500 m: 2.7 L/s). The quickened stroke can be seen
far past the distance a ram is begun from. What the core cannot tell is the play: whether a crew reaches for it, how
the hand asks for it within few actions (D7), and whether a watcher on the other boat reads it in the game's view.

## What was built

`core/Experiments/E1525` is a console program that reads the core (`World.csproj`) and changes nothing in the game.
It takes `rows`, `seen`, `kept` or `all`, and a folder.

- **The trial rule** (`SprintTrial.cs`, the piece `Oars` would gain). A sprint quickens the stroke to 1.5 s (40 a
  minute; the ship's and the raft's design is 2.2 s, 27 a minute) and multiplies the oars' power by 1.5: the ship's
  station power (`Oars.ApplyBlades`) or the raft's rowers' push (`Oars.Apply`), the raft's blade speed with the
  quicker stroke. Weariness fills while sprinting, all of it in 90 s, and empties in 240 s of steady rowing (90 s
  resting). Until it is empty the crew row at `1 - 0.5 x weariness` of their steady power; a sprint ends by itself
  when it is full. The shape is tug of war's weary hands (`Games/TugOfWar.cs`: each hard stroke tires, time rests,
  tiredness cuts the pull), with rowing's own numbers. It drives the game's own `Oars` through its base numbers
  (read and set by reflection, so no game type is copied or changed): every other force on the boat is the game's.
- **The rows.** The ship (`BoatDesign.Ship`, one player at her rowing station, every oar pulling) and the log raft
  (`BoatDesign.Raft`, her helm rowing) in a calm, held to their heading by a helm as `QuickRun.RowedInACalm` holds
  them. From rest for 300 s: steady, sprinted from the start until spent, and sprinted 45 s. From their cruising
  speed (240 s of steady rowing first), 420 s more with the sprint begun at each 5 s from 0 to 240 s.
- **The ram.** From those cruising runs: a moored canoe 100 to 800 m ahead, reached when the run's distance passes
  it; the speed then, and the canoe's hole from the game's own blow (`Ramming.Strike`, the bow into her beam, as
  `RamTests` lays it).
- **The chase.** Two alike boats both cruising, one behind the other. The one behind sprints; the one ahead answers
  with her own sprint after 0 to 60 s, or never. The gap the one behind closes at most, and how fast.
- **The sign.** The ship's starboard oars drawn as `ShipOars` places them (`ShipOars.BladeAt`) at each moment of the
  stroke, seen from her beam in a view 1920 pixels wide across 60 degrees, at 100 m and 300 m, steady and sprinting.

Every number comes from the game's step. Nothing is drawn by chance.

## From rest

![The ship and the raft from rest](speed.png)

| boat, plan | 90 s | 180 s | 300 s | top speed | 90 to 150 s, mean | least after the sprint |
|---|---|---|---|---|---|---|
| ship, steady | 226 m | 516 m | 902 m | 6.35 kn | 6.25 kn | |
| ship, sprinted until spent | 267 m | 528 m | 882 m | 7.21 kn | 5.75 kn | 5.28 kn |
| ship, sprinted 45 s | 246 m | 527 m | 914 m | 6.72 kn | 6.00 kn | 5.84 kn |
| raft, steady | 219 m | 441 m | 736 m | 5.23 kn | 4.78 kn | |
| raft, sprinted until spent | 283 m | 469 m | 743 m | 6.73 kn | 3.96 kn | 3.55 kn |
| raft, sprinted 45 s | 244 m | 460 m | 756 m | 6.73 kn | 4.63 kn | 4.10 kn |

The issue's test, the trireme: 8.5 knots for a minute and a half, then the crew exhausted. Here the ship gains 41 m
in her 90 s sprint (an 18% lead), tops 7.2 knots against 6.35, then falls to 5.3 knots in the minute after (17% under
her steady pace) and is level again by 180 s, 20 m behind by 300 s. The raft gains 64 m (29%) and falls to 3.6 knots.
So a sprint buys a lead that the spent crew pays back: worth it only when the lead is used.

## Ramming a moored canoe

The ship (her cruising blow 3.2 m/s holes the canoe 4.4 L/s):

| from | never sprinted | sprinted from the start | the last 50 m | the last 100 m | the hardest blow |
|---|---|---|---|---|---|
| 100 m | 31 s, 4.4 L/s | 29 s, 6.1 L/s | 30 s, 5.5 L/s | 29 s, 6.1 L/s | 84 m left: 6.2 L/s |
| 300 m | 93 s, 4.6 L/s | 83 s, 6.6 L/s | 92 s, 5.9 L/s | 91 s, 6.2 L/s | 300 m left: 6.6 L/s |
| 500 m | 155 s, 4.5 L/s | 149 s, **2.7 L/s** | 154 s, 5.7 L/s | 152 s, 6.2 L/s | 242 m left: 6.6 L/s |
| 800 m | 248 s, 4.3 L/s | 254 s, **3.6 L/s** | 247 s, 5.7 L/s | 246 s, 6.2 L/s | 284 m left: 6.6 L/s |

The raft (her cruising blow 2.3 to 2.6 m/s holes it 0.8 to 1.1 L/s):

| from | never sprinted | sprinted from the start | the last 50 m | the last 100 m | the hardest blow |
|---|---|---|---|---|---|
| 100 m | 41 s, 1.1 L/s | 32 s, 2.1 L/s | 36 s, 1.9 L/s | 32 s, 2.1 L/s | 26 m left: 2.6 L/s |
| 300 m | 122 s, 1.1 L/s | 96 s, **0.3 L/s** | 117 s, 1.9 L/s | 113 s, 2.2 L/s | 29 m left: 2.6 L/s |
| 800 m | 325 s, 0.8 L/s | 323 s, 0.8 L/s | 306 s, 2.4 L/s | 306 s, 2.4 L/s | 258 m left: 2.6 L/s |

- **Saving it matters.** Begun too far out, the crew are spent when they reach her and hit softer than a crew that
  never sprinted: the ship from 500 m, 2.7 L/s against 4.5; the raft from 300 m, 0.3 against 1.1.
- **The best moment is different for each boat**: the ship, heavy (143 t), wants her sprint begun 240 to 300 m out,
  and her last 50 m gives most but not all of it (5.7 to 5.9 L/s of 6.6); the light raft wants hers begun 25 to 50 m
  out. That is a skill to learn per boat, which is a choice, not bookkeeping.
- How hard a ram holes is steep in speed (`Ramming`: nothing at 1 m/s, 2.1 L/s at 2.5, 5.6 at 3.5 for the ship), so
  the sprint's 15% more speed is 50% more hole.

## Rowing away from a rammer

Two alike boats, both cruising, the one behind sprinting at 0 s:

| the one ahead | the ship: gap closed at most | its closing speed | the raft: gap closed at most | its closing speed |
|---|---|---|---|---|
| never answers | 37 m (at 100 s) | 0.5 m/s | 64 m (at 92 s) | 1.0 m/s |
| answers after 5 s | 2 m | 0.1 m/s | 4 m | 0.9 m/s |
| answers after 10 s | 5 m | 0.1 m/s | 8 m | 1.0 m/s |
| answers after 20 s | 9 m | 0.3 m/s | 15 m | 0.9 m/s |
| answers after 30 s | 14 m | 0.4 m/s | 22 m | 0.4 m/s |
| answers after 60 s | 27 m | 0.4 m/s | 44 m | 0.7 m/s |

- A boat that answers a sprint with her own within 10 s gives up 5 m (the ship) or 8 m (the raft); one that never
  answers gives up 37 m or 64 m. So the sign is worth reading, and 10 s is about four or five of her strokes.
- A stern chase between like boats never makes a ram that holes: the closing speed stays at 1 m/s or under, where
  `Ramming` holes nothing. A ram is something done to a boat that is slower, still or crossing ahead; a like boat
  that sees it coming and rows away is safe. That is D24's "avoiding a danger stays the better answer".

## The sign: the oars seen from her beam

![From 100 m](oars-100m.png)

![From 300 m, each screen pixel drawn four wide](oars-300m.png)

| from | her length | a blade's sweep fore and aft | its lift | the loom's thickness | the blade's width |
|---|---|---|---|---|---|
| 100 m | 466 px | 42 px | 7.5 px | 1.3 px | 3.7 px |
| 300 m | 155 px | 14 px | 2.5 px | 0.4 px | 1.2 px |
| 600 m | 78 px | 7 px | 1.2 px | 0.2 px | 0.6 px |
| 1000 m | 47 px | 4 px | 0.7 px | 0.1 px | 0.4 px |

A watcher counts 4.5 strokes in 10 s at the steady stroke and 6.7 sprinting. The blades' sweep, all twelve of a side
together, is 14 pixels at 300 m and still 4 at 1 km, so the beat can be counted far beyond the 300 m a ship's ram
begins from. At 300 m the looms are under a pixel: what is seen is a row of blade-dots swinging and lifting together,
and the beat of that swing. (The frames 0.38 s apart catch the sprint's 1.5 s stroke at four fixed places, which is
why its rows repeat.) This is a drawing of where the game puts the oars, not the game's view: no haze, no sea, no
light.

## What it would cost

M, as the issue guessed:

- `Oars`: the rule above, about 40 lines in the plain class, with its tests in `core/Tests.Boats/` (`ShipOarsTests`
  beside it): the weariness, the period and the power's share in `Swift`, the ask and the ease. `ShipOars` and the
  raft's drawn stroke already follow `period`, so the quicker beat shows on its own.
- The hand's ask (D7), in `Sailor` and `BoatHelm` (`WheelOrders` for the ship's station): no new button.
- The network: the sprint and the weariness shared with a copy (`NetBoat`, `ISharedBoat`), or a copy keeps the old
  period (`Oars.Keep`) and the other crew sees no sign. A save field only if weariness should outlast a reload.
- The words: "sprint" and "spent" in `docs/design/GLOSSARY.md`.

## What a Unity builder must still do

1. Choose and wire how a hand asks: the issue's suggestion, the rowing hand closing again on the catch in time with
   the stroke, at the rowing place (`Grip.Rowing`) and the ship's station; letting the rhythm go eases it.
2. Share the sprint with copies, so a second player sees the ship's oars quicken (`ShipOars`, `Oars.Keep`).
3. Look from a second boat at 100 m, 300 m and 600 m, in the game's view with its haze and sea, steady and
   sprinting: can a player tell which, and from how far? Film it.
4. Play it as the issue asks: one crew rams a moored canoe from 300 m and 500 m, and once rows away from a boat
   rowing at them. Do they use the sprint, and do they learn to save it (the ship about 250 m out, the raft about
   40 m)?
5. Check the steady rowing in play against the core's here: the raft 4.8 knots and the ship 6.3, the same as the
   game's own calm-rowing measures (`QuickRun.RowedInACalm` 4.789, `ShipRowedInACalm` 6.3, in `numbers.md`; the
   Boats `CLAUDE.md` still says 2.703 for the raft, an older figure). The sprint's distances scale
   with it.

## Files

- `core/Experiments/E1525/`: `Program.cs` (the runs, the ram, the chase, the pictures), `SprintTrial.cs` (the
  trial rule), `Plot.cs`, `Png.cs` and `Font.cs` (from E1329).
- `numbers.md`: every table, the speed every 25 s, and the game's own calm-rowing lines beside these.
- `speed.png`, `oars-100m.png`, `oars-300m.png`.
