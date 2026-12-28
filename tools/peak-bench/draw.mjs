// The mountain drawn without Unity (brief 312, 346): node tools/peak-bench/draw.mjs <folder> [--only a,b] [--part 0/3] [--size 960x540] [--frames 24] [--today] draws views.json's views by the sea bench with the game's own clouds before land; --today draws what the game drew before them: every cloud behind all land, no lid, no belt.
import { execFileSync } from 'node:child_process';
import { existsSync, mkdirSync, readFileSync, rmSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { build as builtCore, dotnet } from '../lib/core.mjs';
import { draw, options } from '../sea-bench/bench.mjs';

const here = dirname(fileURLToPath(import.meta.url)), root = resolve(here, '../..'), side = 192;
const project = join(root, 'core/Experiments/CloudPeak/CloudPeak.csproj'), tool = join(dirname(project), 'bin/Release/net8.0/cloud-peak.dll');
const { at, wind, views } = JSON.parse(readFileSync(join(here, 'views.json'), 'utf8'));

export function drawnView(name, { out = join(here, 'out'), size = '960x540', frames = 24, today = false, turning, counting, after } = {}) {
  const v = views.find((o) => o.name === name) ?? views.find((o) => o.name.startsWith(`${name}.`)) ?? (/^climb-/.test(name) && { ...views.find((o) => o.name === 'grey.noon'), name, eye: name });
  if (!v) throw new Error(`no view ${name}`);
  mkdirSync(out, { recursive: true });
  const land = join(here, 'build', `land-${v.eye}-${process.pid}`), blows = v.blows ?? 7, humidity = Number(/humidity=([\d.]+)/.exec(v.weather)[1]);
  try {
    execFileSync(dotnet(), [tool, 'land', land, v.eye], { stdio: 'ignore' });
    const eye = JSON.parse(readFileSync(join(land, 'land.json'), 'utf8')), ground = join(land, 'mountain-ground.f32');
    const view = options(['--land', land, '--out', join(out, `${v.name}${today ? '.today' : ''}.png`), '--hour', String(v.hour), '--weather', v.weather, '--fov', String(v.fov ?? 60), '--size', size, '--frames', String(frames), '--foam', 'held', '--world', String(v.world ?? 2400)]);
    const told = JSON.parse(execFileSync(dotnet(), [tool, 'clouds', ground, ...[...at, humidity, wind[0] * blows, wind[1] * blows, eye.x, eye.z].map(String)], { encoding: 'utf8' }));
    if (!today) view.mountain = { globals: { ...told, ...v.told }, ground, side, turning, counting, after };
    view.today = today;
    const r = draw(view);
    console.log(`${v.name}: ${r.seconds.all.toFixed(0)} s (sky ${r.seconds.sky.toFixed(0)}, sea ${r.seconds.sea.toFixed(0)})`);
  } finally {
    if (existsSync(land)) rmSync(land, { recursive: true, force: true });
  }
}

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  const args = process.argv.slice(2), value = (name, otherwise) => (args.includes(`--${name}`) ? args[args.indexOf(`--${name}`) + 1] : otherwise);
  if (!args.includes('--built')) builtCore(project);
  const [part, parts] = value('part', '0/1').split('/').map(Number), only = value('only', '').split(',').filter(Boolean);
  const mine = views.filter((v) => !only.length || only.some((o) => v.name === o || v.name.startsWith(`${o}.`))).filter((_, i) => i % parts === part);
  for (const v of mine) drawnView(v.name, { out: resolve(args[0]), size: value('size', '960x540'), frames: value('frames', '24'), today: args.includes('--today') });
}
