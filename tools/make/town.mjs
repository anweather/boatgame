#!/usr/bin/env node
// Any place of the list made ready to be walked in (-town <place>): `file <place>` writes its kept file beside the build (Towns/<place>.town, by the core's town-keep, 5 to 60 s), `play <place> <folder>` that and a copy of the build in a folder of its own with a file to double-click, its own save folder and settings. The place's key is one of the list's (town-keep prints them when it is given none). Build first (tools/make/build.mjs).
import { cpSync, existsSync, mkdirSync, rmSync, writeFileSync } from 'node:fs';
import { spawnSync } from 'node:child_process';
import path from 'node:path';
import { here, root, oldGame, playing } from '../lib/machine.mjs';

const usage = 'node tools/make/town.mjs file <place> | play <place> <folder> [-- <more of the game\'s own flags>]';
const args = process.argv.slice(2);
const more = args.includes('--') ? args.splice(args.indexOf('--')).slice(1) : [];
const [what, place, folder] = args;
if (!place || (what !== 'file' && !(what === 'play' && folder))) { console.log(usage); process.exit(1); }

const built = path.dirname(here.game);
const upon = { 'peak-hanging': ['peak-crown'] }[place] ?? [], files = [place, ...upon].map((p) => path.join(built, 'Towns', `${p}.town`));
for (const [i, p] of [place, ...upon].entries()) {
  const r = spawnSync('dotnet', ['run', '-c', 'Release', '--project', path.join(root, 'core', 'Islands'), '--', 'town-keep', p, files[i]], { encoding: 'utf8' });
  console.log(r.stdout);
  if (r.status !== 0) { console.log(r.stderr.slice(-2000)); process.exit(1); }
}
if (what === 'file') process.exit(0);

const flags = playing(oldGame, ['-aboard', '-town', place, '-town-start', '-new-game', '-start-hour', '16.5', '-day-minutes', '96', ...more], []);
const start = (more = '') => `@echo off
cd /d "%~dp0"
start "" "%~dp0Boat.exe" ${flags.join(' ')}${more} -save-folder "%~dp0save" -logFile "%~dp0save\\walk.log"
`;
const into = path.resolve(folder);
mkdirSync(into, { recursive: true });
rmSync(path.join(into, 'Boat_Data'), { recursive: true, force: true });
cpSync(built, into, { recursive: true, filter: (from) => !/DoNotShip|\.bat$|\.tour-built$|IslandCache/.test(from) && !(from.endsWith('.town') && !files.includes(from)) });
mkdirSync(path.join(into, 'save'), { recursive: true });
writeFileSync(path.join(into, `Walk in the ${place.replaceAll('-', ' ')}.cmd`), start().replace(/\n/g, '\r\n'));
for (const p of upon) writeFileSync(path.join(into, `Stand on the ${p.replaceAll('-', ' ')}.cmd`), start(` -town-stand ${p}`).replace(/\n/g, '\r\n'));
const settings = path.join(into, 'save', 'settings.txt');
if (!existsSync(settings)) writeFileSync(settings, 'settings.fov=72\nsettings.fullscreen=1\n');
console.log(`${into}: double-click "Walk in the ${place.replaceAll('-', ' ')}.cmd"`);
