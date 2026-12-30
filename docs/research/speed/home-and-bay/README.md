# Home's shadow and the castle's bay (brief 602)

**No Unity was here and no frame was timed.** Every number is counted by running the game's own code and shaders, or read from its code where it says so. Nothing of this has been seen in Unity.

![Home at noon: before, now, and the difference eight times as strong](home-at-12.jpg)

## In short

1. **Home's village throws its shade with 223 thousand triangles by day and not 1,027.** The brief asked for under 350. What went is what the sun never meets first, so the shadow on the ground stays the same.
2. **Four more things in home's frame cost less, with the same picture:** the houses are handed over by the stretch that is in the picture, the shade in corners is worked out at half size, people further than 11 m throw their shade with a third of their triangles, and the clouds stop asking how clear the air is where it cannot be clear.
3. **The bay is helped in three places:** the clouds do 15% fewer sums, the far wood 25% fewer, and the shade in corners about 70% fewer. The sea is the dearest thing in that picture, and I did not cure it.
4. **I cannot say whether home reaches 120.** By the PC's own rate, the sums I can count explain 4 to 7 of the bay's 8.8 ms, but not home's 16 to 17. Something at home costs time that no count shows. The PC's line with the main thread, the render thread and the card says where to look, and it is the first thing to read.

## 1. Home's shadow

Middle of the village, 10:30, looking to the dock, thousand triangles. "Squares" are the four shadow maps, the nearest first.

| What throws it | Before | by square | Now | by square |
|---|---|---|---|---|
| houses close by, whole | 561 | 129 144 144 144 | 105 | 25 27 27 27 |
| leaves and cloth further off | 302 | 25 84 96 97 | 72 | 7 20 23 23 |
| the rest further off | 164 | 18 44 51 51 | 47 | 7 12 14 14 |
| **the village** | **1,027** | 171 272 291 293 | **223** | 38 58 63 64 |
| palms | 125 | 16 29 39 41 | 125 | the same |
| other plants | 91 | | 91 | the same |
| ground, path stones and rocks | 176 | 34 39 41 62 | 176 | the same |
| **all that was counted** | **1,419** | | **615** | |

| The four looks from there | Before | Now |
|---|---|---|
| to the dock | 1,027 | 223 |
| left | 1,088 | 244 |
| right | 1,184 | 271 |
| back | 1,125 | 258 |

**How:** a shadow map keeps only what the light meets first. The game now works out, once, which triangles those are over the sun's whole path, and hands over only them. No lighter shape had to be drawn for anything.

- **The number of draws is the same** (124). If the PC's time goes on draws, this gives little.
- **It takes a while at the start:** 48 s of work here on workers that give way to everything else, and some 2.6 MB. Until an hour of the day is ready, the whole village is thrown as before. The log says when all of it is.
- **At night, and while a lamp or fire with its own shadows reaches the village, the whole is thrown** as before.

**The shade is the same to the eye.** Nine pairs at 2560x1440, three places at each hour; dots out of 3.7 million that differ:

| | by more than 1 of 255 | by more than 16 | the worst |
|---|---|---|---|
| 9 h | 465 to 2,807 | 63 to 265 | 57 |
| 12 h | 317 to 1,236 | 98 to 188 | 109 |
| 17 h | 94 to 652 | 8 to 154 | 105 |

What differs are single specks at the edge of a leaf's or a twig's shadow. The largest, in the 9 h picture, is two soft patches on the sand that are a little lighter; I found them only by the difference. Full size: [9 h](home-at-9.jpg), [12 h](home-at-12.jpg), [17 h](home-at-17.jpg).

**Tried and left out**
- *The palms' plain shape for their shade.* Half to nine tenths of their shadow falls elsewhere.
- *Keeping the far squares from frame to frame.* Unity's renderer has no such thing, and it would have to be changed inside its own package. It is worth less now: the two far squares hold 128 thousand of the village and not 584.

**People were in none of these numbers.** A body is 1,424 to 1,969 triangles, in up to four squares. Past 11 m it is now 429 to 596. There 4 to 13% of a body's shadow falls elsewhere before it is softened.

## 2. The bay, at noon in fair weather

Sums for each dot of the whole 2560x1440 picture:

| | Before | Now | |
|---|---|---|---|
| **the sea** | 1,470 | 1,470 | 43% of the picture at 3,422 sums and 34 reads a dot; near and far cost about the same |
| **the clouds** | 1,164 | 983 | 1 dot in 16 is worked out, at 18,489 sums before and 15,615 now |
| **the far wood** | 871 | 649 | some 9,000 trees, each a flat picture, laid twice; reads 17 before and 10 now for each dot of the screen |
| **the shade in corners** | up to 700 | up to 207 | read from its code: 25 reads before, 10 now, only where something is near |
| the sky and haze | 397 | 397 | |
| the foam's map | 240 | 240 | 1,024 a side, 837 sums each |
| the clouds put together | 80 | 80 | |
| the clouds' shade on the ground | 38 | 38 | |

- **The clouds' low half costs next to nothing.** Under the horizon both clouds and haze stop at once.
- **The clouds are the same picture:** four skies before and after (the bay, home, evening, grey), and not one dot differs. Under a cloudier sky the gain is 3% and not 15%.
- **The sea is not cured.** Its dearest part is the mirror of near things (556 sums, 18 of the 34 reads); the rest is spread thin. Skipping the mirror where nothing stands above the shore saves about a third of that part, some 0.1 ms by the PC's rate. I did not think that worth a new pass that can go wrong.
- **The castle's far form** is 179 thousand triangles, drawn twice, for 4% of the picture. It throws no shadow there.
- **The far wood was hidden from the older counts.** A tree beyond some 100 m is a picture on a flat card, and every dot of the card was worked out, mostly empty ones. Now the card is cut to the tree's outline, an empty dot stops early, and the slopes only the shade in corners reads are left out past its reach. The game's own shader drew the bay's trees both ways: 2 to 85 dots of 3.7 million differ for each kind, and up to 215 from 400 m up. The market gains too: 680 sums a dot to 465. Hawthorn and oak came out empty in this bench, so for them only a test says that the outline holds the tree.
- **The fall from 187 to 113 frames between 29 and 30 December is still not explained.** The new switches I could count add about 1%.

## 3. Home by day, pass by pass

From the code and by count, 2560x1440, before this work unless it says "now". Triangles in thousands, dots in millions.

| Pass | Size | What it costs | Mended? |
|---|---|---|---|
| the sun's shadow | four of 2,048 a side | 1,419 triangles | **615 now**; people past 11 m by a third |
| depth and slopes laid first | full, 4 samples | the village's 515 triangles, and the ground and plants | **village 160 to 414 now** |
| shade in corners | full | up to 25 reads, 700 sums a dot | **half size now**: 10 reads, 207 sums |
| houses painted | full, 4 samples | 515 triangles; 4.1 dots at 1,451 sums, 18 reads (counted at night) | **160 to 414 triangles now**; dots by brief 582 |
| ground | the same | 16% of the picture at 1,651 sums, 4 reads | no |
| grass | the same | 7.6 to 8.7 dots worked out for 0.7 to 0.9 shown | no |
| palms and plants | the same | 128 triangles; 0.4 dots for 0.01 shown, looking to the dock | **far trees cheaper now**, as at the bay; not counted at home |
| clouds | 1 dot in 16 | nothing behind land and walls already | **3 to 15% fewer sums now** |
| sky and haze | full | 397 sums a dot of the bay's picture | no |
| small waves | 256 a side, three | small | no |
| foam's map | 1,024 a side | 837 sums each, also far from the shore | no |
| copies of colour and depth, tone, edges | full | a few reads | no |

**The village by the stretch in the picture:** four looks from its middle hand over 414, 229, 193 and 160 thousand of its 515, in both drawings, with no more draws. From the beach, 467. Choosing takes 0.02 to 0.13 ms here.

**Shade in corners, full against half:** at worst 93 dots of 3.7 million differ by more than 16, the worst by 40.

### What is left, by what I think it would give

| | What it would give |
|---|---|
| 1. The fire's own shadows by the same rule as the sun's (evening and night) | most of 1,495 thousand triangles each frame |
| 2. Grass: fewer layers where the camera looks along it | up to a few million dots each frame at home; needs an eye on the picture |
| 3. The castle's far wood, a group of trees on one card far off | up to some 500 of the 649 sums a dot at the bay |
| 4. The palms' and path stones' shade by the same rule | up to some 150 of the 615 thousand left; palms sway, so theirs is harder |
| 5. The foam's map every other frame, or not at all inland | up to 240 sums a dot |
| 6. The sea's mirror only where something stands | about 0.1 ms at the bay |

No person, flame or plant was taken away.

## What is right, what is not, what comes next

**Right:** all 87 assemblies compile. The changed shaders of the clouds and the far trees pass Unity's compiler. The tests of what was touched pass, with new ones for the shade, the stretches, the people and the trees' outline. I did not run the whole set. The lint ends "no errors".

**Not right, worst first**
1. Never seen in Unity. Watch for holes in shadows, for walls that vanish at the picture's edge when one turns, and for far trees with a side cut off.
2. Whether home reaches 120 is open, and what costs most of its time is not found.
3. The bay's dearest thing, the sea, is as dear as before, and its fall of 29 to 30 December is not explained.
4. The sun's path is worked out at steps. Between two of them at most 88 dots in a million of the shadow map are wrong, at the hours I tried.
5. In the first minute or so the village still throws everything, so a number taken then is the old one.

**Next:** the five minutes below. If the card is the slow one, 1 and 2 of the list. If it is a thread of the processor, the draws and what the game does each frame, which this brief did not look at.

## For the PC: five minutes

Build first. `SW` is the start file's switches: `-land-first -life-first -gravel-streams -river-to-follow -worn-valley -old-land -castle-town -castle-isle -dark-places -city-clothes -leading-marks -between-two -find-the-way -asks-that-send -sea-lion -high-clouds -clear-evening -no-stripes`.

| | Command | Before | Read |
|---|---|---|---|
| 1 | `node tools/measure/land/home-try.mjs tools/measure/land/tries/four-slow-home.isle.txt out/home -- SW` | 55, before brief 582 | `FPS village`: frames, and the three ms at the line's end |
| 2 | the same into `out/home-whole`, with `-shade-all-day` after `SW` | | what the village's shade alone is worth |
| 3 | 1 again into `out/home-small`, with `--size 1280x720` before `--` | | if the frames hardly rise, it is not the dots that are dear |
| 4 | `node tools/measure/land/home-try.mjs tools/measure/land/tries/four-slow-castle.isle.txt out/castle -- SW` | the bay 113 | `FPS bay` |

- A before for all of it at once is brief 582's build: add `--build <its Boat.exe>` to 1 and 4.
- **Look in the log of 1 for** `SHADE of the village: what the sun meets first is known for its whole path`. If it comes after the `FPS` line, the number may be of the old shade.
- By eye, one minute in the village: turn on the spot, watch the ground under the big tree, look at the hills' far trees, and stand there from 17:30 while the fire's own shadows come on.
