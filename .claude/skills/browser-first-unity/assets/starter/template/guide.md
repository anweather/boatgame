# CLAUDE.md

__Game__ is a Unity game whose rules are plain C#, seen in the browser before the Editor is opened.

**A new behaviour is seen on the page first.** Say in your report what one sees there; open Unity for what the page cannot show, and name what that was.

## The loop

1. `node tools/see.mjs --quiet` in the background: http://127.0.0.1:8150/ (it prints the address, and every refusal by file and line).
2. `node tools/new-thing.mjs Moth`, or with `--shape` for something made and stood on. `--at 4,9` says where. It lays out rule, test, component and card, working. `take-out.mjs Flock Crag` removes the samples.
3. Write the rule in `Rules/Moth.cs`; make the card `page/things/moth.js` show it; write in the card's `says` what one should see.
4. Look: `node tools/picture.mjs a.png "at=0,4&turn=30&after=3&walk=0,1"` plays three seconds and takes a picture; `above=25` from above, `panels` with the cards, `when=moth.fear>0.5` plays on until that is so. A picture shows a moment; for minutes of play (does it ever get stuck? can it be chased away?) write a few lines over `tools/played.mjs`, which runs the field without a browser and shows how at its top.
5. Write in the test what must never happen, then `node tools/check.mjs`. After touching `Play/`: `node tools/as-unity.mjs`.

## Where a thing goes

| | |
|---|---|
| what is decided, and every number a designer would turn | `unity/Assets/__Game__/Rules/`: a static class with `State`, `Make`, `Step(state, what it sees, dt)` |
| where it stands | `Rules/Places.cs`, one line each, for the page and Unity both |
| a shape made by code | a rule that gives back a `Shape` (`Triangle`, `Quad`, `Box`, `Tube`, `Fan`; corners clockwise from outside) |
| both, like a windmill | a moving thing; its rule also gives a `Shape`, its card has `make` and `build`, and its component calls `Laid.Shape` and turns that (`Laid.Again` when the shape itself changes). If one stands on it: `ground` on the card, `IStoodOn` on the component |
| keys, clock, transforms, meshes | `Play/MothShown.cs`: no decision, no number. `Field.cs` lists the components |
| how it is drawn on the page | the card: capsules, lines, rings. No art, and no decision either |

## Rules

- A rule asks nothing: no `Time`, `Random`, `Input`, `Physics`, `GameObject`. Take `dt`, a `Chance` made from a seed, positions, `Ground`. What changes lives in its `State`, never in a `static` field.
- A number is `[Range(1f, 20f)] public const float StartlesAt = 7f;`, one a line, and is a slider by that. Its name says what it does.
- C# 9, as Unity 6 compiles: no file-scoped `namespace X;`, no `record struct`, no field initializers in a struct. Keep to classes, structs, arrays, `List`, `Dictionary`, lambdas; what the page cannot run, `see` and `check` refuse by file and line.
- Angles are degrees about y: 0 looks along +z, 90 along +x. `Shape.Way(turned)` is that direction.
- One thing that needs another (a moth its lamp) takes the other's `State` in its `Step`. On the page that is `world.of('lamp')`; in Unity `Field.Here.Of<LampShown>().State`. Two that need each other take each other's; do not lean on who steps first (on the page by file name, in Unity as it likes). Components make their `State` in `Awake`, and look for others only from `Start` on.
- One stands on heights: `ground` is given where the feet are, height too, and says how high the floor is there. To walk under a bridge or a roof, answer 0 while the feet are well below it. A floor that moves may move `walker.at` along in its own `Step`.
- Every test file has a `MothRun.Numbers()`: a few hundred steps, whose numbers must be the same in .NET and on the page.
- `page/made/` and `share/` are made: never change them.

## A card

```js
export default {
  title: 'Moth', says: 'What one should see.',
  place: ({ rules }) => rules.Places.Moth,                       // for "Go there"; from: 8 is how far off
  make: ({ rules }) => rules.Moth.Make(rules.Places.Moth),       // its state: kept over every save; Again makes it anew
  build: ({ rules }) => rules.Tower.Make(),                      // a shape, or { several }: made again at every save, given on as built
  ground: ({ rules, built, at }) => 0,                           // how high one stands at that point
  step({ rules, it, built, world, dt }) {},                      // it is the state; world.walker.at, .way (speed); world.of('lamp') another's state
  draw({ rules, it, built, world, see }) {},
};
```

`see.body(at, turned, { tall, wide, colour })`, `see.line(a, b, colour)`, `see.ring(at, far, colour)`, `see.fan(at, turned, half, far, colour)` a slice of the ground (page only; to have it in Unity too make it a `Shape` with `Fan`, laid at y 0.03), `see.shape(shape, at, turned)`, which may be a new shape every frame. A point is anything with `x`, `y`, `z`; to hand one to C# use `world.point(x, y, z)`. Colours are `'#rrggbb'` or `'#rrggbbaa'`. In `rules`, a nested type has its outer name first: `rules.Moth_Mood.Flies`; methods of one name but other parameters get longer names here, so give each its own.
