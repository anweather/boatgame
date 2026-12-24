#!/usr/bin/env node
// The three great cities made ready to be walked in, out of one build (node tools/make/build.mjs --mountain first; docs/work/walk-the-three-cities.md says what to look at): a copy of the build in a folder of its own (unity/Builds/three-cities unless said) with the cities' files and a file to double-click for each, laid there a city at a time as each is ready, the one above the clouds first (20 s), the one under the sea (3 minutes), the one in the cave last (2 minutes for its ways, 7 to 11 for its light). The files go into that folder and never beside the build, so no release carries them. `files` makes the files alone, `flags` prints a city's own line for a Mac or the Editor. A file that is there already is kept unless --again is said: say it after a change to a city.
import { cpSync, existsSync, mkdirSync, rmSync, statSync, writeFileSync } from 'node:fs';
import { spawnSync } from 'node:child_process';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import { here, root } from '../lib/machine.mjs';
import { readStamp } from '../lib/release-guards.mjs';

const kept = (tool, file, ...first) => ({ file, make: (to) => ['dotnet', ['run', '-c', 'Release', '--project', path.join(root, 'core', 'Islands'), '--', tool, ...first, to]] });
const own = (...script) => (to) => [process.execPath, [path.join(root, ...script), ...(to ? [to] : [])]];
export const Cities = [
  { name: 'clouds', flag: '-city-above-the-clouds', hour: '16.5', start: 'Stand in the city above the clouds', files: [kept('town-keep', 'peak-hanging.town', 'peak-hanging')] },
  { name: 'sea', flag: '-city-under-the-sea', hour: '12', start: 'Swim in the city under the sea', files: [kept('deep-keep', 'the-deep.town'), { file: 'the-deep.folk', before: own('tools', 'deep-page', 'make.mjs'), make: own('tools', 'deep-page', 'folk.mjs') }] },
  { name: 'cave', flag: '-city-in-the-cave', hour: '9.5', start: 'Walk in the city in the cave', files: [kept('hollow-ways-keep', 'hollow-ways.town'), kept('hollow-keep', 'hollow.town')] },
];
const usage = `node tools/make/three-cities.mjs [play] [<folder>] [--only ${Cities.map((c) => c.name).join(',')}] [--again] [-- <more of the game's own flags>] | files [<folder>] | flags`;

export const flagsOf = (city, more = []) => ['-aboard', city.flag, '-new-game', ...(more.includes('-start-hour') ? [] : ['-start-hour', city.hour]), ...(more.includes('-day-minutes') ? [] : ['-day-minutes', '96']), ...more, '-not', 'first-day-waits'];

export const startOf = (city, more) => `@echo off
cd /d "%~dp0"
start "" "%~dp0Boat.exe" ${flagsOf(city, more).join(' ')} -save-folder "%~dp0save ${city.name}" -logFile "%~dp0save ${city.name}\\walk.log"
`.replace(/\n/g, '\r\n');

export const copied = (from) => !/DoNotShip|\.bat$|\.tour-built$|IslandCache/.test(from) && !/[\\/]Towns([\\/]|$)/.test(from);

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

function main(args) {
  const more = args.includes('--') ? args.splice(args.indexOf('--')).slice(1) : [];
  const again = args.includes('--again') && args.splice(args.indexOf('--again'), 1).length > 0;
  const only = args.includes('--only') ? args.splice(args.indexOf('--only'), 2)[1]?.split(',') : null;
  const what = ['play', 'files', 'flags'].includes(args[0]) ? args.shift() : 'play', into = path.resolve(args[0] ?? path.join(root, 'unity', 'Builds', 'three-cities'));
  const cities = Cities.filter((c) => !only || only.includes(c.name));
  if (args.length > 1 || args[0]?.startsWith('-') || !cities.length) { console.log(usage); return 1; }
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

if (process.argv[1] && path.resolve(process.argv[1]) === fileURLToPath(import.meta.url)) process.exit(main(process.argv.slice(2)));
