# Handover of `stack/three-cities-in-the-game`, 24 December 2026

Brought up to date on 25 December, when four finished pieces were joined into it (brief 447), for the PC to walk the cave next. How to walk it: [walk-the-three-cities.md](walk-the-three-cities.md); how a round is made on the PC: [three-cities-seen-on-the-pc.md](three-cities-seen-on-the-pc.md).

**Since 28 December all of it is in develop, `feature/whoever-is-there-decides` too. Where it stands now: [three-cities-on-today](three-cities-on-today/README.md).**

## Look at these first: a merge touched them

1. **The cave, its people's shade.** In a lane, where no sun comes, nobody has one; in the market at noon everybody in the light has; with a torch in the hand, whoever is near throws one.
2. **The raft on the black river.** Leave her, go home by the menu, wait half a minute (the log: `BOAT ... lies still`), save, load, go back (`floats again`): she lies where she lay.
3. **Wedged.** Push for ten seconds where one cannot move (the cave, 79.2, 12.7, 34.6): the grey closes and one stands a few metres off (`HELD fast`). It must never happen to who is only leaning on a wall, on a raft, or on a ladder.
4. **Falling, above the clouds.** Three rules meet there now: the edge, the lift and the way up's stops (`TownInWorld.Edge`), and being held fast. Step off the basket on its way, and off a stop of the way up.
5. **The way up is let go with its city** (`WAY UP let go`), and all its places stand again when one comes back; the rope stays with the host while a friend is there.
6. **Inside the cloud:** rock far off and the sky behind it end in one grey.

## What is in

- **The three cities,** each by one switch: above the clouds (with its crown, the wing of sailcloth, the rope, and the way up from the harbour), in the cave (with both ways in, the chair, and the table mountain over it), under the sea (with the third note). What one hears there, what they say, what one brings, how one hears of them.
- **Five new kinds of island,** each off without its switch: `-sleeping-hill`, `-spire-isles`, `-stem-isles`, `-cut-isles`, `-pool-isles`. Two or more together are placed by one rule (`KindsApart`): 60 km apart, none in sight of home, at least one of each, held over fifty worlds.
- **On for everybody:** haze that lies low (`-not low-haze`), the friends' final commit, and what the cities' reviews mended.
- **The PC's walk**, all three rounds (1d8e19674), and the four reviews: a city leaves nothing behind, clumsy visitors, two friends, low detail.
- **Whoever is wedged gets free** after ten seconds of trying, on foot anywhere and on decks (81e7a4bee; `-nobody-set-back` turns it off).
- **The people's shade, the raft left on the black river, the way up's towns let go** (eb74f6000).
- **`develop`** up to 2d3e5f182, release 0.0.14 with it.

## What is not in

- `feature/whoever-is-there-decides`: about friends, twelve files clashed; it needs a merge of its own.
- Birds and trees true to size (`look/1745-true-to-size`) and every cliff in flows (`look/1660-every-cliff-in-flows`): neither said READY for this one.
- **Seen in Unity:** only the city above the clouds, by the PC, in three rounds; the cave's ten eyes were looked at and not walked. The sea, the way up and the five kinds of island nobody has seen there, nor anything of what was joined on 25 December.
- The rule for the new kinds does not know a city's own isle. With a city's switch and two kinds beside it, the log says where each stands.
- The host's rope while the host is far from the city and a friend is there: two branches changed it on the same day and I joined them by reading; it compiles, and no test plays it.

## Red tests

None is red by the four merges. These were red on this branch before them, and still are:

| Test | What it says |
|---|---|
| landplan, `DoorFallTests.TheWallBesideItIsTheRingsRock` | the island's own ground stands out of the wall by the Evening Door's fall at 31 of 1167 places; 23 are allowed |
| landplan, `FallingWaterTests.TheRockIsWetWhereTheWaterFalls` | it reads numbers out of `RockColumns.hlsl` that are no longer written there as it looks for them |
| island maker, `HulkSkinTests.ALooksColourIsItsPaintingsMean` | five looks are said lighter or darker than they are painted |
| island maker, `SettlementGroundTests.NoMakerOfAVillageOrAQuarterNamesAGroundsType` | `PeakStops.cs` names two grounds |
| island maker, `PlaceListTests.APlaceIsOneLineInOneFile` | `tools/kit-bench/bench.mjs` names the Peak |
| island maker, long, `SettlementMeshesKeptTests` (7) | the villages' drawn meshes are not the ones kept |
| islands joined, `RaisedTheSameTests.SeedOnesNearIsleIsMadeTheSame` | the near isle is not the one kept |
| islands joined, `VillageWeatherTests.WithinAMinuteOfRealRain...("home 2", 18.4)` | Ramuth still stands in the rain after a minute |
| the rest, `TurnsToStoneTests.TheRowStandsUnderAWall...(90210)` | the wall behind the row is 0.2 m too low |
| tools, `turner.test.mjs`, the first | the page's turner stops at three lines of `Learnt.cs` |

`FiftyVisitorsComeFreeThroughTheCityAboveTheClouds` was red and is green, by the piece about who is wedged. Two things did it: a visitor is no longer set down inside boards or rock (the two soft places of the ladder way were that, the stand-in's fault), and six crevices of the crown are on the test's list of known places. The crevices are still there; whoever is wedged in one is set free, which 15 tests of their own hold.

**The older compiler of Windows** (Microsoft's own, under Wine) takes every sky form a build with `--mountain` has, 25 December: none, all or mixed looks, with the storm, the storm aloft and the flash in every mix. It refuses four forms of `Sky.shader` that only `--single-looks` asks for (fluff with the storm, and heaps, each also with the stars held): "X8000 ... not initialized", the same before the merges. The clouds without a mountain are the same text as before, to the letter.

## The order it should go to `develop`

1. The friends' final commit and the release's mends.
2. Haze that lies low, after one look on the PC from 25 km and from 50 km: it touches 49 shaders.
3. The three cities with the reviews, off by their switches, once the PC has walked the cave and the sea.
4. The five kinds of island, off, one at a time as each has been seen.

They lie in one branch now, so it is one merge or a cut by the branches named in its merge commits.

## The count limits to bring down

The PC wrote today's counts into `tools/work/inside-known.txt` and `browser-first.txt`, and more were raised by hand for what came after, the last on 25 December: one static in the world, for the cave whose water a raft waits for. What they were before the cities, and are now:

| | Before | Now |
|---|---|---|
| world: files over 400 lines, statics that change | 0, 159 | 1, 175 (most are faces in `World/Shared.cs`) |
| landplan: files, long methods, statics | 7, 106, 33 | 9, 117, 35 |
| city: files, statics | 15, 81 | 16, 86 |
| player: files, long methods | 3, 10 | 5, 13 |
| run in the browser: islandmaker, kit, land | 63.1, 85.1, 68.8 % | 60.1, 84.8, 67.9 % |
