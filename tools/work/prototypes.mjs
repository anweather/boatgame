#!/usr/bin/env node
// What the prototypes owe (#1542, docs/work/prototype-mode.md): tools/work/prototypes.txt's lines printed as "prototypes in this release, off by default" (list, which the release tool prints), and one line for a daily report (daily): how many are owed and how old the oldest, and how many of the merge's checks need the engine, with their seconds from the step log.
import { existsSync, readFileSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { readOwed, owedSummary, readSteps, checksCount } from '../lib/prototype.mjs';
import { logPath } from '../lib/steps.mjs';

export const OwedFile = 'tools/work/prototypes.txt';
const root = join(dirname(fileURLToPath(import.meta.url)), '..', '..');

const usage = `node tools/work/prototypes.mjs list     the prototypes in ${OwedFile}, as "prototypes in this release, off by default"
node tools/work/prototypes.mjs daily    one line for a daily report: the prototypes owed and the oldest's age; the merge's checks
                                        that need the engine and those that run without it, with seconds each from the step log`;

export function releaseLines(rows) {
  if (!rows.length) return ['prototypes in this release, off by default: none'];
  return [`prototypes in this release, off by default (${OwedFile}): ${rows.length}`, ...rows.map((r) => `  ${r.name}  experiment ${r.experiment}, tidy-up ${r.tidy}, began ${r.began}`)];
}

export function checksLine(count) {
  const each = count.rows.map((r) => `${r.name}${r.needsEngine ? ' (engine)' : ''} ${r.seconds === null ? '?' : Math.round(r.seconds)} s`).join(', ');
  return `merge checks: ${count.total}, ${count.engine} need the engine, ${count.plain} run without it; ${each}`;
}

export const readRows = (dir = root) => readOwed(readFileSync(join(dir, OwedFile), 'utf8')).rows;

async function main() {
  const [command] = process.argv.slice(2);
  if (command === 'list') { for (const l of releaseLines(readRows())) console.log(l); return; }
  if (command === 'daily') {
    const { checksOf } = await import('./merge.mjs');
    const log = logPath();
    const steps = existsSync(log) ? readSteps(readFileSync(log, 'utf8')) : [];
    console.log(owedSummary(readRows(), new Date().toISOString().slice(0, 10)));
    console.log(checksLine(checksCount(checksOf(), steps)));
    return;
  }
  console.log(usage);
  process.exit(command ? 1 : 0);
}

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) main();
