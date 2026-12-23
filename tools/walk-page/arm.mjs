// How near people come to the eye, as sums, with nothing drawn: in every made town where somebody lives, somebody is walked at, run at, backed into, or their way is stood in, and the page's own body, people and manners say what happens. Told for each town and for all: the least distance from the eye to a face, the most a face takes of the picture's height, how often one stood stuck for half a second, and how often a person who made way stepped into a wall, water or another. Usage: node tools/walk-page/arm.mjs [--many 2000] [--only key,key] [--page a folder with another version of page/] [--json].
import { spawn } from 'node:child_process';
import { readFileSync, readdirSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath, pathToFileURL } from 'node:url';
import { townOf } from './route.mjs';
import { groundIn } from './ways.mjs';

const here = dirname(fileURLToPath(import.meta.url)), places = JSON.parse(readFileSync(join(here, 'places.json'), 'utf8')).places;
export const lived = places.filter((p) => !p.nobody).map((p) => p.key);
const opens = import('./page/manners.js').then((m) => m.opens);
const Hows = ['walks', 'runs', 'backs', 'stands'], Tall = Math.tan((64 * Math.PI) / 360);
const rand = (seed) => () => {
  seed = (seed + 0x6d2b79f5) | 0;
  let t = Math.imul(seed ^ (seed >>> 15), 1 | seed);
  t = (t + Math.imul(t ^ (t >>> 7), 61 | t)) ^ t;
  return ((t ^ (t >>> 14)) >>> 0) / 4294967296;
};

export async function peopled(key, page = join(here, 'page')) {
  const from = (f) => import(pathToFileURL(join(resolve(page), f))), textsIn = (folder) => readdirSync(folder).filter((f) => f.endsWith('.json')).sort().map((f) => JSON.parse(readFileSync(join(folder, f), 'utf8')));
  const { Folk } = await from('people.js'), { Life } = await from('life.js'), manners = await from('manners.js').catch(() => null), place = places.find((p) => p.key === key), town = await townOf(key), shared = await Folk.opened(textsIn(join(here, 'people')));
  if (!town?.facts.life) return null;
  const folk = place.folk ? shared.with(...(await Folk.unpacked(textsIn(join(here, 'people', place.folk))))) : shared, ground = groundIn(town), life = new Life(folk, town, ground), free = life.free, floor = ground.floor.bind(ground), kept = ground.held.bind(ground);
  life.free = function (x, y, z) {
    ground.ready(x, z);
    return free.call(this, x, y, z);
  };
  return { town, folk, life, ground, manners, held: (x, y, z) => (ground.ready(x, z), kept(x, y, z)), floor: (x, z, y) => (ground.ready(x, z), floor(x, z, y)) };
}

export async function walkedAt(key, many, page) {
  const p = await peopled(key, page), out = { key, tries: 0, least: 9, most: 0, stuck: 0, through: 0, wall: 0, water: 0, other: 0, near: [], by: {}, closest: null };
  if (!p) return out;
  const { life, town, manners } = p, r = rand(key.length * 7919 + 5), dt = 1 / 30, laid = new Float32Array(400), Body = groundIn(town).constructor;
  for (let n = 0; n < many; n++) {
    const hour = n % 3 === 2 ? 'dusk' : 'noon', how = Hows[n % 4], all = life.by[hour].filter((v) => v.kind !== 'swim' && (how !== 'stands' || v.way));
    if (!all.length) continue;
    const w = all[Math.floor(r() * all.length)], clock0 = 3000 + n * 37.3;
    Object.assign(life, { now: hour, settled: hour, all: life.by[hour] });
    for (const v of life.all) Object.assign(v, { off: [0, 0], gave: [0, 0], given: undefined, eyes: undefined, minds: 0, givesAt: 0, leans: 0, clears: 0, slow: 0, side: undefined, moving: undefined, behind: 0, last: undefined, beat: undefined, share: 1 });
    const body = new Body(p.ground.solid, town.facts.water), base = w.at(clock0 + 2.5);
    let from = null;
    for (let k = 0; k < 14 && !from; k++) {
      const a = r() * Math.PI * 2, far = how === 'stands' ? 0 : how === 'runs' ? 6 : 3.4, spot = how === 'stands' ? w.at(clock0 + 5) : [base[0] + Math.sin(a) * far, base[1], base[2] + Math.cos(a) * far], y = p.floor(spot[0], spot[2], base[1] + 0.8);
      if (Math.abs(y - base[1]) < 0.9 && y > town.facts.water && p.held(spot[0], y, spot[2]).deep < 0.02 && (how === 'stands' || !p.ground.solid.between([spot[0], y + 1.2, spot[2]], [base[0], base[1] + 1.2, base[2]]))) from = [spot[0], y, spot[2]];
    }
    if (!from) continue;
    out.tries++;
    body.at = [...from];
    body.kept = body.home = [...from];
    const pace = how === 'walks' ? 1.4 : how === 'runs' ? 4 : how === 'backs' ? 1.1 : 0, slides = manners ? new manners.Slides() : null, long = how === 'stands' ? 9 : how === 'runs' ? 3 : 5.5;
    let clock = clock0, was = [...body.at], least = 9, stuck = 0, way = null, wrong = { wall: 0, water: 0, other: 0 }, went = 0;
    for (let t = 0; t < long; t += dt) {
      clock += dt;
      const to = w.last ?? base, dx = to[0] - body.at[0], dz = to[2] - body.at[2], d = Math.hypot(dx, dz);
      if (!way || (d > 0.9 && t < 2.2 && way.on)) way = { x: dx / (d || 1), z: dz / (d || 1), on: d > 0.9 };
      const wish = [way.x * pace, way.z * pace];
      was = [...body.at];
      p.ground.ready(body.at[0], body.at[2]);
      body.step(dt, wish[0] * dt, wish[1] * dt, false);
      const eye = [body.at[0], body.at[1] + 1.6, body.at[2]], plain = [...body.at];
      if (slides) slides.step(body, eye, wish, dt, life.all, was);
      else {
        const off = life.keepsOff(body.at);
        if (off) body.move(off[0] * Math.min(1, dt * 22), off[1] * Math.min(1, dt * 22));
      }
      eye[0] = body.at[0], eye[1] = body.at[1] + 1.6, eye[2] = body.at[2];
      const vel = body.at.map((v, i) => (v - was[i]) / dt), shown = life.step(dt, clock, eye, [{ at: [...body.at], vel, low: 1.6 }], 7);
      let close = 9;
      for (const f of shown) {
        if (Math.hypot(f.at[0] - eye[0], f.at[2] - eye[2]) > 3) continue;
        f.lay(laid, 0);
        if (t < 0.4) continue;
        const a = f.yaw + f.headYaw, face = [f.head[0] + Math.sin(a) * 0.12 * f.size, f.head[1] - 0.06, f.head[2] + Math.cos(a) * 0.12 * f.size], far = Math.hypot(...face.map((v, i) => v - eye[i]));
        close = Math.min(close, far);
        if (far < least) least = far;
        if (far < out.least) out.closest = { how, who: f.frame.name, n, t: Number(t.toFixed(1)), at: body.at.map((v) => Number(v.toFixed(1))) };
        if (far < out.least) out.least = far;
        if (!f.headless && far > (manners ? 0.35 : 0)) out.most = Math.max(out.most, (0.25 * f.size) / (2 * Tall * far));
      }
      const gone = Math.hypot(body.at[0] - was[0], body.at[2] - was[2]);
      went = pace && gone < pace * dt * 0.15 && close < 1.3 && Math.hypot(plain[0] - was[0], plain[2] - was[2]) > pace * dt * 0.5 && (await opens)(body, wish) ? went + dt : 0;
      if (went > 0.5) stuck = 1;
      for (const v of life.all) {
        if (!v.last || v.kind === 'swim' || Math.hypot(v.last[0] - eye[0], v.last[2] - eye[2]) > 2.5) continue;
        const made = Math.hypot((v.off[0] ?? 0) + (v.gave?.[0] ?? 0), v.off[1] + (v.gave?.[1] ?? 0));
        if (made < 0.08) continue;
        const [x, y, z] = v.last, b = v.at(clock);
        if (p.held(x, y, z).deep > 0.09 && p.held(b[0], b[1], b[2]).deep < 0.05) wrong.wall = 1;
        if (p.floor(x, z, y + 0.4) < town.facts.water - 0.02 && p.floor(b[0], b[2], b[1] + 0.4) >= town.facts.water - 0.02) wrong.water = 1;
        for (const o of life.all) if (o !== v && o.last && Math.abs(o.last[1] - y) < 1 && Math.hypot(o.last[0] - x, o.last[2] - z) < 0.3 && Math.hypot(o.at(clock)[0] - b[0], o.at(clock)[2] - b[2]) > 0.3) wrong.other = 1;
      }
    }
    out.near.push(Number(least.toFixed(3)));
    out.stuck += stuck;
    if (slides && [...slides.of.values()].some((o) => o.least < 0)) out.through++;
    for (const k in wrong) out[k] += wrong[k];
    const b = (out.by[how] ??= { tries: 0, least: 9, stuck: 0 });
    b.tries++, (b.least = Math.min(b.least, least)), (b.stuck += stuck);
  }
  return out;
}

export function summed(all) {
  const near = all.flatMap((o) => o.near).sort((a, b) => a - b), sum = (k) => all.reduce((n, o) => n + o[k], 0);
  return { tries: sum('tries'), least: near[0], hundredth: near[Math.floor(near.length / 100)], under75: near.filter((v) => v < 0.75).length, under35: near.filter((v) => v < 0.35).length, most: Math.max(...all.map((o) => o.most)), stuck: sum('stuck'), through: sum('through'), wall: sum('wall'), water: sum('water'), other: sum('other') };
}



async function main() {
  const args = process.argv.slice(2), taken = (n) => (args.includes(`--${n}`) ? args[args.indexOf(`--${n}`) + 1] : undefined), many = Number(taken('many') ?? 2000), only = taken('only')?.split(',') ?? lived, page = taken('page');
  if (args.includes('--one')) return void console.log(JSON.stringify(await walkedAt(only[0], many, page)));
  const each = Math.ceil(many / only.length), left = [...only], all = [];
  await Promise.all([0, 1, 2, 3].map(async () => {
    while (left.length) {
      const key = left.shift(), said = await new Promise((done) => {
        const c = spawn(process.execPath, [fileURLToPath(import.meta.url), '--one', '--only', key, '--many', String(each), ...(page ? ['--page', page] : [])], { stdio: ['ignore', 'pipe', 'inherit'] });
        let text = '';
        c.stdout.on('data', (d) => (text += d));
        c.on('close', () => done(text));
      });
      if (said) all.push(JSON.parse(said));
    }
  }));
  if (args.includes('--json')) return void console.log(JSON.stringify(summed(all)));
  for (const o of all.sort((a, b) => a.least - b.least)) console.log(`arm: ${o.key}: ${o.tries} ways, nearest ${o.least.toFixed(2)} m, a face ${(o.most * 100).toFixed(0)} in a hundred, stuck ${o.stuck}, through ${o.through}, wall ${o.wall}, water ${o.water}, another ${o.other} ${JSON.stringify(o.closest)}`);
  console.log('arm: all:', JSON.stringify(summed(all)));
}

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) await main();
