# Keeping the rules out of the components

From cheap to thorough. The kit has the first three (`new-thing`, `check`); the rest are to be made when there is more than one person or agent building, and are not in it.

## 1. Make the right way the easy way

`node tools/new-thing.mjs Gull` writes four files that already work together:

- `Rules/Gull.cs`: its numbers as constants, a `State`, `Make`, `Step(state, what it sees, dt)`;
- `core/Tests/GullTests.cs`: a thousand steps and one thing that must never happen;
- `Play/GullShown.cs`: the component: reads the world, calls `Step`, moves the transform;
- `page/things/gull.js`: the card that draws it; its sliders come by themselves.

This does more than any check. People, and agents, take the path that is laid out. Without it every new thing begins as a `MonoBehaviour`, because that is what Unity's own menu offers.

## 2. A rule may not ask Unity

A check over `Rules/**/*.cs` that refuses any of: `MonoBehaviour`, `ScriptableObject`, `GameObject`, `Transform`, `Component`, `Time.`, `Physics.`, `Input.`, `Random.` (Unity's), `Resources.`, `Object.`, `UnityEditor`. A dozen lines of script (`unityIn` in the kit's `tools/lib.mjs`), run at every commit. Its message says what to do instead: "a rule has no clock: take dt as a parameter".

The .NET build says most of this already, since the stand-ins have none of those types. The check's value is its message, and that it names the line before a build is run.

## 3. Every rule still runs in the browser

A test turns every file under `Rules/` and fails, with file and line, on the first the translator refuses. A second runs the kept steps in .NET and on the page and compares the numbers. When a file truly cannot cross, it goes on a short list with a reason beside it, so that "cannot" stays a decision and does not become a habit.

## 4. A component may not decide

Harder, because glue needs a little logic of its own. What works is to look at what a change adds rather than at what is there:

- a new `const float` or serialized number in a component whose name does not say it is about drawing: "a number a designer would turn belongs in the rule";
- more than a handful of new `if`, `switch`, `for` in `Update` and what it calls;
- `Vector3.Distance`, `Mathf.MoveTowards`, `Mathf.SmoothDamp` in a component: nearly always a rule in hiding.

Try it on the last few hundred commits before switching it on: count what it would have refused and read ten of them. If more than one in five was right to be where it was, loosen it. A check that is wrong too often is switched off by everybody, silently.

As a Roslyn analyzer it speaks in the editor while one types; as a script at the commit it is cheaper to write. Start with the script.

## 5. One number that may only go up

`node tools/score.mjs` prints how much of the game's logic runs without Unity and how much runs in the browser, by module, and the ten largest components that still decide something. Keep the number in the repository; the check fails if it falls. Show it where the team looks. It turns "we should move that out some day" into something one sees move.

## 6. Written into how work is asked for

In `CLAUDE.md`, near the top, in the words of what to do:

> A new behaviour is seen on the page before the Editor is opened. `node tools/new-thing.mjs <Name>` lays it out. Say in your report what one sees on the page and its link. Open Unity for what the page cannot show: name what that was.

And in every brief to an agent: "seen on the page, then in Unity", with the page's picture asked for in the report. Agents do what the report asks for.

## 7. Where not to be strict

Editor tools, one-off scenes, the menu, the network's own plumbing, code that is a wrapper round Unity's physics or audio. Leave them out by folder, once, rather than by an exception at each line. The aim is that what makes the game the game can be tried in seconds, not that a percentage reaches a hundred.
