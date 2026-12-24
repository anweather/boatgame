# What a town needs: the checklist

For any place where people live. Gathered from the user's rulings (`docs/work/RULINGS.md`, 27 November to 5 December 2026), `docs/design/cities/README.md` (C97, C120), the five
ingredients (`docs/design/research_notes/town-design-five-ingredients.md`), `docs/design/studies/city-from-ground/README.md`, and the user's list of 2026-12-22 on the mushroom town: "how
does the road and street planning work ... district planning ... flow, especially markets and squares ... what street lights are, play areas for kids and families, access to
water and industry ... gates, walls, watch towers when they make sense". A line marked (ours) is the curator's number, to be argued with.

## Streets and flow

- **An order one sees at a glance:** the main street widest, paved or edged as no other is, lit; side streets; lanes; the odd narrow way. A city: about 8, 6 and 3 m; a town less.
- **A main street joins two places the town needs joined:** the landing and the market, the market and the great building, a gate and the market, the works and the landing. Never only to the
  nearest road.
- **Main streets meet only at a named place:** the market, a square, a well, a shrine, a gate's yard. No two part at under about 60 degrees.
- **Small ways branch off large ones, and come back:** loops, not dead ends, unless the end is a place worth reaching (a view, a boat, a door).
- **From the landing** a stranger finds the market without asking, and from the market the great building. From most street corners something tall is seen to steer by.
- **No street is washed by the sea,** and none ends at a cliff.

## Quarters

- Three to five, each known without a sign: by house size, how close they stand, the street's shape, colour, sound.
- The well-off apart and quiet; the middle near shops and market; the poor by the works, where they work. The works downwind.
- A line between them that one feels: water, a step, a wall, a shade's edge.

## Markets and squares

- The widest, busiest and best-lit spots, with something to do there and somewhere to sit. Shops or stalls make their edges.
- The inn stands by one, and its evening spills out of doors: benches, a fire or lamp, a few people standing.

## Open ground, children, families

- **Not every plot is built on.** Some stay empty; there are gardens.
- **A children's green in every quarter where people live,** three or four plots large, with simple play things of the town's own stuff (the bone city: a rib swing, vertebra stepping stones).
  Never one large park. Seats for whoever minds them.

## Water

- **Fresh water a short carry from every home** (ours: 100 m): a well, a spring's trough, a conduit, rain jars; a place to wash clothes; a trough where beasts are.
- The well is a meeting place: put it where ways cross.

## Work

- **The big works by the water, downwind,** with larger crews: the slip, the fish landing, what the town trades in. Small workshops in the lanes. Fewer than a third work at home, seen doing it.
- The way of the goods is a real way: from the works to the landing and the market, wide enough for what is carried, not through a family's yard. Those who work at the slips live beside them.
- Its fields, pasture, woods and quarries lie outside, with their paths.

## Light

- **Lamps after dark on the main street, the squares, the landing and the stairs,** close enough that the next one is always seen (ours: 15 m on the main street, 25 m elsewhere); one at
  every crossing. Lanes darker, lit by doors and windows. A lamp by a door that is still open.
- What the lamp is, is the town's own. Seen from the sea at night, the town shows its lamps and windows.

## Its edge

- **Which kinds are walled is ruled:** bone and chalk have a wall; the cone and the caps a row of standing stones; the white grid an outer dike; the cliff city a head dyke; the giant, the
  stilts and the hulks are open; towns have none. A new kind asks the user.
- A wall goes round the land side only, runs down to the water and ends there in a coastal tower. At least one gate on the land side, a yard inside it, a path out of it into the island.
  A watchtower about every 150 m, none within 40 m of a gate or another tower.
- An open town still watches: a lookout over the landing, a beacon, a bell.

## Homes and people

- One or two people a home, up to five in a village's household; many-household houses where ground is short. No great city under about 120 households.
- Every building is entered by a real door; rooms furnished by who lives there, no two alike; the light falls off away from the door.

## The proof, beside the pictures

1. **The key map:** the plan in flat colours: streets in their order, quarters, squares, landmarks, edges, lamps, water, greens, works, gates.
2. **The flow:** where everyone walks at dawn, noon, dusk, the ways drawn as wide as they are used. A main street nobody uses, or a lane everybody does, is a fault of the plan.
3. **A table:** each home's walk to water, the green, the market, its work, the landing: the median and the worst. How much of the main street is lit at night. From how much of
   all the streets a landmark is seen.
4. Pictures at eye height of a green, the well, the main works, the edge or its gate, and the main street at night.
5. **A person walks all of it:** a body 1.62 m tall set down on the first way walks the whole town as drawn, every door open: into every home and up every stair, ladder, ramp and bridge
   (`dotnet run --project core/Islands -c Release -- walked <key> [folder]`, a town in under a minute, a picture a fault). A place is not done until that says 0 wrong and
   `TownsWalkedTests` has a test for it, "a person walks all of it".

