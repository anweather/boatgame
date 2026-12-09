// The test ground's views file (C143, tools/measure/city/ground.mjs): every view has its nine columns and a walk is there, and a walk is cut into even steps that end at its last point.
import { test } from 'node:test';
import assert from 'node:assert/strict';
import { readFileSync } from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import { readViews, walked } from './ground.mjs';

const here = path.dirname(fileURLToPath(import.meta.url));

test('the views file reads, with its walk', () => {
  const { views, walk } = readViews(readFileSync(path.join(here, 'ground-views.txt'), 'utf8'));
  assert.ok(views.length >= 8);
  for (const v of views) for (const n of [...v.eye, ...v.at, ...v.figure]) assert.ok(Number.isFinite(n), v.name);
  assert.ok(walk.length >= 2);
  assert.equal(new Set(views.map((v) => v.name)).size, views.length);
});

test('a walk is cut into even steps to its end', () => {
  const at = walked([[0, 0], [10, 0], [10, 5]], 1.5, 24);
  const step = 1.5 / 24;
  for (let i = 1; i < at.length - 1; i++) assert.ok(Math.abs(Math.hypot(at[i][0] - at[i - 1][0], at[i][1] - at[i - 1][1]) - step) < 0.02, `step ${i}`);
  assert.deepEqual(at[at.length - 1], [10, 5]);
  assert.ok(Math.abs(at.length - 15 / step) < 3);
});
