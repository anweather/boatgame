# The last four faults of the new sea and sky (#1518, #1493)

Drawn without Unity on `tools/sea-bench` and `tools/sky-bench`, every look on. Before on the left, after on the right.

- [sea-from-a-height.jpg](sea-from-a-height.jpg): from 170 m at noon in a light, a fresh and a strong wind, in the last light, and from 60 m.
- [gale.jpg](gale.jpg): a gale's foam from the raft, looking down and looking out.
- [reef.jpg](reef.jpg): home's reef from two metres down and from three and a half, and from the raft (as it was).
- [storm.jpg](storm.jpg): the great storm 25 km off with the sun behind one, from the side, against the sun, at noon, at a low sun; last the marched storm at 18 km beside the drawn one at 40.
- [film.mp4](film.mp4), [film-strip.jpg](film-strip.jpg): coming in from 30 to 12 km, a frame every 250 m.
- [grey-noon.jpg](grey-noon.jpg): the line under a noon overcast.

## How striped the sea is

`python3 tools/sea-bench/corduroy.py <picture.png>`: the share of the pattern that lies in one wave, and in one way (0.11 is no way at all).

| From 170 m | one wave, before and after | one way, before and after |
|---|---|---|
| light wind, noon | 0.55, 0.08 | 0.75, 0.20 |
| fresh wind, noon | 0.20, 0.06 | 0.32, 0.23 |
| strong wind, noon | 0.13, 0.07 | 0.45, 0.25 |
| light wind, last light | 0.12, 0.04 | 0.40, 0.16 |
| fresh wind, last light | 0.15, 0.06 | 0.49, 0.18 |
| strong wind, last light | 0.13, 0.05 | 0.49, 0.22 |

## Drawn again

The sea: `node tools/sea-bench/bench.mjs draw --looks all --foam held --still 200 --size 800x450 --frames 16 --fov 60 --yaw 81 --hour 12 --eye 170 --pitch -14 --weather humidity=0.44,wind=2.8 --out a.png` (wind 1.6, 2.8, 4; hour
12, 17.5; from 60 m `--pitch -8`, from 20 `-4`). The gale: `--hour 10 --eye 1.8 --pitch -22 --fov 70 --weather humidity=0.7,overcast=0.7,wind=5.4`. The reef: `--set _BeachLook=1 --beach home --along 20 --inland -89 --depth 2 --face 0 --pitch -10`.
The storm: `node tools/sky-bench/bench.mjs draw --looks all --hour 15.5 --yaw 100 --pitch 7 --fov 40 --weather humidity=0.12,storm=25@100:0.8`; the film `--yaw 60 --pitch 15 --fov 52 --weather humidity=0.2,storm=<km>@60:0.8`.
