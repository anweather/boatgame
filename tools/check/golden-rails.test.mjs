// The golden views' two levels at their edges (T159, RULINGS 2026-12-12): a view's looseness widens its far limit too, gone black is told before gone blank, blank needs a grained approved picture, and the views moved at once fail only past half of four or more compared, the views not taken or not approved never counted among them.
import { test } from 'node:test';
import assert from 'node:assert/strict';
import { judged, together, offRails, rails, limits, sayResult, untaken } from './golden.mjs';

const far = limits.mean * rails.far;

test("a view's looseness widens how far past its limits a region may go before it is off the rails", () => {
  assert.deepEqual(offRails({ sea: { mean: far + 0.1, p95: 1 } }), ['sea far past its limits']);
  assert.deepEqual(offRails({ sea: { mean: far + 0.1, p95: 1 } }, 3), []);
  assert.deepEqual(offRails({ sea: { mean: far * 3 + 0.1, p95: 1 } }, 3), ['sea far past its limits']);
  assert.deepEqual(offRails({ sea: { mean: far, p95: 1 } }), [], 'at the rail itself it only moved');
  const loose = judged({ name: 'deck-rock', regions: { sea: { mean: far + 0.1, p95: 1 } } }, 3);
  assert.equal(loose.pass, true);
  assert.deepEqual(loose.moved, ['sea']);
});

test('a region gone dark from a lit approved picture is black, said once and not also blank', () => {
  assert.deepEqual(offRails({ sky: { mean: 5, p95: 9, light: [[60, 10], [10, 1]] } }), ['sky gone black']);
  assert.deepEqual(offRails({ sky: { mean: 5, p95: 9, light: [[60, 10], [60 * rails.dark, 1]] } }), ['sky gone blank'], 'exactly at the dark share it is not black');
  assert.deepEqual(offRails({ sky: { mean: 5, p95: 9, light: [[rails.lit, 10], [0, 10]] } }), [], 'an approved picture no lighter than the rail cannot go black');
});

test('only a region the approved picture shows grained can go blank', () => {
  assert.deepEqual(offRails({ below: { mean: 5, p95: 9, light: [[50, rails.grain], [50, 0]] } }), [], 'an approved spread at the grain is already flat');
  assert.deepEqual(offRails({ below: { mean: 5, p95: 9, light: [[50, 10], [50, 10 * rails.flat]] } }), [], 'at the flat share it is not blank');
  assert.deepEqual(offRails({ below: { mean: 5, p95: 9, light: [[50, 10], [50, 10 * rails.flat - 0.01]] } }), ['below gone blank']);
});

test('a region with no lightness is judged by its mean alone, and each region of a view is named', () => {
  const r = judged({ name: 'hill', regions: { sky: { mean: far + 1, p95: 1 }, below: { mean: 1, p95: 1, light: [[70, 9], [2, 1]] }, near: { mean: 1, p95: 1 } } });
  assert.equal(r.pass, false);
  assert.deepEqual(r.rails, ['sky far past its limits', 'below gone black']);
  assert.match(sayResult(r), /^OFF THE RAILS hill: .*\(sky far past its limits; below gone black\)$/);
});

const movedView = (name) => judged({ name, regions: { sky: { mean: limits.mean + 1, p95: 1 } } });
const stillView = (name) => judged({ name, regions: { sky: { mean: 0.5, p95: 1 } } });

test('moved at once: half of the views compared is a note, more than half fails each moved view and not the still ones', () => {
  const half = together([movedView('a'), movedView('b'), stillView('c'), stillView('d')]);
  assert.ok(half.every((r) => r.pass), 'two of four moved is a note');
  const most = together([movedView('a'), movedView('b'), movedView('c'), stillView('d')]);
  assert.deepEqual(most.filter((r) => !r.pass).map((r) => r.name), ['a', 'b', 'c']);
  assert.match(most[0].rails.at(-1), /moved with 3 of 4 views at once/);
  assert.equal(most[3].pass, true);
});

test('fewer than four views compared never fail together, and the views not taken or not approved do not count as compared', () => {
  assert.ok(together([movedView('a'), movedView('b'), movedView('c')]).every((r) => r.pass));
  const results = together([movedView('a'), movedView('b'), movedView('c'), judged({ name: 'd', missing: 'golden' }), ...untaken([{ name: 'e' }], () => false).map((r) => judged(r))]);
  assert.deepEqual(results.filter((r) => !r.pass).map((r) => r.name), ['e'], 'three compared: only the view not taken fails');
  assert.equal(results.find((r) => r.name === 'd').unapproved, true);
});
