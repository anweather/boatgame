#!/usr/bin/env node
// A stay at a great city, saved and loaded there (C75, the build's CityStay): the build started with the island maker's islands on, aboard and -sail-in <theme>:<seed> (bone:13, Mawas, by default), sailed in by the tool's helm (visit.mjs --sail-in's way), laid alongside the quay, made fast to a quay post by the painter, stepped ashore and walked to the market, then saved and quit; started again in a save folder of its own (unity/Builds/saves/stay-<boat>), the save loaded, and how far the boat and the player are from where they were saved and the boat's tie, as loaded and ten seconds after. --ship the ship; --film a picture a second of play in both runs, made into stay.mp4; --load-after <s> loads that many seconds of real time after the second run's start, not once its start is ready (C82: the city's island is made ahead from the start, so how soon matters). Build first (node tools/make/build.mjs). Takes the graphics lock.
import { existsSync, mkdirSync, readFileSync, readdirSync, rmSync, writeFileSync } from 'node:fs';
import path from 'node:path';
import { spawnSync } from 'node:child_process';
import { startGame, stopGames, toolSaves, oldGame, playing } from '../../lib/machine.mjs';
import { take } from '../../lib/lock.mjs';

const usage = 'node tools/measure/city/stay.mjs <folder> [--size 1920x1080] [--minutes 30] [--sail-in <theme>:<seed>] [--ship] [--film] [--load-after <s>] [--no-cache]';
const args = process.argv.slice(2);
if (!args[0] || args.includes('--help')) { console.log(usage); process.exit(args[0] ? 0 : 1); }
const flag = (n, d) => { const i = args.indexOf(n); return i >= 0 && args[i + 1] ? args[i + 1] : d; };
const folder = path.resolve(args[0]);
const [width, height] = flag('--size', '1920x1080').split('x');
const minutes = Number(flag('--minutes', '30'));
const sailIn = flag('--sail-in', 'bone:13');
const ship = args.includes('--ship');
const film = args.includes('--film');
const loadAfter = flag('--load-after', '');
const noCache = args.includes('--no-cache');
const saves = path.join(toolSaves, `stay-${ship ? 'ship' : 'raft'}`);
mkdirSync(folder, { recursive: true });
rmSync(saves, { recursive: true, force: true });
mkdirSync(saves, { recursive: true });
for (const f of ['film', 'film-loaded']) rmSync(path.join(folder, f), { recursive: true, force: true });
rmSync(path.join(folder, 'saved.txt'), { force: true });
await take('stay.mjs');

async function run(name, asked, ended) {
  const log = path.join(folder, `${name}.log`);
  rmSync(log, { force: true });
  const child = startGame(playing(oldGame, ['-made-islands', '-aboard', ...asked, ...(film ? ['-sail-in-film'] : []), ...(noCache ? ['-no-island-cache'] : []), '-save-folder', saves, '-logFile', log, '-screen-width', width, '-screen-height', height, '-screen-fullscreen', '0']));
  const began = Date.now();
  let text = '';
  while (Date.now() - began < minutes * 60000) {
    await new Promise((r) => setTimeout(r, 3000));
    text = existsSync(log) ? readFileSync(log, 'utf8') : '';
    if (ended.test(text) || child.exitCode !== null) break;
  }
  stopGames([child]);
  for (const l of text.split('\n').filter((l) => /CITY VISIT|CITY STAY|CITY SAIL IN|CITY posts|CITY laid in|SAVE|Exception/.test(l))) console.log(l.trim());
  return text;
}

const saved = await run('stay-saved', ['-sail-in', sailIn, '-sail-in-measure', folder, '-sail-in-save', ...(ship ? ['-sail-in-ship'] : [])], /CITY VISIT (done|FAILED)/);
if (!/CITY STAY saved at/.test(saved)) { console.error('not saved at the city (no "CITY STAY saved at" line)'); process.exit(1); }
const loaded = await run('stay-loaded', ['-sail-in-loaded', folder, ...(loadAfter ? ['-sail-in-load-after', loadAfter] : [])], /CITY STAY (done|FAILED)/);
if (film) {
  const all = path.join(folder, 'film-all');
  rmSync(all, { recursive: true, force: true });
  mkdirSync(all);
  let n = 0;
  for (const f of ['film', 'film-loaded']) {
    const dir = path.join(folder, f);
    if (!existsSync(dir)) continue;
    for (const p of readdirSync(dir).filter((x) => x.endsWith('.png')).sort()) writeFileSync(path.join(all, `${String(n++).padStart(5, '0')}.png`), readFileSync(path.join(dir, p)));
  }
  const made = spawnSync('ffmpeg', ['-y', '-loglevel', 'error', '-framerate', '15', '-i', path.join(all, '%05d.png'), '-vf', 'scale=1280:-2', '-c:v', 'libx264', '-pix_fmt', 'yuv420p', path.join(folder, 'stay.mp4')], { stdio: 'inherit' });
  console.log(made.status === 0 ? `the film: ${path.join(folder, 'stay.mp4')} (${n} pictures, a picture a second of play, 15 a second)` : 'the film was not made (ffmpeg)');
}
if (!/CITY STAY done/.test(loaded)) { console.error('the load did not end (no "CITY STAY done" line)'); process.exit(1); }
