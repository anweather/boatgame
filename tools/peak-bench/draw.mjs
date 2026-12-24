// The mountain drawn without Unity (brief 312): node tools/peak-bench/draw.mjs <folder> [--only a,b] [--part 0/3] [--size 960x540] [--plain] draws views.json's views by the sea bench, over the game's own sky with the mountain's clouds in it (patched.mjs); --plain leaves the lid, the belt and the banner out.
import { execFileSync } from 'node:child_process';
import { existsSync, mkdirSync, readFileSync, rmSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { build as builtCore, dotnet } from '../lib/core.mjs';
import { patched } from './patched.mjs';

const here = dirname(fileURLToPath(import.meta.url)), root = resolve(here, '../..'), args = process.argv.slice(2), out = resolve(args[0]);
const value = (name, otherwise) => (args.includes(`--${name}`) ? args[args.indexOf(`--${name}`) + 1] : otherwise);
const { key, shaders } = patched();
process.env.SKY_BENCH_SHADERS = shaders;
process.env.SEA_BENCH_BUILD = join(here, 'build', `sea-${key}`);
const { draw, options } = await import('../sea-bench/bench.mjs');
const project = join(root, 'core/Experiments/CloudPeak/CloudPeak.csproj'), tool = join(dirname(project), 'bin/Release/net8.0/cloud-peak.dll');
if (!args.includes('--built')) builtCore(project);
mkdirSync(out, { recursive: true });
const [part, parts] = value('part', '0/1').split('/').map(Number), only = value('only', '').split(',').filter(Boolean);
const { at, wind, views } = JSON.parse(readFileSync(join(here, 'views.json'), 'utf8'));
const mine = views.filter((v) => !only.length || only.some((o) => v.name === o || v.name.startsWith(`${o}.`))).filter((_, i) => i % parts === part);
for (const v of mine) {
  const land = join(here, 'build', `land-${v.eye}-${process.pid}`), plain = args.includes('--plain');
  execFileSync(dotnet(), [tool, 'land', land, v.eye], { stdio: 'ignore' });
  const [belt, banner, lid, mist] = v.clouds ?? [1, 0, 1, 0];
  const sets = [`_PeakAt=${at[0]},${at[1]},1,${plain ? 0 : belt}`, `_PeakWind=${wind[0]},${wind[1]},${plain ? 0 : banner},${plain ? 0 : lid}`, `_PeakMist=1180,1480,${v.mistTo ?? 1960},${plain ? 0 : mist}`];
  const asked = ['--land', land, '--out', join(out, `${v.name}${plain ? '-plain' : ''}.png`), '--hour', String(v.hour), '--weather', v.weather, '--fov', String(v.fov ?? 60), '--size', value('size', '960x540'), '--frames', value('frames', '24'), '--foam', 'held', '--world', String(v.world ?? 2400), ...sets.flatMap((s) => ['--set', s])];
  try {
    const r = draw(options(asked));
    console.log(`${v.name}: ${r.seconds.all.toFixed(0)} s (sky ${r.seconds.sky.toFixed(0)}, sea ${r.seconds.sea.toFixed(0)})`);
  } finally {
    if (existsSync(land)) rmSync(land, { recursive: true, force: true });
  }
}
