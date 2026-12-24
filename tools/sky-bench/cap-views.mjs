// The cloud on the home island's peak from every side it is seen from (#1689): `node tools/sky-bench/cap-views.mjs <folder> [--only a,b] [--size 640x360] [--frames 12] [--sheet a.jpg]` draws the views below through bench.mjs, four at once, with the bare island under the cloud, and lays them on one sheet. SKY_BENCH_SHADERS names another checkout's Sky/Shaders, for a before beside an after.
import { spawn, execFileSync } from 'node:child_process';
import { mkdirSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';

const here = dirname(fileURLToPath(import.meta.url));
const peak = [-841, 302], fromEast = 81, grey = 'humidity=0.8,overcast=0.8,mid=0.6';
const from = (metres, bearing) => [peak[0] + Math.sin((bearing * Math.PI) / 180) * metres, peak[1] + Math.cos((bearing * Math.PI) / 180) * metres];

export const views = {
  'dock-noon': { at: [145, 330], hour: 12, pitch: 14, fov: 50 },
  'dock-five': { at: [145, 330], hour: 17, pitch: 14, fov: 50 },
  'beach-noon': { metres: 1000, bearing: 20, hour: 12, pitch: 16, fov: 60, eye: 3 },
  '1km-noon': { metres: 1000, hour: 12, pitch: 14, fov: 50 },
  '1km-sunset': { metres: 1500, hour: 17.6, pitch: 9, fov: 45 },
  '1km-grey': { metres: 1500, hour: 13, pitch: 9, fov: 45, weather: grey },
  '5km-noon': { metres: 5000, hour: 12, pitch: 3.5, fov: 18 },
  '5km-five': { metres: 5000, hour: 17, pitch: 3.5, fov: 18 },
  '5km-sunset': { metres: 5000, hour: 17.7, pitch: 3.5, fov: 18 },
  '5km-away': { metres: 5000, bearing: 270, hour: 17.7, pitch: 3.5, fov: 18 },
  '5km-grey': { metres: 5000, hour: 13, pitch: 3.5, fov: 18, weather: grey },
  '15km-noon': { metres: 15000, hour: 12, pitch: 1.2, fov: 8 },
  '15km-sunset': { metres: 15000, hour: 17.7, pitch: 1.2, fov: 8 },
  '1km-moon': { metres: 1500, hour: 22, month: 0, pitch: 9, fov: 45 },
  '1km-starlight': { metres: 1500, hour: 23, month: 0.5, pitch: 9, fov: 45 },
  '1km-damp': { metres: 1500, bearing: 180, hour: 10, pitch: 9, fov: 45, weather: 'humidity=0.75' },
};

const arg = (name, fallback) => (process.argv.includes(`--${name}`) ? process.argv[process.argv.indexOf(`--${name}`) + 1] : fallback);

function drawn(name, folder) {
  const v = views[name], [x, z] = v.at ?? from(v.metres, v.bearing ?? fromEast), yaw = (Math.atan2(peak[0] - x, peak[1] - z) * 180) / Math.PI;
  const args = [join(here, 'bench.mjs'), 'draw', '--out', join(folder, `${name}.png`), '--run', `cap-${process.pid}-${name}`, '--size', arg('size', '640x360'), '--frames', arg('frames', '12'), '--x', x.toFixed(1), '--z', z.toFixed(1), '--yaw', yaw.toFixed(2)];
  for (const k of ['hour', 'pitch', 'fov', 'eye', 'month', 'weather']) if (v[k] !== undefined) args.push(`--${k}`, String(v[k]));
  return new Promise((done, fail) => {
    const said = [], p = spawn('node', args, { env: { LP_NUM_THREADS: '1', ...process.env } });
    p.stdout.on('data', (d) => said.push(d));
    p.stderr.on('data', (d) => said.push(d));
    p.on('close', (code) => (code === 0 ? done() : fail(new Error(`${name}: ${Buffer.concat(said)}`))));
  });
}

if (process.argv[1] === fileURLToPath(import.meta.url)) {
  const folder = resolve(process.argv[2]), names = arg('only', Object.keys(views).join(',')).split(',').filter((n) => views[n]), left = [...names];
  mkdirSync(folder, { recursive: true });
  await drawn(left.shift(), folder);
  await Promise.all([0, 1, 2, 3].map(async () => {
    while (left.length > 0) await drawn(left.shift(), folder);
  }));
  const sheet = arg('sheet', '');
  if (sheet) execFileSync('python3', [join(here, 'cap-sheet.py'), sheet, ...names.map((n) => join(folder, `${n}.png`))]);
  console.log(`cap-views: ${names.length} drawn in ${folder}`);
}
