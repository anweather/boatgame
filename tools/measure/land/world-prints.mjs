#!/usr/bin/env node
// Do two builds make the same world, to the last bit? (#1791) Each build started with -world-prints says the prints of its worlds (the islands' places and the sites, home, the starting village, the isle nearest home, a great city: Scripts/City/Game/WorldPrint.cs), which are set beside each other and, for the game of before, beside those the core keeps (core/Tests.Integration.Islands/RaisedTheSameTests.cs); of what differs the first part is named. Needs a build, for what a player's machine works out is asked of the player's own code.
import { existsSync, mkdirSync, readFileSync, readdirSync } from 'node:fs';
import path from 'node:path';
import { pathToFileURL } from 'node:url';
import { here, normalGame, oldGame, playing, root, startGame, stopGames } from '../../lib/machine.mjs';

const usage = `node tools/measure/land/world-prints.mjs <folder> [--seeds 1,2,3,13] [--build <a build's folder>] [--beside <another build's folder>] [--as-played] [--trace]
  <folder>      where each build's log is left
  --beside      another build, set beside the first; without it the first is set beside the kept prints alone
  --as-played   with everything new on, as players have it (no kept prints are of that)
  --trace       every number written out too (<folder>/one, <folder>/other; about 100 MB a world), and of two builds the first that differs named
exits 1 when anything differs`;

export const readPrints = (log) => new Map([...log.matchAll(/^WORLD (PRINT|PART) (\d+) ([^:]+): ([0-9a-f]{16})$/gm)].map(([, kind, seed, what, print]) => [`${kind === 'PART' ? 'part ' : ''}${seed} ${what}`, print]));

export function keptPrints(tests) {
  const list = (name) => [...(new RegExp(`string\\[\\] ${name} =\\s*\\{([^}]*)\\}`).exec(tests)?.[1] ?? '').matchAll(/"([0-9a-f]{16})"/g)].map((m) => m[1]);
  return new Map([['home', 'Homes'], ['isle', 'Isles'], ['city', 'Cities']].flatMap(([what, name]) => list(name).map((print, i) => [`${i + 1} ${what}`, print])));
}

export function differing(one, other) {
  const wholes = [...one.keys()].filter((k) => !k.startsWith('part ') && other.has(k));
  return { compared: wholes.length, off: wholes.filter((k) => one.get(k) !== other.get(k)).map((k) => ({ what: k, one: one.get(k), other: other.get(k), first: [...one.keys()].find((p) => p.startsWith(`part ${k}, `) && other.has(p) && one.get(p) !== other.get(p))?.slice(`part ${k}, `.length) ?? null })) };
}

export const said = (names, { compared, off }) => [`${names}: ${compared - off.length} of ${compared} prints the same`, ...off.map((d) => `  ${d.what} differs, ${d.one} and ${d.other}${d.first ? `, first in its ${d.first}` : ''}`)].join('\n');

export function tracedIn(trace) {
  const rows = readFileSync(`${trace}.names`, 'utf8').trimEnd().split('\n').map((l) => [Number(l.slice(0, l.indexOf(' '))), l.slice(l.indexOf(' ') + 1)]);
  return { rows, bytes: readFileSync(`${trace}.bytes`) };
}

export function firstSaid(one, other) {
  let at = 0;
  while (at + 4 <= Math.min(one.bytes.length, other.bytes.length) && one.bytes.readInt32LE(at) === other.bytes.readInt32LE(at)) at += 4;
  if (at + 4 > one.bytes.length && one.bytes.length === other.bytes.length) return 'every number the same';
  const row = one.rows.filter(([from]) => from <= at).at(-1), said = ({ bytes }) => (at + 4 <= bytes.length ? `${bytes.readFloatLE(at)} (${bytes.readInt32LE(at)})` : 'nothing');
  return `the first number that differs is ${row[1]}, ${(at - row[0]) / 4} on: ${said(one)} and ${said(other)}`;
}

async function printsOf(build, folder, name, seeds, asPlayed, trace) {
  if (trace) mkdirSync(path.join(folder, name), { recursive: true });
  const log = path.join(folder, `${name}.log`), from = Date.now();
  const game = startGame(playing(oldGame, [...(asPlayed ? [normalGame] : []), '-world-prints', seeds, '-no-island-cache', ...(trace ? ['-world-prints-trace', path.join(folder, name)] : []), '-logFile', log, '-screen-width', '640', '-screen-height', '360', '-screen-fullscreen', '0']), { game: path.join(build, path.relative(here.folder, here.game)) });
  const text = () => (existsSync(log) ? readFileSync(log, 'utf8') : '');
  while (!/^WORLD PRINTS said/m.test(text()) && game.exitCode === null && game.signalCode === null && Date.now() - from < 1200000) await new Promise((r) => setTimeout(r, 500));
  stopGames([game]);
  if (!/^WORLD PRINTS said/m.test(text())) throw new Error(`${build} did not say its worlds: ${log}`);
  console.log(`${name}: ${seeds} said in ${Math.round((Date.now() - from) / 1000)} s`);
  return readPrints(text());
}

async function main(args) {
  const flag = (name) => { const i = args.indexOf(name); return i >= 0 ? args[i + 1] : undefined; };
  if (!args[0] || args[0].startsWith('-')) { console.log(usage); process.exit(args.length ? 0 : 1); }
  const folder = path.resolve(args[0]), seeds = flag('--seeds') ?? '1,2,3,13', asPlayed = args.includes('--as-played'), trace = args.includes('--trace');
  mkdirSync(folder, { recursive: true });
  const one = await printsOf(path.resolve(flag('--build') ?? here.folder), folder, 'one', seeds, asPlayed, trace);
  const all = [];
  if (!asPlayed) all.push(['the build and the kept prints', differing(one, keptPrints(readFileSync(path.join(root, 'core', 'Tests.Integration.Islands', 'RaisedTheSameTests.cs'), 'utf8')))]);
  if (flag('--beside')) all.push(['the two builds', differing(one, await printsOf(path.resolve(flag('--beside')), folder, 'other', seeds, asPlayed, trace))]);
  for (const [names, d] of all) console.log(said(names, d));
  if (trace && flag('--beside')) for (const f of readdirSync(path.join(folder, 'one')).filter((f) => f.endsWith('.names'))) console.log(`  ${f.slice(0, -6)}: ${firstSaid(...['one', 'other'].map((n) => tracedIn(path.join(folder, n, f.slice(0, -6)))))}`);
  process.exit(all.every(([, d]) => d.compared > 0 && d.off.length === 0) ? 0 : 1);
}

if (import.meta.url === pathToFileURL(process.argv[1] ?? '').href) main(process.argv.slice(2)).catch((e) => { console.log(e.message); process.exit(1); });
