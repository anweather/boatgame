# Beyond Wave Function Collapse: Procedural Modeling without Tiles

- **Link:** https://youtu.be/1tgMl92DAqk
- **Channel:** BUas Games (3.7k followers), Breda University's upload of its Everything Procedural 2024 conference;
  the speaker is Paul Merrell, the academic whose model synthesis (2007) wave function collapse was built on.
- **Numbers:** 28,600 views, 1,435 likes (5.0% of views, very high for a conference talk), 26 comments, 39 min,
  2024-07-10.
- **Why picked:** the fifth `building` note, the theme tied lowest and first in the table. The first note
  (Townscaper) set this talk aside for a later run. Searches on Tiny Glade's building, procedural villages on terrain
  and Merrell's talk turned up Tiny Glade's rendering talk (113k, a `light` question more than a building one),
  Lucid Games' procedural cities in Unreal (41k, 1.3% likes, tool plumbing), Stålberg's Bad North and IndieCade talks
  (the same maker as the first note) and this. A channel and a speaker no note has read, and the one question no
  building note has asked: how to make new plans that look like a hand-made one without writing the rules.
- **Tags:** village-layout, village-variety, ground-works, houses

## What it teaches

- **Tiles are the limit** (5:16 to 7:10). Model synthesis and wave function collapse build only what fits a grid;
  Townscaper's irregular grid helps but is still a grid. Merrell spent years on how to make "more like this example"
  without one.
- **Local similarity** (8:50 to 9:30). A new shape is like the example if every small part of it (each corner with
  its edges, their angles and what lies on each side) matches a part of the example, while the whole can be quite
  different. Sliding an edge along its own line (a *parallel morph*) keeps every corner the same and changes the
  proportions: the cheapest variation there is.
- **Rules made from the example, not written** (10:55 to 11:50, 17:14 to 19:00). Cut the example into its smallest
  pieces, list every way they glue, and keep as a rule any pair of pieces with the same boundary, so one can be
  swapped for the other without breaking what is around it. He argues hand-written shape grammars look like
  programming, not design (9:50 to 10:50); here an artist gives only the example.
- **Always complete** (25:54 to 26:54). Trees are easy to grow (end any branch with a dead end); shapes of closed
  loops are hard, because a loop grown outward may never close. Each step of his grammar leaves a complete shape, so
  closed blocks stay closed. A village's lanes round its blocks are that hard case.
- **Laying the lengths** (20:55 to 21:37). Each edge's direction and length go into one linear system; samples from
  its solutions are drawn and any whose edges cross is thrown away. Edges may then be bent for organic shapes, and
  decorated (an edge becomes a wall with towers, 11:45).
- **Its limits** (27:45 to 28:40, 36:34 to 37:20). Little control: rules are applied at random. Steer it by a cost
  (a mask of where buildings go, or a Metropolis search) at the price of many iterations. Clean polygonal input only.
- Earlier work (3:50 to 5:10): houses designed from a brief (rooms chosen, then a plan, then a model), and furniture
  laid by interior-design rules.

## Against ours

- **Behind (village-layout):** our villages are one hand-placed plan each (`CoastalVillageData`, `FjordVillage` and
  the rest); #1120 proposes hand-written local rules. Merrell's way would take each biome's hand-made village as the
  example and grow new plans from its own pieces, keeping its people's habits (how a house fronts its lane, where
  yards sit) without writing them down. Experiment #1495.
- **Behind (village-variety):** one village laid again, re-dressed by the seed (#1154), keeps every shape of the
  plan. A parallel morph (slide its lanes and rows) would change the shape and keep every corner, a cheaper step up
  than a new plan: added as a comment on #1154.
- **Ahead (ground-works):** his shapes know nothing of the ground; he names a cost as the way to steer them. Ours cut
  pads and walls into real ground, and the ground decides where things go. A grown plan would need our ground works
  as its cost.
- **Level (houses):** his Stanford houses go brief, rooms, plan, model; our `KitRecipe` rooms and `KitRoomPlan.Furnish`
  go the same way, by recipe rather than learnt.
- **Level (no chance, D2):** his rules are applied at random; fixed by the island's seed, that is what our makers do.
- **Not for us:** wave function collapse and tile solvers in general: our houses are whole recipes on a free plan,
  not tiles, and the talk is itself the case against tiles.

## Experiments

- #1495: villages grown from a hand-made one's own pieces, fitted to the ground by a cost: the same people's village,
  but a different one?
- A comment on #1154 (re-dressing a re-laid village): a parallel morph as the next cheapest shape change.
