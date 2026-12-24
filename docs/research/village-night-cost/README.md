# What the village and the dock by night cost a weak card (#1647, brief 397)

Counted without a card, at 26df7cbca (sand and sea mended) and after this branch, at the bench's own two views (seed 1, nine in the evening of its day: no moon, clear). **Nothing here is timed: the Mac has to say.**
Triangles: `ashorelaid.dll where 1 --at village-night,dock-night [-all-new]`. Sums: `tools/ashore-bench/bench.mjs draw 1 home <folder> --eyes village-night,dock-night --hour 21 --plants --count kit|grass|land [--turn]`.

## Which part takes it, worst first

"For each dot of the screen" is the sums of a part spread over the whole picture. 0.0.13's own shaders were counted in today's scene; its own village, some huts, was not laid, so it has no line for houses.

| part | the village | 0.0.13 there | the dock | how sure |
|---|---|---|---|---|
| the made houses, their shader | **2,736 sums, now 1,127** | not counted | 340, now 144 | counted with Unity's own lighting |
| the ground | 1,514 | 1,193 | 1,095 | counted, but for its trodden earth, which the bench does not lay, and before the houses hide some of it |
| the grass, eight layers | 839, now 824 | 206 | none | counted, layers cut away too |
| the sun's shadow squares | **2,163 thousand triangles, 309 draws, now none** | 444 thousand, 74 draws | 866 thousand, 150 draws, now none | counted; Unity may have left them out already, a black light's |
| the fire's own shadows, six faces | **1,495 thousand triangles, 176 draws, every frame** | 277 thousand, 41 draws | 1,117 thousand, 139 draws (497, 87) | counted by boxes, so a little too many |
| the houses handed over, twice (depth, then picture) | 699 thousand triangles, 421 behind or beside the eye | none | 699, 385 under two dots | counted |

0.0.13's triangles are today's game with nothing new on, not the old build.
At 0.0036 ms a sum (the beach's 0.002 at 1920x1080, for 2560x1440) the houses' mends are **about 6 ms in the village and under 1 off the dock**. The village is 23 ms over 0.0.13, so most of the rest is still unexplained.

**Not counted by me:** the sky (mended on `perf/the-skys-looks-on-a-weak-card`, not in the Mac's table), the clouds, the sea, the soft shade in corners, the glows, the smoke, the villagers. Off the dock the sea and the sky are most of the picture, so the dock's 19 ms are most likely theirs.

## What the first suspicions came to

- **The many lamps:** sixty-five hang there, but only six light anything; with the fire and eight hearths they were some 600 of a house's 1,517 sums once the rest was mended. A wall now steps over those it is turned from.
- **The ground asking for the fires:** the bench hands it no fires, so not counted; in the code a fire out of reach costs a distance and no more.
- **The houses' own edge, the villagers' shadows, the glow:** not looked at.

## What was mended, the same picture

1. **No shadow squares for a sun that gives no light** (`SunsDisc.Shades`).
2. **A house's dot, 2,533 sums and 60 reads to 1,451 and 18:** lamps, the sun's search for shadows, stains and rooms only where they reach. No dot more than 0.03 of 255 off, by night and by day.
3. **The line that cuts holes in a burnt deck is compiled in only while something is nearly burnt or broken through** (`KIT_CUT`). With it in, an Apple card may not leave out a wall behind a wall: 2,239 thousand dots drawn for 1,610 thousand seen.
4. **The grass** leaves a layer no blade reaches: 2 in the hundred in the village, 7 in the gardens, the same to the bit.

Tried and left: stepping over the grass where the village's ground is kept clear gained nothing.

## To choose, not done

**The fire's shadows from lighter shapes** (`fire-shade.jpg`: as now, then lighter). Seven dots in a hundred differ by more than 1 of 255, the worst by 85, at a lamp's own small shadow; I had to lay a difference over it to find them.
Lighter shapes alone save little (1,495 to 1,417 thousand), for they are joined into larger squares and each goes to more faces. With 10 m squares as well it is 1,017 thousand, at 177 draws. It is worth it only if the Mac finds the fire's shadows dear: `-no-fire-shadows` says what they cost in all.

## What the Mac should time

`village-night` and `dock-night`, at 0add500b9 (the sun's squares), 653625c6e (the houses' sums), 1a81e7a4a (the cut) and the last, and once with `-no-fire-shadows`.
