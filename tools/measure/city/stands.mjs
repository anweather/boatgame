#!/usr/bin/env node
// How long a great city takes from its island raised until it is seen whole and until all of it stands, and what one sees at 0, 5, 10, 20 and 45 s, for one build or two side by side (#1818, #1820, docs/research/speed/city-stands-sooner/): each city jumped to twice, first with nothing of the game's own kept on the disk, then with what the first start kept.
import { existsSync, mkdirSync, mkdtempSync, readFileSync, renameSync, rmSync } from 'node:fs';
import { tmpdir } from 'node:os';
import path from 'node:path';
import { pathToFileURL } from 'node:url';
import { here, normalGame, playing, startGame } from '../../lib/machine.mjs';
import { take } from '../../lib/lock.mjs';
import { cacheOf, cityFlags } from '../../make/island-files.mjs';

const usage = `node tools/measure/city/stands.mjs <build's folder> [<other build's folder>] [--cities chalk:1,giant:1] [--seconds 300] [-- <the game's own words>]
The pictures lie in a folder named at the end. What a build had kept beside it (IslandCache) is set aside for the while and put back.`;

export const marks = [
  ['raised', /^CITY the city of .* raised in the sailing world/m],
  ['seen whole', /^CITY seen whole /m],
  ['all of it stands', /^CITY laid in the sailing world/m],
];

export function metIn(text, seconds, met = {}) {
  for (const [name, says] of marks) if (met[name] === undefined && says.test(text)) met[name] = seconds;
  return met;
}

export const lines = (text) => text.split('\n').filter((l) => /^CITY (worked out ahead|sums on a worker|seen whole|laid in the|made a few|the longest jobs|what each kind|STANDS|HITCH)/.test(l)).map((l) => l.trim());

export function table(runs) {
  const wide = Math.max(...runs.map((r) => r.name.length)) + 2, since = (r, n) => (r.met[n] === undefined || r.met.raised === undefined ? 'never' : `${(r.met[n] - r.met.raised).toFixed(1)} s`).padStart(18);
  return [`${''.padEnd(wide)}${'raised after'.padStart(18)}${'seen whole in'.padStart(18)}${'all stands in'.padStart(18)}`, ...runs.map((r) => `${r.name.padEnd(wide)}${(r.met.raised === undefined ? 'never' : `${r.met.raised.toFixed(1)} s`).padStart(18)}${since(r, 'seen whole')}${since(r, 'all of it stands')}`)].join('\n');
}

async function started(name, exe, city, own, seconds, folder) {
  const pictures = path.join(folder, name.replace(/\W+/g, '-')), log = path.join(pictures, 'game.log'), from = Date.now(), met = {};
  mkdirSync(pictures, { recursive: true });
  const game = startGame(playing(normalGame, [...cityFlags, '-made-islands', '-aboard', '-sail-in', city, '-sail-in-at-once', '-city-stands', pictures, ...own, '-logFile', log, '-screen-width', '1920', '-screen-height', '1080', '-screen-fullscreen', '0']), { game: exe });
  let text = '';
  while ((Date.now() - from) / 1000 < seconds && game.exitCode === null) {
    await new Promise((r) => setTimeout(r, 100));
    text = existsSync(log) ? readFileSync(log, 'utf8') : '';
    metIn(text, (Date.now() - from) / 1000, met);
    if (met['all of it stands'] !== undefined && !/CITY STANDS/.test(text)) break;
  }
  if (game.exitCode === null) {
    const gone = new Promise((r) => game.on('exit', r));
    game.kill('SIGKILL');
    await gone;
  }
  console.log(`\n${name}\n  ${lines(text).join('\n  ')}`);
  return { name, met };
}

async function main(args) {
  const own = args.includes('--') ? args.splice(args.indexOf('--')).slice(1) : [];
  const after = (flag, otherwise) => { const i = args.indexOf(flag); return i >= 0 ? args.splice(i, 2)[1] : otherwise; };
  const cities = after('--cities', 'chalk:1,giant:1').split(','), seconds = Number(after('--seconds', '300'));
  if (args.length < 1 || args.length > 2 || !(seconds > 0) || cities.some((c) => !/^\w+:\d+$/.test(c))) { console.log(usage); process.exitCode = 1; return; }
  await take('stands');
  const folder = mkdtempSync(path.join(tmpdir(), 'city-stands-')), runs = [];
  for (const [which, given] of args.entries()) {
    const build = path.resolve(given), exe = path.join(build, path.relative(here.folder, here.game)), kept = path.dirname(cacheOf(build)), aside = `${kept}.aside`;
    if (existsSync(aside)) throw new Error(`${aside} is left from a run that was cut short: put it back as ${kept} or take it away`);
    if (existsSync(kept)) renameSync(kept, aside);
    try {
      for (const city of cities) for (const turn of ['first', 'second']) runs.push(await started(`${args.length > 1 ? `${'AB'[which]} ` : ''}${city} ${turn}`, exe, city, own, seconds, folder));
    } finally {
      rmSync(kept, { recursive: true, force: true });
      if (existsSync(aside)) renameSync(aside, kept);
    }
  }
  console.log(`\n${args.map((a, i) => `${'AB'[i]} ${path.resolve(a)}`).join('\n')}\n\n${table(runs)}\n\nthe pictures: ${folder}`);
}

if (import.meta.url === pathToFileURL(process.argv[1] ?? '').href) main(process.argv.slice(2)).catch((e) => { console.log(`NOT measured: ${e.message}`); process.exit(1); });
