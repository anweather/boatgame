// The views of under-views.txt drawn by the sea bench, today's water (before) and the clear one (after), several at once (the first alone, so the shaders are compiled once), and laid together on sheets: node tools/sea-bench/under-views.mjs <folder> [--only up-2,raft] [--which before,after] [--size 640x360] [--fine 1] [--at-once 4] [--across 3] [-- more of bench.mjs's own options].
import { execFile, execFileSync } from 'node:child_process';
import { existsSync, mkdirSync, readFileSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';

const here = dirname(fileURLToPath(import.meta.url));
const fair = 'humidity=0.3,wind=1.6';
export const lights = {
  noon: ['--hour', '12', '--weather', fair],
  morn: ['--hour', '9.5', '--weather', fair],
  low: ['--hour', '17.2', '--weather', fair],
  moon: ['--hour', '22', '--month', '0.03', '--weather', fair],
  wind: ['--hour', '12', '--weather', 'humidity=0.4,wind=4'],
  grey: ['--hour', '11', '--weather', 'humidity=0.9,overcast=1,mid=0.8,wind=2'],
};
export const whiches = { before: ['--looks', 'none', '--clear', '0'], after: ['--looks', 'none', '--clear', '1', '--set', '_BeachLook=1'] };

export function viewsOf(text) {
  return text.split('\n').filter((l) => l.trim() && !l.startsWith('#')).map((l) => {
    const [name, beach, inland, along, depth, way, pitch, fov, light, ...more] = l.trim().split(/\s+/);
    return { name, beach, inland, along, depth, way, pitch, fov, light, more: more.join(' ') === '-' ? [] : more };
  });
}

export function argsOf(v, which, out) {
  const toward = { sun: v.light === 'moon' ? 'moon' : 'sun', away: 'sun+180' }[v.way];
  const place = v.beach === '-' ? ['--yaw', toward ?? v.way] : ['--beach', v.beach, '--inland', v.inland, '--along', v.along, ...(toward ? ['--yaw', toward] : ['--face', v.way])];
  return ['draw', ...place, '--depth', v.depth, '--pitch', v.pitch, '--fov', v.fov, ...lights[v.light], '--foam', 'held', ...whiches[which], ...v.more, '--out', out];
}

export async function allAtOnce(jobs, most, begin) {
  const left = [...jobs], failed = [];
  const next = async () => {
    while (left.length) {
      const job = left.shift();
      if (!(await begin(job))) failed.push(job);
    }
  };
  await Promise.all(Array.from({ length: most }, next));
  return failed;
}

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  const all = process.argv.slice(2), cut = all.indexOf('--'), own = cut < 0 ? all : all.slice(0, cut), more = cut < 0 ? [] : all.slice(cut + 1);
  const value = (n, otherwise) => (own.includes(`--${n}`) ? own[own.indexOf(`--${n}`) + 1] : otherwise);
  const folder = resolve(own[0]), only = value('only')?.split(','), which = value('which', 'after').split(','), atOnce = Number(value('at-once', '4'));
  mkdirSync(folder, { recursive: true });
  const views = viewsOf(readFileSync(join(here, 'under-views.txt'), 'utf8')).filter((v) => !only || only.includes(v.name));
  const jobs = views.flatMap((v) => which.map((w) => ({ name: `${v.name}-${w}`, args: argsOf(v, w, join(folder, `${v.name}-${w}.png`)) })));
  const begin = ({ name, args }) => new Promise((done) => execFile(process.execPath, [join(here, 'bench.mjs'), ...args, '--size', value('size', '640x360'), '--fine', value('fine', '1'), ...more], { maxBuffer: 1 << 26, env: { ...process.env, LP_NUM_THREADS: '1' } }, (e, out, err) => {
    console.log(e ? `${name}: ${err}` : `${name} ${/in ([\d.]+ s)/.exec(out)[1]}`);
    done(!e);
  }));
  const failed = await allAtOnce(jobs.slice(0, 1), 1, begin);
  if (!failed.length) failed.push(...await allAtOnce(jobs.slice(1), atOnce, begin));
  const drawn = jobs.map((j) => join(folder, `${j.name}.png`)).filter(existsSync);
  if (drawn.length) execFileSync('python3', [join(here, 'under-sheet.py'), join(folder, value('sheet', 'sheet.jpg')), value('across', which.length > 1 ? '2' : '3'), ...drawn], { stdio: 'inherit' });
  process.exit(failed.length ? 1 : 0);
}
