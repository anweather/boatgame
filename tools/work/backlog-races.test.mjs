// Two agents at the backlog at once (tools/work/backlog.mjs): a stand-in gh that keeps its issues on disk, and lets a test act as the other agent between two calls, shows an id never left in two issues, a half-made task blocking no one, and a task never taken twice (node --test tools).
import { test } from 'node:test';
import assert from 'node:assert/strict';
import { spawnSync } from 'node:child_process';
import { mkdtempSync, readFileSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { join } from 'node:path';
import { fileURLToPath, pathToFileURL } from 'node:url';
import { bodyOf, labelsOf, titleOf, groups } from '../lib/tasks.mjs';
import { holderOf, nextFreeId, firstLabelled } from './backlog.mjs';

const backlogTool = fileURLToPath(new URL('./backlog.mjs', import.meta.url));
const graphqlRefusal = 'HTTP 403: GitHub GraphQL is not available from Claude Code sessions; use the REST API (gh api repos/{owner}/{repo}/...). (https://api.github.com/graphql)';
const base = { group: 'M1', size: 'S', who: 'builder', needs: [], status: 'ready' };

const fakeGh = (dir) => `import { readFileSync, writeFileSync, existsSync } from 'node:fs';
import { pathToFileURL } from 'node:url';
const dir = ${JSON.stringify(dir)};
const args = process.argv.slice(2);
const stateFile = dir + '/state.json';
const state = JSON.parse(readFileSync(stateFile, 'utf8'));
const save = () => writeFileSync(stateFile, JSON.stringify(state));
const hooks = existsSync(dir + '/hooks.mjs') ? await import(pathToFileURL(dir + '/hooks.mjs').href + '?' + Date.now()) : {};
const out = (x) => { save(); process.stdout.write(x === undefined ? '' : JSON.stringify(x)); process.exit(0); };
const refuse = (said) => { save(); process.stderr.write(said + '\\n'); process.exit(1); };
const names = (i) => i.labels.map((l) => l.name);
const labelled = (i, name) => {
  if (names(i).includes(name)) return;
  i.labels.push({ name });
  (state.events[i.number] ??= []).push({ id: state.nextEvent++, event: 'labeled', label: { name } });
};
const unlabelled = (i, name) => { i.labels = i.labels.filter((l) => l.name !== name); };
if (args[0] === 'label' && args[1] === 'list') out(state.labels.map((name) => ({ name })));
if (args[0] === 'label' && args[1] === 'create') { state.labels.push(args[2]); out(); }
if (args[0] === 'issue' && args[1] === 'list') out([]);
if (args.includes('graphql') || args[0] === 'repo') refuse(${JSON.stringify(graphqlRefusal)});
const method = args[args.indexOf('-X') + 1];
const path = args[args.indexOf('-X') + 2].replace(/^repos\\/[^/]+\\/[^/]+\\//, '');
const body = args.includes('--input') ? JSON.parse(readFileSync(0, 'utf8') || 'null') : null;
const call = method + ' ' + path.split('?')[0];
state.calls.push(call + (body?.labels ? ' ' + body.labels.join(',') : ''));
hooks.before?.(call, state, { body, labelled, unlabelled });
const failing = state.fail.find((f) => new RegExp(f.call).test(call) && f.times > 0);
const issue = (n) => state.issues.find((i) => i.number === Number(n));
let answer;
let m;
if (method === 'GET' && path.startsWith('issues?')) {
  const q = new URLSearchParams(path.split('?')[1]);
  const page = Number(q.get('page') ?? 1);
  const want = q.get('state') ?? 'open';
  answer = page > 1 ? [] : state.issues.filter((i) => names(i).includes(q.get('labels')) && (want === 'all' || i.state === want)).sort((a, b) => b.number - a.number);
} else if (method === 'GET' && path.startsWith('milestones')) {
  answer = state.milestones;
} else if (method === 'POST' && path === 'issues') {
  const n = state.next++;
  const made = { number: n, id: 9000 + n, node_id: 'I_' + n, title: body.title, body: body.body, state: 'open', labels: [], milestone: { title: 'M1. The demo holds up' }, parent_issue_url: null, html_url: 'https://github.com/o/r/issues/' + n };
  state.issues.push(made);
  for (const l of body.labels) labelled(made, l);
  answer = made;
} else if ((m = path.match(/^issues\\/(\\d+)\\/events/))) {
  answer = Number(new URLSearchParams(path.split('?')[1]).get('page') ?? 1) > 1 ? [] : state.events[m[1]] ?? [];
} else if ((m = path.match(/^issues\\/(\\d+)\\/labels\\/(.+)$/)) && method === 'DELETE') {
  const i = issue(m[1]);
  const name = decodeURIComponent(m[2]);
  if (!names(i).includes(name)) refuse('HTTP 404: Label does not exist');
  unlabelled(i, name);
  answer = i.labels;
} else if ((m = path.match(/^issues\\/(\\d+)\\/labels$/)) && method === 'POST') {
  for (const l of body.labels) labelled(issue(m[1]), l);
  answer = issue(m[1]).labels;
} else if ((m = path.match(/^issues\\/(\\d+)\\/sub_issues$/))) {
  const kid = state.issues.find((i) => i.id === body.sub_issue_id);
  if (kid.parent_issue_url && !body.replace_parent) refuse('HTTP 422: the sub-issue has a parent already');
  kid.parent_issue_url = 'https://api.github.com/repos/o/r/issues/' + m[1];
  answer = issue(m[1]);
} else if (path.match(/^issues\\/(\\d+)\\/(dependencies|comments)/)) {
  answer = {};
} else if ((m = path.match(/^issues\\/(\\d+)$/))) {
  const i = issue(m[1]);
  if (method === 'PATCH') {
    if (body.labels) { for (const l of names(i)) if (!body.labels.includes(l)) unlabelled(i, l); for (const l of body.labels) labelled(i, l); }
    for (const k of ['title', 'body', 'state']) if (body[k] !== undefined) i[k] = body[k];
  }
  answer = i;
} else refuse('HTTP 404: the stand-in does not know ' + method + ' ' + path);
hooks.after?.(call, state, { body, labelled, unlabelled });
if (failing) { failing.times--; refuse(failing.said); }
out(answer);
`;

const issueOf = (t, number, parent = 3) => ({
  number, id: 9000 + number, node_id: `I_${number}`, title: titleOf(t), state: t.status === 'done' ? 'closed' : 'open',
  body: bodyOf(t, { writeup: `## Goal\n\n${t.name}.\n\n## Done when\n\n- it is done` }),
  labels: labelsOf(t).map((name) => ({ name })), milestone: { title: 'M1. The demo holds up' },
  parent_issue_url: parent ? `https://api.github.com/repos/o/r/issues/${parent}` : null,
});
const tree = [
  { number: 1, title: 'Theme: one', state: 'open', labels: [{ name: 'type:theme' }], parent_issue_url: null },
  { number: 2, title: 'Epic: one', state: 'open', labels: [{ name: 'type:epic' }], parent_issue_url: 'https://api.github.com/repos/o/r/issues/1' },
  { number: 3, title: 'Feature: one', state: 'open', labels: [{ name: 'type:feature' }], parent_issue_url: 'https://api.github.com/repos/o/r/issues/2' },
];

function standIn(tasks, { hooks = '', fail = [] } = {}) {
  const dir = mkdtempSync(join(tmpdir(), 'backlog-races-')).replace(/\\/g, '/');
  const issues = [...tree, ...tasks.map(([t, n, parent]) => issueOf({ ...base, order: n * 10, ...t }, n, parent))];
  const events = {};
  let nextEvent = 1;
  for (const i of issues) for (const l of i.labels) (events[i.number] ??= []).push({ id: nextEvent++, event: 'labeled', label: { name: l.name } });
  const labels = [...new Set(issues.flatMap((i) => i.labels.map((l) => l.name)))];
  writeFileSync(join(dir, 'state.json'), JSON.stringify({ issues, events, nextEvent, labels, next: 100, calls: [], fail, milestones: groups.map((g, k) => ({ number: k + 1, title: g.name })) }));
  if (hooks) writeFileSync(join(dir, 'hooks.mjs'), hooks);
  writeFileSync(join(dir, 'gh.mjs'), fakeGh(dir));
  const run = (...args) => spawnSync(process.execPath, [backlogTool, ...args], { encoding: 'utf8', env: { ...process.env, BACKLOG_GH: join(dir, 'gh.mjs'), BACKLOG_CACHE: join(dir, 'backlog.json') } });
  const state = () => JSON.parse(readFileSync(join(dir, 'state.json'), 'utf8'));
  const holders = (id) => state().issues.filter((i) => i.title.endsWith(`[${id}]`)).map((i) => i.number).sort((a, b) => a - b);
  const spec = join(dir, 'spec.md');
  writeFileSync(spec, '# X\n\n## Goal\n\nA thing.\n\n## Done when\n\n- it is done\n');
  return { dir, run, state, holders, spec, hooksUrl: pathToFileURL(join(dir, 'hooks.mjs')).href };
}

const addArgs = (s, id, name) => ['add', id, name, '--size', 'S', '--who', 'builder', '--group', 'M1', '--feature', '3', '--spec', s.spec];
const rival = (id, number) => `
export function before(call, state) {
  if (call !== 'POST issues' || state.rivalled) return;
  state.rivalled = true;
  const t = state.issues.find((i) => i.number === 11);
  state.issues.push({ ...t, number: ${number}, id: 9000 + ${number}, node_id: 'I_${number}', title: "The rival's job [${id}]", body: t.body.replace('"id":"B11"', '"id":"${id}"') });
}
`;

test('the lower issue keeps an id two adds took at once, and the later is renamed to the next free id', () => {
  const s = standIn([[{ id: 'B11', name: 'Eleven' }, 11]], { hooks: rival('B12', 99) });
  const r = s.run(...addArgs(s, 'B12', 'The new job'));
  assert.equal(r.status, 0, r.stderr);
  assert.match(r.stderr, /B12 was given to #99 at the same moment by another add, the lower number keeping it: this task \(#100\) is B13 now/);
  assert.match(r.stdout, /^B13 /);
  assert.deepEqual(s.holders('B12'), [99]);
  assert.deepEqual(s.holders('B13'), [100]);
  assert.match(s.state().issues.find((i) => i.number === 100).body, /"id":"B13"/);
});

test('an add whose issue is the lower keeps its id, and leaves the later one to its own add', () => {
  const s = standIn([[{ id: 'B11', name: 'Eleven' }, 11]], { hooks: rival('B12', 120) });
  const r = s.run(...addArgs(s, 'B12', 'The new job'));
  assert.equal(r.status, 0, r.stderr);
  assert.doesNotMatch(r.stderr, /was given to/);
  assert.deepEqual(s.holders('B12'), [100, 120]);
});

test('a 502 to the post that made the issue is read back, not posted again: one issue made', () => {
  const s = standIn([[{ id: 'B11', name: 'Eleven' }, 11]], { fail: [{ call: '^POST issues$', times: 1, said: 'HTTP 502: Bad Gateway (https://api.github.com/repos/o/r/issues)' }] });
  const began = Date.now();
  const r = s.run(...addArgs(s, 'B12', 'The new job'));
  assert.equal(r.status, 0, r.stderr);
  assert.deepEqual(s.holders('B12'), [100]);
  assert.equal(s.state().calls.filter((c) => c.startsWith('POST issues ')).length, 1);
  assert.ok(Date.now() - began < 30000);
});

test('a 502 to a post that makes something is not posted again blindly', () => {
  const s = standIn([[{ id: 'B11', name: 'Eleven' }, 11]], { fail: [{ call: 'comments', times: 1, said: 'HTTP 502: Bad Gateway' }] });
  writeFileSync(join(s.dir, 'report.md'), 'done');
  const r = s.run('report', 'B11', join(s.dir, 'report.md'));
  assert.notEqual(r.status, 0);
  assert.equal(s.state().calls.filter((c) => c.endsWith('/comments')).length, 1);
});

test('the holder of an id is its lowest issue; the next free id is past every one of its letter', () => {
  const i = (number, id) => ({ number, title: `x [${id}]`, body: `<!-- task {"id":"${id}"} -->` });
  assert.equal(holderOf([i(12, 'B4'), i(9, 'B4'), i(3, 'B5')], 'B4').number, 9);
  assert.equal(holderOf([i(3, 'B5')], 'B4'), null);
  assert.equal(nextFreeId('B4', ['B4', 'B9', 'B12a', 'BB40', 'C70']), 'B13');
  assert.equal(nextFreeId('X2', []), 'X3');
});

const labelNames = (i) => i.labels.map((l) => l.name);

test('a task being added is no task to anyone fetching before it is under its feature', () => {
  const s = standIn([[{ id: 'B11', name: 'Eleven' }, 11]], { hooks: `
export function before(call, state) {
  if (!/sub_issues$/.test(call)) return;
  state.seen = state.issues.filter((i) => i.labels.some((l) => l.name === 'type:task') && i.state === 'open' && !i.parent_issue_url).map((i) => i.number);
}
` });
  const r = s.run(...addArgs(s, 'B12', 'The new job'));
  assert.equal(r.status, 0, r.stderr);
  assert.deepEqual(s.state().seen, []);
  const made = s.state().issues.find((i) => i.number === 100);
  assert.ok(labelNames(made).includes('type:task'));
  assert.ok(!labelNames(made).includes('type:draft-task'));
  assert.match(made.parent_issue_url, /issues\/3$/);
});

test('an add the feature refuses says truthfully what it left, blocks no one, and the same add again finishes it', () => {
  const s = standIn([[{ id: 'B11', name: 'Eleven' }, 11]], { fail: [{ call: 'sub_issues$', times: 1, said: 'HTTP 403: Resource not accessible by integration' }] });
  const r = s.run(...addArgs(s, 'B12', 'The new job'));
  assert.equal(r.status, 1);
  assert.match(r.stderr, /#100 was made for B12 "The new job" \(.*\), but it was not put under feature #3/);
  assert.match(r.stderr, /Run the same add again to finish it/);
  assert.doesNotMatch(r.stderr, /Nothing was changed/);
  assert.deepEqual(labelNames(s.state().issues.find((i) => i.number === 100)).filter((l) => l.startsWith('type:')), ['type:draft-task']);
  const next = s.run('next');
  assert.equal(next.status, 0, next.stderr);
  assert.doesNotMatch(next.stderr, /B12/);
  assert.match(s.run(...addArgs(s, 'B12', 'Another name')).stderr, /B12 is the id of #100, a task half made/);
  const again = s.run(...addArgs(s, 'B12', 'The new job'));
  assert.equal(again.status, 0, again.stderr);
  assert.match(again.stderr, /finishing #100/);
  assert.deepEqual(s.holders('B12'), [100]);
  const made = s.state().issues.find((i) => i.number === 100);
  assert.deepEqual(labelNames(made).filter((l) => l.startsWith('type:')), ['type:task']);
  assert.match(made.parent_issue_url, /issues\/3$/);
  assert.equal(s.state().calls.filter((c) => c.startsWith('POST issues ')).length, 1);
});

const broken = [
  [{ id: 'B05', name: 'Under no feature' }, 5, null],
  [{ id: 'B06', name: 'Six' }, 6],
  [{ id: 'B06', name: 'Six again' }, 7],
  [{ id: 'B11', name: 'Eleven' }, 11],
];

test("another task's problem lets take, next and add go on with a warning; check still fails on it", () => {
  const s = standIn(broken);
  const next = s.run('next');
  assert.equal(next.status, 0, next.stderr);
  assert.match(next.stderr, /B05 \(#5\) is open and under no feature/);
  assert.match(next.stdout, /Can be started, by priority \(p1, p2, p3, then none\), then in order:\n {2}B11 /);
  const add = s.run(...addArgs(s, 'B12', 'The new job'));
  assert.equal(add.status, 0, add.stderr);
  assert.match(add.stderr, /B06: in two issues, #6 and #7/);
  const take = s.run('take', 'pc');
  assert.equal(take.status, 0, take.stderr);
  assert.match(take.stdout, /^B11 {2}doing/);
  assert.equal(s.run('check').status, 1);
});

test('a problem with the task in hand still refuses', () => {
  const s = standIn(broken);
  const take = s.run('take', 'pc', 'B05');
  assert.equal(take.status, 1);
  assert.match(take.stderr, /B05 \(#5\) is open and under no feature/);
  const add = s.run(...addArgs(s, 'B12', 'The new job'), '--needs', 'B06');
  assert.equal(add.status, 1);
  assert.match(add.stderr, /B06: in two issues/);
  assert.deepEqual(s.holders('B12'), []);
});

const two = [[{ id: 'B11', name: 'Eleven' }, 11], [{ id: 'B12', name: 'Twelve' }, 12]];
const otherTaker = (when, what) => `
export function ${when}(call, state, { body, labelled, unlabelled }) {
  if (call !== '${what}' || state.rivalled) return;
  if ('${what}'.startsWith('POST') && !body.labels.includes('by:pc')) return;
  state.rivalled = true;
  const i = state.issues.find((x) => x.number === 11);
  labelled(i, 'by:pc2');
  if ('${what}'.startsWith('GET')) { unlabelled(i, 'status:ready'); labelled(i, 'status:doing'); }
}
`;

test('a take that finds an earlier taker on its task after writing yields it and takes the next', () => {
  const s = standIn(two, { hooks: otherTaker('before', 'POST issues/11/labels') });
  const r = s.run('take', 'pc');
  assert.equal(r.status, 0, r.stderr);
  assert.match(r.stderr, /B11: taken by pc2 a moment before/);
  assert.match(r.stdout, /^B12 {2}doing .*\[by pc\]/);
  assert.match(r.stdout, /git switch -c feature\/B12-twelve/);
  const issue = (n) => labelNames(s.state().issues.find((i) => i.number === n));
  assert.ok(issue(11).includes('by:pc2'));
  assert.ok(!issue(11).includes('by:pc'));
  assert.ok(issue(12).includes('by:pc') && issue(12).includes('status:doing') && !issue(12).includes('status:ready'));
});

test('a take whose label went on first keeps its task when a later taker writes after it', () => {
  const s = standIn(two, { hooks: otherTaker('after', 'POST issues/11/labels') });
  const r = s.run('take', 'pc');
  assert.equal(r.status, 0, r.stderr);
  assert.match(r.stdout, /^B11 {2}doing/);
  assert.ok(labelNames(s.state().issues.find((i) => i.number === 11)).includes('by:pc'));
});

test('a take re-reads its task first and skips it, writing nothing, when another took it since the fetch', () => {
  const s = standIn(two, { hooks: otherTaker('before', 'GET issues/11') });
  const r = s.run('take', 'pc');
  assert.equal(r.status, 0, r.stderr);
  assert.match(r.stderr, /B11: taken by pc2 already/);
  assert.match(r.stdout, /^B12 /);
  assert.ok(!s.state().calls.some((c) => c.startsWith('POST issues/11/labels')));
});

test('a named task another took a moment before is not printed as taken', () => {
  const s = standIn(two, { hooks: otherTaker('before', 'POST issues/11/labels') });
  const r = s.run('take', 'pc', 'B11');
  assert.equal(r.status, 2);
  assert.match(r.stdout, /B11 cannot be started by pc/);
  assert.doesNotMatch(r.stdout, /git switch/);
});

test('the first taker is the one whose label went on first, its last labelling counted; none is named while one is missing', () => {
  const e = (id, name, event = 'labeled') => ({ id, event, label: { name } });
  assert.equal(firstLabelled([e(1, 'by:pc'), e(2, 'by:pc', 'unlabeled'), e(3, 'by:pc2'), e(4, 'by:pc')], ['by:pc', 'by:pc2']), 'by:pc2');
  assert.equal(firstLabelled([e(5, 'by:mac'), e(6, 'by:pc')], ['by:pc', 'by:mac']), 'by:mac');
  assert.equal(firstLabelled([e(5, 'by:mac')], ['by:pc', 'by:mac']), null);
});
