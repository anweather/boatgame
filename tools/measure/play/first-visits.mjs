#!/usr/bin/env node
// What one player alone feels the first time after an update (#1771, unity/docs/first-met.md): the finished build plays a walk to the village dock, ten minutes at home, a trip out from home (the raft led by one way in one weather each time, land/tries/first-trip.txt) and an arrival at a great city, everything new on, each with the driver's kept shaders set aside and then once more with what the last such run left; every stop over 100 ms is said with its place, what was being done and how much of it was drawing, and a run that did not play its story to the end is void. It starts the game, so it takes the graphics lock.
import { execFileSync } from 'node:child_process';
import { existsSync, mkdirSync, readFileSync, rmSync, writeFileSync } from 'node:fs';
import path from 'node:path';
import { bundleId, here, normalGame, playing, root, startGame, stopGames } from '../../lib/machine.mjs';
import { driverStore, driverStoreOf } from '../../lib/driver-store.mjs';
import { saidWhen, visitIn } from '../../lib/firstmet.mjs';
import { take } from '../../lib/lock.mjs';

const usage = `node tools/measure/play/first-visits.mjs <folder> [--only dock,home,trip,city,flown,ice,no-ice] [--fresh 2] [--kept 1] [--city bone:13] [--size 1920x1080] [--unlisted] [--after ice] [-- <the game's own flags>]
    --unlisted: also how many shader texts the driver was given that the build's own pack does not hold (DriverTextsTaken)
    flown: over Rik by day and by night at 70 and 40 m, and down in its streets; ice, no-ice: a minute at sea looking at the ice, and the other way
    --after: this story played first in each empty store, so that what it met is no longer new
    on the Mac only; the player's own driver's store is put back at the end (killed: node tools/measure/play/forms.mjs put-back)`;
const args = process.argv.slice(2), own = args.includes('--') ? args.splice(args.indexOf('--')).slice(1) : [];
const flag = (n, d) => { const i = args.indexOf(n); return i >= 0 ? args.splice(i, 2)[1] : d; };
const counts = args.includes('--unlisted') && args.splice(args.indexOf('--unlisted'), 1).length > 0;
const only = flag('--only', 'dock,home,trip,city').split(','), fresh = Number(flag('--fresh', '2')), again = Number(flag('--kept', '1'));
const after = flag('--after', '');
const city = flag('--city', 'bone:13'), [width, height] = flag('--size', '1920x1080').split('x');
if (!args[0] || args[0].startsWith('-') || process.platform !== 'darwin') { console.log(usage); process.exit(1); }
const out = path.resolve(args[0]), settings = readFileSync(path.join(root, 'unity/ProjectSettings/ProjectSettings.asset'), 'utf8');
mkdirSync(out, { recursive: true });

const tried = (name) => (folder) => {
  const file = path.join(folder, 'try.txt');
  writeFileSync(file, readFileSync(path.join(root, `tools/measure/land/tries/${name}.txt`), 'utf8'));
  return ['-home-try', file];
};
const quits = (log, folder, exited) => exited;
const whole = (folder, ...marks) => { const s = said(folder); return [/: done/, /stuck 0 times/, ...marks].every((m) => m.test(s)) && !/NOT aboard/.test(s); };

const stories = {
  dock: { asks: tried('first-dock'), ends: quits, played: (log, folder) => whole(folder, /go d:0,-1\.2/), minutes: 10 },
  home: { asks: tried('home-ten'), ends: quits, played: (log, folder) => whole(folder, /under rain: .*rain 0\.[1-9]/, /under own/), minutes: 20 },
  trip: { asks: (folder) => ['-made-islands', ...tried('first-trip')(folder)], ends: quits, played: (log, folder) => whole(folder, /led -1200 2800 4 at hour/), minutes: 30 },
  flown: { asks: (folder) => ['-made-islands', ...tried('rik-flown')(folder)], ends: quits, played: (log, folder) => whole(folder) && /^CITY laid in the sailing world/m.test(log), minutes: 20 },
  ice: { asks: (folder) => ['-made-islands', ...tried('ice-in-sight')(folder)], ends: quits, played: (log, folder) => whole(folder), minutes: 10 },
  'no-ice': { asks: (folder) => ['-made-islands', ...tried('no-ice-in-sight')(folder)], ends: quits, played: (log, folder) => whole(folder), minutes: 10 },
  city: {
    asks: (folder) => ['-made-islands', '-aboard', '-sail-in', city, '-sail-in-measure', folder],
    ends: quits,
    played: (log) => /SAIL IN arrived/.test(log) && /^CITY laid in the sailing world/m.test(log),
    but: (log) => (/stepped onto the quay/.test(log) ? '' : ' (at the quay, but not up onto it)'),
    minutes: 25,
  },
};

function said(folder) { const f = path.join(folder, 'try.said.txt'); return existsSync(f) ? readFileSync(f, 'utf8') : ''; }

const inFront = () => { try { return execFileSync('sh', ['-c', 'lsappinfo info -only bundleid "$(lsappinfo front)"'], { encoding: 'utf8' }).includes(bundleId(settings)); } catch { return false; } };

async function play(name, folder) {
  const story = stories[name], log = path.join(folder, 'game.log'), began = Date.now();
  rmSync(folder, { recursive: true, force: true });
  mkdirSync(folder, { recursive: true });
  const game = startGame(playing(normalGame, [...story.asks(folder), '-logFile', log, '-screen-width', width, '-screen-height', height, '-screen-fullscreen', '0', ...(counts ? ['-take-texts', 'unlisted'] : []), ...own]), { saves: `first-visits-${name}` });
  let text = '', front = 0, looks = 0;
  while (Date.now() - began < story.minutes * 60000) {
    await new Promise((r) => setTimeout(r, 2000));
    text = existsSync(log) ? readFileSync(log, 'utf8') : '';
    if (/START one can move/.test(text)) { looks++; front += inFront() ? 1 : 0; }
    if (story.ends(text, folder, game.exitCode !== null)) break;
  }
  if (game.exitCode === null) { game.kill('SIGTERM'); await new Promise((r) => setTimeout(r, 3000)); }
  stopGames([game]);
  text = readFileSync(log, 'utf8');
  const v = visitIn(text, { said: saidWhen(said(folder)) }), faults = (text.match(/^\w*Exception/gm) ?? []).length;
  return { ...v, warm: text.match(/^(?:WARM AHEAD|TEXTS UNLISTED) .*$/gm) ?? [], played: story.played(text, folder), but: story.but?.(text) ?? '', front: looks ? front / looks : 0, faults, minutes: (Date.now() - began) / 60000 };
}

function told(run, v) {
  const all = v.stops.reduce((n, s) => n + s.ms, 0), long = Math.max(0, ...v.stops.map((s) => s.ms));
  console.log(`\n${run}: ${v.played ? `played to its end${v.but}` : 'VOID, its story was not played'}; ${v.minutes.toFixed(1)} minutes, in front ${Math.round(v.front * 100)}% of them, ${v.faults} exceptions; one can move ${v.moves ?? '?'} s after the click; ${v.stops.length} stops over 100 ms, ${all} ms in all, the longest ${long}`);
  if (counts && !v.warm.some((l) => l.startsWith('TEXTS UNLISTED'))) console.log('  VOID as a count of what no list held: the build said nothing of it');
  for (const l of v.warm) console.log(`  ${l}`);
  for (const s of v.stops) console.log(`  ${s.ms} ms at ${s.at} s, drawing ${Math.round(s.render)}, at (${s.where}), ${s.during.slice(0, 70)}; ${s.fresh.slice(0, 600)}`);
}

await take('first-visits.mjs');
const store = driverStore(driverStoreOf(bundleId(settings))), found = [];
if (!existsSync(here.game)) { console.log('no build: node tools/make/build.mjs first'); process.exit(1); }
for (const name of only) for (let r = 1; r <= fresh + again; r++) {
  if (r <= fresh || r === 1) store.empty();
  if (after && r <= fresh) {
    const before = `${name}-before-${r}`, first = await play(after, path.join(out, before));
    found.push({ run: before, ...first });
    told(`${before}, ${after}`, first);
  }
  const run = `${name}-${r <= fresh ? 'fresh' : 'kept'}-${r <= fresh ? r : r - fresh}`, v = await play(name, path.join(out, run));
  found.push({ run, ...v });
  told(run, v);
  writeFileSync(path.join(out, 'visits.json'), JSON.stringify(found, null, 1));
}
process.exit(found.every((v) => v.played) ? 0 : 1);
