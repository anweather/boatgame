// The raft's wake in motion (#473): `node wake-film.mjs <folder> [--frames 16] [--rate 6] [--size 960x540] [--at-once 2]` draws one frame after another from her deck as she sails at 3 knots, the waves running and the foam lying still on the water, under one held sky.
import { spawn } from 'node:child_process';
import { mkdirSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';

const here = dirname(fileURLToPath(import.meta.url)), [folder, ...rest] = process.argv.slice(2);
const value = (name, otherwise) => (rest.includes(`--${name}`) ? rest[rest.indexOf(`--${name}`) + 1] : otherwise);
const atOnce = Number(value('at-once', '2')), rate = Number(value('rate', '6')), speed = 1.6, from = 2400;
const frames = Array.from({ length: Number(value('frames', '16')) }, (_, n) => n);
mkdirSync(folder, { recursive: true });
const draw = (n) => new Promise((done) => {
  const args = [join(here, 'bench.mjs'), 'draw', '--look', 'noon', '--boat', `0,0,0,${speed}`, '--aboard', '1', '--yaw', '180', '--pitch', '-15', '--z', (372.2 + (speed * n) / rate).toFixed(4),
    '--world', (from + n / rate).toFixed(4), '--sky-still', String(from), '--wake-steps', '1500', '--foam-seconds', '8', '--size', value('size', '960x540'), '--out', join(resolve(folder), `${String(n).padStart(3, '0')}.png`)];
  let said = '';
  const run = spawn('node', args, { env: { LP_NUM_THREADS: String(Math.max(1, Math.floor(4 / atOnce))), ...process.env } });
  for (const stream of [run.stdout, run.stderr]) stream.on('data', (d) => { said += d; });
  run.on('close', (code) => {
    if (code) {
      console.log(`frame ${n} FAILED\n${said.slice(-1500)}`);
      process.exitCode = 1;
    }
    done();
  });
});
await draw(frames.shift());
await Promise.all(Array.from({ length: atOnce }, async () => { while (frames.length) await draw(frames.shift()); }));
