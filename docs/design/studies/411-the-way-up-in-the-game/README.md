# The way up to the city above the clouds, in the game (brief 411)

Behind a switch, off: `-the-way-up` with `-town peak-hanging`. **Nothing here has been seen in Unity.** It compiles as Unity compiles; its rules, its ground and every step of the way were tried in plain C#; the pictures are the bench's.

One begins on a quay in the rain. Three baskets go up from there, one after another, and beside them a stair. At each of two landings one may change from feet to basket. The last basket goes through the cloud and stops at the town.

![](the-way-up.jpg)

## One command

```sh
node tools/make/build.mjs --mountain                 # as for the town: without it the cloud on the mountain is not in the build
node tools/make/town.mjs way-up <folder>             # writes twelve files (about 20 s) and a folder with "The way up.cmd" to double-click
```

For two: the same folder on both machines, one hosts, the other joins (both need the switch; the game says so if one has not). The Debug page has rows that put one at the harbour, at each landing and at places on the stair.

## Try this first

| | Do | Look for |
|---|---|---|
| 1 | Stand on the quay | Rain, lamps, ten houses, eleven people. Is there a gap where the harbour's fine ground meets the mountain's coarse one? |
| 2 | Walk east to the basket, step in from the landward side, look at the lever on your right, close a hand | A bar shuts behind you. Water runs into the barrel far above, two or three seconds |
| 3 | Open the hand | It runs up, 7 m a second. No shake in your view; you can walk about in it |
| 4 | Close both hands half way | It stops and hangs. Open: it goes on |
| 5 | Watch the other rope | The barrel comes down past you, 5 m off |
| 6 | At the bell close **one** hand and keep it | It slows to a walking pace and lands softly. Bar open |
| 7 | Do it again and let it run in | A blow, the barrel is broken, the landing's people put up another in 40 s. You are not hurt |
| 8 | Third basket | Grey closes over you at about 1,500 m; from about 1,840 m it is light, and the town hangs over you |
| 9 | Go down with a friend | One hand of yours is too few for two or more: theirs on the lever beside yours is what it wants |
| 10 | Your friend quits the game half way | It goes on with you |

The stair begins behind the harbour's highest row, at its east end.

## What the rules say

- **Nothing new to press.** The brake is looked at and held, as an oar is.
- **The host decides**, ten times a second while anything moves. A friend's machine says which basket they stand in and how many hands they have on the lever, and goes on between two tellings by the basket's own pace. Each machine carries its own player with its own basket.
- **Nobody hangs.** Whoever goes away takes their hands with them: the basket runs on. With nobody left in it, it goes to whoever waits. An empty one does not come down on anybody's head.
- **Nobody waits long.** A basket sets out by itself for whoever comes near its other end, and the next one is called when the one before it sets off.
- **It is a machine and not a film:** water, weights, a rope, a fan on the wheel (`CloudPeakLift`, brief 312, unchanged).

| Pitch | From | To | Rope | Let run and braked from the bell |
|---|---:|---:|---:|---:|
| from the harbour | 2 m | 663 m | 739 m | 2 min 17 s |
| through the wood's cloud | 663 m | 1,291 m | 748 m | 2 min 19 s |
| up to the town | 1,291 m | 2,229 m | 1,114 m | 3 min 10 s |

So about eight minutes from quay to town, if one never stops.

## On foot

2.9 km of stair, 1,280 m of climb, in two legs of about 1.5 km. At the study's 3 m a second that is some 16 minutes; nobody has walked it. Fifteen things to stop for, never more than 270 m of stair apart: a cup on a cord, benches over the harbour, a fallen tree one goes
under, a shelf for a load, where the climbers leave their sticks, a bell on a post, the first net. **They are to look at:** the bell does not ring and the cup cannot be taken yet.

**On foot one comes to the upper landing, not to the town.** The town hangs in the air; the last pitch is by basket, as on the page.

## Is it dear?

Counted, not measured; there was no graphics card here.

| | Triangles made | |
|---|---:|---|
| the harbour | 142 k near, 254 to 285 k seen from an eye with its ground | 94 to 107 draws |
| a landing | 12 k near, 60 k seen with its ground | about 50 draws |
| a square of the stair, eight of them | 61 to 195 k | laid within 260 m only |

With the switch off nothing of this is read, made or asked in a frame. **One thing stays:** the shelves and the stair's bed are cut into the mountain under the town, switch or not, for the ground is one.

## What is not good yet

- **The walls beside the upper stair are smooth and streaked.** They are ground seen edge on; a dry wall now stands before them up to a man's height. Rock of its own there, as the town has, would be some hours more.
- The mountain's maker is still changing its needles (`feature/the-peak-stands-in-the-game`). The stair finds its own line anew on whatever mountain it is given; the ropes are straight and are not. After a merge run `PeakPitchesTests` and `PeakStopsTests`: they say if rock stands in the way, or if the stair is now cut in more squares than eight.
- The brake is held by one hand in the picture even when two are closed.
- Sounds are borrowed: a peg for the wheel, the dock's bell, ice water for the barrel.
- The landings' people stand and work, they do not come to the barrel when it breaks.
- Not tried by anybody: whether 7 m a second in the grey is a joy or too long, and whether one finds the lever without being told.

## Where it is

Rules: `IslandMaker/CloudPeak/` (`CloudPeakLift`, `BasketRide`, `PeakPitches`, `WayUpAir`). Ground: `City/Grounds/PeakSeats`, `PeakStair`, `PeakStopGround`. What stands there: `City/PeakStopWorks`, `PeakStairWorks`, and the way up's own harbour (`WayUpHarbour`, taken from `feature/one-mountain`).
In play: `City/Game/Peak/WayUpInPlay`, `BasketsInPlay`. Tests: `BasketRideTests` (two machines), `PeakPitchesTests`, `PeakStopsTests`, `WayUpAirTests`. Pictures: `views.json`, `node tools/kit-bench/scenes.mjs`.
