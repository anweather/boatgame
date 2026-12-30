// Every kind of high cloud (#1814) at noon, with a low sun, at sunset and after it, toward the sun and away from it, with the colours of the user's photographs beside each (brief 579), and the sheet of them all.
import { spawn } from 'node:child_process';
import { mkdirSync, writeFileSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { measured, place, table } from './photographs.mjs';

const here = dirname(fileURLToPath(import.meta.url));
export const kinds = ['threads', 'sheet', 'veil', 'ripples', 'plume'];
export const hours = { day: { hour: 15.5, sun: 37, weather: 'cirrus=1,humidity=0.05' }, noon: { hour: 12, sun: 82, weather: 'cirrus=1,humidity=0.05', by: 'day' }, low: { hour: 17.2, sun: 12, weather: 'cirrus=1,humidity=0.05', by: 'day' }, sunset: { hour: 18.069, sun: -1, weather: 'cirrus=0.8,humidity=0.05', by: 'dusk' }, after: { hour: 18.207, sun: -3, weather: 'cirrus=0.8,humidity=0.05', by: 'dusk' } };
const ways = { toward: 'sun', away: 'sun+180' }, looks = 'all,high-clouds,clear-evening';

const ofTheDay = { threads: ['sun+60', 35], sheet: ['sun+60', 35], veil: ['sun+40', 35], ripples: ['sun+60', 38], plume: ['sun+90', 45] };

export const views = kinds.flatMap((kind) => Object.keys(hours).filter((when) => when !== 'day').flatMap((when) => Object.keys(ways).map((way) => ({ name: `${kind}-${when}-${way}`, kind, when, way, yaw: ways[way], pitch: 25, fov: 70 })))).concat(kinds.map((kind) => ({ name: `${kind}-day`, kind, when: 'day', way: 'across', yaw: ofTheDay[kind][0], pitch: ofTheDay[kind][1], fov: 70 })));

export function drawArgs(v, size = '1280x720', more = []) {
  const { hour, weather } = hours[v.when];
  return ['draw', '--hour', hour, '--yaw', v.yaw, '--pitch', v.pitch, '--fov', v.fov, '--x', place.x, '--z', place.z, '--weather', weather, '--size', size, '--frames', 6, '--looks', looks, ...more].map(String);
}

function drawn(v, folder, size, more) {
  return new Promise((done, failed) => {
    const p = spawn(process.execPath, [join(here, 'bench.mjs'), ...drawArgs(v, size, more), '--out', join(folder, `${v.name}.png`)], { stdio: ['ignore', 'ignore', 'pipe'], env: { ...process.env, BENCH_HIGH_CLOUDS: v.kind, BENCH_CLEAR_EVENING: '1' } });
    let said = '';
    p.stderr.on('data', (d) => (said += d));
    p.on('close', (code) => (code === 0 ? done() : failed(new Error(said))));
  });
}

const coloursOf = (folder, asked) => measured(asked.map((v) => ({ name: v.name, file: join(folder, `${v.name}.png`), pitch: v.pitch, fov: v.fov, by: `${hours[v.when].by}-${v.way}`, sun: Math.max(hours[v.when].sun, 0), way: v.way })));

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  const [what, folder, ...args] = process.argv.slice(2), value = (name, otherwise) => (args.includes(`--${name}`) ? args[args.indexOf(`--${name}`) + 1] : otherwise);
  const only = value('only', '').split(',').filter(Boolean), asked = views.filter((v) => !only.length || only.some((o) => v.name.startsWith(o) || v.name.includes(`-${o}`)));
  if (what === 'take') {
    mkdirSync(folder, { recursive: true });
    const left = [...asked], more = args.includes('--') ? args.slice(args.indexOf('--') + 1) : [];
    await Promise.all(Array.from({ length: Number(value('at-once', 3)) }, async () => {
      for (let v = left.shift(); v; v = left.shift()) await drawn(v, folder, value('size', '1280x720'), more);
    }));
  }
  const said = table(coloursOf(folder, asked.filter((v) => v.when !== 'day')));
  writeFileSync(join(folder, 'colours.md'), said + '\n');
  console.log(said);
}
