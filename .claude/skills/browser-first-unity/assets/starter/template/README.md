# __Game__

A Unity game whose rules are plain C#. They are seen and tuned on a page in the browser first, and Unity compiles the same files.

## The first hour

**Now.** `node tools/see.mjs` opens the page. Run at the birds. Climb the crag by its stair and jump off among them. `V` looks from above.

**Change a number.** Open `unity/Assets/__Game__/Rules/Flock.cs`, make `StartlesAt` 12 and save. The page has it before you look up, and the birds stay where they were.

**Turn a slider.** Under "A flock" open its numbers. What you turn is tried at once and written nowhere. **Keep** writes that number into the `.cs` file; **Back** takes it out again. A number used only when a thing is made (how many birds) shows after **Again**.

**Make something of your own.**

```sh
node tools/new-thing.mjs Owl             # something that moves
node tools/new-thing.mjs Tower --shape   # something made, that one can stand on
```

It works at once and stands on the page. Now make its rule (`Rules/Owl.cs`) do what you want, and its card (`page/things/owl.js`) show it.

The birds and the crag are samples: `node tools/take-out.mjs Flock Crag` leaves the field to you (then take their two paragraphs out of here).

**Hold it.** `node tools/check.mjs`: the tests, and the same numbers in .NET and on the page. A few seconds.

**Show somebody.** `node tools/share.mjs` makes `share/index.html`, the whole page in one file. It opens with a double click and runs on a phone from any web host.

**Then Unity.** Open the folder `unity/` with Unity 6 (6000.3 or later), let it import, and press Play in the empty scene it shows. The same field lays itself. To keep a scene, save one with an empty object that has the component `Field`. Commit the `.meta` files Unity writes. Without Unity at hand, `node tools/as-unity.mjs` says whether it would compile.

## Where things are

| | |
|---|---|
| `unity/Assets/__Game__/Rules/` | every rule and every shape made by code: plain C#, the one home of each number |
| `unity/Assets/__Game__/Play/` | thin components: they read keys and clock, call a rule, move a transform |
| `page/things/` | a card each: what one should see, and how it is drawn, plainly |
| `core/Tests/` | the rules' tests, in .NET; `core/UnityMath/` has the stand-ins for `Vector3`, `Mathf` and the like |
| `tools/` | `see`, `new-thing`, `take-out`, `check`, `share`, `picture`, `played`, `turn`, `as-unity`; each says at its top how it is called |

Needs Node 22 and the .NET SDK 8, or later ones (`dotnet` on the path, or in `~/.dotnet`).
