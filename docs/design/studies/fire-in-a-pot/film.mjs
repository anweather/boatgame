// The village's fire handed on by night and woken on the new shore (#1744), by the kit bench: `BENCH_PEOPLE=unity/Assets/Boat/People/Whole node docs/design/studies/fire-in-a-pot/film.mjs <folder> [stills]` draws the shots below, each so many `seconds` from `from` (on the deck seconds of the scene, on the sand seconds after the people are the new home's; the first fire is begun at 80), a few pieces at a time, and joins them into <folder>/fire-in-a-pot.mp4; with `stills` one 1920x1080 picture of each entry of `stills`. A frame already drawn is kept.
import { execFile, execFileSync } from 'node:child_process';
import { copyFileSync, existsSync, mkdirSync, readdirSync, rmSync } from 'node:fs';
import { join, resolve } from 'node:path';

const [folder, what] = process.argv.slice(2), out = resolve(folder), rate = 8;
const night = { sun: '34,140', 'sun-colour': '0.5,0.62,0.9', high: '0.03,0.045,0.1', low: '0.09,0.11,0.19', glow: '0.05,0.06,0.1' };
const deck = { key: () => 'ship-way-played-last-aboard-pot', hour: 17.3, piece: 16, size: '1280x720', more: { ...night, 'sun-strength': 0.22, sky: '0.12,0.15,0.25', side: '0.1,0.12,0.19', ground: '0.05,0.055,0.08', lit: 0.6, reach: 260 } };
const sand = { key: (t) => `new-village:landing:${t}@19.6`, hour: 19.6, piece: 4, size: '1280x720', more: { ...night, 'sun-strength': 0.16, sky: '0.08,0.1,0.17', side: '0.07,0.08,0.13', ground: '0.03,0.035,0.05' } };
const near = { eye: '910.35,0.75,590.05', at: '908.75,0.38,591.35', fov: 48 }, close = { eye: '910.2,0.75,590.15', at: '908.62,0.42,591.45', fov: 30 }, over = { eye: '904.6,1.5,594.4', at: '909,0.6,591', fov: 54 };
const ring = { eye: '0.8,0.8,3.4', at: '-1.3,-0.1,2.95', fov: 35 };
const shots = [
  { name: '1-handed-on', of: deck, from: 2, seconds: 16, ...ring },
  { name: '2-breathed-on', of: sand, from: 84, seconds: 4, ...close, lit: 1.5 },
  { name: '3-as-long-as-a-finger', of: sand, from: 104, seconds: 4, ...close, lit: 1.8 },
  { name: '4-the-small-wood', of: sand, from: 113, seconds: 4, ...near, lit: 2 },
  { name: '5-the-logs', of: sand, from: 143, seconds: 3, ...near, lit: 2.5 },
  { name: '6-round-it', of: sand, from: 176, seconds: 4, ...over, lit: 3 },
];
const stills = [
  { name: 'in-two-hands', of: deck, from: 5.4, ...ring },
  { name: 'a-breath', of: deck, from: 8.2, ...ring },
  { name: 'handed-on', of: deck, from: 11.9, ...ring },
  { name: 'breathed-on', of: sand, from: 85.4, ...close, lit: 1.5 },
  { name: 'as-long-as-a-finger', of: sand, from: 107, ...close, lit: 1.8 },
  { name: 'the-small-wood', of: sand, from: 124, ...near, lit: 2.2 },
  { name: 'the-logs', of: sand, from: 150, ...near, lit: 2.6 },
  { name: 'round-it', of: sand, from: 178, ...over, lit: 3 },
];

const draw = (v, time, to, size, many) =>
  new Promise((done, fail) => {
    const words = Object.entries({ ...v.of.more, ...(v.lit ? { lit: v.lit } : {}) }).flatMap(([k, a]) => [`--${k}`, a]), deckAt = v.of === deck ? time : 0;
    const args = ['tools/kit-bench/bench.mjs', 'scene', v.of.key(time), v.name, to, '--eye', v.eye, '--at', v.at, '--fov', v.fov, '--fine', 1, '--lamps', 1, '--size', size, '--hour', v.of.hour, '--film', `${many},${rate},${deckAt}`, ...words];
    execFile('node', args.map(String), { maxBuffer: 1 << 26, env: { ...process.env, BENCH_POT: '1' } }, (e, said, wrong) => (e ? fail(new Error(wrong || said || e.message)) : done(readdirSync(to).filter((f) => f.endsWith('.png')).sort().map((f) => join(to, f)))));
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
    const raw = join(out, `raw-${v.name}`), [png] = await draw(v, v.from, raw, '1920x1080', 1);
    execFileSync('ffmpeg', ['-y', '-loglevel', 'error', '-i', png, '-q:v', '4', join(out, `${v.name}.jpg`)]);
    rmSync(raw, { recursive: true });
  }));
} else {
  const jobs = [], frame = (v, i) => join(out, `${v.name}-${String(i).padStart(4, '0')}.png`);
  for (const v of shots)
    for (let first = 0; first < v.seconds * rate; first += v.of.piece) {
      const many = Math.min(v.of.piece, v.seconds * rate - first);
      if (Array.from({ length: many }, (_, i) => existsSync(frame(v, first + i))).every(Boolean)) continue;
      jobs.push(async () => {
        const raw = join(out, `raw-${v.name}-${first}`), drawn = await draw(v, +(v.from + first / rate).toFixed(3), raw, v.of.size, many);
        if (drawn.length !== many) throw new Error(`${drawn.length} of ${many} frames in ${raw}`);
        drawn.forEach((f, i) => copyFileSync(f, frame(v, first + i)));
        rmSync(raw, { recursive: true });
      });
    }
  console.log(`${jobs.length} pieces to draw`);
  await all(jobs);
  const graph = shots.map((v, k) => `[${k}]fade=in:0:4,fade=out:${v.seconds * rate - 4}:4[s${k}]`).join(';') + ';' + shots.map((_, k) => `[s${k}]`).join('') + `concat=n=${shots.length}:v=1:a=0[f]`;
  execFileSync('ffmpeg', ['-y', '-loglevel', 'error', ...shots.flatMap((v) => ['-framerate', String(rate), '-i', join(out, `${v.name}-%04d.png`)]), '-filter_complex', graph, '-map', '[f]', '-c:v', 'libx264', '-crf', '24', '-preset', 'slow', '-pix_fmt', 'yuv420p', '-movflags', '+faststart', join(out, 'fire-in-a-pot.mp4')]);
  console.log(join(out, 'fire-in-a-pot.mp4'));
}
