#!/usr/bin/env node
// The files that make a player's first start as quick as the second (#1708): starts the fresh build in a new game as a player does, waits until it has written what it worked out of home (IslandCache/rock), of the islands near it (IslandCache/<the code's print>) and all of the first two a crew comes to (-keep-first-islands, brief 572: 4 MB), puts that in the build (StreamingAssets/IslandCache), and starts it again with an empty folder, as often as a start still works something out, so that a player's first works out nothing. Run after build.mjs and before release.mjs, on each platform for its own build (on the Mac with the shaders' texts for its driver, driver-texts.mjs): the files are named by the build's own code, so another build's are not found and are worked out as before.
import { cpSync, existsSync, mkdirSync, readFileSync, readdirSync, renameSync, rmSync, statSync } from 'node:fs';
import { tmpdir } from 'node:os';
import path from 'node:path';
import { pathToFileURL } from 'node:url';
import { here, normalGame, playing, startGame } from '../lib/machine.mjs';
import { shippedSaid, shipTexts } from './driver-texts.mjs';
import { appIn, signed, whyNot } from './code-together.mjs';

const usage = `node tools/make/island-files.mjs [--build <folder>] [--cache <folder>] [--paintings | --islands | --cities [chalk:1,...]]
  --build <folder>  the built game's folder (default this machine's build)
  --cache <folder>  where the game writes them (default: IslandCache/rock beside Boat.exe; on the Mac under the game's name in the temporary files; the log's "ISLANDS kept in" line says)
  --paintings       only the kit's paintings (StreamingAssets/Paintings), not the islands' files
  --islands         only the islands' files, the paintings left as they lie in the build
  --cities          only the great cities made land first, each started with the cities' switches until it stands: its island and its buildings' far-off shapes (StreamingAssets/CityShapes); those of chosen.txt when none is named
What the player's own folder held is put back when it is done.`;

const ending = '.rock', isle = '.island';
const rest = (ms) => new Promise((done) => setTimeout(done, ms));

export const shippedIn = (folder, platform = process.platform) => (platform === 'darwin'
  ? path.join(folder, 'Boat.app', 'Contents', 'Resources', 'Data', 'StreamingAssets', 'IslandCache')
  : path.join(folder, 'Boat_Data', 'StreamingAssets', 'IslandCache'));

export const cacheOf = (folder, platform = process.platform, temporary = tmpdir(), game) => (platform === 'darwin'
  ? path.join(temporary, game ?? here.settings.domain, 'IslandCache', 'rock')
  : path.join(folder, 'IslandCache', 'rock'));

export function filesIn(folder) {
  if (!existsSync(folder)) return [];
  return readdirSync(folder).sort().map((name) => ({ name, size: statSync(path.join(folder, name)).size }));
}

export const islesIn = (kept) => (!existsSync(kept) ? [] : readdirSync(kept, { withFileTypes: true })
  .filter((d) => d.isDirectory() && /^[0-9a-f]{16}$/.test(d.name))
  .flatMap((d) => filesIn(path.join(kept, d.name)).filter((f) => f.name.endsWith(isle)).map((f) => ({ ...f, name: `${d.name}/${f.name}` }))));

const said = (files) => files.map((f) => `${f.name} ${f.size}`).join('\n');
const whole = (files) => files.length > 0 && files.every((f) => f.name.endsWith(ending));

export const FirstIslands = 2;

export const homeStands = (log) => existsSync(log) && /ISLAND RAISED High/.test(readFileSync(log, 'utf8'));

export const firstIslandsKept = (log) => existsSync(log) && /ISLANDS kept ahead/.test(readFileSync(log, 'utf8'));

async function written({ game, cache, kept, stands, quietMs, mostMs }) {
  const from = Date.now();
  let last = '', since = from;
  while (Date.now() - from < mostMs) {
    await rest(Math.min(500, quietMs / 4));
    if (game.exitCode !== null) throw new Error(`the game ended by itself (${game.exitCode}) before its files were written`);
    const files = filesIn(cache), now = said([...files, ...islesIn(kept)]);
    if (now !== last || !stands()) { last = now; since = Date.now(); }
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

export const Starts = 5;

export async function shipIslandFiles({ start, cache, shipped, stands = () => true, quietMs = 15000, mostMs = 300000, starts = Starts }) {
  const kept = path.dirname(cache), aside = `${kept}.aside`;
  if (existsSync(aside)) throw new Error(`${aside} is left from a run that was cut short: put it back as ${kept} or take it away`);
  if (existsSync(kept)) renameSync(kept, aside);
  rmSync(shipped, { recursive: true, force: true });
  let done = false;
  try {
    let tookMs = 0;
    for (let turn = 1; !done; turn++) {
      const game = start();
      try {
        if (turn === 1) tookMs = await written({ game, cache, kept, stands, quietMs, mostMs });
        else await anew({ game, cache, forMs: tookMs });
      } finally { await ended(game); }
      const fresh = filesIn(cache).filter((f) => f.name.endsWith(ending)), isles = islesIn(kept);
      done = fresh.length + isles.length === 0;
      if (fresh.length && turn === starts) throw new Error(`with the files in the build it still worked out ${fresh.length} on its start ${turn}: ${fresh.map((f) => f.name).join(', ')}`);
      if (turn === starts) done = true;
      for (const f of fresh) cpSync(path.join(cache, f.name), path.join(shipped, f.name));
      for (const f of isles) cpSync(path.join(kept, f.name), path.join(shipped, f.name));
      rmSync(kept, { recursive: true, force: true });
    }
    return { files: [...filesIn(shipped).filter((f) => f.name.endsWith(ending)), ...islesIn(shipped)], tookMs };
  } finally {
    if (!done) rmSync(shipped, { recursive: true, force: true });
    rmSync(kept, { recursive: true, force: true });
    if (existsSync(aside)) renameSync(aside, kept);
  }
}

export const paintingsOf = (cache) => path.join(path.dirname(cache), 'paintings');
export const paintingsIn = (shipped) => path.join(path.dirname(shipped), 'Paintings');

export async function shipPaintings({ start, kept, shipped, mostMs = 300000 }) {
  const aside = `${kept}.aside`;
  if (existsSync(aside)) throw new Error(`${aside} is left from a run that was cut short: put it back as ${kept} or take it away`);
  if (existsSync(kept)) renameSync(kept, aside);
  rmSync(shipped, { recursive: true, force: true });
  const from = Date.now(), done = () => (existsSync(kept) ? readdirSync(kept).map((code) => path.join(kept, code)).find((folder) => existsSync(path.join(folder, 'paintings.txt'))) : null);
  try {
    const game = start();
    let folder;
    try {
      while (!(folder = done())) {
        await rest(Math.min(500, mostMs / 8));
        if (game.exitCode !== null && !done()) throw new Error(`the game ended by itself (${game.exitCode}) before its paintings were made`);
        if (Date.now() - from > mostMs) throw new Error(`no paintings in ${kept} after ${Math.round(mostMs / 1000)} s`);
      }
    } finally { await ended(game); }
    const files = filesIn(folder).filter((f) => f.name.endsWith('.paint'));
    if (!files.length) throw new Error(`no paintings in ${folder}`);
    mkdirSync(shipped, { recursive: true });
    for (const f of files) cpSync(path.join(folder, f.name), path.join(shipped, f.name));
    return { files, tookMs: Date.now() - from };
  } finally {
    rmSync(kept, { recursive: true, force: true });
    if (existsSync(aside)) renameSync(aside, kept);
  }
}

export const shapesIn = (shipped) => path.join(path.dirname(shipped), 'CityShapes');

export const cityFlags = ['-land-first', '-paved-streets', '-squares-lived-in', '-chalk-houses', '-city-houses-whole'];

export const citiesChosen = (chosen) => chosen.split('\n').map((l) => /^([a-z]+)\/(\d+)\/\d+\//.exec(l)).filter(Boolean).map(([, kind, world]) => `${kind}:${world}`);

export function cityStands(log) {
  const said = existsSync(log) ? readFileSync(log, 'utf8') : '';
  return /^CITY laid: /m.test(said) && /^CITY its far-off shapes came/m.test(said);
}

const shapesOf = (kept) => (!existsSync(path.join(kept, 'paintings')) ? [] : readdirSync(path.join(kept, 'paintings')).flatMap((code) => filesIn(path.join(kept, 'paintings', code, 'cities')).filter((f) => f.name.endsWith('.bin')).map((f) => ({ ...f, name: `${code}/${f.name}`, from: path.join(kept, 'paintings', code, 'cities', f.name) }))));

export async function shipCities({ cities, start, stands, cache, shipped, mostMs = 600000 }) {
  const kept = path.dirname(cache), aside = `${kept}.aside`, shapes = shapesIn(shipped), from = Date.now(), files = [];
  if (existsSync(aside)) throw new Error(`${aside} is left from a run that was cut short: put it back as ${kept} or take it away`);
  if (existsSync(kept)) renameSync(kept, aside);
  rmSync(shapes, { recursive: true, force: true });
  let done = false;
  try {
    for (const city of cities) {
      const game = start(city), began = Date.now();
      try {
        while (!stands(city)) {
          await rest(Math.min(500, mostMs / 8));
          if (game.exitCode !== null) throw new Error(`the game ended by itself (${game.exitCode}) before ${city} stood`);
          if (Date.now() - began > mostMs) throw new Error(`${city} does not stand after ${Math.round(mostMs / 1000)} s`);
        }
      } finally { await ended(game); }
      const made = [...islesIn(kept).map((f) => ({ ...f, from: path.join(kept, f.name), to: path.join(shipped, f.name) })), ...shapesOf(kept).map((f) => ({ ...f, to: path.join(shapes, f.name) }))];
      for (const f of made) {
        if (existsSync(f.to)) continue;
        cpSync(f.from, f.to);
        files.push({ name: f.name, size: f.size });
      }
      rmSync(kept, { recursive: true, force: true });
    }
    done = true;
    return { files, tookMs: Date.now() - from };
  } finally {
    if (!done) rmSync(shapes, { recursive: true, force: true });
    rmSync(kept, { recursive: true, force: true });
    if (existsSync(aside)) renameSync(aside, kept);
  }
}

async function main(args) {
  if (args.includes('--help') || args.includes('-h')) { console.log(usage); return; }
  const flag = (name) => { const i = args.indexOf(name); return i >= 0 ? args[i + 1] : undefined; };
  const build = path.resolve(flag('--build') ?? here.folder);
  const exe = path.join(build, path.relative(here.folder, here.game)), shipped = shippedIn(build);
  const cache = path.resolve(flag('--cache') ?? cacheOf(build)), sizeOf = (all) => (all.reduce((sum, f) => sum + f.size, 0) / 1048576).toFixed(1);
  const painted = args.includes('--islands') ? null : await shipPaintings({ start: () => startGame(playing(normalGame, ['-paint-files']), { game: exe }), kept: paintingsOf(cache), shipped: paintingsIn(shipped) });
  if (painted) console.log(`${painted.files.length} paintings, ${sizeOf(painted.files)} MB, in ${paintingsIn(shipped)}, in ${Math.round(painted.tookMs / 1000)} s`);
  const signs = () => { if (process.platform === 'darwin') console.log(signed(appIn(build))); };
  if (args.includes('--paintings')) { signs(); return; }
  const log = path.join(tmpdir(), `island-files-${process.pid}.log`);
  if (args.includes('--cities')) {
    const named = flag('--cities'), cities = named && !named.startsWith('--') ? named.split(',') : citiesChosen(readFileSync(new URL('../../unity/Assets/Resources/CityRecipes/chosen.txt', import.meta.url), 'utf8'));
    const start = (city) => { rmSync(log, { force: true }); return startGame(playing(normalGame, ['-city', '-city-at', city, ...cityFlags, '-logFile', log]), { game: exe }); };
    const { files, tookMs } = await shipCities({ cities, start, stands: () => cityStands(log), cache, shipped });
    rmSync(log, { force: true });
    signs();
    console.log(`${cities.length} cities, ${files.length} files, ${sizeOf(files)} MB, in ${shipped} and ${shapesIn(shipped)}, in ${Math.round(tookMs / 1000)} s`);
    return;
  }
  const start = () => { rmSync(log, { force: true }); return startGame(playing(normalGame, ['-keep-first-islands', String(FirstIslands), '-logFile', log]), { game: exe }); };
  const { files, tookMs } = await shipIslandFiles({ start, cache, shipped, stands: () => homeStands(log) && firstIslandsKept(log) });
  rmSync(log, { force: true });
  if (process.platform === 'darwin') console.log(shippedSaid(await shipTexts(build)));
  signs();
  console.log(`${files.length} files, ${sizeOf(files)} MB, in ${shipped}; written ${Math.round(tookMs / 1000)} s after the click, and none again on the last start`);
}

if (import.meta.url === pathToFileURL(process.argv[1] ?? '').href) main(process.argv.slice(2)).catch((e) => { console.log(`NOT put in the build: ${whyNot(e)}`); process.exit(1); });
