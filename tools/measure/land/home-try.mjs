#!/usr/bin/env node
// A scripted player at home and over the islands in the built game (-home-try, HomeTried and ScriptedPlayer say what a line can ask): a try file's lines are done one at a time, what came of each is printed, the pictures, films and traces lie beside it. A file named .isle.txt is followed on the island it names (IsleTried). Everything new is on, as everybody plays it. It takes the graphics lock.
import { existsSync, mkdirSync, readFileSync, rmSync, writeFileSync } from 'node:fs';
import path from 'node:path';
import { here, normalGame, playing, startGame, stopGames, toolSaves } from '../../lib/machine.mjs';
import { take } from '../../lib/lock.mjs';

const usage = 'node tools/measure/land/home-try.mjs <try file> <folder> [--size 2560x1440] [--minutes 12] [--hour 12] [--build <Boat.exe>] [--all] [--wrecked] [-- <the game\'s own flags>]';
const args = process.argv.slice(2);
const own = args.includes('--') ? args.splice(args.indexOf('--')).slice(1) : [];
const flag = (n, d) => { const i = args.indexOf(n); return i >= 0 ? args.splice(i, 2)[1] : d; };
const [width, height] = flag('--size', '2560x1440').split('x');
const minutes = Number(flag('--minutes', '12'));
const hour = flag('--hour', '12');
const start = args.includes('--wrecked') ? [] : ['-aboard'];
const game = path.resolve(flag('--build', here.game));
if (args.length < 2) { console.log(usage); process.exit(1); }
const folder = path.resolve(args[1]);
mkdirSync(folder, { recursive: true });
const name = args[0].endsWith('.isle.txt') ? 'try.isle' : 'try';
const file = path.join(folder, `${name}.txt`), log = path.join(folder, 'try.log'), said = path.join(folder, `${name}.said.txt`);
writeFileSync(file, readFileSync(args[0], 'utf8'));
for (const f of [log, said]) rmSync(f, { force: true });
const saves = path.join(toolSaves, 'home-try');
rmSync(saves, { recursive: true, force: true });
mkdirSync(saves, { recursive: true });

await take('home-try.mjs');
const child = startGame(playing(normalGame, [...start, '-home-try', file, '-start-hour', hour, '-save-folder', saves, '-logFile', log, '-screen-width', width, '-screen-height', height, '-screen-fullscreen', '0', ...own]), { game });
const began = Date.now();
while (Date.now() - began < minutes * 60000 && child.exitCode === null) await new Promise((r) => setTimeout(r, 500));
if (child.exitCode === null) console.log(`stopped after ${minutes} minutes`);
stopGames([child]);
const text = existsSync(log) ? readFileSync(log, 'utf8') : '';
for (const l of new Set(text.split('\n').filter((l) => /Exception|Error:|would unpack/.test(l)))) console.log(l.trim().slice(0, 400));
const all = existsSync(said) ? readFileSync(said, 'utf8').trim().split('\n') : ['nothing was said'];
console.log(args.includes('--all') ? all.join('\n') : all.filter((l) => !/: (go|run) /.test(l)).join('\n'));
process.exit(all.at(-1).includes('ends:') ? 0 : 1);
