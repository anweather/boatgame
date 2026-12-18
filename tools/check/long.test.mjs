// check/long.mjs run whole in a throwaway clone with a stand-in dotnet (T180): --check fails until --run passed the named long tests on this very commit, a dirty tree or a failed or uncounted run records no pass, and a change naming no long test asks for none.
import { test } from 'node:test';
import assert from 'node:assert/strict';
import { spawnSync } from 'node:child_process';
import { chmodSync, cpSync, existsSync, mkdirSync, mkdtempSync, readFileSync, rmSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import path from 'node:path';
import { fileURLToPath } from 'node:url';

const tools = path.join(path.dirname(fileURLToPath(import.meta.url)), '..');

const props = `<Project>
  <BoatTest Include="$(Game)Sky/Tests/FogTests.cs" Project="sky" />
  <BoatTest Include="$(MSBuildThisFileDirectory)Tests.Boats/MastTests.cs" Project="boats" />
</Project>
`;
const fogTests = 'using NUnit.Framework;\n[Category("Long")]\npublic class FogTests { [Test] public void Lasts() { Fog.At(); } }\n';
const mastTests = 'using NUnit.Framework;\npublic class MastTests { [Test, Category("Long")] public void Snaps() { BoatRig.Mast(); } }\n';

function clone() {
  const dir = mkdtempSync(path.join(tmpdir(), 'long-'));
  cpSync(tools, path.join(dir, 'tools'), { recursive: true, filter: (f) => !/[\\/](fixtures|node_modules|out)$/.test(f) });
  const write = (f, text) => { mkdirSync(path.dirname(path.join(dir, f)), { recursive: true }); writeFileSync(path.join(dir, f), text); };
  write('core/Tests.props', props);
  write('unity/Assets/Boat/Scripts/Sky/Fog.cs', 'public class Fog { }\n');
  write('unity/Assets/Boat/Scripts/Sky/Tests/FogTests.cs', fogTests);
  write('core/Tests.Boats/MastTests.cs', mastTests);
  write('.gitignore', '.cache/\n');
  const git = (...a) => {
    const r = spawnSync('git', ['-C', dir, ...a], { encoding: 'utf8' });
    assert.equal(r.status, 0, `git ${a.join(' ')}: ${r.stderr}`);
    return r.stdout.trim();
  };
  git('init', '-q', '-b', 'develop');
  git('config', 'user.email', 'a@b.c');
  git('config', 'user.name', 'a');
  git('config', 'commit.gpgsign', 'false');
  git('add', '-A');
  git('commit', '-q', '-m', 'base');
  const base = git('rev-parse', 'HEAD');
  return { dir, git, write, base };
}

function standInDotnet(dir, { code = 0, said }) {
  const f = path.join(dir, 'dotnet-stand-in.sh');
  writeFileSync(f, `#!/bin/sh\necho "$@" >> "${path.join(dir, 'dotnet-asked.txt')}"\ncat <<'EOF'\n${said}\nEOF\nexit ${code}\n`);
  chmodSync(f, 0o755);
  return f;
}

const passed = (n) => `Passed!  - Failed:     0, Passed:     ${n}, Skipped:     0, Total:     ${n}, Duration: 1 s - Tests.Sky.dll (net8.0)`;
const long = (c, args, dotnet) => spawnSync(process.execPath, [path.join(c.dir, 'tools', 'check', 'long.mjs'), c.base, ...args], { cwd: c.dir, encoding: 'utf8', env: { ...process.env, ...(dotnet ? { DOTNET: dotnet } : {}) } });
const record = (c) => JSON.parse(readFileSync(path.join(c.dir, '.cache', 'long-named.json'), 'utf8'));

const posix = process.platform !== 'win32';

test('--check fails before --run, passes once the named long tests passed on this commit, and fails again on the next commit', { skip: !posix && 'a stand-in dotnet is a shell script' }, () => {
  const c = clone();
  try {
    c.write('unity/Assets/Boat/Scripts/Sky/Fog.cs', 'public class Fog { public int thick; }\n');
    c.git('commit', '-qam', 'the fog thicker');
    const before = long(c, ['--check']);
    assert.equal(before.status, 1, before.stdout);
    assert.match(before.stdout, /FogTests \(Tests\.Sky\): names Fog/);
    assert.match(before.stdout, /not passed on [0-9a-f]{9}: FogTests/);
    const run = long(c, ['--run'], standInDotnet(c.dir, { said: passed(3) }));
    assert.equal(run.status, 0, run.stdout + run.stderr);
    assert.match(run.stdout, /3 long tests ran: 3 passed, 0 failed/);
    assert.match(readFileSync(path.join(c.dir, 'dotnet-asked.txt'), 'utf8'), /test core\/Tests\.Sky\/Tests\.Sky\.csproj -- NUnit\.Where=cat == Long && \(class == FogTests\)/);
    assert.deepEqual(record(c)[c.git('rev-parse', 'HEAD')], { FogTests: 'passed' });
    const after = long(c, ['--check']);
    assert.equal(after.status, 0, after.stdout);
    assert.match(after.stdout, /every one passed on/);
    c.write('README.md', 'more\n');
    c.git('add', 'README.md');
    c.git('commit', '-qm', 'a word more');
    const next = long(c, ['--check']);
    assert.equal(next.status, 1, 'a pass is for the commit it ran on, not the branch');
  } finally { rmSync(c.dir, { recursive: true, force: true }); }
});

test('a run on a tree with uncommitted changes records nothing, so --check still fails', { skip: !posix && 'a stand-in dotnet is a shell script' }, () => {
  const c = clone();
  try {
    c.write('unity/Assets/Boat/Scripts/Sky/Fog.cs', 'public class Fog { public int thick; }\n');
    const run = long(c, ['--run'], standInDotnet(c.dir, { said: passed(3) }));
    assert.equal(run.status, 0, run.stdout);
    assert.match(run.stdout, /not recorded: the tree has changes/);
    assert.equal(existsSync(path.join(c.dir, '.cache', 'long-named.json')), false);
    assert.equal(long(c, ['--check']).status, 1);
  } finally { rmSync(c.dir, { recursive: true, force: true }); }
});

test('a failed run, or one that exits 0 with no count of tests, records a failure: --run exits 1 and --check fails', { skip: !posix && 'a stand-in dotnet is a shell script' }, () => {
  for (const [what, stand] of [
    ['failed', { code: 1, said: 'Failed!  - Failed:     1, Passed:     2, Skipped:     0, Total:     3, Duration: 1 s - Tests.Sky.dll (net8.0)' }],
    ['no count', { code: 0, said: 'Build succeeded.' }],
    ['none ran', { code: 0, said: 'Passed!  - Failed:     0, Passed:     0, Skipped:     0, Total:     0, Duration: 1 s - Tests.Sky.dll (net8.0)' }],
  ]) {
    const c = clone();
    try {
      c.write('unity/Assets/Boat/Scripts/Sky/Fog.cs', 'public class Fog { public int thick; }\n');
      c.git('commit', '-qam', 'the fog thicker');
      const run = long(c, ['--run'], standInDotnet(c.dir, stand));
      assert.equal(run.status, 1, `${what}: ${run.stdout}`);
      assert.deepEqual(record(c)[c.git('rev-parse', 'HEAD')], { FogTests: 'failed' }, what);
      assert.equal(long(c, ['--check']).status, 1, what);
    } finally { rmSync(c.dir, { recursive: true, force: true }); }
  }
});

test('a changed long test names itself, a word given names its tests, and a change naming none asks for none', () => {
  const c = clone();
  try {
    const self = long(c, ['--as', 'core/Tests.Boats/MastTests.cs']);
    assert.equal(self.status, 0);
    assert.match(self.stdout, /MastTests \(Tests\.Boats\): changed itself/);
    assert.match(self.stdout, /run: dotnet test core\/Tests\.Boats\/Tests\.Boats\.csproj -- "NUnit\.Where=cat == Long && \(class == MastTests\)"/);
    assert.match(long(c, ['--as', 'docs/x.md', '--words', 'BoatRig']).stdout, /MastTests \(Tests\.Boats\): names BoatRig/);
    const none = long(c, ['--as', 'unity/Assets/Boat/Scripts/Sky/Cloud.cs', '--check']);
    assert.equal(none.status, 0);
    assert.match(none.stdout, /long tests naming the change: none/);
  } finally { rmSync(c.dir, { recursive: true, force: true }); }
});
