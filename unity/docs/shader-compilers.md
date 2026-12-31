# The two shader compilers

Unity compiles a shader's text by one of two compilers. **The older one** (Microsoft's fxc, `D3DCompiler_47`) is what it takes when nothing is said, for
Metal too. **The newer one** (dxc) is asked for by a line in each program, `#pragma use_dxc metal`, before a compute shader's first kernel or under `HLSLPROGRAM`.

## A build one only tries, on a Mac

```
node tools/make/quick-shaders.mjs on      every shader but one asks the newer compiler
node tools/make/build.mjs                 the whole game, every shader compiled anew: 6 to 8 minutes, not 45 to 60 (24 December 2026)
node tools/make/quick-shaders.mjs off     before anything is committed; Tests.Materials fails a commit that forgets it
```

The houses' 576 forms take 33 seconds so and 18 minutes by the older one. The picture is the same to the eye (one of 255 apart on the mean over the golden
views, none moved), so what is asked of a build (does it run, does it look right, do two players agree) may be asked of a quick one. **Its times may not:**

| 2560x1440, whole, ms | older | newer everywhere |
|---|---|---|
| deck / aboard, fair | 33.0 / 38.7 | 42.6 / 44.1 |
| village / dock by night | 28.3 / 47.7 | 34.4 / 57.3 |
| fair sea / sunset / looking down | 54.0 / 59.8 / 54.4 | 59.1 / 65.1 / 59.6 |
| storm near / surf | 76.2 / 59.9 | 63.7 / 57.2 |

## What asks for it for good

`Sky.shader`, `CloudPass.shader` and the sky's three jobs (`CloudTrace`, `LowSunRays`, `SkyAmbient`): the older one refuses the first two with everything on
(X8000), and the clouds of a storm near by are drawn quicker. Another may join them when it is timed and is no slower: `Tests.Materials/NewerCompilerTests.cs` holds the list.

**It costs by night what it gains in a storm, and `CloudTrace` alone does both** (24 December 2026). Three kept builds, ms a picture:

| 2560x1440, whole, ms | the three jobs older | the three newer | `CloudTrace` alone newer |
|---|---|---|---|
| dock / village by night | 47.5 / 28.5 | 51.3 / 32.3 | 51.0 / 32.3 |
| deck | 32.8 | 39.3 | 39.2 |
| storm near / fair sea | 75.7 / 54.2 | 62.1 / 55.2 | 61.9 / 55.2 |

Each number is the mean of four starts, the builds in turn, one view a start, on an M2 Pro with nothing else running; the four lie within 0.6 ms. The game got 40 seconds to settle
(`bench.mjs 2560 1440 <out.csv> -bench-views <view> -bench-seconds 10 -bench-settle 40 -all-new`, `settings.picture=100`): it is still making the village before that. With the usual 6 the dock is slower
too (52.5 for 48.7, one pair). So `LowSunRays` and `SkyAmbient` make no difference in these five views (none has a low sun: not timed), and no split
of the three keeps the storm's gain without the night's loss: all three stay with the newer one.

**Windows** keeps the older one in every release: Direct3D 11 takes nothing else. So a change to a long shader is still tried on the older compiler
before it is merged (`node tools/check/unity-compile.mjs --shaders <name>`), and a form that takes it over a minute is still an error there.

**What the older one refuses by whim (X8000, "source component N in temp not initialized"):** the clouds' trace stands near an edge for it. On 25 December three ways of writing one line of the rain (`Rain`, `SkyCommon.hlsl`) that
give the same numbers were tried: called always, called with no steps, called behind a `[branch]`; only the last one builds. `unity-compile --shaders` says X8000 of `SKY_MIXED` where Unity does not, and passed one of the two Unity refuses, so **only a build in Unity is the word**:
`make/build.mjs` names each refused form and calls the build not built; once a clone has its shaders compiled, a change to the sky builds in three and a half minutes.

**On Linux, how long (25 December 2026, two cores for it, under Wine):** a form of the clouds' `Trace` or `Line` with every look on takes 5 to 7 minutes, `Sky.shader`'s two fullest 10 and 11, a lit
land, sea or house form 1 to 8. With tests on the same cores a form came to 590 seconds, and at 600 `unity-compile` gives up and calls it an error, as it would those two of `Sky.shader`: give it cores of its own (`taskset -c 0,1`) and, for them, a longer `givenUp` (`unity-compile/shaders.mjs`).

## What the newer one will not take

- **Its kept words.** A variable called `char` is refused ("'char' is a reserved keyword in HLSL"); so are the other names of C.
- **Writing into Unity's own numbers.** `unity_ObjectToWorld = m` in a setup for many drawn at once is refused ("cannot assign to variable ... with
  const-qualified type"). `PalmStand.shader` does this and stays with the older compiler, in a quick build too.

## The forms a build leaves out

Unity compiles a shader once for every mix of its keywords, and a build waits for each. `VariantsMet` leaves out those the game never draws: a single look
of the sky or the sea, the land's impossible mixes, and the rules of `Editor/FormsNeverMet.cs`, each with its reason and the form drawn in its place:

- **fog of another kind** (none, `FOG_EXP`, a straight line): the game has `FOG_EXP2`. The kit's workbenches have no fog, whose numbers are then nought, so the same form
  draws none. The city's test ground keeps its `FOG_EXP`: it is pictured in the Editor alone, which leaves nothing out; in a build (`-scene CityTestGround`) its haze is thinner;
- **the sun's rings with a hard edge:** the sun's shadow is soft or there is none. `_MAIN_LIGHT_SHADOWS` by itself stays, with and without the soft word: a night with no
  moon asks for it, and a fire that throws shadows then turns the soft word on;
- **many in one draw with no sky in them:** only the water below the ship's deck has the sky taken out, and it is drawn once;
- **a broken cliff many in one draw** but the Evening Door's rock, unfaded: its loose stones alone are drawn so, and the other rock's materials no longer ask for it (`BrokenCliffsStep.LookOf`);
- **gravel by a stream** where nothing lies near the eye: a stream is put on the near ground's material alone.

**A play build** (`node tools/make/build.mjs --mountain --played [<folder of start files>]`) is asked for by its start files and nothing else. What they all type (`-no-stripes -clear-evening -high-clouds`), what everybody has (the low
haze, the many stars, a dark night with no moon) and the looks of the sky and the sea are then always on (`AllNew.AlwaysInPlay`, `BOAT_PLAYED`), whatever is typed, and the forms without them are not compiled (`FormsNeverMet.InPlay`). The tool stops if a start file asks for something else.
Such a build cannot be compared with `-not all-looks` or `-not low-haze`, and no release can ship it. `core/Tests/FormsAskedTests.cs` walks every switch, setting, weather and place and looks for each form asked for in both kinds of build.

| forms, colour pass, `shader-forms.mjs` | before | plain | `--played` |
|---|---|---|---|
| broken cliffs | 448 | 224 | 112 |
| the clouds' trace, the haze's line | 80, 12 | 80, 12 | 16, 4 |
| the skybox | 60 | 60 | 6 |
| the land | 120 | 100 | 50 |
| the sea | 80 | 80 | 24 |
| all shaders, every pass | 1,860 | 1,585 | 1,001 |

| a quick build of develop, every form anew (24 December 2026) | before | with the rules |
|---|---|---|
| forms asked for | 3254 | 2192 |
| the houses' (`Boat/Kit`, colour) | 576 | 108 |
| processor seconds, the newer compiler | 851 | 461 |
| the same forms by the older one, reckoned from a kept build's seconds a form | 35,200 (some 58 min) | 19,800 (some 33 min) |

**A passing look needs no word of its own.** The milky sea before a fresh fall of chalk had one, and it doubled the sea's pixels, 40 forms to 80 by `shader-forms.mjs` (#1764). It now comes with `SEA_MET`, the word for whatever is met for a
while (`LooksCompiled`), behind a `[branch]` on its own number: +7 sums a pixel of 4,242 in a storm with no milk, +154 of 6,434 in the milk, nothing elsewhere. Whoever wears that word leaves its numbers at nought when it goes. `SeaLooksTests` holds the count.

`core/Tests/FormsNeverMetTests.cs` reads the scenes, materials and code for what the reasons rest on. **Change a rule** (and its double in `tools/lib/forms-never-met.mjs`)**, and raise the number in
`VariantsMet`'s `[BuildCallbackVersion]`:** without it Unity keeps what it left out until the shader itself changes.

**Is a form ever met?** Set `PlayerSettings.strictShaderVariantMatching = true` in `WindowsBuild.Build` for a build one only tries (never commit it) and play it: the game's log then
says `Shader X, ... variant Y not found` once for each form asked for and not there; without it Unity draws the nearest one and says nothing. Run the views with `--game -all-new` too.
