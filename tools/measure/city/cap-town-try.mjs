#!/usr/bin/env node
// A scripted player walks the built game's town in the caps (-cap-town, the build's CapTownTried and ScriptedPlayer), or with --hollow the city in the cave (-hollow; its ten eyes: tools/make/hollow.mjs see): a try file's lines are done one at a time from the quay (at, go, run, look, gaze, keys, turn, crouch, jump, hour, wait, shot, fps, say, in the town's own metres), a line "ways <shot> <shot>..." taken from a route the walk checker laid (core/Experiments/CapWalk, its path.csv, given with --path) as places to go through; what came of each is printed, the pictures beside it. The build must be made first (tools/make/build.mjs); it takes the graphics lock.
import { existsSync, mkdirSync, readFileSync, rmSync, writeFileSync } from 'node:fs';
import path from 'node:path';
import { startGame, stopGames, toolSaves, oldGame, playing } from '../../lib/machine.mjs';
import { take } from '../../lib/lock.mjs';

const usage = 'node tools/measure/city/cap-town-try.mjs <try file> <folder> [--path <path.csv>] [--size 2560x1440] [--minutes 12] [--hour 12] [--hollow] [-- <the game\'s own flags>]';
const args = process.argv.slice(2);
const own = args.includes('--') ? args.splice(args.indexOf('--')).slice(1) : [];
const flag = (n, d) => { const i = args.indexOf(n); return i >= 0 ? args.splice(i, 2)[1] : d; };
const [width, height] = flag('--size', '2560x1440').split('x');
const minutes = Number(flag('--minutes', '12'));
const hour = flag('--hour', '12');
const csv = flag('--path', null);
const hollow = args.includes('--hollow') && args.splice(args.indexOf('--hollow'), 1).length > 0;
if (args.length < 2) { console.log(usage); process.exit(1); }
const folder = path.resolve(args[1]);
mkdirSync(folder, { recursive: true });

const eye = 1.65, apart = 0.45;
const shots = new Map();
if (csv) for (const l of readFileSync(csv, 'utf8').trim().split('\n').slice(1)) {
  const c = l.split(',');
  if (!shots.has(c[0])) shots.set(c[0], []);
  shots.get(c[0]).push([Number(c[4]), Number(c[5]) - eye, Number(c[6])]);
}
function way(name, back, how) {
  const all = shots.get(name);
  if (!all) throw new Error(`no way called ${name} in ${csv}`);
  const line = back ? [...all].reverse() : all, out = [];
  let last = null;
  for (let i = 0; i < line.length; i++) {
    const p = line[i];
    if (last && i < line.length - 1 && Math.hypot(p[0] - last[0], p[2] - last[2]) < apart) continue;
    last = p;
    out.push(`${how} ${p[0].toFixed(2)} ${p[2].toFixed(2)} ${p[1].toFixed(2)}`);
  }
  return out;
}
const lines = readFileSync(args[0], 'utf8').split('\n').flatMap((l) => {
  const w = l.split('#')[0].trim().split(/\s+/);
  if (w[0] !== 'ways' && w[0] !== 'runs') return [l];
  return w.slice(1).flatMap((n) => [`say the way ${n}`, ...way(n.replace(/^-/, ''), n.startsWith('-'), w[0] === 'runs' ? 'run' : 'go')]);
});
const file = path.join(folder, 'try.txt'), log = path.join(folder, 'try.log'), said = path.join(folder, 'try.said.txt');
writeFileSync(file, lines.join('\n') + '\n');
for (const f of [log, said]) rmSync(f, { force: true });
const saves = path.join(toolSaves, hollow ? 'hollow' : 'cap-town');
rmSync(saves, { recursive: true, force: true });
mkdirSync(saves, { recursive: true });

await take('cap-town-try.mjs');
const child = startGame(playing(oldGame, ['-aboard', ...(hollow ? ['-hollow'] : ['-cap-town', '-cap-town-start']), '-cap-town-try', file, '-start-hour', hour, '-save-folder', saves, '-logFile', log, '-screen-width', width, '-screen-height', height, '-screen-fullscreen', '0', ...own]));
const began = Date.now();
while (Date.now() - began < minutes * 60000 && child.exitCode === null) await new Promise((r) => setTimeout(r, 500));
if (child.exitCode === null) console.log(`stopped after ${minutes} minutes`);
stopGames([child]);
const text = existsSync(log) ? readFileSync(log, 'utf8') : '';
for (const l of new Set(text.split('\n').filter((l) => /CAP TOWN|HOLLOW|Exception|^ISLAND RAISED (Islet|High.*home)|Error:/.test(l)))) console.log(l.trim().slice(0, 400));
const all = existsSync(said) ? readFileSync(said, 'utf8').trim().split('\n') : ['nothing was said'];
console.log(args.includes('--all') ? all.join('\n') : all.filter((l) => !/: (go|run) /.test(l)).join('\n'));
process.exit(all.at(-1).includes('ends:') ? 0 : 1);
