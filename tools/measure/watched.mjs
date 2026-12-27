#!/usr/bin/env node
// Says what the PC was doing during timings already made (tools/lib/watch.mjs): for each results file of tools/measure/bench.mjs that has its .pc.csv beside it, what held each view back, how hot and how fast the card ran, and what else was busy.
import { existsSync, readFileSync } from 'node:fs';
import { pcFile, readWatched, saidOf, viewsHeld } from '../lib/watch.mjs';

const files = process.argv.slice(2);
if (!files.length || files.includes('--help')) { console.log('node tools/measure/watched.mjs <results.csv> [more.csv ...]'); process.exit(files.length ? 0 : 1); }
for (const file of files) {
  console.log(`${file}:`);
  const pc = pcFile(file);
  for (const l of saidOf(viewsHeld(readFileSync(file, 'utf8')), existsSync(pc) ? readWatched(readFileSync(pc, 'utf8')) : [])) console.log(l);
}
