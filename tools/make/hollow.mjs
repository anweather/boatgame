#!/usr/bin/env node
// The city in the cave made ready to be walked in (-hollow), and with `--ways` the two ways to it as well (-hollow-ways: from the sea cave on foot, with `--river` on the raft from the cove; their file Towns/hollow-ways.town, by the core's hollow-ways-keep, 70 s more, and `see` stands at the ways' ten eyes of tools/dark-bench/ways-views.json): `see <folder>` stands a scripted player at ten eyes in the build, takes a picture and the frame's time at each and prints how the city was laid (about 3 minutes, unattended); `file` writes its kept file beside the build (Towns/hollow.town, by the core's hollow-keep, about 7 minutes, for its light is laid then; `--dark` leaves the light out, 15 s, to try the walk alone), `chair <folder>` is `play` with the chair in the Light, begun by the quay a minute before the hall's noon (brief 373); `play <folder>` makes a copy of the build in a folder of its own with a file to double-click, its own save folder and settings; `flags` prints the game's flags alone. A file that is there already is kept unless `--again` is said. Build first (tools/make/build.mjs).
import { cpSync, existsSync, mkdirSync, readFileSync, rmSync, writeFileSync } from 'node:fs';
import { spawnSync } from 'node:child_process';
import path from 'node:path';
import { here, root, oldGame, playing } from '../lib/machine.mjs';

const Eyes = [1, 2, 6, 7, 9, 15, 21, 22, 23, 4], EyeHigh = 1.62;
const usage = '[--ways | --river] node tools/make/hollow.mjs see <folder> | file [--dark] [--again] | play <folder> [--again] | chair <folder> [--again] [-- <more of the game\'s own flags>] | flags';
const args = process.argv.slice(2);
const more = args.includes('--') ? args.splice(args.indexOf('--')).slice(1) : [];
const said = (flag) => args.includes(flag) && args.splice(args.indexOf(flag), 1).length > 0;
const river = said('--river'), ways = said('--ways') || river, dark = said('--dark'), again = said('--again') || dark, [asked, folder] = args, chair = asked === 'chair', what = chair ? 'play' : asked;
const flags = playing(oldGame, ['-aboard', ...(ways ? ['-hollow-ways', ...(river ? ['river'] : [])] : ['-hollow']), '-new-game', '-start-hour', chair ? '10.95' : '9.5', '-day-minutes', '96', ...(chair ? ['-the-chair', '-people', '-talk'] : []), ...more], []);
if (what === 'flags') { console.log(flags.join(' ')); process.exit(0); }
if (what !== 'file' && !(['play', 'see'].includes(what) && folder)) { console.log(usage); process.exit(1); }

const built = path.dirname(here.game), kept = path.join(built, 'Towns', 'hollow.town'), keptWays = path.join(built, 'Towns', 'hollow-ways.town');
for (const [tool, file, ...how] of [['hollow-keep', kept, ...(dark ? ['--dark'] : [])], ...(ways ? [['hollow-ways-keep', keptWays]] : [])]) {
  if (!again && existsSync(file)) continue;
  const r = spawnSync('dotnet', ['run', '-c', 'Release', '--project', path.join(root, 'core', 'Islands'), '--', tool, file, ...how], { stdio: 'inherit' });
  if (r.status !== 0) process.exit(1);
}
if (what === 'file') process.exit(0);
if (what === 'see') {
  const stands = ways ? (await import('../dark-bench/ways.mjs')).posed : null, views = JSON.parse(readFileSync(path.join(root, `tools/dark-bench/${ways ? 'ways' : 'hollow'}-views.json`), 'utf8')).views, into = path.resolve(folder), tried = path.join(into, 'eyes.txt');
  const lines = (ways ? views.map((v) => ({ hour: 9.5, ...stands(v) })) : Eyes.map((n) => views.find((v) => v.name.startsWith(`${n}-`)))).flatMap((v) => [`say ${v.title}`, `hour ${v.hour}`, `at ${v.eye[0]} ${(v.eye[1] - EyeHigh).toFixed(2)} ${v.eye[2]}`, 'wait 10', `look ${v.at.join(' ')}`, `shot ${v.name}`, `fps ${v.name} 5`]);
  mkdirSync(into, { recursive: true });
  writeFileSync(tried, `${lines.join('\n')}\n`);
  process.exit(spawnSync('node', [path.join(root, 'tools/measure/city/cap-town-try.mjs'), tried, into, '--hollow', '--hour', '9.5', '--', '-new-game', ...(ways ? ['-hollow-ways'] : []), ...more], { stdio: 'inherit' }).status ?? 1);
}

const into = path.resolve(folder), start = `@echo off
cd /d "%~dp0"
start "" "%~dp0Boat.exe" ${flags.join(' ')} -save-folder "%~dp0save" -logFile "%~dp0save\\walk.log"
`;
mkdirSync(into, { recursive: true });
rmSync(path.join(into, 'Boat_Data'), { recursive: true, force: true });
cpSync(built, into, { recursive: true, filter: (from) => !/DoNotShip|\.bat$|\.tour-built$|IslandCache/.test(from) && !(from.endsWith('.town') && from !== kept && !(ways && from === keptWays)) });
mkdirSync(path.join(into, 'save'), { recursive: true });
writeFileSync(path.join(into, chair ? 'Carry the chair.cmd' : 'Walk in the city in the cave.cmd'), start.replace(/\n/g, '\r\n'));
const settings = path.join(into, 'save', 'settings.txt');
if (!existsSync(settings)) writeFileSync(settings, 'settings.fov=66\nsettings.fullscreen=1\n');
console.log(`${into}: double-click "${chair ? 'Carry the chair' : 'Walk in the city in the cave'}.cmd"`);
