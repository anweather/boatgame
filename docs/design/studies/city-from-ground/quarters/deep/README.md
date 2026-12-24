# The deep: a quarter on the reef's edge (brief 316)

34 homes and halls and 13 stalls, from the reef's top at 8 m down to a street at 45 m, made by plain sums and seen on a page of its own (branch `pages/deep`). Nothing here is in
the game and nothing was seen in Unity. The guide: `docs/design/cities/deep/`. The five that say what it is, the rounds and what is weak: [plan.md](plan.md); each kind of building and
the counts: [kinds.md](kinds.md).

The second round (brief 329) gave it a way to arrive, a day, children, clearer water and half its cost. The first round beside it: [first-and-second.jpg](first-and-second.jpg).

| | |
|---|---|
| ![](17-going-down.jpg) Let down in the bell: first only blue | ![](16-in-the-bell.jpg) then lamps and roofs, and the rope stops |
| ![](1-sinking.jpg) The first sight | ![](2-over-the-edge.jpg) Over the edge |
| ![](18-the-bell-hangs.jpg) The bell under the ship | ![](30-the-bell-from-outside.jpg) Their own bell of air, from outside |
| ![](19-the-grotto.jpg) The grotto, and the whale's skull | ![](3-the-market.jpg) The market |
| ![](20-the-childrens-green.jpg) Where the children play | ![](28-the-lesson.jpg) A lesson: this is red |
| ![](27-morning-herd.jpg) Morning: the herd is driven out | ![](29-the-quarrel.jpg) The quarrel |
| ![](25-dusk-feeding.jpg) Dusk: somebody feeds the lamps | ![](26-tied-for-the-night.jpg) Night: tied to a kelp |
| ![](9-the-deep-street.jpg) The deep street, inside a whale | ![](15-over-the-edge-at-night.jpg) Over the edge, at night |
| ![](4-a-home-from-its-door.jpg) A home from its door | ![](5-a-home-from-its-bed.jpg) and from its bed |
| ![](6-the-ship.jpg) The upside-down ship | ![](12-inside-the-ship.jpg) and inside her |
| ![](33-awaits.jpg) She has waited on this bench for you | ![](8-the-bell-of-air.jpg) The upper bell of air |

## The user should see first

The way down in the bell, on the page: half a minute on a bench with a round of water at one's feet. Then the grotto with the skull, and dusk in the deep street (the slider at the top turns the hour).

## Where it is

- The place: `unity/Assets/Boat/Scripts/LandPlan/Deep/` (the rock, the currents, the houses, the plan, what grows, who is there, the light; plain C#). `DeepQuarterTests` holds it.
- The page, its pictures and tests: `tools/deep-page/README.md`. The eyes: `views.json`.

## What the user decides

The five open questions of the guide. One of them is the water: it is the game's newest, number for number, but **two and a half times as clear along a look** (`DeepWater.Clearer`, 0.4). After 30 m
the game's leaves a tenth of the green and a quarter of the blue, this one four tenths and six tenths. Straight down it takes exactly what the game's takes.

## What a builder with Unity does next

1. Look at the rock and one house in the game's own look under water; the page's surfaces, shafts and people are the page's own.
2. `DeepRock` uses only + - x / and square roots, so every machine agrees; the plan's places and the houses use sines and must be baked or changed before two players share them.
3. Give the currents to the swimmer (`DeepCurrents.At` is a speed to add) if the user wants that rule.
4. The water's numbers and the sea's face from below are brief 318's, that is the game's (`UnderClear.hlsl`, `UnderSurface.hlsl`), taken into the page from the same made file as the reef's page. The marching
   through caves and lamps is this page's own: the game's sum knows no roof overhead. Brief 317's people live here already, in the page's own light.
5. The diving bell on the page is a picture of brief 319's, without its rules: nobody heaves, no air runs out, and there is no end to one's breath.
