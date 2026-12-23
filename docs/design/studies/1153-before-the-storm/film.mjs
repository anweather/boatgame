// The film of the hour before a storm, by the kit bench, shot by shot from views.json's "film": `node docs/design/studies/1153-before-the-storm/film.mjs <folder> <a second> <width>x<height> [shot,shot]`, each shot drawn in pieces of five frames, three at a time, a piece already there kept, then all joined by ffmpeg into before-the-storm.mp4. BENCH_PEOPLE names the near figures (../149-villages-alive/README.md).
import { execFile, execFileSync } from 'node:child_process';
import { existsSync, mkdirSync, readFileSync, readdirSync, renameSync, rmSync, writeFileSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';

const here = dirname(fileURLToPath(import.meta.url)), [to, rate, size, only] = process.argv.slice(2), out = resolve(to), each = 5;
const set = JSON.parse(readFileSync(join(here, 'views.json'), 'utf8')), shots = set.film.filter((s) => !only || only.split(',').includes(s.name));
const pieces = shots.flatMap((s, n) => {
  const all = Math.round(s.seconds * rate), folder = join(out, `${n}-${s.name.replace(/ /g, '-')}`);
  mkdirSync(folder, { recursive: true });
  return Array.from({ length: Math.ceil(all / each) }, (_, i) => ({ s, folder, i, many: Math.min(each, all - i * each) }));
});
const total = pieces.length, frame = (p, k) => join(p.folder, `${String(p.i * each + k).padStart(4, '0')}.png`);
const drawn = (p) => new Promise((done, fail) => {
  if (existsSync(frame(p, p.many - 1))) return done();
  const raw = join(p.folder, `raw${p.i}`), light = Object.entries(set.lights[p.s.light]).flatMap(([k, a]) => [`--${k}`, String(a)]);
  const args = [join(here, '../../../../tools/kit-bench/bench.mjs'), 'scene', 'home-village', 'film', raw, '--eye', p.s.eye.join(','), '--at', p.s.at.join(','), '--fov', p.s.fov, '--size', size, '--reach', 260, '--hour', p.s.hour, '--storm', p.s.storm, ...light, '--film', `${p.many},${rate},${(p.i * each) / rate}`];
  execFile('node', args.map(String), { maxBuffer: 1 << 26 }, (e, _, said) => {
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
writeFileSync(list, readdirSync(out).filter((f) => /^\d-/.test(f)).sort().flatMap((f) => readdirSync(join(out, f)).filter((x) => x.endsWith('.png')).sort().map((x) => `file '${join(out, f, x)}'\nduration ${1 / rate}`)).join('\n') + '\n');
execFileSync('ffmpeg', ['-y', '-loglevel', 'error', '-f', 'concat', '-safe', '0', '-i', list, '-r', rate, '-c:v', 'libx264', '-crf', '22', '-preset', 'slow', '-pix_fmt', 'yuv420p', '-movflags', '+faststart', join(out, 'before-the-storm.mp4')]);
console.log(`film: ${join(out, 'before-the-storm.mp4')}, ${total} pieces`);
