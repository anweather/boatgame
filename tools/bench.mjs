#!/usr/bin/env node
// Runs the build's benchmark (FrameMeter's views, BenchViews: each in its own weather, the same every run) and prints the table of frame times and the weather each view drew. Build first (node tools/build.mjs). A window opens for about five minutes.
import { existsSync, readFileSync, rmSync } from 'node:fs';
import path from 'node:path';
import { here, root, runGame } from './lib/machine.mjs';
import { columns } from './lib/frames.mjs';
import { take } from './lib/lock.mjs';
import { waitForEditors } from './lib/beside.mjs';

const usage = `node tools/bench.mjs [width height] [out.csv] [more arguments for the game]     (default 2560 1440)
  e.g. node tools/bench.mjs 2560 1440 "" -bench-views fair-sea,island -bench-seconds 20
  -bench-own-weather   the sky from the seed's weather (storms, home waters, pace) as before T06, to compare`;
const args = process.argv.slice(2);
if (args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(0); }
const w = args[0] || '2560', h = args[1] || '1440';
const out = args[2] ? path.resolve(args[2]) : path.join(root, 'unity', 'Builds', `bench-${w}x${h}.csv`);
const drew = out.replace(/\.csv$/i, '') + '.weather.txt';
const more = args.slice(3);
if (!existsSync(here.game)) { console.log('no build: node tools/build.mjs first'); process.exit(1); }
await take('bench.mjs');
await waitForEditors();
rmSync(out, { force: true });
rmSync(drew, { force: true });
await runGame(['-screen-width', w, '-screen-height', h, '-screen-fullscreen', '0', '-bench', out, '-logFile', path.join(root, 'unity', 'Builds', 'bench.log'), ...more]);
if (!existsSync(out)) { console.log(`no table: the game wrote nothing to ${out} (see unity/Builds/bench.log)`); process.exit(1); }
for (const l of columns(readFileSync(out, 'utf8'))) console.log(l);
if (existsSync(drew)) {
  console.log('\nthe weather each view drew:');
  for (const l of readFileSync(drew, 'utf8').split(/\r?\n/).filter(Boolean)) console.log(`  ${l}`);
}
