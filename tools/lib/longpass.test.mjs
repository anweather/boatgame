// The long tests' pass record (T128): a class whose inputs' hash passed is skipped, a one-line change runs only the classes that read the changed file, and a run's results are recorded from its trx files.
import { test } from 'node:test';
import assert from 'node:assert/strict';
import { load } from '../check/picked.mjs';
import { layout } from './testprojects.mjs';
import { longClasses, hashed, inputsOf, pending, readTrx, settle, slowest, timesOf, withTrx } from './longpass.mjs';

const ctx = load();
const L = layout(ctx);
const classes = longClasses(ctx, L);
const allPassed = (xs) => new Map(xs.map((x) => [x.c, { passed: 1, failed: 0, skipped: 0 }]));
const boats = 'unity/Assets/Boat/Scripts/Boats/Oars.cs';

test('every long class has a hash, the same twice', () => {
  const a = hashed(classes, ctx, L, ctx.read, 'v');
  const b = hashed(classes, ctx, L, ctx.read, 'v');
  assert.ok(classes.length > 40);
  assert.deepEqual(a.map((x) => x.hash), b.map((x) => x.hash));
  assert.notEqual(hashed(classes, ctx, L, ctx.read, 'another dotnet')[0].hash, a[0].hash);
});

test('a second round on an unchanged tree runs no long class', () => {
  const now = hashed(classes, ctx, L, ctx.read, 'v');
  const record = { classes: {} };
  settle(record, now, allPassed(now), true, '2026-11-30T00:00:00Z');
  const { run, skipped } = pending(now, record);
  assert.equal(run.length, 0);
  assert.equal(skipped.length, now.length);
  assert.equal(pending(now, record, true).run.length, now.length, '--fresh runs them all');
});

test('a one-line change in a boats file runs only the classes that read it', () => {
  const before = hashed(classes, ctx, L, ctx.read, 'v');
  const record = { classes: {} };
  settle(record, before, allPassed(before), true);
  const changed = (f) => (f === boats ? ctx.read(f) + '\n' : ctx.read(f));
  const { run, skipped } = pending(hashed(classes, ctx, L, changed, 'v'), record);
  const reading = classes.filter((x) => inputsOf(x, ctx, L).includes(boats)).map((x) => x.c);
  assert.deepEqual(run.map((x) => x.c), reading);
  assert.ok(run.some((x) => x.c === 'ShipOarsTests'));
  for (const c of ['CityPlanTests', 'StormTests', 'FogTests', 'ViewsTests']) assert.ok(skipped.some((x) => x.c === c), `${c} does not read the oars`);
  console.log(`a line added to ${boats}: ${run.length} of ${classes.length} long classes run, ${skipped.length} skipped`);
});

test('a failed class is not kept, nor one with no result, from a clean run or not (#1659)', () => {
  const xs = [{ c: 'A', p: 'p', hash: '1' }, { c: 'B', p: 'p', hash: '2' }, { c: 'C', p: 'p', hash: '3' }];
  const record = { classes: { B: { hash: '0' } } };
  const said = settle(record, xs, new Map([['A', { passed: 3, failed: 0, skipped: 1 }], ['B', { passed: 1, failed: 1, skipped: 0 }]]), false);
  assert.deepEqual(said, { passed: ['A'], failed: ['B'], unknown: ['C'], empty: [] });
  assert.deepEqual(Object.keys(record.classes), ['A']);
  assert.equal(record.classes.A.tests, 4);
  assert.deepEqual(settle(record, xs.slice(2), new Map(), true).empty, ['C']);
  assert.equal(record.classes.C, undefined);
});

test('a trx is read by class', () => {
  const trx = `<TestRun><Results>
<UnitTestResult executionId="e1" testId="t1" testName="One" outcome="Passed" />
<UnitTestResult executionId="e2" testId="t2" testName="Two" outcome="Failed" />
<UnitTestResult executionId="e3" testId="t3" testName="Three" outcome="NotExecuted" />
</Results><TestDefinitions>
<UnitTest name="One" storage="x.dll" id="t1"><Execution id="e1" /><TestMethod codeBase="x.dll" className="ShipOarsTests" name="One" /></UnitTest>
<UnitTest name="Two" storage="x.dll" id="t2"><Execution id="e2" /><TestMethod codeBase="x.dll" className="Boat.StormTests" name="Two" /></UnitTest>
<UnitTest name="Three" storage="x.dll" id="t3"><Execution id="e3" /><TestMethod codeBase="x.dll" className="ShipOarsTests" name="Three" /></UnitTest>
</TestDefinitions></TestRun>`;
  const r = readTrx(trx);
  assert.deepEqual(r.get('ShipOarsTests'), { passed: 1, failed: 0, skipped: 1 });
  assert.deepEqual(r.get('StormTests'), { passed: 0, failed: 1, skipped: 0 });
});

test('the trx logger goes before the filter', () => {
  assert.deepEqual(withTrx(['test', 'core', '--', 'NUnit.Where=x'], 'd'), ['test', 'core', '--logger', 'trx', '--results-directory', 'd', '--', 'NUnit.Where=x']);
  assert.deepEqual(withTrx(['test', 'core', '--settings', 's'], 'd'), ['test', 'core', '--settings', 's', '--logger', 'trx', '--results-directory', 'd']);
});

test('a trx gives each test its seconds, and the slowest come first (T122)', () => {
  const trx = `<TestRun><Results>
<UnitTestResult executionId="e1" testId="t1" testName="One" duration="00:01:02.5000000" outcome="Passed" />
<UnitTestResult executionId="e2" testId="t2" testName="Two(3)" duration="00:00:04.0000000" outcome="Failed" />
<UnitTestResult executionId="e3" testId="t3" testName="Three" outcome="NotExecuted" />
</Results><TestDefinitions>
<UnitTest name="One" storage="x.dll" id="t1"><Execution id="e1" /><TestMethod codeBase="x.dll" className="ShipOarsTests" name="One" /></UnitTest>
<UnitTest name="Two(3)" storage="x.dll" id="t2"><Execution id="e2" /><TestMethod codeBase="x.dll" className="Boat.StormTests" name="Two" /></UnitTest>
<UnitTest name="Three" storage="x.dll" id="t3"><Execution id="e3" /><TestMethod codeBase="x.dll" className="ShipOarsTests" name="Three" /></UnitTest>
</TestDefinitions></TestRun>`;
  const t = timesOf(trx);
  assert.deepEqual(t, [{ test: 'ShipOarsTests.One', seconds: 62.5, outcome: 'Passed' }, { test: 'StormTests.Two(3)', seconds: 4, outcome: 'Failed' }]);
  assert.deepEqual(slowest([t, [{ test: 'X.Y', seconds: 9, outcome: 'Passed' }]], 2).map((x) => x.test), ['ShipOarsTests.One', 'X.Y']);
});
