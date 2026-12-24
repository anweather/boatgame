// The ring of rock with one gap (brief 440) under the game's own sky and sea: node tools/peak-bench/ring.mjs <folder> [--only a.half.day,b.8] [--part 0/3] [--size 1600x900] [--frames 16] [--built]. The land is core/Experiments/CloudPeak/RingDrawn.cs's: the game's own ground and rock. Within the ring the sea is given the wind that is left there (RingWind), the falls the wind outside.
import { execFileSync } from 'node:child_process';
import { mkdirSync, readFileSync, rmSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { build as builtCore, dotnet } from '../lib/core.mjs';
import { draw, options } from '../sea-bench/bench.mjs';

const here = dirname(fileURLToPath(import.meta.url)), project = join(resolve(here, '../..'), 'core/Experiments/CloudPeak/CloudPeak.csproj'), tool = join(dirname(project), 'bin/Release/net8.0/cloud-peak.dll');
const { at, seeds, lights, inside, within, eyes } = JSON.parse(readFileSync(join(here, 'ring.json'), 'utf8'));
const args = process.argv.slice(2), value = (name, otherwise) => (args.includes(`--${name}`) ? args[args.indexOf(`--${name}`) + 1] : otherwise);
const [part, parts] = value('part', '0/1').split('/').map(Number), only = value('only', '').split(',').filter(Boolean), out = resolve(args[0]);

if (!args.includes('--built')) builtCore(project);
mkdirSync(out, { recursive: true });
const windOf = (weather) => /wind=([\d.]+)/.exec(weather)[1];
const views = Object.entries(seeds).flatMap(([isle, own]) => eyes.flatMap((eye) => Object.entries(lights).map(([light, l]) => ({ ...own, ...l, eye, outside: windOf(l.weather), ...(within.includes(eye) && { weather: inside[light] }), name: `${isle}.${eye}.${light}` }))));
for (const v of views.filter((o) => !only.length || only.some((w) => o.name === w || o.name.startsWith(`${w}.`))).filter((_, i) => i % parts === part)) {
  const folder = join(here, `build/ring-${process.pid}`), began = Date.now();
  try {
    execFileSync(dotnet(), [tool, 'ring-land', folder, String(v.seed), String(v.from), v.eye, ...at.map(String), v.outside]);
    const made = Date.now(), said = JSON.parse(readFileSync(join(folder, 'land.json'), 'utf8'));
    draw({ landShades: true, ...options(['--land', folder, '--out', join(out, `${v.name}.png`), '--hour', String(v.hour), '--weather', v.weather, '--fov', String(said.fov), '--fine', '1', '--size', value('size', '1600x900'), '--frames', value('frames', '16'), '--foam', 'held', '--world', '2400']) });
    console.log(`${v.name}: land ${((made - began) / 1000).toFixed(0)} s, picture ${((Date.now() - made) / 1000).toFixed(0)} s, ${said.triangles / 3} triangles`);
  } finally {
    rmSync(folder, { recursive: true, force: true });
  }
}
