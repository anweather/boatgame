// The curator's merge (tools/work/merge.mjs) on throwaway git repos: a failing gate, a conflict or a moved develop pushes nothing; all gates passing pushes one --no-ff merge a branch with the trailers.
import { test } from 'node:test';
import assert from 'node:assert/strict';
import { execFileSync } from 'node:child_process';
import { mkdirSync, mkdtempSync, rmSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import path from 'node:path';
import { judgeCore, judgeLint, judgeTests, mergeAndPush, messageFor, parseArgs, trailersEnv } from './merge.mjs';

process.env.BOAT_STEPS_LOG = 'off';

const git = (cwd, ...args) => execFileSync('git', args, { cwd, encoding: 'utf8', stdio: ['ignore', 'pipe', 'pipe'] }).trim();
const configure = (cwd) => {
  git(cwd, 'config', 'user.name', 'Merge Test');
  git(cwd, 'config', 'user.email', 'merge-test@example.invalid');
  git(cwd, 'config', 'commit.gpgsign', 'false');
  git(cwd, 'config', 'core.hooksPath', path.join(cwd, '.no-hooks'));
};
const commit = (cwd, file, text, message) => {
  writeFileSync(path.join(cwd, file), text);
  git(cwd, 'add', file);
  git(cwd, 'commit', '--quiet', '-m', message);
};

function world() {
  const dir = mkdtempSync(path.join(tmpdir(), 'boat-merge-'));
  const origin = path.join(dir, 'origin.git');
  git(dir, 'init', '--quiet', '--bare', '--initial-branch=develop', origin);
  const seed = path.join(dir, 'seed');
  git(dir, 'init', '--quiet', '--initial-branch=develop', seed);
  configure(seed);
  git(seed, 'remote', 'add', 'origin', origin);
  commit(seed, 'a.txt', 'one\n', 'start');
  git(seed, 'push', '--quiet', 'origin', 'develop');
  for (const [branch, file, text] of [['feature/T1-one', 'b.txt', 'b\n'], ['chore/T2-two', 'c.txt', 'c\n'], ['feature/T3-clash', 'a.txt', 'clash\n']]) {
    git(seed, 'checkout', '--quiet', '-b', branch, 'develop');
    commit(seed, file, text, `${branch} work`);
    git(seed, 'push', '--quiet', 'origin', branch);
  }
  git(seed, 'checkout', '--quiet', 'develop');
  commit(seed, 'a.txt', 'two\n', 'develop moves on');
  git(seed, 'push', '--quiet', 'origin', 'develop');
  const clone = path.join(dir, 'clone');
  git(dir, 'clone', '--quiet', '--branch', 'develop', origin, clone);
  configure(clone);
  const tip = () => git(origin, 'rev-parse', 'refs/heads/develop');
  return { dir, origin, seed, clone, tip, done: () => rmSync(dir, { recursive: true, force: true }) };
}

const trailers = ['Co-Authored-By: Someone <someone@example.invalid>', 'Claude-Session: https://example.invalid/s'];
const passing = (name = 'fake') => ({ name, run: () => ({ ok: true }) });
const quiet = () => {};

test('every gate passing: one --no-ff merge a branch, in order, with the trailers, pushed to develop; statuses set after', () => {
  const w = world();
  try {
    const before = w.tip();
    const set = [];
    const r = mergeAndPush({
      cwd: w.clone, trailers, log: quiet, gates: [passing('a'), passing('b')],
      merges: [{ branch: 'feature/T1-one', message: 'the first' }, { branch: 'chore/T2-two', message: 'Merge chore/T2-two: the second' }],
      sets: [{ id: 'T1', status: 'done' }],
      setStatus: (cwd, id, status) => { set.push(`${id} ${status} ${git(w.origin, 'rev-parse', 'refs/heads/develop')}`); return { ok: true }; },
    });
    assert.equal(r.ok, true);
    assert.equal(r.pushed, true);
    assert.equal(w.tip(), r.head);
    const subjects = git(w.origin, 'log', '--first-parent', '--format=%s', `${before}..develop`).split('\n');
    assert.deepEqual(subjects, ['Merge chore/T2-two: the second', 'Merge feature/T1-one: the first']);
    const parents = git(w.origin, 'log', '--first-parent', '--format=%P', `${before}..develop`).split('\n');
    assert.ok(parents.every((p) => p.split(' ').length === 2));
    const body = git(w.origin, 'log', '-1', '--format=%B', 'develop');
    for (const t of trailers) assert.ok(body.includes(t), t);
    assert.deepEqual(set, [`T1 done ${r.head}`]);
  } finally { w.done(); }
});

test("each gate's seconds go to the step log as a check (#1542)", () => {
  const w = world();
  try {
    const steps = [];
    const r = mergeAndPush({ cwd: w.clone, trailers, log: quiet, dryRun: true, gates: [passing('a'), passing('b')], merges: [{ branch: 'feature/T1-one', message: 'one' }], step: (s) => steps.push(s) });
    assert.equal(r.ok, true);
    assert.deepEqual(steps.map((s) => [s.tool, s.part]), [['merge:a', 'check'], ['merge:b', 'check']]);
    assert.ok(steps.every((s) => s.seconds >= 0));
  } finally { w.done(); }
});

test('a failing gate pushes nothing, names the gate with its lines, runs no later gate and sets no status', () => {
  const w = world();
  try {
    const before = w.tip();
    const said = [];
    let later = false;
    let set = false;
    const r = mergeAndPush({
      cwd: w.clone, trailers, log: (l) => said.push(l),
      gates: [passing('first'), { name: 'core-tests', run: () => ({ ok: false, lines: ['Failed!  - Failed: 1, Passed: 9 - Boat.Tests.dll'] }) }, { name: 'after', run: () => { later = true; return { ok: true }; } }],
      merges: [{ branch: 'feature/T1-one', message: 'one' }],
      sets: [{ id: 'T1', status: 'done' }],
      setStatus: () => { set = true; return { ok: true }; },
    });
    assert.equal(r.ok, false);
    assert.equal(r.pushed, false);
    assert.equal(r.gate, 'core-tests');
    assert.equal(w.tip(), before);
    assert.equal(later, false);
    assert.equal(set, false);
    assert.ok(said.some((l) => /FAILED at core-tests; nothing pushed/.test(l)));
    assert.ok(said.some((l) => /Failed!  - Failed: 1/.test(l)));
  } finally { w.done(); }
});

test('develop moving while the gates run pushes nothing', () => {
  const w = world();
  try {
    const moving = { name: 'slow', run: () => { commit(w.seed, 'd.txt', 'd\n', 'someone else lands'); git(w.seed, 'push', '--quiet', 'origin', 'develop'); return { ok: true }; } };
    const r = mergeAndPush({ cwd: w.clone, trailers, log: quiet, gates: [moving], merges: [{ branch: 'feature/T1-one', message: 'one' }] });
    assert.equal(r.ok, false);
    assert.equal(r.gate, 'develop moved');
    assert.equal(w.tip(), git(w.seed, 'rev-parse', 'develop'));
  } finally { w.done(); }
});

test('a conflict aborts the merge, runs no gate and pushes nothing', () => {
  const w = world();
  try {
    const before = w.tip();
    let ran = false;
    const r = mergeAndPush({
      cwd: w.clone, trailers, log: quiet, gates: [{ name: 'x', run: () => { ran = true; return { ok: true }; } }],
      merges: [{ branch: 'feature/T1-one', message: 'one' }, { branch: 'feature/T3-clash', message: 'clash' }],
    });
    assert.equal(r.ok, false);
    assert.equal(r.gate, 'merge feature/T3-clash');
    assert.deepEqual(r.lines, ['conflicts in:', 'a.txt']);
    assert.equal(ran, false);
    assert.equal(w.tip(), before);
    assert.equal(git(w.clone, 'status', '--porcelain'), '');
  } finally { w.done(); }
});

test('a dry run runs every gate and pushes nothing; an unknown branch or a dirty clone is refused', () => {
  const w = world();
  try {
    const before = w.tip();
    let ran = 0;
    const counted = { name: 'n', run: () => { ran++; return { ok: true }; } };
    const dry = mergeAndPush({ cwd: w.clone, trailers, log: quiet, dryRun: true, gates: [counted, counted], merges: [{ branch: 'feature/T1-one', message: 'one' }] });
    assert.equal(dry.ok, true);
    assert.equal(dry.pushed, false);
    assert.equal(ran, 2);
    assert.equal(w.tip(), before);
    const none = mergeAndPush({ cwd: w.clone, trailers, log: quiet, gates: [], merges: [{ branch: 'feature/T9-none', message: 'x' }] });
    assert.equal(none.gate, 'merge feature/T9-none');
    writeFileSync(path.join(w.clone, 'a.txt'), 'edited\n');
    const dirty = mergeAndPush({ cwd: w.clone, trailers, log: quiet, gates: [], merges: [{ branch: 'feature/T1-one', message: 'one' }] });
    assert.equal(dirty.gate, 'clean tree');
    assert.equal(w.tip(), before);
  } finally { w.done(); }
});

test('the arguments: branches in order, statuses, trailers from --trailer or the environment, never none', () => {
  const p = parseArgs(['feature/T1-one', 'one', '--more', 'chore/T2-two', 'two', '--set', 'T1', 'done', '--set', 'T2', 'done', '--dry-run', '--trailer', 'A-B: c']);
  assert.deepEqual(p.errors, []);
  assert.deepEqual(p.merges.map((m) => m.branch), ['feature/T1-one', 'chore/T2-two']);
  assert.deepEqual(p.sets, [{ id: 'T1', status: 'done' }, { id: 'T2', status: 'done' }]);
  assert.equal(p.dryRun, true);
  assert.deepEqual(p.trailers, ['A-B: c']);
  assert.deepEqual(parseArgs(['b', 'm'], { [trailersEnv]: 'X: 1\r\nY: 2\n' }).trailers, ['X: 1', 'Y: 2']);
  assert.deepEqual(parseArgs(['b', 'm', '--trailer', 'Z: 3'], { [trailersEnv]: 'X: 1' }).trailers, ['Z: 3']);
  assert.match(parseArgs(['b', 'm']).errors.join('\n'), /no trailers/);
  assert.match(parseArgs(['b', 'm', '--trailer', 'nonsense']).errors.join('\n'), /not a trailer/);
  assert.match(parseArgs(['b', '--trailer', 'X: 1']).errors.join('\n'), /b: no message/);
  assert.match(parseArgs(['b', 'm', 'c', '--trailer', 'X: 1']).errors.join('\n'), /--more/);
  assert.equal(messageFor('feature/T1-one', 'it sails', ['X: 1']), 'Merge feature/T1-one: it sails\n\nX: 1\n');
});

test("the gates' judges read each tool's own last words", () => {
  assert.equal(judgeTests({ code: 0, out: '# tests 5\n# pass 5\n# fail 0\n' }).ok, true);
  const t = judgeTests({ code: 1, out: 'ok 1 - a\nnot ok 2 - b\n# fail 1\n' });
  assert.deepEqual(t, { ok: false, lines: ['not ok 2 - b', '# fail 1'] });
  assert.equal(judgeTests({ code: 0, out: '# fail 10\n' }).ok, false);
  assert.equal(judgeLint({ code: 0, out: '3 warning(s)\nno errors\n\n' }).ok, true);
  const l = judgeLint({ code: 1, out: '3 warning(s)\nerror: a.cs:4: comment: // x\n1 error(s): new or changed lines\n' });
  assert.deepEqual(l.lines, ['error: a.cs:4: comment: // x', '1 error(s): new or changed lines']);
  assert.equal(judgeCore({ code: 0, out: 'Passed!  - Failed:     0, Passed:   120 - Boat.Sea.Tests.dll\n' }).ok, true);
  const c = judgeCore({ code: 1, out: 'Passed!  - Failed: 0 - A.dll\n  Failed Boat.X.Rides [12 ms]\nFailed!  - Failed:     1, Passed: 9 - B.dll\n' });
  assert.deepEqual(c.lines, ['  Failed Boat.X.Rides [12 ms]', 'Failed!  - Failed:     1, Passed: 9 - B.dll']);
  assert.equal(judgeCore({ code: 1, out: 'Build FAILED.\n' }).ok, false);
});

test('the modules\' health is kept after the merge in a commit of its own, and one that cannot be kept pushes nothing', () => {
  const w = world();
  try {
    const tool = (ends) => `import { appendFileSync } from 'node:fs';\nappendFileSync('tools/work/health-known.txt', 'module a\\n');\nappendFileSync('tools/work/health-scores.txt', process.argv[3] + '\\n');\nprocess.exit(${ends});\n`;
    mkdirSync(path.join(w.seed, 'tools/work'), { recursive: true });
    commit(w.seed, 'tools/work/health.mjs', tool(0), 'the tool');
    git(w.seed, 'push', '--quiet', 'origin', 'develop');
    const merges = [{ branch: 'feature/T1-one', message: 'the first' }], before = w.tip();
    const r = mergeAndPush({ cwd: w.clone, trailers, log: quiet, gates: [passing()], merges });
    assert.equal(r.ok, true);
    assert.equal(git(w.clone, 'show', '-s', '--format=%s', 'HEAD'), "The modules' health kept after feature/T1-one");
    assert.equal(git(w.clone, 'show', 'HEAD:tools/work/health-scores.txt'), 'feature/T1-one');
    assert.equal(git(w.clone, 'rev-parse', 'HEAD^1^1'), before);
    commit(w.seed, 'tools/work/health.mjs', tool(1), 'the tool fails');
    git(w.seed, 'fetch', '--quiet', 'origin');
    git(w.seed, 'rebase', '--quiet', 'origin/develop');
    git(w.seed, 'push', '--quiet', 'origin', 'develop');
    const held = w.tip(), s = mergeAndPush({ cwd: w.clone, trailers, log: quiet, gates: [passing()], merges: [{ branch: 'chore/T2-two', message: 'the second' }] });
    assert.equal(s.gate, 'health');
    assert.equal(w.tip(), held);
  } finally { w.done(); }
});
