// Twelve seconds of a night over a storm, as film: the sky bench's own pictures frame after frame, in as many parts at once as there are cores, the flashes by the game's own rule (skyinputs strikes: StormAloft.Strike), the clouds carried by the wind and the younger towers rising between the first second's inputs and the last's. Usage: node tools/sky-bench/night-film.mjs <folder> [--size 1280x720] [--seconds 12] [--rate 24] [--parts 4] [--strikes "at,x,z,h;..."] ; then ffmpeg lays <folder>/f-%04d.png together
import { execFileSync, spawn } from 'node:child_process';
import { mkdirSync, readFileSync, readdirSync, renameSync, rmSync, writeFileSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';

const here = dirname(fileURLToPath(import.meta.url)), args = process.argv.slice(2), folder = resolve(args[0]);
const value = (name, fallback) => (args.includes(`--${name}`) ? args[args.indexOf(`--${name}`) + 1] : fallback);
const rate = Number(value('rate', 24)), seconds = Number(value('seconds', 12)), parts = Number(value('parts', 4)), frames = Math.round(rate * seconds), begins = 1000;
const place = '--x 60000 --z 0 --eye 2250 --hour 23 --month 0.5 --weather storm=14@90:0.8,humidity=0.8,overcast=0.95'.split(' ');
const view = '--yaw 84 --pitch -1 --fov 62 --set _BenchSea=1'.split(' ');
const strikes = value('strikes', '1.0,62300,-500,0.3;3.3,73000,1800,0.7;5.1,75500,-1500,0.2;6.0,72600,-900,0.9;9.4,73500,600,0.5;10.6,63200,1500,0.4');
const Moves = ['_CloudWind', '_StormAfar', '_StormTurrets'];

mkdirSync(folder, { recursive: true });
const inputsAt = (world) => {
  const said = join(folder, `at-${world}.png`);
  execFileSync(process.execPath, [join(here, 'bench.mjs'), 'draw', '--world', String(world), ...place, ...view, '--size', '64x36', '--frames', '1', '--out', said], { stdio: 'ignore' });
  return JSON.parse(readFileSync(join(JSON.parse(readFileSync(said.replace('.png', '.json'), 'utf8')).inputs, 'inputs.json'), 'utf8')).globals;
};
const first = inputsAt(begins), last = inputsAt(begins + seconds), told = join(folder, 'strikes.json');
execFileSync('dotnet', [join(here, 'build/skyinputs/skyinputs.dll'), 'strikes', told, String(frames), String(rate), `${first._StormAfar[0]},${first._StormAfar[1]}`, strikes]);
const each = JSON.parse(readFileSync(told, 'utf8')).map((frame, n) => ({ ...frame, ...Object.fromEntries(Moves.map((name) => [name, first[name].map((v, i) => v + ((last[name][i] - v) * n) / frames)])) }));

const long = Math.ceil(frames / parts);
await Promise.all(Array.from({ length: parts }, (_, part) => new Promise((done, fails) => {
  const mine = each.slice(part * long, (part + 1) * long), file = join(folder, `part-${part}.json`), out = join(folder, `part-${part}.png`);
  writeFileSync(file, JSON.stringify(mine));
  const p = spawn(process.execPath, [join(here, 'bench.mjs'), 'draw', '--world', String(begins), ...place, ...view, '--size', value('size', '1280x720'), '--each', file, '--film', String(mine.length), '--frames', String(mine.length + 32), '--out', out], { env: { ...process.env, LP_NUM_THREADS: '1' }, stdio: ['ignore', 'ignore', 'inherit'] });
  p.on('close', (code) => {
    if (code) return fails(new Error(`part ${part} ended with ${code}`));
    for (const f of readdirSync(folder).filter((n) => new RegExp(`^part-${part}-\\d+\\.png$`).test(n))) renameSync(join(folder, f), join(folder, `f-${String(part * long + Number(/-(\d+)\.png$/.exec(f)[1])).padStart(4, '0')}.png`));
    rmSync(out, { force: true });
    done();
  });
})));
console.log(`${frames} frames in ${folder}`);
