// The backlog's burn-down by day: every issue counted by the day it was opened and closed, split into tasks, ideas and experiments, written as a CSV for the daily report.
import { execFileSync } from 'node:child_process';
import { writeFileSync } from 'node:fs';

const KINDS = ['task', 'idea', 'experiment'];
const LOCAL_OFFSET_HOURS = -7;

export function kindOf(labels) {
  if (labels.includes('experiment')) return 'experiment';
  if (labels.includes('idea')) return 'idea';
  return 'task';
}

export function localDay(iso) {
  return new Date(new Date(iso).getTime() + LOCAL_OFFSET_HOURS * 3600e3).toISOString().slice(0, 10);
}

export function byDay(issues) {
  const counts = new Map();
  const bump = (day, kind, field) => {
    if (!counts.has(day)) counts.set(day, Object.fromEntries(KINDS.map((k) => [k, { opened: 0, closed: 0 }])));
    counts.get(day)[kind][field] += 1;
  };
  for (const issue of issues) {
    const kind = kindOf(issue.labels.map((l) => l.name));
    bump(localDay(issue.createdAt), kind, 'opened');
    if (issue.closedAt) bump(localDay(issue.closedAt), kind, 'closed');
  }
  const days = [...counts.keys()].sort();
  if (!days.length) return [];
  const rows = [];
  const running = Object.fromEntries(KINDS.map((k) => [k, { opened: 0, closed: 0 }]));
  const last = new Date(days[days.length - 1] + 'T00:00:00Z');
  for (let d = new Date(days[0] + 'T00:00:00Z'); d <= last; d = new Date(d.getTime() + 864e5)) {
    const day = d.toISOString().slice(0, 10);
    for (const kind of KINDS) {
      const c = counts.get(day)?.[kind] ?? { opened: 0, closed: 0 };
      running[kind].opened += c.opened;
      running[kind].closed += c.closed;
      rows.push({ day, kind, opened: c.opened, closed: c.closed, opened_total: running[kind].opened, closed_total: running[kind].closed, open_at_end: running[kind].opened - running[kind].closed });
    }
  }
  return rows;
}

export function toCsv(rows) {
  const columns = ['day', 'kind', 'opened', 'closed', 'opened_total', 'closed_total', 'open_at_end'];
  return [columns.join(','), ...rows.map((r) => columns.map((c) => r[c]).join(','))].join('\n') + '\n';
}

export function summary(rows) {
  const days = [...new Set(rows.map((r) => r.day))].sort();
  const last7 = new Set(days.slice(-7));
  const yesterday = days[days.length - 2];
  const sum = (list, field) => list.reduce((s, r) => s + r[field], 0);
  return Object.fromEntries(KINDS.map((kind) => {
    const mine = rows.filter((r) => r.kind === kind);
    const week = mine.filter((r) => last7.has(r.day));
    const prior = mine.filter((r) => r.day === yesterday);
    return [kind, { open: sum(mine, 'opened') - sum(mine, 'closed'), opened7: sum(week, 'opened'), closed7: sum(week, 'closed'), openedYesterday: sum(prior, 'opened'), closedYesterday: sum(prior, 'closed') }];
  }));
}

function main() {
  const out = process.argv[2];
  if (!out) {
    console.error('usage: node tools/work/backlog-burn.mjs <out.csv>');
    process.exit(2);
  }
  const json = execFileSync('gh', ['issue', 'list', '--state', 'all', '--limit', '10000', '--json', 'number,createdAt,closedAt,labels'], { encoding: 'utf8', maxBuffer: 256 * 1024 * 1024 });
  const rows = byDay(JSON.parse(json));
  writeFileSync(out, toCsv(rows));
  console.log(JSON.stringify({ file: out, through: rows.at(-1)?.day, ...summary(rows) }, null, 1));
}

if (process.argv[1] && import.meta.url.endsWith(process.argv[1].replace(/\\/g, '/').split('/').pop())) main();
