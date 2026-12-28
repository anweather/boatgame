// A sleeping hill drawn without Unity (brief 407): node tools/hill-bench/draw.mjs <folder> [--only great-sea8-200.noon] [--part 0/3] [--size 960x540] [--built] draws views.json's views by the sea bench: the game's own sea, sky, clouds and air with the hill in them, its ground shaded by the bench's stand-in.
import { execFileSync } from 'node:child_process';
import { mkdirSync, readFileSync, rmSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { build as builtCore, dotnet } from '../lib/core.mjs';
import { draw, options } from '../sea-bench/bench.mjs';

const here = dirname(fileURLToPath(import.meta.url)), root = resolve(here, '../..'), args = process.argv.slice(2), out = resolve(args[0]);
const value = (name, otherwise) => (args.includes(`--${name}`) ? args[args.indexOf(`--${name}`) + 1] : otherwise);
const project = join(root, 'core/Experiments/SleepingHill/SleepingHill.csproj'), tool = process.env.HILL_TOOL ?? join(dirname(project), 'bin/Release/net8.0/sleeping-hill.dll');
if (!args.includes('--built')) builtCore(project);
mkdirSync(out, { recursive: true });
const { lights, views } = JSON.parse(readFileSync(join(here, 'views.json'), 'utf8')), only = value('only', '').split(',').filter(Boolean), [part, parts] = value('part', '0/1').split('/').map(Number);
const all = views.flatMap((v) => v.lights.map((l) => ({ ...v, light: l, name: `${v.eye}${v.cloth !== undefined ? '-cloth' : ''}.${l}` })));
for (const v of all.filter((x) => !only.length || only.some((o) => x.name === o || x.name.startsWith(`${o}.`))).filter((_, i) => i % parts === part)) {
  const land = join(here, 'build', `land-${v.eye}-${process.pid}`), { hour, weather, world = 2400 } = lights[v.light];
  execFileSync(dotnet(), [tool, 'land', land, v.eye, String(v.seed ?? 1)], { stdio: ['ignore', 'ignore', 'inherit'] });
  if (v.cloth !== undefined) execFileSync(dotnet(), [tool, 'cloth', land, v.eye.split('-')[0], String(v.seed ?? 1), String(v.cloth), '4'], { stdio: ['ignore', 'ignore', 'inherit'] });
  try {
    const r = draw(options(['--land', land, '--out', join(out, `${v.name}.png`), '--hour', String(hour), '--weather', weather, '--fov', String(v.fov ?? 60), '--size', value('size', '960x540'), '--frames', value('frames', '24'), '--foam', 'held', '--world', String(world)]));
    console.log(`${v.name}: ${r.seconds.all.toFixed(0)} s`);
  } finally {
    rmSync(land, { recursive: true, force: true });
  }
}
