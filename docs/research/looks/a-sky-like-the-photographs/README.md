# A sky like the photographs (#1814)

The user sent five photographs of real skies on 28 December 2026. They are private and are not here; what they show is in the brief and, as measured colours, in `tools/sky-bench/photographs.json`.
All pictures here are drawn without Unity on `tools/sky-bench`, every look on, 1600 by 900, out at sea (no island in view). The flat floor under the line is the haze; the bench draws no sea there.
`node tools/sky-bench/photographs.mjs take <folder>` draws them all again and prints the table (about three minutes for all 18; `--only day`, `--only dusk-high` or `--only dusk-heaps` for a part).

## Today's sky, from the photographs' views

- Half past three, a front near (`cirrus` 0.6, "far", and 1, "near"), 35 degrees up: [far, toward the sun](today/day-far-toward.jpg), [across](today/day-far-across.jpg), [away](today/day-far-away.jpg); [near, toward](today/day-near-toward.jpg), [across](today/day-near-across.jpg), [away](today/day-near-away.jpg).
- The sun 1, 2 and 3 degrees under, high cloud, 20 up: toward [1](today/dusk-high-1-toward.jpg), [2](today/dusk-high-2-toward.jpg), [3](today/dusk-high-3-toward.jpg); away [1](today/dusk-high-1-away.jpg), [2](today/dusk-high-2-away.jpg), [3](today/dusk-high-3-away.jpg).
- The same with some low heaps: toward [1](today/dusk-heaps-1-toward.jpg), [2](today/dusk-heaps-2-toward.jpg), [3](today/dusk-heaps-3-toward.jpg); away [1](today/dusk-heaps-1-away.jpg), [2](today/dusk-heaps-2-away.jpg), [3](today/dusk-heaps-3-away.jpg).

### Where the numbers and the eye disagree

- By day with the front far, the blue in the gaps and the thin veil toward the sun are within 3 and 7 of the photograph, yet this is the picture that looks least like it: the colours are right and the shape is wrong (fine straight hairs running out from one point).
- At sunset, 1 degree under, the low cloud toward the sun is within 3 of the photograph's. It does not look it, for the sky behind the cloud is nearly the same pink; in the photograph that sky is a pale blue-grey.
- With the front near, the gaps are 45 to 62 too bright, but there is hardly a gap to measure: the veil lies over all of it.
- Under low heaps "the sky low" is measured on the heaps' dark bodies, which hide it. Read that row from the pictures with high cloud alone.

Where they agree: away from the sun by day our bright bands are a dull grey (80 and 47 off) where the photograph's are nearly white; at sunset every place in the sky between the clouds is too red and too dark, the low sky away from the sun most of all (81 to 118 off), and the band at the bottom is dark plum where the photograph's is a quiet grey-violet (63 to 68 off).

## The high thin cloud as a sheet (`-cirrus-sheet`, off)

Today on the left, the sheet on the right; the same moment, place and weather.

| | today | the sheet |
|---|---|---|
| the front far, toward the sun | [today](today/day-far-toward.jpg) | [the sheet](sheet/day-far-toward.jpg) |
| the front far, across | [today](today/day-far-across.jpg) | [the sheet](sheet/day-far-across.jpg) |
| the front far, away | [today](today/day-far-away.jpg) | [the sheet](sheet/day-far-away.jpg) |
| the front near, toward the sun | [today](today/day-near-toward.jpg) | [the sheet](sheet/day-near-toward.jpg) |
| the front near, across | [today](today/day-near-across.jpg) | [the sheet](sheet/day-near-across.jpg) |
| the front near, away | [today](today/day-near-away.jpg) | [the sheet](sheet/day-near-away.jpg) |

How it thickens as the front comes (`cirrus` 0.2, 0.45, 0.7, 1), 60 degrees aside from the sun: [first](sheet/grows-1.jpg), [then](sheet/grows-2.jpg), [then](sheet/grows-3.jpg), [last](sheet/grows-4.jpg). How often it comes is not touched.

- **What it is:** one tile of smoke (`CirrusSmoke`: patches of every size carried back along a slow turning flow, so their edges are torn and curl), with fine ripples in a few places, long folds and a few short streaks. It is laid twice, turned and sized differently, the fine one pushed about by the broad one. No repeat was seen straight up over 130 degrees of sky.
- **Its light:** thin ice throws the light on, so it is nearly white round the sun, a cool white away from it, and grey where it is thick.
- **It drifts as now** and is as steady as today's while one turns at 6 degrees a second: no patch of the film stands more than 0.33 off its neighbours (today's threads: 0.46; 2 is just seen).
- **Where numbers and eye disagree:** toward the sun the thin veil measures 49 to 73 brighter than the photograph's (109, 116, 134). The photograph is exposed for the sun and so darker all over; ours holds the picture's brightness. Side by side the shapes and the grey folds read alike. Away from the sun the bright bands are 27 short of the photograph's near white (today 47 to 80).
- With the front near and the sun behind one, the fine ripples show most: [here](sheet/day-near-away.jpg), top right. They are the first thing to weaken if they look too neat (`SheetRipples`).

Every measured place:

| view | place | photograph | ours | off |
|---|---|---|---|---|
| day-far-toward | blue in the gaps | 85, 97, 129 | 85, 106, 139 | 8 |
| day-far-toward | thin veil | 109, 116, 134 | 155, 165, 186 | 49 |
| day-far-toward | lit cloud | 193, 200, 207 | 233, 237, 247 | 39 |
| day-far-toward | by the sun | 254, 254, 245 | 253, 253, 254 | 5 |
| day-far-across | blue in the gaps | 85, 97, 129 | 79, 97, 127 | 4 |
| day-far-across | thin veil | 109, 116, 134 | 120, 131, 154 | 16 |
| day-far-across | lit cloud | 193, 200, 207 | 181, 191, 212 | 9 |
| day-far-away | gap | 85, 101, 150 | 87, 99, 125 | 14 |
| day-far-away | veil | 138, 149, 177 | 152, 160, 179 | 11 |
| day-far-away | bright band | 187, 202, 229 | 165, 175, 196 | 28 |
| day-near-toward | blue in the gaps | 85, 97, 129 | 129, 143, 169 | 43 |
| day-near-toward | thin veil | 109, 116, 134 | 181, 189, 208 | 73 |
| day-near-toward | lit cloud | 193, 200, 207 | 236, 240, 249 | 41 |
| day-near-toward | by the sun | 254, 254, 245 | 250, 251, 254 | 6 |
| day-near-across | blue in the gaps | 85, 97, 129 | 114, 126, 149 | 26 |
| day-near-across | thin veil | 109, 116, 134 | 163, 172, 192 | 56 |
| day-near-across | lit cloud | 193, 200, 207 | 204, 212, 229 | 16 |
| day-near-away | gap | 85, 101, 150 | 139, 153, 180 | 46 |
| day-near-away | veil | 138, 149, 177 | 159, 169, 191 | 19 |
| day-near-away | bright band | 187, 202, 229 | 166, 176, 197 | 27 |

## Today's colours, of 255

"Off" is the root of the mean square over the three colours. A gap is the bluest tenth of the dots at that height, a cloud the warmest or the brightest tenth.

| view | place | photograph | ours | off |
|---|---|---|---|---|
| day-far-toward | blue in the gaps | 85, 97, 129 | 80, 99, 130 | 3 |
| day-far-toward | thin veil | 109, 116, 134 | 102, 117, 145 | 7 |
| day-far-toward | lit cloud | 193, 200, 207 | 173, 189, 215 | 14 |
| day-far-toward | by the sun | 254, 254, 245 | 208, 212, 225 | 38 |
| day-far-across | blue in the gaps | 85, 97, 129 | 69, 85, 115 | 14 |
| day-far-across | thin veil | 109, 116, 134 | 91, 103, 129 | 13 |
| day-far-across | lit cloud | 193, 200, 207 | 128, 148, 179 | 51 |
| day-far-away | gap | 85, 101, 150 | 63, 81, 112 | 28 |
| day-far-away | veil | 138, 149, 177 | 79, 91, 116 | 59 |
| day-far-away | bright band | 187, 202, 229 | 103, 122, 153 | 80 |
| day-near-toward | blue in the gaps | 85, 97, 129 | 153, 162, 181 | 62 |
| day-near-toward | thin veil | 109, 116, 134 | 175, 181, 197 | 65 |
| day-near-toward | lit cloud | 193, 200, 207 | 231, 236, 247 | 38 |
| day-near-toward | by the sun | 254, 254, 245 | 245, 246, 251 | 8 |
| day-near-across | blue in the gaps | 85, 97, 129 | 137, 145, 163 | 45 |
| day-near-across | thin veil | 109, 116, 134 | 154, 159, 174 | 43 |
| day-near-across | lit cloud | 193, 200, 207 | 202, 210, 226 | 13 |
| day-near-away | gap | 85, 101, 150 | 117, 126, 147 | 24 |
| day-near-away | veil | 138, 149, 177 | 135, 140, 155 | 14 |
| day-near-away | bright band | 187, 202, 229 | 149, 157, 174 | 47 |
| dusk-high-1-toward | sky high up | 82, 93, 123 | 109, 70, 79 | 33 |
| dusk-high-1-toward | sky half way | 133, 145, 167 | 146, 100, 109 | 43 |
| dusk-high-1-toward | sky low | 196, 200, 203 | 194, 138, 131 | 55 |
| dusk-high-1-toward | just over the line | 221, 213, 201 | 199, 138, 130 | 61 |
| dusk-high-1-toward | cloud high | 203, 160, 161 | 154, 95, 90 | 63 |
| dusk-high-1-toward | cloud bright | 222, 167, 164 | 192, 121, 110 | 44 |
| dusk-high-1-toward | cloud low | 227, 151, 133 | 229, 149, 129 | 3 |
| dusk-high-1-toward | the sun's place | 252, 182, 112 | 215, 136, 121 | 34 |
| dusk-high-1-away | sky high | 103, 121, 138 | 84, 58, 77 | 52 |
| dusk-high-1-away | sky half way | 142, 159, 175 | 119, 83, 101 | 63 |
| dusk-high-1-away | sky low | 194, 198, 194 | 148, 97, 108 | 81 |
| dusk-high-1-away | clouds | 227, 192, 188 | 138, 87, 94 | 96 |
| dusk-high-1-away | the band at the bottom | 128, 122, 128 | 73, 44, 66 | 66 |
| dusk-high-2-toward | sky high up | 82, 93, 123 | 100, 61, 70 | 37 |
| dusk-high-2-toward | sky half way | 133, 145, 167 | 131, 90, 104 | 48 |
| dusk-high-2-toward | sky low | 196, 200, 203 | 189, 137, 135 | 54 |
| dusk-high-2-toward | just over the line | 221, 213, 201 | 194, 142, 139 | 56 |
| dusk-high-2-toward | cloud high | 203, 160, 161 | 136, 81, 80 | 76 |
| dusk-high-2-toward | cloud bright | 222, 167, 164 | 157, 97, 97 | 67 |
| dusk-high-2-toward | cloud low | 227, 151, 133 | 200, 131, 125 | 20 |
| dusk-high-2-toward | the sun's place | 252, 182, 112 | 210, 127, 117 | 40 |
| dusk-high-2-away | sky high | 103, 121, 138 | 75, 48, 66 | 62 |
| dusk-high-2-away | sky half way | 142, 159, 175 | 117, 81, 101 | 64 |
| dusk-high-2-away | sky low | 194, 198, 194 | 115, 77, 95 | 101 |
| dusk-high-2-away | clouds | 227, 192, 188 | 114, 68, 79 | 116 |
| dusk-high-2-away | the band at the bottom | 128, 122, 128 | 60, 46, 70 | 68 |
| dusk-high-3-toward | sky high up | 82, 93, 123 | 88, 58, 73 | 35 |
| dusk-high-3-toward | sky half way | 133, 145, 167 | 116, 85, 105 | 51 |
| dusk-high-3-toward | sky low | 196, 200, 203 | 179, 131, 133 | 57 |
| dusk-high-3-toward | just over the line | 221, 213, 201 | 194, 145, 143 | 54 |
| dusk-high-3-toward | cloud high | 203, 160, 161 | 121, 77, 86 | 80 |
| dusk-high-3-toward | cloud bright | 222, 167, 164 | 129, 85, 96 | 82 |
| dusk-high-3-toward | cloud low | 227, 151, 133 | 184, 132, 133 | 27 |
| dusk-high-3-toward | the sun's place | 252, 182, 112 | 205, 127, 119 | 42 |
| dusk-high-3-away | sky high | 103, 121, 138 | 59, 42, 65 | 67 |
| dusk-high-3-away | sky half way | 142, 159, 175 | 112, 81, 104 | 63 |
| dusk-high-3-away | sky low | 194, 198, 194 | 87, 62, 84 | 118 |
| dusk-high-3-away | clouds | 227, 192, 188 | 138, 94, 112 | 88 |
| dusk-high-3-away | the band at the bottom | 128, 122, 128 | 65, 51, 75 | 63 |
| dusk-heaps-1-toward | sky high up | 82, 93, 123 | 51, 41, 67 | 47 |
| dusk-heaps-1-toward | sky half way | 133, 145, 167 | 81, 56, 79 | 78 |
| dusk-heaps-1-toward | sky low | 196, 200, 203 | 32, 14, 24 | 177 |
| dusk-heaps-1-toward | just over the line | 221, 213, 201 | 184, 124, 117 | 74 |
| dusk-heaps-1-toward | cloud high | 203, 160, 161 | 60, 29, 45 | 130 |
| dusk-heaps-1-toward | cloud bright | 222, 167, 164 | 102, 48, 46 | 119 |
| dusk-heaps-1-toward | cloud low | 227, 151, 133 | 96, 45, 43 | 110 |
| dusk-heaps-1-toward | the sun's place | 252, 182, 112 | 212, 131, 115 | 37 |
| dusk-heaps-1-away | sky high | 103, 121, 138 | 43, 39, 67 | 72 |
| dusk-heaps-1-away | sky half way | 142, 159, 175 | 96, 73, 98 | 72 |
| dusk-heaps-1-away | sky low | 194, 198, 194 | 86, 52, 74 | 126 |
| dusk-heaps-1-away | clouds | 227, 192, 188 | 120, 75, 88 | 108 |
| dusk-heaps-1-away | the band at the bottom | 128, 122, 128 | 73, 44, 66 | 66 |
| dusk-heaps-2-toward | sky high up | 82, 93, 123 | 41, 31, 55 | 58 |
| dusk-heaps-2-toward | sky half way | 133, 145, 167 | 89, 68, 92 | 67 |
| dusk-heaps-2-toward | sky low | 196, 200, 203 | 52, 24, 44 | 160 |
| dusk-heaps-2-toward | just over the line | 221, 213, 201 | 188, 135, 132 | 63 |
| dusk-heaps-2-toward | cloud high | 203, 160, 161 | 49, 19, 39 | 139 |
| dusk-heaps-2-toward | cloud bright | 222, 167, 164 | 70, 25, 41 | 139 |
| dusk-heaps-2-toward | cloud low | 227, 151, 133 | 87, 30, 46 | 118 |
| dusk-heaps-2-toward | the sun's place | 252, 182, 112 | 202, 122, 113 | 45 |
| dusk-heaps-2-away | sky high | 103, 121, 138 | 30, 28, 54 | 84 |
| dusk-heaps-2-away | sky half way | 142, 159, 175 | 83, 60, 84 | 85 |
| dusk-heaps-2-away | sky low | 194, 198, 194 | 54, 31, 56 | 149 |
| dusk-heaps-2-away | clouds | 227, 192, 188 | 134, 90, 109 | 92 |
| dusk-heaps-2-away | the band at the bottom | 128, 122, 128 | 59, 46, 70 | 68 |
| dusk-heaps-3-toward | sky high up | 82, 93, 123 | 38, 32, 57 | 58 |
| dusk-heaps-3-toward | sky half way | 133, 145, 167 | 88, 70, 95 | 66 |
| dusk-heaps-3-toward | sky low | 196, 200, 203 | 41, 17, 37 | 169 |
| dusk-heaps-3-toward | just over the line | 221, 213, 201 | 188, 138, 136 | 60 |
| dusk-heaps-3-toward | cloud high | 203, 160, 161 | 32, 12, 32 | 150 |
| dusk-heaps-3-toward | cloud bright | 222, 167, 164 | 55, 31, 50 | 141 |
| dusk-heaps-3-toward | cloud low | 227, 151, 133 | 117, 73, 84 | 83 |
| dusk-heaps-3-toward | the sun's place | 252, 182, 112 | 204, 125, 118 | 43 |
| dusk-heaps-3-away | sky high | 103, 121, 138 | 31, 31, 58 | 81 |
| dusk-heaps-3-away | sky half way | 142, 159, 175 | 37, 20, 43 | 126 |
| dusk-heaps-3-away | sky low | 194, 198, 194 | 36, 19, 41 | 164 |
| dusk-heaps-3-away | clouds | 227, 192, 188 | 134, 94, 113 | 89 |
| dusk-heaps-3-away | the band at the bottom | 128, 122, 128 | 65, 51, 75 | 63 |
