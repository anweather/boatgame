// The night's views (night-views.txt) as the game is and with -dark-nights, at a moonless midnight, under a half and a full moon and at noon, three at a time, and each picture's mean brightness of 255 (#1632). Usage: tools/sea-bench/README.md.
import { spawn } from 'node:child_process';
import { existsSync, mkdirSync, readFileSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { pngRead } from '../sky-bench/lib.mjs';

const here = dirname(fileURLToPath(import.meta.url));
export const lights = { dark: ['0', '0.5'], half: ['21', '0.75'], full: ['0', '0.02'], noon: ['12', '0.5'] };

const ways = { 0: ['--dark-nights', '0'], 1: ['--dark-nights', '1'], third: ['--dark-nights', '0', '--ambient', '0.09'] };

export const viewsIn = (text) => text.split('\n').filter((l) => l && !l.startsWith('#')).map((l) => {
  const [name, ...rest] = l.split(/\s{2,}/), said = rest.pop();
  return { name, args: rest.join(' ').split(' '), said };
});

export function meanIn(file) {
  const { rgb } = pngRead(readFileSync(file));
  return rgb.reduce((s, v, i) => s + v * [0.2126, 0.7152, 0.0722][i % 3], 0) / (rgb.length / 3);
}

const drawnAt = (view, light) => (view.args[0] === '--craft' ? ['--craft', `${view.args[1]}-${light}`] : [...view.args, '--hour', lights[light][0], '--month', lights[light][1]]);

function drawn(view, light, dark, out, more) {
  const args = [join(here, 'bench.mjs'), 'draw', ...drawnAt(view, light), '--many-stars', ...ways[dark], '--foam-seconds', '8', '--wake-steps', '200', '--out', out, ...more];
  return new Promise((done, failed) => {
    const child = spawn('node', args, { cwd: join(here, '../..') }), said = [];
    child.stderr.on('data', (d) => said.push(d));
    child.on('close', (code) => (code ? failed(new Error(`${view.name} ${light}: ${Buffer.concat(said)}`)) : done()));
  });
}

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  const args = process.argv.slice(2), taken = (name, otherwise) => {
    const i = args.indexOf(`--${name}`);
    return i < 0 ? otherwise : args.splice(i, 2)[1];
  };
  const only = taken('only')?.split(','), lit = taken('lights', 'dark').split(','), which = taken('which', '0,1').split(','), atOnce = Number(taken('at-once', '3')), folder = resolve(args.shift()), again = args.includes('--kept');
  mkdirSync(folder, { recursive: true });
  const more = args.filter((a) => a !== '--kept'), views = viewsIn(readFileSync(join(here, 'night-views.txt'), 'utf8')).filter((v) => !only || only.includes(v.name));
  const jobs = views.flatMap((view) => lit.flatMap((light) => which.map((dark) => ({ view, light, dark, out: join(folder, `${view.name}-${light}-${dark}.png`) }))));
  const left = jobs.filter((j) => !(again && existsSync(j.out)));
  await Promise.all(Array.from({ length: atOnce }, async () => {
    for (let j = left.shift(); j; j = left.shift()) await drawn(j.view, j.light, j.dark, j.out, more);
  }));
  for (const view of views) for (const light of lit) console.log(`${view.name} ${light}: ${which.map((dark) => meanIn(join(folder, `${view.name}-${light}-${dark}.png`)).toFixed(1)).join(' to ')}`);
}
