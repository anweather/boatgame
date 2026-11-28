#!/usr/bin/env node
// A great city's frames in a build (C40's CityWalk, C44): the build started with -city -city-stand stands on the main street's middle and 300 m off the quay's end, 20 s each, and logs each place's frames (the middle, the 99th percentile, the worst, the share over 16.6 ms) and our own parts' cost; --doors (C64) starts it with -city-doors-film instead, which walks the lane with the most houses, opens doors by hand and goes into rooms (CityDoorsFilm), and logs the frames of that walk; since C68 it weighs the city's meshes and the game's memory as it is laid (-city-weigh, CITY WEIGHED) and --at <theme>:<seed> lays another city (-city-at); this starts it at a size, waits for its CITY STAND lines, stops it and prints them, with the city's CITY laid line. Build first (node tools/make/build.mjs). Takes the graphics lock.
import { existsSync, mkdirSync, readFileSync, rmSync } from 'node:fs';
import path from 'node:path';
import { startGame, stopGames } from '../../lib/machine.mjs';
import { take } from '../../lib/lock.mjs';

const usage = 'node tools/measure/city/stand.mjs <log file> [--size 2560x1440] [--hitches] [--doors] [--at <theme>:<seed>]';
const args = process.argv.slice(2);
const doors = args.includes('--doors');
if (!args[0] || args.includes('--help')) { console.log(usage); process.exit(args[0] ? 0 : 1); }
const flag = (n, d) => { const i = args.indexOf(n); return i >= 0 && args[i + 1] ? args[i + 1] : d; };
const log = path.resolve(args[0]);
const [width, height] = flag('--size', '2560x1440').split('x');
mkdirSync(path.dirname(log), { recursive: true });
rmSync(log, { force: true });
await take('stand.mjs');
const at = flag('--at', '');
const child = startGame(['-city', doors ? '-city-doors-film' : '-city-stand', '-city-weigh', ...(at ? ['-city-at', at] : []), '-logFile', log, '-screen-width', width, '-screen-height', height, '-screen-fullscreen', '0'], { saves: 'stand' });
const began = Date.now();
let text = '';
while (Date.now() - began < 600000) {
  await new Promise((r) => setTimeout(r, 3000));
  text = existsSync(log) ? readFileSync(log, 'utf8') : '';
  if ((doors ? /CITY DOORS FILM done/ : /CITY STAND done/).test(text) || child.exitCode !== null) break;
}
stopGames([child]);
const said = text.split('\n').filter((l) => /CITY STAND|CITY laid|CITY WEIGHED|CITY INDOORS|CITY FILM|CITY DOORS FILM/.test(l) || (args.includes('--hitches') && /CITY HITCH/.test(l)));
for (const l of said) console.log(l.trim());
if (!(doors ? /CITY DOORS FILM done/ : /CITY STAND done/).test(text)) { console.error('the run did not end (no "done" line in the log)'); process.exit(1); }
