// The by-hand islands' pictures (#1625): `node core/Experiments/E1625/pictures.mjs <folder> [--draft] [--only sail:beach,door] [--at-once 3]` draws each island's seven views through the sea bench (tools/sea-bench, its machine set up as its README says) and its map; tools/make/by-hand.py letters them and lays the sheets. A view is where the eye stands (east, up from the ground or the sea, north), what it looks at (its height from the sea), the lens and the hour.
import { execFile } from 'node:child_process';
import { mkdirSync, rmSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { promisify } from 'node:util';

const here = dirname(fileURLToPath(import.meta.url)), root = resolve(here, '../../..');
const run = promisify(execFile);

export const views = {
  sail: {
    air: { eye: [-1090, 560, -420], at: [-60, 60, 10], fov: 50, hour: 12.6, with: 'ship' },
    dawn: { eye: [8000, 9, 60], at: [0, 130, 40], fov: 22, hour: 6.55 },
    near: { eye: [2000, 7, -260], at: [0, 100, -60], fov: 38, hour: 7.6 },
    landing: { eye: [-800, 7, 90], at: [0, 95, 30], fov: 55, hour: 16 },
    beach: { eye: [-353, 1.7, -66], at: [-150, 70, 90], fov: 62, hour: 16.6, with: 'ship people:-338,-34 people:-336,-32.6' },
    camp: { eye: [-282, 1.7, 57], at: [-600, 14, 34], fov: 62, hour: 17.25, with: 'ship people:-290,38 people:-291,36.5 people:-300,50' },
    high: { eye: [262, 1.7, 134], at: [70, 80, -420], fov: 70, hour: 17, with: 'ship people:249,121 people:248,119.6' },
  },
  sisters: {
    air: { eye: [330, 560, -1010], at: [0, 40, -20], fov: 50, hour: 11.2, with: 'ship' },
    dawn: { eye: [0, 9, -8000], at: [0, 130, 0], fov: 22, hour: 6.8 },
    near: { eye: [120, 7, -2100], at: [0, 105, 0], fov: 38, hour: 8.4 },
    landing: { eye: [-40, 7, -620], at: [0, 92, 60], fov: 58, hour: 10 },
    beach: { eye: [-60, 1.7, -136], at: [6, 58, 100], fov: 66, hour: 10.5, with: 'ship people:-36,-104 people:-34.6,-103' },
    camp: { eye: [-60, 1.7, -78], at: [14, 46, 130], fov: 66, hour: 9.5, with: 'ship people:-44,-50 people:-42.6,-51 people:-30,-44' },
    high: { eye: [45, 1.7, 139], at: [-20, 60, -160], fov: 70, hour: 16.8, with: 'ship people:40,137.5' },
  },
  door: {
    air: { eye: [700, 600, -640], at: [-30, 20, 20], fov: 50, hour: 12.4, with: 'ship' },
    dawn: { eye: [-8000, 9, -20], at: [0, 130, -10], fov: 22, hour: 6.12 },
    near: { eye: [-2100, 7, 60], at: [0, 90, 0], fov: 38, hour: 16.8 },
    landing: { eye: [-470, 7, -22], at: [0, 118, -4], fov: 72, hour: 16.5, with: 'ship' },
    beach: { eye: [228, 1.7, 14], at: [-300, 48, 0], fov: 62, hour: 17.25, with: 'ship people:217,2 people:216,0.6' },
    camp: { eye: [262, 1.7, 26], at: [120, 46, 190], fov: 66, hour: 9.6, with: 'ship people:246,42 people:245,43.4 people:252,60' },
    high: { eye: [-316, 1.7, -22], at: [-700, 60, 150], fov: 66, hour: 17.2, with: 'people:-324,-8 people:-324.4,-9.6' },
  },
};

const env = { ...process.env, PATH: `/opt/dotnet:${process.env.PATH}` }, most = { cwd: root, env, maxBuffer: 1 << 26 };

async function drawn(folder, island, name, draft) {
  const v = views[island][name], land = join(folder, `land-${island}-${name}`), out = join(folder, `${island}-${name}.png`);
  mkdirSync(land, { recursive: true });
  try {
    await run('dotnet', [join(here, 'bin/Release/net8.0/e1625.dll'), 'land', island, land, ...v.eye.map(String), ...v.at.map(String), v.with ?? ''], most);
    await run('node', ['tools/sea-bench/bench.mjs', 'draw', '--land', land, '--out', out, '--fov', String(v.fov), '--hour', String(v.hour), '--weather', 'humidity=0.35,wind=2', '--foam', 'held', '--still', '200', '--size', draft ? '720x405' : '1600x900', '--fine', draft ? '1' : '2', '--frames', draft ? '12' : '40'], most);
  } finally {
    rmSync(land, { recursive: true, force: true });
  }
  console.log(`e1625: ${out}`);
}

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  const [given, ...args] = process.argv.slice(2), value = (name) => (args.includes(name) ? args[args.indexOf(name) + 1] : undefined);
  const folder = resolve(given), draft = args.includes('--draft'), only = value('--only')?.split(','), jobs = [];
  mkdirSync(folder, { recursive: true });
  await run('dotnet', ['build', here, '-c', 'Release', '-v', 'q', '-nologo'], most);
  for (const island of Object.keys(views))
    for (const name of Object.keys(views[island])) if (!only || only.includes(island) || only.includes(`${island}:${name}`)) jobs.push([island, name]);
  await Promise.all(Array.from({ length: Number(value('--at-once') ?? 3) }, async () => {
    for (let job = jobs.shift(); job; job = jobs.shift()) await drawn(folder, ...job, draft).catch((e) => {
      process.exitCode = 1;
      console.error(`e1625: ${job.join(' ')}: ${e.stderr || e.message}`);
    });
  }));
}
