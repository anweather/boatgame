#!/usr/bin/env node
// A great city's frames in a build (C40's CityWalk, C44): the build started with -city -city-stand stands on the main street's middle and 300 m off the quay's end, 20 s each, and logs each place's frames (the middle, the 99th percentile, the worst, the share over 16.6 ms), our own parts' cost, its garbage a frame (the managed heap's growth over frames with no collection) and collections, and the heap after each (C40); --heap (-city-heap) weighs the live heap at each step of the scene, collecting each time, so its frames are not the game's; --doors (C64) starts it with -city-doors-film instead, which walks the lane with the most houses, opens doors by hand and goes into rooms (CityDoorsFilm), and logs the frames of that walk; since C68 it weighs the city's meshes and the game's memory as it is laid (-city-weigh, CITY WEIGHED) and --at <theme>:<seed> lays another city (-city-at); --above <folder> (C84) starts it with -city-above instead, which pictures the city from 30 m over its middle, its market and a gate of a major road, looking in from the quay's side and straight down (CityWalk.Above, CITY ABOVE), at noon in fair weather held (C109, CityWalk.HoldFair), into the folder, and with --above-at each place named there, metres from the market as the island maker's level tool prints them (C85); this starts it at a size, waits for its CITY STAND lines, stops it and prints them, with the city's CITY laid line. Build first (node tools/make/build.mjs). Takes the graphics lock.
import { existsSync, mkdirSync, readFileSync, rmSync } from 'node:fs';
import path from 'node:path';
import { startGame, stopGames, oldGame, playing } from '../../lib/machine.mjs';
import { take } from '../../lib/lock.mjs';

const usage = 'node tools/measure/city/stand.mjs <log file> [--size 2560x1440] [--hitches] [--heap] [--doors] [--above <folder> [--above-at <name>@<dx>,<dz>;...]] [--at <theme>:<seed>] [--hour <h>] [--no-windows] [--no-night-lights]';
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
const above = flag('--above', '');
const aboveAt = flag('--above-at', '');
if (above) mkdirSync(path.resolve(above), { recursive: true });
const done = doors ? /CITY DOORS FILM done/ : above ? /CITY ABOVE done/ : /CITY STAND done/;
const child = startGame(playing(oldGame, ['-city', ...(doors ? ['-city-doors-film'] : above ? ['-city-above', path.resolve(above), ...(aboveAt ? ['-city-above-at', aboveAt] : [])] : ['-city-stand']), '-city-weigh', ...(args.includes('--heap') ? ['-city-heap'] : []), ...(at ? ['-city-at', at] : []), ...(flag('--hour', '') ? ['-city-stand-hour', flag('--hour', '')] : []), ...(args.includes('--no-windows') ? ['-no-windows'] : []), ...(args.includes('--no-night-lights') ? ['-no-night-lights'] : []), '-logFile', log, '-screen-width', width, '-screen-height', height, '-screen-fullscreen', '0']), { saves: 'stand' });
const began = Date.now();
let text = '';
while (Date.now() - began < 600000) {
  await new Promise((r) => setTimeout(r, 3000));
  text = existsSync(log) ? readFileSync(log, 'utf8') : '';
  if (done.test(text) || child.exitCode !== null) break;
}
stopGames([child]);
const said = text.split('\n').filter((l) => /CITY STAND|CITY HEAP|CITY ABOVE|CITY laid|CITY made a few|CITY the longest jobs|CITY WEIGHED|CITY INDOORS|CITY FILM|CITY DOORS FILM/.test(l) || (args.includes('--hitches') && /CITY HITCH/.test(l)));
for (const l of said) console.log(l.trim());
if (!done.test(text)) { console.error('the run did not end (no "done" line in the log)'); process.exit(1); }
