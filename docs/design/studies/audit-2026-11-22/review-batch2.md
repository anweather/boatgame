# Review of the far-field batch (F02, F04, F05, F06, F10), ae6c1fbc^..7b13a7a2

Read at the tip of `boatgame-curate` (8ff34c49; code identical to 7b13a7a2). Read only. Nothing was run but
`dotnet test core --filter FarHazeTests|SeaRingsTests` (14 passed) and python sums over copies of the builder's
pictures, all under `C:\Users\Andrew\Audit\2026-11-22\work\review2\`. Paths are under `unity/Assets/Boat/` unless
they start elsewhere. Pictures are the builder's takes in `boatgame\unity\Builds\f-batch\` (`base` = before,
`head` = the tip's code; `head2` holds the backed-out night glow; `Builds\horizon\` is older than the batch).
1280x720, 60 degrees: 1 pixel = 1.6 mrad at the middle.

**CONFIRMED** = traced in the code to the line, or measured in a picture, or run. **PLAUSIBLE** = worked out from
the code, not seen.

## The answer in short

- **The cause is removed, not bypassed.** The far sea's colour no longer reads the screen: `IntoHorizonHaze`,
  `HorizonUV`, the dark fill, `_SeaHidesBelow`, `CloudFeature.SeaHidesBelow`, the copied strip (`UnderSeaHorizon`,
  `AirToSeaHorizon`) and both grey fall-backs are deleted, not left as dead code (a search of `Shaders` and
  `Scripts` finds none of the names). The sea is truly bent and the sky's fill starts at the world's line, so
  there is one horizon. The pictures agree: the pale band under the line from 250 and 500 m and the blank blocks
  by the figure are gone.
- **What is not right yet**, in order of harm, is below. The three that matter most: the rule that was to keep
  the screen out of the far sea is not enforced; the night fault's cause is in the sky's clouds, not where the
  next task aims; and a band still stands over the line from height, which the rule stopped seeing.

---

## Findings, ranked by harm

### 1. Nothing stops a screen read from coming back into the far sea, and far sea pixels still run all twelve. CONFIRMED (structure)

- `tools/lib/far.mjs` `screenFindings`: a screen read is an error only in a file whose layers are all far or
  sky. `Sea.shader` is `near,far` (`tools/layers.txt`), so its reads are only counted and printed. A thirteenth
  read added to the sea's haze step changes a log line from 12 to 13 and passes lint.
- F06's Done-when "the count of such lines in the far code is 0" is met only because the sea's shader is not
  "far code". The ADR's "only the near-water part of the sea may read the screen, and lint holds that" is not
  true as built.
- The sea has no far branch: one `Frag` runs for a pixel 2 m off and 80 km off. The twelve lines at the tip:

| `Sea.shader` line | In | For | Runs on far sea pixels? |
|---|---|---|---|
| 323, 340 (depth), 347 (colour) | `Mirrored` | near things mirrored in the water, a march across the screen (F13) | yes, wherever the water is smooth (`alpha < 0.3`, line 709) |
| 387 (depth), 394 (colour) | `SkyOnScreen` | the sharp sky on calm water (F11); holds a copy of the open-sky depth test, 388-392 | yes, wherever `sharp > 0` |
| 400 (colour, twice) | `WithoutStars` | the same, stars taken out | yes |
| 411 (depth), 417 (colour) | `StarOnScreen` | stars in the water (F11); the second copy of the open-sky test, 412-416 | yes |
| 634, 636 (depth), 647 (colour) | `Frag` | seeing down through the water (allowed by D20) | yes, every sea pixel |
| 853 (colour) | `Frag` | the wash on the sand | yes, every sea pixel |

- Scenario: the next fix to the far sea's look reaches for `SampleSceneColor`; nothing fails. This is how the
  first seven fixes went.
- Wanted: the far sea's code in its own include that lint treats as far, or a list of the functions allowed to
  read the screen with an error for any other.

### 2. The night fault: the dark band over the line is a black bank of far cloud and a cloudless strip, in the sky's code. F11 aims at the reflection. CONFIRMED (picture and code)

Measured on `f-batch/head/hz-0000-fair.png` (line at row 361; red, green, blue of 255):

| Rows | What is there | Colour |
|---|---|---|
| clear sky between clouds, high up | the night's glow | 25, 31, 43 |
| 336 to 349 (1 to 2 degrees over the line) | a band going to black, its lower edge in half-size blocks | 1 to 5 |
| 350 to 358 | a thin bright strip with no cloud | up to 11, 15, 23 |
| 359 to 360 | the last rows over the line | 4, 6, 10 |
| 361 on | the sea | 28, 31, 34 |

The rule reads the sky from 0.5 to 1.5 degrees over the line: exactly the black band. Three things make it, all
in the sky:

1. **Far clouds go black at night.** A far cloud is melted 92% toward `behind`
   (`SkyCommon.hlsl:873-874`), and `behind` is the air the cloud pass hands in (`CloudPass.shader:73`), which
   never holds the night's glow: the glow is added only to the sky behind the clouds (`Sky.shader:120`). By day
   far clouds melt into bright haze; by night into black. The blocky edge in the picture is the half-size cloud
   pass.
2. **No cloud is drawn past 60 km or at or under level** (`SkyCommon.hlsl:72`, `:797`, `:801`). With the
   cloud base at 1,500 m on the 2,000 km world a new game has, that leaves a strip 8 pixels tall at 720 rows
   (16 at 1440) between the cloud bank and the line. It is the bright strip above.
3. **The glow fades out toward level** (`Sky.shader:111`, from 0.03 rad over level to 0.01 under). This is the
   part the builder found and tried (b50c47fd). Taking it out moved the fault from 24 to 21 because the black
   bank is the rest; and it filled the cloudless strip with flat glow, which is the "flat band on the line in a
   night storm" that made them back it out.

And the sea: at 28, 31, 34 it is as bright as the clearest sky overhead and greyer (red 28 against the sky's
22 to 25). A mirror cannot be brighter than what it mirrors, so the sea also has light that is not the
reflection. Candidates in `Sea.shader`, none measured: the reflected ray is lifted and blurred toward the
brighter sky higher up (680, 685: at night the sky is darkest at the horizon, the reverse of day, which is
also why the dusk sea is darker than the glow); foam and far whitecaps lit at 1.7 times the light from
straight up (850); the water's own colour lit by the same (625); the moon's glitter turned to neutral "silver"
(734-735).

**Is F11's Build aimed right?** Half.
- Step 1 (find the cause with numbers first) is right; it should switch each term off in turn (clouds, the
  mirror, foam, the body's light, the glitter) on `hz-0000-fair`.
- Step 2 (the reflection asks the sky itself) is worth doing but will not pass the rule alone: with the black
  bank still there the sea would have to be near black to pass.
- Step 3 (no darker band) is the real fix and should name the clouds: far clouds melt toward air that has the
  glow, and the cloudless strip goes. With the band at the clear sky's 22, 28, 40 (luma about 27) the sea's 31
  is about 4 over, the rule's limit, before the sea is touched.
- Step 4 (the reflected light never exceeds the sky) is a clamp. If it is all that lands, the rule passes and
  the cause stays: the same pattern this batch was told to end.

### 3. From height a band still stands on the horizon, and its entries were taken off the known list. CONFIRMED (picture and code)

- `head/alt-500m-level.png`, rows 359 to 373: fifteen rows over the line of nearly one colour (the middle
  column 181,205,205 at the top to 190,206,203 at the bottom), paler haze and cloud above it (213,238,241), the
  sea below (150,165,169). `alt-250m-level` shows the same. Crops:
  `work\review2\out\alt500-zoom.jpg`, `alt250-zoom.jpg`.
- Cause: `Clouds` returns nothing at or under level (`SkyCommon.hlsl:797`), a flat-world rule left in the sky.
  On a round world, from 500 m, the cloud layer runs on below eye level to the line. So between level and the
  line there is only bare air. Commit 067f9697 (`OverTheHorizon`) gave that band a slope of about 4 of 255
  where it was exactly flat; the block rule asks for steps under 0.5, so it now passes (0.037 and 0.104, limit
  0.2). The band is still there to the eye.
- The 23 entries removed: the faults they named (the smear and the pale band *under* the line, the blank
  blocks by the figure) are really gone; I checked `alt-250m-level`, `alt-500m-level`, `near-figure-noon-3`
  and `hz-0618-fog` against `base`. But "a pale flat band of one colour standing on the line" for the 250 and
  500 m views was taken off while a band of another cause stands there. It should go back on the list under
  its real name (no cloud under level) until the sky is mended.
- From the deck the same code gives the 8-pixel cloudless strip of finding 2, by day a clean band of haze under
  the clouds; it grows with the radius (about 14 pixels at 6,371 km, none at 600 km).

### 4. Far islands lost their mirror image on calm water. CONFIRMED (arithmetic), not seen

- `SkyOnScreen` (`Sea.shader:387-393`) and `StarOnScreen` (`:411-416`) call a spot open sky when its raw depth
  is under 0.000001. With the far plane at 8 km that meant anything past 6,897 m, so far islands (drawn at
  7,000 m, `Air.hlsl:88-89`) counted as sky and were mirrored with it; the audit called this luck. The batch
  moved the far plane to 525 km (`Reach.cs:7`, `SailingTestBuilder.cs:239`): the same number now means past
  45.6 km. Far islands are no longer sky, `SkyOnScreen` returns nothing for them, and `Mirrored` reaches only
  about 350 m (twenty steps from 0.3 m growing 1.45 times).
- Scenario: a glass calm at dawn, an island 10 km off. Before: its dark shape upside down in the water. Now:
  the blurred sky where the shape should be.
- No golden or horizon view has a far island over glass water, so no check looks. F12 replaces this, but until
  then it is a step back.

### 5. The far haze is a second copy of the sky's sums, checked only against itself. CONFIRMED (code, test run)

- `FarHazeTests.TheRingIsTheSkyJustOverTheHorizon` sets `FarHaze.Seen` on the ring against `FarHaze.Seen` on
  the air 0.06 degrees up: the same C# on both sides. It proves the curve between bearings and nothing about
  the sky the player sees. The grey case scores 0 because both sides become the same deck grey; the storm case
  scores the fair case's number at the fair case's bearing. `FarHazeShaderTests` proves only that HLSL reads
  the ring as C# does.
- What ties the ring to `Sky.shader` is one hand reading of three columns at one sunset. About twenty numbers
  are typed in twice (`FarHaze.cs:9-13` against `SkyCommon.hlsl:212-213, 355-367` and `Sky.shader:133-134`)
  with no lint or test over them.
- They already differ:
  - Gloom: the sky uses rain sheet 0.8 and stratus 0.7 (`Sky.shader:154`); the ring takes `hereLook.z`,
    which uses 0.9 and 0.8 and is smoothed over time (`Sky.cs:515, 636`). Under a thin rain sheet the haze
    under the line is about 1 to 2% darker than the sky on it, and lags it as weather comes over.
  - The night glow: the ring holds the fade's value at level as a frozen number (`FarHaze.cs:129`); the sky
    fades by the true direction (`Sky.shader:111`). From the deck they are 0.16 and 0.12 of the glow. From
    100 m up on the 2,000 km world (30 m at 600 km) the sky on the line has no glow at all and the fill and the
    hazed far sea under it have 0.16 of it: about 7 of 255 brighter than the sky above, 22 under a full moon.
    PLAUSIBLE: no night view from height exists.
  - The sun breaking through a deck is in the sky and not the ring (the builder says so).
- Elevation: the ring is by bearing only. Looking down from 500 m in clear air it does not matter (the air
  leaves 99% at 500 m). In thick weather the ring is nearly one grey. At sunset an island's top a degree over
  the line is hazed toward the line's deep colour while the sky behind it is paler: slight, PLAUSIBLE. Straight
  down the bearing is undefined (`atan2(0, 0)`, `Air.hlsl:41`): one pixel.
- Wanted: a test that draws `Sky.shader` at the line on N bearings and hours and sets it beside the ring, and
  the shared numbers written once.

### 6. `OverTheHorizon` bends the sun with the air. CONFIRMED (code), not seen

- `SkyCommon.hlsl:65-70`: the air is asked for a direction moved up by the dip at and under level and squeezed
  by two from level to twice the dip. The sun's disc is drawn by the same call (`Sky.shader:160`,
  `SkyCommon.hlsl:215-229`); the moon, stars and clouds are not moved.
- From the deck the dip is 1.4 to 2.6 mrad against a sun about 28 mrad in radius: nothing. From a 60 m hill
  on a 600 km world (dip 14 mrad) the lower half of a setting sun is pushed down and stretched; from 500 m at
  2,000 km (dip 22 mrad) the sun is an upright oval. The slope of the mapping jumps at twice the dip, which
  can show as a faint line in a sunset's glow.
- Every view from height in the horizon set is at noon, so no check looks. This is the one special case the
  builder says was added; it stands in for finding 3's real mend.

### 7. Not everything bends: F05's Build item 3 is not met. CONFIRMED (code)

Bent by `WorldBent`: the sea, the islands' ground (forward, depth and normals passes), forest trees, grass,
reef, footprints, palms. Far islands, their cap and rain bend and are pulled in (`EarthBent`). **Not bent:**
everything URP Lit (boats, ships, players, huts, docks, the village), sails, birds, fish, spray, smoke, flame,
wind lines, the lightning bolt, the fog wall, the hull mask. The boats' physics is flat by design; nothing
hides the gap.

How far an unbent thing stands over the bent sea or ground (d squared over 2R):

| Distance | 600 km | 2,000 km | 6,371 km |
|---|---|---|---|
| 500 m | 0.2 m | 0.06 m | 0.02 m |
| 1 km | 0.8 m | 0.25 m | 0.08 m |
| 2 km | 3.3 m | 1.0 m | 0.3 m |
| 4 km | 13 m | 4 m | 1.3 m |

- At 1440 rows a pixel at 2 km is about 1.6 m. On a 600 km save a ship 3 to 4 km off rides 3 to 6 pixels over
  the horizon in full when it should be hull down, and a hut 2 km off stands 2 pixels over its ground. On the
  2,000 km default it is 1 to 2 pixels. PLAUSIBLE as a thing the player notices; the sums are exact.
- A bolt striking 8 km off ends 1 to 3 pixels over the line; the fog wall is saved by its foot 4 m under level.
- Culling bounds are not bent (land `RecalculateBounds`): a far hill can be culled up to 4 pixels early at the
  top of the screen on a 600 km world. Shadows are cast and looked up in the flat world, so they agree.
- The spec's check (a waterline and a hut's foot at 100 m) could not see any of this.

### 8. Near land, trees, grass and reef grey toward the ring's mean, not the bearing. CONFIRMED (code), PLAUSIBLE (picture)

- `Aired` and `AiredBy` (`Air.hlsl:29-37`) still use `unity_FogColor`, now the mean of the ring. Users:
  `Land.shader:308`, `Grass.shader:165`, `Reef.shader:84`, `ForestTree.shader:92`, birds, fish, spray, smoke,
  and URP's Lit things by design. The sea and the far island use the bearing.
- Scenario: sunset in damp air (the air's reach 18 km). An island 2 km off toward the sun: its ground is 10%
  the dull mean, the sea at its foot 10% the gold on that bearing, and at the hand-over to its far shape
  (1.2 to 2 km) the tint steps by roughly 10 of 255.

### 9. Storms and the sky's rain do not ask the far haze; the ADR's "as built" says they do. CONFIRMED (code)

- Far cloud, storm towers included, melts toward the air of its own pixel (`SkyCommon.hlsl:873-874`). The
  sky's rain shafts grey toward `_HorizonColor`, the old mean of eight bearings (`SkyCommon.hlsl:908`), with a
  fixed fade from 12 to 50 km. The forest's far rain is 40% far haze and 60% its own grey from the light
  overhead (`FarRain.shader:75`).
- Asked by `FarHaze`: the sky under the line and its fog and murk, the far sea, far islands, the far cap, the
  fog wall. `unity_FogColor` is written in one place in play (`AirInPlay.cs:43`; the scene builder seeds it
  once in the Editor) and read in no shader but `Air.hlsl`.

### 10. The three radii other than the default have no standing check, and the edge measure cannot be one. CONFIRMED

- `tools/horizon-views.txt` names no radius: the guards run at 2,000 km only. 600 km, 6,371 km and flat rest on
  one hand run of `tools/sea_edge.py` and four pictures of one island at noon. The tool is in no guard, and by
  its own limit it fails the 2 m view on every world (crests over the line), so it would be red if it were.
- Commit 5fad1e69: carrying the horizon across the picture as a level pinhole camera sees it is right, and it
  checks itself against the game's own rows at both edges. A fair correction. Asking for four rows of sea
  before calling it the edge is a mild loosening: a sliver of sea up to 3 pixels over the line would be missed.
- Frame rate: one round, where the spec asked for three. The numbers are believable: the mesh grew 15% (600
  km), 20% (2,000), 25% (6,371) and 38% (flat) in vertices from the deck (151,321 before; from 64 m up it is
  half to a seventh), the fragment lost seven screen reads, and at 1440 rows the sea is bound by its pixels.
  But +0.1 to +0.6% from one round is inside the noise.

### 11. The mesh is made again each time the eye crosses 64, 128 or 256 m. PLAUSIBLE (hitch not measured)

`Sea.cs:606-607`, `SeaRings.cs:15`: no slack either side of a step. Walking a ridge at 64 m, or bobbing there
in flight, rebuilds 62,001 vertices going up and 182,329 (and about 1.1 million indices) coming down, each
time, with the old arrays left for the collector. The builder lists it as not measured.

### 12. Flat-sea rules left in the sea's own code. CONFIRMED (code), small

`Sea.shader:679` and `:683` (`mirrored.y = abs(...)`), `:712` (`ray.y = max(ray.y, 0.02)`), `:640` and others
that use `v.y` as the glancing angle. On the bent sea a true mirror ray at the horizon points down by the dip;
`abs` turns it up, so the reflection there starts twice the dip too high. Two pixels from the deck; more from
a hill.

### 13. Smaller things

- **The mesh's edge above 500 m.** The sea ends 5% past the horizon of an eye at 500 m. From about 551 m the
  square's sides show. On a 600 km world the edge is 25.7 km off, where clear air leaves 65% of the sea's
  colour, so it is a hard straight edge. Outside D20's promise, but the debug flight reaches it.
- **The sky's probe is 100 km wide** (`Sky.cs:378, 1101`); the flat world's sea reaches 350 km. Past 50 km the
  sea would take URP's fall-back sky. `edge-flat-500m.png` at noon shows no band; PLAUSIBLE at other hours.
- **`HorizonAway`** (`Air.hlsl:104-107`) has no caller since the strip went.
- **First frame:** `_FarHaze` is all zero until `AirInPlay` runs; the sky under the line and the far sea are
  black for that frame, and the probe could keep it for 2 s. PLAUSIBLE.
- **The shape in the shaders is a sphere's numbers.** `WorldDrop`, `HorizonDip` and `SeaMetBy` are a ball's sums
  in `Air.hlsl` fed by 1/R and R (`IWorldShape.ForShaders`, and the interface has `Radius`). The sea's own code
  has none, and lint finds the drop once, so the rule is kept; but an odd-shaped world is new HLSL in `Air.hlsl`
  and a new `_WorldShape`, and no test sets `WorldDrop` beside `IWorldShape.Drop`.
- **Precision at 6,371 km:** fine. The largest drop is about 550 m, and a far row 9 km wide sags 1.6 m under
  the true curve at 80 km (0.02 mrad). Depth with near 0.05 and far 525,000 is safe on reversed floating depth
  (Direct3D, Metal). Whether URP's light binning minds the far plane was not checked.
- **A dark rectangle with straight edges lies on the sea from 250 m** in both `base` and `head`
  (`alt-250m-down30`, `out\rect.jpg`). Not this batch's; nobody has it listed.

---

## The count of special cases

The builder's "16 before, 6 after, 1 added" is honest against the history file's list of 16. What I count on
the seam at the tip, with what each shows when its assumption fails:

| Case | Where | When it fails |
|---|---|---|
| Kept: the cloud pass skips 0.02 rad under the line | `CloudPass.shader:58, 68` | nothing: the sky draws haze there anyway |
| Kept: the grey under a deck and its rain dial | `SkyCommon.hlsl:355-472`, `Sky.shader:134, 181`; now also `FarHaze.cs` | an even grey band under cloud; and the two copies drifting (finding 5) |
| Kept: the sky's rain fades 12 to 50 km to the old mean colour | `SkyCommon.hlsl:780, 905-909` | rain shafts of one dull colour all round at sunset |
| Kept: far islands cut behind the curved sea | `FarIsland.shader:19-28` | needed while far islands are pulled in to 7 km; exact now the sea is bent |
| Added (counted): `OverTheHorizon` | `SkyCommon.hlsl:65-70` | finding 6 |
| Added (not counted): the ring's frozen night fade | `FarHaze.cs:129` | finding 5 |
| Added (not counted): one colour on every bearing under water or before the sky has a ring | `AirInPlay.cs:31-37` | none seen |
| Added (not counted): 500 m, 1.05, 350 km, 525 km, the steps 64/128/256 | `SeaRings.cs:7`, `Reach.cs:7` | findings 11 and 13 |
| Alive, on neither list: no cloud at or under level, none past 60 km | `SkyCommon.hlsl:72, 797, 801` | findings 2 and 3 |
| Alive, on neither list: the night glow's fade about level | `Sky.shader:111` | finding 2 |
| Alive: fog and murk by height over level, not over the line | `Sky.shader:186, 191` | from height, full haze from level down to the line |
| Alive: the open-sky depth test, two copies; the guessed screen flip | `Sea.shader:388-392, 412-416, 313, 370-374` | finding 4; reflections only |

So: 4 of the 16 kept (the builder counts the deck as two), 4 added where 1 was counted, and 4 older ones the
list of 16 never held.

---

## The two "not faults"

- **hz-0618-fog, blank block 0.21 against 0.2.** Agreed. `head` and `base` are the same picture to the eye; the
  block is the sun's glow clipped to full white on the line. Not the far field's.
- **The near-thing rule failing on clouds.** Agreed. In `head/near-mast-noon-1, -2, -3` the pixels that differ
  by more than 12 with and without the mast are spread over the whole sky (about 500 a picture, up to 59 of
  255) and the sea rows differ by under 8. It is the clouds moving between the two pictures. T61 is the right
  task.

---

## What is sound

- The far sea's colour: `AiredToward` (`Air.hlsl:51-55`, `Sea.shader:852`) is the sea's own colour drawn toward
  the haze on its bearing by its own distance. A crest against the sky keeps its colour
  (`near-figure-noon-3`).
- The bend: one sum (`Air.hlsl:57-60`), asked by every bent shader in forward, depth and normals passes alike;
  the sea's normal is bent with it. The edge table holds within a pixel from 15 to 500 m on all four worlds.
- One dip (`HorizonDip`, `EyeOver`) for sky, sea and far island; the sky's fill starts exactly there for every
  camera, so the Scene view and the probe no longer differ from the game.
- `FarHaze` and `SeaRings` are plain C# in the core with tests; the mesh's rows from the deck are the old ones
  to the bit. The 128 bearings and the curve through four are smooth against a sun lobe tens of degrees wide.
- Project rules: no comment below a file's top line in added code; the half-second clock is `GameClock`;
  nothing random added; the fog wall's grey is the same number as before, now from the haze.
- Two players: each machine bends round its own eye, from the same radius; the scripted runs match to the bit.
- F10's report is fair: the blank blocks and the change behind a figure are shown before and gone after; the
  black gaps were never reproduced on either build.
