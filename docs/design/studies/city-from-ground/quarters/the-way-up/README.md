# The way up to the city above the clouds

The walk from the harbour in the rain, through the cloud, into the sun (brief 330). To walk it: the page on `pages/the-way-up`. One lands at the quay.
Pictures: [pictures/](pictures/), the rounds [rounds/](rounds/), the ten steps [ten-steps.jpg](ten-steps.jpg), the film [the-way-up.mp4](the-way-up.mp4).

| Stage | Height here | Light | What one stops for |
|---|---|---|---|
| The harbour | 0 to 13 m | rain, lamps, smoke that lies down | a basket on a rope that goes up into the grey; ten houses, eleven people |
| The steps by the stream | 13 to 74 m | wet green | a cup on a cord at a spout |
| The wood | 74 to 150 m | green dusk | a fallen tree one goes under |
| The mossy wood in the cloud | 150 to 214 m | pale green, some 15 m to see | a rail where the climbers leave their sticks, and somebody leaving one |
| The grey hour | 214 to 301 m | grey, three steps to see | a man with a load comes down and is gone; a stone shelf to rest a load; a chain |
| Out | from about 300 to 400 m, by the day | too bright, then blue | one's shadow with a ring round it; at the top a bench |

**On foot:** 1.4 km, about nine minutes at the page's walking pace without a stop, so some twelve with stops. That is reckoned, not timed by a person.

**Where the way is cut:** twice, both inside the cloud. The harbour is at the sea and the shoulder at some 2,240 m, but one climbs 406 m. The basket goes up
beside the harbour, and somewhere in the grey it is under the shoulder, 1.1 km further on.

## The weather
The cloud's top is set by the day and the hour, never rolled (`page/wayup.js`, `Days`): nine days in turn, from 304 to 392 m at noon. It sinks some 18 m by night.
On one of the nine the harbour lies in sun and only a cap of cloud hangs on the mountain. The page's panel has a button for another day, so that it can be tried.

## The basket
Four minutes up, four down. One stands still in it and it goes; leaning on the lever holds it. In the page this needs no button.

## For a builder with Unity
1. The land is plain C#: `WayUpLine` (the way), `WayUpRock` (the solid), `WayUp` and `WayUpWorks`, `WayUpTrees`, `WayUpHarbour`, `WayUpTown` (what stands on it).
2. The air is one sum, `aired` in `page/wayup.js`: how much cloud lies between the eye and a point, for a layer with a soft foot and a sharp top. In the game it
   must be a keyword, compiled in only near this mountain. On the page it is laid into the shaders only while one is here.
3. The mountain fades into whatever cloud lies behind it on the screen, not into a white of its own. That is what makes the top edge look right.
4. No raft can land at the quay yet (`TownKeptTests` says so, for this place as for the hanging side), and the island itself is brief 312's.

## Is the way down another walk?
Yes, and it may be the finer one: going down, the whole sea of cloud lies before one, which one never sees going up without turning round. Then the stair goes
under it, and the wood comes up out of the grey from below (the film's last eight seconds). It needs nothing more built; a line or two
for the harbour's people to say to somebody who comes back would finish it.
