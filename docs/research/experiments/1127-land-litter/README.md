# 1127: land's litter adrift downwind of an island

## The question

Would land's litter (palm fronds, coconuts, broken branches, mats of leaves) floating off a treed island,
carried downwind and down-current and thinning with distance, tell a crew that land lies beyond the haze? If
so, from how far off? Litter comes only from islands with trees on them, and none from bare rock or ice.
(Issue #1127, from the TED-Ed wayfinding note: "floating debris and plants say how near land is".)

## What was built

`core/Experiments/E1127/` is a console program that reads the core and changes nothing:

- **`LitterPlume.cs`.** The plume. The forest island's own plan (`IslandPlan.Forest`) gives its shore, found
  by marching out from its middle until `Height` drops below the sea. Pieces are let go from the downwind
  shore at seeded times. Each piece gets a seeded leeway (2 to 6% of the wind, by kind), a seeded life (it
  sinks after that), a seeded size and a seeded spread across and along its path that grows with its age
  (a diffusion of 5 m²/s). The wind is `WindBelts.Wind` and the current is `SeaCurrents.At`, which is still
  W15's study and not in play. A slow seeded wobble of ±10° turns the leeway, so the plume sways. A piece's
  position is a pure function of the seed, its index and the clock (D2). Where a piece comes from is decided
  by `SourceOf`: the forest island gives 1. A high island, atoll or cay gives its palms times its shore, set
  against the forest's. An islet (palms 0.12, bare rock) gives none, and ice is not an island plan, so it
  gives none either. For seed 1 the islands near the forest give 0.04 to 0.39, and the two islets give 0.
- **The rates as set, for the forest island.** Fronds 60 an hour (1 to 3 m long, showing 8 cm, mean life
  6 h). Coconuts 30 an hour (0.28 m, showing 12 cm, 20 h). Branches 15 an hour (2 to 5 m with their leaves,
  showing 40 cm, 10 h). Leaf mats 120 an hour (0.45 m, showing 2 cm, 2 h). These are a knob, not a finding.
  Results are given at ×1, ×0.3 and ×0.1.
- **`Sighting.cs`.** Whether a piece shows from a deck. It builds the core's own sea (`SeaWaves.Build` at
  the wind level there) and casts 96 sight lines at seeded times and bearings. From each it works out how
  much of a piece at each distance the nearer crests hide, with the deck riding the sea under the eye. The
  sea falls away with the drawn world's radius (2000 km, `WorldShapes.NewGameKm`), which is 0.25 m at 1 km.
  The air is `Air.Seen`: clear (`Air.Of` with no weather) or the haze before a fog (`Fog.HazeSee`, 3 km,
  turned into a density the way `WeatherHereNow` does it). A screen pixel is a 60° view on 1080 rows, the
  game's default (`Settings.FovDefault`). A piece is **noticed in a glance** when its mark's contrast reaches
  0.1. That contrast is 0.5 (a dark thing against the bright grazing sea), times the haze, times the share of
  a pixel it stands tall (capped at 1), times its width over 2 pixels (capped at 1).
- **`PlanMap.cs`, `DeckView.cs`.** The pictures. The deck views march the core's waves column by column, so
  nearer crests hide what is behind them, and draw each piece as the mark its size leaves.

Run it again with `dotnet run --project core/Experiments/E1127 -- docs/research/experiments/1127-land-litter`
(about a minute). It prints every table below and writes the four PNGs.

## What it found

**The world, seed 1.** The forest island stands in a return belt. The wind blows toward 70° at 7.2 m/s
(level 1.8) and the sea is about 1.2 m. There is no current at the island. From 4 km downwind the belt's
stream picks the litter up (0.14 m/s at 4 km, 0.59 at 8 km, toward 82°), so the plume bends about 8° and
speeds up.

**How far a piece shows from a raft's deck** (eye 1.9 m, wind level 1.8, clear air). "Reach" is where one
glance in ten still notices it.

| piece | in a glance at 100 / 200 / 300 / 500 m | reach | ship's deck (eye 4 m) | calm (level 1) | rough (level 3) | in haze |
|---|---|---|---|---|---|---|
| frond, 2 m | 47% / 24% / 10% / 0% | 310 m | 440 m | 430 m | 200 m | 300 m |
| coconut | 53% / 29% / 10% / 0% | 300 m | 350 m | 340 m | 200 m | 290 m |
| leafy branch, 3.5 m | 88% / 70% / 47% / 44% | 1170 m | 1430 m | 1500 m+ | 730 m | 900 m |
| leaf mat | 0% past 100 m | 90 m | 100 m | 90 m | 90 m | 90 m |

With the noticing line at 0.05 or 0.2 instead of 0.1, a frond's reach becomes 550 m or 240 m. The crests do
most of the hiding. At 200 m they leave a frond's top showing in only 29% of glances, and at 400 m in 15%.
Haze hardly matters, because everything is seen within a few hundred metres, where the haze still keeps
94%. Only the big branches lose a quarter of their reach in haze.

**How thick the plume is**, in pieces a km² inside 500 m of its middle, over 25 moments:

| away from the island | pieces a km² (frond, coconut, branch, leaf mat) | half-width (1 sd) | pieces within a raft's reach at a moment |
|---|---|---|---|
| 2 km | 116 (38, 29, 11, 39) | 400 m | 48 |
| 4 km | 43 (17, 13, 6, 7) | 480 m | 27 |
| 6 km | 22 (9, 9, 3, 1) | 570 m | 14 |
| 8 km | 15 (7, 7, 1, 0) | 530 m | 9 |

**Crossing the plume for 5 minutes.** The raft sails square across it at 1.7 m/s, from 7 places across ±1.5
sd and 12 start times. Each 5 s gives a glance at every piece in reach. "Glancing" means one player who has
a quarter of the round on screen.

| away | pieces seen, raft glancing (frond, coconut, branch, leaf mat) | at least one: rates ×1 / ×0.3 / ×0.1 | raft with a lookout all round, ×0.1 | ship, glancing, ×0.1 |
|---|---|---|---|---|
| 2 km | 57 (16, 11, 28, 3) | 100% / 100% / 100% | 100% | 100% |
| 4 km | 30 (6, 5, 18, 0) | 100% / 100% / 95% | 98% | 98% |
| 6 km | 16 (4, 4, 9, 0) | 100% / 99% / 81% | 88% | 91% |
| 8 km | 11 (3, 2, 6, 0) | 100% / 96% / 66% | 77% | 79% |

At the rates as set, the sea downwind is littered and a crew cannot miss it out to 8 km and more. At a tenth
of them, the sign thins toward its edge. The count also tells nearness: about 11 pieces a minute at 2 km
against 2 at 8 km (×1), or 1 against 0.2 (×0.1). The big branches carry most of the far sightings because
they show five times as far.

**Which way is land** (pieces within 2 km of the plume's middle; land's bearing from each piece, set
against straight upwind there):

| away | wind only (this seed): land minus upwind, mean (5% to 95%) | with a 0.5 m/s current across the wind: land minus upwind | same, land minus up-drift (wind and current) |
|---|---|---|---|
| 2 km | −2° (−34 to +28) | +52° (+15 to +73) | −11° (−48 to +10) |
| 4 km | +1° (−11 to +14) | +62° (+49 to +73) | −2° (−14 to +9) |
| 6 km | +3° (−6 to +12) | +29° (−114 to +72) | −11° (−41 to +6) |
| 8 km | +5° (−1 to +11) | −76° (the plume has crossed into the next belt, where the wind is reversed) | −38° (−54 to −12) |

With wind alone, "sail upwind of the litter" finds land to within about 10 to 30°. With a current, upwind
misleads by 50 to 60°, and the litter only points home to a crew that can also read the current (W19's
foam line and colour change, not yet in play).

### Pictures

![The plume from above](plume-plan.png)

*The forest island (green), its litter at one moment: fronds in straw, branches in grey-brown, coconuts and
leaf mats as single dots. Grey rings are at 2, 4, 6 and 8 km. The dashed amber ring at 2.2 km is where the
haze hides the island itself (`Air.Seen` 0.05). The pale band is the cloud cap's streamer (1.65 km in this
wind). The white circles are a raft's deck at 2, 4 and 6 km, each with the 310 m inside which it can notice
a frond. The wind arrow is top left.*

![The plume with a cross-current](plume-plan-cross-current.png)

*The same island with a 0.5 m/s current to the right of the wind. The plume runs south-east, about 60° off
downwind, and past 7 km it turns where it meets the next belt's reversed wind.*

![From a raft's deck, clear air](deck-clear.png)

![From a raft's deck, haze](deck-haze.png)

*From a raft's deck on the plume's middle at 2, 4 and 6 km (the number top left), looking toward land. Each
strip is a true 60° of the game's default view at its pixel size. Under each strip is a ×4 blow-up of the
yellow box round the nearest piece that shows; the number to the right is how many pieces show on the
strip. At 2 km the nearest is a 2.2 m branch at 250 m: a dark smudge 1 to 2 pixels tall. At 4 km a 4.4 m
branch at 52 m is a plain bar. At 6 km nothing shows in that 60° at that moment. In clear air the island
stands up at every distance. In haze it is a ghost at 2 km and gone by 4 km, while the litter looks the same
as in clear air.*

The pictures are honest but plain. The sea is the core's real wave heights, shaded by a rough grazing
reflection with no foam, and the pieces are flat-coloured marks. They show the sizes and the hiding, not
what Unity's sea will look like. A 1 to 2 pixel smudge among crests is exactly what this experiment cannot
judge.

## Against the signs we already have

- **The island itself.** In clear air it shows for tens of km (the air keeps 83% at 8 km), so litter adds
  nothing to reach there. In haze it is lost at about 2.2 km.
- **The cloud cap (`ForestCap`).** Only the forest island and home have one, and only in damp air. It
  streams 0.5 to 3.2 km downwind. In clear air it is seen far beyond any litter. Going by `Air.Seen`, the
  haze takes it too (0.0001 left at 4 km); whether the sky's drawing lets a high cloud stand out of the haze
  was not checked.
- **Birds (`Colony`, D14).** Their ranges are 2.6 km for terns, 5.2 km for boobies and 9 km for
  frigatebirds. They point home at dawn and dusk.
- **The swell's lee (`SwellBend`).** It reaches up to 6 km downswell. It is felt in the boat's motion, not
  seen, and it works in haze.

Litter reaches about as far as the lee and the boobies, 6 to 8 km downwind, set by the rates and lives. So
**it does not add reach; it adds a kind of sign.** It is the only one that is *seen* in haze and all day,
it grows thicker as you near land, and it comes from every treed island. Ordinary high islands, atolls and
cays have no cloud cap, and they would let go 4 to 39% of the forest's litter. It overlaps most with the
swell's lee, which also lies downwind or downswell, also works in haze, and is learned by feel. Its
weakness is the bearing: it only points home where the wind alone carries it.

## The verdict: **needs Unity to tell**

The half done outside Unity says it is worth trying:

- the plume can be made to thin readably from the shore to 8 km;
- it survives haze, where the island and its cap are lost;
- it points upwind to land within 10 to 30° when no current runs;
- it is cheap: about 2,000 pieces in the whole plume, and fewer than 100 within 1.5 km of a deck.

What decides it is whether a player notices a 2 m frond showing 8 cm (under half a pixel tall at 200 m) or a
coconut among real crests, foam and temporal anti-aliasing. That is Unity's sea and screen, and the play.

If Unity says yes, the task would be **land's litter adrift**, built alongside W19's drifting things (#784,
still open). It would port `LitterPlume` (seeded release from the downwind shore of treed islands only, a
steady-field path, the alive window), draw each piece as a small mesh riding the sea's height at one point,
and draw only those within about 1.5 km of a camera. The word needs a glossary line first ("land's litter").

## What a Unity builder would still have to do

1. Drop the forest plume into the sailing scene and render views from a raft's deck at 2, 4 and 6 km: clear
   and haze, wind levels 1, 1.8 and 3, at 1080p with the default 60° view. Check whether a frond, a coconut
   and a branch can be told from crests and foam at 100, 200 and 300 m, and whether sub-pixel pieces flicker
   or vanish under temporal anti-aliasing.
2. The play test from the issue. Put a player on a raft in haze, out of sight of land, with and without
   litter. Ask which way land is and how sure they are, and note how far off the first piece was seen.
3. Tune the rates. A tenth to a third of the ones set here gives a sign that is sure at 2 km and patchy at
   8 km.
4. Decide on currents. Once W19 puts currents in play, the litter's bearing needs the current read too, or
   it misleads by 50° and more.

## Not done, or unsure

- The rates, lives and leeways are made up for the game, not taken from measurements at sea.
- The noticing rule (a contrast of 0.5, the 0.1 line, each 5 s glance independent) is a stand-in, and a
  generous one. The real answer is Unity's.
- The wind is held steady at the belt's mean hour. Gusts, fronts, storms and the land and sea breeze were
  left out.
- The waves are sampled without their sideways chop (`Sample` with one step).
- The cross-current case is made up (0.5 m/s added). At the forest island with seed 1, the belt's stream
  only starts 3 km downwind.
- Whether the cloud cap stands out of the haze in the sky's drawing was not checked.

## The game half

Built with #1324's, as one small system of drifting pieces, toward W19 (#784).

- `unity/Assets/Boat/Scripts/Life/AdriftPieces.cs`: the kinds (how high each stands, its colour) and one piece.
- `unity/Assets/Boat/Scripts/Life/LandLitter.cs`: the rule for one island, ported from `LitterPlume`. For the same island
  and currents it gives the trial's places to the bit (765 of 765 pieces).
- `unity/Assets/Boat/Scripts/Life/LitterRound.cs`: the pieces within 1.5 km of an eye, from every treed island whose litter can
  reach it.
- `unity/Assets/Boat/Scripts/Life/AdriftShapes.cs`: the small shapes as plain points, 12 to 42 triangles a kind.
- `unity/Assets/Boat/Scripts/Life/AdriftDrawn.cs`: the drawing, the same for this and #1324. It sets each piece on the sea
  at its middle, tipped to the slope there, and makes one instanced draw a kind. Its material is a copy of the birds'
  (`Bird.shader`), coloured a kind at a time, because a build keeps that one's instanced drawing. It has no shadows, no
  wet shine and no cloud shadow.
- Tests: `core/Tests.Life/LandLitterTests.cs`, `core/Tests.Life/AdriftShapesTests.cs`.
- Views: `tools/views/sea/e1127-land-litter-views.txt`.

**The switch:** `-land-litter`, off by default. Off, the drawing is never made and nothing runs each frame. Its tidy-up is owed under
#784 (`tools/work/prototypes.txt`).

**The numbers** (seed 1, the forest island, the rates as set above):

| | 2 km | 4 km | 6 km | 8 km |
|---|---|---|---|---|
| pieces a km², the game's rule | 115 | 44 | 26 | 19 |
| pieces a km², this page's table | 116 | 43 | 22 | 15 |

The two differ a little because each island now draws its numbers from its own seed, so two islands do not shed alike,
and the currents are gathered as the boats' are.

| the views' places, from the downwind shore | 0.5 km | 2 km | 4 km |
|---|---|---|---|
| pieces within 1.5 km (the most that are drawn) | 399 | 369 | 157 |
| of them ahead (90° toward land) within 100 / 300 / 600 m | 2 / 21 / 85 | 1 / 10 / 33 | 1 / 3 / 14 |

The rule takes 0.005 to 0.04 ms a frame on a cloud machine. Finding the islands and their paths takes 0.6 to 0.8 s the
first time and about 7 ms each half hour after or every 400 m sailed; that is done on a worker, so a frame never waits.
Setting the pieces on the sea and drawing them was not timed.

**How to see it:** the two commands, off and on, are at the top of the views file. Take the pictures at 1920x1080 and look at
them whole, because a smaller copy hides what is asked. The game's log (`game.log` in the pictures' folder) has a line
beginning `ADRIFT` every five seconds: how many of each kind were drawn and what the rule took a frame.

Look first at `half-km-raft-w1-clear` and its film: the most pieces lie near there. Then `two-km-raft-w1-clear` and its film,
which is the real question. If the first shows them and the second does not, litter tells of land only when land is
already near.

**Not checked:** nothing here has run in Unity. The drawing was only type-checked against stand-ins for Unity's types. Far
off, the sea's mesh is coarse, so each piece is lifted 2 cm for every 100 m from the eye (a fifth of a pixel at most) to
keep it from being buried. If flat pieces still vanish far off, look there first, before blaming their size. Pieces
have no motion of their own for the screen's smoothing to follow, only the camera's.

Also not done: a piece appears at the shore and is gone when it sinks, with no fading. Pieces do not run aground on
another island. The litter follows the belts' own wind, not the wind of the hour.

**Verdict: pending the Mac's pictures.**
