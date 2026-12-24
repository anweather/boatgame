# Nights one can play in (#1632, #1709)

**Not solved yet: a clear night with the moon down is still too dark on deck.** Two strangers saw the twelve pictures after; both called 10 (the first crossing) and 32 (the night wind home) too dark to play in.
Picture 10 was moonlit before: the young moon the brief asks for has set by then. Beginning the moon two days later (6.5) lights that crossing, and brings the first dark night to minute 45 and not 59:
[first-crossing-by-moon.jpg](first-crossing-by-moon.jpg). **Taken: 6.5** (the curator, 2026-12-24); it was built at 4.5, and the tables and pictures below are of 4.5. It is one number, `MoonStart.NewGame`.

## How much is night

![the strips](strip.png)

A pair's play, by the game's own clock, moon and weather. Night is the sun 7 degrees or more under; "no moon" is no moon that lights. Per cent of play:

| | night, first 100 min | of it no moon | night, 8 h | of it no moon | first night with no moon, minute (worlds 1 to 4) |
|---|---|---|---|---|---|
| world 1, as it was | 37 | 25 | 38 | 20 | 27 |
| world 1, the moon's new start | 37 | 13 | 38 | 19 | 59 |
| world 1, and shorter nights | 29 | 10 | 30 | 16 | 59 |
| worlds 1 to 4, as it was | 39 | 21 | 39 | 22 | 27, 40, 37, 28 |
| worlds 1 to 4, the moon's new start | 39 | 19 | 39 | 20 | 59, 72, 81, 67 |
| worlds 1 to 4, and shorter nights | 32 | 16 | 31 | 16 | 59, 73, 81, 67 |

Dusk and dawn are another 11 to 13. The glow and the lamp change how a night looks, not how much of it there is.

- **Two hours and a half cannot be had with a month of eight days:** 8 days are 160 minutes of the clock, and the clock runs quicker under sail. The first moonless night is the seventh, 2 h 11 min of the clock on, an hour or so of play.
- **The first study's hours were the even sun's.** The normal game has the slow sun: pictures 20, 34 and 39 are dusk, not night. Before and after here are at the true hours.
- The crews are the voyage program's (`stack/1223-story-whole`), kept in [crew/](crew/) at every half minute.

## What goes on by itself

1. **The moon at the start** (`MoonStart`, `-moon-start`): one of the world's settings. A save keeps its own; one from before has 0, the moon it had.
2. **A covered night glows** (`NightClouds`): twice as much with the moon behind the cloud. With no moon, the darkest there is; in half a minute the eye is used to it and sees 1.7 times as much, and a fire takes that away.
   The game had no slow getting used to the dark, `FireDim` is at once; this is new, and only under cloud. A clear moonless night is as the user chose. Picture 37 is what it does.
3. **A lamp the first evening** (`RaftEarned.AtHome`): the old woman at home who counts who is out at night has one of the flame tree's lamps hung on the raft, the first time the crew is ashore there with the lamps lit.
   Asked, she says: "That lamp on your pole is ours: I count you at night, and a dark raft counts as none." World 1's pair has it at minute 17. Until now only people elsewhere gave one. It needs `-raft-made` and `-trade`, both in the normal game.
   The torches were there already: two on the dock's head and four by the fire. **The lamp is not drawn in pictures 18 and 32**, where it would hang.

The glow is on whether or not `-dark-nights` is. The after pictures from the raft and the beach have `-dark-nights`; the ashore ones (20, 21, 37) do not, for that bench has no such switch.

## For the user to choose: `-short-nights`, off

The deep night goes 1.6 times as fast as the deep day: six minutes of twenty dark in place of 7.6, dusk and dawn as long. ("Nearly twice" would be under six.) A new game then wakes a little later in the morning.
One function of the clock does it (`SlowSun`). Three places worked out an hour by themselves and are mended: the dawn fogs, the stop at first light, the great storm's hour. With it on by default the sky's, the world's, the crossing's
and the legends' tests fail in the same places as with the slow sun alone. The birds and dinosaurs keep some hours by the even clock and are up to an hour off.

**Show the user these two:** [strip.png](strip.png) for the nights' length, [first-crossing-by-moon.jpg](first-crossing-by-moon.jpg) for the moon. One minute drawn both ways does not show a shorter night.

## The pictures

Before left, after right, in [pictures/](pictures/). Better: 08, 18, 21, 37. The same, being dusk or dawn: 11, 12, 20, 34, 39. **Darker: 09, 10, 32.**

The strangers (agents, not people; one said it had the project's notes loaded):

- Where am I going? Yes at 08, 12, 20, 21, 39; barely at 09, 10, 34, 37; no at 18 and 32: open sea, and the sail before it.
- "I'd be turning up my monitor or quitting." "Light the people and the deck (a lantern), and give the open sea something to aim at."
- Would you go on? Both yes, for the smoke, the village and the sunsets, one of them "probably for a session".

## Not proved

Nothing was seen in Unity: not the getting used to the dark, nor how soon the reflection follows it, nor the lamp hung in play. It compiles there. The golden views at night will move under cloud.
The life, city and most of the island maker's tests were not run to the end.

## Again

`dotnet run -c Release --project core/Experiments/NightsCounted -- <crew> <out.json> 1,2,3,4 before:0:1 moon:4.5:1 short:4.5:1.6`, then `python3 strip.py strip.png <out.json>`. Pictures: `../first-three-hours/draw.mjs` with `--hours` and
`--dark-nights`, and `BENCH_MOON_START`, `BENCH_CLOUD_GLOW` (`tools/sea-bench/README.md`).
