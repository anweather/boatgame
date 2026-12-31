# The kit of steps: how another place uses it (699)

For whoever leads a path up a slope, the plank walk (700) first. The code is `unity/Assets/Boat/Scripts/Paths/Steps/`, in `Boat.Paths`: plain C#, no Unity component. It names no island.

```csharp
var line  = StepsWay.Round(points, blocks, halfWide);
var path  = WornPath.Along(line, halfWide, wear, PathGround.Rock, seed);
var steps = new StepsLaid(path, groundAt, StepStuff.Hewn, age, used);
var seen  = StepsShapes.Of(steps);
```

| You hand in | What it is |
|---|---|
| `points` | the way's middle, x and z in metres |
| `blocks` | what stands in the way, as rounds: x, z, reach. The way bends round each, the two ends stay |
| `groundAt` | the height of the ground at a place, before any step |
| `StepStuff` | `Logs`, `Squared`, `Slabs`, `Hewn`, `Drift`; or let `StepsPlace.Chosen()` choose by ground, wood, ledges, bare rock and how far the beach is |
| `age`, `used` | 0 to 1. Age: moss, grey wood, slipped steps. Used: worn hollows, bare earth |

| You get | What for |
|---|---|
| `steps.Height(at)` | what a foot stands on, steps and trodden earth; away from the steps it is your own ground |
| `steps.Under(at)` | how far to lower your ground's mesh there, or it comes up through the treads |
| `steps.steps`, `steps.stretches` | each step's place, foot, top, tread, width, turn, lean |
| `seen.verts, normals, told, grain, tris` | one mesh in the same frame. `told`: r tone, g moss, b how trodden, a what it is (0 earth, 0.25 wood, 0.5 stone, 0.75 root or peg). `grain`: metres along and round |

**What it promises** (`core/Tests.Paths/StepsKitTests.cs`): a step is 6 to 25 cm high, a tread at least 26 cm deep; steps come only where the ground climbs more than 17 in 100 for at least 30 cm; no two are alike; the same seed gives the same steps.

**What it does not do:** ground steeper than about 80 in 100. There the steps fall behind the slope; bend the path, or use a ladder. For the plank walk: hand in the cliff's own ledge as `groundAt`, `PathGround.Rock`, `StepStuff.Hewn`, and end the line where the first board lies.
