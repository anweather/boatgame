// The landing and the first night, from where a player stands who has just stepped ashore (#1631): BENCH_PEOPLE=unity/Assets/Boat/People/Whole node docs/design/studies/they-land/film.mjs <folder> draws seven places in one evening with the kit bench, each so many `seconds` from `from` (seconds after the crossing's people are the new home's, at half past four in the afternoon), three pieces at a time, and joins them with ffmpeg into <folder>/they-land.mp4, a moment of dark between two. A frame already drawn is not drawn again. `stills` as the second word draws the four pictures instead.
import { execFile, execFileSync } from 'node:child_process';
import { copyFileSync, existsSync, mkdirSync, readdirSync, rmSync } from 'node:fs';
import { join, resolve } from 'node:path';

const [folder, what] = process.argv.slice(2), out = resolve(folder), rate = 8, piece = 10, hour = 16.5;
const lights = [
  [16.2, { sun: [14, 262], 'sun-strength': [1.7], 'sun-colour': [1, 0.74, 0.48], sky: [0.42, 0.48, 0.6], side: [0.42, 0.42, 0.46], ground: [0.24, 0.21, 0.18], high: [0.3, 0.44, 0.68], low: [0.95, 0.74, 0.55], glow: [0.9, 0.5, 0.25], lit: [1] }],
  [18, { sun: [5, 267], 'sun-strength': [1.1], 'sun-colour': [1, 0.58, 0.33], sky: [0.29, 0.32, 0.45], side: [0.3, 0.27, 0.31], ground: [0.14, 0.12, 0.11], high: [0.15, 0.22, 0.42], low: [0.78, 0.48, 0.36], glow: [0.85, 0.4, 0.17], lit: [2] }],
  [20.6, { sun: [3, 268], 'sun-strength': [0.7], 'sun-colour': [1, 0.52, 0.3], sky: [0.23, 0.26, 0.39], side: [0.25, 0.22, 0.27], ground: [0.11, 0.09, 0.09], high: [0.1, 0.16, 0.34], low: [0.68, 0.4, 0.31], glow: [0.8, 0.36, 0.15], lit: [2.4] }],
  [21.2, { sun: [34, 140], 'sun-strength': [0.3], 'sun-colour': [0.5, 0.62, 0.9], sky: [0.16, 0.19, 0.3], side: [0.14, 0.15, 0.22], ground: [0.06, 0.065, 0.09], high: [0.035, 0.05, 0.11], low: [0.1, 0.13, 0.22], glow: [0.05, 0.06, 0.1], lit: [3] }],
];
const shots = [
  { name: '1-out-of-the-water', from: -38, seconds: 11, eye: [861.5, 1.7, 640], at: [851.5, 0.9, 648.5], fov: 50 },
  { name: '2-the-fire-goes-first', from: 1.5, seconds: 12, eye: [862, 1.6, 639.5], at: [870.5, 1.0, 650], fov: 60 },
  { name: '3-up-the-beach', from: 32, seconds: 6, eye: [880, 1.7, 611.5], at: [887.5, 1.0, 622], fov: 62 },
  { name: '4-the-first-fire', from: 74, seconds: 13, eye: [902.6, 1.5, 595.6], at: [909, 0.7, 591], fov: 72 },
  { name: '5-her-sails', from: 189, seconds: 11, eye: [860, 1.7, 639], at: [846, 0.3, 646.5], fov: 60 },
  { name: '6-over-their-heads', from: 238, seconds: 14, eye: [901.4, 1.7, 594.6], at: [909, 1.1, 590.6], fov: 78 },
  { name: '7-asleep', from: 455, seconds: 6, eye: [898.4, 2.2, 592.4], at: [908, 0.9, 590.8], fov: 70 },
];
const stills = [
  { name: 'the-fire-goes-first', time: 9.5, eye: [862, 1.6, 639.5], at: [870.5, 1.0, 650], fov: 60 },
  { name: 'the-first-fire', time: 83, eye: [902.6, 1.5, 595.6], at: [909, 0.7, 591], fov: 72 },
  { name: 'her-sails', time: 196, eye: [860, 1.7, 639], at: [848, 0.3, 646], fov: 56 },
  { name: 'the-first-night', time: 462, eye: [898.4, 2.2, 592.4], at: [908, 0.9, 590.8], fov: 70 },
];

function lit(time) {
  const now = hour + time / 50, k = Math.max(0, Math.min(lights.length - 2, lights.findIndex(([h]) => h > now) - 1 + (now >= lights.at(-1)[0] ? lights.length : 0)));
  const [[from, a], [to, b]] = [lights[k], lights[k + 1]], u = Math.max(0, Math.min(1, (now - from) / (to - from)));
  return Object.keys(a).flatMap((w) => [`--${w}`, a[w].map((v, i) => +(v + (b[w][i] - v) * u).toFixed(3)).join(',')]);
}

const bench = (key, name, to, v, time, more) =>
  new Promise((done, fail) => {
    const args = ['tools/kit-bench/bench.mjs', 'scene', `new-village:landing:${key}@${hour}`, name, to, '--eye', v.eye.join(','), '--at', v.at.join(','), '--fov', v.fov, '--fine', 1, '--lamps', 1, ...lit(time), ...more];
    execFile('node', args.map(String), { maxBuffer: 1 << 26 }, (e, said, wrong) => (e ? fail(new Error(wrong || said || e.message)) : done(readdirSync(to).filter((f) => f.endsWith('.png')).sort())));
  });

async function all(jobs) {
  const waiting = [...jobs], worker = async () => {
    for (let j; (j = waiting.shift()); ) await j();
  };
  if (waiting.length) await waiting.shift()();
  await Promise.all([worker(), worker(), worker()]);
}

mkdirSync(out, { recursive: true });
if (what === 'stills') {
  await all(stills.map((v) => async () => {
    const raw = join(out, `raw-${v.name}`);
    const [png] = await bench(v.time, v.name, raw, v, v.time, ['--size', '1920x1080']);
    execFileSync('ffmpeg', ['-y', '-loglevel', 'error', '-i', join(raw, png), '-q:v', '4', join(out, `${v.name}.jpg`)]);
    rmSync(raw, { recursive: true });
  }));
} else {
  const jobs = [];
  for (const v of shots)
    for (let first = 0; first < v.seconds * rate; first += piece) {
      const many = Math.min(piece, v.seconds * rate - first), frame = (i) => join(out, `${v.name}-${String(first + i).padStart(4, '0')}.png`), time = v.from + first / rate;
      if (Array.from({ length: many }, (_, i) => existsSync(frame(i))).every(Boolean)) continue;
      jobs.push(async () => {
        const raw = join(out, `raw-${v.name}-${first}`);
        const drawn = await bench(+time.toFixed(3), v.name, raw, v, time, ['--size', process.env.FILM_SIZE ?? '960x540', '--hour', hour, '--film', `${many},${rate},0`]);
        if (drawn.length !== many) throw new Error(`${drawn.length} of ${many} frames in ${raw}`);
        drawn.forEach((f, i) => copyFileSync(join(raw, f), frame(i)));
        rmSync(raw, { recursive: true });
      });
    }
  console.log(`${jobs.length} pieces to draw`);
  await all(jobs);
  const graph = shots.map((v, k) => `[${k}]fade=in:0:4,fade=out:${v.seconds * rate - 4}:4[s${k}]`).join(';') + ';' + shots.map((_, k) => `[s${k}]`).join('') + `concat=n=${shots.length}:v=1:a=0[f]`;
  execFileSync('ffmpeg', ['-y', '-loglevel', 'error', ...shots.flatMap((v) => ['-framerate', String(rate), '-i', join(out, `${v.name}-%04d.png`)]), '-filter_complex', graph, '-map', '[f]', '-c:v', 'libx264', '-crf', '24', '-preset', 'slow', '-pix_fmt', 'yuv420p', '-movflags', '+faststart', join(out, 'they-land.mp4')]);
  console.log(join(out, 'they-land.mp4'));
}
