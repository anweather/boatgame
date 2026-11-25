# D34. Where the ship can lie, and how the canoe and the ship are earned (2026-11-23)

**Status:** Accepted by the user, 2026-11-23. The boats are earned as proposed (B266); the ship ordered at the city confirmed by the user, 2026-11-25 (K17, below). First proposed (from the curator session's facts of 2026-11-23: the ship, ADR 0021, is 28 m by 7 m, 143 t,
draws 2.9 m, turns in about 115 m, grounds at the present dock (1.1 to 3.3 m) and can't come onto a shallow beach;
how each boat is earned is open, B266, the user's)

- **Decision, where the ship can lie** (`ShipAccess`):
  - an **anchorage** is water 4.5 m deep (her 2.9 m and 1.6 m under her keel) with that depth all round her for
    58 m, so she can swing on her anchor and turn, reached from the open sea along a landing's bearing with that
    depth all the way; her crew rows the rest (on seed 1 a median row of about 100 m);
  - a **deep landing** is where 4.5 m comes within 40 m of a landing: she can lie close in;
  - a **quay** is a deep landing in a great city's dredged harbour: she lies alongside;
  - every **great city** has a quay: its harbour (5.5 m) is dug off the landing nearest the city, and where a reef
    is in the way a **channel** is dredged out through it (as wide as her turn, 5.5 m deep, beginning 25 m off the
    beach so the beach stays shallow); each landing is tried in turn, nearest first, until the ship can reach the
    quay (`EveryGreatCityHasAQuay`, in today's squares and the seascapes);
  - every island the maker makes has somewhere she can anchor (on seed 1 all 518), so no island is out of her
    reach, but on many the last stretch is a row.
- **Proposal, how the boats are earned** (for the user, B266):
  1. **The raft:** built wrecked (D16), as now.
  2. **The canoe:** the village builds it from the forest island's timber and resin (B153, built), so the first
     voyage out and back earns it.
  3. **The ship:** commissioned at the shipyards of the nearest great city (on the seascapes, the green downs city
     22 km from home): about 6 gold (600 bronze; six to ten paid asks, D25), and from home ten timber, six resin and three
     woven sails, and standing 5 with that city (its asks done). She is launched at the city's quay and sailed home.
     The home dock can't take her: she lies at anchor off the village until the village's own project, a dredged
     quay (D6's village works while you sail), is done.
  4. **The ship's boat:** the canoe rides on her deck and takes the crew ashore wherever she anchors off.
- **Confirmed (2026-11-25, K17): the ship is ordered at the nearest great city's shipyard, not built at home.** The
  loop's prototype tried the ship built by the village's shipwrights (its "tuned" pace); the user kept this decision,
  the city reached along the calm lane from home (D11's home lane). Built as a rule in the goals module: `Shipyard`
  (the city's place, `ShipPrice`: 6 gold, 10 timber, 6 resin, 3 woven sails, standing 5 there, built in 20 minutes of
  play) orders her only at that city, the price taken whole or not at all, and launches her at its quay.
- **Why:** the ship's draft makes most of the world an anchor-and-row world, which is good play (the canoe stays
  useful, landing is a small expedition); the cities become the places the ship belongs, which gives the five great
  cities their job; earning the ship through the city ties the boats to the gameplay loop (D25) instead of to a menu.
- **Reopen if:** the row in is a chore (then more deep landings, or a launch carried aboard); 6 gold is too many or
  too few hours (K09's pacing run will say).
- **Built by:** `Scripts/IslandMaker/ShipAccess.cs`, the channel in `Earthwork.cs`, `IslandMaker.Port`;
  `core/Tests/ShipAccessTests.cs`; the census and the chart show each island's anchorage.
