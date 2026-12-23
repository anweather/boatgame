# The giant landing held to what a town needs

The checklist is `.claude/skills/make-a-place/town.md` (on `chore/T162-video-research`). The maps are drawn from the plan, not by hand:
`dotnet run --project core/Islands -c Release -- giant-town <facts>`, then
`node tools/kit-bench/giant-maps.mjs <facts> <out> "<title>" [--before <facts>]`. The town as it was: `before/`.

![now](key-map.jpg)
![before](before/key-map.jpg)

**Where everyone walks**, before, then now:

![before](before/flow.jpg)
![now](flow.jpg)

## What was missing

- **Water.** One well, at the blowhole. The middle home walked 108 m to it and the inn 191; 19 of 36 homes walked over 100 m.
- **The Fold carried the quay's goods.** It is the poorest lane and the narrowest (1.6 m), and it is 12 m shorter than the Arm and Nape Way. No picture showed
  this; the flow map did.
- **No works.** Racks and lines stood about, but nobody had a place to go to work.
- **One children's green**, the Lap, for five quarters; 137 m from the inn.
- **No edge.** The Spine Walk stopped in the grass. No washing place, no garden, no watch over the back.
- **The main street's lamps were the lanes' lamps,** so at dusk it did not show.

## What was done

| | Before | Now |
|---|---|---|
| To fresh water: the middle home, the farthest | 108 m, 191 m | 22 m, 57 m |
| Homes over 100 m from water | 19 | 0 |
| To a children's green | 59 m, 137 m | 42 m, 83 m |
| To work | 132 m, 266 m | 97 m, 188 m |
| To the market | 108 m, 191 m | the same |
| Places of water, washing places | 1, 0 | 10, 2 |
| Children's greens | 1 | 4, one in each quarter where people live |
| Works | 0 | 4 |
| Grown people who work at home | 19 of 66 | 9 of 66 |
| Walks through the Fold at noon | 45 | 19, and no goods |
| Walks along Nape Way, the main street, at noon | under 39 | 63 |
| Main street lit at night (see "how it is counted") | 98% | 100% |
| Ways that lie on a loop | 76% | 74% |

- **The skin line.** The well stands lower than the back but higher than the arm. So an endless rope runs on tall poles from the blowhole down to the hand; full skins
  slide down it, the empty ones are pulled back up. It stops at the Fold, at the Arm and at the Palm, each a frame of hung skins over a trough. One sees it from the quay.
- **Rain scales** on the back, where no water runs: great old scales hung hollow side up, a pole to pour by. Two low ones are for washing.
- **The Fold has a stile at each end:** two posts a body's width apart. A person passes; a load carried by two and a goat do not. The goods take the main street.
- **Four greens** with play things of the town's own stuff: a scale to slide down (the Slide lies on a slope for it), a great knot to climb, a rope ladder slung to
  walk along, swings, the bouncing net. Two seats at each for whoever minds them, and a rope round it.
- **Works, downwind** (the wind comes over the head, from the west): the fish landing and the boat yard at the hand, the scale yard on the far flank, and on the back
  the **rope walk**, 43 m long, where the city's great ropes are laid. Its workers have a path of their own.
- **Squares.** Three streets arrive at the Shoulder, between the great knots; the Spine Walk and a girth at the Drum. Each has seats and its drum.
- **The edge.** The city is open (the ruling: no wall). It ends at the **Last Knot**, two posts and a beam with red cords, where the Spine Walk becomes the goat path over the
  bare back. **The back's watch**, a basket on three poles 4 m up, sees who comes that way; the Watch on the brow sees the sea.
- **The main street has its own lamp:** taller, two pearls, bound in red. Lanes have one pearl on a crook.
- **The inn spills out of doors:** three hung tables under lamps.

## The checklist, line by line

| Line | |
|---|---|
| an order one sees at a glance | yes: the Arm 4.6 m between ropes, the Spine Walk 4.4, girths 3.8, ledges 2 to 2.5, the Fold 1.6 |
| a main street joins two places the town needs joined | yes: the landing, the market, the hall |
| main streets meet only at a named place | yes: the market, the Shoulder |
| small ways branch off and come back | mostly: 74% on a loop. The dead ends are the Watch, the Finger Path, the goat path and short steps to water, a green, a work |
| from the landing a stranger finds the market; something tall is seen | yes: the hall on the brow is seen from 85% of the ways |
| no street washed by the sea or ending at a cliff | yes |
| three to five quarters, the poor by the works, the works downwind | yes, but for the Fold: its people walk to work |
| markets and squares the busiest and best lit | yes |
| not every plot built on; gardens | yes: four beds of sea-weed greens |
| a green in every quarter | yes |
| fresh water within 100 m, a washing place, a meeting place | yes; each stand of the skin line has a trough |
| the big works by the water, the goods' way a real way | yes, but the rope walk is on the back, where there is room for 43 m |
| fields and pasture outside with their paths | the goat path only |
| lamps close enough on the main street, one at every crossing | yes: never more than 10 m apart |
| its edge as ruled, a lookout, a beacon, a bell | open; two watches, drums; the beacon is the watch's lamp |
| one or two people a home, up to five | the big family is six |
| every building entered by a real door, no two rooms alike | yes (`../inside.md`) |

## How it is counted

People and their work are written by hand (`GiantHousehold.cs`), not taken from the game's people. "Main street" is now the Arm, Nape Way, the Brow Climb and the Spine Walk; the
98% before was counted without the Spine Walk. Goods may use any way but a stiled one.

## Weak

- At dusk the Fold still carries 58 walks, Nape Way 55: the hand's people go home the short way. The Spine Walk carries most, 89.
- The middle home is still 108 m from the market. A second small market at the Drum would halve that; it is for the user to decide.
