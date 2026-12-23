# Five faults of the looks in the real game (#1518)

The Mac's pictures of every look in the built game (`../all-looks/in-the-game/`) showed five things that were not right. Drawn without Unity on
`tools/sky-bench` and `tools/sea-bench`: each first as the game shows it, then mended. All but the last are only there with `-all-looks`.

| | was | now |
|---|---|---|
| [1-new-in-view.jpg](1-new-in-view.jpg), [film](1-turning-above-the-clouds.mp4) (before left, after right) | Above the clouds, what had just come into view was raw speckle, in blocks of eight with the light clouds | soft at first, then sharp as the frames gather |
| [2-white-water.jpg](2-white-water.jpg) | hardly any white water however hard it blew | caps at 25 knots, long threads down the wind at 40, more white than blue in the great storm |
| [3-moon-path.jpg](3-moon-path.jpg), [film](3-moon-path.mp4) | no path of light from the moon | broken silver, wide under a low moon, narrow under a high one |
| [4-starlight.jpg](4-starlight.jpg), [film](4-clouds-by-starlight.mp4) | with no moon a cloud was a black shape | a soft place with no stars in it |
| [5-spray-by-night-sketch.jpg](5-spray-by-night-sketch.jpg) (a sketch: the benches draw no spray) | pale discs over the water by night: spray off the crests near the eye, lit as the ground is | the same specks a shade over the night's haze |

**Drawn again:** `node tools/sky-bench/bench.mjs draw --looks all --hour 17.3 --x 3122.5 --z 794.6 --eye 3000 --yaw sun --pitch -8 --fov 65 --weather humidity=0.9,overcast=0.8 --tipped -8 --out new.png`
(`--set _CloudFreshSoft=0` for before); `node tools/sea-bench/bench.mjs draw --looks all --foam held --eye 3.5 --pitch -4 --weather humidity=0.9,overcast=0.8,mid=0.4,wind=4 --out gale.png`; the moon
`--hour 19.8 --month 0.03 --yaw moon --pitch 2 --eye 2.2 --weather humidity=0.35,wind=1.5`; the starlight on the sky bench `--hour 0 --month 0.5 --x 2318 --z -4300 --yaw 180 --pitch 14 --weather humidity=0.5`.
