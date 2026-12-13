// The rain guard's judging (B410): the worst pair's share of the picture apart, against 0.05%, with crops of the storm at dawn from before the fix.
import test from 'node:test';
import assert from 'node:assert/strict';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import { judged, shareApart } from './rain.mjs';

const here = path.dirname(fileURLToPath(import.meta.url));

test('takes with the rain and wind lines stepped by real time fail', () => {
  const r = judged([{ a: 'storm-a', b: 'storm-b', share: 0.756 }, { a: 'storm-a', b: 'storm-c', share: 0.711 }, { a: 'storm-b', b: 'storm-c', share: 0.37 }]);
  assert.equal(r.value, 0.756);
  assert.ok(r.value > r.max);
});

test('takes laid still pass', () => {
  const r = judged([{ a: 'storm-a', b: 'storm-b', share: 0 }, { a: 'storm-a', b: 'storm-c', share: 0 }, { a: 'storm-b', b: 'storm-c', share: 0 }]);
  assert.ok(r.value <= r.max);
});

test('the horizon of two takes from before the fix is apart by more than the limit', () => {
  const f = (n) => path.join(here, 'fixtures', 'rain', `before-${n}.png`);
  assert.ok(shareApart(f('a'), f('b')) > 0.05);
});
