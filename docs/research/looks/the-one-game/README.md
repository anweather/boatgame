# The new sea and sky on the one game: the last round (#1518, #1493)

Drawn without Unity on `tools/sky-bench` and `tools/sea-bench`, every look on (`--looks all`, as `-all-looks`).

- [above.jpg](above.jpg), left before, right after: thin fog (0.2) with the Evening Door 3 km off; foam a metre or two before the eye; the sea with a low sun behind one; an overcast sunset; a great storm 25 km off.
- [below.jpg](below.jpg), left before, right after: home's reef from a raft; the reef's lip from two metres down; from four.
- [fog.jpg](fog.jpg): the Evening Door 3 km off, fog 0, 0.2, 0.4 and 1, at noon, dawn, evening and by moonlight.
- [storms.jpg](storms.jpg): the great storm 28, 40 and 55 km off, against a low sun, at dusk, by moonlight.
- [the-day.jpg](the-day.jpg): the whole day, 32 pictures; [the-day.txt](the-day.txt) says each one's words.

## Drawn again

A line of `the-day.txt` is `node tools/sea-bench/bench.mjs draw --looks all --foam held --size 768x432 --frames 24 --still 200 <the line's words> --out a.png`. The fog: `e1625 land door <folder> -3000 6.1 -300 0 105 0
"afloat rock:unity/Assets/StreamingAssets/EveningDoor"`, then `--land <folder> --fov 40 --fog 0.2 --weather humidity=0.35,wind=2`. The foam: `--foam-seconds 8 --hour 10 --eye 1.6 --pitch -30 --fov 70 --yaw 81 --weather
humidity=0.3,wind=4.6`. The reef: `--beach home --along 20 --inland -86 --up 3 --face 0 --pitch -30`, under it `--inland -89 --depth 2` and `--inland -94 --depth 4`, with `--set _BeachLook=1`. The storm: `tools/sky-bench`'s
`--hour 15.5 --yaw 100 --pitch 6 --fov 40 --weather humidity=0.12,storm=40@100:0.8`.
