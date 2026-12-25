// What the history of commits says a task cost and how fast it landed: the cost trailers read, the commits grouped by task and by week, the tables printed (task-costs.mjs and dev-speed.mjs share it).
import { execFileSync } from 'node:child_process';
import { developBranch, developTip, retiredBranches } from '../lib/branches.mjs';

const notTasks = new Set(['D', 'U', 'P', 'M', 'E', 'S', 'X', 'MP']);
const idPattern = /\b([A-Z]{1,2})(\d{1,3})\b/g;
const developMerge = new RegExp(`^Merge (?:remote-tracking )?(?:branch )?'?(?:origin\\/)?(?:${[developBranch, ...retiredBranches].map((b) => b.replace(/[/-]/g, (c) => '\\' + c)).join('|')})`);

export function taskOf(subject) {
  const branch = subject.match(/^Merge (?:remote-tracking )?(?:branch )?'?(?:origin\/)?(?:task|claude|feature|bugfix|hotfix)\/([A-Z]{1,2}\d{1,3})\b/);
  if (branch) return branch[1];
  if (developMerge.test(subject)) return null;
  for (const m of subject.matchAll(idPattern)) if (!notTasks.has(m[1])) return m[1] + m[2];
  return null;
}

export const isMerging = (commit) => commit.parents.length > 1 || /^(Merge|Batch merge)\b/i.test(commit.subject) || /\bbatch\b.*\bmerged?\b|\brebased?\b/i.test(commit.subject);

const num = (s) => Number(String(s ?? '').replace(/,/g, '')) || 0;
const roles = 'Host|Worker|Coordinator';

export function costOf(body) {
  const c = { roles: new Set(), minutes: 0, input: 0, cacheWrite: 0, cacheRead: 0, output: 0, tools: 0, failed: 0, checkMinutes: null, mergeMinutes: null, notHad: null };
  for (const line of body.split('\n')) {
    const m = line.match(new RegExp(`^(${roles})(-[A-Za-z]+)?:\\s*(.*)$`));
    if (!m) continue;
    const [, role, key, v] = m;
    if (!key) { c.roles.add(role); continue; }
    if (key === '-Time') c.minutes += num(v.match(/([\d,.]+)\s*min/)?.[1]);
    if (key === '-Tokens') {
      const g = (k) => num(v.match(new RegExp(`${k} ([\\d,]+)`))?.[1]);
      c.input += g('input'); c.cacheWrite += g('cache write'); c.output += g('output');
      c.cacheRead += num(v.match(/([\d,]+) cache read/)?.[1]);
    }
    if (key === '-Tools') { c.tools += num(v.match(/([\d,]+) calls/)?.[1]); c.failed += num(v.match(/([\d,]+) failed/)?.[1]); }
    if (key === '-Checks') c.checkMinutes = (c.checkMinutes ?? 0) + num(v.match(/([\d,.]+)\s*min/)?.[1]);
    if (key === '-Merging') c.mergeMinutes = (c.mergeMinutes ?? 0) + num(v.match(/([\d,.]+)\s*min/)?.[1]);
    if (key === '-Cost') { c.roles.add(role); c.notHad = v.replace(/^not had\s*/, '').replace(/^\(|\)$/g, ''); }
  }
  return c;
}

export const ite = (c) => c.input + 1.25 * c.cacheWrite + 0.1 * c.cacheRead + 5 * c.output;
export const hasCost = (c) => c.minutes > 0 || ite(c) > 0;

const notCode = /\.(meta|png|jpe?g|gif|mp4|webm|unity|prefab|asset|mat|anim|controller|shadergraph|csv|json|txt|md|lock)$|(^|\/)goldens?\/|\.golden\.|(^|\/)docs\//i;
export const isCode = (file) => !notCode.test(file);

export function parseLog(text) {
  const commits = [];
  for (const rec of text.split('\x1e').slice(1)) {
    const [head, stat = ''] = rec.split('\x1d');
    const [hash, parents, date, subject, body] = head.split('\x1f');
    let code = 0, all = 0;
    for (const l of stat.split('\n')) {
      const [a, d, f] = l.split('\t');
      if (!f) continue;
      const n = (a === '-' ? 0 : +a) + (d === '-' ? 0 : +d);
      all += n; if (isCode(f)) code += n;
    }
    commits.push({ hash, parents: parents ? parents.split(' ') : [], date: new Date(date), subject, body: body ?? '', code, all });
  }
  return commits;
}

export function readHistory({ ref = developTip, since, cwd } = {}) {
  const args = ['log', ref, '--format=%x1e%H%x1f%P%x1f%aI%x1f%s%x1f%B%x1d', '--numstat', '--no-renames'];
  if (since) args.push(`--since=${/^\d{4}-\d\d-\d\d$/.test(since) ? `${since}T00:00:00Z` : since}`);
  return parseLog(execFileSync('git', args, { cwd, encoding: 'utf8', maxBuffer: 1 << 30 }));
}

export function weekOf(date) {
  const d = new Date(Date.UTC(date.getUTCFullYear(), date.getUTCMonth(), date.getUTCDate()));
  d.setUTCDate(d.getUTCDate() - ((d.getUTCDay() + 6) % 7));
  return d.toISOString().slice(0, 10);
}

export function weeksFrom(start, end) {
  const out = [];
  for (let d = new Date(weekOf(start) + 'T00:00:00Z'); d <= end; d.setUTCDate(d.getUTCDate() + 7)) out.push(d.toISOString().slice(0, 10));
  return out;
}

export const median = (xs) => {
  if (!xs.length) return null;
  const s = [...xs].sort((a, b) => a - b), m = s.length >> 1;
  return s.length % 2 ? s[m] : (s[m - 1] + s[m]) / 2;
};

export function tasksOf(commits) {
  const tasks = new Map();
  for (const c of commits) {
    const id = taskOf(c.subject);
    if (!id) continue;
    const t = tasks.get(id) ?? { id, commits: [], first: c.date, last: c.date };
    t.commits.push(c);
    if (c.date < t.first) t.first = c.date;
    if (c.date > t.last) t.last = c.date;
    tasks.set(id, t);
  }
  for (const t of tasks.values()) {
    const own = t.commits.filter((c) => c.parents.length < 2);
    t.ownCommits = own.length;
    t.code = own.reduce((s, c) => s + c.code, 0);
    t.hours = (t.last - t.first) / 3600000;
  }
  return [...tasks.values()];
}

function costed(t) {
  const sum = { minutes: 0, ite: 0, checkMinutes: 0, checkKnown: 0, mergeMinutes: 0, costedCommits: 0, notHad: 0 };
  for (const c of t.commits) {
    const k = costOf(c.body);
    if (k.notHad != null) sum.notHad++;
    if (!hasCost(k)) continue;
    sum.costedCommits++;
    sum.minutes += k.minutes; sum.ite += ite(k);
    if (k.checkMinutes != null) { sum.checkMinutes += k.checkMinutes; sum.checkKnown += k.minutes; }
    sum.mergeMinutes += isMerging(c) ? k.minutes : (k.mergeMinutes ?? 0);
  }
  return sum;
}

export function taskCosts(commits, { price } = {}) {
  const rows = tasksOf(commits).map((t) => ({ ...t, ...costed(t) })).filter((t) => t.costedCommits || t.notHad);
  for (const r of rows) {
    r.usd = price ? (r.ite * price) / 1e6 : null;
    r.perLine = r.code && r.ite ? r.ite / r.code : null;
    r.week = weekOf(r.last);
  }
  return rows.sort((a, b) => b.last - a.last);
}

export function weeklyCosts(rows) {
  const weeks = new Map();
  for (const r of rows) (weeks.get(r.week) ?? weeks.set(r.week, []).get(r.week)).push(r);
  return [...weeks.entries()].sort(([a], [b]) => a.localeCompare(b)).map(([week, rs]) => {
    const costedRows = rs.filter((r) => r.costedCommits);
    const minutes = costedRows.reduce((s, r) => s + r.minutes, 0);
    const known = costedRows.reduce((s, r) => s + r.checkKnown, 0);
    return {
      week, tasks: costedRows.length, notHad: rs.reduce((s, r) => s + r.notHad, 0),
      minutes: median(costedRows.map((r) => r.minutes)), ite: median(costedRows.map((r) => r.ite)),
      usd: costedRows.some((r) => r.usd != null) ? median(costedRows.map((r) => r.usd)) : null,
      perLine: median(costedRows.filter((r) => r.perLine != null).map((r) => r.perLine)),
      mergeShare: minutes ? costedRows.reduce((s, r) => s + r.mergeMinutes, 0) / minutes : null,
      checkShare: known ? costedRows.reduce((s, r) => s + r.checkMinutes, 0) / known : null,
    };
  });
}

export function weeklySpeed(commits, { since, until = new Date() }) {
  const start = new Date(since + 'T00:00:00Z');
  const tasks = tasksOf(commits.filter((c) => c.date >= start));
  const byWeek = new Map(weeksFrom(start, until).map((w) => [w, []]));
  for (const t of tasks) byWeek.get(weekOf(t.last))?.push(t);
  const commitsByWeek = new Map();
  for (const c of commits) if (c.date >= start) commitsByWeek.set(weekOf(c.date), (commitsByWeek.get(weekOf(c.date)) ?? 0) + 1);
  return [...byWeek.entries()].map(([week, ts]) => ({
    week, commits: commitsByWeek.get(week) ?? 0, tasks: ts.length,
    commitsATask: median(ts.map((t) => t.ownCommits)), codeATask: median(ts.map((t) => t.code)), hoursATask: median(ts.map((t) => t.hours)),
  }));
}

const k = (n) => n == null ? '-' : n >= 1e6 ? `${(n / 1e6).toFixed(2)}M` : n >= 1e3 ? `${(n / 1e3).toFixed(0)}k` : String(Math.round(n));
const pct = (x) => x == null ? '-' : `${Math.round(100 * x)}%`;
const fixed = (x, d = 1) => x == null ? '-' : x.toFixed(d);
const dollars = (x) => x == null ? '-' : `$${x.toFixed(2)}`;

export function costTables(rows, { price } = {}) {
  const out = ['## By week', '', `| Week from | Tasks costed | Median minutes | Median cost (ite)${price ? ' | Median $' : ''} | Median ite a code line | Merging | Checks | Commits that said "not had" |`,
    `|---|---|---|---${price ? '|---' : ''}|---|---|---|---|`];
  for (const w of weeklyCosts(rows)) out.push(`| ${w.week} | ${w.tasks} | ${fixed(w.minutes, 0)} | ${k(w.ite)}${price ? ` | ${dollars(w.usd)}` : ''} | ${k(w.perLine)} | ${pct(w.mergeShare)} | ${pct(w.checkShare)} | ${w.notHad} |`);
  out.push('', '## By task', '', `| Task | Last commit | Commits costed | Minutes | Cost (ite)${price ? ' | $' : ''} | Code lines | ite a code line | Merging | Checks |`,
    `|---|---|---|---|---${price ? '|---' : ''}|---|---|---|---|`);
  for (const r of rows) {
    out.push(`| ${r.id} | ${r.last.toISOString().slice(0, 10)} | ${r.costedCommits} of ${r.commits.length} | ${Math.round(r.minutes)} | ${k(r.ite)}${price ? ` | ${dollars(r.usd)}` : ''} | ${r.code} | ${k(r.perLine)} | ${pct(r.minutes ? r.mergeMinutes / r.minutes : null)} | ${pct(r.checkKnown ? r.checkMinutes / r.checkKnown : null)} |`);
  }
  return out.join('\n');
}

export function speedTable(weeks) {
  const out = ['| Week from | Commits | Tasks finished | Median commits a task | Median code lines a task | Median hours, first commit to last |', '|---|---|---|---|---|---|'];
  for (const w of weeks) out.push(`| ${w.week} | ${w.commits} | ${w.tasks} | ${fixed(w.commitsATask, 0)} | ${fixed(w.codeATask, 0)} | ${fixed(w.hoursATask)} |`);
  return out.join('\n');
}
