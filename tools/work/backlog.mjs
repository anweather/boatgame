#!/usr/bin/env node
// The backlog, kept as GitHub's issues (T72): what can be started, taking a task, its status, a builder's report and a new task, read from the issues or from the copy fetched last.
import { readFileSync } from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import {
  statuses, lanes, people, takers, groups, labelsOf, bodyOf, titleOf, idOfTitle, idOfIssue, gh, api, pause, repo,
  backlog, fetchAll, saveCache, milestones, ensureLabels, setLabels, moveCard, recentIssues, draftLabel,
} from '../lib/tasks.mjs';
import { branchFor, developTip, isExperiment, lookBranch } from '../lib/branches.mjs';

export { takers };
const usage = `node tools/work/backlog.mjs <command> [--offline]
  next [who]              what can be started now, by priority then in order (who: ${people.join(', ')})
  next builder <taker>    the same, for one machine's builder (taker: ${Object.keys(takers).join(', ')}; pc2 is the PC's second clone, pc's lane)
  list [status]           every task, or those with one status
  show <id>               one task: its issue, what it needs and what needs it, its write-up
  tree                    the open tasks by theme, epic and feature, with their issues' numbers
  take <taker> [<id>]     take the first task that machine's builder can start (or the one named, if it can be): labels it doing, by that taker (read back: a taker labelled first keeps it, the later goes on to the next), and names its branch (feature/, bugfix/ or chore/, tools/lib/branches.mjs)
  set <id> <status>       change a task's status (${statuses.join(', ')}): its label, open or closed, its card on the board
  report <id> <file>      put a builder's report (the file, Markdown) on the task's issue as a comment
  add <id> "<name>" --size S|M|L --who <who> --group <${groups.map((g) => g.id).join('|')}> --feature <issue>
      [--lane pc|mac] [--needs A,B] [--after <id>] [--status ready] [--waits "<what>"] [--chore] --spec <file>
                          make a new task's issue, its write-up the file's text (the curator); --chore labels it kind:chore (a chore/ branch)
  need <id> <ids|->       what a task needs, comma separated (- for nothing)
  fetch                   read every task's issue into .cache/backlog.json, the copy used with --offline
  check                   fail on an unknown need, a cycle, a bad status, a ready builder's task with no write-up, a ready L
                          task (split it first), over 6 "Done when" lines, an open task under no feature, an id in two issues`;

export const maxDoneWhen = 6;
export const doneWhenLines = (text) => {
  const at = text.search(/^## Done when/m);
  if (at < 0) return 0;
  const rest = text.slice(at).split('\n').slice(1);
  const end = rest.findIndex((l) => l.startsWith('## ') || l.startsWith('<!-- /write-up'));
  return (end < 0 ? rest : rest.slice(0, end)).filter((l) => /^- /.test(l)).length;
};
export function tooBig(t, specText) {
  if (t.status !== 'ready' || t.who !== 'builder') return null;
  if (t.size === 'L') return `${t.id}: size L, ready for a builder: split it first (a curator task "Split ${t.id}" that it needs, its parts as tasks)`;
  const n = specText == null ? 0 : doneWhenLines(specText);
  if (n > maxDoneWhen) return `${t.id}: its write-up's "Done when" has ${n} lines (at most ${maxDoneWhen}): prune it, or split the task`;
  return null;
}

export function problemsOf(data) {
  const found = (data.odd ?? []).map((text) => ({ text, ids: [] }));
  const note = (text, ...ids) => found.push({ text, ids });
  const byId = new Map();
  const features = new Set((data.tree ?? []).filter((n) => n.type === 'feature').map((n) => n.number));
  for (const t of data.tasks) {
    const big = tooBig(t, t.writeup ?? '');
    if (big) note(big, t.id);
    if (byId.has(t.id)) note(`${t.id}: in two issues, #${byId.get(t.id).number} and #${t.number}`, t.id);
    byId.set(t.id, t);
    if (!statuses.includes(t.status)) note(`${t.id}: status "${t.status}"`, t.id);
    if (!people.includes(t.who)) note(`${t.id}: who "${t.who}"`, t.id);
    if (!groups.some((g) => g.id === t.group)) note(`${t.id}: group "${t.group}"`, t.id);
    if (t.lane && !lanes.includes(t.lane)) note(`${t.id}: lane "${t.lane}"`, t.id);
    if (t.status === 'ready' && t.who === 'builder' && !t.writeup && !t.spec) note(`${t.id}: ready for a builder with no write-up`, t.id);
    if (data.tree && t.status !== 'done' && !features.has(t.parent)) note(`${t.id} (#${t.number}) is open and under no feature`, t.id);
  }
  for (const t of data.tasks) for (const n of t.needs) if (!byId.has(n)) note(`${t.id}: needs ${n}, which is not a task`, t.id);
  const state = new Map();
  const walk = (id, trail) => {
    if (state.get(id) === 2 || !byId.has(id)) return;
    if (state.get(id) === 1) { note(`a cycle: ${[...trail, id].join(' -> ')}`, ...trail, id); return; }
    state.set(id, 1);
    for (const n of byId.get(id).needs) walk(n, [...trail, id]);
    state.set(id, 2);
  };
  for (const t of data.tasks) walk(t.id, []);
  return found;
}

export const problems = (data) => problemsOf(data).map((p) => p.text);

export function sortProblems(found, ids) {
  const mine = found.filter((p) => p.ids.some((i) => ids.includes(i)));
  return { mine: mine.map((p) => p.text), others: found.filter((p) => !mine.includes(p)).map((p) => p.text) };
}

const warnOthers = (others) => {
  if (others.length) console.error(`The backlog has problems with other tasks, left for the curator (node tools/work/backlog.mjs check):\n${others.map((x) => '  ' + x).join('\n')}`);
};

const openNeeds = (data, t) => t.needs.filter((n) => data.tasks.find((x) => x.id === n)?.status !== 'done');
export const line = (data, t) => {
  const waiting = openNeeds(data, t);
  return `${t.id.padEnd(4)} ${t.status.padEnd(7)} ${t.size} ${t.who.padEnd(7)} ${t.name}` +
    (t.priority ? `  [${t.priority}]` : '') + (t.lane ? `  [${t.lane}]` : '') + (t.by ? `  [by ${t.by}]` : '') + (waiting.length ? `  [needs ${waiting.join(', ')}]` : '') + (t.waits ? `  [waits on: ${t.waits}]` : '') + (t.number ? `  #${t.number}` : '');
};

const priorities = ['p1', 'p2', 'p3'];
const rankOf = (t) => (priorities.includes(t.priority) ? priorities.indexOf(t.priority) : priorities.length);
export const byPriority = (tasks) => [...tasks].sort((x, y) => rankOf(x) - rankOf(y));

export const startable = (data, taker) => byPriority(data.tasks.filter((t) => t.status === 'ready' && !openNeeds(data, t).length && t.who === 'builder' && (!t.lane || t.lane === takers[taker])));
export function takeFor(data, taker, id) {
  const t = startable(data, taker).find((x) => !id || x.id === id);
  if (!t) return null;
  t.status = 'doing';
  t.by = taker;
  return t;
}

export function orderAfter(data, id) {
  const i = data.tasks.findIndex((t) => t.id === id);
  if (i < 0) return null;
  const here = data.tasks[i].order;
  const next = data.tasks[i + 1]?.order;
  return next == null ? here + 10 : (here + next) / 2;
}

export function holderOf(issues, id) {
  const seen = new Map();
  for (const i of issues) if (idOfIssue(i) === id) seen.set(i.number, i);
  return [...seen.values()].sort((x, y) => x.number - y.number)[0] ?? null;
}

export function nextFreeId(id, ids) {
  const [, letters, digits] = id.match(/^([A-Z]+)(\d+)/);
  const used = ids.map((x) => String(x ?? '').match(/^([A-Z]+)(\d+)[a-z]?$/)).filter((m) => m && m[1] === letters).map((m) => Number(m[2]));
  return `${letters}${Math.max(Number(digits), ...used) + 1}`;
}

const recentTasks = (since) => [...recentIssues('type:task', since), ...recentIssues(draftLabel, since, 'open')];
const openDrafts = () => recentIssues(draftLabel, new Date(0).toISOString(), 'open');

function madeAlready(t) {
  return () => openDrafts().find((i) => i.title === titleOf(t) && idOfIssue(i) === t.id) ?? null;
}

const parentOf = (i) => (i.parent_issue_url ? Number(String(i.parent_issue_url).split('/').pop()) : null);

function halfMade(t, made, what, e) {
  const said = String(e?.stderr || e?.message).trim().split('\n')[0].slice(0, 160);
  return [
    `#${made.number} was made for ${t.id} "${t.name}" (${made.html_url ?? url(made)}), but ${what} (${said}).`,
    `It is labelled ${draftLabel}, so no one counts it as a task and it blocks no one.`,
    `Run the same add again to finish it (it picks #${made.number} up), or close #${made.number} to give it up.`,
  ];
}

function settleId(data, t, since, write) {
  for (let round = 0; round < 5; round++) {
    const recent = recentTasks(since);
    const holder = holderOf(recent, t.id);
    if (!holder || holder.number === t.number) return;
    const was = t.id;
    t.id = nextFreeId(t.id, [...data.tasks.map((x) => x.id), ...recent.map(idOfIssue)]);
    api('PATCH', `repos/${repo()}/issues/${t.number}`, { title: titleOf(t), body: bodyOf(t, write) });
    console.error(`${was} was given to #${holder.number} at the same moment by another add, the lower number keeping it: this task (#${t.number}) is ${t.id} now`);
  }
  api('PATCH', `repos/${repo()}/issues/${t.number}`, { state: 'closed', state_reason: 'not_planned' });
  throw new Error(`#${t.number} found no free id in five tries, its ids taken by other adds as fast as it chose them: closed as a duplicate; run the add again`);
}

export function firstLabelled(events, names) {
  const at = new Map();
  for (const e of events) if (e.event === 'labeled' && names.includes(e.label?.name)) at.set(e.label.name, e.id);
  if (!names.every((n) => at.has(n))) return null;
  return [...names].sort((x, y) => at.get(x) - at.get(y))[0];
}

function eventsOf(number) {
  const out = [];
  for (let page = 1; ; page++) {
    const got = api('GET', `repos/${repo()}/issues/${number}/events?per_page=100&page=${page}`);
    out.push(...got);
    if (got.length < 100) return out;
  }
}

const labelNames = (issue) => issue.labels.map((l) => (typeof l === 'string' ? l : l.name));
const takersOn = (names) => names.filter((l) => l.startsWith('by:'));

function claim(t, taker) {
  const at = `repos/${repo()}/issues/${t.number}`;
  const before = labelNames(api('GET', at));
  if (takersOn(before).length) return { ok: false, why: `taken by ${takersOn(before).map((l) => l.slice(3)).join(', ')} already` };
  if (!before.includes('status:ready')) return { ok: false, why: `no longer ready (${before.find((l) => l.startsWith('status:')) ?? 'no status'})` };
  const mine = `by:${taker}`;
  api('POST', `${at}/labels`, { labels: [mine] }, { again: true });
  const bys = takersOn(labelNames(api('GET', at)));
  if (bys.length === 1 && bys[0] === mine) return { ok: true };
  let first = null;
  for (let tries = 0; tries < 3 && bys.includes(mine) && !first; tries++) {
    if (tries) pause(1000);
    first = firstLabelled(eventsOf(t.number), bys);
  }
  if (first === mine) return { ok: true };
  try { api('DELETE', `${at}/labels/${encodeURIComponent(mine)}`); } catch (e) { console.error(`${mine} not taken off ${t.id} (#${t.number}), take it off by hand: ${String(e.stderr || e.message).slice(0, 160)}`); }
  return { ok: false, why: first ? `taken by ${first.slice(3)} a moment before` : `taken by ${bys.filter((l) => l !== mine).map((l) => l.slice(3)).join(', ')} at the same moment` };
}

function finishTake(data, t) {
  const at = `repos/${repo()}/issues/${t.number}`;
  api('POST', `${at}/labels`, { labels: ['status:doing'] }, { again: true });
  try { api('DELETE', `${at}/labels/${encodeURIComponent('status:ready')}`); } catch (e) { if (!/HTTP 404/.test(String(e.stderr || e.message))) throw e; }
  try { moveCard(t.nodeId, 'doing'); } catch (e) { console.error(`the board's card not moved: ${String(e.message).slice(0, 160)}`); }
  saveCache(data);
}

const url = (t) => `https://github.com/${repo()}/issues/${t.number}`;

function writeStatus(data, t, status) {
  t.status = status;
  if (status === 'ready' || status === 'later') delete t.by;
  setLabels(t.number, labelsOf(t));
  api('PATCH', `repos/${repo()}/issues/${t.number}`, status === 'done' ? { state: 'closed', state_reason: 'completed' } : { state: 'open' });
  try { moveCard(t.nodeId, status); } catch (e) { console.error(`the board's card not moved: ${String(e.message).slice(0, 160)}`); }
  saveCache(data);
}

function blockedBy(data, t) {
  for (const n of t.needs) {
    const other = data.tasks.find((x) => x.id === n);
    if (!other || other.status === 'done') continue;
    try { api('POST', `repos/${repo()}/issues/${t.number}/dependencies/blocked_by`, { issue_id: other.databaseId }, { again: true }); } catch (e) {
      if (!/already|exists|422/i.test(String(e.stderr || e.message))) console.error(`${t.id} blocked by ${n}: ${String(e.stderr || e.message).slice(0, 160)}`);
    }
    pause(500);
  }
}

function flags(args) {
  const out = { _: [] };
  for (let i = 0; i < args.length; i++) {
    if (args[i].startsWith('--')) { out[args[i].slice(2)] = args[i + 1] && !args[i + 1].startsWith('--') ? args[++i] : true; } else out._.push(args[i]);
  }
  return out;
}

function main() {
  const started = Date.now();
  const f = flags(process.argv.slice(2));
  const [command, a, b] = f._;
  const fail = (lines) => { console.error(lines.join('\n')); process.exit(1); };
  const reads = ['next', 'list', 'show', 'tree', 'check'];
  if (!command || !['fetch', 'take', 'set', 'report', 'add', 'need', ...reads].includes(command)) { console.log(usage); process.exit(command ? 1 : 0); }
  const data = command === 'fetch' ? fetchAll() : backlog({ offline: Boolean(f.offline) && reads.includes(command) });
  const find = (id) => data.tasks.find((x) => x.id === id) ?? fail([`no task ${id}`]);

  if (command === 'fetch') {
    console.log(`${data.tasks.length} tasks and ${data.tree.length} themes, epics and features read into .cache/backlog.json`);
  } else if (command === 'next') {
    const found = problemsOf(data);
    warnOthers(found.map((p) => p.text));
    const troubled = new Set(found.flatMap((p) => p.ids));
    if (b && !takers[b]) fail([`taker must be one of: ${Object.keys(takers).join(', ')}`]);
    const can = (b ? startable(data, b) : byPriority(data.tasks.filter((t) => t.status === 'ready' && !openNeeds(data, t).length && (!a || t.who === a)))).filter((t) => !troubled.has(t.id));
    const doing = data.tasks.filter((t) => t.status === 'doing' && (!a || t.who === a));
    if (doing.length) console.log('In hand:\n' + doing.map((t) => '  ' + line(data, t)).join('\n'));
    console.log(can.length ? 'Can be started, by priority (p1, p2, p3, then none), then in order:\n' + can.map((t) => '  ' + line(data, t)).join('\n') : 'Nothing can be started.');
    const ask = data.tasks.filter((t) => t.status === 'decide');
    if (ask.length && !a) console.log('Waiting on an answer from the user:\n' + ask.map((t) => '  ' + line(data, t)).join('\n'));
  } else if (command === 'list') {
    console.log(data.tasks.filter((t) => !a || t.status === a).map((t) => line(data, t)).join('\n'));
  } else if (command === 'show') {
    const t = find(a);
    console.log(line(data, t));
    console.log(`  ${url(t)}`);
    console.log(`  its branch: ${branchFor(t)} (from ${developTip})`);
    if (isExperiment(t)) console.log(`  or, for its rounds, a prototype line: ${lookBranch(t)} (docs/work/prototype-mode.md)`);
    if (t.spec && !t.spec.startsWith('docs/backlog/')) console.log(`  write-up: ${t.spec}`);
    for (const n of t.needs) console.log('  needs: ' + line(data, find(n)));
    for (const x of data.tasks.filter((x) => x.needs.includes(t.id))) console.log('  needed by: ' + line(data, x));
    if (t.writeup) console.log('\n' + t.writeup);
  } else if (command === 'tree') {
    const kids = (n) => data.tree.filter((x) => x.parent === n);
    const open = (feature) => data.tasks.filter((t) => t.parent === feature && t.status !== 'done');
    for (const th of data.tree.filter((n) => n.type === 'theme')) {
      console.log(`#${th.number} ${th.title}`);
      for (const ep of kids(th.number)) {
        console.log(`  #${ep.number} ${ep.title}`);
        for (const fe of kids(ep.number)) {
          console.log(`    #${fe.number} ${fe.title}  [${open(fe.number).length} open]`);
          for (const t of open(fe.number)) console.log(`      ${t.id} (${t.status}) ${t.name.slice(0, 100)}  #${t.number}`);
        }
      }
    }
  } else if (command === 'check') {
    const bad = problems(data);
    if (bad.length) fail(bad);
    const count = (s) => data.tasks.filter((t) => t.status === s).length;
    console.log(`${data.tasks.length} tasks (${statuses.map((s) => `${count(s)} ${s}`).join(', ')}), no problems`);
  } else if (command === 'set') {
    const t = find(a);
    if (!statuses.includes(b)) fail([`status must be one of: ${statuses.join(', ')}`]);
    writeStatus(data, t, b);
    console.log(line(data, t));
  } else if (command === 'take') {
    if (!takers[a]) fail([`taker must be one of: ${Object.keys(takers).join(', ')}`]);
    const found = problemsOf(data);
    const { mine, others } = sortProblems(found, b ? [b] : []);
    if (mine.length) fail(mine);
    warnOthers(others);
    const troubled = new Set(found.flatMap((p) => p.ids));
    const queue = startable({ ...data, tasks: data.tasks.filter((x) => !troubled.has(x.id)) }, a).filter((x) => !b || x.id === b);
    const t = queue.find((x) => {
      const held = claim(x, a);
      if (!held.ok) console.error(`${x.id}: ${held.why}`);
      return held.ok;
    });
    if (!t) { console.log(b ? `${b} cannot be started by ${a}.` : 'Nothing can be started.'); process.exit(2); }
    t.status = 'doing';
    t.by = a;
    finishTake(data, t);
    console.log(line(data, t));
    console.log(`  ${url(t)}  (its write-up: node tools/work/backlog.mjs show ${t.id})`);
    console.log(`  its branch: git switch -c ${branchFor(t)} ${developTip}`);
    if (isExperiment(t)) console.log(`  or, for its rounds, a prototype line: git switch -c ${lookBranch(t)} ${developTip} (docs/work/prototype-mode.md)`);
  } else if (command === 'report') {
    const t = find(a);
    if (!b) fail(['say the report file: node tools/work/backlog.mjs report <id> <file>']);
    const text = readFileSync(b, 'utf8');
    if (text.length > 65000) fail([`the report is ${text.length} letters; GitHub takes 65,536 a comment: cut it or post it in two`]);
    const r = api('POST', `repos/${repo()}/issues/${t.number}/comments`, { body: text });
    console.log(r.html_url);
  } else if (command === 'need') {
    const t = find(a);
    t.needs = !b || b === '-' ? [] : b.split(',');
    for (const n of t.needs) find(n);
    const { mine, others } = sortProblems(problemsOf(data), [t.id, ...t.needs]);
    if (mine.length) fail(mine);
    warnOthers(others);
    const now = api('GET', `repos/${repo()}/issues/${t.number}`);
    const numberOf = (id) => data.tasks.find((x) => x.id === id)?.number;
    const head = now.body.replace(/^<!-- task (\{.*?\}) -->/, (m, j) => `<!-- task ${JSON.stringify({ ...JSON.parse(j), needs: t.needs })} -->`)
      .replace(/\*\*Needs:\*\* [^\n]*/, `**Needs:** ${t.needs.map((id) => `#${numberOf(id)} (${id})`).join(', ') || 'nothing'}`);
    api('PATCH', `repos/${repo()}/issues/${t.number}`, { body: head });
    blockedBy(data, t);
    saveCache(data);
    console.log(line(data, t));
  } else if (command === 'add') {
    const id = a;
    const name = b;
    if (!id || !/^[A-Z]+\d+[a-z]?$/.test(id) || !name) fail(['node tools/work/backlog.mjs add <id> "<name>" --size S --who builder --group M1 --feature <issue> --spec <file>']);
    if (data.tasks.some((t) => t.id === id)) fail([`${id} is a task already`]);
    const left = openDrafts().find((i) => idOfIssue(i) === id);
    if (left && left.title !== titleOf({ id, name })) fail([`${id} is the id of #${left.number}, a task half made by an add that did not finish (labelled ${draftLabel}): run that add again with its name to finish it, or close #${left.number}`]);
    const clash = JSON.parse(gh(['issue', 'list', '--state', 'all', '--search', `"[${id}]" in:title`, '--json', 'number,title'])).find((i) => idOfTitle(i.title) === id && i.number !== left?.number);
    if (clash) fail([`${id} is in the title of #${clash.number} already`]);
    const t = { id, name, size: f.size, who: f.who, group: f.group, status: f.status ?? (f.spec ? 'ready' : 'later'), needs: f.needs ? String(f.needs).split(',') : [] };
    if (f.lane) t.lane = f.lane;
    if (f.waits) t.waits = f.waits;
    if (f.chore) t.kind = 'chore';
    t.order = f.after ? orderAfter(data, f.after) : Math.max(0, ...data.tasks.map((x) => x.order)) + 10;
    if (t.order == null) fail([`no task ${f.after} to put it after`]);
    const feature = data.tree.find((n) => n.type === 'feature' && n.number === Number(f.feature));
    if (!feature) fail([`--feature must be a feature's issue number (node tools/work/backlog.mjs tree lists them)`]);
    const writeup = f.spec ? readFileSync(f.spec, 'utf8').replace(/^# .*\n+/, '') : null;
    const { mine, others } = sortProblems(problemsOf({ ...data, tasks: [...data.tasks, { ...t, writeup, parent: feature.number, number: 0 }] }), [t.id, ...t.needs]);
    if (mine.length) fail(mine);
    warnOthers(others);
    const theme = (() => { let n = feature; while (n.parent) n = data.tree.find((x) => x.number === n.parent) ?? { parent: null }; return n; })();
    const ms = milestones();
    const labels = [...labelsOf(t), ...(theme.theme ? [theme.theme] : [])];
    const drafted = labels.map((l) => (l === 'type:task' ? draftLabel : l));
    ensureLabels([...labels, draftLabel]);
    const numberOf = (x) => data.tasks.find((y) => y.id === x)?.number;
    const since = new Date(started - 10 * 60000).toISOString();
    const write = { numberOf, writeup };
    const made = left
      ? api('PATCH', `repos/${repo()}/issues/${left.number}`, { body: bodyOf(t, write), labels: drafted, milestone: ms[t.group] })
      : api('POST', `repos/${repo()}/issues`, { title: titleOf(t), body: bodyOf(t, write), labels: drafted, milestone: ms[t.group] }, { made: madeAlready(t) });
    if (left) console.error(`finishing #${left.number}, made for ${id} by an add that did not finish`);
    t.number = made.number;
    t.nodeId = made.node_id;
    t.databaseId = made.id;
    t.parent = feature.number;
    t.writeup = writeup ?? '';
    const was = parentOf(made);
    if (was !== feature.number) {
      try { api('POST', `repos/${repo()}/issues/${feature.number}/sub_issues`, { sub_issue_id: made.id, ...(was ? { replace_parent: true } : {}) }, { again: true }); } catch (e) { fail(halfMade(t, made, `it was not put under feature #${feature.number}`, e)); }
    }
    try { setLabels(made.number, labels); } catch (e) { fail(halfMade(t, made, 'it was not labelled type:task', e)); }
    settleId(data, t, since, write);
    data.tasks.push(t);
    data.tasks.sort((x, y) => x.order - y.order);
    blockedBy(data, t);
    try { moveCard(t.nodeId, t.status); } catch (e) { console.error(`not put on the board: ${String(e.message).slice(0, 160)}`); }
    saveCache(data);
    console.log(line(data, t));
    console.log(`  ${made.html_url ?? url(t)}`);
  }
}

export const refusedWrite = (e) => /HTTP 40[13]|not available|Resource not accessible|forbidden/i.test(String(e?.stderr || e?.message));
const writes = {
  take: (a, b) => `that ${a} took ${b ?? 'the task'} (status doing, by ${a})`,
  set: (a, b) => `that ${a} should be set to ${b}`,
  report: (a) => `the report for ${a} itself: your last commit's message, its body beginning "Report:"`,
  need: (a, b) => `that ${a} needs ${b}`,
  add: (a, b) => `the new task ${a} "${b}" and its write-up, for the curator to add`,
};
export function refusedMessage(command, a, b, e) {
  const said = String(e?.stderr || e?.message).trim().split('\n')[0].slice(0, 160);
  return `GitHub refused the write (${said}).\nNothing was changed on the issues. Put in your report instead ${writes[command](a, b)}; the curator writes it from the PC.`;
}

if (process.argv[1] && path.resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  try { main(); } catch (e) {
    const [command, a, b] = flags(process.argv.slice(2))._;
    if (!writes[command] || !refusedWrite(e)) throw e;
    console.error(refusedMessage(command, a, b, e));
    process.exit(3);
  }
}
