import { test } from 'node:test';
import assert from 'node:assert/strict';
import { existsSync, readFileSync } from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import { caught, failedTests, parseFaults, planted, report } from './faults.mjs';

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
