# The three cities on the PC: what to look at, in which order

For whoever has Unity. An hour and a half in all; stop after any part. How each place is walked: [walk-the-three-cities.md](../walk-the-three-cities.md). What a round costs: [three-cities-seen-on-the-pc.md](../three-cities-seen-on-the-pc.md).

## Make ready

```sh
node tools/make/compile.mjs build
node tools/make/build.mjs --mountain
node tools/make/three-cities.mjs --only clouds
node tools/make/three-cities.mjs --only cave --again     # --again: a kept file from before 29 December is black from the ledge
```

The cave takes 9 to 17 minutes, nearly all of it its light. If only the ways are old, delete `Towns/hollow-ways.town` in that folder and leave out `--again`: two minutes.

## 1. Without any switch, first (10 minutes)

`node tools/check/golden.mjs compare`, `node tools/check/tour.mjs quick`, and one flight of `node tools/measure/bench.mjs`. Nothing at home was meant to change. If a view moves, stop here.

## 2. The city above the clouds, alone (20 minutes)

`node tools/make/three-cities.mjs eyes clouds --detail 1`, then walk it. None of its shapes changed on this branch, but develop's clouds did underneath it (the land-first round, and the far clouds worked out less often), so look at the clouds first.

| Look | It is right if | If not |
|---|---|---|
| Out of the grey in the basket, 16:30 | a white floor to the horizon, no blocks, no straight cut at the rock | `Sky/CloudsBeforePass.cs`, `Sky/CloudsSpread.cs` |
| The market at a low sun, 17:15 to 18:00 | no rows of light dots on rock; the gaps in rock's light are develop's | `Light/Shaders/LowSun.hlsl` |
| The town over the cloud, dusk and night | lamps light the rock round them | |
| Stand still for a minute by a rope, then walk | nothing trembles, 38 km from the middle | the world must move with the crew (#1751) |
| Take something off a stall, walk 8 m, then 20 m | the log: `HoldsOutAHand`, `CallsAfterYou`, `Remembers` | `City/Game/TownHandsShared.cs` |
| Lay it on the ground, take it up again, put it back on its table | it lies where the hand was, and can be taken from there | the same |
| Hold the rope to the end, save, quit, load | the gutter still hangs, the thread is on the wrist | `Games/RopeKeeping.cs`, `BroughtInPlay.Saved` |

## 3. The cave (25 minutes)

`node tools/make/three-cities.mjs eyes cave --detail 1`. The player now waits 30 s at each eye, not 10: the eye opens over 9 s and was photographed two thirds open.

| Look | It is right if | If not |
|---|---|---|
| **The ledge** | [the lower picture](1-from-the-ledge-before-and-now.jpg): the whole town over black water | an old `hollow-ways.town`; else `HollowWays.Laid` |
| Turn round on the ledge, look up | rock overhead, no daylight, no gap round the crack | `HollowWays.LooksOutFrom` |
| Walk from the crack to the ledge | no step, nothing to fall through where the two rocks meet | the same |
| **The market just before noon** | [the lower picture](2-the-shaft-under-the-games-sun-before-and-now.jpg) | `HollowLaying.SunWeighs`, 2.72; more is brighter |
| Walk out of the hall into the day at noon | the sun is the usual one at once, no flash | `DarkPlacesShown.Shines` |
| **The people** | [no green, no white](3-the-people-as-windows-read-them-before-and-now.jpg) | `DarkNoneLaid` in `DarkPlaces.hlsl` |
| **The wall by the lamp house, the lanes** | [laid stone](4-laid-stone-for-bare-lime-before-and-now.jpg) | `GrainPaint.Laid`; back to lime is one word in `HollowLookPaint.Grain` |
| The yards round the lamps | as bright as the page's | not found by any bench: see the report |
| Carry the chair half way, save, quit, load | it stands where it last stood clear, the day goes on | `ChairKeeping.Saved` |

## 4. Two copies (20 minutes)

How to start them: [two-friends-in-the-cities.md](../two-friends-in-the-cities.md), part 3; its ten minutes were never played. Both need the same build: the network's number is 17. First `node tools/make/net.mjs <folder> 60`, the plain two-player run.

| Do | Must be seen |
|---|---|
| The friend takes a loaf | it is in the friend's hand on the host's screen, gone from the table |
| Both close a hand on one loaf at once | one has it; the other's hand is empty within a moment and can take another |
| The friend lays it on the ground; the host takes it | it lies in the same spot on both, then is in the host's hand |
| The friend strikes the watch's bell; the host strikes it ten seconds later | each hears both, from where it hangs; the log on both: `KeeperAsks`, then `KeeperHoldsIt` |
| The friend holds a cup and is ended by the Task Manager | the cup is back on its table |
| The friend comes back | they wear their thread again; what was laid down before they came lies there for them |
| The host 5 km off, the friend takes and lays a loaf, the host comes back | it lies where the friend laid it |

No `Exception`, `would not be heard` or `would not read` in either log.

## 5. The sea and the way up

Nobody has seen either in Unity. Nothing of theirs changed here but develop underneath. `eyes sea`, then the way up on foot.

## What could be broken, likeliest first

1. **A hand that stays "laden"** after a loaf is taken out of it by another player: try to take a rope right after losing one.
2. **The clouds with the mountain** (`SKY_MOUNTAIN`): develop changed `CloudPass.shader` under it. It compiles, and no mountain was drawn with it here.
3. **The sun as one goes in and out of the hall:** the sky writes its strength every frame and the hall multiplies it afterwards; if some other part writes it later in the frame, the shaft is weak again.
4. **The save:** a save made with a city's switch, opened by an older build, loses what was brought to the towns (it says so in the log). Without those deeds the text is the same as before.
