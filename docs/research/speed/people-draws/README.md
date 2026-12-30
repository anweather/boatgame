# READY to judge: the people in a third of the draws, and fewer (#607)

At all five places people now cost under a third of the draws they did, at three of them under a sixth. Nobody is missing and nothing looks different.

**Look first:** [a supper from its fire](supper.jpg), [the same from 60 m](supper-60.jpg), [cloaks in the rain](eaves.jpg). Each is before, now, and their difference made eight times stronger. Also from [11 m](supper-11.jpg), from [25 m](supper-25.jpg), and [a great city's market](city.jpg).

**Nothing was opened, timed or walked in Unity.** The draws are counted by the game's own rules for what a frame draws, not read off a card. The pictures are from our own small renderer. What is proved, and how, is below.

## What it costs, counted

Every pass is in: the picture (drawn twice, once for depth) and the four squares of the sun's shadow.

| Place | Draws before | Now | Share | Triangles before | Now |
|---|---:|---:|---:|---:|---:|
| A village's supper | 85 | 16 | 19% | 113,700 | 111,100 |
| The same, 14 s into a shower | 44 | 12 | 27% | 36,700 | 35,700 |
| The castle town's market, 997 people | 170 | 14 | 8% | 306,000 | 264,800 |
| A great city's market at noon | 69 | 14 | 20% | 69,600 | 48,900 |
| Home in the evening | 143 | 26 | 18% | 321,300 | 321,700 |

"Before" is `feature/villages-lived-in` with `-city-clothes`. Without that switch, as everybody plays today, the castle's market costs 132 draws and 708,800 triangles, so it is now far cheaper than today's too. A supper's flames, smoke and light are left out of both sides.

**Triangles are not fewer everywhere:** home has 0.1% more. A sixth place, people in cloaks under the eaves, went from 55 draws to 15 with 2% more triangles. The great city's eye has few people close by; a denser corner would cost more on both sides.

## Why each was a draw of its own

| What | Why | Draws before, at the supper |
|---|---|---:|
| People, by distance | a mesh and a picture of colours for each outfit, again for each of three figures | 34 |
| The shadows of the nearest | another figure than the one seen, so a draw an outfit, four times over | 20 |
| Things in hands | a mesh a kind of thing, near and far apart | 12 |
| The supper | a mesh and a look of its own at each fire | 9 |
| The faces that move | another form of the shader, an outfit each | 10 |

At home and in the castle the near bodies were two or three pieces each, 36 of home's 143.

## How it is now

- **Everybody is in one mesh,** whatever they wear and however far off. Each has a row of numbers that the shader reads: where they stand, what they do, whose colours. All outfits share one picture of colours.
- **The nearest six are a second draw,** for their faces move. Cloaks are a third, only in rain.
- **All things are one draw:** what hands hold, what is worked at, the supper, the bowls. What has not moved is not laid again.
- **Whoever is outside the picture is not drawn.** The picture is taken a little wider than it is, as the eye may still turn.
- **Shadows are sorted by where they fall,** so one far person does not put the whole crowd into every shadow square. No shadow that can be seen is left out.
- **A near body is one piece,** not three.

## What a build keeps

The old way needed a form of the shader for many at once, and a build leaves that out if no kept material asks for it. The new way has no such form, so there is nothing to leave out. The other forms (faces, cloaks, fading) each have a material kept as a file. `ItsLooksAreFilesAndNoFormOfThemCanBeLeftOutOfABuild` fails if either stops being true. One old draw remains many at once: the plain far figures, used only without `-city-clothes`.

## The bowl in your hand

Another player now sees it there, on an open palm. Which hand it is in goes with what the hands already send. The sending is tested; two players have not tried it.

## A fault found on the way

About 1 in 300 corners of the nearest faces, by the eyes and the mouth, faced no way at all, which the shader turned into an invalid number: a possible dark or bright speck on a face close by. Mended for everybody, with a test.

## What is proved

- **The same triangles:** for 90 people, dry and in rain, every corner is within 0.2 mm of where it was, in the same colour (`CrowdTogetherTests`). The villages' own crowd is held the same way, dry and wet.
- **The real shader agrees:** `CrowdPerson.hlsl` itself, run in a browser on a software driver, puts all 121,699 corners asked within 0.05 mm of what the tests say, with faces and cloaks (`tools/people-draws/shader.mjs`).
- **The pictures:** at most 29 of 558,000 pixels differ by more than 2 of 255.
- **Both of Unity's compilers** take every pair of the shader's words, for Windows and the Mac, and all 82 assemblies compile.
- **Tests:** all of `Tests.People` (351), and those touched in `Tests.Islandmaker` (46), `Tests.Integration.Islands` (24), `Tests.Castlelived` (7) and `Tests.Player` (12). Lint says no errors.

## Not right yet, worst first

1. **Not seen or timed in Unity.** Fewer draws should mean less work for the processor. The shader reads seven more numbers a corner, and the processor now places held things and lists who is seen; neither is timed.
2. **People behind a house are still drawn.** It would save triangles, not draws. It needs to know which walls truly hide, and a wrong guess makes somebody vanish.
3. **The near bodies at home and in the castle are still a draw each,** up to ten, each painted by a picture of their own.
4. **More memory:** each person seen has their own copy of their figure on the card, some 40 KB in the middle distance. Room is given back once half of it is unused.
5. In the PC's list the rain is asked for with `-town-storm`. Whether it rains there within the wait is not known.

## The PC's list

```sh
node tools/make/build.mjs
node tools/make/town.mjs file coastal-village
node tools/people-draws/pc.mjs out/people --before <the older build's Boat.exe>
```

It stands at the five places in both builds, holds each for 15 seconds after 40 to settle, and prints a table. Look at the pictures in `out/people` as well. In the older build "of people" reads too low, as its dressed people did not say their draws; go by "all draws".

The older build, in a clone of its own:

```sh
git checkout origin/feature/villages-lived-in
git checkout origin/perf/people-draws -- unity/Assets/Boat/Scripts/Measure/PeopleTried.cs unity/Assets/Boat/Scripts/Measure/PeopleTried.cs.meta unity/Assets/Boat/Scripts/Measure/Boat.Measure.asmdef unity/Assets/Boat/Scripts/World/CommandLine.cs
node tools/make/build.mjs
node tools/make/town.mjs file coastal-village
```

Then two players at a supper, one with a bowl in hand.

## What comes next

- The PC's numbers, and a look at faces from close by.
- The near bodies of home and the castle in one draw, by the cities' way.
- Who stands behind a house left out, if the triangles turn out to matter.

## Again

`islands people-draws [supper rain eaves castle city home]` counts; `people-handed <folder>` then `node tools/people-draws/shader.mjs <folder>` asks the shader; `people-pictured <folder>` then `python3 tools/people-draws/pictures.py <folder> <out>` draws. Which file does what: `unity/Assets/Boat/Scripts/People/CLAUDE.md`, "Everybody in one mesh".
