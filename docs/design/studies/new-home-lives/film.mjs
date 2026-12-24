// The new home from the first day to the fortieth, from eye height among the homes with the arch behind them (#1631, 206): node docs/design/studies/new-home-lives/film.mjs <folder> draws every still it lacks with the kit bench (four at a time, about a quarter of an hour), two a day: each day's low sun, and its dusk with the lamps lit; then the lamps seen from the sea through the arch, one more at a time. It lays them into one another, a day a second, says the day in a corner, and joins them with ffmpeg into <folder>/forty-dusks.mp4.
import { execFile, execFileSync } from 'node:child_process';
import { copyFileSync, existsSync, mkdirSync, writeFileSync } from 'node:fs';
import { join } from 'node:path';

const [folder] = process.argv.slice(2), days = 41, size = '960x540';
const low = { sun: [9, 263], 'sun-strength': [1.5], 'sun-colour': [1, 0.78, 0.52], sky: [0.36, 0.42, 0.56], side: [0.36, 0.34, 0.35], ground: [0.17, 0.15, 0.13], high: [0.22, 0.36, 0.6], low: [0.87, 0.7, 0.52] };
const dusk = { sun: [2, 269], 'sun-strength': [0.7], 'sun-colour': [1, 0.5, 0.32], sky: [0.19, 0.22, 0.35], side: [0.2, 0.18, 0.24], ground: [0.09, 0.08, 0.08], high: [0.08, 0.13, 0.29], low: [0.6, 0.36, 0.33] };
const night = { sun: [1.5, 270], 'sun-strength': [0.25], 'sun-colour': [0.8, 0.4, 0.35], sky: [0.12, 0.15, 0.27], side: [0.12, 0.12, 0.2], ground: [0.05, 0.05, 0.06], high: [0.04, 0.07, 0.18], low: [0.34, 0.24, 0.3], stars: [0.6, 0], reach: [1300] };
const among = { eye: '967.5,1.75,628.5', at: '935,2,626', fov: 74 }, sea = { eye: '12,8,630', at: '940,9,628', fov: 11.5 };
const shots = [];
for (let d = 0; d < days; d++) for (const [hour, light] of [[d === 0 ? 17.5 : 16.7, low], [d < 7 ? 19.2 : 19.62, dusk]]) shots.push({ key: `${d}@${hour}`, light, ...among });
for (const hour of [18.2, 18.7, 19, 19.35, 19.95]) shots.push({ key: `40@${hour}`, light: night, ...sea });
mkdirSync(folder, { recursive: true });
const named = (s) => join(folder, `${s.fov === sea.fov ? 'sea' : 'day'}-${s.key.replace(/[@.]/g, '-')}.png`);
const wanted = shots.filter((s) => !existsSync(named(s)));
const draw = (s) =>
  new Promise((done, failed) => {
    const words = Object.entries(s.light).flatMap(([k, v]) => [`--${k}`, v.join(',')]);
    execFile('node', ['tools/kit-bench/bench.mjs', 'scene', `new-village:door:${s.key}`, `film-${s.fov}`, folder, '--eye', s.eye, '--at', s.at, '--fov', String(s.fov), '--size', size, '--fine', '1', '--lamps', '1', '--lit', '1', ...words], { maxBuffer: 1 << 26 }, (error, out) => {
      const png = /kit-bench: (\S+\.png)/.exec(out ?? '')?.[1];
      if (error || !png) return failed(error ?? new Error(out));
      copyFileSync(png, named(s));
      done();
    });
  });
console.log(`${shots.length} stills, ${wanted.length} to draw`);
const work = async () => {
  for (let s; (s = wanted.shift()); ) await draw(s);
};
await Promise.all([work(), work(), work(), work()]);
const list = join(folder, 'stills.json');
writeFileSync(list, JSON.stringify(shots.map((s) => [named(s), s.fov === sea.fov ? null : Number(s.key.split('@')[0])])));
execFileSync('python3', [join(import.meta.dirname, 'lay.py'), list, join(folder, 'forty-dusks.mp4')], { stdio: 'inherit' });
