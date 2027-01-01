// How upright the rock of the made islands is, kind by kind (618): for each kind and world its island with the highest ground is drawn, bare of plants, from the sea at 80 and 300 m and from 20 m before the foot of its greatest wall, and edges.py measures the edges with rock on both their sides. node tools/ashore-bench/plumb.mjs <folder> [--worlds 1,2] [--kinds jungle,downs] [--by <how many at a time, 3>] [--no-columns]; writes <folder>/plumb.json, a row an island, and keeps what is there already; --again only measures anew what is drawn.
import { execFile } from 'node:child_process';
import { existsSync, mkdirSync, readFileSync, writeFileSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { dllOf } from './bench.mjs';
import { tools } from '../sky-bench/bench.mjs';

const here = dirname(fileURLToPath(import.meta.url));
const args = process.argv.slice(2), folder = resolve(args[0]);
const value = (name, given) => (args.includes(name) ? args[args.indexOf(name) + 1] : given);
const worlds = value('--worlds', '1,2,3,4,5,6').split(','), kinds = value('--kinds', '').split(',').filter(Boolean), by = Number(value('--by', 3)), more = args.includes('--no-columns') ? ['--no-columns'] : [];
export const Eyes = ['cliff0:80', 'cliff0:300', 'crag0:20'];

const ran = (file, given) => new Promise((done) => execFile(file, given, { maxBuffer: 1 << 28, env: { ...process.env, DOTNET_gcServer: '0' } }, (fault, out, err) => done({ fault, out, err })));

mkdirSync(folder, { recursive: true });
const t = tools(), found = await ran(t.dotnet, [dllOf(t), 'find', ...worlds]);
const best = new Map();
for (const line of found.out.trim().split('\n')) {
  const [world, key, kind, form, , peak] = line.split('\t');
  if (kinds.length && !kinds.includes(kind)) continue;
  const had = best.get(`${kind} ${world}`);
  if (!had || Number(peak) > had.peak) best.set(`${kind} ${world}`, { kind, world, key, form, peak: Number(peak) });
}
const file = join(folder, 'plumb.json'), rows = existsSync(file) ? JSON.parse(readFileSync(file, 'utf8')) : [];
const left = [...best.values()].filter((b) => !rows.some((r) => r.key === b.key && r.world === b.world)).sort((a, b) => a.world - b.world || a.kind.localeCompare(b.kind));

async function measured(name, eye, known) {
  const pitch = known ?? JSON.parse(readFileSync(join(folder, `${name}.json`), 'utf8')).pictures.find((p) => p.eye === eye).pitch;
  const told = await ran('python3', [join(here, 'edges.py'), '--told', '--lit-alike', '--pitch', String(pitch), join(folder, `${name}-${eye.replace(/[^a-z0-9.]+/gi, '_')}.png`)]);
  const [edges, plumb, , steep, aslant, level, uneven] = told.out.trim().split('\n').at(-1).slice(44).trim().split(/\s+/);
  return { pitch, edges: Number(edges), plumb: parseFloat(plumb), steep: parseFloat(steep), aslant: parseFloat(aslant), level: parseFloat(level), uneven };
}

async function one(b) {
  const name = `${b.kind}-${b.world}`, row = { ...b, eyes: {} };
  const draw = (eyes) => ran('node', [join(here, 'bench.mjs'), 'draw', b.world, b.key, folder, '--name', name, '--cliffs', '--layers', '--rock-told', '--hour', '11', '--size', '1600x900', '--fine', '1', '--eyes', eyes.join(','), ...more]);
  const all = await draw(Eyes);
  for (const eye of Eyes) {
    const drawn = all.fault ? await draw([eye]) : all;
    if (drawn.fault) {
      row.eyes[eye] = { fault: (drawn.err || drawn.out).trim().split('\n').filter((l) => /no wall|rror|xception/.test(l))[0]?.trim().slice(0, 160) ?? 'not drawn' };
      continue;
    }
    row.eyes[eye] = await measured(name, eye);
  }
  rows.push(row);
  writeFileSync(file, JSON.stringify(rows, null, 1) + '\n');
  console.log(name, b.form, ...Eyes.map((e) => row.eyes[e].fault ?? `${row.eyes[e].plumb}% of ${row.eyes[e].edges}`), `${((Date.now() - began) / 1000).toFixed(0)} s`);
}

const began = Date.now();
if (args.includes('--again')) {
  const all = rows.flatMap((row) => Eyes.filter((eye) => row.eyes[eye].pitch !== undefined).map((eye) => [row, eye]));
  await Promise.all(Array.from({ length: by }, async () => {
    while (all.length) {
      const [row, eye] = all.shift();
      row.eyes[eye] = await measured(`${row.kind}-${row.world}`, eye, row.eyes[eye].pitch);
    }
  }));
  writeFileSync(file, JSON.stringify(rows, null, 1) + '\n');
  left.length = 0;
}
await Promise.all(Array.from({ length: by }, async () => {
  while (left.length) await one(left.shift());
}));
