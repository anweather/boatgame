---
name: browser-first-unity
description: "The default way to build anything in a Unity game: write the rule or the shape as plain C# with no Unity component, see it and tune it in a browser page (WebGL) within seconds, then let the very same C# files run in Unity behind a thin component. Use this whenever a Unity project is started, set up or planned, and whenever a mechanic, behaviour, AI, movement, camera rule, crowd, level or place, procedural shape, economy or game feel is to be prototyped, tuned, changed or added in a Unity codebase, even if the user only says 'add gulls that fly off when you come near', 'make the boat feel heavier', 'new Unity project' or 'let me try an idea', and never mentions a browser. Also use it when somebody wants to share a playable prototype by link, says Unity is slow to iterate in, or asks how to keep game logic out of MonoBehaviours."
---

# Browser first, the same C# in Unity

## Why

An idea is worth as much as the number of times it can be tried in an hour. In Unity a try costs an import, a domain reload, a scene and a click on Play: minutes. In a browser page that runs the game's own C# a try costs a save: about a third of a second. Nothing is written twice, because the file that was tuned is the file Unity compiles.

So the browser is where things are found out, and Unity is where they are put together. Open the Editor when there is something in it that only the Editor can show.

## The one rule that makes it work

**A rule is plain C#: numbers in, numbers out.** It may use `Vector2`, `Vector3`, `Quaternion`, `Mathf`, `Color`, arrays, `List`, `Dictionary`, structs and its own types. It may not know a `GameObject`, a `Transform`, a `MonoBehaviour`, `Time`, `Physics`, `Random` or `Input`: what it needs from the world is handed to it, and what it decides is handed back.

Everything else follows from this. A rule like that runs in Unity, in a plain .NET test in milliseconds, and in a browser. A rule that asks Unity a question itself runs in one place only and is tuned in minutes, not seconds.

| What it is | Where it lives | Seen in |
|---|---|---|
| **Rule:** how something moves, decides, costs, waits, speaks | plain C#, with its numbers as named constants or a settings struct | the page, with a slider for each number |
| **Shape:** a level, a building, a creature's body made by code | plain C# that returns vertices, triangles and colours | the page, drawn as it is |
| **Glue:** reads input, the clock and colliders, calls the rule, moves the `Transform`, uploads the mesh | one thin `MonoBehaviour` a thing, no decision in it | Unity |
| **Look:** final shaders, particles, post-processing, sound mix | Unity | Unity; on the page a plain stand-in |

## The loop

1. **Say what one should see**, in a sentence somebody at the screen could check: "walk at a gull and it lifts off before you can touch it, and lands behind you."
2. **Write the rule** in one plain file with a step function (`Step(state, seen, dt)`), its numbers at the top with names that say what they do.
3. **Put it on the page** with the plainest drawing that shows it: capsules, boxes, lines on the ground. No art. If the question is about a place, draw the shape the C# makes.
4. **Tune with the sliders** until the sentence in step 1 is true, and keep the numbers: they are written back into the C# file.
5. **Pin it with a test**: a few hundred steps in plain .NET, and what must never happen (nobody stuck, nothing through a wall). Fast enough to run at every save.
6. **Send the link** if somebody else should feel it. A page runs on a phone; a build does not.
7. **Then Unity:** the thin component, the real look, and only what the page could not tell: weight, sound, frame time, the feel of a stick.

Whoever comes back to change the number a month later starts at step 4, not in the Editor.

## Starting a new Unity project

If `assets/starter/` is beside this file, use it: `node assets/starter/start.mjs <folder> <GameName>` lays the whole thing out, with one small rule that already runs in all three places. Read its `README.md`, then replace the sample.

If it is not there yet, or the project has a shape of its own, set it up by [references/setup.md](references/setup.md): folders, the stand-ins for Unity's math types, the C#-to-JavaScript step, the page with its sliders, the checks. It is an hour's work and pays for itself on the first mechanic.

Do this before the first mechanic is written, not after. Logic that begins inside a `MonoBehaviour` is moved out later at five times the price, or never.

## Joining a project that exists

Read [references/adopt.md](references/adopt.md). In short: do not convert the project. Set up the plain assembly and the page for one thing that is being worked on anyway, let it prove itself, and let each further thing move when it is touched.

## Keeping it so

A habit nobody checks lasts two weeks. [references/enforce.md](references/enforce.md) has the checks that hold it, from cheap to thorough: the command that makes a new thing the right way (so that the right way is also the easy one), the check that a component has no rules in it, the test that every rule still runs in the browser with the same numbers, and the one number to watch. Set up the first three on day one.

## What a page cannot tell you

Say this plainly when it matters, and go to Unity for it:

- **Unity's own physics.** Rigid bodies, joints and the character controller exist only there. Rules that are your own (a boat on waves, a hand that grabs) cross; PhysX does not. A page can stand in with a simple floor and walls to tune the rule on top.
- **The final look and its cost.** Simple shaders carry over by tools (HLSL to GLSL); heavy ones run on a page too slowly to judge, and compute shaders do not exist in WebGL2.
- **Frame time, memory, loading** of the real game. Judge those on a build.
- **Sound in its mix, a controller in the hand, two real players.**
- **The last bit of a sine.** Sums and roots agree to the last bit; sines and exponents come from each machine's own library. Never let two machines depend on it.

## What good looks like

- One can name the file where a behaviour is decided, and there is one.
- A number is changed and seen without the Editor being open.
- The tests of the rules run in seconds and need no Unity.
- The component for a thing fits on one screen and has no number in it that a designer would want to turn.
- A friend has tried it from a link.

## Going wrong

- **"I'll move it out later."** Write the rule in its own file from the first line, even when the first try is ugly.
- **A page that grows its own rules.** If the JavaScript decides anything, there are two games. The page draws and asks; the C# answers.
- **Art on the page.** An hour spent making the stand-in pretty is an hour not spent finding out whether it is fun.
- **A rule that reads the clock or rolls dice by itself.** Hand it `dt` and a seed: then a test, a page and two players see the same.
- **Everything at once.** One rule on one page beats a framework. Grow the page when a second rule needs it.
