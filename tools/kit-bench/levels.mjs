// How alike a building's levels are: each building whole, plain and block at the size it has on a 2560x1440 screen at its lines, half and twice as far, from its four sides and from above, the sun ahead, beside and behind, drawn by the game's kit shader without shadows or corners' shade, as the game draws what is past their reach. The numbers and the sheets are levels.py's. How to: README.md.
import { execFileSync, spawn } from 'node:child_process';
import { mkdirSync, readFileSync, rmSync, writeFileSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { compiled, draw, meshesBuilt } from './bench.mjs';
import { tools } from '../sky-bench/bench.mjs';

const here = dirname(fileURLToPath(import.meta.url)), High = 1440, Fov = 60, SunHigh = 35, EyeHigh = 2, Fine = 4, DotsAtOnce = 12e6;
const rad = (d) => (d * Math.PI) / 180;
export const Kinds = { home: 'home', 'home-before': 'home-before', bone: 'bone=rib house,kelp hut,bone carver', 'bone-before': 'bone=before,rib house,kelp hut,bone carver' };
export const Lines = { home: [['plain', 300], ['block', 600]], 'home-before': [['plain', 300], ['block', 600]], city: [['plain', 150], ['block', 600]] };
const Sides = [['front', 180, 0], ['right', 90, 0], ['back', 0, 0], ['left', 270, 0], ['above', 215, 35]];
const Suns = [['ahead', 0], ['beside', 90], ['behind', 180]];

export const dotsAMetre = (metres) => High / (2 * Math.tan(rad(Fov / 2)) * metres);

export function standsOf(things, wanted, lines) {
  const stands = [];
  things.forEach((thing, i) => {
    const [name, level] = thing.what.split('|');
    if (level !== 'whole') return;
    const levels = { whole: i, plain: i + 1, block: i + 2 }, seen = name === 'street' ? Sides.filter(([side]) => side === 'front') : Sides;
    const lo = [0, 1, 2].map((c) => Math.min(...[0, 1, 2].map((k) => things[i + k].lo[c]))), hi = [0, 1, 2].map((c) => Math.max(...[0, 1, 2].map((k) => things[i + k].hi[c])));
    const middle = lo.map((v, c) => (v + hi[c]) / 2), wide = Math.hypot(...hi.map((v, c) => v - lo[c])) * 1.04;
    for (const [far, line] of lines)
      for (const share of wanted) {
        const metres = line * share, size = Math.ceil(dotsAMetre(metres) * wide);
        for (const [side, from, up] of seen)
          for (const [sun, turn] of Suns) {
            const flat = Math.cos(rad(up)) * metres, eye = [middle[0] + Math.sin(rad(from)) * flat, up ? middle[1] + Math.sin(rad(up)) * metres : EyeHigh, middle[2] + Math.cos(rad(from)) * flat];
            const way = [Math.sin(rad(from + 180 + turn)) * Math.cos(rad(SunHigh)), Math.sin(rad(SunHigh)), Math.cos(rad(from + 180 + turn)) * Math.cos(rad(SunHigh))];
            const view = { eye, at: middle, fov: (2 * Math.atan(size / 2 / (dotsAMetre(metres) * metres)) * 180) / Math.PI, width: size, height: size, near: 1 };
            for (const level of name === 'street' && far === 'block' ? ['whole', 'plain', far] : ['whole', far]) stands.push({ building: name, level, far, line, metres, side, sunAt: sun, size, thing: levels[level], view, sun: way, name: `${name.replace(/ /g, '_')}-${far}-${level}-${metres}-${side}-${sun}` });
          }
      }
  });
  return stands;
}

const light = { sunHigh: SunHigh };

async function main() {
  const [place, out, ...rest] = process.argv.slice(2);
  if (!Kinds[place] && !place?.includes('=') || !out) throw new Error('usage: levels.mjs <home | home-before | bone | city=kind,kind> <folder> [--line] [--only "round house 0,long house 3"]');
  const folder = resolve(out), only = rest.includes('--only') ? rest[rest.indexOf('--only') + 1] : null, wanted = rest.includes('--line') ? [1] : [0.5, 1, 2];
  const meshes = join(folder, 'meshes'), began = Date.now(), t = tools();
  if (process.env.LEVELS_PART === undefined) {
    rmSync(meshes, { recursive: true, force: true });
    mkdirSync(folder, { recursive: true });
    compiled(t);
    execFileSync(t.dotnet, [meshesBuilt(t), meshes, 'levels', Kinds[place] ?? place], { env: t.env, stdio: ['ignore', 'inherit', 'inherit'] });
  }
  const { things } = JSON.parse(readFileSync(join(meshes, 'kit.json'), 'utf8'));
  const stands = standsOf(things, wanted, Lines[place] ?? Lines.city).filter((s) => !only || only.split(',').includes(s.building));
  if (process.env.LEVELS_PART === undefined) {
    rmSync(join(folder, 'seen'), { recursive: true, force: true });
    const parts = Number(process.env.LEVELS_AT_ONCE ?? 4);
    const ends = await Promise.all(Array.from({ length: parts }, (_, k) => new Promise((done) => spawn(process.execPath, process.argv.slice(1), { env: { ...process.env, LEVELS_PART: `${k}/${parts}`, LP_NUM_THREADS: '1' }, stdio: 'inherit' }).on('exit', done))));
    if (ends.some((e) => e)) throw new Error('a part of the pictures failed');
    writeFileSync(join(folder, 'stands.json'), JSON.stringify({ place, tone: JSON.parse(readFileSync(join(folder, 'tone.json'), 'utf8')), triangles: Object.fromEntries(things.map((v) => [v.what, v.triangles])), stands }));
    execFileSync('python3', [join(here, 'levels.py'), folder], { stdio: 'inherit' });
    console.log(`levels: ${stands.length} pictures in ${((Date.now() - began) / 1000).toFixed(0)} s`);
    return;
  }
  const [part, parts] = process.env.LEVELS_PART.split('/').map(Number), mine = stands.filter((_, i) => Math.floor(i / 2) % parts === part);
  const dots = (s) => (s.size * Fine) ** 2;
  while (mine.length) {
    const some = [mine.shift()];
    for (let all = dots(some[0]); mine.length && some.length < 400 && all + dots(mine[0]) < DotsAtOnce; ) {
      all += dots(mine[0]);
      some.push(mine.shift());
    }
    const o = { meshes, stands: some, out: join(folder, 'seen'), light, sets: {}, fine: Fine, lit: 0, shade: 1, wet: 0, lamps: 0, indoors: [0, 0, 0, 0], figure: false, size: [64, 64], occlusion: false };
    const { tone } = draw(o);
    if (part === 0) writeFileSync(join(folder, 'tone.json'), JSON.stringify(tone));
  }
}

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url))
  main().catch((e) => {
    console.error(`levels: ${e.message}`);
    process.exit(1);
  });
