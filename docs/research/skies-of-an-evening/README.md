# The skies of an evening

**The question:** which skies does a crew really spend its evenings under, and which of them look worst for the time they are seen?

**How:** `core/Experiments/FirstEvenings` plays three hours on 200 seeds with its three kinds of crew, each as two players
and as one: 1,200 evenings, 216,000 minutes. `EveningSkies.cs` asks the game's own weather, sun, moon and fog what is over
the boat in the middle of each minute. `kinds.py` sorts the minutes into 17 kinds. The minute nearest each kind's middle
weather and hour was then drawn from the deck.

- **What an evening looks like:** [evening.jpg](evening.jpg), the kinds in order of time spent, every new look on.
- The same views with the looks on and off, side by side: [looks-on-beside-off.jpg](looks-on-beside-off.jpg).

## The kinds

A spell is counted in whole played minutes, so anything shorter than a minute counts as one or is missed.

| | Kind | Share | Minutes an evening | A spell: middle, 9 in 10 under | Spells an evening |
|---|---|---|---|---|---|
| 1 | day, fair with heaped clouds | 13.5% | 24 | 2, 6 | 9 |
| 2 | fog by day | 12.5% | 22 | 2, 6 | 9 |
| 3 | moonless night, open | 11.6% | 21 | 2, 5 | 10 |
| 4 | day, all grey | 9.8% | 18 | 3, 9 | 4 |
| 5 | day, broken overcast | 8.7% | 16 | 2, 6 | 6 |
| 6 | moonlit night, open | 8.5% | 15 | 1, 4 | 8 |
| 7 | moonless night, broken overcast | 7.2% | 13 | 2, 4 | 6 |
| 8 | night, all grey | 6.2% | 11 | 2, 4 | 4 |
| 9 | low sun, open sky with heaped clouds | 3.9% | 7 | under 1 | 7 |
| 10 | moonlit night, broken overcast | 3.8% | 7 | 1, 4 | 3 |
| 11 | rain by night | 3.1% | 6 | 4, 5 | 2 |
| 12 | day, blue overhead | 2.7% | 5 | 2, 6 | 2 |
| 13 | low sun, all grey | 2.3% | 4 | under 1 | 4 |
| 14 | low sun, broken overcast | 1.9% | 3 | under 1 | 3 |
| 15 | day, a high milky veil | 1.8% | 3 | 4, 5 | 1 |
| 16 | fog by night | 1.4% | 3 | 1, 5 | 1 |
| 17 | rain by day | 1.0% | 2 | 1, 4 | 1 |

"Open" means no overcast, not no clouds. "Low sun" is the sun within 8 degrees of the line, "a moon" one over 5 degrees up
and at least 30% lit.

- **Night** is 41.9% of the time. A moon worth the name is up for 43.9% of it, and for 29.3% with no fog, rain or whole overcast.
- **All grey, fog or rain** is 36.3% of the time and 45.2% of the day. Broken overcast is another 21.6%.
- **The sun within 8 degrees of the line** is 9.3%: 17 minutes an evening, but in about 43 sunrises and sunsets of 23 seconds
  each (55 at the common pace).
- **The sky changes kind** 27 times an hour, once in 2 minutes. The weather alone changes 12 times an hour, the hour of
  the day does the rest: the hurry fits 21 game days into three hours.
- **Where:** 38% near an island, 36% in port, 18% ashore, 8% out at sea.
- **Storms:** one is overhead 0.5% of the time, and storm clouds stand within 10 km for 28%.

## The five that look worst for the time they are seen

Brightness is the mean over the sky, 0 to 255. "Three views" are three worlds' typical minutes.

1. **Moonless night, open (11.6%; all moonless and grey nights 25%).** Nearly black, and most of its stars are gone: 53 in the picture
   against 197 with the looks off. The gathered clouds join into one mass. Brightness 14 against 23, and one of the three
   views has no stars to speak of. `-cloud-fluff` alone does it (12).
2. **Fog by day (12.5%).** A blank card. The whole sky is one grey, 202, varying by 0.1. There is no brighter side toward the sun
   and no thicker or thinner drift. The looks change nothing here.
3. **Day, all grey (9.8%).** Too dark, and smeared like wet paint. At three in the afternoon it is 69, against 160 for a
   fair sky at the same hour and 110 with the looks off. The other two views are 70 and 106. `-cloud-fluff` alone does it (69).
4. **Moonlit nights (12.3%).** As dark as moonless ones: 18, 12 and 10 for the open sky, 11, 8 and 31 for the broken one
   (about 40 with the looks off). The moon's disc shows in none of the six, though all look toward it: cloud covers it or it stands
   above the picture. The sea is grey-black (`#10151c`) under a blue band (`#1d3166`), so the two do not belong together.
5. **Low sun with heaped clouds (3.9%).** The sunset closes over: 40 against 137. With the looks off this minute has open pink
   sky between the heaps; on, it is a purple lid. Alone, `-cloud-fluff` gives 69, `-cloud-gold` with `-cloud-rim` 108 and
   `-sunset-blue` 111: each darkens it, and together they are too much. One view only.

Smaller, but in every rain picture, looks on or off: torn dark ticks stand along the horizon where the rain curtains meet it (4.2% of the time).

**One switch is behind three of the five.** At the evening's ordinary dampness (0.5 to 0.6) `-cloud-fluff` turns separate heaps into a lid.
Its best picture, the fair day, is also the most seen, so it wants fewer or smaller heaps, not removal.

## Is the mix good?

**Not yet: too much fog and a grey opening. There is no lack of change; it changes too fast.** Nothing was changed in the game.

- **Fog: too much.** It takes a quarter of the daylight, nearly always so thick you see 40 m. The setting is `fogDays` (1: every
  place has one each 20-minute day, lasting 3 to 10 minutes).
- **The first half hour: all grey.** From minute 8 to 30, 99% of the time is grey, fog or rain, in every world. 60% of the evening's
  rain falls in the first 25 minutes. It is the low set over the start (`StartLow` in `WeatherCells.cs`, meant to give a new crew
  something to read). `weatherStart` moves the weather past it.
- **Change: too fast.** A day or a night lasts about 4 played minutes. The setting is `dayMinutes` (20).
- **Night: a fair share, but too dark.** Day and night are equal by the sun's path, and no setting changes that. Nor does one change the
  moonless share: `monthDays` only turns the month faster. The mend is the look of the night, not the mix.

What the settings would do, played on 40 of the worlds:

| | as built | `fogDays` 3 | `dayMinutes` 40 |
|---|---|---|---|
| fog | 14.4% | 5.6% | 7.5% |
| of the day: grey, fog or rain | 46.6% | 32.7% | 32.5% |
| night | 41.6% | 41.6% | 43.0% |
| the kind changes an hour | 26 | 26 | 17 |

**Take `fogDays` 3 first:** it moves only what is wrong. `dayMinutes` 40 also slows the boards, food and prices, which count on a
20-minute day (`GameDay`); this trial left those at 20.

**Later evenings.** Begun 10 to 49 days into the weather, at any hour (300 evenings): grey, fog and rain fall to 28.3%, rain to 2.0%, fog rises to
16.9%, night is 44.0%. So the grey opening belongs to the first evening, the fog to all of them.

## How far to trust it

- **The game's own:** weather, fog, storms, sun, moon, the hurry's pace. The crews are `FirstEvenings`' guesses.
- **Mine:** the lines between kinds (at the top of `kinds.py`). The overcast's are where the shader itself goes from heaps to a torn sheet and to a whole one.
- **One picture a kind** cannot stand for all its minutes. Eight kinds were drawn in three worlds; the rest, once.
- **The pictures are a bench's, not Unity's:** no glow, islands, boat, falling rain or fires. The sea bench's own notes say not to judge night; I gave it the
  moon's light from the sky bench's sums, checked against no picture. So check the moonlit sea's colour in Unity before mending it.
- The new looks are `-cloud-fluff`, `-cirrus-combed`, `-cloud-sea`, `-cloud-gold`, `-cloud-rim`, `-sunset-blue` and `-moon-silver`, each at 1.

## Running it

```sh
dotnet build -c Release core/Experiments/FirstEvenings
R=core/Experiments/FirstEvenings/bin/Release/net8.0/first-evenings.dll
dotnet $R worlds 1 200
for k in 1 2 3 4; do dotnet $R skies .cache/skies $k 200 4 & done; wait
S=docs/research/skies-of-an-evening
python3 $S/kinds.py count .cache/skies $S/shares.json
dotnet $R looks $S/picked.txt .cache/looks.json
```

`later`, `fogDays=3` or `dayMinutes=40` after `skies`' numbers makes the other tables. The counts are in the `shares*.json` files.

The sea bench knew neither the new looks nor the night. To draw: a worktree of `origin/chore/sea-without-unity` with this branch's `unity` and
`core` in place of its own and `sea-bench-fitted.patch` applied, this branch's `Perlin.cs` copied beside the sky bench's inputs,
and that `skyinputs` built once; then `node $S/draw.mjs <worktree> $S/picked.txt .cache/looks.json <out> on` (and `off`), and
`python3 $S/sheet.py sheet $S/shares.json <out> $S/evening.jpg on`. About 45 s a picture.
