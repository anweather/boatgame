# Every wood and meadow at dusk (brief 565, `-woods-at-dusk`, off)

30 December 2026. Once the sun was down, everything with leaves took more light than the sky gave: trees stayed green under a violet sky. With `-woods-at-dusk` a leaf takes at dusk and by night
the same share of the sky's light it takes in the shade at noon. **Not seen in Unity yet:** every picture is the ashore bench's, drawn by the game's own shaders, sky and tone curve.

![Oaks on the downs, today above, new below](oaks.jpg)

## What was wrong

Light given back for a thing's own colour, over what level open ground takes from the same sky (1 = as much as the ground). At 18.6, over two views of each place:

| | trees and bushes, cut leaves | palm fronds | plants in solid leaves | grass blades | far meadow | bare ground | rock | trunks |
|---|---|---|---|---|---|---|---|---|
| today | 1.27 to 1.46 | 1.60 to 1.80 | 0.8 to 1.2 | 1.2 to 1.6 | 1.2 to 1.7 | 0.9 to 1.1 | 0.7 to 1.0 | 0.3 to 0.7 |
| new | 0.62 to 0.83 | 0.84 to 0.85 | 0.4 to 0.9 | 0.9 to 0.97 | 0.8 to 1.0 | within 0.05 | within 0.03 | the same |

- 18.2, 19.5, midnight and 5.5 say much the same ([all the numbers](numbers.txt)). Ground, rock and trunks were right; only what has leaves was wrong.
- A crown cannot take as much as open ground: half of it is turned away from the sky and it shades itself. About 0.7 is what the sky gives it.
- The far shape of home took 0.87 at 18.2, where its near meadow took 1.47 and its near trees 1.22: an island dimmed as one sailed away. Now 0.78 and 0.67 near, 0.87 far.
- Clouds and sky have no ground colour to divide by. Over a white sheet lying flat, half of the sky at 18.2 is above 1.07 and at 18.6 above 0.60. Clouds were not measured apart, and nothing of the sky was touched.

## The cause and the rule

Three things were added at dusk: sky let through each leaf from behind, tinted far brighter than the leaf (`LeafThrough`); the same once more for cut leaves; and the closed inside of a crown opened to the sky.
The first two are now left out and a cut crown keeps its noon share. Plants in solid leaves keep their opening: without it, low bushes on open chalk turned black (0.30).

- **No shader has a form more.** The shaders read numbers where fixed ones stood (`_LeafDusk`, written by `LeafLightShown` from `LeafLight.Dusked`). Off, nothing more is asked at a pixel.
- **Off is as before:** drawn by the old shaders and by these, eight views at noon and at 18.6 are the same in every pixel.
- **Noon is the same in every pixel, on or off,** in two views of each of the six places. The rule begins when the sun stands 17.5 degrees high, so 17.5 o'clock already differs a little.

## The six places

Today above, new below, at 17.5, 18.2, 18.6, 19.5, midnight and 5.5: [jungle](jungle.jpg), [pines](pines.jpg), [moor](moor.jpg), [palms](palms.jpg), the chalk city's [shore](chalk.jpg) and [fields](chalk-fields.jpg),
[home](home.jpg). The oaks are a downs island's: none stood before the bench's eyes on the chalk city's own. [Larger, just after sunset](dusk-large.jpg).

## Nights

![Midnight](midnight.jpg)

Home's path is now lighter than the grass beside it (1.27 times on the screen with no moon, 0.80 today), so it reads better. The edge of the ground against the sea on home's top is as clear as before (2.4 times).
On the jungle's top the gap past the edge went from 3.3 to 2.5 times the ground before it: still plain, but less. Deep in a wood with no moon it is darker than today. No high cliff was looked at from its brink.

## Lamps

![A lamp five metres ahead](by-a-lamp.jpg)

Leaves, grass and ground already take the eight nearest fires and lamps, so this costs nothing new, and the warmth shows more now that the sky's glow is gone.
Found on the way and left alone: a cut leaf takes a lamp twice, once as Unity's light and once from the eight, where grass and solid leaves take it once. Halving it was tried on the castle island and hardly showed.

## The castle island keeps its own form

![Its own form and the common one](castle.jpg)

For green woods at dusk the common form is as good. It is not for the blossom, which turns blue-grey in its own shade at noon, nor for the lanterns across the pond, which light no tree. So `CUT_GARDEN` stays as it was judged.

## How it was looked for

1. The bench was taught to say how much light each thing gives back (`--light`), and today was measured.
2. All three additions left out: right for trees, black for low solid bushes on the chalk.
3. Those bushes opened by 0.4, still too dark; then by today's 0.7, which stands.
4. The common form on the castle island, at noon, 18.2 and 18.6: blossom and far lanterns lost.
5. Lamps, a new and a full moon, and the far shapes.

`node tools/ashore-bench/dusk.mjs <folder> [--places home,oaks] [--hours 18.2] [--light] [--month 0.5] [--lamp 5,1.2,0]` draws or measures it again.

## What is not right, worst first

1. Not seen in Unity, and no frame was timed. Less is worked out at dusk, as grass and solid leaves skip the light from behind.
2. Deep woods with no moon are darker than today; only walking there says whether too dark.
3. Low solid bushes on the chalk (0.4 to 0.6) are still darker than the grass round them.
4. The jungle island's far shape has browner rock than the near island. That is its colour, not its light, and was so before.
5. The bench draws neither the whole-tree pictures that stand in far off nor URP's own palms. The first use the same sum as the near trees; both compile.

## For the PC, with and without `-woods-at-dusk`

1. **Home, the hill path, 18.2:** the trees against the violet sky, and the path.
2. **An oak wood on a downs island, 18.6:** crowns dark against the last red.
3. **A jungle island, midnight with no moon:** can one still walk the trail?

## What was run

- `dotnet test`: Light (28, four of them new), World (96) and Look (236), all passed. The tools' own tests of both benches. The lint: no errors.
- All 82 assemblies for the Editor, Windows and the Mac; the 28 shaders matched by the names of those that read these files, in 1,198 forms for Windows and the Mac, by the older compiler too (three large ones in pairs of words).
