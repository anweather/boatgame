# Clouds while one turns the head, and the high clouds drawn again (brief 579, #1814)

**There is no white speckle in the game.** The speckle ringed by the user belongs to the bench's way of drawing one frame straight. The PC's look at the real game and the bench drawn as the game does agree.
What can be seen is something else, and three causes of it are mended:

| what one sees | the cause | the mend |
|---|---|---|
| thin cloud ends in a hard line with flat tops, in every frame | the two high sheets were cut off at a least thickness | they fade out. No switch: a fault |
| square steps at cloud edges after a turn, still there at frame 30 | what a dot may keep was bounded by whole blocks of traced dots | `-clouds-at-once`, off |
| clouds stay soft for half a second after a turn; dark upright lines where land lets go of them | new dots counted as little as old ones; dots mixed with what was never worked out | the same switch |

**For the user:** [every kind of high cloud](every-kind.jpg), with what weather it tells of.
All pictures are the sky bench's. Nothing here was seen in the running game and no milliseconds were measured: there is no Unity and no graphics card here.

## 1. The square steps and flat tops the PC found

The dots are those of a 2560x1440 screen, enlarged five times without smoothing. Before is the branch this one was cut from.

![Thin cloud, today and mended](thin-cloud.jpg)

**The high sheets' end.** `Veils` drew nothing under a thickness of 0.01, but a sheet in low sunlight is still seen there. It fades to nothing now (`SheetFadesOut`). The thinnest of it is a little fainter than before: that is the price.

![Square steps after a quarter turn, today and mended](square-steps.jpg)

**The square steps.** Each kept dot is held between the least and the most of nine traced dots, and all dots of one block got the same two numbers. Over 72 frames a second a block is 6 dots of the screen wide. So a soft old picture was cut to squares. The bounds now run evenly from one traced dot to the next.
How much more the picture steps on the blocks' grid than off it, in this patch at 120 frames: 0.30 today at frame 30, 0.02 mended, 0.03 at rest. In the first frame it is no better (0.27 against 0.21), at frame 8 half (0.15 against 0.29).

It was not the Open pass's tiles. Those made the dark lines below.

## 2. The frames after something new comes into sight

The bench now draws as the game does at 60 frames a second (one dot in four a frame) and at 120 (one in nine). **At 120 the clouds took longest to come right**: each dot is worked out every 75 ms, and each time counted only 9 %.

**Speckle:** dots that stand alone, lighter or darker than all eight round them by over 10 of 255. At cloud edges after the quarter turn: 0.2 or fewer in a thousand today in every frame, up to 0.4 at rest. So there is none to be gone from sight.

![A quarter turn against a low sun, 120 frames a second](after-a-turn.jpg)

![Behind a cliff's edge going by, 120 frames a second](behind-a-cliff.jpg)

Beside each other, today / mended: how far a dot at a cloud's edge is off the same sky at rest, of 255, and how much of its fine marks is there.

| sky | what | frames a second | frame 1 | frame 2 | frame 4 | frame 8 | frame 16 | frame 30 | frame 60 |
|---|---|---|---|---|---|---|---|---|---|
| half-clouded noon | quarter turn in 0.25 s | 60 | 5 / 2, 70 / 92 % | 5 / 2, 71 / 94 % | 5 / 2, 74 / 95 % | 4 / 1, 78 / 97 % | 3 / 1, 85 / 98 % | 1 / 1, 92 / 100 % | 1 / 1, 98 / 101 % |
| half-clouded noon | quarter turn in 0.25 s | 120 | 9 / 4, 54 / 79 % | 9 / 4, 54 / 79 % | 9 / 4, 55 / 82 % | 8 / 3, 58 / 85 % | 7 / 3, 62 / 88 % | 6 / 2, 69 / 91 % | 4 / 2, 79 / 94 % |
| fair morning | quarter turn in 0.25 s | 60 | 4 / 2, 87 / 96 % | 4 / 1, 88 / 97 % | 4 / 1, 89 / 99 % | 3 / 1, 91 / 99 % | 2 / 1, 93 / 99 % | 1 / 0, 96 / 100 % | 0 / 0, 99 / 100 % |
| fair morning | quarter turn in 0.25 s | 120 | 7 / 4, 80 / 91 % | 7 / 3, 80 / 91 % | 7 / 3, 80 / 93 % | 7 / 2, 81 / 95 % | 6 / 1, 83 / 97 % | 5 / 1, 86 / 98 % | 3 / 1, 91 / 98 % |
| low sun | quarter turn in 0.25 s | 60 | 17 / 11, 55 / 86 % | 16 / 9, 57 / 89 % | 14 / 7, 61 / 92 % | 12 / 6, 67 / 94 % | 8 / 4, 77 / 96 % | 5 / 4, 87 / 98 % | 4 / 4, 96 / 99 % |
| low sun | quarter turn in 0.25 s | 120 | 25 / 15, 31 / 64 % | 24 / 14, 32 / 66 % | 24 / 13, 34 / 69 % | 22 / 11, 37 / 74 % | 20 / 9, 43 / 78 % | 17 / 9, 51 / 81 % | 13 / 8, 65 / 84 % |
| half-clouded noon | slow turn, 20 degrees a second | 60 | 6 / 4, 42 / 68 % | 6 / 3, 46 / 73 % | 6 / 2, 54 / 89 % | 5 / 1, 50 / 90 % | 6 / 2, 50 / 89 % | 6 / 2, 47 / 88 % |  |
| half-clouded noon | slow turn, 20 degrees a second | 120 | 10 / 8, 20 / 32 % | 8 / 5, 28 / 48 % | 9 / 5, 25 / 49 % | 9 / 3, 35 / 75 % | 8 / 2, 32 / 78 % | 11 / 3, 29 / 76 % |  |
| fair morning | slow turn, 20 degrees a second | 60 | 5 / 4, 75 / 82 % | 4 / 2, 76 / 94 % | 4 / 1, 61 / 94 % | 3 / 1, 55 / 91 % | 4 / 1, 50 / 86 % | 8 / 2, 57 / 91 % |  |
| fair morning | slow turn, 20 degrees a second | 120 | 6 / 5, 43 / 52 % | 6 / 3, 86 / 105 % | 7 / 4, 53 / 78 % | 6 / 2, 45 / 83 % | 5 / 2, 36 / 75 % | 6 / 3, 33 / 75 % |  |
| low sun | slow turn, 20 degrees a second | 60 | 27 / 17, 34 / 60 % | 23 / 13, 40 / 68 % | 20 / 9, 47 / 87 % | 19 / 7, 51 / 88 % | 14 / 8, 44 / 81 % | 17 / 11, 43 / 85 % |  |
| low sun | slow turn, 20 degrees a second | 120 | 42 / 26, 20 / 42 % | 45 / 28, -1 / 33 % | 31 / 20, 22 / 47 % | 41 / 16, 17 / 65 % | 31 / 10, 26 / 73 % | 20 / 11, 31 / 62 % |  |
| half-clouded noon | a cliff's edge going by | 60 | 5 / 1, 68 / 92 % | 4 / 1, 78 / 93 % | 5 / 1, 62 / 95 % | 5 / 1, 71 / 97 % | 3 / 1, 79 / 96 % | 2 / 1, 87 / 99 % |  |
| half-clouded noon | a cliff's edge going by | 120 | 10 / 3, 43 / 87 % | 10 / 3, 48 / 79 % | 7 / 2, 51 / 88 % | 8 / 2, 50 / 90 % | 12 / 2, 54 / 91 % | 7 / 3, 58 / 85 % |  |
| fair morning | a cliff's edge going by | 60 | 5 / 1, 64 / 93 % | 3 / 1, 78 / 95 % | 5 / 1, 64 / 97 % | 4 / 1, 71 / 94 % | 3 / 1, 85 / 98 % | 2 / 1, 90 / 98 % |  |
| fair morning | a cliff's edge going by | 120 | 9 / 2, 45 / 94 % | 7 / 2, 59 / 86 % | 6 / 2, 54 / 92 % | 7 / 1, 50 / 91 % | 8 / 2, 45 / 82 % | 7 / 2, 56 / 91 % |  |
| low sun | a cliff's edge going by | 60 | 19 / 10, 46 / 81 % | 7 / 5, 82 / 92 % | 9 / 6, 63 / 95 % | 11 / 7, 64 / 88 % | 9 / 7, 78 / 89 % | 6 / 5, 89 / 96 % |  |
| low sun | a cliff's edge going by | 120 | 24 / 14, 36 / 68 % | 15 / 8, 47 / 70 % | 12 / 8, 59 / 80 % | 19 / 11, 34 / 69 % | 19 / 13, 49 / 68 % | 18 / 15, 51 / 59 % |  |

- After the quarter turn at 120, half a second later (frame 60), today's low sun is still 13 off; the mended one was nearer than that at frame 4 (33 ms).
- The slow turn and the cliff are read from one frame each, by how long ago each column came into sight, so those rows jump about: read them along, not dot by dot.
- **At rest nothing is softer:** at 120 frames the edges had 87 % of the fine marks of a long-gathered sky, 92 % with the mend (the half-clouded noon, measured before the last change to the bounds, which only sharpens).
- **Turning at 6 degrees a second** the flicker of 8-dot patches is the same to within 0.003, noon and fair morning.
- My first form of the mend made real speckle against a low sun (up to 5 dots in a thousand). A young dot may not stand alone now, and it is gone: 0.3 at most after a turn. Two single readings are higher (2.2 and 0.6 in a thousand, the low sun at 60 frames).

**The brief's answer came while this was built:** part 2 was to fall away. The switch was made by then and carries the mend of the square steps, so it is handed over whole. It can be judged on that alone.

### The cost

Sums a dot of the screen for the clouds' gathering, in the first frames, when it is dearest: 80 to 170 standing, 127 to 207 turning; the whole sky 2,830 to 2,919 and 2,928 to 3,008, **about 3 % more**, and 2 to 3 texture reads. One number more is kept for each kept dot. **Whether that is under 0.1 ms only the PC can say.**
Off, the gathering is compiled as before; it doubles the forms of that one small pass while it is a switch.

## 3. The high clouds' kinds, drawn right

![Every hour, toward the sun](by-hour-toward.jpg)

![Every hour, away from the sun](by-hour-away.jpg)

Under each picture the photographs' colours, and ours below them.

**What the bench had drawn wrongly** were only the small tufts and the low heaps, which come from the cloud pass. The five kinds are drawn by the sky itself, which had the right samplers, so what was judged of them stands.

Seen now, and mended (all with `-high-clouds` or `-clear-evening`, both still off):
1. **The torn sheet ended in one clean line across the whole sky,** as if cut, and again lower down. Its edge is ragged now, crisp in some places and fading in others.
2. **Threads were hardly lit at sunset:** 53 off the photograph's cloud high up, 44 now; 35 off the bright ones, 27 now.
3. **Away from a low sun the high clouds were a dull brown-grey.** Lifted: the sheet's bright band from 45 to 32 off.
4. **Small dark specks stood low in the sky after sunset:** the small tufts the sun has left. They let the sky behind them through now.

No kind is ruled in even lines, by the count of #1814.

**Still off the photographs:**
- Low cloud toward the sunset is paler than theirs, 28 to 47 off. Theirs are flat solid bars, which none of the five kinds is.
- With the sun 12 degrees up the sky between the clouds is far darker than in the photographs of the afternoon. Those were taken with a higher sun, so it is no fair measure; but it is also darker than our own sky at sunset. That is today's look, not the kinds'.
- There is no photograph of noon: noon and low sun are held against the afternoon's.
- The sheet's blue gap high up, away from the sunset, is a little pinker: 20 off, 9 before.
- The threads still run toward one point overhead at noon, as straight things do.

## What is not right

1. Nothing is measured in milliseconds, nor seen in the game.
2. `no-scissor.test.mjs` is red as before (a shower's rim 4.4 dots wide, 5.7 asked). Not looked into.
3. In the first frames after a turn the mended edge against a low sun is a little rough, for some 60 ms.
4. Not tried with the switch: storms close by, lightning, and the light clouds. Over the sea of cloud from 2,250 m, one quarter turn: sharper in the first frame, nothing wrong seen, by eye.
5. `flight.test.mjs` was not run; it did not end in half an hour for the brief before.

Two tests that list the sky's keywords were red since `-no-stripes`; they are green.

## Tests

The sky's tests: 817, all green after the keyword lists were mended (one run of all, then those two classes again). The bench's: 48 of 49, the red one above. Every form of the sky's shaders compiles for Windows and the Mac, and the changed passes through Windows' older compiler too. `lint.mjs`: no errors.

## For the PC

1. Home's shore (x 0, z 1100, 12 m up), 17:18, facing 266, 29 up: thin cloud's ends, no switch needed.
2. The same place, a quick quarter turn to 311 degrees, 26 up, over 72 frames a second, with and without `-clouds-at-once`: frames 1, 8 and 30.
3. A walk past a house's corner or a cliff with bright cloud behind it: dark upright lines, with and without.
4. The milliseconds with and without the switch at the village, turning.
5. `-high-clouds sheet -clear-evening 1` at noon and at 18:12.

## Every colour, of 255

| view | place | photograph | ours | off |
|---|---|---|---|---|
| threads-noon-toward | blue in the gaps | 85, 97, 129 | 74, 102, 143 | 11 |
| threads-noon-toward | thin veil | 109, 116, 134 | 96, 118, 155 | 14 |
| threads-noon-toward | lit cloud | 193, 200, 207 | 155, 169, 196 | 29 |
| threads-noon-away | gap | 85, 101, 150 | 54, 82, 122 | 26 |
| threads-noon-away | veil | 138, 149, 177 | 78, 97, 132 | 53 |
| threads-noon-away | bright band | 187, 202, 229 | 138, 152, 179 | 50 |
| threads-low-toward | blue in the gaps | 85, 97, 129 | 36, 51, 73 | 51 |
| threads-low-toward | thin veil | 109, 116, 134 | 60, 69, 88 | 47 |
| threads-low-toward | lit cloud | 193, 200, 207 | 149, 147, 154 | 50 |
| threads-low-away | gap | 85, 101, 150 | 38, 51, 72 | 60 |
| threads-low-away | veil | 138, 149, 177 | 82, 83, 93 | 70 |
| threads-low-away | bright band | 187, 202, 229 | 149, 141, 143 | 65 |
| threads-sunset-toward | sky high up | 82, 93, 123 | 84, 94, 125 | 2 |
| threads-sunset-toward | sky half way | 133, 145, 167 | 133, 142, 163 | 3 |
| threads-sunset-toward | sky low | 196, 200, 203 | 190, 195, 200 | 5 |
| threads-sunset-toward | just over the line | 221, 213, 201 | 220, 212, 200 | 1 |
| threads-sunset-toward | cloud high | 203, 160, 161 | 139, 124, 142 | 44 |
| threads-sunset-toward | cloud bright | 222, 167, 164 | 177, 157, 166 | 27 |
| threads-sunset-toward | cloud low | 227, 151, 133 | 203, 179, 181 | 35 |
| threads-sunset-toward | the sun's place | 252, 182, 112 | 241, 198, 158 | 29 |
| threads-sunset-away | sky high | 103, 121, 138 | 100, 117, 137 | 3 |
| threads-sunset-away | sky half way | 142, 159, 175 | 144, 156, 172 | 3 |
| threads-sunset-away | sky low | 194, 198, 194 | 192, 193, 193 | 3 |
| threads-sunset-away | clouds | 227, 192, 188 | 194, 178, 181 | 21 |
| threads-sunset-away | the band at the bottom | 128, 122, 128 | 132, 126, 131 | 4 |
| threads-after-toward | sky high up | 82, 93, 123 | 78, 88, 118 | 5 |
| threads-after-toward | sky half way | 133, 145, 167 | 124, 133, 153 | 12 |
| threads-after-toward | sky low | 196, 200, 203 | 179, 183, 188 | 16 |
| threads-after-toward | just over the line | 221, 213, 201 | 207, 199, 188 | 14 |
| threads-after-toward | cloud high | 203, 160, 161 | 130, 117, 133 | 52 |
| threads-after-toward | cloud bright | 222, 167, 164 | 167, 148, 157 | 34 |
| threads-after-toward | cloud low | 227, 151, 133 | 190, 170, 172 | 33 |
| threads-after-toward | the sun's place | 252, 182, 112 | 227, 186, 150 | 26 |
| threads-after-away | sky high | 103, 121, 138 | 92, 109, 128 | 11 |
| threads-after-away | sky half way | 142, 159, 175 | 133, 146, 161 | 12 |
| threads-after-away | sky low | 194, 198, 194 | 175, 176, 177 | 20 |
| threads-after-away | clouds | 227, 192, 188 | 168, 160, 165 | 41 |
| threads-after-away | the band at the bottom | 128, 122, 128 | 120, 114, 120 | 8 |
| sheet-noon-toward | blue in the gaps | 85, 97, 129 | 135, 151, 182 | 52 |
| sheet-noon-toward | thin veil | 109, 116, 134 | 175, 187, 211 | 71 |
| sheet-noon-toward | lit cloud | 193, 200, 207 | 206, 216, 236 | 21 |
| sheet-noon-away | gap | 85, 101, 150 | 55, 80, 120 | 27 |
| sheet-noon-away | veil | 138, 149, 177 | 84, 103, 137 | 47 |
| sheet-noon-away | bright band | 187, 202, 229 | 175, 186, 211 | 15 |
| sheet-low-toward | blue in the gaps | 85, 97, 129 | 43, 57, 79 | 44 |
| sheet-low-toward | thin veil | 109, 116, 134 | 117, 114, 121 | 9 |
| sheet-low-toward | lit cloud | 193, 200, 207 | 191, 180, 179 | 20 |
| sheet-low-away | gap | 85, 101, 150 | 72, 76, 90 | 38 |
| sheet-low-away | veil | 138, 149, 177 | 145, 134, 132 | 27 |
| sheet-low-away | bright band | 187, 202, 229 | 201, 185, 178 | 32 |
| sheet-sunset-toward | sky high up | 82, 93, 123 | 88, 96, 126 | 4 |
| sheet-sunset-toward | sky half way | 133, 145, 167 | 140, 144, 164 | 4 |
| sheet-sunset-toward | sky low | 196, 200, 203 | 194, 196, 200 | 3 |
| sheet-sunset-toward | just over the line | 221, 213, 201 | 220, 212, 200 | 1 |
| sheet-sunset-toward | cloud high | 203, 160, 161 | 198, 163, 165 | 4 |
| sheet-sunset-toward | cloud bright | 222, 167, 164 | 206, 169, 171 | 10 |
| sheet-sunset-toward | cloud low | 227, 151, 133 | 213, 180, 177 | 31 |
| sheet-sunset-toward | the sun's place | 252, 182, 112 | 241, 198, 158 | 29 |
| sheet-sunset-away | sky high | 103, 121, 138 | 135, 133, 147 | 20 |
| sheet-sunset-away | sky half way | 142, 159, 175 | 138, 153, 170 | 5 |
| sheet-sunset-away | sky low | 194, 198, 194 | 190, 194, 194 | 3 |
| sheet-sunset-away | clouds | 227, 192, 188 | 216, 182, 180 | 10 |
| sheet-sunset-away | the band at the bottom | 128, 122, 128 | 132, 126, 131 | 4 |
| sheet-after-toward | sky high up | 82, 93, 123 | 82, 90, 118 | 3 |
| sheet-after-toward | sky half way | 133, 145, 167 | 132, 136, 154 | 9 |
| sheet-after-toward | sky low | 196, 200, 203 | 182, 184, 188 | 15 |
| sheet-after-toward | just over the line | 221, 213, 201 | 207, 199, 189 | 13 |
| sheet-after-toward | cloud high | 203, 160, 161 | 186, 153, 155 | 11 |
| sheet-after-toward | cloud bright | 222, 167, 164 | 194, 159, 161 | 17 |
| sheet-after-toward | cloud low | 227, 151, 133 | 200, 170, 168 | 28 |
| sheet-after-toward | the sun's place | 252, 182, 112 | 227, 186, 150 | 26 |
| sheet-after-away | sky high | 103, 121, 138 | 117, 120, 135 | 9 |
| sheet-after-away | sky half way | 142, 159, 175 | 129, 143, 160 | 15 |
| sheet-after-away | sky low | 194, 198, 194 | 174, 177, 179 | 19 |
| sheet-after-away | clouds | 227, 192, 188 | 185, 159, 160 | 35 |
| sheet-after-away | the band at the bottom | 128, 122, 128 | 120, 115, 120 | 8 |
| veil-noon-toward | blue in the gaps | 85, 97, 129 | 161, 176, 204 | 77 |
| veil-noon-toward | thin veil | 109, 116, 134 | 175, 187, 212 | 72 |
| veil-noon-toward | lit cloud | 193, 200, 207 | 206, 215, 235 | 20 |
| veil-noon-away | gap | 85, 101, 150 | 140, 153, 180 | 47 |
| veil-noon-away | veil | 138, 149, 177 | 153, 165, 189 | 14 |
| veil-noon-away | bright band | 187, 202, 229 | 163, 175, 201 | 26 |
| veil-low-toward | blue in the gaps | 85, 97, 129 | 146, 139, 142 | 43 |
| veil-low-toward | thin veil | 109, 116, 134 | 158, 147, 145 | 34 |
| veil-low-toward | lit cloud | 193, 200, 207 | 217, 204, 199 | 15 |
| veil-low-away | gap | 85, 101, 150 | 159, 149, 149 | 51 |
| veil-low-away | veil | 138, 149, 177 | 162, 150, 147 | 22 |
| veil-low-away | bright band | 187, 202, 229 | 172, 160, 159 | 48 |
| veil-sunset-toward | sky high up | 82, 93, 123 | 177, 147, 155 | 66 |
| veil-sunset-toward | sky half way | 133, 145, 167 | 189, 164, 172 | 34 |
| veil-sunset-toward | sky low | 196, 200, 203 | 207, 198, 197 | 8 |
| veil-sunset-toward | just over the line | 221, 213, 201 | 220, 212, 200 | 1 |
| veil-sunset-toward | cloud high | 203, 160, 161 | 194, 157, 160 | 5 |
| veil-sunset-toward | cloud bright | 222, 167, 164 | 195, 162, 166 | 16 |
| veil-sunset-toward | cloud low | 227, 151, 133 | 213, 178, 176 | 31 |
| veil-sunset-toward | the sun's place | 252, 182, 112 | 241, 198, 158 | 29 |
| veil-sunset-away | sky high | 103, 121, 138 | 185, 163, 166 | 56 |
| veil-sunset-away | sky half way | 142, 159, 175 | 190, 174, 180 | 29 |
| veil-sunset-away | sky low | 194, 198, 194 | 204, 196, 193 | 6 |
| veil-sunset-away | clouds | 227, 192, 188 | 196, 170, 171 | 24 |
| veil-sunset-away | the band at the bottom | 128, 122, 128 | 132, 126, 131 | 4 |
| veil-after-toward | sky high up | 82, 93, 123 | 167, 138, 145 | 57 |
| veil-after-toward | sky half way | 133, 145, 167 | 177, 154, 162 | 26 |
| veil-after-toward | sky low | 196, 200, 203 | 195, 186, 185 | 13 |
| veil-after-toward | just over the line | 221, 213, 201 | 207, 199, 188 | 14 |
| veil-after-toward | cloud high | 203, 160, 161 | 182, 147, 151 | 15 |
| veil-after-toward | cloud bright | 222, 167, 164 | 183, 151, 156 | 25 |
| veil-after-toward | cloud low | 227, 151, 133 | 199, 169, 168 | 28 |
| veil-after-toward | the sun's place | 252, 182, 112 | 227, 186, 150 | 26 |
| veil-after-away | sky high | 103, 121, 138 | 153, 139, 146 | 31 |
| veil-after-away | sky half way | 142, 159, 175 | 160, 152, 161 | 14 |
| veil-after-away | sky low | 194, 198, 194 | 179, 172, 173 | 21 |
| veil-after-away | clouds | 227, 192, 188 | 169, 150, 154 | 46 |
| veil-after-away | the band at the bottom | 128, 122, 128 | 120, 115, 120 | 8 |
| ripples-noon-toward | blue in the gaps | 85, 97, 129 | 58, 90, 134 | 16 |
| ripples-noon-toward | thin veil | 109, 116, 134 | 132, 148, 177 | 34 |
| ripples-noon-toward | lit cloud | 193, 200, 207 | 181, 193, 217 | 10 |
| ripples-noon-away | gap | 85, 101, 150 | 48, 75, 114 | 33 |
| ripples-noon-away | veil | 138, 149, 177 | 89, 107, 139 | 43 |
| ripples-noon-away | bright band | 187, 202, 229 | 141, 156, 185 | 45 |
| ripples-low-toward | blue in the gaps | 85, 97, 129 | 22, 38, 61 | 63 |
| ripples-low-toward | thin veil | 109, 116, 134 | 62, 70, 89 | 46 |
| ripples-low-toward | lit cloud | 193, 200, 207 | 176, 170, 173 | 28 |
| ripples-low-away | gap | 85, 101, 150 | 27, 40, 62 | 70 |
| ripples-low-away | veil | 138, 149, 177 | 101, 98, 105 | 55 |
| ripples-low-away | bright band | 187, 202, 229 | 160, 150, 150 | 57 |
| ripples-sunset-toward | sky high up | 82, 93, 123 | 75, 89, 122 | 5 |
| ripples-sunset-toward | sky half way | 133, 145, 167 | 142, 148, 167 | 6 |
| ripples-sunset-toward | sky low | 196, 200, 203 | 195, 198, 201 | 2 |
| ripples-sunset-toward | just over the line | 221, 213, 201 | 220, 212, 200 | 1 |
| ripples-sunset-toward | cloud high | 203, 160, 161 | 166, 140, 151 | 25 |
| ripples-sunset-toward | cloud bright | 222, 167, 164 | 197, 165, 170 | 15 |
| ripples-sunset-toward | cloud low | 227, 151, 133 | 209, 179, 179 | 33 |
| ripples-sunset-toward | the sun's place | 252, 182, 112 | 241, 198, 158 | 29 |
| ripples-sunset-away | sky high | 103, 121, 138 | 94, 113, 135 | 7 |
| ripples-sunset-away | sky half way | 142, 159, 175 | 140, 156, 172 | 3 |
| ripples-sunset-away | sky low | 194, 198, 194 | 183, 190, 192 | 8 |
| ripples-sunset-away | clouds | 227, 192, 188 | 198, 173, 174 | 21 |
| ripples-sunset-away | the band at the bottom | 128, 122, 128 | 132, 126, 131 | 4 |
| ripples-after-toward | sky high up | 82, 93, 123 | 70, 83, 115 | 10 |
| ripples-after-toward | sky half way | 133, 145, 167 | 134, 139, 157 | 7 |
| ripples-after-toward | sky low | 196, 200, 203 | 183, 186, 189 | 13 |
| ripples-after-toward | just over the line | 221, 213, 201 | 207, 199, 188 | 13 |
| ripples-after-toward | cloud high | 203, 160, 161 | 156, 132, 142 | 34 |
| ripples-after-toward | cloud bright | 222, 167, 164 | 185, 155, 160 | 23 |
| ripples-after-toward | cloud low | 227, 151, 133 | 197, 169, 169 | 29 |
| ripples-after-toward | the sun's place | 252, 182, 112 | 227, 186, 150 | 26 |
| ripples-after-away | sky high | 103, 121, 138 | 88, 106, 126 | 14 |
| ripples-after-away | sky half way | 142, 159, 175 | 131, 146, 162 | 13 |
| ripples-after-away | sky low | 194, 198, 194 | 171, 178, 180 | 19 |
| ripples-after-away | clouds | 227, 192, 188 | 168, 151, 156 | 45 |
| ripples-after-away | the band at the bottom | 128, 122, 128 | 120, 114, 120 | 8 |
| plume-noon-toward | blue in the gaps | 85, 97, 129 | 58, 91, 135 | 16 |
| plume-noon-toward | thin veil | 109, 116, 134 | 88, 112, 151 | 16 |
| plume-noon-toward | lit cloud | 193, 200, 207 | 203, 213, 233 | 18 |
| plume-noon-away | gap | 85, 101, 150 | 44, 73, 114 | 35 |
| plume-noon-away | veil | 138, 149, 177 | 56, 84, 125 | 68 |
| plume-noon-away | bright band | 187, 202, 229 | 144, 156, 180 | 46 |
| plume-low-toward | blue in the gaps | 85, 97, 129 | 25, 43, 68 | 58 |
| plume-low-toward | thin veil | 109, 116, 134 | 50, 67, 92 | 50 |
| plume-low-toward | lit cloud | 193, 200, 207 | 207, 190, 183 | 17 |
| plume-low-away | gap | 85, 101, 150 | 23, 40, 64 | 71 |
| plume-low-away | veil | 138, 149, 177 | 99, 97, 105 | 56 |
| plume-low-away | bright band | 187, 202, 229 | 208, 191, 183 | 30 |
| plume-sunset-toward | sky high up | 82, 93, 123 | 76, 90, 123 | 4 |
| plume-sunset-toward | sky half way | 133, 145, 167 | 122, 135, 159 | 10 |
| plume-sunset-toward | sky low | 196, 200, 203 | 189, 194, 199 | 5 |
| plume-sunset-toward | just over the line | 221, 213, 201 | 220, 212, 201 | 1 |
| plume-sunset-toward | cloud high | 203, 160, 161 | 217, 175, 172 | 14 |
| plume-sunset-toward | cloud bright | 222, 167, 164 | 137, 147, 167 | 50 |
| plume-sunset-toward | cloud low | 227, 151, 133 | 203, 197, 195 | 47 |
| plume-sunset-toward | the sun's place | 252, 182, 112 | 241, 198, 158 | 29 |
| plume-sunset-away | sky high | 103, 121, 138 | 99, 117, 138 | 3 |
| plume-sunset-away | sky half way | 142, 159, 175 | 133, 151, 168 | 8 |
| plume-sunset-away | sky low | 194, 198, 194 | 181, 188, 191 | 10 |
| plume-sunset-away | clouds | 227, 192, 188 | 190, 166, 169 | 28 |
| plume-sunset-away | the band at the bottom | 128, 122, 128 | 132, 126, 131 | 4 |
| plume-after-toward | sky high up | 82, 93, 123 | 71, 84, 115 | 9 |
| plume-after-toward | sky half way | 133, 145, 167 | 115, 127, 149 | 18 |
| plume-after-toward | sky low | 196, 200, 203 | 178, 183, 187 | 17 |
| plume-after-toward | just over the line | 221, 213, 201 | 207, 199, 189 | 13 |
| plume-after-toward | cloud high | 203, 160, 161 | 204, 164, 162 | 3 |
| plume-after-toward | cloud bright | 222, 167, 164 | 129, 138, 157 | 56 |
| plume-after-toward | cloud low | 227, 151, 133 | 194, 192, 190 | 45 |
| plume-after-toward | the sun's place | 252, 182, 112 | 227, 186, 150 | 26 |
| plume-after-away | sky high | 103, 121, 138 | 92, 109, 129 | 11 |
| plume-after-away | sky half way | 142, 159, 175 | 125, 141, 158 | 17 |
| plume-after-away | sky low | 194, 198, 194 | 170, 177, 180 | 21 |
| plume-after-away | clouds | 227, 192, 188 | 157, 141, 148 | 55 |
| plume-after-away | the band at the bottom | 128, 122, 128 | 120, 114, 120 | 8 |
