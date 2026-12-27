// The backlog read by REST where GraphQL is refused, as in a cloud session (T106): a stand-in gh that refuses GraphQL serves show and next, and a refused write says what to put in the report (node --test tools).
import { test } from 'node:test';
import assert from 'node:assert/strict';
import { spawnSync } from 'node:child_process';
import { mkdtempSync, readFileSync, writeFileSync, existsSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { join } from 'node:path';
import { fileURLToPath } from 'node:url';
import { bodyOf, labelsOf, titleOf, repoOfRemote, graphqlRefused } from '../lib/tasks.mjs';

const backlogTool = fileURLToPath(new URL('./backlog.mjs', import.meta.url));
const refusal = 'HTTP 403: GitHub GraphQL is not available from Claude Code sessions; use the REST API (gh api repos/{owner}/{repo}/...). (https://api.github.com/graphql)';

const task = (t, number, parent) => ({
  number, id: 9000 + number, node_id: `I_${number}`, title: titleOf(t), state: t.status === 'done' ? 'closed' : 'open',
  body: bodyOf(t, { writeup: `## Goal\n\n${t.name}, read by REST.\n\n## Done when\n\n- it reads` }),
  labels: labelsOf(t).map((name) => ({ name })), milestone: { title: 'M1. The demo holds up' },
  parent_issue_url: `https://api.github.com/repos/o/r/issues/${parent}`,
});
const base = { group: 'M1', size: 'S', who: 'builder', needs: [], order: 10 };
const issues = {
  'type:task': [
    task({ ...base, id: 'Q1', name: 'The first job', status: 'done', order: 10 }, 11, 3),
    task({ ...base, id: 'Q2', name: 'The second job', status: 'ready', needs: ['Q1'], order: 20 }, 12, 3),
    task({ ...base, id: 'Q3', name: 'The third job', status: 'ready', needs: ['Q2'], order: 30 }, 13, 3),
    task({ ...base, id: 'Q4', name: 'The baseline measured again', status: 'ready', kind: 'chore', order: 40 }, 15, 3),
    task({ ...base, id: 'Q5', name: 'The sail tears at rest (found by the PC)', status: 'ready', order: 50 }, 16, 3),
    { number: 14, title: 'a pull request', state: 'open', body: '', labels: [], pull_request: {} },
  ],
  'type:theme': [{ number: 1, title: 'Theme: one', state: 'open', labels: [{ name: 'type:theme' }], parent_issue_url: null }],
  'type:epic': [{ number: 2, title: 'Epic: one', state: 'open', labels: [{ name: 'type:epic' }], parent_issue_url: 'https://api.github.com/repos/o/r/issues/1' }],
  'type:feature': [{ number: 3, title: 'Feature: one', state: 'open', labels: [{ name: 'type:feature' }], parent_issue_url: 'https://api.github.com/repos/o/r/issues/2' }],
};

function standIn() {
  const dir = mkdtempSync(join(tmpdir(), 'backlog-rest-'));
  writeFileSync(join(dir, 'issues.json'), JSON.stringify(issues));
  const gh = join(dir, 'gh.mjs');
  writeFileSync(gh, `import { appendFileSync, readFileSync } from 'node:fs';
const args = process.argv.slice(2);
appendFileSync(${JSON.stringify(join(dir, 'calls.txt'))}, args.join(' ') + '\\n');
const refuse = (said) => { process.stderr.write(said + '\\n'); process.exit(1); };
if (args[0] === 'repo' || args.includes('graphql')) refuse(${JSON.stringify(refusal)});
const issues = JSON.parse(readFileSync(${JSON.stringify(join(dir, 'issues.json'))}, 'utf8'));
const [method, path] = [args[args.indexOf('-X') + 1], args[args.indexOf('-X') + 2]];
if (method !== 'GET') refuse('HTTP 403: Resource not accessible by integration (https://api.github.com/' + path + ')');
const label = decodeURIComponent(path.match(/labels=([^&]+)/)?.[1] ?? '');
const one = path.match(/issues\\/(\\d+)$/);
if (one) { process.stdout.write(JSON.stringify(issues['type:task'].find((i) => i.number === Number(one[1])))); process.exit(0); }
const page = Number(path.match(/[?&]page=(\\d+)/)?.[1] ?? 1);
process.stdout.write(JSON.stringify(page === 1 ? issues[label] ?? [] : []));
`);
  const run = (...args) => spawnSync(process.execPath, [backlogTool, ...args], { encoding: 'utf8', env: { ...process.env, NODE_NO_WARNINGS: '1', BACKLOG_GH: gh, BACKLOG_CACHE: join(dir, 'backlog.json') } });
  return { dir, run, calls: () => readFileSync(join(dir, 'calls.txt'), 'utf8').trim().split('\n') };
}

test("the repository's name comes from git's remote, by https, by ssh and through a proxy, and not from a clone of a clone on disk", () => {
  assert.equal(repoOfRemote('https://github.com/anweather/boatgame'), 'anweather/boatgame');
  assert.equal(repoOfRemote('https://github.com/anweather/boatgame.git\n'), 'anweather/boatgame');
  assert.equal(repoOfRemote('git@github.com:anweather/boatgame.git'), 'anweather/boatgame');
  assert.equal(repoOfRemote('http://local_proxy@127.0.0.1:41234/git/anweather/boatgame'), 'anweather/boatgame');
  assert.equal(repoOfRemote('C:/Users/Andrew/boatgame'), null);
  assert.equal(repoOfRemote('C:\\Users\\Andrew\\boatgame'), null);
  assert.equal(repoOfRemote(''), null);
});

test("GraphQL's refusal is told from any other failure", () => {
  assert.ok(graphqlRefused({ stderr: refusal }));
  assert.ok(!graphqlRefused({ stderr: 'HTTP 502: Bad Gateway (https://api.github.com/graphql)' }));
  assert.ok(!graphqlRefused({ stderr: 'HTTP 403: Resource not accessible by integration (https://api.github.com/repos/o/r/issues)' }));
});

test('show reads a task by REST when GraphQL is refused, asking GraphQL once and never gh repo view', () => {
  const s = standIn();
  const r = s.run('show', 'Q2');
  assert.equal(r.status, 0, r.stderr);
  assert.match(r.stdout, /^Q2 {3}ready {3}S builder The second job/);
  assert.match(r.stdout, /issues\/12/);
  assert.match(r.stdout, /needs: Q1 {3}done/);
  assert.match(r.stdout, /needed by: Q3 /);
  assert.match(r.stdout, /The second job, read by REST\./);
  assert.equal(r.stderr, '');
  const calls = s.calls();
  assert.equal(calls.filter((c) => c.includes('graphql')).length, 1);
  assert.ok(!calls.some((c) => c.startsWith('repo ')));
  assert.equal(calls.filter((c) => c.includes('/issues?labels=')).length, 4);
  assert.ok(existsSync(join(s.dir, 'backlog.json')));
});

test('show names a chore its chore/ branch from its kind:chore label, a fault its bugfix/ and any other its feature/ (T142)', () => {
  const s = standIn();
  const branch = (id) => s.run('show', id).stdout.match(/its branch: (\S+)/)?.[1];
  assert.equal(branch('Q4'), 'chore/Q4-the-baseline-measured-again');
  assert.equal(branch('Q5'), 'bugfix/Q5-the-sail-tears-at-rest');
  assert.equal(branch('Q2'), 'feature/Q2-the-second-job');
});

test('next by REST says what can be started, and leaves out pull requests', () => {
  const r = standIn().run('next');
  assert.equal(r.status, 0, r.stderr);
  assert.match(r.stdout, /Can be started, by priority \(p1, p2, p3, then none\), then in order:\n {2}Q2 /);
  assert.doesNotMatch(r.stdout, /^ {2}Q3 /m);
  assert.doesNotMatch(r.stdout, /a pull request/);
});

test('a refused write says so plainly and names what to put in the report instead', () => {
  const r = standIn().run('set', 'Q2', 'doing');
  assert.equal(r.status, 3);
  assert.match(r.stderr, /^GitHub refused the write \(HTTP 403: Resource not accessible by integration/);
  assert.match(r.stderr, /Put in your report instead that Q2 should be set to doing/);
  assert.doesNotMatch(r.stderr, /at main|node:internal/);
});
