// A raft's wake (#473) from her deck, from 10 m and from 100 m up, at noon, under a low sun and in a fresh wind: `node wake-views.mjs <folder> [--only deck,low] [--size 1280x720] [--at-once 2] [--count]`, the first alone so what they share is compiled once. The raft makes 3 knots and has been under way for 25 s.
import { spawn } from 'node:child_process';
import { mkdirSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';

const here = dirname(fileURLToPath(import.meta.url)), [folder, ...rest] = process.argv.slice(2);
const value = (name, otherwise) => (rest.includes(`--${name}`) ? rest[rest.indexOf(`--${name}`) + 1] : otherwise);
const eyes = {
  deck: ['--boat', '0,0,0,1.6', '--aboard', '1', '--yaw', '180', '--pitch', '-15', '--eye', '1.7'],
  mast: ['--boat', '459,388,0,1.6', '--yaw', '4', '--pitch', '-38', '--eye', '10'],
  aloft: ['--boat', '455.7,402,0,1.6', '--yaw', '0', '--pitch', '-84', '--eye', '100'],
};
const lights = {
  noon: ['--hour', '12', '--weather', 'wind=2'],
  low: ['--hour', '17.4', '--weather', 'humidity=0.3,wind=2'],
  fresh: ['--hour', '14', '--weather', 'wind=3'],
};
const only = value('only', '').split(',').filter(Boolean), atOnce = Number(value('at-once', '2'));
const views = Object.keys(lights).flatMap((l) => Object.keys(eyes).map((e) => ({ name: `${e}-${l}`, args: [...eyes[e], ...lights[l]] })))
  .filter((v) => !only.length || only.some((o) => v.name === o || v.name.split('-').includes(o)));
mkdirSync(folder, { recursive: true });
const draw = (v) => new Promise((done) => {
  const all = [join(here, 'bench.mjs'), 'draw', ...v.args, '--wake-steps', value('steps', '1500'), '--size', value('size', '1280x720'), ...(rest.includes('--count') ? ['--count'] : []), '--out', join(resolve(folder), `${v.name}.png`)];
  let said = '';
  const run = spawn('node', all, { env: { LP_NUM_THREADS: String(Math.max(1, Math.floor(4 / atOnce))), ...process.env } });
  for (const from of [run.stdout, run.stderr]) from.on('data', (d) => { said += d; });
  run.on('close', (code) => {
    console.log(code ? `${v.name} FAILED\n${said.slice(-1500)}` : said.split('\n').find((l) => l.includes(' in ')) ?? v.name);
    if (code) process.exitCode = 1;
    done();
  });
});
if (views.length) await draw(views.shift());
await Promise.all(Array.from({ length: atOnce }, async () => { while (views.length) await draw(views.shift()); }));
