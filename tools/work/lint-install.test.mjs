// work/lint-install.mjs's hook in a throwaway clone with a stand-in lint (CLAUDE.md, T103): git refuses a commit when the clone's own lint, run on what is staged, exits non-zero, takes one it passes, and does so in the clone's working copies too; the cost hook never stops a commit.
import { test } from 'node:test';
import assert from 'node:assert/strict';
import { spawnSync } from 'node:child_process';
import { copyFileSync, mkdirSync, mkdtempSync, readFileSync, rmSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import path from 'node:path';
import { fileURLToPath } from 'node:url';

const tools = path.join(path.dirname(fileURLToPath(import.meta.url)), '..');
const standInLint = `import { execFileSync } from 'node:child_process';
import { appendFileSync } from 'node:fs';
appendFileSync('lint-asked.txt', process.argv.slice(2).join(' ') + '\\n');
const staged = execFileSync('git', ['diff', '--cached', '--unified=0'], { encoding: 'utf8' });
if (/^\\+.*\\/\\//m.test(staged)) { console.error('error: a comment'); process.exit(1); }
console.log('no errors');
`;

function clone() {
  const dir = mkdtempSync(path.join(tmpdir(), 'hook-'));
  for (const f of ['work/lint-install.mjs', 'lib/machine.mjs', 'telemetry/install.mjs']) {
    mkdirSync(path.dirname(path.join(dir, 'tools', f)), { recursive: true });
    copyFileSync(path.join(tools, f), path.join(dir, 'tools', f));
  }
  writeFileSync(path.join(dir, 'tools', 'work', 'lint.mjs'), standInLint);
  writeFileSync(path.join(dir, '.gitignore'), 'lint-asked.txt\n');
  const git = (cwd, ...a) => spawnSync('git', ['-C', cwd, ...a], { encoding: 'utf8' });
  git(dir, 'init', '-q');
  git(dir, 'config', 'user.email', 'a@b.c');
  git(dir, 'config', 'user.name', 'a');
  git(dir, 'config', 'commit.gpgsign', 'false');
  git(dir, 'add', '-A');
  git(dir, 'commit', '-q', '--no-verify', '-m', 'base');
  return { dir, git, done: () => rmSync(dir, { recursive: true, force: true }) };
}

const commitIn = (c, cwd, file, text) => {
  writeFileSync(path.join(cwd, file), text);
  c.git(cwd, 'add', file);
  return c.git(cwd, 'commit', '-q', '-m', `add ${file}`);
};

test('once installed, a commit the lint refuses is not made, one it passes is, and the lint is asked about what is staged', { skip: process.platform === 'win32' && 'the hook is a shell script' }, () => {
  const c = clone();
  try {
    const before = commitIn(c, c.dir, 'A.cs', 'class A { } // before the hook\n');
    assert.equal(before.status, 0, 'no hook yet: nothing stops it');
    const installed = spawnSync(process.execPath, [path.join(c.dir, 'tools', 'work', 'lint-install.mjs'), 'test-machine'], { encoding: 'utf8' });
    assert.equal(installed.status, 0, installed.stderr);
    assert.match(installed.stdout, /installed: .*pre-commit[\s\S]*installed: .*prepare-commit-msg/);
    const refused = commitIn(c, c.dir, 'B.cs', 'class B { } // a comment\n');
    assert.notEqual(refused.status, 0);
    assert.match(refused.stderr, /error: a comment/);
    assert.equal(c.git(c.dir, 'log', '--format=%s').stdout.split('\n')[0], 'add A.cs', 'the refused commit was not made');
    c.git(c.dir, 'reset', '-q', 'HEAD', 'B.cs');
    const taken = commitIn(c, c.dir, 'C.cs', 'class C { }\n');
    assert.equal(taken.status, 0, taken.stderr);
    assert.equal(c.git(c.dir, 'log', '--format=%s').stdout.split('\n')[0], 'add C.cs');
    assert.deepEqual(readFileSync(path.join(c.dir, 'lint-asked.txt'), 'utf8').trim().split('\n'), ['--staged', '--staged']);
  } finally { c.done(); }
});

test("the hook holds in the clone's working copies, and a lint that falls over refuses the commit", { skip: process.platform === 'win32' && 'the hook is a shell script' }, () => {
  const c = clone();
  const copy = `${c.dir}-copy`;
  try {
    spawnSync(process.execPath, [path.join(c.dir, 'tools', 'work', 'lint-install.mjs')], { encoding: 'utf8' });
    assert.equal(c.git(c.dir, 'worktree', 'add', '-q', copy).status, 0);
    const refused = commitIn(c, copy, 'D.cs', 'class D { } // a comment\n');
    assert.notEqual(refused.status, 0, 'a working copy shares the clone\'s hooks');
    c.git(copy, 'reset', '-q', 'HEAD', 'D.cs');
    writeFileSync(path.join(copy, 'tools', 'work', 'lint.mjs'), "throw new Error('the lint fell over');\n");
    const crashed = commitIn(c, copy, 'E.cs', 'class E { }\n');
    assert.notEqual(crashed.status, 0, 'a lint that cannot run is no pass');
  } finally { c.git(c.dir, 'worktree', 'remove', '--force', copy); rmSync(copy, { recursive: true, force: true }); c.done(); }
});
