# The city above the clouds: what it sounds like

What sounds, where, at which hours and how far is one plain list, `tools/peak-by-ear/sounds.json`; the walking page takes it as
`tools/walk-page/heard/peak.json`. **Nobody has listened to it yet:** it was made by numbers and pictures of sound. Only an ear can say if it is right.

To hear it: the page on the branch `pages/peak-by-ear`, with headphones. Five places, the hour under a finger, a day in six minutes, and the way up.

## The way up, four and a half minutes

| Height | Heard | What it tells |
|---|---|---|
| 0 to 50 m | water at the quay, rain, birds | the harbour, in shade |
| 50 to 950 m | drops through the wood, rain thinner, birds fewer and fewer; one's own rope | one is leaving |
| 950 to 1,540 m | the grey: the rope, a drop off the basket, nothing far | one sees one's own hands |
| 1,540 to 1,770 m | next to nothing, for some twenty seconds | the cloud is under one |
| 1,770 to 2,227 m | wind, then a call from above, the town's water falling past, then gutters, voices, the brake | somebody lives here |

## The town

| What | Where | When | What it tells a player |
|---|---|---|---|
| Gutters, each its own run | the street, the homes, the tubs | from before six until late | water, and so the way along the street in cloud |
| Boards that answer hollow | wherever there is nothing under them | as somebody steps | do not lean here |
| Ropes and boards that work | houses, bridges, the Lip | more in wind | how hard it blows before one steps out |
| Nets that hum | the ridge, the pinnacles | with the day's wind | which way is up |
| Big kites' lines | by the kites | 9 to 19:50 | the wind can be trusted, or not |
| A carrier's call and its answer | the corners of the ways | 6 to 21 | somebody comes: wait |
| The barrel fills, a chock, the brake | the lift's head | 6 to 20:30 | the higher the water's note, the sooner the basket goes |
| Goats' feet, a loom, children, the market | the ledges, the deck | by the hour | where people live |
| Thunder from under the floor | far below | 18 to 3 | tomorrow's weather, for others |
| The harbour's bell | far below | a still morning, about 6 to 7:30 | the harbour is there after all |

**What is not heard in the town:** the sea, insects, birds; bells on goats; anything that rings in the wind.

**The night stops** in this order: the children, the loom, the market, the kites, the barrel, the carriers, the goats, the last voice, the runnels, the street's gutter, the
tubs after midnight. Then ropes, drops and the storm, and from about half past three no storm either.

## The wind is the shape's

`Sound/WindByShape.cs` reads how far it is to anything solid round one and gives the wind's share there. Nothing is set by hand for a place. On the rough shape, in an evening
wind: behind the homes least, then the plank street, the Lip, and most on the bridge between the pinnacles. By day it comes up out of the void; at night it runs down off
the mountain, and the plank street lies in the lee.

## For whoever builds the place

1. **The hanging side is laid already:** `tools/walk-page/heard/peak-hanging.json` and its page files, at that quarter's own points
   (`tools/peak-by-ear/spots-hanging.json`). Merge, and the walking page plays it; wind and hollow boards are read from the drawn triangles (`page/wind.js`).
   Tried on that quarter as of f295e8b66, a share of the open wind in the evening: the hung row 0.08, the plank street 0.11, the market 0.50, the Lip 0.78, the reader's bridge 0.92.
2. **When things move, or for the crown:** copy a spots file, give each name your points and your own `key`, `rises` (what to add to the list's heights, which count from
   2,200 m) and `from` (the hour, and the bearing the wind comes from), then `node tools/peak-by-ear/lay.mjs <file>`. A name you leave out is silent, and said.
3. **The clips:** `python3 tools/sound/peak.py fetch <recordings>`, `python3 tools/sound/peak.py make <recordings> <wavs>`, then
   `node tools/walk-page/hear.mjs <wavs> <key>`. Python needs numpy, scipy and soundfile.
4. **To check:** `node tools/peak-by-ear/make.mjs`, `node tools/peak-by-ear/listen.mjs <folder> street:17:20 way` hears it with no ears, `node --test tools/peak-by-ear/peak.test.mjs`.

## Where the sounds come from

Recordings from the Radio Aporee sound map on archive.org, each marked public domain by whoever made it: named in `docs/research/sound/peak.json`. The market, voices,
children, solid boards and the harbour's water are the cap town's own clips. From numbers alone: hollow steps, hooves, calls, the barrel and brake, the kite's line, the drop's breath, the bell.

## What is weakest

1. The carriers' calls are a made voice, and may sound like one.
2. The listening page stands on fifteen boxes, not on the quarter as built, and there no house dulls what is behind it.
3. In the game (`Resources/TownSound/peak-hanging.json`, laid by `tools/sound/in-play/lay.mjs`) the wind is worked out from what is solid there (`TownInEarshot`); no Unity has played it: `../../studies/414-the-cities-heard/README.md`.
4. The crown (2,450 m and up) has no sounds of its own yet but the nets.
