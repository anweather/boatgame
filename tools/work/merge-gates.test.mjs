// The curator's merge's own gates (T163), each run as merge.mjs runs it in a throwaway clone with stand-in tools: test-projects fails on a stale tree or a failed run, the lint only on its last words "no errors" with exit 0, the tools' tests only on "# fail 0" with exit 0, the core only with no failed project, test or build error and exit 0.
import { test } from 'node:test';
import assert from 'node:assert/strict';
import { spawnSync } from 'node:child_process';
import { chmodSync, mkdirSync, mkdtempSync, rmSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import path from 'node:path';
import { defaultGates, judgeCore, judgeLint, judgeTests } from './merge.mjs';

const gate = (name) => defaultGates.find((g) => g.name === name);

function clone(files) {
  const dir = mkdtempSync(path.join(tmpdir(), 'gates-'));
  for (const [f, text] of Object.entries(files)) {
    mkdirSync(path.dirname(path.join(dir, f)), { recursive: true });
    writeFileSync(path.join(dir, f), text);
  }
  const git = (...a) => spawnSync('git', ['-C', dir, ...a], { encoding: 'utf8' });
  git('init', '-q');
  git('config', 'user.email', 'a@b.c');
  git('config', 'user.name', 'a');
  git('config', 'commit.gpgsign', 'false');
  git('add', '-A');
  git('commit', '-q', '--no-verify', '-m', 'base');
  return { dir, done: () => rmSync(dir, { recursive: true, force: true }) };
}

test('the test-projects gate fails when --write changes a tracked file or the tool fails, and passes on a fresh tree', () => {
  const props = 'core/GameModules.props';
  for (const [what, body, ok] of [
    ['fresh', "process.argv.includes('--write') || process.exit(9);", true],
    ['stale', `import { writeFileSync } from 'node:fs'; if (process.argv.includes('--write')) writeFileSync('${props}', '<Project>new</Project>\\n');`, false],
    ['failed', "console.error('a test file in no project'); process.exit(1);", false],
  ]) {
    const c = clone({ 'tools/check/test-projects.mjs': body, [props]: '<Project>old</Project>\n' });
    try {
      const r = gate('test-projects').run(c.dir);
      assert.equal(r.ok, ok, `${what}: ${JSON.stringify(r)}`);
      if (what === 'stale') assert.match(r.lines.join('\n'), /changed the tree[\s\S]*GameModules\.props/);
      if (what === 'failed') assert.match(r.lines.join('\n'), /a test file in no project/);
    } finally { c.done(); }
  }
});

test('the lint gate runs the clone\'s own lint and passes only on its last words "no errors" with exit 0', () => {
  for (const [what, body, ok] of [
    ['clean', "console.log('3 warning(s)'); console.log('no errors');", true],
    ['errors', "console.log('no errors in the globals'); console.error('error: a.cs:4: comment: // x'); console.error('1 error(s): new or changed lines'); process.exit(1);", false],
    ['crashed after', "console.log('no errors'); console.log('then it fell over');", false],
    ['exit 1', "console.log('no errors'); process.exit(1);", false],
    ['silent', '', false],
  ]) {
    const c = clone({ 'tools/work/lint.mjs': body });
    try { assert.equal(gate('lint').run(c.dir).ok, ok, what); } finally { c.done(); }
  }
});

test('the lint gate always runs the full lint, whatever the branch (#1542)', () => {
  const c = clone({ 'tools/work/lint.mjs': "if (!process.argv.includes('--full')) { console.error('error: run in prototype mode'); process.exit(1); } console.log('no errors');" });
  try { assert.equal(gate('lint').run(c.dir).ok, true); } finally { c.done(); }
});

test("the merge's checks are counted by whether they need the engine (#1542)", async () => {
  const { checksOf } = await import('./merge.mjs');
  const checks = checksOf();
  assert.deepEqual(checks.map((x) => x.name), ['test-projects', 'lint', 'tools-tests', 'core-tests']);
  assert.ok(checks.every((x) => !x.needsEngine && x.tool === `merge:${x.name}`));
});

function outsideTheRunner(f) {
  const was = process.env.NODE_TEST_CONTEXT;
  delete process.env.NODE_TEST_CONTEXT;
  try { return f(); } finally { if (was !== undefined) process.env.NODE_TEST_CONTEXT = was; }
}

test("the tools' tests gate runs the clone's own tests: a failing one fails it, all passing passes", () => {
  const passing = "import { test } from 'node:test'; test('one', () => {});";
  const failing = "import { test } from 'node:test'; import assert from 'node:assert'; test('two', () => assert.equal(1, 2));";
  const one = ['tools', 'a', 'one.test.mjs'].join('/'), two = ['tools', 'b', 'deep', 'two.test.mjs'].join('/');
  const good = clone({ [one]: passing });
  try { assert.equal(outsideTheRunner(() => gate('tools-tests').run(good.dir)).ok, true); } finally { good.done(); }
  const bad = clone({ [one]: passing, [two]: failing });
  try {
    const r = outsideTheRunner(() => gate('tools-tests').run(bad.dir));
    assert.equal(r.ok, false);
    assert.match(r.lines.join('\n'), /not ok \d+ - two[\s\S]*# fail 1/);
  } finally { bad.done(); }
});

test('the core gate runs dotnet test core and fails on a failed project, a failed test, a build error or a bad exit', { skip: process.platform === 'win32' && 'a stand-in dotnet is a shell script' }, () => {
  const bin = mkdtempSync(path.join(tmpdir(), 'dotnet-'));
  const pathWas = process.env.PATH;
  try {
    for (const [what, said, code, ok] of [
      ['passed', 'Passed!  - Failed:     0, Passed:   120 - Boat.Sea.Tests.dll', 0, true],
      ['a failed project', 'Passed!  - Failed: 0 - A.dll\nFailed!  - Failed:     1, Passed: 9 - B.dll', 1, false],
      ['a build error', 'Sea.cs(3,1): error CS1002: ; expected', 1, false],
      ['a failed test, exit 0', '  Failed Boat.X.Rides [12 ms]', 0, false],
      ['a stopped run', 'Passed!  - Failed:     0, Passed:   120 - Boat.Sea.Tests.dll', 137, false],
    ]) {
      writeFileSync(path.join(bin, 'dotnet'), `#!/bin/sh\n[ "$1 $2" = "test core" ] || { echo "asked $*"; exit 5; }\ncat <<'EOF'\n${said}\nEOF\nexit ${code}\n`);
      chmodSync(path.join(bin, 'dotnet'), 0o755);
      process.env.PATH = `${bin}${path.delimiter}${pathWas}`;
      assert.equal(gate('core-tests').run(bin).ok, ok, what);
    }
  } finally { process.env.PATH = pathWas; rmSync(bin, { recursive: true, force: true }); }
});

test("the judges at their edges: the lint's words must be its last, the tests' fail line must be 0 and the exit 0", () => {
  assert.equal(judgeLint({ code: 0, out: 'no errors\n  \n\n' }).ok, true, 'blank lines after it are not words');
  assert.equal(judgeLint({ code: 0, out: 'no errors at all? 2 error(s)\n' }).ok, false);
  assert.equal(judgeTests({ code: 1, out: '# tests 3\n# fail 0\n# cancelled 1\n' }).ok, false, 'a cancelled test exits 1 with fail 0');
  assert.equal(judgeTests({ code: 0, out: '# fail 01\n' }).ok, false);
  assert.equal(judgeTests({ code: 0, out: '' }).ok, false, 'no summary is no pass');
  assert.equal(judgeCore({ code: 0, out: '[xUnit] [FAIL] Boat.X.Rides\n' }).ok, false);
  assert.deepEqual(judgeCore({ code: 2, out: 'a\nb\n' }), { ok: false, lines: ['a', 'b'] }, 'a bad exit with no failing line says the tail');
});

test('a run that ran no test passes no gate: the tools\' tests ask for "# tests N" over 0, the core for a "Passed!" line with tests in it from every project', () => {
  assert.equal(judgeTests({ code: 0, out: '# tests 0\n# suites 0\n# pass 0\n# fail 0\n' }).ok, false, 'no tools test ran');
  assert.equal(judgeTests({ code: 0, out: '# fail 0\n' }).ok, false, 'no count of tests');
  assert.equal(judgeTests({ code: 0, out: '# tests 3\n# pass 3\n# fail 0\n' }).ok, true);
  assert.equal(judgeCore({ code: 0, out: 'Build succeeded.\n' }).ok, false, 'no project said it passed');
  assert.equal(judgeCore({ code: 0, out: 'No test is available in core/Tests.Sea/bin/Tests.Sea.dll.\n' }).ok, false);
  assert.equal(judgeCore({ code: 0, out: 'Passed!  - Failed:     0, Passed:   120, Skipped:     0, Total:   120 - A.dll\nNo test is available in B.dll.\n' }).ok, false, 'one project ran nothing');
  assert.equal(judgeCore({ code: 0, out: 'Passed!  - Failed:     0, Passed:     0, Skipped:     0, Total:     0 - A.dll\n' }).ok, false, 'a project of no tests');
  assert.equal(judgeCore({ code: 0, out: 'Passed!  - Failed:     0, Passed:   120, Skipped:     0, Total:   120, Duration: 3 s - A.dll\nPassed!  - Failed:     0, Passed:     9 - B.dll\n' }).ok, true);
  const rest = 'No test is available in C:\\b\\core\\Tests\\bin\\Debug\\net8.0\\Boat.Rest.Tests.dll. Make sure that test discoverer & executors are registered\n';
  assert.equal(judgeCore({ code: 0, out: `Passed!  - Failed:     0, Passed:   120, Skipped:     0, Total:   120 - A.dll\n${rest}` }).ok, true, 'the rest project is empty when every test file has its own project');
  assert.equal(judgeCore({ code: 0, out: rest }).ok, false, 'the rest project alone is no test run');
  assert.equal(judgeCore({ code: 0, out: `${rest}No test is available in Boat.Sea.Tests.dll.\nPassed!  - Failed:     0, Passed:     9 - B.dll\n` }).ok, false, 'another project empty still fails');
});
