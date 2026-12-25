# C132: the paper map opened on bone's export

`tools/city/planner.html` opened on `world/cities/bone/plan/` with today's plan as the layout, judged on the ground as
the game lays it today (its streets cut in, their banks, the terraces and the raised shore). Taken headless:
`node tools/city/planner-pictures.mjs docs/design/studies/C132 today` (Playwright's Chromium, the page served from a
local port; the map at twice the scale, the page at once). The counts and every flag: `counts.json`.

- `today.png`: the whole page, the map with its checks, the five and the flags.
- `today-map.png`: the map alone. Red rings are flags; red dashes a stretch that fails; ticks across a street a stair.

## What the checks say of today's plan (Mawas, seed 13)

248 streets in 380 stretches (after thinning their points to 1.5 m), 10 stretches laid as steps today (17 flights).

- **Streets ending at a cliff: 7** (8 ends): Logo Lane, Tonolon Lane (both ends), Hamer Lane, Mos Lane, Nel Lane, Keri
  Lane and Pera Lane each end facing ground steeper than the walkable slope (60%) within 15 m, meeting no street,
  square, gate, landmark or the quay.
- **Streets ending at the sea: 4** (5 ends): Pel Street, Logo Lane, Wodun Lane, Zen Lane (both ends).
- 2 stretches steeper than their kind without steps, 6 cut or raised more than a street is, 1 gate on no main street,
  18 dead ends on open ground (not flagged).
- The five: paths **not whole** (no main street runs from the quay to the great building: the rib hall stands off the
  main roads), edges (the rib wall), districts (6 quarters), nodes (4 squares where three or more arms meet) and
  landmarks (the rib hall and the spine slip) present.

On the island before the city (the ground a new layout is drawn on) the same plan has 3 streets ending at a cliff and 4
at the sea: the cliffs the player meets today are mostly the banks the city cut.
