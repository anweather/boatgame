#!/usr/bin/env node
// A great city in the sailing world (C68's CityVisit): the build started with the island maker's islands on and aboard (-made-islands -aboard -city-visit <folder> -city-weigh), carried off the nearest great city to home (--at <theme>:<seed>: another seed's city, the world put on that seed first, e.g. bone:13 for Mawas), the city laid when its island is raised (how long after, the slowest frame laying it, its long frames named by our own parts, CITY HITCH), its meshes and the game's memory weighed, pictured from the sea 1 km and 300 m off and from the quay, walked from the quay by its route, carried 5 km off its reach and let go (its objects left and the memory given back), three rounds, the pictures and the walk in the second; this starts it at a size, waits for its CITY VISIT done line, stops it and prints the lines. Build first (node tools/make/build.mjs). Takes the graphics lock.
import { existsSync, mkdirSync, readFileSync, rmSync } from 'node:fs';
import path from 'node:path';
import { startGame, stopGames } from '../../lib/machine.mjs';
import { take } from '../../lib/lock.mjs';

const usage = 'node tools/measure/city/visit.mjs <folder> [--size 2560x1440] [--minutes 60] [--at <theme>:<seed>]';
const args = process.argv.slice(2);
if (!args[0] || args.includes('--help')) { console.log(usage); process.exit(args[0] ? 0 : 1); }
const flag = (n, d) => { const i = args.indexOf(n); return i >= 0 && args[i + 1] ? args[i + 1] : d; };
const folder = path.resolve(args[0]);
const log = path.join(folder, 'visit.log');
const [width, height] = flag('--size', '2560x1440').split('x');
const minutes = Number(flag('--minutes', '60'));
const at = flag('--at', '');
mkdirSync(folder, { recursive: true });
rmSync(log, { force: true });
await take('visit.mjs');
const child = startGame(['-made-islands', '-aboard', '-city-visit', folder, '-city-weigh', ...(at ? ['-city-visit-at', at] : []), '-logFile', log, '-screen-width', width, '-screen-height', height, '-screen-fullscreen', '0'], { saves: 'visit' });
const began = Date.now();
let text = '';
while (Date.now() - began < minutes * 60000) {
  await new Promise((r) => setTimeout(r, 3000));
  text = existsSync(log) ? readFileSync(log, 'utf8') : '';
  if (/CITY VISIT (done|FAILED)/.test(text) || child.exitCode !== null) break;
}
stopGames([child]);
const said = text.split('\n').filter((l) => /CITY VISIT|CITY laid|CITY WEIGHED|CITY HITCH|CITY let go|CITY WALK|CITY INDOORS|CITY the slowest|Exception/.test(l));
for (const l of said) console.log(l.trim());
if (!/CITY VISIT done/.test(text)) { console.error('the visit did not end (no "CITY VISIT done" line in the log)'); process.exit(1); }
