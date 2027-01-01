// The slow checks' plan and page (tools/lib/slowrun.mjs): no test is lost when a class is cut into parts, a changed file makes a class run anew, the likeliest to fail goes first, and the page says what is red.
import test from 'node:test';
import assert from 'node:assert/strict';
import { readFileSync, readdirSync } from 'node:fs';
import { hasher } from './longpass.mjs';
import { inOrder, lasting, nextFor, pageOf, partsOf, readTimes, redOf, timesFile, toRun, week, whereOf, workByGroup, writeTimes } from './slowrun.mjs';

const timed = (wall, methods, more = {}) => ({ wall, work: wall, found: 0, together: false, why: '', methods: new Map(Object.entries(methods)), ...more });
const day = 24 * 3600 * 1000;

test('the kept times are read as they are written, the hand-written words with them', () => {
  const times = new Map([['ATests', timed(300, { One: 200, Two: 90 }, { found: 2 })], ['BTests', timed(40, {}, { together: true, why: 'it times itself' })]]);
  const back = readTimes(writeTimes('# head', times));
  assert.deepEqual(back, times);
});

test('a class cut into parts runs each of its tests once, one nobody knows of too', () => {
  const parts = partsOf({ c: 'ATests', p: 'p' }, timed(600, { One: 300, Two: 200, Three: 90 }), 240);
  assert.equal(parts.length, 3);
  for (const m of ['One', 'Two', 'Three', 'NewToday']) {
    const runs = parts.filter((x) => (x.only ? x.only.includes(m) : !x.but.includes(m)));
    assert.equal(runs.length, 1, m);
  }
  assert.match(whereOf(parts.at(-1)), /^cat == Long && class == ATests && !\(method == /);
  assert.equal(whereOf(partsOf({ c: 'BTests', p: 'p' }, undefined, 240)[0]), 'cat == Long && class == BTests');
});

test('a class whose tests must stay together, or that is short, is not cut', () => {
  assert.equal(partsOf({ c: 'ATests' }, timed(600, { One: 300, Two: 300 }, { together: true }), 240).length, 1);
  assert.equal(partsOf({ c: 'ATests' }, timed(200, { One: 100, Two: 100 }), 240).length, 1);
});

test('what was red goes first, then what has found faults for its time, then the longest', () => {
  const part = (c, seconds) => ({ c, seconds, cores: 1 });
  const known = { red: { red: true }, finder: { found: 5 }, rare: { found: 1 } };
  const order = inOrder([part('short', 10), part('long', 900), part('rare', 600), part('finder', 60), part('red', 700)], (c) => known[c] ?? {});
  assert.deepEqual(order.map((x) => x.c), ['red', 'finder', 'rare', 'long', 'short']);
});

test('a part that fills the cores by itself waits until they are free, and small ones go by it', () => {
  const big = { c: 'big', cores: 4, seconds: 10 }, small = { c: 'small', cores: 1, seconds: 10 };
  assert.equal(nextFor([big, small], [small], 4), small);
  assert.equal(nextFor([big], [small], 4), null);
  assert.equal(nextFor([big], [], 2), big);
  assert.equal(lasting([big, small, small, small, small], 4), 20);
});

test('what passed is not run again until what it ran has moved, or a week is over', () => {
  const now = Date.now();
  const record = { classes: { ATests: { hash: 'was', at: new Date(now - day).toISOString() } } };
  const asked = (more = {}) => toRun({ classes: [{ c: 'ATests', hash: 'is' }], picked: new Map([['ATests', 'reads Sea.cs']]), record, moved: () => null, now, ...more });
  assert.deepEqual([asked().run.length, asked().skipped.length], [0, 1]);
  assert.equal(asked({ moved: () => 'runs Sea.cs' }).run[0].why, 'runs Sea.cs');
  assert.equal(asked({ classes: [{ c: 'ATests', hash: 'was' }], moved: () => 'never asked' }).run.length, 0);
  assert.equal(asked({ fresh: true }).run.length, 1);
  assert.equal(asked({ now: now + week }).due.length, 1);
  assert.equal(asked({ now: now + week, weekly: true }).run.length, 1);
  assert.equal(asked({ weekly: true }).run.length, 0);
});

test('one that was red runs though nothing moved; one that never passed here runs when it reads the change, else it is named', () => {
  const x = { c: 'ATests', hash: '1' };
  const asked = (more) => toRun({ classes: [x], picked: new Map(), record: { classes: {} }, moved: () => null, ...more });
  assert.deepEqual([asked().run.length, asked().due.length], [0, 1]);
  assert.equal(asked({ picked: new Map([['ATests', 'reads Sea.cs']]) }).run.length, 1);
  assert.equal(asked({ all: true }).run.length, 1);
  assert.equal(asked({ record: { classes: {}, red: { ATests: 'then' } } }).run.length, 1);
});

test('the page names each red test with what it said and how to run it, and one that did not finish', () => {
  const trx = '<UnitTestResult testId="1" testName="Rolls(&quot;a&quot;)" outcome="Failed" duration="00:00:01"><Output><ErrorInfo><Message>Expected: 1&#xD;\nBut was: 2</Message></ErrorInfo></Output></UnitTestResult><UnitTestResult testId="2" testName="Fine" outcome="Passed" duration="00:00:01" />';
  const tests = redOf(trx);
  assert.deepEqual(tests.map((t) => t.test), ['Rolls("a")']);
  const page = pageOf({ red: [{ c: 'ATests', tests, why: 'reads Sea.cs', command: 'dotnet test A' }, { c: 'BTests', tests: [], said: 'Stopped after 20 min', command: 'dotnet test B' }], green: [{}], left: [], skipped: [], due: [], took: 60, commit: 'abc' });
  for (const s of ['1 test is red, and 1 did not finish', 'Rolls("a")', 'But was: 2', 'reads Sea.cs', 'dotnet test A', 'BTests did not finish']) assert.ok(page.includes(s), s);
  assert.ok(pageOf({ red: [], green: [{}], left: [], skipped: [], due: [], took: 60, commit: 'abc' }).includes('Nothing is red'));
});

test('the work of a group of processes is summed, as Linux and as the Mac write it', () => {
  assert.deepEqual([...workByGroup('  12 00:01:05\n  12 00:00:05\n  13 1-00:00:01\n  14   2:03.50\n')], [[12, 70], [13, 86401], [14, 123.5]]);
});

test('every test the kept times name is there, so no part asks for an old name and runs nothing', () => {
  const core = new URL('../../core/', import.meta.url);
  const text = readdirSync(core, { recursive: true }).filter((f) => /^Tests[^\\/]*[\\/](?!bin|obj).*\.cs$/.test(f)).map((f) => readFileSync(new URL(f.replaceAll('\\', '/'), core), 'utf8')).join('\n');
  const there = new Set([...text.matchAll(/public (?:static |async |override )*[\w<>.]+ (\w+)\(|SetName\(\$?"(\w+)/g)].map((m) => m[1] ?? m[2]));
  const times = readTimes(readFileSync(new URL(`../../${timesFile}`, import.meta.url), 'utf8'));
  assert.ok(times.size > 10);
  assert.deepEqual([...times].flatMap(([c, t]) => [...t.methods.keys()].filter((m) => !there.has(m)).map((m) => `${c}.${m}`)), []);
});
