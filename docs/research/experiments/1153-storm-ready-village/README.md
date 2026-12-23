# 1153: a village readying for a storm

Issue #1153, from the note on "Procedurally Crafting Manhattan for Marvel's Spider-Man" (GDC, David Santiago).

## The question

If a village readied for a storm before it came, would a crew on the water know a storm was coming, and from how far off?
The boats are hauled up and turned over, the washing and the nets are in, the doors are shut, and every chimney smokes.

## What was built

`core/Experiments/E1153/`, a console program on the core. It changes no game type.

- **Everyday** is the coastal test ground's village as the game lays it: its settlement plan, its worked ground and its
  yards (`YardPlan`). The doors that stand open are the game's own (19 of 52: the kit already draws the rest shut).
- **Storm ready** is laid over the same plan:
  - `StormReady.cs` takes each of the four boats on the shingle to the nearest free ground over the storm's reach round
    the capstan, 6 to 17 m from where it lay, and turns it keel up. All four find room;
  - the 12 washing lines are bare;
  - every net, float, pot, basket, oar and rope coil is gone, 175 pieces in all;
  - every door is shut;
  - all 31 chimneys smoke, where by day about a third are taken to (6 come out). The game draws no village smoke today,
    so this one is counted apart.
- **`VillageDrawn.cs`** draws it through #1247's eye at the game's own pixel scale. Both states are drawn from the same
  place in the same light and set against each other pixel by pixel. A pixel counts as changed when a colour moves by 6%
  or more. The eye comes in from 200 degrees, the bearing that shows most of the village at all three distances.

Run it with `dotnet run --project core/Experiments/E1153 -c Release -- <folder>` (about 20 s, the same every time).

## What it shows

In each picture, from the top: everyday; storm ready but for the smoke; storm ready with every chimney smoking.

From a raft 100 m off the shore:

![100 m](from-100m.png)

250 m off:

![250 m](from-250m.png)

500 m off:

![500 m](from-500m.png)

Pixels changed on a 1080 line screen from the raft, and the biggest single patch. The village's buildings are 12,553, 4,525
and 1,539 pixels at the three distances.

| the change | 100 m | 250 m | 500 m |
|---|---|---|---|
| boats hauled and turned | 339 (26 by 10) | 59 (9 by 5) | 23 (3 by 3) |
| washing in, lines bare | 0 | 0 | 0 |
| nets, floats, pots in | 69 (14 by 3) | 11 (3 by 1) | 12 (3 by 2) |
| doors shut | 20 (4 by 5) | 10 (3 by 4) | 2 |
| those four together | 404 | 82 | 37 |
| smoke from every chimney | 5,492 | 1,623 | 561 |

- **The four changes hardly show.** Together they alter about 3% as many pixels as the buildings fill, and that is with the two
  pictures laid over each other. A crew sees one village, once, with nothing to set it beside.
- **The boats read furthest of the four,** as a dark patch 26 by 10 pixels at 100 m. At 250 m it is 9 by 5: something is
  there, not which way up it lies. Two old boats lie keel up in the village every day, so a turned boat is no sign alone.
- **The bare lines never show from the raft on this line in.** The yards lie behind the cottages and their hedge banks. On any bearing the
  raft sees at most 2 of the 12 lines at 100 m (20 pixels), and the ship 3 (49 pixels).
- **The ship's higher deck helps little:** 589, 112 and 38 pixels for the four together.
- **Smoke is the one that carries,** still 13 patches at 500 m. It is drawn solid here, so this is the most it could be.
- **The sky has already told them.** Of 17 storms at a place 22 km from home on four seeds, every one gave a sign, the first 19
  minutes before it (the middle one), the grey veil 10 and the towers 4. A village 500 m away that readies 10 minutes before
  tells a crew less, later, and only where there is a village.
- **It could not happen at the starting village.** No storm comes over the home waters or the home lane.

## The verdict: **don't**

The issue's test is whether a player can say which village expects a storm, and from which distance they no longer can.
Side by side, the four changes can be found at 100 m and are lost by 250 m. Alone, with nothing to compare, 100 m is
already doubtful. At that distance the crew is landing anyway, under a sky that has shown the storm for ten minutes.

What it would have cost is M: a second state of the plan, drawn and swapped in play, with its own kept meshes.

**If a sign from the people is wanted,** ask it of smoke alone: chimneys lit by the time to the next storm. That is a new
small question for Unity (S), because only the game's own smoke, light and haze can say if it reads. It also has a rival
meaning: people light fires at dusk and in the cold. Hauling the boats up may still be worth having for a crew ashore, as
life rather than as a warning.

## What a builder with Unity must still do

Nothing for this. For the smoke question: draw thin smoke at the coastal village's 31 chimneys, then at 6, and look from 250
and 500 m at noon and under a grey veil.

One thing to know: the issue takes the time from `WeatherAhead.StormIn`, but that call **moves** the next storm to a set time.
The one that only asks is `WeatherAhead.NextStorm`.

## Not done, or unsure

- **No player was asked.** The counts are what the screen offers, not what a person notices.
- **The drawings have no trees, shadows or texture.** Those hide small things further, so the counts are kind to the idea.
- **The boats are drawn at the plan's own lengths** (4 to 9.5 m). The kit draws every boat 4.2 to 5.4 m long, so in the
  game the two biggest would show less.
- **Only this village was tried.** One with its houses along an open beach would show its yards better.
- **The storms came unevenly:** 17 in all, 16 of them on two seeds.
