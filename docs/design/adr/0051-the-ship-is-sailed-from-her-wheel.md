# D51. The ship is sailed from her wheel; her stations are for finer handling (2026-11-30)

**Status:** Accepted (the user, 2026-11-29, playing build -30f: "I just wanna be able to move the damn ship without
having to like run across 1 million different things"; `docs/work/RULINGS.md`, "The ship is sailed from the wheel").
Builds on D7 (two hands, few actions) and D21 (the ship is the boat the game is played from). **Amended by D52**
(2026-11-30): the stations are no longer a player's places; the helm sails every boat.

- **Decision:** one hand on the ship's wheel sails her.
  - **Left and right steer**, as the wheel did (B262: it stays where it is left).
  - **Forward and back give her crew an order:** furled, half sail, full sail. A press steps it once; held, it steps
    again each `WheelOrders.RepeatAfter` (0.8 s). Ordering sail while she lies at her pier casts her painter off.
  - **Her crew carry the order out where it is seen:** each sail hauled up or down at a hand's pace on its halyard
    (`WheelOrders.HaulRate`, about three seconds from furled to full) and its sheet trimmed to the wind (`Sail.BestSheet`,
    as the autopilot peg trims). Nobody is drawn at the lines yet: the sails and yards move by themselves.
  - **Her crew row when the sails cannot drive her:** in a calm (under 1.5 m/s of wind) or a foul wind (within 50 degrees
    of her bow, until she is 60 off again), with any sail ordered, her sails come in and her oars are rowed (half sail
    at half effort, full sail at full), so she makes B354's floor into the wind and tacks through it; furled, nobody
    rows: she stops.
  - **Letting go of the wheel holds her course:** her crew keep the heading she had, as the peg does (B253), and do not
    let go near land (the peg, lashed by hand, still does). Taking the wheel again takes it back.
- **The stations stay, for finer handling, never needed to sail:** a player holding a sheet or a halyard works that
  sail as before, and the crew leave that sail alone while it is held (and a second after, for a guest's trim to
  reach the host). The rowing station still commands every oar (B349). The peg, the anchor, the pumps and the sea anchor
  are as they were.
- **Two players:** the order is the host's, sent to every machine with her sails (`NetBoat`'s `orders`, `rig`); a guest
  at the wheel orders by the same keys, which reach the host as the wheel's steering does.
- **Why:** the user found the ship's realism of stations (three halyards, three sheets, a painter and the wheel) stood
  between him and sailing her. The wheel is the one place a captain stands; the crew's work is shown, not asked of the
  player. It keeps D7: no new button, the hand on the wheel decides what forward and back do.
- **Measured (B359):** from the wheel at full sail in a fresh wind, the core's ship makes 9.39, 9.13 and 7.23 knots
  across, broad and running against the plan's 9.4, 8.8 and 7.6 (`WheelOrdersTests`, `QuickRun.ShipFromTheWheel`); to sail
  out of harbour a player touches one thing (the wheel) where it took eight (the painter, three halyards, three sheets
  and the wheel).
- **Reopen if:** players want the crew seen at the lines (figures, as at her oars' places), more orders (backing the
  sails, reefing by the wind, heaving to), or crew who must be hired before she can be sailed so (D25's hirelings).
