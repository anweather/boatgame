// A short film of a place that moves, as an animated GIF, drawn frame by frame by the kit bench's scene at moments of the place's own clock (--time; the giant landing's GiantBreath), four at a time: the films are in tools/kit-bench/views/<place>.json under "films", each its eye, its light, whether its people are left out (quiet), whether the eye hangs still while the ground moves (hovers), the seconds it runs from and to and its frames. Usage: node tools/kit-bench/film.mjs <place> <folder> [--only market-spouts] [--still 3 (one frame alone, for a look)].
import { execFile, execFileSync } from 'node:child_process';
import { mkdirSync, readFileSync, renameSync, rmSync, statSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';

const here = dirname(fileURLToPath(import.meta.url)), args = process.argv.slice(2);
const value = (name) => {
  const i = args.indexOf(`--${name}`);
  return i < 0 ? undefined : args.splice(i, 2)[1];
};
const only = value('only')?.split(','), still = value('still');
const [place, folder] = args;
if (!folder) throw new Error('film.mjs <place> <folder> [--only <film>] [--still <frame>]');
const set = JSON.parse(readFileSync(join(here, 'views', `${place}.json`), 'utf8')), out = resolve(folder), raw = join(out, 'frames');
mkdirSync(raw, { recursive: true });
const built = join(here, 'build/kitmeshes');
execFileSync('dotnet', ['build', join(here, 'Meshes'), '-c', 'Release', '-o', built, '-v', 'q', '--nologo'], { stdio: ['ignore', 'ignore', 'inherit'] });
const films = Object.entries(set.films).filter(([name]) => !only || only.includes(name));
const waiting = films.flatMap(([name, f]) => Array.from({ length: f.frames }, (_, k) => ({ name, f, k, time: f.from + ((f.to - f.from) * k) / f.frames }))).filter((s) => still === undefined || s.k === Number(still));
const shoot = ({ name, f, k, time }) => new Promise((done, fail) => {
  const stem = `${name}-${String(k).padStart(3, '0')}`;
  const more = ['--eye', f.eye, '--at', f.at, '--fov', f.fov, '--size', f.size ?? '512x288', '--reach', f.reach ?? 300, '--whole', f.whole ?? 45, '--time', time, ...(f.hovers ? ['--hovers'] : []), ...(f.quiet ? set.lights[f.light].filter((w, i, all) => w !== '--hour' && all[i - 1] !== '--hour') : set.lights[f.light])].map(String);
  execFile('node', [join(here, 'bench.mjs'), 'scene', set.place, stem, raw, ...more], { maxBuffer: 1 << 26 }, (e, _, said) => {
    if (e) return fail(new Error(`${stem}: ${said || e.message}`));
    renameSync(join(raw, `${set.place}-${stem}-given.png`), join(raw, `${stem}.png`));
    done();
  });
});
await Promise.all(Array.from({ length: 4 }, async () => {
  for (let s = waiting.shift(); s; s = waiting.shift()) await shoot(s);
}));
if (still === undefined) {
  for (const [name, f] of films) {
    const gif = join(out, `${name}.gif`);
    for (const colours of [128, 96, 64, 40]) {
      execFileSync('ffmpeg', ['-y', '-loglevel', 'error', '-framerate', String(f.rate), '-i', join(raw, `${name}-%03d.png`), '-vf', `split[a][b];[a]palettegen=max_colors=${colours}:stats_mode=diff[p];[b][p]paletteuse=dither=bayer:bayer_scale=4:diff_mode=rectangle`, '-loop', '0', gif]);
      if (statSync(gif).size < 1.95e6) break;
    }
    console.log(`film: ${gif}, ${f.frames} frames of ${(f.to - f.from).toFixed(0)} s shown in ${(f.frames / f.rate).toFixed(1)} s, ${(statSync(gif).size / 1e6).toFixed(2)} MB`);
  }
  rmSync(raw, { recursive: true });
}
