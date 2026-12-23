# A starter kit: any Unity game begins in the browser

The kit is `.claude/skills/browser-first-unity/assets/starter/`; its `README.md` says what it is, where each part came from and what it cannot do. Here is how it did on 2026-12-23.

```sh
node .claude/skills/browser-first-unity/assets/starter/start.mjs ~/games/lantern Lantern
cd ~/games/lantern
node tools/see.mjs
```

## The times (Linux, 4 cores, .NET 8, a browser drawing in software)

| | |
|---|---|
| From the command to the first thing moving, in an empty folder | 3.0 to 4.1 s, .NET and Node being there |
| A saved number is on the page | 0.17 to 0.38 s, everything left where it was |
| A slider turned is on the page | about 0.35 s; Keep changes one number in the `.cs` file, Back puts the file back to the byte |
| `check` | 3 s; about 4 s the first time, with nothing in NuGet's cache |
| `as-unity` | 3 s; 5 to 11 s the first time, fetching 40 MB of Unity |

9,839 numbers of the kit's own five runs are .NET's to the bit.

The kit is 69 files and 283 KB: the translator 114 KB of it, the page 32 KB, the Unity side 30 KB. The whole page shared is one file of 52 KB.

## Two strangers

Each was a fresh agent with the skill, an empty folder and one sentence. Neither was told anything more.

**"Make a lighthouse whose beam sweeps the ground and a moth that is drawn to it but afraid of me."** Five minutes. The moth flutters in the beam 98% of the time; nobody who runs after it comes nearer than 1.9 m.

![The lighthouse and its moth](lighthouse.jpg)

**"Make a rope bridge between two cliffs that sags and sways under my steps, and a goat that wants to cross it but will not set foot on it while I am on it."** Eight minutes.

![The bridge and the goat](bridge.jpg)

Without being told, both laid out the kit, wrote the rule in plain C# with named numbers, drew what the rule decides as a line or ring, tested what must never happen, compiled as Unity would, and removed the samples. Neither turned a slider: an agent changes the file.

Where they stumbled, and what was mended:

| Stumble | Now |
|---|---|
| A vanishingly small sideways speed made the walk ask about a place without end, and the page fell (found by the second) | mended in `Walker.cs`, with a test |
| Taking the samples out broke a test | `tools/take-out.mjs`; the walk's test needs no sample |
| A failed test was named, but not why it failed | `check` prints the message |
| A still picture cannot show whether a moth is chased away for good | `tools/played.mjs` plays minutes without a browser; the second called it the most useful tool. `picture` takes `when=moth.fear>0.5` |
| One began at height 0, inside a cliff | page and Unity begin on top of what is there |
| How one component finds another in Unity | `Field.Here.Of<LampShown>()`, and when to ask |
| A slice of light had no twin in Unity; a mesh that changes each frame neither | `Shape.Fan`, `Laid.Again` |
| Whether one can walk under a thing, stand on a moving one, draw a new shape every frame | said in the game's `CLAUDE.md` |
| Two things laid 22 m apart | `new-thing.mjs Moth --at 4,9` |
| A test with an endless loop held `check` for ever (my own) | it stops after a minute and says so |

Left as it is: no test scene in which two things act together is laid out; both strangers read the page's source although they need not.

## What nobody has seen

No Unity has opened it. The C# compiles against Unity 6000.3.27f1 for the Editor and a build. The shader's own code compiles for Direct3D 11; for Metal it was not found out, since the compiler at hand cannot read Unity's own include file there. Nobody has walked it with a hand on a stick, on a phone (only a phone's screen and touches played by a program), on Windows or on a Mac.

**A person with Unity should first** open a new game's `unity/` folder, press Play in the empty scene, and see whether the birds, the crag and the jump are there and in colour. If the crag is pink it is the shader; if the keys do nothing, set Active Input Handling to the old Input Manager or Both.
