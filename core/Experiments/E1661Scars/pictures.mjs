// Pictures of an island's broken cliffs through the sea bench (#1661): `node core/Experiments/E1661Scars/pictures.mjs <out> <seed:key> <name:ex,ey,ez,ax,ay,az/...> [--hours 12.4,17.4] [--fov 55] [--fine]` lays the island once an eye (e1661scars land) and draws each at each hour, three at once.
import { execFile } from 'node:child_process';
import { mkdirSync, rmSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { promisify } from 'node:util';

const here = dirname(fileURLToPath(import.meta.url)), root = resolve(here, '../../..'), run = promisify(execFile), most = { cwd: root, env: { ...process.env, PATH: `/opt/dotnet:${process.env.PATH}` }, maxBuffer: 1 << 26 };
const [out, isle, eyes, ...args] = process.argv.slice(2), value = (name, or) => (args.includes(name) ? args[args.indexOf(name) + 1] : or), fine = args.includes('--fine');
const folder = resolve(out), laid = join(folder, 'laid'), jobs = eyes.split('/').flatMap((e) => value('--hours', '12.4').split(',').map((hour) => [e.split(':')[0], hour]));
mkdirSync(laid, { recursive: true });
console.log((await run('dotnet', [join(here, 'bin/Release/net8.0/e1661scars.dll'), 'land', 'unity/Assets/StreamingAssets/Cliffs', isle, laid, eyes], most)).stdout.trim());
const draw = async ([name, hour]) => {
  const png = join(folder, `${name}-${hour}.png`);
  await run('node', ['tools/sea-bench/bench.mjs', 'draw', '--land', join(laid, name), '--out', png, '--fov', name.startsWith('far') ? '22' : value('--fov', '58'), '--hour', hour, '--weather', 'humidity=0.35,wind=2', '--foam', 'held', '--still', '200', '--size', fine ? '1600x900' : '960x540', '--fine', fine ? '2' : '1', '--frames', fine ? '40' : '12'], most);
  console.log(png);
};
await draw(jobs.shift());
await Promise.all([0, 1, 2].map(async () => {
  for (let job = jobs.shift(); job; job = jobs.shift()) await draw(job);
}));
rmSync(laid, { recursive: true, force: true });
