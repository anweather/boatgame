#!/usr/bin/env node
// The city under the sea made ready to be looked at in the game (-the-deep, brief 361): `file` writes its kept file beside the build (Towns/the-deep.town, by the core's deep-keep) and its people's (Towns/the-deep.folk, by tools/deep-page/folk.mjs), two minutes in all, `play <folder>` that and a copy of the build in a folder of its own with a file to double-click that opens in the diving bell at noon (on a Mac it opens the game itself), `third <folder>` the same with the third note (-the-third-note), begun before the child (docs/design/studies/390-the-third-note-in-the-game/), and `eyes <folder>` opens it itself, stands at the ten eyes in turn and leaves their pictures and frame times in the folder. Build first (tools/make/build.mjs). What to look for: docs/design/studies/city-from-ground/quarters/deep/in-the-game.md.
import { cpSync, existsSync, mkdirSync, rmSync, writeFileSync } from 'node:fs';
import { spawnSync } from 'node:child_process';
import path from 'node:path';
import { here, root, oldGame, playing } from '../lib/machine.mjs';

const usage = 'node tools/make/deep.mjs file | play <folder> | third <folder> | eyes <folder> [-- <more of the game\'s own flags>]';
const args = process.argv.slice(2);
const more = args.includes('--') ? args.splice(args.indexOf('--')).slice(1) : [];
const [what, folder] = args;
if (what !== 'file' && !(['play', 'third', 'eyes'].includes(what) && folder)) { console.log(usage); process.exit(1); }

const mac = process.platform === 'darwin', built = path.dirname(here.game), kept = path.join(mac ? path.join(built, '..', '..') : built, 'Towns', 'the-deep.town');
const runs = (said, command, args) => {
  console.log(said);
  const r = spawnSync(command, args, { encoding: 'utf8', maxBuffer: 1 << 28 });
  if (r.status === 0) return;
  console.log(`${r.stdout ?? ''}${r.stderr ?? r.error}`.slice(-3000));
  process.exit(1);
};
mkdirSync(path.dirname(kept), { recursive: true });
runs('the city (half a minute)', 'dotnet', ['run', '-c', 'Release', '--project', path.join(root, 'core', 'Islands'), '--', 'deep-keep', kept]);
runs('its people, out of its page (a minute)', process.execPath, [path.join(root, 'tools', 'deep-page', 'make.mjs')]);
runs('the people', process.execPath, [path.join(root, 'tools', 'deep-page', 'folk.mjs'), kept.replace(/\.town$/, '.folk')]);
if (what === 'file') process.exit(0);

const into = path.resolve(folder);
mkdirSync(path.join(into, 'save'), { recursive: true });
const unless = (flag, usual) => (more.includes(flag) ? [] : [flag, usual]);
const flags = playing(oldGame, ['-aboard', '-the-deep', '-the-deep-start', ...(what === 'third' ? ['-the-third-note'] : []), '-new-game', ...unless('-start-hour', '12'), ...unless('-day-minutes', '96'), ...more], []);
if (what === 'eyes') {
  const saw = spawnSync(here.game, [...flags, '-the-deep-try', into, '-save-folder', path.join(into, 'save'), '-logFile', path.join(into, 'eyes.log')], { stdio: 'inherit' });
  console.log(`${into}: the ten pictures and eyes.log`);
  process.exit(saw.status ?? 1);
}
if (mac) {
  const swum = spawnSync(here.game, [...flags, '-save-folder', path.join(into, 'save'), '-logFile', path.join(into, 'walk.log')], { stdio: 'inherit' });
  process.exit(swum.status ?? 1);
}
const named = what === 'third' ? 'Hum the third note.cmd' : 'Swim in the deep.cmd';
const start = `@echo off
cd /d "%~dp0"
start "" "%~dp0Boat.exe" ${flags.join(' ')} -save-folder "%~dp0save" -logFile "%~dp0save\\walk.log"
`;
rmSync(path.join(into, 'Boat_Data'), { recursive: true, force: true });
cpSync(built, into, { recursive: true, filter: (from) => !/DoNotShip|\.bat$|\.tour-built$|IslandCache/.test(from) && !(from.endsWith('.town') && from !== kept) });
writeFileSync(path.join(into, named), start.replace(/\n/g, '\r\n'));
const settings = path.join(into, 'save', 'settings.txt');
if (!existsSync(settings)) writeFileSync(settings, 'settings.fov=72\nsettings.fullscreen=1\n');
console.log(`${into}: double-click "${named}"`);
