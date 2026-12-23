# The parts, and how to fit them to a project of another shape

A new project takes the kit as it is (`assets/starter/`, see SKILL.md) and does not need this page. Read it when a project exists already, or wants other folders: lay a game out with the kit beside it, copy the parts over, and change the paths at the top of `tools/lib.mjs`. Do not write the translator again.

## Contents

1. The folders
2. The stand-ins for Unity's math types
3. The assembly in Unity
4. C# to JavaScript
5. The page and its sliders
6. The checks
7. The order to do it in

## 1. The folders

```
unity/Assets/<Game>/Rules/     the plain C#: the one home of every rule, with its .asmdef
unity/Assets/<Game>/Play/      the thin components
core/UnityMath/                the stand-ins (Vector3, Mathf ...)
core/Rules/, core/Tests/       plain .NET: compiles the stand-ins and unity/Assets/<Game>/Rules, and tests them
page/                          what the browser runs; page/things/ a card each; page/made/ is made, never edited
tools/                         turn, see, new-thing, check, share, picture, as-unity
CLAUDE.md                      says all this to whoever builds next
```

The C# lives inside the Unity project because Unity will not compile what lies outside `Assets/`. The .NET project reaches in and takes the same files (`<Compile Include="../../unity/Assets/<Game>/Rules/**/*.cs" />`).

`LangVersion` 9.0 is what Unity 6 compiles. Leave it out and a rule passes every test and then fails in Unity.

## 2. The stand-ins for Unity's math types

A rule says `using UnityEngine;` and writes `Vector3` and `Mathf`, as Unity code does. In .NET and on the page there is no Unity, so `core/UnityMath/` has files with the same names in the same namespace. The kit has `Vector2`, `Vector3`, `Vector4`, `Vector2Int`, `Quaternion`, `Color`, `Color32`, `Mathf` and the attributes `SerializeField`, `Range`, `Header`, `Tooltip`; add another type the day a rule wants it.

Write them in single precision with Unity's own formulas, operator for operator: a `Mathf.Lerp` that forgets to clamp gives different numbers in the two worlds, and the difference shows up months later as a bug nobody can find. Compare them once with values from the real Editor: the kit's were worked out from the formulas and never were.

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

The kit's translator is `tools/turn/`. What to know about it:

- It **refuses by file and line what it does not know**, so a page never runs something half right. When it refuses, the page keeps the last rule that worked and shows the refusal.
- It gets right the corners where the two languages part: whole numbers that wrap at 32 bits, sums cut to single precision (`Math.fround`), structs that are copied and not shared, the order of a `Dictionary` after something is taken out, halves rounded to even, characters as numbers. `tools/turn/corners/` holds them against .NET at every check; add a corner there when you teach it something.
- It refuses, and a rule had better not use: `async`, `yield`, reflection, virtual methods, generics of one's own, building strings in a step, most of Linq. None of them belongs in a rule that runs every frame anyway.

## 5. The page and its sliders

`page/play.js` takes the input and asks the rules, `page/draw.js` draws in plain WebGL2, `page/main.js` is the page at home with its sliders. No framework: each one costs start-up time.

- `tools/see.mjs` serves it on this machine only, turns a saved file and tells the page, which takes the rule at its next frame **and keeps its state**. A page that starts over at every change is half as useful.
- **The sliders:** every `public const float` or `int` with a plain number behind it, one a line; `[Range(a, b)]` gives the slider its ends. Turning one tries the number and writes nothing. **Keep** writes that number into the .cs file and nothing else. **Back** undoes it. What is shared has none.
- **Draw the thing being decided.** The distance at which a bird startles is much easier to tune when it is a ring on the ground.
- **From where the player is.** A rule that looks right from above is often wrong from 1.6 m. Begin with the eye.
- **Phones:** left half of the screen walks, right half looks, one button. Try 390 by 844.

## 6. The checks

`node tools/check.mjs`: no rule asks Unity, the tests, every rule through the translator, the same numbers in both to the last bit, every card run for two seconds. It says all that is wrong, not only the first. It takes a few seconds; over twenty, and people stop running it. `node tools/as-unity.mjs` compiles against Unity's own assemblies without the Editor, and finds the C# that .NET takes and Unity does not. It knows Unity's own modules; packages only once the project was opened in Unity.

## 7. The order to do it in

1. `core/`: the stand-ins and the .NET project, over one folder of plain C# that is in the project already.
2. `tools/lib.mjs` with your paths, then `node tools/turn.mjs`: read what it refuses, and move that out of the rules or teach it.
3. `page/` with one card. Save a number, see it change. Turn a slider, Keep, look at the .cs file.
4. The component in Unity that calls the same rule, in ten lines.
5. `check.mjs`, and `CLAUDE.md` from the kit's, in the project's words. Then the game.
