// The first three hours of world 1 as a pair meets them (#1709), forty pictures in order: each its minute, the world's second and the place the voyage gives (core/Islands/Voyage, `voyage 1 2`), the bench that draws it and what stands in. draw.mjs draws them. `waiting` is the same minute with the first day waiting for the raft (FirstDayWaits, which these sums say again).
const helm = [0.36, 1.35, -1.5], bow = [0.7, 1.55, 2.25], stern = [0.05, 1.5, 0.3];
const mate = { dye: 1, hips: [0.62, 0.36, 0.68], yaw: 205, lean: 10, left: [0.8, 0.38, 0.35], right: [0.4, 0.5, 0.4], footLeft: [0.78, 0.03, 0.22], footRight: [0.44, 0.03, 0.2], headYaw: -12 };
const steers = { dye: 0, hips: [0.36, 0.2, -1.62], yaw: 0, lean: 8, left: [0.03, 0.13, -1.32], right: [0.5, 0.32, -1.2], footLeft: [0.2, 0.02, -1.0], footRight: [0.52, 0.02, -0.98], headYaw: 8, headPitch: -2 };
const cay = (minute, world, name, title, stood, stage) => ({ minute, world, name, title, bench: 'cay', at: [559, 895], stood, stage, standsIn: 'crab, terns, smoke and home over the water are plain shapes; the shell grass is not drawn' });
const raft = (minute, world, name, title, at, heading, look, more = {}) => ({ minute, world, name, title, bench: 'raft', at, heading, look, eye: look.aft ? stern : look.fore ? bow : helm, people: [look.aft || look.fore ? steers : mate], standsIn: 'the friend and the sail are the bench\'s; islands are their far shapes', ...more });
const village = (minute, world, name, title, eye, at, fov, more = {}) => ({ minute, world, name, title, bench: 'village', at: [159, 325], eye, look: at, fov, standsIn: 'ground, trees, water and sky are the bench\'s own; the light is the true minute\'s', ...more });
const ashore = (minute, world, name, title, at, isle, eyes, more = {}) => ({ minute, world, name, title, bench: 'ashore', at, isle, eyes, standsIn: 'the sea is a plain stand-in; no crew, raft or animals are drawn', ...more });

export const story = [
  cay(0, 2, 'eyes-open', 'Eyes open, on your back in the sand', [0, 21.64, 0.4, 10, 30, 76], 'woken'),
  cay(0.4, 25, 'sitting-up', 'Sitting up', [0, 22, 0.78, 70, 3, 64], 'woken'),
  cay(1.2, 70, 'the-wreck', 'The wreck', [31, 15, 1.62, 104, 9, 66], 'woken'),
  cay(1.8, 110, 'first-log', 'The first log, at your feet', [6.2, 23.8, 1.62, 58, -24, 62], 'woken'),
  cay(2.7, 160, 'who-was-here', 'Somebody was here before', [-13, 0.3, 1.5, 200, -17, 64], 'woken'),
  cay(3.7, 220, 'the-smoke', 'From the top: smoke over the next island', [5, -13.4, 1.62, -4, -2, 62], 'building'),
  cay(5.3, 320, 'the-frame', 'Laying the logs into the frame', [-1.4, 27.2, 1.62, 11, -9, 66], 'building'),
  cay(11.5, 690, 'frame-in-the-dark', 'Still building, and it is night', [-1.4, 27.2, 1.62, 11, -9, 66], 'building'),
  cay(12.4, 745, 'afloat', 'She floats', [3.4, 30.4, 1.62, -14, -4, 64], 'afloat'),
  raft(15.5, 1000, 'first-crossing', 'The first crossing, for the smoke', [396, 663], 215, { bearing: 215, pitch: -6 }, { steps: 0, isles: 'home', breeze: true }),
  raft(16.1, 1112, 'the-squall-behind', 'A dark band on the water, coming from behind', [230, 426], 215, { bearing: 35, pitch: -7, aft: true }, { steps: 0, isles: 'wreck', breeze: true, gust: -3 }),
  village(16.3, 1124, 'mast-gone', 'The mast is broken; the dock is ninety metres off', [1407, 1.3, 945], [1345, 5, 872], 60, { standsIn: 'the raft with her broken mast is not drawn; ground, trees, water and sky are the bench\'s own' }),
  village(17.0, 1165, 'the-dock', 'The dock', [1362, 1.55, 878], [1322, 3.4, 871], 60),
  village(17.2, 1200, 'dock-foot', 'The first steps ashore', [1322.2, 1.65, 872.72], [1294.11, 4.6, 868.48], 68),
  village(17.6, 1230, 'the-board', 'The board: what does it want of us?', [1313.54, 1.65, 871.71], [1312.76, 0.85, 874.42], 58, { trade: 'asked' }),
  ashore(18.6, 1310, 'leaving-home', 'Off to find resin, looking back at the dock', [201, 212], 'home', '927:20:1.4>845:126:9'),
  raft(20.7, 1781, 'first-sunset', 'The first sunset at sea, home behind', [654, -1035], 160, { bearing: 312, pitch: -3, aft: true }, { steps: 0, isles: 'home' }),
  raft(21.8, 2021, 'open-sea-by-night', 'Midnight on the open sea', [949, -1843], 160, { bearing: 160, pitch: -5 }, { steps: 0, isles: 'forest' }),
  raft(24.8, 2741, 'forest-island-ahead', 'The high island, a mile off', [1672, -3831], 160, { bearing: 160, pitch: 1, fore: true }, { steps: 0, isles: 'forest' }),
  ashore(25.9, 2981, 'forest-island-near', 'Coming in under the high island', [1901, -4461], 'forest', '-311:852:1.4>0:0:60'),
  ashore(28.8, 3238, 'resin-by-night', 'Looking for resin in the wood, near midnight', [2006, -4749], 'forest', '-40:220:1.65>0:170:4'),
  raft(34.0, 4093, 'mist-on-the-way-home', 'Mist on the way home', [930, -2802], 331, { bearing: 331, pitch: -4 }, { steps: 0, isles: 'home' }),
  ashore(38.3, 5047, 'home-again', 'Home again with the resin', [-142, -863], 'home', '940:-120:1.4>845:126:12'),
  village(40.8, 5170, 'the-stall', 'The first coins, and the stall', [1306.46, 1.65, 869.83], [1308.85, 1.0, 864.94], 50, { trade: 'sold' }),
  village(41.1, 5218, 'torch-at-the-fire', 'Making a torch at the fire', [1286.79, 1.55, 871.27], [1285.87, 0.75, 865.55], 60),
  village(44.0, 5391, 'evening-by-the-fire', 'The evening by the fire', [1283.14, 1.62, 871.3], [1286.96, 0.6, 866.03], 60),
  raft(48.3, 6192, 'fog', 'Fog, half way to the resin again', [961, -2950], 152, { bearing: 152, pitch: -4 }, { steps: 1, isles: 'forest' }),
  raft(55.4, 7140, 'hard-wind-at-dawn', 'A hard wind, leaving the high island at dawn', [1874, -4675], 332, { bearing: 332, pitch: -6 }, { steps: 1, isles: 'home' }),
  village(64.0, 8863, 'home-in-fog', 'Home in fog', [1366.85, 1.7, 869.47], [1307.85, 6, 871.26], 58, { thick: 45 }),
  raft(69.8, 9762, 'gulls-half-way', 'Half way: gulls over a shoal', [-425, -3252], 186, { bearing: 186, pitch: -3, fore: true }, { steps: 2, met: 'gulls over a shoal', metres: 45 }),
  ashore(75.5, 10734, 'flax-island', 'Landing on the island of the flax, before sunrise', [-690, -5611], 536936432, 'landing'),
  raft(82.7, 11706, 'night-wind-home', 'One in the morning, a fresh wind, the way home', [-704, -3435], 360, { bearing: 360, pitch: -5 }, { steps: 2, isles: 'home' }),
  raft(137.8, 20595, 'mast-half-way', 'Half way to the shore we were told of: a mast standing out of the water', [2876, -236], 78, { bearing: 78, pitch: -2, fore: true }, { steps: 3, met: 'a mast standing out of the water', metres: 40, isles: '537067520' }),
  raft(140.4, 20985, 'the-told-shore', 'The shore we were told of, at sunset', [3794, -42], 78, { bearing: 78, pitch: 0, fore: true }, { steps: 3, isles: '537067520' }),
  ashore(144.5, 21838, 'landing-there', 'The landing there', [5909, 404], 537067520, 'landing'),
  ashore(147.5, 22018, 'inland', 'Up through the trees', [5909, 404], 537067520, 'in100'),
  ashore(152.5, 22318, 'the-view-by-night', 'The view at the top; it is dark', [5909, 404], 537067520, 'top'),
  ashore(161.8, 24053, 'mangrove-island', 'The next island: mangroves', [5911, 5810], 537067536, 'landing'),
  raft(179.1, 26993, 'home-at-dusk', 'Home at dusk, two and a half kilometres off', [1317, 1921], 230, { bearing: 230, pitch: -1, fore: true }, { steps: 3, isles: 'home' }),
  ashore(182.0, 27592, 'home-at-first-light', 'Home at first light, three hours after waking on the sand', [195, 971], 'home', '1000:300:1.6>845:126:9'),
].map((s, i) => ({ n: i + 1, hour: Number(((7 + s.world / 50) % 24).toFixed(2)), ...s }));

const Sails = 905, EasesFrom = 11, Nears = 13.25, even = (world) => 7 + world / 50;
const shown = (hour) => (hour <= EasesFrom ? hour : EasesFrom + (Nears - EasesFrom) * (1 - Math.exp(-(hour - EasesFrom) / (Nears - EasesFrom))));
export const waiting = (s) => ({ ...s, hour: Number(((even(s.world) + shown(even(Math.min(s.world, Sails))) - even(Math.min(s.world, Sails))) % 24).toFixed(2)) });
