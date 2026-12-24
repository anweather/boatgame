// The islands of spires (brief 406) seen from the sea and from their landing, under the game's own sky, sea and clouds before land: node tools/peak-bench/spires.mjs <folder> [--only great.25.noon,small] [--part 0/3] [--size 960x540] [--frames 24] [--seed 7] [--size-of-land great]. The land is core/Experiments/CloudPeak/SpiresDrawn.cs's: the game's own ground and rock.
import { execFileSync } from 'node:child_process';
import { mkdirSync, readFileSync, rmSync, writeFileSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { build as builtCore, dotnet } from '../lib/core.mjs';
import { draw, options } from '../sea-bench/bench.mjs';

const here = dirname(fileURLToPath(import.meta.url)), root = resolve(here, '../..'), project = join(root, 'core/Experiments/CloudPeak/CloudPeak.csproj'), tool = join(dirname(project), 'bin/Release/net8.0/cloud-peak.dll');
const { sizes, lights, eyes, at, wind } = JSON.parse(readFileSync(join(here, 'spires.json'), 'utf8'));

export const views = () => Object.entries(sizes).flatMap(([size, own]) => Object.entries(eyes).flatMap(([eye, e]) => Object.entries(lights).map(([light, l]) => ({ ...e, ...own[eye], ...l, land: size, seed: own.seed, reach: own.reach, name: `${size}.${eye}.${light}` }))));

export function drawn(v, { out, size, frames }) {
  mkdirSync(out, { recursive: true });
  const folder = join(here, `build/spires-${process.pid}`), ground = `${folder}.f32`, clouded = v.land === 'great';
  try {
    execFileSync(dotnet(), [tool, 'spires-land', folder, v.land, String(v.seed), ...at.map(String), ...(v.stands ? ['0', String(v.stands), '0'] : v.landing ? ['0', '-1', '0'] : [String(v.km + v.reach), '-1', String(v.from ?? 0)]), ...(v.hour > 19 ? ['night'] : [])]);
    const said = JSON.parse(readFileSync(join(folder, 'land.json'), 'utf8'));
    writeFileSync(join(folder, 'land.json'), JSON.stringify({ ...said, pitch: said.pitch ?? v.pitch }));
    const view = options(['--land', folder, '--out', join(out, `${v.name}.png`), '--hour', String(v.hour), '--weather', v.weather, '--fov', String(v.fov), '--fine', '1', '--size', size, '--frames', String(frames), '--foam', 'held', '--world', '2400']);
    if (clouded) {
      const humidity = /humidity=([\d.]+)/.exec(v.weather)[1];
      view.mountain = { globals: JSON.parse(execFileSync(dotnet(), [tool, 'spires-clouds', ground, v.land, String(v.seed), ...at.map(String), humidity, String(wind[0] * 7), String(wind[1] * 7), String(said.x), String(said.z)], { encoding: 'utf8' })), ground, side: 192 };
    }
    const r = draw(view);
    console.log(`${v.name}: ${r.seconds.all.toFixed(0)} s, ${said.triangles} triangles`);
  } finally {
    rmSync(folder, { recursive: true, force: true });
    rmSync(ground, { force: true });
  }
}

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  const args = process.argv.slice(2), value = (name, otherwise) => (args.includes(`--${name}`) ? args[args.indexOf(`--${name}`) + 1] : otherwise);
  if (!args.includes('--built')) builtCore(project);
  const [part, parts] = value('part', '0/1').split('/').map(Number), only = value('only', '').split(',').filter(Boolean);
  const mine = views().filter((v) => !only.length || only.some((o) => v.name === o || v.name.startsWith(`${o}.`))).filter((_, i) => i % parts === part);
  for (const v of mine) drawn(v, { out: resolve(args[0]), size: value('size', '960x540'), frames: value('frames', '24') });
}
