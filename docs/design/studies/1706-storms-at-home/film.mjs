// The film of an ordinary storm's three hours over home, by the kit bench, shot by shot from views.json in its order: `BENCH_COMPANY=1 BENCH_PEOPLE=<the near figures> node docs/design/studies/1706-storms-at-home/film.mjs <folder> <a second> <width>x<height>`, each shot drawn in pieces of eight frames, three at a time, a piece already there kept, then joined by ffmpeg into three-hours.mp4.
import { execFile, execFileSync } from 'node:child_process';
import { existsSync, mkdirSync, readFileSync, readdirSync, renameSync, rmSync, writeFileSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { shotsOf } from '../../../../tools/kit-bench/scenes.mjs';

const here = dirname(fileURLToPath(import.meta.url)), [to, rate, size] = process.argv.slice(2), out = resolve(to), each = 8;
const set = JSON.parse(readFileSync(join(here, 'views.json'), 'utf8')), shots = shotsOf({ ...set, size });
const pieces = shots.flatMap((shot, n) => {
  const all = Math.round(set.views[n].seconds * rate), folder = join(out, `${n}-${shot.name}`);
  mkdirSync(folder, { recursive: true });
  return Array.from({ length: Math.ceil(all / each) }, (_, i) => ({ shot, folder, i, many: Math.min(each, all - i * each) }));
});
const frame = (p, k) => join(p.folder, `${String(p.i * each + k).padStart(4, '0')}.png`);
const drawn = (p) => new Promise((done, fail) => {
  if (existsSync(frame(p, p.many - 1))) return done();
  const raw = join(p.folder, `raw${p.i}`);
  execFile('node', [join(here, '../../../../tools/kit-bench/bench.mjs'), 'scene', p.shot.key, 'film', raw, ...p.shot.args, '--film', `${p.many},${rate},${(p.i * each) / rate}`], { maxBuffer: 1 << 26 }, (e, _, said) => {
    if (e) return fail(new Error(said || e.message));
    for (const f of readdirSync(raw).filter((x) => x.endsWith('.png'))) renameSync(join(raw, f), frame(p, Number(f.match(/(\d{4})\.png$/)[1])));
    rmSync(raw, { recursive: true });
    done();
  });
});
await Promise.all([0, 1, 2].map(async () => {
  for (let p = pieces.shift(); p; p = pieces.shift()) await drawn(p);
}));
const list = join(out, 'frames.txt');
writeFileSync(list, shots.flatMap((s, n) => readdirSync(join(out, `${n}-${s.name}`)).filter((x) => x.endsWith('.png')).sort().map((x) => `file '${join(out, `${n}-${s.name}`, x)}'\nduration ${1 / rate}`)).join('\n') + '\n');
execFileSync('ffmpeg', ['-y', '-loglevel', 'error', '-f', 'concat', '-safe', '0', '-i', list, '-r', rate, '-c:v', 'libx264', '-crf', '24', '-preset', 'slow', '-pix_fmt', 'yuv420p', '-movflags', '+faststart', join(out, 'three-hours.mp4')]);
console.log(`film: ${join(out, 'three-hours.mp4')}`);
