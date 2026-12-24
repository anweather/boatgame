# A line changed in the air costs a build 495 forms, not 1,425 (2026-12-24)

One line changed in `Air.hlsl` made a build compile some 2,000 shader forms again: 47 minutes on the Mac, 25 on the PC. A **form** is a shader's pass
compiled for one mix of its keywords, its corners and its pixels each by themselves. Every keyword that can be on or off doubles what it stands on.
No Unity, Mac or PC was used here: the forms are counted (`node tools/measure/shader-forms.mjs --words`), the minutes are reckoned from the Mac's own.

**The count against the Mac's log.** For the houses' colour pass the third round's build compiled 570 forms. The count gives 288 for that pass, and 576 with
one more word that doubles it: in those hours the shader carried first the leaves' light, then the houses' wet, and the join of the two had both. That is
a likely reading, not a proof. The next build's `Builds/shader-forms-<machine>.txt` settles it: it should say 24 for `Boat/Kit, ForwardLit, Fragment`.

## Before and after

Forms that come again when `Air.hlsl` changes, by the pipeline's settings, the scenes' fog, the saved materials and the project's own sieve:

| shader | before | now |
|---|---|---|
| the houses and all built things (Kit) | 328 | 38 |
| palms near by (Palm) | 148 | 20 |
| the land | 112 | 34 |
| the sea | 104 | 26 |
| broken cliffs | 80 | 38 |
| villagers (CrowdPerson) | 74 | 10 |
| the town's ground (TestGround) | 68 | 9 |
| palms far off (PalmStand) | 64 | 15 |
| the sail | 64 | 9 |
| the clouds (CloudPass) | 56 | 56 |
| the skybox | 37 | 37 |
| cliff rock | 34 | 15 |
| forest trees | 28 | 13 |
| all others | 228 | 175 |
| **together** | **1,425** | **495** |

| step, a commit each | forms after it |
|---|---|
| five passes nobody draws; words nobody can turn on | 1,425 (a build's sieve had them already) |
| the sun's shadow in one way, not two | 918 |
| the soft shadow in one way, not two | 732 |
| the scene's fog a branch, not three forms | 598 |
| no fade where nothing fades; a fade for the pixels alone | 530 |
| the lee of an island in every sea | 504 |
| the trodden ground plain code | 495 |
| the air's looks plain code | 495 (the sieve had them) |

**In minutes, reckoned for the Mac:** 12 by the rate of 47 minutes for 2,000 forms, 16 if those 47 minutes were the 1,425 counted here. The dear passes were cut
hardest (the houses' colour 288 to 24, the land's 60 to 10), but the sky's, dear too, not at all. Nobody has built it yet: the next build says.

## Who can turn each word on

**Nobody, so the line is gone:** baked light (seven words; nothing is baked), streamed light probes, decals, light from the screen, a probe that turns, lights by
the corner (Forward+), foveation (a headset), the GPU's own drawing of objects, layers written beside the picture, set qualities of soft shadow, the sun's shadow
in screen space.

**Always on, so it is written in:**

| word | why |
|---|---|
| the sun's shadow in several rings | the pipeline has four, low detail two (`ShadeByDetail`). One ring's word came on only in a frame with no shadow to draw, and there every ring reads "lit" |
| the soft shadow | every light that casts a shadow casts a soft one |
| the scene's fog | not on or off but asked by a number: the game's haze is the air's; only the workbenches and the test ground show Unity's fog |

**Looks, and since when everybody has them:**

| word | what one sees | everybody's since | now |
|---|---|---|---|
| `AIR_LOOKS` | the fog that hides the low sky, the clear water | 23 December, D65 | plain code |
| `SEA_LEE` | calm water behind a high island | 23 December, D66 | plain code |
| `GROUND_NEW` | the trodden ground; on the ground the giant bird's shadow and glowing tracks | 23 December, D66 | plain code |
| `KIT_WET`, `GREAT_SHADOW`, `SEA_MET`, `SKY_STORM`, `SAND_RUNS` | wet houses; the bird's shadow on rock; a whale or a storm in the sea; a storm in the sky; blown sand | 23 and 24 December | stay: each is on only while it can be seen, and costs nothing else |
| `SKY_ALL`, `SEA_ALL_STARS` | every look of the sky and the sea | 23 and 24 December | stay, with the forms beside them (below) |
| `STAND_IN_FADES`, `LOD_FADE_CROSSFADE` | no look: a thing leaves dots out while it fades | | stay where something fades: a shader that may leave a dot out costs every pixel behind it |
| `LAMP_SHADE` | shade by lamplight | not judged | not on this branch |

**The old game (`-nothing-new`)** keeps its sea without the many stars (`SEA_ALL`). The three looks made plain code have a number of their own, 0 in that game:
it asks a few more numbers a pixel of ground and sea than before, so **its frame times are to be taken anew** before a new one is held to them.

**Instancing** stays where it is: a build compiles it only for the five shaders a saved material asks it for, and those draw by it.

## What is proved

- **The same shader, form by form.** Every form a build still holds was expanded by a preprocessor, for Windows and for the Mac, and set beside the form of before
  it stands for; where the text differed, both were compiled and set side by side. Of 1,236 forms (both machines): 912 the same text, 58 the same bytes, 246 the same but
  for where a number they never read lies among the others, 20 changed on purpose (below).
- **All 75 shaders compile** for Windows and the Mac in every mix a build holds (`unity-compile.mjs --shaders`, 1,890 forms; the richest five in pairs of words), and so does
  all the C#. That is Microsoft's newer compiler; the older one, which Unity uses for Windows, is on Windows alone.
- **The benches' pictures are the same to the byte:** a house from its sides (six pictures), an ordinary island from two places, the sea at noon, drawn from the shaders
  of before and of now. The benches stand in for Unity's own shadows, so they do not show the rings or the softness.
- **No form is missing.** A form is asked for only by a word the shader names. A word that was written in or taken out is no longer named, so nothing can ask for the
  other one. The sieve (`VariantsMet`) now asks whether a half of a pass has the live sand's word before it judges by it; else the laid sand's corners would have been thrown out.
- **The core's tests:** every project was run. One test fails, and fails the same on the stack before this work (`ALooksColourIsItsPaintingsMean`, the kit's paint). The islands' joined
  tests ran this machine out of memory before their end: the seven that fell were run again by themselves and pass, as do the forest island's; the rest of that project
  was not seen through. The one Tests project with no answer is `core/Tests` itself. The tools' tests were run for `check/` and `measure/`: one fails there, as before this work.

Not the same as before, on purpose:

- By night in a fog, spray and home's cloud cap seen from above take the fog's colour as all else does: they work their glow out at their corners, and the fog's
  word had been given to the pixels alone.
- The houses' crisp sun shadow asks first whether the sun casts any shadow, so that a night with no sun draws none of it, as before.
- While the giant bird passes, the painted meadow leans in its wind, as the blades of grass already did.
- On the Mac a branch for a headset's foveation is gone from the lit shaders; it was never taken.

## Joining it with what the stack holds since (d92bc1927)

Counted on a trial join thrown away again: the stack costs **1,606** forms a line of `Air.hlsl` today, with this work **550** (the ground underfoot, home's fall and the
cut leaves came in between). Nine files meet. In each shader take this side's lines and keep the other's new word (`GROUND_UNDERFOOT`, `_HOME_FALL`); `RunningSand.EverDrawn`
and its test go, or keep only their `underfoot`; in `LooksCompiled` `Underfoot` stays and `GroundNew` goes. Two shaders are new there, `FallRock` and `CutLeaf`: a test in
`tools/measure/shader-forms.test.mjs` names their lines and says what to write in their place.

### Joined (chore/the-round-after-settled, with the beach's sand, `docs/research/beach-cost/`)

- **Forms: 562** for a line of `Air.hlsl` (550 when first joined; the round's `_ROCK_PLAIN` in `BrokenCliff` brought the other 12). `FallRock` and `CutLeaf` are written the same way. `RunningSand.EverDrawn` is gone:
  the land takes what lies near the eye a piece at a time (`LAND_UNDERFOOT`), so sand runs with it and without it.
- **Sums a dot of the ground** (`tools/ashore-bench`, home's `beach-down` and `beach-walk`, the trodden ground and the new sand on):

| | the round before | joined |
|---|---|---|
| looking down, what lies near the eye on | 9,682 | **3,644** |
| looking down, without it | 8,837 | 3,521 |
| walking, with it | 10,126 | **4,482** |
| walking, without it | 9,068 | 3,961 |
| at one's feet on a home path, with it | 8,465 | 7,169 |

- **Pictures: no dot more than 1 of 255 off** in 25 of the ground (home's beach, wood and path, the jungle, the mangrove, the dry reef, the first cay; 18 with what lies near the eye, 4 of them after rain, and 7 without)
  and the sea bench's wet beach. Before the round's last things on the ground came in, 39 of the ground and 4 of the beach, one with blown sand: the same.
- **Not timed on any card,** and no Unity has built it.
- **Not carried over:** the cut leaves and home's fall rock do not take the giant bird's shadow; they did not on the round either.

## What still waits, dearest first

1. **The sky and the sea with no look, and the sky's mixed looks: 65 more forms, the dearest a build has** (the skybox 64 s, the haze line 61, the trace 43, on a cloud
   machine). Nobody meets them in a game started with nothing typed: `-not all-looks` and `-not cloud-fluff` ask for them, for the tools and for a machine that chokes
   (D65, D66). Without them 430 forms are left. That takes away a way back the user was promised, so it is the user's to say.
2. **A build with `--single-looks`, and the next one without:** `WindowsBuild` throws the whole of Unity's kept shaders away at each change of mind, so each of the two
   compiles everything.
3. **The rest of a build is short:** 34 s on the PC with no shader changed, 16 of them the build itself (`docs/work/baseline-2026-12.md`, before D66). No later summary of a
   PC build's log is in `docs/work`, so what the next longest wait is there is not known; the build's own log says it.

## Found on the way

**The villagers may not be drawn in a built game.** They are drawn by the hundred with a material made as the game runs, and a build leaves out the instanced form of a
shader that no saved material asks it for: what once hid every fish and bird from builds (`Life/CLAUDE.md`). `Boat/Crowd Person` and `Boat/PersonFade` have no saved
material. To see: `INSTANCING_ON` beside `Boat/Crowd Person` in `Builds/shader-forms-<machine>.txt`, or the home village's people in a build. The mend is the fish's: a saved
material with instancing on. It would add some 10 forms.
