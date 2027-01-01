# The sea seen from high up at sunset and dusk (brief 673, #1712)

From the crow's nest, a peak or the air, the evening sea now shows the sky's light on its waves. It was a smooth teal near by and a brown band far off. It costs slightly less than before.

Drawn with the game's own shaders on the sea bench, without Unity. **Nobody has seen it in the running game, and its frame rate is not measured.**

## The pictures (before on the left, now on the right)

1. [Sunset from the crow's nest](1-sunset-nest-away.jpg)
2. [Sunset from 250 m](2-sunset-250m-away.jpg)
3. [Sunset from 500 m](3-sunset-500m-away.jpg)
4. [Dusk from 250 m, toward the glow](4-dusk-250m-toward.jpg)
5. [Beside a photograph](5-beside-a-photograph.jpg)
6. [What was left as it was](6-left-as-it-was.jpg): the deck, noon, moon, a grey dawn

## What was true before this

- **Right already, and left alone:** the moonlit night (at least 16 levels darker than the sky at the line outside the moon's path, which is broken and widens toward the eye), noon, and the view into the setting sun.
- **Not flat by the numbers, but wrong to the eye:** sunset away from the sun. The mends of 29 December had brought it under the limit (0.5 to 3.6 square degrees of 8), as smooth teal under brick red.
- **Still wrong:** dusk from 500 m, with 13 square degrees of flat water away from the glow and 36 toward it.

## What changed

- **The sky on the waves.** A wave's far side holds the sky, and its near side is dark blue water. The steepest catch the colour of the line. Away from the sun at sunset, and every way at dusk.
- **Lanes of wind.** The lit marks gather in some lanes and leave others dark. Far off they are long soft streaks; my first try had blotches with hard edges there.
- **Waves nearly to the line.** At a low sun they fade out about three times further off.
- **Less brown far off.** The air before the far water is bluer at a low sun.

It is in `SeaFromHigh.hlsl`, which is compiled in only from 9 m up, so a raft's sea has none of it.

## What it costs

Sums and texture reads a dot of sea, counted as the branches are truly taken:

| view | before | now |
|---|---|---|
| sunset, crow's nest | 5521 and 71.6 | 5450 and 71.6 |
| sunset, 250 m | 5494 and 63.6 | 5452 and 63.5 |
| dusk, 500 m, toward the glow | 5601 and 68.2 | 5595 and 68.4 |
| noon, 250 m | 5088 and 65.9 | 4967 and 65.6 |
| noon, deck | 2286 and 26.0 | 2284 and 26.0 |

The new look costs about 90 sums. They are paid for by working out the same high waves with less repeated arithmetic. Dusk from 500 m reads 0.2 of a texture more a dot, because the waves reach further.

## What did not change

The largest change of any dot, of 255: deck 1 (all five lights), noon 1, moon 1, grey dawn 7.

## What three strangers said, two rounds

- **Both rounds:** the one shown before and after without being told which was which chose the new sea in all five pairs.
- **Round one:** only two flat tones, waves that stop half way to the line, a brown band. Mended.
- **Round two:** the peach marks were flat, hard-edged and evenly scattered, and looked like printed cloth. Marks out of 10 were 4 to 6. I then graded them and gathered them in lanes. **No stranger has seen that last mend.**

## What is not right yet

- From 250 and 500 m the lit marks still look too large for the height, and some near ones are still flat patches.
- From the crow's nest the near water is still rather teal, because the look is only partly in at 15 m. Even ripples and long parallel bands there look combed.
- Toward the glow at dusk there is no brighter path under the brightest part of the sky.
- The line of the sea shows small straight steps. That was so before.
- Noon from 500 m has too much flat water (29 and 10 square degrees of 8), as before. The brief said to leave the day alone.
- Four more checks fail exactly as before: the haze at a grey dawn from 500 m (both ways), a block on the line at noon from 250 m and by moonlight from 500 m, and a trace of pure black toward the sunset from the deck.

## Moonless nights

The issue's second fault is the sea brighter than its sky by night. Three nights with next to no moon, drawn before and after: 0.4 levels over the sky from the deck at 20:00 (as before), 0.6 under it from 250 m at midnight (0.9 under before); 4 over is allowed. From 250 m the waves reach a little further out than they did.

## The photograph

One was good enough to work from: [KSC-20181101-PH_KLS02_0004](https://images.nasa.gov/details/KSC-20181101-PH_KLS02_0004), NASA/Kim Shiflett, 1 November 2018, taken from a ship after sunset. NASA's pictures are generally free of copyright in the United States; its media guidelines ask that NASA be named and not be made to seem to endorse anything.

**None from a cliff or a plane was found that could be used,** so 250 and 500 m are judged by the ship's picture and by eye. Wikimedia's picture server refused the program (429), as did Unsplash (401) and NOAA's photo library (403), and I stopped at each. My first request to Wikimedia was one search through an address its robots file closes to programs; it was refused, and I did not repeat it. To look at by hand: [Dusk over the Atlantic, May 2025](https://commons.wikimedia.org/wiki/File:Dusk_over_the_Atlantic_May_2025.jpg) (its page says CC BY 4.0).

## Checked

All 314 of the sea's quick tests pass (11 long ones, on breaking crests and whirlpools, were not run). The sea's shader compiles for Windows and the Mac by the older compiler too.

Again: `node tools/sea-bench/line.mjs <folder> --views aloft-views.txt`.

## All fifty views

Flat water in square degrees (at most 8), and how much brighter the sea is than the sky at the line, of 255 (by night at most 4).

| view | flat before | flat now | over the sky before | over the sky now |
|---|---|---|---|---|
| sunset-deck-away | 0.0 | 0.0 | -66.1 | -66.1 |
| sunset-deck-toward | 0.1 | 0.1 | -107.8 | -107.8 |
| sunset-nest-away | 1.8 | 0.4 | -56.3 | -65.4 |
| sunset-nest-toward | 0.2 | 0.2 | -103.7 | -103.7 |
| sunset-60m-away | 0.8 | 0.1 | -55.6 | -67.3 |
| sunset-60m-toward | 0.2 | 0.1 | -98.1 | -99.0 |
| sunset-250m-away | 0.5 | 0.1 | -62.6 | -73.7 |
| sunset-250m-toward | 0.8 | 0.1 | -89.6 | -89.3 |
| sunset-500m-away | 3.6 | 0.1 | -63.1 | -73.8 |
| sunset-500m-toward | 9.1 | 0.2 | -83.6 | -83.4 |
| dusk-deck-away | 0.4 | 0.4 | -16.7 | -16.7 |
| dusk-deck-toward | 0.1 | 0.1 | -96.7 | -96.7 |
| dusk-nest-away | 5.1 | 1.3 | -14.4 | -15.6 |
| dusk-nest-toward | 1.4 | 0.1 | -89.1 | -79.8 |
| dusk-60m-away | 1.5 | 0.1 | -13.8 | -14.8 |
| dusk-60m-toward | 1.0 | 0.0 | -82.5 | -69.0 |
| dusk-250m-away | 1.4 | 0.1 | -10.0 | -11.8 |
| dusk-250m-toward | 2.9 | 0.0 | -74.5 | -66.2 |
| dusk-500m-away | 13.2 | 0.3 | -4.0 | -5.0 |
| dusk-500m-toward | 36.2 | 0.0 | -66.2 | -61.0 |
| moon-deck-away | 1.1 | 1.1 | -17.8 | -17.8 |
| moon-deck-toward | 0.0 | 0.0 | -23.8 | -23.8 |
| moon-nest-away | 0.5 | 0.5 | -16.9 | -16.9 |
| moon-nest-toward | 0.1 | 0.1 | -18.0 | -18.0 |
| moon-60m-away | 0.2 | 0.2 | -17.6 | -17.6 |
| moon-60m-toward | 0.1 | 0.1 | -19.3 | -19.3 |
| moon-250m-away | 0.8 | 0.8 | -17.3 | -17.3 |
| moon-250m-toward | 0.5 | 0.5 | -17.8 | -17.8 |
| moon-500m-away | 3.0 | 2.7 | -16.4 | -16.5 |
| moon-500m-toward | 4.2 | 3.2 | -17.3 | -17.4 |
| grey-deck-away | 0.2 | 0.2 | -34.7 | -34.7 |
| grey-deck-toward | 0.1 | 0.1 | -41.3 | -41.3 |
| grey-nest-away | 1.8 | 1.6 | -30.9 | -30.9 |
| grey-nest-toward | 0.9 | 0.9 | -33.2 | -33.2 |
| grey-60m-away | 0.2 | 0.6 | -31.0 | -31.2 |
| grey-60m-toward | 0.1 | 0.1 | -31.4 | -31.5 |
| grey-250m-away | 1.2 | 0.5 | -21.4 | -21.3 |
| grey-250m-toward | 0.5 | 0.5 | -21.2 | -20.7 |
| grey-500m-away | 4.1 | 1.1 | -14.9 | -14.7 |
| grey-500m-toward | 3.3 | 0.7 | -15.7 | -15.6 |
| noon-deck-away | 0.1 | 0.1 | -104.4 | -104.4 |
| noon-deck-toward | 0.0 | 0.0 | -81.6 | -81.6 |
| noon-nest-away | 2.7 | 2.7 | -103.8 | -103.8 |
| noon-nest-toward | 0.6 | 0.6 | -80.0 | -80.0 |
| noon-60m-away | 0.7 | 0.7 | -98.9 | -98.9 |
| noon-60m-toward | 0.1 | 0.1 | -77.1 | -77.1 |
| noon-250m-away | 5.1 | 5.1 | -83.0 | -83.0 |
| noon-250m-toward | 4.0 | 4.0 | -59.8 | -59.8 |
| noon-500m-away | 28.8 | 28.8 | -79.1 | -79.1 |
| noon-500m-toward | 10.2 | 10.2 | -66.0 | -66.0 |
