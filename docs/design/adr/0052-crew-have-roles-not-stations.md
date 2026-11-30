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
- **The raft is the one boat a player still rows:** she has no crew (`docs/work/RULINGS.md`, "Small crews": "Canoe yes,
  raft no"), so her rowing place stays a player's; her sail is ordered from her tiller like every other boat's.
- **The other places aboard are roles, one job each:** for now **the navigator's place** on the ship's wheel deck
  (`ShipPlan.Navigator`, beside the chart table, `ShipPlan.ChartTable`): the crew's chart, with the way she is going
  drawn at the end of her track, so a second player there reads where she is and calls the way to the helm. A gunner
  comes with weapons. What each role knows that the helm cannot is tried on paper first (P7, the user's ruling "The
  ship's roles are tried on paper first").
- **Why:** sailing by stations (three halyards, three sheets, the oars, the wheel) asked a player to run between jobs
  before the boat moved, and the wheel's sail orders were not seen (the held mark showed only left and right): the user
  never got her sails up. Now the held mark at a helm that orders sail shows all four arrows.
- **Reopen if:** P7 shows a role with nothing to decide, players miss working a line by hand, or the raft's lone rower
  is found to break the rule that one person never rows a boat that has a crew.
