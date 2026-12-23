// A short film of a place that moves, as an animated GIF, drawn frame by frame by the kit bench's scene at moments of the place's own clock (--time), four at a time: a views.json (as scenes.mjs reads) may hold "films", each a view with the seconds it runs from and to, its frames and its rate; quiet leaves out the people of the hour. Usage: node tools/kit-bench/film.mjs <views.json> <folder> [--only market-spouts] [--still 3 (one frame alone, for a look)] [--card].
import { execFile, execFileSync } from 'node:child_process';
import { mkdirSync, readFileSync, renameSync, rmSync, statSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { cardTaken } from '../bench-card/machine.mjs';
import { shotsOf } from './scenes.mjs';

const usage = 'usage: node tools/kit-bench/film.mjs <views.json> <folder> [--only name,name] [--still frame] [--card]';

export function framesOf(set, only) {
  return (set.films ?? []).filter((f) => !only || only.includes(f.name)).flatMap(({ from, to, frames, rate: _, quiet, ...view }) => {
    const { hour, ...light } = set.lights[view.light];
    return shotsOf({ size: '512x288', key: set.key, lights: { [view.light]: quiet || !hour ? light : { ...light, hour } }, views: Array.from({ length: frames }, (_, k) => ({ whole: 45, ...view, name: `${view.name}-${String(k).padStart(3, '0')}`, time: from + ((to - from) * k) / frames })) });
  });
}

async function main() {
  const here = dirname(fileURLToPath(import.meta.url)), args = await cardTaken(process.argv.slice(2), 'film');
  const taken = (name) => {
    const i = args.indexOf(`--${name}`);
    return i < 0 ? undefined : args.splice(i, 2)[1];
  };
  const only = taken('only')?.split(','), still = taken('still'), [list, folder] = args;
  if (!list || !folder || args.length > 2) throw new Error(usage);
  const set = JSON.parse(readFileSync(list, 'utf8')), out = resolve(folder), raw = join(out, 'frames');
  const waiting = framesOf(set, only).filter((s) => still === undefined || s.name.endsWith(`-${still.padStart(3, '0')}`));
  if (!waiting.length) throw new Error(`no film of ${list} is asked for`);
  mkdirSync(raw, { recursive: true });
  const shoot = (s) => new Promise((done, fail) => execFile('node', [join(here, 'bench.mjs'), 'scene', s.key, s.name, raw, ...s.args], { maxBuffer: 1 << 26 }, (e, _, said) => {
    if (e) return fail(new Error(`${s.name}: ${said || e.message}`));
    renameSync(join(raw, `${s.key}-${s.name}-given.png`), join(raw, `${s.name}.png`));
    done();
  }));
  await shoot(waiting.shift());
  await Promise.all(Array.from({ length: 4 }, async () => {
    for (let s = waiting.shift(); s; s = waiting.shift()) await shoot(s);
  }));
  if (still !== undefined) return;
  for (const f of set.films.filter((v) => !only || only.includes(v.name))) {
    const gif = join(out, `${f.name}.gif`);
    for (const colours of [128, 96, 64, 40]) {
      execFileSync('ffmpeg', ['-y', '-loglevel', 'error', '-framerate', String(f.rate), '-i', join(raw, `${f.name}-%03d.png`), '-vf', `split[a][b];[a]palettegen=max_colors=${colours}:stats_mode=diff[p];[b][p]paletteuse=dither=bayer:bayer_scale=4:diff_mode=rectangle`, '-loop', '0', gif]);
      if (statSync(gif).size < 1.95e6) break;
    }
    console.log(`film: ${gif}, ${f.frames} frames of ${(f.to - f.from).toFixed(0)} s shown in ${(f.frames / f.rate).toFixed(1)} s, ${(statSync(gif).size / 1e6).toFixed(2)} MB`);
  }
  rmSync(raw, { recursive: true });
}

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url))
  main().catch((e) => {
    console.error(e.message);
    process.exit(1);
  });
