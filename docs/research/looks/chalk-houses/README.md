# The chalk city's houses are of flint and straw, and have doors (493, #1785)

**With `-chalk-houses` (still off) the chalk city's walls are knapped flint, its roofs are straw, every door is a door, and steps lead to it where the ground is steep.**
Seen on the test bench only. It compiles as Unity compiles it. **No build has been seen or timed: the frame rate and the wait for the city are for the PC to say.**

Look first at `flint-steep.jpg` and `cottage-market.jpg` (before beside now, noon, evening, night), then `street.jpg`, `doors.jpg`, `from-300-m.jpg`; `every-kind.jpg` has the shops and works.

## Why the surfaces were flat

- **The flint and straw were painted all along, and the city never laid them.** A great city's walls are joined into large shapes that do not say where they lie on a picture, so each is drawn in
  one plain colour (#480 chose that, to save memory). Not the swatch, its strength or its size.
- **The bone city goes the same way:** its courses are real shapes, not a picture.
- The walking page's chalk town shows stones because it goes another way (`TownMade`), which lays the pictures.
- The plain flint is near black, and an even picture keeps that colour, so the wall needed a colour of its own as well: stone and lime together.

## What a stranger sees now

- **Walls:** broken flint in pale lime, three darknesses, chosen by street and moved by one in about a third of the houses. Chalk corners, chimneys and a new band under each gable show their blocks. The foot is boulders.
- **Roofs:** thick straw, honey, brown or grey-brown by the house's age, with a ridge held by crossed spars.
- **No light under the eaves:** the walls now reach the roof. This is in the recipes, so the inn, the wool hall and the fishmonger, drawn today, get it **without the switch** too.
- **Doors and windows:** boarded doors in a frame, with straps, a ring and a stone sill; small panes behind a cross of oak, often with shutters, a few shut. The game's own lit windows shine through them at night.
  All doors are shut, and none leads to a room. Wide shop fronts, the tar shed and gates are boarded shut as well.
- **The way to a door:** a slope while a path can be one, else steps, never higher than 24 cm each. A floor is raised where the street would lie over its sill.
- **The walls that hold up the raised streets** were flat too, and are flint now.

## Weight

Seed 6's Tonos, all 306 things laid, worked out by the plain code:

| | before | now |
|---|---|---|
| a flint house near: corners, materials | 1,888, 5.8 | 2,815, 8.5 |
| a cottage near | 1,530, 6.4 | 2,334, 9.5 |
| a flint house past 150 m, past 600 m (corners) | 1,871, 116 | 2,296, 118 |
| the whole city near: corners, draws | 548,000, 494 | 814,000, 773 |
| pictures of far houses to paint the first time | 143 | 218 |

No new shader and no new form of one. Six new pictures, painted by code. Making the city took about 0.6 s more here, and painting its far houses about 1 s more the first time. Off, none of it is made.

## What the bench does and does not show

- `BENCH_SWITCHES=-chalk-houses node tools/kit-bench/scenes.mjs docs/research/looks/chalk-houses/views.json <folder>` takes them again.
- **There is no picture beside the PC's:** none was in the repository. What stands for it: with the switch and the old code the bench shows each fault the brief lists, near-black walls, yellow roofs, black
  holes and the slits under the eaves.
- The ground, streets and steps are plain colours here; in the game they have their stone. The lit windows are a stand-in for the game's, and were set brighter for "now" than for "before": do not compare the two.
- The bench no longer ran on this branch (a few shader and code names had moved on). It is mended.

## For whoever looks on the PC

Feet on the steps; the lit windows through the panes; whether the flint shimmers from 30 to 60 m as one walks; frames in the main street (more draws); the seconds until the city stands.
Tried and left: the houses' far pictures were not compared by number with the near ones.

## What was proved

`ChalkHousesTests`: no plain block is left in Tonos, every opening is closed, each home has its door leaf clear of its corner stones, and none of its 290 ways lies over a sill. **That file was on no list, so it had never run; it does now.**
All of `Tests.Kit` (213) and `Tests.Materials`; the kit, settlement, far-house and city classes of `Tests.Islandmaker` that read what was touched; the lint; Unity's compilers.
One test fails, as on the branch this was cut from: `CityColoursTests.NoCityOnAnyGroundItCanBeLaidOnFallsToTheStandIn`. The long city plan tests and the rest of the core set were not run.
