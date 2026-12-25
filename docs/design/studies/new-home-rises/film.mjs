// Forty days in forty seconds from one place by the camp (#1631): node docs/design/studies/new-home-rises/film.mjs <folder> draws every frame it lacks with the kit bench (four at a time, about nine minutes) and joins them with ffmpeg into <folder>/forty-days.mp4. A day a second, all by the same light, with the people as they are at eleven; the last two seconds are the last evening.
import { execFile, execFileSync } from 'node:child_process';
import { copyFileSync, existsSync, mkdirSync, writeFileSync } from 'node:fs';
import { join } from 'node:path';

const [folder] = process.argv.slice(2), a_second = 8, busy = 200;
const mix = (a, b, t) => a.map((v, i) => +(v + (b[i] - v) * t).toFixed(3)).join(',');
const day = { sun: [42, 235], 'sun-strength': [1.6], 'sun-colour': [1, 0.96, 0.88], sky: [0.5, 0.6, 0.75], side: [0.45, 0.5, 0.55], ground: [0.25, 0.24, 0.2], high: [0.32, 0.5, 0.78], low: [0.72, 0.82, 0.9] };
const dusk = { sun: [3, 268], 'sun-strength': [1.2], 'sun-colour': [1, 0.55, 0.3], sky: [0.22, 0.24, 0.36], side: [0.24, 0.2, 0.24], ground: [0.1, 0.08, 0.08], high: [0.1, 0.15, 0.32], low: [0.7, 0.42, 0.32] };
const shots = [];
const lit = (t) => Object.keys(day).flatMap((k) => [`--${k}`, mix(day[k], dusk[k], t)]);
for (let k = 0; k < 40 * a_second; k++) {
  const at = 0.7 + (k * 39.3) / (38 * a_second);
  if (k >= 38 * a_second) {
    const t = (k - 38 * a_second + 1) / (2 * a_second);
    shots.push({ key: `40@${(17 + 3.3 * t).toFixed(2)}`, light: lit(t) });
  } else {
    const held = at < 8 ? at : Math.floor(at * 2) / 2 + 0.01;
    shots.push({ key: `${held.toFixed(2)}@${held < 1 ? 17 : 11}`, light: lit(0) });
  }
}
mkdirSync(folder, { recursive: true });
const named = (s) => join(folder, `${s.key.replace(/[@.]/g, '-')}.png`);
const wanted = [...new Map(shots.map((s) => [s.key, s])).values()].filter((s) => !existsSync(named(s)));
const draw = (s) =>
  new Promise((done, failed) => {
    const name = `film-${s.key.replace(/[@.]/g, '-')}`;
    execFile('node', ['tools/kit-bench/bench.mjs', 'scene', `new-village:door:${s.key}`, name, folder, '--eye', '894,4.6,604', '--at', '936,3.6,610', '--fov', '74', '--size', '800x450', '--fine', '1', '--lamps', '1', '--lit', '1', ...s.light], { maxBuffer: 1 << 26 }, (error, out) => {
      const png = /kit-bench: (\S+\.png)/.exec(out ?? '')?.[1];
      if (error || !png) return failed(error ?? new Error(out));
      copyFileSync(png, named(s));
      done();
    });
  });
console.log(`${shots.length} frames, ${wanted.length} to draw`);
const began = Date.now();
const work = async () => {
  for (let s; (s = wanted.shift()) && Date.now() - began < busy * 6000; ) await draw(s);
};
await Promise.all([work(), work(), work(), work()]);
const list = join(folder, 'frames.txt');
writeFileSync(list, shots.map((s) => `file '${named(s).split('/').pop()}'\nduration ${1 / a_second}`).join('\n') + '\n');
execFileSync('ffmpeg', ['-y', '-loglevel', 'error', '-f', 'concat', '-i', list, '-r', String(a_second * 3), '-c:v', 'libx264', '-crf', '27', '-pix_fmt', 'yuv420p', '-movflags', '+faststart', join(folder, 'forty-days.mp4')]);
console.log(join(folder, 'forty-days.mp4'));
