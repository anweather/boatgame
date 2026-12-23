#!/usr/bin/env node
// The town in the caps made ready to be walked in (-cap-town): `file` writes the town's kept file beside the build (CapTown/town.bin, by the core's cap-town-keep, about 15 s; the game makes the town itself, most of a minute, where there is none), `play <folder>` that and a copy of the build in a folder of its own with a file to double-click, "Walk in the mushroom town.cmd", its own save folder and settings, and a page beside it saying what to press. Build first (tools/make/build.mjs).
import { cpSync, existsSync, mkdirSync, rmSync, writeFileSync } from 'node:fs';
import { spawnSync } from 'node:child_process';
import path from 'node:path';
import { here, root } from '../lib/machine.mjs';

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

export const flags = ['-aboard', '-cap-town', '-cap-town-start', '-new-game', '-start-hour', '16.5', '-day-minutes', '96', ...more];
const start = `@echo off
cd /d "%~dp0"
start "" "%~dp0Boat.exe" ${flags.join(' ')} -save-folder "%~dp0save" -logFile "%~dp0save\\walk.log"
`;
const page = `WALK IN THE MUSHROOM TOWN

Double-click "Walk in the mushroom town". The screen stays dark with the town's name for a
little while as it is set out, then you stand on the quay. It is half past four in the
afternoon; the lamps come up from about five, the sun is down soon after six. An hour of the
town's day takes four minutes.

WHAT TO PRESS
  W A S D and the mouse   walk and look
  Shift                   run
  Space                   jump
  C                       sit down, stand up
  look at the raft and close a hand (a mouse button) to climb aboard her
  Esc                     the menu (Settings: the screen, the sound, how wide you see)
  9 and 0                 half an hour back, half an hour on
  Alt+F4                  leave

A gamepad works too: left stick, right stick, press the left stick to run, the bottom button
to jump.

WHERE TO GO
  Up the quay and across the square: the inn is on your left, its beds up the outside stair.
  Up Stem Street between the two gate caps to the market. Every door that stands open can be
  gone in at; some homes have a stair inside, and a balcony.
  From the market, left to the great stem with the stair winding round it. Climb it, take the
  bridge toward the sea, and the next one on: the lookout is at its end, over the harbour.
  At the end of the quay, on the left as you look to sea, your raft is made fast: jump down to her.
  Swimming: step off the quay, and swim against its edge to climb out again.

WHAT IS NOT FINISHED
  The people do not see you: they walk through you, and you cannot talk to them.
  The doors all stand open and cannot be shut. Nothing in the town can be picked up.
  Only this one town, on one isle, out to the south-west of the village.
`;
const into = path.resolve(folder);
mkdirSync(into, { recursive: true });
rmSync(path.join(into, 'Boat_Data'), { recursive: true, force: true });
cpSync(built, into, { recursive: true, filter: (from) => !/DoNotShip|\.bat$|\.tour-built$|IslandCache/.test(from) });
mkdirSync(path.join(into, 'save'), { recursive: true });
writeFileSync(path.join(into, 'Walk in the mushroom town.cmd'), start.replace(/\n/g, '\r\n'));
writeFileSync(path.join(into, 'What to press, where to go.txt'), page.replace(/\n/g, '\r\n'));
const settings = path.join(into, 'save', 'settings.txt');
if (!existsSync(settings)) writeFileSync(settings, 'settings.fov=72\nsettings.fullscreen=1\n');
console.log(`${into}: double-click "Walk in the mushroom town.cmd"`);
