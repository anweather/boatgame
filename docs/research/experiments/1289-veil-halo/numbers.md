# #1289: the numbers

Made by `dotnet run -c Release --project core/Experiments/E1289`. "Over" is the ring's brightest against the sky 19 degrees (inside) and 28 degrees (outside) from the light: a share of the light itself, and steps of 255 on the screen after the tone curve. "Red" is how much redder (red less blue, steps) the inner edge at 21.7 degrees is than the sky inside. The side of the ring, level with the light.

| light | veil | ring | over inside | over outside | steps inside | steps outside | red |
|---|---|---|---|---|---|---|---|
| sun 60 | 0.4 | none | -5% | 16% | -3.6 | 11.1 | -1.4 |
| sun 60 | 0.4 | today | 16% | 41% | 12.3 | 26.9 | 3.3 |
| sun 60 | 0.4 | trial | 23% | 34% | 16.5 | 22.8 | 15.6 |
| sun 60 | 0.7 | none | -4% | 16% | -4.1 | 13.5 | -1.5 |
| sun 60 | 0.7 | today | 20% | 45% | 14.8 | 32.1 | 3.9 |
| sun 60 | 0.7 | trial | 37% | 36% | 29.1 | 28.4 | 21.8 |
| sun 60 | 1.0 | none | -4% | 16% | -2.0 | 9.6 | -1.3 |
| sun 60 | 1.0 | today | 21% | 47% | 7.7 | 19.0 | 1.5 |
| sun 60 | 1.0 | trial | 53% | 38% | 25.9 | 16.8 | 22.9 |
| sun 30 | 0.4 | none | -5% | 16% | -4.2 | 11.9 | -2.1 |
| sun 30 | 0.4 | today | 11% | 35% | 9.3 | 25.3 | 2.8 |
| sun 30 | 0.4 | trial | 16% | 30% | 12.9 | 21.7 | 13.9 |
| sun 30 | 0.7 | none | -5% | 16% | -4.5 | 13.9 | -1.9 |
| sun 30 | 0.7 | today | 16% | 41% | 10.9 | 29.1 | 3.8 |
| sun 30 | 0.7 | trial | 31% | 34% | 24.5 | 26.2 | 20.7 |
| sun 30 | 1.0 | none | -4% | 16% | -1.9 | 8.8 | -1.4 |
| sun 30 | 1.0 | today | 19% | 44% | 6.6 | 17.1 | 1.3 |
| sun 30 | 1.0 | trial | 47% | 36% | 21.6 | 15.2 | 21.5 |
| sun 10 | 0.4 | none | -6% | 17% | -5.5 | 15.1 | -4.9 |
| sun 10 | 0.4 | today | 1% | 26% | 1.0 | 21.5 | -1.3 |
| sun 10 | 0.4 | trial | 4% | 23% | 3.4 | 19.6 | 6.4 |
| sun 10 | 0.7 | none | -5% | 17% | -2.2 | 11.0 | -3.6 |
| sun 10 | 0.7 | today | 8% | 33% | 3.0 | 16.0 | 0.8 |
| sun 10 | 0.7 | trial | 16% | 28% | 7.4 | 14.1 | 13.1 |
| sun 10 | 1.0 | none | -5% | 17% | -2.4 | 7.4 | 2.7 |
| sun 10 | 1.0 | today | 12% | 38% | 4.4 | 14.2 | -1.0 |
| sun 10 | 1.0 | trial | 31% | 31% | 13.0 | 12.8 | 3.5 |
| full moon 30 | 0.4 | none | -1% | 1% | -0.2 | 0.4 | -0.0 |
| full moon 30 | 0.4 | today | 3% | 5% | 0.8 | 1.3 | 0.1 |
| full moon 30 | 0.4 | trial | 19% | 16% | 4.7 | 4.1 | 3.9 |
| full moon 30 | 0.7 | none | -1% | 3% | -0.3 | 0.7 | -0.1 |
| full moon 30 | 0.7 | today | 5% | 9% | 1.3 | 2.3 | 0.2 |
| full moon 30 | 0.7 | trial | 36% | 28% | 8.6 | 6.9 | 6.4 |
| full moon 30 | 1.0 | none | -1% | 4% | -0.4 | 1.1 | -0.1 |
| full moon 30 | 1.0 | today | 7% | 13% | 1.9 | 3.3 | 0.2 |
| full moon 30 | 1.0 | trial | 57% | 39% | 12.8 | 9.5 | 8.7 |

## The ring in the real weather

Seeds 1 to 3, 12 days each, a look every 60 s, at nine places on home's latitude (1.5 km off home, and 30, 60, 100 and 150 km east and west), the sun 2 degrees up or more: 3240 looks. The weather line names the halo in 317 of them (9.8% of the day). A part of the ring counts as drawn where the open veil there is 0.3 or more.

| how far from home | looks | high veil over 0.4 | grey veil over 0.4 | the line names a halo |
|---|---|---|---|---|
| 0 km | 360 | 0.3% | 0.3% | 0.0% |
| 30 km | 720 | 43.2% | 36.1% | 6.5% |
| 60 km | 720 | 48.8% | 37.8% | 9.7% |
| 100 km | 720 | 71.1% | 51.8% | 17.4% |
| 150 km | 720 | 67.8% | 55.7% | 10.4% |

In 52% of the looks where the line names a halo the crew stands under a deck of low cloud (overcast over 0.4 or humidity 0.8 or more), which hides the sun and most of any ring; the line is said all the same, since it asks after the deck later. Without a deck the halo is named in 4.7% of the day.

| sun's height | looks the line names a halo | ring wholly drawn | half or more drawn | none drawn | the part missing for want of veil | the part under grey veil | lit by the veil overhead: wholly | half or more |
|---|---|---|---|---|---|---|---|---|
| 2 to 15 | 64 | 0% | 3% | 44% | 80% | 11% | 9% | 56% |
| 15 to 35 | 64 | 0% | 0% | 25% | 79% | 9% | 0% | 72% |
| 35 to 55 | 76 | 0% | 9% | 18% | 69% | 8% | 13% | 66% |
| 55 to 90 | 113 | 0% | 36% | 1% | 51% | 5% | 36% | 85% |
| all | 317 | 0% | 16% | 19% | 67% | 8% | 18% | 72% |
| all, no deck | 151 | 0% | 17% | 16% | 67% | 6% | 23% | 77% |

A level look (60 degrees tall) holds the lowest part of the ring only while the sun is under 52 degrees: 60% of the looks the line names. Half a ring or more is drawn in 1.2% of the looks where the line does not name it.
