# A dozen small faults that need no Unity (brief 532)

29 to 30 December 2026, branch `bugfix/small-faults-in-the-core`, from `origin/develop` at 341d2ced4. No Unity was here: nothing below was seen in the game.

## Where each stands

| Issue | What a player met | Now | Held by |
|---|---|---|---|
| #1681 | three homes of the stilt city one could not get into | gone already: 904f420e9, 23 December | `TownsWalkedTests.APersonWalksAllOfTheStiltCity` |
| #1683 | two ladders on the sleeping giant that stop half way | gone already: da6fa7b46, 23 December | `TownsWalkedTests.APersonWalksAllOfTheSleepingGiantAndItsRoute` |
| #1682 | no climbing to the watch of the lashed ships | gone already: da6fa7b46 | `TownsWalkedTests.APersonWalksAllOfTheLashedShipsAndTheirRoute` |
| #1721 | wind hardly dries ship and village | **mended** | `PatchWeatherTests` |
| #1797 | home's village in other worlds | **mended**, four things left (below) | `HomeVillageOtherWorldsTests` |
| #1646 | the canoe shed over the water | gone already: none of 200 worlds; held now | the same |
| #1691 | ground not worn at three landings, soot round two fires | gone already: 273b5279d; its marks are out and a stricter test is in | `TroddenPlacesTests` |
| #1720 | the valley isle nearly a square | **made, behind `-valley-coast`, off** | `IsleFileCoastTests` |
| #1755 | three faults of light | one gone already, two need Unity (below) | `SunsDiscTests.OnlyTheSkyboxDrawsTheSunSoNoHazePaintsItOnACloud` |
| #1754 | three holes by the Evening Door | gone already: 859458f57 | `DoorWholeTests` |
| #1741 | a friend's hand off the sheet as the boom swings | **mended** in plain code, the two-player run not run | `GripsTests` |
| #1796 | the meteor's code not made ready | **mended**; whether it was a stop one sees is not measured | `MeteorInPlayTests` |
| #1805 | arms, fly and hut red with everything new on | **the hut's check mended**; arms and fly need the Editor | `EarPlaceTests` |
| 521's three red tests | | **one mended**; two are the old city planner's and stay red | `TownKeptTests` |

The towns' walks (all ten towns) and the Door's test were run again on today's develop, not only read.

## Wind dries again

Ship, village and the village's wet ground were handed the wind as a share from 0 to 1, where the rule reads metres a second: a gale dried like a breath. Now the wind can only be handed in as the sea's own vector. At night in 10 m/s, against a calm: a soaked deck 60 minutes (198), a sail 14 (46), a hut's wall 43 (143). Things also burn a little sooner after rain in a wind, as the rule meant.

## Home's village in other worlds

![The canoe shed and the old folk's hut in worlds 4 and 30](home-village-other-worlds.jpg)

Counted over worlds 1 to 200 with the new village on:

| | before | now |
|---|--:|--:|
| shed on ground that falls more than 1.5 m | 29 | 0 |
| shed on a way | 6 | 0 |
| shed between the fire and the dock | 12 | 0 |
| the old folk's hut on a stone face over 1.5 m high (8.0 m the worst) | 90 | 0 |
| a boat or a net rack in a house | 40 | 1 |

- What stands well where it was drawn is not touched; the rest goes to the nearest good place one can walk to dry.
- No plant grows through a boat or a rack (worlds 4, 13 and 30 raised whole, with home's own woods and without).
- **World 1 is the same to the bit.** That keeps a fault nobody had named: two bushes and a creeper grow through the hull of its own outrigger canoe. One line lets them go (`HomeVillageLaid.PlantedAsItWas`).
- The old village (the new one switched off) is as it was, whole.

## The valley isle

![The valley isle before and with -valley-coast](valley-isle-before-after.jpg)

Its three straight shores went in and out by 75 to 99 m; now by 174 to 321 m, with rounded corners. The valley, its five places, streams and landing are the file's own, cell for cell. It is off because the shore itself moves and nobody has seen it: two players must have it alike, and the isle's fires and wet ground of an old save do not carry over when it is switched.

## The meteor

Unity's Mono does nothing for the call the code relied on. In .NET the first cast compiled 203 methods at sea and 243 on a boat, in the middle of play; now 1 and none, because one cast of each kind is played through out of sight first.

## The town in the caps

Its file was 63.6 MB of 60 allowed. Shapes are now written tighter with nothing lost: 59.7 MB, read in about the same time. **Every kept file of a town, the cave city, its two ways and the city under the sea must be made again** (new format numbers; an old one is refused, not misread). It is 0.3 MB under the line, so the next house added there will cross it.

## To look at in Unity

1. **#1755, dark dashes on rock:** the city above the clouds, the ladder way, half past four, sun low along the rock. Not touched. A lead from the shader, not proved: `Land/Shaders/BrokenCliff.shader`, `facing`, ends in `saturate(dot(n, light) * 6 + 0.3)`, so rock turned just past the sun still takes three tenths of its light, and the shade map flickers there. Try `+ 0.0`: if the dashes go, that is it.
2. **#1755, a cloud beside a high sun:** 13 o'clock, a cloud near the sun, full size. The clouds were worked on twice since (14274fec6 and the skies of #1814); ask a stranger whether the edge still looks cut out.
3. **#1755, the sun's pale disc before a pillar** in the cloud on the way up: should be gone since b64702007; one glance.
4. **#1741:** `node tools/make/net.mjs <folder> 160 local hands --game -all-new`: the sheet's line under 0.08 m, several runs, since it failed only now and then. Watch that the friend's body does not twitch.
5. **#1805:** open the Editor with `-all-new`, run `node tools/check/guards/arms.mjs`, `fly.mjs`, `hut.mjs`. The arms' check now says what the hand would take if it refuses to begin. The flight has not been run since its menu presses were mended (#1806).
6. **#1796:** the frame of the first cast, on the PC and the Mac, and `METEOR rules read and one cast of each kind played through` in the log.
7. **#1721:** the ship and a hut after rain, in a fresh wind.
8. **#1720:** `-valley-coast`: sail round it, look down from its hill, walk the beaches in the north-east and south, where the ground is stretched most.
9. **#1797:** worlds 13 and 30 again, from the Mac's own places.

## Not right yet

- **Two tests stay red**, both the old city planner's, which gets no more mending (#1794): `FewStreetsSeeNoLandmark...` (cliff, world 1: 18 in 100 looks see no landmark, 15 allowed) and `TonosMarketTerraces...` (78 in 100 of the lanes have a house beside them, 80 asked). They go with the planner, or their limits do; that is the curator's to say.
- **#1797, left:** in world 112 a canoe and a rack still reach a house; in world 103 the shed is 73 m from the fire; a drying rack and a coconut grater still find no room in many worlds; ferns through the net-mender's wall in world 13 were not looked into. Two players, storms and later days in those worlds were not tried.
- **#1741:** a plain model of the swing gave 0.10 m before the mend, not the 0.17 the Mac measured.

## Found on the way

- `town-keep cap-landing` writes its file and then falls over (`kit.gillskin` is in no dictionary, `CapLandingDrawn.Bodied`), on develop as here.
- `TheStepCostsLittleForTheShipsReckonedTwentyThousandPatches` is red when other tests run beside it and green alone.
- Four of the tools' tests are red here; three name only files this branch never touched (paths that are gone, and `Learnt.cs` in the walk code's turner), and the fourth (`guard-wrapped`) passed when run by itself.

## Checks

Every core test project's plain tests were run, a part at a time. Red: the timing test above, and `NoGroundDrawnOverTheSea...` (bone) and `TheRowStandsUnderAWall...(90210)`, both mended on brief 521's branch. Of the long tests only some were run: fire and wet on the boats and the patches, home raised in worlds 1 to 20 (the same as before), the cap town's file and the two old planner's. `node tools/work/lint.mjs`: no errors. `node tools/check/unity-compile.mjs`: all 79 assemblies compile. No shader was touched. Not run: the Editor's tests, two players, a build.
