# 1324: weed and drift in the slack between two wind belts

## The question

Would floating weed and a little drift lying thick in a wind belts' slack (the band of light air 1.5 km either side of
the edge between two belts, `WindBelts.Slack`), thinning out to none 1 km further into each belt, show a crew on the
ship's deck or in the crow's nest that they are sailing into the calm band before the wind dies? Would it read as a
band from the crow's nest at 1 km? (Issue #1324, from the Sargasso Sea's weed lying in the calms. The note the issue
names, `the research note world-2026-12-17-crashcourse-gyres-atlantic-circuit (on chore/T162-video-research)`, is not on `develop`, so
this works from the issue's text.)

## What was built

`core/Experiments/E1324/` is a console program that reads the core and changes nothing:

- **`SlackWeed.cs`.** The weed. The sea is cut into 200 m cells. Each cell tries 8 places per kind, each place and its
  keep-or-not from `Seeded.Unit`, so the field is fixed by the seed (D2). How thick it lies goes by
  `WindBelts.FromEdge`: thickest over the edge, fading smoothly to none at 2.5 km (1.5 km of slack plus 1 km into the
  belt). A second profile, "held", keeps it thickest across the whole slack and fades it only over the last 1 km. At
  its thickest there are, a km²: 80 **weed mats** (2 to 8 m long, about half as wide, standing 6 cm proud, golden
  brown), 10 fronds, 5 coconuts and 3 planks (E1127's sizes). A third variant lays the weed in **rows** instead: 8 a km²,
  20 to 60 m long and 1.5 to 3 m wide, along the belt's wind (the way real weed lines up in windrows). These numbers are
  knobs, not findings. Results are given at ×1 and ×0.3.
- **`Sightline.cs`.** Whether a flat piece shows from an eye, after E1127's `Sighting`. It builds the core's own sea
  (`SeaWaves.Build` at a wind level) and marches 64 seeded lines out to 3 km at seeded times. On each line it works out
  how high a thing must stand at each metre to clear the nearer crests, with the sea falling away over the drawn
  world's radius. A flat piece shows when some part of its length along the sight line clears the crests. It is
  **noticed in a glance** by E1127's rule: contrast 0.4 for weed (0.5 for drift), times the air, times its height on
  screen in pixels (capped at 1), times its width over 2 pixels (capped at 1), must reach 0.1. A pixel is the game's
  default 60° view on 1080 rows. A flat mat's height on screen is its standing height plus its length foreshortened
  by the eye's height (eye × length / distance²).
- **The eyes.** A raft's deck 1.9 m (E1127). The ship's main deck 3.92 m, and the crow's nest 14.92 m: `ShipPlan.MainDeck`
  and `ShipPlan.NestFloor` over `ShipPlan.Waterline`, plus a person's eye of 1.62 m (`RobotBody.EyeHeight`).
- **The sea under each place** is built at the belt's wind level there (`WindBelts.BeltLevel`), but never below level 1.
  The weather's own wind and the swell keep some sea in the slack.
- **The felt wind** is the whole weather's wind with the belts (`WeatherCells.Now` and `WeatherCells.Wind`), read at 48
  moments an in-game hour apart.
- **`SlackChart.cs`, `SlackViews.cs`.** The pictures. The views are drawn at the game's real pixel size. The sea is a
  plain gradient and each piece is a flat shape on the core's waves, frozen at one moment. A part of a piece is hidden
  where a nearer crest in its column stands over it. Each part shades its pixel by how much of the pixel it covers.

Run it again with `dotnet run --project core/Experiments/E1324 -- docs/research/experiments/1324-slack-weed` (about 2
minutes). It prints every table below and writes the five PNGs. A second run gave the same output.

## What it found

**The edge.** On seed 1 the belts are 17.4 km wide. The edge nearest home lies 6.0 km north of it (y = 6338 at x = 0).
Home's side is a return belt (level 1.8) and beyond it is a trade belt (level 2.2). The crew sails north into it from
home.

**The wind across the edge** (x = 0, coming from home's side):

| from the edge | belt's wind level | felt wind level, mean (10% to 90%) | weed, fading / held | a calm lasts |
|---|---|---|---|---|
| 4.5 km | 1.80 | 1.11 (0.00 to 2.68) | 0 / 0 | ×1.00 |
| 2.5 km | 1.80 | 1.18 (0.00 to 2.95) | 0 / 0 | ×1.00 |
| 2.0 km | 1.80 | 1.20 (0.09 to 3.10) | 0.10 / 0.50 | ×1.00 |
| 1.5 km | 1.80 | 1.22 (0.30 to 2.94) | 0.35 / 1 | ×1.00 |
| 1.0 km | 1.49 | 1.15 (0.26 to 3.07) | 0.65 / 1 | ×1.00 |
| 0.5 km | 0.91 | 1.01 (0.13 to 2.94) | 0.90 / 1 | ×1.00 |
| 0.25 km | 0.51 | 0.91 (0.05 to 3.02) | 0.97 / 1 | ×1.00 |
| the edge | 0.00 | 0.87 (0.01 to 3.04) | 1 / 1 | ×1.00 |

- **The belt's own wind** is down 10% at 1.13 km from the edge and down by half at 480 m. It is still (under 0.25) only
  in the last 160 m.
- **The wind a crew feels hardly shows the slack.** Once the weather's own wind takes its share (`beltShare` 0.65 of
  the belt's place), the mean felt wind only drops 10% in the last 250 m, from 1.2 to 0.87. The swing from hour to hour
  (0 to 3) is far bigger than that dip anywhere along the way.
- **Calms are not made longer here.** `Calm.Slack` gives nothing within 6 km of home's latitude
  (`Fog.HomeWatersFrom`), and this edge lies just at 6 km. The next edge near home, 11.4 km south, does make calms
  longer: ×1.48 at the edge, ×1.22 at 750 m and ×1.08 at 1.5 km. Part of that comes from the south's warmth
  (`Calm.Hot`), which already gives ×1.05 at 2.5 km.

So at home's own edge the weed would warn of a dip in the belt's wind that the crew can hardly feel. It means more at
the edges beyond home's waters, where a calm caught in the slack lasts up to half as long again.

**How far one piece is noticed** (in one glance out of ten, clear air):

| sea (level) | wave height | eye | mat 2 m | mat 5 m | mat 8 m | frond 2 m | coconut | plank 3 m | weed row 40 m |
|---|---|---|---|---|---|---|---|---|---|
| 1.8 | 1.14 m | raft 1.9 m | 280 m | 340 m | 380 m | 430 m | 300 m | 540 m | 660 m |
| 1.8 | 1.14 m | ship's deck 3.9 m | 330 m | 420 m | 490 m | 470 m | 300 m | 580 m | 890 m |
| 1.8 | 1.14 m | crow's nest 14.9 m | 480 m | 660 m | 800 m | 590 m | 310 m | 720 m | 1600 m |
| 1.0 | 0.92 m | crow's nest 14.9 m | 480 m | 680 m | 820 m | 590 m | 310 m | 720 m | 1600 m |

The sea's height (0.9 to 1.4 m here) changes little. Flat things are lost to their size on screen before the crests
hide them.

How a 5 m mat looks from the crow's nest, in pixels wide × tall, and how often it clears the crests (sea 1.8): 37 × 6.1
at 100 m (100%), 12 × 0.81 at 300 m (95%), 6 × 0.25 at 600 m (67%), 3.7 × 0.12 at 1 km (72%), and 1.8 × 0.04 at 2 km
(44%). From the ship's deck the same mat is 0.37 pixels tall at 300 m and clears the crests in 53% of glances. **At 1 km
a mat is an eighth of a pixel tall from the crow's nest.** It is above the crests, but too thin to notice.

**How many are in sight on the way in** (mats fading, ×1; the expected number noticed in one glance):

| boat from the edge | pieces a km² there | within 1 km | ahead (60°): raft / deck / nest | all round: raft / deck / nest |
|---|---|---|---|---|
| 4.5 km (3 km before the slack) | 0 | 0 | 0 / 0 / 0 | 0 / 0 / 0 |
| 3.0 km | 0 | 0 | 0 / 0 / 0 | 0 / 0 / 0 |
| 2.5 km | 0 | 14 | 0 / 0 / 0.8 | 0 / 0 / 0.8 |
| 2.0 km | 10 | 60 | 0.3 / 0.6 / 4.8 | 0.8 / 1.6 / 10 |
| 1.5 km (the slack's edge) | 41 | 119 | 0 / 0.8 / 7.9 | 4.5 / 9.7 / 44 |
| 0.75 km | 76 | 218 | 1.3 / 3.7 / 14 | 11 / 22 / 74 |
| the edge (the slack's middle) | 91 | 283 | 3.7 / 7.5 / 22 | 23 / 41 / 108 |

At its thickest the weed covers **0.08% of the sea**. The farthest mat noticed ahead from the crow's nest is 600 to
770 m away; weed rows are noticed out to 1.3 to 1.6 km.

**How far ahead of the dying wind it is first seen.** This is where the boat is, sailing straight in, when one glance
ahead notices one piece on average. The lead is set against where the belt's wind is down 10% (1.13 km out). The
minutes are at a raft's 1.7 m/s.

| field | raft | ship's deck | crow's nest |
|---|---|---|---|
| mats, fading, ×1 | 1.8 km (+0.67 km, 6.6 min) | 1.8 km (+0.67 km, 6.6 min) | 2.4 km (+1.27 km, 12.5 min) |
| mats, fading, ×0.3 | 1.3 km (+0.17 km, 1.7 min) | 1.3 km (+0.17 km, 1.7 min) | 2.0 km (+0.87 km, 8.5 min) |
| mats, held, ×1 | 2.2 km (+1.07 km, 10.5 min) | 2.4 km (+1.27 km, 12.5 min) | 2.7 km (+1.57 km, 15.4 min) |
| rows, fading, ×1 | 1.4 km (+0.27 km, 2.6 min) | 1.8 km (+0.67 km, 6.6 min) | 2.2 km (+1.07 km, 10.5 min) |

Against the felt wind, which dips only in the last 250 m, each lead is about 0.9 km longer.

### Pictures

![The edge from above](chart.png)

*The edge 6 km north of home, from above, 1 px = 12 m. Every piece is drawn as at least one gold pixel, so the weed is
shown far thicker than it is. The paler band is the slack. The dashed white lines mark the slack at 1.5 km from the
edge, and the gold dashes mark where the weed ends at 2.5 km. The rings at 4.5 km, 1.5 km and the edge show the 680 m
inside which the crow's nest notices a 5 m mat. On the right is a cut across the edge at x = 0: the belt's wind
(white), the weed's thickness (gold) and how much longer a calm lasts (blue, flat at ×1 here). `chart-rows.png` is
the same with the weed in rows.*

![From the ship's deck](view-deck.png)

![From the crow's nest](view-nest.png)

*Looking north toward the edge, from the ship's deck and from the crow's nest. The three places are 3 km before the
slack (4.5 km out), the slack's edge (1.5 km out) and its middle (the belts' edge). Each place has three strips. The
top strip has no weed. The middle strip has the weed, with the number of pieces that draw at all. The bottom strip is
a ×4 blow-up of the yellow box, which is the far middle just under the horizon, where a band would show. The strips are
a true 960-pixel slice of the game's 1080p view. `view-nest-rows.png` is the crow's nest with the weed in rows.*

From the ship's deck, the strips with and without weed look almost the same at 4.5 km and at 1.5 km out. At the edge
a few specks and one gold bar show within a few hundred metres. From the crow's nest, 1.5 km out shows two or three
specks, and the edge shows a dozen specks and a couple of golden shapes near the boat. The far middle in the blow-ups
holds at most a few faint specks, even at the edge: **no band is there to see, only scattered specks that grow more
common.**

The pictures are plain on purpose. The sea has no glitter, foam or colour, so the specks have nothing to be lost in. In
that sense the pictures flatter the weed.

## The verdict: **needs Unity to tell** (as specks that grow more common; **don't** as a band)

- **As a band seen from afar: no.** At a few metres across and 80 a km², the weed covers 0.08% of the sea. One mat at
  1 km is an eighth of a pixel tall from the crow's nest. To tint the sea as a band at 1 km it would need a few percent
  cover, which is 30 to 60 times as many pieces (thousands a km²). Even rows 40 m long reach only 1.6 km, one at a
  time. Outside Unity, the issue's test ("reads as a band from the crow's nest at 1 km") already fails.
- **As a sign that thickens: worth asking Unity.** From the crow's nest the first mat is noticed about 2.4 km from the
  edge. That is 1.3 km, or about 12 minutes on a raft, before the belt's wind starts to ease. Over the last 2 km the
  count rises from under 1 to about 20 a glance ahead (about 100 all round). From the deck the lead is 0.7 km. At a
  third of the weed it shrinks to 0.9 km (nest) and 0.2 km (deck). This is a real early sign, read the way E1127's
  litter is read: "more and more of it".
- **What it warns of is weak at home's edge.** At the edge 6 km north of home, the felt wind dips only in the last
  250 m, and calms are not made longer there (home's waters). It would matter at the edges beyond 6 to 12 km from home,
  where a calm in the slack lasts up to ×1.5.

What only Unity can tell is whether a crew notices golden specks a few pixels wide and under a pixel tall among real
crests, foam, glitter and temporal anti-aliasing, and whether they come to read "more weed" as "the wind will fail".
That is the same open question as E1127's litter, so the two should be judged together, with one kind of drifting
piece.

If Unity says yes, the real task would be **weed in the slack**. First a glossary line (no word for floating weed exists
yet; "weed mat" and "drift" are used here). Then port `SlackWeed` into the core (seeded cells, the fading profile,
pure in the seed). Draw each piece as a flat golden-brown shape riding the sea at one point, only within about 1.5 km
of a camera (a few hundred pieces at most). Lay it on every belts' edge outside home's waters, and do it with W19's
drifting things (#784), so weed, kelp and E1127's litter are one system. Rows along the wind read twice as far as round
mats and need fewer pieces, so start with rows.

## What a Unity builder must still do

1. Lay this field (`SlackWeed`, mats and the rows variant) on seed 1's edge 6 km north of home (y ≈ 6.3 km at x = 0).
   Better still, use the edge 11.4 km south, where calms are made longer. Draw it as flat golden-brown shapes on the
   sea, with E1127's drift.
2. Render the ship's deck and the crow's nest at 4.5 km, 1.5 km and 0 km from the edge, at noon and at low sun, with
   and without the weed, at 1080p with the default 60° view. Do the blind pair test the issue asks for.
3. Check whether the sub-pixel specks flicker or vanish under temporal anti-aliasing, and whether they can be told
   from whitecaps and foam at wind level 1.8 to 2.2.
4. A play check: sail a raft into the slack with and without weed, and ask when the crew thought the wind would fail.

## Not done, or unsure

- The counts (80 mats a km² and the drift) and the colours are made up for the game, not measured at sea.
- The noticing rule is E1127's stand-in. It may undersell a long thin row, because a faint line many pixels long is
  easier to see than a dot of the same contrast.
- The weed is fixed in place. The belts' streams (W15) run opposite ways on either side of an edge, and a real slack
  would gather and stretch it. Nothing drifts here.
- The sea under each place follows the belt's wind, floored at level 1, not the felt wind. Swell is the core's default.
- Low sun, foam, glitter and the sea's colour are Unity's.
- Only one edge (x = 0) was cut across. The edge wanders about ±3 km round the world, but that does not change the
  profile.

## The game half

Built with #1127's, as one small system of drifting pieces, toward W19 (#784). The word is **slack weed** (the glossary).

- `unity/Assets/Boat/Scripts/Life/AdriftPieces.cs`: the kinds (how high each stands, its colour) and one piece.
- `unity/Assets/Boat/Scripts/Life/SlackWeedField.cs`: the rule, ported from `SlackWeed`: the rows, the fronds, coconuts and planks,
  and the fading thickness. It lays the trial's pieces (491 of 491 the same in place and size). The round mats and the
  "held" thickness were not ported.
- `unity/Assets/Boat/Scripts/Life/AdriftShapes.cs`: the small shapes as plain points, 12 to 42 triangles a kind.
- `unity/Assets/Boat/Scripts/Life/AdriftDrawn.cs`: the drawing, the same for this and #1127. It sets each piece on the sea
  at its middle, tipped to the slope there, and makes one instanced draw a kind. Its material is a copy of the birds'
  (`Bird.shader`), coloured a kind at a time, because a build keeps that one's instanced drawing. It has no shadows, no
  wet shine and no cloud shadow.
- Tests: `core/Tests.Life/SlackWeedTests.cs`, `core/Tests.Life/AdriftShapesTests.cs`.
- Views: `tools/views/sea/e1324-slack-weed-views.txt`.

**The switch:** `-slack-weed`, off by default. Off, the drawing is never made and nothing runs each frame. Its tidy-up is owed under
#784 (`tools/work/prototypes.txt`).

**One change from the trial:** a row 20 to 60 m long cannot ride the waves as one stiff thing, so each row is drawn as a line
of clumps about 5 m long, each on the sea at its own point.

**The numbers** (seed 1, the edge 6 km north of home):

| from the belts' edge | 2.5 km | 2 km | 1.5 km | 1 km | 0.5 km | 0 |
|---|---|---|---|---|---|---|
| thickness, as in this page's table | 0 | 0.10 | 0.35 | 0.65 | 0.90 | 1 |

| the views' places | outside (3.5 km) | the slack's edge (1.5 km) | inside (0 km) |
|---|---|---|---|
| pieces within 1.5 km (the most that are drawn) | 0 | 215 | 488 |
| of them clumps of weed | 0 | 171 | 377 |

The rule takes 0.006 to 0.05 ms a frame on a cloud machine, and 0.4 ms in a frame that enters a new 200 m cell. Setting
the pieces on the sea and drawing them was not timed.

**How to see it:** the two commands, off and on, are at the top of the views file. Take the pictures at 1920x1080 and look at
them whole, because a smaller copy hides what is asked. The game's log (`game.log` in the pictures' folder) has a line
beginning `ADRIFT` every five seconds: how many of each kind were drawn and what the rule took a frame.

Look first at `inside-raft-w1-clear` and its film, then `inside-nest-w1-clear`. The views at the edge and inside stand where a
row happens to lie 60 to 200 m ahead. From most places in the slack the nearest row is farther, so these flatter it. In the
views outside, off and on should be the same.

**Not checked:** nothing here has run in Unity. The drawing was only type-checked against stand-ins for Unity's types. Far
off, the sea's mesh is coarse, so each piece is lifted 2 cm for every 100 m from the eye (a fifth of a pixel at most) to
keep it from being buried. If flat pieces still vanish far off, look there first, before blaming their size. Pieces
have no motion of their own for the screen's smoothing to follow, only the camera's.

Also not done: the weed does not drift, as in the trial. It lies on every belts' edge, home's included.

**Verdict: pending the Mac's pictures.**
