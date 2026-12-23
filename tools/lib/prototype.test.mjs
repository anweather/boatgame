// Prototype mode's plain pieces (#1542): the mode by branch, the split of findings, the owed file's rules and the rounds' times.
import { test } from 'node:test';
import assert from 'node:assert/strict';
import { isPrototypeLine, modeFor, branchOf, readKnown, knownText, split, readOwed, owedFindings, offByDefault, owedSummary, readRounds, roundTimes, readSteps, roundParts, stepTotals, checksCount, median } from './prototype.mjs';

test('a look branch is a prototype line and the lint takes prototype mode there by itself', () => {
  assert.ok(isPrototypeLine('look/sky-rounds'));
  assert.ok(isPrototypeLine('origin/look/1518-fluffier'));
  assert.ok(!isPrototypeLine('feature/T1-look'));
  assert.equal(modeFor('look/sky-rounds').mode, 'prototype');
  assert.equal(modeFor('chore/1542-prototype-mode').mode, 'full');
  assert.equal(modeFor('look/sky-rounds', ['--full']).mode, 'full');
  assert.equal(modeFor('develop', ['--prototype']).mode, 'prototype');
  assert.equal(modeFor('look/x', [], 'try/').mode, 'full');
  assert.equal(modeFor('try/x', [], 'try/').mode, 'prototype');
});

test("the branch is a pull request's head on GitHub, else HEAD's name", () => {
  assert.equal(branchOf({ GITHUB_HEAD_REF: 'look/x' }, 'HEAD'), 'look/x');
  assert.equal(branchOf({}, 'look/y'), 'look/y');
  assert.equal(branchOf({ GITHUB_REF_NAME: 'develop' }, 'HEAD'), 'develop');
});

const f = (rule, path, n = 1) => Array.from({ length: n }, (_, i) => ({ rule, key: `${rule} ${path}`, path, line: i + 1, said: `${path}:${i + 1}: ${rule}` }));

test('full mode: a known finding warns, a new or grown one fails; prototype mode: all warn', () => {
  const known = readKnown('# head\nreader-copy a.cs 2\nshader-line s.hlsl 1\ngone x.cs 3\n');
  const found = [...f('reader-copy', 'a.cs', 2), ...f('shader-line', 's.hlsl', 2), ...f('switch-test', 'b.cs')];
  const full = split(found, known, 'full');
  assert.equal(full.warnings.length, 2);
  assert.equal(full.errors.length, 3);
  assert.match(full.errors.find((e) => e.path === 's.hlsl').said, /2 here, 1 known/);
  assert.match(full.errors.find((e) => e.path === 'b.cs').said, /new/);
  assert.ok(full.fewer.some((x) => /gone x\.cs: gone/.test(x)));
  const proto = split(found, known, 'prototype');
  assert.equal(proto.errors.length, 0);
  assert.equal(proto.warnings.length, 5);
});

test('the known list is written as counts by key and read back', () => {
  const text = knownText([...f('reader-copy', 'a.cs', 3), ...f('include-size', 'k.hlsl')], '# head\n');
  assert.equal(text, '# head\ninclude-size k.hlsl 1\nreader-copy a.cs 3\n');
  assert.deepEqual([...readKnown(text)], [['include-size k.hlsl', 1], ['reader-copy a.cs', 3]]);
  assert.deepEqual([...readKnown('-sky-flat   # why\n-x\n')], [['-sky-flat', 1], ['-x', 1]]);
});

const table = [
  { name: '-cloud-fluff', byDefault: 'off: smooth (a number after it)', issue: '#1518' },
  { name: '-cloud-gold', byDefault: 'off', issue: '#1526' },
  { name: '-bench', byDefault: 'off', issue: '' },
  { name: '-bench-memory', byDefault: 'off', issue: '#1277' },
];
const owedText = '# a comment\n-cloud-fluff  #1518  #1541  2026-12-21\n-cloud-gold #1526 #1541 2026-12-22\n';

test('the owed file is read a line a prototype', () => {
  const o = readOwed(owedText + 'nonsense here\n');
  assert.equal(o.rows.length, 2);
  assert.deepEqual(o.rows[0], { name: '-cloud-fluff', experiment: '#1518', tidy: '#1541', began: '2026-12-21', line: 2 });
  assert.equal(o.problems.length, 1);
});

test('every switch with an experiment has a line, unless listed as no prototype', () => {
  const ok = owedFindings({ owed: readOwed(owedText), switches: table, notPrototypes: new Set(['-bench-memory']) });
  assert.deepEqual(ok.errors, []);
  assert.equal(ok.owed, 2);
  const missing = owedFindings({ owed: readOwed('-cloud-fluff #1518 #1541 2026-12-21\n'), switches: table, notPrototypes: new Set(['-bench-memory']) });
  assert.equal(missing.errors.length, 1);
  assert.match(missing.errors[0], /-cloud-gold is registered with the experiment #1526 and has no line/);
});

test('an owed switch may not go on by default, lose its switch or change its experiment', () => {
  const on = owedFindings({ owed: readOwed(owedText), switches: table.map((s) => (s.name === '-cloud-gold' ? { ...s, byDefault: 'on: golden' } : s)), notPrototypes: new Set(['-bench-memory']) });
  assert.match(on.errors.join('\n'), /-cloud-gold is owed its tidy-up \(#1541\) and is not off by default/);
  const lost = owedFindings({ owed: readOwed(owedText), switches: table.filter((s) => s.name !== '-cloud-fluff'), notPrototypes: new Set(['-bench-memory']) });
  assert.match(lost.errors.join('\n'), /-cloud-fluff is owed its tidy-up \(#1541\) and is not in the switch table/);
  const moved = owedFindings({ owed: readOwed('-cloud-fluff #1519 #1541 2026-12-21\n-cloud-gold #1526 #1526 2026-12-22\n'), switches: table, notPrototypes: new Set(['-bench-memory']) });
  assert.match(moved.errors.join('\n'), /experiment is #1519 here and "#1518"/);
  assert.match(moved.errors.join('\n'), /tidy-up issue is its experiment's/);
  const both = owedFindings({ owed: readOwed(owedText), switches: table, notPrototypes: new Set(['-bench-memory', '-cloud-gold', '-gone']) });
  assert.match(both.errors.join('\n'), /both owed and listed as no prototype/);
  assert.match(both.notes.join('\n'), /-gone: listed as no prototype and gone/);
  assert.ok(offByDefault('unset: none'));
  assert.ok(!offByDefault('1'));
});

test('the daily line counts what is owed and how old the oldest is', () => {
  assert.equal(owedSummary(readOwed(owedText).rows, '2026-12-24'), 'prototypes owed: 2, off by default; oldest -cloud-fluff began 2026-12-21 (3 days); tidy-up issues #1541');
  assert.equal(owedSummary([], '2026-12-24'), 'prototypes owed: none');
});

const t0 = Date.parse('2026-12-22T10:00:00Z');
const at = (min) => t0 + min * 60000;
const commits = (mins) => mins.map((m, i) => ({ subject: `#1518 round ${i + 1}: try`, at: at(m), commit: `c${i}` }));

test("a round's minutes are since the one before; a round over 30 and a doubled median are flagged", () => {
  const rounds = readRounds([...commits([0, 10, 18, 30, 40, 50]), { subject: 'merge develop', at: at(5) }]);
  assert.equal(rounds.length, 6);
  const t = roundTimes(rounds);
  assert.deepEqual(t.rows.map((r) => r.minutes), [null, 10, 8, 12, 10, 10]);
  assert.equal(t.median, 10);
  assert.deepEqual(t.flags, []);
  const slow = roundTimes(readRounds(commits([0, 10, 20, 30, 40, 50, 95, 140, 185, 230, 275, 320, 365])));
  assert.ok(slow.flags.some((x) => /round 7 \(#1518\) took 45\.0 minutes, over 30/.test(x)));
  assert.ok(slow.flags.some((x) => /median round \(45\.0 min\) is 4\.5 times the first 5 rounds' \(10\.0 min\)/.test(x)));
  assert.equal(median([3, 1, 2, 10]), 2.5);
});

test('the step log splits each round into build, measure and learn', () => {
  const iso = (m) => new Date(at(m)).toISOString();
  const log = [
    `${iso(2)}\tcompile.mjs\tbuild\t90.0\tlook/x\tabc`,
    `${iso(4)}\tviews.mjs\tmeasure\t60.0\tlook/x\tabc`,
    `${iso(6)}\tgolden.mjs\tcheck\t30.0\tlook/x\tabc`,
    'not a line',
  ].join('\n');
  const steps = readSteps(log);
  assert.equal(steps.length, 3);
  const parts = roundParts(readRounds(commits([0, 10])), steps);
  assert.deepEqual(parts, [{ round: 2, issue: 1518, total: 600, build: 90, measure: 90, learn: 240, steps: 3 }]);
  const totals = stepTotals(steps, (s) => s.part);
  assert.deepEqual(totals.map((r) => [r.key, r.seconds]), [['build', 90], ['measure', 60], ['check', 30]]);
});

test("the merge's checks counted: how many need the engine, with their seconds from the log", () => {
  const steps = readSteps(`2026-12-22T10:00:00.000Z\tmerge:lint\tcheck\t6.0\tdevelop\ta\n2026-12-22T11:00:00.000Z\tmerge:lint\tcheck\t8.0\tdevelop\tb\n`);
  const c = checksCount([{ name: 'lint', tool: 'merge:lint' }, { name: 'tests', tool: 'merge:tests', needsEngine: true }], steps);
  assert.equal(c.total, 2);
  assert.equal(c.engine, 1);
  assert.equal(c.plain, 1);
  assert.equal(c.rows[0].seconds, 7);
  assert.equal(c.rows[1].seconds, null);
});
