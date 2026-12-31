# Walk the three cities: forty minutes, the one above the clouds first, and the way up to it if there is time

For the builder with Unity. Branch `stack/three-cities-in-the-game`. **The PC has seen the city above the clouds in Unity (24 December, 13:00 to 13:50) and mended what it found; the rest nobody has.** What was proved without it: the whole compiles as Unity compiles it, for Windows and the Mac, every shader too, and on what the game collides with
a scripted body comes from each city's first place to every eye named here and has a way back.

## First: the clouds and Unity's older compiler

Unity's older compiler (d3dcompiler_47, asked under Wine) refused the clouds with every look and the flash on, "X8000 ... not initialized". That is cured here (`Sky/Shaders/SkyCommon.hlsl`, `RoundIs`). It now takes all twenty forms with every look on, asked one by one: the far line (`Line`) in 4 and the march (`Trace`) in 16, with the mountain, the storm, the storm aloft and the flash in every mix; all with the mountain, and the sky itself, were asked again on 25 December with the PC's third round in.
One form of the march took it 3 to 17 minutes, four at once on a small machine, so **the first build of the sky is long: start it and go away.** Four forms of the sky with a single look are still refused: leave `--single-looks` out. On a Mac the sky goes by the newer compiler, by a line in the shader.

## Before you sit down (one build, then it works by itself)

```sh
node tools/make/compile.mjs build            # the scene
node tools/make/build.mjs --mountain         # --mountain: or the mountain wears no cloud
node tools/make/three-cities.mjs             # into unity/Builds/three-cities; each start file appears as its city is ready
```

| Double-click | Ready after | Its files | Its switch |
|---|---|---|---|
| **Stand in the city above the clouds** | 1 min | `peak-hanging.town` 4.2 MB, `peak-crown.town` 13.1 MB | `-city-above-the-clouds` |
| **Swim in the city under the sea** | 3 min more | `the-deep.town` 22.3 MB, `the-deep.folk` 12.5 MB | `-city-under-the-sea` |
| **Walk in the city in the cave** | 9 to 17 min more, its light is laid then | `hollow-ways.town` 14.8 MB, `hollow.town` 33.9 MB | `-city-in-the-cave` |

| **Go up to the city above the clouds from its harbour** (a fourth, for afterwards) | 1 to 2 min more | the first city's two files and eleven more, about 50 MB together | `-city-above-the-clouds -the-way-up` |

- **Everything is off by itself.** A switch turns on all of its city's own: the rope with the first, both ways in and the chair with the cave, the third note with the sea; with each what its people say, what one hears there, and what a crew can bring them (`World/CitySwitches.cs`). `-not the-chair` leaves one part out. One city a game.
- **No build carries a city's file by itself**, not even the small one: they are made into that folder and never beside the build, so no release takes them.
- The game is the one everybody plays, but for the first day's waiting (`-not first-day-waits`), so that evening comes. An hour takes 4 minutes. The menu's Debug has *Go to ...* for every city, the rope, the chair and the note.
- On a Mac: `node tools/make/three-cities.mjs flags` prints each city's line; lay the files with `files <folder>` and put `Towns` beside `Boat.app`.

**Alone, while you do something else:** `node tools/make/three-cities.mjs eyes clouds --detail 1`, then `--detail 0`; the same for `cave` and `sea`. A picture and the frame's time at each eye, in `unity/Builds/three-cities/eyes/`.

---

## 1. The city above the clouds (15 minutes)

**The first look.** The town's name on black, then you stand in a basket, grey all round. It rises for 74 seconds: 26 slowly in the grey, then the light. You must see: the rope running up to a wheel, the barrel coming down past you, the cloud's top falling away under you
as a white floor to the horizon, the plank town on the cliff overhead with its lamps, and needles of rock behind it. Half past four; the sun goes down at six.
If it stays black for over a minute, the log (`save clouds/walk.log`) says why: `TOWN read`, `TOWN laid in ... s`, `TOWN on the quay ... s after it was asked`.

**Five eyes**, each beside its own picture from the web page (left the game's shaders without Unity, right the page: [beside the page](../design/studies/city-from-ground/quarters/peak/in-the-game/beside-the-page.jpg)):

| | Stand at (x, up, z in the town's metres) and look | Compare with | It is right if |
|---|---|---|---|
| 1 | the lift's head, 153.9, 4, 87.6, down | [out of the grey](../design/studies/city-from-ground/quarters/peak/out-of-the-grey.jpg) | the basket stops with no jolt; one steps onto the boards |
| 2 | the plank street, 141.5, 4, 92.4, west | [the plank street](../design/studies/city-from-ground/quarters/peak/plank-street.jpg) | air between the treads, no rock through them, people at work |
| 3 | the market, 105.2, 12, 89.2, out over the edge | [the market](../design/studies/city-from-ground/quarters/peak/market.jpg) | people sit on the boards and not in them; the cloud is far below |
| 4 | the reader's bridge, 66.5, 24.8, 81, east | [the town over the cloud](../design/studies/city-from-ground/quarters/peak/in-the-game/the-town-over-the-cloud.jpg) | the whole town; its rock changes its fineness without a jump as you walk |
| 5 | the reader's bench, 61.4, 27, 70.6, at dusk (about 18:30) | [dusk](../design/studies/city-from-ground/quarters/peak/in-the-game/dusk.jpg), [night](../design/studies/city-from-ground/quarters/peak/in-the-game/night.jpg) | lamps light the rock round them; the cloud lies against the needles' feet |

**The way there.** On foot from the lift: west along the plank street, up the stairs to the market (12 m), up again to the goats' ledge (24 m), over the rope bridge to the reader's rock. Four minutes. Then:
- **The Lip,** 26, 20, 111.2, by the dark stair behind the goats: walk off its end. Grey in under a second, and you stand at the lift again.
- **The rope,** Debug, *The rope: to the one who ties herself on*: she holds out an end; close both hands round it. What should happen: [hold the rope](../design/studies/389-hold-the-rope-in-the-game/README.md).
- **From the sea** it should be [this](../design/studies/city-from-ground/quarters/peak/from-the-sea/red-evening.jpg): a mountain of 3,230 m, needles in rows over a flat belt of cloud. Your raft lies at its foot; the menu's *Go to the peak hanging* brings you up again.

**Three things most likely wrong**

| You see | Why | Where to mend it |
|---|---|---|
| No white floor under the town, or cloud cut off in a straight line at the rock; the mountain without its belt | The build was made without `--mountain` (the tool says so), or the pass before land finds no depth | `Editor/WindowsBuild.Mountain` and `Editor/VariantsMet.cs`; `Sky/CloudsBeforePass.cs`, `Sky/CloudFeature.cs` `BeforeLand`; `Sky/Shaders/CloudsBefore.shader`. The clouds' march was made lighter the same day in the same files: with a mountain or a storm under one, `Sky/Shaders/ClearAir.hlsl` `BetweenHeaps` must not call the air empty |
| The basket shakes, or you fall through it | Your body stands on a solid thing that moves | `City/Game/TownLift.cs` (it is stepped before the sailor, order -60) |
| Rock missing or a hole behind the houses, or a stop of a second as you walk | The rock is cut while you wait, 3 s before you stand and 9 s behind your back | `MadeIslands/PeakCliffs.cs`, `MadeIslands/PlaceRocks.cs`, `Land/Raising/BrokenCliffsStep.cs` (`_ROCK_PEAK`) |

---

## 2. The city in the cave (15 minutes)

**The first look.** You stand on a ledge 30 m over black water, in the dark. Over some nine seconds your eyes open: a thousand lamps across the lake, the town going up the far wall, near pillars as black shapes, each lamp a long broken streak down the water. **What no lamp reaches must be nearly black.** Half past nine.
The log: `HOLLOW read`, `HOLLOW laid in ... the longest step ... ms` (it must be under 4), `HOLLOW WAYS laid in ...`.

**Five eyes** (the hall's own metres; add 3300, 60, 31300 for the world's). All beside the page's: [the study](../design/studies/hollow-in-the-game/README.md).

| | Stand at | Compare with | It is right if |
|---|---|---|---|
| 1 | the ledge, -105.4, 30, -57.4 | [the first sight](../design/studies/hollow-in-the-game/1-the-first-sight.jpg) | black pillars; the upside-down town ends at the water's edge |
| 2 | the first street, -89, 1.6, 42.2 | [the first street](../design/studies/hollow-in-the-game/2-the-first-street.jpg) | lamplight with posts' shadows; people in dark layered cloth, none with raised arms |
| 3 | the narrowest lane, -8.2, 7, 59.6 | [the lane](../design/studies/hollow-in-the-game/6-the-narrowest-lane.jpg) | the paving's joints are sharp; one can still see to walk |
| 4 | the highest row, -20, 39.8, 128.4 | [the highest row](../design/studies/hollow-in-the-game/23-the-highest-row.jpg) | the dearest view, 1.3 million triangles: time it |
| 5 | the market, 14.6, 3, 11.9, just before noon | [the Light](../design/studies/hollow-in-the-game/4-market-in-the-light.jpg) | the beam falls through the roof, white on the stones, and the chair is carried into it |

**The way there.** On foot down from the ledge to the quay and the first street, then up through the lanes: every eye is reached by stairs, ladders take your hands by themselves. The chair: Debug, *The chair: to the old one by the quay*. **The two ways in:** Debug, *Go to the way in on foot* (six minutes, a torch) and
*Go to the black river on the raft* (five).

**Three things most likely wrong**

| You see | Why | Where to mend it |
|---|---|---|
| Black from the ledge, and only there | A `hollow-ways.town` made before 29 December: its rock stood before the ledge | `node tools/make/three-cities.mjs --only cave --again` |
| Everything one even brown, or too black to walk | How far the eye opens and what counts as black are three numbers judged on a bench | `City/Game/Hollow/HollowLaying.cs`: `EyeOpensTo` 3.6, `LampsWeigh` 0.6, `Blackness` 0.03; `Dark/DarkPlacesShown.cs`, `Sky/Shaders/ToneCurve.shader` |
| The lake black or grey, or lamps in it as points | It reads the picture and the depth behind it, and draws the hall a second time upside down | `Dark/Shaders/StillWater.shader`; `HollowLaid.Lake`; the opaque and depth textures in both pipeline assets |
| The city gone, or daylight, as you come out of a way, or no floor where the ledge begins | The city's rock is opened there and the way's own rock takes over; the city is hidden while nobody in the ways can see it | `City/Game/Hollow/CityOpened.cs`, `HollowLaid.Shown`, `WaysInWorld.CitySeen`. Without the ways: `-not hollow-ways` |

---

## 3. The city under the sea (10 minutes)

**The first look.** You sit in a diving bell just over the water, at noon. It goes down for half a minute: light nets on the wall, then the first roofs, lamps in windows, a shoal, somebody with an arm up. It stops below the rim of the reef. The log: `DEEP read`, `DEEP laid in ... s`, `DEEP in the bell`.

**Five eyes** (swim; or `eyes sea` stands at ten). Beside the page's: [one sheet](../design/studies/city-from-ground/quarters/deep/in-the-game/beside-the-page.jpg).

| | Eye | Compare with | It is right if |
|---|---|---|---|
| 1 | over the edge, where the bell stops | [over the edge](../design/studies/city-from-ground/quarters/deep/in-the-game/2-over-the-edge.jpg) | the wall of houses falls away into blue, **with no arc and no square in it** |
| 2 | the ship, 20 m on | [the ship](../design/studies/city-from-ground/quarters/deep/in-the-game/6-the-ship.jpg) | she lies upside down, silver over her |
| 3 | the deep street, 43 m down | [the deep street](../design/studies/city-from-ground/quarters/deep/in-the-game/9-the-deep-street.jpg) | lamps near and far; up there one bright window |
| 4 | the grotto and its market | [the market](../design/studies/city-from-ground/quarters/deep/in-the-game/3-the-market.jpg) | the whale's skull with lamps; light moving on the sand |
| 5 | the bell of air | [the bell of air](../design/studies/city-from-ground/quarters/deep/in-the-game/8-the-bell-of-air.jpg) | you breathe; the floor is water |

**The way there.** Dive under the bell's rim and swim down along the wall; the currents carry you round the ring by themselves. The market is 85 m from the bell, a minute and a quarter. Stay down once until your breath is gone: somebody takes your wrist and swims you to air. The note: Debug, *The third note: to the child*, close an empty hand.
Back in the bell, hold the jump and you are heaved up.

**Three things most likely wrong**

| You see | Why | Where to mend it |
|---|---|---|
| Slow everywhere | The veil of light takes 14 steps at every dot of the screen, counted and never timed | `City/Game/Shaders/DeepVeil.shader`, `City/Game/Deep/DeepWaterShown.cs`; half its size is some five hours |
| Nobody there, or no small things | They are drawn many at once: a build needs their material kept as a file (it is, the test holds it), and the people's file | `Resources/Deep/`, `City/Game/Deep/DeepFolkShown.cs`; `the-deep.folk` beside the town's file |
| You stick at a door or swim into rock | The body goes by a grid of its own and not by Unity's shapes | `LandPlan/Deep/DeepSolid.cs`, `DeepSwim.cs`, `City/Game/Deep/DeepMet.cs` |

---

## 4. The way up, what one hears, and what one brings (not in the forty minutes)

- **The way up.** You stand on a quay in the rain at the mountain's foot, at eleven. Three baskets go up, one after another, or 3.2 km of stair. It takes the lift's place, so it has a start file of its own.
  Where to stand and what is likely wrong: [the way up](../design/studies/411-the-way-up-in-the-game/README.md).
- **The crown,** the upper town, by the ladder way from the goats' ledge, or at once: `node tools/make/three-cities.mjs --only clouds -- -town-stand peak-crown`. Ten eyes and what is likely wrong: [the crown](../design/studies/city-from-ground/quarters/peak-crown/in-the-game/README.md).
- **The wing of sailcloth:** two hang on a rack in the city above the clouds; both hands take one, and one leaps. What to look at: [the wing](../design/studies/334-a-wing-of-sailcloth/in-the-game/README.md).
- **How one hears of them** (`-hear-of-the-cities`, off): a kite, a raft and a line of fish that go there by themselves.
- **What one hears:** five spots a city, with shut eyes: [the cities heard](../design/studies/414-the-cities-heard/README.md).
- **What one brings:** the menu's Debug has *At my feet: Fish, SaltCake, Coconut, Timber, LidLamp, BlueKite*. Two fish at the hooks west of the lift's head must hang there, and a reel lie by the frame. The five things to try: [why one goes back](../design/studies/why-one-goes-back/README.md), its part 6.

## 5. New islands, each off without its switch

| Switch | What stands there | Begin there |
|---|---|---|
| `-sleeping-hill` (on with the city in the cave: `-not sleeping-hill` leaves that city alone in the sea) | three table mountains, the greatest over the city in the cave; its cloth two to three hours before a hard wind | `-sleeping-hill beach` |
| `-spire-isles` | islands of needles in three sizes; the great one is the mountain the city above the clouds stands on | `-spire-start great`, `middle` or `small` |
| `-stem-isles` | a wood in the air on one pillar, two a world; one sails in under it | `-stem-start` |
| `-cut-isles` | a red table split from top to sea by a bent street of water, two a world; the wind runs along it | by sail, 28 to 58 km from home |
| `-pool-isles` | a white slope of hundreds of warm basins under a cleft, three a world | `-pool-start` |

**Several kinds in one game** (two or more of the switches): one rule places them all (`MadeIslands/KindsApart`): no two within 60 km of each other, none within sight of home, at least one of each, held over fifty worlds. There are then fewer of each than with its switch alone, for the world is 240 km by 120. The rule does not know of a city's own isle: with a city's switch and two kinds beside it, look once where they stand (the log names each).
Their pages: [the sleeping hill](../design/studies/sleeping-hill/README.md), [spires](../design/studies/an-island-of-spires/README.md), [on a stem](../design/studies/an-island-on-a-stem/README.md), [cut in two](../design/studies/an-island-cut-in-two/README.md), [pools](../design/studies/an-island-of-pools/README.md).

**Haze that lies low** is on for everybody (`-not low-haze` for the old one). It adds a third to the shader forms of a build; `build.mjs --no-low-haze` leaves them out.

## Not in this branch, by name

| What | Why |
|---|---|
| `feature/whoever-is-there-decides` | Ready, but it is about friends and not the cities, and clashes in twelve files |
| Birds and trees true to size, every cliff in flows | Not READY when this closed |

---

## Leave it and come back

A city is read and laid within 3 km and given back once everybody has been past 4.5 km for 20 s. Nobody has seen this in Unity, so try it once a city:
go there, go home by the menu, wait half a minute, go back. The log must say `HOLLOW let go`, `HOLLOW WAYS let go`, `DEEP let go` or `TOWN let go`, then `read` and `laid` again.
At home the memory should be back where it was before the visit, and the frame as fast as with no switch.

## What to time

`eyes <city> --detail 1` and `--detail 0`, at 2560 by 1440 and at 1920 by 1080. Write down each city's dearest eye and its longest frame while it is laid.

| City | Dearest eye | Leave out to see what costs |
|---|---|---|
| Above the clouds | the bridge, eye 8 (405 k triangles of town, 413 k of rock); and the basket coming out of the cloud | a build without `--mountain`; `-not hold-the-rope` |
| In the cave | the highest row, and the ledge (the hall is drawn twice there) | `-not hollow-ways`, `-not the-chair` |
| Under the sea | the street of nests by the market (601 k); the veil at any eye | `-not the-third-note` |

**The same without any switch must cost what it cost:** one flight of `node tools/measure/bench.mjs` as you always do it. Off, none of this is read, laid or drawn; four words more can be asked of a shader (`DARK_PLACES`, `_ROCK_PEAK`, `SKY_MOUNTAIN`, `SKY_STORM_ALOFT`), and none of them is on.

## What a build could leave out, gone through

- **Many in one draw:** eleven shaders of ours can; each has a kept material that asks for it, or is excused by name (`tools/lib/many-in-one-draw.mjs`, its test, and `build.mjs` after the build). Of the cities' own: the people and the growth under the sea.
- **Asked for by a word:** the cave's paving (`_ROCK_PAVED`) by `Resources/Hollow rock.mat`; the clouds before the mountain (`SKY_MOUNTAIN`) only with `--mountain`; `DARK_PLACES` and `_ROCK_PEAK` are always built.
- **Found by its name while the game runs:** the clouds before land are held by both renderer files; everything else of the cities is loaded from `Resources`.

## The people's shade and the raft left behind (brief 444)

- **The raft on the black river:** leave her there, go home by the menu, wait half a minute (the log: `HOLLOW WAYS let go`, `BOAT ... lies still`), save, load, go back. She lies where she lay; the log says `floats again`. Then with a friend aboard while the host is far.
- **The cave:** a person in a lane has no sun's shade; in the market at noon everybody in the Light has one; with a torch in the hand whoever is near throws one.
- **Above the clouds:** nobody's shade comes or goes at a line as one walks among them.
- **The way up:** go home from the harbour and come back: `WAY UP let go`, and all its places stand again. The rows of the Debug page hold one still until the place is laid.
