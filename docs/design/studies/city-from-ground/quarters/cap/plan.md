# The cap landing: the landing quarter of the town in the caps

The quarter a sailor arrives in, made fresh on one hand-shaped ground: the landing on the lilac sand, Stem Street climbing
under the first giant caps to the market, the houses round the stems, the bridges from cap to cap, and the Ring round the
queen cap with her hall in her foot. 43 buildings, 16 stalls, 14 great caps, 10 rope bridges, 39 wild caps in the wood
round it. No seed: every choice is written in `CapLanding.cs` or is a fixed hash of a place.

`plan.png`: the plan from above, 0.25 m a pixel, north up. Cap houses red, root huts grey, the inn yellow, the lantern
works orange, the queen's hall dark red, a white dot at each door; ways pale, the Crawl orange; bridges dark brown; stalls
purple; a red ring for how far each cap reaches; the pool and brook milky.

## The pictures

At a person's eye height, 1600 wide, drawn by the kit bench with no Unity: `from-the-sea`, `landing`, `market`, `crawl`
(the narrowest lane), `family` (where a family lives), `queen-cap` (the first whole sight of it), `from-the-gallery` (the
highest place one can walk to), each `-noon` and `-low`; `-dusk` for the sea, the landing, the market, the Crawl, the
family's yard and the hall's door; and `bridge-low`. **Look first at `landing-low.jpg` and `market-dusk.jpg`.**

## The five

- **Paths, in order.** The quay (5.2 m wide). **Stem Street** (6 m, stones along both edges, the only way edged so), from the
  quay to the market and on to the Ring, 150 m, steepest 1 in 6. **The Ring** (4.6 m) under the queen cap's edge. Lanes of 2.2 to
  3 m to each cap and round each stem. **The Crawl** (1.7 m), the narrow way down through the root huts. Above them all the
  bridges, 10 of them, reached by stairs of shelf fungus round two stems and the queen's own.
- **Edges.** The shore; the milky brook, which parts the Low Roots (the poor, west and downwind) from the rest, crossed by tuff
  arches; the circle of tuff stones outside the Ring; and overhead, the edge of each cap's shade.
- **Districts.** The landing (sand, boats, traps and racks, the inn). The stems' yards (houses facing in on a lane round one
  stem, one great cap over all). The Low Roots (tuff huts, roots arching over, washing across the lane, the milky pool behind).
  The queen's ground (open, ringed with young caps, nothing built but her).
- **Nodes.** The square at the quay's head; the market, where Stem Street meets the lanes of three caps and a bridge passes
  over; the meeting of Stem Street and the Ring before the queen's door.
- **Landmarks.** The queen cap, 56 m to her crown and 74 m across, over every other cap from the sea and from the market
  on; the two gate caps, whose edges almost meet over the street; the great lantern at the quay's head; the lantern works' lit roof.

## Why each way is there

Stem Street joins the quay, the market and the hall. Each cap's lane joins its houses to the street or the Ring. The shore
path takes the poor from the Low Roots to the boats without the market; the root steps take them up to it; the pool path is
for water. The lantern lane carries lantern caps from the works to the street just below the market. The long cap's back lane
joins two yards of families. The hill path goes up to the puffball hills and ends at the picking ground on top. Ground over
about 1 in 5 has steps of tuff laid in the way.

## The ground

`CapLandingGround`: a 600 m square of sea holding one island about 430 m by 420, hand-shaped as the test grounds are: a cove with
deep water at the quay, a wet hollow in the west with a pool draining by a brook, humps climbing to the queen's knoll at about
19 m, puffball hills to 30 m behind, soft tuff cliffs on the east and the west head. Nothing is levelled (the guide): each house
stands on its own tuff footing carried down to the ground, with steps to its door.

## What checks it

`core/Tests.Islandmaker/CapLandingTests.cs`: nothing overlaps or stands in a way or against a stem; every door and way is walked
to from the quay; no way runs into water or off a cliff; bridges clear every cap and roof; nothing is left lying in a way or
doorway; every room is entered by a real door and clear; the same twice; triangles counted.

## Rounds

1. **First sight.** The town read at once, but: caps shone like plastic; colours met in blocky steps; sky showed through where a
   stem met its cap; moss was flat green spikes; the queen hardly stood over the rest from the sea; the Crawl was wide and sunlit.
2. **Shape.** A softer shine; the bands follow the cap's own waves; stems run up into the caps; the queen raised and widened, the
   caps over the street widened until it is dim under them, fewer wild caps in front; the huts drawn close, roots over the Crawl.
3. **Street and yard.** Five more houses along Stem Street; stalls on stacked boulders, not blocks; more and finer gills; moss as
   small cushions; litter browner, more moss. The family's picture had looked into a stem: moved into the yard.
4. **Life and light.** Garlands of lanterns over the landing, the gate, the market and the family's yard; vats, querns, seats and
   lines in the yard. Found: a bridge ran through a market cap (now a test); lanterns burnt out to white at dusk.
5. **Order.** Stones along Stem Street so the main way is plain at a glance; a great lantern at the quay's head; doors that stop
   against the round wall; far moss kept, so the stems glow from the sea. The whole set taken again.

## What is weak

- **It is dearest where it is least seen:** 4.65 million triangles whole, half of it the small caps of the undergrowth (2.29
  million); 0.85 million plain. The bar is 150,000 for a settlement (D53). The undergrowth needs instancing, the houses a middle shape.
- From 300 m out the houses are specks: the caps carry the outline alone. At dusk the glow is weaker over the water than the guide
  promises ("the town shines out over the sea").
- The ground is a stand-in here, one colour a patch; close to, the street and litter are the plainest thing in every picture.
- Rooms have a table, seats and a lamp only; the bench has no figure but a capsule; the upper rooms have no stair inside.
- Under the giant caps at noon the Crawl is dim to the point of drab: the game's own light must judge it.
- The black specks on some caps are old moss seen dark against the sky; they may want to go.
