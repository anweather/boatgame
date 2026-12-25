// The view-sea guard's judging (B411): the share of the picture apart between the view taken first and after a storm, as the mean difference, against 2.
import test from 'node:test';
import assert from 'node:assert/strict';
import { judged } from './viewsea.mjs';

test('a view whose sea the storm before changed fails', () => {
  assert.ok(judged(9.2).value > judged(9.2).max);
});

test('the same picture passes', () => {
  assert.ok(judged(0.44).value <= judged(0.44).max);
});
