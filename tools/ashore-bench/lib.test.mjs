// The ashore bench's plain parts: its options, the sky's light and the shadows' box.
import test from 'node:test';
import assert from 'node:assert/strict';
import { ambientOf, options, shadowBox } from './lib.mjs';

test('the options are read, and a wrong one is refused', () => {
  const o = options(['1', '42', 'out', '--eyes', 'landing,in40', '--plants', '--size', '640x360', '--set', '_Wet=1']);
  assert.deepEqual([o.seed, o.key, o.eyes, o.plants, o.size, o.sets], [1, 42, ['landing', 'in40'], true, [640, 360], { _Wet: [1] }]);
  assert.throws(() => options(['1', '42']), /a seed/);
  assert.throws(() => options(['1', '42', 'out', '--trees']), /no option --trees/);
  assert.throws(() => options(['1', '42', 'out', '--size', 'wide']), /--size/);
});

test('the sky lights a level face from above and one turned down from below', () => {
  const l = ambientOf({ top: [1, 2, 3], bottom: [0.5, 0.5, 0.5] });
  const at = (y) => [0, 1, 2].map((c) => l._BenchSkyMean[c] + l._BenchSkyRise[c] * y);
  assert.deepEqual(at(1), [1, 2, 3]);
  assert.deepEqual(at(-1), [0.5, 0.5, 0.5]);
});

test("the shadows' box holds the eye and what is before it to their end", () => {
  const [lo, hi] = shadowBox([0, 2, 0], [0, 0, 1], 50);
  for (const p of [[0, 2, 0], [0, 2, 50], [0, 0, 20]]) p.forEach((v, i) => assert.ok(v >= lo[i] && v <= hi[i]));
});
