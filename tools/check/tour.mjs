#!/usr/bin/env node
// The scripted run, played by the game itself in a build (Measure/TourRunner, the game clock scripted, D17): the same test scenes every time and a line of numbers for each, compared with the last run on this machine (tools/check/tour.txt on the PC, tools/check/tour.mac.txt on the Mac); the build is made first if anything it is made from (unity/Assets, unity/Packages, unity/ProjectSettings, packages/; committed, changed, new or deleted) changed since it was.
import { execFileSync, spawnSync } from 'node:child_process';
import { existsSync, mkdirSync, readdirSync, readFileSync, renameSync, rmSync, utimesSync, writeFileSync } from 'node:fs';
import path from 'node:path';
import { here, root, runGame } from '../lib/machine.mjs';
import { buildSource, cutShort, difference, firstMastHeld, needsBuild, runEnding, stoppedEarly, tourFile } from '../lib/tour.mjs';
import { take as takeLock } from '../lib/lock.mjs';

const usage = `node tools/check/tour.mjs [quick] [repeat <n>] [from <seconds>] [times <x>] [file to write, default this machine's: tools/check/tour.txt and tools/check/tour-quick.txt on the PC,
                    tools/check/tour.mac.txt and tools/check/tour-quick.mac.txt on the Mac]
  quick        three stretches (the crossing, off the wreck beach, the storm)
  repeat <n>   runs it n times on one build and prints, for each line, whether every run agreed and the spread where
               they did not (tools/check/tour-spread.mjs); the runs go to unity/Builds/repeat/, not over the kept file
  from <s>     the world's clock begins there, not at 30 s (B35); its lines go to unity/Builds/tour-from.txt
  times <x>    the game clock's multiplier (the whole game x times as fast a frame, physics too); its lines go to
               unity/Builds/tour-times.txt
Line 0 of both is the start aboard, a game of its own begun as the Editor begins (-aboard -tour-start, B134): the
raft watched 30 s as it lies; tipped to 15 degrees or the player thrown off, the line ends "NOT upright" and this exits 1.
Line 9, the first crossing, saying "the mast held" (the first trip's gust did not break it, B398) exits 1 too, and so
does a run the game did not finish in 1500 s of the clock: its file ends "cut short" before its one number (B400);
and so does a run the game left without its closing line ("(the tour took ...)", or "errors in the log" for -tour-swim
and -tour-wrap) or with an exit code not 0, a crash or a quit partway: its file ends "the game stopped before the end of
the run", its exit code and its last line, and repeat's runs are judged so too.
The file's last line sums the run up in one number (a hash of every line but the commit, the slowest frames and the
wall time): two runs that agree have the same one. TOUR_ARGS in the environment are passed to the game as well.
The old tour, driven step by step through the Editor, is tools/check/tour-editor.mjs.`;

const args = process.argv.slice(2);
if (args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(0); }
const take = (word, n = 1) => { if (args[0] !== word) return null; const v = args.slice(1, 1 + n); args.splice(0, 1 + n); return v; };
const quick = take('quick', 0) ? ['-tour-quick'] : [];
const repeat = take('repeat')?.[0];
const from = take('from');
const times = take('times');
const builds = path.join(root, 'unity', 'Builds');
let out = args[0] ?? (quick.length ? here.tourQuick : here.tour);
if (from && !args[0]) out = path.join(builds, 'tour-from.txt');
if (times && !args[0]) out = path.join(builds, 'tour-times.txt');
out = path.resolve(out);
const gameArgs = [...quick, ...(from ? ['-tour-from', from[0]] : []), ...(times ? ['-tour-times', times[0]] : []), ...(process.env.TOUR_ARGS ?? '').split(/\s+/).filter(Boolean)];

const stamp = path.join(here.folder, '.tour-built');
const source = buildSource(root);
if (needsBuild(here.game, stamp, path.join(root, 'unity', 'Assets'), source)) {
  console.log('building first (something the build is made from changed since the last build: code, a material, a setting, a package or a deleted file)');
  rmSync(stamp, { force: true });
  const began = new Date();
  const b = spawnSync(process.execPath, [path.join(root, 'tools', 'make', 'build.mjs')], { encoding: 'utf8', maxBuffer: 1 << 26 });
  const said = (b.stdout + b.stderr).trim().split('\n').pop() ?? '';
  console.log(said);
  if (b.status !== 0) {
    console.error('the build did not succeed (the Editor busy? build by hand: node tools/make/build.mjs): no tour run');
    process.exit(1);
  }
  writeFileSync(stamp, source ?? '');
  utimesSync(stamp, began, began);
}

const commit = () => execFileSync('git', ['-C', root, 'log', '--oneline', '-1'], { encoding: 'utf8' }).trim().slice(0, 70);
const read = (f) => (existsSync(f) ? readFileSync(f, 'utf8') : '');

const TourSeconds = 1500;
const small = ['-screen-width', '640', '-screen-height', '360', '-screen-fullscreen', '0', '-detail', '0'];

async function once(file, log) {
  const run = file + '.run', begun = file + '.start';
  rmSync(run, { force: true });
  rmSync(begun, { force: true });
  rmSync(file + '.new', { force: true });
  const started = from ? 0 : await runGame(['-aboard', '-tour', begun, '-tour-start', ...(times ? ['-tour-times', times[0]] : []), ...small, '-logFile', log.replace(/(\.log)?$/, '-start.log')], { timeoutSeconds: 300 });
  const ran = await runGame(['-tour', run, ...gameArgs, ...small, '-logFile', log], { timeoutSeconds: TourSeconds });
  const start = from ? '' : read(begun) || `0 the start aboard: no line (the game did not write one, its exit code ${started})\n`;
  const said = read(run);
  writeFileSync(file + '.new', tourFile(commit(), start + said + runEnding(said, ran, TourSeconds)));
  rmSync(run, { force: true });
  rmSync(begun, { force: true });
}

const startUpright = (f) => { const l = read(f).split('\n').find((x) => x.startsWith('0 the start aboard')); return !l || /\| upright$/.test(l); };

const seconds = (start) => Math.floor((Date.now() - start) / 1000);
const lastLine = (f) => read(f).trimEnd().split('\n').pop();

if (repeat) {
  await takeLock('tour.mjs repeat');
  const dir = path.join(builds, 'repeat');
  mkdirSync(dir, { recursive: true });
  for (const f of readdirSync(dir)) if (/^run-.*\.(txt|log)$/.test(f)) rmSync(path.join(dir, f), { force: true });
  const files = [];
  for (let k = 1; k <= Number(repeat); k++) {
    const start = Date.now();
    const file = path.join(dir, `run-${k}.txt`);
    await once(file, path.join(dir, `run-${k}.log`));
    renameSync(file + '.new', file);
    console.log(`run ${k} of ${repeat}: ${lastLine(file)} (wall ${seconds(start)} s)`);
    files.push(file);
  }
  const s = spawnSync(process.execPath, [path.join(root, 'tools', 'check', 'tour-spread.mjs'), ...files], { stdio: 'inherit' });
  process.exit(s.status ?? 1);
}

await takeLock('tour.mjs');
const start = Date.now();
await once(out, path.join(builds, 'tour.log'));
process.stdout.write(read(out + '.new'));
console.log(`(wall ${seconds(start)} s)`);
if (existsSync(out)) {
  console.log('--- against the last run:');
  for (const l of difference(out, out + '.new')) console.log(l);
}
renameSync(out + '.new', out);
const ended = read(out).split('\n').find((l) => l.startsWith(cutShort) || l.startsWith(stoppedEarly));
if (ended?.startsWith(cutShort)) {
  console.log(`the run cut short: the game did not finish in ${TourSeconds} s of the clock (the Editor open beside it, or too slow a frame?)`);
  process.exit(1);
}
if (ended) {
  console.log(ended);
  process.exit(1);
}
if (firstMastHeld(read(out))) {
  console.log('the first crossing: the gust did NOT break the mast (line 9)');
  process.exit(1);
}
if (!startUpright(out)) {
  console.log('the start aboard: the raft did NOT stay upright, or its game wrote no line (line 0)');
  process.exit(1);
}
