# D52. A boat's crew have roles, not stations: the helm sails her alone (2026-11-30)

**Status:** Accepted (the user, 2026-11-30, after playing: "I could never get the sails up ... I just wanna be able to
move the damn ship"; "instead of each crewmember manning a position, there's a super position that is the wheel where
you are steering the boat and controlling all of the control services ... one person who's in charge of steering and
driving and piloting ... and one person in charge of cannon as an example or navigation"; `docs/work/RULINGS.md`, "Crew
have roles, not stations"). Amends D51; builds on D7 (two hands, few actions).

- **Decision:** one place sails each boat, **the helm**: the ship's wheel, the canoe's and the raft's tiller. A hand on
  it steers (left and right) and orders the sail (forward and back: furled, half sail, full sail), and her trim follows
  the wind by itself. Where she has a crew to row (the ship, the canoe: `BoatDesign.crewedOars`), they row in a calm or a
  foul wind with sail ordered, as D51 had for the ship. Letting go of the helm holds her course. A single player sails
  any boat alone from it (`WheelOrders`, `WheelOrders.SailsFrom`).
- **The stations go as player places:** the sheets and halyards of every boat with a sail, and the oars, paddles and
  rowing place of a boat with a rowing crew, are not taken by a player's hand (`WheelOrders.PlayersTake`; the look skips
  them, so no aim ring shows on them). The crew still do that work where it is seen (the ship's hands at her lines,
  B363; her rowers, B349). The anchor, the painter, the bucket, the pumps, the peg, the spar and the horn are as they
  were.
- **The raft is the one boat a player still rows:** (B371 keeps it, and adds an oar place to every boat, above) she has no crew (`docs/work/RULINGS.md`, "Small crews": "Canoe yes,
  raft no"), so her rowing place stays a player's; her sail is ordered from her tiller like every other boat's.
- **The other places aboard are roles, one job each:** for now **the navigator's place** on the ship's wheel deck
  (`ShipPlan.Navigator`, beside the chart table, `ShipPlan.ChartTable`): the crew's chart, with the way she is going
  drawn at the end of her track, so a second player there reads where she is and calls the way to the helm. A gunner
  comes with weapons. What each role knows that the helm cannot is tried on paper first (P7, the user's ruling "The
  ship's roles are tried on paper first").
- **Why:** sailing by stations (three halyards, three sheets, the oars, the wheel) asked a player to run between jobs
  before the boat moved, and the wheel's sail orders were not seen (the held mark showed only left and right): the user
  never got her sails up. Now the held mark at a helm that orders sail shows all four arrows.
- **Amended (B371, the user, 2026-11-30, `docs/work/RULINGS.md`, "Two places drive every boat: the sail and the oars"):**
  a raft built from the wreck has no crew, so the helm no longer orders the oars. Every boat is driven from **two
  places**, the stick the same at both: left and right steer, forward and back set the power. At the **sail place** (the
  helm above) forward and back set how much sail, analog from furled (all the way back) to full (all the way forward),
  held where it is let go, and trimmed by itself (`WheelOrders.Wanted`, `SetRate`). At the **oar place** (her rowing
  place: the raft's oars, the canoe's paddles, the ship's stroke on her lower deck) they set the stroke, from backing
  water to a hard stroke, and left and right pull one side harder. Alone a player rows the raft at hers; where she has a
  crew (the ship, the canoe) they row while the player there sets the stroke and steers by it (`BoatStep.CrewStroke`).
  A second player can hold one place while the first holds the other. No mode button: the player walks to the other
  place (D7). At the sail place the oars are not used: head to wind with nobody at her oar place the ship lies in irons,
  her sails aback, drifting astern, until she falls off or someone sets a stroke; B354's floor holds only for a stroke
  set at the oar place. Not in this: hiring a rowing crew for the raft.
  The user's answers (2026-12-01): the sail stays the helm's job, nothing furls it when the oar place is taken (its hint
  says the sail is still set); and the raft rowed alone into a fresh wind stays hard (about 1.3 knots), so she comes
  home under sail or with the wind across her way, not rowed straight into it.
- **Amended (#1711, the curator's brief of 2026-12-24; not yet played by the user):** the helm of a boat with a rowing crew (the ship, the
  canoe) has the two oar orders that stop and turn her. With her sail all in, the hand held on back backs her oars for as long as it is held, and
  left or right with it pulls one side against the other; let go, they rest. Rowing ahead stays at her oar place, a hand rowing there goes before
  the helm, and the raft, with no crew, has neither. No new button. Why: with a friend aloft calling a reef, the one at the wheel cannot leave it to
  run below, and by the rudder alone the ship needs 75 m where she sees 60.
- **Reopen if:** P7 shows a role with nothing to decide, players miss working a line by hand, or the raft's lone rower
  is found to break the rule that one person never rows a boat that has a crew.
