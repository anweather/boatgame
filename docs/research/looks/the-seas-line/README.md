# The line where the sea meets the sky (brief 687)

The line of the sea is now one even line, faintly curved from high up, from 1.6 to 1,000 m at every hour drawn. The red cloud on the line at sunset is a faint, soft veil of rain. Six strangers compared 33 pairs of pictures without knowing which was new, and chose the new one every time.

Drawn with the game's own shaders on the sea bench, without Unity. **Nobody has seen it in the running game or in motion, and its frame rate is not measured.**

## The pictures

1. [Sunset from 250 m](1-sunset-250m-away.jpg), before and now, with the line four times enlarged
2. [Dusk from the crow's nest](2-dusk-from-the-nest.jpg)
3. [Noon from 1,000 m](3-noon-1000m.jpg)
4. [Noon from the deck](4-noon-deck.jpg)
5. [A storm 50 km off at sunset](5-a-storm-at-sunset.jpg)
6. [All fifteen lines, four times](6-fifteen-lines-four-times.jpg); each strip is two pieces of the line set side by side, so the join in its middle is not a step
7. [Islands before the line](7-islands-before-the-line.jpg)

## What made each fault, and what mends it

**The steps.** Not the mesh and no far ring: up to 500 m the mesh's outline is within 0.04 of a dot of the true line. The line is so nearly level that cutting it off at whole dots draws it in steps hundreds of dots long. The bench takes one sample a dot; with four, near what the game takes, the steps are half as high and still there. Now the sea is not cut: over its last dot and a half it goes over into the sky just above.

**The raised piece and the corners from 1,000 m.** Here it was the mesh. It ended short of the line for an eye above 500 m, up to 1.3 dots off. It now reaches the line from 2 km up, for one more row on each side of some 214.

**The red cloud with square ends.** Two storms, 57 and 62 km off. A nearer heap hides their towers, so only their feet and rain were seen, in full colour down to the line. Under a low sun a far storm's foot is now lost in the thick air by the line, and its ends are soft. A storm in the open keeps its tower. By day and by night nothing of this is in it.

**A pale thread between rain and sea** (the strangers saw it). The clouds are drawn into a smaller picture that was blank just under the line, and the blank bled into the last row over it. The nearest rows now hold the clouds that stand on the line.

## What the weather gives now

How much of the sea is lost in the sky's colour at the line itself, on top of the haze it had:

| air | share | over |
|---|---|---|
| clear evening | 0.06 | under a dot: a sharp dark line |
| clear night | 0 | |
| fair noon | 0.43 | about a dot |
| damp air, thick weather | 0.85 | about two dots |

A dot is one of 720 rows. It follows the dampness and thickness of the air, and the sun's height by day. Before, only distance paled the sea, so from a deck the line was as sharp in damp air as in clear.

## How even the line is

How far the line strays from the true one, and its largest jump, in dots:

| view | before | now |
|---|---|---|
| sunset, 250 m | 0.20, 0.86 | 0.16, 0.34 |
| sunset, crow's nest | 0.30, 0.88 | 0.12, 0.25 |
| sunset, 1,000 m | 0.34, 0.77 | 0.10, 0.43 |
| dusk, crow's nest | 0.32, 1.12 | 0.21, 0.46 |
| noon, deck | 0.23, 0.96 | 0.15, 0.26 |
| noon, 1,000 m | 0.42, 0.82 | 0.10, 0.21 |
| moon, 250 m | 0.21, 0.92 | 0.11, 0.32 |
| damp, crow's nest | 0.21, 0.59 | 0.16, 0.21 |
| dawn, 60 m | 0.33, 1.56 | 0.29, 1.09 |
| sunset, deck | 0.20, 0.76 | 0.21, 0.68 |
| grey, 60 m | 0.15, 0.50 | 0.22, 0.38 |

The sunset deck hardly changes and dawn stays the highest: the measure also takes the water's own light and dark, and real swells, for the line. The grey view strays a little more though its largest jump is smaller. Six noon views from the deck, each turned 0.7 degrees and raised 0.25 m from the last, show no step.

In a gale from the deck the crests that stand over the line stay whole.

## What it costs

Sums and texture reads a dot of sea, as the branches are truly taken:

| view | before | now |
|---|---|---|
| sunset, crow's nest | 5428.2, 71.87 | 5428.0, 71.85 |
| sunset, 250 m | 5430.8, 63.53 | 5430.7, 63.52 |
| dusk, crow's nest | 5832.0, 81.47 | 5831.8, 81.45 |
| noon, 250 m | 4933.2, 65.35 | 4933.2, 65.34 |
| noon, 1,000 m | 4083.1, 48.38 | 4082.0, 48.35 |
| noon, deck | 2481.1, 29.93 | 2482.9, 29.94 |

**The deck is 0.08% dearer in sums;** the rest is level or a little cheaper. The sky is level: 1.6 sums fewer at sunset and 1.6 more at noon, of some 6,170 and 3,940. The mesh has about 1% more corners from the deck, and each corner a few sums more; those are not in the table.

## What is not right yet, worst first

- **Not seen in the game**, nor moving. What to look for: shimmer along the line, and a boat's or an island's edge just in front of it.
- **By day a far storm's low cloud still has a sheer left side,** "a floating island" to all six strangers (noon, deck and nest). I left it: noon was to stay.
- **Under a shut sky a darker grey strip with a ruled upper edge lies over the sea,** "a second horizon". It is the sky's, and was there before.
- The noon line could be softer still from the crow's nest, said two of three.
- From 1,000 m all six found that the line bows too much, and the clouds' shadows on far water look like stains. The bow is right for a world 2,000 km in radius.
- Two of the horizon guard's marks still fail, as before: a block in the sky at noon from 250 m (0.22 before, 0.21 now), and flat water at noon from 1,000 m (8.6 square degrees of 8 allowed).

## The strangers

Three saw five pairs, three others six pairs after the last mends. All 33 choices were for the new picture. Marks for the new were 5 to 8 of 10, for the old 3 to 7.5. The first three found the sunset smudge still a little square and saw the pale thread; both were mended before the second round. None found any line too soft. A leaner form of the same sums came after the second round; it changed no dot by more than 1 of 255.

## Checked

- The sea's 328 quick tests and the sky's 829 pass, and two new ones of the sky's. The long ones were not run.
- All 88 assemblies and all 108 shaders compile for Windows and the Mac by the newer compiler; the sea's and the clouds' again after the last change.
- By the older compiler, which Unity uses, under Wine: all of the sea's forms passed before the last change, and its two heaviest sets of words after it. That one takes some 50 s before and now, of 60 allowed, but single runs here went from 46 to 75 s, so **it is worth a look on Windows.** Of the clouds only the main form was asked; the rest ran out of time.
- The lint ends "no errors". One of the sky bench's tests, on a shower's rim, fails the same without this change.

Again: `node tools/sea-bench/line.mjs <folder> --views sea-line-views.txt`, then `python3 tools/sea-bench/line-steps.py <folder> [another]`.

## What comes next

1. On the Mac or the PC: turn and heave on a deck at noon and sunset, climb to 1,000 m, and run `node tools/check/guards.mjs horizon-flat horizon-haze horizon-block horizon-near` and the bench.
2. The sheer side of a far storm by day.
3. The ruled grey strip under a shut sky.
