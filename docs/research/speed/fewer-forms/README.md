# A play build with fewer forms of the dear shaders (brief 621)

A build compiles each shader once for every mix of its words: a *form*. Five shaders took nearly all of the PC's hour and a half. **No Unity was here and no build of this branch was made:** the forms are counted by the repository's own counter, the seconds measured with Windows' own compiler (`d3dcompiler_47`) on a cloud machine with four cores, and the PC's minutes are **reckoned** from the brief's table.

## In short

| The five dear shaders on the PC, 16 at once, minutes, reckoned | as it was | an ordinary build now | a play build now (`--played`) |
|---|---|---|---|
| broken cliffs | 37 | 18 | 9 |
| the clouds' march | 28 | 21 | 6 |
| the haze's line | 7 | 5 | 5 |
| the skybox | 8 | 6 | 6 |
| the land | 32 | 27 | 13 |
| **all five** | **111** | **77** | **40** |

- **A play build should take the PC about 40 minutes and a few for all the rest**, a little over a third of what the same branch would have taken. Make it with `node tools/make/build.mjs --mountain --played`.
- **Everybody's build gains too:** the broken cliffs had twice the forms anything asks for.
- **The look is the same to the dot** in 16 views of the sky and 4 of a cliff's foot ([16 of them](same-to-the-dot.jpg)). No dot does more work; under the clouds 2 to 4 % less.
- **The land is now the dearest.** What would make it cheaper is not proved free, so it is left (below, 3).

## 1. Which forms can be asked for

| Forms of the colour pass | as it was | an ordinary build | `--played` |
|---|---|---|---|
| broken cliffs | 448 | 224 | 112 |
| the clouds' march, the haze's line | 80, 12 | 80, 12 | 16, 4 |
| the skybox | 60 | 60 | 6 |
| the land | 120 | 100 | 50 |
| the sea (not asked for; came along) | 80 | 80 | 24 |
| every shader, every pass | 1,860 | 1,585 | 1,001 |

What went from **every** build, each by a rule in `Editor/FormsNeverMet.cs`:

- **Cliffs drawn many in one draw.** Only the Evening Door's loose stones are, in rock of columns, and they never fade. All other rock had a second form for nothing: half of all.
- **Gravel by a stream on far land.** It is laid on the near ground alone.
- **A paved floor in rock of another kind:** the rule there now knows the cliffs' feet too.

What stays and why: a dark place goes with every kind of rock, for a ship's hold can lie by any cliff; low detail's plain rock stays, for the menu offers it.

**The test** is `core/Tests/FormsAskedTests.cs`. It walks every switch, setting, weather and kind of place, asks the game's own rules which words are on, and looks for that form among those kept, in both kinds of build. It fails if a rule takes away one that is asked for. The words themselves are read out of the shaders. What it cannot walk is Unity's own words (the sun's shadow rings, lamps); those had their rules already.

## 2. Switches that are settled

| Always on | Settled by | Folded in |
|---|---|---|
| the looks of the sky and the sea | the user, 23 December 2026 (D65, D66) | in `--played`; an ordinary build keeps the promised way back, `-not all-looks` |
| the many stars | the user, D66 | in `--played` |
| nights as dark as their sky | in everybody's game with D66 | in `--played` |
| the haze that lies low | **the curator**, 24 December 2026, not the user | in `--played` |
| no stripes, the clear evening, the high clouds | nobody yet; all nine start files type them | in `--played`, and only because they are typed |

**Not folded:** `-clouds-at-once` and `-gravel-streams` (not judged, and little to win); dark places, running sand, the mountain and the storm (they come and go in one game).

**What `--played` means:** those words are on whatever is typed, also when `Boat.exe` is started by a double click. The tool stops if a start file asks for the opposite. Such a build cannot be compared with `-not low-haze` or `-not all-looks`, and a release refuses it.

**The largest thing left:** if the user settles the low haze, every build drops half its forms of the lit shaders.

## 3. A word that saves nothing

None was turned into a number. Counted in the compiled program of one form:

| Word | Instructions it adds | So |
|---|---|---|
| running sand / gravel | 820 / 2,670 of 29,300 | saves sums: stays |
| a dark place | 510 of 14,190 | saves sums: stays |
| low detail's plain rock | takes 1,980 away | stays |
| the patch of soft sand / the land's fading / the cliffs' fading | 16 / 7 / 17 | **saves almost nothing, and still stays** |

With the soft sand's word always on, 20 of a play build's 50 land forms would go. But each of the three may leave a dot out. A shader that may do that keeps the card from skipping dots hidden behind others, everywhere and always. As a number, all land would pay for it. Whether one would notice is for the PC to time, not for a count.

Gone as a number the other way: `-cloud-fluff` over 1 is now 1 in the sky with every look. Nobody types it.

## 4. Why one cloud form took 310 seconds

The compiler was watched at work, thousands of looks at where it stood. About 70 % of its time goes into one step that asks of every value where it is written and read, and does so again after every change. That grows with about the **square of how many values and branches** a form holds, not with how long it is. So cheaper sums do not help. What helps is what a form does not hold:

| Processor seconds of one form here | before | now | what went |
|---|---|---|---|
| march, all looks | 167 | 130 | the fluff's strength is written as 1, which it is |
| march, above the clouds in a storm | 206 | 85 | all that is seen only from below |
| the haze's line | 141 | 112 | a far storm's body is one loop, not written out |
| the skybox that marches | 210 | 152 | the same |
| rock in layers with a foot, in the dark | 81 | 68 | a heap's sums, where no heap comes |

The same form timed twice differs by up to a tenth, so only what is well over that was kept.

**Tried and taken out again:** four noises worked out at once (a quarter fewer instructions, not a second quicker); the rock's and the sand's bumps in loops (slower); the land's stone noise and the valley's edge in loops (nothing, once timed side by side).

## 5. How the PC's minutes were reckoned

- One form of each of the 14 kinds of rock, of the land's main mixes and of all 26 sky forms of a play build was timed here. A cliff form takes 45 s on the mean, a land form 144 s, a march 77 to 179 s.
- The table's 77 s a cliff form and 310 s a march are 1.7 and 1.85 times that. The land was given 1.75.
- The march, the line and the skybox now have so few forms that they take as long as their slowest one.
- **The check:** the table's own times for four of the five, with the land it did not finish reckoned so (31 minutes), come to 95 minutes. The build took an hour and a half.
- **A second check, from the PC:** the third play build took 46 minutes, the greater part of them for the cliffs' 480 forms (`docs/work/reviews/play-build-three/in-unity.md`). Reckoned as here, those take 39.
- "As it was" is this branch before the brief. It has more kinds of rock than the build in the table, 448 forms and not 272.
- **Not in it:** the mountain's own copy of the march. `--played` leaves it 2 forms for 6, but one can take five minutes.

The first build with `--played` compiles everything, and so does the first ordinary one after it.

## 6. The recording for "no stops at first sight"

It still fits: a form on a list that is no longer there is skipped, and nothing breaks. But the PC must record **anew, on this branch**, for the many-in-one-draw cliffs are gone and a play build's words are other ones. It is the same one command, `node tools/measure/play/forms-tour.mjs`. It now makes a development build with `--mountain --played` by itself. A recording of a play build fits a play build; an ordinary one needs its own.

## What is right, what is not, what comes next

**Unity would have refused this branch until the last hour:** three shaders declared a word twice in one pass, from an earlier brief. The third play build's mend is merged here (486653d99), and its lint rule finds nothing more. The forms above are counted with it.

**Right:** all 87 assemblies compile. The changed shaders pass the newer compiler, and the older one took every sky form of a play build, both shaders before a mountain, and the changed rock. The walking page's 20 cloud shaders, made again from these, draw by Windows' Direct3D 11. The core's whole set of tests is green but for four, and the tools' 478 in `tools/lib` are green; the lint ends "no errors".

**Four tests are red, and were before this brief:** all in `CityGroundTests` (a city's steps left bare in the cone and the grid, a street and its bridge on Forge Road). They fail the same on the commit this branch was cut from, and nothing here touches them. One test of the tools is red the same way: `tool-paths`, over a line in `docs/research/speed/kept-on-disk/README.md`.

**Not right, worst first**

1. **No build of this branch was made.** The 40 minutes are reckoned; a quarter either way would not surprise.
2. **Not seen in Unity.** That Unity leaves out just what the rules name was only counted here.
3. The low haze is folded into play builds on the curator's word, not the user's.
4. The land takes a third of what is left.

**Next, for the PC**

1. `node tools/make/build.mjs --mountain --played`: the minutes, and the Editor log's number of forms beside table 1.
2. Two minutes in it: a cliff's foot, the sky at dusk, a stream. Anything pink or missing is a form left out wrongly.
3. `node tools/measure/play/forms-tour.mjs`.
4. If the land is still too slow: home and a beach timed with the soft sand's word always on. No slower, and two in five of the land's forms can go.
