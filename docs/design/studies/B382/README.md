# Why the Editor and the core name a city's squares differently (B382, #963)

**The answer:** they part in the arithmetic, before a single street is laid. .NET keeps every sum of floats in single
precision; Unity's Mono, by all this shows, works a sum out in double and rounds it only when it is stored in a field or an array.
The island's recipe already differs in its last bit, the ground by a little more, and somewhere in the plan a yes or no
(does this square fit, which street is longer) falls the other way. From there one square more or less is laid, and as
names are drawn in the order things are laid and no name is used twice, the names after it move too. There is no fault
in the draws, the cache or the inputs, and none on the core's side.

## How it was seen, with no Unity

`harness/run.sh <work folder> <seed> <city kind>` compiles the core's own files once and lays the same city in .NET 8 and
in plain Mono 6.8 (apt's `mono-devel`), Mono once with single sums (`-O=float32`) and once with double (`-O=-float32`),
and compares every place, street and height bit for bit. About 2 to 3 minutes a city on 4 cores.

| City | Mono, single sums | Mono, double sums | Mono, double, every sum rounded |
|---|---|---|---|
| Tonos (seed 6, chalk) | the same as the core | 18 squares for 17, one more name (Rik Stone); 248 streets for 249, 26 names not shared | the same |
| Mawas (seed 13, bone) | the same | 1 square for 3 (Kadu Gate and Kal Gate missing); 247 streets for 244, 26 names not shared | the same |
| Rik (seed 1, bone) | not run | the same 4 squares and 280 streets; one street's name not shared | the same |

On Tonos the square at (448.0, -406.0) is "Pones Stone" in the core and "Rik Stone" in Mono with double sums: the two
names the Mac saw. That is why the Editor's Mono is taken to be the double one. **It was not read from the Editor itself.**

"Every sum rounded" is the same code with `(float)` put round each float sum, product, difference and quotient by a
compiler step (`harness/Rounded.cs`, 49,335 places). A double rounded to single after each step is exactly the single
answer, so the two agree to the bit.

## What would mend it

- **Rounding by hand is no answer:** it is 49,335 places, and one missed parts the plans again.
- **Rounding only the game's code is not enough:** left as they are, `Vector2`, `Vector3` and `Mathf` still sum in double
  inside (Tonos: 254 streets for 249). In Unity those are the engine's own and cannot be rewritten.
- **What the harness proves:** a step in Unity's compile that rounds every float sum in the island maker's assemblies,
  with the engine's small maths (`magnitude`, `Dot`, `Lerp`, `SmoothStep` ...) replaced there by the game's own copies.
- **Perhaps cheaper, not tried:** whether Unity's Mono can be told to sum in single (its option is `float32`), or
  IL2CPP (T157, #1049), whose C++ may sum in single.

Any of them moves the cities as they stand in play to the core's, costs some speed, and is the curator's to choose.
Naming a square by its place would steady the names but not the plans: the squares themselves differ.
