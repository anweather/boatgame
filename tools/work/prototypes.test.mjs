// What the prototypes owe (#1542): the release's lines and the daily report's line.
import { test } from 'node:test';
import assert from 'node:assert/strict';
import { releaseLines, checksLine, readRows } from './prototypes.mjs';

test('the release prints each owed prototype, off by default', () => {
  assert.deepEqual(releaseLines([{ name: '-cloud-fluff', experiment: '#1518', tidy: '#1541', began: '2026-12-21' }]), [
    'prototypes in this release, off by default (tools/work/prototypes.txt): 1',
    '  -cloud-fluff  experiment #1518, tidy-up #1541, began 2026-12-21',
  ]);
  assert.deepEqual(releaseLines([]), ['prototypes in this release, off by default: none']);
});

test("the daily line counts the merge's checks by whether they need the engine", () => {
  const line = checksLine({ total: 2, engine: 1, plain: 1, rows: [{ name: 'lint', needsEngine: false, seconds: 6.4 }, { name: 'tests', needsEngine: true, seconds: null }] });
  assert.equal(line, 'merge checks: 2, 1 need the engine, 1 run without it; lint 6 s, tests (engine) ? s');
});

test("the game's owed file holds the sky's and the sea's looks with their tidy-up #1541, and every line names its experiment and its tidy-up", () => {
  const rows = readRows();
  assert.deepEqual(rows.filter((r) => r.tidy === '#1541').map((r) => r.experiment).sort(), ['#1122', '#1490', '#1491', '#1492', '#1493', '#1493', '#1518', '#1518', '#1518', '#1518', '#1518', '#1518', '#1526', '#1549', '#1644', '#1644', '#1647', '#1651']);
  assert.ok(rows.every((r) => /^#\d+$/.test(r.experiment) && /^#\d+$/.test(r.tidy)));
});
