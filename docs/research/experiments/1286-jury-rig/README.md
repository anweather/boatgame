# #1286: a jury rig for a crew with no spare spar

**The question:** when the mast breaks and there is no spare, would an oar (or the stump) stepped in its place, with
the sail cut down to a third, give the crew a slow way home worth having beside rowing?

**Verdict: take it on the raft only, and it is a narrow yes. Don't, on the canoe and the ship.**

- **The raft, where it beats rowing:** at wind level 2.5 with the usual gusts, 3 km downwind takes 13 minutes under the
  jury rig and 15 rowed (14% less). Across the wind, sailing first and then rowing back what she slid downwind takes 25
  against 32.
- **The raft, where it doesn't:** home upwind is 22 to 28 minutes rowed, and the jury rig alone never gets there at
  levels 2 to 3. In a light wind (level 1) downwind it takes 35 minutes against 16. At level 3 a gust breaks it within a
  minute on every heading.
- **The canoe and the ship:** never a tenth quicker than their oars at any wind or way home. The canoe paddles home in
  11 to 16 minutes whatever the wind does.

So the gain on the raft is 2 to 7 minutes in 3 km, in a band around level 2.5. Whether that is worth a hand's act and
a look is for a play to say. It is not built into the game; the real task is below.

## The bar, written before the first run

Home is 3 km off: downwind, across the wind, upwind, at wind levels 1, 2 and 3, on the raft, the village canoe and the
ship. The jury rig is worth having on a boat if both hold:

1. **a plain case where it beats rowing home:** at some wind and way home, the jury rig (alone, or with the oars that are
   left) gets her home in at least a tenth less time than all her oars do;
2. **a plain case where it doesn't:** at some other wind or way home it takes at least a tenth longer, or never gets there.

If only one of the two holds there is no choice to make, and the answer is don't.

The bar was not changed. One way home was added to the tables after the first runs, "jury rig, then rowed", because a
crew would do it. The raft passes without it, on the downwind case.

## What was built

`core/Experiments/E1286` is a console program that reads the core and changes nothing in it. Each boat is held at a
heading on the core's sea, and the way she makes over the sea is measured.

- **The jury rig** is the game's own `Sail` with a third of it set and its middle lower (0.58 of the height, a third of
  the area in the same shape). Its yard cannot come in closer than 60 degrees, so it goes slack near 60 and starts to
  pull near 70. It is hoisted over 20 seconds.
- **Its mast** breaks in a wind of 13.5 m/s square on. On the raft that is 666 N m, about what a 5 cm ash oar takes. On
  the canoe an oar is far stronger than her small sail needs, so there the weakness would be a rule and not the wood. No
  oar would hold a third of the ship's sail.
- **The oars left:** the raft keeps one of two (a second player pulls it while the first steers), the canoe half her
  paddles, the ship all but one.
- **Rowed** is one player with all the oars, as `QuickRun` rows each boat. **Adrift** is no sail and no oars.
- The time home is the quickest single heading, or two shared. A heading where the mast broke does not count.

## What was measured

**On a reach and close to the wind**, in a steady wind, knots over the sea:

| boat | wind | whole rig, 90 degrees off | jury rig, 90 off | jury rig, 70 off (made good to windward) | rowed, 90 off | rowed straight upwind |
|---|---|---|---|---|---|---|
| raft | 1 | 4.5 | 2.6 | 1.1 (+0.2) | 5.6 | 5.2 |
| raft | 2 | 7.9 | 5.5 | 3.1 (+0.1) | 5.3 | 4.4 |
| raft | 3 | 11.5 | 8.1 | 5.9 (-1.5) | 5.0 | 3.5 |
| canoe | 1 | 3.8 | 1.7 | 0.3 (+0.1) | 8.6 | 8.0 |
| canoe | 2 | 8.0 | 4.0 | 1.8 (+0.3) | 8.4 | 7.4 |
| canoe | 3 | 12.2 | broke | 3.5 (+0.6) | 8.1 | 6.3 |
| ship | 1 | 7.7 | 3.5 | 0.9 (+0.1) | 8.9 | 9.3 |
| ship | 2 | 14.7 | 7.3 | 1.9 (+0.1) | 7.0 | 6.3 |
| ship | 3 | 22.3 | broke | broke | 5.3 | 3.8 |

**The best angle she holds** is about 70 degrees off the wind, where she just about stops losing ground. The raft at
level 2 makes 3.1 knots there with the wind felt at 67 degrees. The real yacht made about 2 knots at 70 degrees, and the
game's boats go about twice as fast as real ones, so the model is in the right place.

**Home from 3 km on the raft, minutes:**

| wind | home lies | jury rig alone | jury rig, then rowed | jury rig and one oar (two players) | rowed | adrift |
|---|---|---|---|---|---|---|
| 1, steady | downwind | 35 | 16 (all rowed) | 19 | 16 | 107 |
| 1, steady | across | 45 | 19 (all rowed) | 29 | 19 | never |
| 1, steady | upwind | 423 | 19 (all rowed) | 42 | 19 | never |
| 2, gusts | downwind | 14 | 14 | 13 | 14 | |
| 2, gusts | across | never | 25 (all rowed) | 23 | 25 | |
| 2, gusts | upwind | never | 22 (all rowed) | 60 | 22 | |
| **2.5, gusts** | **downwind** | **13** | **13** | **12** | **15** | |
| **2.5, gusts** | **across** | never | **25** | 32 | **32** | |
| 2.5, gusts | upwind | never | 26 (all rowed) | 70 | 26 | |
| 3, steady | downwind | 11 | 11 | 10 | 14 | 16 |
| 3, steady | across | never | 24 | never | 36 | never |
| 3, steady | upwind | never | 28 (all rowed) | never | 28 | never |
| 3, gusts | any | broke | as rowed | broke or slower | 15, 37, 28 | |

**Why the oars win so often:** the game's rowing is fast (B354 and the doubled speeds), 5 to 6 knots on the raft and
over 8 on the canoe, for as long as the player likes with nobody tiring. A real crew under a jury rig is choosing
between 2 knots of sailing and very little rowing. If rowing ever tires a crew, this question should be asked again for
all three boats.

## Not checked

- Players: whether they think of it, and whether it feels worth it. The numbers here only say it would not be silly.
- The canoe was run in gusts at level 3 only, and the ship not at all in gusts. Neither could gain from them.
- One start of the sea for each run; 60 seconds measured (90 on the ship, 120 in gusts) after 40 to 120 to settle. A
  difference of a minute or two in the tables is within what the sea does by itself.
- The raft's own sail only, not the woven one, which is half as large again. The note the issue names
  (`boats-2026-12-16-yachting-monthly-jury-rig.md`) is not in the repository, so the yacht's numbers are the issue's.

## The real task

**A raft whose mast has broken, with no spare, can step an oar as a short mast** (feature, Unity, cost M). Play it
first with two players before finishing its look.

- **The act:** a hand lets go of one of the raft's oars looking at the broken mast's foot, the same act as the spare spar
  (`SailorHands.PutSpar`, D7: no new button). `BoatRig.StepMast` gets a jury kind beside the whole one. Raft only.
- **The sail:** a third of the cloth, `Sail.height` at 0.58 of the whole rig's, `minBoom` 60, and a mast strength of a
  third of the sail square on in 13.5 m/s (666 N m under her own sail). The mast's creak warns as now (`StrainSign`).
- **The choice:** that oar is gone from rowing while it is stepped. A hand can take it back out, which strikes the
  sail. If a gust breaks it, the oar is broken. Decide on paper how a crew gets another before building.
- **After:** a spare spar or the village's mast stepped later gives the whole rig and hands the oar back.
- **Shared and saved:** which rig stands, in `NetBoat` and the save.
- **The look:** a short pole with a small square of the torn sail on it.
- **Done when:** core tests hold the raft's jury rig at level 2.5 (downwind quicker than rowed, no ground made at 60
  degrees off, broken by the usual gusts at level 3), the net test covers a guest stepping it, and two players
  dismasted 3 km off, once downwind of home and once upwind, say whether they thought of it and whether it was worth it.

## Files

`numbers.md` has every table and `ways-*.csv` a row a run (level 3 of `ways-01.csv` is from before the slow hoist;
`ways-01-3.0.csv` replaces it). To run: `dotnet run --project core/Experiments/E1286 -c Release -- ways <folder> <boats>
<winds> <gusts>` (boats 0 the raft, 1 the canoe, 2 the ship), then `home <folder> <the csv files>`. About 45 minutes in
all on 4 cores.
