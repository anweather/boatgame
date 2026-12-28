#!/usr/bin/env node
// The town in the caps made ready to be walked in (-cap-town): `file` writes the town's kept file beside the build (CapTown/town.bin, by the core's cap-town-keep, about 15 s; the game makes the town itself, most of a minute, where there is none), `play <folder>` that and a copy of the build in a folder of its own with a file to double-click, "Walk in the mushroom town.cmd", its own save folder and settings, and a page beside it saying what to press. Build first (tools/make/build.mjs).
import { cpSync, existsSync, mkdirSync, rmSync, writeFileSync } from 'node:fs';
import { spawnSync } from 'node:child_process';
import path from 'node:path';
import { here, root, oldGame, playing } from '../lib/machine.mjs';
import { besideTheGame } from '../check/private.mjs';

const usage = 'node tools/make/cap-town.mjs file | play <folder> [-- <more of the game\'s own flags>]';
const args = process.argv.slice(2);
const more = args.includes('--') ? args.splice(args.indexOf('--')).slice(1) : [];
const [what, folder] = args;
if (what !== 'file' && !(what === 'play' && folder)) { console.log(usage); process.exit(1); }

const built = path.dirname(here.game);
const kept = path.join(built, 'CapTown', 'town.bin');
const r = spawnSync('dotnet', ['run', '-c', 'Release', '--project', path.join(root, 'core', 'Islands'), '--', 'cap-town-keep', kept], { encoding: 'utf8' });
console.log(r.stdout.split('\n').filter((l) => /made:|MB,|read again/.test(l)).join('\n'));
if (r.status !== 0) { console.log(r.stdout.slice(-2000), r.stderr.slice(-2000)); process.exit(1); }
if (what === 'file') process.exit(0);

export const flags = playing(oldGame, ['-aboard', '-cap-town', '-cap-town-start', '-new-game', '-start-hour', '16.5', '-day-minutes', '96', '-raft-made', ...more], []);
const start = `@echo off
cd /d "%~dp0"
start "" "%~dp0Boat.exe" ${flags.join(' ')} -save-folder "%~dp0save" -logFile "%~dp0save\\walk.log"
`;
const page = `WALK IN THE MUSHROOM TOWN

Double-click "Walk in the mushroom town". The screen is dark for about twenty seconds, then
shows the town's name, and then you stand on the quay. It is half past four in the afternoon.
The lamps come up from about five, the sun goes down at six, and it is dark by seven. An hour
of the town's day takes four minutes.

WHAT TO PRESS
  W A S D and the mouse   walk and look
  Shift                   run
  Space                   jump
  C                       sit down, stand up
  9 and 0                 half an hour back, half an hour on
  Esc                     the menu; Settings has the screen, the sound and how wide you see
  Alt+F4                  leave

A gamepad works too: left stick to walk, right stick to look, press the left stick in to run,
the bottom button to jump.

WHERE TO GO
  Up the quay, down its ramp and across the square. The inn is on your left: go in at its door,
  and up the stair on its outside to the beds.
  Up the main street, between the two great stems, to the market. Every door that stands open
  can be gone in at. Some homes have a stair inside, and a room with a balcony above.
  From the market, to the left, a stair winds up the nearest great stem. Climb it, step onto the
  rope bridge that leads back toward the sea, and take the next bridge on. At its far end is the
  lookout, over the harbour. Be there at six, for the sunset.
  At the end of the quay, on the left as you look to sea, your raft is tied up. Jump down to her.
  You can swim. To get out, swim against the edge of the quay, or walk up the beach.

WHAT IS NOT FINISHED
  The people stop for you, but they do not look at you or talk.
  The doors all stand open and cannot be shut, and nothing in the town can be picked up.
  You can climb over a railing, and it is a long way down. You will not be hurt.
  The town makes no sound of its own yet: you hear the sea and the wind.
  Nothing is kept: each start is a new afternoon on the quay.

IF IT DOES NOT RUN SMOOTHLY, OR LOOKS SOFT
  It draws 2560 by 1440 and stretches that over the screen. In Settings you can choose the
  screen's own size, which is sharper and slower, or a smaller one.
`;
const into = path.resolve(folder);
mkdirSync(into, { recursive: true });
rmSync(path.join(into, 'Boat_Data'), { recursive: true, force: true });
cpSync(built, into, { recursive: true, filter: (from) => !besideTheGame.test(from) && !/\.bat$|\.tour-built$|IslandCache/.test(from) });
mkdirSync(path.join(into, 'save'), { recursive: true });
writeFileSync(path.join(into, 'Walk in the mushroom town.cmd'), start.replace(/\n/g, '\r\n'));
writeFileSync(path.join(into, 'What to press, where to go.txt'), page.replace(/\n/g, '\r\n'));
const settings = path.join(into, 'save', 'settings.txt');
if (!existsSync(settings)) writeFileSync(settings, 'settings.fov=72\nsettings.fullscreen=1\nsettings.width=2560\nsettings.height=1440\n');
console.log(`${into}: double-click "Walk in the mushroom town.cmd"`);
