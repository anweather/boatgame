# Along the line: the last faults of the new sky (#1518)

Drawn without Unity on `tools/sky-bench` and `tools/sea-bench`, every look on.

- [before-and-after.jpg](before-and-after.jpg), left before, right after: noon's farthest clouds; 17:00 toward the sun; foam at 17:30; the far sea from a hill 60 m up in a wind; the cirrus
  at 15:30; the great storm 25 km off.
- [the-day.jpg](the-day.jpg): the whole day as it is now, 32 pictures: the hour, then the sky, the sea or the place. Winds 1.6 where none is named.
- [turning-at-1730.mp4](turning-at-1730.mp4): a slow turn past the far clouds 20 to 85 degrees from a low sun, a second and a half at half speed.

## Does it flicker as one turns

No. `flicker.mjs` on that film: 99 of 100 patches stand off by 0.6 or less (2 is just seen), the most between 50 and 60 degrees, 0.25 at the rest of 45 to 78, where the two lights are mixed. The one
worse place (3.0) is the tip of a near cloud and was there before. At 17:15 and 17:54 the same (0.7 and 0.5). A dusk standing still, two skies, 17:00 to 18:36: the quickest change 2.5, the limit 6.

## The haze along the line

How far the worst of 256 bearings stood off its neighbours, a share of the light: 12:00 31% to 0.4%; 17:00 251% to 1.2%; 17:30 2.0%, as it was.

## Still wrong, worst first

1. The great storm past 20 km is a short box with a frayed side and no anvil, and past 40 km it is cut off upright: the cloud map ends there.
2. An overcast sunset: orange blots in a purple-black deck.
3. The sea with the sun behind one is nearly black from 6:30 and at 17:15 to 17:45, under a bright sky.
4. Some far heaps have one upright side, like a box.
5. Low cirrus still reads as ticks and commas, not as streaks.
6. Under an overcast by day a grey-brown band lies between the deck and the line.
7. Small round puffs beside a big heap look like balls.
8. In a full storm the foam's sheets are grey and flat.
9. Up in the hills in a wind, the foam's thin lines near the foot of the hill make a net.

## Drawn again

`node tools/sea-bench/bench.mjs draw --looks all --foam held --frames 32 --spray 1 --size 768x432 --hour 12 --yaw 81 --eye 6 --pitch -4 --weather humidity=0.44,wind=2.8 --out noon.png`; the storm `--hour 15.5 --yaw 35 --eye 6
--pitch 2 --weather humidity=0.3,storm=25@35:0.8,wind=2.8`; the hill `--hour 15.5 --yaw 0 --eye 62 --pitch -3 --weather humidity=0.3,storm=12@0:0.8,wind=4`. The film: `node tools/sky-bench/bench.mjs draw --looks all --hour 17.5
--x 455.7 --z 372.2 --eye 2.2 --weather humidity=0.44 --yaw sun+45 --pitch 7 --fov 30 --size 640x270 --turns 6 --film 90 --frames 122 --out film.png`, then `node tools/sky-bench/flicker.mjs film.png --to 0.68`.
