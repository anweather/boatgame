#!/usr/bin/env node
// Any place of the list made ready to be walked in (-town <place>): `file <place>` writes its kept file beside the build (Towns/<place>.town, by the core's town-keep, 5 to 60 s), `play <place> <folder>` that and a copy of the build in a folder of its own with a file to double-click, its own save folder and settings; `rope <folder>` is `play peak-hanging` with hold the rope, begun beside the one who ties herself on (brief 389); `way-up <folder>` that for the city above the clouds with its harbour, its two landings, the stair and the baskets between them (-the-way-up), beginning on the quay. The place's key is one of the list's (town-keep prints them when it is given none). Build first (tools/make/build.mjs).
import { cpSync, existsSync, mkdirSync, rmSync, writeFileSync } from 'node:fs';
import { spawnSync } from 'node:child_process';
import path from 'node:path';
import { here, root, oldGame, playing } from '../lib/machine.mjs';

const usage = 'node tools/make/town.mjs file <place> | play <place> <folder> [-- <more of the game\'s own flags>] | rope <folder> | way-up <folder>';
const args = process.argv.slice(2);
const more = args.includes('--') ? args.splice(args.indexOf('--')).slice(1) : [];
const rope = args[0] === 'rope', up = args[0] === 'way-up', stairs = Array.from({ length: 8 }, (_, i) => `peak-stair-${i + 1}`), stops = ['peak-foot', 'peak-low-landing', 'peak-high-landing', ...stairs];
const [what, place, folder] = up || rope ? ['play', 'peak-hanging', args[1]] : args;
if (!place || (what !== 'file' && !(what === 'play' && folder))) { console.log(usage); process.exit(1); }

const built = path.dirname(here.game);
const keptAt = (key) => path.join(built, 'Towns', `${key}.town`);
const upon = { 'peak-hanging': ['peak-crown'] }[place] ?? [], all = [place, ...upon, ...(up ? stops : [])], files = all.map(keptAt);
for (const asked of up ? [['all', path.join(built, 'Towns'), ...all]] : all.map((p, i) => [p, files[i]])) {
  const r = spawnSync('dotnet', ['run', '-c', 'Release', '--project', path.join(root, 'core', 'Islands'), '--', 'town-keep', ...asked], { encoding: 'utf8' });
  console.log(r.stdout);
  if (r.status !== 0) { console.log(r.stderr.slice(-2000)); process.exit(1); }
}
if (what === 'file') process.exit(0);

const flags = playing(oldGame, ['-aboard', '-town', place, '-town-start', '-new-game', '-start-hour', rope ? '14.5' : up ? '11' : '16.5', '-day-minutes', '96', ...(rope ? ['-hold-the-rope', '-people', '-talk'] : up ? ['-the-way-up'] : []), ...more], []);
const start = (more = '') => `@echo off
cd /d "%~dp0"
start "" "%~dp0Boat.exe" ${flags.join(' ')}${more} -save-folder "%~dp0save" -logFile "%~dp0save\\walk.log"
`;
const into = path.resolve(folder);
mkdirSync(into, { recursive: true });
rmSync(path.join(into, 'Boat_Data'), { recursive: true, force: true });
cpSync(built, into, { recursive: true, filter: (from) => !/DoNotShip|\.bat$|\.tour-built$|IslandCache/.test(from) && !(from.endsWith('.town') && !files.includes(from)) });
mkdirSync(path.join(into, 'save'), { recursive: true });
const named = rope ? 'Hold the rope' : up ? 'The way up' : `Walk in the ${place.replaceAll('-', ' ')}`;
writeFileSync(path.join(into, `${named}.cmd`), start().replace(/\n/g, '\r\n'));
if (!rope && !up) for (const p of upon) writeFileSync(path.join(into, `Stand on the ${p.replaceAll('-', ' ')}.cmd`), start(` -town-stand ${p}`).replace(/\n/g, '\r\n'));
const settings = path.join(into, 'save', 'settings.txt');
if (!existsSync(settings)) writeFileSync(settings, 'settings.fov=72\nsettings.fullscreen=1\n');
console.log(`${into}: double-click "${named}.cmd"`);
