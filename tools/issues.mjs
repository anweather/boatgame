#!/usr/bin/env node
// Mirrors the backlog (docs/backlog/tasks.json, grouped by docs/backlog/tree.json) to GitHub issues, and keeps the ideas inbox.
import { readFileSync, writeFileSync, existsSync } from 'node:fs';
import { execFileSync } from 'node:child_process';
import { createHash } from 'node:crypto';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';

const root = join(dirname(fileURLToPath(import.meta.url)), '..');
const at = p => join(root, p);
const readJson = p => JSON.parse(readFileSync(at(p), 'utf8'));
const MAP = 'docs/backlog/issues.json';
const backlog = readJson('docs/backlog/tasks.json');
const tree = readJson('docs/backlog/tree.json');
const map = existsSync(at(MAP)) ? readJson(MAP) : {};
const tasks = new Map(backlog.tasks.map(t => [t.id, t]));
const groups = new Map(backlog.groups.map(g => [g.id, g.name]));
const MILESTONES = ['M1', 'M2', 'M3', 'M4'];
const MANAGED = /^(type|theme|status|machine|size):|^(asked-by-the-user|waits-on-the-user)$/;
const FOOT = '\n\n---\n_Made from `docs/backlog/tasks.json` and `docs/backlog/tree.json` by `node tools/issues.mjs sync`. Change it there; comment here._';

function gh(args, input) {
  return execFileSync('gh', args, { input, encoding: 'utf8', maxBuffer: 64 * 1024 * 1024, stdio: ['pipe', 'pipe', 'pipe'] });
}
function api(method, path, body) {
  const out = gh(['api', '-X', method, path, ...(body ? ['--input', '-'] : [])], body ? JSON.stringify(body) : undefined);
  return out.trim() ? JSON.parse(out) : null;
}
function pause(ms) {
  Atomics.wait(new Int32Array(new SharedArrayBuffer(4)), 0, 0, ms);
}
let repoName = '';
const repo = () => (repoName ||= gh(['repo', 'view', '--json', 'nameWithOwner', '--jq', '.nameWithOwner']).trim());
const save = () => writeFileSync(at(MAP), JSON.stringify(map, null, 1).replace(/\n  +/g, ' ').replace(/\n \}/g, ' }') + '\n');
const hash = o => createHash('sha1').update(JSON.stringify(o)).digest('hex').slice(0, 12);

function nodes() {
  const list = [];
  const seen = new Map();
  const problems = [];
  const absent = [];
  for (const th of tree.themes) {
    const theme = { key: `theme:${th.id}`, type: 'theme', theme: th.id, name: th.name, about: th.about, parent: null, kids: [] };
    list.push(theme);
    for (const ep of th.epics) {
      const epic = { key: `epic:${ep.id}`, type: 'epic', theme: th.id, name: ep.name, about: ep.about, parent: theme, kids: [] };
      theme.kids.push(epic);
      list.push(epic);
      for (const fe of ep.features) {
        const feature = { key: `feature:${fe.id}`, type: 'feature', theme: th.id, name: fe.name, about: fe.about ?? '', parent: epic, kids: [] };
        epic.kids.push(feature);
        list.push(feature);
        for (const id of fe.tasks) {
          if (seen.has(id)) problems.push(`${id} is in two features: ${seen.get(id)} and ${fe.id}`);
          seen.set(id, fe.id);
          const task = tasks.get(id);
          if (!task) { absent.push(id); continue; }
          const node = { key: id, type: 'task', theme: th.id, name: task.name, task, parent: feature, kids: [] };
          feature.kids.push(node);
          list.push(node);
        }
      }
    }
  }
  for (const t of backlog.tasks) if (t.status !== 'done' && !seen.has(t.id)) problems.push(`${t.id} is open and in no feature: ${t.name.slice(0, 70)}`);
  const keys = list.map(n => n.key);
  for (const k of new Set(keys.filter((k, i) => keys.indexOf(k) !== i))) problems.push(`two nodes are named ${k}`);
  return { list, problems, absent };
}

const open = n => (n.type === 'task' ? n.task.status !== 'done' : n.kids.some(open));
const leaves = n => (n.type === 'task' ? [n] : n.kids.flatMap(leaves));
const ref = n => (map[n.key] ? `#${map[n.key].n}` : n.name);

function labels(n) {
  const l = [`type:${n.type}`, `theme:${n.theme}`];
  if (n.type !== 'task') return l;
  const t = n.task;
  l.push(`status:${t.status}`, `size:${t.size}`);
  if (t.lane) l.push(`machine:${t.lane}`);
  if (/the user/.test(t.name)) l.push('asked-by-the-user');
  if (t.status === 'decide' || t.who === 'user') l.push('waits-on-the-user');
  return l;
}

function title(n) {
  if (n.type !== 'task') return `${n.type[0].toUpperCase()}${n.type.slice(1)}: ${n.name}`;
  const name = n.name.length > 200 ? n.name.slice(0, 197) + '...' : n.name;
  return `${name} [${n.key}]`;
}

function body(n) {
  if (n.type !== 'task') {
    const all = leaves(n);
    const left = all.filter(open).length;
    const lines = n.kids.map(k => `- ${map[k.key] ? `#${map[k.key].n}` : k.name}${k.type === 'task' ? ` (${k.task.status})` : ''}`);
    const up = n.parent ? `Part of ${ref(n.parent)}.\n\n` : '';
    return `${up}${n.about ? n.about + '\n\n' : ''}**Open tasks:** ${left} of ${all.length} listed.\n\n${lines.join('\n')}${FOOT}`;
  }
  const t = n.task;
  const needs = t.needs.map(id => (map[id] ? `#${map[id].n}` : `${id}${tasks.get(id)?.status === 'done' ? ' (done)' : ''}`));
  const head = [`**Status:** ${t.status}`, `**Size:** ${t.size}`, `**Milestone:** ${groups.get(t.group) ?? t.group}`, t.lane ? `**Machine:** ${t.lane}` : '', `**Needs:** ${needs.join(', ') || 'nothing'}`].filter(Boolean).join(' · ');
  let spec = '_No spec yet._';
  if (t.spec && existsSync(at(t.spec.split('#')[0]))) spec = `Spec: \`${t.spec}\`\n\n` + readFileSync(at(t.spec.split('#')[0]), 'utf8').replace(/^# .*\n+/, '');
  if (spec.length > 30000) spec = spec.slice(0, 30000) + '\n\n_(cut short; the rest is in the spec file)_';
  return `Part of ${ref(n.parent)}.\n\n${head}\n\n${t.name}\n\n${spec}${FOOT}`;
}

function wanted(n, milestones) {
  const w = { title: title(n), body: body(n), labels: labels(n), state: open(n) ? 'open' : 'closed' };
  if (n.type === 'task' && milestones?.[n.task.group]) w.milestone = milestones[n.task.group];
  return w;
}

function ensureLabels(list) {
  const have = new Set(JSON.parse(gh(['label', 'list', '--limit', '300', '--json', 'name'])).map(l => l.name));
  const colour = { type: '5319e7', theme: '0e8a16', status: 'fbca04', machine: 'c5def5', size: 'd4c5f9' };
  const all = new Set(['idea', 'needs-grooming', 'groomed', 'asked-by-the-user', 'waits-on-the-user', ...['ready', 'doing', 'blocked', 'decide', 'later', 'done'].map(s => `status:${s}`), ...list.flatMap(labels)]);
  for (const name of all) {
    if (have.has(name)) continue;
    gh(['label', 'create', name, '--color', colour[name.split(':')[0]] ?? (name.startsWith('waits') ? 'd93f0b' : '1d76db'), '--force']);
    console.log(`label ${name}`);
  }
}

function ensureMilestones() {
  const have = api('GET', `repos/${repo()}/milestones?state=all&per_page=100`);
  const out = {};
  for (const id of MILESTONES) {
    const name = groups.get(id);
    const m = have.find(x => x.title === name) ?? api('POST', `repos/${repo()}/milestones`, { title: name });
    out[id] = m.number;
  }
  return out;
}

function sync() {
  const { list, problems, absent } = nodes();
  if (problems.length) { console.error(problems.join('\n')); process.exit(1); }
  ensureLabels(list);
  const milestones = ensureMilestones();
  const live = list.filter(n => map[n.key] || open(n));
  let made = 0, changed = 0, linked = 0;
  for (const n of live) {
    if (map[n.key]) continue;
    const w = wanted(n, milestones);
    const r = api('POST', `repos/${repo()}/issues`, { title: w.title, body: 'Being filled in.', labels: w.labels, ...(w.milestone ? { milestone: w.milestone } : {}) });
    map[n.key] = { n: r.number, id: r.id, hash: '', parent: 0 };
    save();
    made++;
    console.log(`made #${r.number} ${w.title.slice(0, 90)}`);
    pause(1100);
  }
  for (const n of live) {
    const w = wanted(n, milestones);
    const h = hash(w);
    const m = map[n.key];
    if (m.hash !== h) {
      const now = api('GET', `repos/${repo()}/issues/${m.n}`);
      const own = now.labels.map(l => l.name).filter(l => !MANAGED.test(l));
      api('PATCH', `repos/${repo()}/issues/${m.n}`, { title: w.title, body: w.body, labels: [...w.labels, ...own], state: w.state, ...(w.milestone ? { milestone: w.milestone } : {}) });
      m.hash = h;
      save();
      changed++;
      pause(400);
    }
    const p = n.parent && map[n.parent.key];
    if (p && m.parent !== p.n) {
      try {
        api('POST', `repos/${repo()}/issues/${p.n}/sub_issues`, { sub_issue_id: m.id, replace_parent: true });
        m.parent = p.n;
        save();
        linked++;
      } catch (e) {
        console.error(`could not put #${m.n} under #${p.n}: ${String(e.stderr || e.message).slice(0, 200)}`);
      }
      pause(400);
    }
  }
  console.log(`${made} made, ${changed} changed, ${linked} placed under a parent; ${live.length} issues in the tree${absent.length ? `; not on this branch yet: ${absent.join(', ')}` : ''}`);
}

function ideas() {
  const list = JSON.parse(gh(['issue', 'list', '--label', 'idea', '--state', 'open', '--limit', '200', '--json', 'number,title,labels,createdAt']));
  for (const i of list.reverse()) console.log(`#${i.number}  ${i.createdAt.slice(0, 10)}  ${i.title}${i.labels.some(l => l.name === 'needs-grooming') ? '' : '  (groomed, kept as an idea)'}`);
  console.log(`${list.length} idea(s) waiting`);
}

function idea(text, more) {
  ensureLabels([]);
  const r = api('POST', `repos/${repo()}/issues`, { title: `Idea: ${text}`, body: `${more || text}\n\n---\n_An idea, not yet a task. Grooming gives it a feature in \`docs/backlog/tree.json\` and a row in \`docs/backlog/tasks.json\`, or closes it with the reason._`, labels: ['idea', 'needs-grooming'] });
  console.log(`#${r.number} ${r.html_url}`);
}

function groomed(number, where) {
  const known = where.split(',').map(id => (map[id] ? `#${map[id].n}` : id)).join(', ');
  gh(['issue', 'comment', number, '--body', `Groomed into the backlog: ${known}.`]);
  gh(['issue', 'edit', number, '--remove-label', 'needs-grooming', '--add-label', 'groomed']);
  gh(['issue', 'close', number]);
  console.log(`#${number} closed as groomed into ${known}`);
}

const [cmd, ...rest] = process.argv.slice(2);
if (cmd === 'check') {
  const { list, problems, absent } = nodes();
  if (problems.length) { console.error(problems.join('\n')); process.exit(1); }
  const count = t => list.filter(n => n.type === t).length;
  console.log(`${count('theme')} themes, ${count('epic')} epics, ${count('feature')} features, ${list.filter(n => n.type === 'task' && open(n)).length} open tasks, every one in a feature${absent.length ? `; not on this branch yet: ${absent.join(', ')}` : ''}`);
} else if (cmd === 'tree') {
  const { list } = nodes();
  for (const n of list) {
    if (n.type === 'task' && !open(n)) continue;
    const depth = { theme: 0, epic: 1, feature: 2, task: 3 }[n.type];
    console.log(`${'  '.repeat(depth)}${n.type === 'task' ? `${n.key} (${n.task.status}) ` : ''}${n.name.slice(0, 100)}${n.type === 'task' ? '' : `  [${leaves(n).filter(open).length} open]`}`);
  }
} else if (cmd === 'sync') sync();
else if (cmd === 'ideas') ideas();
else if (cmd === 'idea' && rest[0]) idea(rest[0], rest[1]);
else if (cmd === 'groomed' && rest[1]) groomed(rest[0], rest[1]);
else {
  console.log('node tools/issues.mjs check | tree | sync | ideas | idea "<a line>" ["<more>"] | groomed <issue number> <task ids, comma separated>');
  process.exit(cmd ? 1 : 0);
}
