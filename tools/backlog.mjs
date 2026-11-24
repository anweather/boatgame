#!/usr/bin/env node
import { readFileSync, writeFileSync } from 'node:fs';
import path, { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';
import { landing, render as renderLanding } from './lib/landing.mjs';

const root = join(dirname(fileURLToPath(import.meta.url)), '..');
const file = join(root, 'docs', 'backlog', 'tasks.json');
const statuses = ['ready', 'doing', 'done', 'blocked', 'decide', 'later'];
const lanes = ['pc', 'mac'];
const takers = { pc: 'pc', pc2: 'pc', mac: 'mac' };
const people = ['builder', 'curator', 'user', 'mac'];
const usage = `node tools/backlog.mjs <command>
  next [who]            what can be started now, in order (who: ${people.join(', ')})
  list [status]         every task, or those with one status
  show <id>             one task, what it needs and what needs it
  next builder <taker>  the same, for one machine's builder (taker: ${Object.keys(takers).join(', ')}; pc2 is the PC's second clone, pc's lane)
  take <taker>          take the first task that machine's builder can start: marks it doing, by that taker
  set <id> <status>     change a task's status (${statuses.join(', ')}) and rewrite docs/BACKLOG.md
  check                 fail on an unknown id, a cycle, a bad status, a ready task with no spec, a ready L task (split it first), a spec with over 6 "Done when" lines
  order                 what lands first: the waves, what each task holds back, the longest chains (docs/backlog/landing.md)
  render                rewrite docs/BACKLOG.md and docs/backlog/landing.md from tasks.json`;

const load = () => JSON.parse(readFileSync(file, 'utf8'));
const save = (data) => writeFileSync(file, JSON.stringify(data, null, 2).replace(/\{\n\s+("id": "[^"]+",[\s\S]*?)\n\s+\}/g, (m) => compact(m)) + '\n');
const compact = (m) => '{ ' + m.slice(1, -1).trim().replace(/\n\s+/g, ' ').replace(/\[ /g, '[').replace(/ \]/g, ']') + ' }';

export const maxDoneWhen = 6;
export const doneWhenLines = (text) => {
  const at = text.search(/^## Done when/m);
  if (at < 0) return 0;
  const rest = text.slice(at).split('\n').slice(1);
  const end = rest.findIndex((l) => l.startsWith('## '));
  return (end < 0 ? rest : rest.slice(0, end)).filter((l) => /^- /.test(l)).length;
};
export function tooBig(t, specText) {
  if (t.status !== 'ready' || t.who !== 'builder') return null;
  if (t.size === 'L') return `${t.id}: size L, ready for a builder: split it first (a curator task "Split ${t.id}" that it needs, its parts as tasks)`;
  const n = specText == null ? 0 : doneWhenLines(specText);
  if (n > maxDoneWhen) return `${t.id}: its spec's "Done when" has ${n} lines (at most ${maxDoneWhen}): prune it, or split the task`;
  return null;
}
const readSpec = (p) => { try { return readFileSync(join(root, p), 'utf8'); } catch { return null; } };

function problems(data, specOf = readSpec) {
  const found = [];
  const byId = new Map();
  for (const t of data.tasks) {
    const big = tooBig(t, t.spec ? specOf(t.spec) : null);
    if (big) found.push(big);
    if (byId.has(t.id)) found.push(`${t.id}: listed twice`);
    byId.set(t.id, t);
    if (!statuses.includes(t.status)) found.push(`${t.id}: status "${t.status}"`);
    if (!people.includes(t.who)) found.push(`${t.id}: who "${t.who}"`);
    if (!data.groups.some((g) => g.id === t.group)) found.push(`${t.id}: group "${t.group}"`);
    if (t.lane && !lanes.includes(t.lane)) found.push(`${t.id}: lane "${t.lane}"`);
    if (t.status === 'ready' && t.who === 'builder' && !t.spec) found.push(`${t.id}: ready for a builder with no spec`);
  }
  for (const t of data.tasks) for (const n of t.needs) if (!byId.has(n)) found.push(`${t.id}: needs ${n}, which is not a task`);
  const state = new Map();
  const walk = (id, path) => {
    if (state.get(id) === 2 || !byId.has(id)) return;
    if (state.get(id) === 1) { found.push(`a cycle: ${[...path, id].join(' -> ')}`); return; }
    state.set(id, 1);
    for (const n of byId.get(id).needs) walk(n, [...path, id]);
    state.set(id, 2);
  };
  for (const t of data.tasks) walk(t.id, []);
  return found;
}

const open = (data, t) => t.needs.filter((n) => data.tasks.find((x) => x.id === n)?.status !== 'done');
const line = (data, t) => {
  const waiting = open(data, t);
  return `${t.id.padEnd(4)} ${t.status.padEnd(7)} ${t.size} ${t.who.padEnd(7)} ${t.name}` +
    (t.lane ? `  [${t.lane}]` : '') + (t.by ? `  [by ${t.by}]` : '') + (waiting.length ? `  [needs ${waiting.join(', ')}]` : '') + (t.waits ? `  [waits on: ${t.waits}]` : '');
};

function render(data) {
  const out = ['# Backlog', '', 'Made from `docs/backlog/tasks.json` by `node tools/backlog.mjs render`: change that file (or use', '`node tools/backlog.mjs set <id> <status>`), not this one. `node tools/backlog.mjs next` says what can be', 'started now. The why and the milestones are in `docs/ROADMAP.md`; how a task is worked is', '`docs/backlog/README.md`.', '', '**Status:** `ready` (can be started once what it needs is done) · `doing` · `done` · `blocked` · `decide`', '(waits on an answer from the user) · `later` (no spec yet). **Size:** S an hour or two · M half a day · L a', 'day or more. **Who:** builder (an Opus agent) · curator (the Fable session) · user · mac.', ''];
  for (const g of data.groups) {
    const tasks = data.tasks.filter((t) => t.group === g.id);
    if (!tasks.length) continue;
    out.push(`## ${g.name}`, '', '| ID | Task | Size | Status | Who | Needs | Waits on | Spec |', '|---|---|---|---|---|---|---|---|');
    for (const t of tasks) out.push(`| ${t.id} | ${t.name} | ${t.size} | ${t.status} | ${t.who}${t.by ? ' (' + t.by + ')' : t.lane ? ' (' + t.lane + ')' : ''} | ${t.needs.join(', ')} | ${t.waits ?? ''} | ${t.spec ? '`' + t.spec + '`' : ''} |`);
    out.push('');
  }
  out.push('## Ideas with no task yet', '', data.ideas, '', '## Before this list', '', data.before, '');
  writeFileSync(join(root, 'docs', 'BACKLOG.md'), out.join('\n'));
  writeFileSync(join(root, 'docs', 'backlog', 'landing.md'), renderLanding(data, landing(data), issueOf) + '\n');
}

function issueOf(id) {
  try { return JSON.parse(readFileSync(join(root, 'docs', 'backlog', 'issues.json'), 'utf8'))[id]?.n ?? null; } catch { return null; }
}

export const startable = (data, taker) => data.tasks.filter((t) => t.status === 'ready' && !open(data, t).length && t.who === 'builder' && (!t.lane || t.lane === takers[taker]));
export function takeFor(data, taker) {
  const t = startable(data, taker)[0];
  if (!t) return null;
  t.status = 'doing';
  t.by = taker;
  return t;
}

function main() {
  const [command, a, b] = process.argv.slice(2);
  const data = load();
  const fail = (lines) => { console.error(lines.join('\n')); process.exit(1); };

  if (command === 'next') {
    const bad = problems(data);
    if (bad.length) fail(bad);
    if (b && !takers[b]) fail([`taker must be one of: ${Object.keys(takers).join(', ')}`]);
    const can = b ? startable(data, b) : data.tasks.filter((t) => t.status === 'ready' && !open(data, t).length && (!a || t.who === a));
    const doing = data.tasks.filter((t) => t.status === 'doing' && (!a || t.who === a));
    if (doing.length) console.log('In hand:\n' + doing.map((t) => '  ' + line(data, t)).join('\n'));
    console.log(can.length ? 'Can be started, in order:\n' + can.map((t) => '  ' + line(data, t)).join('\n') : 'Nothing can be started.');
    const ask = data.tasks.filter((t) => t.status === 'decide');
    if (ask.length && !a) console.log('Waiting on an answer from the user:\n' + ask.map((t) => '  ' + line(data, t)).join('\n'));
  } else if (command === 'list') {
    console.log(data.tasks.filter((t) => !a || t.status === a).map((t) => line(data, t)).join('\n'));
  } else if (command === 'show') {
    const t = data.tasks.find((x) => x.id === a);
    if (!t) fail([`no task ${a}`]);
    console.log(line(data, t));
    if (t.spec) console.log(`  spec: ${t.spec}`);
    for (const n of t.needs) console.log('  needs: ' + line(data, data.tasks.find((x) => x.id === n)));
    for (const x of data.tasks.filter((x) => x.needs.includes(t.id))) console.log('  needed by: ' + line(data, x));
  } else if (command === 'set') {
    const t = data.tasks.find((x) => x.id === a);
    if (!t) fail([`no task ${a}`]);
    if (!statuses.includes(b)) fail([`status must be one of: ${statuses.join(', ')}`]);
    t.status = b;
    const bad = problems(data);
    if (bad.length) fail(bad);
    save(data);
    render(data);
    console.log(line(data, t));
  } else if (command === 'take') {
    if (!takers[a]) fail([`taker must be one of: ${Object.keys(takers).join(', ')}`]);
    const bad = problems(data);
    if (bad.length) fail(bad);
    const t = takeFor(data, a);
    if (!t) { console.log('Nothing can be started.'); process.exit(2); }
    save(data);
    render(data);
    console.log(line(data, t));
    console.log(`  spec: ${t.spec}`);
  } else if (command === 'check') {
    const bad = problems(data);
    if (bad.length) fail(bad);
    console.log(`${data.tasks.length} tasks, no problems`);
  } else if (command === 'order') {
    const bad = problems(data);
    if (bad.length) fail(bad);
    const l = landing(data);
    console.log('Land these first (need nothing open, hold the most back):');
    for (const id of l.first.slice(0, 15)) console.log(`  ${line(data, data.tasks.find((t) => t.id === id))}  [holds back ${l.holds.get(id)}]`);
    console.log('The longest chains:');
    for (const c of l.chains.slice(0, 8)) console.log(`  ${c.weight}: ${c.path.join(' -> ')}`);
    console.log(`Waves: ${l.waves.map((w, k) => `${k + 1}: ${w?.length ?? 0}`).join(', ')}`);
    render(data);
  } else if (command === 'render') {
    const bad = problems(data);
    if (bad.length) fail(bad);
    render(data);
    console.log('docs/BACKLOG.md written');
  } else {
    console.log(usage);
  }
}

if (process.argv[1] && path.resolve(process.argv[1]) === fileURLToPath(import.meta.url)) main();
