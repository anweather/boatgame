// A film of going under and coming up, frame by frame, by the sea bench: the eye let down through the line and brought up again while the waves run, the sky held still: node tools/sea-bench/under-film.mjs <folder> [--seconds 3] [--rate 24] [--over 0.35] [--under 1.1] [--which after] [--size 640x360] [--at-once 4] [--part 0 --parts 1] [-- more of bench.mjs's own options]. Frames already drawn are kept, so a part stopped goes on; with every frame there it makes the film and a strip.
import { execFile, execFileSync } from 'node:child_process';
import { existsSync, mkdirSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { allAtOnce, lights, whiches } from './under-views.mjs';

const here = dirname(fileURLToPath(import.meta.url));

export function depthAt(share, over, under) {
  const down = share < 0.5 ? share * 2 : (1 - share) * 2, eased = down * down * (3 - 2 * down);
  return -over + (over + under) * eased;
}

export function sinceUpAt(frame, frames, rate, over, under) {
  for (let back = 0; back < frame; back++)
    if (depthAt((frame - back) / (frames - 1), over, under) < 0 && depthAt((frame - back - 1) / (frames - 1), over, under) >= 0) return back / rate;
  return 99;
}

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  const all = process.argv.slice(2), cut = all.indexOf('--'), own = cut < 0 ? all : all.slice(0, cut), more = cut < 0 ? [] : all.slice(cut + 1);
  const value = (n, otherwise) => (own.includes(`--${n}`) ? own[own.indexOf(`--${n}`) + 1] : otherwise);
  const folder = resolve(own[0]), rate = Number(value('rate', '24')), frames = Math.round(Number(value('seconds', '3')) * rate), over = Number(value('over', '0.35')), under = Number(value('under', '1.1'));
  mkdirSync(folder, { recursive: true });
  const file = (n) => join(folder, `${String(n).padStart(4, '0')}.png`), world = 2400;
  const jobs = Array.from({ length: frames }, (_, n) => n).filter((n) => n % Number(value('parts', '1')) === Number(value('part', '0')) && !existsSync(file(n)));
  const place = ['--beach', 'home', '--inland', '-16', '--along', '-18', '--face', '180', '--pitch', '-4', '--fov', '70'];
  const begin = (n) => new Promise((done) => execFile(process.execPath, [join(here, 'bench.mjs'), 'draw', ...place, ...lights.noon, '--foam', 'held', '--foam-seconds', '0.1', '--wet-seconds', '0.25', ...whiches[value('which', 'after')], '--world', (world + n / rate).toFixed(4), '--sky-still', String(world), '--depth', depthAt(n / (frames - 1), over, under).toFixed(4), '--since-up', sinceUpAt(n, frames, rate, over, under).toFixed(4), '--size', value('size', '640x360'), ...more, '--out', file(n)], { maxBuffer: 1 << 26, env: { ...process.env, LP_NUM_THREADS: '1' } }, (e, out, err) => {
    console.log(e ? `${n}: ${err}` : `${n} ${/in ([\d.]+ s) \(.*\)/.exec(out)[0]}`);
    done(!e);
  }));
  const failed = await allAtOnce(jobs.splice(0, 1), 1, begin);
  if (!failed.length) failed.push(...await allAtOnce(jobs, Number(value('at-once', '4')), begin));
  if (Array.from({ length: frames }, (_, n) => n).every((n) => existsSync(file(n)))) {
    execFileSync('ffmpeg', ['-y', '-loglevel', 'error', '-framerate', String(rate), '-i', join(folder, '%04d.png'), '-c:v', 'libx264', '-crf', '20', '-pix_fmt', 'yuv420p', join(folder, 'film.mp4')], { stdio: 'inherit' });
    execFileSync('python3', [join(here, 'under-sheet.py'), join(folder, 'strip.jpg'), '4', ...Array.from({ length: 24 }, (_, k) => file(Math.round((k * (frames - 1)) / 23)))], { stdio: 'inherit' });
  }
  process.exit(failed.length ? 1 : 0);
}
