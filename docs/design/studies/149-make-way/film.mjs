// A film from a player's eyes through the caps by the kit bench, before (nobody makes way) or after: `node docs/design/studies/149-make-way/film.mjs <market|lane> <before|after> <frames a second> <folder> [from second] [to second]`. The walk is made first by core/Islands (`make-way film <name>.json <folder>/<name>`), read here from <folder>/<name>/walk.json; drawn in pieces of five frames (three in the lane: more, and the host asks Linux for more pieces of memory than it gives one program), three at a time, into <folder>/<name>-<before|after>/0000.png on. BENCH_PEOPLE names the near figures.
import { execFile } from 'node:child_process';
import { mkdirSync, readFileSync, readdirSync, renameSync, rmSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';

const here = dirname(fileURLToPath(import.meta.url)), root = join(here, '../../../..'), [name, which, rate, to, first = '0', last] = process.argv.slice(2);
const folder = resolve(to), walk = join(folder, name, 'walk.json'), made = JSON.parse(readFileSync(walk, 'utf8')), out = join(folder, `${name}-${which}`);
mkdirSync(out, { recursive: true });
const from = Number(first), until = Number(last ?? made.seconds), all = Math.round((until - from) * rate), piece = name === 'lane' ? 3 : 5, pieces = Array.from({ length: Math.ceil(all / piece) }, (_, i) => i);
const middle = made.frames[Math.floor(made.frames.length / 2)].at, light = JSON.parse(readFileSync(join(root, 'tools/kit-bench/views/cap-landing.json'), 'utf8')).lights.dusk;
const drawn = (i) => new Promise((done, fail) => {
  const raw = join(out, `raw${i}`), many = Math.min(piece, all - i * piece);
  const args = [join(root, 'tools/kit-bench/bench.mjs'), 'scene', 'cap-landing', name, raw, '--eye', `${middle[0]},1.6,${middle[2]}`, '--at', `${middle[0] - 5},1.6,${middle[2]}`, '--fov', 70, '--size', process.env.FILM_SIZE ?? '960x540', '--fine', 1, '--reach', 240, '--whole', 60, ...light, '--walk', `${which === 'before' ? '-' : ''}${walk}`, '--film', `${many},${rate},${from + (i * piece) / rate}`];
  execFile('node', args.map(String), { maxBuffer: 1 << 26 }, (e, _, said) => {
    if (e) return fail(new Error(said || e.message));
    for (const f of readdirSync(raw).filter((x) => x.endsWith('.png'))) renameSync(join(raw, f), join(out, `${String(i * piece + Number(f.match(/(\d{4})\.png$/)[1])).padStart(4, '0')}.png`));
    rmSync(raw, { recursive: true });
    done();
  });
});
const began = Date.now();
await Promise.all([0, 1, 2].map(async () => {
  for (let i = pieces.shift(); i !== undefined; i = pieces.shift()) await drawn(i);
}));
console.log(`film: ${all} pictures in ${((Date.now() - began) / 1000).toFixed(0)} s, in ${out}`);
