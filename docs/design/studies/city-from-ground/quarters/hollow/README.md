# The city in the hollow (brief 313)

A normal city in a mountain, 154 buildings on seven terraces and hung from the roof, by a black lake, with one hole in the roof. Its guide: [`docs/design/cities/hollow/`](../../../../cities/hollow/README.md). Its page: branch `pages/hollow`, made by [`tools/hollow-page/`](../../../../../../tools/hollow-page/README.md).
Never seen in Unity. The pictures are the page's own, at a person's eyes.

![](1-the-first-sight.jpg)
From the ledge, after five minutes of dark.

| | |
|---|---|
| ![](2-the-first-street.jpg) the first street | ![](6-the-narrowest-lane.jpg) the narrowest lane |
| ![](3-market-before.jpg) the market waits | ![](4-market-in-the-light.jpg) the Light |
| ![](5-market-after.jpg) after it | ![](14-the-light-from-the-ledge.jpg) the Light from the ledge |
| ![](7-a-home-from-its-door.jpg) a home, from its door | ![](8-a-home-from-its-bed.jpg) its roof, from the bed |
| ![](9-a-hung-house.jpg) the hung houses | ![](10-from-a-boat.jpg) from a boat |
| ![](11-the-smithy.jpg) the smithy | ![](16-the-lane-nobody-lights.jpg) the lane nobody lights |
| ![](12-the-water-gate.jpg) the water gate | ![](13-the-green-day.jpg) the green day outside it |
| ![](21-the-lamp-house.jpg) the lamp house | ![](22-the-hung-row.jpg) on the hung row |
| ![](23-the-highest-row.jpg) from the highest row | ![](24-stone-from-near.jpg) the stone from two metres, by a lamp in the hand |
| ![](15-the-school.jpg) the school | ![](17-under-the-hole.jpg) under the hole, looking up |

## What is true and what is a stand-in

- **True sums** (plain C#, `LandPlan/Hollow/`, held by `HollowTests`): the rock, the plan, the sun's path through the hole, forty minutes and no rock in its beam.
- **The light** is laid once into every corner by rays: 910 lamps with their shadows, two bounces, the day from the hole and the gate, and the Light's spot thrown back from five places on its way. The beam itself, its shadows and
  its edge are worked out at every dot.
- **The page's own:** the shaders. They are not the game's, for the game has no indoor dark, no laid light and no beam yet. That is the first thing the game would need.
- **The echo** is the rock's own, by `CaveEcho`: from the ledge the white wall answers after 1.50 s, four times over what is round it. Nobody has listened to the page's sound yet: it was only opened, without an error.
- **The day** takes ten minutes, and the Light has 190 seconds of them, for at true pace it would be over in 17.

## What a builder with Unity does next

1. `HollowSkin` into chunks (the gorge's `GorgeRock` shows how), with its far shapes.
2. The laid light: a colour, a way and five spot values a corner, as `tools/hollow-page/Maker/Bake.cs` writes them.
3. The houses into kit recipes; `House.cs` is written in the same boxes, poles and turned things.
4. The weight. All of it is 3.2 million triangles, but what stands farther off than 44 m is drawn by shapes of its own: from the ledge 0.7 million with the lake's mirror (it was 2.5), in the market 1.6, which is still ten times
   what a city far off may have (D53). **How fast it runs on a real phone or an old computer is not known:** it was only drawn here without a graphics card. The page is under 30 MB, so that it fits in one with the way in; it draws fewer dots when it falls behind.

## What two strangers said of the town, before it was a city

Told nothing, both named it: a town in a cave by a lake; ordinary, friendly fishing people; "it feels safe and homely". One read the crowd as "sun time or a small festival", the other as a lesson or a drill. Both would go down to the lights. What they
found ugly was mended after them (blurred rock from near, a dotted pattern in the haze, bare house sides, paving like tiles, leaves like diamonds). Not mended: people stand stiffly, and the crowd is spaced too evenly.

**What the user decides:** [open-questions.md](../../../../cities/hollow/open-questions.md). [The plan and its rounds](plan.md), [the kinds](kinds.md).
