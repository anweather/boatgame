# A starter kit: a Unity game that begins in the browser

```sh
node start.mjs <folder> <GameName>
cd <folder>
node tools/see.mjs
```

A few seconds later a page is open with a flock that flees, a crag to climb and a jump to feel, all moved by C# files that Unity compiles unchanged. The game's own `README.md` has the first hour; its `CLAUDE.md` tells whoever builds next how it is done.

**It needs** Node 22 or later and the .NET SDK, 8 or later. The tests fetch xunit from NuGet the first time; the page fetches nothing. Unity 6 only for the last step. `start.mjs` only copies `template/` and puts the name in: nothing refers back to this folder.

## Where each part comes from

From the boat game (github.com/anweather/boatgame), made small and free of that game:

| Part | From | What changed |
|---|---|---|
| `tools/turn/` | `tools/walk-code/Turner` | takes every public type under Rules instead of a list; reports C#'s own errors first; uses the compiler inside the .NET SDK, so it fetches no package; takes a file's text as a line, so a slider is tried without saving |
| `tools/turn/corners/` | `tools/walk-code/Same` | its two files of corner cases, without the game's words |
| `core/UnityMath/` | `core/UnityMath` | only what a rule wants; added `MoveTowards`, `MoveTowardsAngle`, `SmoothDamp`, `Reflect`, `Project`, `Color ==` |
| `tools/as-unity.mjs`, `unity-archive.mjs` | `tools/check/unity-compile` | the C# only: no shaders, no packages' sources, no `.meta` check |
| "a rule may not ask Unity" in `tools/lib.mjs` | the idea of `tools/work/lint.mjs` | written anew, says what to do instead |
| page, server, cards, sliders, sharing, pictures, the three samples, the Unity side | nowhere | new |

## What it cannot do

- **No Unity has opened it.** Its C# is compiled against Unity 6000.3's own assemblies, for the Editor and a build. The scene, the shader and the input have never run in the Editor.
- **The turner knows a part of C#.** It refuses, by file and line: generic types of one's own, virtual and abstract methods, records, `async`, `yield`, `try`, arrays of more than one way, numbers written to a format, most of Linq. A rule seldom wants them.
- **The stand-ins' values** are worked out from Unity's published formulas, and were not compared with an Editor here. `PerlinNoise`, `Matrix4x4`, `Bounds`, `Ray` and `AnimationCurve` are not there: add a file to `core/UnityMath` when a rule wants one.
- **Sines and powers** agree in all the kept runs, after rounding to a `float`. That is likely everywhere, and promised nowhere: do not build a network game on it.
- **One field, one walker, on heights:** something to walk under has to answer by the height of one's feet (the guide says how), no walls thinner than a step of the walk, no sound.
- **A file put back with its old date** is not built again by .NET, and `check` then speaks of the old one: save it once more.
- Tried on Linux with .NET 8 and Chromium, and on Windows 11 with .NET 10 and Chromium: laid out, checked, walked, a new thing made, shared, compiled against an installed Unity 6000.3. macOS, Safari and Firefox are written for and untried.
- **A number too large for the kind it is cut to** (`(int)1e10f`) is not held: .NET 8 and .NET 10 themselves give different answers there. A rule had better clamp first.

## Changing the kit

Change `template/`, then lay a game out in an empty folder and run `node tools/check.mjs`, `node tools/as-unity.mjs` and `node tools/new-thing.mjs Owl` there. `template/guide.md` becomes the game's `CLAUDE.md` and `template/gitignore` its `.gitignore`, so that neither does anything here.
