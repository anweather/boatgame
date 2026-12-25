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

**Windows** keeps the older one in every release: Direct3D 11 takes nothing else. So a change to a long shader is still tried on the older compiler
before it is merged (`node tools/check/unity-compile.mjs --shaders <name>`), and a form that takes it over a minute is still an error there.

## What the newer one will not take

- **Its kept words.** A variable called `char` is refused ("'char' is a reserved keyword in HLSL"); so are the other names of C.
- **Writing into Unity's own numbers.** `unity_ObjectToWorld = m` in a setup for many drawn at once is refused ("cannot assign to variable ... with
  const-qualified type"). `PalmStand.shader` does this and stays with the older compiler, in a quick build too.
