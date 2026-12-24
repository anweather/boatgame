// An island's cliffs drawn by the sea bench (#1660): `node core/Experiments/E1660Flows/pictures.mjs <out> <seed:key> [--eyes far,mid,near,foot] [--hours 12.4,17.6] [--fine] [--dll <e1660flows.dll>] [--words "..."]` lays it once an eye and draws each at each hour, one process alone first.
import { execFile } from 'node:child_process';
import { mkdirSync, readFileSync, rmSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { promisify } from 'node:util';

const here = dirname(fileURLToPath(import.meta.url)), root = resolve(here, '../../..'), run = promisify(execFile), most = { cwd: root, maxBuffer: 1 << 26 };
const [out, isle, ...args] = process.argv.slice(2), value = (name, or) => (args.includes(name) ? args[args.indexOf(name) + 1] : or), fine = args.includes('--fine');
const eyes = value('--eyes', 'far,mid,near,foot'), folder = resolve(out), laid = join(folder, 'laid'), jobs = eyes.split(',').flatMap((e) => value('--hours', '12.4').split(',').map((hour) => [e, hour]));
const fov = { far: '16', mid: '34', near: '70', foot: '70', close: '70', beside: '70', sixty: '70', four: '22' };
mkdirSync(laid, { recursive: true });
console.log((await run('dotnet', [value('--dll', join(here, 'bin/Release/net8.0/e1660flows.dll')), 'lay', isle, laid, eyes, ...value('--words', '').split(' ').filter(Boolean)], most)).stdout.trim());
const draw = async ([name, hour]) => {
  const png = join(folder, `${name}-${hour}.png`);
  await run('node', ['tools/sea-bench/bench.mjs', 'draw', '--land', join(laid, name), '--out', png, '--fov', fov[name] ?? '34', '--hour', hour, '--weather', 'humidity=0.35,wind=2', '--foam', 'held', '--still', '200', '--set', `_SeaChalkMilk=${readFileSync(join(laid, name, 'milk.txt'), 'utf8')}`, '--size', fine ? '1600x900' : '960x540', '--fine', fine ? '2' : '1', '--frames', fine ? '40' : '12'], most);
  console.log(png);
};
await draw(jobs.shift());
await Promise.all([0, 1, 2].map(async () => {
  for (let job = jobs.shift(); job; job = jobs.shift()) await draw(job);
}));
rmSync(laid, { recursive: true, force: true });
