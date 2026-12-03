#!/usr/bin/env node
// How fast tasks land, week by week, from git's history alone (no trailers needed): tasks finished, the median commits, code lines and hours from first commit to last a task; docs/work/dev-speed-baseline.md is its first table.
import { readHistory, weeklySpeed, speedTable } from './costs.mjs';
import { developTip } from '../lib/branches.mjs';

const usage = `node tools/telemetry/dev-speed.mjs [--ref origin/develop] [--since 2026-10-01] [--until <date>]
  a row a week (Monday on): the commits, the tasks whose last commit fell in it (a task is the id in a commit's subject),
  and over those tasks the median commits (merges left out), code lines (docs, text, data, pictures, scenes and assets
  left out) and hours from the task's first commit to its last`;
const argv = process.argv.slice(2);
if (argv.includes('--help') || argv.includes('-h')) { console.log(usage); process.exit(0); }
const opt = (name) => { const i = argv.indexOf(`--${name}`); return i >= 0 ? argv[i + 1] : undefined; };
const since = opt('since') ?? '2026-10-01';
const until = opt('until') ? new Date(opt('until') + 'T23:59:59Z') : new Date();
const commits = readHistory({ ref: opt('ref') ?? developTip }).filter((c) => c.date <= until);
console.log(speedTable(weeklySpeed(commits, { since, until })));
