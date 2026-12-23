// The films of the village's people carried over the sea, by the kit bench: `node docs/design/studies/everybody-aboard/film.mjs <folder> [name ...]` draws the list's `films` (views.json), each so many `seconds` from `from` at `rate` a second, and joins them with ffmpeg. A film whose ship rolls (a key with the word fresh) is drawn a picture at a time, for the whole ship turns in it.
import { execFile, execFileSync } from 'node:child_process';
import { mkdirSync, readFileSync, readdirSync, renameSync, rmSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';

const here = dirname(fileURLToPath(import.meta.url)), [to, ...names] = process.argv.slice(2);
const set = JSON.parse(readFileSync(join(here, 'views.json'), 'utf8')), out = resolve(to), size = process.env.FILM_SIZE ?? '960x540';
const own = ['name', 'light', 'key', 'eye', 'at', 'title', 'seconds', 'rate', 'from', 'pans'];

async function film(v) {
  const frames = join(out, `${v.name}-frames`), rate = v.rate ?? 10, all = Math.round(v.seconds * rate), rolls = v.key.includes('fresh'), piece = rolls || v.pans ? 1 : 10;
  rmSync(frames, { recursive: true, force: true });
  mkdirSync(frames, { recursive: true });
  const words = Object.entries({ ...set.lights[v.light], ...Object.fromEntries(Object.entries(v).filter(([k]) => !own.includes(k))) }).flatMap(([k, a]) => [`--${k}`, String(a)]);
  const waiting = Array.from({ length: Math.ceil(all / piece) }, (_, i) => i);
  const mixed = (a, b, u) => a.map((x, k) => x + (b[k] - x) * u);
  const drawn = (i) => new Promise((done, fail) => {
    const raw = join(out, `${v.name}-raw${i}`), many = Math.min(piece, all - i * piece), from = v.from + (i * piece) / rate, u = i / Math.max(1, waiting.all - 1), soft = u * u * (3 - 2 * u);
    const eye = v.pans ? mixed(v.eye, v.pans.eye, soft) : v.eye, at = v.pans ? mixed(v.at, v.pans.at, soft) : v.at;
    const args = [join(here, '../../../../tools/kit-bench/bench.mjs'), 'scene', v.key, v.name, raw, '--eye', eye.join(','), '--at', at.join(','), '--size', size, '--reach', 260, '--fine', 1, '--film', `${many},${rate},${from}`, ...words];
    execFile('node', args.map(String), { maxBuffer: 1 << 26 }, (e, _, said) => {
      if (e) return fail(new Error(said || e.message));
      for (const f of readdirSync(raw).filter((x) => x.endsWith('.png'))) renameSync(join(raw, f), join(frames, `${String(i * piece + Number(f.match(/(\d{4})\.png$/)[1])).padStart(4, '0')}.png`));
      rmSync(raw, { recursive: true });
      done();
    });
  });
  waiting.all = waiting.length;
  const worker = async () => {
    for (let i = waiting.shift(); i !== undefined; i = waiting.shift()) await drawn(i);
  };
  await drawn(waiting.shift());
  await Promise.all([worker(), worker(), worker()]);
  execFileSync('ffmpeg', ['-y', '-loglevel', 'error', '-framerate', rate, '-i', join(frames, '%04d.png'), '-c:v', 'libx264', '-crf', '23', '-preset', 'slow', '-pix_fmt', 'yuv420p', '-movflags', '+faststart', join(out, `${v.name}.mp4`)].map(String));
  rmSync(frames, { recursive: true });
  console.log(`film: ${join(out, `${v.name}.mp4`)}, ${v.seconds} s`);
}

for (const v of set.films.filter((x) => !names.length || names.includes(x.name))) await film(v);
