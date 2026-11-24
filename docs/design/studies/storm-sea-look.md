# The storm sea's look: the user's references, a plan, and a bench to try it without Unity

Written 2026-11-19 by an Opus session for the curator. Nothing here is built in the game yet; the bench and
this study live on the local branch `claude/storm-sea-bench` (worktree `C:\Users\Andrew\Development\boatgame-seabench`,
not pushed, not merged). Merging it is the curator's call.

## The references

The user's six pictures of storm seas, kept on this PC only (git-ignored, not ours to publish):
`C:\Users\Andrew\Development\boatgame-seabench\tools\sealook\refs\`

1. `1-lightning-crests.jpg`: big storm seas at night under lightning, teal light through the crests.
2. `2-cliff-impact.jpg`: a wave bursting on a cliff, a tower of spray and mist.
3. `3-whirlpool-ships.webp`, 4. `4-whirlpool-fleet.webp`: ships round a whirlpool, foam in spirals.
5. `5-spray-silhouette.jpg`: a boat dark against a wall of spray.
6. `6-wall-wave.jpg`: a wall of water, a boat climbing it.

The user's ask (2026-11-19): "how close can we get to these with the systems we have", and a plan for what
would need to change.

## Where the game stood (before today's sky work)

- Height is not the problem: a great storm already made 6.7 to 7.9 m significant height (B107), single crests
  12 to 15 m. The user has since asked for 10 m (B141).
- Why it looks tame:
  1. The main storm waves are 140 to 220 m long, so even 8 m reads as rolling hills; crest sharpness is capped
     at 4 times.
  2. The sea is lumpy, not lined up: the wave bank spreads over 16 ways, so crests run short.
  3. Water cannot curl or fold: one height a place, crests only pinched.
  4. Spray is small specks (two particle systems of 5,000); no big soft clouds or mist.
  5. No light through thin crests (the teal glow of pictures 1 and 2). Now B144.
  6. The rain murk greyed everything and the horizon was a bright band. Done today: B123, B127, B139, B137.
  7. Foam (B124, B136) is good.
- Not built at all: whirlpools (3, 4), rogue waves (6), waves on cliffs (2).

## The plan, cheapest and biggest first

**Phase 1, tune the storm sea we have (looks only; picture 1).** Narrow the spread of ways in strong winds so
crests line up into ridges; steeper storm waves, more sharpening above wind level 4; waves in sets; light through
thin crests (B144) and a near flash lighting wave faces; a storm colour grade in URP (contrast, a cold teal tone,
a slight vignette, optional grain); thin the murk near the boat so near crests show their shape.

**Phase 2, water in the air (looks only; 1, 2, 5).** Big soft spray clouds lit by the sun and lightning; spray
torn off breaking crests (the foam already finds breaking crests on the graphics card); waves hitting the shore:
the surf knows when each wave reaches each point of the shore and which way it faces, so a crest meeting a cliff
or rocks throws a tall plume and leaves mist, timed by the shared clock (D2).

**Phase 3, a crest that leans and breaks (looks only; 1, 6).** Near the view, lean a breaking crest over its
face and ride a separate curl of whitewater on it. Real overturning needs a fluid simulation; this is the usual fake.

**Phase 4, new things in the sea (these change play; 3, 4, 6).** Whirlpools at fixed places on the map with
foam in spirals; rogue waves, a rare much higher wave in a set at times fixed by the seed. These change the water
boats float on, so the game and the graphics card both compute them and every machine agrees (as B114 and B115
are designed): days each, with tests. See also X02 (who makes the waves when players are far apart).

**Won't match:** picture 2's mass of water and picture 6's wall with a boat climbing it need a real fluid
simulation; spray and the faked curl get close. The raft on a slope like picture 6 is its own question.

**To watch:** the frame rate (the storm views have little of their 7% left after B137 and B138); whether
whirlpools and rogue waves belong in the game is the user's call.

## The bench: try it without Unity

Two parts, documented in `tools/CLAUDE.md` ("The storm sea's look"):

- **`core/SeaLook`** (.NET, no Unity): builds the game's own sea through `SeaWaves`, bit for bit the game's at
  its default knobs (`SeaLookTests`), with knobs for the spread of ways, the spectrum's peak width, height,
  length and crest sharpness, and measures steepness, folding (foam), how far crests run, and the buoys' sets.
  `node tools/sealook.mjs stats --wind 5.05 [--spread 3 --width 0.03 --q 1.6 ...]`, `... compare`.
- **`tools/sealook/`** (three.js in the browser): draws the same wave bank with storm light, lightning, foam,
  spray and a colour grade, the knobs on sliders, presets ("Game: great storm", "Phase 1 try", "Night
  lightning", "Grey gale"), views from the deck, low, aerial and across, beside the reference pictures.
  `node tools/sealook.mjs bench` builds and serves it at http://127.0.0.1:8137/ (`serve` without building).
  `spectrum.test.mjs` holds the browser's waves to the core's (worst difference 5e-7).
- A copy for the user's phone: https://claude.ai/artifact/MEr98LF7EDpRLRqvt2bWYd (private).

## What the bench found about the game's great storm (wind 5.05)

- Crests run only about 0.8 wavelengths across; a real storm sea runs 2 to 3. `--spread 3` gives 1.4.
- No sets: high waves come about 1.5 in a row. `--width` barely helps, because the bank's bands are 1.55 times
  apart in length; grouping needs a change to the wave bank's structure.
- `--q 1.6` takes folding to about 12% of the sea: likely too much foam.
- The "Night lightning" preset looks roughly like picture 1.

## Suggested first tasks

1. Ridges: narrow the spread of ways above wind level 4 (bench `--spread`), crests running 2 or more wavelengths.
2. Sets: a wave bank with closer bands near the peak so waves come in groups (needs the bank's structure changed;
   the core test `TheDefaultKnobsAreTheGamesSea` will move on purpose).
3. A storm colour grade and the murk thinned near the boat.
4. Then phase 2's spray clouds and cliff plumes.
