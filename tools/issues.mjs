#!/usr/bin/env node
// Mirrors the backlog (docs/backlog/tasks.json, grouped by docs/backlog/tree.json) to GitHub issues, each task's open needs as GitHub's blocked-by links, and keeps the ideas inbox.
import { readFileSync, writeFileSync, existsSync } from 'node:fs';
import { execFileSync } from 'node:child_process';
import { createHash } from 'node:crypto';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';
import { landing } from './lib/landing.mjs';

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
  dependencies();
}

export function wantedBlocks(data = backlog, issues = map) {
  const out = new Map();
  for (const [task, need] of landing(data).pairs) {
    if (!issues[task] || !issues[need]) continue;
    if (!out.has(task)) out.set(task, []);
    out.get(task).push(issues[need].n);
  }
  for (const t of data.tasks) if (issues[t.id] && !out.has(t.id)) out.set(t.id, []);
  for (const v of out.values()) v.sort((a, b) => a - b);
  return out;
}

function dependencies() {
  const want = wantedBlocks();
  const idOf = new Map(Object.values(map).filter(m => m && m.n).map(m => [m.n, m.id]));
  let added = 0, removed = 0;
  for (const [task, blockers] of want) {
    const m = map[task];
    if (JSON.stringify(m.blockedBy ?? []) === JSON.stringify(blockers)) continue;
    let now;
    try { now = api('GET', `repos/${repo()}/issues/${m.n}/dependencies/blocked_by?per_page=100`).map(i => i.number); } catch (e) {
      console.error(`GitHub's issue dependencies could not be read (#${m.n}): ${String(e.stderr || e.message).slice(0, 200)}; the needs stay in each issue's body`);
      return;
    }
    for (const n of blockers) if (!now.includes(n)) { try { api('POST', `repos/${repo()}/issues/${m.n}/dependencies/blocked_by`, { issue_id: idOf.get(n) }); added++; } catch (e) { console.error(`#${m.n} blocked by #${n}: ${String(e.stderr || e.message).slice(0, 160)}`); } pause(300); }
    for (const n of now) if (!blockers.includes(n) && idOf.has(n)) { try { api('DELETE', `repos/${repo()}/issues/${m.n}/dependencies/blocked_by/${idOf.get(n)}`); removed++; } catch (e) { console.error(`#${m.n} no longer blocked by #${n}: ${String(e.stderr || e.message).slice(0, 160)}`); } pause(300); }
    m.blockedBy = blockers;
    save();
  }
  console.log(`issue dependencies: ${added} blocked-by links added, ${removed} taken away (from each task's open needs)`);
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

const STATUS = [['Ideas', 'PURPLE'], ['Later', 'GRAY'], ['Waiting on the user', 'RED'], ['Blocked', 'ORANGE'], ['Ready', 'BLUE'], ['In progress', 'YELLOW'], ['Done', 'GREEN']];
const COLUMN = { later: 'Later', decide: 'Waiting on the user', blocked: 'Blocked', ready: 'Ready', doing: 'In progress', done: 'Done' };

function graphql(query, vars = {}) {
  const r = JSON.parse(gh(['api', 'graphql', '--input', '-'], JSON.stringify({ query, variables: vars })));
  if (r.errors) throw new Error(JSON.stringify(r.errors).slice(0, 400));
  return r.data;
}

function options(project, fields, name, wanted) {
  const input = wanted.map(([n, color]) => ({ name: n, color: color ?? 'GRAY', description: '' }));
  const f = fields.find(x => x.name === name);
  const pick = 'projectV2Field { ... on ProjectV2SingleSelectField { id options { id name } } }';
  if (f && f.options && wanted.every(([n], i) => f.options[i]?.name === n) && f.options.length === wanted.length) return f;
  if (f) return graphql(`mutation($f: ID!, $o: [ProjectV2SingleSelectFieldOptionInput!]) { updateProjectV2Field(input: { fieldId: $f, singleSelectOptions: $o }) { ${pick} } }`, { f: f.id, o: input }).updateProjectV2Field.projectV2Field;
  return graphql(`mutation($p: ID!, $n: String!, $o: [ProjectV2SingleSelectFieldOptionInput!]) { createProjectV2Field(input: { projectId: $p, dataType: SINGLE_SELECT, name: $n, singleSelectOptions: $o }) { ${pick} } }`, { p: project, n: name, o: input }).createProjectV2Field.projectV2Field;
}

function board(number) {
  const { list, problems } = nodes();
  if (problems.length) { console.error(problems.join('\n')); process.exit(1); }
  const b = (map._board ??= { number: Number(number), ideas: {} });
  if (number) b.number = Number(number);
  if (!b.number) { console.error('say the project number once: node tools/issues.mjs board <number>'); process.exit(1); }
  const owner = repo().split('/')[0];
  const p = graphql('query($o: String!, $n: Int!) { user(login: $o) { projectV2(number: $n) { id fields(first: 50) { nodes { ... on ProjectV2SingleSelectField { id name options { id name } } ... on ProjectV2FieldCommon { id name } } } } } }', { o: owner, n: b.number }).user.projectV2;
  const epics = list.filter(n => n.type === 'epic');
  const themes = list.filter(n => n.type === 'theme');
  const status = options(p.id, p.fields.nodes, 'Status', STATUS);
  const epic = options(p.id, p.fields.nodes, 'Epic', epics.map(e => [e.name.slice(0, 60)]));
  const theme = options(p.id, p.fields.nodes, 'Theme', themes.map(t => [t.name, 'GREEN']));
  const opt = (f, name) => f.options.find(o => o.name === name).id;
  const nodeIds = new Map(JSON.parse(gh(['issue', 'list', '--state', 'all', '--limit', '1000', '--json', 'number,id,labels,state'])).map(i => [i.number, i]));
  const cards = list.filter(n => n.type === 'task' && map[n.key]).map(n => ({ at: map[n.key], n: map[n.key].n, status: COLUMN[n.task.status], epic: n.parent.parent.name.slice(0, 60), theme: n.parent.parent.parent.name }));
  for (const i of nodeIds.values()) {
    if (!i.labels.some(l => l.name === 'idea')) continue;
    if (i.state !== 'OPEN' && !b.ideas[i.number]) continue;
    cards.push({ at: (b.ideas[i.number] ??= {}), n: i.number, status: i.state === 'OPEN' ? 'Ideas' : 'Done' });
  }
  let put = 0, set = 0;
  for (const c of cards) {
    if (!c.at.item) {
      c.at.item = graphql('mutation($p: ID!, $c: ID!) { addProjectV2ItemById(input: { projectId: $p, contentId: $c }) { item { id } } }', { p: p.id, c: nodeIds.get(c.n).id }).addProjectV2ItemById.item.id;
      put++;
    }
    const h = hash([c.status, c.epic, c.theme]);
    if (c.at.board !== h) {
      const one = (alias, f, o) => `${alias}: updateProjectV2ItemFieldValue(input: { projectId: "${p.id}", itemId: "${c.at.item}", fieldId: "${f.id}", value: { singleSelectOptionId: "${o}" } }) { clientMutationId }`;
      const parts = [one('s', status, opt(status, c.status))];
      if (c.epic) parts.push(one('e', epic, opt(epic, c.epic)), one('t', theme, opt(theme, c.theme)));
      graphql(`mutation { ${parts.join(' ')} }`);
      c.at.board = h;
      set++;
      pause(250);
    }
    save();
  }
  console.log(`${put} cards put on the board, ${set} set; ${cards.length} cards on https://github.com/users/${owner}/projects/${b.number}`);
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
else if (cmd === 'dependencies') dependencies();
else if (cmd === 'board') board(rest[0]);
else if (cmd === 'ideas') ideas();
else if (cmd === 'idea' && rest[0]) idea(rest[0], rest[1]);
else if (cmd === 'groomed' && rest[1]) groomed(rest[0], rest[1]);
else {
  console.log('node tools/issues.mjs check | tree | sync | dependencies | board [<project number>] | ideas | idea "<a line>" ["<more>"] | groomed <issue number> <task ids, comma separated>');
  process.exit(cmd ? 1 : 0);
}
