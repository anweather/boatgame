# C133: a proposed layout for the bone city (Mawas, seed 13)

The proposal is `world/cities/bone/plan/layout.json`, for the user to adjust in the planner
(`tools/city/planner.html`, which opens it by itself from the repository on a local web server, or by Open layout).
It keeps bone's materials and kit (C134 fills its houses by today's rules); only the streets, squares, districts,
edges, landmarks and gates are new. It is drawn on the island before the city (`heights.png`), the ground C134 lays it on.

How it was made: `node docs/design/studies/C133/make-layout.mjs` (it writes the same file again). The squares, landmarks,
districts, edges and gates are placed by hand; each street is routed between them by the cheapest way that keeps its
kind's grade, then thinned to the fewest points whose every stretch passes the planner's own checks.

Pictures, taken headless by `node tools/city/planner-pictures.mjs docs/design/studies/C133 both` (Playwright's Chromium,
the page served from a local port): `side-by-side.png` (today's plan on today's ground beside the proposal),
`layout.png` (the whole page with its checks and the five), `layout-map.png` (the map at twice the scale); today's alone
are in `../C132/`. Counts and flags of both: `counts.json`.

## Today against the proposal

| | Today's plan | The proposal |
|---|---|---|
| streets | 248 | 24 (5 main, 11 street, 8 lane) |
| streets ending at a cliff | **7** on the ground as laid today (3 on the island before the city) | **0** |
| streets ending at the sea | 4 | 0 |
| flags | 22 | 0 |
| stretches laid as stairs | 10 | 1 (Wodun Stair, one flight) |
| the five | paths not whole (no main street from the quay to the rib hall) | all five |

## The five

- **Paths:** Kevak Spine, the main street, runs the west arm's backbone from Samuta Quay up to Virith Well and across the skull to Perith Skull; Samuta Street, Tava Road, Jaw Road and Har Road are the other mains, ribs fall from the spine to the bay and to the tail, lanes join the ribs, one vertebra stair.
- **Edges:** the bay shore; the skull's brow, the plateau's rim above the bay; the rib wall from the west tower across the skull to the bay's east shore, with the Jaw Gate (south) and the Har Gate (east) on main roads.
- **Districts:** Samuta Quay (the harbour), Tava Bay (the market), Pos Ribs (rib houses on the bay flank), Newa Tail (the poor, the west flank, downwind), Salok Try-works (the works, the west shore, downwind), Fane Wrack (kelp racks and the fish landing on the low bay shore), Perith Skull (the high, upwind on the skull).
- **Nodes:** Samuta Quay, Tava Bay's market, Virith Well, Perith Skull, Tanes Gate and Har Shrine, each where three or more arms of street meet; Fane Landing and Salok Yard at the ends of their streets.
- **Landmarks:** the rib hall on the skull's brow above the bay, placed to be seen from the bay, the market and the spine (not yet proved by eye-height stills); the spine slip at the quay; the try-works' chimney to the west; the west tower at the wall's end.

## Questions for the user, with the recommended answers

1. **The spine along the arm's backbone** (the quay to the skull along the ridge) rather than through the market along
   the island's long axis? Recommended: yes; it is the bone guide's spine made literal, and it climbs within a main
   street's 8%.
2. **The rib hall moved** from inland on the skull (at -192, -183, about 85 m back from the brow's edge) to the brow
   above the bay, beside Perith Skull's square? Recommended: yes, so it can be the landmark seen from the bay and the
   market (C134's eye-height stills to prove it).
3. **The works and the poor to the west**, downwind (the wind comes from the east), the high quarter upwind on the
   skull to the east? Recommended: yes, as bone's zoning says.
4. **How dense:** the proposal is 24 streets; C134 lays houses along them by today's rules. Should C134 add back lanes
   and a second row where today's rules need room for the houses, joined to these streets? Recommended: yes, every one
   checked by the same rules (no end at a cliff); the user draws any other street in the planner first.
5. **Banks as cliffs:** the island before the city is gentle (peak 23 m); most of what the player meets as cliffs today
   are the banks today's streets cut (up to 3 m deep, 0.6 to 0.9 steep). Should C134 keep a street's banks no steeper
   than the walkable slope (60%), stepping a deep cut as a terrace with a stair? Recommended: yes.
6. **The wall and gates:** one wall from the west tower across the skull to the bay's east shore, the try-works inside
   its west end, two gates (south and east)? Recommended: yes; drop the east gate if the skull's east is to stay closed.

## Found on the way

- The island's heights hold a sharp star-shaped dip at the bay's head (about 0, 0): cliffs of 50% to over 100% in
  rays round one point, likely a fault in the island maker's bay; the proposal keeps 45 m clear of it.
