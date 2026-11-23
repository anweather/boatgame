# The ship in heavy weather (B277)

Measured in the core on B273's branch (the ship as she is now: 28 m, 143 t, three square sails, oars), with
`node tools/sailing.mjs weather`. Every line is in `weather.txt` beside this page. Nothing about her was changed.

The seas: a 1 m swell with no wind; the fresh sea (wind level 2, about 2 m); a gale's sea (level 4, about 4 m); a
great storm's sea (level 5.5, about 10 m). Each run is three minutes after one to settle.

## How she rolls

- Heeled and let go in still water she rolls over and back every **5.2 s**. From 10 degrees half the heel is gone
  after 8 s (the swings 7.9, 5.7, 4.8, 3.7 ...); from 30 degrees after 6 s (19.6, 11.7, 9.4, 7.0 ...).
- She is a fairly easy, slow roller (metacentric height 0.62 m).
- Heeled in still water, the water meets the lowest oar port's sill at about **13 degrees**, the main deck's edge
  at about **33**, the top of her side at about **40**.

## Roll and pitch at sea (degrees: usual / greatest)

| Sea | Lying still, sea abeam | Lying still, sea ahead | Rowed, sea abeam | Under all sail, across the wind | Under all sail, running |
|---|---|---|---|---|---|
| 1 m swell | roll 2 / 4, pitch 0.5 / 1 | roll 1 / 3, pitch 1 / 2 | roll 2 / 4 | roll 2 / 4 | roll 0 / 1, pitch 1 / 3 |
| fresh | roll 4 / 11, pitch 3 / 7 | roll 3 / 8, pitch 2 / 7 | roll 5 / 13 | roll 8 / 22, pitch 3 / 8 | roll 3 / 8, pitch 3 / 5 |
| gale | roll 11 / 35, pitch 4 / 14 | roll 11 / 39, pitch 4 / 14 | roll 12 / 37 | **goes over** | roll 12 / 37, at 22 knots |
| great storm | roll 13 / 39, pitch 4 / 13 | roll 13 / 33, pitch 4 / 13 | roll 12 / 37 | **goes over** (on any wind) | **goes over** |

Lying still or rowed she lives through a great storm: she rolls to about 39 degrees and takes 0 to 3% water.

## Under sail

- Her sails push only along her line (the user's "sails only for speed"), so they **do not heel her**: across a
  fresh wind she leans 0.4 to 1.1 degrees, in a gale under one sail 3 to 4. A real square-rigger leans well over.
- Nothing slows her in a strong wind: under all sail she makes **20 to 44 knots** in a strong wind or a gale (ships of
  her kind made about 10 to 12: from history, not measured here).
- What sinks her under sail is that speed in a big sea. All three sails set, across the wind:

| Wind | What happens |
|---|---|
| fresh (2) | rolls to 22, fine |
| 2.5 | rolls to 31, fine |
| strong (3) | rail under within seconds, rolls to 45; no water kept |
| 3.5 | water in her after 92 s, **over after 121 s** |
| gale (4) | over after about 3 minutes across, 74 s broad; running she lives at 32 knots |
| storm (5) | over within 5 to 9 s on every wind |

  One sail only (a reef) lives across a gale (rolls to 44); she goes over under one sail at storm force.

## What goes wrong first, and the sign a player would see

1. **The lee oar ports go under** (the first sign, in any sea of about 1.5 m and more): in the fresh sea 3 to 14%
   of the time lying still, 42% under sail across the wind; in a gale about half the time. Water does not come in
   through them yet: the ports are open in her plan, but the water model only lets water in over her side.
2. **She leans past 20 degrees** (a few seconds into a strong wind under sail).
3. **The rail goes under and water comes aboard** (a strong wind and more, under sail).
4. **She goes over** (under sail at 3.5 and more across, 4 and more broad, 5 on every wind).

## What a walker feels, against the raft (lying still, the sea abeam)

| Sea | The deck tilts at most (ship / raft) | Moves under the feet at most (m/s) | Lurches at most |
|---|---|---|---|
| 1 m swell | 3.6 / 5.7 degrees | 0.8 / 0.6 | 0.1 / 0.2 g |
| fresh | 11 / 25 degrees | wheel 3.0, bow 4.3, crow's nest 3.7 / 1.9 | 0.8 to 0.9 / 0.9 g |
| gale | 35 / 28 degrees | wheel 5.3, bow 6.6, crow's nest 7.0 / 2.9 | 1.2 to 1.4 / 0.9 g |

In a gale the lurch passes 1 g: a walker's feet would leave her deck for a moment, at the bow most.

## Choices

1. **Her roll.** She rolls slowly (5.2 s) and deep (to 35 to 39 degrees lying in a gale or a great storm). Keep it,
   or make her stiffer (more ballast or a deeper hull: a quicker, shallower roll, harder on the feet).
2. **Sails in a strong wind.** Either let her sails lean her as real ones do (the lean is the warning, and she sails
   slower across the wind), or keep "sails only for speed" and make reefing the warning: past a strong wind she
   must carry one sail, or a reef, or she goes over. Either way her top speed wants a limit near 12 knots.
3. **The oar ports.** They are the first thing the sea reaches. Lids that a player closes in a sea, or water in
   through open ports as the danger (with the ports awash as its sign).
4. **What a great storm costs.** Now: under any sail she is lost in seconds; with sails down she lives, rolling to
   39 degrees. Keep that (strike the sails or lose her), or soften it.
