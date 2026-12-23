// The cost trailers and the reports on them, on a made-up history and made-up transcripts in a throwaway git repository.
import { test } from 'node:test';
import assert from 'node:assert/strict';
import { execFileSync } from 'node:child_process';
import fs from 'node:fs';
import os from 'node:os';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import { taskOf, costOf, ite, readHistory, taskCosts, weeklyCosts, costTables, weeklySpeed, speedTable, weekOf } from './costs.mjs';
import { measure, trailers, appendTrailers, whyNotHad, commandsIn, checkCommands, worksIn, linesOf } from './commit-cost.mjs';
import { hookText } from './install.mjs';
import { retiredBranches } from '../lib/branches.mjs';

const here = path.dirname(fileURLToPath(import.meta.url));
const scratch = () => fs.realpathSync(fs.mkdtempSync(path.join(os.tmpdir(), 'costs-')));
const git = (cwd, args, env = {}) => execFileSync('git', args, { cwd, encoding: 'utf8', env: { ...process.env, ...env } });
const repo = () => {
  const dir = scratch();
  git(dir, ['init', '-q', '-b', 'main']);
  git(dir, ['config', 'user.email', 'builder@example.com']);
  git(dir, ['config', 'user.name', 'builder']);
  git(dir, ['config', 'commit.gpgsign', 'false']);
  return dir;
};
const commitAt = (dir, file, lines, message, date) => {
  fs.mkdirSync(path.dirname(path.join(dir, file)), { recursive: true });
  fs.appendFileSync(path.join(dir, file), Array.from({ length: lines }, (_, i) => `line ${i}\n`).join(''));
  git(dir, ['add', '-A']);
  git(dir, ['commit', '-q', '--no-verify', '-m', message], { GIT_AUTHOR_DATE: date, GIT_COMMITTER_DATE: date });
};
const cost = (min, input, output) => `\n\nHost: boat-pc\nHost-Time: ${min} min\nHost-Tokens: ${input + output} new + 1,000,000 cache read (input ${input}, cache write 0, output ${output}; 9 replies; m)\nHost-Tools: 10 calls, 1 failed`;

test('a task is the first id in a subject, not a decision, a prototype or the branch', () => {
  assert.equal(taskOf('T100: the core tests'), 'T100');
  assert.equal(taskOf('Merge T97: a change runs only'), 'T97');
  assert.equal(taskOf("Merge remote-tracking branch 'origin/task/B259-sails-along' into x"), 'B259');
  assert.equal(taskOf('docs: D22 and the U1 test, then B12 done'), 'B12');
  assert.equal(taskOf("Merge remote-tracking branch 'origin/develop' into HEAD"), null);
  for (const old of retiredBranches) assert.equal(taskOf(`Merge remote-tracking branch 'origin/${old}' into HEAD`), null);
  assert.equal(taskOf("Merge branch 'feature/T137-git-flow' into develop"), 'T137');
  assert.equal(taskOf("Merge branch 'bugfix/F30-an-afternoon-storm' into develop"), 'F30');
  assert.equal(taskOf('Rulings: the city first'), null);
});

test('the trailers read back, old and new', () => {
  const c = costOf('x\n\nHost: cloud\nHost-Time: 12 min\nHost-Tokens: 1,500 new + 20,000 cache read (input 1,000, cache write 400, output 100; 3 replies; m)\nHost-Checks: 4.5 min (lint x1)\nHost-Merging: 1.0 min (rebase x1)');
  assert.deepEqual([c.minutes, c.input, c.cacheWrite, c.cacheRead, c.output, c.checkMinutes, c.mergeMinutes], [12, 1000, 400, 20000, 100, 4.5, 1]);
  assert.equal(ite(c), 1000 + 500 + 2000 + 500);
  assert.match(costOf('y\n\nHost: cloud\nHost-Cost: not had (a cloud session keeps none)').notHad, /cloud session/);
});

test('the report on a made-up history: a task, its merge, a week, checks and merging shares', () => {
  const dir = repo();
  commitAt(dir, 'README.md', 1, 'start', '2026-11-16T09:00:00Z');
  commitAt(dir, 'src/a.cs', 100, `B01: the first thing${cost(30, 1000, 100)}\nHost-Checks: 10 min (dotnet test x1)\nHost-Merging: 0.0 min (none)`, '2026-11-16T10:00:00Z');
  commitAt(dir, 'src/a.cs', 20, `B01: mended${cost(10, 500, 50)}\nHost-Checks: 5 min (lint x1)\nHost-Merging: 2 min (rebase x1)`, '2026-11-16T12:00:00Z');
  commitAt(dir, 'docs/b.md', 40, `B02: words only${cost(6, 100, 10)}`, '2026-11-17T09:00:00Z');
  commitAt(dir, 'src/c.cs', 50, 'T03: before the hook', '2026-11-24T09:00:00Z');
  commitAt(dir, 'src/c.cs', 10, `T03: after it\n\nHost: cloud\nHost-Cost: not had (a cloud session keeps none)`, '2026-11-24T10:00:00Z');
  commitAt(dir, 'src/d.cs', 300, `Batch merge: T04 and more${cost(20, 2000, 200)}`, '2026-11-25T09:00:00Z');
  const rows = taskCosts(readHistory({ ref: 'main', cwd: dir }), { price: 5 });
  const b01 = rows.find((r) => r.id === 'B01');
  assert.deepEqual([b01.costedCommits, b01.minutes, b01.code, b01.checkMinutes, b01.mergeMinutes], [2, 40, 120, 15, 2]);
  assert.equal(b01.ite, 1500 + 5 * 150 + 0.1 * 2000000);
  assert.equal(rows.find((r) => r.id === 'B02').code, 0);
  assert.equal(readHistory({ ref: 'main', cwd: dir, since: '2026-11-24' }).length, 3);
  const t03 = rows.find((r) => r.id === 'T03');
  assert.deepEqual([t03.costedCommits, t03.notHad], [0, 1]);
  assert.equal(rows.find((r) => r.id === 'T04').mergeMinutes, 20);
  const weeks = weeklyCosts(rows);
  assert.deepEqual(weeks.map((w) => [w.week, w.tasks, w.minutes, w.notHad]), [['2026-11-16', 2, 23, 0], ['2026-11-23', 1, 20, 1]]);
  assert.equal(weeks[0].checkShare, 15 / 40);
  assert.equal(weeks[0].mergeShare, 2 / 46);
  assert.equal(weeks[1].mergeShare, 1);
  const table = costTables(rows, { price: 5 });
  assert.match(table, /\| 2026-11-16 \| 2 \| 23 \| \d+k \| \$\d+\.\d\d \|/);
  assert.match(table, /\| B01 \| 2026-11-16 \| 2 of 2 \| 40 \|/);
  const speed = weeklySpeed(readHistory({ ref: 'main', cwd: dir }), { since: '2026-11-10', until: new Date('2026-11-29T00:00:00Z') });
  assert.deepEqual(speed.map((w) => [w.week, w.commits, w.tasks, w.commitsATask, w.codeATask]), [['2026-11-09', 0, 0, null, null], ['2026-11-16', 4, 2, 1.5, 60], ['2026-11-23', 3, 2, 1.5, 180]]);
  assert.equal(speed[1].hoursATask, 1);
  assert.match(speedTable(speed), /\| 2026-11-16 \| 4 \| 2 \| 2 \| 60 \| 1\.0 \|/);
  assert.equal(weekOf(new Date('2026-11-29T23:00:00Z')), '2026-11-23');
});

const transcript = (config, cwd, now) => {
  const dir = path.join(config, 'projects', 'some-folder');
  fs.mkdirSync(path.join(dir, 's1', 'subagents'), { recursive: true });
  const at = (s) => new Date(now - s * 1000).toISOString();
  const lines = [
    { type: 'user', sessionId: 's1', cwd, timestamp: at(600), message: { role: 'user', content: 'build it' } },
    { type: 'assistant', sessionId: 's1', cwd, timestamp: at(590), message: { id: 'r1', model: 'claude-x', usage: { input_tokens: 10, cache_creation_input_tokens: 1000, cache_read_input_tokens: 5000, output_tokens: 200 }, content: [{ type: 'tool_use', id: 'u1', input: { command: 'dotnet test core' } }] } },
    { type: 'user', sessionId: 's1', cwd, timestamp: at(470), message: { content: [{ type: 'tool_result', tool_use_id: 'u1' }] } },
    { type: 'assistant', sessionId: 's1', cwd, timestamp: at(460), message: { id: 'r2', model: 'claude-x', usage: { input_tokens: 5, cache_creation_input_tokens: 0, cache_read_input_tokens: 6000, output_tokens: 100 }, content: [{ type: 'tool_use', id: 'u2', input: { command: 'git rebase origin/develop' } }] } },
    { type: 'user', sessionId: 's1', cwd, timestamp: at(430), message: { content: [{ type: 'tool_result', tool_use_id: 'u2', is_error: true }] } },
  ];
  fs.writeFileSync(path.join(dir, 's1.jsonl'), lines.map((l) => JSON.stringify(l)).join('\n') + '\n');
  fs.writeFileSync(path.join(dir, 's1', 'subagents', 'agent-a.jsonl'), JSON.stringify({ type: 'assistant', sessionId: 's1', timestamp: at(300), message: { id: 'r3', model: 'claude-x', usage: { input_tokens: 1, output_tokens: 50 }, content: [] } }) + '\n');
  const other = path.join(config, 'projects', 'another-game');
  fs.mkdirSync(other, { recursive: true });
  fs.writeFileSync(path.join(other, 's2.jsonl'), JSON.stringify({ type: 'assistant', sessionId: 's2', cwd: '/elsewhere', timestamp: at(100), message: { id: 'r9', usage: { input_tokens: 999999 }, content: [] } }) + '\n');
};

test('a commit\'s work is its clone\'s sessions since the last commit, a subagent\'s too, and the checks and merging timed', () => {
  const config = scratch(), root = scratch(), now = Date.now();
  transcript(config, path.join(root, 'tools'), now);
  const m = measure({ config, root, since: now - 3600000, now });
  assert.deepEqual([m.replies, m.sum.input, m.sum.write, m.sum.read, m.sum.output, m.calls, m.failed, m.minutes], [3, 16, 1000, 11000, 350, 2, 1, 10]);
  assert.equal(m.checks.minutes, 2);
  assert.equal(m.checks.counts, 'dotnet test x1');
  assert.equal(m.merging.minutes, 0.5);
  const lines = trailers(m, { name: 'cloud' });
  assert.ok(lines.includes('Host-Checks: 2.0 min (dotnet test x1)'));
  assert.ok(lines.includes('Host-Merging: 0.5 min (rebase x1)'));
  assert.equal(measure({ config, root, since: now - 60000, now }), null);
  assert.equal(appendTrailers('T1: x\n\nCo-Authored-By: a <b>\n', ['Host: c']), 'T1: x\n\nCo-Authored-By: a <b>\nHost: c\n');
  assert.equal(appendTrailers('T1: x\n', ['Host: c']), 'T1: x\n\nHost: c\n');
  assert.match(whyNotHad({}, config), /no Claude Code session/);
  assert.match(whyNotHad({ CLAUDECODE: '1', CLAUDE_CODE_REMOTE: 'true' }, config), /a cloud session keeps no transcript/);
});

test('a session begun in the main checkout that works in a worktree beside it is that worktree\'s, and one naming a sibling folder is not', () => {
  const config = scratch(), root = scratch(), now = Date.now();
  const dir = path.join(config, 'projects', 'the-main-checkout');
  fs.mkdirSync(dir, { recursive: true });
  const at = (s) => new Date(now - s * 1000).toISOString();
  const reply = (session, id, s, input) => ({ type: 'assistant', sessionId: session, cwd: '/the/main/checkout', timestamp: at(s), message: { id, model: 'claude-x', usage: { input_tokens: 7, output_tokens: 70 }, content: [{ type: 'tool_use', id: `u-${id}`, input }] } });
  fs.writeFileSync(path.join(dir, 's3.jsonl'), [reply('s3', 'a', 500, { command: 'git status' }), reply('s3', 'b', 400, { command: `cd ${root} && node --test "tools/**/*.test.mjs"` })].map((l) => JSON.stringify(l)).join('\n') + '\n');
  fs.writeFileSync(path.join(dir, 's4.jsonl'), JSON.stringify(reply('s4', 'c', 300, { command: `cd ${root}-other && git commit` })) + '\n');
  fs.writeFileSync(path.join(dir, 's5.jsonl'), JSON.stringify(reply('s5', 'd', 200, { file_path: path.join(root, 'tools', 'x.mjs') })) + '\n');
  const m = measure({ config, root, since: now - 3600000, now });
  assert.deepEqual([m.replies, m.sum.input, m.checks.counts], [3, 21, 'tools tests x1']);
  assert.ok(worksIn({ message: { content: [{ type: 'tool_use', input: { command: `ls ${root}` } }] } }, root));
  assert.ok(!worksIn({ message: { content: [{ type: 'tool_use', input: { command: `ls ${root}2` } }] } }, root));
});

test('the hook puts the trailers on a commit, says so where it cannot, and never stops one', () => {
  const dir = repo(), config = scratch(), now = Date.now();
  fs.mkdirSync(path.join(dir, 'tools', 'telemetry'), { recursive: true });
  fs.copyFileSync(path.join(here, 'commit-cost.mjs'), path.join(dir, 'tools', 'telemetry', 'commit-cost.mjs'));
  fs.writeFileSync(path.join(dir, '.git', 'hooks', 'prepare-commit-msg'), hookText('test-box'), { mode: 0o755 });
  transcript(config, dir, now);
  const env = { CLAUDE_CONFIG_DIR: config, CLAUDECODE: '1', CLAUDE_CODE_REMOTE: '', CLAUDE_CODE_ENTRYPOINT: 'cli', COMMIT_COST_SINCE: String(now - 3600000), PATH: process.env.PATH, HOME: config };
  fs.writeFileSync(path.join(dir, 'a.txt'), 'a\n');
  git(dir, ['add', '-A']);
  git(dir, ['commit', '-q', '-m', 'T1: one\n\nCo-Authored-By: x <y>'], env);
  const first = git(dir, ['log', '-1', '--format=%B']);
  assert.match(first, /Co-Authored-By: x <y>\nHost: test-box\nHost-Time: 10 min\nHost-Tokens: 1,366 new \+ 11,000 cache read/);
  assert.match(first, /Host-Checks: 2\.0 min \(dotnet test x1\)/);
  fs.writeFileSync(path.join(dir, 'b.txt'), 'b\n');
  git(dir, ['add', '-A']);
  git(dir, ['commit', '-q', '-m', 'T1: two'], env);
  assert.match(git(dir, ['log', '-1', '--format=%B']), /Host: test-box\nHost-Cost: not had \(a cli session keeps no transcript for this clone/);
  git(dir, ['commit', '-q', '--amend', '--no-edit'], env);
  assert.equal(git(dir, ['log', '-1', '--format=%B']).match(/Host-Cost/g).length, 1);
  fs.writeFileSync(path.join(dir, 'c.txt'), 'c\n');
  git(dir, ['add', '-A']);
  git(dir, ['commit', '-q', '-m', 'by hand'], { ...env, CLAUDECODE: '', CLAUDE_CONFIG_DIR: path.join(config, 'none') });
  assert.match(git(dir, ['log', '-1', '--format=%B']), /Host-Cost: not had \(no Claude Code session made this commit/);
  fs.writeFileSync(path.join(dir, 'tools', 'telemetry', 'commit-cost.mjs'), 'throw new Error("broken");\n');
  fs.writeFileSync(path.join(dir, 'd.txt'), 'd\n');
  git(dir, ['add', '-A']);
  git(dir, ['commit', '-q', '-m', 'still commits'], env);
  assert.equal(git(dir, ['log', '-1', '--format=%s']).trim(), 'still commits');
});

test('a check or a merge is a command run, not one named in a heredoc or a message', () => {
  const kinds = (cmd) => commandsIn(cmd).map((c) => checkCommands.find(([, re]) => re.test(c))?.[0]).filter(Boolean);
  assert.deepEqual(kinds('cd /x && node tools/work/lint.mjs 2>&1 | tail -3'), ['lint']);
  assert.deepEqual(kinds('FOO=1 timeout 600 dotnet test core --filter A'), ['dotnet test']);
  assert.deepEqual(kinds('node ..\\tools\\check\\tour.mjs quick'), ['tour']);
  assert.deepEqual(kinds("git commit -q -F - <<'EOF'\nT1: ran dotnet test and node tools/work/lint.mjs\nEOF\ngit log -1"), []);
  assert.deepEqual(kinds("python3 - <<'EOF'\ns = 'node --test'\nEOF"), []);
});

test('a log is read a line at a time, however long it grows and wherever a read ends', () => {
  const dir = fs.mkdtempSync(path.join(os.tmpdir(), 'costs-lines-'));
  const file = path.join(dir, 'log.jsonl'), lines = ['{"a":"one"}', '', '{"b":"a sail, un voilé, 帆"}', 'x'.repeat(100), '{"c":"the last, with no end of line"}'];
  fs.writeFileSync(file, lines.join('\n'));
  for (const bytes of [1, 7, 64, 1 << 16]) assert.deepEqual([...linesOf(file, bytes)], lines, `${bytes} bytes a read`);
  fs.writeFileSync(file, '');
  assert.deepEqual([...linesOf(file)], []);
  fs.rmSync(dir, { recursive: true });
});
