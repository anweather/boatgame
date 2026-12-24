// The morning's walk as a short film: from the spring, under the bare tree, by the fire and down the way to the first canoe, a few steps a picture, the people at their work at that hour, drawn picture by picture by the kit bench and joined with ffmpeg. Usage: BENCH_PEOPLE=<folder of near bodies> node docs/design/studies/after-the-storm/film.mjs <folder> [pictures a second] [seconds].
import { execFileSync } from 'node:child_process';
import { mkdirSync, readFileSync, writeFileSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';

const here = dirname(fileURLToPath(import.meta.url)), root = resolve(here, '../../../..');
const [folder, rate = '6', seconds = '16'] = process.argv.slice(2);
const out = resolve(folder), frames = Number(rate) * Number(seconds);
const middle = [1286.28, 866.83], sea = [0.98734, 0.15861], side = [sea[1], -sea[0]];
const world = ([u, up, v]) => [middle[0] + side[0] * u + sea[0] * v, up, middle[1] + side[1] * u + sea[1] * v].map((x) => Math.round(x * 1000) / 1000);
const walk = [[-3.2, -20.5], [-3.4, -14], [-5.4, -7.4], [-5.6, -2.2], [-3.6, 4.6], [-0.4, 9.5], [0, 14.5], [0.1, 19.5]];
const looks = [[-7, 3.6, -9], [-6, 3.4, 0], [-3, 1, -2.6], [-0.6, 0.7, 0], [-1, 1.6, 12], [2, 1.4, 22], [0.5, 1.2, 27], [0.2, 1.1, 30]];
const smooth = (line, t) => {
  const f = t * (line.length - 1), i = Math.min(line.length - 2, Math.floor(f)), s = f - i, at = (k) => line[Math.max(0, Math.min(line.length - 1, k))];
  return line[0].map((_, c) => 0.5 * (2 * at(i)[c] + (at(i + 1)[c] - at(i - 1)[c]) * s + (2 * at(i - 1)[c] - 5 * at(i)[c] + 4 * at(i + 1)[c] - at(i + 2)[c]) * s * s + (3 * at(i)[c] - at(i - 1)[c] - 3 * at(i + 1)[c] + at(i + 2)[c]) * s * s * s));
};
const set = JSON.parse(readFileSync(join(here, 'views.json'), 'utf8'));
set.size = '640x360';
set.views = Array.from({ length: frames }, (_, k) => {
  const t = k / (frames - 1), [u, v] = smooth(walk, t), at = smooth(looks, t);
  return { name: `walk-${String(k).padStart(3, '0')}`, key: 'home-village-after', eye: world([u, 1.62 + 0.03 * Math.sin(k * 1.4), v]), at: world(at), fov: 64, light: 'morning', hour: 9.8 + k / Number(rate) / 50, whole: 60, reach: 300 };
});
mkdirSync(out, { recursive: true });
writeFileSync(join(out, 'walk.json'), JSON.stringify(set));
execFileSync('node', [join(root, 'tools/kit-bench/scenes.mjs'), join(out, 'walk.json'), out, '--fine', '1'], { stdio: 'inherit', maxBuffer: 1 << 26 });
execFileSync('ffmpeg', ['-y', '-loglevel', 'error', '-framerate', rate, '-i', join(out, 'walk-%03d.jpg'), '-vf', 'minterpolate=fps=24:mi_mode=blend', '-c:v', 'libx264', '-pix_fmt', 'yuv420p', '-crf', '24', join(out, 'the-morning-walk.mp4')]);
