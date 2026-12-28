// An island of pools (brief 419) under the game's own sky and sea, by day and at evening light: node tools/peak-bench/pools.mjs <folder> [--seed 419] [--only spot.day,3] [--part 0/3] [--size 960x540] [--frames 16] [--fine 1] [--hour 10]. The land is core/Experiments/CloudPeak/PoolsDrawn.cs's: the game's own ground, stone and water. An eye may be said as east,up,north,yaw,pitch,fov by --eye.
import { execFileSync } from 'node:child_process';
import { mkdirSync, readFileSync, rmSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { build as builtCore, dotnet } from '../lib/core.mjs';
import { draw, options } from '../sea-bench/bench.mjs';

const here = dirname(fileURLToPath(import.meta.url)), project = join(resolve(here, '../..'), 'core/Experiments/CloudPeak/CloudPeak.csproj'), tool = join(dirname(project), 'bin/Release/net8.0/cloud-peak.dll');
const { at, eyes, lights } = JSON.parse(readFileSync(join(here, 'pools.json'), 'utf8'));
const args = process.argv.slice(2), value = (name, otherwise) => (args.includes(`--${name}`) ? args[args.indexOf(`--${name}`) + 1] : otherwise);
const [part, parts] = value('part', '0/1').split('/').map(Number), only = value('only', '').split(',').filter(Boolean), out = resolve(args[0]), seed = value('seed', '419'), own = value('eye', '');

if (!args.includes('--built')) builtCore(project);
mkdirSync(out, { recursive: true });
const views = Object.entries(lights).flatMap(([light, l]) => (own ? ['own'] : eyes).map((eye) => ({ eye: own || eye, name: `${seed}.${eye}.${light}`, short: `${eye}.${light}`, ...l })));
for (const v of views.filter((o) => !only.length || only.some((w) => o.short === w || o.short.startsWith(`${w}.`) || o.short.endsWith(`.${w}`))).filter((_, i) => i % parts === part)) {
  const folder = join(here, `build/pools-${process.pid}`), began = Date.now();
  try {
    execFileSync(dotnet(), [tool, 'pools-land', folder, seed, v.eye, ...at.map(String)]);
    const made = Date.now(), said = JSON.parse(readFileSync(join(folder, 'land.json'), 'utf8'));
    draw(options(['--land', folder, '--out', join(out, `${v.name}.png`), '--hour', value('hour', String(v.hour ?? 10.5)), '--weather', v.weather, '--fov', String(said.fov), '--fine', value('fine', '1'), '--size', value('size', '960x540'), '--frames', value('frames', '16'), '--foam', 'held', '--world', '2400']));
    console.log(`${v.name}: land ${((made - began) / 1000).toFixed(0)} s, picture ${((Date.now() - made) / 1000).toFixed(0)} s, ${said.triangles / 3} triangles`);
  } finally {
    rmSync(folder, { recursive: true, force: true });
  }
}
