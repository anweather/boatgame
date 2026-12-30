# READY to judge: Pinehold, the castle town (#1824, brief 541), third round: its people in the game

**Look first:** [the sheet](sheet.jpg), then walk in it: the page **castle-town** (`returns.json` has its link), or `node tools/castle-town/make.mjs`, which makes `pinehold.html` in its folder `build`, one file of 25 MB that opens by a double-click (W A S D to walk, drag to look, T the hour, B the drawbridges, H hides the words). What Unity showed is in [in-unity.md](in-unity.md); its pictures were taken before the last pieces of this round.

**Its rooms were built anew after this round:** [rooms/](rooms/README.md).

## In short

- **The town is lived in, in the game and on the page, from one list.** Some 990 people, each on a kept way from their own door: at work, in the market, behind their counters, guards on the wall, archers who loose, home at night and few in rain.
- **The drawbridges are worked by hand** at the windlass inside each gate. One state for all players, kept by a save, and a bridge stops while somebody stands on it.
- **The PC's builder has seen the town in Unity** with its people and bridges, at 149 to 247 frames a second. **What was built after that nobody has seen in Unity**: the walls' new stone, the limes, the parapet, the shopkeepers, the lamps by day, the straight field edges.
- **It is still under the dearest city of today** (858 thousand triangles): 848 thousand at the dearest place on its streets, trees and people on top in both.

## What the brief asked

| Asked | Now | Still short |
|---|---|---|
| 1 its people in the game | through the crowd the villages have, with bodies of the castle's own: guards with spear and iron hat, archers with quivers, a smith, bakers, nobles. Sheep, dogs and hens move, hearths smoke, the mill and the water wheel turn, lamps light the ground at dusk | horses, cows, pigs and cats stand still |
| 2 the drawbridges | hands on the bars turn it, two turn it faster, let go it stays, taken again it goes the other way. The town's people wait at a bridge that is up | on the page a button works them ([the castle's](09-the-castle-s-drawbridge.jpg)) |
| 3 somebody in the rooms | [the inn](26-in-the-inn.jpg) with its keeper and guests, [the smith](27-in-the-smithy.jpg), [the baker](28-in-the-bakery.jpg); the castle's sixteen great rooms each have a use, furniture and people ([hall](14-in-the-great-hall.jpg), [library](15-in-the-castle-s-library.jpg)) | the rooms are large, and their near corners bare |
| 4 the trees | on the page every tree past 125 m is a picture of the whole tree from eight sides and two heights: the crowns stay, for two triangles a tree ([bay](02-from-the-bay.jpg)) | page only; the game's far pines are the game's own |
| 4 the bay's water | waves of five sizes, each fading out as it grows too small to see | page only; the game has its own sea |
| 4 the alleys | doors, barred windows, cellar hatches, ladders, vines, pots, tools and cats, found a place by asking where a wall is blank ([alley](08-an-alley.jpg)) | |
| 4 faces close by | the torn edge is gone: whole bodies within nine metres | |
| 4 the ocean cliff | its beds differ in colour ([ocean](01-from-the-ocean.jpg)); in the game stronger and rusty beds by the cliff's own numbers | the game's not seen |
| 5 the floor of the wood | needles, moss, twigs, roots about the trunks, dark under the crowns and light between them ([floor](20-the-floor-of-the-wood.jpg)) | page only; the game lays its own litter |

**The two finds** (on no button of the page, and with no word on the screen):

- In the library one bookcase stands a hand's breadth out from the wall. Behind it is a narrow room with two stools, a candle still burning, a toy boat and marks scratched on the wall in fives, and a slit that looks down into the hall. *"Somebody was here just now. They hide in here and count something."*
- In the room of the town in small, the whole of Pinehold stands on a table, every window dark but one. It is the window of the room one stands in. *"That is us."*

## The curator's seven, after Unity

| Seen in Unity | Done | Still short |
|---|---|---|
| 1 a bare parapet partly in the air | merlons, coping, a course, and buttresses in three steps; the rock is kept whole under it and a test holds that; the corner towers have stepped stone feet down the cliff | |
| 2 walls plain grey from the bay | from far off a wall is laid in panels, paler and darker, with runs, moss, and weed at the water; more towers have roofs and hoardings | |
| 3 the avenue's trees are green blocks | pollarded limes, leaf by leaf near by ([court](11-the-castle-s-court.jpg)) | |
| 4 the High Street empty | a keeper in every open shop, buyers, more people going by, children, a cart ([High Street](07-the-high-street.jpg)) | shopkeepers come and go through their back wall |
| 5 corn a flat wall, fields saw-toothed | full corn behind the edge; each strip is cut along its own line | where two groups of strips meet, the edge may still be ragged; hedges cover most of it |
| 6 pink lines in the joints | that painting was made for a city of salt; the castle's courses and the town's rough walls have two of their own, with warm dark joints | two new paintings to keep in a build |
| 7 the stall's woman glows red | the town's lamps are less than half as strong | |

Beside them: the lamps and fires in the halls and rooms burn by day too, so the double stair is no longer dim.

## For the PC's builder

1. `-castle-town`, then a windlass: is the bar where the hands are, and does the leaf still carry one?
2. The stones near by (`kit.dressedcourse`, `kit.roughcourse`) and the walls from the bay.
3. The frame time in the market and the High Street: 988 people, where 734 were measured.
4. The one long frame in every view is not looked at here.

## Not right yet, worst first

1. The last pieces are not seen in Unity, and their cost there is not measured.
2. One long frame of 70 to 166 ms in every view of the game, its cause not found.
3. In the game the wood has the game's own far trees and floor.
4. Horses, cows, pigs and cats stand still.
5. Nine people have no way home: three guards on the wall keep watch all night instead, six out in the fields come and go where they stand.
6. The castle's people sleep in its towers, so nobody is seen leaving by the gate at night.
7. How fast the page runs on a real graphics card I could not measure.

## What comes next

1. The PC's builder looks at the last pieces and times them.
2. The far trees of the page offered to the game's own forests: they keep the crown at two triangles a tree.
3. Horses that walk and are led; butts a thrown spear sticks in.

## Checked

- `Tests.Castletown` 26 of 26, `Tests.Castleinworld` 15 of 15, `Tests.Castlelived` 7 of 7, `Tests.Integration.Save` 51 of 51 (save version 48), `Tests.Net` 44 of 44 (the network's number is 17), `Tests.People` 134 of 134.
- The whole core was begun once before the later pieces and stopped by its time limit part way: every project it reached passed but `Tests.Net` (the network's number, since raised) and `Tests.Islandmaker` (its process was killed for memory). Since then, on what this round touches: `Tests.Freshcity` 241 of 241, the villages' people in `Tests.Integration.Islands` 407 of 407, 37 classes of `Tests.Islandmaker` 603 of 604. The rest of those two projects was not run again.
- **The one that fails is not this branch's:** `TownKeptTests` for `cap-landing`, whose kept file is 63.6 MB where 60 is allowed. It fails with the same number on the commit this round began from.
- The lint: no errors. `unity-compile.mjs`: all 82 assemblies.
- `walked.mjs`: over the bridge that is down, not over the one that is up, stopped by a wall, up the stair to the roof, nothing thrown.
- All 16 of the page's shaders draw by Direct3D 11 (Microsoft's own compiler, under Wine).
- The [grey plan](grey-plan.jpg).
