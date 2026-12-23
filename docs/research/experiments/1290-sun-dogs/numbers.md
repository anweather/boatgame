# #1290: the numbers

Made by `dotnet run -c Release --project core/Experiments/E1290`.

## Where ice puts them

Bearings off the sun for the dogs, heights for the arc, from ice's bending (1.307 red, 1.317 violet).

| sun's height | dogs, red edge | dogs, violet edge | arc, red | arc, violet |
|---|---|---|---|---|
| 0 | 21.6 | 22.4 | 57.3 | 59.0 |
| 5 | 21.8 | 22.5 | 57.8 | 59.5 |
| 10 | 22.2 | 23.0 | 59.2 | 61.0 |
| 15 | 23.1 | 23.9 | 61.7 | 63.5 |
| 20 | 24.3 | 25.2 | 65.3 | 67.3 |
| 25 | 26.1 | 27.0 | 70.3 | 72.9 |
| 30 | 28.4 | 29.4 | 78.2 | 82.8 |
| 32 | 29.6 | 30.6 | 84.0 | none |
| 40 | 35.9 | 37.2 | none | none |
| 50 | 50.9 | 52.9 | none | none |

## How far a dog stands out

The brightest of the dog against the mean of the sky 5 degrees nearer the sun, 7 farther and 6 above it: a share of the light, steps of 255 on the screen, and how much redder its inner edge is (steps).

| sun's height | veil | drawn | over the sky round it | steps | red |
|---|---|---|---|---|---|
| 25 | 0.4 | today's ring | 22% | 16.9 | 4.1 |
| 25 | 0.4 | trial's ring alone | 20% | 15.1 | 2.8 |
| 25 | 0.4 | trial with dogs | 55% | 39.1 | 30.3 |
| 25 | 0.7 | today's ring | 25% | 18.8 | 5.3 |
| 25 | 0.7 | trial's ring alone | 24% | 20.4 | 4.8 |
| 25 | 0.7 | trial with dogs | 70% | 34.0 | 33.7 |
| 25 | 1.0 | today's ring | 26% | 10.3 | 2.2 |
| 25 | 1.0 | trial's ring alone | 29% | 13.5 | 4.5 |
| 25 | 1.0 | trial with dogs | 80% | 20.7 | 11.0 |
| 15 | 0.4 | today's ring | 18% | 15.3 | 2.2 |
| 15 | 0.4 | trial's ring alone | 19% | 15.8 | 9.3 |
| 15 | 0.4 | trial with dogs | 50% | 35.7 | 30.8 |
| 15 | 0.7 | today's ring | 20% | 11.2 | 4.5 |
| 15 | 0.7 | trial's ring alone | 23% | 15.9 | 16.3 |
| 15 | 0.7 | trial with dogs | 66% | 25.6 | 26.5 |
| 15 | 1.0 | today's ring | 22% | 8.7 | 0.1 |
| 15 | 1.0 | trial's ring alone | 28% | 11.5 | 8.5 |
| 15 | 1.0 | trial with dogs | 78% | 18.5 | 3.6 |
| 5 | 0.4 | today's ring | 23% | 12.6 | 4.6 |
| 5 | 0.4 | trial's ring alone | 24% | 12.7 | 3.6 |
| 5 | 0.4 | trial with dogs | 46% | 23.4 | -8.9 |
| 5 | 0.7 | today's ring | 23% | 14.7 | 2.2 |
| 5 | 0.7 | trial's ring alone | 25% | 16.8 | -1.7 |
| 5 | 0.7 | trial with dogs | 60% | 27.7 | -19.5 |
| 5 | 1.0 | today's ring | 22% | 11.3 | 0.6 |
| 5 | 1.0 | trial's ring alone | 27% | 14.9 | -7.6 |
| 5 | 1.0 | trial with dogs | 72% | 24.2 | -28.5 |

## Dogs in the real weather

The same looks with the sun 2 to 32 degrees up: 1296. A dog counts as drawn where the open veil at its place is 0.3 or more.

| sun's height | how far off the veil is read | looks | both dogs | one or both | the line names a halo | of those, one or both dogs | dogs with no veil named | with the veil overhead too: one or both | of the named |
|---|---|---|---|---|---|---|---|---|---|
| 2 to 8 | 64 to 258 km | 288 | 0.7% | 8.3% | 8.0% | 4% | 8.0% | 14.9% | 74% |
| 8 to 15 | 34 to 64 km | 360 | 0.3% | 8.9% | 11.4% | 10% | 7.8% | 18.1% | 76% |
| 15 to 25 | 19 to 34 km | 288 | 0.3% | 17.4% | 7.3% | 24% | 15.6% | 25.3% | 86% |
| 25 to 32 | 14 to 19 km | 360 | 0.6% | 10.8% | 11.9% | 19% | 8.6% | 18.3% | 74% |

Over 324 days at the nine places, 128 have a dog at some look: 27 s of dogs a day in all.
- A grey veil, rain or a storm at that place within 120 s: after 8% of the looks with a dog (88), after 27% of those with the open veil overhead (159), after 5% of all low-sun looks (795).
- A grey veil, rain or a storm at that place within 300 s: after 17% of the looks with a dog (88), after 53% of those with the open veil overhead (159), after 11% of all low-sun looks (795).
- A grey veil, rain or a storm at that place within 600 s: after 32% of the looks with a dog (88), after 62% of those with the open veil overhead (159), after 21% of all low-sun looks (795).
