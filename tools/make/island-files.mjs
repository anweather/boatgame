#!/usr/bin/env node
// The files that make a player's first start as quick as the second (#1708): starts the fresh build in a new game as a player does, waits until it has written what it worked out of home (IslandCache/rock), puts that in the build (StreamingAssets/IslandCache), and starts it again with an empty folder to see that nothing is worked out anew. Run after build.mjs and before release.mjs, on each platform for its own build: the files are named by the build's own code, so another build's are not found and are worked out as before.
import { cpSync, existsSync, mkdirSync, readdirSync, renameSync, rmSync, statSync } from 'node:fs';
import { execFileSync } from 'node:child_process';
import { homedir } from 'node:os';
import path from 'node:path';
import { pathToFileURL } from 'node:url';
import { companyOf, here, normalGame, startGame } from '../lib/machine.mjs';

const usage = `node tools/make/island-files.mjs [--build <folder>] [--cache <folder>]
  --build <folder>  the built game's folder (default this machine's build)
  --cache <folder>  where the game writes them (default: IslandCache/rock beside Boat.exe; on the Mac in the player's Caches; the log's "ISLANDS kept in" line says)
What the player's own folder held is put back when it is done.`;

const ending = '.rock';
const rest = (ms) => new Promise((done) => setTimeout(done, ms));

export const shippedIn = (folder, platform = process.platform) => (platform === 'darwin'
  ? path.join(folder, 'Boat.app', 'Contents', 'Resources', 'Data', 'StreamingAssets', 'IslandCache')
  : path.join(folder, 'Boat_Data', 'StreamingAssets', 'IslandCache'));

export const cacheOf = (folder, platform = process.platform, home = homedir()) => (platform === 'darwin'
  ? path.join(home, 'Library', 'Caches', companyOf(), 'Boat', 'IslandCache', 'rock')
  : path.join(folder, 'IslandCache', 'rock'));

export function filesIn(folder) {
  if (!existsSync(folder)) return [];
  return readdirSync(folder).sort().map((name) => ({ name, size: statSync(path.join(folder, name)).size }));
}

const said = (files) => files.map((f) => `${f.name} ${f.size}`).join('\n');
const whole = (files) => files.length > 0 && files.every((f) => f.name.endsWith(ending));

async function written({ game, cache, quietMs, mostMs }) {
  const from = Date.now();
  let last = '', since = from;
  while (Date.now() - from < mostMs) {
    await rest(Math.min(500, quietMs / 4));
    if (game.exitCode !== null) throw new Error(`the game ended by itself (${game.exitCode}) before its files were written`);
    const files = filesIn(cache), now = said(files);
    if (now !== last) { last = now; since = Date.now(); }
    if (whole(files) && Date.now() - since >= quietMs) return Date.now() - from;
  }
  throw new Error(`no whole files in ${cache} after ${Math.round(mostMs / 1000)} s`);
}

async function anew({ game, cache, forMs }) {
  const from = Date.now();
  while (Date.now() - from < forMs) {
    await rest(Math.min(500, forMs / 4));
    if (game.exitCode !== null) throw new Error(`the game ended by itself (${game.exitCode}) on its second start`);
  }
  return filesIn(cache);
}

const ended = (game) => new Promise((done) => {
  if (game.exitCode !== null || game.signalCode) { done(); return; }
  game.on('exit', done);
  game.kill('SIGKILL');
});

export async function shipIslandFiles({ start, cache, shipped, quietMs = 15000, mostMs = 300000 }) {
  const aside = `${cache}.aside`;
  if (existsSync(aside)) throw new Error(`${aside} is left from a run that was cut short: put it back as ${cache} or take it away`);
  if (existsSync(cache)) renameSync(cache, aside);
  rmSync(shipped, { recursive: true, force: true });
  let done = false;
  try {
    let game = start(), tookMs;
    try { tookMs = await written({ game, cache, quietMs, mostMs }); } finally { await ended(game); }
    const files = filesIn(cache);
    mkdirSync(shipped, { recursive: true });
    for (const f of files) cpSync(path.join(cache, f.name), path.join(shipped, f.name));
    rmSync(cache, { recursive: true, force: true });
    game = start();
    let again;
    try { again = await anew({ game, cache, forMs: tookMs }); } finally { await ended(game); }
    if (again.length) throw new Error(`with the files in the build it still worked out ${again.length}: ${again.map((f) => f.name).join(', ')}`);
    done = true;
    return { files, tookMs };
  } finally {
    if (!done) rmSync(shipped, { recursive: true, force: true });
    rmSync(cache, { recursive: true, force: true });
    if (existsSync(aside)) renameSync(aside, cache);
  }
}

async function main(args) {
  if (args.includes('--help') || args.includes('-h')) { console.log(usage); return; }
  const flag = (name) => { const i = args.indexOf(name); return i >= 0 ? args[i + 1] : undefined; };
  const build = path.resolve(flag('--build') ?? here.folder);
  const exe = path.join(build, path.relative(here.folder, here.game)), shipped = shippedIn(build);
  const { files, tookMs } = await shipIslandFiles({ start: () => startGame([normalGame], { game: exe }), cache: path.resolve(flag('--cache') ?? cacheOf(build)), shipped });
  if (process.platform === 'darwin') execFileSync('codesign', ['--force', '--deep', '--sign', '-', path.join(build, 'Boat.app')], { stdio: 'inherit' });
  console.log(`${files.length} files, ${(files.reduce((sum, f) => sum + f.size, 0) / 1048576).toFixed(1)} MB, in ${shipped}; written ${Math.round(tookMs / 1000)} s after the click, and none again on a second start`);
}

if (import.meta.url === pathToFileURL(process.argv[1] ?? '').href) main(process.argv.slice(2)).catch((e) => { console.log(`NOT put in the build: ${e.message}`); process.exit(1); });
