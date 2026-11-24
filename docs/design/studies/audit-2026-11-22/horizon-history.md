# How the sea and sky meet: the full history (audit, 2026-11-22)

Read from `origin/u1-sailing-test` (tip d00170b6 for code; the two commits after it are docs only). Nothing in the
repo was changed. Scratch: `C:\Users\Andrew\Audit\2026-11-22\work\horizon-history\` (the commit lists, the log cut
into one file a task, `noise.py`, four frames from the nightly films).

Evidence marks: a hash is a commit; `file:line` is at the tip; "LOG" is `docs/backlog/LOG.md` (a builder's own
words, quoted as a claim, not as proof); "picture" is a file I opened and looked at; **guess** is mine and not shown.

## The short version

1. **One design choice is behind the black patches, the grey strip and the mud behind near things.** The sea does
   not work out the colour of the far haze itself. It copies it off the screen, from a thin strip the sky paints
   *under* the horizon line where the sea is expected to cover it (`Sea.shader:408-438`, `IntoHorizonHaze`;
   `Sky.shader:142-170`). And since 2026-11-16 the sky does not paint at all where it expects the sea to cover it
   (176dbb5a, `_SeaHidesBelow`). So the sea trusts the sky to have painted a strip, and the sky trusts the sea to
   cover a hole. Every horizon break the user saw is one of those two trusts failing. Seven tasks patched a
   failure; none removed either trust. About 16 special cases sit on that seam at the tip, all still alive.
2. **Not one of the user-seen horizon breaks was closed on a number that showed the problem.** The numbers were
   brightness of a row, a count that never got back to its starting value, "0 of 900 frames" for a thing never
   caught, or "the same by construction".
3. **Every horizon proof was made in the Editor, on still pictures**, most of them of a world players did not get
   (the earth's size, while new games have been 600 km round since 0.0.8). The breaks show in a build, moving.
4. **The horizon guard was measuring its own noise, and I can show it from the nightly's own pictures**: the two
   pictures it took of the *same* scene with nothing in front differ by 4.1 of 255 at noon, against its limit of 1.
   It has been reworked and is now steady. It now passes (0.06 to 0.09) while the user's complaint has never been
   reproduced and the task is blocked. A green guard on an open problem.
5. Counts: 46 tasks worked on this ground in nine days (plus one commit with no task, plus 5 still open). 20 of
   them exist to mend something an earlier horizon task did or left. The same symptom came back to the user a
   median 17 hours after its "fix"; counting returns the builders found themselves, 2.4 hours.

---

## Part 1. Timeline

Release = the first release that contains the commit (releases: 0.0.5 11-17 15:18, 0.0.6 11-17 20:19, 0.0.7 11-18
17:47, 0.0.8 11-21 01:01, 0.0.9 11-21 17:34, 0.0.10 11-21 23:03). "Editor" means the pictures or films were taken
in the Unity Editor, not in a built game. Frame rate was always measured in a build; that is not a proof of looks
and is left out below.

### Before the horizon became a named problem (11-14 to 11-18)

| When | Task | What it does | Release | Commit | What it touched | Closed on | What came after |
|---|---|---|---|---|---|---|---|
| 11-14 | (none) | The first sky, weather and air; clouds in their own pass at half size, kept over frames | 0.0.1 | 5ffe9d68, b5054a85 | `Sky.shader`, `CloudPass.shader` | Not looked into (no task, no log entry read) | The bright band at the horizon (B127) is in this first sky: it is in 0.0.7's pictures (picture `B178/release-against-mended.jpg`, left column) |
| 11-14/15 | (none) | Far foam: no stipple; torn into streaks; far whitecaps by the wind there | 0.0.1 | d311230d, 461de933, 7b575b94 | `Sea.shader` | Not looked into | Far foam chain: B124, B136, B140, B193, B204 |
| 11-15 | (none) | Clouds traced one pixel in four a frame (for speed) | 0.0.2 | 6570f93a | `CloudPass.shader` | Frame rate | Far clouds blocky/streaked: B89, B129, B194 |
| 11-16 23:25 | (none) | **For speed, the sky is left black wherever the sea is expected to cover it** | 0.0.5 | 176dbb5a | `Sky.shader`, `CloudPass.shader`, `CloudFeature.SeaHidesBelow` | "no black pixel in five views" (stills), frame rate 29.5 to 31.8 fps fair sea, 44.6 to 53.8 in the storm, on the Mac (commit message) | The root of every black patch: B121 (11-18), B175's black band, B178, B192 |
| 11-17 | B55 | Peaceful home waters, storms standing on the horizon | 0.0.5 | 47c56709 | weather | Not looked into | B101, B105, B132, B211 (how many storms stand on the horizon) |
| 11-17 | B60 | Fog as weather: banks about once a day at a place | 0.0.7 | c62b8def | `Fog.cs` | Core tests of the fog table | "A fog every day at a place" is a fog every 20 minutes of play at each site (LOG, B242): the user's "way too much fog" in 0.0.10 |
| 11-18 | B74 | The glass sea reflects the sky by copying the screen's picture of it | 0.0.7 | 2a1ed54e | `Sea.shader` `SkyOnScreen` | Pictures, reflection strength numbers (Editor) | First use of "the sea copies the sky off the screen". B90, B121 |
| 11-18 | B66 | How fog looks: the sea closes in, a grey wall | 0.0.7 | 205cede1 | `FogWall.shader`, `SkyFog.cs` | Pictures, `tools/fog.mjs` (Editor). Not proved: "how it looks" | B164 (the fog hid islands at 2 km), B196 (the fire a ball "as if in fog"), B242 |
| 11-18 | B101, B105 | A storm in sight a third of the time; storms drift | 0.0.7 | 66a2972a, d6bb186c | weather | Not looked into | B122 found "50 to 90 storms' towers within 60 km" |
| 11-18 16:48 | B90 | A glass sea at night a mirror for stars | 0.0.7 | f5935f3e | `Sea.shader` | Star counts (Editor) | **Found the black under the horizon for the first time**: "dark dashes... the ripples bend the ray onto the dark band the sky draws" (LOG B90). Filed as B121. B121 is still not built. |

### The horizon chain proper (11-19 to 11-22)

| When | Task | What it does | Release | Commit | What it changed | What it claimed and how it was shown | Its own "Not proved" | What was found wrong afterwards |
|---|---|---|---|---|---|---|---|---|
| 11-19 00:15 | B122 | A far storm stands as a tower | 0.0.8 | 9465bb34 | clouds | Pictures (Editor) | "how it looks to the user" | B132 the same minute: the horizon crowded with 50 to 90 small storms |
| 11-19 03:57 | B123 | At a great storm's heart the sky closes to the horizon | 0.0.8 | dc664d25 | `Sky.shader` murk | Pictures | "the lower sky is now a fairly even grey... reads as rain or as fog is the user's" | Even grey low sky: same family as B185 |
| 11-19 06:22 / 09:43 / 18:39 | B124, B136, B140 | Storm seas not snow white; no broad white smears and ice-like far patches; no round spray specks in a gale | 0.0.8 | aa63b48e, ee2184e1, 663d5d8d | `Sea.shader`, `Spray.shader`, `FoamStreaks.hlsl` | Pictures and a film's frames | "whether it reads right to the eye" each time | The user 53 min after B124 (B136), 5 h after B136 (B140), then in 0.0.8 (B193) |
| 11-19 13:24 | **B127** | No glaring bright band where sea meets sky; under cloud the horizon goes dim grey; **the sea's last 0.7 degrees take the colour of the sky drawn just above the horizon** | 0.0.8 | b9c36db7 | New: `Sea.shader` `IntoHorizonHaze`; `SkyCommon.hlsl` `DeckAlong`, `DeckGrey`, `HazeUnderDeck`; `SkyFigures.FogDimmed` | A number: the brightest row within 3 degrees of the horizon, 243 to 104. Pictures from `sky.mjs` and `film-weather.mjs` (Editor) | "in play and in motion"; the grey "chosen to look right in these views, not worked out" | (a) 8 minutes later the user, looking at B127's own "after" picture: "the reflection is in the horizon" (B139). (b) Hard-sided sectors (B146). (c) The grey it made is the "uniform grey band" of 0.0.8 (B185) |
| 11-19 15:02 | B137 | A storm's cloud deck not an even grid to the horizon | 0.0.8 | cb5ea0e5 | clouds | Pictures | "in motion (stills only)" | - |
| 11-19 15:53 | **B139** | No false reflection: the sea's far edge takes "the haze", read from a **hidden strip the sky now paints just under the horizon** | 0.0.8 | 6ca609d0 | `Sky.shader` `UnderSeaHorizon`, `AirToSeaHorizon`; `Sea.shader` reads 0.004 rad *below* the line; far rain fades 12 to 50 km | Numbers on stills: the dark block's columns 105-115 to 183-217; B127's row numbers kept. Editor stills | "in motion (stills only)" | **The black line on the horizon** the user saw next day (B178): the hidden strip fell inside 176dbb5a's black. Bisected to this commit by B178 |
| 11-19 16:41 | B138 | The low sun breaks through under a storm; also "no steps in the grey" (hard grey arcs B127 left) | 0.0.8 | 81ceff63 | `SkyCommon.hlsl` deck fade | Pictures, one film | "in motion beyond the one film" | - |
| 11-19 17:53 | B146 | No hard-sided grey sectors along the horizon (left by B127) | 0.0.8 | fdb67ecd | `SkyCommon.hlsl` `DeckAcross` (coarser map far off) | A number: largest colour step between neighbouring columns along the horizon (e.g. sky 6/31 to 5/17). Editor stills | "in motion (stills only)" | The number rewards evenness: a perfectly uniform grey band scores best. That band is what the user called broken in 0.0.8 |
| 11-20 03:40 | B148 | The forest island seen from far off in its own haze | 0.0.8 | de1db85a | New `FarIsland.shader`, `FarCap.shader`, `FarRain.shader`, `FarAir.hlsl` | Pictures | "how it looks to a person" | B164: every other island vanished in the fog at 2 km |
| 11-20 08:01 | B164 | Every island seen far off; the sea takes the far air; **two more cases in the sea's far edge**: far land is mirrored instead of haze, and the sea is forced into haze from 4 to 5.8 km to hide the mesh's edge | 0.0.8 | 7b67c652 | `Sea.shader` `HorizonLandFrom`, `HorizonMirrorOver`, `SeaEdgeHazedFrom/To` | Pictures (Editor) | "how it looks to a person, above all the sea's new look from high ground" | Pale palms between 1 and 2 km (B167), found the next minute; the user "saw far islands floating on a pale band" during the task |
| 11-20 09:19 | B166 | One owner of the air (the look unchanged) | 0.0.8 | dcd65404 | `Air.cs`, `AirInPlay.cs` | The air's numbers bit for bit against the old formulas. LOG: "0 of 13 far-island pictures identical between two runs on one commit", so pictures could not be the proof | Out of Play mode not looked at | - |
| 11-20 10:14 | B167 | One model of the air in every shader; the sea's far edge now by what the air hides, not a fixed 0.7 degrees | 0.0.8 | 6b897253 | New `Air.hlsl`; 10 shaders off Unity's fog | Numbers against the old formulas; pictures | "not looked at in a build"; "the sky does not yet use `AirSeen`" | So there are still two airs: the sky's own and everyone else's (`AirSeen` is in 7 shaders, not `Sky.shader` or `SkyCommon.hlsl`). The clear air's reach (30 km) was the "too much fog" B242 doubled |
| 11-20 10:59 | B168 | One far-shape drawer; every island seen from far off | 0.0.8 | 2e6873a8 | `FarShapes`, `Reach` | Core tests, pictures | "the look over a whole crossing in motion... not filmed" | B181's pale box on the horizon |
| 11-20 19:46 | B175 | The world's size as one dial | 0.0.8 | e132312f | `Air.hlsl` `WorldBend`; `CloudFeature.SeaHidesBelow` | Core tests, pictures | "when the dial is moved live" | Itself met the black: "the sky's black below the sea now allows for the drop, or a small world showed a black band at its horizon" (LOG). A patch on 176dbb5a |
| 11-20 21:10 | **B178** | No black line on the horizon (the user: "black wave looking things... like we're just missing textures") | 0.0.8 | 1909355e | One line in `Sky.shader`: the hidden strip is drawn before the black (`&& !hazeOnly`) | A count of near-black pixels under light ones in 4 s films: 0.0.7 **32**; before B139 **282**; at B139 1886; **after the mend 382** (grey day), 289, 40, 59. "No line in any." Editor films | "in a build at the very spot the user played (the films are the Editor's)"; "the stills alone never showed it" | **Still in 0.0.8, five hours later** (B192). The count never went back to 282, let alone 32. Its own "after" sheet shows a flat grey slab over the horizon on the "clear day" and the "sunset" (picture `B178/release-against-mended.jpg`, right column); the log put it down to the film tool and "older reasons" |
| 11-20 23:07 | B181 | A new world is 600 km round | 0.0.8 | e5b932b2 | `FarIsland.shader` `ClipBehindTheSea` | Pictures at 600 beside 6,371 km | - | Changed where the horizon is two hours before 0.0.8 was cut and after B178's proof. Found "a one-pixel step where the sea mesh ends" (it is in B204's pictures too). The picture tools went on drawing the earth's size until T27 |
| 11-21 03:18 | **B192** | No black gaps in the waves (the user in 0.0.8) | 0.0.9 | 6bffb8fd | `Sky.shader`: the black becomes the haze dimmed to 0.55 (`SeaHiddenShade`) | "With the sea turned off as a test" the hole is grey-blue not black (picture `B192/sea-gap-before-black-after-haze.jpg`: a test rig, not the fault) | **"The black itself was never caught... the count before and after is 0 and 0, and it proves nothing. Not judged by the user."** | Closed as done. What makes the gap was never found; it would now show dim grey-blue, not black. Not reported again in 0.0.10 |
| 11-21 03:23 | **B185** | By day the horizon not a uniform grey band (the user in 0.0.8) | 0.0.9 | a313d60e | `Sky.shader` `DryDeckHaze` 0.12, `WetDeckHazeFull` 0.3: B127's grey haze turned down under dry cloud | Pictures before/after (Editor). No number | "a thin even strip... is still there... its cause is not found. `sky-horizon-views.txt` and the storm views were not taken again" | The strip (B199), 46 minutes later. The pictures were of the earth's size, not the 600 km players get (LOG B199) |
| 11-21 04:27 | B193 | Far foam sits on the waves you see | 0.0.9 | 5d31a038 | `SeaFoam.compute`, `Sea.UndrawnHeight`, `Spray.cs` | A number: thin foam share by distance (100 m and beyond: 11-16% to none). A film and stills | "Whether it reads better to the eye. In the pictures the change far off is faint... the spray's change is inferred from the code, not measured" | B204 (the "mist" still balls). Before/after stills are near enough the same (picture `B193/fresh-w4-00120-before-top.jpg`) |
| 11-21 04:39 | B194 | The far clouds not streaked | 0.0.9 | 0c1b4f88 | `SkyCommon.hlsl` `EmptyStrideMost` | Pictures only | "still blocky in the game's own setting... a fine grain stays... flat dark lenses low on the horizon stay" | Not judged since. The before/after crops are hard to tell apart; both show a flat wedge shape in the haze at the horizon (picture `B194/east-crop-2x-before-top.jpg`) |
| 11-21 06:36 | B198 | The open canoe does not hide the sea beyond it (found by B192) | 0.0.9 | d8a28598 | `HullMask.shader` | Not looked into | - |
| 11-21 06:51 | **B199** | No thin even grey strip above the sea under overcast (left by B185) | 0.0.9 | ef15bff3 | `Sky.shader`: the hidden strip now also takes the clouds' picture; directions just below level drawn as the sky just above (`OverSeaSeenAt`) | One zoomed view: the strip's rows 95-101 to 115-128. | "the other skies 'unchanged' is by construction... the pictures differ all over from run to run, so a picture diff cannot show it" | **Puts back what B139 took out** (see Part 2). The topic file now says both that the strip has "no cloud" and that it "takes the clouds" (`unity/docs/sky-and-light.md:340` and `:365`) |
| 11-21 07:49 | T27 | The picture tools draw the 600 km world players get | 0.0.9 | 5c8503b2, b6b6aedb | tools | Pixel counts between views | - | Admits every horizon picture from B181 to here was of the wrong world |
| 11-21 08:25 | B204 | Far spray a thin mist, not grey balls | 0.0.9 | e1b15916 | `Spray.shader` `_MIST` | A count of round specks: 307 a second to 41 | "whether it reads as the mist the user means; the wisps are counted nowhere" | The "after" still shows large soft round blobs (picture `B204/wind4-horizon-zoomed-before-above-after-below.jpg`) |
| 11-21 08:50 / 09:54 | T25, B206 | A storm brought to you at sea; the open-sea skip (F9) lands where storms come | 0.0.9 | 43536790, 8cef4719 | tools; the skip | Film; core | "whether 12 km reads right" | T25 found the old skip sat inside the home waters where no storm ever comes |
| 11-21 10:59 / 12:36 | B132, B211 | One storm worth watching; the stormy seas moved out beyond home's horizon (40 to 56 km) | 0.0.9 | 8abc483b, c91960c9 | weather | A table of towers in sight | B211: no pictures from the hilltop | B211 was found by B132, 36 minutes after it |
| 11-21 15:17 | B218 | Whitecaps grow with the wind (then "halfway back") | 0.0.9 | 0655d93f | sea | Not looked into | T43: "the whitecaps view shows round white blots on the sea near the eye (spray specks? not looked into)" |
| 11-22 01:57 | T44 | Guards: each playtest problem a pass or fail | none yet | 4f1648d5 | `tools/guards/horizon.mjs`, `horizon.py`, `far.mjs` | The guards fail before the fixes | "`horizon`... limits are set before their fixes, from the failing number" | The horizon guard's failing number was noise (Part 3) |
| 11-22 02:10 | T43 | Golden views: 24 fixed views against pictures the user approves | none yet | 781d9105 | `tools/golden.*` | Two takes agree; a fog laid over moves 22 of 24 | "The goldens are not approved" | `docs/golden/` is empty at the tip: every view "waits" and fails nothing |
| 11-22 02:16 | T42 | The nightly run | none yet | 9b772422 + 3 | `tools/nightly.mjs` | Two nights ran | - | Its first summary line says "golden views as approved" when none were (`C:\Users\Andrew\Nightly\summary.md`, first line; mended in 88cd23e6) |
| 11-22 02:11 (merged 03:59) | **B242** | Much less fog: see twice as far | none yet | cde56011 | `Air.cs` (reach 30 to 60 km clear, 9 to 18 damp), `Fog.cs`, `SkyFog.cs` | Core numbers: half lost at 20.6 to 41.2 km clear, 6.2 to 12.5 grey. The `far` guard 1.0 to 2.0 | "whether it is 'about right' is the user's eyes" | Not played yet. The before/after pictures at 1.3 km are near enough the same (pictures `B242/sea-grey-...`, `sea-clear-...`) |
| 11-22 04:37 | **B239** | The horizon clean behind near things (the user in 0.0.10: "muddy and uneven... looking through another character or tree") | none | e856a760 (the guard only; no game code) | `tools/guards/horizon.*` reworked | The reworked guard reads 0.06 on the unchanged game | **"The user's muddy horizon is not reproduced."** Not tried: a build at Low detail, a rocking camera, another raft, three players | **Blocked.** A draft that makes the sea look sideways for open sky is on `task/mac-B91-B239-wip` (c2028b72), not merged |

Not built, still on the list: B111 (the fog bank seen rolling in), B121 (dark dashes on the glass at the horizon,
the oldest sighting of the black), B128 (cloud edges dotted), B135 (a great storm spreads wide), B238 (a low sun
that glows).

---

## Part 2. The chains

### How the seam is built at the tip (what all the chains hang on)

- The sea's mesh reaches 6 km (`Reach.SeaReach`). Past it, and wherever the sea has a gap, what you see is the sky.
- The sky, for the game's camera, paints three different things below level (`Sky.shader:166-170`):
  1. from just under the horizon line to a little lower (0.0005 to 0.008 rad under it): "the hidden strip", the sky
     as it is a quarter of a degree *over* the horizon, with no sun, moon or stars (B139), with clouds (B199);
  2. below the line the sea is expected to cover (`_SeaHidesBelow`): a flat colour, black from 11-16 to 11-21, since
     B192 the haze's colour at 0.55;
  3. between level and the strip: the sky just over the horizon (B199).
- The sea, for each far pixel, looks up the hidden strip **on the screen** on its own bearing and blends toward
  what it finds there (`Sea.shader:419-427`). If that spot is off the screen it uses one flat grey
  (`Sea.shader:420`); if something near stands in front of that spot it uses the same flat grey (`:427`); if far
  land stands over it, it copies the land (`:428-435`).

So the far sea's colour depends on what else is on the screen at another place. That cannot be right in every
case, and the cases it gets wrong are the user's list.

No decision record (`docs/adr/`) covers this; the five ADRs that mention haze or the horizon are about weather
and islands.

### Chain A: black patches (black wave shapes, black gaps, dark dashes)

`176dbb5a (11-16, no task) -> B121 (found 11-18, not built) -> B139 (11-19) -> B175's patch (11-20) -> B178 (11-20) -> B192 (11-21)`

| Step | What the cause really was | Removed the cause, or a case on top? |
|---|---|---|
| 176dbb5a | A speed-up: the sky is not drawn where the sea "will" cover it; left black. Won 2 to 9 fps on the Mac (commit message) | The cause itself |
| B90 / B121 | The glass sea copies the screen's sky and the copy lands on the black | Seen and filed; never built |
| B139 | Moved the spot the sea copies from *above* the horizon to *below* it, into the black's territory (`Sea.shader`: `HorizonSkyAbove` became `-dip - HorizonHazeBelow`, 6ca609d0) | Re-broke: this is the commit B178's bisect named |
| B175 | On a small world the black rose above the horizon | A case on top: the black's line "allows for the drop" |
| B178 | The hidden strip sat inside the black when the camera was low against the waves | A case on top: one condition, `&& !hazeOnly` (1909355e). The black stayed |
| B192 | Not found. "The black itself was never caught" (LOG) | Painted over: the black is now dim haze (6bffb8fd). Whatever opens the gap is still there |

Did a later task re-break an earlier fix? Yes: B139 (6ca609d0) re-exposed 176dbb5a's black three days after it
went in. The skip itself is still in the code (`Sky.shader:168`, `CloudPass.shader:66`).

### Chain B: the band at the horizon (bright, then false reflection, then grey, then a strip)

`first sky (bright band, in 0.0.7) -> B127 -> B139 -> B146 -> B138 -> B185 -> B199`

| Step | What the cause really was | Removed or added? |
|---|---|---|
| B127 | Under cloud the low air was lit as clear sky; and "the scene's fog never reaches the drawn sea... why is not known" (LOG) | Added three things: a grey for the low sky under cloud, a dimmer fog colour, and the sea copying the sky off the screen. The unknown was left unknown |
| B139 | B127's copy copied whatever was drawn there, a rain shaft included | Added the hidden strip under the horizon, and a fade for far rain |
| B146 | B127's grey was read from a coarse weather map: hard-sided sectors | Changed how B127's grey is read (smoother). A real fix of that step |
| B138 | B127's grey stepped where its samples crossed the cloud base: grey arcs | Three more fades on B127's grey |
| B185 | B127's grey haze under any cloud made an even grey wall by day | A dial on B127's grey: full only under rain, 0.12 under dry cloud |
| B199 | The hidden strip (B139) had no clouds, so it showed as a flat strip where it is seen directly past the sea's edge | Added the clouds back into the strip, and a third rule for directions just below level |

**B199 undid the point of B139.** B139's spec: the far strip takes "the haze's colour... not whatever the sky
draws above it: no cloud, rain shaft or tower copied into it". Since ef15bff3 the strip the sea copies from
includes the cloud pass's picture a quarter of a degree over the horizon, and that picture is clouds *and rain*
(`Sky.shader:188-196`; `CloudPass.shader:72`, `CloudsAndRain`). What stands between this and the user's "the
reflection is in the horizon" coming back is only the far-rain fade B139 also added. In B199's own "after" picture
the dark cloud columns now run down to the sea line (picture `B199/horizon-before-above-after-below.jpg`, top
pair). Whether a player sees a copy in the water again: **guess**, not shown.

### Chain C: muddy and uneven behind near things

`B127 (the flat-grey fall-back, 11-19) -> kept through B139, B164, B167 -> B239 (0.0.10, blocked)`

- The cause the Mac's lead names is real and is in the code: when a near thing covers the spot the sea copies
  from, the sea uses one flat grey (`Sea.shader:427`). That line is B127's, unchanged since b9c36db7.
- The Mac painted that fall-back magenta and found "only a line a pixel or two high where a trunk's or a hat's edge
  crosses the horizon" (picture `B239/haze-fallback-in-magenta.jpg`: a few magenta dots on the sea line).
- Why that may understate what the user saw (**guess**, from reading the code): how tall the affected band of sea
  is depends on how much the air hides there (`Sea.shader:415`, `share`). In clear air it is a hair. The user
  played 0.0.10 with air half as clear as the tip's (B242 came after), and the guard looks on a fair day, standing
  still, level, in the Editor. A rocking raft tilts the horizon so the covered spot and the sea that uses it are
  no longer in one screen column. The nightly's own films from a build show the horizon through the sail's dotted
  see-through pattern (`work/horizon-history/frames/nightly-eyes-4.png`), where every other pixel is "covered";
  nobody has looked at the seam there.
- Not fixed. The draft adds a 12-step sideways search for open sky (c2028b72): one more special case.

### Chain D: too much haze and fog

`B60 (fog rate) + B66 (fog look) -> B148 (a second air for far islands) -> B164 -> B166 -> B167 (one air) -> B196 -> B242`

- B148 gave far islands their own air because the scene's fog hid everything at 2 km. B164 gave it to the sea.
  B166 and B167 folded both into one. Each was proved by "the numbers match the old formulas bit for bit", which
  shows nothing changed, not that the amount was right.
- B242's causes: the clear air's reach (30 km) and a fog at every site every 20 minutes of play (LOG B242, "found on
  the way"). It changed constants. That is a fix at the cause for the amount.
- Still two airs: the sky keeps its own haze, murk and fog (`Sky.shader:209-225`) and does not use the shared
  model. B167 said so ("the sky does not yet use `AirSeen` along the ray").

### Chain E: far foam and spray

`far foam first pass (11-14/15) -> B124 -> B136 -> B140 -> B193 -> B204 -> (T43: "round white blots... not looked into")`

Each step changed the look of one kind of white. B193 found a real mismatch (foam worked out from waves the far
mesh does not draw) and removed it. B204 swapped far round specks for stretched wisps. Neither has been judged by
the user; the pictures show little change (B193) or still show blobs (B204).

### Chain F: far clouds

`one pixel in four a frame (6570f93a) -> B89 (blocky) -> B129 (jumping) -> B137 (grid) -> B194 (streaked) -> B128 (dotted edges, not built)`

B194 found a real cause (the cloud march jumping 1 km at a time far off) and fixed it there. Its own log says the
far clouds are "still blocky" at the game's setting. The half-size, one-in-four tracing that makes them so is
unchanged.

### Chain G: storms standing on the horizon

`B55 -> B101 -> B105 -> B122 -> B132 -> B211`, and the skip that could not reach a storm: `T25 -> B206`. Weather
numbers, proved by tables; each step was found by the one before within minutes to hours.

### Special cases alive at the tip on the sea-sky seam (16)

| # | Where | What | From |
|---|---|---|---|
| 1 | `Sky.shader:168`, `CloudPass.shader:66` | Do not draw the sky where the sea should cover it | 176dbb5a |
| 2 | `CloudFeature.cs:86` | ...moved down by the world's curve | B175 |
| 3 | `Sky.shader:137,168` | ...and painted dim haze, not black | B192 |
| 4 | `Sky.shader:142-146,169` | The hidden strip under the horizon | B139 |
| 5 | `Sky.shader:168` (`!hazeOnly`) | ...drawn before the skip | B178 |
| 6 | `Sky.shader:181,183` | ...with no sun, moon or stars | B139 |
| 7 | `Sky.shader:191-195` | ...but with clouds | B199 |
| 8 | `Sky.shader:170` | Just below level: draw the sky just above | B199 |
| 9 | `Sea.shader:420` | Copy spot off the screen: flat grey | B127 |
| 10 | `Sea.shader:427` | Copy spot covered by a near thing: flat grey | B127 |
| 11 | `Sea.shader:428-435` | Far land over the spot: copy the land | B164 |
| 12 | `Sea.shader:415` (`SeaEdgeHazedFrom/To`) | Force haze 4 to 5.8 km to hide the mesh edge | B164 |
| 13 | `SkyCommon.hlsl` `DeckAlong`/`DeckGrey`/`HazeUnderDeck`, `DeckAcross`, `DeckBelowLeast` | The grey under cloud, its smoothing and fades | B127, B146, B138 |
| 14 | `Sky.shader:138,210-211` | ...full only under rain | B185 |
| 15 | `SkyCommon.hlsl:767-768` | Far rain fades 12 to 50 km | B139 |
| 16 | `FarIsland.shader` `ClipBehindTheSea` | Far shapes cut where the curved sea would hide them | B181 |

None has been taken out. The draft for B239 would be the 17th.

---

## Part 3. Could a check that existed have caught it?

| What the user saw | The task closed just before | The number it closed on | Did that number show the problem? | Was there a check that could have? |
|---|---|---|---|---|
| "The reflection is in the horizon" (11-19, 8 min after B127) | B127 | Brightest row near the horizon 243 to 104 | No. A dark block does not raise the brightest row. | Yes, eyes: the block is in B127's own "after" picture (picture `B127/horizon-before-after.jpg`, third row right) and in its log ("they show faintly in the water's last strip too"). It was closed anyway |
| Hard grey sectors (found by the builder) | B127 | same | No | The column-step measure was written the same afternoon (B146), after the fact |
| "Black wave looking things on the horizon" (11-20) | B139 | Column brightness on four stills | No: "the stills alone never showed it, only a moving camera low over the waves" (LOG B178) | The film tool existed (B125, that morning) and was not used. B139's "Not proved: in motion (stills only)" named the gap |
| "A black background... like a wave is there but not really there" (0.0.8, 5 h after B178) | B178 | Near-black pixels: 382 after, against 282 before the break and 32 in 0.0.7 | It showed the opposite of done: still 35% over the pre-break count, twelve times 0.0.7's | The count itself, read against its own baseline. Also: Editor films, earth-size world; 0.0.8 shipped two hours later with a 600 km world and no new look at the horizon |
| "A uniform grey band all around me... something's broken" (0.0.8) | B127, B146, B178 | B127: a *dimmer* row is better. B146: *smaller* steps along the horizon are better | Both numbers score an even dim grey band as a pass | Eyes: the grey slab is in B127's "after" (hill view) and fills B178's "after" sheet. B178's log saw it and called it "older reasons" |
| Thin grey strip (builder, 46 min after B185) | B185 | None (pictures) | - | B185's own "not proved" named it and it was closed as done with it |
| Foam on waves not there; mist like balls (0.0.8) | B136, B140 | Pictures, a film's frames | - | None existed |
| Far clouds streaked (0.0.8) | B89, B129, B137 | Pictures | - | None existed |
| "Muddy and uneven" behind a player or a tree (0.0.10) | B199 | 16 rows of one zoomed view | No | None existed: every horizon view had nothing in front. The guard came after |
| "Way too much fog" (0.0.10) | B166, B167; B60 | "Bit for bit the same as the old formulas"; fog "about once a day at a place" | No: both prove sameness or a rate nobody turned into minutes of play | A playthrough with a stopwatch |

Patterns:

- **Closed as done on a number that did not show the problem:** B127, B139, B178, B192 (0 and 0, "proves
  nothing", its own words), B185 (no number, strip named and left), B199 ("by construction").
- **Editor, not a build:** every picture, film and count above. The only build measure was frame rate. B167 says
  "not looked at in a build"; B178 says "the films are the Editor's".
- **The wrong world:** from B181 (11-20 23:07) to T27 (11-21 07:49) the picture tools drew the earth's size while
  the game drew 600 km. B185's proof pictures are in that window (LOG B199 says so).
- **Pictures cannot be compared by machine:** "0 of 13 far-island pictures identical between two runs on one
  commit" (LOG B166); "two runs of the same code differ as much as before and after" (LOG B199). So "unchanged
  elsewhere" has been by argument, not by measurement, since 11-20.
- **Stills only:** B137, B139, B146, B138 all say "in motion: not proved". The black line showed only in motion.

### The horizon guard: was it measuring its own noise, and does it measure the horizon now?

**It was. Shown four ways:**

1. Its number moved with nothing changing in the sea or sky: 2.0 when written (LOG T44), 4.23 in the first night,
   4.48 in the second (`C:\Users\Andrew\Nightly\2026-11-22\guards.log:23`, `...-0320\guards.log:23`), 3.84 on the
   Mac (LOG B239). Limit 1.0.
2. Measured by me from the nightly's own pictures (`work/horizon-history/noise.py`): its two pictures of the same
   scene with nobody in front ("without" and "without again") differ, in the band round the horizon, by a mean of
   **4.15 and 4.08 of 255 at noon** (9% of pixels by more than 8), 0.88 and 0.72 at sunset. The guard's failing
   number is the size of that difference.
3. Why: the three pictures were 45 frames apart with the sea running, so whitecaps moved between them; and the
   figure's outline was taken as "where the pictures differ by over 60", which left most of the body inside the
   ring being measured (LOG B239; picture `B239/old-guard-sea-moving.jpg`; old `horizon.py` in e856a760's diff).
4. The Mac's draft fix read 3.80 under the old guard against 3.84 without it: it could not tell a change from none.

The limit itself was never changed (1.0 before and after, e856a760). What changed: the game's time is stopped for
each set of pictures, the outline comes from the thing drawn alone on a flat colour, and a palm was added.

**Does it now measure what it claims?** It is steady now (0.06 on the Mac, 0.093 on the PC, LOG). What it
measures is narrow:

- one still, level camera; time stopped; a fair day; the Editor's window at 1280x720 (`horizon.mjs:43`,
  `editor: true`); a figure 4 m away;
- the mean difference over about 9,500 pixels round the outline. The one real fault it does catch (the flat-grey
  line, "at most 16 of about 9500 ring pixels differ by more than 8") averages to 0.06 and passes. A thin line can
  never fail a mean with a limit of 1.

So today it says "pass" about a problem that was never reproduced, on a task that is blocked. It does not look in
a build, in motion, in haze, at low detail, through the sail, or at another raft.

**The "how far you see" guard (`far`)** reads the air model's own number out of the code in the Editor
(`far.mjs`: `AirInPlay.Written.Seen`), not a picture. It went from fail to pass because B242 doubled two
constants. It guards the constants. The log's line "the guards written before the fixes turned green with them:
the proof they measure the problem, not the code" does not hold for this one.

**The golden views:** none is approved (`docs/golden/` is empty at the tip; `...\Nightly\2026-11-22-0320\golden.log`,
24 lines of "WAITS"), so the compare fails nothing. They are compared 320 pixels wide, where a quarter-degree
strip at the horizon is under one pixel (60 degrees over 180 rows): they could show a wide grey band, not a thin
strip or a black line (**guess** from the arithmetic, not tried).

**The nightly:** two nights, both before B242 and before the guard's rework (9b77242, 9a41618). Same seven guards
failed both nights. Its films are 480x270 and 6 s: a horizon fault of a pixel or two at 1440p is not in them.

---

## Part 4. Counts

- **Tasks that worked on this ground: 46**, plus one commit with no task (176dbb5a), plus 5 filed and not built.
  - the seam, the air, fog, far islands against it (25): B60, B66, B74, B90, B123, B127, B138, B139, B146, B148,
    B164, B166, B167, B168, B175, B178, B181, B185, B192, B196, B198, B199, B239, B242, T27
  - storms on the horizon and the skip (8): B55, B101, B105, B122, B132, B206, B211, T25
  - far clouds (4): B89, B129, B137, B194
  - far foam and spray (6): B124, B136, B140, B193, B204, B218
  - checks built because of it (3): T42, T43, T44
  - 46 backlog files mention "horizon" (48 with the log and the readme).
- **Fixes to an earlier horizon task: 20 of the 46**: B139, B146, B164, B167, B178, B185, B192, B196, B198, B199,
  B239, B242, T27, B101, B132, B211, B206, B136, B140, B204. Three more carried a patch for an earlier one inside
  other work (B138, B175, B181).
- **Days between a "fix" and the same symptom coming back:**
  - seen by the user (9 returns): B127 to B139 8 min; B124 to B136 53 min; B136 to B140 5 h; B178 to B192 5 h;
    B199 to B239 17 h; B139 to B178 1.1 d; B140 to B193 1.3 d; B127 to B185 1.5 d; B167 to B242 1.6 d.
    **Median 0.72 days (17 hours).**
  - with those the builders found themselves (15 returns; adds B122 to B132, B164 to B167, B132 to B211, B185 to
    B199, B193 to B204, B127 to B146): **median 0.10 days (2.4 hours).**
  - These measure how soon someone looked, not how soon it broke: 20 of these tasks went in between 0.0.7 and
    0.0.8 (2.3 days) and were first played together.
- Open at the tip: B192's cause never found; B239 blocked and not reproduced; B121 not built; B199's clouds in the
  strip against B139's intent; nothing since B199 judged by the user except the 0.0.10 playtest.

---

## What I could not reach

- I started no game, build or Editor tool, so nothing here was reproduced on screen; every "what the picture
  shows" is from pictures the builders kept.
- The builders' films for B178 and B192 are "in the PC's scratch folder" (LOG), not in the repo; not found, not
  watched. B193's two films in the repo were not watched (the stills were).
- The user's own build and settings in the 0.0.8 and 0.0.10 playtests (resolution, detail) are not recorded.
- The early sky and far-foam commits (11-14, 11-15) and B55, B89, B101, B105, B129, B198, B218 were read by commit
  message and backlog name only, not by diff or log.
- I did not test the B239 draft branch, nor whether B199 brings a visible copy of rain back into the water.
- Only two nightly runs exist; neither has the reworked guard or B242 in it.
- `docs/HANDOFF.md` and the ADR texts were not read beyond a search for the words.
