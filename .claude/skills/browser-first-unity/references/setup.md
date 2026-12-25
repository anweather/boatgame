# Setting it up by hand

What a project needs so that one C# file runs in Unity, in a plain test and in a browser. The working example this comes from is the boat game (github.com/anweather/boatgame): `core/`, `tools/walk-code/` and `tools/walk-page/`. Copy from there what fits rather than writing it again; the translator above all.

## Contents

1. The folders
2. The stand-ins for Unity's math types
3. The assembly in Unity
4. C# to JavaScript
5. The page and its sliders
6. The checks
7. The first hour

## 1. The folders

```
Game/
  unity/                          the Unity project
    Assets/Game/Rules/            the plain C#: this is the one home of every rule
      Game.Rules.asmdef
    Assets/Game/Play/             the thin components
  core/                           plain .NET, no Unity
    UnityMath/                    the stand-ins (Vector3, Mathf ...)
    Rules/Rules.csproj            compiles UnityMath/*.cs and ../../unity/Assets/Game/Rules/**/*.cs
    Tests/                        the rules' tests
  page/                           what the browser runs: index.html, draw.js, rules.js (made, never edited)
  tools/
    turn/                         C# to JavaScript
    see.mjs                       opens the page, turns a saved file, writes a slider back
    new-thing.mjs                 makes a rule, its test, its component and its card on the page
    check.mjs                     everything that must be true, one command
  CLAUDE.md                       says all this to whoever builds next
```

The C# lives inside the Unity project because Unity will not compile what lies outside `Assets/`. The .NET project reaches in and takes the same files:

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup><TargetFramework>net8.0</TargetFramework><LangVersion>9.0</LangVersion><Nullable>disable</Nullable></PropertyGroup>
  <ItemGroup>
    <Compile Include="../UnityMath/*.cs" />
    <Compile Include="../../unity/Assets/Game/Rules/**/*.cs" />
  </ItemGroup>
</Project>
```

`LangVersion` 9.0 is what Unity 6 compiles. Leave it out and a rule passes every test and then fails in Unity.

## 2. The stand-ins for Unity's math types

A rule says `using UnityEngine;` and writes `Vector3` and `Mathf`, as Unity code does. In .NET and on the page there is no Unity, so `core/UnityMath/` has files with the same names in the same namespace: `Vector2`, `Vector3`, `Vector4`, `Vector2Int`, `Quaternion`, `Matrix4x4`, `Color`, `Color32`, `Mathf`, and empty attributes (`SerializeField`, `Range`, `Header`).

Write them in single precision with Unity's own formulas, operator for operator: a `Mathf.Lerp` that forgets to clamp gives different numbers in the two worlds, and the difference shows up months later as a bug nobody can find. Test each against values taken once from the real Editor.

They must never be inside `Assets/`, or Unity sees two of each.

## 3. The assembly in Unity

`Game.Rules.asmdef` references nothing of the game's and no package. The compiler then helps: a rule that wants a component of the game cannot name it. (`noEngineReferences` would also keep out `Vector3`, so leave it off and let a check refuse the rest: see enforce.md.)

## 4. C# to JavaScript

Three ways were measured in December 2026 on the same three files:

| | A saved number is on the page after | Sent | A second more at the start? | When |
|---|---|---|---|---|
| **A small translator of one's own** (Roslyn reads the C#, writes JavaScript) | 0.23 to 0.39 s | 6 KB | no | the default |
| .NET's own WebAssembly | needs a publish: 37 s or more | 0.9 MB | yes, and 27 MB of memory | a rule that uses a great deal of C# the translator refuses |
| The same, compiled ahead | 53 s | 1.8 MB | yes | heavy sums, a hundred bodies a frame |

Take the translator from the boat game's `tools/walk-code/Turner/` (branch `feature/one-set-of-rules` until it is on the main line). What to know about it:

- It writes only the methods that are reached from the ones asked for, and **refuses by file and line what it does not know**, so a page never runs something half right. When it refuses, the page keeps the last rule that worked.
- The corners where the two languages part, and which it gets right: whole numbers that wrap at 32 bits, sums cut to single precision (`Math.fround`), structs that are copied and not shared, the order of a `Dictionary` after something is taken out, halves rounded to even, characters as numbers.
- What a rule had better not use, because it is slow to translate, slow to run in Unity, or both: Linq, `async`, reflection, `string` building in a step, `yield`. None of them belongs in a rule that runs every frame anyway.

Hold it with a test that runs a few thousand steps in .NET and on the page and compares every number **to the last bit** (`Same/` in the boat game). Leave sines and exponents out of what must agree between machines.

## 5. The page and its sliders

One HTML file, one drawing file in plain WebGL2 (or canvas, for a rule on a plane), and the made `rules.js`. No framework is needed, and each one costs start-up time.

- `tools/see.mjs` serves it on this machine only, watches `Rules/`, turns a saved file and tells the page, which swaps the rule at its next frame and keeps its state. A page that starts over at every change is half as useful.
- **The drawer:** every `public const float` and every field of a settings struct of the running files, by file, with a slider about its value. Turning one changes the walk at once. **Keep** writes the number into the .cs file, that number and nothing else. **Back** undoes it. Only the page served on this machine may have it.
- **Draw plainly.** Bodies as capsules with a nose, so that one sees which way they look. The ground as a grid in metres. The thing being decided as a line or a ring on the ground: the distance at which a gull startles is much easier to tune when it can be seen.
- **From where the player is.** A rule that looks right from above is often wrong from 1.6 m. Offer both, begin with the eye.
- **Phones:** left half of the screen walks, right half looks, one button. Test at 390 by 844.

To share it, put the page's files anywhere that serves plain files, or publish it as an artifact and let its owner share the link. Send the made files only; the drawer stays at home.

## 6. The checks

`node tools/check.mjs` runs, in this order, and stops at the first that fails: the .NET build, the rules' tests, the translator over every rule, the same numbers in both, and the checks of enforce.md. Under twenty seconds, or people stop running it. Then, where one can be had, a compile against Unity's own assemblies without the Editor (the boat game's `tools/check/unity-compile.mjs` does it in a minute the first time and seconds after): it finds the C# that .NET takes and Unity does not.

## 7. The first hour

1. The folders, the stand-ins, the .NET project with one test that adds two vectors.
2. The translator, and one rule through it: something that follows the pointer.
3. The page draws it. Save a number, see it change.
4. The drawer: one slider, Keep, and look at the .cs file.
5. The same rule in Unity behind a component of ten lines.
6. `CLAUDE.md`: the table of what lives where, the loop, the commands.

Only then the game.
