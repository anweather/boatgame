# The deep: a quarter on the reef's edge (brief 316)

34 homes and halls and 13 stalls, from the reef's top at 8 m down to a street at 45 m, made by plain sums and seen on a page of its own (branch `pages/deep`). Nothing here is in
the game and nothing was seen in Unity. The guide: `docs/design/cities/deep/`. The five that say what it is, the rounds and what is weak: [plan.md](plan.md); each kind of building and
the counts: [kinds.md](kinds.md).

| | |
|---|---|
| ![](1-sinking.jpg) Sinking toward the top, the town below | ![](2-over-the-edge.jpg) Over the edge |
| ![](3-the-market.jpg) The market under the grotto's two holes | ![](9-the-deep-street.jpg) The deep street, inside a whale |
| ![](4-a-home-from-its-door.jpg) A home from its door | ![](5-a-home-from-its-bed.jpg) and from its bed |
| ![](6-the-ship.jpg) The upside-down ship | ![](12-inside-the-ship.jpg) and inside her |
| ![](7-the-pens.jpg) The pens | ![](8-the-bell-of-air.jpg) The upper bell of air |
| ![](14-carried.jpg) Carried down the Fall | ![](10-looking-up.jpg) Looking up from 43 m |
| ![](21-hangs.jpg) By an ember lamp | ![](23-sits.jpg) Two on the bench of the deep street |
| ![](11-the-arch.jpg) The great arch | ![](15-over-the-edge-at-night.jpg) Over the edge, at night |

## The user should see first

The deep street, and a home from its door. Then the page: one leans into the kelp that leans and is carried round the whole town in three and a half minutes.

## Where it is

- The place: `unity/Assets/Boat/Scripts/LandPlan/Deep/` (the rock, the currents, the houses, the plan, what grows, who is there, the light; plain C#). `DeepQuarterTests` holds it.
- The page, its pictures and tests: `tools/deep-page/README.md`. The eyes: `views.json`.

## What the user decides

The open questions of the guide, and one more: the water here is **clearer than the game's along a look** (it takes half as much; `DeepWater.Clearer`). By the game's own number one sees some 22 m
and never the town as a whole. What is left with depth is the game's own to the number.

## What a builder with Unity does next

1. Look at the rock and one house in the game's own look under water; the page's surfaces, shafts and people are the page's own.
2. `DeepRock` uses only + - x / and square roots, so every machine agrees; the plan's places and the houses use sines and must be baked or changed before two players share them.
3. Give the currents to the swimmer (`DeepCurrents.At` is a speed to add) if the user wants that rule.
4. Join brief 318's water when it is ready (its branch was not there when this was finished). Brief 317's people live here already, in the page's own light.
