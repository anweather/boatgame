# D04. The second island: split into specs

**Size:** S · **Milestone:** M2 · **Needs:** D03 (decided)

## Goal

The user, 2026-11-18 (D03): after the home island's places, a second island 6 km off with tall timber
and resin for a bigger canoe, and an older shrine with the song's first verse carved in pictures.

## Build

1. The curator splits this into short specs (a split node): the island itself (its place by the seed,
   its look from far off), timber and resin to gather and carry home, the village building the canoe,
   the old shrine and its carving. Shared parts normalized (carrying, the village's jobs).

## Done when

- The specs in `docs/backlog/`, each under 6 "Done when" lines, in `tasks.json` with their needs.

## The design (the curator, 2026-11-19)

The user: "make sure it's unique when compared to the first two." The home island is a low green hill
(27 m) of palms and grass inside a reef, with the village; the wreck island a small bank of white sand.
The second is **the forest island**, their opposite in every way you see from the sea and feel ashore:

| | Home island | Wreck island | Forest island |
|---|---|---|---|
| Size, height | 240 m round, 27 m | 90 m, a metre or two | about 900 by 500 m, 150 m peak |
| From the sea | bright green, sand, smoke | a white bar | dark, nearly black-green, grey cliffs, a white waterfall, its own cloud cap |
| The shore | white sand inside a reef | white sand all round | sheer cliffs on the weather side; one cove of black sand on the lee |
| Ashore | grass, palms, the path to the shrine | sand, a few palms | dim tall forest, moss, fern, wet dark rock, mist, a stream |
| Who lives there | the village | nobody | nobody: seabirds on the cliffs |
| What it is for | home | the start | timber and resin for the canoe, the old shrine |

## The split

- **B147** its place and shape (plain C#): 6 km off on a reach both ways, the middle out of sight of land.
- **B148** seen from far off: a dark peak under its own cloud cap, birds flying home to it at dusk.
- **B149** its ground: black sand, dark rock, moss and fern, wet.
- **B150** the tall forest: straight timber trees, resin trees, windfalls.
- **B151** the waterfall and the stream, seen and heard from the sea.
- **B152** timber and resin to gather and bring home (two lift a log, tow it behind the raft).
- **B153** the village builds the canoe from what is brought.
- **B154** the old shrine by the waterfall, the song's first verse carved in pictures.
- **B155** the crossing works both ways and has teleports.

Shared parts: carrying (B152 uses the loose things and the lashing there are); the village's jobs
(B153 is the village working while you sail, D6).

## Decided (the user, 2026-11-19): keep it tall

By the curve of the world a 150 m peak stays above the horizon to about 48 km, so a 6 km crossing is never out
of sight of land in clear air (found by B147). The user: "Keep it tall." In clear air the island is a beacon all
the way; the middle goes out of sight by weather: haze, rain squalls, a fog bank rolling in (B111), night. Then the
cloud cap and the swell are what a crew steers by. This replaces D03's "a middle out of sight of land" as a
matter of distance.
