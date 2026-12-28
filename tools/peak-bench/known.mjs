// The eight islands of brief 416 under the game's own sky and sea: node tools/peak-bench/known.mjs <folder> [--only crown,rift.8] [--part 0/3] [--size 960x540] [--frames 16] [--seed 416]. The land is core/Experiments/CloudPeak/KnownIsles.cs's.
import { execFileSync } from 'node:child_process';
import { mkdirSync, readFileSync, rmSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { build as builtCore, dotnet } from '../lib/core.mjs';
import { draw, options } from '../sea-bench/bench.mjs';

const here = dirname(fileURLToPath(import.meta.url)), project = join(resolve(here, '../..'), 'core/Experiments/CloudPeak/CloudPeak.csproj'), tool = join(dirname(project), 'bin/Release/net8.0/cloud-peak.dll');
const { at, weather, isles } = JSON.parse(readFileSync(join(here, 'known.json'), 'utf8'));
const args = process.argv.slice(2), value = (name, otherwise) => (args.includes(`--${name}`) ? args[args.indexOf(`--${name}`) + 1] : otherwise);
const [part, parts] = value('part', '0/1').split('/').map(Number), only = value('only', '').split(',').filter(Boolean), out = resolve(args[0]);

if (!args.includes('--built')) builtCore(project);
mkdirSync(out, { recursive: true });
const views = Object.entries(isles).flatMap(([isle, own]) => ['8', '1', 'spot'].map((eye) => ({ isle, eye, name: `${isle}.${eye}`, hour: own[eye] ?? own.hour, weather: own.weather ?? weather })));
for (const v of views.filter((o) => !only.length || only.includes(o.isle) || only.includes(o.name)).filter((_, i) => i % parts === part)) {
  const folder = join(here, `build/known-${process.pid}`), began = Date.now();
  try {
    execFileSync(dotnet(), [tool, 'known', folder, v.isle, value('seed', '416'), v.eye, ...at.map(String)]);
    const made = Date.now(), said = JSON.parse(readFileSync(join(folder, 'land.json'), 'utf8'));
    draw(options(['--land', folder, '--out', join(out, `${v.name}.png`), '--hour', String(v.hour), '--weather', v.weather, '--fov', String(said.fov), '--fine', '1', '--size', value('size', '960x540'), '--frames', value('frames', '16'), '--foam', 'held', '--world', '2400']));
    console.log(`${v.name}: land ${((made - began) / 1000).toFixed(0)} s, picture ${((Date.now() - made) / 1000).toFixed(0)} s, ${said.triangles} triangles`);
  } finally {
    rmSync(folder, { recursive: true, force: true });
  }
}
