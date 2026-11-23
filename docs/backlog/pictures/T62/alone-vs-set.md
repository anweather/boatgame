# Ten views taken alone and in the whole set (T62), the batch's second head (unity/Builds/g-batch/head2 and head2-alone)

Each view taken alone (`views.mjs ... --only <view>`) against the same view in the whole set, the same build. The
spec asks every pixel within 1 of 255.

| view | worst pixel difference (of 255) | pixels differing by over 1 | where |
|---|---|---|---|
| d0-alt-250m-level | 27 | 152 | a few specks on the sea |
| hz-0000-fair | 55 | 419 | foam specks on the sea |
| hz-1200-fair | 30 | 2882 | foam specks on the sea |
| hz-1754-fair | 48 | 2756 | foam specks on the sea |
| alt-250m-level | 2 | 103 | none to the eye |
| alt-500m-down30 | 3 | 520 | none to the eye |
| hz-1600-storm | 40 | 7828 | the foam on the near waves |
| w600-deck-sunset | 162 | 323923 | the whole sea, 10 to 20 of 255, its reflection |
| flat-60m-noon | 95 | 59714 | the sea under the camera |
| over-home-300m | 128 | 76655 | the village's smoke |

Before any of T62 (the tip's build, `t62` take against `t62-alone`) the clouds differed too: hz-1200-fair 19584 pixels,
hz-1600-storm 130863, w600-deck-sunset 332375. With the clouds started afresh the sky agrees to the bit in every pair;
what still differs is the sea (foam, its reflection at sunset) and the village's smoke.
