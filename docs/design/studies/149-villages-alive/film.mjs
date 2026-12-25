// A film of the home village by the kit bench, its people moving by the clock: `node docs/design/studies/149-villages-alive/film.mjs <view of views.json> <seconds> <a second> <folder> [start, seconds after the view's hour]`, drawn in pieces of five frames (more, and the host asks Linux for more pieces of memory than it gives one program), three at a time, then joined by ffmpeg into an .mp4. BENCH_PEOPLE names the near figures (README.md).
import { execFile, execFileSync } from 'node:child_process';
import { mkdirSync, readFileSync, readdirSync, renameSync, rmSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';

const here = dirname(fileURLToPath(import.meta.url)), [name, seconds, rate, to, start = '0'] = process.argv.slice(2);
const set = JSON.parse(readFileSync(join(here, 'views.json'), 'utf8')), v = set.views.find((x) => x.name === name), out = resolve(to), frames = join(out, 'frames');
mkdirSync(frames, { recursive: true });
const all = Math.round(seconds * rate), piece = 5, pieces = Array.from({ length: Math.ceil(all / piece) }, (_, i) => i);
const light = Object.entries({ ...set.lights[v.light], hour: v.hour }).flatMap(([k, a]) => [`--${k}`, String(a)]);
const drawn = (i) => new Promise((done, fail) => {
  const raw = join(out, `raw${i}`), many = Math.min(piece, all - i * piece);
  const args = [join(here, '../../../../tools/kit-bench/bench.mjs'), 'scene', v.key, name, raw, '--eye', v.eye.join(','), '--at', v.at.join(','), '--fov', v.fov, '--size', '960x540', '--reach', 260, ...light, '--film', `${many},${rate},${Number(start) + (i * piece) / rate}`];
  execFile('node', args.map(String), { maxBuffer: 1 << 26 }, (e, _, said) => {
    if (e) return fail(new Error(said || e.message));
    for (const f of readdirSync(raw).filter((x) => x.endsWith('.png'))) renameSync(join(raw, f), join(frames, `${String(i * piece + Number(f.match(/(\d{4})\.png$/)[1])).padStart(4, '0')}.png`));
    rmSync(raw, { recursive: true });
    console.log(`film: piece ${i + 1} of ${pieces.length}`);
    done();
  });
});
await Promise.all([0, 1, 2].map(async () => {
  for (let i = pieces.shift(); i !== undefined; i = pieces.shift()) await drawn(i);
}));
execFileSync('ffmpeg', ['-y', '-loglevel', 'error', '-framerate', rate, '-i', join(frames, '%04d.png'), '-c:v', 'libx264', '-crf', '21', '-preset', 'slow', '-pix_fmt', 'yuv420p', '-movflags', '+faststart', join(out, `${name}.mp4`)]);
console.log(`film: ${join(out, `${name}.mp4`)}`);
