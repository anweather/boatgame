// The mountain the game itself holds (its slopes, its rock, its town), seen from a raft under the game's own clouds before land (brief 379): node tools/peak-bench/real.mjs <folder> [--only sea-8.noon,sea-2] [--part 0/3] [--size 1600x900] [--frames 24]. The rock and the town are the kit bench's scene of the place, joined to the slopes by core/Experiments/CloudPeak/RealPeak.cs; both are made once and kept in build/real until the code changes.
import { execFileSync } from 'node:child_process';
import { existsSync, mkdirSync, readFileSync, rmSync, writeFileSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { build as builtCore, dotnet } from '../lib/core.mjs';
import { draw, options } from '../sea-bench/bench.mjs';

const here = dirname(fileURLToPath(import.meta.url)), root = resolve(here, '../..'), side = 192, kept = join(here, 'build/real');
const project = join(root, 'core/Experiments/CloudPeak/CloudPeak.csproj'), tool = join(dirname(project), 'bin/Release/net8.0/cloud-peak.dll');
const { place, at, axis, wind, lights, eyes } = JSON.parse(readFileSync(join(here, 'real.json'), 'utf8'));

export const views = () => Object.entries(eyes).flatMap(([eye, e]) => Object.entries(lights).map(([light, l]) => ({ ...e, ...l, name: `${eye}.${light}` })));

export function stoodAt({ km, from, eye = 2.5 }) {
  const a = (from * Math.PI) / 180;
  return { x: at[0] + axis[0] + Math.sin(a) * km * 1000, z: at[1] + axis[1] + Math.cos(a) * km * 1000, eye, yaw: (from + 180) % 360 };
}

export function landMade() {
  builtCore(project);
  rmSync(kept, { recursive: true, force: true });
  const meshes = join(root, 'tools/kit-bench/Meshes'), into = join(here, 'build/kitmeshes'), scene = join(kept, 'scene');
  execFileSync(dotnet(), ['build', meshes, '-c', 'Release', '-o', into], { stdio: 'ignore' });
  mkdirSync(scene, { recursive: true });
  execFileSync(dotnet(), [join(into, 'kitmeshes.dll'), scene, `scene:${place}`, 'eye=61.6,28.3,68.6', 'at=112,11,92', 'reach=3000', 'whole=0', 'plain=3000', 'hour=12'], { stdio: 'ignore' });
  execFileSync(dotnet(), [tool, 'real', join(kept, 'land'), scene, ...at.map(String)], { stdio: 'inherit' });
}

export function drawn(v, { out, size, frames }) {
  mkdirSync(out, { recursive: true });
  const stood = stoodAt(v), blows = v.blows ?? 7, humidity = Number(/humidity=([\d.]+)/.exec(v.weather)[1]), ground = join(kept, `ground-${process.pid}.f32`), land = join(kept, `land-${process.pid}`);
  try {
    execFileSync('cp', ['-rl', join(kept, 'land'), land]);
    const said = JSON.parse(readFileSync(join(land, 'land.json'), 'utf8'));
    rmSync(join(land, 'land.json'));
    writeFileSync(join(land, 'land.json'), JSON.stringify({ ...said, ...stood, pitch: v.pitch }));
    const view = options(['--land', land, '--out', join(out, `${v.name}.png`), '--hour', String(v.hour), '--weather', v.weather, '--fov', String(v.fov), '--size', size, '--frames', String(frames), '--foam', 'held', '--world', String(v.world ?? 2400), ...(v.month === undefined ? [] : ['--month', String(v.month)])]);
    const told = JSON.parse(execFileSync(dotnet(), [tool, 'real-clouds', ground, ...[...at, humidity, wind[0] * blows, wind[1] * blows, stood.x, stood.z].map(String)], { encoding: 'utf8' }));
    view.mountain = { globals: { ...told, ...v.told }, ground, side };
    const r = draw(view);
    console.log(`${v.name}: ${r.seconds.all.toFixed(0)} s (sky ${r.seconds.sky.toFixed(0)}, sea ${r.seconds.sea.toFixed(0)})`);
  } finally {
    rmSync(land, { recursive: true, force: true });
    rmSync(ground, { force: true });
  }
}

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  const args = process.argv.slice(2), value = (name, otherwise) => (args.includes(`--${name}`) ? args[args.indexOf(`--${name}`) + 1] : otherwise);
  if (!args.includes('--built') || !existsSync(join(kept, 'land'))) landMade();
  const [part, parts] = value('part', '0/1').split('/').map(Number), only = value('only', '').split(',').filter(Boolean);
  const mine = views().filter((v) => !only.length || only.some((o) => v.name === o || v.name.startsWith(`${o}.`))).filter((_, i) => i % parts === part);
  for (const v of mine) drawn(v, { out: resolve(args[0]), size: value('size', '1600x900'), frames: value('frames', '24') });
}
