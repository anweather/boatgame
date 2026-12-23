# The villages full of the new people (#149)

The forty people put to live in the home village by the clock, and made ready for the town in the caps. Everything is worked out from the seed
and the hour; nothing is sent. **None of it has been compiled or run by Unity.** The pictures are the kit bench's, drawn from the same C# and the same small
files the game would use.

## See first

| | |
|---|---|
| [fire-dusk.mp4](fire-dusk.mp4) ([fire-dusk.gif](fire-dusk.gif), smaller) | Fifteen seconds at the fire, 18:37: the telling, the basket, the tag |
| [fire-dusk.jpg](fire-dusk.jpg), [fire-night.jpg](fire-night.jpg), [fire-noon.jpg](fire-noon.jpg) | The village's own people at their fire: nearly all 24 of an evening, at noon only those who eat there |
| [net-lane.jpg](net-lane.jpg), [sail-house.jpg](sail-house.jpg) | The net lane and the loom at work |
| [caps-market-dusk.jpg](caps-market-dusk.jpg), [caps-inn-dusk.jpg](caps-inn-dusk.jpg) | The town in the caps, its market and its inn |
| [clothes.jpg](clothes.jpg) | Nine people sitting: a wrap whole over the knee, shorts, and what the hands hold |

## Where it is

| What | Where |
|---|---|
| who is who | `City/Game/HomeCast.cs` (the 24), `City/Game/CapCast.cs` (52 households, 139 people); `People/PersonKin.cs` makes a child from both parents |
| where each is by the hour, and what they may do there | `City/Game/HomePosts.cs`, a row a place |
| the day joined to it: hours and reasons from the talk's own days, the ways walked, rain and storm | `City/Game/HomeVillageAlive.cs` |
| what everybody does at any second | `People/VillageLife.cs`; for any other town `People/TownAlive.cs` |
| the acts themselves, and laying one on a body | `People/PersonActs.cs`, `PersonActing.cs`, `PersonHands.cs`, `PersonThings.cs` |
| one whole living body: eyes, lids, mouth, greeting a player | `People/LiveBody.cs` |
| the cheap crowd | `People/CrowdMesh.cs`, `CrowdBake.cs`, `CrowdDrawn.cs`, `CrowdCost.cs`; the near body in two pieces and a hat, `PersonWhole.cs` |
| the Unity half, never compiled | `City/Game/VillagePeople.cs`, `VillagerShown.cs`, `VillageCrowd.cs`, `Shaders/CrowdPerson.shader`, `City/Editor/VillagePeoplePart.cs` |
| the bodies as small files | `Assets/Boat/People/Crowd` (16 far, 0.6 MB), `Whole` (16 near, 4.7 MB) |

## How a place lives

Time goes in **beats** of six seconds, shared by a place. In each beat everybody there is given an **act** by a matching, so that no two do the same thing at
once; their own few acts come first, and somebody at work keeps at it for most beats. In each **circle** one speaks and the others look to them; the old net-mender speaks
most. People walk in by the ways, turn, sit down keeping their feet on the ground, and get up again. Children play tag round the fire on a ring clear of the logs.

A game hour is 50 seconds, so the evening at the fire is two minutes of play.

## What the crowd costs, counted

By `CrowdCost` and its tests. No frame rate was measured: there is no graphics card here.

| | The fire, 24 people | A town of 150 |
|---|---:|---:|
| whole bodies (to 11 m, ten at most) | 10 | 3 |
| baked (to 45 m) | 13 | 78 |
| plain shapes (to 150 m) | 0 | 69 |
| draws, at most | 52 | 61 |
| draws for shadows, for each shadow drawn | 17 | 19 |
| points | 172,601 | 368,834 |
| triangles | 89,670 | 156,404 |
| bones moved | 530 | 159 |
| graphics memory for the acts | 18.8 MB (13 builds) | 23 MB (16 builds) |

- **Bones, not points, are baked.** A build's 105 acts are 4,114 frames: 1.4 MB as bones, 149 MB as points. Either way a drawn point reads a few small squares.
- **A near person was seven pieces, each drawn again for every shadow** (the Mac's measurement). Now two and a hat, and the crowd's figure casts the shadow, so 24 people
  near cost no more shadow draws than they have builds.
- **On the processor**, here, once: what all 24 do, under 0.1 ms a frame; ten whole bodies laid, 1.2 ms. Unity's own work for ten bodies (530 bones, the face's shapes) is on top and not known.

## What a builder with Unity does next

1. **Import and compile.** `node tools/make/compile.mjs build`. The scene should hold an object `Village people` with 68 moves, 16 far and 16 near bodies. New files' `.meta` were written by hand.
2. **Play without `-people`:** nothing may differ. `VillagePeople` turns itself off.
3. **Play with `-people`, at the fire, 18:30.** The 24, sitting on the logs. *Limbs flung out:* the near body's bones are laid flat under one object from the arms-out stance
   (`VillagerShown.Step`). *Everybody in one heap or black:* the crowd's rows are not reaching the shader (`_CrowdNow`, `_CrowdBones`; the texture must be linear, half floats, unfiltered).
4. **Walk away to 11 m and 45 m** and watch one person change. There is no fade yet; `SmallStandIns` has one.
5. **Shadows:** a near body receives the shadow of its own crowd figure. If its skin is blotched, raise the 0.015 in the shader's shadow pass, or let near bodies receive none.
6. **Measure** the fire with and without the switch, on the small machine. Too dear: `CrowdCost.MostWhole` from ten to six first, then `Near`.
7. **The weather:** `VillagePeople.Weather` gives a day's sky by the hour. Nothing fills it in the game yet, so every day is fair until somebody does.
8. **The village drawn is still the old one** (`home-village-made`, step 2). The posts stand in the new one's places: until it is drawn, some people sit where no log is.
9. **The caps:** when `feature/cap-town-walk` is merged, hand its folk to `TownAlive.Of` (a `TownFigure` each: where, which way, a word for what they do, the way walked from `CapStroll`), with the rows of `CapCast`.

## What is weak

- **The town in the caps lives at three hours only** (dawn, noon, dusk), because that is what its plan knows. Its cast is made, but a face is handed out by place, not by household: who stands at a stall
  at noon is not told to walk home at dusk.
- **Sixteen builds** for everybody. Faces, skin and cloth differ; haircuts repeat. In a town no two of a build stand side by side while others are left.
- **Hands on the baked crowd are open** and do not close on things. It is seen past 11 m only.
- **A wrap** on somebody sitting cross-legged is still crumpled at the hem, and a speck of knee can show.
- **Nothing gets out of anybody's way** without `-people-make-way`: see [149-make-way](../149-make-way/README.md).
- **The child on the swing does not swing.** The stall, the board and the dock have people, but they do no trade yet.

## Making it again

```
cd docs/design/studies/149-figures/people/making
python3 ../../second/making/fetch.py
python3 crowd_shapes.py                       # the far bodies
python3 crowd_shapes.py near ../../../../../../unity/Assets/Boat/People/Whole
python3 acts_shown.py ../../../../../../unity/Assets/Boat/People/Whole acts.jpg "drinking, on a seat:woman:2.2:0.42"
cd ../../../../../..
export BENCH_PEOPLE=$PWD/unity/Assets/Boat/People/Whole
node tools/kit-bench/scenes.mjs docs/design/studies/149-villages-alive/views.json <folder> [--only fire-dusk]
node docs/design/studies/149-villages-alive/film.mjs fire-dusk 15 12 <folder> 4
```

The two caps pictures were drawn from a throwaway merge with `feature/cap-town-walk`, not kept: its bench and this one's differ.
