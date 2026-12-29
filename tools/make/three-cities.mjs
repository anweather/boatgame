#!/usr/bin/env node
// The three great cities made ready to be walked in, out of one build (node tools/make/build.mjs --mountain first; docs/work/walk-the-three-cities.md says what to look at): a copy of the build in a folder of its own (unity/Builds/three-cities unless said) with the cities' files and a file to double-click for each, laid there a city at a time as each is ready, the one above the clouds first (a minute), the one under the sea (3 minutes), the one in the cave last (2 minutes for its ways, 7 to 11 for its light), and after them the way up to the first from the harbour at its mountain's foot. The files go into that folder and never beside the build, so no release carries them. `eyes <city>` stands a scripted player at that city's eyes in that folder, with a picture and the frame's time at each, at the detail asked (0 low, 1 middle, 2 high): into eyes/<city>-<detail>. `files` makes the files alone, `flags` prints a city's own line for a Mac or the Editor. A file that is there already is kept unless --again is said: say it after a change to a city.
import { cpSync, existsSync, mkdirSync, readFileSync, rmSync, statSync, writeFileSync } from 'node:fs';
import { spawnSync } from 'node:child_process';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import { here, normalGame, playing, root, startGame, stopGames } from '../lib/machine.mjs';
import { take } from '../lib/lock.mjs';
import { readStamp } from '../lib/release-guards.mjs';

const kept = (tool, file, ...first) => ({ file, make: (to) => ['dotnet', ['run', '-c', 'Release', '--project', path.join(root, 'core', 'Islands'), '--', tool, ...first, to]] });
const own = (...script) => (to) => [process.execPath, [path.join(root, ...script), ...(to ? [to] : [])]];
const stops = ['peak-foot', 'peak-low-landing', 'peak-high-landing', ...Array.from({ length: 8 }, (_, i) => `peak-stair-${i + 1}`)];
export const Cities = [
  { name: 'clouds', flag: '-city-above-the-clouds', hour: '16.5', start: 'Stand in the city above the clouds', files: ['peak-hanging', 'peak-crown'].map((k) => kept('town-keep', `${k}.town`, k)) },
  { name: 'sea', flag: '-city-under-the-sea', hour: '12', start: 'Swim in the city under the sea', files: [kept('deep-keep', 'the-deep.town'), { file: 'the-deep.folk', before: own('tools', 'deep-page', 'make.mjs'), make: own('tools', 'deep-page', 'folk.mjs') }] },
  { name: 'cave', flag: '-city-in-the-cave', hour: '9.5', start: 'Walk in the city in the cave', files: [kept('hollow-ways-keep', 'hollow-ways.town'), kept('hollow-keep', 'hollow.town')] },
  { name: 'way-up', flag: '-city-above-the-clouds', own: ['-the-way-up'], hour: '11', start: 'Go up to the city above the clouds from its harbour', files: ['peak-hanging', 'peak-crown', ...stops].map((k) => kept('town-keep', `${k}.town`, k)) },
];
const usage = `node tools/make/three-cities.mjs [play] [<folder>] [--only ${Cities.map((c) => c.name).join(',')}] [--again] [-- <more of the game's own flags>] | eyes <city> [<folder>] [--detail 0] | files [<folder>] | flags`;

export const flagsOf = (city, more = []) => ['-aboard', city.flag, ...(city.own ?? []), '-new-game', ...(more.includes('-start-hour') ? [] : ['-start-hour', city.hour]), ...(more.includes('-day-minutes') ? [] : ['-day-minutes', '96']), ...more, '-not', 'first-day-waits'];

export const startOf = (city, more) => `@echo off
cd /d "%~dp0"
start "" "%~dp0Boat.exe" ${flagsOf(city, more).join(' ')} -save-folder "%~dp0save ${city.name}" -logFile "%~dp0save ${city.name}\\walk.log"
`.replace(/\n/g, '\r\n');

export const copied = (from) => !/DoNotShip|\.bat$|\.tour-built$|IslandCache/.test(from) && !/[\\/]Towns([\\/]|$)/.test(from);

const caveEyes = [1, 2, 6, 7, 9, 15, 21, 22, 23, 4], eyeHigh = 1.62;
export function caveLines(views) {
  return caveEyes.map((n) => views.find((v) => v.name.startsWith(`${n}-`))).flatMap((v) => [`say ${v.title}`, `hour ${v.hour}`, `at ${v.eye[0]} ${(v.eye[1] - eyeHigh).toFixed(2)} ${v.eye[2]}`, 'wait 10', `look ${v.at.join(' ')}`, `shot ${v.name}`, `fps ${v.name} 5`]);
}

const cloudEyes = { market: 12, through: 12, lipnoon: 12, street: 16.5, ledge: 16.5, door: 16.5, hollow: 16.9, narrow: 16.9, kite: 16.9, whole: 16.9, lipset: 17.5, seat: 18.7, blue: 18.7, lipnight: 21, marketnight: 21, wholenight: 21 };
export function cloudLines(seen) {
  const views = new Map(seen.map((s) => s.split(':')).map(([name, eye, at]) => [name, { eye: eye.split(',').map(Number), at: at.split(',').join(' ') }]));
  let hour = null;
  return Object.entries(cloudEyes).flatMap(([name, at]) => {
    const { eye, at: to } = views.get(name), turned = at !== hour;
    hour = at;
    return [...(turned ? [`hour ${at}`] : []), `at ${eye[0]} ${(eye[1] - eyeHigh).toFixed(2)} ${eye[2]}`, `look ${to}`, `wait ${turned ? 14 : 4}`, `look ${to}`, `shot ${name}`, `fps ${name} 4`];
  });
}

async function eyesOf(city, folder, detail, more) {
  const game = path.join(folder, 'Boat.exe'), into = path.join(folder, 'eyes', `${city.name}-${detail}`), tried = path.join(into, 'eyes.txt');
  if (!existsSync(game)) { console.log(`no ${game}: node tools/make/three-cities.mjs ${folder}`); return 1; }
  rmSync(into, { recursive: true, force: true });
  mkdirSync(into, { recursive: true });
  if (city.name === 'cave') writeFileSync(tried, `${caveLines(JSON.parse(readFileSync(path.join(root, 'tools/dark-bench/hollow-views.json'), 'utf8')).views).join('\n')}\n`);
  if (city.name === 'clouds') writeFileSync(tried, `${cloudLines(JSON.parse(readFileSync(path.join(root, 'docs/design/studies/city-from-ground/quarters/peak/views.json'), 'utf8')).seen).join('\n')}\n`);
  const by = { clouds: ['-cap-town-try', tried], sea: ['-the-deep-try', into], cave: ['-cap-town-try', tried] }[city.name];
  if (!by) { console.log(`${city.name} has no eyes of its own to stand at: walk it`); return 1; }
  await take('three-cities.mjs');
  const child = startGame(playing(normalGame, [...flagsOf(city, more).filter((w) => w !== '-new-game'), ...by, '-detail', detail, '-logFile', path.join(into, 'walk.log')]), { game, saves: `three-cities-${city.name}` });
  const began = Date.now();
  while (Date.now() - began < 12 * 60000 && child.exitCode === null) await new Promise((r) => setTimeout(r, 500));
  if (child.exitCode === null) console.log('stopped after 12 minutes');
  stopGames([child]);
  const log = path.join(into, 'walk.log');
  for (const l of new Set((existsSync(log) ? readFileSync(log, 'utf8') : '').split('\n').filter((l) => /^(TOWN|HOLLOW|DEEP|ROPE)|Exception|Error:/.test(l)))) console.log(l.trim().slice(0, 300));
  for (const f of ['said.txt', 'eyes.said.txt']) if (existsSync(path.join(into, f))) console.log(readFileSync(path.join(into, f), 'utf8').trim());
  console.log(`${into}: the pictures, what was said and walk.log`);
  return child.exitCode === 0 ? 0 : 1;
}

function filed(city, towns, again) {
  mkdirSync(towns, { recursive: true });
  for (const f of city.files) {
    const to = path.join(towns, f.file);
    if (existsSync(to) && !again) { console.log(`  ${f.file}: kept, ${(statSync(to).size / 1e6).toFixed(1)} MB (--again makes it anew)`); continue; }
    for (const [command, args] of [f.before?.(), f.make(to)].filter(Boolean)) {
      const r = spawnSync(command, args, { encoding: 'utf8', maxBuffer: 1 << 28 });
      if (r.status === 0) continue;
      console.log(`${r.stdout ?? ''}${r.stderr ?? r.error}`.slice(-3000));
      rmSync(to, { force: true });
      return false;
    }
    console.log(`  ${f.file}: made, ${(statSync(to).size / 1e6).toFixed(1)} MB`);
  }
  return true;
}

async function main(args) {
  const more = args.includes('--') ? args.splice(args.indexOf('--')).slice(1) : [];
  const again = args.includes('--again') && args.splice(args.indexOf('--again'), 1).length > 0;
  const only = args.includes('--only') ? args.splice(args.indexOf('--only'), 2)[1]?.split(',') : null;
  const detail = args.includes('--detail') ? args.splice(args.indexOf('--detail'), 2)[1] : '1';
  const what = ['play', 'files', 'flags', 'eyes'].includes(args[0]) ? args.shift() : 'play', stood = what === 'eyes' ? Cities.find((c) => c.name === args[0]) : null;
  if (stood) args.shift();
  const into = path.resolve(args[0] ?? path.join(root, 'unity', 'Builds', 'three-cities'));
  const cities = Cities.filter((c) => !only || only.includes(c.name));
  if (args.length > 1 || args[0]?.startsWith('-') || !cities.length || (what === 'eyes' && !stood)) { console.log(usage); return 1; }
  if (stood) return eyesOf(stood, into, detail, more);
  if (what === 'flags') { for (const c of cities) console.log(`${c.start}: ${flagsOf(c, more).join(' ')}`); return 0; }
  if (what === 'play') {
    const built = path.dirname(here.game);
    if (!existsSync(here.game)) { console.log(`no build at ${built}: node tools/make/build.mjs --mountain`); return 1; }
    if (!readStamp(built)?.mountain) console.log('this build was made without --mountain: the city above the clouds stands, but its mountain wears no cloud and none passes in front of it');
    mkdirSync(into, { recursive: true });
    rmSync(path.join(into, 'Boat_Data'), { recursive: true, force: true });
    cpSync(built, into, { recursive: true, filter: copied });
  }
  for (const c of cities) {
    console.log(c.start);
    if (!filed(c, path.join(into, 'Towns'), again)) return 1;
    if (what === 'files') continue;
    const save = path.join(into, `save ${c.name}`), settings = path.join(save, 'settings.txt');
    mkdirSync(save, { recursive: true });
    if (!existsSync(settings)) writeFileSync(settings, 'settings.fov=72\nsettings.fullscreen=1\n');
    writeFileSync(path.join(into, `${c.start}.cmd`), startOf(c, more));
    console.log(`  ready: double-click "${c.start}.cmd" in ${into}`);
  }
  return 0;
}

if (process.argv[1] && path.resolve(process.argv[1]) === fileURLToPath(import.meta.url)) process.exit(await main(process.argv.slice(2)));
