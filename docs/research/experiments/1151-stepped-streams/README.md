# #1151: streams whose beds fall in steps

**Verdict: needs Unity to tell, for home's three streams. Don't, for the forest island's.** The bar below was written
and committed before anything was measured. It asked for both islands, so as one change for both it is not met.

- **Home's three streams pass every part of it on all 20 seeds.** Calm water in runs of 5 m or more takes up 53 to 66%
  of each stream's length; today it is 7 to 35%. From a walker's eye, 54 to 70% of the looks along them see it; today
  8 to 37% do.
- **The forest island's stream fails.** Its runs of 5 m or more take up 6 to 14% of its length (the bar is a third), and
  15 to 27% of the looks see calm water (the bar is half). Above its falls it is a chute that falls about as far as it
  goes, and no level run fits there. Below them it falls 13.5 in 100, too steep for long runs between drops of 1.5 m at
  most: 17 to 38% of that reach.
- **Nothing that had to hold broke.** The bed never rises, the water is never higher than today's, the falls and the sea
  are met where they are, and no stone is drowned or newly left hanging.

It is built behind `-stepped-streams`, off by default, on both islands. The game's picture can then judge home's, and can
overrule the number on the forest's lower reach, which reads better in the pictures below than its numbers say. **It has
not been compiled or seen in Unity.**

## What it looks like, with no Unity

`core/Experiments/E1151` draws the game's own meshes from a walker's eye: the ground's grid and fine skin, the cut rock,
the stones and the stream's ribbon, with the water coloured by the stream shader's own sums. There are no trees, grass,
shadows or haze in it. Today is on the left, stepped on the right. The figure is 1.8 m tall.

![home's third stream, looking up it](home-third-up.jpg)

![home's first stream, looking up its valley](home-first-up.jpg)

![home's third stream, looking down it](home-third-down.jpg)

![the forest's stream below its falls, looking up it](forest-up.jpg)

![the forest's stream from the top of its beach](forest-from-the-beach.jpg)

[Five seconds of the forest's](forest-up.mp4), today beside stepped, shows the speeds: one white sheet sliding by at one
pace, against pools that drift and drops that rush.

From above, 54 m of the forest's stream and 61 m of home's third, each today and then stepped:

![the plans, today and stepped](plans.jpg)

![the long profiles, today and stepped](profiles.png)

## The question

Would our streams read as real if their beds fell in steps: nearly level runs where the water slows, widens and lies
calm, and short drops where it narrows, speeds up and runs white? Today each bed is smoothed to an even grade from its
head to the sea, drawn at one width (3.8 m), its water at one speed (1.6 m/s).

## The bar, written before anything was measured

**Calm water** is water whose surface falls 1 in 100 or less and which the ribbon paints under a tenth white. **A run**
is a stretch of calm water with no break in it, counted from where the foam of the drop above has died.

It is worth it only if all three hold on seeds 1 to 20, for the forest island's stream and for at least one of the home
island's:

1. **Long enough:** half or more of the calm water lies in runs of 5 m or more. That is longer than the water is wide
   (3.8 m), so a run reads as a flat and not as the gap between two white lines.
2. **Enough of it:** those runs of 5 m or more take up a third or more of the stream's length from its spring to the
   sea (the falls and the pool left out), against today's share counted the same way.
3. **Seen:** from a walker's eye (1.7 m over the ground, 3 m from the water's middle, every 5 m along the stream,
   looking up it and down it), half or more of the eyes see one stretch of calm water at least 5 degrees tall, a twelfth
   of a 60-degree picture.

And it is a **don't**, whatever those say, if on any seed the bed rises, the water stands over its banks or the ground
inland where today's does not, it no longer meets the falls and the sea where it does now, or it runs over a stone that
stands out of it today or leaves one hanging.

## What was built

**The rule** (`SteppedStream`, plain C#). A stream is walked down from its head.

- At a drop's lip the water keeps today's level. It falls 0.5 to 1.5 m there: taller where the valley is steeper over the
  next 10 m (seven tenths of it), the rest from the seed.
- Below the drop it lies nearly level, falling 0.2 to 1 m in 100, until today's water has come down to it. That place is
  the next lip. So the water is never higher than today's, and drops come more often where the valley is steep.
- Where a run as long as the water is wide (4 m) doesn't fit, over about 30 in 100, the stretch stays the white cascade
  it is today. My first try stepped those too, and from afar they read as a staircase.
- Under a low bank the water lies up to 0.5 m lower, and a sill 8 cm over it holds it at a narrow lip.
- One flow, 1.2 m3 a second, goes through every section and gives the speed: about 0.8 m/s on a run (4.1 to 5.3 m wide,
  0.5 m deep), 2.7 at a lip (3 m wide), up to 6 where it lands. White is full on a drop, and down to a tenth 1.4 times
  the drop's height below it.

**Where** (`SteppedStreams`): the forest island's stream below its falls, 13 m or more from the pool so it stays off the
cut rock, and home's three wherever a run fits. None on a beach.

**In the game**, with the switch on:

- the ground is dug through the 0.5 m fine skin the village's pad already uses, so bare earth, small stones, roots and a
  ragged lip of grass on the cut banks came with it;
- the ribbon is as wide at each point as the stream is there, and fills its bed from bank to bank, where today's fades
  from its middle line to nothing;
- the shader moves its streaks and small ripples by the time the water takes to get there, so nothing shears as the
  clock runs on, and the stream writes its depth, so a drop isn't seen through the pool before it;
- `SteppedStreamsStep` lays a few stones across each lip, sets down what stood on a bank dug away, moves a stone the
  water would fall over up to that drop's lip, and leaves out a palm standing in the water.

## What was measured

Seeds 1 to 20, each island made by the game's own steps, off and on; the least and the most over the seeds. All of it,
with the drops by how steep their valley is, is in [run.txt](run.txt), made by
`dotnet run --project core/Experiments/E1151 -c Release -- numbers <folder>`.

| stream | length m | calm water | share of the calm in runs of 5 m or more | those runs, share of the stream | eyes that see calm water |
|---|---|---|---|---|---|
| **the bar** | | | **half** | **a third** | **half** |
| the forest's, spring to sea | 147 to 184 | 0 to 3% -> 10 to 18% | 47 to 91% | 0 to 3% -> 6 to 14% | 0 to 8% -> 15 to 27% |
| its reach below the falls alone | 62 to 66 | 0 to 9% -> 30 to 44% | 47 to 91% | 0 to 9% -> 17 to 38% | 0 to 20% -> 44 to 64% |
| home's first, with the falls | 725 to 795 | 7 to 11% -> 56 to 60% | 94 to 97% | 7 to 11% -> 53 to 57% | 8 to 13% -> 54 to 62% |
| home's second | 636 | 35% -> 65 to 66% | 98 to 99% | 35% -> 65 to 66% | 37% -> 69 to 70% |
| home's third | 764 | 16% -> 55 to 56% | 96 to 98% | 16% -> 53 to 54% | 16% -> 60 to 62% |

What had to hold:

- **The level** never rises, never lies over today's, and is today's to the millimetre at both ends.
- **The banks:** where it steps, today's water stands 5 cm or more over the ground beside it along 95 to 99% of home's
  streams, by 0.7 m at most, and along up to 37% of the forest's. Stepped, that is left at 11 places in all 20 seeds,
  each under half a metre long: nine at the very first lip of home's third stream (0.14 m at most) and two just above a
  lip of its first (0.19 and 0.35 m). Today's water stands higher over the ground at every one of them.
- **The ground** shows through the stepped water at about 1 in 1,000 of the places looked at, at most, by up to 0.18 m.
- **The stones** (31 to 51 in the forest's stream): as many stand 5 cm or more out of the water as today, give or take
  one, none goes under it and none is newly left hanging. **6 to 15 of them now stand in calm water, where 0 to 5 do
  today**: the kind of reach #1152's parting had only one of.
- **The fine ground** never lies on a cell the cut rock takes.

## Beside real streams

![our drops beside real streams' steps](beside-real.png)

| | valley's fall | a drop | lip to lip | in stream widths |
|---|---|---|---|---|
| the Rio Cordon's eight step-pool reaches (Lenzi 2001) | 9 to 22% | 0.5 to 1.1 m | 4.0 to 6.5 m | 0.8 to 1.1 |
| of them, the one nearest our forest's (SP4) | 14% | 0.91 m | 6.4 m | 1.0 |
| the Erlenbach, 84 steps (Molnar and others 2008) | 15% | 0.68 m | 7.5 m | |
| step-pool streams in general (Montgomery and Buffington 1997) | | | | 1 to 4 |
| ours, the forest's below its falls | 10 to 20% | 1.33 m | 8.8 m | 2.3 |
| ours, home's three | over 20% | 1.37 to 1.38 m | 5.4 to 5.9 m | 1.4 to 1.5 |
| | 10 to 20% | 1.32 to 1.35 m | 9.3 to 11.3 m | 2.4 to 3.0 |
| | 5 to 10% | 0.95 to 1.02 m | 14 to 16 m | 3.7 to 4.2 |
| | under 5% | 0.74 to 0.77 m | 32 to 77 m | 8.5 to 20 |

- **In a valley as steep, ours are about twice as tall as the real ones and over twice as many stream widths apart**:
  1.33 m, where the Rio Cordon's six reaches at 12 to 17% average 0.68 m (the tallest of them 0.91) and the Erlenbach
  0.68. Long level runs force that.
- **Level water between steps is real, but short.** Ours falls 0.4 to 0.7 in 100 on its runs on average, 1 at most. The
  Rio Cordon's pool beds slope back up to the next lip (Lenzi's steepness, 1.3 there, says so when it is over 1), so its
  water can lie level too, but the next step is only a stream's width away. The Erlenbach's runs fall about 6 in 100: its
  steps take six tenths of its fall. By this bar the one's runs are too short and the other's too steep.
- So the forest's lower reach can be true to life or have long calm runs, not both. Home's valley floors, at 1 to 10 in
  100, are gentler than either stream measured, so nothing here says how true ours are there.

## What it costs

With the switch on, making the forest island takes 0.1 s more of processor time and home 0.5 s more (seed 1), off the
main thread. The fine ground is 3,600 corners and 6,800 triangles on the forest island, 90,000 and 173,000 on home, each
with a collider of its own. The grass takes only the skin near the eye; without that it would take all of it, a shell at
a time. The frame was not measured.

Off, nothing is made and nothing runs. The ribbon, the areas and the ground are handed back as they were handed in
(`SteppedStreamsTests`), and the shader gives the old one's numbers bit for bit (both read as GLSL, all three kinds of
water at four clock times).

## Judging it in the game

The two commands are at the top of `tools/views/near/e1151-stepped-streams-views.txt`. `home-third-up` should show it
best, then `home-first-up`; `home-film` shows the speeds. Look for:

- the drops: do they read as stone steps, or as weirs with too clean an edge?
- the steep head of the valley in `home-first-up`: rapids, or a staircase?
- the runs: is the water alive enough, or a flat dark sheet?
- the bare banks: too raw and orange beside the grass?

## Not checked

- Nothing here has been compiled by Unity: the shader (`FallsWater.shader`) and the two lines in `WaterfallStep.cs`
  above all. The rest builds in the core, at Unity's C# 9 too.
- The frame rate, and the time to make home's fine collider.
- Walking in the dug bed and out of it over its banks.
- Trees, fallen logs, footprints and the stream's sound beside a stepped bed.
- Two players: the ground differs with the switch, so both need it.

## If home's picture is right

1. Turn it on for home's streams. Keep the forest's lower reach only if its picture is right too.
2. Dig the beds in home's own plan (`GrownHome`), so rocks, palms and plants are laid on them, and take out the setting
   down in `SteppedStreamsStep`.
3. Cut home's fine ground into pieces drawn by distance, and take the frame's cost on a build.
4. Then try #1152's parting round the stones again (its code is on `chore/T162-e1152-stream-parts`), and let #1431's
   sound follow the drops.

The forest's chute above its falls needs something else. A few falls of 5 to 10 m with ledges between is my guess, not
tried.

## Found on the way

- 30 to 69 palms a seed stand in the water of home's streams today. The plants are kept out of them (`GrownForest`) and
  the palms are not.
- Home's water stands over the valley floor beside it nearly all the way today, wherever its streams would step: it is
  drawn 0.35 m over its bed, and the bed lies about level with the floor.

## Sources

- M. A. Lenzi, "Step-pool evolution in the Rio Cordon, northeastern Italy", Earth Surface Processes and Landforms 26
  (2001), Table III, before the flood of 1994:
  https://wpg.forestry.oregonstate.edu/sites/default/files/seminars/Lenzi%202001.pdf
- P. Molnar and others, "Flood-induced changes in the step-pool morphology of a steep mountain stream", IAHS Publ. 325
  (2008), Table 1: https://iahs.info/uploads/dms/14527.44-302-307-38-325-Molnar.pdf
- D. R. Montgomery and J. M. Buffington, "Channel-reach morphology in mountain drainage basins", GSA Bulletin 109
  (1997), the spacing of pools by kind of channel; read in a search's extract, not in the paper.
- The video that raised it: "The Art of Making a Convincing River", https://youtu.be/cSTEISuwY-Q
