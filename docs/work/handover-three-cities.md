# Handover of `stack/three-cities-in-the-game`, 24 December 2026

The last READY before the slower week. How to walk it: [walk-the-three-cities.md](walk-the-three-cities.md).

## What is in

- **The three cities,** each by one switch: above the clouds (with its crown, the wing of sailcloth, the rope, and the way up from the harbour), in the cave (with both ways in, the chair, and the table mountain over it), under the sea (with the third note). What one hears there, what they say, what one brings, how one hears of them.
- **Five new kinds of island,** each off without its switch: `-sleeping-hill`, `-spire-isles`, `-stem-isles`, `-cut-isles`, `-pool-isles`. Two or more together are placed by one rule (`KindsApart`): 60 km apart, none in sight of home, at least one of each, held over fifty worlds.
- **On for everybody:** haze that lies low (`-not low-haze`), the friends' final commit, and what the cities' reviews mended.
- **The PC's walk** up to f6360524d, and the four reviews: a city leaves nothing behind, clumsy visitors, two friends, low detail.

## What is not in

- `feature/whoever-is-there-decides`: about friends, twelve files clashed; it needs a merge of its own.
- Birds and trees true to size (`look/1745-true-to-size`) and every cliff in flows (`look/1660-every-cliff-in-flows`): neither said READY for this one.
- **Seen in Unity:** only the city above the clouds, by the PC, and not since its last merges. The cave, the sea, the way up and the five kinds of island nobody has seen there.
- The rule for the new kinds does not know a city's own isle. With a city's switch and two kinds beside it, the log says where each stands.
- **One test is red:** `FiftyVisitorsComeFreeThroughTheCityAboveTheClouds`. It was red on its own branch too (fe877a20b), at the same places: a crevice in the crown at 146.5, 101.4, 131.4, and the ladder way at 130, 103.4, 123 and 136, 79, 107, where the body sinks into boards or rock. [The visitors' list](../design/studies/a-thousand-visitors/README.md) names them, and says the last may be the stand-in's own fault: try them in Unity.
- The host's rope while the host is far from the city and a friend is there: two branches changed it on the same day and I joined them by reading; it compiles, and no test plays it.

## The order it should go to `develop`

1. The friends' final commit and the release's mends.
2. Haze that lies low, after one look on the PC from 25 km and from 50 km: it touches 49 shaders.
3. The three cities with the reviews, off by their switches, once the PC has walked the cave and the sea.
4. The five kinds of island, off, one at a time as each has been seen.

They lie in one branch now, so it is one merge or a cut by the branches named in its merge commits.

## The count limits to bring down

The PC wrote today's counts into `tools/work/inside-known.txt` and `browser-first.txt`, and I raised three more for what came after. What they were before the cities, and are now:

| | Before | Now |
|---|---|---|
| world: files over 400 lines, statics that change | 0, 159 | 1, 174 (most are faces in `World/Shared.cs`) |
| landplan: files, long methods, statics | 7, 106, 33 | 9, 117, 35 |
| city: files, statics | 15, 81 | 16, 86 |
| player: files, long methods | 3, 10 | 5, 13 |
| run in the browser: islandmaker, kit, land | 63.1, 85.1, 68.8 % | 60.1, 84.8, 67.9 % |
