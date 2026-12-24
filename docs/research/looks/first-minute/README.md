# Three faults anybody sees in the first minute (#1518)

Drawn without Unity on `tools/sky-bench` and `tools/sea-bench`, every look on. Left before, right after, where a picture holds both.

| | was | now |
|---|---|---|
| [clouds-and-water.jpg](clouds-and-water.jpg), rows 1 and 2 | 17:30, a heap facing the sun: one cream tone with brown holes; brown water under it | bulges, soft hollows and a gradual shade; blue-black water |
| row 3 | noon under a dark sky, 40 m off home: nearly black water before the eye, an edge to the blue | green-blue all the way |
| row 4 | the golden path | the same |
| [spray-wind-2.8.jpg](spray-wind-2.8.jpg), [spray-wind-4.jpg](spray-wind-4.jpg) | pale discs, one with its lower edge cut straight by the sea | thin rags blown off the crests |
| [spray-winds-and-hours.jpg](spray-winds-and-hours.jpg) | | winds 1.5, 2.8, 4 and a storm; day, low sun and night; 1.6, 2.2 and 5 m up |

The evening before ([evening-before.jpg](evening-before.jpg)) and after ([evening-by-quarter-hours.jpg](evening-by-quarter-hours.jpg)), the [afternoon](afternoon-by-quarter-hours.jpg) and the
[dawn](dawn.jpg): away from the sun, right of it, left of it, toward it.

**Drawn again:** `node tools/sea-bench/bench.mjs draw --looks all --foam held --hour 17.5 --yaw 67 --pitch 8 --eye 2.5 --weather humidity=0.41 --out cloud.png`; the shoal `--hour 12 --yaw 261 --pitch -8 --eye 2.2
--x 198.9 --z 331.5 --bed home --weather humidity=0.8,overcast=0.8,mid=0.5,wind=2.8`; the spray `--spray 1` (`2` for before) `--yaw 141 --eye 2.2 --weather humidity=0.44,wind=4 --fov 22`.
