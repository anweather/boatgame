import { test } from 'node:test';
import assert from 'node:assert/strict';
import { chmodSync, existsSync, mkdtempSync, readFileSync, rmSync, writeFileSync } from 'node:fs';
import { spawnSync } from 'node:child_process';
import { tmpdir } from 'node:os';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import { caught, failedTests, fitsIn, parseFaults, planted, report } from './faults.mjs';

const here = path.dirname(fileURLToPath(import.meta.url));
const root = path.join(here, '..', '..');

test('a fault is a file, a text and the text planted in its place', () => {
  const f = parseFaults('# why\n\na/B.cs | X = 6; | X = 5;\n');
  assert.deepEqual(f, [{ file: 'a/B.cs', from: 'X = 6;', to: 'X = 5;', name: 'B: X = 6; -> X = 5;' }]);
  assert.throws(() => parseFaults('a/B.cs | X = 6;'), /line 1/);
  assert.throws(() => parseFaults('a/B.cs | X | X'), /the text itself/);
});

test('a fault is planted only where its text is found exactly once', () => {
  const f = { file: 'B.cs', from: 'X = 6;', to: 'X = 5;' };
  assert.equal(planted('a; X = 6; b;', f), 'a; X = 5; b;');
  assert.throws(() => planted('a;', f), /not there/);
  assert.throws(() => planted('X = 6; X = 6;', f), /more than once/);
});

test('the failed tests are read from a run\'s results by class and method, and only those that passed before catch it', () => {
  const trx = `<TestRun><Results>
<UnitTestResult testId="1" testName="A" outcome="Passed" />
<UnitTestResult testId="2" testName="B" outcome="Failed" />
<UnitTestResult testId="3" testName="C" outcome="Failed" />
</Results><TestDefinitions>
<UnitTest name="A" id="1"><TestMethod codeBase="x.dll" className="HutTests, Tests.Land" name="A" /></UnitTest>
<UnitTest name="B" id="2"><TestMethod codeBase="x.dll" className="HutTests" name="B" /></UnitTest>
<UnitTest name="C" id="3"><TestMethod codeBase="x.dll" className="Deep.Space.OtherTests" name="C" /></UnitTest>
</TestDefinitions></TestRun>`;
  const failed = failedTests(trx);
  assert.deepEqual([...failed].sort(), ['HutTests.B', 'OtherTests.C']);
  assert.deepEqual(caught(failed, new Set(['OtherTests.C'])), ['HutTests.B']);
});

test('the report names a fault no test caught', () => {
  const f = parseFaults('a/B.cs | X = 6; | X = 5;\na/C.cs | Y = 1; | Y = 2;');
  const text = report([{ fault: f[0], projects: 'Tests.Boats', caught: ['HutTests.B'] }, { fault: f[1], projects: 'Tests.Land', caught: [] }]);
  assert.match(text, /\| `B: X = 6; -> X = 5;` \| Tests.Boats \| HutTests.B \|/);
  assert.match(text, /\| `C: Y = 1; -> Y = 2;` \| Tests.Land \| \*\*none\*\* \|/);
  assert.match(text, /1 of 2 faults not caught/);
});

test('every listed fault can be planted in the code as it is', () => {
  const faults = parseFaults(readFileSync(path.join(here, 'faults.txt'), 'utf8'));
  assert.ok(faults.length >= 8);
  for (const f of faults) {
    const file = path.join(root, f.file);
    assert.ok(existsSync(file), f.file);
    assert.doesNotThrow(() => planted(readFileSync(file, 'utf8'), f), f.name);
  }
});

test('a fault is planted only when the longest run so far still fits in the time given', () => {
  assert.ok(fitsIn(40, 30, 10));
  assert.ok(!fitsIn(40, 31, 10));
  assert.ok(fitsIn(Infinity, 1000, 1000));
});

test('out of time it stops itself, says how far it got, and leaves every file as it was', { skip: process.platform === 'win32' }, () => {
  const dir = mkdtempSync(path.join(tmpdir(), 'faults-in-time-'));
  try {
    const dotnet = path.join(dir, 'dotnet');
    writeFileSync(dotnet, '#!/bin/sh\nsleep 0.6\n');
    chmodSync(dotnet, 0o755);
    const list = path.join(root, 'tools', 'check', 'faults.txt'), faults = parseFaults(readFileSync(list, 'utf8'));
    const texts = () => faults.map((f) => readFileSync(path.join(root, f.file), 'utf8'));
    const before = texts();
    const r = spawnSync(process.execPath, [path.join(root, 'tools', 'check', 'faults.mjs'), '--minutes', '0.015'], { encoding: 'utf8', timeout: 300000, env: { ...process.env, DOTNET: dotnet } });
    assert.equal(r.status, 1, r.stderr);
    assert.match(r.stdout, /^not planted for want of time: .* \[0 of \d+\]\n\(stopped after 0\.015 min\)$/m);
    assert.deepEqual(texts(), before);
  } finally { rmSync(dir, { recursive: true, force: true }); }
});
