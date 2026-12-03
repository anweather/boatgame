#!/usr/bin/env node
// What each task cost and each week's median, from the cost trailers on the commits (commit-cost.mjs writes them): minutes, cost, cost a code line, and the share spent merging and on checks.
import { writeFileSync } from 'node:fs';
import { readHistory, taskCosts, costTables } from './costs.mjs';
import { developTip } from '../lib/branches.mjs';

const usage = `node tools/telemetry/task-costs.mjs [--ref origin/develop] [--since 2026-11-20] [--price <$ a million input tokens>] [--out <file.md>]
  per task (the id in a commit's subject) and per week (Monday on, by the task's last commit): the median minutes, cost in
  input-token equivalents (ite: input + 1.25 cache write + 0.1 cache read + 5 output), dollars with --price, ite a code
  line, the share of minutes spent merging (merge and batch commits, and git merge, rebase and stack.mjs in a commit's
  Host-Merging line) and on checks (Host-Checks; commits from before it are not counted in that share)`;
const argv = process.argv.slice(2);
if (argv.includes('--help') || argv.includes('-h')) { console.log(usage); process.exit(0); }
const opt = (name) => { const i = argv.indexOf(`--${name}`); return i >= 0 ? argv[i + 1] : undefined; };
const ref = opt('ref') ?? developTip;
const price = opt('price') ? Number(opt('price')) : null;
const rows = taskCosts(readHistory({ ref, since: opt('since') }), { price });
if (!rows.length) { console.error(`no task's commit on ${ref} carries cost trailers`); process.exit(1); }
const text = [`# What the tasks cost on ${ref}`, '', `${rows.length} tasks with a costed commit, ${rows.at(-1).first.toISOString().slice(0, 10)} to ${rows[0].last.toISOString().slice(0, 10)}.`, '', costTables(rows, { price }), ''].join('\n');
if (opt('out')) writeFileSync(opt('out'), text); else console.log(text);
