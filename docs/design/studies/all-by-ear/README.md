# One sound out of seven

Seven makers each made a part of the sound (`-ears`, off by default, in `-all-new`). Here they are joined and heard as one, with no Unity.
**Nobody has heard it. Who made it cannot hear.** `hear.json` lists ten places of 40 seconds, today beside new, equally loud (-23 LUFS), and
the three ways a person may murmur. The night and the storm are as loud as each other there; in the game they lie 30 dB apart.

## What one hears at each place

First, second and third are worked out by sums (`tools/sound/voyage.py`): what stands clear of the rest. The machine is brief 221's listener,
told nothing; it takes today's game for pink noise at 14 of these 15 places.

| Place | First, second, third now | Would a person there say so? | The machine says, today -> now |
|---|---|---|---|
| Waking on the cay | a wave, one's feet in sand, terns | yes | pink noise -> waves, surf |
| Building the raft | the surf, one's feet, a log | the log should lead when it falls; it does the first time | pink noise -> speech, footsteps |
| Casting off | the oars, water at the logs, the beach falling behind | yes; the sail going up is only hands on a rope | pink noise -> a boat |
| The crossing | water along the raft, the wind, the sea | yes | pink noise -> a boat, the ocean |
| A reef | the hull, the wind, then the surf as one passes | the surf should lead at its nearest and comes second | pink noise -> a boat, the ocean |
| The hill, a gust | leaves, one's feet in them, birds | yes | pink noise -> birds |
| Home at dusk | the fire, talk and laughter, the song | people should lead, and do while they speak | pink noise -> speech |
| A hut in the rain | rain on thatch, a voice, thunder far off | yes | speech, noise -> rain |
| A still night at anchor | quiet water, a lap at a log, a lashing | yes; the far shore is all but gone | pink noise -> a boat |
| Below deck | water past the planks, the frames, the hold's echo | yes | pink noise -> the ocean, a boat |
| The great storm | the wind, thunder, rain | yes | pink noise -> thunder |
| A great town's market, noon | the crowd, one's feet, whoever speaks to you | yes; hardly any people of the game's own are there | pink noise -> speech |
| Its lane at night | one's feet and their echo, the inn, crickets | yes | pink noise -> speech, a crowd |
| Up from the beach to the hill | one's feet, the surf, the village as one passes | yes | pink noise -> speech, footsteps |
| Under the Evening Door | surf on rock, the logs, the oars | yes | pink noise -> the ocean |

Asked instead which of our own words each lies nearest, it still says "a jet engine" of the beach at dawn (waves on a beach second), "bubbles in a fish
tank" of the hold and "an air conditioner" of the storm; for wind it is known to be wrong (`docs/research/sound/ears.md`), for the other two it may be right.

## The numbers beside the bars

| Asked | Now | Today |
|---|---|---|
| no place taken for noise or a machine | none of 15 | 14 of 15 |
| still night to great storm, 27 dB or more | 29 dB (-48 to -19 LUFS) | 8 dB |
| at home the fire over the surf | 1.3 dB over | 11 dB under (the voyage's measure) |
| nothing over full | highest -1.5 dB; the ceiling gives way by 3 dB, in the storm only | 9 dB over |
| a hall 8 to 10 dB down | 10.0 | 0.8 |
| sound held at once, 80 MB | 78.7 at the very most | |
| in the build, 25 MB | 18.2 | |
| no pitch over 2 kHz that stands out for more than a third of the time | none in any place | |
| what one is doing heard first or second | 17 of 23 | 11 of 23 |

## Make it again

`node tools/sound/voyage.mjs today ears`, then `node tools/sound/voyage.mjs page`. What should be heard first, and why: `first-heard.json`.
