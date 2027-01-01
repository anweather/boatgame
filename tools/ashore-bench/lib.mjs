// The ashore bench's plain parts: its options read from the command line, the sky's light as the nine numbers a colour the game gathers from its sky (SkyAmbient.cs, SkyAmbient.compute), and the box round the eye the shadows are drawn in.
import { resolve } from 'node:path';
import { skyLooks } from '../sky-bench/lib.mjs';

const Below = 0.15, Scale = [0.282, 0.3256, 0.3256, 0.3256, 0.273, 0.273, 0.0788, 0.273, 0.1365];
const basis = ([x, y, z]) => [0.282095, 0.488603 * y, 0.488603 * z, 0.488603 * x, 1.092548 * x * y, 1.092548 * y * z, 0.315392 * (3 * z * z - 1), 1.092548 * x * z, 0.546274 * (x * x - y * y)];
const luma = (c) => 0.2126 * c[0] + 0.7152 * c[1] + 0.0722 * c[2];

export function harmonicsOf(skyToward, { shade = [1, 1, 1, 0], kept = 1 } = {}) {
  const sums = Array.from({ length: 9 }, () => [0, 0, 0]), below = [0, 0, 0], round = 96, tall = 48;
  let weight = 0;
  for (let j = 0; j < tall; j++) {
    const y = 1 - (2 * (j + 0.5)) / tall, out = Math.sqrt(1 - y * y);
    for (let i = 0; i < round; i++) {
      const a = (2 * Math.PI * (i + 0.5)) / round, way = [Math.sin(a) * out, y, Math.cos(a) * out], seen = skyToward(way), b = basis(way);
      weight++;
      seen.forEach((v, c) => {
        if (y < 0) below[c] += v;
        b.forEach((n, k) => (sums[k][c] += v * (y < 0 ? Below : 1) * n));
      });
    }
  }
  const dimmed = sums[0], lost = Math.max(1, luma(dimmed.map((v, c) => v + below[c] * 0.282095 * (1 - Below))) / Math.max(luma(dimmed), 1e-9));
  const raised = ((4 * Math.PI) / weight) * (kept ? lost : lost ** shade[3]);
  return sums.map((s, k) => [...s.map((v, c) => v * raised * Scale[k] * shade[c]), 0]);
}

export function shadowBox(eye, forward, reach) {
  const middle = eye.map((v, i) => v + forward[i] * reach * 0.45);
  const half = reach * 0.62;
  return [middle.map((v) => v - half), middle.map((v) => v + half)];
}

const landLooks = ['shade-kept', 'evening-light'];

export const skyAndLand = (text) => (text === 'all' ? [...skyLooks, ...landLooks].join(',') : text === 'none' ? '' : text);
const Places = ['fresh', 'freshtoday', 'freshlife', 'dirtjungle', 'dirtchalk', 'wornjungle', 'wornchalk', 'hulks', 'home', 'cay', 'near', 'valley', 'forest', 'dam'];

export function options(args) {
  const rest = [...args], sets = {};
  const flag = (name) => {
    const i = rest.indexOf(`--${name}`);
    return i >= 0 && rest.splice(i, 1).length > 0;
  };
  const value = (name, given) => {
    const i = rest.indexOf(`--${name}`);
    if (i < 0) return given;
    if (i + 1 >= rest.length) throw new Error(`--${name} needs a value`);
    return rest.splice(i, 2)[1];
  };
  for (let s = value('set'); s; s = value('set')) sets[s.split('=')[0]] = s.split('=')[1].split(',').map(Number);
  const o = {
    eyes: value('eyes', 'landing,in100,wood,top,far').split(','), size: value('size', '960x540').split('x').map(Number), fov: Number(value('fov', 60)), hour: value('hour', '10'), weather: value('weather', 'humidity=0.45'),
    dam: value('dam'), only: value('only')?.split(','), truly: flag('truly'), holes: flag('holes'), was: flag('was'), whole: flag('whole'), houses: flag('houses'), pathSteps: flag('path-steps'), ledgesPass: flag('ledges-pass'), clothes: flag('clothes'), cityRains: flag('city-rains'), landFirst: flag('land-first'), valleyRock: value('valley-rock'), oldLand: flag('old-land'), layers: flag('layers'), feet: flag('cliff-feet'), torn: flag('torn-falls'), great: flag('great-fall'), noColumns: flag('no-columns'), cityRock: flag('city-rock'), onItsHill: flag('on-its-hill'), heaps: flag('real-heaps'), planks: flag('planks'), again: flag('again'), somewhere: flag('columns-somewhere'), rockTold: flag('rock-told'), fine: Number(value('fine')) || undefined, lifeFirst: flag('life-first'), gravelStreams: flag('gravel-streams'), without: value('without', '').split('+'), wind: Number(value('wind', 5)), clock: Number(value('clock', 30)), name: value('name'), rained: Number(value('rained', 0)), rainedSide: Number(value('rained-side', -1)), since: value('since', '0').trim(), blows: value('blows')?.split(',').map(Number), torch: value('torch')?.split(',').map(Number), looks: skyAndLand(value('looks', 'all')), leaf: Number(value('leaf', 1)), plants: flag('plants'), gorge: flag('gorge'), river: flag('river'), worn: flag('worn'), played: flag('played'), dark: flag('dark'), opens: Number(value('opens', 1)), cliffs: flag('cliffs'), shown: flag('shown'), animals: value('animals'), beasts: value('beasts'), day: Number(value('day', 4)), rate: Number(value('rate', 10)), look: value('look'), paving: value('paving'), city: value('city'), recipe: value('recipe'), dials: value('dials'), shade: Number(value('shade', 50)), film: value('film'), crew: value('crew'), beside: flag('beside'), refar: flag('refar'), cut: !flag('no-cut-leaves'), fall: !flag('no-home-fall'), flow: Number(value('flow', 0.6)), trodden: flag('trodden'), shallow: flag('shallow'), underfoot: flag('underfoot'), grassMap: !flag('no-grass-map'), few: flag('few'), tally: flag('tally'), laid: value('laid'), month: value('month'), world: value('world', '2400'), spot: value('spot', '0,0'), keep: flag('keep'), light: flag('light'), lamp: value('lamp')?.split(',').map(Number), count: value('count'), sets,
  };
  if (o.size.length !== 2 || o.size.some((v) => !(v > 0))) throw new Error('--size is <width>x<height>');
  if (!(o.fov > 0 && o.fov < 170)) throw new Error('--fov is in degrees');
  o.far = value('far')?.split(',').map(Number);
  const strange = rest.find((r) => r.startsWith('--'));
  if (strange) throw new Error(`no option ${strange}`);
  if (rest.length !== 3 || !(Number(rest[0]) > 0) || !(Number(rest[1]) > 0 || Places.includes(rest[1]))) throw new Error('draw needs a seed, an island\'s key and a folder');
  [o.seed, o.key, o.out] = [Number(rest[0]), Places.includes(rest[1]) ? rest[1] : Number(rest[1]), resolve(rest[2])];
  return o;
}

export function filmOptions(args) {
  const rest = [...args], given = {};
  for (const [name, plain] of [['from', '0'], ['frames', '1'], ['rate', '8'], ['name', 'film'], ['fine', '1'], ['passing', '0']]) {
    const i = rest.indexOf(`--${name}`);
    given[name] = i < 0 ? plain : rest.splice(i, 2)[1];
  }
  const shot = rest.splice(2, 1)[0];
  if (!shot || shot.startsWith('--')) throw new Error('film needs a seed, an island\'s key, a shot and a folder');
  const o = { ...options(rest.includes('--size') ? rest : [...rest, '--size', '640x360']), shot, plants: true };
  return { ...o, name: given.name, from: Number(given.from), frames: Number(given.frames), rate: Number(given.rate), passing: Number(given.passing), fine: Number(given.fine) };
}
