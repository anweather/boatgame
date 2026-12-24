// The launch of the crew's ship as a film without Unity (#1655): the shots below drawn frame by frame by the kit bench (tools/kit-bench/Meshes/SlipScene.cs), the eye moved between its two places, joined into an MP4. Usage: node docs/design/studies/ship-on-the-slip/film.mjs <folder> [--rate 12] [--size 960x540] [--only shot,shot] [--still 0.5 (one frame of each shot, that far through)].
import { execFile, execFileSync } from 'node:child_process';
import { existsSync, mkdirSync, readFileSync, renameSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';

const here = dirname(fileURLToPath(import.meta.url)), bench = join(here, '../../../../tools/kit-bench/bench.mjs'), light = JSON.parse(readFileSync(join(here, 'views.json'), 'utf8')).lights.low;
const shots = [
  { name: 'props', from: 1.6, to: 8.6, key: 'slip-launch-crew', eye: [-4.6, 2.9, 17.5], eyeTo: [-4.2, 2.7, 15.6], at: [-2.9, 2.4, 0], atTo: [-2.9, 2.6, 0], fov: 60 },
  { name: 'waits', from: 8.6, to: 17.2, key: 'slip-launch-crew', eye: [-17.5, 3.5, 2], eyeTo: [-16.5, 3.5, 0], at: [0, 6, -1], atTo: [0, 6, -3], fov: 78 },
  { name: 'aboard', from: 17.2, to: 23.6, key: 'slip-launch-aboard-crew', eye: [0.95, 3.85, -12.2], eyeTo: [0.95, 3.85, -12.2], at: [-0.4, 2.6, 6], atTo: [-0.4, 2.6, 6], fov: 72 },
  { name: 'down', from: 23.6, to: 34, key: 'slip-launch-crew', eye: [-20, 4.2, -9.5], eyeTo: [-19, 4, -11], at: [0, 5.6, -19], atTo: [0, 5.2, -44], fov: 70 },
  { name: 'rocks', from: 34, to: 44, key: 'slip-launch-crew', eye: [-14, 3.8, -11], eyeTo: [-13, 3.6, -11.8], at: [0, 6, -48], atTo: [0, 6.4, -51], fov: 56 },
  { name: 'still', from: 52, to: 57, key: 'slip-launch-crew', eye: [0.9, 5.4, 21.5], eyeTo: [0.7, 5.3, 20], at: [0, 6.2, -40], atTo: [0, 6.2, -44], fov: 40 },
];
const args = process.argv.slice(2);
const taken = (name, or) => {
  const i = args.indexOf(`--${name}`);
  return i < 0 ? or : args.splice(i, 2)[1];
};
const rate = Number(taken('rate', 12)), size = taken('size', '960x540'), only = taken('only')?.split(','), still = taken('still'), out = resolve(args[0]), raw = join(out, 'frames');
mkdirSync(raw, { recursive: true });
const mix = (a, b, t) => a.map((v, i) => (v + (b[i] - v) * t).toFixed(3)).join(',');
const frames = shots.filter((s) => !only || only.includes(s.name)).flatMap((s) => {
  const n = still === undefined ? Math.round((s.to - s.from) * rate) : 1;
  return Array.from({ length: n }, (_, k) => ({ ...s, u: still === undefined ? k / n : Number(still) }));
}).map((s, i) => ({ ...s, file: join(raw, still === undefined ? `${String(i).padStart(4, '0')}.png` : `${s.name}.png`), i }));
const words = Object.entries(light).flatMap(([k, v]) => [`--${k}`, String(v)]);
const shoot = (f) => new Promise((done, fail) => {
  if (still === undefined && existsSync(f.file)) return done();
  const name = `f${f.i}`, e = f.u * f.u * (3 - 2 * f.u);
  execFile('node', [bench, 'scene', f.key, name, raw, '--size', size, '--fine', '1', '--reach', '260', ...words, '--eye', mix(f.eye, f.eyeTo, e), '--at', mix(f.at, f.atTo, e), '--fov', String(f.fov), '--time', (f.from + (f.to - f.from) * f.u).toFixed(3)], { maxBuffer: 1 << 26 }, (err, _, said) => {
    if (err) return fail(new Error(said || err.message));
    renameSync(join(raw, `${f.key}-${name}-given.png`), f.file);
    done();
  });
});
await shoot(frames.shift());
await Promise.all(Array.from({ length: 4 }, async () => {
  for (let f = frames.shift(); f; f = frames.shift()) await shoot(f);
}));
if (still === undefined) {
  const film = join(out, 'launch.mp4');
  execFileSync('ffmpeg', ['-y', '-loglevel', 'error', '-framerate', String(rate), '-i', join(raw, '%04d.png'), '-c:v', 'libx264', '-pix_fmt', 'yuv420p', '-crf', '24', '-movflags', '+faststart', film]);
  console.log(`film: ${film}`);
}
