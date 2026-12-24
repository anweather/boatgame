#!/usr/bin/env node
// A great city in the sailing world (C68's CityVisit; --sail-in <theme>:<seed>, C71: the testing jump off its quay with its fair wind, sailed in by the tool's helm, the raft or with --ship the ship, the minutes and the slowest frames, then laid alongside and stepped ashore; --film a picture a second of play made into sail-in.mp4; --hurry the player sits once jumped, so the game hurries as in play, C79): the build started with the island maker's islands on and aboard (-made-islands -aboard -city-visit <folder> -city-weigh), carried off the nearest great city to home (--at <theme>:<seed>: another seed's city, the world put on that seed first, e.g. bone:13 for Mawas), the city laid when its island is raised (how long after, the slowest frame laying it, its long frames named by our own parts, CITY HITCH), its meshes and the game's memory weighed, pictured from the sea 1 km and 300 m off and from the quay, walked from the quay by its route, carried 5 km off its reach and let go (its objects left and the memory given back), three rounds, the pictures and the walk in the second; this starts it at a size, waits for its CITY VISIT done line, stops it and prints the lines. Build first (node tools/make/build.mjs). Takes the graphics lock.
import { existsSync, mkdirSync, readFileSync, rmSync } from 'node:fs';
import path from 'node:path';
import { spawnSync } from 'node:child_process';
import { startGame, stopGames, oldGame, playing } from '../../lib/machine.mjs';
import { take } from '../../lib/lock.mjs';

const usage = 'node tools/measure/city/visit.mjs <folder> [--size 2560x1440] [--minutes 60] [--at <theme>:<seed>] [--sail-in <theme>:<seed> [--ship] [--film] [--hurry]] [--night <h>] [--no-windows]';
const args = process.argv.slice(2);
if (!args[0] || args.includes('--help')) { console.log(usage); process.exit(args[0] ? 0 : 1); }
const flag = (n, d) => { const i = args.indexOf(n); return i >= 0 && args[i + 1] ? args[i + 1] : d; };
const folder = path.resolve(args[0]);
const log = path.join(folder, 'visit.log');
const [width, height] = flag('--size', '2560x1440').split('x');
const minutes = Number(flag('--minutes', '60'));
const at = flag('--at', '');
const sailIn = flag('--sail-in', '');
const ship = args.includes('--ship');
const film = args.includes('--film');
const hurry = args.includes('--hurry');
mkdirSync(folder, { recursive: true });
rmSync(log, { force: true });
await take('visit.mjs');
const asked = sailIn ? ['-sail-in', sailIn, '-sail-in-measure', folder, ...(ship ? ['-sail-in-ship'] : []), ...(film ? ['-sail-in-film'] : []), ...(hurry ? ['-sail-in-hurry'] : [])] : ['-city-visit', folder, '-city-weigh', ...(at ? ['-city-visit-at', at] : []), ...(flag('--night', '') ? ['-city-visit-night', flag('--night', '')] : []), ...(args.includes('--no-windows') ? ['-no-windows'] : [])];
const child = startGame(playing(oldGame, ['-made-islands', '-aboard', ...asked, '-logFile', log, '-screen-width', width, '-screen-height', height, '-screen-fullscreen', '0']), { saves: 'visit' });
const began = Date.now();
let text = '';
while (Date.now() - began < minutes * 60000) {
  await new Promise((r) => setTimeout(r, 3000));
  text = existsSync(log) ? readFileSync(log, 'utf8') : '';
  if (/CITY VISIT (done|FAILED)/.test(text) || child.exitCode !== null) break;
}
stopGames([child]);
const said = text.split('\n').filter((l) => /CITY VISIT|CITY SAIL IN|FAIR WIND|CITY laid|CITY sums|CITY made|CITY plan of|CITY WEIGHED|CITY HITCH|CITY let go|CITY WALK|CITY INDOORS|CITY the slowest|Exception/.test(l));
for (const l of said) console.log(l.trim());
if (film && existsSync(path.join(folder, 'film'))) {
  const made = spawnSync('ffmpeg', ['-y', '-loglevel', 'error', '-framerate', '15', '-i', path.join(folder, 'film', '%04d.png'), '-vf', 'scale=1280:-2', '-c:v', 'libx264', '-pix_fmt', 'yuv420p', path.join(folder, 'sail-in.mp4')], { stdio: 'inherit' });
  console.log(made.status === 0 ? `the film: ${path.join(folder, 'sail-in.mp4')} (a picture a second of play, 15 a second: 15 times as fast)` : 'the film was not made (ffmpeg)');
}
if (!/CITY VISIT done/.test(text)) { console.error('the visit did not end (no "CITY VISIT done" line in the log)'); process.exit(1); }
