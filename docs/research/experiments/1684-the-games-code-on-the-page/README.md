# #1684: the game's own code running in the browser

**The question.** Can a behaviour be tuned on the page and be in Unity with nothing written again?

**The answer: yes, take it, by a small translator of our own from C# to JavaScript**, for rules written as plain C#. Save the
`.cs` file and the open page moves by the new rule 0.23 to 0.39 s later; the file saved is the one Unity compiles. It does not
carry what Unity's own parts do (components, the character controller, sound sources), and some rules must drop a few habits first.

## What was built (`tools/walk-code/`)

The mushroom town's quay on a page of its own: its people, one walker, words in the air. `SolidFolk.cs`, `WordsLaid.cs` and
the whole of `TownStride.cs` run there from the files themselves (61 methods with all they call, `Vector3` and `Mathf` too),
read from `feature/village-in-all-weathers`, where the first two are. The page only draws, and answers `TownStride`'s one question,
what a body meets, as Unity's controller does in the game. No eval: the page is served with a rule that forbids it.

![The same walk with 0.46 (left) and 0.75 (right) in SolidFolk.cs: from above, the way walked bends wider](quay.jpg)

## The numbers

| | Ours to JavaScript | .NET's WebAssembly | the same, compiled ahead | Take it if |
|---|---|---|---|---|
| a number changed, to the page's next frame | **0.23 to 0.39 s** (12 saves) | not hot; a publish took 37 s from nothing | 53 s | 1 s |
| sent, gzipped (no test code in the first) | **6 KB** | 0.89 MB | 1.8 MB | 2 MB |
| comes, alone, at 10 Mbit/s, a processor 4 times slower | **0.06 s** | 1.3 s (1.7 s packed as JSON) | 2.3 s | |
| the quay's first step, the same (page's own code: 6.9 to 7.1 s) | **7.0 to 7.1 s** | 7.8 to 7.9 s | not measured | |
| one walker among 100 people, a frame, 4 times slower | **0.03 ms** | 0.15 ms | 0.03 ms | 1 ms |
| all 100 walking, each round the other 99 | 0.2 ms; 4 times slower 1.8 to 4.1 | 2.2 ms; 10 | 0.17 ms; 0.8 | 1 ms |
| kept in memory | **0.08 MB** | 27 MB and 1 MB of the page's | 28 MB and 2 MB | |
| numbers not .NET's, of 20,089 | **0** | **0** | **0** | |

- **To the last bit:** a thousand steps through a moving crowd, a thousand up and off boxes, a thousand lines laid out, and
  89 answers at the corners where the two languages part (whole numbers that wrap, copied values, a table's order after a
  removal, halves rounded). Held in Chromium and Node on this Linux machine. Sines and exponents come from each machine's own
  library, so another browser, or Unity itself, may differ in a last bit; that was not tried.
- **The one line it misses:** if all hundred people asked for their own step each frame it would take 2 to 4 ms on the slow
  processor. The game asks only for the player's.
- "4 times slower" is Chromium's own slowing of this machine. No phone was used.
- **With nothing running,** the command that turns once takes 2.2 to 2.5 s, over the second; `serve.mjs`, left running, is what is fast.
- NativeAOT for WebAssembly, the third way, was not tried (two of three were asked for).

## What has to change in how we write behaviour

**For a maker: write it in a plain C# file (numbers in, numbers out, no Unity component), see it by
`node tools/walk-code/serve.mjs` and saving the file.** The translator refuses, by file and line, what it does not know, and the page keeps
the last rule that worked. What today's rules would meet:

| The page's file | Its C# twin | Methods reached | What is refused |
|---|---|---|---|
| `talk.js` (what is said, its beats) | `Murmur.cs` | 17 | 10 places, 3 kinds: `long` numbers, one `Trim`, one `Array.IndexOf` |
| `sound.js` (what is heard) | `TownHearing.cs`, without its reading of files | 22 | 22 places: mostly `long`, three calls of Linq |
| `life.js` (where people are) | `VillageLife.cs` | 89 | 11 places: a sorted table, `Find`, a static constructor |
| `life.js` (people making way) | `PeopleMakeWay.cs`, `LiveWay.cs`, `WayBody.cs` | 250 | 52 places: `ref` locals first, `Array.Clear` and `Copy` |
| `body.js` | none: `TownStride.cs` is above it, Unity's controller is its twin | | stays the page's |
| `evening.js` | not looked at closely | | |

**`talk.js` goes first,** its beats and syllables: the shortest list, words already laid by `WordsLaid`, and the whole of it is a rule. Teaching
the translator `long` opens `sound.js` too. `VillagePeople.cs` itself is a Unity component and never crosses; the rules under it can.

The drift is real already: the page keeps people 0.42 m apart by its own hand-written rule, the game 0.46 m by another.

![Words laid by WordsLaid.cs, on the page](words.jpg)

## One of the game's shaders on the page

**The sea, as it stands, draws in WebGL2.** Unity's HLSL to SPIR-V (dxc, as our sea bench does), to GLSL ES 3.00 (spirv-cross), no line
changed by hand. From the same numbers, textures and mesh the picture is the bench's own: no colour is more than 1 in 255 off.

![Left: the sea bench. Middle: the same shader in the browser. Right: the page's own drawing, from the quay, at its own hour](sea.jpg)

- **Milliseconds,** 480 x 270, all in software (Mesa's llvmpipe, 4 cores): the game's sea 381 ms, 292 of them for the mesh's
  corners; the page's whole frame 32 ms. They compare with each other; they say nothing of a phone's graphics chip.
- **What must be cut for a phone:** the mesh (362,952 triangles, each corner summing 64 waves; the page holds a phone to 250,000 for
  everything); five of its 17 textures (a phone may allow 16; the tool takes out those nothing fills: the wake, the shore, the depth);
  and the small waves and the foam, which are compute shaders WebGL2 does not have. Here they came ready made for one still
  moment: a moving sea needs them written again as drawing passes. So for the sea this is a way to look, not yet a way to play.
- The land's shader was not tried.

## Verdict

**Take it: the translator, not .NET's WebAssembly.** WebAssembly stays under 2 MB and 1 ms for one walker too, and knows all of C#, but costs a
second at the start, 27 MB, and more than the one second from a change to seeing it.

The real task: teach the translator `long`, `Trim` and `Array.IndexOf`; run the page's talk from `Murmur.cs` and its keeping apart from
`SolidFolk.cs`; delete those two pieces of JavaScript; run the bit-for-bit test with the tools' tests. About 1,100 lines of
translator are then ours to keep. Before relying on it for the look of the sea: a small mesh and two passes, on a real phone.

**Since then** it is how the page is made: `docs/work/one-set-of-rules.md`. The quay's page and .NET's WebAssembly beside it are in the
experiment's commit, d0d1b850d; the turner knows all that the table above says is refused.
