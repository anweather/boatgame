# What every frame pays for

Brief 341, 2026-12-24. Everything of ours that runs each frame or each physics step, with everything new on; what it costs; what is mended.
Every method is listed in [land.md](land.md) (land, life, asks, crossing, legend, ice, valley), [city.md](city.md) (city, villages, people),
[sea.md](sea.md) (sea, sky, far, sound, meteors) and [play.md](play.md) (player, network, menu, boats): how often, over how many, what is asked again, what it allocates.

**Nothing here has been timed in Unity.** "Mono" is the .NET package's Mono on a shared four-core cloud machine; read it as an order of size.

## The factor, .NET to Mono: 2 to 9, not 2 to 4

Timed on the same code: the hull's cuts 0.5 to 0.8 ms in .NET, 4.4 in Mono (6 to 9 times); the villagers' bodies about 3; the wall of fog about 2 before its mend, about 4 after.
The raft's float at 80 physics steps a second is then 6 ms a frame at 60 frames a second and more as the frame grows longer, which fits the 16 to 27 ms the Mac saw.

## Mended, dearest first

| What | Where | Before | After | How sure |
|---|---|---|---|---|
| **The wall of fog looked for, a bank within 4.5 km and not in it** (30% of the moments tried at home's dock, over half at sea) | `Sky/Fog.cs`, `Sky/SkyFog.cs` `FogWall` | 19 ms a frame, 830 KB of garbage (Mono, the most a frame can ask; .NET 10.2) | 1.1 ms, none (.NET 0.3) | the same fog to the bit over 1,840 looks; the frame's time in play not seen |
| **The raft on the sand: how high she floats** | `BoatPlan/HullWater.cs`, `Boats/BoatOnSand.cs` | 4.4 ms a physics step (Mono) | 0 | tested; the Mac's own mend (`43255f1de`) came to the batch branch meanwhile, see below |
| The sea's memory: ten weathers at once, each second, waited for on the main thread | `Sky/WeatherCells.cs` `NowAt`, `Sky/WeatherHere.cs` | 4.8 ms each (Mono), over the workers | 0.4 | weather and wind the same at 100 places in the test |
| Lightning near a mast, once a second a boat | `Meteor/MastLightningInPlay.cs` | 1.9 ms a boat (.NET) | 0.4 | the same at 400 places |
| Ten villagers near, their bodies | `People/PersonPose.cs` | 0.9 to 1.4 ms a frame (Mono) | 0.65 to 0.7 | every body in every act the same to the bit |
| The ground asked under a raft with no hand on her | `Boats/PulledUp.cs` | nine heights a step, 9 to 16 us each (.NET) | none | tested |
| The new home's rising | `City/Game/NewHomeAlive.cs` | 0.2 to 1.3 ms and 100 KB a frame (.NET), once the village has landed | about a twentieth (24 askings to 1; not timed again) | its tests pass |
| A city's voices, ten times a second | `City/Game/LivingCity.cs` | up to 1.8 ms a step (.NET, the bone city) | the ground only under those who walk (not timed again) | the same answers |
| The land ahead while all sit under way, each second | `Play/HurryWatch.cs` | 4.1 ms (.NET) | 0.2 | no land above 9 m under the sea outside a made island's square, 43,200 places |
| The sail shaped each frame | `Boats/SailShape.cs`, `Boats/SailTrim.cs` | raft 0.34 ms and 5 KB; ship 0.88 ms and 24 KB a sail (Mono) | 0.28 and 0.66 ms, no garbage | the same to the bit |
| The lee of the hills asked once a wave | `Sea/SeaWavesForJobs.cs` | 15 us a packing (.NET) near home | 4 | the same sum, read and compiled, not run |
| Which island stands under a place | `LandPlan/IslandPlan.cs` | 40 bytes an asking, hundreds a frame | none | tested |
| Small: what the hills hide of the land asked again each metre; a foot's ground looked for in a list; the stall's gull made each frame however far off; a city's slow frame written down each frame; the ship's patches packed for a crew of one; a beach looked for five times a second where there is none | `LandShownStep`, `Islands.IsGround`, `TradeGull`, `CityHitches`, `PatchesShown`, `AboardInPlay` | 0.1 to 10 ms, each in its own state | next to none | compiled as Unity compiles it, not run |

Two of the small ones change something, both past seeing: the gull is not made past 400 m, and a ship lying still where no beach was found looks again when she has moved a metre or five seconds have passed.

## What the friends' version should have first

1. `603e76c32` the wall of fog. The largest, in the old game too.
2. `88f224883` the ground under the raft (the batch branch has the raft's float by the Mac's `43255f1de`; `16ffe3bd6` is the same mend again).
3. `7f6f12ba2` the sea's memory and the masts' lightning: a hitch each second.
4. `10ba8ddda` the villagers' bodies. 5. `260f8cfed`, `eacbbd799`, `e954b383f`. The rest can wait a day.

## Merging it into batch/pc-2026-12-24

Tried against `72b514e99`: one conflict, in `Boats/BoatOnSand.cs`. Keep this branch's side, and in `Sand` give the Mac's `rules.Floats(boat.Hull.Water, boat.Body.mass)`
in place of `boat.Hull.Water.Loaded ? ... : 0f`. So merged it compiled as Unity compiles it, and the raft's, the hull's and the sail's tests passed. `HullWater.AfloatWithinAKilogram` is then asked by nobody but its test and the bench.

## The second round (brief 363, the same day)

The table that stood here, "Not mended, dearest first", worked through on `chore/what-every-frame-pays-for-second`, a commit each. **Still nothing timed in Unity**: no Unity was at hand,
so the bench's twenty dearest before and after are not here (its command is below). What follows is the plain rules on Mono, the old way beside the new, by
`dotnet run -c Release --project core/Experiments/EveryFrame -- hills plants cliffs charts shadow valley` published for Mono as below.

| What | Before | After | How sure |
|---|---|---|---|
| **What the hills hide, for the plants, rocks and cliffs**, in one frame each 1.35 m walked (home, 1,578 boxes) | 1.44 ms | 0.002 ms; answered on the hills' own worker, the last answer standing until then | the same answers one by one, boxes coming and going too (`BehindHillsTests`) |
| **The valley isle's chemistry, nothing burning** | 14.6 ms a tick, six a second: 1.5 ms a frame | 0.013 ms a tick | cell for cell a world ticked all along, over 420 ticks of drying grass and a walk; 39 of them were needed (`ValleyRestTests`) |
| The giant bird's shadow | 3.6 ms a frame | the asking alone; the picture on a worker, begun 3 s before it comes | the same picture to the byte, of a frame or a few ago (`RocShownTests`) |
| The island plants' squares, home | 0.33 ms standing, 0.32 walking | 0.008 and 0.034 | every share the same over 1,500 frames (`PlantSquaresTests`) |
| Cliff chunks, standing at their foot (1,055 held) | 0.40 ms | nothing; walking they are looked over as before in most frames | the same work asked in the same order over 3,000 frames (`CliffStreamTests`) |
| The chart drawn each 3 s with nobody looking | 34 MB of garbage and 0.34 s of a worker each | none unless a sheet is held or in sight within 40 m; then 31 KB | the same picture to the byte (`ChartTests`) |
| The whole chart as text each second | 0.77 ms and 190 KB for a day's sail | a number compared; written when a save, the crew or a sheet asks | the number moves whenever the text would (`ChartTests`) |
| One sea height at a time | plain Mono, a place at a time | the raft's own compiled job where it is asked; bows and decks, a hull's fins, a resting boat's five, whales, the gulls' fish each in one asking | compiled, **not timed**; the fins the same to the bit (`FinsAtOnceTests`) |
| A city's windows (0.25 to 0.45 ms each half second) | every door in one frame | a share a frame over the half second | each asked once a round; not timed |
| A city's rooms and doors, five times a second | every doorway gone through for each threshold, triangles counted again | its own building's doorways; counted once | the same doorway; not timed |
| A city's voices | who chats asked twice, a walker's exact ground ten times a second | once; a walker's ground each 0.4 m | `LivingHeardTests` pass; not timed |

What a player could in principle notice, all of it small:

- A chart one turns to is brought up to date about a third of a second after it comes in sight, where it was at most 3 s old before.
- A city's window lights up to half a second later. In a scripted run and when the hour jumps, all at once as before.
- The valley's own clock waits while it rests, so a fire lit later takes another ragged course than it would have, by the same rules.
- A single sea height may differ in its last bits (compiled, not Mono), and a resting boat's five share one lee: **the scripted run's kept hash may move once.**

**Left over 0.5 ms, by name** (from the audits; Mono): `VillagePeople.Update` among ten people (0.7 for the bodies, and what Unity takes for 1,070 bone writes); `ValleyChemShown.Step` while something
burns or for some two seconds after somebody walks into another chunk (3 to 4 ms, its budget); `IslandPlantStand` gathering while one turns or walks (0.2 to 1 ms and up to 1 MB sent: it wants each plant a fixed place in one buffer and
a change to the shader); `CitiesInWorld.Update` while a city is laid (1 to 4, a guess); `CityPeople.Update` (0.35 to 0.6); `AshoreAnimals.Ask`'s weather ahead (1 to 2.2 in one frame each 5 s, not in the old table);
`Birds.Update` on the bird mountain (0.36 to 0.55); `Sky.FogWall` with a bank near (1.1); `Sea.Update` (0.15 to 0.6); `SmallStandIns` while the view zooms; the raft's sail, lowered or not, which wants the user's eye.

## On a build

The markers are there: every Update of ours opens with `Cost.Of`; `Sky.FogWall` has its own now. The bench plays the game of **before** unless told, and its views hold their own weather, so neither the raft nor the fog could show. So:

```sh
node tools/measure/bench.mjs 2560 1440 unity/Builds/new.csv -all-new
node tools/measure/dearest.mjs unity/Builds/new.costs.txt      # the twenty dearest, and the most in one frame
```

The fog needs the seed's own weather: `-bench-own-weather`, or sail with a bank coming and read `-frame-watch 0.02`.
Markers worth adding first, each a part inside a larger line: `Boat.OnSand`, `VillagePeople.Bodies`, `Spray.Hulls`, `IslandPlantStand.Send`, `AshoreAnimals.Put`, `ChartSheet.Show`.
For Unity's own share, by the counts: 884 calls a step to push the raft's body, 1,665 a dugout; some 1,070 bone writes a frame for ten villagers; the drifting ice's colliders moved each step; 5,543 ice points sent a frame to move 450.

The bench of the plain rules: `dotnet run -c Release --project core/Experiments/EveryFrame -- [raft] [ground] [people] [fog] [sea] [hills] [plants] [cliffs] [charts] [shadow] [valley]`; with `-r linux-x64 --self-contained -p:UseMonoRuntime=true` to `dotnet publish` it runs on Mono.

## Found on the way

`ShowersTests.WithNoneAskedForTheWeather...` fails when it runs after the fog's and calms' tests, on the branch as it was too: the kept plans of one test answer another. Alone it passes.
