// Evenly spaced parallel lines in the high cloud (#1814): the user ringed the ripples of the first sheet as "another case of wavy patterns in the clouds". Draws each kind of high cloud by day and with a low sun, low and straight up, and counts how many patches of the sky are ruled (even-lines.py). Usage: tools/sky-bench/README.md.
import { spawn, spawnSync } from 'node:child_process';
import { mkdirSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';

const here = dirname(fileURLToPath(import.meta.url));
const python = process.platform === 'win32' ? 'python' : 'python3';
export const ruledMost = 6, cannotCount = spawnSync(python, ['-I', '-c', 'import numpy, PIL']).status === 0 ? false : 'no Python with numpy and Pillow on this machine (pip install numpy pillow)';
const front = (km) => ['--set', `_HighFront=${km},0,0,1`, '--set', '_HighShares=0,0,0,0'], storm = (shares) => ['--set', '_HighFront=12,0,0,0', '--set', `_HighShares=${shares},3500,0`, '--set', '_HighStorm=39455,372,1,0'];
const kinds = { threads: front(20.5), sheet: front(13.8), veil: front(4), ripples: storm('1,0'), plume: storm('0,1') }, suns = { day: ['15.5', 'cirrus=1,humidity=0.05'], 'low-sun': ['18.069', 'cirrus=0.8,humidity=0.05'] }, ways = { low: ['sun+60', '35'], up: ['sun', '88'], toward: ['sun', '20'] };

export const views = Object.keys(kinds).flatMap((kind) => Object.entries(suns).flatMap(([sun, [hour, weather]]) => Object.entries(ways).map(([way, [yaw, pitch]]) => ({ name: `${kind}-${sun}-${way}`, kind, hour, weather, yaw, pitch, to: way === 'up' ? 1 : way === 'toward' ? 0.65 : sun === 'day' ? 0.85 : 0.75 }))));

export function counted(pictures) {
  const r = spawnSync(python, ['-I', join(here, 'even-lines.py')], { input: JSON.stringify(pictures), encoding: 'utf8' });
  if (r.status !== 0) throw new Error(r.stderr);
  return JSON.parse(r.stdout);
}

function drawn(view, folder) {
  const args = ['draw', '--hour', view.hour, '--weather', view.weather, '--yaw', view.yaw, '--pitch', view.pitch, '--fov', '70', '--x', '30455', '--z', '372', '--size', '1600x900', '--frames', '2', '--looks', 'all,high-clouds,clear-evening', ...kinds[view.kind], '--out', join(folder, `${view.name}.png`)];
  return new Promise((done, failed) => {
    const p = spawn(process.execPath, [join(here, 'bench.mjs'), ...args], { stdio: ['ignore', 'ignore', 'pipe'] });
    let said = '';
    p.stderr.on('data', (d) => (said += d));
    p.on('close', (code) => (code === 0 ? done() : failed(new Error(said))));
  });
}

export async function everyKind(folder, asked = views) {
  mkdirSync(folder, { recursive: true });
  const first = asked.filter((v, i) => asked.findIndex((o) => o.hour === v.hour) === i), left = asked.filter((v) => !first.includes(v));
  for (const v of first) await drawn(v, folder);
  await Promise.all(Array.from({ length: 3 }, async () => {
    for (let v = left.shift(); v; v = left.shift()) await drawn(v, folder);
  }));
  return counted(asked.map((v) => ({ name: v.name, file: join(folder, `${v.name}.png`), to: v.to })));
}

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  const [what, ...rest] = process.argv.slice(2);
  const found = what === 'take' ? await everyKind(resolve(rest[0])) : counted(rest.map((file) => ({ name: file, file: resolve(file), to: 0.8 })));
  for (const r of found) console.log(`${r.name}: ${r.ruled} ruled patches${r.ruled ? `, the most even ${r.places[0].even} at ${r.places[0].x}, ${r.places[0].y}, a line every ${r.places[0].every} dots` : ''}`);
}
