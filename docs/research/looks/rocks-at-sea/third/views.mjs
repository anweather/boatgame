// The third round's views of the foot of the rocks at sea for tools/sea-bench/crossing.mjs, each drawn on this branch and on the second round's at the same moment, just after a swell strikes (struck: seconds, for a calm, a fair wind and a gale; dusk looks another way, so its rock stands elsewhere): `node docs/research/looks/rocks-at-sea/third/views.mjs > views.json`.
const lights = { noon: { hour: 11.5, yaw: 20 }, dusk: { hour: 17.75, yaw: 262 }, night: { hour: 22.5, yaw: 20, glow: true } };
const winds = { calm: 'wind=1', fair: 'wind=2.6', gale: 'wind=4' };
const metres = { 10: { ahead: 15, fov: 60, pitch: -4 }, 30: { ahead: 32, fov: 60, pitch: 2 }, 110: { ahead: 112, fov: 24, pitch: 1 } };
const rocks = { tooth: '30:1:1:29', anvil: '0:6:2:14', arch: '8:3:1:14', shelf: '30:2:3:14', loaf: '20:8:3:14', stair: '0:7:0:3' };
const view = (rock, far, light, wind) => {
  const { ahead, ...lens } = metres[far];
  return { name: `${rock}-${far}-${light}-${wind}`, size: '1920x1080', eye: 1.7, weather: winds[wind], boat: null, ...lights[light], ...lens, crossing: { crossing: 'none', laid: `sea:0:${rock === 'arch' && far === '10' ? 20 : ahead}:${rocks[rock]}` } };
};
const struck = {
  tooth: { 10: [3.2, 8.0, 8.8], 30: [1.6, 0.0, 0.8], 110: [3.2, 8.0, 0.8] }, toothDusk: { 10: [4.0, 5.6, 4.0], 30: [0.8, 2.4, 2.4], 110: [6.4, 2.4, 8.0] },
  shelf: { 10: [3.2, 3.2, 4.0], 30: [4.0, 3.2, 4.8], 110: [4.0, 4.8, 4.0] }, shelfDusk: { 10: [0.8, 0.8, 8.8], 30: [0.8, 1.6, 1.6], 110: [1.6, 1.6, 8.0] },
  anvil: { 10: [8, 8, 8.8], 30: [0, 0, 0] }, arch: { 10: [5.6, 5.6, 8.8], 30: [0, 0, 4] }, loaf: { 10: [8, 8, 8.8] }, stair: { 10: [8, 8, 8.8] },
};
const at = (rock, far, light, wind) => ({ ...view(rock, far, light, wind), time: struck[light === 'dusk' ? `${rock}Dusk` : rock][far][Object.keys(winds).indexOf(wind)] });
const whole = ['tooth', 'shelf'].flatMap((rock) => Object.keys(metres).flatMap((far) => Object.keys(lights).flatMap((light) => Object.keys(winds).map((wind) => at(rock, far, light, wind)))));
const some = [['anvil', '10'], ['anvil', '30'], ['arch', '10'], ['arch', '30'], ['loaf', '10'], ['stair', '10']].flatMap(([rock, far]) => ['fair', 'gale'].map((wind) => at(rock, far, 'noon', wind)));
const film = (name, rock, far, wind) => ({ ...view(rock, far, 'noon', wind), name, film: { from: 0, to: 7.2, every: 0.9 } });
const all = [...whole, ...some, film('film-stair', 'stair', '10', 'fair'), film('film-shelf', 'shelf', '10', 'fair'), film('film-gale', 'stair', '10', 'gale')];
process.stdout.write(`${JSON.stringify(all, null, 1)}\n`);
