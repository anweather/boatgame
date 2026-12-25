#!/usr/bin/env node
import { readFileSync } from 'node:fs';
import { closed } from '../lib/tour.mjs';

const usage = `node tools/check/tour-spread.mjs <run file> <run file> ...
Several runs of the tour (tools/check/tour.mjs repeat) side by side: for each line, whether every run agreed, and where
they did not, each number that moved as its lowest..highest. The slowest frame (real time) and the closing line
of wall time are left out of the agreeing, and said apart. A run with a line the others have not (one cut short, B400)
differs there; any line or the one number differing exits 2. So does a run the game did not close, with no
"(the tour took ...)" line at its end (or "errors in the log", -tour-swim's and -tour-wrap's), whatever the others say:
two runs that crashed at the same place agree, and are still not runs.`;

const files = process.argv.slice(2);
if (files.length < 2 || files.includes('--help')) { console.log(usage); process.exit(files.includes('--help') ? 0 : 1); }

const realTime = /slowest frame -?\d+ ms/;
const wall = /^\(the tour took /;
const sumLine = 'the run in one number:';
const texts = files.map((f) => readFileSync(f, 'utf8').split('\n').filter((l) => l.trim() !== '').slice(1));
const sums = texts.map((t) => t.find((l) => l.startsWith(sumLine))?.slice(sumLine.length).trim() ?? '?');
const walls = texts.map((t) => t.find((l) => wall.test(l)));
const runs = texts.map((t) => t.filter((l) => !l.startsWith(sumLine) && !wall.test(l)));
const longest = Math.max(...runs.map((r) => r.length));
const number = /-?\d+(?:\.\d+)?/g;
let agreed = 0, differed = 0;
for (let i = 0; i < longest; i++) {
  const lines = runs.map((r) => r[i] ?? '(missing)');
  const masked = lines.map((l) => l.replace(realTime, 'slowest frame _ ms'));
  const frames = lines.map((l) => (/slowest frame (-?\d+) ms/.exec(l) || [])[1]).filter((x) => x !== undefined);
  const label = (lines.find((l) => l !== '(missing)') ?? '').split(':')[0];
  const slow = frames.length ? ` (slowest frame ${Math.min(...frames)}..${Math.max(...frames)} ms)` : '';
  if (masked.every((l) => l === masked[0])) { agreed++; console.log(`same  ${label}${slow}`); continue; }
  differed++;
  const shapes = masked.map((l) => l.replace(number, '#'));
  if (!shapes.every((s) => s === shapes[0])) {
    console.log(`DIFF  ${label}: the words differ`);
    for (const [k, l] of masked.entries()) console.log(`      run ${k + 1}: ${l.slice(0, 220)}`);
    continue;
  }
  const values = masked.map((l) => l.match(number) || []);
  let n = 0;
  const spread = shapes[0].replace(/#/g, () => {
    const at = values.map((v) => Number(v[n]));
    const said = values.map((v) => v[n]);
    n++;
    if (said.every((v) => v === said[0])) return said[0];
    return `[${Math.min(...at)}..${Math.max(...at)}]`;
  });
  console.log(`DIFF  ${label}${slow}\n      ${spread.slice(label.length + 2, 400)}`);
}
if (walls.some(Boolean)) console.log(`  wall: ${walls.map((l) => (/took (\d+) s/.exec(l ?? '') || [])[1] ?? '?').join(', ')} s of the clock`);
const sumsAgree = sums.every((x) => x === sums[0]);
console.log(sumsAgree ? `same  ${sumLine} ${sums[0]}` : `DIFF  ${sumLine} ${sums.join(', ')}`);
if (!sumsAgree && !differed) differed++;
console.log(`${agreed} line(s) the same in all ${runs.length} runs, ${differed} not`);
const unclosed = files.filter((f) => !closed(readFileSync(f, 'utf8')));
for (const f of unclosed) {
  const t = texts[files.indexOf(f)].filter((l) => !l.startsWith(sumLine));
  console.log(`STOP  run ${files.indexOf(f) + 1} (${f}): the game stopped before the end of the run; its last line: ${(t.at(-1) ?? '(none)').slice(0, 200)}`);
}
process.exit(differed || unclosed.length ? 2 : 0);
