// Haze that lies low beside haze that does not (#1746): node tools/peak-bench/low-haze.mjs <folder> [--only peak-25,door-5.noon.hazy] [--at-once 3] [--size 1600x900] [--frames 24] draws low-haze.json's views twice, <view>.old.png and <view>.new.png: the great mountain (real.mjs drew it once before, so its land is kept), the table mountain (HILL_TOOL names the sleeping hills' own tool, as in the hill bench; left out without it), the Evening Door by E1625 (built before) and home by its far shape, at three hours in two airs; and the sea from the city above the clouds.
import { execFile, execFileSync } from 'node:child_process';
import { existsSync, mkdirSync, readFileSync, writeFileSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { promisify } from 'node:util';
import { dotnet } from '../lib/core.mjs';
import { draw, lowHaze, options } from '../sea-bench/bench.mjs';
import { drawn as drawnPeak } from './real.mjs';

const here = dirname(fileURLToPath(import.meta.url)), root = resolve(here, '../..'), lands = join(here, 'build/low-haze'), run = promisify(execFile);
const { lights, airs, views } = JSON.parse(readFileSync(join(here, 'low-haze.json'), 'utf8'));
const args = process.argv.slice(2), value = (name, otherwise) => (args.includes(`--${name}`) ? args[args.indexOf(`--${name}`) + 1] : otherwise);
const out = resolve(args[0]), size = value('size', '1600x900'), frames = value('frames', '24');

export const all = () => Object.entries(views).flatMap(([view, v]) => Object.entries(lights).flatMap(([light, hour]) => Object.entries(airs).map(([air, weather]) => ({ ...v, view, hour, weather, name: `${view}.${light}.${air}` }))));

function landOf(view, v) {
  const land = join(lands, view), told = join(land, 'land.json');
  if (existsSync(told)) return land;
  mkdirSync(land, { recursive: true });
  if (v.door) execFileSync(dotnet(), [join(root, 'core/Experiments/E1625/bin/Release/net8.0/e1625.dll'), 'land', 'door', land, String(-1000 * v.door), '2.6', '-20', '0', '60', '0', ''], { stdio: 'ignore' });
  else execFileSync(dotnet(), [process.env.HILL_TOOL, 'land', land, v.hill.eye, '1'], { stdio: 'ignore' });
  const said = JSON.parse(readFileSync(told, 'utf8')), off = v.hill && (v.hill.km * 1000) / Math.hypot(said.x, said.z);
  writeFileSync(told, JSON.stringify({ ...said, pitch: v.pitch ?? v.hill.pitch, ...(off && { x: said.x * off, z: said.z * off }) }));
  return land;
}

function one(v) {
  const file = join(out, `${v.name}.${lowHaze ? 'new' : 'old'}.png`);
  if (v.peak) return drawnPeak({ ...v.peak, hour: v.hour, weather: v.weather, fov: v.fov, fine: 2, name: `${v.name}.${lowHaze ? 'new' : 'old'}` }, { out, size, frames });
  const from = v.home && { x: 455.7 - Math.sin((81 * Math.PI) / 180) * (v.home * 1000 - 300), z: 372.2 - Math.cos((81 * Math.PI) / 180) * (v.home * 1000 - 300) };
  const stands = v.home ? ['--isles', 'home', '--x', String(from.x), '--z', String(from.z), '--eye', '2.6', '--yaw', '81', '--pitch', String(v.pitch)] : ['--land', landOf(v.view, v)];
  const r = draw(options([...stands, '--out', file, '--hour', String(v.hour), '--weather', v.weather, '--fov', String(v.fov), '--size', size, '--fine', '2', '--frames', frames, '--foam', 'held']));
  console.log(`${v.name}: ${r.seconds.all.toFixed(0)} s`);
}

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  const only = value('only', '').split(',').filter(Boolean), mine = all().filter((v) => (!v.hill || process.env.HILL_TOOL) && (!only.length || only.some((o) => v.name === o || v.name.startsWith(`${o}.`) || v.name === `${o}`)));
  mkdirSync(out, { recursive: true });
  if (args.includes('--one')) one(mine[0]);
  else {
    for (const [view, v] of Object.entries(views)) if ((v.door || v.hill) && mine.some((m) => m.view === view)) landOf(view, v);
    await Promise.all(Array.from({ length: Number(value('at-once', '3')) }, async () => {
      for (let v = mine.shift(); v; v = mine.shift())
        for (const how of [[], ['--low-haze']]) {
          if (existsSync(join(out, `${v.name}.${how.length ? 'new' : 'old'}.png`)) && !args.includes('--again')) continue;
          const { stdout } = await run(process.execPath, ['--no-warnings', fileURLToPath(import.meta.url), out, '--one', '--only', v.name, '--size', size, '--frames', frames, ...how], { maxBuffer: 1 << 26 }).catch((e) => ({ stdout: `${v.name}: ${String(e.stderr || e.message).slice(0, 900)}\n` }));
          process.stdout.write(stdout);
        }
    }));
  }
}
