// The sums that hand the sea bench's pictures to the horizon's guards (line.mjs).
import assert from 'node:assert/strict';
import { readFileSync } from 'node:fs';
import test from 'node:test';
import { roundsOf, rowsOf, seenAt, viewsOf } from './line.mjs';

const views = viewsOf(readFileSync(new URL('./line-views.txt', import.meta.url), 'utf8'));

test('every view is named once and stands at one of the heights', () => {
  assert.equal(new Set(views.map((v) => v.name)).size, views.length);
  for (const v of views) assert.ok([1.7, 14.9, 60, 250, 500].includes(v.eye), v.name);
});

test('the line lies lower the higher one stands, and lower at the picture\'s sides', () => {
  const [left, middle, right] = rowsOf(500, 16 / 9);
  assert.ok(rowsOf(1.7, 16 / 9)[1] > 0.5 && middle > rowsOf(60, 16 / 9)[1]);
  assert.ok(left > middle && Math.abs(left - right) < 1e-12);
});

test('a light straight ahead stands in the middle and one behind is not seen', () => {
  assert.deepEqual(seenAt([1, 0, 0], 90, 16 / 9).map((x) => Math.round(x * 1e6) / 1e6), [0.5, 0.5]);
  assert.equal(seenAt([-1, 0, 0], 90, 16 / 9), null);
});

test('each sky\'s foam is laid by one view before the others ask for it, and none is lost', () => {
  const rounds = roundsOf([...views]);
  assert.equal(rounds.flat().length, views.length);
  assert.equal(rounds[0].length, 1);
  assert.ok(!rounds[1].some((v) => v.hour === rounds[0][0].hour && v.weather === rounds[0][0].weather));
});
