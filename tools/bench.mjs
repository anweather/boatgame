#!/usr/bin/env node
// Runs the build's benchmark (FrameMeter's views, BenchViews: each in its own weather, the same every run) and prints the table of frame times and the weather each view drew. Build first (node tools/build.mjs). A window opens for about five minutes.
import { existsSync, readFileSync, rmSync } from 'node:fs';
import path from 'node:path';
import { here, root, runGame } from './lib/machine.mjs';
import { columns } from './lib/frames.mjs';
import { take } from './lib/lock.mjs';
import { waitForEditors } from './lib/beside.mjs';
import { benchRows } from './lib/nightly.mjs';
import { expectedViews, judgeLines, linesFile, linesFrom, loadLines, sayLine } from './lib/benchlines.mjs';

const usage = `node tools/bench.mjs [width height] [out.csv] [more arguments for the game]     (default 2560 1440)
  e.g. node tools/bench.mjs 2560 1440 "" -bench-views fair-sea,island -bench-seconds 20
  -bench-own-weather   the sky from the seed's weather (storms, home waters, pace) as before T06, to compare
  at the lines' size each view is held to its kept line (tools/bench-lines.txt, T55): more than 7% under it fails (exit 1)
node tools/bench.mjs lines <a.csv> <b.csv> <c.csv>   the lines a kept file would hold: each view's median of the three runs`;
const args = process.argv.slice(2);
if (args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(0); }
if (args[0] === 'lines') {
  const runs = args.slice(1).map((f) => benchRows(readFileSync(f, 'utf8')));
  const head = readFileSync(args[1], 'utf8').split(/\r?\n/)[0];
  const size = /, (\d+x\d+),/.exec(head)?.[1] ?? '?';
  console.log(`# The frame rate's lines (T55, tools/lib/benchlines.mjs): a view more than 7% under its line fails. Moved only by the curator's commit.\n# size ${size}\n# from ${runs.length} runs: ${args.slice(1).map((f) => path.basename(f)).join(', ')}`);
  for (const [v, fps] of Object.entries(linesFrom(runs))) console.log(`${v.padEnd(16)} ${fps.toFixed(0)}`);
  process.exit(0);
}
const w = args[0] || '2560', h = args[1] || '1440';
const out = args[2] ? path.resolve(args[2]) : path.join(root, 'unity', 'Builds', `bench-${w}x${h}.csv`);
const drew = out.replace(/\.csv$/i, '') + '.weather.txt';
const more = args.slice(3);
if (!existsSync(here.game)) { console.log('no build: node tools/build.mjs first'); process.exit(1); }
await take('bench.mjs');
await waitForEditors();
rmSync(out, { force: true });
rmSync(drew, { force: true });
const code = await runGame(['-screen-width', w, '-screen-height', h, '-screen-fullscreen', '0', '-bench', out, '-logFile', path.join(root, 'unity', 'Builds', 'bench.log'), ...more]);
if (!existsSync(out)) { console.log(`no table: the game wrote nothing to ${out} (see unity/Builds/bench.log)`); process.exit(1); }
if (code !== 0) console.log(`the game ended with ${code} (see unity/Builds/bench.log)`);
for (const l of columns(readFileSync(out, 'utf8'))) console.log(l);
if (existsSync(drew)) {
  console.log('\nthe weather each view drew:');
  for (const l of readFileSync(drew, 'utf8').split(/\r?\n/).filter(Boolean)) console.log(`  ${l}`);
}
const lines = loadLines(linesFile(root));
if (!lines) console.log('\nno kept lines (tools/bench-lines.txt): nothing judged');
else if (lines.size !== `${w}x${h}`) console.log(`\nthe kept lines are at ${lines.size}, this run at ${w}x${h}: nothing judged`);
else {
  const j = judgeLines(benchRows(readFileSync(out, 'utf8')), lines, undefined, expectedViews(lines, more));
  console.log('\nagainst the kept lines (tools/bench-lines.txt):');
  for (const r of j.rows) console.log(`  ${sayLine(r)}`);
  if (j.unlined.length) console.log(`  no line yet: ${j.unlined.join(', ')}`);
  for (const v of j.missing) console.log(`  FAIL ${v}: NOT measured (a line kept and no row in the table)`);
  if (j.failed.length || j.missing.length) { console.log(`frame rate: ${j.failed.length} view(s) more than 7% under their line, ${j.missing.length} not measured`); process.exit(1); }
}
if (code !== 0) process.exit(1);
