#!/usr/bin/env node
import { readFileSync } from 'node:fs';

const usage = `node tools/check/tour-spread.mjs <run file> <run file> ...
Several runs of the tour (tools/check/tour.mjs repeat) side by side: for each line, whether every run agreed, and where
they did not, each number that moved as its lowest..highest. The slowest frame (real time) and the closing line
of wall time are left out of the agreeing, and said apart.`;

const files = process.argv.slice(2);
if (files.length < 2 || files.includes('--help')) { console.log(usage); process.exit(files.includes('--help') ? 0 : 1); }

const realTime = /slowest frame -?\d+ ms/;
const wall = /^\(the tour took /;
const runs = files.map((f) => readFileSync(f, 'utf8').split('\n').filter((l) => l.trim() !== '').slice(1));
const longest = Math.max(...runs.map((r) => r.length));
const number = /-?\d+(?:\.\d+)?/g;
let agreed = 0, differed = 0;
for (let i = 0; i < longest; i++) {
  const lines = runs.map((r) => r[i] ?? '(missing)');
  if (lines.some((l) => wall.test(l))) {
    console.log(`  wall: ${lines.map((l) => (/took (\d+) s/.exec(l) || [])[1] ?? '?').join(', ')} s of the clock`);
    continue;
  }
  if (lines.some((l) => l.startsWith('the run in one number:'))) {
    const sums = lines.map((l) => l.split(':')[1]?.trim() ?? '?');
    console.log(sums.every((s) => s === sums[0]) ? `same  the run in one number: ${sums[0]}` : `DIFF  the run in one number: ${sums.join(', ')}`);
    continue;
  }
  const masked = lines.map((l) => l.replace(realTime, 'slowest frame _ ms'));
  const frames = lines.map((l) => (/slowest frame (-?\d+) ms/.exec(l) || [])[1]).filter((x) => x !== undefined);
  const label = lines[0].split(':')[0];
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
console.log(`${agreed} line(s) the same in all ${runs.length} runs, ${differed} not`);
process.exit(differed ? 2 : 0);
