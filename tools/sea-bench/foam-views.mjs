// The surf seen from off a beach and the great wave (#475), and a fresh sea from high up, drawn one after another: `node foam-views.mjs <folder> [--only surf-aloft,wave] [--light noon,low,fresh] [--size 1280x720] [--at-once 2] [--count] [--film 24 --rate 6] [--also "--set _FoamTorn=1,0,0,0"]`, the first alone so what they share is compiled once. The great wave is one the game's own rules gave (`islands great-wave`), its middle, height and shift for each sixth of a second after the cast kept in great-wave.json. With --film each view is so many frames, its sky held.
import { spawn } from 'node:child_process';
import { mkdirSync, readFileSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';

const here = dirname(fileURLToPath(import.meta.url)), moments = JSON.parse(readFileSync(join(here, 'great-wave.json'), 'utf8')), none = Array(12).fill(0);

export function waveWords(seconds) {
  const [, middle, high, shift] = moments.reduce((a, b) => (Math.abs(b[0] - seconds) < Math.abs(a[0] - seconds) ? b : a));
  const words = { _SeaRingPlaces: [455.7, 372.2, middle, 25], _SeaRingCrests: [high, 0.125664, shift, 4], _SeaRingWays: [0, 1, 0.36397, 81.5], _SeaRingMore: [5, 0.4, 0.73618, 0.1], _SeaRingWhite: [1, 0, 0, 0] };
  return ['--set', '_SeaRingCount=1', ...Object.entries(words).flatMap(([name, four]) => ['--set', `${name}=${[...four, ...none].join(',')}`])];
}

const off = (beach, metres, up, pitch, fov = 60) => () => ['--wind-to', '308', '--weather', 'wind=3', '--beach', beach, '--set', '_BeachLook=1', '--inland', String(-metres), '--up', String(up), '--face', '0', '--pitch', String(pitch), '--fov', String(fov)];
const wave = (seconds, back, up, pitch, yaw = 0) => (later) => ['--x', '455.7', '--z', String(372.2 + back), '--eye', String(up), '--yaw', String(yaw), '--pitch', String(pitch), ...waveWords(seconds + later)];
export const views = {
  'surf-raft-30': off('coral', 30, 1.8, -6),
  'surf-raft-100': off('coral', 100, 1.8, -2, 35),
  'surf-raft-300': off('coral', 300, 1.8, 0, 20),
  'surf-mast': off('coral', 60, 10, -14),
  'surf-aloft': off('coral', 60, 100, -62),
  'wave-deck': wave(38, -28, 3, 0),
  'wave-rising-deck': wave(36.7, -17, 3, 0),
  'wave-broken-deck': wave(40.7, -53, 3, 0),
  'wave-mast': wave(38, -40, 12, -10),
  'wave-aloft': wave(38.5, -50, 100, -62),
  'wave-broken': wave(42.5, -60, 100, -62),
  'caps-aloft': () => ['--eye', '100', '--pitch', '-45', '--yaw', '20'],
  'caps-deck': () => ['--eye', '3', '--pitch', '-10', '--yaw', '20'],
  'caps-mast': () => ['--eye', '10', '--pitch', '-16', '--yaw', '20'],
};
export const lights = {
  noon: ['--hour', '12', '--weather', 'wind=2'],
  low: ['--hour', '17.4', '--weather', 'humidity=0.3,wind=2'],
  fresh: ['--hour', '14', '--weather', 'wind=3'],
  ...Object.fromEntries([1, 2, 3, 4, 5].flatMap((wind) => [[`noon${wind}`, ['--hour', '12', '--weather', `wind=${wind}`]], [`low${wind}`, ['--hour', '17.4', '--weather', `humidity=0.3,wind=${wind}`]]])),
};

const surfFirst = (view, light) => (view.includes('--weather') ? [...view, ...light.slice(0, light.indexOf('--weather'))] : [...view, ...light]);

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  const [folder, ...rest] = process.argv.slice(2), value = (name, otherwise) => (rest.includes(`--${name}`) ? rest[rest.indexOf(`--${name}`) + 1] : otherwise);
  const only = value('only', '').split(',').filter(Boolean), atOnce = Number(value('at-once', '2')), film = Number(value('film', '0')), rate = Number(value('rate', '6')), world = 2400;
  const jobs = value('light', 'noon').split(',').flatMap((light) => Object.entries(views).filter(([name]) => !only.length || only.some((o) => name.startsWith(o)))
    .flatMap(([name, args]) => Array.from({ length: film || 1 }, (_, n) => ({ name: film ? `${name}-${light}-${String(n).padStart(3, '0')}` : `${name}-${light}`,
      args: [...surfFirst(args(n / rate), lights[light]), '--foam-seconds', value('foam-seconds', '8'), '--world', (world + n / rate).toFixed(4), ...(film ? ['--sky-still', String(world)] : [])] }))));
  mkdirSync(folder, { recursive: true });
  const draw = (v) => new Promise((done) => {
    let said = '';
    const run = spawn('node', [join(here, 'bench.mjs'), 'draw', ...v.args, ...value('also', '').split(' ').filter(Boolean), '--size', value('size', '1280x720'), ...(rest.includes('--count') ? ['--count'] : []), '--out', join(resolve(folder), `${v.name}.png`)],
      { env: { LP_NUM_THREADS: String(Math.max(1, Math.floor(4 / atOnce))), ...process.env } });
    for (const from of [run.stdout, run.stderr]) from.on('data', (d) => { said += d; });
    run.on('close', (code) => {
      console.log(code ? `${v.name} FAILED\n${said.slice(-1500)}` : [v.name, ...said.split('\n').filter((l) => / in \d|counted/.test(l)).map((l) => l.replace(/^sea-bench: (\S+\/)?/, ''))].join(' | '));
      if (code) process.exitCode = 1;
      done();
    });
  });
  if (jobs.length) await draw(jobs.shift());
  await Promise.all(Array.from({ length: atOnce }, async () => { while (jobs.length) await draw(jobs.shift()); }));
}
