#!/usr/bin/env node
// Runs the build's benchmark (FrameMeter's views, BenchViews: each in its own weather, the same every run) and prints the table of frame times and the weather each view drew. Build first (node tools/make/build.mjs). A window opens for about twenty-five minutes a round.
import { existsSync, readFileSync, rmSync } from 'node:fs';
import path from 'node:path';
import { here, root, runGame, normalGame, playing } from '../lib/machine.mjs';
import { columns } from '../lib/frames.mjs';
import { take } from '../lib/lock.mjs';
import { waitForEditors } from '../lib/beside.mjs';
import { benchRows } from '../lib/nightly.mjs';
import { readWatched, saidOf, viewsHeld, watchPc } from '../lib/watch.mjs';
import { expectedViews, gameTimed, judgeLines, linesFile, linesFrom, loadLines, roundFiles, roundsAsked, sayLine, waitedIn } from '../lib/benchlines.mjs';

const usage = `node tools/measure/bench.mjs [width height] [out.csv] [more arguments for the game] [--rounds n]     (default 2560 1440)
  e.g. node tools/measure/bench.mjs 2560 1440 "" -bench-views fair-sea,island -bench-seconds 20
  -nothing-new         the game of before, to compare; without it the game as everybody plays it. The table's first line says which
  -bench-own-weather   the sky from the seed's weather (storms, home waters, pace) as before T06, to compare
  --rounds 3           the game run that many times (out-1.csv, out-2.csv, ...), each view judged by its median of the rounds (T62)
  --unwatched          without the watch on the PC's load, heat and clocks beside it (tools/lib/watch.mjs, <out>.pc.csv)
  at the lines' size each view is held to its kept line (tools/measure/bench-lines.txt on the PC, tools/measure/bench-lines.mac.txt on the Mac, T55, T68): more than 7% under it fails (exit 1)
node tools/measure/bench.mjs lines <a.csv> <b.csv> <c.csv>   the lines a kept file would hold: each view's median of the three runs`;
const asked = roundsAsked(process.argv.slice(2));
asked.unwatched = asked.args.includes('--unwatched');
const args = asked.args.filter((a) => a !== '--unwatched');
if (args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(0); }
if (asked.error) { console.log(`${asked.error}\n${usage}`); process.exit(1); }
if (args[0] === 'lines') {
  const runs = args.slice(1).map((f) => benchRows(readFileSync(f, 'utf8')));
  const head = readFileSync(args[1], 'utf8').split(/\r?\n/)[0];
  const size = /, (\d+x\d+),/.exec(head)?.[1] ?? '?';
  const games = [...new Set(args.slice(1).map((f) => gameTimed(readFileSync(f, 'utf8')) ?? 'an unnamed game'))];
  if (games.length > 1) { console.log(`these runs are not of one game: ${games.join('; ')}`); process.exit(1); }
  console.log(`# The frame rate's lines (T55, tools/lib/benchlines.mjs): a view more than 7% under its line fails. Moved only by the curator's commit.\n# size ${size}\n# game: ${games[0]}${args.slice(1).every((f) => waitedIn(readFileSync(f, 'utf8'))) ? '\n# waited: timed once the game was done with loading' : ''}\n# from ${runs.length} runs: ${args.slice(1).map((f) => path.basename(f)).join(', ')}`);
  for (const [v, fps] of Object.entries(linesFrom(runs))) console.log(`${v.padEnd(16)} ${fps.toFixed(0)}`);
  process.exit(0);
}
const w = args[0] || '2560', h = args[1] || '1440';
const out = args[2] ? path.resolve(args[2]) : path.join(root, 'unity', 'Builds', `bench-${w}x${h}.csv`);
const more = args.slice(3);
if (!existsSync(here.game)) { console.log('no build: node tools/make/build.mjs first'); process.exit(1); }
await take('bench.mjs');
await waitForEditors();
const outs = roundFiles(out, asked.rounds);
let ended = 0;
for (const [i, file] of outs.entries()) {
  const drew = file.replace(/\.csv$/i, '') + '.weather.txt';
  const log = path.join(root, 'unity', 'Builds', outs.length === 1 ? 'bench.log' : `bench-${i + 1}.log`);
  rmSync(file, { force: true });
  rmSync(drew, { force: true });
  if (outs.length > 1) console.log(`\nround ${i + 1} of ${outs.length}: ${file}`);
  const unwatch = asked.unwatched ? null : watchPc(file);
  const code = await runGame(playing(normalGame, ['-screen-width', w, '-screen-height', h, ...(more.includes('-screen-fullscreen') ? [] : ['-screen-fullscreen', '0']), '-bench', file, '-logFile', log, ...more]));
  const watched = unwatch?.();
  if (!existsSync(file)) { console.log(`no table: the game wrote nothing to ${file} (see ${log})`); process.exit(1); }
  if (code !== 0) { console.log(`the game ended with ${code} (see ${log})`); ended = code; }
  for (const l of columns(readFileSync(file, 'utf8'))) console.log(l);
  if (existsSync(drew)) {
    console.log('\nthe weather each view drew:');
    for (const l of readFileSync(drew, 'utf8').split(/\r?\n/).filter(Boolean)) console.log(`  ${l}`);
  }
  if (watched) {
    console.log(`\nwhat held each view back, and what the PC did (${watched}):`);
    for (const l of saidOf(viewsHeld(readFileSync(file, 'utf8')), readWatched(readFileSync(watched, 'utf8')))) console.log(l);
  }
}
const measured = linesFrom(outs.map((f) => benchRows(readFileSync(f, 'utf8'))));
const linesPath = linesFile(root);
const lines = loadLines(linesPath);
const timed = [...new Set(outs.map((f) => gameTimed(readFileSync(f, 'utf8')) ?? 'an unnamed game'))].join('; ');
const linesName = path.relative(root, linesPath).split(path.sep).join('/');
if (!lines) console.log(`\nno kept lines (${linesName}): nothing judged`);
else if (lines.size !== `${w}x${h}`) console.log(`\nthe kept lines are at ${lines.size}, this run at ${w}x${h}: nothing judged`);
else if (timed !== lines.game) console.log(`\nthe kept lines (${linesName}) are of ${lines.game}, this run of ${timed}: nothing judged`);
else if (!lines.waited && outs.some((f) => waitedIn(readFileSync(f, 'utf8')))) console.log(`\nthe kept lines (${linesName}) are of the old way, their first view timed while the world still loaded: nothing judged until they are taken again (three runs, then: node tools/measure/bench.mjs lines <a.csv> <b.csv> <c.csv>)`);
else {
  const j = judgeLines(measured, lines, undefined, expectedViews(lines, more));
  console.log(`\nagainst the kept lines (${linesName})${outs.length > 1 ? `, each view the median of ${outs.length} rounds` : ''}:`);
  for (const r of j.rows) console.log(`  ${sayLine(r)}`);
  if (j.unlined.length) console.log(`  no line yet: ${j.unlined.join(', ')}`);
  for (const v of j.missing) console.log(`  FAIL ${v}: NOT measured (a line kept and no row in the table)`);
  if (j.failed.length || j.missing.length) { console.log(`frame rate: ${j.failed.length} view(s) more than 7% under their line, ${j.missing.length} not measured`); process.exit(1); }
}
if (ended !== 0) process.exit(1);
