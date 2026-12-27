// The nightly's stages (#1551): each is given the time and the state its own tool asks for, a night runs every check it is said to, and a tool that refused or was cut off did not run.
import { test } from 'node:test';
import assert from 'node:assert/strict';
import { spawnSync } from 'node:child_process';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import { faultsMinutes, plainMinutes, refusal, stageList, stagesFor, stepNames, whyNotRun } from './nightstages.mjs';
import { secondsFor, ShortestFor } from './netlengths.mjs';
import { readFileSync } from 'node:fs';
import { parseFaults } from '../check/faults.mjs';

const net = path.join(path.dirname(fileURLToPath(import.meta.url)), '..', 'make', 'net.mjs');
const lists = [['a night', stageList({ out: 'out' })], ['after a batch', stageList({ out: 'out', afterBatch: true })]];
const keys = (list) => list.map((s) => s.key);
const LongestGuards = 72;

for (const [name, list] of lists) {
  test(`${name}: the two-player tool itself takes every two-player stage's seconds`, () => {
    const stages = list.filter((s) => s.step === 'net');
    assert.ok(stages.some((s) => s.key === 'net-hands'));
    const both = stages.find((s) => s.key === 'net-hands-everything-new');
    assert.deepEqual(both.args.slice(1), [String(secondsFor('hands')), 'local', 'hands', '--game', '-all-new'], 'the hands are looked at in the game players have too');
    for (const s of stages) {
      const r = spawnSync(process.execPath, [net, ...s.args, '--args'], { encoding: 'utf8', timeout: 30000 });
      assert.equal(r.status, 0, `${s.key}: ${r.stdout}${r.stderr}`);
      assert.ok(Number(s.args[1]) / 60 < s.minutes);
    }
  });

  test(`${name}: the guards are given more than the 72 minutes they take, with a quarter over`, () => {
    assert.ok(list.find((s) => s.key === 'guards').minutes >= LongestGuards * 1.25);
  });

  test(`${name}: a stage that may build has the Editor open, and one that measures the build has it closed`, () => {
    for (const s of list.filter((x) => ['make/build.mjs', 'check/tour.mjs'].includes(x.script))) assert.equal(s.editor, 'open', s.key);
    for (const s of list.filter((x) => ['make/net.mjs', 'measure/bench.mjs'].includes(x.script))) assert.equal(s.editor, 'closed', s.key);
  });

  test(`${name}: the core's plain and long sets, the planted faults and every class of the Editor's tests are in it`, () => {
    const by = Object.fromEntries(list.map((s) => [s.key, s]));
    assert.deepEqual(by.corePlain.args, ['test', 'core']);
    assert.deepEqual(by.core.args, ['--all', '--long', '--run']);
    assert.equal(by.faults.script, 'check/faults.mjs');
    assert.ok(by.editor.args.includes('--all'));
  });

  test(`${name}: the planted faults have time for the plain set once before and once a fault, end themselves before they would be killed, and come after every other core set`, () => {
    const faults = parseFaults(readFileSync(path.join(path.dirname(net), '..', 'check', 'faults.txt'), 'utf8')).length;
    const by = Object.fromEntries(list.map((s) => [s.key, s]));
    const own = Number(by.faults.args[by.faults.args.indexOf('--minutes') + 1]);
    assert.equal(by.corePlain.minutes, plainMinutes);
    assert.equal(own, faultsMinutes(faults));
    assert.equal(own, (faults + 1) * plainMinutes);
    assert.ok(by.faults.minutes > own);
    assert.equal(list.filter((s) => s.step === 'core').at(-1).key, 'faults');
  });

  test(`${name}: every stage has a deadline, a log and a name of its own`, () => {
    assert.equal(new Set(keys(list)).size, list.length);
    for (const s of list) assert.ok(s.minutes > 0 && s.log && s.label, s.key);
  });
}

const withoutUnity = ['corePlain', 'faults', 'core', 'golden'];

for (const [name, list] of lists) test(`${name}: every stage says whether Unity or the game is in it, and only the core's sets and the pictures' comparing have neither`, () => {
  for (const s of list) assert.equal(s.unity, !withoutUnity.includes(s.key), s.key);
});

test("a night's stages with Unity in them all come before the first without, so the graphics lock is let go once, for good", () => {
  const night = lists[0][1], first = night.findIndex((s) => !s.unity);
  assert.ok(first > 0);
  assert.ok(night.slice(first).every((s) => !s.unity));
  assert.equal(night[first - 1].key, 'bench');
});

test('the shortest run of each mode is what the nightly would give it, and never under the everyday run', () => {
  for (const [mode, { seconds }] of Object.entries(ShortestFor)) assert.ok(secondsFor(mode) >= seconds, mode);
  assert.equal(secondsFor('plain'), 60);
});

test("a tool's own refusal is why it did not run", () => {
  for (const text of [
    'net.mjs: a hands run needs at least 160 s, not 120: the joiner takes seven holds',
    'graphics lock: taken at 03:00:00\nno build: node tools/make/build.mjs first',
    'building first\nthe build did not succeed (the Editor busy? build by hand: node tools/make/build.mjs): no tour run',
    'no Editor open on C:/x/unity answered within 300 s (open it with Unity 6000.3.27f1)',
    'the Editor on C:/x/unity did not answer for 120 s',
    '\nspawn dotnet ENOENT',
  ]) assert.ok(whyNotRun({ code: 1, text }), text);
});

test('a check that ran and failed is never "did not run", nor is one that passed', () => {
  assert.equal(whyNotRun({ code: 1, text: 'FAIL the pennant: 14 degrees (at most 10)' }), null);
  assert.equal(whyNotRun({ code: 1, text: 'no build: node tools/make/build.mjs first\n12 passed, 1 failed' }), null);
  assert.equal(whyNotRun({ code: 0, text: 'all passed' }), null);
  assert.equal(refusal('the build of the island ended 3 m short'), null);
});

test('a stage cut off at its deadline did not run, and says whether it was waiting for the lock', () => {
  assert.equal(whyNotRun({ code: 1, text: 'PASS body\n(stopped after 120 min)' }), 'cut short at its deadline of 120 min, before it ended');
  assert.equal(whyNotRun({ code: 1, text: 'graphics lock: waiting for C:/x (views.mjs, pid 4) since 10:00:00\n(stopped after 8 min)' }), 'waited for the graphics lock past its deadline');
});

test('planted faults cut short say so and how far they got, never that a fault was missed', () => {
  const text = 'A: 1 -> 2 (World, 300 s): caught by T.One [1 of 8]\nB: 1 -> 2 (World, 300 s): caught by T.Two [2 of 8]\n';
  assert.equal(whyNotRun({ code: 1, text: `${text}(stopped after 270 min)` }), 'cut short at its deadline of 270 min, before it ended, 2 of 8 done');
  assert.equal(whyNotRun({ code: 1, text: `${text}C: 1 -> 2 (World, 300 s): caught by NONE [3 of 8]` }), null);
});

test('only the red checks run again: the red guards by name, the golden views taken and compared, and a build first on another commit', () => {
  const list = (o) => stageList({ out: 'again', ...o });
  const reds = [{ guard: 'walk', stages: ['guards'] }, { guard: 'tied', stages: ['guards'] }, { stages: ['goldenTake', 'golden'] }];
  const again = stagesFor(reds, list);
  assert.deepEqual(keys(again), ['guards', 'goldenTake', 'golden']);
  assert.deepEqual(again[0].args.slice(-2), ['walk', 'tied']);
  assert.deepEqual(again[0].asked, ['walk', 'tied']);
  assert.deepEqual(keys(stagesFor(reds, list, { rebuild: true })), ['build', 'guards', 'goldenTake', 'golden']);
  assert.deepEqual(keys(stagesFor([{ stages: ['core'] }], list, { rebuild: true })), ['core']);
});

test('the parts --only takes are the stages there are', () => {
  assert.deepEqual(stepNames(false).sort(), ['bench', 'build', 'core', 'editor', 'golden', 'guards', 'net', 'playthrough', 'repeat']);
  assert.deepEqual(stepNames(true).sort(), ['bench', 'build', 'core', 'editor', 'golden', 'guards', 'net', 'tour']);
});
