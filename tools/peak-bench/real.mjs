// The mountain the game itself holds (its slopes, its rock, its town), seen from a raft under the game's own clouds before land (brief 379): node tools/peak-bench/real.mjs <folder> [--only sea-8.noon,sea-2] [--part 0/3] [--size 1600x900] [--frames 24]; --only market.noon a place in the town: the mountain, the cloud and the weather by the sea bench, laid behind the town by the kit bench (--town: that half alone). The rock and the town are the kit bench's scene of the place, joined to the slopes by core/Experiments/CloudPeak/RealPeak.cs; both are made at the start and kept in build/real (--built: draw what is kept there, for several side by side).
import { execFile, execFileSync } from 'node:child_process';
import { existsSync, mkdirSync, readFileSync, rmSync, writeFileSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { promisify } from 'node:util';
import { build as builtCore, dotnet } from '../lib/core.mjs';
import { draw, lowHaze, options } from '../sea-bench/bench.mjs';

const here = dirname(fileURLToPath(import.meta.url)), root = resolve(here, '../..'), side = 192, kept = join(here, 'build/real');
const project = join(root, 'core/Experiments/CloudPeak/CloudPeak.csproj'), tool = join(dirname(project), 'bin/Release/net8.0/cloud-peak.dll');
const { place, at, axis, corner, wind, lights, days, two, eyes, stands, fromHome, home } = JSON.parse(readFileSync(join(here, 'real.json'), 'utf8'));

export const views = () => Object.entries(eyes).flatMap(([eye, e]) => Object.entries(lights).map(([light, l]) => ({ ...e, ...l, name: `${eye}.${light}` })));

export const rarer = () => Object.entries(days).map(([day, d]) => ({ ...eyes['sea-8'], ...d, name: `rare.${day}` })).concat(Object.entries(two).map(([name, v]) => ({ ...v, name: `two.${name}` })));

export function stoodAt({ km, from, eye = 2.5 }) {
  const a = (from * Math.PI) / 180;
  return { x: at[0] + axis[0] + Math.sin(a) * km * 1000, z: at[1] + axis[1] + Math.cos(a) * km * 1000, eye, yaw: (from + 180) % 360 };
}

export function stoodIn({ eye, at: to }) {
  const [x, up, z] = eye.map((v, i) => v - corner[i]), d = to.map((v, i) => v - eye[i]);
  return { x: at[0] + x, z: at[1] + z, eye: up, yaw: ((Math.atan2(d[0], d[2]) * 180) / Math.PI + 360) % 360, pitch: (Math.atan2(d[1], Math.hypot(d[0], d[2])) * 180) / Math.PI };
}

export function townBefore(name, v, { out, size, fine = '2' }) {
  const behind = join(out, `${name}.behind.png`), words = Object.entries(v.light).flatMap(([k, said]) => [`--${k}`, String(said)]);
  execFileSync(process.execPath, [join(root, 'tools/kit-bench/bench.mjs'), 'scene', place, name, out, '--eye', v.eye.join(','), '--at', v.at.join(','), '--fov', String(v.fov), '--size', size, '--fine', fine, '--hour', String(v.hour), '--reach', '400', '--sun', v.sun, '--behind', behind, ...words, ...(v.words ?? [])],
    { stdio: 'inherit', env: { ...process.env, BENCH_ROCK_OVER: String(v.over ?? -70) } });
}

const run = promisify(execFile);

export async function landMade(ashore = true) {
  builtCore(project);
  rmSync(kept, { recursive: true, force: true });
  const meshes = join(root, 'tools/kit-bench/Meshes'), into = join(here, 'build/kitmeshes'), scene = join(kept, 'scene');
  execFileSync(dotnet(), ['build', meshes, '-c', 'Release', '-o', into], { stdio: 'ignore' });
  mkdirSync(scene, { recursive: true });
  execFileSync(dotnet(), [join(into, 'kitmeshes.dll'), scene, `scene:${place}`, 'eye=61.6,28.3,68.6', 'at=112,11,92', 'reach=3000', 'whole=0', 'plain=3000', 'hour=12'], { stdio: 'ignore' });
  const lands = [['land', at], ['bare', at, '-1'], ['lit', at, String(two['lamps-at-night'].lit)], ...(ashore ? Object.entries(home).map(([name, { star = 0 }]) => [name, fromHome.at, String(star)]) : [])];
  await Promise.all(lands.map(([name, where, star = '0']) => run(dotnet(), [tool, 'real', join(kept, name), scene, ...where.map(String), star])));
}

export function drawn(v, { out, size, frames }) {
  mkdirSync(out, { recursive: true });
  const far = v.ashore, stands_ = far ? fromHome.at : at, stood = far ? { x: 455.7, z: 372.2 } : v.at ? stoodIn(v) : stoodAt(v), blows = v.blows ?? 7, humidity = Number(/humidity=([\d.]+)/.exec(v.weather)[1]), ground = join(kept, `ground-${process.pid}.f32`), land = join(kept, `land-${process.pid}`);
  try {
    execFileSync('cp', ['-rl', join(kept, far ? v.name : v.at && !v.whole ? 'bare' : v.lit ? 'lit' : 'land'), land]);
    const said = JSON.parse(readFileSync(join(land, 'land.json'), 'utf8'));
    rmSync(join(land, 'land.json'));
    writeFileSync(join(land, 'land.json'), JSON.stringify({ ...said, pitch: v.pitch, ...stood }));
    const view = options(['--land', land, '--out', join(out, `${v.name}.png`), '--hour', String(v.hour), '--weather', v.weather, '--fov', String(v.fov), '--fine', String(v.fine ?? 1), '--size', size, '--frames', String(frames), '--foam', 'held', '--world', String(v.world ?? 2400), ...(v.month === undefined ? [] : ['--month', String(v.month)]), ...(far ? ['--beach', 'home', '--seed', String(fromHome.world), '--pitch', String(v.pitch)] : [])]);
    const told = JSON.parse(execFileSync(dotnet(), [tool, 'real-clouds', ground, ...[...stands_, humidity, wind[0] * blows, wind[1] * blows, stood.x, stood.z].map(String)], { encoding: 'utf8' }));
    if (lowHaze) told._MountainDay[1] = 1;
    if (far) view.facing = String(fromHome.bearing);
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
  const only = value('only', '').split(',').filter(Boolean);
  if (!args.includes('--built') || !existsSync(join(kept, 'land'))) await landMade(!only.length || only.some((o) => o.startsWith('home')));
  const [part, parts] = value('part', '0/1').split('/').map(Number);
  const mine = views().filter((v) => !only.length || only.some((o) => v.name === o || v.name.startsWith(`${o}.`))).filter((_, i) => i % parts === part);
  const size = value('size', '1600x900'), frames = value('frames', '24'), out = resolve(args[0]);
  for (const [name, v] of Object.entries(stands).filter(([n]) => only.some((o) => n === o || n.startsWith(`${o}.`)))) {
    if (!args.includes('--town')) drawn({ ...v, name: `${name}.behind` }, { out, size, frames });
    townBefore(name, v, { out, size });
  }
  for (const [name, v] of Object.entries(home).filter(([n]) => only.some((o) => n === o || n.startsWith(`${o}.`)))) drawn({ ...v, name, ashore: true }, { out, size, frames });
  for (const v of rarer().filter((r) => only.some((o) => r.name === o || r.name.startsWith(`${o}.`)))) mine.push(v);
  for (const v of mine) drawn(v, { out, size, frames });
}
