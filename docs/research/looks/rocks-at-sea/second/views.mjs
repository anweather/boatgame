// The second round's views of the rocks at sea for tools/sea-bench/crossing.mjs: `node docs/research/looks/rocks-at-sea/second/views.mjs > views.json`.
const wide = { fov: 60, pitch: 6 }, near = { fov: 36, pitch: 3 };
const noon = { hour: 11.5, yaw: 20 }, dusk = { hour: 17.75, yaw: 262 }, night = { hour: 22.5, yaw: 20 };
const view = (name, light, lens, laid) => ({ name, size: '1920x1080', eye: 1.7, weather: 'wind=2.6', boat: null, ...light, ...lens, ...(light === night ? { glow: true } : {}), crossing: { crossing: 'none', laid } });
const arch = (z) => `sea:0:${z}:8:3:1:14`, shelf = (z) => `sea:0:${z}:30:2:3:14`;
const all = [
  view('arch-30-noon', noon, wide, arch(30)),
  view('arch-110-noon', noon, near, arch(110)),
  view('arch-30-dusk', dusk, wide, arch(30)),
  view('arch-110-dusk', dusk, near, arch(110)),
  view('close-tooth-sandstone', noon, wide, 'sea:0:15:30:1:1:29'),
  view('close-loaf-granite', noon, wide, 'sea:0:14:20:8:3:14'),
  view('close-anvil-basalt', noon, wide, 'sea:0:14:0:6:2:14'),
  view('close-stair-chalk', noon, wide, 'sea:0:15:0:7:0:3'),
  view('shelf-190-noon', noon, near, shelf(190)),
  view('shelf-60-noon', noon, near, shelf(60)),
  view('shelf-60-night', night, near, shelf(60)),
  view('fisher-15-day', noon, near, 'fisher:0:15:120:0:0:7'),
  view('fisher-15-night', night, near, 'fisher:0:15:120:0:0:7'),
  view('fisher-15-answers', night, near, 'fisher:0:15:120:0:0:7:1.85'),
  { ...view('shelf-190-swell', noon, wide, shelf(190)), film: { from: 0, to: 6.4, every: 1.6 } },
  { ...view('shelf-190-calm', { ...noon }, wide, shelf(190)), weather: 'wind=1', film: { from: 0, to: 3.2, every: 1.6 } },
  view('birds-30-noon', noon, wide, 'sea:0:30:0:8:3:14'),
];
process.stdout.write(`${JSON.stringify(all, null, 1)}\n`);
