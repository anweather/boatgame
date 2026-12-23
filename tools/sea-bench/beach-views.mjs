// The beach's views drawn by the sea bench, each of beach-views.txt in each light, with the look off (before) and on (after), several at once (the first alone, so the shaders are compiled once): node tools/sea-bench/beach-views.mjs <folder> [--only a,b] [--light noon,low] [--which before,after] [--size 1280x720] [--fine 1] [--at-once 3] [-- more of bench.mjs's own options].
import { execFile } from 'node:child_process';
import { mkdirSync, readFileSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';

const here = dirname(fileURLToPath(import.meta.url));
export const lights = {
  noon: ['--hour', '11.5', '--weather', 'humidity=0.3,wind=1.6'],
  low: ['--hour', '16.8', '--weather', 'humidity=0.3,wind=1.6'],
  overcast: ['--hour', '11', '--weather', 'humidity=0.9,overcast=1,mid=0.8,wind=2'],
  moon: ['--hour', '22', '--month', '0.03', '--weather', 'humidity=0.3,wind=1.6'],
  wind: ['--hour', '14', '--weather', 'humidity=0.5,overcast=0.3,mid=0.2,wind=3.4'],
};

export function viewsOf(text) {
  return text.split('\n').filter((l) => l.trim() && !l.startsWith('#')).map((l) => {
    const [name, beach, along, inland, up, face, pitch, fov, world, ...shows] = l.trim().split(/\s+/);
    return { name, beach, along, inland, up, face, pitch, fov, world, shows: shows.join(' ') };
  });
}

export function argsOf(v, light, which, out) {
  return ['draw', '--beach', v.beach, ...['along', 'inland', 'up', 'face', 'pitch', 'fov', 'world'].flatMap((n) => [`--${n}`, v[n]]), ...lights[light], ...(which === 'after' ? ['--set', '_BeachLook=1'] : []), '--out', out];
}

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  const all = process.argv.slice(2), cut = all.indexOf('--'), own = cut < 0 ? all : all.slice(0, cut), more = cut < 0 ? [] : all.slice(cut + 1);
  const value = (n, otherwise) => (own.includes(`--${n}`) ? own[own.indexOf(`--${n}`) + 1] : otherwise);
  const folder = resolve(own[0]), only = value('only')?.split(','), which = value('which', 'before,after').split(',');
  mkdirSync(folder, { recursive: true });
  const views = viewsOf(readFileSync(join(here, 'beach-views.txt'), 'utf8')).filter((v) => !only || only.includes(v.name));
  const jobs = value('light', 'noon,low,overcast,moon').split(',').flatMap((light) => views.flatMap((v) => which.map((w) => [`${v.name}-${light}-${w}`, argsOf(v, light, w, join(folder, `${v.name}-${light}-${w}.png`))])));
  let failed = 0;
  const next = () => {
    const job = jobs.shift();
    if (!job) return Promise.resolve();
    return new Promise((done) => execFile(process.execPath, [join(here, 'bench.mjs'), ...job[1], '--size', value('size', '1280x720'), '--fine', value('fine', '1'), ...more], { maxBuffer: 1 << 26 }, (e, out, err) => {
      if (e) failed++;
      console.log(e ? `${job[0]}: ${err}` : out.split('\n')[0]);
      done();
    })).then(next);
  };
  const rest = jobs.splice(1);
  await next();
  jobs.push(...rest);
  const first = jobs.length;
  await Promise.all(Array.from({ length: Math.min(Number(value('at-once', '3')), first) }, next));
  process.exit(failed ? 1 : 0);
}
