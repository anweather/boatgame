# The sea from high up, the last tenth (brief 678, #1712)

From 250 and 500 m the evening sea is now fine grain with slow drifts of light and dark, where it had orange patches strewn over it. After sunset a broad paler path lies on the water under the glow. From the crow's nest the long parallel bands are gone, though fine even ripples remain.

Drawn with the game's own shaders on the sea bench, without Unity. **Nobody has seen it in the running game or in motion, and its frame rate is not measured.** No stranger has seen the last mend (below).

## The pictures

1. [Sunset from 250 m](1-sunset-250m-away.jpg), brief 673's sea and now
2. [Dusk from 250 m, toward the glow](2-dusk-250m-toward.jpg), 673's and now
3. [The climb](3-the-climb.jpg): 9, 15, 30, 60, 120, 250 and 500 m, at sunset and at dusk
4. [From the crow's nest](4-from-the-nest.jpg), 673's and now
5. [Beside photographs](5-beside-photographs.jpg)
6. [What was to stay](6-left-as-it-was.jpg): the deck, noon, moon, and a grey dawn, which did change a little

## What is right

| asked | 673 | now |
|---|---|---|
| height of a lit mark from 250 m, sunset: 95 in 100 are at most | 6 dots | 3 dots |
| the same, the tallest one | 21 dots | 7 dots |
| from 500 m: 95 in 100, the tallest | 5, 18 | 3, 7 |
| dusk, water under the glow against the water at the picture's sides, from 15, 60, 250, 500 m | 1.04, 0.98, 0.95, 0.95 times as bright | 1.46, 1.73, 1.66, 1.61 |

A mark is what stands 6 levels of 255 over the water round it, in the lower half of the sea.

- **Why it was confetti.** A ripple texture laid over the waves grew with the distance, so from 250 m its ripples were as large as houses. Higher up it now gives way to the sea's own small waves, and the middling waves lie down to half; the long swells stay as soft ridges.
- **The climb.** The marks shrink by the same share with every doubling of the height. The evening's colour comes in from 9 to 27 m, where it took 9 to 20.
- **The path** is brightest under the glow and falls off softly to both sides, broken by the waves. It shows only after sunset and not under a shut sky.
- **The nest.** The long bands were the waves of the sea's mesh, which the broken pattern replaced only in part at that height. At a low sun it now replaces nearly all of them.

## What is not right yet, worst first

- **The largest change of the climb is still the first one,** from 9 to 15 m: the water goes from teal to blue and violet. Its mean colour moves by 14 levels there (673: 16), by 12 up to 30 m, and by 2 to 4 for each step above. At 9 m the sea is the deck's, which was to stay.
- **From the nest** the small ripples are still rather even, most of all at the right of the picture.
- **From 250 and 500 m the water may now be too quiet.** It has less sparkle than the ship's photograph.
- **A grey dawn changed a little** from over the deck: by 0.03 to 0.26 levels in the mean, by up to 68 at single dots from the nest. From 500 m its flat water grew from 1.1 to 2.7 square degrees, of 8 allowed.
- The line of the sea still shows small straight steps, as before. Every stranger saw them.

## What it costs

Sums and texture reads a dot of sea, as the branches are truly taken:

| view | 673 | now |
|---|---|---|
| sunset, crow's nest | 5450 and 71.6 | 5449 and 71.9 |
| sunset, 250 m | 5452 and 63.5 | 5431 and 63.5 |
| dusk, crow's nest, toward the glow | 5827 and 81.5 | 5837 and 81.5 |
| dusk, 500 m, toward the glow | 5595 and 68.4 | 5596 and 68.4 |
| noon, 250 m | 4967 and 65.6 | 4933 and 65.6 |
| noon, deck | 2284 and 26.0 | 2284 and 26.0 |

Dusk from the nest is 0.2% dearer in sums, and sunset from the nest reads 0.3 of a texture more; the rest is level or cheaper. The new work is paid for by taking the mesh's share out of a wave only where the mesh carries that wave.

## What stayed

The largest change of any dot, of 255: the deck 0, noon 1, moonlight 1. The grey dawn is above.

## What six strangers said

Three saw the first go, three others the second. None was told which picture was new.

- **First round.** Two of three found the new sunset from 250 m the more believable. All three put the old dusk before the new: "brushed hide", "wind-blown sand", smudges, and hard bands under the line from 500 m. The pilot found the step from 9 to 15 m plain to see. I took out the repeating texture and the bands, and slowed the colour.
- **Second round.** They split. The painter chose the new one from 250 m (sunset and dusk) and from 500 m, and the old one from the nest, narrowly; only the new dusk had a path. The player chose the old one in all four pairs, as livelier, and called its orange marks "leaves" all the same. The pilot found the path best at 120 m. All three found "wrinkled cloth" or "hide" from high up. Marks for the new pictures were 3 to 6 of 10.
- **After that** I laid the middling waves down, took the leathery grain out, evened the blurred patches, and carried the path to the line with more contrast in it. The brief allowed two rounds, so **this last mend is judged by me and the numbers alone.**

## The photographs

- From an aircraft, by day: [ED01-0209-3](https://images.nasa.gov/details/ED01-0209-3), NASA/Nick Galante/PMRF, 14 July 2001, the Helios flying wing over the Pacific off Kauai. Its height is not given.
- From a ship at sunset: [KSC-20181101-PH_KLS02_0002](https://images.nasa.gov/details/KSC-20181101-PH_KLS02_0002), NASA/Kim Shiflett, 1 November 2018.

NASA's pictures are generally free of copyright in the United States; its media guidelines ask that NASA be named and not be made to seem to endorse anything. **No photograph at sunset or dusk from 60 to 500 m was found that could be used.** I would have looked on Openverse (its robots file closes the pictures' addresses), Flickr (its picture server refused, 429) and Geograph (its search needs a key), and stopped at each.

## Checked

- All 318 of the sea's quick tests pass, four of them new, and the 14 that hold which shader forms are asked for. The long ones, on breaking crests and whirlpools, pass too.
- All 88 assemblies and all 12 shaders compile as Unity would for Windows and the Mac, by the newer compiler and by the older one Unity uses (its slowest form 41 s, of 60 allowed). The lint ends "no errors".
- The horizon's rules on 62 pictures: those that fail failed before, but for a trace of pure black toward the sunset from the nest (0.00 as printed, just over the limit); one from 30 m passes now that did not.

Again: `node tools/sea-bench/line.mjs <folder> --views climb-views.txt`. Two versions drawn at once need a `SEA_BENCH_BUILD` each: in one folder they spoil each other's shaders without a word.

## What comes next

1. On the Mac or the PC: frames and a flight from the deck to 500 m at sunset and dusk, looking for shimmer in the fine grain, and `node tools/check/guards.mjs horizon-flat horizon-haze horizon-block`.
2. If the climb's first step still shows there: the teal at 9 m is the deck's own evening colour, so it is a question about the deck.
3. The steps in the line of the sea.
