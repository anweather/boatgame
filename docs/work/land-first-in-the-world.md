# Cities made land first in the game's world (#1794, brief 507, part B)

Branch `feature/land-first-in-the-world`, on `batch/cities-joined`. All of it is behind one switch, `-land-first`, off.
**No Unity was here: the pictures are the bench's, nothing below was built, walked or timed in the game.**

![the chalk city of world 1 from a boat](../research/looks/land-first/chalk-from-the-sea.jpg)
![its slip](../research/looks/land-first/chalk-the-slip.jpg)
![its landing, from the pier](../research/looks/land-first/chalk-the-landing.jpg)

## What the switch does

- **The nearest city to home in world 1 is the chalk city** (22 km out), on an island made for it. Without the switch it is the bone city. The cone city is made land first too; the giant's, the hulks' and the cliff city keep today's planner beside them.
- **World 1 has no stilt city.** World 26 has one.
- The island is made, worn by water and read; the city is planned on it; then come paths, sites, farms, villages and field walls, round it and never through it.
- If an island takes no city, the next of a fixed list is tried, in the same order for everybody. The choices for world 1 are handed out with the game (`Resources/CityRecipes/chosen.txt`), so its world takes no longer to lay; in another world the first start finds them (about 5 s here) and keeps them.
- Everybody in one game needs the same: the switch is on the list that is compared when friends join.

## What was missing and is there now

| | |
|---|---|
| the slip and the yard | on the nearest stretch of shore that takes one, with a lane to it and water deep enough all the way out: 92 m from the chalk city's landing, 34 m from the cone city's |
| the quay's wall | on both sides of the chalk city's pier. The cone city's shore by the pier is too narrow for one |
| signs, yards, gardens | names on streets, shops and the quay; kitchen gardens, apple garths, drying greens in the gaps between houses |
| the shore's line, the count of places | said as today's planner says them |
| **the city's wall** | the chalk city's is planned as a bank and ditch, and the game has pieces for the bone city's wall only, so nobody ever saw it, today's chalk city included. On land made first it is raised in the ground itself: turf, 2.4 m high, with its ditch outside |

## Measured (this machine, no Unity)

| | without | with |
|---|---|---|
| world 1 laid, first time | 1.6 s | 1.2 s |
| the island of the city nearest home, first time | 7.7 s (bone) | 5.1 s (chalk) |
| the cone city's island, first time | 3.4 s | 5.8 s |
| a kept island on the disk | 3.0 to 3.4 MB | 6.8 to 7.3 MB |
| a kept island read | 0.11 to 0.16 s | 0.13 to 0.15 s |

## Checked

- Without the switch nothing moves: the islands of seeds 1 to 20 have the same prints as on `batch/cities-joined`.
- `core/Tests.Freshcity/LandFirstTests.cs`: the ground kept is the planner's own to the bit; each recipe laid twice on two threads gives the same city; an island is written and read back to the bit; a ship gets out from the slip; the choices handed out are those the sums find; a changed recipe is another kept island.
- **Two prints were red in part A and not named there:** seeds 4 and 9. They alone have a great city within 8 km of home, and briefs 495, 502 and 503 changed how today's planner lays one. Taken again.

## For the curator

- The island maker has one changing static more (57 → 58, `inside-known.txt`): who makes cities land first, handed in from above.
- The switch owes a tidy-up like every prototype; it stands in `prototypes.txt` under #1550.
