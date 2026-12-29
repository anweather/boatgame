# A sky like the photographs (#1814)

**To judge**, each off until the user says otherwise:
1. The high cloud in five kinds, `-high-clouds`: [today](today/day-far-toward.jpg), [the torn sheet](kinds/sheet-day.jpg), [threads](kinds/threads-day.jpg), [a veil](kinds/veil-day.jpg), [ripples](kinds/ripples-day.jpg), [a storm's plume](kinds/plume-day.jpg).
2. The clear evening, `-clear-evening`: [today](today/dusk-high-1-toward.jpg), [clear](evening/dusk-high-1-toward.jpg), [half way](evening/half-2-toward.jpg). Its place beside the violet one, and the rule for which evening is which.

Mended with no switch: the dark specks low in a sunset sky.
Not seen in the running game: all of it is drawn without Unity.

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

## The high cloud in kinds, by the weather (`-high-clouds`, off)

The user, 28 December: "Let's keep multiple flavors of the high clouds based on the weather patterns that we have. Don't replace one with the other; each one shows up." None is a roll: the same weather gives the same kind (`HighClouds.cs`).

| the kind | what brings it | what a sailor may read | by day | a low sun |
|---|---|---|---|---|
| **threads** | the first cloud of any front or storm: a front over some 17 km off, a storm that is most of a day away | something is coming, a day off; what they turn into says what | [day](kinds/threads-day.jpg) | [low sun](kinds/threads-low-sun.jpg) |
| **the torn sheet** | the same front some 16 to 11 km off, or a storm of some size nearer | it is large and it holds its course: half a day | [toward the sun](kinds/sheet-day.jpg), [across](kinds/sheet-day-across.jpg), [away](kinds/sheet-day-away.jpg) | [toward](kinds/sheet-low-sun.jpg), [away](kinds/sheet-low-sun-away.jpg) |
| **the smooth veil** | the same front within some 10 km, before the grey | rain within hours | [day](kinds/veil-day.jpg) | [low sun](kinds/veil-low-sun.jpg) |
| **ripples and small tufts** | the threads of a small storm or a shower, as it nears | the high air is unsettled: a shower, short and small | [day](kinds/ripples-day.jpg) | [low sun](kinds/ripples-low-sun.jpg) |
| **the plume** | a storm that has passed: its own top, streaming back from where it is now | the worst is over, and that is the way it went | [day](kinds/plume-day.jpg) | [low sun](kinds/plume-low-sun.jpg) |

**One front coming in**, in dry air with nothing lower before it, by the weather's own numbers at 20, 17.5, 14.5, 12, 8 and 3 km (a kilometre is about an hour of the game): [1](kinds/front-1.jpg), [2](kinds/front-2.jpg), [3](kinds/front-3.jpg), [4](kinds/front-4.jpg), [5](kinds/front-5.jpg), [6](kinds/front-6.jpg).
**The same in a sky as the seed gives it** (seed 8, two hours apart), low heaps and all: [1](kinds/real-front-1.jpg), [2](kinds/real-front-2.jpg), [3](kinds/real-front-3.jpg), [4](kinds/real-front-4.jpg), [5](kinds/real-front-5.jpg), [6](kinds/real-front-6.jpg).

What the code said against the first table:
- **The wind aloft** has one strength in this game, always the same, so it cannot choose. How far off the front is does.
- **Most high cloud comes with storms, not fronts.** By fronts alone threads, sheet and veil would each be seen on about one day in thirty. So a storm of some size sends the same three in the same order, and a small one goes from threads to ripples.
- **Two in one sky:** a front's kinds lie side by side along its way (front-3: threads low, the sheet above); a storm's lie in patches among them. A change takes some three game hours, and nothing jumps, not even where the weather itself drops one storm for another (`HighCloudsTests`).
- **None goes:** the old high veil and the small tufts at 5 km are drawn as before beside these. With the switch the veil's own tufts are fainter and white, for they stood cream beside the new cloud.

**How often** (12 worlds, 3 places, 10 days, an hour apart: 8,640 skies and 360 days; `skyinputs.dll high-clouds 12`). How much high cloud there is was not touched.

| the kind | the most of the sky, of all hours | days it is seen, between lower clouds or better | days under an open sky |
|---|---|---|---|
| threads | 4.4 % | 87 of 360 | 38 |
| the sheet | 3.4 % | 59 | 19 |
| the veil | 12.2 % | 59 | 19 |
| ripples | 10.7 % | 56 | 20 |
| the plume | 9.3 % | 67 | 17 |

The rarest is met about once in six and a half days, and once in some twenty with nothing low in the way. (These places are not those of the feathers' count, so its 68 % without high cloud is 60 % here.)
**Where one never comes: at home.** No ripples and no plume are ever seen over the home island, for no storm comes overhead there: `homeShare` is 0 within `homeKm` 6. I propose nothing in the weather: with `-storms-at-home` (off) its storms bring them. Threads, sheet and veil do come there, but only with a front: 0.8, 1.5 and 1.6 % of the hours, nearly always behind low cloud.

`-high-clouds` alone lets the weather choose; `-high-clouds threads`, `sheet`, `veil`, `ripples` or `plume` holds one for a picture.

## The clear evening (`-clear-evening`, off), beside today's violet one

The sheet is on in the clear pictures. The violet evening is not touched: both can be had.

| | today | the clear evening |
|---|---|---|
| high cloud, the sun 1 under, toward | [today](today/dusk-high-1-toward.jpg) | [clear](evening/dusk-high-1-toward.jpg) |
| high cloud, the sun 1 under, away | [today](today/dusk-high-1-away.jpg) | [clear](evening/dusk-high-1-away.jpg) |
| high cloud, the sun 2 under, toward | [today](today/dusk-high-2-toward.jpg) | [clear](evening/dusk-high-2-toward.jpg) |
| high cloud, the sun 2 under, away | [today](today/dusk-high-2-away.jpg) | [clear](evening/dusk-high-2-away.jpg) |
| high cloud, the sun 3 under, toward | [today](today/dusk-high-3-toward.jpg) | [clear](evening/dusk-high-3-toward.jpg) |
| high cloud, the sun 3 under, away | [today](today/dusk-high-3-away.jpg) | [clear](evening/dusk-high-3-away.jpg) |
| low heaps, the sun 1 under, toward | [today](today/dusk-heaps-1-toward.jpg) | [clear](evening/dusk-heaps-1-toward.jpg) |
| low heaps, the sun 1 under, away | [today](today/dusk-heaps-1-away.jpg) | [clear](evening/dusk-heaps-1-away.jpg) |
| low heaps, the sun 2 under, toward | [today](today/dusk-heaps-2-toward.jpg) | [clear](evening/dusk-heaps-2-toward.jpg) |
| low heaps, the sun 2 under, away | [today](today/dusk-heaps-2-away.jpg) | [clear](evening/dusk-heaps-2-away.jpg) |
| low heaps, the sun 3 under, toward | [today](today/dusk-heaps-3-toward.jpg) | [clear](evening/dusk-heaps-3-toward.jpg) |
| low heaps, the sun 3 under, away | [today](today/dusk-heaps-3-away.jpg) | [clear](evening/dusk-heaps-3-away.jpg) |

- **The whole dusk**, toward the sun: [1.4 degrees up](evening/clear-up-1.4.jpg), where it is only beginning; [on the line](evening/clear-up-0.jpg); [5 under](evening/clear-under-5.jpg); [7 under](evening/clear-under-7.jpg), going into the night.
- **Half way between the two evenings**, the sun 2 under: [toward](evening/half-2-toward.jpg), [away](evening/half-2-away.jpg).
- **Over the sea and home's island**, the sun 2 under: toward, [clear](evening/sea-clear-toward.jpg) and [violet](evening/sea-violet-toward.jpg); away, [clear](evening/sea-clear-away.jpg) and [violet](evening/sea-violet-away.jpg). (The island is its far shape in the bench's own plain colours.)

**No jump** (`tools/sea-bench/steady.mjs`, from 17:00 to 19:30, every look on): nothing over 6 in half a second of the even sun. The quickest: today 2.5, half way 3.6, the clear evening 4.6 (1.1 degrees up, where the orange over the line gives way to the pale sky).

**What the sea, the land and the haze take their light from:** the haze over the line is the sky's own sum drawn round the line, the sea mirrors a small picture of the drawn sky, and the light on the land and the boats in the shade is taken from the same picture. So all three follow the clear evening by themselves; nothing was set by hand. Two things do not ask which evening it is: the last direct sunlight, and the sea's own dusk colours (`SeaBlue.hlsl`), made for the violet one. Under a clear evening the near water is a little browner than a blue sky would make it.

### Which evening is which kind: a proposal

From the weather alone, never by chance (`ClearEvening.Of`): blue in dry clear air; violet when the air is damp (from 0.5 to 0.68 of the weather's own number), in fog, or once the white and grey veils of a front are over one; mixed between, with no step. High thin cloud alone, a day before the front, leaves the evening blue: it is what takes the colour in the photographs.
Over 240 dusks (30 worlds, 2 places): blue 52 in a hundred, between 6, violet 42. Of the evenings with high cloud 19 in a hundred are blue, for in this game that cloud mostly comes with damp air under it. `-clear-evening 1` makes every evening blue, `-clear-evening 0.5` half and half.

### Where the numbers and the eye disagree

- "The sky high up" is 12 to 45 off under a near-whole sheet: hardly any clear sky is there to measure, so the bluest tenth still holds veil. Where a gap shows it is right to the eye.
- The lit high clouds are 12 to 23 off the photograph's at 1 and 2 degrees under, a little darker, and away from the sun at 3 under 42 (the heaps 53), where the earth's shadow has reached them. The photographs were taken with the sun just under the line; 1 degree is the one to compare.

## The specks low in the sunset sky

They were a fault, and not clouds: shadows. The low sun's rays ask what cloud stands between each place in the sky and the sun, and read the small high clouds' layer at one single point, taking it for up to 20 km of cloud. That is right for a wide sheet and wrong for a cloud 200 m across, so each hit stamped a dark dot on the sky.
The rays no longer ask those small clouds. No switch: today's look is mended. Before: [toward](today/dusk-high-1-toward.jpg), [away](today/dusk-high-1-away.jpg); now, all else the same: [toward](evening/specks-gone-toward.jpg), [away](evening/specks-gone-away.jpg). `tools/sky-bench/no-specks.test.mjs` holds it (11 of 255 darker than the sky round it before, under 3 now). A few true small clouds are left low on the left of the second picture; under the clear evening they are pink.

## The cost

Sums and texture reads a dot of the whole sky (`bench.mjs --sums`), each switch by itself against today; the limit was 3 per cent more.

| | sums | reads |
|---|---|---|
| the sheet, high cloud alone, half past three | 2,828 to 2,612 (7.6 % less) | 27.0 to 26.0 |
| the sheet, over fair heaps, half past three | 0.9 % less | 0.3 % less |
| the sheet, at sunset over heaps | 1.2 % less | 0.5 % less |
| the clear evening, at sunset over heaps | 0.5 % more | 2.4 % less |

By Mesa's compiler for an AMD card (`cost.mjs table --evenings`, cycles): the skybox 9,237 today, 9,284 with the sheet (0.5 % more), 9,364 with the clear evening (1.4 % more); the clouds' trace 108,979 today, the same with the sheet, 109,281 with the clear evening (0.3 % more).
**Off costs nothing:** with neither switch every sky shader compiles to the same bytes as before this branch, but for the rays' pass, which does less. The sheet's tile is 5.6 MB, the threads' is as large; both are held while the sheet is on.
A build holds more forms of the sky's shaders: each switch doubles those with every look in them, and `FormsNeverMet` leaves the rest out.

### The clear evening's colours, of 255

| view | place | photograph | ours | off |
|---|---|---|---|---|
| dusk-high-1-toward | sky high up | 82, 93, 123 | 108, 104, 130 | 17 |
| dusk-high-1-toward | sky half way | 133, 145, 167 | 143, 145, 164 | 6 |
| dusk-high-1-toward | sky low | 196, 200, 203 | 194, 195, 199 | 4 |
| dusk-high-1-toward | just over the line | 221, 213, 201 | 220, 212, 200 | 1 |
| dusk-high-1-toward | cloud high | 203, 160, 161 | 196, 147, 146 | 12 |
| dusk-high-1-toward | cloud bright | 222, 167, 164 | 198, 152, 152 | 18 |
| dusk-high-1-toward | cloud low | 227, 151, 133 | 206, 158, 152 | 17 |
| dusk-high-1-toward | the sun's place | 252, 182, 112 | 241, 197, 158 | 29 |
| dusk-high-1-away | sky high | 103, 121, 138 | 152, 144, 153 | 33 |
| dusk-high-1-away | sky half way | 142, 159, 175 | 150, 159, 173 | 5 |
| dusk-high-1-away | sky low | 194, 198, 194 | 193, 194, 194 | 2 |
| dusk-high-1-away | clouds | 227, 192, 188 | 211, 177, 171 | 16 |
| dusk-high-1-away | the band at the bottom | 128, 122, 128 | 133, 126, 132 | 4 |
| dusk-high-2-toward | sky high up | 82, 93, 123 | 105, 101, 126 | 14 |
| dusk-high-2-toward | sky half way | 133, 145, 167 | 138, 140, 159 | 6 |
| dusk-high-2-toward | sky low | 196, 200, 203 | 188, 189, 193 | 10 |
| dusk-high-2-toward | just over the line | 221, 213, 201 | 214, 205, 194 | 7 |
| dusk-high-2-toward | cloud high | 203, 160, 161 | 190, 143, 141 | 17 |
| dusk-high-2-toward | cloud bright | 222, 167, 164 | 192, 147, 147 | 23 |
| dusk-high-2-toward | cloud low | 227, 151, 133 | 200, 153, 148 | 18 |
| dusk-high-2-toward | the sun's place | 252, 182, 112 | 237, 188, 142 | 19 |
| dusk-high-2-away | sky high | 103, 121, 138 | 148, 139, 148 | 28 |
| dusk-high-2-away | sky half way | 142, 159, 175 | 145, 154, 168 | 5 |
| dusk-high-2-away | sky low | 194, 198, 194 | 187, 187, 187 | 8 |
| dusk-high-2-away | clouds | 227, 192, 188 | 205, 171, 165 | 22 |
| dusk-high-2-away | the band at the bottom | 128, 122, 128 | 124, 118, 124 | 4 |
| dusk-high-3-toward | sky high up | 82, 93, 123 | 102, 97, 122 | 12 |
| dusk-high-3-toward | sky half way | 133, 145, 167 | 134, 136, 154 | 9 |
| dusk-high-3-toward | sky low | 196, 200, 203 | 182, 183, 187 | 16 |
| dusk-high-3-toward | just over the line | 221, 213, 201 | 207, 199, 188 | 14 |
| dusk-high-3-toward | cloud high | 203, 160, 161 | 185, 138, 137 | 22 |
| dusk-high-3-toward | cloud bright | 222, 167, 164 | 186, 142, 142 | 28 |
| dusk-high-3-toward | cloud low | 227, 151, 133 | 193, 149, 143 | 20 |
| dusk-high-3-toward | the sun's place | 252, 182, 112 | 227, 186, 149 | 26 |
| dusk-high-3-away | sky high | 103, 121, 138 | 129, 127, 138 | 16 |
| dusk-high-3-away | sky half way | 142, 159, 175 | 137, 147, 162 | 11 |
| dusk-high-3-away | sky low | 194, 198, 194 | 177, 178, 179 | 17 |
| dusk-high-3-away | clouds | 227, 192, 188 | 178, 152, 150 | 42 |
| dusk-high-3-away | the band at the bottom | 128, 122, 128 | 120, 115, 120 | 8 |
| dusk-heaps-1-toward | sky high up | 82, 93, 123 | 151, 124, 138 | 45 |
| dusk-heaps-1-toward | sky half way | 133, 145, 167 | 139, 143, 163 | 4 |
| dusk-heaps-1-toward | sky low | 196, 200, 203 | 192, 195, 199 | 4 |
| dusk-heaps-1-toward | just over the line | 221, 213, 201 | 213, 205, 193 | 8 |
| dusk-heaps-1-toward | cloud high | 203, 160, 161 | 183, 135, 132 | 25 |
| dusk-heaps-1-toward | cloud bright | 222, 167, 164 | 206, 145, 135 | 23 |
| dusk-heaps-1-toward | cloud low | 227, 151, 133 | 232, 157, 137 | 5 |
| dusk-heaps-1-toward | the sun's place | 252, 182, 112 | 240, 193, 147 | 22 |
| dusk-heaps-1-away | sky high | 103, 121, 138 | 116, 125, 142 | 8 |
| dusk-heaps-1-away | sky half way | 142, 159, 175 | 139, 153, 170 | 5 |
| dusk-heaps-1-away | sky low | 194, 198, 194 | 185, 189, 190 | 8 |
| dusk-heaps-1-away | clouds | 227, 192, 188 | 221, 182, 176 | 10 |
| dusk-heaps-1-away | the band at the bottom | 128, 122, 128 | 133, 126, 132 | 4 |
| dusk-heaps-2-toward | sky high up | 82, 93, 123 | 137, 116, 129 | 35 |
| dusk-heaps-2-toward | sky half way | 133, 145, 167 | 135, 139, 159 | 6 |
| dusk-heaps-2-toward | sky low | 196, 200, 203 | 186, 189, 193 | 10 |
| dusk-heaps-2-toward | just over the line | 221, 213, 201 | 207, 198, 187 | 14 |
| dusk-heaps-2-toward | cloud high | 203, 160, 161 | 165, 129, 133 | 33 |
| dusk-heaps-2-toward | cloud bright | 222, 167, 164 | 170, 129, 129 | 42 |
| dusk-heaps-2-toward | cloud low | 227, 151, 133 | 185, 136, 131 | 26 |
| dusk-heaps-2-toward | the sun's place | 252, 182, 112 | 231, 183, 139 | 19 |
| dusk-heaps-2-away | sky high | 103, 121, 138 | 112, 121, 137 | 5 |
| dusk-heaps-2-away | sky half way | 142, 159, 175 | 135, 149, 165 | 9 |
| dusk-heaps-2-away | sky low | 194, 198, 194 | 182, 186, 187 | 11 |
| dusk-heaps-2-away | clouds | 227, 192, 188 | 193, 160, 158 | 32 |
| dusk-heaps-2-away | the band at the bottom | 128, 122, 128 | 124, 118, 124 | 4 |
| dusk-heaps-3-toward | sky high up | 82, 93, 123 | 120, 108, 122 | 24 |
| dusk-heaps-3-toward | sky half way | 133, 145, 167 | 131, 135, 154 | 9 |
| dusk-heaps-3-toward | sky low | 196, 200, 203 | 181, 184, 188 | 16 |
| dusk-heaps-3-toward | just over the line | 221, 213, 201 | 203, 195, 184 | 18 |
| dusk-heaps-3-toward | cloud high | 203, 160, 161 | 163, 128, 136 | 33 |
| dusk-heaps-3-toward | cloud bright | 222, 167, 164 | 167, 139, 147 | 37 |
| dusk-heaps-3-toward | cloud low | 227, 151, 133 | 172, 144, 146 | 33 |
| dusk-heaps-3-toward | the sun's place | 252, 182, 112 | 228, 185, 147 | 24 |
| dusk-heaps-3-away | sky high | 103, 121, 138 | 103, 114, 131 | 6 |
| dusk-heaps-3-away | sky half way | 142, 159, 175 | 130, 144, 160 | 14 |
| dusk-heaps-3-away | sky low | 194, 198, 194 | 174, 178, 179 | 19 |
| dusk-heaps-3-away | clouds | 227, 192, 188 | 163, 142, 146 | 53 |
| dusk-heaps-3-away | the band at the bottom | 128, 122, 128 | 120, 114, 120 | 8 |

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
