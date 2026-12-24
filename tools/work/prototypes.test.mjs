// What the prototypes owe (#1542): the release's lines and the daily report's line.
import { test } from 'node:test';
import assert from 'node:assert/strict';
import { readFileSync } from 'node:fs';
import path from 'node:path';
import { releaseLines, checksLine, readRows } from './prototypes.mjs';
import { root } from '../lib/machine.mjs';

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

test("every line of the game's owed file names its experiment and its tidy-up, and none is a look that is on by itself (D65)", () => {
  const rows = readRows(), looks = readFileSync(path.join(root, 'unity/Assets/Boat/Scripts/World/AllLooks.cs'), 'utf8').match(/Every =\s*\{([^}]*)\}/)[1].match(/-[a-z-]+/g);
  assert.ok(rows.every((r) => /^#\d+$/.test(r.experiment) && /^#\d+$/.test(r.tidy)));
  assert.equal(looks.length, 14);
  assert.deepEqual(rows.filter((r) => looks.includes(r.name)), []);
});
