// The foam guard's judging (B407): every pair of takes, and the worst pair's mean difference against 2, with the before-fix numbers.
import test from 'node:test';
import assert from 'node:assert/strict';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import { pairs, judged, takes, meanApart } from './foam.mjs';

const here = path.dirname(fileURLToPath(import.meta.url));

test('three takes make three pairs', () => {
  assert.deepEqual(pairs(takes), [['whitecaps-a', 'whitecaps-b'], ['whitecaps-a', 'whitecaps-c'], ['whitecaps-b', 'whitecaps-c']]);
});

test('the first take built on the start-up foam fails', () => {
  const r = judged([{ a: 'whitecaps-a', b: 'whitecaps-b', mean: 14.78 }, { a: 'whitecaps-a', b: 'whitecaps-c', mean: 21.25 }, { a: 'whitecaps-b', b: 'whitecaps-c', mean: 7.96 }]);
  assert.equal(r.value, 21.25);
  assert.ok(r.value > r.max);
});

test('three takes alike pass', () => {
  const r = judged([{ a: 'whitecaps-a', b: 'whitecaps-b', mean: 0.4 }, { a: 'whitecaps-a', b: 'whitecaps-c', mean: 0.6 }, { a: 'whitecaps-b', b: 'whitecaps-c', mean: 0.5 }]);
  assert.ok(r.value <= r.max);
});

test('the pictures from before the fix differ by more than the limit', () => {
  const f = (n) => path.join(here, 'fixtures', 'foam', `${n}.png`);
  assert.ok(meanApart(f('before-a'), f('before-b')) > 10);
});
