#!/usr/bin/env node
// The city in the cave made ready to be walked in (-hollow): `file` writes its kept file beside the build (Towns/hollow.town, by the core's hollow-keep, about 7 minutes, for its light is laid then; `--dark` leaves the light out, 15 s, to try the walk alone), `play <folder>` makes a copy of the build in a folder of its own with a file to double-click, its own save folder and settings; `flags` prints the game's flags alone. A file that is there already is kept unless `--again` is said. Build first (tools/make/build.mjs).
import { cpSync, existsSync, mkdirSync, rmSync, writeFileSync } from 'node:fs';
import { spawnSync } from 'node:child_process';
import path from 'node:path';
import { here, root, oldGame, playing } from '../lib/machine.mjs';

const usage = 'node tools/make/hollow.mjs file [--dark] [--again] | play <folder> [--again] [-- <more of the game\'s own flags>] | flags';
const args = process.argv.slice(2);
const more = args.includes('--') ? args.splice(args.indexOf('--')).slice(1) : [];
const said = (flag) => args.includes(flag) && args.splice(args.indexOf(flag), 1).length > 0;
const dark = said('--dark'), again = said('--again') || dark, [what, folder] = args;
const flags = playing(oldGame, ['-aboard', '-hollow', '-new-game', '-start-hour', '9.5', '-day-minutes', '96', ...more], []);
if (what === 'flags') { console.log(flags.join(' ')); process.exit(0); }
if (what !== 'file' && !(what === 'play' && folder)) { console.log(usage); process.exit(1); }

const built = path.dirname(here.game), kept = path.join(built, 'Towns', 'hollow.town');
if (again || !existsSync(kept)) {
  const r = spawnSync('dotnet', ['run', '-c', 'Release', '--project', path.join(root, 'core', 'Islands'), '--', 'hollow-keep', kept, ...(dark ? ['--dark'] : [])], { stdio: 'inherit' });
  if (r.status !== 0) process.exit(1);
}
if (what === 'file') process.exit(0);

const into = path.resolve(folder), start = `@echo off
cd /d "%~dp0"
start "" "%~dp0Boat.exe" ${flags.join(' ')} -save-folder "%~dp0save" -logFile "%~dp0save\\walk.log"
`;
mkdirSync(into, { recursive: true });
rmSync(path.join(into, 'Boat_Data'), { recursive: true, force: true });
cpSync(built, into, { recursive: true, filter: (from) => !/DoNotShip|\.bat$|\.tour-built$|IslandCache/.test(from) && !(from.endsWith('.town') && from !== kept) });
mkdirSync(path.join(into, 'save'), { recursive: true });
writeFileSync(path.join(into, 'Walk in the city in the cave.cmd'), start.replace(/\n/g, '\r\n'));
const settings = path.join(into, 'save', 'settings.txt');
if (!existsSync(settings)) writeFileSync(settings, 'settings.fov=66\nsettings.fullscreen=1\n');
console.log(`${into}: double-click "Walk in the city in the cave.cmd"`);
