# The great storm over home, and the village after it (S10, #1630)

Behind `-storm-over-home` (with `-home-village-made`), and in `-all-new`. The rules of what falls are S06's (`HomeVillageRuin`); this is what one sees and does.

See first: `the-morning-walk.mp4` (14 seconds, from the spring to the first canoe), then `was-and-is.jpg` (six places at seven in the morning, before and after),
`the-people.jpg`, `the-night.jpg` (three flashes from the hill's crest, the dark between, all of them in the lee, and after the eye), `was-and-is-2.jpg`.
All drawn by the kit bench, not by the game.

## In play

The Debug page has three rows: "The great storm: its signs begin", "strikes in 5 minutes", "the morning after". Or from the command line, `-storm-over-home 5` (minutes
before it strikes; under 0, after).

| When | What one sees |
|---|---|
| The days before | A long swell with no wind, high cloud, home's birds gone; the fire kept small. The day before, from half past three in the morning, the hour every storm has: the gong, the sail over the flame tree, the boats hauled and turned over, the shutters; by the middle of the afternoon all is barred, they sit before their doors, and household by household they go up the hill (one evening, not two: the user's brief of 2026-12-23). |
| That evening | Everybody goes home for what they can carry and up into the lee of the hill. All twenty-four can be counted there. |
| The storm (22 minutes) | It is in the dark, its eye at midnight. Houses go one by one, each at its own second. Whoever stays below is leaned on, thrown down, and at the third fall, or knee deep in the sea, wakes under the hill. |
| First light | They come down. Each stands a moment before the house; the cook goes straight to the fire. |

## The rule, in ten lines

1. Which house stands is S06's: the wind's load on it against its make. Here only how it is broken.
2. Every part of a house asks once: which way it faces, how high it is, and the house's own seed. No roll.
3. Thatch goes first, from the weather side and the ridge down; then rafters and wall mats; last the posts snap or lean.
4. The first wind and the wind back after the eye each take from their own side.
5. Nothing gone in the eye is there again in the morning.
6. What was taken is counted, and only that lies about: every piece found knows its house.
7. The first wind carries inland, the second to the sea: thatch far, mats less, rafters a little, posts hardly.
8. The sea takes what lies under its reach (2.2 m) and leaves a line of thatch along its highest edge.
9. A thing lies at the nearest place to where the wind left it that it fits whole: on the ground, through nothing.
10. Stones stay where they were: the fire's, the ways', the houses' footings, the hopping stones.

## Counts (seed 1; the village's houses and what stands between them)

| | Parts | Triangles | Looks drawn (a mesh a look, a house at a time) |
|---|---|---|---|
| Before | 1,278 | 929,116 | 529 |
| In the eye | 690 | 630,058 | 416 |
| The morning | 636 | 632,706 | 361 |

489 torn things lie about. The village after the storm takes about 2.4 s to lay, on a worker.

## Two players

The storm's times are the pace's, already saved and sent. The host sends the village's own line of text every 5 s from the moment it strikes, and it goes in the save
(`ruin`, no line at all while no storm has come). Everything else is worked out from that line and the clock.

## Not proved, not built

- Nothing here has been seen in the running game: no Unity on the machine. The frame time, the moment the houses change, the wind on the feet and two real machines wait for one.
- When the storm's houses take over from the village's merged ones the merged meshes are built again at once: look for a hitch the day before it strikes.
- A test walks a body from the dock to the fire and to every door, not about the rooms of what still stands.
- The dock's deck is drawn open, but a body still stands on its old, whole planks.
- Guests from the other towns and the evening's singers have no part in the storm. It has no sounds of its own.
- The smokehouse, the new mast and the village's own switches stand as they did.
- In `the-night.jpg` the last picture has a white shine on the wet grass near the eye: the bench's.
- No new material and nothing laid in the scene.

Taken again: `node make-views.mjs`, then `node tools/kit-bench/scenes.mjs docs/design/studies/after-the-storm/views.json <folder> --fine 1` with
`BENCH_PEOPLE=$PWD/unity/Assets/Boat/People/Whole`; views 24 and 25 with `BENCH_STORM=200` and `840`; the film: `node film.mjs <folder> 6 14`.
