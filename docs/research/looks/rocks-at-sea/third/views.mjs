// The third round's views of the foot of the rocks at sea for tools/sea-bench/crossing.mjs, each drawn on this branch and on the second round's: `node docs/research/looks/rocks-at-sea/third/views.mjs > views.json`.
const lights = { noon: { hour: 11.5, yaw: 20 }, dusk: { hour: 17.75, yaw: 262 }, night: { hour: 22.5, yaw: 20, glow: true } };
const winds = { calm: 'wind=1', fair: 'wind=2.6', gale: 'wind=4' };
const metres = { 10: { ahead: 15, fov: 60, pitch: -4 }, 30: { ahead: 32, fov: 60, pitch: 2 }, 110: { ahead: 112, fov: 24, pitch: 1 } };
const rocks = { tooth: '30:1:1:29', anvil: '0:6:2:14', arch: '8:3:1:14', shelf: '30:2:3:14', loaf: '20:8:3:14', stair: '0:7:0:3' };
const view = (rock, far, light, wind) => {
  const { ahead, ...lens } = metres[far];
  return { name: `${rock}-${far}-${light}-${wind}`, size: '1920x1080', eye: 1.7, weather: winds[wind], boat: null, ...lights[light], ...lens, crossing: { crossing: 'none', laid: `sea:0:${rock === 'arch' && far === '10' ? 20 : ahead}:${rocks[rock]}` } };
};
const all = Object.keys(rocks).flatMap((rock) => Object.keys(metres).flatMap((far) => Object.keys(lights).flatMap((light) => Object.keys(winds).map((wind) => view(rock, far, light, wind)))));
const film = (name, rock, far, wind) => ({ ...view(rock, far, 'noon', wind), name, film: { from: 0, to: 7.2, every: 0.9 } });
all.push(film('film-stair', 'stair', '10', 'fair'), film('film-shelf', 'shelf', '10', 'fair'), film('film-gale', 'stair', '10', 'gale'));
process.stdout.write(`${JSON.stringify(all, null, 1)}\n`);
