// The sky from the views of the user's five photographs (28 December 2026, #1814), and its colours beside theirs: the high thin cloud of an afternoon toward the sun, across it and away, and the sky with the sun one, two and three degrees under the line, toward it and away. The photographs themselves are private and not here; what they show is in photographs.json, as measured. Usage: tools/sky-bench/README.md.
import { mkdirSync, readFileSync, writeFileSync } from 'node:fs';
import { spawn, spawnSync } from 'node:child_process';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';

const here = dirname(fileURLToPath(import.meta.url));
export const place = { x: 30455, z: 372 };
const seen = JSON.parse(readFileSync(join(here, 'photographs.json'), 'utf8'));
const ways = { toward: 'sun', across: 'sun+90', away: 'sun+180' }, sunAside = { toward: 0, across: -90, away: 180 }, sunUp = 37.5;
const under = { 1: 18.069, 2: 18.138, 3: 18.207 };
const skies = { high: 'cirrus=0.8,humidity=0.05', heaps: 'cirrus=0.4,humidity=0.42,tops=0.2' };

export function views() {
  const day = [0.6, 1].flatMap((cirrus) => Object.keys(ways).map((way) => ({ name: `day-${cirrus === 1 ? 'near' : 'far'}-${way}`, hour: 15.5, pitch: 35, yaw: ways[way], weather: `cirrus=${cirrus}` })));
  const dusk = Object.keys(skies).flatMap((sky) => Object.keys(under).flatMap((n) => ['toward', 'away'].map((way) => ({ name: `dusk-${sky}-${n}-${way}`, hour: under[n], pitch: 20, yaw: ways[way], weather: skies[sky] }))));
  return [...day, ...dusk].map((v) => ({ ...v, fov: 70 }));
}

export function drawArgs(v, { size = '1600x900', frames = '48', more = [] } = {}) {
  return ['draw', '--hour', String(v.hour), '--yaw', v.yaw, '--pitch', String(v.pitch), '--fov', String(v.fov), '--x', String(place.x), '--z', String(place.z), '--weather', v.weather, '--size', size, '--frames', frames, ...more];
}

export function photographOf(name) {
  if (name.startsWith('day')) return name.endsWith('away') ? 'day-away' : 'day-toward';
  return name.endsWith('away') ? 'dusk-away' : 'dusk-toward';
}

export function measured(pictures) {
  const asked = pictures.map(({ name, file, pitch, fov, by, sun, way }) => ({ name, file, pitch, fov, places: seen[by], sun, aside: sunAside[way] }));
  const r = spawnSync('python3', ['-I', join(here, 'photographs.py')], { input: JSON.stringify(asked), encoding: 'utf8' });
  if (r.status !== 0) throw new Error(r.stderr);
  return JSON.parse(r.stdout);
}

export function coloursOf(folder, names) {
  return measured(names.map((name) => ({ name, file: join(folder, `${name}.png`), pitch: views().find((v) => v.name === name).pitch, fov: 70, by: photographOf(name), sun: name.startsWith('day') ? sunUp : 0, way: name.split('-').at(-1) })));
}

export function table(rows) {
  const say = (c) => c.join(', ');
  return ['| view | place | photograph | ours | off |', '|---|---|---|---|---|', ...rows.map((r) => `| ${r.view} | ${r.place} | ${say(r.photograph)} | ${say(r.ours)} | ${r.off} |`)].join('\n');
}

function run(args) {
  return new Promise((done, failed) => {
    const p = spawn(process.execPath, [join(here, 'bench.mjs'), ...args], { stdio: ['ignore', 'ignore', 'pipe'] });
    let said = '';
    p.stderr.on('data', (d) => (said += d));
    p.on('close', (code) => (code === 0 ? done() : failed(new Error(said))));
  });
}

async function take(folder, args) {
  const taken = (n, otherwise) => {
    const i = args.indexOf(`--${n}`);
    return i < 0 ? otherwise : args.splice(i, 2)[1];
  };
  const only = taken('only', ''), size = taken('size', '1600x900'), frames = taken('frames', '48'), at = Number(taken('at-once', '2'));
  const asked = views().filter((v) => !only || only.split(',').some((o) => v.name.includes(o)));
  mkdirSync(folder, { recursive: true });
  const left = [...asked];
  await Promise.all(Array.from({ length: at }, async () => {
    for (let v = left.shift(); v; v = left.shift()) await run([...drawArgs(v, { size, frames, more: args }), '--out', join(folder, `${v.name}.png`)]);
  }));
  const said = table(coloursOf(folder, asked.map((v) => v.name)));
  writeFileSync(join(folder, 'colours.md'), said + '\n');
  return said;
}

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  const [what, folder, ...rest] = process.argv.slice(2);
  if (what === 'take') console.log(await take(resolve(folder), rest));
  else if (what === 'colours') console.log(table(coloursOf(resolve(folder), rest.length ? rest : views().map((v) => v.name))));
  else console.log('usage: node tools/sky-bench/photographs.mjs take <folder> [--only day,dusk-high-2] [--size 1600x900] [--frames 48] [--at-once 2] [anything draw takes] | colours <folder> [view ...]');
}
