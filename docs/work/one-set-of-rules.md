# One set of rules for the page and the game

The walking page (`tools/walk-page/`) and the game run on the same C# files. `tools/walk-code/` turns them to JavaScript, to
the last bit; the page carries the result as `tools/walk-page/page/rules.js`, which nobody writes by hand. How it came about:
`docs/research/experiments/1684-the-games-code-on-the-page/README.md`.

## To see a rule and turn its numbers

```sh
node tools/walk-code/serve.mjs cap-landing    # any place of the page; it opens the browser
```

The button **Numbers** opens a drawer: every public number of the files that run, by file, with the file's own words. Move a
slider and the walk is by the new number at its next step. **Keep** writes that number into the `.cs` file, and nothing else;
**Back** puts it as it was when the drawer opened. Save a `.cs` file in any editor and the page has it too. It needs .NET 8 or
later and Node, no Unity; it listens on this machine only, and the page that is online has none of it.

A number the page does not ask for (the game does) is hidden until one ticks the box. One worked out from others is shown and
does not turn. `CityMurmur`'s are what a town has that says nothing of its own; the page's towns all say their own.

**After Keep, or after changing one of these files at all:** `node tools/walk-code/make.mjs`, and commit `rules.js` with it. The
tools' tests fail while the two are not the same (left out, and said so, where there is no .NET). Then the game's own checks,
as for any change.

## How to write a rule so that it runs in both

- **A plain C# file: numbers in, numbers out.** No `MonoBehaviour`, no `Transform`, no clock of its own, no `Physics`. What only
  the engine knows is handed in as a function (`wayBeyond` of `SolidFolk`, `free` of `FolkManners`, `luck` of `Murmur.Beats`).
- **In the core:** compiled by `core/World/World.csproj`, so that it has a test and the turner finds it (`node
  tools/check/test-projects.mjs --write` after adding a file).
- **Its numbers as `public const float`,** each a plain number and not a sum, so that they are in the drawer.
- **What is kept from step to step in an object,** not in statics, so that two walkers do not share it (`SolidWalk`).
- **`Mathf.Sin`, not `MathF.Sin`,** and so for every sine, angle and exponent: `MathF`'s differ in the last bit from machine to machine.
- **Ask for it:** a line in `Asked` in `tools/walk-code/make.mjs` (`Type:Member,Member`; `new2` is the constructor of two), then
  `import { Type$ } from './rules.js'`. `Type$.Member(...)` calls it, `Type$.fresh()` makes one with nothing set. Read a number where
  it is used (`FolkManners$.Clears`), never into a `const` of the module, or the drawer cannot turn it.
- **Put it through its paces** in `tools/walk-code/Same/Rules.cs`: every number it gives is then held against .NET's, bit by bit.

## What is refused, and what to write in its place

The turner says the file and the line and changes nothing. It knows most of C# 9 as our rules use it; what it does not:

| Refused | Write |
|---|---|
| a record; a name used again by a class built on another; a kept property in place of another's | a plain class; another name; a method |
| a generic whose empty value is told (`default`, a field, a new row) and that is given both numbers and things; a generic's own static for two kinds | one generic a kind |
| `object` asked what it is, a generic type asked for (`is List<int>`), `typeof` but for an enum's names, reflection | the type itself, or an enum that says which; `is`, `as` and a cast to one of the game's own classes or interfaces are known |
| `decimal`, a `checked` sum | `float`, `int`, `long` |
| the rarer of Linq (`GroupBy`, `Join`, `DefaultIfEmpty`), a `SortedSet` or `SortedDictionary` of one's own type or of words without `StringComparer.Ordinal` | a `foreach`; most of the rest is known, and is worked out only as it is walked, as in C# |
| a number written to a format the reader's own way (`{v:0.0}`: a comma in some lands; `$"{v}"` of a `float` is let through and written the invariant way, so say `Invariant` there too), `double` as words with no format | `FormattableString.Invariant($"{v:0.0}")` or `v.ToString("0.0", CultureInfo.InvariantCulture)`: the same words in every land |
| a `Span` of things with parts, or a slice of one (a `ReadOnlySpan` of either is known, but for a `foreach`), `async`, `catch` | a plain array; nothing |
| a list or table compared or keyed by floats or by one's own type | keys of whole numbers, strings, or a pair of them |
| files, `Resources`, `Debug`, the clock | the caller reads, and hands over what was read |

Threads are not refused: `LowWork.For`, `LowWork.Run`, `Parallel.For` and `Task.Run` do the work at once, a `lock` is walked through.

To teach it a new thing: `tools/walk-code/Turner/`, and a corner of it in `Same/Taught.cs`.

**A file that ran there and no longer does** is an error of a branch's own lint, with the line that stops it
(`tools/crossing/still.mjs`): some 5 s when a plain file changed, three quarters of a minute when something is refused that was not
before. It asks no numbers; `node --test tools/crossing/*.test.mjs` does. Not in the commit hook, nor where there is no .NET 8.

## Which rules run there now

| Rule | File | On the page |
|---|---|---|
| a line's beats and syllables | `Talk/Murmur.cs` | `talk.js` |
| what is heard, how loud, how dull behind a wall | `Sound/TownHearing.cs` | `sound.js` |
| how the wind blows where one stands, from the place's shape | `Sound/WindByShape.cs` | `wind.js` |
| a line's rows, a capital's size, how long it stays, the glow | `City/Game/WordsLaid.cs` | `words.js`, `letters.js` |
| where words find room and keep it, a cloth too | `City/Game/WordsRoom.cs` | `words.js`, `cloth.js` |
| one's own step among people, an arm's length | `People/SolidFolk.cs` | `manners.js` |
| how a walker slows before somebody, how one who stands gives half a step | `People/FolkManners.cs` | `manners.js`, `life.js` |
| what tells of the first squall; the oars by where one wants to go; the sail tucked up | `Sky/SquallSigns.cs`, `Play/OarsInHand.cs`, `Boats/SailShape.cs` | `sails.js` (`tools/walk-sail/make.mjs --rules`) |
| where on their way somebody is | `People/WalkedLine.cs` | `life.js` |
| one's own body, each way it goes: walking, running, the jump, the head's nod | `Play/OwnWalk.cs` | `body.js` |
| slopes, steps, stairs, ledges, hauling out | `Play/TownStride.cs` | `body.js` |
| ladders | `People/LadderWalk.cs`, `LadderPace.cs` (the ship's rungs by hand, `Play/OwnRungs.cs`, in the game only) | `body.js` |
| wading, swimming, diving | `Play/OwnSwim.cs`, `OwnDive.cs` | `body.js` |
| knocked over, sitting, lying down | `Play/OwnFall.cs`, `OwnRest.cs`, `KnockedDown.cs` | `body.js` |
| a deck that tips, hanging on to a boat | `Play/OwnDeck.cs`, `OwnHang.cs` | `body.js`, `raft.js` (in the yard) |

## What is still written twice

- **How people make way** (`life.js`; the game's `People/PeopleMakeWay.cs`). They are two rules, not one: the game's people greet, call
  and wait before a lane, over a ground file made for each town; the page's towns have no such file, its rule reads the
  triangles it draws, and a visitor would see everybody walk otherwise. It is 13 KB more for the page as well. The
  turner runs the game's to the bit (`Rules.MadeWay`), so it can cross once the page's maker writes a town's ground.
- **Who does what, beat by beat** (`life.js`'s `does`; `People/VillageLife.cs`): the page's towns say posts and trades, the game's say
  whole days. `VillageLife` runs too (`Rules.Lived`); the towns' data would have to say days first.
- **How a syllable leans** (`talk.js`'s `spoken`; `Murmur.Said`): the page's voice leans by vowels and tails the game's hum has not got.
- **When a word lights up** (`letters.js`; `WordsLaid.Come`, `BeingSaid`) and **the glow's strength** (`words.js`'s `needs`; `WordsLaid.Needs`): the
  page lays its picture in other light than the game does.
- **What stops a body and holds it up** (`body.js`'s `moves`, over the triangles drawn; Unity's controller, `SailorTown.TownMoves`): each the
  engine's answer to `TownStride`, not a rule. The page's also stops one at the edge of a drop taller than a body; the game lets one walk off.
- **Getting on a ladder**: the page's ship is boarded by walking at her shrouds, the game's by hand; and the game turns the face to it.

## One's own body, felt

`Play/BodyNumbers.cs` holds every number of it as the game plays today; `Play/BodyFelt.cs` those felt out on the page, in place of the ones of their
names. `OneBody.Numbers` lays the one over the other: the game with `-one-body` (off), the page always. `BodyState` is what a body is doing.
The old sums are kept beside the rules in `core/Tests.Player/OwnBodyAsItWasTests.cs`, to the bit.

```sh
node tools/walk-code/serve.mjs yard                       # stairs, a table, a quay, a beach and a raft to try it on, with the drawer
node tools/walk-page/trials.mjs <folder>                  # eleven trials by both sets of numbers, 5 s: numbers and curves
node tools/walk-page/trials-film.mjs <folder> strip.png water --from 2.6,3.0 --every 2   # one of them as pictures
```

A new number is at nothing in `BodyNumbers` and does nothing there (`OwnBodyAsItWasTests` says so), and has its value in `BodyFelt`.
